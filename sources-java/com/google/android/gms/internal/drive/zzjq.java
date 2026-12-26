package com.google.android.gms.internal.drive;

/* JADX INFO: loaded from: classes.dex */
final class zzjq extends zzjo {
    private final byte[] buffer;
    private int limit;
    private int pos;
    private final boolean zzoc;
    private int zzod;
    private int zzoe;
    private int zzof;

    private zzjq(byte[] bArr, int i, int i2, boolean z) {
        super();
        this.zzof = Integer.MAX_VALUE;
        this.buffer = bArr;
        this.limit = i + i2;
        this.pos = i;
        this.zzoe = this.pos;
        this.zzoc = z;
    }

    @Override // com.google.android.gms.internal.drive.zzjo
    public final int zzv(int i) throws zzkq {
        if (i < 0) {
            throw zzkq.zzdj();
        }
        int iZzbz = zzbz() + i;
        int i2 = this.zzof;
        if (iZzbz > i2) {
            throw zzkq.zzdi();
        }
        this.zzof = iZzbz;
        this.limit += this.zzod;
        int i3 = this.limit - this.zzoe;
        if (i3 > this.zzof) {
            this.zzod = i3 - this.zzof;
            this.limit -= this.zzod;
        } else {
            this.zzod = 0;
        }
        return i2;
    }

    @Override // com.google.android.gms.internal.drive.zzjo
    public final int zzbz() {
        return this.pos - this.zzoe;
    }
}
