package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzcu extends zzct {
    private final /* synthetic */ boolean zzkb;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzcu(zzcr zzcrVar, GoogleApiClient googleApiClient, boolean z) {
        super(googleApiClient, null);
        this.zzkb = z;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zze(this, this.zzkb);
    }
}
