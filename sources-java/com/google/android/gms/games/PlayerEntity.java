package com.google.android.gms.games;

import android.database.CharArrayBuffer;
import android.net.Uri;
import android.os.Parcel;
import android.os.Parcelable;
import androidx.annotation.Nullable;
import androidx.core.view.MotionEventCompat;
import com.google.android.apps.common.proguard.UsedByReflection;
import com.google.android.gms.common.internal.Asserts;
import com.google.android.gms.common.internal.Objects;
import com.google.android.gms.common.internal.safeparcel.SafeParcelWriter;
import com.google.android.gms.common.internal.safeparcel.SafeParcelable;
import com.google.android.gms.common.util.DataUtils;
import com.google.android.gms.common.util.RetainForClient;
import com.google.android.gms.games.internal.GamesDowngradeableSafeParcel;
import com.google.android.gms.games.internal.player.MostRecentGameInfoEntity;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
@UsedByReflection("GamesGmsClientImpl.java")
@RetainForClient
@SafeParcelable.Class(creator = "PlayerEntityCreator")
@SafeParcelable.Reserved({1000})
public final class PlayerEntity extends GamesDowngradeableSafeParcel implements Player {
    public static final Parcelable.Creator<PlayerEntity> CREATOR = new zza();

    @SafeParcelable.Field(getter = "getName", id = MotionEventCompat.AXIS_WHEEL)
    private final String name;

    @SafeParcelable.Field(getter = "getPlayerId", id = 1)
    private String zzbw;

    @SafeParcelable.Field(getter = "getRetrievedTimestamp", id = 5)
    private final long zzbx;

    @SafeParcelable.Field(getter = "isInCircles", id = 6)
    private final int zzby;

    @SafeParcelable.Field(getter = "getLastPlayedWithTimestamp", id = 7)
    private final long zzbz;

    @Nullable
    @SafeParcelable.Field(getter = "getTitle", id = 14)
    private final String zzca;

    @Nullable
    @SafeParcelable.Field(getter = "getMostRecentGameInfo", id = 15)
    private final MostRecentGameInfoEntity zzcb;

    @Nullable
    @SafeParcelable.Field(getter = "getLevelInfo", id = 16)
    private final PlayerLevelInfo zzcc;

    @SafeParcelable.Field(getter = "isProfileVisible", id = 18)
    private final boolean zzcd;

    @SafeParcelable.Field(getter = "hasDebugAccess", id = 19)
    private final boolean zzce;

    @Nullable
    @SafeParcelable.Field(getter = "getGamerTag", id = 20)
    private final String zzcf;

    @Nullable
    @SafeParcelable.Field(getter = "getBannerImageLandscapeUri", id = MotionEventCompat.AXIS_GAS)
    private final Uri zzcg;

    @Nullable
    @SafeParcelable.Field(getter = "getBannerImageLandscapeUrl", id = MotionEventCompat.AXIS_BRAKE)
    private final String zzch;

    @Nullable
    @SafeParcelable.Field(getter = "getBannerImagePortraitUri", id = MotionEventCompat.AXIS_DISTANCE)
    private final Uri zzci;

    @Nullable
    @SafeParcelable.Field(getter = "getBannerImagePortraitUrl", id = 25)
    private final String zzcj;

    @SafeParcelable.Field(getter = "getGamerFriendStatus", id = MotionEventCompat.AXIS_SCROLL)
    private final int zzck;

    @SafeParcelable.Field(getter = "getGamerFriendUpdateTimestamp", id = MotionEventCompat.AXIS_RELATIVE_X)
    private final long zzcl;

    @SafeParcelable.Field(getter = "isMuted", id = MotionEventCompat.AXIS_RELATIVE_Y)
    private final boolean zzcm;

    @SafeParcelable.Field(defaultValue = "-1", getter = "getTotalUnlockedAchievement", id = 29)
    private final long zzcn;

    @Nullable
    @SafeParcelable.Field(getter = "getPlayerPlayTogetherInfo", id = MotionEventCompat.AXIS_GENERIC_2)
    private final zzao zzco;

