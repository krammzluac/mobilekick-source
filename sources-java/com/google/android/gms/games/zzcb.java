package com.google.android.gms.games;

import androidx.annotation.NonNull;
import com.google.android.gms.common.api.Status;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzcb implements com.google.android.gms.games.internal.zzbi {
    zzcb() {
    }

    @Override // com.google.android.gms.games.internal.zzbi
    public final boolean zzb(@NonNull Status status) {
        return status.isSuccess() || status.getStatusCode() == 4004;
    }
}
