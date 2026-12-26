package com.google.android.gms.games;

import android.database.CharArrayBuffer;
import android.net.Uri;
import android.os.Parcel;
import android.os.Parcelable;
import androidx.core.view.MotionEventCompat;
import com.google.android.apps.common.proguard.UsedByReflection;
import com.google.android.gms.common.internal.Objects;
import com.google.android.gms.common.internal.safeparcel.SafeParcelWriter;
import com.google.android.gms.common.internal.safeparcel.SafeParcelable;
import com.google.android.gms.common.util.DataUtils;
import com.google.android.gms.common.util.RetainForClient;
import com.google.android.gms.games.internal.GamesDowngradeableSafeParcel;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
@UsedByReflection("GamesGmsClientImpl.java")
@RetainForClient
@SafeParcelable.Class(creator = "GameEntityCreator")
@SafeParcelable.Reserved({1000})
public final class GameEntity extends GamesDowngradeableSafeParcel implements Game {
    public static final Parcelable.Creator<GameEntity> CREATOR = new zza();

    @SafeParcelable.Field(getter = "getDescription", id = 5)
    private final String description;

    @SafeParcelable.Field(getter = "getFeaturedImageUrl", id = 20)
    private final String zzaa;

    @SafeParcelable.Field(getter = "isMuted", id = MotionEventCompat.AXIS_WHEEL)
    private final boolean zzab;

    @SafeParcelable.Field(getter = "isIdentitySharingConfirmed", id = MotionEventCompat.AXIS_GAS)
    private final boolean zzac;

    @SafeParcelable.Field(getter = "areSnapshotsEnabled", id = MotionEventCompat.AXIS_BRAKE)
    private final boolean zzad;

    @SafeParcelable.Field(getter = "getThemeColor", id = MotionEventCompat.AXIS_DISTANCE)
    private final String zzae;

    @SafeParcelable.Field(getter = "hasGamepadSupport", id = 25)
    private final boolean zzaf;

    @SafeParcelable.Field(getter = "getApplicationId", id = 1)
    private final String zzi;

    @SafeParcelable.Field(getter = "getDisplayName", id = 2)
    private final String zzj;

    @SafeParcelable.Field(getter = "getPrimaryCategory", id = 3)
    private final String zzk;

    @SafeParcelable.Field(getter = "getSecondaryCategory", id = 4)
    private final String zzl;

    @SafeParcelable.Field(getter = "getDeveloperName", id = 6)
    private final String zzm;

    @SafeParcelable.Field(getter = "getIconImageUri", id = 7)
    private final Uri zzn;

    @SafeParcelable.Field(getter = "getHiResImageUri", id = 8)
    private final Uri zzo;

    @SafeParcelable.Field(getter = "getFeaturedImageUri", id = 9)
    private final Uri zzp;

    @SafeParcelable.Field(getter = "isPlayEnabledGame", id = 10)
    private final boolean zzq;

    @SafeParcelable.Field(getter = "isInstanceInstalled", id = 11)
    private final boolean zzr;

    @SafeParcelable.Field(getter = "getInstancePackageName", id = MotionEventCompat.AXIS_RX)
    private final String zzs;

    @SafeParcelable.Field(getter = "getGameplayAclStatus", id = 13)
    private final int zzt;

    @SafeParcelable.Field(getter = "getAchievementTotalCount", id = 14)
    private final int zzu;

    @SafeParcelable.Field(getter = "getLeaderboardCount", id = 15)
    private final int zzv;

    @SafeParcelable.Field(getter = "isRealTimeMultiplayerEnabled", id = 16)
    private final boolean zzw;

    @SafeParcelable.Field(getter = "isTurnBasedMultiplayerEnabled", id = 17)
    private final boolean zzx;

    @SafeParcelable.Field(getter = "getIconImageUrl", id = 18)
    private final String zzy;

