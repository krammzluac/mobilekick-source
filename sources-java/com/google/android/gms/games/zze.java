package com.google.android.gms.games;

import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zze extends Games.zza {
    zze() {
        super(null);
    }

    @Override // com.google.android.gms.common.api.Api.BaseClientBuilder
    public final /* synthetic */ List getImpliedScopes(Object obj) {
        return Collections.singletonList(Games.SCOPE_GAMES);
    }
}
