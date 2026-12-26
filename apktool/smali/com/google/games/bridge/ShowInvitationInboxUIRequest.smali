.class Lcom/google/games/bridge/ShowInvitationInboxUIRequest;
.super Ljava/lang/Object;
.source "ShowInvitationInboxUIRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "ShowInvitationInboxUI"


# instance fields
.field private final resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>()V
    .locals 1

    .prologue
    .line 27
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 25
    new-instance v0, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 27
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
            "Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;",
            ">;"
        }
    .end annotation

    .prologue
    .line 40
    iget-object v0, p0, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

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
    .line 68
    const/16 v1, 0x2331

    if-ne p1, v1, :cond_0

    .line 69
    const/4 v1, -0x1

    if-ne p2, v1, :cond_1

    .line 70
    const-string v1, "invitation"

    invoke-virtual {p3, v1}, Landroid/content/Intent;->getParcelableExtra(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/multiplayer/Invitation;

    .line 71
    .local v0, "invitation":Lcom/google/android/gms/games/multiplayer/Invitation;
    const/4 v1, 0x1

    invoke-virtual {p0, v1, v0}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->setResult(ILcom/google/android/gms/games/multiplayer/Invitation;)V

    .line 81
    .end local v0    # "invitation":Lcom/google/android/gms/games/multiplayer/Invitation;
    :cond_0
    :goto_0
    return-void

    .line 72
    :cond_1
    if-nez p2, :cond_2

    .line 73
    const/4 v1, -0x6

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->setResult(I)V

    goto :goto_0

    .line 74
    :cond_2
    const/16 v1, 0x2711

    if-ne p2, v1, :cond_3

    .line 75
    const/4 v1, -0x3

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->setResult(I)V

    goto :goto_0

    .line 77
    :cond_3
    const-string v1, "ShowInvitationInboxUI"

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

    .line 78
    const/4 v1, -0x2

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->setResult(I)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 5
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 44
    invoke-virtual {p1}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v1

    .line 45
    .local v1, "activity":Landroid/app/Activity;
    invoke-static {v1}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 46
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-static {v1, v0}, Lcom/google/android/gms/games/Games;->getInvitationsClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/InvitationsClient;

    move-result-object v2

    .line 48
    .local v2, "client":Lcom/google/android/gms/games/InvitationsClient;
    invoke-virtual {v2}, Lcom/google/android/gms/games/InvitationsClient;->getInvitationInboxIntent()Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/ShowInvitationInboxUIRequest$2;

    invoke-direct {v4, p0, p1}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest$2;-><init>(Lcom/google/games/bridge/ShowInvitationInboxUIRequest;Lcom/google/games/bridge/HelperFragment;)V

    .line 49
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/ShowInvitationInboxUIRequest$1;

    invoke-direct {v4, p0}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest$1;-><init>(Lcom/google/games/bridge/ShowInvitationInboxUIRequest;)V

    .line 57
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    .line 65
    return-void
.end method

.method setFailure(Ljava/lang/Exception;)V
    .locals 1
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 94
    iget-object v0, p0, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 95
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 96
    return-void
.end method

.method setResult(I)V
    .locals 1
    .param p1, "status"    # I

    .prologue
    .line 90
    const/4 v0, 0x0

    invoke-virtual {p0, p1, v0}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->setResult(ILcom/google/android/gms/games/multiplayer/Invitation;)V

    .line 91
    return-void
.end method

.method setResult(ILcom/google/android/gms/games/multiplayer/Invitation;)V
    .locals 2
    .param p1, "status"    # I
    .param p2, "invitation"    # Lcom/google/android/gms/games/multiplayer/Invitation;

    .prologue
    .line 84
    new-instance v0, Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;

    invoke-direct {v0, p0, p1, p2}, Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;-><init>(Lcom/google/games/bridge/ShowInvitationInboxUIRequest;ILcom/google/android/gms/games/multiplayer/Invitation;)V

    .line 85
    .local v0, "result":Lcom/google/games/bridge/ShowInvitationInboxUIRequest$Result;
    iget-object v1, p0, Lcom/google/games/bridge/ShowInvitationInboxUIRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v1, v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 86
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 87
    return-void
.end method
