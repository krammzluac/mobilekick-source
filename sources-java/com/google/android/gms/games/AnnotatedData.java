package com.google.android.gms.games;

import androidx.annotation.Nullable;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public class AnnotatedData<T> {
    private final T data;
    private final boolean zze;

    public AnnotatedData(@Nullable T t, boolean z) {
        this.data = t;
        this.zze = z;
    }

    @Nullable
    public T get() {
        return this.data;
    }

    public boolean isStale() {
        return this.zze;
    }
}
