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
using static go.modernc.org.mathutil_package;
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
[assembly: GoDynamicTypeLift("7374727563747b6c6f20696e743b20686920696e747d", "lohiᴛ1")]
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
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/binarylog.go", "binarylog.cs", "ABEigoKCpoKCgqaCgoKClKaCgqaCuIKUgoIAAhTCgqaCgoKCgoKCgqY=")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/bits.go", "bits.cs", "AAsYgqiCgqaogoCCtoCCtoCCtqiCgqaAgraAgraAgraogoKmgIK2gIK2gIK2qIKAgraAgraAgraAgraAgraAgraAgraogoCCtoCCtoCCtoCCtoCCtoCCtoCCtqiCqIKogqqCgqaogoKmqIKCpqiCrrKClA==")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/envelope.go", "envelope.cs", "ABA8goKCgoKCgpSCpKQ=")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/int.go", "int.cs", "ABEsgoKCgqaCgpSCggAPIqKCgoKUqIKCgoKCAAIQgoKmgqaCpoKmqKKCpoKCgqjCgqSCpIKCgoKUgoKCgpSCqKKCgoKCpoKCqKKCggACEIKCpoKmqJaigoKUqJqigoKmgoKUrKKCgqaCgpQABxSigoKUqJqigoKmgoKUrKKCgqaCgpSowoK2goKCgoKC")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/mathutil.go", "mathutil.cs", "ABy+AYKagoKUqIKClKiCgpSogoKUqKKCpoKmgoKCgqaoooKmgqaCgoKCpqiylLSmkoKCgoKClIKUqoKqgoKmqoKAgraAgraAgraqgoCCtoCCtoCCtoCCtoCCtoCCtoCCtqyCgqaCpoKCgqaogoKmgqaCgoKmqIKCpoKmgoKCpqiCgqaCpqaygoKClJSowoKmgqaCptqCyoKCqIKosoKClKgAAxSCgoKCgoKCgoIAAhrSlKSkgoKCgoKUpoKCgpKClIKClIKUtIKCgoKClIKmlOYABRTClKSkgoKCgoKUpoKCAAI+gpKUgoKmgoKmgqasgpKUgoKmgoKCpoKmrIKCgoKClIKUgoKmgoKmgqasgoKCgoKUgpSCgqaCgqaCpqiCgqaogoKmqLKClIKUgqaosoKUgpSCpqiigoKCpqiigoKCpqiCqIKCpqiCgqaosoKUgpSCpqiygpSClIKmqKKCgoKmqKKCgoKmqIKogoKmqIKCpqiygpSClIKmqLKClIKUgqaoooKCgqaoooKCgqaogqiCgqaogoKmqLKClIKUgqaosoKUgpSCpqiigoKCpqiigoKCpqiCqIKCpqiCgqaosoKUgpSCpqiygpSClIKmqKKCgoKmqKKCgoKmqIKogoKmqIKCpqiygpSClIKmqLKClIKUgqaoooKCgqaoooKCgqaogqiCgqaogoKmqLKClIKUgqaosoKUgpSCpqiigoKCpqiigoKCpqiCqIKCpqiCgqaosoKUgpSCpqiygpSClIKmqKKCgoKmqKKCgoKmqIKogoKmqIKCpqiygpSClIKmqLKClIKUgqaoooKCgqaoooKCgqaogqiCgqaogoKmqLKClIKUgqaosoKUgpSCpqiigoKCpqiigoKCpqiCAAIcgoKCgqaClIK0poKCgoKClKqCqoKqooKCpoKmqqKCgqaCpqqigoKmgqaqooKCpoKmqqKCgqaCpqqigoKmgqaqooKCpoKmqqKCgqaCpqqCgqaCqoKCpoKqgoKmgqqkgoKCgqaCpg==")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/permute.go", "permute.cs", "AAoYgq6CgoKCpoKmlIKCgpQ=")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/poly.go", "poly.cs", "AAwYgoKmAAISooSmgoKClIKCpgAGJqKClLSCxoKCgoKCpoKClIKClKaCgqaCpoKCgoKUgoKCgpQAAhCygoKCgoKUgoKmgqaCgoKClAAGJNKClLSCxoKClIKCpoKClIKClKaCgqaCgoKClIKCgoKUpqKCgqamooKmsoKCgoKClKaigqaCgqaCgg==", "", "", "24=abs/2/3/1,BitLenUint64/2/3/1,abs/3/3/1,BitLenUint64/3/3/1")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/primes.go", "primes.cs", "AAoYgqyCqIKUpKSkpKSkpKSkpKSkpKSkpqSCgpSCkoKCgpS0tLbOgpSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpKSkpqiqrAAEGLKUgqSmgoKktLS0toKCpoKCpoKCgqaUqrKUgqSmgoKktLS0toKCpoKCpoKCgqaUAAkcopSkppKCgqaCgoKUgoKUgqaCgpSuooKCpoKCgoKCgpSCgpS4gg==", "314-327:1", "", "180=ProbablyPrimeUint32/2/2/1;183=ProbablyPrimeUint64_32/2/3/1,ProbablyPrimeUint64_32/3/3/2;186=ProbablyPrimeUint64_32/2/4/1,ProbablyPrimeUint64_32/3/4/2,ProbablyPrimeUint64_32/4/4/3;189=ProbablyPrimeUint64_32/2/5/1,ProbablyPrimeUint64_32/3/5/2,ProbablyPrimeUint64_32/4/5/3,ProbablyPrimeUint64_32/5/5/4;192=ProbablyPrimeUint64_32/2/7/1,ProbablyPrimeUint64_32/3/7/2,ProbablyPrimeUint64_32/4/7/3,ProbablyPrimeUint64_32/5/7/4,ProbablyPrimeUint64_32/6/7/5,ProbablyPrimeUint64_32/7/7/6")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/rat.go", "rat.cs", "AAgYgqSkpMqC")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/rnd.go", "rnd.cs", "ABhKsoKmgqaEsoKUgoKCgpSsgoKCgoKmpoKClAAHEIKqgqiCqIKogqyCgoKCgoKCgoKUgsqCgpSCgoK4goKCgoKUtLSCooKClLS0gpSCyqKCgqamooKCgoKUpqKCgpQADSaygqaCloKClIKCgoKClKyCgoKCgoKCgoKCgoKmpoKCgpQACBKCqoKogqiCqIKsgoKCgoKCgoKCgoKClIKCyqKCgoKCgoKC2KKCgoKClLS0ooKClLS0gpSCgpS4ooKCpqaigoKCgpQ=", "", "", "257=NewInt/1/1/6")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/sqr.go", "sqr.cs", "AAgQgoKC")]
[assembly: GoPositionMap("modernc.org/mathutil@v1.7.1/tables.go", "tables.cs", "AAgWABEoABUwAO8C4gUAojPAZoKCgoKClII=")]
// </GoSourcePositionMaps>

