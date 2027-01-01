<!-- sqlite-cs:tests -->
# Tests

This page tracks modernc.org/sqlite's own Go tests, converted to C# and run. Each test package is converted with
`go2cs -tests`, built, and run, and its results are compared, test by test, with native `go test` on the same machine.
Both sides are built with the tags `purego`, `safe` and `noasm`; the conversion also takes `math_big_pure_go`. A count
is every result `go test` reports, tests and subtests together.

The linux/amd64 numbers are measured with the go2cs 1.26.12.3 tool from nuget.org and go2cs's source at commit `f23b0523c3`, Go 1.26.12, the .NET 10 SDK, a Release build and
modernc.org/sqlite v1.62.0, on 2027-01-01. The windows/amd64 numbers are measured at go2cs commit `6ff6fd60b1`, before
the release.

## linux/amd64

| Package | Native `go test` | Converted | Status |
|:--|:--|:--|:--|
| `modernc.org/sqlite` | 396 pass, 3 skip | 396 pass, 3 skip | **matches** (`TestSEHTruncatedShm` disclosed, below) |
| `modernc.org/sqlite/internal/vendorstamp` | 38 pass | 38 pass | **matches** |
| `modernc.org/sqlite/pcache` | 19 pass | 19 pass | **matches** |
| `modernc.org/sqlite/vfs` | 9 pass | 9 pass | **matches** |

## windows/amd64

| Package | Native `go test` | Converted | Status |
|:--|:--|:--|:--|
| `modernc.org/sqlite` | 391 pass, 4 skip | 391 pass, 4 skip | **matches** |
| `modernc.org/sqlite/internal/vendorstamp` | 38 pass | 38 pass | **matches** |
| `modernc.org/sqlite/pcache` | 19 pass | 19 pass | **matches** |
| `modernc.org/sqlite/vfs` | 9 pass | 9 pass | **matches** |

## Notes

The native column counts the tests both sides run. A plain native `go test` of the root package also reports the
seed inputs of the fuzz target `FuzzSingleStatement`, and on Linux the disclosed test.

The same tests skip on both sides on each platform. On Windows, `TestSEHTruncatedShm` skips itself on both sides,
because a file that is mapped cannot be truncated there.

The two platforms run slightly different tests: the root package's OFD-lock tests are Linux-only, and other platforms
run one test in their place.

**`TestSEHTruncatedShm` is disclosed rather than run.** It needs a hardware memory fault to be recovered as a Go
panic, which .NET cannot do: the fault ends the process. It is withdrawn from both sides of the comparison on Linux,
and the reason is recorded with the conversion.

**Not compared.** Benchmarks, in the root package and in `pcache`, run on neither side. Native `go test` runs the
seed-corpus inputs of the fuzz target `FuzzSingleStatement`, and the tables leave them out: go2cs does not run
benchmarks or fuzz targets in converted tests yet.

**Open walls:** none for these four packages, besides the disclosed test above. macOS has not been run.