    @SafeParcelable.Field(getter = "getHiResImageUrl", id = 19)
    private final String zzz;

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    static final class zza extends zzc {
        zza() {
        }

        @Override // com.google.android.gms.games.zzc
        /* JADX INFO: renamed from: zzb */
        public final GameEntity createFromParcel(Parcel parcel) {
            if (GameEntity.zzb(GameEntity.getUnparcelClientVersion()) || GameEntity.canUnparcelSafely(GameEntity.class.getCanonicalName())) {
                return super.createFromParcel(parcel);
            }
            String string = parcel.readString();
            String string2 = parcel.readString();
            String string3 = parcel.readString();
            String string4 = parcel.readString();
            String string5 = parcel.readString();
            String string6 = parcel.readString();
            String string7 = parcel.readString();
            Uri uri = string7 == null ? null : Uri.parse(string7);
            String string8 = parcel.readString();
            Uri uri2 = string8 == null ? null : Uri.parse(string8);
            String string9 = parcel.readString();
            return new GameEntity(string, string2, string3, string4, string5, string6, uri, uri2, string9 == null ? null : Uri.parse(string9), parcel.readInt() > 0, parcel.readInt() > 0, parcel.readString(), parcel.readInt(), parcel.readInt(), parcel.readInt(), false, false, null, null, null, false, false, false, null, false);
        }

        @Override // com.google.android.gms.games.zzc, android.os.Parcelable.Creator
        public final /* synthetic */ GameEntity createFromParcel(Parcel parcel) {
            return createFromParcel(parcel);
        }
    }

    public GameEntity(Game game) {
        this.zzi = game.getApplicationId();
        this.zzk = game.getPrimaryCategory();
        this.zzl = game.getSecondaryCategory();
        this.description = game.getDescription();
        this.zzm = game.getDeveloperName();
        this.zzj = game.getDisplayName();
        this.zzn = game.getIconImageUri();
        this.zzy = game.getIconImageUrl();
        this.zzo = game.getHiResImageUri();
        this.zzz = game.getHiResImageUrl();
        this.zzp = game.getFeaturedImageUri();
        this.zzaa = game.getFeaturedImageUrl();
        this.zzq = game.zzb();
        this.zzr = game.zzd();
        this.zzs = game.zze();
        this.zzt = 1;
        this.zzu = game.getAchievementTotalCount();
        this.zzv = game.getLeaderboardCount();
        this.zzw = game.isRealTimeMultiplayerEnabled();
        this.zzx = game.isTurnBasedMultiplayerEnabled();
        this.zzab = game.isMuted();
        this.zzac = game.zzc();
        this.zzad = game.areSnapshotsEnabled();
        this.zzae = game.getThemeColor();
        this.zzaf = game.hasGamepadSupport();
    }

    @SafeParcelable.Constructor
    GameEntity(@SafeParcelable.Param(id = 1) String str, @SafeParcelable.Param(id = 2) String str2, @SafeParcelable.Param(id = 3) String str3, @SafeParcelable.Param(id = 4) String str4, @SafeParcelable.Param(id = 5) String str5, @SafeParcelable.Param(id = 6) String str6, @SafeParcelable.Param(id = 7) Uri uri, @SafeParcelable.Param(id = 8) Uri uri2, @SafeParcelable.Param(id = 9) Uri uri3, @SafeParcelable.Param(id = 10) boolean z, @SafeParcelable.Param(id = 11) boolean z2, @SafeParcelable.Param(id = MotionEventCompat.AXIS_RX) String str7, @SafeParcelable.Param(id = 13) int i, @SafeParcelable.Param(id = 14) int i2, @SafeParcelable.Param(id = 15) int i3, @SafeParcelable.Param(id = 16) boolean z3, @SafeParcelable.Param(id = 17) boolean z4, @SafeParcelable.Param(id = 18) String str8, @SafeParcelable.Param(id = 19) String str9, @SafeParcelable.Param(id = 20) String str10, @SafeParcelable.Param(id = MotionEventCompat.AXIS_WHEEL) boolean z5, @SafeParcelable.Param(id = MotionEventCompat.AXIS_GAS) boolean z6, @SafeParcelable.Param(id = MotionEventCompat.AXIS_BRAKE) boolean z7, @SafeParcelable.Param(id = MotionEventCompat.AXIS_DISTANCE) String str11, @SafeParcelable.Param(id = 25) boolean z8) {
        this.zzi = str;
        this.zzj = str2;
        this.zzk = str3;
        this.zzl = str4;
        this.description = str5;
        this.zzm = str6;
        this.zzn = uri;
        this.zzy = str8;
        this.zzo = uri2;
        this.zzz = str9;
        this.zzp = uri3;
        this.zzaa = str10;
        this.zzq = z;
        this.zzr = z2;
        this.zzs = str7;
        this.zzt = i;
        this.zzu = i2;
        this.zzv = i3;
        this.zzw = z3;
        this.zzx = z4;
        this.zzab = z5;
        this.zzac = z6;
        this.zzad = z7;
        this.zzae = str11;
        this.zzaf = z8;
    }

