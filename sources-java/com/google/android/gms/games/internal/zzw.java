package com.google.android.gms.games.internal;

import com.google.android.gms.common.data.DataHolder;
import java.util.ArrayList;

/* JADX INFO: Add missing generic type declarations: [T] */
/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzw<T> extends zzg.zzx<T> {
    private final /* synthetic */ DataHolder zzhj;
    private final /* synthetic */ zzg.zzar zzhm;
    private final /* synthetic */ ArrayList zzhn;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzw(zzg.zzar zzarVar, DataHolder dataHolder, ArrayList arrayList) {
        super(null);
        this.zzhm = zzarVar;
        this.zzhj = dataHolder;
        this.zzhn = arrayList;
    }

    @Override // com.google.android.gms.common.api.internal.ListenerHolder.Notifier
    public final void notifyListener(T t) {
        this.zzhm.zza(t, zzg.zzay(this.zzhj), this.zzhn);
    }
}
