package com.google.android.gms.games.internal;

import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.games.video.Videos;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzs extends zzg.zzu<Videos.CaptureOverlayStateListener> {
    zzs(ListenerHolder listenerHolder) {
        super(listenerHolder);
    }

    @Override // com.google.android.gms.games.internal.zzb, com.google.android.gms.games.internal.zzbn
    public final void onCaptureOverlayStateChanged(final int i) {
        zzc(new zzg.zzao(i) { // from class: com.google.android.gms.games.internal.zzr
            private final int zzhh;

            {
                this.zzhh = i;
            }

            @Override // com.google.android.gms.games.internal.zzg.zzao
            public final void accept(Object obj) {
                ((Videos.CaptureOverlayStateListener) obj).onCaptureOverlayStateChanged(this.zzhh);
            }
        });
    }
}
