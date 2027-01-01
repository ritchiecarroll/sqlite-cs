// Copyright 2020 The Libc Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.modernc.org;

using @unsafe = unsafe_package;
using limits = go.modernc.org.libc.limits_package;
using types = go.modernc.org.libc.sys.types_package;
using System.Runtime.CompilerServices;
using go.modernc.org.libc;
using go.modernc.org.libc.sys;

partial class libc_package {

internal static UntypedInt heapSize => /* 2 << 30 */ 2147483648;

/* [1125899906842623L]byte */
partial struct RawMem /*[1125899906842623]byte*/;

partial struct stackHeaderPadding {
    internal uintptr a;
}

partial struct bitz /*[]nint*/;

internal static bitz /*r*/ newBits(nint n) { return new bitz(((n + 63) >> 6)); }
internal static bool has⁔(/*this*/ bitz b, nint n) { return b != nil && (b[(n >> 6)] & (((nint)1).Lsh((nuint)(n & 63)))) != 0; }
internal static void set⁔(/*this*/ bitz b, nint n) { b[(n >> 6)] |= (nint)(((nint)1).Lsh((nuint)(n & 63))); }

public static partial uintptr /*r*/ Xstrchrnul(ж<TLS> tls, uintptr s, int32 c) { uintptr r = default; GoFrame ᒐ = default; try {
    if (__ccgo_strace) {
        trc("tls=%v s=%v c=%v, (%v:)", tls.OrTypedNil(), s, c, origin(2));
        defer([MethodImpl(MethodImplOptions.NoInlining), GoFunc("Xstrchrnul.func1")] () => {
            trc("-> %v", r);
        }, ref ᒐ);
    }
    typesꓸSize_t k = default;
    uintptr w = default;
    _ = k;
    _ = w;
    c = (int32)(uint8)c;
    if (!(c != 0)) {
        r = s + (uintptr)Xstrlen(tls, s); goto ᒐdone;
    }
    for (;;) {
        if (!((uint64)s % Uint64FromInt64(8) != 0)) {
            break;
        }
        if (!(~@unsafe.Pointer.To<int8>((@unsafe.Pointer)s) != 0) || (int32)(~@unsafe.Pointer.To<uint8>((@unsafe.Pointer)s)) == c) {
            r = s; goto ᒐdone;
        }
        goto _1;
_1:
        s++;
    }
    k = (uint64)(-Int32FromInt32(1)) / Uint64FromInt32(limits.UCHAR_MAX) * (uint64)c;
    w = s;
    for (;;) {
        var evalᴛ1 = Int32FromInt32(1);
        var evalᴛ2 = Uint64FromInt32(limits.UCHAR_MAX);
        var evalᴛ3 = Int32FromInt32(1);
        var evalᴛ4 = Uint64FromInt32(limits.UCHAR_MAX);
        var evalᴛ5 = Int32FromInt32(limits.UCHAR_MAX);
        var evalᴛ6 = Int32FromInt32(2);
        var evalᴛ7 = Int32FromInt32(1);
        if (!(!(((~@unsafe.Pointer.To<uint64>((@unsafe.Pointer)w) - (uint64)(-evalᴛ1) / evalᴛ2) & ~~@unsafe.Pointer.To<uint64>((@unsafe.Pointer)w) & ((uint64)(-evalᴛ3) / evalᴛ4 * (uint64)(quo(evalᴛ5, evalᴛ6) + evalᴛ7))) != 0) && ((Int32FromInt32(1)) is var evalᴛ8 && (Uint64FromInt32(limits.UCHAR_MAX)) is var evalᴛ9 && (Int32FromInt32(1)) is var evalᴛ10 && (Uint64FromInt32(limits.UCHAR_MAX)) is var evalᴛ11 && (Int32FromInt32(limits.UCHAR_MAX)) is var evalᴛ12 && (Int32FromInt32(2)) is var evalᴛ13 && (Int32FromInt32(1)) is var evalᴛ14 && !((((~@unsafe.Pointer.To<uint64>((@unsafe.Pointer)w) ^ k) - (uint64)(-evalᴛ8) / evalᴛ9) & ~(~@unsafe.Pointer.To<uint64>((@unsafe.Pointer)w) ^ k) & ((uint64)(-evalᴛ10) / evalᴛ11 * (uint64)(quo(evalᴛ12, evalᴛ13) + evalᴛ14))) != 0)))) {
            break;
        }
        goto _2;
_2:
        w += 8;
    }
    s = w;
    for (;;) {
        if (!(~@unsafe.Pointer.To<int8>((@unsafe.Pointer)s) != 0 && (int32)(~@unsafe.Pointer.To<uint8>((@unsafe.Pointer)s)) != c)) {
            break;
        }
        goto _3;
_3:
        s++;
    }
    r = s;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return r; }

} // end libc_package
