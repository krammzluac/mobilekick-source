.class public final Lcom/google/android/gms/games/GamesClientStatusCodes;
.super Lcom/google/android/gms/common/api/CommonStatusCodes;
.source "com.google.android.gms:play-services-games@@19.0.0"


# static fields
.field public static final ACHIEVEMENT_NOT_INCREMENTAL:I = 0x67c2

.field public static final ACHIEVEMENT_UNKNOWN:I = 0x67c1

.field public static final ACHIEVEMENT_UNLOCKED:I = 0x67c3

.field public static final ACHIEVEMENT_UNLOCK_FAILURE:I = 0x67c0

.field public static final APP_MISCONFIGURED:I = 0x678c

.field public static final GAME_NOT_FOUND:I = 0x678d

.field public static final INVALID_REAL_TIME_ROOM_ID:I = 0x67ea

.field public static final LICENSE_CHECK_FAILED:I = 0x678b

.field public static final MATCH_ERROR_ALREADY_REMATCHED:I = 0x67e3

.field public static final MATCH_ERROR_INACTIVE_MATCH:I = 0x67df

.field public static final MATCH_ERROR_INVALID_MATCH_RESULTS:I = 0x67e2

.field public static final MATCH_ERROR_INVALID_MATCH_STATE:I = 0x67e0

.field public static final MATCH_ERROR_INVALID_PARTICIPANT_STATE:I = 0x67de

.field public static final MATCH_ERROR_LOCALLY_MODIFIED:I = 0x67e5

.field public static final MATCH_ERROR_OUT_OF_DATE_VERSION:I = 0x67e1

.field public static final MATCH_NOT_FOUND:I = 0x67e4

.field public static final MULTIPLAYER_DISABLED:I = 0x67d7

.field public static final MULTIPLAYER_ERROR_CREATION_NOT_ALLOWED:I = 0x67d4

.field public static final MULTIPLAYER_ERROR_INVALID_MULTIPLAYER_TYPE:I = 0x67d6

.field public static final MULTIPLAYER_ERROR_INVALID_OPERATION:I = 0x67d8

.field public static final MULTIPLAYER_ERROR_NOT_TRUSTED_TESTER:I = 0x67d5

.field public static final NETWORK_ERROR_NO_DATA:I = 0x6788

.field public static final NETWORK_ERROR_OPERATION_FAILED:I = 0x678a

.field public static final OPERATION_IN_FLIGHT:I = 0x67ef

.field public static final PARTICIPANT_NOT_CONNECTED:I = 0x67eb

.field public static final REAL_TIME_CONNECTION_FAILED:I = 0x67e8

.field public static final REAL_TIME_INACTIVE_ROOM:I = 0x67ed

.field public static final REAL_TIME_MESSAGE_SEND_FAILED:I = 0x67e9

.field public static final REAL_TIME_ROOM_NOT_JOINED:I = 0x67ec

.field public static final SNAPSHOT_COMMIT_FAILED:I = 0x67cd

.field public static final SNAPSHOT_CONFLICT_MISSING:I = 0x67d0

.field public static final SNAPSHOT_CONTENTS_UNAVAILABLE:I = 0x67cc

.field public static final SNAPSHOT_CREATION_FAILED:I = 0x67cb

.field public static final SNAPSHOT_FOLDER_UNAVAILABLE:I = 0x67cf

.field public static final SNAPSHOT_NOT_FOUND:I = 0x67ca

.field public static final VIDEO_ALREADY_CAPTURING:I = 0x6801

.field public static final VIDEO_NOT_ACTIVE:I = 0x67fc

.field public static final VIDEO_OUT_OF_DISK_SPACE:I = 0x6802

.field public static final VIDEO_PERMISSION_ERROR:I = 0x67fe

.field public static final VIDEO_STORAGE_ERROR:I = 0x67ff

.field public static final VIDEO_UNEXPECTED_CAPTURE_ERROR:I = 0x6800

