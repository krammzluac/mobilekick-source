package com.google.android.gms.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzg extends Games.zzc {
    private final /* synthetic */ String zzam;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzg(GoogleApiClient googleApiClient, String str) {
        super(googleApiClient, null);
        this.zzam = str;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zza(this.zzam, this);
    }
}
