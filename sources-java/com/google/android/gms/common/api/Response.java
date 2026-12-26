package com.google.android.gms.common.api;

import androidx.annotation.NonNull;
import com.google.android.gms.common.api.Result;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
public class Response<T extends Result> {
    private T zzbb;

    public Response() {
    }

    protected Response(@NonNull T t) {
        this.zzbb = t;
    }

    @NonNull
    protected T getResult() {
        return this.zzbb;
    }

    public void setResult(@NonNull T t) {
        this.zzbb = t;
    }
}