.field public static final VIDEO_UNSUPPORTED:I = 0x67fd


# direct methods
.method private constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/android/gms/common/api/CommonStatusCodes;-><init>()V

    .line 2
    return-void
.end method

.method public static getStatusCodeString(I)Ljava/lang/String;
    .locals 1

    .prologue
    .line 4
    sparse-switch p0, :sswitch_data_0

    .line 79
    invoke-static {p0}, Lcom/google/android/gms/common/api/CommonStatusCodes;->getStatusCodeString(I)Ljava/lang/String;

    move-result-object v0

    :goto_0
    return-object v0

    .line 5
    :sswitch_0
    const-string v0, "CLIENT_RECONNECT_REQUIRED"

    goto :goto_0

    .line 6
    :sswitch_1
    const-string v0, "NETWORK_ERROR_STALE_DATA"

    goto :goto_0

    .line 7
    :sswitch_2
    const-string v0, "NETWORK_ERROR_NO_DATA"

    goto :goto_0

    .line 8
    :sswitch_3
    const-string v0, "NETWORK_ERROR_OPERATION_DEFERRED"

    goto :goto_0

    .line 9
    :sswitch_4
    const-string v0, "NETWORK_ERROR_OPERATION_FAILED"

    goto :goto_0

    .line 10
    :sswitch_5
    const-string v0, "LICENSE_CHECK_FAILED"

    goto :goto_0

    .line 11
    :sswitch_6
    const-string v0, "APP_MISCONFIGURED"

    goto :goto_0

    .line 12
    :sswitch_7
    const-string v0, "GAME_NOT_FOUND"

    goto :goto_0

    .line 13
    :sswitch_8
    const-string v0, "RESOLVE_STALE_OR_NO_DATA"

    goto :goto_0

    .line 14
    :sswitch_9
    const-string v0, "AUTH_ERROR_HARD"

    goto :goto_0

    .line 15
    :sswitch_a
    const-string v0, "AUTH_ERROR_USER_RECOVERABLE"

    goto :goto_0

    .line 16
    :sswitch_b
    const-string v0, "AUTH_ERROR_UNREGISTERED_CLIENT_ID"

    goto :goto_0

    .line 17
    :sswitch_c
    const-string v0, "AUTH_ERROR_API_ACCESS_DENIED"

    goto :goto_0

    .line 18
    :sswitch_d
    const-string v0, "AUTH_ERROR_ACCOUNT_NOT_USABLE"

    goto :goto_0

    .line 19
    :sswitch_e
    const-string v0, "AUTH_ERROR_ACCOUNT_UNICORN"

    goto :goto_0

    .line 20
    :sswitch_f
    const-string v0, "PLAYER_OOB_REQUIRED"

    goto :goto_0

    .line 21
    :sswitch_10
    const-string v0, "PLAYER_LEVEL_UP"

    goto :goto_0

    .line 22
    :sswitch_11
    const-string v0, "REQUEST_UPDATE_PARTIAL_SUCCESS"

    goto :goto_0

    .line 23
    :sswitch_12
    const-string v0, "REQUEST_UPDATE_TOTAL_FAILURE"

    goto :goto_0

    .line 24
    :sswitch_13
    const-string v0, "REQUEST_TOO_MANY_RECIPIENTS"

    goto :goto_0

    .line 25
    :sswitch_14
    const-string v0, "ACHIEVEMENT_UNLOCK_FAILURE"

    goto :goto_0

    .line 26
    :sswitch_15
    const-string v0, "ACHIEVEMENT_UNKNOWN"

    goto :goto_0

    .line 27
    :sswitch_16
    const-string v0, "ACHIEVEMENT_NOT_INCREMENTAL"

    goto :goto_0

    .line 28
    :sswitch_17
    const-string v0, "ACHIEVEMENT_UNLOCKED"

    goto :goto_0

    .line 29
    :sswitch_18
    const-string v0, "SNAPSHOT_NOT_FOUND"

    goto :goto_0

    .line 30
    :sswitch_19
    const-string v0, "SNAPSHOT_CREATION_FAILED"

    goto :goto_0

    .line 31
    :sswitch_1a
    const-string v0, "SNAPSHOT_CONTENTS_UNAVAILABLE"

    goto :goto_0

    .line 32
    :sswitch_1b
    const-string v0, "SNAPSHOT_COMMIT_FAILED"

    goto :goto_0

    .line 33
    :sswitch_1c
    const-string v0, "SNAPSHOT_CONFLICT"

    goto :goto_0

    .line 34
    :sswitch_1d
    const-string v0, "SNAPSHOT_CONFLICT_MISSING"

    goto :goto_0

    .line 35
    :sswitch_1e
    const-string v0, "SNAPSHOT_FOLDER_UNAVAILABLE"

    goto :goto_0

    .line 36
    :sswitch_1f
    const-string v0, "MULTIPLAYER_ERROR_CREATION_NOT_ALLOWED"

    goto :goto_0

    .line 37
    :sswitch_20
    const-string v0, "MULTIPLAYER_ERROR_NOT_TRUSTED_TESTER"

    goto :goto_0

    .line 38
    :sswitch_21
    const-string v0, "MULTIPLAYER_ERROR_INVALID_MULTIPLAYER_TYPE"

    goto :goto_0

    .line 39
    :sswitch_22
    const-string v0, "MULTIPLAYER_DISABLED"

    goto :goto_0

    .line 40
    :sswitch_23
    const-string v0, "MULTIPLAYER_ERROR_INVALID_OPERATION"

    goto :goto_0

    .line 41
    :sswitch_24
    const-string v0, "MATCH_ERROR_INVALID_PARTICIPANT_STATE"

    goto :goto_0

    .line 42
    :sswitch_25
    const-string v0, "MATCH_ERROR_INACTIVE_MATCH"

    goto :goto_0

    .line 43
    :sswitch_26
    const-string v0, "MATCH_ERROR_INVALID_MATCH_STATE"

    goto :goto_0

    .line 44
    :sswitch_27
    const-string v0, "MATCH_ERROR_OUT_OF_DATE_VERSION"

    goto :goto_0

    .line 45
    :sswitch_28
    const-string v0, "MATCH_ERROR_INVALID_MATCH_RESULTS"

    goto :goto_0

    .line 46
    :sswitch_29
    const-string v0, "MATCH_ERROR_ALREADY_REMATCHED"

    goto :goto_0

    .line 47
    :sswitch_2a
    const-string v0, "MATCH_NOT_FOUND"

    goto/16 :goto_0

    .line 48
    :sswitch_2b
    const-string v0, "MATCH_ERROR_LOCALLY_MODIFIED"

    goto/16 :goto_0

    .line 49
    :sswitch_2c
    const-string v0, "REAL_TIME_CONNECTION_FAILED"

    goto/16 :goto_0

    .line 50
    :sswitch_2d
    const-string v0, "REAL_TIME_MESSAGE_SEND_FAILED"

    goto/16 :goto_0

    .line 51
    :sswitch_2e
    const-string v0, "INVALID_REAL_TIME_ROOM_ID"

    goto/16 :goto_0

    .line 52
    :sswitch_2f
    const-string v0, "PARTICIPANT_NOT_CONNECTED"

    goto/16 :goto_0

    .line 53
    :sswitch_30
    const-string v0, "REAL_TIME_ROOM_NOT_JOINED"

    goto/16 :goto_0

    .line 54
    :sswitch_31
    const-string v0, "REAL_TIME_INACTIVE_ROOM"

    goto/16 :goto_0

    .line 55
    :sswitch_32
    const-string v0, "REAL_TIME_SERVICE_NOT_CONNECTED"

    goto/16 :goto_0

    .line 56
    :sswitch_33
    const-string v0, "OPERATION_IN_FLIGHT"

    goto/16 :goto_0

    .line 57
    :sswitch_34
    const-string v0, "MILESTONE_CLAIMED_PREVIOUSLY"

    goto/16 :goto_0

    .line 58
    :sswitch_35
    const-string v0, "MILESTONE_CLAIM_FAILED"

    goto/16 :goto_0

    .line 59
    :sswitch_36
    const-string v0, "QUEST_NO_LONGER_AVAILABLE"

    goto/16 :goto_0

    .line 60
    :sswitch_37
    const-string v0, "QUEST_NOT_STARTED"

    goto/16 :goto_0

    .line 61
    :sswitch_38
    const-string v0, "VIDEO_NOT_ACTIVE"

    goto/16 :goto_0

    .line 62
    :sswitch_39
    const-string v0, "VIDEO_UNSUPPORTED"

    goto/16 :goto_0

    .line 63
    :sswitch_3a
    const-string v0, "VIDEO_PERMISSION_ERROR"

    goto/16 :goto_0

    .line 64
    :sswitch_3b
    const-string v0, "VIDEO_STORAGE_ERROR"

    goto/16 :goto_0

    .line 65
    :sswitch_3c
    const-string v0, "VIDEO_UNEXPECTED_CAPTURE_ERROR"

    goto/16 :goto_0

    .line 66
    :sswitch_3d
    const-string v0, "VIDEO_ALREADY_CAPTURING"

    goto/16 :goto_0

    .line 67
    :sswitch_3e
    const-string v0, "VIDEO_OUT_OF_DISK_SPACE"

    goto/16 :goto_0

    .line 68
    :sswitch_3f
    const-string v0, "VIDEO_NO_MIC"

    goto/16 :goto_0

    .line 69
    :sswitch_40
    const-string v0, "VIDEO_NO_CAMERA"

    goto/16 :goto_0

    .line 70
    :sswitch_41
    const-string v0, "VIDEO_SCREEN_OFF"

    goto/16 :goto_0

    .line 71
    :sswitch_42
    const-string v0, "VIDEO_RELEASE_TIMEOUT"

    goto/16 :goto_0

    .line 72
    :sswitch_43
    const-string v0, "VIDEO_MISSING_OVERLAY_PERMISSION"

    goto/16 :goto_0

    .line 73
    :sswitch_44
    const-string v0, "VIDEO_CAPTURE_VIDEO_PERMISSION_REQUIRED"

    goto/16 :goto_0

    .line 74
    :sswitch_45
    const-string v0, "CAPTURE_ALREADY_PAUSED"

    goto/16 :goto_0

    .line 75
    :sswitch_46
    const-string v0, "VIDEO_CAPTURE_OVERLAY_VISIBLE"

    goto/16 :goto_0

    .line 76
    :sswitch_47
    const-string v0, "CLIENT_LOADING"

    goto/16 :goto_0

    .line 77
    :sswitch_48
    const-string v0, "CLIENT_EMPTY"

    goto/16 :goto_0

    .line 78
    :sswitch_49
    const-string v0, "CLIENT_HIDDEN"

    goto/16 :goto_0

    .line 4
    :sswitch_data_0
    .sparse-switch
        0x6786 -> :sswitch_0
        0x6787 -> :sswitch_1
        0x6788 -> :sswitch_2
        0x6789 -> :sswitch_3
        0x678a -> :sswitch_4
        0x678b -> :sswitch_5
        0x678c -> :sswitch_6
        0x678d -> :sswitch_7
        0x6798 -> :sswitch_8
        0x67a2 -> :sswitch_9
        0x67a3 -> :sswitch_a
        0x67a4 -> :sswitch_b
        0x67a5 -> :sswitch_c
        0x67a6 -> :sswitch_d
        0x67a7 -> :sswitch_e
        0x67ac -> :sswitch_f
        0x67ad -> :sswitch_10
        0x67b6 -> :sswitch_11
        0x67b7 -> :sswitch_12
        0x67b8 -> :sswitch_13
        0x67c0 -> :sswitch_14
        0x67c1 -> :sswitch_15
        0x67c2 -> :sswitch_16
        0x67c3 -> :sswitch_17
        0x67ca -> :sswitch_18
        0x67cb -> :sswitch_19
        0x67cc -> :sswitch_1a
        0x67cd -> :sswitch_1b
        0x67ce -> :sswitch_1c
        0x67cf -> :sswitch_1e
        0x67d0 -> :sswitch_1d
        0x67d4 -> :sswitch_1f
        0x67d5 -> :sswitch_20
        0x67d6 -> :sswitch_21
        0x67d7 -> :sswitch_22
        0x67d8 -> :sswitch_23
        0x67de -> :sswitch_24
        0x67df -> :sswitch_25
        0x67e0 -> :sswitch_26
        0x67e1 -> :sswitch_27
        0x67e2 -> :sswitch_28
        0x67e3 -> :sswitch_29
        0x67e4 -> :sswitch_2a
        0x67e5 -> :sswitch_2b
        0x67e8 -> :sswitch_2c
        0x67e9 -> :sswitch_2d
        0x67ea -> :sswitch_2e
        0x67eb -> :sswitch_2f
        0x67ec -> :sswitch_30
        0x67ed -> :sswitch_31
        0x67ee -> :sswitch_32
        0x67ef -> :sswitch_33
        0x67f2 -> :sswitch_34
        0x67f3 -> :sswitch_35
        0x67f4 -> :sswitch_36
        0x67f5 -> :sswitch_37
        0x67fc -> :sswitch_38
        0x67fd -> :sswitch_39
        0x67fe -> :sswitch_3a
        0x67ff -> :sswitch_3b
        0x6800 -> :sswitch_3c
        0x6801 -> :sswitch_3d
        0x6802 -> :sswitch_3e
        0x6803 -> :sswitch_3f
        0x6804 -> :sswitch_40
        0x6805 -> :sswitch_41
        0x6806 -> :sswitch_42
        0x6807 -> :sswitch_44
        0x6808 -> :sswitch_45
        0x681a -> :sswitch_43
        0x681c -> :sswitch_46
        0x684c -> :sswitch_47
        0x684d -> :sswitch_48
        0x684e -> :sswitch_49
    .end sparse-switch
