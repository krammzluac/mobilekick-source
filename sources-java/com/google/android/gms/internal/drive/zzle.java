package com.google.android.gms.internal.drive;

import java.util.Arrays;
import java.util.Collection;
import java.util.RandomAccess;

/* JADX INFO: loaded from: classes.dex */
final class zzle extends zziw<Long> implements zzkp<Long>, zzmc, RandomAccess {
    private static final zzle zztp;
    private int size;
    private long[] zztq;

    zzle() {
        this(new long[10], 0);
    }

    private zzle(long[] jArr, int i) {
        this.zztq = jArr;
        this.size = i;
    }

    @Override // java.util.AbstractList
    protected final void removeRange(int i, int i2) {
        zzbq();
        if (i2 < i) {
            throw new IndexOutOfBoundsException("toIndex < fromIndex");
        }
        System.arraycopy(this.zztq, i2, this.zztq, i, this.size - i2);
        this.size -= i2 - i;
        this.modCount++;
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractList, java.util.Collection, java.util.List
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof zzle)) {
            return super.equals(obj);
        }
        zzle zzleVar = (zzle) obj;
        if (this.size != zzleVar.size) {
            return false;
        }
        long[] jArr = zzleVar.zztq;
        for (int i = 0; i < this.size; i++) {
            if (this.zztq[i] != jArr[i]) {
                return false;
            }
        }
        return true;
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractList, java.util.Collection, java.util.List
    public final int hashCode() {
        int iZzu = 1;
        for (int i = 0; i < this.size; i++) {
            iZzu = (iZzu * 31) + zzkm.zzu(this.zztq[i]);
        }
        return iZzu;
    }

    public final long getLong(int i) {
        zzp(i);
        return this.zztq[i];
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.size;
    }

    public final void zzv(long j) {
        zzk(this.size, j);
    }

    private final void zzk(int i, long j) {
        zzbq();
        if (i < 0 || i > this.size) {
            throw new IndexOutOfBoundsException(zzq(i));
        }
        if (this.size < this.zztq.length) {
            System.arraycopy(this.zztq, i, this.zztq, i + 1, this.size - i);
        } else {
            long[] jArr = new long[((this.size * 3) / 2) + 1];
            System.arraycopy(this.zztq, 0, jArr, 0, i);
            System.arraycopy(this.zztq, i, jArr, i + 1, this.size - i);
            this.zztq = jArr;
        }
        this.zztq[i] = j;
        this.size++;
        this.modCount++;
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean addAll(Collection<? extends Long> collection) {
        zzbq();
        zzkm.checkNotNull(collection);
        if (!(collection instanceof zzle)) {
            return super.addAll(collection);
        }
        zzle zzleVar = (zzle) collection;
        if (zzleVar.size == 0) {
            return false;
        }
        if (Integer.MAX_VALUE - this.size < zzleVar.size) {
            throw new OutOfMemoryError();
        }
        int i = this.size + zzleVar.size;
        if (i > this.zztq.length) {
            this.zztq = Arrays.copyOf(this.zztq, i);
        }
        System.arraycopy(zzleVar.zztq, 0, this.zztq, this.size, zzleVar.size);
        this.size = i;
        this.modCount++;
        return true;
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean remove(Object obj) {
        zzbq();
        for (int i = 0; i < this.size; i++) {
            if (obj.equals(Long.valueOf(this.zztq[i]))) {
                System.arraycopy(this.zztq, i + 1, this.zztq, i, (this.size - i) - 1);
                this.size--;
                this.modCount++;
                return true;
            }
        }
        return false;
    }

    private final void zzp(int i) {
        if (i < 0 || i >= this.size) {
            throw new IndexOutOfBoundsException(zzq(i));
        }
    }

    private final String zzq(int i) {
        return new StringBuilder(35).append("Index:").append(i).append(", Size:").append(this.size).toString();
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractList, java.util.List
    public final /* synthetic */ Object set(int i, Object obj) {
        long jLongValue = ((Long) obj).longValue();
        zzbq();
        zzp(i);
        long j = this.zztq[i];
        this.zztq[i] = jLongValue;
        return Long.valueOf(j);
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractList, java.util.List
    public final /* synthetic */ Object remove(int i) {
        zzbq();
        zzp(i);
        long j = this.zztq[i];
        if (i < this.size - 1) {
            System.arraycopy(this.zztq, i + 1, this.zztq, i, (this.size - i) - 1);
        }
        this.size--;
        this.modCount++;
        return Long.valueOf(j);
    }

    @Override // com.google.android.gms.internal.drive.zziw, java.util.AbstractList, java.util.List
    public final /* synthetic */ void add(int i, Object obj) {
        zzk(i, ((Long) obj).longValue());
    }

    @Override // com.google.android.gms.internal.drive.zzkp
    public final /* synthetic */ zzkp<Long> zzr(int i) {
        if (i < this.size) {
            throw new IllegalArgumentException();
        }
        return new zzle(Arrays.copyOf(this.zztq, i), this.size);
    }

    @Override // java.util.AbstractList, java.util.List
    public final /* synthetic */ Object get(int i) {
        return Long.valueOf(getLong(i));
    }

    static {
        zzle zzleVar = new zzle(new long[0], 0);
        zztp = zzleVar;
        zzleVar.zzbp();
    }
}
