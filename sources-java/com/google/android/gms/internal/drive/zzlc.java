package com.google.android.gms.internal.drive;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
final class zzlc extends zzla {
    private static final Class<?> zzto = Collections.unmodifiableList(Collections.emptyList()).getClass();

    private zzlc() {
        super();
    }

    @Override // com.google.android.gms.internal.drive.zzla
    final void zza(Object obj, long j) {
        Object objUnmodifiableList;
        List list = (List) zznd.zzo(obj, j);
        if (list instanceof zzkz) {
            objUnmodifiableList = ((zzkz) list).zzds();
        } else {
            if (zzto.isAssignableFrom(list.getClass())) {
                return;
            }
            if ((list instanceof zzmc) && (list instanceof zzkp)) {
                if (((zzkp) list).zzbo()) {
                    ((zzkp) list).zzbp();
                    return;
                }
                return;
            }
            objUnmodifiableList = Collections.unmodifiableList(list);
        }
        zznd.zza(obj, j, objUnmodifiableList);
    }

    @Override // com.google.android.gms.internal.drive.zzla
    final <E> void zza(Object obj, Object obj2, long j) {
        List list;
        List arrayList;
        List listZzb = zzb(obj2, j);
        int size = listZzb.size();
        List listZzb2 = zzb(obj, j);
        if (listZzb2.isEmpty()) {
            if (listZzb2 instanceof zzkz) {
                arrayList = new zzky(size);
            } else if ((listZzb2 instanceof zzmc) && (listZzb2 instanceof zzkp)) {
                arrayList = ((zzkp) listZzb2).zzr(size);
            } else {
                arrayList = new ArrayList(size);
            }
            zznd.zza(obj, j, arrayList);
            list = arrayList;
        } else if (zzto.isAssignableFrom(listZzb2.getClass())) {
            ArrayList arrayList2 = new ArrayList(size + listZzb2.size());
            arrayList2.addAll(listZzb2);
            zznd.zza(obj, j, arrayList2);
            list = arrayList2;
        } else if (listZzb2 instanceof zzna) {
            zzky zzkyVar = new zzky(size + listZzb2.size());
            zzkyVar.addAll((zzna) listZzb2);
            zznd.zza(obj, j, zzkyVar);
            list = zzkyVar;
        } else {
            boolean z = listZzb2 instanceof zzmc;
            list = listZzb2;
            if (z) {
                boolean z2 = listZzb2 instanceof zzkp;
                list = listZzb2;
                if (z2) {
                    boolean zZzbo = ((zzkp) listZzb2).zzbo();
                    list = listZzb2;
                    if (!zZzbo) {
                        zzkp<E> zzkpVarZzr = ((zzkp) listZzb2).zzr(listZzb2.size() + size);
                        zznd.zza(obj, j, zzkpVarZzr);
                        list = zzkpVarZzr;
                    }
                }
            }
        }
        int size2 = list.size();
        int size3 = listZzb.size();
        if (size2 > 0 && size3 > 0) {
            list.addAll(listZzb);
        }
        if (size2 <= 0) {
            list = listZzb;
        }
        zznd.zza(obj, j, list);
    }

    private static <E> List<E> zzb(Object obj, long j) {
        return (List) zznd.zzo(obj, j);
    }
}