namespace go.modernc.org;

using static go.modernc.org.mathutil_package;
using big = go.math.big_package;

[GoPackage("mathutil", ImportPath = "modernc.org/mathutil")]
public static partial class mathutil_package
{
    // C# nested types declared with no access modifier are always private, and the
    // Go type declarations in this package's converted sources are deliberately
    // bare so they read more like the original Go code. The real accessibility for
    // the types - public for a Go-exported name, internal otherwise - are defined
    // via declarations below.

    // <TypeAccessibility>
    internal partial struct @float {}
    internal partial struct lohiᴛ1 {}
    public partial struct Approximation {}
    public partial struct FC32 {}
    public partial struct FCBig {}
    public partial struct FactorTerm {}
    public partial struct FactorTerms {}
    public partial struct Int128 {}
    public partial struct PolyFactor {}
    public partial struct PolyFactorBig {}
    public partial struct Uint128 {}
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
    [GoInit] internal static void initᴛᴛimportꓸgithub_comꓸremyoudomphengꓸbigfft() => builtin.initPackage(typeof(github.com.remyoudompheng.bigfft_package));
    [GoInit] internal static void initᴛᴛimportꓸmath() => builtin.initPackage(typeof(math_package));
    [GoInit] internal static void initᴛᴛimportꓸmathꓸbig() => builtin.initPackage(typeof(go.math.big_package));
    [GoInit] internal static void initᴛᴛimportꓸsort() => builtin.initPackage(typeof(sort_package));
    // </ImportInitializers>
}

