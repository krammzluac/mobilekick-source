package com.google.android.gms.internal.p000authapi;

import com.google.android.gms.common.Feature;

/* JADX INFO: compiled from: com.google.android.gms:play-services-auth@@18.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzam {
    public static final Feature zzcw = new Feature("auth_api_credentials_begin_sign_in", 2);
    public static final Feature zzcx = new Feature("auth_api_credentials_sign_out", 2);
    private static final Feature zzcy = new Feature("auth_api_credentials_authorize", 1);
    private static final Feature zzcz = new Feature("auth_api_credentials_revoke_access", 1);
    private static final Feature zzda = new Feature("auth_api_credentials_save_password", 2);
    private static final Feature zzdb = new Feature("auth_api_credentials_get_sign_in_intent", 2);
    private static final Feature zzdc = new Feature("auth_api_credentials_save_account_linking_token", 1);
    public static final Feature[] zzdd = {zzcw, zzcx, zzcy, zzcz, zzda, zzdb, zzdc};
}
