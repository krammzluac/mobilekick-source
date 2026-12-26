.class Lcom/google/games/bridge/InboxUiRequest;
.super Ljava/lang/Object;
.source "InboxUiRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/InboxUiRequest$Result;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "SimpleUiRequest"


# instance fields
.field private final resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/games/bridge/InboxUiRequest$Result;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method constructor <init>()V
    .locals 1

    .prologue
    .line 19
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 22
    new-instance v0, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/InboxUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    return-void
.end method


# virtual methods
.method public getTask()Lcom/google/android/gms/tasks/Task;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/InboxUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 35
    iget-object v0, p0, Lcom/google/games/bridge/InboxUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v0

    return-object v0
.end method

.method public onActivityResult(IILandroid/content/Intent;)V
    .locals 3
    .param p1, "requestCode"    # I
    .param p2, "resultCode"    # I
    .param p3, "data"    # Landroid/content/Intent;

    .prologue
    .line 62
    const/16 v0, 0x232f

    if-ne p1, v0, :cond_0

    .line 63
    const/4 v0, -0x1

    if-ne p2, v0, :cond_1

    .line 64
    const/4 v1, 0x1

    const-string v0, "turn_based_match"

    invoke-virtual {p3, v0}, Landroid/content/Intent;->getParcelableExtra(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatch;

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/InboxUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatch;)V

    .line 74
    :cond_0
    :goto_0
    return-void

    .line 65
    :cond_1
    if-nez p2, :cond_2

    .line 66
    const/4 v0, -0x6

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/InboxUiRequest;->setResult(I)V

    goto :goto_0

    .line 67
    :cond_2
    const/16 v0, 0x2711

    if-ne p2, v0, :cond_3

    .line 68
    const/4 v0, -0x3

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/InboxUiRequest;->setResult(I)V

    goto :goto_0

    .line 70
    :cond_3
    const-string v0, "SimpleUiRequest"

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "onActivityResult unknown resultCode: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 71
    const/4 v0, -0x2

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/InboxUiRequest;->setResult(I)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 5
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 39
    invoke-virtual {p1}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v1

    .line 40
    .local v1, "activity":Landroid/app/Activity;
    invoke-static {v1}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 41
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-static {v1, v0}, Lcom/google/android/gms/games/Games;->getTurnBasedMultiplayerClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/TurnBasedMultiplayerClient;

    move-result-object v2

    .line 42
    .local v2, "client":Lcom/google/android/gms/games/TurnBasedMultiplayerClient;
    invoke-virtual {v2}, Lcom/google/android/gms/games/TurnBasedMultiplayerClient;->getInboxIntent()Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/InboxUiRequest$2;

    invoke-direct {v4, p0, p1}, Lcom/google/games/bridge/InboxUiRequest$2;-><init>(Lcom/google/games/bridge/InboxUiRequest;Lcom/google/games/bridge/HelperFragment;)V

    .line 43
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/InboxUiRequest$1;

    invoke-direct {v4, p0}, Lcom/google/games/bridge/InboxUiRequest$1;-><init>(Lcom/google/games/bridge/InboxUiRequest;)V

    .line 51
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    .line 59
    return-void
.end method

.method setFailure(Ljava/lang/Exception;)V
    .locals 1
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 87
    iget-object v0, p0, Lcom/google/games/bridge/InboxUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 88
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 89
    return-void
.end method

.method setResult(I)V
    .locals 1
    .param p1, "result"    # I

    .prologue
    .line 83
    const/4 v0, 0x0

    invoke-virtual {p0, p1, v0}, Lcom/google/games/bridge/InboxUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatch;)V

    .line 84
    return-void
.end method

.method setResult(ILcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatch;)V
    .locals 2
    .param p1, "status"    # I
    .param p2, "turnBasedMatch"    # Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatch;

    .prologue
    .line 77
    new-instance v0, Lcom/google/games/bridge/InboxUiRequest$Result;

    invoke-direct {v0, p0, p1, p2}, Lcom/google/games/bridge/InboxUiRequest$Result;-><init>(Lcom/google/games/bridge/InboxUiRequest;ILcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatch;)V

    .line 78
    .local v0, "result":Lcom/google/games/bridge/InboxUiRequest$Result;
    iget-object v1, p0, Lcom/google/games/bridge/InboxUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v1, v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 79
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 80
    return-void
.end method
