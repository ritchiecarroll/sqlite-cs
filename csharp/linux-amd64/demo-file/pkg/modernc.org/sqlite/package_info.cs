// go2cs code converter defines `global using` statements here for imported type
// aliases as package references are encountered via `import' statements. Exported
// type aliases that need a `global using` declaration will be loaded from the
// referenced package by parsing its 'package_info.cs' source file and reading its
// defined `GoTypeAlias` attributes.

// Package name separator "dot" used in imported type aliases is extended Unicode
// character '\uA4F8' which is a valid character in a C# identifier name. This is
// used to simulate Go's package level type aliases since C# does not yet support
// importing type aliases at a namespace level.

// <ImportedTypeAliases>
global using driverꓸValue = object;
global using libcꓸTsize_t = ulong;
global using sqlite3ꓸSqlite3_index_info = go.modernc.org.sqlite.lib.sqlite3_package.Tsqlite3_index_infoᴛ1;
global using sqlite3ꓸSqlite3_int64 = long;
global using sqlite3ꓸSqlite3_module = go.modernc.org.sqlite.lib.sqlite3_package.Tsqlite3_moduleᴛ1;
global using sqlite3ꓸSqlite3_vtab = go.modernc.org.sqlite.lib.sqlite3_package.Tsqlite3_vtabᴛ1;
global using sqlite3ꓸSqlite3_vtab_cursor = go.modernc.org.sqlite.lib.sqlite3_package.Tsqlite3_vtab_cursorᴛ1;
global using sqlite3ꓸTi64 = long;
global using sqlite3ꓸTsqlite3 = go.modernc.org.sqlite.lib.sqlite3_package.Tsqlite3ᴛ1;
global using sqlite3ꓸTsqlite3_int64 = long;
global using sqlite3ꓸTsqlite3_uint64 = ulong;
global using sqlite3ꓸTsqlite_int64 = long;
global using typesꓸSize_t = ulong;
using context = go.context_package;
using driver = go.database.sql.driver_package;
using reflect = go.reflect_package;
using time = go.time_package;
using vtab = go.modernc.org.sqlite.vtab_package;
// </ImportedTypeAliases>

using go;
using static go.modernc.org.sqlite_package;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// For encountered type alias declarations, e.g., `type Table = map[string]int`,
// go2cs code converter will generate a `global using` statement for the alias in
// the converted source, e.g.: `global using Table = go.map<go.@string, nint>;`.
// Although scope of `global using` is available to all files in the project, all
// converted Go code for the project targets the same package, so `global using`
// statements will effectively have package level scope.

// Additionally, `GoTypeAlias` attributes will be generated here for exported type
// aliases. This allows the type alias to be imported and used from other packages
// when referenced.

