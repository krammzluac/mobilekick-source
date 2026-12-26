.class public Lcom/google/games/bridge/HelperFragment;
.super Landroid/app/Fragment;
.source "HelperFragment.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/HelperFragment$Request;
    }
.end annotation


# static fields
.field private static final FRAGMENT_TAG:Ljava/lang/String; = "gpg.HelperFragment"

.field static final RC_CAPTURE_OVERLAY_UI:I = 0x232d

.field static final RC_INBOX_UI:I = 0x232f

.field static final RC_SELECT_OPPONENTS_UI:I = 0x232e

.field static final RC_SELECT_SNAPSHOT_UI:I = 0x232c

.field static final RC_SHOW_INVITATION_INBOX_UI:I = 0x2331

.field static final RC_SHOW_REQUEST_PERMISSIONS_UI:I = 0x2332

.field static final RC_SHOW_WAITING_ROOM_UI:I = 0x2330

.field static final RC_SIGN_IN:I = 0x232a

.field static final RC_SIMPLE_UI:I = 0x232b

.field private static final TAG:Ljava/lang/String; = "HelperFragment"

.field private static helperFragment:Lcom/google/games/bridge/HelperFragment;

.field private static final lock:Ljava/lang/Object;

.field private static mStartUpSignInCheckPerformed:Z

.field private static pendingRequest:Lcom/google/games/bridge/HelperFragment$Request;

.field private static runningRequest:Lcom/google/games/bridge/HelperFragment$Request;


# direct methods
.method static constructor <clinit>()V
    .locals 1

    .prologue
    .line 58
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    sput-object v0, Lcom/google/games/bridge/HelperFragment;->lock:Ljava/lang/Object;

    .line 62
    const/4 v0, 0x0

    sput-boolean v0, Lcom/google/games/bridge/HelperFragment;->mStartUpSignInCheckPerformed:Z

    return-void
.end method

.method public constructor <init>()V
    .locals 0

    .prologue
    .line 41
    invoke-direct {p0}, Landroid/app/Fragment;-><init>()V

    return-void
.end method

.method public static createInvisibleView(Landroid/app/Activity;)Landroid/view/View;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;

    .prologue
    .line 380
    new-instance v0, Landroid/view/View;

    invoke-direct {v0, p0}, Landroid/view/View;-><init>(Landroid/content/Context;)V

    .line 381
    .local v0, "view":Landroid/view/View;
    const/4 v1, 0x4

    invoke-virtual {v0, v1}, Landroid/view/View;->setVisibility(I)V

    .line 382
    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/view/View;->setClickable(Z)V

    .line 383
    return-object v0
.end method

