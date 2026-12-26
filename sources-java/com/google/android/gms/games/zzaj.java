package com.google.android.gms.games;

import androidx.annotation.NonNull;
import com.google.android.gms.games.leaderboard.Leaderboards;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzaj implements com.google.android.gms.games.internal.zzbj<Leaderboards.LeaderboardMetadataResult> {
    zzaj() {
    }

    @Override // com.google.android.gms.games.internal.zzbj
    public final /* synthetic */ void zza(@NonNull Leaderboards.LeaderboardMetadataResult leaderboardMetadataResult) {
        Leaderboards.LeaderboardMetadataResult leaderboardMetadataResult2 = leaderboardMetadataResult;
        if (leaderboardMetadataResult2.getLeaderboards() != null) {
            leaderboardMetadataResult2.getLeaderboards().release();
        }
    }
}
