.class Lcom/google/games/bridge/SignInRequest$1$1;
.super Ljava/lang/Object;
.source "SignInRequest.java"

# interfaces
.implements Lcom/google/android/gms/tasks/OnCompleteListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/games/bridge/SignInRequest$1;->onComplete(Lcom/google/android/gms/tasks/Task;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Lcom/google/android/gms/tasks/OnCompleteListener",
        "<",
        "Ljava/lang/Void;",
        ">;"
    }
.end annotation


# instance fields
.field final synthetic this$1:Lcom/google/games/bridge/SignInRequest$1;


# direct methods
.method constructor <init>(Lcom/google/games/bridge/SignInRequest$1;)V
    .locals 0
    .param p1, "this$1"    # Lcom/google/games/bridge/SignInRequest$1;

    .prologue
    .line 127
    iput-object p1, p0, Lcom/google/games/bridge/SignInRequest$1$1;->this$1:Lcom/google/games/bridge/SignInRequest$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onComplete(Lcom/google/android/gms/tasks/Task;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/Task",
            "<",
            "Ljava/lang/Void;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 130
    .local p1, "task":Lcom/google/android/gms/tasks/Task;, "Lcom/google/android/gms/tasks/Task<Ljava/lang/Void;>;"
    invoke-virtual {p1}, Lcom/google/android/gms/tasks/Task;->isSuccessful()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 131
    const-string v0, "SignInRequest"

    const-string v1, "Can\'t reuse the last signed-in account. Second attempt after sign out."

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 136
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest$1$1;->this$1:Lcom/google/games/bridge/SignInRequest$1;

    iget-object v0, v0, Lcom/google/games/bridge/SignInRequest$1;->this$0:Lcom/google/games/bridge/SignInRequest;

    invoke-static {v0}, Lcom/google/games/bridge/SignInRequest;->access$100(Lcom/google/games/bridge/SignInRequest;)V

    .line 144
    :goto_0
    return-void

    .line 138
    :cond_0
    const-string v0, "SignInRequest"

    const-string v1, "Can\'t reuse the last signed-in account and sign out failed."

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 142
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest$1$1;->this$1:Lcom/google/games/bridge/SignInRequest$1;

    iget-object v0, v0, Lcom/google/games/bridge/SignInRequest$1;->this$0:Lcom/google/games/bridge/SignInRequest;

    const/4 v1, 0x4

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_0
.end method
