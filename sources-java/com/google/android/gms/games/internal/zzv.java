package com.google.android.gms.games.internal;

import com.google.android.gms.common.data.DataHolder;

/* JADX INFO: Add missing generic type declarations: [T] */
/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzv<T> extends zzg.zzx<T> {
    private final /* synthetic */ DataHolder zzhj;
    private final /* synthetic */ zzg.zzav zzhl;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzv(zzg.zzav zzavVar, DataHolder dataHolder) {
        super(null);
        this.zzhl = zzavVar;
        this.zzhj = dataHolder;
    }

    @Override // com.google.android.gms.common.api.internal.ListenerHolder.Notifier
    public final void notifyListener(T t) {
        this.zzhl.zza(t, this.zzhj.getStatusCode(), zzg.zzay(this.zzhj));
    }
}
