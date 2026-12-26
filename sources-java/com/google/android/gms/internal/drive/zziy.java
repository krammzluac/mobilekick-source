package com.google.android.gms.internal.drive;

import com.google.android.gms.games.Notifications;
import java.io.IOException;

/* JADX INFO: loaded from: classes.dex */
final class zziy {
    static int zza(byte[] bArr, int i, zziz zzizVar) {
        int i2 = i + 1;
        byte b = bArr[i];
        if (b < 0) {
            return zza(b, bArr, i2, zzizVar);
        }
        zzizVar.zznk = b;
        return i2;
    }

    static int zza(int i, byte[] bArr, int i2, zziz zzizVar) {
        int i3 = i & Notifications.NOTIFICATION_TYPES_ALL;
        int i4 = i2 + 1;
        byte b = bArr[i2];
        if (b >= 0) {
            zzizVar.zznk = i3 | (b << 7);
            return i4;
        }
        int i5 = ((b & 127) << 7) | i3;
        int i6 = i4 + 1;
        byte b2 = bArr[i4];
        if (b2 >= 0) {
            zzizVar.zznk = (b2 << 14) | i5;
            return i6;
        }
        int i7 = ((b2 & 127) << 14) | i5;
        int i8 = i6 + 1;
        byte b3 = bArr[i6];
        if (b3 >= 0) {
            zzizVar.zznk = i7 | (b3 << 21);
            return i8;
        }
        int i9 = ((b3 & 127) << 21) | i7;
        int i10 = i8 + 1;
        byte b4 = bArr[i8];
        if (b4 >= 0) {
            zzizVar.zznk = i9 | (b4 << 28);
            return i10;
        }
        int i11 = ((b4 & 127) << 28) | i9;
        while (true) {
            int i12 = i10 + 1;
            if (bArr[i10] >= 0) {
                zzizVar.zznk = i11;
                return i12;
            }
            i10 = i12;
        }
    }

    static int zzb(byte[] bArr, int i, zziz zzizVar) {
        int i2 = 7;
        int i3 = i + 1;
        long j = bArr[i];
        if (j >= 0) {
            zzizVar.zznl = j;
        } else {
            long j2 = 127 & j;
            byte b = bArr[i3];
            long j3 = j2 | (((long) (b & 127)) << 7);
            i3++;
            while (b < 0) {
                b = bArr[i3];
                i2 += 7;
                j3 |= ((long) (b & 127)) << i2;
                i3++;
            }
            zzizVar.zznl = j3;
        }
        return i3;
    }

    static int zza(byte[] bArr, int i) {
        return (bArr[i] & 255) | ((bArr[i + 1] & 255) << 8) | ((bArr[i + 2] & 255) << 16) | ((bArr[i + 3] & 255) << 24);
    }

    static long zzb(byte[] bArr, int i) {
        return (((long) bArr[i]) & 255) | ((((long) bArr[i + 1]) & 255) << 8) | ((((long) bArr[i + 2]) & 255) << 16) | ((((long) bArr[i + 3]) & 255) << 24) | ((((long) bArr[i + 4]) & 255) << 32) | ((((long) bArr[i + 5]) & 255) << 40) | ((((long) bArr[i + 6]) & 255) << 48) | ((((long) bArr[i + 7]) & 255) << 56);
    }

    static double zzc(byte[] bArr, int i) {
        return Double.longBitsToDouble(zzb(bArr, i));
    }

    static float zzd(byte[] bArr, int i) {
        return Float.intBitsToFloat(zza(bArr, i));
    }

    static int zzc(byte[] bArr, int i, zziz zzizVar) throws zzkq {
        int iZza = zza(bArr, i, zzizVar);
        int i2 = zzizVar.zznk;
        if (i2 < 0) {
            throw zzkq.zzdj();
        }
        if (i2 == 0) {
            zzizVar.zznm = "";
            return iZza;
        }
        zzizVar.zznm = new String(bArr, iZza, i2, zzkm.UTF_8);
        return iZza + i2;
    }

    static int zzd(byte[] bArr, int i, zziz zzizVar) throws zzkq {
        int iZza = zza(bArr, i, zzizVar);
        int i2 = zzizVar.zznk;
        if (i2 < 0) {
            throw zzkq.zzdj();
        }
        if (i2 == 0) {
            zzizVar.zznm = "";
            return iZza;
        }
        zzizVar.zznm = zznf.zzg(bArr, iZza, i2);
        return iZza + i2;
    }

    static int zze(byte[] bArr, int i, zziz zzizVar) throws zzkq {
        int iZza = zza(bArr, i, zzizVar);
        int i2 = zzizVar.zznk;
        if (i2 < 0) {
            throw zzkq.zzdj();
        }
        if (i2 > bArr.length - iZza) {
            throw zzkq.zzdi();
        }
        if (i2 == 0) {
            zzizVar.zznm = zzjc.zznq;
            return iZza;
        }
        zzizVar.zznm = zzjc.zzb(bArr, iZza, i2);
        return iZza + i2;
    }

    static int zza(zzmf zzmfVar, byte[] bArr, int i, int i2, zziz zzizVar) throws IOException {
        int i3;
        int iZza = i + 1;
        int i4 = bArr[i];
        if (i4 < 0) {
            iZza = zza(i4, bArr, iZza, zzizVar);
            i3 = zzizVar.zznk;
        } else {
            i3 = i4;
        }
        if (i3 < 0 || i3 > i2 - iZza) {
            throw zzkq.zzdi();
        }
        Object objNewInstance = zzmfVar.newInstance();
        zzmfVar.zza(objNewInstance, bArr, iZza, iZza + i3, zzizVar);
        zzmfVar.zzd(objNewInstance);
        zzizVar.zznm = objNewInstance;
        return iZza + i3;
    }

