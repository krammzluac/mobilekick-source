package com.google.android.gms.internal.drive;

import com.google.android.gms.common.data.DataHolder;
import com.google.android.gms.common.util.GmsVersion;
import com.google.android.gms.drive.DriveFolder;
import com.google.android.gms.drive.DriveId;
import java.util.Arrays;
import java.util.Iterator;

/* JADX INFO: loaded from: classes.dex */
public final class zzim extends com.google.android.gms.drive.metadata.internal.zzm<DriveId> {
    public static final zzim zzlj = new zzim();

    private zzim() {
        super("driveId", Arrays.asList("sqlId", "resourceId", "mimeType"), Arrays.asList("dbInstanceId"), GmsVersion.VERSION_HALLOUMI);
    }

    @Override // com.google.android.gms.drive.metadata.zza
    protected final boolean zzb(DataHolder dataHolder, int i, int i2) {
        Iterator<String> it = zzaz().iterator();
        while (it.hasNext()) {
            if (!dataHolder.hasColumn(it.next())) {
                return false;
            }
        }
        return true;
    }

    @Override // com.google.android.gms.drive.metadata.zza
    protected final /* synthetic */ Object zzc(DataHolder dataHolder, int i, int i2) {
        int i3;
        long j = dataHolder.getMetadata().getLong("dbInstanceId");
        if (DriveFolder.MIME_TYPE.equals(dataHolder.getString(zzhs.zzki.getName(), i, i2))) {
            i3 = 1;
        } else {
            i3 = 0;
        }
        String string = dataHolder.getString("resourceId", i, i2);
        Long lValueOf = Long.valueOf(dataHolder.getLong("sqlId", i, i2));
        if ("generated-android-null".equals(string)) {
            string = null;
        }
        return new DriveId(string, lValueOf.longValue(), j, i3);
    }
}
