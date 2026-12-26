package com.google.android.gms.internal.drive;

/* JADX INFO: loaded from: classes.dex */
final class zzjw {
    private static final Class<?> zzok = zzce();

    private static Class<?> zzce() {
        try {
            return Class.forName("com.google.protobuf.ExtensionRegistry");
        } catch (ClassNotFoundException e) {
            return null;
        }
    }

    public static zzjx zzcf() {
        if (zzok != null) {
            try {
                return zzn("getEmptyRegistry");
            } catch (Exception e) {
            }
        }
        return zzjx.zzoo;
    }

    static zzjx zzcg() {
        zzjx zzjxVarZzn = null;
        if (zzok != null) {
            try {
                zzjxVarZzn = zzn("loadGeneratedRegistry");
            } catch (Exception e) {
            }
        }
        if (zzjxVarZzn == null) {
            zzjxVarZzn = zzjx.zzcg();
        }
        return zzjxVarZzn == null ? zzcf() : zzjxVarZzn;
    }

    private static final zzjx zzn(String str) throws Exception {
        return (zzjx) zzok.getDeclaredMethod(str, new Class[0]).invoke(null, new Object[0]);
    }
}
