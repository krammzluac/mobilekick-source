package com.google.android.gms.internal.games;

import java.lang.ref.Reference;
import java.lang.ref.ReferenceQueue;
import java.util.List;
import java.util.Vector;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzek {
    private final ConcurrentHashMap<zzen, List<Throwable>> zzss = new ConcurrentHashMap<>(16, 0.75f, 10);
    private final ReferenceQueue<Throwable> zzst = new ReferenceQueue<>();

    zzek() {
    }

    public final List<Throwable> zza(Throwable th, boolean z) {
        Reference<? extends Throwable> referencePoll = this.zzst.poll();
        while (referencePoll != null) {
            this.zzss.remove(referencePoll);
            referencePoll = this.zzst.poll();
        }
        List<Throwable> list = this.zzss.get(new zzen(th, null));
        if (list == null) {
            Vector vector = new Vector(2);
            List<Throwable> listPutIfAbsent = this.zzss.putIfAbsent(new zzen(th, this.zzst), vector);
            return listPutIfAbsent == null ? vector : listPutIfAbsent;
        }
        return list;
    }
}
