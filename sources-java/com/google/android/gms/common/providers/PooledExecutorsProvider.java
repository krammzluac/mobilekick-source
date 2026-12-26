package com.google.android.gms.common.providers;

import com.google.android.gms.common.annotation.KeepForSdk;
import java.util.concurrent.ScheduledExecutorService;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
@KeepForSdk
public class PooledExecutorsProvider {
    private static PooledExecutorFactory zzfm;

    /* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
    public interface PooledExecutorFactory {
        @KeepForSdk
        ScheduledExecutorService newSingleThreadScheduledExecutor();
    }

    @KeepForSdk
    public static synchronized PooledExecutorFactory getInstance() {
        if (zzfm == null) {
            zzfm = new zza();
        }
        return zzfm;
    }

    private PooledExecutorsProvider() {
    }
}
