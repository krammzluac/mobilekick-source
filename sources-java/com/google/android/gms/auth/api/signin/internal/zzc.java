package com.google.android.gms.auth.api.signin.internal;

import androidx.annotation.Nullable;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.PendingResults;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.internal.StatusPendingResult;
import com.google.android.gms.common.internal.Preconditions;
import com.google.android.gms.common.logging.Logger;
import java.io.IOException;
import java.net.HttpURLConnection;
import java.net.URL;

/* JADX INFO: compiled from: com.google.android.gms:play-services-auth@@18.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzc implements Runnable {
    private static final Logger zzby = new Logger("RevokeAccessOperation", new String[0]);
    private final String zzbz;
    private final StatusPendingResult zzca = new StatusPendingResult((GoogleApiClient) null);

    private zzc(String str) {
        this.zzbz = Preconditions.checkNotEmpty(str);
    }

    @Override // java.lang.Runnable
    public final void run() {
        Exception e;
        IOException e2;
        Status status;
        Status status2 = Status.RESULT_INTERNAL_ERROR;
        try {
            String strValueOf = String.valueOf("https://accounts.google.com/o/oauth2/revoke?token=");
            String strValueOf2 = String.valueOf(this.zzbz);
            HttpURLConnection httpURLConnection = (HttpURLConnection) new URL(strValueOf2.length() != 0 ? strValueOf.concat(strValueOf2) : new String(strValueOf)).openConnection();
            httpURLConnection.setRequestProperty("Content-Type", "application/x-www-form-urlencoded");
            int responseCode = httpURLConnection.getResponseCode();
            if (responseCode == 200) {
                status = Status.RESULT_SUCCESS;
            } else {
                zzby.e("Unable to revoke access!", new Object[0]);
                status = status2;
            }
            try {
                zzby.d(new StringBuilder(26).append("Response Code: ").append(responseCode).toString(), new Object[0]);
            } catch (IOException e3) {
                e2 = e3;
                status2 = status;
                Logger logger = zzby;
                String strValueOf3 = String.valueOf(e2.toString());
                logger.e(strValueOf3.length() != 0 ? "IOException when revoking access: ".concat(strValueOf3) : new String("IOException when revoking access: "), new Object[0]);
                status = status2;
            } catch (Exception e4) {
                e = e4;
                status2 = status;
                Logger logger2 = zzby;
                String strValueOf4 = String.valueOf(e.toString());
                logger2.e(strValueOf4.length() != 0 ? "Exception when revoking access: ".concat(strValueOf4) : new String("Exception when revoking access: "), new Object[0]);
                status = status2;
            }
        } catch (IOException e5) {
            e2 = e5;
        } catch (Exception e6) {
            e = e6;
        }
        this.zzca.setResult(status);
    }

    public static PendingResult<Status> zzf(@Nullable String str) {
        if (str == null) {
            return PendingResults.immediateFailedResult(new Status(4), null);
        }
        zzc zzcVar = new zzc(str);
        new Thread(zzcVar).start();
        return zzcVar.zzca;
    }
}
