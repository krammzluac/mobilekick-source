package com.google.android.gms.internal.games;

import com.google.android.gms.common.api.Status;
import com.google.android.gms.games.multiplayer.turnbased.TurnBasedMultiplayer;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzdh implements TurnBasedMultiplayer.CancelMatchResult {
    private final /* synthetic */ Status zzba;
    private final /* synthetic */ zzdi zzlc;

    zzdh(zzdi zzdiVar, Status status) {
        this.zzlc = zzdiVar;
        this.zzba = status;
    }

    @Override // com.google.android.gms.common.api.Result
    public final Status getStatus() {
        return this.zzba;
    }

    @Override // com.google.android.gms.games.multiplayer.turnbased.TurnBasedMultiplayer.CancelMatchResult
    public final String getMatchId() {
        return this.zzlc.zzft;
    }
}