.end method

.method public static zza(I)Lcom/google/android/gms/common/api/Status;
    .locals 2

    .prologue
    .line 3
    new-instance v0, Lcom/google/android/gms/common/api/Status;

    invoke-static {p0}, Lcom/google/android/gms/games/GamesClientStatusCodes;->getStatusCodeString(I)Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, p0, v1}, Lcom/google/android/gms/common/api/Status;-><init>(ILjava/lang/String;)V

    return-object v0
.end method

.method public static zza(Lcom/google/android/gms/common/api/Status;)Lcom/google/android/gms/common/api/Status;
    .locals 4

    .prologue
    .line 157
    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getStatusCode()I

    move-result v0

    .line 158
    invoke-static {v0}, Lcom/google/android/gms/games/GamesClientStatusCodes;->zzb(I)I

    move-result v1

    .line 159
    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getStatusCode()I

    move-result v2

    if-ne v1, v2, :cond_0

    .line 169
    :goto_0
    :pswitch_0
    return-object p0

    .line 161
    :cond_0
    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getStatusCode()I

    move-result v2

    invoke-static {v2}, Lcom/google/android/gms/games/GamesStatusCodes;->getStatusString(I)Ljava/lang/String;

    move-result-object v2

    .line 162
    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getStatusMessage()Ljava/lang/String;

    move-result-object v3

    .line 163
    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_1

    .line 164
    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getResolution()Landroid/app/PendingIntent;

    move-result-object v0

    .line 165
    new-instance p0, Lcom/google/android/gms/common/api/Status;

    invoke-static {v1}, Lcom/google/android/gms/games/GamesClientStatusCodes;->getStatusCodeString(I)Ljava/lang/String;

    move-result-object v2

    invoke-direct {p0, v1, v2, v0}, Lcom/google/android/gms/common/api/Status;-><init>(ILjava/lang/String;Landroid/app/PendingIntent;)V

    goto :goto_0

    .line 167
    :cond_1
    packed-switch v0, :pswitch_data_0

    .line 169
    :pswitch_1
    new-instance v0, Lcom/google/android/gms/common/api/Status;

    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getStatusMessage()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p0}, Lcom/google/android/gms/common/api/Status;->getResolution()Landroid/app/PendingIntent;

    move-result-object v3

    invoke-direct {v0, v1, v2, v3}, Lcom/google/android/gms/common/api/Status;-><init>(ILjava/lang/String;Landroid/app/PendingIntent;)V

    move-object p0, v0

    goto :goto_0

    .line 167
    nop

    :pswitch_data_0
    .packed-switch 0x2
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_0
        :pswitch_1
        :pswitch_0
    .end packed-switch
