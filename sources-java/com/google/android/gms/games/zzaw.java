package com.google.android.gms.games;

import androidx.annotation.NonNull;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzaw implements com.google.android.gms.games.internal.zzbj<Players.LoadPlayersResult> {
    zzaw() {
    }

    @Override // com.google.android.gms.games.internal.zzbj
    public final /* synthetic */ void zza(@NonNull Players.LoadPlayersResult loadPlayersResult) {
        Players.LoadPlayersResult loadPlayersResult2 = loadPlayersResult;
        if (loadPlayersResult2.getPlayers() != null) {
            loadPlayersResult2.getPlayers().release();
        }
    }
}
