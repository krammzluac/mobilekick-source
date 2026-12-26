.class public interface abstract Lcom/google/android/gms/games/internal/zze;
.super Ljava/lang/Object;
.source "com.google.android.gms:play-services-games@@19.0.0"


# static fields
.field public static final zzgq:Ljava/lang/String;

.field public static final zzgr:Ljava/lang/String;

.field public static final zzgs:Ljava/lang/String;

.field public static final zzgt:[Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .locals 7

    .prologue
    const/16 v6, 0x21

    const/16 v5, 0x1b

    const/16 v4, 0x16

    const/4 v1, 0x0

    .line 1
    new-array v2, v5, [C

    fill-array-data v2, :array_0

    move v0, v1

    .line 2
    :goto_0
    if-ge v0, v5, :cond_0

    .line 3
    aget-char v3, v2, v0

    add-int/lit8 v3, v3, -0x3f

    int-to-char v3, v3

    aput-char v3, v2, v0

    .line 4
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 5
    :cond_0
    new-instance v0, Ljava/lang/String;

    invoke-direct {v0, v2}, Ljava/lang/String;-><init>([C)V

    .line 6
    sput-object v0, Lcom/google/android/gms/games/internal/zze;->zzgq:Ljava/lang/String;

    .line 7
    new-array v2, v4, [C

    fill-array-data v2, :array_1

    move v0, v1

    .line 8
    :goto_1
    if-ge v0, v4, :cond_1

    .line 9
    aget-char v3, v2, v0

    add-int/lit8 v3, v3, -0x3f

    int-to-char v3, v3

    aput-char v3, v2, v0

    .line 10
    add-int/lit8 v0, v0, 0x1

    goto :goto_1

    .line 11
    :cond_1
    new-instance v0, Ljava/lang/String;

    invoke-direct {v0, v2}, Ljava/lang/String;-><init>([C)V

    .line 12
    sput-object v0, Lcom/google/android/gms/games/internal/zze;->zzgr:Ljava/lang/String;

    .line 13
    new-array v2, v6, [C

    fill-array-data v2, :array_2

    move v0, v1

    .line 14
    :goto_2
    if-ge v0, v6, :cond_2

    .line 15
    aget-char v3, v2, v0

    add-int/lit8 v3, v3, -0x3f

    int-to-char v3, v3

    aput-char v3, v2, v0

    .line 16
    add-int/lit8 v0, v0, 0x1

    goto :goto_2

    .line 17
    :cond_2
    new-instance v0, Ljava/lang/String;

    invoke-direct {v0, v2}, Ljava/lang/String;-><init>([C)V

    .line 18
    sput-object v0, Lcom/google/android/gms/games/internal/zze;->zzgs:Ljava/lang/String;

    .line 19
    const/16 v0, 0x2d

    new-array v0, v0, [Ljava/lang/String;

    const-string v2, "external_player_id"

    aput-object v2, v0, v1

    const/4 v1, 0x1

    const-string v2, "profile_icon_image_id"

    aput-object v2, v0, v1

    const/4 v1, 0x2

    const-string v2, "profile_hi_res_image_id"

    aput-object v2, v0, v1

    const/4 v1, 0x3

    const-string v2, "profile_icon_image_uri"

    aput-object v2, v0, v1

    const/4 v1, 0x4

    const-string v2, "profile_icon_image_url"

    aput-object v2, v0, v1

    const/4 v1, 0x5

    const-string v2, "profile_hi_res_image_uri"

    aput-object v2, v0, v1

    const/4 v1, 0x6

    const-string v2, "profile_hi_res_image_url"

    aput-object v2, v0, v1

    const/4 v1, 0x7

    const-string v2, "profile_name"

    aput-object v2, v0, v1

    const/16 v1, 0x8

    const-string v2, "last_updated"

    aput-object v2, v0, v1

    const/16 v1, 0x9

    const-string v2, "is_in_circles"

    aput-object v2, v0, v1

    const/16 v1, 0xa

    const-string v2, "has_all_public_acls"

    aput-object v2, v0, v1

    const/16 v1, 0xb

    const-string v2, "has_debug_access"

    aput-object v2, v0, v1

    const/16 v1, 0xc

    const-string v2, "is_profile_visible"

    aput-object v2, v0, v1

    const/16 v1, 0xd

    const-string v2, "current_xp_total"

    aput-object v2, v0, v1

    const/16 v1, 0xe

    const-string v2, "current_level"

    aput-object v2, v0, v1

    const/16 v1, 0xf

    const-string v2, "current_level_min_xp"

    aput-object v2, v0, v1

    const/16 v1, 0x10

    const-string v2, "current_level_max_xp"

    aput-object v2, v0, v1

    const/16 v1, 0x11

    const-string v2, "next_level"

    aput-object v2, v0, v1

    const/16 v1, 0x12

    const-string v2, "next_level_max_xp"

    aput-object v2, v0, v1

    const/16 v1, 0x13

    const-string v2, "last_level_up_timestamp"

    aput-object v2, v0, v1

    const/16 v1, 0x14

    const-string v2, "player_title"

    aput-object v2, v0, v1

    const/16 v1, 0x15

    const-string v2, "most_recent_external_game_id"

    aput-object v2, v0, v1

    const-string v1, "most_recent_game_name"

    aput-object v1, v0, v4

    const/16 v1, 0x17

    const-string v2, "most_recent_activity_timestamp"

    aput-object v2, v0, v1

    const/16 v1, 0x18

    const-string v2, "most_recent_game_icon_id"

    aput-object v2, v0, v1

    const/16 v1, 0x19

    const-string v2, "most_recent_game_icon_uri"

    aput-object v2, v0, v1

    const/16 v1, 0x1a

    const-string v2, "most_recent_game_hi_res_id"

    aput-object v2, v0, v1

    const-string v1, "most_recent_game_hi_res_uri"

    aput-object v1, v0, v5

    const/16 v1, 0x1c

    const-string v2, "most_recent_game_featured_id"

    aput-object v2, v0, v1

    const/16 v1, 0x1d

    const-string v2, "most_recent_game_featured_uri"

    aput-object v2, v0, v1

    const/16 v1, 0x1e

    const-string v2, "gamer_tag"

    aput-object v2, v0, v1

    const/16 v1, 0x1f

    const-string v2, "real_name"

    aput-object v2, v0, v1

    const/16 v1, 0x20

    const-string v2, "banner_image_landscape_id"

    aput-object v2, v0, v1

    const-string v1, "banner_image_landscape_uri"

    aput-object v1, v0, v6

    const/16 v1, 0x22

    const-string v2, "banner_image_landscape_url"

    aput-object v2, v0, v1

    const/16 v1, 0x23

    const-string v2, "banner_image_portrait_id"

    aput-object v2, v0, v1

    const/16 v1, 0x24

    const-string v2, "banner_image_portrait_uri"

    aput-object v2, v0, v1

    const/16 v1, 0x25

    const-string v2, "banner_image_portrait_url"

    aput-object v2, v0, v1

    const/16 v1, 0x26

    const-string v2, "gamer_friend_status"

    aput-object v2, v0, v1

    const/16 v1, 0x27

    const-string v2, "gamer_friend_update_timestamp"

    aput-object v2, v0, v1

    const/16 v1, 0x28

    const-string v2, "is_muted"

    aput-object v2, v0, v1

    const/16 v1, 0x29

    const-string v2, "total_unlocked_achievements"

    aput-object v2, v0, v1

    const/16 v1, 0x2a

    sget-object v2, Lcom/google/android/gms/games/internal/zze;->zzgq:Ljava/lang/String;

    aput-object v2, v0, v1

    const/16 v1, 0x2b

    sget-object v2, Lcom/google/android/gms/games/internal/zze;->zzgr:Ljava/lang/String;

    aput-object v2, v0, v1

    const/16 v1, 0x2c

    sget-object v2, Lcom/google/android/gms/games/internal/zze;->zzgs:Ljava/lang/String;

    aput-object v2, v0, v1

    sput-object v0, Lcom/google/android/gms/games/internal/zze;->zzgt:[Ljava/lang/String;

    return-void

    .line 1
    :array_0
    .array-data 2
        0xafs
        0xabs
        0xa0s
        0xb8s
        0x9es
        0xb3s
        0xaes
        0xa6s
        0xa4s
        0xb3s
        0xa7s
        0xa4s
        0xb1s
        0x9es
        0xa5s
        0xb1s
        0xa8s
        0xa4s
        0xads
        0xa3s
        0x9es
        0xb2s
        0xb3s
        0xa0s
        0xb3s
        0xb4s
        0xb2s
    .end array-data

    .line 7
    nop

    :array_1
    .array-data 2
        0xafs
        0xabs
        0xa0s
        0xb8s
        0x9es
        0xb3s
        0xaes
        0xa6s
        0xa4s
        0xb3s
        0xa7s
        0xa4s
        0xb1s
        0x9es
        0xads
        0xa8s
        0xa2s
        0xaas
        0xads
        0xa0s
        0xacs
        0xa4s
    .end array-data

    .line 13
    :array_2
    .array-data 2
        0xafs
        0xabs
        0xa0s
        0xb8s
        0x9es
        0xb3s
        0xaes
        0xa6s
        0xa4s
        0xb3s
        0xa7s
        0xa4s
        0xb1s
        0x9es
        0xa8s
        0xads
        0xb5s
        0xa8s
        0xb3s
        0xa0s
        0xb3s
        0xa8s
        0xaes
        0xads
        0x9es
        0xads
        0xa8s
        0xa2s
        0xaas
        0xads
        0xa0s
        0xacs
        0xa4s
    .end array-data
.end method