.method public static fetchToken(Landroid/app/Activity;ZZZZLjava/lang/String;Z[Ljava/lang/String;ZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;
    .locals 10
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "silent"    # Z
    .param p2, "requestAuthCode"    # Z
    .param p3, "requestEmail"    # Z
    .param p4, "requestIdToken"    # Z
    .param p5, "webClientId"    # Ljava/lang/String;
    .param p6, "forceRefreshToken"    # Z
    .param p7, "additionalScopes"    # [Ljava/lang/String;
    .param p8, "hidePopups"    # Z
    .param p9, "accountName"    # Ljava/lang/String;

    .prologue
    .line 105
    new-instance v0, Lcom/google/games/bridge/SignInRequest;

    move v1, p1

    move v2, p2

    move v3, p3

    move v4, p4

    move-object v5, p5

    move/from16 v6, p6

    move-object/from16 v7, p7

    move/from16 v8, p8

    move-object/from16 v9, p9

    invoke-direct/range {v0 .. v9}, Lcom/google/games/bridge/SignInRequest;-><init>(ZZZZLjava/lang/String;Z[Ljava/lang/String;ZLjava/lang/String;)V

    .line 109
    .local v0, "request":Lcom/google/games/bridge/SignInRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 110
    const/16 v1, 0xa

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    .line 113
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/SignInRequest;->getPendingResponse()Lcom/google/android/gms/common/api/PendingResult;

    move-result-object v1

    return-object v1
.end method

.method static finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V
    .locals 2
    .param p0, "request"    # Lcom/google/games/bridge/HelperFragment$Request;

    .prologue
    .line 363
    sget-object v1, Lcom/google/games/bridge/HelperFragment;->lock:Ljava/lang/Object;

    monitor-enter v1

    .line 364
    :try_start_0
    sget-object v0, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    if-ne v0, p0, :cond_0

    .line 365
    const/4 v0, 0x0

    sput-object v0, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 367
    :cond_0
    monitor-exit v1

    .line 368
    return-void

    .line 367
    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method

.method public static getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    .locals 1
    .param p0, "activity"    # Landroid/app/Activity;

    .prologue
    .line 376
    invoke-static {p0}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getLastSignedInAccount(Landroid/content/Context;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    return-object v0
.end method

.method public static getDecorView(Landroid/app/Activity;)Landroid/view/View;
    .locals 1
    .param p0, "activity"    # Landroid/app/Activity;

    .prologue
    .line 387
    invoke-virtual {p0}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/Window;->getDecorView()Landroid/view/View;

    move-result-object v0

    return-object v0
.end method

.method private static getHelperFragment(Landroid/app/Activity;)Lcom/google/games/bridge/HelperFragment;
    .locals 7
    .param p0, "parentActivity"    # Landroid/app/Activity;

    .prologue
    .line 281
    .line 282
    invoke-virtual {p0}, Landroid/app/Activity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object v4

    const-string v5, "gpg.HelperFragment"

    invoke-virtual {v4, v5}, Landroid/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/google/games/bridge/HelperFragment;

    .line 284
    .local v0, "fragment":Lcom/google/games/bridge/HelperFragment;
    if-nez v0, :cond_0

    .line 286
    :try_start_0
    const-string v4, "HelperFragment"

    const-string v5, "Creating fragment"

    invoke-static {v4, v5}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 287
    new-instance v1, Lcom/google/games/bridge/HelperFragment;

    invoke-direct {v1}, Lcom/google/games/bridge/HelperFragment;-><init>()V
    :try_end_0
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_0} :catch_0

    .line 288
    .end local v0    # "fragment":Lcom/google/games/bridge/HelperFragment;
    .local v1, "fragment":Lcom/google/games/bridge/HelperFragment;
    :try_start_1
    invoke-virtual {p0}, Landroid/app/Activity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object v4

    invoke-virtual {v4}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object v3

    .line 289
    .local v3, "trans":Landroid/app/FragmentTransaction;
    const-string v4, "gpg.HelperFragment"

    invoke-virtual {v3, v1, v4}, Landroid/app/FragmentTransaction;->add(Landroid/app/Fragment;Ljava/lang/String;)Landroid/app/FragmentTransaction;

    .line 290
    invoke-virtual {v3}, Landroid/app/FragmentTransaction;->commit()I
    :try_end_1
    .catch Ljava/lang/Throwable; {:try_start_1 .. :try_end_1} :catch_1

    move-object v0, v1

    .end local v1    # "fragment":Lcom/google/games/bridge/HelperFragment;
    .end local v3    # "trans":Landroid/app/FragmentTransaction;
    .restart local v0    # "fragment":Lcom/google/games/bridge/HelperFragment;
    :cond_0
    move-object v1, v0

    .end local v0    # "fragment":Lcom/google/games/bridge/HelperFragment;
    .restart local v1    # "fragment":Lcom/google/games/bridge/HelperFragment;
    move-object v4, v0

    .line 296
    :goto_0
    return-object v4

    .line 291
    .end local v1    # "fragment":Lcom/google/games/bridge/HelperFragment;
    .restart local v0    # "fragment":Lcom/google/games/bridge/HelperFragment;
    :catch_0
    move-exception v2

    .line 292
    .local v2, "th":Ljava/lang/Throwable;
    :goto_1
    const-string v4, "HelperFragment"

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "Cannot launch token fragment:"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v2}, Ljava/lang/Throwable;->getMessage()Ljava/lang/String;

    move-result-object v6

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-static {v4, v5, v2}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 293
    const/4 v4, 0x0

    move-object v1, v0

    .end local v0    # "fragment":Lcom/google/games/bridge/HelperFragment;
    .restart local v1    # "fragment":Lcom/google/games/bridge/HelperFragment;
    goto :goto_0

    .line 291
    .end local v2    # "th":Ljava/lang/Throwable;
    :catch_1
    move-exception v2

    move-object v0, v1

    .end local v1    # "fragment":Lcom/google/games/bridge/HelperFragment;
    .restart local v0    # "fragment":Lcom/google/games/bridge/HelperFragment;
    goto :goto_1
.end method

.method public static hasPermissions(Landroid/app/Activity;[Ljava/lang/String;)Z
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "scopes"    # [Ljava/lang/String;

    .prologue
    .line 225
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    invoke-static {p1}, Lcom/google/games/bridge/HelperFragment;->toScopeList([Ljava/lang/String;)[Lcom/google/android/gms/common/api/Scope;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->hasPermissions(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)Z

    move-result v0

    return v0
.end method

.method private processRequest()V
    .locals 3

    .prologue
    .line 303
    sget-object v2, Lcom/google/games/bridge/HelperFragment;->lock:Ljava/lang/Object;

    monitor-enter v2

    .line 304
    :try_start_0
    sget-object v1, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    if-eqz v1, :cond_1

    .line 305
    monitor-exit v2

    .line 317
    :cond_0
    :goto_0
    return-void

    .line 307
    :cond_1
    sget-object v0, Lcom/google/games/bridge/HelperFragment;->pendingRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 308
    .local v0, "request":Lcom/google/games/bridge/HelperFragment$Request;
    const/4 v1, 0x0

    sput-object v1, Lcom/google/games/bridge/HelperFragment;->pendingRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 309
    sput-object v0, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 310
    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 312
    if-eqz v0, :cond_0

    .line 316
    invoke-interface {v0, p0}, Lcom/google/games/bridge/HelperFragment$Request;->process(Lcom/google/games/bridge/HelperFragment;)V

    goto :goto_0

    .line 310
    .end local v0    # "request":Lcom/google/games/bridge/HelperFragment$Request;
    :catchall_0
    move-exception v1

    :try_start_1
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v1
.end method

.method public static showAchievementUi(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation

    .prologue
    .line 117
    new-instance v0, Lcom/google/games/bridge/AchievementUiRequest;

    invoke-direct {v0}, Lcom/google/games/bridge/AchievementUiRequest;-><init>()V

    .line 119
    .local v0, "request":Lcom/google/games/bridge/AchievementUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 120
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/AchievementUiRequest;->setResult(I)V

    .line 123
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/AchievementUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showAllLeaderboardsUi(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation

    .prologue
    .line 133
    new-instance v0, Lcom/google/games/bridge/AllLeaderboardsUiRequest;

    invoke-direct {v0}, Lcom/google/games/bridge/AllLeaderboardsUiRequest;-><init>()V

    .line 135
    .local v0, "request":Lcom/google/games/bridge/AllLeaderboardsUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 136
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/AllLeaderboardsUiRequest;->setResult(I)V

    .line 139
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/AllLeaderboardsUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showCaptureOverlayUi(Landroid/app/Activity;)V
    .locals 1
    .param p0, "parentActivity"    # Landroid/app/Activity;

    .prologue
    .line 127
    new-instance v0, Lcom/google/games/bridge/CaptureOverlayUiRequest;

    invoke-direct {v0}, Lcom/google/games/bridge/CaptureOverlayUiRequest;-><init>()V

    .line 129
    .local v0, "request":Lcom/google/games/bridge/CaptureOverlayUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    .line 130
    return-void
.end method

.method public static showInboxUi(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/InboxUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 204
    new-instance v0, Lcom/google/games/bridge/InboxUiRequest;

    invoke-direct {v0}, Lcom/google/games/bridge/InboxUiRequest;-><init>()V

    .line 206
    .local v0, "request":Lcom/google/games/bridge/InboxUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 207
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/InboxUiRequest;->setResult(I)V

    .line 210
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/InboxUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showInvitationInboxUI(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 194
    new-instance v0, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;

    invoke-direct {v0}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;-><init>()V

    .line 196
    .local v0, "request":Lcom/google/games/bridge/ShowInvitationInboxUIRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 197
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->setResult(I)V

    .line 200
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showLeaderboardUi(Landroid/app/Activity;Ljava/lang/String;I)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "leaderboardId"    # Ljava/lang/String;
    .param p2, "timeSpan"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "Ljava/lang/String;",
            "I)",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation

    .prologue
    .line 143
    new-instance v0, Lcom/google/games/bridge/LeaderboardUiRequest;

    invoke-direct {v0, p1, p2}, Lcom/google/games/bridge/LeaderboardUiRequest;-><init>(Ljava/lang/String;I)V

    .line 145
    .local v0, "request":Lcom/google/games/bridge/LeaderboardUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 146
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/LeaderboardUiRequest;->setResult(I)V

    .line 149
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/LeaderboardUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showRequestPermissionsUi(Landroid/app/Activity;[Ljava/lang/String;)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "scopes"    # [Ljava/lang/String;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "[",
            "Ljava/lang/String;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;",
            ">;"
        }
    .end annotation

    .prologue
    .line 215
    new-instance v0, Lcom/google/games/bridge/RequestPermissionsRequest;

    invoke-static {p1}, Lcom/google/games/bridge/HelperFragment;->toScopeList([Ljava/lang/String;)[Lcom/google/android/gms/common/api/Scope;

    move-result-object v1

    invoke-direct {v0, v1}, Lcom/google/games/bridge/RequestPermissionsRequest;-><init>([Lcom/google/android/gms/common/api/Scope;)V

    .line 217
    .local v0, "request":Lcom/google/games/bridge/RequestPermissionsRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 218
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/RequestPermissionsRequest;->setFailure(I)V

    .line 221
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/RequestPermissionsRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showRtmpSelectOpponentsUi(Landroid/app/Activity;II)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "minOpponents"    # I
    .param p2, "maxOpponents"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "II)",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/BaseSelectOpponentsUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 164
    new-instance v0, Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;

    invoke-direct {v0, p1, p2}, Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;-><init>(II)V

    .line 166
    .local v0, "request":Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 167
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;->setResult(I)V

    .line 170
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showSelectSnapshotUi(Landroid/app/Activity;Ljava/lang/String;ZZI)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "title"    # Ljava/lang/String;
    .param p2, "allowAddButton"    # Z
    .param p3, "allowDelete"    # Z
    .param p4, "maxSnapshots"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "Ljava/lang/String;",
            "ZZI)",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 154
    new-instance v0, Lcom/google/games/bridge/SelectSnapshotUiRequest;

    invoke-direct {v0, p1, p2, p3, p4}, Lcom/google/games/bridge/SelectSnapshotUiRequest;-><init>(Ljava/lang/String;ZZI)V

    .line 156
    .local v0, "request":Lcom/google/games/bridge/SelectSnapshotUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 157
    const/4 v1, -0x5

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->setResult(I)V

    .line 160
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showTbmpSelectOpponentsUi(Landroid/app/Activity;II)Lcom/google/android/gms/tasks/Task;
    .locals 2
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "minOpponents"    # I
    .param p2, "maxOpponents"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "II)",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/BaseSelectOpponentsUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 174
    new-instance v0, Lcom/google/games/bridge/TbmpSelectOpponentsUiRequest;

    invoke-direct {v0, p1, p2}, Lcom/google/games/bridge/TbmpSelectOpponentsUiRequest;-><init>(II)V

    .line 176
    .local v0, "request":Lcom/google/games/bridge/TbmpSelectOpponentsUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 177
    const/16 v1, -0xc

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/TbmpSelectOpponentsUiRequest;->setResult(I)V

    .line 180
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/TbmpSelectOpponentsUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static showWaitingRoomUI(Landroid/app/Activity;Lcom/google/android/gms/games/multiplayer/realtime/Room;I)Lcom/google/android/gms/tasks/Task;
    .locals 3
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "room"    # Lcom/google/android/gms/games/multiplayer/realtime/Room;
    .param p2, "minParticipantsToStart"    # I
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "Lcom/google/android/gms/games/multiplayer/realtime/Room;",
            "I)",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 184
    new-instance v0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;

    invoke-direct {v0, p1, p2}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;-><init>(Lcom/google/android/gms/games/multiplayer/realtime/Room;I)V

    .line 186
    .local v0, "request":Lcom/google/games/bridge/ShowWaitingRoomUiRequest;
    invoke-static {p0, v0}, Lcom/google/games/bridge/HelperFragment;->startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 187
    const/4 v1, -0x1

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    .line 190
    :cond_0
    invoke-virtual {v0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    return-object v1
.end method

.method public static signOut(Landroid/app/Activity;)V
    .locals 3
    .param p0, "activity"    # Landroid/app/Activity;

    .prologue
    .line 237
    sget-object v1, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;->DEFAULT_GAMES_SIGN_IN:Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;

    .line 238
    invoke-static {p0, v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;)Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;

    move-result-object v0

    .line 240
    .local v0, "signInClient":Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;
    invoke-virtual {v0}, Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;->signOut()Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    new-instance v2, Lcom/google/games/bridge/HelperFragment$2;

    invoke-direct {v2}, Lcom/google/games/bridge/HelperFragment$2;-><init>()V

    .line 241
    invoke-virtual {v1, p0, v2}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    new-instance v2, Lcom/google/games/bridge/HelperFragment$1;

    invoke-direct {v2}, Lcom/google/games/bridge/HelperFragment$1;-><init>()V

    .line 249
    invoke-virtual {v1, p0, v2}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    .line 257
    sget-object v2, Lcom/google/games/bridge/HelperFragment;->lock:Ljava/lang/Object;

    monitor-enter v2

    .line 258
    const/4 v1, 0x0

    :try_start_0
    sput-object v1, Lcom/google/games/bridge/HelperFragment;->pendingRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 259
    const/4 v1, 0x0

    sput-object v1, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 260
    monitor-exit v2

    .line 261
    return-void

    .line 260
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1
.end method

.method private static startRequest(Landroid/app/Activity;Lcom/google/games/bridge/HelperFragment$Request;)Z
    .locals 4
    .param p0, "parentActivity"    # Landroid/app/Activity;
    .param p1, "request"    # Lcom/google/games/bridge/HelperFragment$Request;

    .prologue
    .line 264
    const/4 v1, 0x0

    .line 265
    .local v1, "ok":Z
    sget-object v3, Lcom/google/games/bridge/HelperFragment;->lock:Ljava/lang/Object;

    monitor-enter v3

    .line 266
    :try_start_0
    sget-object v2, Lcom/google/games/bridge/HelperFragment;->pendingRequest:Lcom/google/games/bridge/HelperFragment$Request;

    if-nez v2, :cond_0

    sget-object v2, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    if-nez v2, :cond_0

    .line 267
    sput-object p1, Lcom/google/games/bridge/HelperFragment;->pendingRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 268
    const/4 v1, 0x1

    .line 270
    :cond_0
    monitor-exit v3
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 271
    if-eqz v1, :cond_1

    .line 272
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->getHelperFragment(Landroid/app/Activity;)Lcom/google/games/bridge/HelperFragment;

    move-result-object v0

    .line 273
    .local v0, "helperFragment":Lcom/google/games/bridge/HelperFragment;
    invoke-virtual {v0}, Lcom/google/games/bridge/HelperFragment;->isResumed()Z

    move-result v2

    if-eqz v2, :cond_1

    .line 274
    invoke-direct {v0}, Lcom/google/games/bridge/HelperFragment;->processRequest()V

    .line 277
    .end local v0    # "helperFragment":Lcom/google/games/bridge/HelperFragment;
    :cond_1
    return v1

    .line 270
    :catchall_0
    move-exception v2

    :try_start_1
    monitor-exit v3
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    throw v2
.end method

.method private static toScopeList([Ljava/lang/String;)[Lcom/google/android/gms/common/api/Scope;
    .locals 4
    .param p0, "scopeUris"    # [Ljava/lang/String;

    .prologue
    .line 229
    array-length v2, p0

    new-array v1, v2, [Lcom/google/android/gms/common/api/Scope;

    .line 230
    .local v1, "scopes":[Lcom/google/android/gms/common/api/Scope;
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_0
    array-length v2, p0

    if-ge v0, v2, :cond_0

    .line 231
    new-instance v2, Lcom/google/android/gms/common/api/Scope;

    aget-object v3, p0, v0

    invoke-direct {v2, v3}, Lcom/google/android/gms/common/api/Scope;-><init>(Ljava/lang/String;)V

    aput-object v2, v1, v0

    .line 230
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 233
    :cond_0
    return-object v1
.end method


# virtual methods
.method public onActivityResult(IILandroid/content/Intent;)V
    .locals 3
    .param p1, "requestCode"    # I
    .param p2, "resultCode"    # I
    .param p3, "data"    # Landroid/content/Intent;

    .prologue
    .line 334
    invoke-super {p0, p1, p2, p3}, Landroid/app/Fragment;->onActivityResult(IILandroid/content/Intent;)V

    .line 336
    sget-object v2, Lcom/google/games/bridge/HelperFragment;->lock:Ljava/lang/Object;

    monitor-enter v2

    .line 337
    :try_start_0
    sget-object v0, Lcom/google/games/bridge/HelperFragment;->runningRequest:Lcom/google/games/bridge/HelperFragment$Request;

    .line 338
    .local v0, "request":Lcom/google/games/bridge/HelperFragment$Request;
    monitor-exit v2

    .line 340
    if-nez v0, :cond_0

    .line 344
    :goto_0
    return-void

    .line 338
    .end local v0    # "request":Lcom/google/games/bridge/HelperFragment$Request;
    :catchall_0
    move-exception v1

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v1

    .line 343
    .restart local v0    # "request":Lcom/google/games/bridge/HelperFragment$Request;
    :cond_0
    invoke-interface {v0, p1, p2, p3}, Lcom/google/games/bridge/HelperFragment$Request;->onActivityResult(IILandroid/content/Intent;)V

    goto :goto_0
.end method

.method public onResume()V
    .locals 2

    .prologue
    .line 354
    const-string v0, "HelperFragment"

    const-string v1, "onResume called"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 355
    invoke-super {p0}, Landroid/app/Fragment;->onResume()V

    .line 356
    sget-object v0, Lcom/google/games/bridge/HelperFragment;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    if-nez v0, :cond_0

    .line 357
    sput-object p0, Lcom/google/games/bridge/HelperFragment;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    .line 359
    :cond_0
    invoke-direct {p0}, Lcom/google/games/bridge/HelperFragment;->processRequest()V

    .line 360
    return-void
.end method
