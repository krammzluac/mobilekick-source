package com.google.android.gms.games;

import androidx.annotation.Nullable;
import com.google.android.gms.common.api.Result;
import com.google.android.gms.common.internal.PendingResultUtil;
import com.google.android.gms.games.snapshot.Snapshot;
import com.google.android.gms.games.snapshot.Snapshots;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
final class zzbr implements PendingResultUtil.ResultConverter<Snapshots.OpenSnapshotResult, SnapshotsClient.DataOrConflict<Snapshot>> {
    zzbr() {
    }

    @Override // com.google.android.gms.common.internal.PendingResultUtil.ResultConverter
    public final /* synthetic */ SnapshotsClient.DataOrConflict<Snapshot> convert(@Nullable Result result) {
        Snapshots.OpenSnapshotResult openSnapshotResult = (Snapshots.OpenSnapshotResult) result;
        if (openSnapshotResult == null) {
            return null;
        }
        Snapshot snapshotFreeze = openSnapshotResult.getSnapshot() != null ? openSnapshotResult.getSnapshot().freeze() : null;
        if (openSnapshotResult.getStatus().getStatusCode() == 0) {
            return new SnapshotsClient.DataOrConflict<>(snapshotFreeze, null);
        }
        if (openSnapshotResult.getStatus().getStatusCode() != 4004) {
            return null;
        }
        SnapshotsClient.SnapshotConflict snapshotConflict = (snapshotFreeze == null || openSnapshotResult.getConflictId() == null || openSnapshotResult.getConflictingSnapshot() == null || openSnapshotResult.getResolutionSnapshotContents() == null) ? null : new SnapshotsClient.SnapshotConflict(snapshotFreeze, openSnapshotResult.getConflictId(), openSnapshotResult.getConflictingSnapshot().freeze(), openSnapshotResult.getResolutionSnapshotContents());
        if (snapshotConflict != null) {
            return new SnapshotsClient.DataOrConflict<>(null, snapshotConflict);
        }
        return null;
    }
}
