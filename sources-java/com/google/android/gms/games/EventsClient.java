package com.google.android.gms.games;

import android.app.Activity;
import android.content.Context;
import androidx.annotation.IntRange;
import androidx.annotation.NonNull;
import com.google.android.gms.common.internal.PendingResultUtil;
import com.google.android.gms.games.event.EventBuffer;
import com.google.android.gms.games.event.Events;
import com.google.android.gms.nearby.connection.Connections;
import com.google.android.gms.tasks.Task;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public class EventsClient extends com.google.android.gms.internal.games.zzad {
    private static final PendingResultUtil.ResultConverter<Events.LoadEventsResult, EventBuffer> zzh = new zzb();

    EventsClient(@NonNull Context context, @NonNull Games.GamesOptions gamesOptions) {
        super(context, gamesOptions);
    }

    EventsClient(@NonNull Activity activity, @NonNull Games.GamesOptions gamesOptions) {
        super(activity, gamesOptions);
    }

    public Task<AnnotatedData<EventBuffer>> load(boolean z) {
        return com.google.android.gms.games.internal.zzbb.zzb(Games.Events.load(asGoogleApiClient(), z), zzh);
    }

    public Task<AnnotatedData<EventBuffer>> loadByIds(boolean z, @NonNull String... strArr) {
        return com.google.android.gms.games.internal.zzbb.zzb(Games.Events.loadByIds(asGoogleApiClient(), z, strArr), zzh);
    }

    public void increment(@NonNull String str, @IntRange(from = Connections.DURATION_INDEFINITE) int i) {
        doWrite(new zza(this, str, i));
    }
}
