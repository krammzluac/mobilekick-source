package com.google.android.gms.games.internal;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.UnregisterListenerMethod;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public abstract class zzbk<L> extends UnregisterListenerMethod<zzg, L> {
    protected zzbk(ListenerHolder.ListenerKey<L> listenerKey) {
        super(listenerKey);
    }

    protected abstract void zzb(zzg zzgVar, TaskCompletionSource<Boolean> taskCompletionSource) throws RemoteException;

    @Override // com.google.android.gms.common.api.internal.UnregisterListenerMethod
    protected /* synthetic */ void unregisterListener(Api.AnyClient anyClient, TaskCompletionSource taskCompletionSource) throws RemoteException {
        try {
            zzb((zzg) anyClient, taskCompletionSource);
        } catch (SecurityException e) {
            taskCompletionSource.trySetException(e);
        }
    }
}
