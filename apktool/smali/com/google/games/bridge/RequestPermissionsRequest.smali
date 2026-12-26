.class Lcom/google/games/bridge/RequestPermissionsRequest;
.super Ljava/lang/Object;
.source "RequestPermissionsRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# static fields
.field private static final TAG:Ljava/lang/String; = "RequestPermissions"


# instance fields
.field private helperFragment:Lcom/google/games/bridge/HelperFragment;

.field private final resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;",
            ">;"
        }
    .end annotation
.end field

.field private scopes:[Lcom/google/android/gms/common/api/Scope;


# direct methods
.method public constructor <init>([Lcom/google/android/gms/common/api/Scope;)V
    .locals 1
    .param p1, "scopes"    # [Lcom/google/android/gms/common/api/Scope;

    .prologue
    .line 26
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 21
    new-instance v0, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 27
    iput-object p1, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    .line 28
    return-void
.end method

.method private static varargs getSignInIntentForAccountAndScopes(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)Landroid/content/Intent;
    .locals 2
    .param p0, "activity"    # Landroid/app/Activity;
    .param p1, "account"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    .param p2, "scopes"    # [Lcom/google/android/gms/common/api/Scope;

    .prologue
    .line 61
    new-instance v0, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    invoke-direct {v0}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;-><init>()V

    .line 63
    .local v0, "optionsBuilder":Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;
    array-length v1, p2

    if-lez v1, :cond_0

    .line 64
    const/4 v1, 0x0

    aget-object v1, p2, v1

    invoke-virtual {v0, v1, p2}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->requestScopes(Lcom/google/android/gms/common/api/Scope;[Lcom/google/android/gms/common/api/Scope;)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 67
    :cond_0
    if-eqz p1, :cond_1

    invoke-virtual {p1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;->getEmail()Ljava/lang/String;

    move-result-object v1

    if-eqz v1, :cond_1

    .line 68
    invoke-virtual {p1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;->getEmail()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->setAccountName(Ljava/lang/String;)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 71
    :cond_1
    invoke-virtual {v0}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->build()Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;

    move-result-object v1

    invoke-static {p0, v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;)Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;

    move-result-object v1

    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;->getSignInIntent()Landroid/content/Intent;

    move-result-object v1

    return-object v1
.end method

.method private getUnauthorizedScopes(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)[Lcom/google/android/gms/common/api/Scope;
    .locals 6
    .param p1, "account"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    .param p2, "scopes"    # [Lcom/google/android/gms/common/api/Scope;

    .prologue
    const/4 v3, 0x0

    .line 48
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    .line 49
    .local v1, "unauthorizedScopes":Ljava/util/ArrayList;, "Ljava/util/ArrayList<Lcom/google/android/gms/common/api/Scope;>;"
    array-length v4, p2

    move v2, v3

    :goto_0
    if-ge v2, v4, :cond_1

    aget-object v0, p2, v2

    .line 50
    .local v0, "scope":Lcom/google/android/gms/common/api/Scope;
    const/4 v5, 0x1

    new-array v5, v5, [Lcom/google/android/gms/common/api/Scope;

    aput-object v0, v5, v3

    invoke-static {p1, v5}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->hasPermissions(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)Z

    move-result v5

    if-nez v5, :cond_0

    .line 51
    invoke-virtual {v1, v0}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 49
    :cond_0
    add-int/lit8 v2, v2, 0x1

    goto :goto_0

    .line 54
    .end local v0    # "scope":Lcom/google/android/gms/common/api/Scope;
    :cond_1
    invoke-virtual {v1}, Ljava/util/ArrayList;->size()I

    move-result v2

    new-array v2, v2, [Lcom/google/android/gms/common/api/Scope;

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->toArray([Ljava/lang/Object;)[Ljava/lang/Object;

    move-result-object v2

    check-cast v2, [Lcom/google/android/gms/common/api/Scope;

    return-object v2
.end method

.method private setSuccess(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V
    .locals 1
    .param p1, "account"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    .prologue
    .line 101
    iget-object v0, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 102
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 103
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
            "Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;",
            ">;"
        }
    .end annotation

    .prologue
    .line 31
    iget-object v0, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->getTask()Lcom/google/android/gms/tasks/Task;

    move-result-object v0

    return-object v0
.end method

.method public onActivityResult(IILandroid/content/Intent;)V
    .locals 5
    .param p1, "requestCode"    # I
    .param p2, "resultCode"    # I
    .param p3, "data"    # Landroid/content/Intent;

    .prologue
    .line 75
    const/16 v2, 0x2332

    if-ne p1, v2, :cond_0

    .line 76
    sget-object v2, Lcom/google/android/gms/auth/api/Auth;->GoogleSignInApi:Lcom/google/android/gms/auth/api/signin/GoogleSignInApi;

    invoke-interface {v2, p3}, Lcom/google/android/gms/auth/api/signin/GoogleSignInApi;->getSignInResultFromIntent(Landroid/content/Intent;)Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;

    move-result-object v1

    .line 77
    .local v1, "result":Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;
    if-eqz v1, :cond_1

    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->isSuccess()Z

    move-result v2

    if-eqz v2, :cond_1

    .line 78
    iget-object v2, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    .line 79
    invoke-virtual {v2}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v2

    iget-object v3, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    const/4 v4, 0x0

    aget-object v3, v3, v4

    iget-object v4, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    invoke-static {v2, v3, v4}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getAccountForScopes(Landroid/content/Context;Lcom/google/android/gms/common/api/Scope;[Lcom/google/android/gms/common/api/Scope;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 80
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-direct {p0, v0}, Lcom/google/games/bridge/RequestPermissionsRequest;->setSuccess(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V

    .line 93
    .end local v0    # "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    .end local v1    # "result":Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;
    :cond_0
    :goto_0
    return-void

    .line 81
    .restart local v1    # "result":Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;
    :cond_1
    if-nez p2, :cond_3

    .line 82
    if-eqz v1, :cond_2

    .line 83
    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->getStatus()Lcom/google/android/gms/common/api/Status;

    move-result-object v2

    invoke-virtual {v2}, Lcom/google/android/gms/common/api/Status;->getStatusCode()I

    move-result v2

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/RequestPermissionsRequest;->setFailure(I)V

    goto :goto_0

    .line 85
    :cond_2
    const/16 v2, 0x10

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/RequestPermissionsRequest;->setFailure(I)V

    goto :goto_0

    .line 87
    :cond_3
    if-eqz v1, :cond_4

    .line 88
    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->getStatus()Lcom/google/android/gms/common/api/Status;

    move-result-object v2

    invoke-virtual {v2}, Lcom/google/android/gms/common/api/Status;->getStatusCode()I

    move-result v2

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/RequestPermissionsRequest;->setFailure(I)V

    goto :goto_0

    .line 90
    :cond_4
    const/16 v2, 0xd

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/RequestPermissionsRequest;->setFailure(I)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 6
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 35
    iput-object p1, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    .line 36
    invoke-virtual {p1}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v1

    .line 37
    .local v1, "activity":Landroid/app/Activity;
    invoke-static {v1}, Lcom/google/games/bridge/HelperFragment;->getAccount(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 38
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    iget-object v4, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    invoke-direct {p0, v0, v4}, Lcom/google/games/bridge/RequestPermissionsRequest;->getUnauthorizedScopes(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)[Lcom/google/android/gms/common/api/Scope;

    move-result-object v3

    .line 39
    .local v3, "unauthorizedScopes":[Lcom/google/android/gms/common/api/Scope;
    array-length v4, v3

    if-nez v4, :cond_0

    .line 40
    iget-object v4, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    const/4 v5, 0x0

    aget-object v4, v4, v5

    iget-object v5, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    invoke-static {v1, v4, v5}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getAccountForScopes(Landroid/content/Context;Lcom/google/android/gms/common/api/Scope;[Lcom/google/android/gms/common/api/Scope;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v4

    invoke-direct {p0, v4}, Lcom/google/games/bridge/RequestPermissionsRequest;->setSuccess(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V

    .line 45
    :goto_0
    return-void

    .line 42
    :cond_0
    invoke-static {v1, v0, v3}, Lcom/google/games/bridge/RequestPermissionsRequest;->getSignInIntentForAccountAndScopes(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)Landroid/content/Intent;

    move-result-object v2

    .line 43
    .local v2, "intent":Landroid/content/Intent;
    const/16 v4, 0x2332

    invoke-virtual {p1, v2, v4}, Lcom/google/games/bridge/HelperFragment;->startActivityForResult(Landroid/content/Intent;I)V

    goto :goto_0
.end method

.method setFailure(I)V
    .locals 3
    .param p1, "code"    # I

    .prologue
    .line 96
    iget-object v0, p0, Lcom/google/games/bridge/RequestPermissionsRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    new-instance v1, Lcom/google/android/gms/common/api/ApiException;

    new-instance v2, Lcom/google/android/gms/common/api/Status;

    invoke-direct {v2, p1}, Lcom/google/android/gms/common/api/Status;-><init>(I)V

    invoke-direct {v1, v2}, Lcom/google/android/gms/common/api/ApiException;-><init>(Lcom/google/android/gms/common/api/Status;)V

    invoke-virtual {v0, v1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 97
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 98
    return-void
.end method
