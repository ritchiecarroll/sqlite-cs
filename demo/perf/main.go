// sqlite3perf: the shared SQLite performance program. It is demo/perf of go-sqlite3-cs with the driver changed (the
// import and the name given to sql.Open), so the two repositories measure the same work. It is not part of
// modernc.org/sqlite.
//
//   - one database FILE in a fresh temporary directory, SQLite's default journal mode;
//   - open it and create t(id INTEGER PRIMARY KEY, k INTEGER, v TEXT, f REAL);
//   - insert the rows in ONE transaction through one prepared statement (100,000 by default);
//   - CREATE INDEX on k;
//   - one GROUP BY aggregate over every row (100 groups, k % 100);
//   - 10,000 point lookups through the index, each a COUNT and SUM over the 100 rows of one key (k takes 1,000 values).
//
// Stdout is three result lines, which must be equal between the native and converted builds before any run is timed.
// Each phase's wall time goes to stderr. `-rows 0` runs the same code on an empty table, which measures start-up.
package main

import (
	"database/sql"
	"flag"
	"fmt"
	"os"
	"path/filepath"
	"time"

	_ "modernc.org/sqlite"
)

func main() {
	rows := flag.Int("rows", 100000, "rows to insert")
	flag.Parse()

	dir, err := os.MkdirTemp("", "sqlite3perf-")
	check("tempdir", err)
	defer os.RemoveAll(dir)

	phase := time.Now()
	lap := func(name string) {
		fmt.Fprintf(os.Stderr, "%s %.3f\n", name, time.Since(phase).Seconds())
		phase = time.Now()
	}

	db, err := sql.Open("sqlite", filepath.Join(dir, "perf.db"))
	check("open", err)
	defer db.Close()

	_, err = db.Exec("create table t(id integer primary key, k integer, v text, f real)")
	check("create", err)
	lap("open+create")

	tx, err := db.Begin()
	check("begin", err)
	insert, err := tx.Prepare("insert into t(k, v, f) values (?, ?, ?)")
	check("prepare", err)

	for i := 0; i < *rows; i++ {
		_, err = insert.Exec(i%1000, fmt.Sprintf("value %d", i), float64(i)/8)
		check("insert", err)
	}

	check("close statement", insert.Close())
	check("commit", tx.Commit())
	lap("insert")

	_, err = db.Exec("create index tk on t(k)")
	check("index", err)
	lap("index")

	var groups, total int64
	var sum float64
	aggregate, err := db.Query("select k % 100, count(*), sum(f) from t group by k % 100")
	check("aggregate", err)

	for aggregate.Next() {
		var k, n int64
		var f float64
		check("scan", aggregate.Scan(&k, &n, &f))
		groups++
		total += n
		sum += f
	}

	check("aggregate rows", aggregate.Err())
	aggregate.Close()

	lookup, err := db.Prepare("select count(*), coalesce(sum(f), 0) from t where k = ?")
	check("prepare lookup", err)

	var lookupRows int64
	var lookupSum float64

	for i := 0; i < 10000; i++ {
		var n int64
		var f float64
		check("lookup", lookup.QueryRow(i%1000).Scan(&n, &f))
		lookupRows += n
		lookupSum += f
	}

	check("close lookup", lookup.Close())
	lap("query")

	fmt.Println("rows", total)
	fmt.Printf("groups %d sum %.3f\n", groups, sum)
	fmt.Printf("lookups 10000 rows %d sum %.3f\n", lookupRows, lookupSum)
}

func check(step string, err error) {
	if err != nil {
		fmt.Println(step+":", err)
		os.Exit(1)
	}
}