.end method

.method public static zzb(I)I
    .locals 0

    .prologue
    .line 80
    sparse-switch p0, :sswitch_data_0

    .line 156
    :goto_0
    return p0

    .line 81
    :sswitch_0
    const/16 p0, 0x8

    goto :goto_0

    .line 82
    :sswitch_1
    const/16 p0, 0x6786

    goto :goto_0

    .line 83
    :sswitch_2
    const/16 p0, 0x6787

    goto :goto_0

    .line 84
    :sswitch_3
    const/16 p0, 0x6788

    goto :goto_0

    .line 85
    :sswitch_4
    const/16 p0, 0x6789

    goto :goto_0

    .line 86
    :sswitch_5
    const/16 p0, 0x678a

    goto :goto_0

    .line 87
    :sswitch_6
    const/16 p0, 0x678b

    goto :goto_0

    .line 88
    :sswitch_7
    const/16 p0, 0x678c

    goto :goto_0

    .line 89
    :sswitch_8
    const/16 p0, 0x678d

    goto :goto_0

    .line 90
    :sswitch_9
    const/16 p0, 0x6798

    goto :goto_0

    .line 91
    :sswitch_a
    const/16 p0, 0x67a2

    goto :goto_0

    .line 92
    :sswitch_b
    const/16 p0, 0x67a3

    goto :goto_0

    .line 93
    :sswitch_c
    const/16 p0, 0x67a4

    goto :goto_0

    .line 94
    :sswitch_d
    const/16 p0, 0x67a5

    goto :goto_0

    .line 95
    :sswitch_e
    const/16 p0, 0x67a6

    goto :goto_0

    .line 96
    :sswitch_f
    const/16 p0, 0x67a7

    goto :goto_0

    .line 97
    :sswitch_10
    const/16 p0, 0x67ac

    goto :goto_0

    .line 98
    :sswitch_11
    const/16 p0, 0x67ad

    goto :goto_0

    .line 99
    :sswitch_12
    const/16 p0, 0x67b6

    goto :goto_0

    .line 100
    :sswitch_13
    const/16 p0, 0x67b7

    goto :goto_0

    .line 101
    :sswitch_14
    const/16 p0, 0x67b8

    goto :goto_0

    .line 102
    :sswitch_15
    const/16 p0, 0x67c0

    goto :goto_0

    .line 103
    :sswitch_16
    const/16 p0, 0x67c1

    goto :goto_0

    .line 104
    :sswitch_17
    const/16 p0, 0x67c2

    goto :goto_0

    .line 105
    :sswitch_18
    const/16 p0, 0x67c3

    goto :goto_0

    .line 106
    :sswitch_19
    const/16 p0, 0x67ca

    goto :goto_0

    .line 107
    :sswitch_1a
    const/16 p0, 0x67cb

    goto :goto_0

    .line 108
    :sswitch_1b
    const/16 p0, 0x67cc

    goto :goto_0

    .line 109
    :sswitch_1c
    const/16 p0, 0x67cd

    goto :goto_0

    .line 110
    :sswitch_1d
    const/16 p0, 0x67ce

    goto :goto_0

    .line 111
    :sswitch_1e
    const/16 p0, 0x67d0

    goto :goto_0

    .line 112
    :sswitch_1f
    const/16 p0, 0x67cf

    goto :goto_0

    .line 113
    :sswitch_20
    const/16 p0, 0x67d4

    goto :goto_0

    .line 114
    :sswitch_21
    const/16 p0, 0x67d5

    goto :goto_0

    .line 115
    :sswitch_22
    const/16 p0, 0x67d6

    goto :goto_0

    .line 116
    :sswitch_23
    const/16 p0, 0x67d7

    goto :goto_0

    .line 117
    :sswitch_24
    const/16 p0, 0x67d8

    goto :goto_0

    .line 118
    :sswitch_25
    const/16 p0, 0x67de

    goto :goto_0

    .line 119
    :sswitch_26
    const/16 p0, 0x67df

    goto :goto_0

    .line 120
    :sswitch_27
    const/16 p0, 0x67e0

    goto :goto_0

    .line 121
    :sswitch_28
    const/16 p0, 0x67e1

    goto :goto_0

    .line 122
    :sswitch_29
    const/16 p0, 0x67e2

    goto :goto_0

    .line 123
    :sswitch_2a
    const/16 p0, 0x67e3

    goto/16 :goto_0

    .line 124
    :sswitch_2b
    const/16 p0, 0x67e4

    goto/16 :goto_0

    .line 125
    :sswitch_2c
    const/16 p0, 0x67e5

    goto/16 :goto_0

    .line 126
    :sswitch_2d
    const/16 p0, 0x67e8

    goto/16 :goto_0

    .line 127
    :sswitch_2e
    const/16 p0, 0x67e9

    goto/16 :goto_0

    .line 128
    :sswitch_2f
    const/16 p0, 0x67ea

    goto/16 :goto_0

    .line 129
    :sswitch_30
    const/16 p0, 0x67eb

    goto/16 :goto_0

    .line 130
    :sswitch_31
    const/16 p0, 0x67ec

    goto/16 :goto_0

    .line 131
    :sswitch_32
    const/16 p0, 0x67ed

    goto/16 :goto_0

    .line 132
    :sswitch_33
    const/16 p0, 0x67ee

    goto/16 :goto_0

    .line 133
    :sswitch_34
    const/16 p0, 0x67ef

    goto/16 :goto_0

    .line 134
    :sswitch_35
    const/16 p0, 0x67f2

    goto/16 :goto_0

    .line 135
    :sswitch_36
    const/16 p0, 0x67f3

    goto/16 :goto_0

    .line 136
    :sswitch_37
    const/16 p0, 0x67f4

    goto/16 :goto_0

    .line 137
    :sswitch_38
    const/16 p0, 0x67f5

    goto/16 :goto_0

    .line 138
    :sswitch_39
    const/16 p0, 0x67fc

    goto/16 :goto_0

    .line 139
    :sswitch_3a
    const/16 p0, 0x67fd

    goto/16 :goto_0

    .line 140
    :sswitch_3b
    const/16 p0, 0x67fe

    goto/16 :goto_0

    .line 141
    :sswitch_3c
    const/16 p0, 0x67ff

    goto/16 :goto_0

    .line 142
    :sswitch_3d
    const/16 p0, 0x6800

    goto/16 :goto_0

    .line 143
    :sswitch_3e
    const/16 p0, 0x6801

    goto/16 :goto_0

    .line 144
    :sswitch_3f
    const/16 p0, 0x6802

    goto/16 :goto_0

    .line 145
    :sswitch_40
    const/16 p0, 0x6803

    goto/16 :goto_0

    .line 146
    :sswitch_41
    const/16 p0, 0x6804

    goto/16 :goto_0

    .line 147
    :sswitch_42
    const/16 p0, 0x6805

    goto/16 :goto_0

    .line 148
    :sswitch_43
    const/16 p0, 0x6806

    goto/16 :goto_0

    .line 149
    :sswitch_44
    const/16 p0, 0x681a

    goto/16 :goto_0

    .line 150
    :sswitch_45
    const/16 p0, 0x6807

    goto/16 :goto_0

    .line 151
    :sswitch_46
    const/16 p0, 0x6808

    goto/16 :goto_0

    .line 152
    :sswitch_47
    const/16 p0, 0x681c

    goto/16 :goto_0

    .line 153
    :sswitch_48
    const/16 p0, 0x684c

    goto/16 :goto_0

    .line 154
    :sswitch_49
    const/16 p0, 0x684d

    goto/16 :goto_0

    .line 155
    :sswitch_4a
    const/16 p0, 0x684e

    goto/16 :goto_0

    .line 80
    :sswitch_data_0
    .sparse-switch
        0x1 -> :sswitch_0
        0x2 -> :sswitch_1
        0x3 -> :sswitch_2
        0x4 -> :sswitch_3
        0x5 -> :sswitch_4
        0x6 -> :sswitch_5
        0x7 -> :sswitch_6
        0x8 -> :sswitch_7
        0x9 -> :sswitch_8
        0x1f4 -> :sswitch_9
        0x3e8 -> :sswitch_a
        0x3e9 -> :sswitch_b
        0x3ea -> :sswitch_c
        0x3eb -> :sswitch_d
        0x3ec -> :sswitch_e
        0x3ed -> :sswitch_f
        0x5dc -> :sswitch_10
        0x5dd -> :sswitch_11
        0x7d0 -> :sswitch_12
        0x7d1 -> :sswitch_13
        0x7d2 -> :sswitch_14
        0xbb8 -> :sswitch_15
        0xbb9 -> :sswitch_16
        0xbba -> :sswitch_17
        0xbbb -> :sswitch_18
        0xfa0 -> :sswitch_19
        0xfa1 -> :sswitch_1a
        0xfa2 -> :sswitch_1b
        0xfa3 -> :sswitch_1c
        0xfa4 -> :sswitch_1d
        0xfa5 -> :sswitch_1f
        0xfa6 -> :sswitch_1e
        0x1770 -> :sswitch_20
        0x1771 -> :sswitch_21
        0x1772 -> :sswitch_22
        0x1773 -> :sswitch_23
        0x1774 -> :sswitch_24
        0x1964 -> :sswitch_25
        0x1965 -> :sswitch_26
        0x1966 -> :sswitch_27
        0x1967 -> :sswitch_28
        0x1968 -> :sswitch_29
        0x1969 -> :sswitch_2a
        0x196a -> :sswitch_2b
        0x196b -> :sswitch_2c
        0x1b58 -> :sswitch_2d
        0x1b59 -> :sswitch_2e
        0x1b5a -> :sswitch_2f
        0x1b5b -> :sswitch_30
        0x1b5c -> :sswitch_31
        0x1b5d -> :sswitch_32
        0x1b5e -> :sswitch_33
        0x1b5f -> :sswitch_34
        0x1f40 -> :sswitch_35
        0x1f41 -> :sswitch_36
        0x1f42 -> :sswitch_37
        0x1f43 -> :sswitch_38
        0x2328 -> :sswitch_39
        0x2329 -> :sswitch_3a
        0x232a -> :sswitch_3b
        0x232b -> :sswitch_3c
        0x232c -> :sswitch_3d
        0x232e -> :sswitch_3e
        0x2331 -> :sswitch_3f
        0x2332 -> :sswitch_40
        0x2333 -> :sswitch_41
        0x2334 -> :sswitch_42
        0x2338 -> :sswitch_43
        0x2339 -> :sswitch_45
        0x233a -> :sswitch_46
        0x23f0 -> :sswitch_44
        0x23f2 -> :sswitch_47
        0x2710 -> :sswitch_48
        0x2711 -> :sswitch_49
        0x2712 -> :sswitch_4a
    .end sparse-switch
.end method