// <ExportedTypeAliases>
[assembly: GoDynamicTypeLift("696e746572666163657b426567696e2829206572726f727d", "vtabBeginTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b436f6d6d69742829206572726f727d", "vtabCommitTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b44656c657465286f6c64526f77696420696e74363429206572726f723b20496e7365727428636f6c73205b5d6d6f6465726e632e6f72672f73716c6974652f767461622e56616c75652c20726f776964202a696e74363429206572726f723b20557064617465286f6c64526f77696420696e7436342c20636f6c73205b5d6d6f6465726e632e6f72672f73716c6974652f767461622e56616c75652c206e6577526f776964202a696e74363429206572726f727d", "vtabUpdateTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b52656c6561736528696e7429206572726f727d", "vtabReleaseTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b52656e616d6528737472696e6729206572726f727d", "vtabRenameTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b526f6c6c6261636b2829206572726f727d", "vtabRollbackTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b526f6c6c6261636b546f28696e7429206572726f727d", "vtabRollbackToTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b53617665706f696e7428696e7429206572726f727d", "vtabSavepointTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b53796e632829206572726f727d", "vtabSyncTrampoline_type")]
[assembly: GoDynamicTypeLift("696e746572666163657b556e7772617028292064617461626173652f73716c2f6472697665722e436f6e6e7d", "unwrapConn_type")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b737472696e675d75696e747074727d", "nativeModulesᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d2a6d6f6465726e632e6f72672f73716c6974652e676f437572736f727d", "vtabCursorsᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d2a6d6f6465726e632e6f72672f73716c6974652e676f4d6f64756c653b20696473206d6f6465726e632e6f72672f73716c6974652e696447656e3b206e616d65326964206d61705b6d6f6465726e632e6f72672f73716c6974652e6d6f64756c654b65795d75696e747074727d", "vtabModulesᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d2a6d6f6465726e632e6f72672f73716c6974652e676f5461626c657d", "vtabTablesᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d2a6d6f6465726e632e6f72672f73716c6974652e70636163686542696e64696e673b2067656e206d6f6465726e632e6f72672f73716c6974652e706361636865494447656e7d", "pcacheBindingsᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d66756e63286d6f6465726e632e6f72672f73716c6974652e53514c69746550726555706461746544617461297d", "xPreUpdateHandlersᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d66756e6328737472696e672c20737472696e672920696e743b20696473206d6f6465726e632e6f72672f73716c6974652e696447656e7d", "xCollationsᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d6d6f6465726e632e6f72672f73716c6974652e417574686f72697a6572466e7d", "xAuthorizersᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d6d6f6465726e632e6f72672f73716c6974652e436f6d6d6974486f6f6b466e7d", "xCommitHandlersᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d6d6f6465726e632e6f72672f73716c6974652e526f6c6c6261636b486f6f6b466e7d", "xRollbackHandlersᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d6d6f6465726e632e6f72672f73716c6974652e78416767726567617465436f6e74657874456e7472793b20696473206d6f6465726e632e6f72672f73716c6974652e696447656e7d", "xAggregateContextᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d6d6f6465726e632e6f72672f73716c6974652e78416767726567617465466163746f7279456e7472793b20696473206d6f6465726e632e6f72672f73716c6974652e696447656e7d", "xAggregateFactoriesᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6d752073796e632e52574d757465783b206d206d61705b75696e747074725d6d6f6465726e632e6f72672f73716c6974652e7846756e63456e7472793b20696473206d6f6465726e632e6f72672f73716c6974652e696447656e7d", "xFuncsᴛ1")]
[assembly: GoDynamicTypeLift("7374727563747b6f70656e476174652073796e632e52574d757465783b206f70656e65642073796e632f61746f6d69632e426f6f6c3b20636f6e6669674f6e63652073796e632e4f6e63653b20636f6e666967457272206572726f723b2072656769737465726564206d6f6465726e632e6f72672f73716c6974652e5061676543616368653b20634d6574686f64732075696e747074727d", "pcacheStateᴛ1")]
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
[assembly: GoImplement<Driver, go.database.sql.driver_package.Driver>(Pointer = true)]
[assembly: GoImplement<Driver, go.modernc.org.sqlite.vtab_package.ModuleRegisterer>(Pointer = true)]
[assembly: GoImplement<Error, error>(Pointer = true)]
[assembly: GoImplement<conn, AuthorizerRegisterer>(Pointer = true)]
[assembly: GoImplement<conn, DBStatus>(Pointer = true)]
[assembly: GoImplement<conn, ExecQuerierContext>(Pointer = true)]
[assembly: GoImplement<conn, FileControl>(Pointer = true)]
[assembly: GoImplement<conn, go.database.sql.driver_package.Conn>(Pointer = true)]
[assembly: GoImplement<conn, go.database.sql.driver_package.Execer>(Pointer = true)]
[assembly: GoImplement<conn, go.database.sql.driver_package.Queryer>(Pointer = true)]
[assembly: GoImplement<connector, go.database.sql.driver_package.Connector>(Pointer = true)]
[assembly: GoImplement<result, go.database.sql.driver_package.Result>(Pointer = true)]
[assembly: GoImplement<rows, go.database.sql.driver_package.Rows>(Pointer = true)]
[assembly: GoImplement<rows, go.database.sql.driver_package.RowsColumnTypeDatabaseTypeName>(Pointer = true)]
[assembly: GoImplement<rows, go.database.sql.driver_package.RowsColumnTypeLength>(Pointer = true)]
[assembly: GoImplement<rows, go.database.sql.driver_package.RowsColumnTypeNullable>(Pointer = true)]
[assembly: GoImplement<rows, go.database.sql.driver_package.RowsColumnTypePrecisionScale>(Pointer = true)]
[assembly: GoImplement<rows, go.database.sql.driver_package.RowsColumnTypeScanType>(Pointer = true)]
[assembly: GoImplement<stmt, go.database.sql.driver_package.Stmt>(Pointer = true)]
[assembly: GoImplement<tx, go.database.sql.driver_package.Tx>(Pointer = true)]
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(Driver))]
[assembly: GoFieldAccess(typeof(conn))]
[assembly: GoFieldAccess(typeof(go.modernc.org.sqlite.vtab_package.IndexInfo))]
[assembly: GoFieldAccess(typeof(goCursor))]
[assembly: GoFieldAccess(typeof(goModule))]
[assembly: GoFieldAccess(typeof(goTable))]
[assembly: GoFieldAccess(typeof(mutex))]
[assembly: GoFieldAccess(typeof(pcacheBinding))]
[assembly: GoFieldAccess(typeof(result))]
[assembly: GoFieldAccess(typeof(rows))]
[assembly: GoFieldAccess(typeof(sqlite3ꓸTsqlite3))]
[assembly: GoFieldAccess(typeof(stmt))]
[assembly: GoFieldAccess(typeof(strconv_package.NumError))]
[assembly: GoFieldAccess(typeof(time_package.Timer))]
[assembly: GoFieldAccess(typeof(udfCall))]
[assembly: GoFieldAccess(typeof(userDefinedFunction))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/authorizer.go", "authorizer.cs", "AEKKAqqUgoKCgoKClKaCgoKAkoKCgqSmgoKCpoKCgoKCpoKClJQ=", "177-182:1", "", "118=Invoke/1/5/2,Invoke/2/5/3,Invoke/3/5/4,Invoke/4/5/5")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/backup.go", "backup.cs", "ABM6goKCgoKUvIKCgoKUAAMaggACEIIAAhCClIKUgg==")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/busy.go", "busy.cs", "ABQwggABEqKCgqqCgpKugoKCgoKClIKUgoK4goKCgpSCgoKmgrSCgqQ=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/conn.go", "conn.cs", "ACuSAYKagoKCgoKCpoIAAxSigpSCgpSOgoCSvpSCtoKCgq6CgoKUggABEoKCroKCpoKCpgACHKKCppSCgpSogoK6goKUgrgAAhCCgoKUgoKmpoKClLrcgoiClKyygoKCpoKmgoKsgoKsooKCgqaCAAIagoKsooKsooKsgoKsgqyCggACMrKCgpSUgoKClISUgoK4goKUgoKCgpQABxCsgoKsgqyCgqyigqSCzKQABRaigoKCAAQQgoKCrIKCgoKCgqKCuIKCloKsgpSCpoKUAAcYooKCqIKCpoKCgoKmgoKCxraClILGgsaCgpSCxoLGgsakgsaCxoLGgsaC+oLWpIKmAAkWgoKCgpQAAhKCgqaChoKCgriCgpSCgqaCpqiEgoKCpqaCgoKCuIKqgoKMggACEIKmgrisgoKmrIKCgqaCgqasgoKmrIKCpqyCgqasgoKsgoKsgoKmAAIYspSCgqaCpoKmhqSCpILGAAUQopSUAAAQgoKUrIKSpgACFqKUgoKUgpSCuIKCpoKmgoK4goiCgoKUlKamgoKmpoKCuIKCAAMcooKClIKCgpSCzoIAAhiCgoKCgpSClIKChqaCpKTOgoKCpqaCAAMSooKCppSUgoKCgoKCgqamgoKUrIKCpqyCgqaqgqaCgp6ClAALGqKUggALGAARHoKUpqIACBKClAACFoKCkqamooKCppKCuKiCgoKmpoK+ooKk6oKCkKSClIKGlAACEqKCpoKCkKSCgoKmpgACFoKCkqamtoKCpoKCggACFISWqoKCpq6igpSCgqaCgoKUgoKCpoKCqIKCgpSCgqaUgoKCpoKClKqCgoKUgoKUqoKCgpSCgpSmsoKCpoKCpoKClJSCgoKCgpSCpqyCrIKCgpSmgoKUgpSAgoK2qIKCgqaCmIKCkqaogoKCpqiCgpKmqIKCkqYAAhCigoKmgoKmlKSkpKQ=", "115-124:1;194-199:1;398-402:1;502-505:1;543-552:1;844-847:1;919-929:1;1057-1059:1;1076-1078:1;1220-1222:1;1233-1237:1;1245-1247:1;1271-1271:1;1298-1298:1;1322-1324:1;1518-1520:1;1529-1531:1;1539-1541:1;1549-1551:1;1559-1561:1;1573-1575:1", "", "292=columnDeclType/1/1/2,Xsqlite3_column_database_name/1/1/3,GoString/1/3/3,Xsqlite3_column_table_name/1/1/4,GoString/2/3/4,Xsqlite3_column_origin_name/1/1/5,GoString/3/3/5;812=VaList/1/1/1;940=cFuncPointer/1/1/7;952=cFuncPointer/1/4/7,cFuncPointer/2/4/8,cFuncPointer/3/4/9,cFuncPointer/4/4/10;979=cFuncPointer/1/1/6", "", "276:54,277:9,399:48,400:9,675:53,676:9,737:50,738:9,851:53,852:13,867:53,868:13,997:52,998:13,1013:48,1014:9,1024:55,1025:13,1053:58,1054:9,1077:55,1078:9,1096:53,1097:13,1273:52,1274:13,1283:55,1284:13,1292:62,1293:13,1302:59,1303:13,1312:60,1313:13,1323:58,1324:13")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/connector.go", "connector.cs", "AA2cAYyCpgAGIIKCpqyagoKm")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/convert.go", "convert.cs", "ABIqmoSUlIKUgqSClIKkgpSCxpSClIKkgpSCpIKUgqSClILGlIKkgqSClIKkgpSCxpSClIKkgpSCpIKUgsiUlIKagtaCgIKC1oKAgoLWgoKUpIKmgqaCgpSCpoKmgoKUxKSmgoIAAhCUgoKUgqSCgoKClIKkgoKCgpSCpIKCgoKUgqSUgqSCyKaCgpSmgoKUgoKmgpSklIKUpKSkpKSmspSkpKSkpIKk")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/dbstatus.go", "dbstatus.cs", "ACKgAZSmgpSCgoKUgqY=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/driver.go", "driver.cs", "ABmQAe4AAbQDsoKCpoKCpoKCgqaCgoKmgoKCroKClAACFKKClIKaiIKCpqiIgr6KgoKmqoqCAAMQioKCpqqKgr6IgoKmqoiC", "299-301:1;359-361:1;385-387:1;414-416:1;441-443:1", "", "", "", "40:54,41:13,85:66,86:13,100:72,101:13,115:85,116:13,130:71,131:13")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/error.go", "error.cs", "AA8klpg=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/fcntl.go", "fcntl.cs", "ABI0lKKClIKCpqKClIKCpqKCgpSUgqY=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/fdatasync.go", "fdatasync.cs", "AAoYAAI8goKClIKCpqqC")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/fdatasync_unix.go", "fdatasync_unix.cs", "AAwmgoKk")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/mutex.go", "mutex.cs", "ABY0goKmgqaCpg==")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/nodmesg.go", "nodmesg.cs", "AAwY")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/ofd.go", "ofd.cs", "AAoaAAISAAJugoKClKSkpAAEEoI=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/ofd_unix.go", "ofd_unix.cs", "AAwogoKk")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/pagecache.go", "pagecache.cs", "ABYwAAIQACj+AoKugoKCggACTIKCpoKcgoKUgpSUggACEIKCgpSCuIKkgoKClJSCgoKClJSmgoKUqIKClK6CggADFoKCgoKCgoKCgoKCgoI=", "303-344:1;304-311:1.1", "", "128=VaList/1/1/2", "", "100:59,101:13")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/pagecache_trampolines.go", "pagecache_trampolines.cs", "ACCYAYIACBIABBaCgoKqgoKCgoKsgoKCgoIABRSCgoKCgoKCpoKmgoIABiSCAAIQAAEkgoKIlIKClMqqgoKClKiCgoKUAAImgoKClJSCkoKCgqaIgoKUgoKUlIqCgpSMgpSClIKCgpSCgoKCAAIUgoKClIKCgoKUgoKCgoKUgpSCgoKCroKCgpSCgoKClIKCkoKCgpSCgoKCnoKCgpSCgoKCgoKmroKCgpSCgoKUgoKCrIKCgpQ=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/pre_update_hook.go", "pre_update_hook.cs", "ABYeAAkMAAkMAAUUhIKCgoKClIKClNqCgoKCgoKUgoKC2oKCgoKCgpSCgoK8goKCgoKCgoKCAAwcgqiCpqKCgoKUlIKCgpSCgqaqsoKUqrKClMqCgoKUpoKCgpSUgpS0tIKUgoKClLS0tKaCgoKUgpQACBKmgoKClIKmpoKCgpSCpg==", "", "", "231=GoString/1/2/4,GoString/2/2/5")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/result.go", "result.cs", "AA0YsoKCpoKmqqKCpqiigqY=")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/rows.go", "rows.cs", "ACF2woKCgpSUgoKCuIKCpoKCgoKSlKKmrKKCgpSShIKUpr6CAAIWsoKmgoKCuIKUkqaCgoKmlIKCpoIAARCopKK0ogADEoS25viCgqa0goKmpIKClAADGIKCgpSCpuaCgqa0tLakpMzCgqaSgpQAAhCCAAIegoKCppSkpKSkpAAEEIIAAhSCrIKCgqaUpKSk1qSCpLakpKTOgoKU", "67-72:1;101-111:1;270-273:1", "", "", "", "46:43,47:9")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/rulimit.go", "rulimit.cs", "AAscgoKCgg==")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/sqlite.go", "sqlite.cs", "ACI8goKEhIKCgoKCgoKCgoIABRKCgq4ADCa6goKagoKUgpaUmIKClJK6goKClPymgoKCgoK4goKUprKCgqaCgqamAAIggoKClIKClIKClISUuIKmAAIWgoKClIKClIKUgoKUrIKClIKUAAIigoKClIKClIKClAACErKClIKUqIKkpKiCgoKmrqKCggACKoKCgsqCgoK4goKCuIKCgriCgoIAARCCuIKCgriCgoK4gIKCgpSkgIIADQyktoCCgoKUtoCCgoKUtoCCgoKmtoCCgoKmAAMSgoK+goK4goKakpKClIKmlIKCgoK4goK4goK4goK8goK4poKCgoIAGIQCiKiIgriqgpSClIKokoKmgoKClNwAF2KIqIiCAAMSioKCpqqKgpSCvIqClIIAAxiKgoKmpriClIKUgqiSgqakgqbcgoKCgpSClIKCgpSmlK6CpoKCgoKCgoKmpoKCgoKUgoKCAAcgAAQSgoKClJSCqqKClIKCAAIcgoKCgpSkgoKCgpSmxrS0tIKCgoKUpoKClMbYpoKUtLS0tLSCgoKUgrSCgoKUgoKUgpTEpgAKIgAKEAAKEAAKEAAWSoKCgoKCgoKmgqaCgqaCgoKCgoKUhIKCgqaCgoKUgoKClIKCpoKCgoKqAAAWpoKCgoKUgoKClIKCpoKClJqCgoKClIKCgqaCgoKmgoKCgoKUlIKCgqaCgoKCgpSUgoKCpoKCgoKClIKCppSCgoKmgoKCgoKUgoKmlIKCgoKUgoKClIKYgpSkpKYABCqygoKCpoKU7oKClKTE", "113-127:1;130-139:2;480-490:1;788-790:1;839-841:1;922-930:1;1381-1389:1", "", "", "", "562:62,563:13,589:75,590:13")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/stmt.go", "stmt.cs", "ABguopKClJiCgoKCqoKEgqyCgoK4rKKCgpSUgoKUroKoooKClKaigoKCgIKkxsiGgpSElIbMgoKUgoKUgoKCloKAyoKCqJTKgoKUgoKmgpTEpKyClIKUqKKCpoKkkoKCpoKCgqaCkMiCgqaUyoKClIKCpoKUxKamgpSGpoK2AAEYggACEIKmooKCgoCCpMbIhoKClIKCtoSUhs6ChIKClIKCuoKEgoKCqJaSgoKUggACFpKCgpSCqIKCgsqigoKUpoK2koKApIKCpoKCuIKCppSClJKUgqSCkpSCyqaCgpSSlJSmgpSGpoKClLaYgoKSpqiCgpKmAAIsgoKCpg==", "109-125:1;130-178:2;143-143:2.1;201-248:3;214-214:3.1;302-325:1;402-456:2;404-404:2.1;480-482:1;490-492:1", "", "124=Invoke/1/1/48;197=Invoke/1/1/47;381=Invoke/1/1/54", "", "109:48,110:9,136:66,137:25,212:66,213:25,296:49,297:9,384:59,385:17,464:59,465:13,474:60,475:13")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/strictpragma.go", "strictpragma.cs", "AA0eAAU4gqiCAAIihICCtoKCpoKotLS0tqqCgqSktLS0tMasgoKClIKClJSqgoKCpqqCgoKm")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/tx.go", "tx.cs", "ABUuopSCgqaCpgACFLKCggACEoamAAIQggACFLKCgqaSgriCgqaCgoKCgsqC", "88-92:1;102-106:2", "", "", "", "69:46,70:9,83:50,84:13")]
[assembly: GoPositionMap("modernc.org/sqlite@v1.62.0/vtab.go", "vtab.cs", "ABomggALEAAKLgAJEAAJEgADFgAWUoIAAiiigoK4gpSClIKUggACKKKCgoKmgpSCgpSCpqamgoKCgoKUgoKUgpSCgoKCmIKCgoKCgpSUgoKCgoKCgoKCgoKCgoKCgoKCgoKCgoKUqIKClJaClKaigoKUgoKCgpSCgpSClKyCgoKClIKCgoKUgoKUqJSCgoKUgoKCgpSCgpSUgoKCgqqCgoKClIKCgoKUgoKUqJSCgoKUgoKCgpSCgpSUgoKCgqyCgoKCgqaCloKCgoKCgoKClLS0tLS0tLS0tLS0tLS0tLS0AAcQqIKCgoKCgoLKqIKUgqaEgqqCgoKCgoKChJSCuoKClIKGgoKCpoKUgpSClIKUqoKCgoKCgoKClIKogoKCgoKCgoKUgqqCgoKCgqaCgqaCgoKUgoKUloKUgoKCgqqCgoKCgoKCgpSCqIKCgoKCpoKClIKCgoKEgoKCtpSogoKCgoKClIKUqIKCgoKCgpSogoKCgoKClIKEgoKCgpSUlICGgoKCgqaCpKiCgoKCgoKClIKCgpSCpoKCgqaCgoKClKaCgpSCgpSqgoKUgoKClIKClK6CgoKCgoKUgpTogoKCgoKUgoKCgqYACAiCgoKCgpSKgqiCgoKClIKClKyClISCgoKCloKUgpSEgoKUgoKUgpSogoKClICCgqSClOiCgoKCgpSCgoKm5oKCgoKClIKCgqbmgoKCgoKUgoKCpuaCgoKCgpSCgoKm5oKCgoKClIKCgqbmgoKCgoKUgoKCpuaCgoKCgpSCgoKm", "143-145:1;307-317:1;317-319:2;319-321:3;355-365:1;365-367:2;367-369:3", "", "", "", "106:64,107:13")]
// </GoSourcePositionMaps>

