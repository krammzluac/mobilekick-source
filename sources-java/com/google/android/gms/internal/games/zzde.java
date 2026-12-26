package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzde extends zzdm {
    private final /* synthetic */ String zzfa;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzde(zzcv zzcvVar, GoogleApiClient googleApiClient, String str) {
        super(googleApiClient, null);
        this.zzfa = str;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zze(this, this.zzfa);
    }
}
