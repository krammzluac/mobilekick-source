package com.google.android.gms.internal.games;

import java.io.PrintStream;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzei {
    private static final zzel zzsq;
    private static final int zzsr;

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    static final class zza extends zzel {
        zza() {
        }

        @Override // com.google.android.gms.internal.games.zzel
        public final void zza(Throwable th, Throwable th2) {
        }
    }

    public static void zza(Throwable th, Throwable th2) {
        zzsq.zza(th, th2);
    }

    private static Integer zzdu() {
        try {
            return (Integer) Class.forName("android.os.Build$VERSION").getField("SDK_INT").get(null);
        } catch (Exception e) {
            System.err.println("Failed to retrieve value from android.os.Build$VERSION.SDK_INT due to the following exception.");
            e.printStackTrace(System.err);
            return null;
        }
    }

    static {
        zzel zzaVar;
        Integer numZzdu = null;
        try {
            numZzdu = zzdu();
            if (numZzdu != null && numZzdu.intValue() >= 19) {
                zzaVar = new zzeo();
            } else {
                if (!Boolean.getBoolean("com.google.devtools.build.android.desugar.runtime.twr_disable_mimic")) {
                    zzaVar = new zzem();
                } else {
                    zzaVar = new zza();
                }
            }
        } catch (Throwable th) {
            PrintStream printStream = System.err;
            String name = zza.class.getName();
            printStream.println(new StringBuilder(String.valueOf(name).length() + 133).append("An error has occurred when initializing the try-with-resources desuguring strategy. The default strategy ").append(name).append("will be used. The error is: ").toString());
            th.printStackTrace(System.err);
            zzaVar = new zza();
        }
        zzsq = zzaVar;
        zzsr = numZzdu == null ? 1 : numZzdu.intValue();
    }
}
