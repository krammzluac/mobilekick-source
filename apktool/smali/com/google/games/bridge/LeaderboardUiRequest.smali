.class Lcom/google/games/bridge/LeaderboardUiRequest;
.super Lcom/google/games/bridge/SimpleUiRequest;
.source "LeaderboardUiRequest.java"


# static fields
.field private static final TAG:Ljava/lang/String; = "AllLeaderboardsUiRequest"


# instance fields
.field private final leaderboardId:Ljava/lang/String;

.field private final timeSpan:I


# direct methods
.method constructor <init>(Ljava/lang/String;I)V
    .locals 0
    .param p1, "leaderboardId"    # Ljava/lang/String;
    .param p2, "timeSpan"    # I

    .prologue
    .line 17
    invoke-direct {p0}, Lcom/google/games/bridge/SimpleUiRequest;-><init>()V

    .line 18
    iput-object p1, p0, Lcom/google/games/bridge/LeaderboardUiRequest;->leaderboardId:Ljava/lang/String;

    .line 19
    iput p2, p0, Lcom/google/games/bridge/LeaderboardUiRequest;->timeSpan:I

    .line 20
    return-void
.end method


# virtual methods
.method protected getIntent(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;
    .locals 4
    .param p1, "activity"    # Landroid/app/Activity;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Landroid/content/Intent;",
            ">;"
        }
    .end annotation

    .prologue
    .line 24
    invoke-static {p1}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 25
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-static {p1, v0}, Lcom/google/android/gms/games/Games;->getLeaderboardsClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/LeaderboardsClient;

    move-result-object v1

    .line 26
    .local v1, "client":Lcom/google/android/gms/games/LeaderboardsClient;
    iget-object v2, p0, Lcom/google/games/bridge/LeaderboardUiRequest;->leaderboardId:Ljava/lang/String;

    iget v3, p0, Lcom/google/games/bridge/LeaderboardUiRequest;->timeSpan:I

    invoke-virtual {v1, v2, v3}, Lcom/google/android/gms/games/LeaderboardsClient;->getLeaderboardIntent(Ljava/lang/String;I)Lcom/google/android/gms/tasks/Task;

    move-result-object v2

    return-object v2
.end method
