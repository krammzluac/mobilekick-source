package com.google.android.gms.auth.api.signin.internal;

import android.os.RemoteException;
import com.google.android.gms.common.api.Status;

/* JADX INFO: compiled from: com.google.android.gms:play-services-auth@@18.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzk extends zzd {
    private final /* synthetic */ zzl zzcg;

    zzk(zzl zzlVar) {
        this.zzcg = zzlVar;
    }

    @Override // com.google.android.gms.auth.api.signin.internal.zzd, com.google.android.gms.auth.api.signin.internal.zzt
    public final void zze(Status status) throws RemoteException {
        this.zzcg.setResult(status);
    }
}
