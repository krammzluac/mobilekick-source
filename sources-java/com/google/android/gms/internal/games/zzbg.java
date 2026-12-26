package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.games.leaderboard.LeaderboardScoreBuffer;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzbg extends zzbm {
    private final /* synthetic */ int zzkj;
    private final /* synthetic */ LeaderboardScoreBuffer zzkk;
    private final /* synthetic */ int zzkl;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzbg(zzba zzbaVar, GoogleApiClient googleApiClient, LeaderboardScoreBuffer leaderboardScoreBuffer, int i, int i2) {
        super(googleApiClient, null);
        this.zzkk = leaderboardScoreBuffer;
        this.zzkj = i;
        this.zzkl = i2;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zza(this, this.zzkk, this.zzkj, this.zzkl);
    }
}
