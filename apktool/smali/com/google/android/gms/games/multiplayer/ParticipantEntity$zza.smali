.class final Lcom/google/android/gms/games/multiplayer/ParticipantEntity$zza;
.super Lcom/google/android/gms/games/multiplayer/zzc;
.source "com.google.android.gms:play-services-games@@19.0.0"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/android/gms/games/multiplayer/ParticipantEntity;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x18
    name = "zza"
.end annotation


# direct methods
.method constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/android/gms/games/multiplayer/zzc;-><init>()V

    return-void
.end method


# virtual methods
.method public final synthetic createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 18
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/multiplayer/zzc;->zzf(Landroid/os/Parcel;)Lcom/google/android/gms/games/multiplayer/ParticipantEntity;

    move-result-object v0

    return-object v0
.end method

.method public final zzf(Landroid/os/Parcel;)Lcom/google/android/gms/games/multiplayer/ParticipantEntity;
    .locals 13

    .prologue
    const/4 v0, 0x1

    const/4 v3, 0x0

    const/4 v10, 0x0

    .line 2
    invoke-static {}, Lcom/google/android/gms/games/multiplayer/ParticipantEntity;->zzf()Ljava/lang/Integer;

    move-result-object v1

    invoke-static {v1}, Lcom/google/android/gms/games/multiplayer/ParticipantEntity;->zza(Ljava/lang/Integer;)Z

    move-result v1

    .line 3
    if-nez v1, :cond_0

    const-class v1, Lcom/google/android/gms/games/multiplayer/ParticipantEntity;

    invoke-virtual {v1}, Ljava/lang/Class;->getCanonicalName()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lcom/google/android/gms/games/multiplayer/ParticipantEntity;->zza(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_1

    .line 4
    :cond_0
    invoke-super {p0, p1}, Lcom/google/android/gms/games/multiplayer/zzc;->zzf(Landroid/os/Parcel;)Lcom/google/android/gms/games/multiplayer/ParticipantEntity;

    move-result-object v0

    .line 17
    :goto_0
    return-object v0

    .line 5
    :cond_1
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v1

    .line 6
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v2

    .line 7
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v4

    .line 8
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v9

    .line 9
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v5

    .line 10
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v6

    .line 11
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v7

    if-lez v7, :cond_2

    move v7, v0

    .line 12
    :goto_1
    invoke-virtual {p1}, Landroid/os/Parcel;->readInt()I

    move-result v8

    if-lez v8, :cond_3

    .line 13
    :goto_2
    if-eqz v0, :cond_4

    sget-object v0, Lcom/google/android/gms/games/PlayerEntity;->CREATOR:Landroid/os/Parcelable$Creator;

    invoke-interface {v0, p1}, Landroid/os/Parcelable$Creator;->createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/PlayerEntity;

    move-object v8, v0

    .line 14
    :goto_3
    new-instance v0, Lcom/google/android/gms/games/multiplayer/ParticipantEntity;

    .line 15
    if-nez v4, :cond_5

    move-object v3, v10

    .line 16
    :goto_4
    if-nez v9, :cond_6

    move-object v4, v10

    :goto_5
    const/4 v9, 0x7

    move-object v11, v10

    move-object v12, v10

    invoke-direct/range {v0 .. v12}, Lcom/google/android/gms/games/multiplayer/ParticipantEntity;-><init>(Ljava/lang/String;Ljava/lang/String;Landroid/net/Uri;Landroid/net/Uri;ILjava/lang/String;ZLcom/google/android/gms/games/PlayerEntity;ILcom/google/android/gms/games/multiplayer/ParticipantResult;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_0

    :cond_2
    move v7, v3

    .line 11
    goto :goto_1

    :cond_3
    move v0, v3

    .line 12
    goto :goto_2

    :cond_4
    move-object v8, v10

    .line 13
    goto :goto_3

    .line 15
    :cond_5
    invoke-static {v4}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v3

    goto :goto_4

    .line 16
    :cond_6
    invoke-static {v9}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v4

    goto :goto_5
.end method