    static int zza(zzmf zzmfVar, byte[] bArr, int i, int i2, int i3, zziz zzizVar) throws IOException {
        zzlu zzluVar = (zzlu) zzmfVar;
        Object objNewInstance = zzluVar.newInstance();
        int iZza = zzluVar.zza(objNewInstance, bArr, i, i2, i3, zzizVar);
        zzluVar.zzd(objNewInstance);
        zzizVar.zznm = objNewInstance;
        return iZza;
    }

    static int zza(int i, byte[] bArr, int i2, int i3, zzkp<?> zzkpVar, zziz zzizVar) {
        zzkl zzklVar = (zzkl) zzkpVar;
        int iZza = zza(bArr, i2, zzizVar);
        zzklVar.zzam(zzizVar.zznk);
        while (iZza < i3) {
            int iZza2 = zza(bArr, iZza, zzizVar);
            if (i != zzizVar.zznk) {
                break;
            }
            iZza = zza(bArr, iZza2, zzizVar);
            zzklVar.zzam(zzizVar.zznk);
        }
        return iZza;
    }

    static int zza(byte[] bArr, int i, zzkp<?> zzkpVar, zziz zzizVar) throws IOException {
        zzkl zzklVar = (zzkl) zzkpVar;
        int iZza = zza(bArr, i, zzizVar);
        int i2 = zzizVar.zznk + iZza;
        while (iZza < i2) {
            iZza = zza(bArr, iZza, zzizVar);
            zzklVar.zzam(zzizVar.zznk);
        }
        if (iZza != i2) {
            throw zzkq.zzdi();
        }
        return iZza;
    }

    static int zza(zzmf<?> zzmfVar, int i, byte[] bArr, int i2, int i3, zzkp<?> zzkpVar, zziz zzizVar) throws IOException {
        int iZza = zza(zzmfVar, bArr, i2, i3, zzizVar);
        zzkpVar.add(zzizVar.zznm);
        while (iZza < i3) {
            int iZza2 = zza(bArr, iZza, zzizVar);
            if (i != zzizVar.zznk) {
                break;
            }
            iZza = zza(zzmfVar, bArr, iZza2, i3, zzizVar);
            zzkpVar.add(zzizVar.zznm);
        }
        return iZza;
    }

    static int zza(int i, byte[] bArr, int i2, int i3, zzmy zzmyVar, zziz zzizVar) throws zzkq {
        if ((i >>> 3) == 0) {
            throw zzkq.zzdk();
        }
        switch (i & 7) {
            case 0:
                int iZzb = zzb(bArr, i2, zzizVar);
                zzmyVar.zzb(i, Long.valueOf(zzizVar.zznl));
                return iZzb;
            case 1:
                zzmyVar.zzb(i, Long.valueOf(zzb(bArr, i2)));
                return i2 + 8;
            case 2:
                int iZza = zza(bArr, i2, zzizVar);
                int i4 = zzizVar.zznk;
                if (i4 < 0) {
                    throw zzkq.zzdj();
                }
                if (i4 > bArr.length - iZza) {
                    throw zzkq.zzdi();
                }
                if (i4 == 0) {
                    zzmyVar.zzb(i, zzjc.zznq);
                } else {
                    zzmyVar.zzb(i, zzjc.zzb(bArr, iZza, i4));
                }
                return iZza + i4;
            case 3:
                zzmy zzmyVarZzfb = zzmy.zzfb();
                int i5 = (i & (-8)) | 4;
                int i6 = 0;
                int iZza2 = i2;
                while (iZza2 < i3) {
                    int iZza3 = zza(bArr, iZza2, zzizVar);
                    i6 = zzizVar.zznk;
                    if (i6 != i5) {
                        iZza2 = zza(i6, bArr, iZza3, i3, zzmyVarZzfb, zzizVar);
                    } else {
                        iZza2 = iZza3;
                        if (iZza2 <= i3 || i6 != i5) {
                            throw zzkq.zzdm();
                        }
                        zzmyVar.zzb(i, zzmyVarZzfb);
                        return iZza2;
                    }
                }
                if (iZza2 <= i3) {
                }
                throw zzkq.zzdm();
            case 4:
            default:
                throw zzkq.zzdk();
            case 5:
                zzmyVar.zzb(i, Integer.valueOf(zza(bArr, i2)));
                return i2 + 4;
        }
    }

    static int zza(int i, byte[] bArr, int i2, int i3, zziz zzizVar) throws zzkq {
        if ((i >>> 3) == 0) {
            throw zzkq.zzdk();
        }
        switch (i & 7) {
            case 0:
                return zzb(bArr, i2, zzizVar);
            case 1:
                return i2 + 8;
            case 2:
                return zza(bArr, i2, zzizVar) + zzizVar.zznk;
            case 3:
                int i4 = (i & (-8)) | 4;
                int i5 = 0;
                int iZza = i2;
                while (iZza < i3) {
                    iZza = zza(bArr, iZza, zzizVar);
                    i5 = zzizVar.zznk;
                    if (i5 != i4) {
                        iZza = zza(i5, bArr, iZza, i3, zzizVar);
                    } else {
                        if (iZza <= i3 || i5 != i4) {
                            throw zzkq.zzdm();
                        }
                        return iZza;
                    }
                }
                if (iZza <= i3) {
                }
                throw zzkq.zzdm();
            case 4:
            default:
                throw zzkq.zzdk();
            case 5:
                return i2 + 4;
        }
    }
}
