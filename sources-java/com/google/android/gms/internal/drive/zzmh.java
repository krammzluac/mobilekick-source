package com.google.android.gms.internal.drive;

import java.io.IOException;
import java.util.Iterator;
import java.util.List;
import java.util.RandomAccess;

/* JADX INFO: loaded from: classes.dex */
final class zzmh {
    private static final Class<?> zzuz = zzep();
    private static final zzmx<?, ?> zzva = zzf(false);
    private static final zzmx<?, ?> zzvb = zzf(true);
    private static final zzmx<?, ?> zzvc = new zzmz();

    public static void zzg(Class<?> cls) {
        if (!zzkk.class.isAssignableFrom(cls) && zzuz != null && !zzuz.isAssignableFrom(cls)) {
            throw new IllegalArgumentException("Message classes must extend GeneratedMessage or GeneratedMessageLite");
        }
    }

    public static void zza(int i, List<Double> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzg(i, list, z);
        }
    }

    public static void zzb(int i, List<Float> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzf(i, list, z);
        }
    }

    public static void zzc(int i, List<Long> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzc(i, list, z);
        }
    }

    public static void zzd(int i, List<Long> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzd(i, list, z);
        }
    }

    public static void zze(int i, List<Long> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzn(i, list, z);
        }
    }

    public static void zzf(int i, List<Long> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zze(i, list, z);
        }
    }

    public static void zzg(int i, List<Long> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzl(i, list, z);
        }
    }

    public static void zzh(int i, List<Integer> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zza(i, list, z);
        }
    }

    public static void zzi(int i, List<Integer> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzj(i, list, z);
        }
    }

    public static void zzj(int i, List<Integer> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzm(i, list, z);
        }
    }

    public static void zzk(int i, List<Integer> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzb(i, list, z);
        }
    }

    public static void zzl(int i, List<Integer> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzk(i, list, z);
        }
    }

    public static void zzm(int i, List<Integer> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzh(i, list, z);
        }
    }

    public static void zzn(int i, List<Boolean> list, zzns zznsVar, boolean z) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzi(i, list, z);
        }
    }

    public static void zza(int i, List<String> list, zzns zznsVar) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zza(i, list);
        }
    }

    public static void zzb(int i, List<zzjc> list, zzns zznsVar) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzb(i, list);
        }
    }

    public static void zza(int i, List<?> list, zzns zznsVar, zzmf zzmfVar) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zza(i, list, zzmfVar);
        }
    }

    public static void zzb(int i, List<?> list, zzns zznsVar, zzmf zzmfVar) throws IOException {
        if (list != null && !list.isEmpty()) {
            zznsVar.zzb(i, list, zzmfVar);
        }
    }

    static int zza(List<Long> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzle) {
            zzle zzleVar = (zzle) list;
            int iZzo = 0;
            for (int i = 0; i < size; i++) {
                iZzo += zzjr.zzo(zzleVar.getLong(i));
            }
            return iZzo;
        }
        int iZzo2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzo2 += zzjr.zzo(list.get(i2).longValue());
        }
        return iZzo2;
    }

    static int zzo(int i, List<Long> list, boolean z) {
        if (list.size() == 0) {
            return 0;
        }
        return zza(list) + (list.size() * zzjr.zzab(i));
    }

    static int zzb(List<Long> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzle) {
            zzle zzleVar = (zzle) list;
            int iZzp = 0;
            for (int i = 0; i < size; i++) {
                iZzp += zzjr.zzp(zzleVar.getLong(i));
            }
            return iZzp;
        }
        int iZzp2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzp2 += zzjr.zzp(list.get(i2).longValue());
        }
        return iZzp2;
    }

    static int zzp(int i, List<Long> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (size * zzjr.zzab(i)) + zzb(list);
    }

    static int zzc(List<Long> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzle) {
            zzle zzleVar = (zzle) list;
            int iZzq = 0;
            for (int i = 0; i < size; i++) {
                iZzq += zzjr.zzq(zzleVar.getLong(i));
            }
            return iZzq;
        }
        int iZzq2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzq2 += zzjr.zzq(list.get(i2).longValue());
        }
        return iZzq2;
    }

    static int zzq(int i, List<Long> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (size * zzjr.zzab(i)) + zzc(list);
    }

    static int zzd(List<Integer> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzkl) {
            zzkl zzklVar = (zzkl) list;
            int iZzah = 0;
            for (int i = 0; i < size; i++) {
                iZzah += zzjr.zzah(zzklVar.getInt(i));
            }
            return iZzah;
        }
        int iZzah2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzah2 += zzjr.zzah(list.get(i2).intValue());
        }
        return iZzah2;
    }

    static int zzr(int i, List<Integer> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (size * zzjr.zzab(i)) + zzd(list);
    }

    static int zze(List<Integer> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzkl) {
            zzkl zzklVar = (zzkl) list;
            int iZzac = 0;
            for (int i = 0; i < size; i++) {
                iZzac += zzjr.zzac(zzklVar.getInt(i));
            }
            return iZzac;
        }
        int iZzac2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzac2 += zzjr.zzac(list.get(i2).intValue());
        }
        return iZzac2;
    }

    static int zzs(int i, List<Integer> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (size * zzjr.zzab(i)) + zze(list);
    }

    static int zzf(List<Integer> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzkl) {
            zzkl zzklVar = (zzkl) list;
            int iZzad = 0;
            for (int i = 0; i < size; i++) {
                iZzad += zzjr.zzad(zzklVar.getInt(i));
            }
            return iZzad;
        }
        int iZzad2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzad2 += zzjr.zzad(list.get(i2).intValue());
        }
        return iZzad2;
    }

    static int zzt(int i, List<Integer> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (size * zzjr.zzab(i)) + zzf(list);
    }

    static int zzg(List<Integer> list) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        if (list instanceof zzkl) {
            zzkl zzklVar = (zzkl) list;
            int iZzae = 0;
            for (int i = 0; i < size; i++) {
                iZzae += zzjr.zzae(zzklVar.getInt(i));
            }
            return iZzae;
        }
        int iZzae2 = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzae2 += zzjr.zzae(list.get(i2).intValue());
        }
        return iZzae2;
    }

    static int zzu(int i, List<Integer> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return (size * zzjr.zzab(i)) + zzg(list);
    }

    static int zzh(List<?> list) {
        return list.size() << 2;
    }

    static int zzv(int i, List<?> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return zzjr.zzj(i, 0) * size;
    }

    static int zzi(List<?> list) {
        return list.size() << 3;
    }

    static int zzw(int i, List<?> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return size * zzjr.zzg(i, 0L);
    }

    static int zzj(List<?> list) {
        return list.size();
    }

    static int zzx(int i, List<?> list, boolean z) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        return size * zzjr.zzc(i, true);
    }

    static int zzc(int i, List<?> list) {
        int iZzm;
        int iZzm2;
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iZzab = zzjr.zzab(i) * size;
        if (list instanceof zzkz) {
            zzkz zzkzVar = (zzkz) list;
            int i2 = 0;
            while (i2 < size) {
                Object objZzao = zzkzVar.zzao(i2);
                if (objZzao instanceof zzjc) {
                    iZzm2 = zzjr.zzb((zzjc) objZzao);
                } else {
                    iZzm2 = zzjr.zzm((String) objZzao);
                }
                i2++;
                iZzab = iZzm2 + iZzab;
            }
            return iZzab;
        }
        int i3 = 0;
        while (i3 < size) {
            Object obj = list.get(i3);
            if (obj instanceof zzjc) {
                iZzm = zzjr.zzb((zzjc) obj);
            } else {
                iZzm = zzjr.zzm((String) obj);
            }
            i3++;
            iZzab = iZzm + iZzab;
        }
        return iZzab;
    }

    static int zzc(int i, Object obj, zzmf zzmfVar) {
        return obj instanceof zzkx ? zzjr.zza(i, (zzkx) obj) : zzjr.zzb(i, (zzlq) obj, zzmfVar);
    }

    static int zzc(int i, List<?> list, zzmf zzmfVar) {
        int iZza;
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iZzab = zzjr.zzab(i) * size;
        int i2 = 0;
        while (i2 < size) {
            Object obj = list.get(i2);
            if (obj instanceof zzkx) {
                iZza = zzjr.zza((zzkx) obj);
            } else {
                iZza = zzjr.zza((zzlq) obj, zzmfVar);
            }
            i2++;
            iZzab = iZza + iZzab;
        }
        return iZzab;
    }

    static int zzd(int i, List<zzjc> list) {
        int i2 = 0;
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iZzab = zzjr.zzab(i) * size;
        while (true) {
            int i3 = i2;
            if (i3 >= list.size()) {
                return iZzab;
            }
            iZzab += zzjr.zzb(list.get(i3));
            i2 = i3 + 1;
        }
    }

    static int zzd(int i, List<zzlq> list, zzmf zzmfVar) {
        int size = list.size();
        if (size == 0) {
            return 0;
        }
        int iZzc = 0;
        for (int i2 = 0; i2 < size; i2++) {
            iZzc += zzjr.zzc(i, list.get(i2), zzmfVar);
        }
        return iZzc;
    }

    public static zzmx<?, ?> zzem() {
        return zzva;
    }

    public static zzmx<?, ?> zzen() {
        return zzvb;
    }

    public static zzmx<?, ?> zzeo() {
        return zzvc;
    }

    private static zzmx<?, ?> zzf(boolean z) {
        try {
            Class<?> clsZzeq = zzeq();
            if (clsZzeq == null) {
                return null;
            }
            return (zzmx) clsZzeq.getConstructor(Boolean.TYPE).newInstance(Boolean.valueOf(z));
        } catch (Throwable th) {
            return null;
        }
    }

    private static Class<?> zzep() {
        try {
            return Class.forName("com.google.protobuf.GeneratedMessage");
        } catch (Throwable th) {
            return null;
        }
    }

    private static Class<?> zzeq() {
        try {
            return Class.forName("com.google.protobuf.UnknownFieldSetSchema");
        } catch (Throwable th) {
            return null;
        }
    }

    static boolean zzd(Object obj, Object obj2) {
        return obj == obj2 || (obj != null && obj.equals(obj2));
    }

    static <T> void zza(zzll zzllVar, T t, T t2, long j) {
        zznd.zza(t, j, zzllVar.zzb(zznd.zzo(t, j), zznd.zzo(t2, j)));
    }

    /* JADX WARN: Multi-variable type inference failed */
    static <T, FT extends zzkd<FT>> void zza(zzjy<FT> zzjyVar, T t, T t2) {
        zzkb<T> zzkbVarZzb = zzjyVar.zzb(t2);
        if (!zzkbVarZzb.zzos.isEmpty()) {
            zzjyVar.zzc(t).zza(zzkbVarZzb);
        }
    }

    static <T, UT, UB> void zza(zzmx<UT, UB> zzmxVar, T t, T t2) {
        zzmxVar.zze(t, zzmxVar.zzg(zzmxVar.zzr(t), zzmxVar.zzr(t2)));
    }

    static <UT, UB> UB zza(int i, List<Integer> list, zzko zzkoVar, UB ub, zzmx<UT, UB> zzmxVar) {
        Object objZza;
        int i2;
        if (zzkoVar != null) {
            if (list instanceof RandomAccess) {
                int size = list.size();
                int i3 = 0;
                int i4 = 0;
                objZza = ub;
                while (i3 < size) {
                    int iIntValue = list.get(i3).intValue();
                    if (zzkoVar.zzan(iIntValue)) {
                        if (i3 != i4) {
                            list.set(i4, Integer.valueOf(iIntValue));
                        }
                        i2 = i4 + 1;
                    } else {
                        objZza = zza(i, iIntValue, objZza, zzmxVar);
                        i2 = i4;
                    }
                    i3++;
                    i4 = i2;
                }
                if (i4 != size) {
                    list.subList(i4, size).clear();
                }
            } else {
                Iterator<Integer> it = list.iterator();
                while (it.hasNext()) {
                    int iIntValue2 = it.next().intValue();
                    if (!zzkoVar.zzan(iIntValue2)) {
                        ub = (UB) zza(i, iIntValue2, ub, zzmxVar);
                        it.remove();
                    }
                }
                objZza = ub;
            }
            return (UB) objZza;
        }
        return ub;
    }

    private static <UT, UB> UB zza(int i, int i2, UB ub, zzmx<UT, UB> zzmxVar) {
        if (ub == null) {
            ub = zzmxVar.zzez();
        }
        zzmxVar.zza(ub, i, i2);
        return ub;
    }
}