namespace go.modernc.org;

using static go.modernc.org.sqlite_package;
using context = go.context_package;
using driver = go.database.sql.driver_package;
using reflect = go.reflect_package;
using time = go.time_package;
using vtab = go.modernc.org.sqlite.vtab_package;
using ꓸꓸꓸany = variadic<any>;

[GoPackage("sqlite", ImportPath = "modernc.org/sqlite")]
public static partial class sqlite_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial interface unwrapConn_type {}
    internal partial interface vtabBeginTrampoline_type {}
    internal partial interface vtabCommitTrampoline_type {}
    internal partial interface vtabReleaseTrampoline_type {}
    internal partial interface vtabRenameTrampoline_type {}
    internal partial interface vtabRollbackToTrampoline_type {}
    internal partial interface vtabRollbackTrampoline_type {}
    internal partial interface vtabSavepointTrampoline_type {}
    internal partial interface vtabSyncTrampoline_type {}
    internal partial interface vtabUpdateTrampoline_type {}
    internal partial struct argFinder {}
    internal partial struct cBinding {}
    internal partial struct collation {}
    [GoBoxViews] internal partial struct conn {}
    internal partial struct connector {}
    internal partial struct goCursor {}
    internal partial struct goModule {}
    internal partial struct goTable {}
    internal partial struct idGen {}
    internal partial struct moduleKey {}
    [GoBoxViews] internal partial struct mutex {}
    [GoBoxViews] internal partial struct nativeModulesᴛ1 {}
    [GoBoxViews] internal partial struct pcacheBinding {}
    [GoBoxViews] internal partial struct pcacheBindingsᴛ1 {}
    internal partial struct pcacheEntry {}
    internal partial struct pcacheIDGen {}
    [GoBoxViews] internal partial struct pcacheStateᴛ1 {}
    internal partial struct result {}
    internal partial struct rows {}
    internal partial struct stmt {}
    internal partial struct tx {}
    [GoBoxViews] [GoMemberRecord("args", GoMemberFact.Descriptor, typeof(slice<go.database.sql.driver_package.Valueᴅ>))] internal partial struct udfCall {}
    internal partial struct userDefinedFunction {}
    [GoBoxViews] internal partial struct vtabCursorsᴛ1 {}
    [GoBoxViews] internal partial struct vtabModulesᴛ1 {}
    [GoBoxViews] internal partial struct vtabTablesᴛ1 {}
    internal partial struct xAggregateContextEntry {}
    [GoBoxViews] internal partial struct xAggregateContextᴛ1 {}
    [GoBoxViews] internal partial struct xAggregateFactoriesᴛ1 {}
    internal partial struct xAggregateFactoryEntry {}
    [GoBoxViews] internal partial struct xAuthorizersᴛ1 {}
    [GoBoxViews] internal partial struct xCollationsᴛ1 {}
    [GoBoxViews] internal partial struct xCommitHandlersᴛ1 {}
    [GoMemberRecord("fn", GoMemberFact.Descriptor, typeof(Func<ж<FunctionContext>, slice<go.database.sql.driver_package.Valueᴅ>, (go.database.sql.driver_package.Valueᴅ, error)>))] internal partial struct xFuncEntry {}
    [GoBoxViews] internal partial struct xFuncsᴛ1 {}
    [GoBoxViews] internal partial struct xPreUpdateHandlersᴛ1 {}
    [GoBoxViews] internal partial struct xRollbackHandlersᴛ1 {}
    public partial interface AggregateFunction {}
    public partial interface AuthorizerRegisterer {}
    public partial interface Cache {}
    public partial interface DBStatus {}
    public partial interface ExecQuerierContext {}
    public partial interface FileControl {}
    public partial interface HookRegisterer {}
    public partial interface Page {}
    public partial interface PageCache {}
    public partial struct AuthorizerActionCode {}
    public partial struct AuthorizerReturnCode {}
    public partial struct Backup {}
    public partial struct ColumnInfo {}
    public partial struct DBStatusOp {}
    [GoBoxViews] public partial struct Driver {}
    public partial struct Error {}
    public partial struct FetchMode {}
    public partial struct FunctionContext {}
    [GoMemberRecord("Scalar", GoMemberFact.Descriptor, typeof(Func<ж<FunctionContext>, slice<go.database.sql.driver_package.Valueᴅ>, (go.database.sql.driver_package.Valueᴅ, error)>))] public partial struct FunctionImpl {}
    public partial struct SQLitePreUpdateData {}
    // </TypeAccessibility>

    // This package initializes from ᴛᴛinit (package_init.cs). A program's entry point runs
    // it before main; with no Go main to do that (a library used from C#, a test host), this runs it.

    // <PackageInitializers>
    [GoInit] internal static void initᴛᴛpackage() => builtin.initLibrary(ᴛᴛinit);
    // </PackageInitializers>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸcontext() => builtin.initPackage(typeof(context_package));
    [GoInit] internal static void initᴛᴛimportꓸdatabaseꓸsql() => builtin.initPackage(typeof(database.sql_package));
    [GoInit] internal static void initᴛᴛimportꓸdatabaseꓸsqlꓸdriver() => builtin.initPackage(typeof(database.sql.driver_package));
    [GoInit] internal static void initᴛᴛimportꓸerrors() => builtin.initPackage(typeof(errors_package));
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸsysꓸunix() => builtin.initPackage(typeof(golang.org.x.sys.unix_package));
    [GoInit] internal static void initᴛᴛimportꓸio() => builtin.initPackage(typeof(io_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(go.math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸmodernc_orgꓸlibc() => builtin.initPackage(typeof(go.modernc.org.libc_package));
    [GoInit] internal static void initᴛᴛimportꓸmodernc_orgꓸlibcꓸsysꓸtypes() => builtin.initPackage(typeof(go.modernc.org.libc.sys.types_package));
    [GoInit] internal static void initᴛᴛimportꓸmodernc_orgꓸsqliteꓸlib() => builtin.initPackage(typeof(go.modernc.org.sqlite.lib.sqlite3_package));
    [GoInit] internal static void initᴛᴛimportꓸmodernc_orgꓸsqliteꓸvtab() => builtin.initPackage(typeof(go.modernc.org.sqlite.vtab_package));
    [GoInit] internal static void initᴛᴛimportꓸnetꓸurl() => builtin.initPackage(typeof(net.url_package));
    [GoInit] internal static void initᴛᴛimportꓸreflect() => builtin.initPackage(typeof(reflect_package));
    [GoInit] internal static void initᴛᴛimportꓸruntime() => builtin.initPackage(typeof(runtime_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    [GoInit] internal static void initᴛᴛimportꓸstrconv() => builtin.initPackage(typeof(strconv_package));
    [GoInit] internal static void initᴛᴛimportꓸstrings() => builtin.initPackage(typeof(strings_package));
    [GoInit] internal static void initᴛᴛimportꓸsync() => builtin.initPackage(typeof(sync_package));
    [GoInit] internal static void initᴛᴛimportꓸsyncꓸatomic() => builtin.initPackage(typeof(go.sync.atomic_package));
    [GoInit] internal static void initᴛᴛimportꓸtime() => builtin.initPackage(typeof(time_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(sqlite_package.Backup)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛBackup;
[GoMethodHost(typeof(sqlite_package.Driver)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛDriver;
[GoMethodHost(typeof(sqlite_package.Error)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛError;
[GoMethodHost(typeof(sqlite_package.SQLitePreUpdateData)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛSQLitePreUpdateData;
[GoMethodHost(typeof(sqlite_package.argFinder)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛargFinder;
[GoMethodHost(typeof(sqlite_package.conn)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛconn;
[GoMethodHost(typeof(sqlite_package.connector)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛconnector;
[GoMethodHost(typeof(sqlite_package.idGen)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛidGen;
[GoMethodHost(typeof(sqlite_package.mutex)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛmutex;
[GoMethodHost(typeof(sqlite_package.pcacheIDGen)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛpcacheIDGen;
[GoMethodHost(typeof(sqlite_package.result)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛresult;
[GoMethodHost(typeof(sqlite_package.rows)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛrows;
[GoMethodHost(typeof(sqlite_package.stmt)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛstmt;
[GoMethodHost(typeof(sqlite_package.tx)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class sqliteᴛtx;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class sqliteᴛBackup {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (bool, error) Step(this ref Backup b, int32 n) => sqlite_package.Step⁔(ref b, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Finish(this ref Backup b) => sqlite_package.Finish⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Remaining(this ref Backup b) => sqlite_package.Remaining⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint PageCount(this ref Backup b) => sqlite_package.PageCount⁔(ref b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Conn, error) Commit(this ref Backup b) => sqlite_package.Commit⁔(ref b);
}
partial class sqliteᴛDriver {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (driver.Conn conn, error err) Open(this ж<Driver> Ꮡd, @string name) => sqlite_package.Open⁔(Ꮡd, name);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void RegisterConnectionHook(this ж<Driver> Ꮡd, ConnectionHookFn fn) => sqlite_package.RegisterConnectionHook⁔(Ꮡd, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ RegisterFunction(this ж<Driver> Ꮡd, @string zFuncName, ж<FunctionImpl> Ꮡimpl) => sqlite_package.RegisterFunction⁔(Ꮡd, zFuncName, Ꮡimpl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void MustRegisterFunction(this ж<Driver> Ꮡd, @string zFuncName, ж<FunctionImpl> Ꮡimpl) => sqlite_package.MustRegisterFunction⁔(Ꮡd, zFuncName, Ꮡimpl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ RegisterScalarFunction(this ж<Driver> Ꮡd, @string zFuncName, int32 nArg, Func<ж<FunctionContext>, slice<driverꓸValue>, (driverꓸValue, error)> xFunc) => sqlite_package.RegisterScalarFunction⁔(Ꮡd, zFuncName, nArg, xFunc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void MustRegisterScalarFunction(this ж<Driver> Ꮡd, @string zFuncName, int32 nArg, Func<ж<FunctionContext>, slice<driverꓸValue>, (driverꓸValue, error)> xFunc) => sqlite_package.MustRegisterScalarFunction⁔(Ꮡd, zFuncName, nArg, xFunc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ RegisterDeterministicScalarFunction(this ж<Driver> Ꮡd, @string zFuncName, int32 nArg, Func<ж<FunctionContext>, slice<driverꓸValue>, (driverꓸValue, error)> xFunc) => sqlite_package.RegisterDeterministicScalarFunction⁔(Ꮡd, zFuncName, nArg, xFunc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void MustRegisterDeterministicScalarFunction(this ж<Driver> Ꮡd, @string zFuncName, int32 nArg, Func<ж<FunctionContext>, slice<driverꓸValue>, (driverꓸValue, error)> xFunc) => sqlite_package.MustRegisterDeterministicScalarFunction⁔(Ꮡd, zFuncName, nArg, xFunc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ RegisterCollationUtf8(this ж<Driver> Ꮡd, @string zName, Func<@string, @string, nint> impl) => sqlite_package.RegisterCollationUtf8⁔(Ꮡd, zName, impl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void MustRegisterCollationUtf8(this ж<Driver> Ꮡd, @string zName, Func<@string, @string, nint> impl) => sqlite_package.MustRegisterCollationUtf8⁔(Ꮡd, zName, impl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error registerCollation(this ж<Driver> Ꮡd, @string zName, Func<@string, @string, nint> impl, int32 enc) => sqlite_package.registerCollation⁔(Ꮡd, zName, impl, enc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error registerFunction(this ж<Driver> Ꮡd, @string zFuncName, ж<FunctionImpl> Ꮡimpl) => sqlite_package.registerFunction⁔(Ꮡd, zFuncName, Ꮡimpl);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ RegisterModule(this ж<Driver> Ꮡd, @string name, vtab.Module m) => sqlite_package.RegisterModule⁔(Ꮡd, name, m);
}
partial class sqliteᴛError {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string Error(this ref Error e) => sqlite_package.Error⁔(ref e);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Code(this ref Error e) => sqlite_package.Code⁔(ref e);
}
partial class sqliteᴛSQLitePreUpdateData {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Depth(this ref SQLitePreUpdateData d) => sqlite_package.Depth⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Count(this ref SQLitePreUpdateData d) => sqlite_package.Count⁔(ref d);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error row(this ж<SQLitePreUpdateData> Ꮡd, slice<any> dest, bool @new) => sqlite_package.row⁔(Ꮡd, dest, @new);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error Old(this ж<SQLitePreUpdateData> Ꮡd, params ꓸꓸꓸany destʗp) => sqlite_package.Old⁔(Ꮡd, destʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error New(this ж<SQLitePreUpdateData> Ꮡd, params ꓸꓸꓸany destʗp) => sqlite_package.New⁔(Ꮡd, destʗp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, error) value(this ref SQLitePreUpdateData d, uintptr ppValue, nint i, bool @new) => sqlite_package.value⁔(ref d, ppValue, i, @new);
}
partial class sqliteᴛargFinder {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.NamedValue, bool) find(this ref argFinder f, @string name, nint i) => sqlite_package.find⁔(ref f, name, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, bool) nameIndex(this ref argFinder f, @string name) => sqlite_package.nameIndex⁔(ref f, name);
}
partial class sqliteᴛconn {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error RegisterAuthorizer(this ref conn c, AuthorizerFn fn) => sqlite_package.RegisterAuthorizer⁔(ref c, fn);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ensureBusyHandler(this ж<conn> Ꮡc) => sqlite_package.ensureBusyHandler⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, bool, nint) parseTime(this ж<conn> Ꮡc, @string s, nint hintIdx) => sqlite_package.parseTime⁔(Ꮡc, s, hintIdx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (any, bool) parseTimeString(this ref conn c, @string s0, nint x) => sqlite_package.parseTimeString⁔(ref c, s0, x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static time.Time applyTimezone(this ref conn c, time.Time t) => sqlite_package.applyTimezone⁔(ref c, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string formatTime(this ref conn c, time.Time t) => sqlite_package.formatTime⁔(ref c, t);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> v, error err) columnBlob(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnBlob⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error err) columnBytes(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnBytes⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string v, error err) columnText(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnText⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (float64 v, error err) columnDouble(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnDouble⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64 v, error err) columnInt64(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnInt64⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error err) columnType(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnType⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string columnDeclType(this ref conn c, uintptr pstmt, nint iCol) => sqlite_package.columnDeclType⁔(ref c, pstmt, iCol);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) columnName(this ref conn c, uintptr pstmt, nint n) => sqlite_package.columnName⁔(ref c, pstmt, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<ColumnInfo>, error err) ColumnInfo(this ж<conn> Ꮡc, @string query) => sqlite_package.ColumnInfo⁔(Ꮡc, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error err) columnCount(this ref conn c, uintptr pstmt) => sqlite_package.columnCount⁔(ref c, pstmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64 v, error) lastInsertRowID(this ref conn c) => sqlite_package.lastInsertRowID⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) changes(this ref conn c) => sqlite_package.changes⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) step(this ж<conn> Ꮡc, uintptr pstmt) => sqlite_package.step⁔(Ꮡc, pstmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error retry(this ж<conn> Ꮡc, uintptr pstmt) => sqlite_package.retry⁔(Ꮡc, pstmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<cBinding> allocs, error err) bind(this ж<conn> Ꮡc, uintptr pstmt, nint n, slice<driver.NamedValue> args) => sqlite_package.bind⁔(Ꮡc, pstmt, n, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) bindNull(this ref conn c, uintptr pstmt, nint idx1) => sqlite_package.bindNull⁔(ref c, pstmt, idx1);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) bindText(this ref conn c, uintptr pstmt, nint idx1, @string value) => sqlite_package.bindText⁔(ref c, pstmt, idx1, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ bindInt(this ref conn c, uintptr pstmt, nint idx1, nint value) => sqlite_package.bindInt⁔(ref c, pstmt, idx1, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ bindDouble(this ref conn c, uintptr pstmt, nint idx1, float64 value) => sqlite_package.bindDouble⁔(ref c, pstmt, idx1, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ bindInt64(this ref conn c, uintptr pstmt, nint idx1, int64 value) => sqlite_package.bindInt64⁔(ref c, pstmt, idx1, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (@string, error) bindParameterName(this ref conn c, uintptr pstmt, nint i) => sqlite_package.bindParameterName⁔(ref c, pstmt, i);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error err) bindParameterCount(this ref conn c, uintptr pstmt) => sqlite_package.bindParameterCount⁔(ref c, pstmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error finalize(this ref conn c, uintptr pstmt) => sqlite_package.finalize⁔(ref c, pstmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr pstmt, error err) prepareV2(this ж<conn> Ꮡc, ж<uintptr> ᏑzSQL) => sqlite_package.prepareV2⁔(Ꮡc, ᏑzSQL);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ interrupt(this ж<conn> Ꮡc, uintptr pdb) => sqlite_package.interrupt⁔(Ꮡc, pdb);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error extendedResultCodes(this ref conn c, bool on) => sqlite_package.extendedResultCodes⁔(ref c, on);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) openV2(this ж<conn> Ꮡc, @string name, @string vfsName, int32 flags) => sqlite_package.openV2⁔(Ꮡc, name, vfsName, flags);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) malloc(this ref conn c, nint n) => sqlite_package.malloc⁔(ref c, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void free(this ref conn c, uintptr p) => sqlite_package.free⁔(ref c, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void freeAllocs(this ref conn c, slice<cBinding> allocs) => sqlite_package.freeAllocs⁔(ref c, allocs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static int32 dbConfigBool(this ж<conn> Ꮡc, int32 op, bool onoff) => sqlite_package.dbConfigBool⁔(Ꮡc, op, onoff);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error errstr(this ref conn c, int32 rc) => sqlite_package.errstr⁔(ref c, rc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Tx dt, error err) Begin(this ж<conn> Ꮡc) => sqlite_package.Begin⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Tx t, error err) begin(this ж<conn> Ꮡc, context.Context ctx, driver.TxOptions opts) => sqlite_package.begin⁔(Ꮡc, ctx, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Close(this ж<conn> Ꮡc) => sqlite_package.Close⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error closeV2(this ref conn c, uintptr db) => sqlite_package.closeV2⁔(ref c, db);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error ResetSession(this ref conn c, context.Context ctx) => sqlite_package.ResetSession⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool IsValid(this ref conn c) => sqlite_package.IsValid⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool usable(this ref conn c) => sqlite_package.usable⁔(ref c);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error createFunctionInternal(this ref conn c, ж<userDefinedFunction> Ꮡfun) => sqlite_package.createFunctionInternal⁔(ref c, Ꮡfun);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error createCollationInternal(this ref conn c, ж<collation> Ꮡcoll) => sqlite_package.createCollationInternal⁔(ref c, Ꮡcoll);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result dr, error err) Exec(this ж<conn> Ꮡc, @string query, slice<driverꓸValue> args) => sqlite_package.Exec⁔(Ꮡc, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result r, error err) exec(this ж<conn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite_package.exec⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Stmt ds, error err) Prepare(this ж<conn> Ꮡc, @string query) => sqlite_package.Prepare⁔(Ꮡc, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Stmt s, error err) prepare(this ж<conn> Ꮡc, context.Context ctx, @string query) => sqlite_package.prepare⁔(Ꮡc, ctx, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<stmt>, error) newStmtContext(this ж<conn> Ꮡc, context.Context ctx, @string query) => sqlite_package.newStmtContext⁔(Ꮡc, ctx, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error withWaitCtx(this ж<conn> Ꮡc, context.Context ctx, Func<error> f) => sqlite_package.withWaitCtx⁔(Ꮡc, ctx, f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows dr, error err) Query(this ж<conn> Ꮡc, @string query, slice<driverꓸValue> args) => sqlite_package.Query⁔(Ꮡc, query, args);
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (driver.Rows r, error err) query(this ж<conn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite_package.query⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (slice<byte> v, error err) Serialize(this ж<conn> Ꮡc) => sqlite_package.Serialize⁔(Ꮡc);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Deserialize(this ref conn c, slice<byte> buf) => sqlite_package.Deserialize⁔(ref c, buf);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Backup>, error) NewBackup(this ж<conn> Ꮡc, @string dstUri) => sqlite_package.NewBackup⁔(Ꮡc, dstUri);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Backup>, error) NewRestore(this ж<conn> Ꮡc, @string srcUri) => sqlite_package.NewRestore⁔(Ꮡc, srcUri);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (ж<Backup>, error finalErr) backup(this ж<conn> Ꮡc, ж<conn> ᏑremoteConn, bool restore) => sqlite_package.backup⁔(Ꮡc, ᏑremoteConn, restore);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint limit(this ref conn c, nint id, nint newVal) => sqlite_package.limit⁔(ref c, id, newVal);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) bindBlob(this ref conn c, uintptr pstmt, nint idx1, slice<byte> value) => sqlite_package.bindBlob⁔(ref c, pstmt, idx1, value);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Ping(this ж<conn> Ꮡc, context.Context ctx) => sqlite_package.Ping⁔(Ꮡc, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Tx dt, error err) BeginTx(this ж<conn> Ꮡc, context.Context ctx, driver.TxOptions opts) => sqlite_package.BeginTx⁔(Ꮡc, ctx, opts);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Stmt ds, error err) PrepareContext(this ж<conn> Ꮡc, context.Context ctx, @string query) => sqlite_package.PrepareContext⁔(Ꮡc, ctx, query);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result dr, error err) ExecContext(this ж<conn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite_package.ExecContext⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows dr, error err) QueryContext(this ж<conn> Ꮡc, context.Context ctx, @string query, slice<driver.NamedValue> args) => sqlite_package.QueryContext⁔(Ꮡc, ctx, query, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool, error) IsReadOnly(this ж<conn> Ꮡc, @string schema) => sqlite_package.IsReadOnly⁔(Ꮡc, schema);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint current, nint high, error err) Status(this ж<conn> Ꮡc, DBStatusOp op, bool reset) => sqlite_package.Status⁔(Ꮡc, op, reset);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, error) FileControlPersistWAL(this ж<conn> Ꮡc, @string dbName, nint mode) => sqlite_package.FileControlPersistWAL⁔(Ꮡc, dbName, mode);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uint32, error) FileControlDataVersion(this ж<conn> Ꮡc, @string dbName) => sqlite_package.FileControlDataVersion⁔(Ꮡc, dbName);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error fileControl(this ж<conn> Ꮡc, @string dbName, nint op, uintptr pArg) => sqlite_package.fileControl⁔(Ꮡc, dbName, op, pArg);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RegisterPreUpdateHook(this ref conn c, PreUpdateHookFn callback) => sqlite_package.RegisterPreUpdateHook⁔(ref c, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RegisterCommitHook(this ref conn c, CommitHookFn callback) => sqlite_package.RegisterCommitHook⁔(ref c, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void RegisterRollbackHook(this ref conn c, RollbackHookFn callback) => sqlite_package.RegisterRollbackHook⁔(ref c, callback);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error reset(this ref conn c, uintptr pstmt) => sqlite_package.reset⁔(ref c, pstmt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error clearBindings(this ref conn c, uintptr pstmt, slice<cBinding> allocs) => sqlite_package.clearBindings⁔(ref c, pstmt, allocs);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error registerModules(this ж<conn> Ꮡc, ж<Driver> Ꮡd) => sqlite_package.registerModules⁔(Ꮡc, Ꮡd);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error registerSingleModule(this ж<conn> Ꮡc, ж<Driver> Ꮡowner, @string name, vtab.Module m) => sqlite_package.registerSingleModule⁔(Ꮡc, Ꮡowner, name, m);
}
partial class sqliteᴛconnector {
    [MethodImpl(MethodImplOptions.NoInlining), StackTraceHidden, DebuggerStepThrough, global::System.Security.DynamicSecurityMethod] internal static (driver.Conn, error) Connect(this ref connector c, context.Context ctx) => sqlite_package.Connect⁔(ref c, ctx);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static driver.Driver Driver(this ref connector c) => sqlite_package.Driver⁔(ref c);
}
partial class sqliteᴛidGen {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uintptr next(this ref idGen gen) => sqlite_package.next⁔(ref gen);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reclaim(this ref idGen gen, uintptr id) => sqlite_package.reclaim⁔(ref gen, id);
}
partial class sqliteᴛmutex {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool wake(this ж<mutex> Ꮡm) => sqlite_package.wake⁔(Ꮡm);
}
partial class sqliteᴛpcacheIDGen {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uintptr next(this ref pcacheIDGen g) => sqlite_package.next⁔(ref g);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void reclaim(this ref pcacheIDGen g, uintptr id) => sqlite_package.reclaim⁔(ref g, id);
}
partial class sqliteᴛresult {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64, error) LastInsertId(this ж<result> Ꮡr) => sqlite_package.LastInsertId⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64, error) RowsAffected(this ж<result> Ꮡr) => sqlite_package.RowsAffected⁔(Ꮡr);
}
partial class sqliteᴛrows {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Close(this ж<rows> Ꮡr) => sqlite_package.Close⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static slice<@string> /*c*/ Columns(this ref rows r) => sqlite_package.Columns⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Next(this ж<rows> Ꮡr, slice<driverꓸValue> dest) => sqlite_package.Next⁔(Ꮡr, dest);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint rc, error err) step(this ж<rows> Ꮡr) => sqlite_package.step⁔(Ꮡr);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string ColumnTypeDatabaseTypeName(this ref rows r, nint index) => sqlite_package.ColumnTypeDatabaseTypeName⁔(ref r, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64 length, bool ok) ColumnTypeLength(this ref rows r, nint index) => sqlite_package.ColumnTypeLength⁔(ref r, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (bool nullable, bool ok) ColumnTypeNullable(this ref rows r, nint index) => sqlite_package.ColumnTypeNullable⁔(ref r, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (int64 precision, int64 scale, bool ok) ColumnTypePrecisionScale(this ref rows r, nint index) => sqlite_package.ColumnTypePrecisionScale⁔(ref r, index);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static reflect.Type ColumnTypeScanType(this ref rows r, nint index) => sqlite_package.ColumnTypeScanType⁔(ref r, index);
}
partial class sqliteᴛstmt {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Close(this ref stmt s) => sqlite_package.Close⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result, error) Exec(this ж<stmt> Ꮡs, slice<driverꓸValue> args) => sqlite_package.Exec⁔(Ꮡs, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result r, error err) exec(this ж<stmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite_package.exec⁔(Ꮡs, ctx, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint /*n*/ NumInput(this ref stmt s) => sqlite_package.NumInput⁔(ref s);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows, error) Query(this ж<stmt> Ꮡs, slice<driverꓸValue> args) => sqlite_package.Query⁔(Ꮡs, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows r, error err) query(this ж<stmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite_package.query⁔(Ꮡs, ctx, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Result dr, error err) ExecContext(this ж<stmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite_package.ExecContext⁔(Ꮡs, ctx, args);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (driver.Rows dr, error err) QueryContext(this ж<stmt> Ꮡs, context.Context ctx, slice<driver.NamedValue> args) => sqlite_package.QueryContext⁔(Ꮡs, ctx, args);
}
partial class sqliteᴛtx {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Commit(this ж<tx> Ꮡt) => sqlite_package.Commit⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ Rollback(this ж<tx> Ꮡt) => sqlite_package.Rollback⁔(Ꮡt);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error /*err*/ exec(this ж<tx> Ꮡt, context.Context ctx, @string sql) => sqlite_package.exec⁔(Ꮡt, ctx, sql);
}
// </MethodForwarders>
