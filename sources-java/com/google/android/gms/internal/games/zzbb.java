package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzbb extends zzbk {
    private final /* synthetic */ String zzbo;
    private final /* synthetic */ int zzkh;
    private final /* synthetic */ int zzki;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzbb(zzba zzbaVar, GoogleApiClient googleApiClient, String str, int i, int i2) {
        super(googleApiClient, null);
        this.zzbo = str;
        this.zzkh = i;
        this.zzki = i2;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zza(this, (String) null, this.zzbo, this.zzkh, this.zzki);
    }
}
