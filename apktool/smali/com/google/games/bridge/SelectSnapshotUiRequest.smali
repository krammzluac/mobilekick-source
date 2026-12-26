.class Lcom/google/games/bridge/SelectSnapshotUiRequest;
.super Ljava/lang/Object;
.source "SelectSnapshotUiRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;
    }
.end annotation


# static fields
.field static final SELECT_UI_STATUS_AUTHENTICATION_ERROR:I = -0x3

.field static final SELECT_UI_STATUS_GAME_SELECTED:I = 0x1

.field static final SELECT_UI_STATUS_INTERNAL_ERROR:I = -0x1

.field static final SELECT_UI_STATUS_UI_BUSY:I = -0x5

.field static final SELECT_UI_STATUS_USER_CLOSED_UI:I = 0x2

.field private static final TAG:Ljava/lang/String; = "SelectSnapshotUiRequest"


# instance fields
.field private allowAddButton:Z

.field private allowDelete:Z

.field private maxSnapshots:I

.field private final resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;",
            ">;"
        }
    .end annotation
.end field

.field private title:Ljava/lang/String;


# direct methods
.method constructor <init>(Ljava/lang/String;ZZI)V
    .locals 1
    .param p1, "title"    # Ljava/lang/String;
    .param p2, "allowAddButton"    # Z
    .param p3, "allowDelete"    # Z
    .param p4, "maxSnapshots"    # I

    .prologue
    .line 51
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 33
    new-instance v0, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 52
    iput-object p1, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->title:Ljava/lang/String;

    .line 53
    iput-boolean p2, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->allowAddButton:Z

    .line 54
    iput-boolean p3, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->allowDelete:Z

    .line 55
    iput p4, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->maxSnapshots:I

    .line 56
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
            "Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 59
    iget-object v0, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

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
    const/4 v3, -0x1

    .line 87
    const/16 v0, 0x232c

    if-ne p1, v0, :cond_0

    .line 88
    if-ne p2, v3, :cond_1

    .line 89
    const/4 v1, 0x1

    const-string v0, "com.google.android.gms.games.SNAPSHOT_METADATA"

    invoke-virtual {p3, v0}, Landroid/content/Intent;->getParcelableExtra(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/snapshot/SnapshotMetadata;

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->setResult(ILcom/google/android/gms/games/snapshot/SnapshotMetadata;)V

    .line 99
    :cond_0
    :goto_0
    return-void

    .line 90
    :cond_1
    if-nez p2, :cond_2

    .line 91
    const/4 v0, 0x2

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->setResult(I)V

    goto :goto_0

    .line 92
    :cond_2
    const/16 v0, 0x2711

    if-ne p2, v0, :cond_3

    .line 93
    const/4 v0, -0x3

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->setResult(I)V

    goto :goto_0

    .line 95
    :cond_3
    const-string v0, "SelectSnapshotUiRequest"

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

    .line 96
    invoke-virtual {p0, v3}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->setResult(I)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 7
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 63
    invoke-virtual {p1}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v1

    .line 64
    .local v1, "activity":Landroid/app/Activity;
    invoke-static {v1}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 65
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-static {v1, v0}, Lcom/google/android/gms/games/Games;->getSnapshotsClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/SnapshotsClient;

    move-result-object v2

    .line 66
    .local v2, "client":Lcom/google/android/gms/games/SnapshotsClient;
    iget-object v3, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->title:Ljava/lang/String;

    iget-boolean v4, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->allowAddButton:Z

    iget-boolean v5, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->allowDelete:Z

    iget v6, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->maxSnapshots:I

    .line 67
    invoke-virtual {v2, v3, v4, v5, v6}, Lcom/google/android/gms/games/SnapshotsClient;->getSelectSnapshotIntent(Ljava/lang/String;ZZI)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/SelectSnapshotUiRequest$2;

    invoke-direct {v4, p0, p1}, Lcom/google/games/bridge/SelectSnapshotUiRequest$2;-><init>(Lcom/google/games/bridge/SelectSnapshotUiRequest;Lcom/google/games/bridge/HelperFragment;)V

    .line 68
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/SelectSnapshotUiRequest$1;

    invoke-direct {v4, p0}, Lcom/google/games/bridge/SelectSnapshotUiRequest$1;-><init>(Lcom/google/games/bridge/SelectSnapshotUiRequest;)V

    .line 76
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    .line 84
    return-void
.end method

.method setFailure(Ljava/lang/Exception;)V
    .locals 1
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 112
    iget-object v0, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 113
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 114
    return-void
.end method

.method setResult(I)V
    .locals 1
    .param p1, "status"    # I

    .prologue
    .line 108
    const/4 v0, 0x0

    invoke-virtual {p0, p1, v0}, Lcom/google/games/bridge/SelectSnapshotUiRequest;->setResult(ILcom/google/android/gms/games/snapshot/SnapshotMetadata;)V

    .line 109
    return-void
.end method

.method setResult(ILcom/google/android/gms/games/snapshot/SnapshotMetadata;)V
    .locals 2
    .param p1, "status"    # I
    .param p2, "metadata"    # Lcom/google/android/gms/games/snapshot/SnapshotMetadata;

    .prologue
    .line 102
    new-instance v0, Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;

    invoke-direct {v0, p0, p1, p2}, Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;-><init>(Lcom/google/games/bridge/SelectSnapshotUiRequest;ILcom/google/android/gms/games/snapshot/SnapshotMetadata;)V

    .line 103
    .local v0, "result":Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;
    iget-object v1, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v1, v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 104
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 105
    return-void
.end method
