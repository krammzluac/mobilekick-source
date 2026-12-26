package com.google.android.gms.internal.drive;

/* JADX INFO: loaded from: classes.dex */
final class zzka {
    private static final zzjy<?> zzoq = new zzjz();
    private static final zzjy<?> zzor = zzck();

    private static zzjy<?> zzck() {
        try {
            return (zzjy) Class.forName("com.google.protobuf.ExtensionSchemaFull").getDeclaredConstructor(new Class[0]).newInstance(new Object[0]);
        } catch (Exception e) {
            return null;
        }
    }

    static zzjy<?> zzcl() {
        return zzoq;
    }

    static zzjy<?> zzcm() {
        if (zzor == null) {
            throw new IllegalStateException("Protobuf runtime is not correctly loaded.");
        }
        return zzor;
    }
}
