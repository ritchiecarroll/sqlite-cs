// sqlbench: a fixed modernc.org/sqlite workload for the sqlite-cs performance table (COORD item 4, 2026-11-20).
// One file database in a fresh temp directory, then, in order:
//
//	open    open the database and create the table (journal and sync left at SQLite's defaults)
//	insert  n rows in ONE transaction through one prepared statement
//	index   CREATE INDEX on the k column
//	query   one GROUP BY aggregate over every row, then n/10 point lookups through the index
//
// Stdout carries only results that must equal between Go and the converted C# (row counts, sums, a checksum of the
// aggregate). Each phase's elapsed time goes to stderr, so it never enters the output comparison.
// Usage: sqlbench <n>. With n = 0 it opens, creates and queries an empty table: the start-up run.
package main

import (
	"database/sql"
	"fmt"
	"os"
	"path/filepath"
	"strconv"
	"time"

	_ "modernc.org/sqlite"
)

func phase(name string, start time.Time) time.Time {
	now := time.Now()
	fmt.Fprintf(os.Stderr, "phase %s %d\n", name, now.Sub(start).Nanoseconds())
	return now
}

func must(err error) {
	if err != nil {
		fmt.Println("error:", err)
		os.Exit(1)
	}
}

func main() {
	n := 100000
	if len(os.Args) > 1 {
		v, err := strconv.Atoi(os.Args[1])
		must(err)
		n = v
	}

	t := time.Now()
	dir, err := os.MkdirTemp("", "sqlbench")
	must(err)
	defer os.RemoveAll(dir)

	db, err := sql.Open("sqlite", filepath.Join(dir, "bench.db"))
	must(err)
	defer db.Close()
	db.SetMaxOpenConns(1)

	_, err = db.Exec("CREATE TABLE t (id INTEGER PRIMARY KEY, k INTEGER NOT NULL, v TEXT NOT NULL, f REAL NOT NULL)")
	must(err)
	t = phase("open", t)

	tx, err := db.Begin()
	must(err)
	stmt, err := tx.Prepare("INSERT INTO t (id, k, v, f) VALUES (?, ?, ?, ?)")
	must(err)
	for i := 0; i < n; i++ {
		k := (i * 7919) % 1000
		v := "row-" + strconv.Itoa(i*31%100003)
		f := float64(i%997) / 8.0
		_, err = stmt.Exec(i, k, v, f)
		must(err)
	}
	must(stmt.Close())
	must(tx.Commit())
	t = phase("insert", t)

	_, err = db.Exec("CREATE INDEX t_k ON t (k)")
	must(err)
	t = phase("index", t)

	rows, err := db.Query("SELECT k % 100, COUNT(*), SUM(id), SUM(LENGTH(v)), SUM(f) FROM t GROUP BY k % 100 ORDER BY 1")
	must(err)
	groups, check := 0, int64(0)
	var sumF float64
	for rows.Next() {
		var g, c, s, l int64
		var f float64
		must(rows.Scan(&g, &c, &s, &l, &f))
		groups++
		check = (check*1000003 + g*131 + c*31 + s + l) % 1000000007
		sumF += f
	}
	must(rows.Err())
	must(rows.Close())

	lookup, err := db.Prepare("SELECT COUNT(*), COALESCE(SUM(id), 0) FROM t WHERE k = ?")
	must(err)
	hits, idSum := int64(0), int64(0)
	for i := 0; i < n/10; i++ {
		var c, s int64
		must(lookup.QueryRow((i*37)%1000).Scan(&c, &s))
		hits += c
		idSum = (idSum + s) % 1000000007
	}
	must(lookup.Close())
	phase("query", t)

	fmt.Println("rows", n)
	fmt.Println("groups", groups, "checksum", check, "sumf", strconv.FormatFloat(sumF, 'f', 3, 64))
	fmt.Println("lookups", n/10, "hits", hits, "idsum", idSum)
}