    @Override // com.google.android.gms.games.Game
    public final String getApplicationId() {
        return this.zzi;
    }

    @Override // com.google.android.gms.games.Game
    public final String getDisplayName() {
        return this.zzj;
    }

    @Override // com.google.android.gms.games.Game
    public final void getDisplayName(CharArrayBuffer charArrayBuffer) {
        DataUtils.copyStringToBuffer(this.zzj, charArrayBuffer);
    }

    @Override // com.google.android.gms.games.Game
    public final String getPrimaryCategory() {
        return this.zzk;
    }

    @Override // com.google.android.gms.games.Game
    public final String getSecondaryCategory() {
        return this.zzl;
    }

    @Override // com.google.android.gms.games.Game
    public final String getDescription() {
        return this.description;
    }

    @Override // com.google.android.gms.games.Game
    public final void getDescription(CharArrayBuffer charArrayBuffer) {
        DataUtils.copyStringToBuffer(this.description, charArrayBuffer);
    }

    @Override // com.google.android.gms.games.Game
    public final String getDeveloperName() {
        return this.zzm;
    }

    @Override // com.google.android.gms.games.Game
    public final void getDeveloperName(CharArrayBuffer charArrayBuffer) {
        DataUtils.copyStringToBuffer(this.zzm, charArrayBuffer);
    }

    @Override // com.google.android.gms.games.Game
    public final Uri getIconImageUri() {
        return this.zzn;
    }

    @Override // com.google.android.gms.games.Game
    public final String getIconImageUrl() {
        return this.zzy;
    }

    @Override // com.google.android.gms.games.Game
    public final Uri getHiResImageUri() {
        return this.zzo;
    }

    @Override // com.google.android.gms.games.Game
    public final String getHiResImageUrl() {
        return this.zzz;
    }

    @Override // com.google.android.gms.games.Game
    public final Uri getFeaturedImageUri() {
        return this.zzp;
    }

