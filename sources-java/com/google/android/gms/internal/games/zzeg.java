package com.google.android.gms.internal.games;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzeg implements Runnable {
    private final /* synthetic */ zzed zzlk;

    zzeg(zzed zzedVar) {
        this.zzlk = zzedVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        this.zzlk.zzcv();
    }
}
