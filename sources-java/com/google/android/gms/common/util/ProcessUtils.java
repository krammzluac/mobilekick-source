package com.google.android.gms.common.util;

import android.os.Process;
import android.os.StrictMode;
import com.google.android.gms.common.annotation.KeepForSdk;
import java.io.BufferedReader;
import java.io.FileReader;
import java.io.IOException;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
@KeepForSdk
public class ProcessUtils {
    private static String zzhv = null;
    private static int zzhw = 0;

    private ProcessUtils() {
    }

    @KeepForSdk
    @Nullable
    public static String getMyProcessName() {
        if (zzhv == null) {
            if (zzhw == 0) {
                zzhw = Process.myPid();
            }
            zzhv = zzd(zzhw);
        }
        return zzhv;
    }

    @Nullable
    private static String zzd(int i) throws Throwable {
        Throwable th;
        BufferedReader bufferedReader;
        BufferedReader bufferedReaderZzk;
        String strTrim = null;
        if (i > 0) {
            try {
                bufferedReaderZzk = zzk(new StringBuilder(25).append("/proc/").append(i).append("/cmdline").toString());
                try {
                    strTrim = bufferedReaderZzk.readLine().trim();
                    IOUtils.closeQuietly(bufferedReaderZzk);
                } catch (IOException e) {
                    IOUtils.closeQuietly(bufferedReaderZzk);
                } catch (Throwable th2) {
                    th = th2;
                    bufferedReader = bufferedReaderZzk;
                    IOUtils.closeQuietly(bufferedReader);
                    throw th;
                }
            } catch (IOException e2) {
                bufferedReaderZzk = null;
            } catch (Throwable th3) {
                th = th3;
                bufferedReader = null;
            }
        }
        return strTrim;
    }

    private static BufferedReader zzk(String str) throws IOException {
        StrictMode.ThreadPolicy threadPolicyAllowThreadDiskReads = StrictMode.allowThreadDiskReads();
        try {
            return new BufferedReader(new FileReader(str));
        } finally {
            StrictMode.setThreadPolicy(threadPolicyAllowThreadDiskReads);
        }
    }
}
