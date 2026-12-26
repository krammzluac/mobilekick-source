package com.google.android.gms.internal.drive;

import android.os.RemoteException;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.internal.ICancelToken;
import com.google.android.gms.drive.events.ListenerToken;

/* JADX INFO: loaded from: classes.dex */
public final class zzg implements ListenerToken {
    private final ListenerHolder.ListenerKey zzcy;
    private ICancelToken zzcz = null;

    public zzg(ListenerHolder.ListenerKey listenerKey) {
        this.zzcy = listenerKey;
    }

    public final ListenerHolder.ListenerKey zzad() {
        return this.zzcy;
    }

    public final void setCancelToken(ICancelToken iCancelToken) {
        this.zzcz = iCancelToken;
    }

    public final boolean cancel() {
        if (this.zzcz != null) {
            try {
                this.zzcz.cancel();
                return true;
            } catch (RemoteException e) {
            }
        }
        return false;
    }
}