// A Go method is an extension method on its receiver type. The methods of one type are
// in a class of their own beside the package class, so that a method and a package-level
// type, constant or variable can share a name as they do in Go. Each class is declared
// below with the type it holds the methods of; its blocks are in the converted sources,
// in Go's declaration order.

// <MethodHolders>
[GoMethodHost(typeof(mathutil_package.FC32)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mathutilᴛFC32;
[GoMethodHost(typeof(mathutil_package.FCBig)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mathutilᴛFCBig;
[GoMethodHost(typeof(mathutil_package.Int128)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mathutilᴛInt128;
[GoMethodHost(typeof(mathutil_package.Uint128)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mathutilᴛUint128;
[GoMethodHost(typeof(mathutil_package.@float)), EditorBrowsable(EditorBrowsableState.Never)] public static partial class mathutilᴛfloat;
// </MethodHolders>

// A Go method's body sits in its package class beside its type, named with a trailing U+2054 (`String⁔`),
// which no Go identifier can spell. The Go-named extension method its holder declares is a one-line
// forwarder to that body: every call, interface and method set reads the forwarder, and the runtime names
// the body's frame as the Go method.
// <MethodForwarders>
partial class mathutilᴛFC32 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Cycle(this ref FC32 r) => mathutil_package.Cycle⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Next(this ref FC32 r) => mathutil_package.Next⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static int64 Pos(this ref FC32 r) => mathutil_package.Pos⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Prev(this ref FC32 r) => mathutil_package.Prev⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Seed(this ref FC32 r, int64 seed) => mathutil_package.Seed⁔(ref r, seed);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Seek(this ref FC32 r, int64 pos) => mathutil_package.Seek⁔(ref r, pos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static nint step(this ref FC32 r, nint dir) => mathutil_package.step⁔(ref r, dir);
}
partial class mathutilᴛFCBig {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<big.Int> Cycle(this ref FCBig r) => mathutil_package.Cycle⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<big.Int> Next(this ref FCBig r) => mathutil_package.Next⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<big.Int> Pos(this ref FCBig r) => mathutil_package.Pos⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<big.Int> Prev(this ref FCBig r) => mathutil_package.Prev⁔(ref r);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Seed(this ref FCBig r, int64 seed) => mathutil_package.Seed⁔(ref r, seed);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static void Seek(this ref FCBig r, ж<big.Int> Ꮡpos) => mathutil_package.Seek⁔(ref r, Ꮡpos);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static ж<big.Int> /*y*/ step(this ref FCBig r, nint dir) => mathutil_package.step⁔(ref r, dir);
}
partial class mathutilᴛInt128 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Int128 r, bool cy) Add(this Int128 x, Int128 y) => mathutil_package.Add⁔(x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static ж<big.Int> BigInt(this Int128 x) => mathutil_package.BigInt⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Cmp(this Int128 x, Int128 y) => mathutil_package.Cmp⁔(x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Int128 r, bool ok) Neg(this Int128 x) => mathutil_package.Neg⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Int128 r, error err) SetBigInt(this ж<Int128> Ꮡx, ж<big.Int> Ꮡy) => mathutil_package.SetBigInt⁔(Ꮡx, Ꮡy);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int128 /*r*/ SetInt64(this ref Int128 x, int64 y) => mathutil_package.SetInt64⁔(ref x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static Int128 /*r*/ SetUint64(this ref Int128 x, uint64 y) => mathutil_package.SetUint64⁔(ref x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static nint Sign(this Int128 x) => mathutil_package.Sign⁔(x);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static @string String(this Int128 x) => mathutil_package.String⁔(x);
}
partial class mathutilᴛUint128 {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] public static (Uint128 r, error err) SetBigInt(this ж<Uint128> Ꮡx, ж<big.Int> Ꮡy) => mathutil_package.SetBigInt⁔(Ꮡx, Ꮡy);
}
partial class mathutilᴛfloat {
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void normalize(this ref @float f) => mathutil_package.normalize⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool eq1(this ref @float f) => mathutil_package.eq1⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static bool ge2(this ref @float f) => mathutil_package.ge2⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void div2(this ref @float f) => mathutil_package.div2⁔(ref f);
    [MethodImpl(MethodImplOptions.AggressiveInlining), StackTraceHidden, DebuggerStepThrough] internal static void sqr(this ref @float f) => mathutil_package.sqr⁔(ref f);
}
// </MethodForwarders>
