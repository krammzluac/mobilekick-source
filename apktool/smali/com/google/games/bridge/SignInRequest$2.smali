.class Lcom/google/games/bridge/SignInRequest$2;
.super Ljava/lang/Object;
.source "SignInRequest.java"

# interfaces
.implements Lcom/google/android/gms/tasks/OnFailureListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/games/bridge/SignInRequest;->signIn()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/google/games/bridge/SignInRequest;

.field final synthetic val$signInClient:Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;


# direct methods
.method constructor <init>(Lcom/google/games/bridge/SignInRequest;Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;)V
    .locals 0
    .param p1, "this$0"    # Lcom/google/games/bridge/SignInRequest;

    .prologue
    .line 167
    iput-object p1, p0, Lcom/google/games/bridge/SignInRequest$2;->this$0:Lcom/google/games/bridge/SignInRequest;

    iput-object p2, p0, Lcom/google/games/bridge/SignInRequest$2;->val$signInClient:Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onFailure(Ljava/lang/Exception;)V
    .locals 5
    .param p1, "exception"    # Ljava/lang/Exception;

    .prologue
    const/4 v4, 0x4

    .line 170
    const-string v2, "SignInRequest"

    const-string v3, "silentSignIn.onFailure"

    invoke-static {v2, v3}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 171
    const/16 v1, 0x8

    .line 172
    .local v1, "statusCode":I
    instance-of v2, p1, Lcom/google/android/gms/common/api/ApiException;

    if-eqz v2, :cond_0

    .line 173
    check-cast p1, Lcom/google/android/gms/common/api/ApiException;

    .end local p1    # "exception":Ljava/lang/Exception;
    invoke-virtual {p1}, Lcom/google/android/gms/common/api/ApiException;->getStatusCode()I

    move-result v1

    .line 176
    :cond_0
    if-eq v1, v4, :cond_1

    const/16 v2, 0x8

    if-eq v1, v2, :cond_1

    const/4 v2, 0x6

    if-ne v1, v2, :cond_3

    .line 179
    :cond_1
    iget-object v2, p0, Lcom/google/games/bridge/SignInRequest$2;->this$0:Lcom/google/games/bridge/SignInRequest;

    invoke-static {v2}, Lcom/google/games/bridge/SignInRequest;->access$200(Lcom/google/games/bridge/SignInRequest;)Z

    move-result v2

    if-nez v2, :cond_2

    .line 180
    iget-object v2, p0, Lcom/google/games/bridge/SignInRequest$2;->val$signInClient:Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;

    invoke-virtual {v2}, Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;->getSignInIntent()Landroid/content/Intent;

    move-result-object v0

    .line 181
    .local v0, "signInIntent":Landroid/content/Intent;
    iget-object v2, p0, Lcom/google/games/bridge/SignInRequest$2;->this$0:Lcom/google/games/bridge/SignInRequest;

    invoke-static {v2}, Lcom/google/games/bridge/SignInRequest;->access$300(Lcom/google/games/bridge/SignInRequest;)Lcom/google/games/bridge/HelperFragment;

    move-result-object v2

    const/16 v3, 0x232a

    invoke-virtual {v2, v0, v3}, Lcom/google/games/bridge/HelperFragment;->startActivityForResult(Landroid/content/Intent;I)V

    .line 190
    .end local v0    # "signInIntent":Landroid/content/Intent;
    :goto_0
    return-void

    .line 183
    :cond_2
    const-string v2, "SignInRequest"

    const-string v3, "Sign-in failed. Run in silent mode and UI sign-in required."

    invoke-static {v2, v3}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 184
    iget-object v2, p0, Lcom/google/games/bridge/SignInRequest$2;->this$0:Lcom/google/games/bridge/SignInRequest;

    invoke-virtual {v2, v4}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_0

    .line 187
    :cond_3
    const-string v2, "SignInRequest"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Sign-in failed with status code: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 188
    iget-object v2, p0, Lcom/google/games/bridge/SignInRequest$2;->this$0:Lcom/google/games/bridge/SignInRequest;

    invoke-virtual {v2, v1}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_0
.end method
