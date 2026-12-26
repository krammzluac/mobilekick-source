package com.google.android.gms.games;

import android.content.Intent;
import android.os.RemoteException;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzcq extends com.google.android.gms.internal.games.zzar<Intent> {
    private final /* synthetic */ int zzdq;
    private final /* synthetic */ int zzdr;
    private final /* synthetic */ boolean zzds;

    zzcq(TurnBasedMultiplayerClient turnBasedMultiplayerClient, int i, int i2, boolean z) {
        this.zzdq = i;
        this.zzdr = i2;
        this.zzds = z;
    }

    @Override // com.google.android.gms.internal.games.zzar
    protected final void zza(com.google.android.gms.games.internal.zzg zzgVar, TaskCompletionSource<Intent> taskCompletionSource) throws RemoteException {
        taskCompletionSource.setResult(zzgVar.zza(this.zzdq, this.zzdr, this.zzds));
    }
}
