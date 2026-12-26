package com.google.android.gms.games;

import android.app.Activity;
import android.content.Context;
import androidx.annotation.NonNull;
import com.google.android.gms.common.internal.PendingResultUtil;
import com.google.android.gms.tasks.Task;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public class GamesMetadataClient extends com.google.android.gms.internal.games.zzad {
    private static final PendingResultUtil.ResultConverter<GamesMetadata.LoadGamesResult, Game> zzbd = new zzq();
    private static final com.google.android.gms.games.internal.zzbj<GamesMetadata.LoadGamesResult> zzbe = new zzs();

    GamesMetadataClient(@NonNull Context context, @NonNull Games.GamesOptions gamesOptions) {
        super(context, gamesOptions);
    }

    GamesMetadataClient(@NonNull Activity activity, @NonNull Games.GamesOptions gamesOptions) {
        super(activity, gamesOptions);
    }

    public Task<Game> getCurrentGame() {
        return doRead(new zzr(this));
    }

    public Task<AnnotatedData<Game>> loadGame() {
        return com.google.android.gms.games.internal.zzbb.zza(Games.GamesMetadata.loadGame(asGoogleApiClient()), zzbd, zzbe);
    }
}
