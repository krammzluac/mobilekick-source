package com.google.android.gms.common;

import android.accounts.Account;
import android.content.Intent;
import android.os.Bundle;
import android.text.TextUtils;
import androidx.annotation.Nullable;
import com.google.android.gms.common.internal.Preconditions;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
public final class AccountPicker {

    /* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
    public static class AccountChooserOptions {

        @Nullable
        private Account zze;

        @Nullable
        private ArrayList<Account> zzf;

        @Nullable
        private ArrayList<String> zzg;
        private boolean zzh;

        @Nullable
        private String zzi;

        @Nullable
        private Bundle zzj;
        private boolean zzk;
        private int zzl;

        @Nullable
        private String zzm;
        private boolean zzn;

        @Nullable
        private zza zzo;

        @Nullable
        private String zzp;

        /* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
        public static class zza {
        }

        /* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
        public static class Builder {

            @Nullable
            private Account zze;

            @Nullable
            private ArrayList<Account> zzf;

            @Nullable
            private ArrayList<String> zzg;

            @Nullable
            private String zzi;

            @Nullable
            private Bundle zzj;
            private boolean zzh = false;
            private boolean zzk = false;
            private int zzl = 0;
            private boolean zzn = false;

            public Builder setSelectedAccount(@Nullable Account account) {
                this.zze = account;
                return this;
            }

            public Builder setAllowableAccounts(@Nullable List<Account> list) {
                this.zzf = list == null ? null : new ArrayList<>(list);
                return this;
            }

            public Builder setAllowableAccountsTypes(@Nullable List<String> list) {
                this.zzg = list == null ? null : new ArrayList<>(list);
                return this;
            }

            public Builder setAlwaysShowAccountPicker(boolean z) {
                this.zzh = z;
                return this;
            }

            public Builder setTitleOverrideText(@Nullable String str) {
                this.zzi = str;
                return this;
            }

            public Builder setOptionsForAddingAccount(@Nullable Bundle bundle) {
                this.zzj = bundle;
                return this;
            }

            public AccountChooserOptions build() {
                Preconditions.checkArgument(true, "We only support hostedDomain filter for account chip styled account picker");
                Preconditions.checkArgument(true, "Consent is only valid for account chip styled account picker");
                AccountChooserOptions accountChooserOptions = new AccountChooserOptions();
                accountChooserOptions.zzg = this.zzg;
                accountChooserOptions.zzf = this.zzf;
                accountChooserOptions.zzh = this.zzh;
                AccountChooserOptions.zza(accountChooserOptions, (zza) null);
                AccountChooserOptions.zza(accountChooserOptions, (String) null);
                accountChooserOptions.zzj = this.zzj;
                accountChooserOptions.zze = this.zze;
                AccountChooserOptions.zzb(accountChooserOptions, false);
                AccountChooserOptions.zzb(accountChooserOptions, (String) null);
                AccountChooserOptions.zza(accountChooserOptions, 0);
                accountChooserOptions.zzi = this.zzi;
                AccountChooserOptions.zzc(accountChooserOptions, false);
                return accountChooserOptions;
            }
        }

        static /* synthetic */ zza zza(AccountChooserOptions accountChooserOptions, zza zzaVar) {
            accountChooserOptions.zzo = null;
            return null;
        }

        static /* synthetic */ String zza(AccountChooserOptions accountChooserOptions, String str) {
            accountChooserOptions.zzm = null;
            return null;
        }

        static /* synthetic */ boolean zzb(AccountChooserOptions accountChooserOptions, boolean z) {
            accountChooserOptions.zzk = false;
            return false;
        }

        static /* synthetic */ String zzb(AccountChooserOptions accountChooserOptions, String str) {
            accountChooserOptions.zzp = null;
            return null;
        }

        static /* synthetic */ int zza(AccountChooserOptions accountChooserOptions, int i) {
            accountChooserOptions.zzl = 0;
            return 0;
        }

        static /* synthetic */ boolean zzc(AccountChooserOptions accountChooserOptions, boolean z) {
            accountChooserOptions.zzn = false;
            return false;
        }
    }

    private AccountPicker() {
    }

    @Deprecated
    public static Intent newChooseAccountIntent(@Nullable Account account, @Nullable ArrayList<Account> arrayList, @Nullable String[] strArr, boolean z, @Nullable String str, @Nullable String str2, @Nullable String[] strArr2, @Nullable Bundle bundle) {
        Intent intent = new Intent();
        Preconditions.checkArgument(true, "We only support hostedDomain filter for account chip styled account picker");
        intent.setAction("com.google.android.gms.common.account.CHOOSE_ACCOUNT");
        intent.setPackage("com.google.android.gms");
        intent.putExtra("allowableAccounts", arrayList);
        intent.putExtra("allowableAccountTypes", strArr);
        intent.putExtra("addAccountOptions", bundle);
        intent.putExtra("selectedAccount", account);
        intent.putExtra("alwaysPromptForAccount", z);
        intent.putExtra("descriptionTextOverride", str);
        intent.putExtra("authTokenType", str2);
        intent.putExtra("addAccountRequiredFeatures", strArr2);
        intent.putExtra("setGmsCoreAccount", false);
        intent.putExtra("overrideTheme", 0);
        intent.putExtra("overrideCustomTheme", 0);
        intent.putExtra("hostedDomainFilter", (String) null);
        return intent;
    }

    public static Intent newChooseAccountIntent(AccountChooserOptions accountChooserOptions) {
        String str;
        Intent intent = new Intent();
        if (!accountChooserOptions.zzn) {
            Preconditions.checkArgument(accountChooserOptions.zzm == null, "We only support hostedDomain filter for account chip styled account picker");
            Preconditions.checkArgument(accountChooserOptions.zzo == null, "Consent is only valid for account chip styled account picker");
        }
        if (accountChooserOptions.zzn) {
            str = "com.google.android.gms.common.account.CHOOSE_ACCOUNT_USERTILE";
        } else {
            str = "com.google.android.gms.common.account.CHOOSE_ACCOUNT";
        }
        intent.setAction(str);
        intent.setPackage("com.google.android.gms");
        intent.putExtra("allowableAccounts", accountChooserOptions.zzf);
        if (accountChooserOptions.zzg != null) {
            intent.putExtra("allowableAccountTypes", (String[]) accountChooserOptions.zzg.toArray(new String[0]));
        }
        intent.putExtra("addAccountOptions", accountChooserOptions.zzj);
        intent.putExtra("selectedAccount", accountChooserOptions.zze);
        intent.putExtra("alwaysPromptForAccount", accountChooserOptions.zzh);
        intent.putExtra("descriptionTextOverride", accountChooserOptions.zzi);
        intent.putExtra("setGmsCoreAccount", accountChooserOptions.zzk);
        intent.putExtra("realClientPackage", accountChooserOptions.zzp);
        intent.putExtra("overrideTheme", accountChooserOptions.zzl);
        intent.putExtra("overrideCustomTheme", accountChooserOptions.zzn ? 2 : 0);
        intent.putExtra("hostedDomainFilter", accountChooserOptions.zzm);
        Bundle bundle = new Bundle();
        if (accountChooserOptions.zzn && !TextUtils.isEmpty(accountChooserOptions.zzi)) {
            bundle.putString("title", accountChooserOptions.zzi);
        }
        if (accountChooserOptions.zzo != null) {
            bundle.putBoolean("should_show_consent", true);
            bundle.putString("privacy_policy_url", null);
            bundle.putString("terms_of_service_url", null);
        }
        if (!bundle.isEmpty()) {
            intent.putExtra("first_party_options_bundle", bundle);
        }
        return intent;
    }
}
