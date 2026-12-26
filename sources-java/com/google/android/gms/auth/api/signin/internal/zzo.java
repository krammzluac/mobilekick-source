package com.google.android.gms.auth.api.signin.internal;

import android.content.Context;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.auth.api.signin.GoogleSignInOptions;
import com.google.android.gms.common.util.VisibleForTesting;

/* JADX INFO: compiled from: com.google.android.gms:play-services-auth@@18.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzo {

    @Nullable
    private static zzo zzci = null;

    @VisibleForTesting
    private Storage zzcj;

    @Nullable
    @VisibleForTesting
    private GoogleSignInAccount zzck;

    @Nullable
    @VisibleForTesting
    private GoogleSignInOptions zzcl;

    private zzo(Context context) {
        this.zzcj = Storage.getInstance(context);
        this.zzck = this.zzcj.getSavedDefaultGoogleSignInAccount();
        this.zzcl = this.zzcj.getSavedDefaultGoogleSignInOptions();
    }

    public static synchronized zzo zzd(@NonNull Context context) {
        return zze(context.getApplicationContext());
    }

    private static synchronized zzo zze(Context context) {
        zzo zzoVar;
        if (zzci != null) {
            zzoVar = zzci;
        } else {
            zzoVar = new zzo(context);
            zzci = zzoVar;
        }
        return zzoVar;
    }

    public final synchronized void clear() {
        this.zzcj.clear();
        this.zzck = null;
        this.zzcl = null;
    }

    public final synchronized void zzc(GoogleSignInOptions googleSignInOptions, GoogleSignInAccount googleSignInAccount) {
        this.zzcj.saveDefaultGoogleSignInAccount(googleSignInAccount, googleSignInOptions);
        this.zzck = googleSignInAccount;
        this.zzcl = googleSignInOptions;
    }

    @Nullable
    public final synchronized GoogleSignInAccount zzk() {
        return this.zzck;
    }

    @Nullable
    public final synchronized GoogleSignInOptions zzl() {
        return this.zzcl;
    }
}
