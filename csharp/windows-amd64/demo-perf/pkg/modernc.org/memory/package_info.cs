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
global using windowsꓸErrno = go.syscall_package.Errno;
// </ImportedTypeAliases>

using go;
using static go.modernc.org.memory_package;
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
// </ExportedTypeAliases>

// As types are cast to interfaces in Go source code, the go2cs code converter
// will generate an assembly level `GoImplement` attribute for each unique cast.
// This allows the interface to be implemented in the C# source code using source
// code generation (see go2cs-gen). Resolving each duck-typed cast at compile time
// this way is what keeps startup free of reflection.

// <InterfaceImplementations>
// </InterfaceImplementations>

// <ImplicitConversions>
// </ImplicitConversions>

// The struct types whose fields this package reaches through a pointer, as Go spells it, `p.f`:
// go2cs-gen emits a field property on the pointer for each of their fields.
[assembly: GoFieldAccess(typeof(node))]
[assembly: GoFieldAccess(typeof(page))]

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("modernc.org/memory@v1.12.1/decommit_windows.go", "decommit_windows.cs", "AAw4goKmroKCpoKCpg==")]
[assembly: GoPositionMap("modernc.org/memory@v1.12.1/memory.go", "memory.cs", "ABesAYKCugAbTJiCgoK6gAADHoKUpKQABhCCgoKCgoKCpqaCgoKCgoIAAhCCgoKCgoKUpoLMgoIAAhKogoKCgpSClIKCpoKCgoKmgqaCgpSCgoKmgoKmgoKCgoKUroKCgoKmggAEEoKClIKCgoIAAhqCgpSCgpSCuoKCgqaClIKClKqigoKmgqaClIKCgqaCgoCCpIKCgqaCgoKClIKCxrSCAAUQgoKCpqiigoKmgqaClIKmgpSCgoKCpqaCgriCgoKClKaCgoKClIKsgoKCppSkpoKCpoKmgpSCvIKCgqaCpqaCgoKmqKKCgqasooKCpoKqgoKmAAIUooKCpgACGqKCgpSCpgACFKKCgqaCgoKmgoKCpoKCgriCgoKelqKCgqaqlqKCgqasooKCpqw=", "341-343:1;359-361:1;421-423:1;479-481:1;511-513:1;611-613:1", "", "", "", "224:66,225:13,242:64,243:13,309:66,310:13,364:67,365:13,395:57,396:13,475:57,476:13")]
[assembly: GoPositionMap("modernc.org/memory@v1.12.1/mmap_windows.go", "mmap_windows.cs", "ABpEkoKSkpiCgoKClKaCgoKm")]
// </GoSourcePositionMaps>

namespace go.modernc.org;

using static go.modernc.org.memory_package;

[GoPackage("memory", ImportPath = "modernc.org/memory")]
public static partial class memory_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct node {}
    internal partial struct page {}
    internal partial struct rawmem {}
    [GoValueClone("cap", "lists", "pages")] public partial struct Allocator {}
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
    [GoInit] internal static void initᴛᴛimportꓸfmt() => builtin.initPackage(typeof(fmt_package));
    [GoInit] internal static void initᴛᴛimportꓸgolang_orgꓸxꓸsysꓸwindows() => builtin.initPackage(typeof(golang.org.x.sys.windows_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbits() => builtin.initPackage(typeof(math.bits_package));
    [GoInit] internal static void initᴛᴛimportꓸos() => builtin.initPackage(typeof(os_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(memory_package.Allocator)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class memoryᴛAllocator;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class memoryᴛAllocator {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint maxFreedSize(this ref Allocator a) => memory_package.maxFreedSize⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void addLive(this ref Allocator a, nint n) => memory_package.addLive⁔(ref a, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool canRetain(this ref Allocator a, nint size) => memory_package.canRetain⁔(ref a, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) mmap(this ref Allocator a, nint size) => memory_package.mmap⁔(ref a, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static uintptr reg(this ref Allocator a, uintptr p, nint size) => memory_package.reg⁔(ref a, p, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) newPage(this ref Allocator a, nint size) => memory_package.newPage⁔(ref a, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (uintptr, error) newSharedPage(this ref Allocator a, nuint log) => memory_package.newSharedPage⁔(ref a, log);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error unmap(this ref Allocator a, uintptr p) => memory_package.unmap⁔(ref a, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static error release(this ref Allocator a, uintptr p) => memory_package.release⁔(ref a, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void retain(this ref Allocator a, uintptr p, nint size) => memory_package.retain⁔(ref a, p, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uintptr r, error err) UintptrCalloc(this ж<Allocator> Ꮡa, nint size) => memory_package.UintptrCalloc⁔(Ꮡa, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ UintptrFree(this ж<Allocator> Ꮡa, uintptr p) => memory_package.UintptrFree⁔(Ꮡa, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uintptr r, error err) UintptrMalloc(this ж<Allocator> Ꮡa, nint size) => memory_package.UintptrMalloc⁔(Ꮡa, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (uintptr r, error err) UintptrRealloc(this ж<Allocator> Ꮡa, uintptr p, nint size) => memory_package.UintptrRealloc⁔(Ꮡa, p, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> r, error err) Calloc(this ж<Allocator> Ꮡa, nint size) => memory_package.Calloc⁔(Ꮡa, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Close(this ref Allocator a) => memory_package.Close⁔(ref a);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Free(this ж<Allocator> Ꮡa, slice<byte> b) => memory_package.Free⁔(Ꮡa, b);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> r, error err) Malloc(this ж<Allocator> Ꮡa, nint size) => memory_package.Malloc⁔(Ꮡa, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (slice<byte> r, error err) Realloc(this ж<Allocator> Ꮡa, slice<byte> b, nint size) => memory_package.Realloc⁔(Ꮡa, b, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ Trim(this ж<Allocator> Ꮡa) => memory_package.Trim⁔(Ꮡa);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (unsafe_package.Pointer r, error err) UnsafeCalloc(this ж<Allocator> Ꮡa, nint size) => memory_package.UnsafeCalloc⁔(Ꮡa, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static error /*err*/ UnsafeFree(this ж<Allocator> Ꮡa, unsafe_package.Pointer p) => memory_package.UnsafeFree⁔(Ꮡa, p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (unsafe_package.Pointer r, error err) UnsafeMalloc(this ж<Allocator> Ꮡa, nint size) => memory_package.UnsafeMalloc⁔(Ꮡa, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (unsafe_package.Pointer r, error err) UnsafeRealloc(this ж<Allocator> Ꮡa, unsafe_package.Pointer p, nint size) => memory_package.UnsafeRealloc⁔(Ꮡa, p, size);
}
// </MethodForwarders>
