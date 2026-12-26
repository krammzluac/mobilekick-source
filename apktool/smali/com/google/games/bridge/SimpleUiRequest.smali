.class Lcom/google/games/bridge/SimpleUiRequest;
.super Ljava/lang/Object;
.source "SimpleUiRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# static fields
.field private static final TAG:Ljava/lang/String; = "SimpleUiRequest"


# instance fields
.field private final resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method constructor <init>()V
    .locals 1

    .prologue
    .line 15
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 18
    new-instance v0, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/SimpleUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    return-void
.end method


# virtual methods
.method protected getIntent(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;
    .locals 1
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
    .line 25
    const/4 v0, 0x0

    return-object v0
.end method

.method public getTask()Lcom/google/android/gms/tasks/Task;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation

    .prologue
    .line 21
    iget-object v0, p0, Lcom/google/games/bridge/SimpleUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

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
    .line 50
    const/16 v0, 0x232b

    if-ne p1, v0, :cond_1

    .line 51
    const/4 v0, -0x1

    if-eq p2, v0, :cond_0

    if-nez p2, :cond_2

    .line 52
    :cond_0
    const/4 v0, 0x1

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/SimpleUiRequest;->setResult(I)V

    .line 60
    :cond_1
    :goto_0
    return-void

    .line 53
    :cond_2
    const/16 v0, 0x2711

    if-ne p2, v0, :cond_3

    .line 54
    const/4 v0, -0x3

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/SimpleUiRequest;->setResult(I)V

    goto :goto_0

    .line 56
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

    .line 57
    const/4 v0, -0x2

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/SimpleUiRequest;->setResult(I)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 3
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 29
    invoke-virtual {p1}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v0

    .line 30
    .local v0, "activity":Landroid/app/Activity;
    invoke-virtual {p0, v0}, Lcom/google/games/bridge/SimpleUiRequest;->getIntent(Landroid/app/Activity;)Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    new-instance v2, Lcom/google/games/bridge/SimpleUiRequest$2;

    invoke-direct {v2, p0, p1}, Lcom/google/games/bridge/SimpleUiRequest$2;-><init>(Lcom/google/games/bridge/SimpleUiRequest;Lcom/google/games/bridge/HelperFragment;)V

    .line 31
    invoke-virtual {v1, v0, v2}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v1

    new-instance v2, Lcom/google/games/bridge/SimpleUiRequest$1;

    invoke-direct {v2, p0}, Lcom/google/games/bridge/SimpleUiRequest$1;-><init>(Lcom/google/games/bridge/SimpleUiRequest;)V

    .line 39
    invoke-virtual {v1, v0, v2}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    .line 47
    return-void
.end method

.method setFailure(Ljava/lang/Exception;)V
    .locals 1
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 68
    iget-object v0, p0, Lcom/google/games/bridge/SimpleUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 69
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 70
    return-void
.end method

.method setResult(I)V
    .locals 2
    .param p1, "result"    # I

    .prologue
    .line 63
    iget-object v0, p0, Lcom/google/games/bridge/SimpleUiRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 64
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 65
    return-void
.end method
