package com.google.android.gms.internal.common;

import android.annotation.TargetApi;
import android.content.Context;
import android.os.Build;
import androidx.annotation.GuardedBy;
import androidx.annotation.RequiresApi;
import androidx.core.view.MotionEventCompat;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
public final class zzl {
    private static volatile boolean zzjs;

    @GuardedBy("DirectBootUtils.class")
    private static boolean zzjt;

    public static boolean zzan() {
        return Build.VERSION.SDK_INT >= 24;
    }

    @RequiresApi(MotionEventCompat.AXIS_DISTANCE)
    @TargetApi(MotionEventCompat.AXIS_DISTANCE)
    public static Context getDeviceProtectedStorageContext(Context context) {
        return context.isDeviceProtectedStorage() ? context : context.createDeviceProtectedStorageContext();
    }

    static {
        zzjs = !zzan();
        zzjt = false;
    }
}
