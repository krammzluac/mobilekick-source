package com.google.android.gms.games.multiplayer.realtime;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.Preconditions;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class RealTimeMessage implements Parcelable {
    public static final Parcelable.Creator<RealTimeMessage> CREATOR = new zza();
    public static final int RELIABLE = 1;
    public static final int UNRELIABLE = 0;
    private final String zzpp;
    private final byte[] zzpq;
    private final int zzpr;

    private RealTimeMessage(String str, byte[] bArr, int i) {
        this.zzpp = (String) Preconditions.checkNotNull(str);
        this.zzpq = (byte[]) ((byte[]) Preconditions.checkNotNull(bArr)).clone();
        this.zzpr = i;
    }

    public final String getSenderParticipantId() {
        return this.zzpp;
    }

    public final byte[] getMessageData() {
        return this.zzpq;
    }

    public final boolean isReliable() {
        return this.zzpr == 1;
    }

    private RealTimeMessage(Parcel parcel) {
        this(parcel.readString(), parcel.createByteArray(), parcel.readInt());
    }

    @Override // android.os.Parcelable
    public final int describeContents() {
        return 0;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        parcel.writeString(this.zzpp);
        parcel.writeByteArray(this.zzpq);
        parcel.writeInt(this.zzpr);
    }

    /* synthetic */ RealTimeMessage(Parcel parcel, zza zzaVar) {
        this(parcel);
    }
}
