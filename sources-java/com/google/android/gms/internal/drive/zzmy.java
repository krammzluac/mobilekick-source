package com.google.android.gms.internal.drive;

import java.io.IOException;
import java.util.Arrays;

/* JADX INFO: loaded from: classes.dex */
public final class zzmy {
    private static final zzmy zzvr = new zzmy(0, new int[0], new Object[0], false);
    private int count;
    private boolean zznh;
    private int zzrr;
    private Object[] zzue;
    private int[] zzvs;

    public static zzmy zzfa() {
        return zzvr;
    }

    static zzmy zzfb() {
        return new zzmy();
    }

    static zzmy zza(zzmy zzmyVar, zzmy zzmyVar2) {
        int i = zzmyVar.count + zzmyVar2.count;
        int[] iArrCopyOf = Arrays.copyOf(zzmyVar.zzvs, i);
        System.arraycopy(zzmyVar2.zzvs, 0, iArrCopyOf, zzmyVar.count, zzmyVar2.count);
        Object[] objArrCopyOf = Arrays.copyOf(zzmyVar.zzue, i);
        System.arraycopy(zzmyVar2.zzue, 0, objArrCopyOf, zzmyVar.count, zzmyVar2.count);
        return new zzmy(i, iArrCopyOf, objArrCopyOf, true);
    }

    private zzmy() {
        this(0, new int[8], new Object[8], true);
    }

    private zzmy(int i, int[] iArr, Object[] objArr, boolean z) {
        this.zzrr = -1;
        this.count = i;
        this.zzvs = iArr;
        this.zzue = objArr;
        this.zznh = z;
    }

    public final void zzbp() {
        this.zznh = false;
    }

    final void zza(zzns zznsVar) throws IOException {
        if (zznsVar.zzcd() == zzkk.zze.zzsj) {
            for (int i = this.count - 1; i >= 0; i--) {
                zznsVar.zza(this.zzvs[i] >>> 3, this.zzue[i]);
            }
            return;
        }
        for (int i2 = 0; i2 < this.count; i2++) {
            zznsVar.zza(this.zzvs[i2] >>> 3, this.zzue[i2]);
        }
    }

    public final void zzb(zzns zznsVar) throws IOException {
        if (this.count != 0) {
            if (zznsVar.zzcd() == zzkk.zze.zzsi) {
                for (int i = 0; i < this.count; i++) {
                    zzb(this.zzvs[i], this.zzue[i], zznsVar);
                }
                return;
            }
            for (int i2 = this.count - 1; i2 >= 0; i2--) {
                zzb(this.zzvs[i2], this.zzue[i2], zznsVar);
            }
        }
    }

    private static void zzb(int i, Object obj, zzns zznsVar) throws IOException {
        int i2 = i >>> 3;
        switch (i & 7) {
            case 0:
                zznsVar.zzi(i2, ((Long) obj).longValue());
                return;
            case 1:
                zznsVar.zzc(i2, ((Long) obj).longValue());
                return;
            case 2:
                zznsVar.zza(i2, (zzjc) obj);
                return;
            case 3:
                if (zznsVar.zzcd() == zzkk.zze.zzsi) {
                    zznsVar.zzak(i2);
                    ((zzmy) obj).zzb(zznsVar);
                    zznsVar.zzal(i2);
                    return;
                } else {
                    zznsVar.zzal(i2);
                    ((zzmy) obj).zzb(zznsVar);
                    zznsVar.zzak(i2);
                    return;
                }
            case 4:
            default:
                throw new RuntimeException(zzkq.zzdl());
            case 5:
                zznsVar.zzf(i2, ((Integer) obj).intValue());
                return;
        }
    }

    public final int zzfc() {
        int iZzd = this.zzrr;
        if (iZzd == -1) {
            iZzd = 0;
            for (int i = 0; i < this.count; i++) {
                iZzd += zzjr.zzd(this.zzvs[i] >>> 3, (zzjc) this.zzue[i]);
            }
            this.zzrr = iZzd;
        }
        return iZzd;
    }

    public final int zzcx() {
        int iZzcx;
        int i = this.zzrr;
        if (i == -1) {
            i = 0;
            for (int i2 = 0; i2 < this.count; i2++) {
                int i3 = this.zzvs[i2];
                int i4 = i3 >>> 3;
                switch (i3 & 7) {
                    case 0:
                        iZzcx = zzjr.zze(i4, ((Long) this.zzue[i2]).longValue());
                        break;
                    case 1:
                        iZzcx = zzjr.zzg(i4, ((Long) this.zzue[i2]).longValue());
                        break;
                    case 2:
                        iZzcx = zzjr.zzc(i4, (zzjc) this.zzue[i2]);
                        break;
                    case 3:
                        iZzcx = ((zzmy) this.zzue[i2]).zzcx() + (zzjr.zzab(i4) << 1);
                        break;
                    case 4:
                    default:
                        throw new IllegalStateException(zzkq.zzdl());
                    case 5:
                        iZzcx = zzjr.zzj(i4, ((Integer) this.zzue[i2]).intValue());
                        break;
                }
                i += iZzcx;
            }
            this.zzrr = i;
        }
        return i;
    }

    public final boolean equals(Object obj) {
        boolean z;
        boolean z2;
        if (this == obj) {
            return true;
        }
        if (obj != null && (obj instanceof zzmy)) {
            zzmy zzmyVar = (zzmy) obj;
            if (this.count == zzmyVar.count) {
                int[] iArr = this.zzvs;
                int[] iArr2 = zzmyVar.zzvs;
                int i = this.count;
                int i2 = 0;
                while (true) {
                    if (i2 >= i) {
                        z = true;
                        break;
                    }
                    if (iArr[i2] != iArr2[i2]) {
                        z = false;
                        break;
                    }
                    i2++;
                }
                if (z) {
                    Object[] objArr = this.zzue;
                    Object[] objArr2 = zzmyVar.zzue;
                    int i3 = this.count;
                    int i4 = 0;
                    while (true) {
                        if (i4 >= i3) {
                            z2 = true;
                            break;
                        }
                        if (!objArr[i4].equals(objArr2[i4])) {
                            z2 = false;
                            break;
                        }
                        i4++;
                    }
                    if (z2) {
                        return true;
                    }
                }
            }
            return false;
        }
        return false;
    }

    public final int hashCode() {
        int iHashCode = 17;
        int i = (this.count + 527) * 31;
        int[] iArr = this.zzvs;
        int i2 = this.count;
        int i3 = 17;
        for (int i4 = 0; i4 < i2; i4++) {
            i3 = (i3 * 31) + iArr[i4];
        }
        int i5 = (i + i3) * 31;
        Object[] objArr = this.zzue;
        int i6 = this.count;
        for (int i7 = 0; i7 < i6; i7++) {
            iHashCode = (iHashCode * 31) + objArr[i7].hashCode();
        }
        return i5 + iHashCode;
    }

    final void zza(StringBuilder sb, int i) {
        for (int i2 = 0; i2 < this.count; i2++) {
            zzlt.zza(sb, i, String.valueOf(this.zzvs[i2] >>> 3), this.zzue[i2]);
        }
    }

    final void zzb(int i, Object obj) {
        if (!this.zznh) {
            throw new UnsupportedOperationException();
        }
        if (this.count == this.zzvs.length) {
            int i2 = (this.count < 4 ? 8 : this.count >> 1) + this.count;
            this.zzvs = Arrays.copyOf(this.zzvs, i2);
            this.zzue = Arrays.copyOf(this.zzue, i2);
        }
        this.zzvs[this.count] = i;
        this.zzue[this.count] = obj;
        this.count++;
    }
}
