package com.google.android.gms.internal.games;

import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public abstract class zzef {
    private final AtomicReference<zzed> zzlj = new AtomicReference<>();

    protected abstract zzed zzba();

    public final void flush() {
        zzed zzedVar = this.zzlj.get();
        if (zzedVar != null) {
            zzedVar.flush();
        }
    }

    public final void zza(String str, int i) {
        zzed zzedVarZzba = this.zzlj.get();
        if (zzedVarZzba == null) {
            zzedVarZzba = zzba();
            if (!this.zzlj.compareAndSet(null, zzedVarZzba)) {
                zzedVarZzba = this.zzlj.get();
            }
        }
        zzedVarZzba.zzg(str, i);
    }
}
