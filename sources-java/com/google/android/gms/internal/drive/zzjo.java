package com.google.android.gms.internal.drive;

/* JADX INFO: loaded from: classes.dex */
public abstract class zzjo {
    private int zznz;
    private int zzoa;
    private boolean zzob;

    /* JADX WARN: Multi-variable type inference failed */
    static zzjo zza(byte[] bArr, int i, int i2, boolean z) {
        zzjq zzjqVar = new zzjq(bArr, 0, i2, 0 == true ? 1 : 0);
        try {
            zzjqVar.zzv(i2);
            return zzjqVar;
        } catch (zzkq e) {
            throw new IllegalArgumentException(e);
        }
    }

    public abstract int zzbz();

    public abstract int zzv(int i) throws zzkq;

    private zzjo() {
        this.zznz = 100;
        this.zzoa = Integer.MAX_VALUE;
        this.zzob = false;
    }

    public static int zzw(int i) {
        return (i >>> 1) ^ (-(i & 1));
    }

    public static long zzk(long j) {
        return (j >>> 1) ^ (-(1 & j));
    }
}
