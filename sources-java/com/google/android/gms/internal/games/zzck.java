package com.google.android.gms.internal.games;

import android.os.RemoteException;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.games.snapshot.SnapshotContents;
import com.google.android.gms.games.snapshot.SnapshotMetadataChange;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzck extends zzcp {
    private final /* synthetic */ SnapshotMetadataChange zzks;
    private final /* synthetic */ String zzkt;
    private final /* synthetic */ String zzku;
    private final /* synthetic */ SnapshotContents zzkv;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    zzck(zzcd zzcdVar, GoogleApiClient googleApiClient, String str, String str2, SnapshotMetadataChange snapshotMetadataChange, SnapshotContents snapshotContents) {
        super(googleApiClient, null);
        this.zzkt = str;
        this.zzku = str2;
        this.zzks = snapshotMetadataChange;
        this.zzkv = snapshotContents;
    }

    @Override // com.google.android.gms.common.api.internal.BaseImplementation.ApiMethodImpl
    protected final /* synthetic */ void doExecute(Api.AnyClient anyClient) throws RemoteException {
        ((com.google.android.gms.games.internal.zzg) anyClient).zza(this, this.zzkt, this.zzku, this.zzks, this.zzkv);
    }
}
