package com.google.android.gms.internal.drive;

/* JADX INFO: loaded from: classes.dex */
final /* synthetic */ class zzkf {
    static final /* synthetic */ int[] zzre;
    static final /* synthetic */ int[] zzrf = new int[zzks.values().length];

    static {
        try {
            zzrf[zzks.BYTE_STRING.ordinal()] = 1;
        } catch (NoSuchFieldError e) {
        }
        try {
            zzrf[zzks.MESSAGE.ordinal()] = 2;
        } catch (NoSuchFieldError e2) {
        }
        try {
            zzrf[zzks.STRING.ordinal()] = 3;
        } catch (NoSuchFieldError e3) {
        }
        zzre = new int[zzkg.values().length];
        try {
            zzre[zzkg.MAP.ordinal()] = 1;
        } catch (NoSuchFieldError e4) {
        }
        try {
            zzre[zzkg.VECTOR.ordinal()] = 2;
        } catch (NoSuchFieldError e5) {
        }
        try {
            zzre[zzkg.SCALAR.ordinal()] = 3;
        } catch (NoSuchFieldError e6) {
        }
    }
}
