.class Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;
.super Lcom/google/games/bridge/BaseSelectOpponentsUiRequest;
.source "RtmpSelectOpponentsUiRequest.java"


# direct methods
.method public constructor <init>(II)V
    .locals 0
    .param p1, "minPlayers"    # I
    .param p2, "maxPlayers"    # I

    .prologue
    .line 12
    invoke-direct {p0, p1, p2}, Lcom/google/games/bridge/BaseSelectOpponentsUiRequest;-><init>(II)V

    .line 13
    return-void
.end method


# virtual methods
.method getIntentTask(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/tasks/Task;
    .locals 3
    .param p1, "activity"    # Landroid/app/Activity;
    .param p2, "account"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;",
            ")",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Landroid/content/Intent;",
            ">;"
        }
    .end annotation

    .prologue
    .line 17
    invoke-static {p1, p2}, Lcom/google/android/gms/games/Games;->getRealTimeMultiplayerClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/RealTimeMultiplayerClient;

    move-result-object v0

    .line 18
    invoke-virtual {p0}, Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;->getMinPlayers()I

    move-result v1

    invoke-virtual {p0}, Lcom/google/games/bridge/RtmpSelectOpponentsUiRequest;->getMaxPlayers()I

    move-result v2

    invoke-virtual {v0, v1, v2}, Lcom/google/android/gms/games/RealTimeMultiplayerClient;->getSelectOpponentsIntent(II)Lcom/google/android/gms/tasks/Task;

    move-result-object v0

    .line 17
    return-object v0
.end method
