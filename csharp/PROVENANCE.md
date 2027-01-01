# Provenance of the converted C#

Converted by the go2cs 1.26.12.3 release from this repository's `demo/`, `demo/file/` and `demo/perf/` at commit
`9d540183ab6457e703dcc8d08c11e8135467b81e`, with Go 1.26.12.

- **Converter**: go2cs 1.26.12.3, the tool installed from nuget.org (built from go2cs commit
  `f23b0523c34301816f6d480017045285bb724975`).
- **Readings**: the builds and runs were measured on these trees on 2027-01-01, against the `go.*` 1.26.12.3 packages on
  nuget.org.
- **Command**, once per demo and once per target, from inside the demo's folder:

  ```
  go2cs -recurse=nuget -platforms <os>/amd64 <demo> <out>
  ```

- **Environment**: `GO2CSPATH` pointed at an empty folder, so the converter read only the standard-library metadata
  it carries. `GOTOOLCHAIN=local`, `CGO_ENABLED=0`.
- **Standard library**: referenced as the `go.*` 1.26.12.3 packages on nuget.org (the `GoStdLibVersion` default in
  each tree's `Directory.Build.props` floats to the newest 1.26 release); no local feed and no go2cs clone.

| Folder | Target | Demo |
|---|---|---|
| `windows-amd64/demo` | windows/amd64 | `demo/` |
| `windows-amd64/demo-file` | windows/amd64 | `demo/file/` |
| `windows-amd64/demo-perf` | windows/amd64 | `demo/perf/` |
| `linux-amd64/demo` | linux/amd64 | `demo/` |
| `linux-amd64/demo-file` | linux/amd64 | `demo/file/` |
| `linux-amd64/demo-perf` | linux/amd64 | `demo/perf/` |

The three linux/amd64 programs printed the lines native Go prints; the three windows/amd64 trees were built, not run.
Each linux/amd64 tree holds `github.com/google/uuid` converted under `pkg/`.

Build output (`.artifacts/`) is not included. Build a demo with
`dotnet build <folder>/src/sqlitecs/demo[/file|/perf]/sqlitecs.demo[.file|.perf].csproj -c Release`.