    @SafeParcelable.Field(getter = "getDisplayName", id = 2)
    private String zzj;

    @Nullable
    @SafeParcelable.Field(getter = "getIconImageUri", id = 3)
    private final Uri zzn;

    @Nullable
    @SafeParcelable.Field(getter = "getHiResImageUri", id = 4)
    private final Uri zzo;

    @Nullable
    @SafeParcelable.Field(getter = "getIconImageUrl", id = 8)
    private final String zzy;

    @Nullable
    @SafeParcelable.Field(getter = "getHiResImageUrl", id = 9)
    private final String zzz;

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    static final class zza extends zzal {
        zza() {
        }

        @Override // com.google.android.gms.games.zzal
        /* JADX INFO: renamed from: zzc */
        public final PlayerEntity createFromParcel(Parcel parcel) {
            if (PlayerEntity.zzb(PlayerEntity.getUnparcelClientVersion()) || PlayerEntity.canUnparcelSafely(PlayerEntity.class.getCanonicalName())) {
                return super.createFromParcel(parcel);
            }
            String string = parcel.readString();
            String string2 = parcel.readString();
            String string3 = parcel.readString();
            String string4 = parcel.readString();
            return new PlayerEntity(string, string2, string3 == null ? null : Uri.parse(string3), string4 == null ? null : Uri.parse(string4), parcel.readLong(), -1, -1L, null, null, null, null, null, true, false, parcel.readString(), parcel.readString(), null, null, null, null, -1, -1L, false, -1L, null);
        }

        @Override // com.google.android.gms.games.zzal, android.os.Parcelable.Creator
        public final /* synthetic */ PlayerEntity createFromParcel(Parcel parcel) {
            return createFromParcel(parcel);
        }
    }

    public PlayerEntity(Player player) {
        this.zzbw = player.getPlayerId();
        this.zzj = player.getDisplayName();
        this.zzn = player.getIconImageUri();
        this.zzy = player.getIconImageUrl();
        this.zzo = player.getHiResImageUri();
        this.zzz = player.getHiResImageUrl();
        this.zzbx = player.getRetrievedTimestamp();
        this.zzby = player.zzj();
        this.zzbz = player.getLastPlayedWithTimestamp();
        this.zzca = player.getTitle();
        this.zzcd = player.zzk();
        com.google.android.gms.games.internal.player.zza zzaVarZzl = player.zzl();
        this.zzcb = zzaVarZzl == null ? null : new MostRecentGameInfoEntity(zzaVarZzl);
        this.zzcc = player.getLevelInfo();
        this.zzce = player.zzi();
        this.zzcf = player.zzh();
        this.name = player.getName();
        this.zzcg = player.getBannerImageLandscapeUri();
        this.zzch = player.getBannerImageLandscapeUrl();
        this.zzci = player.getBannerImagePortraitUri();
        this.zzcj = player.getBannerImagePortraitUrl();
        this.zzck = player.zzm();
        this.zzcl = player.zzn();
        this.zzcm = player.isMuted();
        this.zzcn = player.zzo();
        zzap zzapVarZzp = player.zzp();
        this.zzco = zzapVarZzp != null ? (zzao) zzapVarZzp.freeze() : null;
        Asserts.checkNotNull(this.zzbw);
        Asserts.checkNotNull(this.zzj);
        Asserts.checkState(this.zzbx > 0);
    }

