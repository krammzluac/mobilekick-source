package com.google.android.gms.games;

import androidx.annotation.NonNull;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzs implements com.google.android.gms.games.internal.zzbj<GamesMetadata.LoadGamesResult> {
    zzs() {
    }

    @Override // com.google.android.gms.games.internal.zzbj
    public final /* synthetic */ void zza(@NonNull GamesMetadata.LoadGamesResult loadGamesResult) {
        GamesMetadata.LoadGamesResult loadGamesResult2 = loadGamesResult;
        if (loadGamesResult2.getGames() != null) {
            loadGamesResult2.getGames().release();
        }
    }
}
