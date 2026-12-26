package com.google.android.gms.common.wrappers;

import android.content.Context;
import com.google.android.gms.common.annotation.KeepForSdk;
import com.google.android.gms.common.util.PlatformVersion;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
@KeepForSdk
public class InstantApps {
    private static Context zzim;
    private static Boolean zzin;

    @KeepForSdk
    public static synchronized boolean isInstantApp(Context context) {
        boolean zBooleanValue;
        Context applicationContext = context.getApplicationContext();
        if (zzim == null || zzin == null || zzim != applicationContext) {
            zzin = null;
            if (PlatformVersion.isAtLeastO()) {
                zzin = Boolean.valueOf(applicationContext.getPackageManager().isInstantApp());
            } else {
                try {
                    context.getClassLoader().loadClass("com.google.android.instantapps.supervisor.InstantAppsRuntime");
                    zzin = true;
                } catch (ClassNotFoundException e) {
                    zzin = false;
                }
            }
            zzim = applicationContext;
            zBooleanValue = zzin.booleanValue();
        } else {
            zBooleanValue = zzin.booleanValue();
        }
        return zBooleanValue;
    }
}
