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
using big = go.math.big_package;
// </ImportedTypeAliases>

using go;
using static go.github.com.remyoudompheng.bigfft_package;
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
[assembly: GoTypeAlias("Word", "go.math.big_package.Word")]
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

// Go source positions are recorded here, one `GoPositionMap` attribute per converted
// source file in this compilation, so that `runtime.Caller` and the tracebacks built on it
// can name the GO file and line a frame was converted from rather than the emitted C# one.
// Each record carries the Go file's identity and an encoded C#-line to Go-line table
// TOGETHER: a frame either has a record and reports a position that exists in the Go tree,
// or has none - golib, the BCL and hand-written conversions - and reports its own C# position.

// <GoSourcePositionMaps>
[assembly: GoPositionMap("github.com/remyoudompheng/bigfft@v0.0.0-20230129092748-24d4a6f8daec/arith_decl.go", "arith_decl.cs", "AA4elpaWlpaW")]
[assembly: GoPositionMap("github.com/remyoudompheng/bigfft@v0.0.0-20230129092748-24d4a6f8daec/fermat.go", "fermat.cs", "AAkclIKCgoKUgoKCloKCgpaCgpS6goKUhIKClIKCgqakgoKCmoKCgpSmgpaCgpaCgoKUloKsgoKCgpSCgoKCgqiCgpSCgqiCgpSCgoSCgpSUgqaCgpSCgoKClKKCgoKChIKClJSWgpyCgpSCgpSCgpqCgoKClIKuhIKUgoI=")]
[assembly: GoPositionMap("github.com/remyoudompheng/bigfft@v0.0.0-20230129092748-24d4a6f8daec/fft.go", "fft.cs", "AAwggoKCAAQasoKCgpSmsoKCgoKClKyCgoKCgqoABRKygoKCgoKCqoIAAhCGgoKClIIACB6CgoKCgoKCgpSClKiCgoKUgoKCgoKCgpSUlIKmgoKCpqqolKKCgoIACBqCgoKEgoKCgoKUlIKqgqaCgoKUhIKCgoKClKyCgoKWjIKCgoKCgoKUgrqCgoKUgqyCgoKWgoKClJaCgoKCgpSsgoKCnKKCgoKogpSUgqSCggACEoKEgpyCgoKmqLKCgoKCgoKCgpQ=", "311-353:1")]
[assembly: GoPositionMap("github.com/remyoudompheng/bigfft@v0.0.0-20230129092748-24d4a6f8daec/scan.go", "scan.cs", "AAcWgoKCggAGEIKClIKClqaCgoKCgpSUlJSmgoKClISEhII=")]
// </GoSourcePositionMaps>

namespace go.github.com.remyoudompheng;

using static go.github.com.remyoudompheng.bigfft_package;
using big = go.math.big_package;

[GoPackage("bigfft", ImportPath = "github.com/remyoudompheng/bigfft")]
public static partial class bigfft_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct fermat {}
    internal partial struct nat {}
    internal partial struct polValues {}
    internal partial struct poly {}
    internal partial struct scanner {}
    // </TypeAccessibility>

    // Go initializes an imported package before the importing package, for every import
    // form - not only the blank one. .NET would never load an assembly nothing has touched
    // yet, so each import that initializes anything is forced below: once per assembly, and
    // ahead of this package's own `init` functions, which this file being the first compile
    // item of the project guarantees.

    // <ImportInitializers>
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(math.big_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(bigfft_package.fermat)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bigfftᴛfermat;
[GoMethodHost(typeof(bigfft_package.nat)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bigfftᴛnat;
[GoMethodHost(typeof(bigfft_package.polValues)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bigfftᴛpolValues;
[GoMethodHost(typeof(bigfft_package.poly)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bigfftᴛpoly;
[GoMethodHost(typeof(bigfft_package.scanner)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class bigfftᴛscanner;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class bigfftᴛfermat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this fermat n) => bigfft_package.String⁔(n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void norm(this fermat z) => bigfft_package.norm⁔(z);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void Shift(this fermat z, fermat x, nint k) => bigfft_package.Shift⁔(z, x, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void ShiftHalf(this fermat z, fermat x, nint k, fermat tmp) => bigfft_package.ShiftHalf⁔(z, x, k, tmp);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fermat Add(this fermat z, fermat x, fermat y) => bigfft_package.Add⁔(z, x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fermat Sub(this fermat z, fermat x, fermat y) => bigfft_package.Sub⁔(z, x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static fermat Mul(this fermat z, fermat x, fermat y) => bigfft_package.Mul⁔(z, x, y);
}
partial class bigfftᴛnat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static @string String(this nat n) => bigfft_package.String⁔(n);
}
partial class bigfftᴛpolValues {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static poly InvTransform(this ref polValues v) => bigfft_package.InvTransform⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static poly InvNTransform(this ref polValues v) => bigfft_package.InvNTransform⁔(ref v);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static polValues /*r*/ Mul(this ref polValues p, ж<polValues> Ꮡq) => bigfft_package.Mul⁔(ref p, Ꮡq);
}
partial class bigfftᴛpoly {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nat Int(this ref poly p) => bigfft_package.Int⁔(ref p);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static poly Mul(this ref poly p, ж<poly> Ꮡq) => bigfft_package.Mul⁔(ref p, Ꮡq);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static polValues Transform(this ref poly p, nint n) => bigfft_package.Transform⁔(ref p, n);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static polValues NTransform(this ref poly p, nint n) => bigfft_package.NTransform⁔(ref p, n);
}
partial class bigfftᴛscanner {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static (nint, ж<big.Int>) chunkSize(this ref scanner s, nint size) => bigfft_package.chunkSize⁔(ref s, size);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<big.Int> power(this ref scanner s, nuint k) => bigfft_package.power⁔(ref s, k);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void scan(this ref scanner s, ж<big.Int> Ꮡz, @string str) => bigfft_package.scan⁔(ref s, Ꮡz, str);
}
// </MethodForwarders>
