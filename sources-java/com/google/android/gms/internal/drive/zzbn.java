package com.google.android.gms.internal.drive;

import androidx.annotation.Nullable;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.drive.DriveApi;
import com.google.android.gms.drive.DriveFile;
import com.google.android.gms.drive.DriveId;

/* JADX INFO: loaded from: classes.dex */
public final class zzbn extends zzdp implements DriveFile {
    public zzbn(DriveId driveId) {
        super(driveId);
    }

    @Override // com.google.android.gms.drive.DriveFile
    public final PendingResult<DriveApi.DriveContentsResult> open(GoogleApiClient googleApiClient, int i, @Nullable DriveFile.DownloadProgressListener downloadProgressListener) {
        zzbp zzbpVar;
        if (i != 268435456 && i != 536870912 && i != 805306368) {
            throw new IllegalArgumentException("Invalid mode provided.");
        }
        if (downloadProgressListener == null) {
            zzbpVar = null;
        } else {
            zzbpVar = new zzbp(googleApiClient.registerListener(downloadProgressListener));
        }
        return googleApiClient.enqueue(new zzbo(this, googleApiClient, i, zzbpVar));
    }
}
