namespace go.sqlitecs.demo;

using sql = database.sql_package;
using flag = flag_package;
using fmt = fmt_package;
using os = os_package;
using filepath = path.filepath_package;
using time = time_package;
// import _ "modernc.org/sqlite" (init forced in ImportInitializers)
using database;
using io = io_package;
using path;

partial class main_package {

internal static void main() { GoFrame ᒐ = default; try {
    var rows = flag.Int("rows", 100000, "rows to insert");
    flag.Parse();

    var (dir, err) = os.MkdirTemp("", "sqlite3perf-");
    check("tempdir", err);
    defer(os.RemoveAll, dir, ref ᒐ);

    ref var phase = ref heap<time.Time>(time.Now(), out var Ꮡphase);
    [GoFunc("main.func1")] void lap(@string name) {
        var evalᴛ1 = time.Since(Ꮡphase.Value);
        var evalᴛ2 = evalᴛ1.Seconds();
        fmt.Fprintf(new os.FileжWriter(os.Stderr), "%s %.3f\n"u8, name, evalᴛ2);
        Ꮡphase.Value = time.Now();
    }

    (var db, err) = sql.Open("sqlite", filepath.Join(dir, "perf.db"));
    check("open", err);
    var dbʗ1 = db;
    defer(() => dbʗ1.Close(), ref ᒐ);

    (_, err) = db.Exec("create table t(id integer primary key, k integer, v text, f real)");
    check("create", err);
    lap("open+create");

    (var tx, err) = db.Begin();
    check("begin", err);
    (var insert, err) = tx.Prepare("insert into t(k, v, f) values (?, ?, ?)");
    check("prepare", err);

    for (nint i = 0; i < rows.Value; i++) {
        (_, err) = insert.Exec(i % 1000, fmt.Sprintf("value %d"u8, i), (float64)i / 8D);
        check("insert", err);
    }

    check("close statement", insert.Close());
    check("commit", tx.Commit());
    lap("insert");

    (_, err) = db.Exec("create index tk on t(k)");
    check("index", err);
    lap("index");

    int64 groups = default, total = default;
    float64 sum = default;
    (var aggregate, err) = db.Query("select k % 100, count(*), sum(f) from t group by k % 100");
    check("aggregate", err);

    while (aggregate.Next()) {
        ref var k = ref heap(new int64(), out var Ꮡk);
        ref var n = ref heap(new int64(), out var Ꮡn);
        ref var f = ref heap(new float64(), out var Ꮡf);
        check("scan", aggregate.Scan(Ꮡk, Ꮡn, Ꮡf));
        groups++;
        total += n;
        sum += f;
    }

    check("aggregate rows", aggregate.Err());
    aggregate.Close();

    (var lookup, err) = db.Prepare("select count(*), coalesce(sum(f), 0) from t where k = ?");
    check("prepare lookup", err);

    int64 lookupRows = default;
    float64 lookupSum = default;

    for (nint i = 0; i < 10000; i++) {
        ref var n = ref heap(new int64(), out var Ꮡn);
        ref var f = ref heap(new float64(), out var Ꮡf);
        check("lookup", lookup.QueryRow(i % 1000).Scan(Ꮡn, Ꮡf));
        lookupRows += n;
        lookupSum += f;
    }

    check("close lookup", lookup.Close());
    lap("query");

    fmt.Println("rows", total);
    fmt.Printf("groups %d sum %.3f\n"u8, groups, sum);
    fmt.Printf("lookups 10000 rows %d sum %.3f\n"u8, lookupRows, lookupSum);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static void check(@string step, error err) {
    if (err != nil) {
        fmt.Println(step + ":", err);
        os.Exit(1);
    }
}

} // end main_package
