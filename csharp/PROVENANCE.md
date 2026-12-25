# Provenance of the converted C#

Converted by the go2cs 1.26.12.1 release from this repository's `demo/` and `demo/file/` at commit
`2a68008935f0f9e09a59adf7d00861aab362343d`, with Go 1.26.12.

- **Converter**: go2cs 1.26.12.1, built from go2cs commit `e7577748f5e86ace03ae07e053c0347e6229d309`.
- **Readings**: the builds and runs were measured on the trees as converted one converter fix earlier, at
  `90b6bccf64`; their C# files are the same as these.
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
| `linux-amd64/demo` | linux/amd64 | `demo/` |
| `linux-amd64/demo-file` | linux/amd64 | `demo/file/` |

Build output (`.artifacts/`) is not included. Build a demo with
`dotnet build <folder>/src/sqlitecs/demo[/file]/sqlitecs.demo[.file].csproj -c Release`.
