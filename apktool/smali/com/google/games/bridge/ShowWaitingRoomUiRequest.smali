.class Lcom/google/games/bridge/ShowWaitingRoomUiRequest;
.super Ljava/lang/Object;
.source "ShowWaitingRoomUiRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "ShowWaitingRoomRequest"

.field static final UI_STATUS_BUSY:I = -0x1

.field static final UI_STATUS_CANCELLED:I = 0x2

.field static final UI_STATUS_INVALID_ROOM:I = 0x4

.field static final UI_STATUS_LEFT_ROOM:I = 0x3

.field static final UI_STATUS_VALID:I = 0x1


# instance fields
.field private minParticipantsToStart:I

.field private final resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;",
            ">;"
        }
    .end annotation
.end field

.field private room:Lcom/google/android/gms/games/multiplayer/realtime/Room;


# direct methods
.method constructor <init>(Lcom/google/android/gms/games/multiplayer/realtime/Room;I)V
    .locals 1
    .param p1, "room"    # Lcom/google/android/gms/games/multiplayer/realtime/Room;
    .param p2, "minParticipantsToStart"    # I

    .prologue
    .line 37
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 33
    new-instance v0, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 38
    iput-object p1, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->room:Lcom/google/android/gms/games/multiplayer/realtime/Room;

    .line 39
    iput p2, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->minParticipantsToStart:I

    .line 40
    return-void
.end method


# virtual methods
.method getTask()Lcom/google/android/gms/tasks/Task;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 53
    iget-object v0, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v0

    return-object v0
.end method

.method public onActivityResult(IILandroid/content/Intent;)V
    .locals 4
    .param p1, "requestCode"    # I
    .param p2, "resultCode"    # I
    .param p3, "data"    # Landroid/content/Intent;

    .prologue
    .line 81
    const/16 v1, 0x2330

    if-ne p1, v1, :cond_0

    .line 82
    const-string v1, "room"

    invoke-virtual {p3, v1}, Landroid/content/Intent;->getParcelableExtra(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/multiplayer/realtime/Room;

    .line 83
    .local v0, "room":Lcom/google/android/gms/games/multiplayer/realtime/Room;
    const/4 v1, -0x1

    if-ne p2, v1, :cond_1

    .line 84
    const/4 v1, 0x1

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    .line 96
    .end local v0    # "room":Lcom/google/android/gms/games/multiplayer/realtime/Room;
    :cond_0
    :goto_0
    return-void

    .line 85
    .restart local v0    # "room":Lcom/google/android/gms/games/multiplayer/realtime/Room;
    :cond_1
    if-nez p2, :cond_2

    .line 86
    const/4 v1, 0x2

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    goto :goto_0

    .line 87
    :cond_2
    const/16 v1, 0x2715

    if-ne p2, v1, :cond_3

    .line 88
    const/4 v1, 0x3

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    goto :goto_0

    .line 89
    :cond_3
    const/16 v1, 0x2718

    if-ne p2, v1, :cond_4

    .line 90
    const/4 v1, 0x4

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    goto :goto_0

    .line 92
    :cond_4
    const-string v1, "ShowWaitingRoomRequest"

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "onActivityResult unknown resultCode: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 93
    const/4 v1, -0x2

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 5
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 57
    invoke-virtual {p1}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v1

    .line 58
    .local v1, "activity":Landroid/app/Activity;
    invoke-static {v1}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 59
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-static {v1, v0}, Lcom/google/android/gms/games/Games;->getRealTimeMultiplayerClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/RealTimeMultiplayerClient;

    move-result-object v2

    .line 60
    .local v2, "client":Lcom/google/android/gms/games/RealTimeMultiplayerClient;
    iget-object v3, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->room:Lcom/google/android/gms/games/multiplayer/realtime/Room;

    iget v4, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->minParticipantsToStart:I

    .line 61
    invoke-virtual {v2, v3, v4}, Lcom/google/android/gms/games/RealTimeMultiplayerClient;->getWaitingRoomIntent(Lcom/google/android/gms/games/multiplayer/realtime/Room;I)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/ShowWaitingRoomUiRequest$2;

    invoke-direct {v4, p0, p1}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest$2;-><init>(Lcom/google/games/bridge/ShowWaitingRoomUiRequest;Lcom/google/games/bridge/HelperFragment;)V

    .line 62
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/ShowWaitingRoomUiRequest$1;

    invoke-direct {v4, p0}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest$1;-><init>(Lcom/google/games/bridge/ShowWaitingRoomUiRequest;)V

    .line 70
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    .line 78
    return-void
.end method

.method setFailure(Ljava/lang/Exception;)V
    .locals 1
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 105
    iget-object v0, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 106
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 107
    return-void
.end method

.method setResult(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V
    .locals 2
    .param p1, "status"    # I
    .param p2, "room"    # Lcom/google/android/gms/games/multiplayer/realtime/Room;

    .prologue
    .line 99
    new-instance v0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;

    invoke-direct {v0, p0, p1, p2}, Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;-><init>(Lcom/google/games/bridge/ShowWaitingRoomUiRequest;ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    .line 100
    .local v0, "result":Lcom/google/games/bridge/ShowWaitingRoomUiRequest$Result;
    iget-object v1, p0, Lcom/google/games/bridge/ShowWaitingRoomUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v1, v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 101
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 102
    return-void
.end method
