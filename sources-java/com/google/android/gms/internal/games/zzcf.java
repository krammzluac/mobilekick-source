package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzcf extends zzcp {
    private final /* synthetic */ String zzko;
    private final /* synthetic */ boolean zzkp;
    private final /* synthetic */ int zzkq;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzcf(zzcd zzcdVar, GoogleApiClient googleApiClient, String str, boolean z, int i) {
        super(googleApiClient, null);
        this.zzko = str;
        this.zzkp = z;
        this.zzkq = i;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zza(this, this.zzko, this.zzkp, this.zzkq);
    }
}
