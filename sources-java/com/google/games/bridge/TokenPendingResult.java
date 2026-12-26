package com.google.games.bridge;

import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.ResultCallback;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;

/* JADX INFO: loaded from: classes.dex */
public class TokenPendingResult extends PendingResult<TokenResult> {
    private static final String TAG = "TokenPendingResult";
    private CountDownLatch latch = new CountDownLatch(1);
    TokenResult result = new TokenResult();
    private ResultCallback<? super TokenResult> resultCallback;

    @Override // com.google.android.gms.common.api.PendingResult
    public TokenResult await() {
        try {
            this.latch.await();
        } catch (InterruptedException e) {
            setStatus(14);
        }
        return getResult();
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public TokenResult await(long l, TimeUnit timeUnit) {
        try {
            if (!this.latch.await(l, timeUnit)) {
                setStatus(15);
            }
        } catch (InterruptedException e) {
            setStatus(14);
        }
        return getResult();
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public void cancel() {
        setStatus(16);
        this.latch.countDown();
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public boolean isCanceled() {
        return getResult() != null && getResult().getStatus().isCanceled();
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public void setResultCallback(ResultCallback<? super TokenResult> resultCallback) {
        if (this.latch.getCount() == 0) {
            resultCallback.onResult(getResult());
        } else {
            setCallback(resultCallback);
        }
    }

    @Override // com.google.android.gms.common.api.PendingResult
    public void setResultCallback(ResultCallback<? super TokenResult> resultCallback, long l, TimeUnit timeUnit) {
        try {
            if (!this.latch.await(l, timeUnit)) {
                setStatus(15);
            }
        } catch (InterruptedException e) {
            setStatus(14);
        }
        resultCallback.onResult(getResult());
    }

    private synchronized void setCallback(ResultCallback<? super TokenResult> callback) {
        this.resultCallback = callback;
    }

    private synchronized ResultCallback<? super TokenResult> getCallback() {
        return this.resultCallback;
    }

    private synchronized TokenResult getResult() {
        return this.result;
    }

    public void setStatus(int status) {
        this.result.setStatus(status);
        this.latch.countDown();
        ResultCallback<? super TokenResult> cb = getCallback();
        TokenResult res = getResult();
        if (cb != null) {
            getCallback().onResult(res);
        }
    }

    public void setAccount(GoogleSignInAccount account) {
        this.result.setAccount(account);
    }
}
