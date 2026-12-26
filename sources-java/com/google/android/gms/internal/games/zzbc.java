package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzbc extends zzbi {
    private final /* synthetic */ String zzbo;
    private final /* synthetic */ boolean zzkb;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzbc(zzba zzbaVar, GoogleApiClient googleApiClient, String str, boolean z) {
        super(googleApiClient, null);
        this.zzbo = str;
        this.zzkb = z;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zzb(this, this.zzbo, this.zzkb);
    }
}
