<!-- sqlite-cs:performance -->
# Performance

These times were measured with go2cs 1.26.12.1.

The converted SQLite is much slower than native Go today. That is expected for code that was C, then Go, and is now
C# on a different runtime, and it is improving. The table gives seconds. Each time is split into start-up (the time
before any SQLite work begins) and work (everything after it), so the work column can be compared directly.

<!-- Measured 2026-12-26. One database FILE in a fresh temporary directory, SQLite's default journal mode. Stdout is three
     result lines, equal by SHA-256 between native and converted before any run was timed; each phase's time goes to
     stderr. Phase times are the program's own, medians of 5 timed runs after 1 warm-up, one process per run; start-up =
     the median over the runs of the run's wall minus its phases (everything before and after the program's own work).
     Converted by the go2cs 1.26.12.1 tool from nuget.org (go2cs -recurse=nuget), built Release against
     go.* 1.26.12.1 from nuget.org, .NET SDK 10.0.400. -->
Measured 2026-12-26 on a laptop with an AMD Ryzen 5 PRO 6650U, 30.8 GB of RAM and Windows 11. The native column is Go 1.26.12
for windows/amd64 with modernc.org/sqlite v1.62.0; the converted column is win-x64 on .NET 10 (SDK 10.0.400, runtime
10.0.11, the default workstation garbage collector) against go.* 1.26.12.1.

The workload is a fixed program over one database file, `demo/perf/`: it inserts 100,000 rows in one transaction, indexes
them, and queries them back (one aggregate over every row, then 10,000 lookups through the index). It is the program
that [go-sqlite3-cs](https://github.com/ritchiecarroll/go-sqlite3-cs) measures too, with the driver changed, so the two
repositories' tables compare directly.

| Step | Go | Converted, JIT |
|:--|--:|--:|
| Start-up | 0.04 | 1.57 |
| Open the file and create the table | under 0.01 | 1.15 |
| Insert 100,000 rows in one transaction | 0.16 | 11.44 |
| Create the index | 0.04 | 4.71 |
| Query: the aggregate and 10,000 indexed lookups | 1.33 | 76.52 |
| **Total**, start-up + work | **0.04 + 1.54 = 1.58** | **1.57 + 94.05 = 95.62** |

Every converted run printed exactly what the native build printed: the output was compared by SHA-256 before any run
was timed. Each row is a median of its own, so the rows need not add up to the total exactly. Peak
memory was 24 MB for Go on windows/amd64 and 178 MB for the converted program on win-x64.

**Compared with go2cs 1.26.11.1.** This page used to show a different program of the same size. The converted form of that
program took 229.88 s on 2026-11-20 with go2cs 1.26.11.1, and takes 51.91 s on 2026-12-26 with 1.26.12.1, on the same
laptop: about 4.4 times faster. Native Go takes 1.09 s.

Native AOT measurements are a work in progress and are not reported yet. Publishing a program this large with Native
AOT currently takes hours and a lot of memory; go2cs's
[known issues](https://go2cs.net/KnownIssues.html#a-native-aot-publish-of-a-program-that-references-the-packages-is-slow-and-large)
page explains why.
<!-- 2026-11-28 (owner): AOT runs stopped as impractical; the page reports none. -->

## Where the time goes

These are the largest differences we measured on win-x64, and each is a target for future work in go2cs.

- **C's raw memory, as .NET objects.** modernc.org/sqlite keeps SQLite's data in memory outside the garbage collector and
  reaches it through `unsafe.Pointer` and `uintptr` values. Each of those pointers, and each typed view of what it points
  to, is a small .NET object that lives for a moment. A 20,000-row run allocated 32 GB, against a peak heap of
  15 MB: unsafe pointer values were 39% of the bytes, typed views of native memory 38%, and arrays of `uintptr` 19%.
- **Garbage collection.** The same run made 3,948 collections, and their pauses were about a quarter of its time.
- **Start-up.** The converted program spends 1.6 s before and after its own work, where native Go on windows/amd64 needs
  0.04 s: compiling methods on first call and running the initializers of every package in the closure. Opening
  the database and creating the table takes another 1.15 s.

SQLite's own C code, called from converted Go code, does not pay these costs: see
[go-sqlite3-cs's measurements](https://github.com/ritchiecarroll/go-sqlite3-cs/blob/main/PERFORMANCE.md).

<!-- Traced 2026-12-26, one run of demo/perf with -rows 20000 under dotnet-trace's gc-verbose profile, read with TraceEvent
     (GC stats, and GCAllocationTick bytes by type): 32.26 GB allocated, 3,948 collections, 7,302 ms of pauses in
     30,222 ms (24.2%), peak heap 15 MB. By type family: Pointer 39.1%, NativeBox 38.4%, uintptr[] 18.7%. The CPU profile
     this page cited for go2cs 1.26.11.1 (converting unsafe pointers to and from numbers in VdbeExec, half of the working
     thread in the .NET runtime) was not taken again, and the program is 4.4 times faster since, so it is not repeated. -->
<!-- /sqlite-cs:performance -->
