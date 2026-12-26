package com.google.games.bridge;

import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.common.api.Result;
import com.google.android.gms.common.api.Status;

/* JADX INFO: loaded from: classes.dex */
public class TokenResult implements Result {
    private GoogleSignInAccount account;
    private Status status;

    public String toString() {
        return "Status: " + this.status + " email: " + getEmail() + " id:" + getIdToken() + " access: " + getAuthCode();
    }

    @Override // com.google.android.gms.common.api.Result
    public Status getStatus() {
        return this.status;
    }

    public int getStatusCode() {
        return this.status.getStatusCode();
    }

    public GoogleSignInAccount getAccount() {
        return this.account;
    }

    public String getAuthCode() {
        String result = this.account == null ? "" : this.account.getServerAuthCode();
        return result == null ? "" : result;
    }

    public String getIdToken() {
        String result = this.account == null ? "" : this.account.getIdToken();
        return result == null ? "" : result;
    }

    public String getEmail() {
        String result = this.account == null ? "" : this.account.getEmail();
        return result == null ? "" : result;
    }

    public void setStatus(int status) {
        this.status = new Status(status);
    }

    public void setAccount(GoogleSignInAccount account) {
        this.account = account;
    }
}
