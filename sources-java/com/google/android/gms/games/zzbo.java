package com.google.android.gms.games;

import android.os.RemoteException;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzbo extends com.google.android.gms.internal.games.zzar<Void> {
    final /* synthetic */ zzbl zzdw;

    zzbo(zzbl zzblVar) {
        this.zzdw = zzblVar;
    }

    @Override // com.google.android.gms.internal.games.zzar
    protected final void zza(com.google.android.gms.games.internal.zzg zzgVar, TaskCompletionSource<Void> taskCompletionSource) throws RemoteException {
        this.zzdw.zzdt.notifyListener(new zzbn(this));
        taskCompletionSource.setResult(null);
    }
}
