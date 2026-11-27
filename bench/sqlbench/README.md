# sqlbench

The fixed workload behind [PERFORMANCE.md](../../PERFORMANCE.md). It is not part of modernc.org/sqlite.

These are the files that were timed on 2026-11-20, byte for byte. They were last written at 02:56 that day,
before the first timed run. SHA-256:

| File | SHA-256 |
|---|---|
| main.go | 4b8a9660df4c3179d7fc065e18ecd77189e37b16aa14be20f91c3baaf57c4b6d |
| go.mod | 9c73621e9e120ba0dbe5469eac057949bd93fcb728505f9b2ee0bc0f5d35348a |
| go.sum | 8ae30b632ae23b1fd187c518fa8cb91d6dbdfe41f2c3f06c3d1f008df51c9842 |

Usage: `sqlbench <n>`. PERFORMANCE.md's table is `n = 100000`. The start-up run is `n = 0`: the same program over an
empty table. Stdout holds only results that must match between Go and the converted C#. Each phase's time goes to
stderr.

The conversion and the timing recipe are in PERFORMANCE.md's measurement note: go2cs 1.26.11.1 with
`-recurse=nuget -inline-arrays=modernc.org/libc#largeInteger`, GO2CSPATH set to an empty folder, a Release build
against go.* 1.26.11.1 from nuget.org, and the median of 5 timed runs after 1 warm-up, one process per run.
