package com.google.android.gms.games.internal;

import com.google.android.gms.common.data.DataHolder;

/* JADX INFO: Add missing generic type declarations: [T] */
/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzt<T> extends zzg.zzx<T> {
    private final /* synthetic */ zzg.zzaq zzhi;
    private final /* synthetic */ DataHolder zzhj;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzt(zzg.zzaq zzaqVar, DataHolder dataHolder) {
        super(null);
        this.zzhi = zzaqVar;
        this.zzhj = dataHolder;
    }

    @Override // com.google.android.gms.common.api.internal.ListenerHolder.Notifier
    public final void notifyListener(T t) {
        this.zzhi.zza(t, zzg.zzay(this.zzhj));
    }
}
