package com.google.android.gms.games.internal;

/* JADX INFO: Add missing generic type declarations: [T] */
/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzu<T> extends zzg.zzx<T> {
    private final /* synthetic */ zzg.zzao zzhk;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzu(zzg.zzao zzaoVar) {
        super(null);
        this.zzhk = zzaoVar;
    }

    @Override // com.google.android.gms.common.api.internal.ListenerHolder.Notifier
    public final void notifyListener(T t) {
        this.zzhk.accept(t);
    }
}