    @SafeParcelable.Constructor
    PlayerEntity(@SafeParcelable.Param(id = 1) String str, @SafeParcelable.Param(id = 2) String str2, @Nullable @SafeParcelable.Param(id = 3) Uri uri, @Nullable @SafeParcelable.Param(id = 4) Uri uri2, @SafeParcelable.Param(id = 5) long j, @SafeParcelable.Param(id = 6) int i, @SafeParcelable.Param(id = 7) long j2, @Nullable @SafeParcelable.Param(id = 8) String str3, @Nullable @SafeParcelable.Param(id = 9) String str4, @Nullable @SafeParcelable.Param(id = 14) String str5, @Nullable @SafeParcelable.Param(id = 15) MostRecentGameInfoEntity mostRecentGameInfoEntity, @Nullable @SafeParcelable.Param(id = 16) PlayerLevelInfo playerLevelInfo, @SafeParcelable.Param(id = 18) boolean z, @SafeParcelable.Param(id = 19) boolean z2, @Nullable @SafeParcelable.Param(id = 20) String str6, @SafeParcelable.Param(id = MotionEventCompat.AXIS_WHEEL) String str7, @Nullable @SafeParcelable.Param(id = MotionEventCompat.AXIS_GAS) Uri uri3, @Nullable @SafeParcelable.Param(id = MotionEventCompat.AXIS_BRAKE) String str8, @Nullable @SafeParcelable.Param(id = MotionEventCompat.AXIS_DISTANCE) Uri uri4, @Nullable @SafeParcelable.Param(id = 25) String str9, @SafeParcelable.Param(id = MotionEventCompat.AXIS_SCROLL) int i2, @SafeParcelable.Param(id = MotionEventCompat.AXIS_RELATIVE_X) long j3, @SafeParcelable.Param(id = MotionEventCompat.AXIS_RELATIVE_Y) boolean z3, @SafeParcelable.Param(id = 29) long j4, @Nullable @SafeParcelable.Param(id = MotionEventCompat.AXIS_GENERIC_2) zzao zzaoVar) {
        this.zzbw = str;
        this.zzj = str2;
        this.zzn = uri;
        this.zzy = str3;
        this.zzo = uri2;
        this.zzz = str4;
        this.zzbx = j;
        this.zzby = i;
        this.zzbz = j2;
        this.zzca = str5;
        this.zzcd = z;
        this.zzcb = mostRecentGameInfoEntity;
        this.zzcc = playerLevelInfo;
        this.zzce = z2;
        this.zzcf = str6;
        this.name = str7;
        this.zzcg = uri3;
        this.zzch = str8;
        this.zzci = uri4;
        this.zzcj = str9;
        this.zzck = i2;
        this.zzcl = j3;
        this.zzcm = z3;
        this.zzcn = j4;
        this.zzco = zzaoVar;
    }

    @Override // com.google.android.gms.games.Player
    public final String getPlayerId() {
        return this.zzbw;
    }

    @Override // com.google.android.gms.games.Player
    public final String getDisplayName() {
        return this.zzj;
    }

