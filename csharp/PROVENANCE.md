# Provenance of the converted C#

Converted by the go2cs 1.26.12.1 release from this repository's `demo/` and `demo/file/` at commit
`2a68008935f0f9e09a59adf7d00861aab362343d`, with Go 1.26.12.

- **Converter**: go2cs 1.26.12.1, built from go2cs commit `a6dc9887b85fb7ec1c29896c7a3985f820a23773`.
- **Readings**: the builds and runs were measured on these trees, against the `go.*` packages that commit built
  (`1.26.12.1-ci.51875726870`).
- **Command**, once per demo and once per target, from inside the demo's folder:

  ```
  go2cs -recurse=nuget -platforms <os>/amd64 <demo> <out>
  ```

- **Environment**: `GO2CSPATH` pointed at an empty folder, so the converter read only the standard-library metadata
  it carries. `GOTOOLCHAIN=local`, `CGO_ENABLED=0`.
- **Standard library**: referenced as the `go.*` 1.26.12.1 packages on nuget.org (the `GoStdLibVersion` default in
  each tree's `Directory.Build.props` floats to the newest 1.26 release); no local feed and no go2cs clone.

| Folder | Target | Demo |
|---|---|---|
| `windows-amd64/demo` | windows/amd64 | `demo/` |
| `windows-amd64/demo-file` | windows/amd64 | `demo/file/` |
| `windows-amd64/demo-perf` | windows/amd64 | `demo/perf/` |
| `linux-amd64/demo` | linux/amd64 | `demo/` |
| `linux-amd64/demo-file` | linux/amd64 | `demo/file/` |
| `linux-amd64/demo-perf` | linux/amd64 | `demo/perf/` |

The two `demo-perf` trees were added later on 2026-12-26. They were converted from this repository's `demo/perf/` by the
go2cs 1.26.12.1 tool installed from nuget.org, with the same command and environment, and built from nuget.org. The
linux/amd64 program printed the three result lines native Go prints; the windows/amd64 tree was built, not run. The
tool referenced `github.com/google/uuid` as the package `nugetgo.github.com.google.uuid` 1.6.0.5 from nuget.org; the
other trees here hold that module converted under `pkg/`.

Build output (`.artifacts/`) is not included. Build a demo with
`dotnet build <folder>/src/sqlitecs/demo[/file|/perf]/sqlitecs.demo[.file|.perf].csproj -c Release`.
