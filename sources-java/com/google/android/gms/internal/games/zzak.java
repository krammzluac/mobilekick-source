package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzak extends zzal {
    private final /* synthetic */ String zzf;
    private final /* synthetic */ int zzg;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzak(zzaf zzafVar, GoogleApiClient googleApiClient, String str, int i) {
        super(googleApiClient, null);
        this.zzf = str;
        this.zzg = i;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    public final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zza(this.zzf, this.zzg);
    }
}