    @Override // com.google.android.gms.games.Player
    public final void getDisplayName(CharArrayBuffer charArrayBuffer) {
        DataUtils.copyStringToBuffer(this.zzj, charArrayBuffer);
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final String zzh() {
        return this.zzcf;
    }

    @Override // com.google.android.gms.games.Player
    public final String getName() {
        return this.name;
    }

    @Override // com.google.android.gms.games.Player
    public final boolean zzi() {
        return this.zzce;
    }

    @Override // com.google.android.gms.games.Player
    public final boolean hasIconImage() {
        return getIconImageUri() != null;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final Uri getIconImageUri() {
        return this.zzn;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final String getIconImageUrl() {
        return this.zzy;
    }

    @Override // com.google.android.gms.games.Player
    public final boolean hasHiResImage() {
        return getHiResImageUri() != null;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final Uri getHiResImageUri() {
        return this.zzo;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final String getHiResImageUrl() {
        return this.zzz;
    }

    @Override // com.google.android.gms.games.Player
    public final long getRetrievedTimestamp() {
        return this.zzbx;
    }

    @Override // com.google.android.gms.games.Player
    public final long getLastPlayedWithTimestamp() {
        return this.zzbz;
    }

    @Override // com.google.android.gms.games.Player
    public final int zzj() {
        return this.zzby;
    }

    @Override // com.google.android.gms.games.Player
    public final boolean zzk() {
        return this.zzcd;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final String getTitle() {
        return this.zzca;
    }

    @Override // com.google.android.gms.games.Player
    public final void getTitle(CharArrayBuffer charArrayBuffer) {
        DataUtils.copyStringToBuffer(this.zzca, charArrayBuffer);
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final PlayerLevelInfo getLevelInfo() {
        return this.zzcc;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final com.google.android.gms.games.internal.player.zza zzl() {
        return this.zzcb;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final Uri getBannerImageLandscapeUri() {
        return this.zzcg;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final String getBannerImageLandscapeUrl() {
        return this.zzch;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final Uri getBannerImagePortraitUri() {
        return this.zzci;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final String getBannerImagePortraitUrl() {
        return this.zzcj;
    }

    @Override // com.google.android.gms.games.Player
    public final int zzm() {
        return this.zzck;
    }

    @Override // com.google.android.gms.games.Player
    public final long zzn() {
        return this.zzcl;
    }

    @Override // com.google.android.gms.games.Player
    public final boolean isMuted() {
        return this.zzcm;
    }

    @Override // com.google.android.gms.games.Player
    public final long zzo() {
        return this.zzcn;
    }

    @Override // com.google.android.gms.games.Player
    @Nullable
    public final zzap zzp() {
        return this.zzco;
    }

    /* JADX WARN: Can't rename method to resolve collision */
    @Override // com.google.android.gms.common.data.Freezable
    public final Player freeze() {
        return this;
    }

    @Override // com.google.android.gms.common.data.Freezable
    public final boolean isDataValid() {
        return true;
    }

    public final int hashCode() {
        return zza(this);
    }

    static int zza(Player player) {
        return Objects.hashCode(player.getPlayerId(), player.getDisplayName(), Boolean.valueOf(player.zzi()), player.getIconImageUri(), player.getHiResImageUri(), Long.valueOf(player.getRetrievedTimestamp()), player.getTitle(), player.getLevelInfo(), player.zzh(), player.getName(), player.getBannerImageLandscapeUri(), player.getBannerImagePortraitUri(), Integer.valueOf(player.zzm()), Long.valueOf(player.zzn()), Boolean.valueOf(player.isMuted()), Long.valueOf(player.zzo()), player.zzp());
    }

    public final boolean equals(Object obj) {
        return zza(this, obj);
    }

    static boolean zza(Player player, Object obj) {
        if (!(obj instanceof Player)) {
            return false;
        }
        if (player == obj) {
            return true;
        }
        Player player2 = (Player) obj;
        return Objects.equal(player2.getPlayerId(), player.getPlayerId()) && Objects.equal(player2.getDisplayName(), player.getDisplayName()) && Objects.equal(Boolean.valueOf(player2.zzi()), Boolean.valueOf(player.zzi())) && Objects.equal(player2.getIconImageUri(), player.getIconImageUri()) && Objects.equal(player2.getHiResImageUri(), player.getHiResImageUri()) && Objects.equal(Long.valueOf(player2.getRetrievedTimestamp()), Long.valueOf(player.getRetrievedTimestamp())) && Objects.equal(player2.getTitle(), player.getTitle()) && Objects.equal(player2.getLevelInfo(), player.getLevelInfo()) && Objects.equal(player2.zzh(), player.zzh()) && Objects.equal(player2.getName(), player.getName()) && Objects.equal(player2.getBannerImageLandscapeUri(), player.getBannerImageLandscapeUri()) && Objects.equal(player2.getBannerImagePortraitUri(), player.getBannerImagePortraitUri()) && Objects.equal(Integer.valueOf(player2.zzm()), Integer.valueOf(player.zzm())) && Objects.equal(Long.valueOf(player2.zzn()), Long.valueOf(player.zzn())) && Objects.equal(Boolean.valueOf(player2.isMuted()), Boolean.valueOf(player.isMuted())) && Objects.equal(Long.valueOf(player2.zzo()), Long.valueOf(player.zzo())) && Objects.equal(player2.zzp(), player.zzp());
    }

    public final String toString() {
        return zzb(this);
    }

    static String zzb(Player player) {
        Objects.ToStringHelper toStringHelperAdd = Objects.toStringHelper(player).add("PlayerId", player.getPlayerId()).add("DisplayName", player.getDisplayName()).add("HasDebugAccess", Boolean.valueOf(player.zzi())).add("IconImageUri", player.getIconImageUri()).add("IconImageUrl", player.getIconImageUrl()).add("HiResImageUri", player.getHiResImageUri()).add("HiResImageUrl", player.getHiResImageUrl()).add("RetrievedTimestamp", Long.valueOf(player.getRetrievedTimestamp())).add("Title", player.getTitle()).add("LevelInfo", player.getLevelInfo()).add("GamerTag", player.zzh()).add("Name", player.getName()).add("BannerImageLandscapeUri", player.getBannerImageLandscapeUri()).add("BannerImageLandscapeUrl", player.getBannerImageLandscapeUrl()).add("BannerImagePortraitUri", player.getBannerImagePortraitUri()).add("BannerImagePortraitUrl", player.getBannerImagePortraitUrl()).add("GamerFriendStatus", Integer.valueOf(player.zzm())).add("GamerFriendUpdateTimestamp", Long.valueOf(player.zzn())).add("IsMuted", Boolean.valueOf(player.isMuted())).add("totalUnlockedAchievement", Long.valueOf(player.zzo()));
        char[] cArr = {143, 171, 160, 184, 147, 174, 166, 164, 179, 167, 164, 177, 136, 173, 165, 174};
        for (int i = 0; i < 16; i++) {
            cArr[i] = (char) (cArr[i] - '?');
        }
        return toStringHelperAdd.add(new String(cArr), player.zzp()).toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        if (!shouldDowngrade()) {
            int iBeginObjectHeader = SafeParcelWriter.beginObjectHeader(parcel);
            SafeParcelWriter.writeString(parcel, 1, getPlayerId(), false);
            SafeParcelWriter.writeString(parcel, 2, getDisplayName(), false);
            SafeParcelWriter.writeParcelable(parcel, 3, getIconImageUri(), i, false);
            SafeParcelWriter.writeParcelable(parcel, 4, getHiResImageUri(), i, false);
            SafeParcelWriter.writeLong(parcel, 5, getRetrievedTimestamp());
            SafeParcelWriter.writeInt(parcel, 6, this.zzby);
            SafeParcelWriter.writeLong(parcel, 7, getLastPlayedWithTimestamp());
            SafeParcelWriter.writeString(parcel, 8, getIconImageUrl(), false);
            SafeParcelWriter.writeString(parcel, 9, getHiResImageUrl(), false);
            SafeParcelWriter.writeString(parcel, 14, getTitle(), false);
            SafeParcelWriter.writeParcelable(parcel, 15, this.zzcb, i, false);
            SafeParcelWriter.writeParcelable(parcel, 16, getLevelInfo(), i, false);
            SafeParcelWriter.writeBoolean(parcel, 18, this.zzcd);
            SafeParcelWriter.writeBoolean(parcel, 19, this.zzce);
            SafeParcelWriter.writeString(parcel, 20, this.zzcf, false);
            SafeParcelWriter.writeString(parcel, 21, this.name, false);
            SafeParcelWriter.writeParcelable(parcel, 22, getBannerImageLandscapeUri(), i, false);
            SafeParcelWriter.writeString(parcel, 23, getBannerImageLandscapeUrl(), false);
            SafeParcelWriter.writeParcelable(parcel, 24, getBannerImagePortraitUri(), i, false);
            SafeParcelWriter.writeString(parcel, 25, getBannerImagePortraitUrl(), false);
            SafeParcelWriter.writeInt(parcel, 26, this.zzck);
            SafeParcelWriter.writeLong(parcel, 27, this.zzcl);
            SafeParcelWriter.writeBoolean(parcel, 28, this.zzcm);
            SafeParcelWriter.writeLong(parcel, 29, this.zzcn);
            SafeParcelWriter.writeParcelable(parcel, 33, this.zzco, i, false);
            SafeParcelWriter.finishObjectHeader(parcel, iBeginObjectHeader);
            return;
        }
        parcel.writeString(this.zzbw);
        parcel.writeString(this.zzj);
        parcel.writeString(this.zzn == null ? null : this.zzn.toString());
        parcel.writeString(this.zzo != null ? this.zzo.toString() : null);
        parcel.writeLong(this.zzbx);
    }
}
