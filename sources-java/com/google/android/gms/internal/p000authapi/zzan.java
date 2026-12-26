package com.google.android.gms.internal.p000authapi;

import org.checkerframework.checker.nullness.compatqual.NonNullDecl;

/* JADX INFO: compiled from: com.google.android.gms:play-services-auth@@18.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzan {
    @NonNullDecl
    public static <T> T checkNotNull(@NonNullDecl T t) {
        if (t == null) {
            throw new NullPointerException();
        }
        return t;
    }
}
