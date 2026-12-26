package com.google.android.gms.games.internal.player;

import android.net.Uri;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.apps.common.proguard.UsedByReflection;
import com.google.android.gms.common.internal.Objects;
import com.google.android.gms.common.internal.safeparcel.SafeParcelWriter;
import com.google.android.gms.common.internal.safeparcel.SafeParcelable;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
@UsedByReflection("GamesGmsClientImpl.java")
@SafeParcelable.Class(creator = "MostRecentGameInfoEntityCreator")
@SafeParcelable.Reserved({1000})
public final class MostRecentGameInfoEntity extends com.google.android.gms.games.internal.zzc implements zza {
    public static final Parcelable.Creator<MostRecentGameInfoEntity> CREATOR = new zzc();

    @SafeParcelable.Field(getter = "getGameId", id = 1)
    private final String zzlt;

    @SafeParcelable.Field(getter = "getGameName", id = 2)
    private final String zzlu;

    @SafeParcelable.Field(getter = "getActivityTimestampMillis", id = 3)
    private final long zzlv;

    @SafeParcelable.Field(getter = "getGameIconImageUri", id = 4)
    private final Uri zzlw;

    @SafeParcelable.Field(getter = "getGameHiResImageUri", id = 5)
    private final Uri zzlx;

    @SafeParcelable.Field(getter = "getGameFeaturedImageUri", id = 6)
    private final Uri zzly;

    public MostRecentGameInfoEntity(zza zzaVar) {
        this.zzlt = zzaVar.zzdd();
        this.zzlu = zzaVar.zzde();
        this.zzlv = zzaVar.zzdf();
        this.zzlw = zzaVar.zzdg();
        this.zzlx = zzaVar.zzdh();
        this.zzly = zzaVar.zzdi();
    }

    @SafeParcelable.Constructor
    MostRecentGameInfoEntity(@SafeParcelable.Param(id = 1) String str, @SafeParcelable.Param(id = 2) String str2, @SafeParcelable.Param(id = 3) long j, @SafeParcelable.Param(id = 4) Uri uri, @SafeParcelable.Param(id = 5) Uri uri2, @SafeParcelable.Param(id = 6) Uri uri3) {
        this.zzlt = str;
        this.zzlu = str2;
        this.zzlv = j;
        this.zzlw = uri;
        this.zzlx = uri2;
        this.zzly = uri3;
    }

    @Override // com.google.android.gms.games.internal.player.zza
    public final String zzdd() {
        return this.zzlt;
    }

    @Override // com.google.android.gms.games.internal.player.zza
    public final String zzde() {
        return this.zzlu;
    }

    @Override // com.google.android.gms.games.internal.player.zza
    public final long zzdf() {
        return this.zzlv;
    }

    @Override // com.google.android.gms.games.internal.player.zza
    public final Uri zzdg() {
        return this.zzlw;
    }

    @Override // com.google.android.gms.games.internal.player.zza
    public final Uri zzdh() {
        return this.zzlx;
    }

    @Override // com.google.android.gms.games.internal.player.zza
    public final Uri zzdi() {
        return this.zzly;
    }

    @Override // com.google.android.gms.common.data.Freezable
    public final boolean isDataValid() {
        return true;
    }

    public final int hashCode() {
        return zza(this);
    }

    static int zza(zza zzaVar) {
        return Objects.hashCode(zzaVar.zzdd(), zzaVar.zzde(), Long.valueOf(zzaVar.zzdf()), zzaVar.zzdg(), zzaVar.zzdh(), zzaVar.zzdi());
    }

    public final boolean equals(Object obj) {
        return zza(this, obj);
    }

    static boolean zza(zza zzaVar, Object obj) {
        if (!(obj instanceof zza)) {
            return false;
        }
        if (zzaVar == obj) {
            return true;
        }
        zza zzaVar2 = (zza) obj;
        return Objects.equal(zzaVar2.zzdd(), zzaVar.zzdd()) && Objects.equal(zzaVar2.zzde(), zzaVar.zzde()) && Objects.equal(Long.valueOf(zzaVar2.zzdf()), Long.valueOf(zzaVar.zzdf())) && Objects.equal(zzaVar2.zzdg(), zzaVar.zzdg()) && Objects.equal(zzaVar2.zzdh(), zzaVar.zzdh()) && Objects.equal(zzaVar2.zzdi(), zzaVar.zzdi());
    }

    public final String toString() {
        return zzb(this);
    }

    static String zzb(zza zzaVar) {
        return Objects.toStringHelper(zzaVar).add("GameId", zzaVar.zzdd()).add("GameName", zzaVar.zzde()).add("ActivityTimestampMillis", Long.valueOf(zzaVar.zzdf())).add("GameIconUri", zzaVar.zzdg()).add("GameHiResUri", zzaVar.zzdh()).add("GameFeaturedUri", zzaVar.zzdi()).toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iBeginObjectHeader = SafeParcelWriter.beginObjectHeader(parcel);
        SafeParcelWriter.writeString(parcel, 1, this.zzlt, false);
        SafeParcelWriter.writeString(parcel, 2, this.zzlu, false);
        SafeParcelWriter.writeLong(parcel, 3, this.zzlv);
        SafeParcelWriter.writeParcelable(parcel, 4, this.zzlw, i, false);
        SafeParcelWriter.writeParcelable(parcel, 5, this.zzlx, i, false);
        SafeParcelWriter.writeParcelable(parcel, 6, this.zzly, i, false);
        SafeParcelWriter.finishObjectHeader(parcel, iBeginObjectHeader);
    }

    @Override // com.google.android.gms.common.data.Freezable
    public final /* bridge */ /* synthetic */ zza freeze() {
        if (this == null) {
            throw null;
        }
        return this;
    }
}
