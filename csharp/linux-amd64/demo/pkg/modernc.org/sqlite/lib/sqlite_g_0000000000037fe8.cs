global using Tsuseconds_t = long;

namespace go.modernc.org.sqlite.lib;

using @unsafe = unsafe_package;
using libc = go.modernc.org.libc_package;
using go.modernc.org;

partial class sqlite3_package {

internal static int32 /*r*/ _unixCurrentTimeInt64__ccgo_gp(ж<libc.TLS> tls, uintptr NotUsed, @unsafe.Pointer piNow) { int32 r = default; GoFrame ᒐ = default; try {
    var bp = tls.Alloc(16);
    defer(tls.Free, (nint)16, ref ᒐ);
    int32 rc = default;
    Ttimeval _ᴛ1 = default;
    _ = rc;
    rc = SQLITE_OK;
    libc.Xgettimeofday(tls, bp, (uintptr)0);
    var evalᴛ1 = __ccgo_ptr(bp);
    var evalᴛ2 = __ccgo_ptr(bp);
    (@unsafe.Pointer.To<Tsqlite3_int64>(piNow)).Value = _unixEpoch + (int64)1000 * (@unsafe.Pointer.To<Ttimeval>(evalᴛ1)).Value.Ftv_sec + (@unsafe.Pointer.To<Ttimeval>(evalᴛ2)).Value.Ftv_usec / (int64)1000;
    _ = NotUsed;
    r = rc;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return r; }

} // end sqlite3_package