    @Override // com.google.android.gms.games.Game
    public final String getFeaturedImageUrl() {
        return this.zzaa;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean isMuted() {
        return this.zzab;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean zzc() {
        return this.zzac;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean zzb() {
        return this.zzq;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean zzd() {
        return this.zzr;
    }

    @Override // com.google.android.gms.games.Game
    public final String zze() {
        return this.zzs;
    }

    @Override // com.google.android.gms.games.Game
    public final int getAchievementTotalCount() {
        return this.zzu;
    }

    @Override // com.google.android.gms.games.Game
    public final int getLeaderboardCount() {
        return this.zzv;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean isRealTimeMultiplayerEnabled() {
        return this.zzw;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean isTurnBasedMultiplayerEnabled() {
        return this.zzx;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean areSnapshotsEnabled() {
        return this.zzad;
    }

    @Override // com.google.android.gms.games.Game
    public final String getThemeColor() {
        return this.zzae;
    }

    @Override // com.google.android.gms.games.Game
    public final boolean hasGamepadSupport() {
        return this.zzaf;
    }

    /* JADX WARN: Can't rename method to resolve collision */
    @Override // com.google.android.gms.common.data.Freezable
    public final Game freeze() {
        return this;
    }

    @Override // com.google.android.gms.common.data.Freezable
    public final boolean isDataValid() {
        return true;
    }

    public final int hashCode() {
        return zza(this);
    }

    static int zza(Game game) {
        return Objects.hashCode(game.getApplicationId(), game.getDisplayName(), game.getPrimaryCategory(), game.getSecondaryCategory(), game.getDescription(), game.getDeveloperName(), game.getIconImageUri(), game.getHiResImageUri(), game.getFeaturedImageUri(), Boolean.valueOf(game.zzb()), Boolean.valueOf(game.zzd()), game.zze(), Integer.valueOf(game.getAchievementTotalCount()), Integer.valueOf(game.getLeaderboardCount()), Boolean.valueOf(game.isRealTimeMultiplayerEnabled()), Boolean.valueOf(game.isTurnBasedMultiplayerEnabled()), Boolean.valueOf(game.isMuted()), Boolean.valueOf(game.zzc()), Boolean.valueOf(game.areSnapshotsEnabled()), game.getThemeColor(), Boolean.valueOf(game.hasGamepadSupport()));
    }

    public final boolean equals(Object obj) {
        return zza(this, obj);
    }

    static boolean zza(Game game, Object obj) {
        if (!(obj instanceof Game)) {
            return false;
        }
        if (game == obj) {
            return true;
        }
        Game game2 = (Game) obj;
        return Objects.equal(game2.getApplicationId(), game.getApplicationId()) && Objects.equal(game2.getDisplayName(), game.getDisplayName()) && Objects.equal(game2.getPrimaryCategory(), game.getPrimaryCategory()) && Objects.equal(game2.getSecondaryCategory(), game.getSecondaryCategory()) && Objects.equal(game2.getDescription(), game.getDescription()) && Objects.equal(game2.getDeveloperName(), game.getDeveloperName()) && Objects.equal(game2.getIconImageUri(), game.getIconImageUri()) && Objects.equal(game2.getHiResImageUri(), game.getHiResImageUri()) && Objects.equal(game2.getFeaturedImageUri(), game.getFeaturedImageUri()) && Objects.equal(Boolean.valueOf(game2.zzb()), Boolean.valueOf(game.zzb())) && Objects.equal(Boolean.valueOf(game2.zzd()), Boolean.valueOf(game.zzd())) && Objects.equal(game2.zze(), game.zze()) && Objects.equal(Integer.valueOf(game2.getAchievementTotalCount()), Integer.valueOf(game.getAchievementTotalCount())) && Objects.equal(Integer.valueOf(game2.getLeaderboardCount()), Integer.valueOf(game.getLeaderboardCount())) && Objects.equal(Boolean.valueOf(game2.isRealTimeMultiplayerEnabled()), Boolean.valueOf(game.isRealTimeMultiplayerEnabled())) && Objects.equal(Boolean.valueOf(game2.isTurnBasedMultiplayerEnabled()), Boolean.valueOf(game.isTurnBasedMultiplayerEnabled())) && Objects.equal(Boolean.valueOf(game2.isMuted()), Boolean.valueOf(game.isMuted())) && Objects.equal(Boolean.valueOf(game2.zzc()), Boolean.valueOf(game.zzc())) && Objects.equal(Boolean.valueOf(game2.areSnapshotsEnabled()), Boolean.valueOf(game.areSnapshotsEnabled())) && Objects.equal(game2.getThemeColor(), game.getThemeColor()) && Objects.equal(Boolean.valueOf(game2.hasGamepadSupport()), Boolean.valueOf(game.hasGamepadSupport()));
    }

    public final String toString() {
        return zzb(this);
    }

    static String zzb(Game game) {
        return Objects.toStringHelper(game).add("ApplicationId", game.getApplicationId()).add("DisplayName", game.getDisplayName()).add("PrimaryCategory", game.getPrimaryCategory()).add("SecondaryCategory", game.getSecondaryCategory()).add("Description", game.getDescription()).add("DeveloperName", game.getDeveloperName()).add("IconImageUri", game.getIconImageUri()).add("IconImageUrl", game.getIconImageUrl()).add("HiResImageUri", game.getHiResImageUri()).add("HiResImageUrl", game.getHiResImageUrl()).add("FeaturedImageUri", game.getFeaturedImageUri()).add("FeaturedImageUrl", game.getFeaturedImageUrl()).add("PlayEnabledGame", Boolean.valueOf(game.zzb())).add("InstanceInstalled", Boolean.valueOf(game.zzd())).add("InstancePackageName", game.zze()).add("AchievementTotalCount", Integer.valueOf(game.getAchievementTotalCount())).add("LeaderboardCount", Integer.valueOf(game.getLeaderboardCount())).add("RealTimeMultiplayerEnabled", Boolean.valueOf(game.isRealTimeMultiplayerEnabled())).add("TurnBasedMultiplayerEnabled", Boolean.valueOf(game.isTurnBasedMultiplayerEnabled())).add("AreSnapshotsEnabled", Boolean.valueOf(game.areSnapshotsEnabled())).add("ThemeColor", game.getThemeColor()).add("HasGamepadSupport", Boolean.valueOf(game.hasGamepadSupport())).toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        if (!shouldDowngrade()) {
            int iBeginObjectHeader = SafeParcelWriter.beginObjectHeader(parcel);
            SafeParcelWriter.writeString(parcel, 1, getApplicationId(), false);
            SafeParcelWriter.writeString(parcel, 2, getDisplayName(), false);
            SafeParcelWriter.writeString(parcel, 3, getPrimaryCategory(), false);
            SafeParcelWriter.writeString(parcel, 4, getSecondaryCategory(), false);
            SafeParcelWriter.writeString(parcel, 5, getDescription(), false);
            SafeParcelWriter.writeString(parcel, 6, getDeveloperName(), false);
            SafeParcelWriter.writeParcelable(parcel, 7, getIconImageUri(), i, false);
            SafeParcelWriter.writeParcelable(parcel, 8, getHiResImageUri(), i, false);
            SafeParcelWriter.writeParcelable(parcel, 9, getFeaturedImageUri(), i, false);
            SafeParcelWriter.writeBoolean(parcel, 10, this.zzq);
            SafeParcelWriter.writeBoolean(parcel, 11, this.zzr);
            SafeParcelWriter.writeString(parcel, 12, this.zzs, false);
            SafeParcelWriter.writeInt(parcel, 13, this.zzt);
            SafeParcelWriter.writeInt(parcel, 14, getAchievementTotalCount());
            SafeParcelWriter.writeInt(parcel, 15, getLeaderboardCount());
            SafeParcelWriter.writeBoolean(parcel, 16, isRealTimeMultiplayerEnabled());
            SafeParcelWriter.writeBoolean(parcel, 17, isTurnBasedMultiplayerEnabled());
            SafeParcelWriter.writeString(parcel, 18, getIconImageUrl(), false);
            SafeParcelWriter.writeString(parcel, 19, getHiResImageUrl(), false);
            SafeParcelWriter.writeString(parcel, 20, getFeaturedImageUrl(), false);
            SafeParcelWriter.writeBoolean(parcel, 21, this.zzab);
            SafeParcelWriter.writeBoolean(parcel, 22, this.zzac);
            SafeParcelWriter.writeBoolean(parcel, 23, areSnapshotsEnabled());
            SafeParcelWriter.writeString(parcel, 24, getThemeColor(), false);
            SafeParcelWriter.writeBoolean(parcel, 25, hasGamepadSupport());
            SafeParcelWriter.finishObjectHeader(parcel, iBeginObjectHeader);
            return;
        }
        parcel.writeString(this.zzi);
        parcel.writeString(this.zzj);
        parcel.writeString(this.zzk);
        parcel.writeString(this.zzl);
        parcel.writeString(this.description);
        parcel.writeString(this.zzm);
        parcel.writeString(this.zzn == null ? null : this.zzn.toString());
        parcel.writeString(this.zzo == null ? null : this.zzo.toString());
        parcel.writeString(this.zzp != null ? this.zzp.toString() : null);
        parcel.writeInt(this.zzq ? 1 : 0);
        parcel.writeInt(this.zzr ? 1 : 0);
        parcel.writeString(this.zzs);
        parcel.writeInt(this.zzt);
        parcel.writeInt(this.zzu);
        parcel.writeInt(this.zzv);
    }
}
