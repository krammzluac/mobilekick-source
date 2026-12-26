.class Lcom/google/games/bridge/SignInRequest;
.super Ljava/lang/Object;
.source "SignInRequest.java"

# interfaces
.implements Lcom/google/games/bridge/HelperFragment$Request;


# static fields
.field private static final TAG:Ljava/lang/String; = "SignInRequest"


# instance fields
.field private final accountName:Ljava/lang/String;

.field private final doAuthCode:Z

.field private final doEmail:Z

.field private final doIdToken:Z

.field private final forceRefresh:Z

.field private helperFragment:Lcom/google/games/bridge/HelperFragment;

.field private final hidePopups:Z

.field private final pendingResponse:Lcom/google/games/bridge/TokenPendingResult;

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

.field private final scopes:[Lcom/google/android/gms/common/api/Scope;

.field private final silent:Z

.field private final webClientId:Ljava/lang/String;


# direct methods
.method public constructor <init>(ZZZZLjava/lang/String;Z[Ljava/lang/String;ZLjava/lang/String;)V
    .locals 4
    .param p1, "silent"    # Z
    .param p2, "fetchAuthCode"    # Z
    .param p3, "fetchEmail"    # Z
    .param p4, "fetchIdToken"    # Z
    .param p5, "webClientId"    # Ljava/lang/String;
    .param p6, "forceRefresh"    # Z
    .param p7, "oAuthScopes"    # [Ljava/lang/String;
    .param p8, "hidePopups"    # Z
    .param p9, "accountName"    # Ljava/lang/String;

    .prologue
    .line 45
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 28
    new-instance v1, Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-direct {v1}, Lcom/google/android/gms/tasks/TaskCompletionSource;-><init>()V

    iput-object v1, p0, Lcom/google/games/bridge/SignInRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 29
    new-instance v1, Lcom/google/games/bridge/TokenPendingResult;

    invoke-direct {v1}, Lcom/google/games/bridge/TokenPendingResult;-><init>()V

    iput-object v1, p0, Lcom/google/games/bridge/SignInRequest;->pendingResponse:Lcom/google/games/bridge/TokenPendingResult;

    .line 46
    iput-boolean p1, p0, Lcom/google/games/bridge/SignInRequest;->silent:Z

    .line 47
    iput-boolean p2, p0, Lcom/google/games/bridge/SignInRequest;->doAuthCode:Z

    .line 48
    iput-boolean p3, p0, Lcom/google/games/bridge/SignInRequest;->doEmail:Z

    .line 49
    iput-boolean p4, p0, Lcom/google/games/bridge/SignInRequest;->doIdToken:Z

    .line 50
    iput-object p5, p0, Lcom/google/games/bridge/SignInRequest;->webClientId:Ljava/lang/String;

    .line 51
    iput-boolean p6, p0, Lcom/google/games/bridge/SignInRequest;->forceRefresh:Z

    .line 52
    iput-boolean p8, p0, Lcom/google/games/bridge/SignInRequest;->hidePopups:Z

    .line 53
    iput-object p9, p0, Lcom/google/games/bridge/SignInRequest;->accountName:Ljava/lang/String;

    .line 54
    if-eqz p7, :cond_0

    array-length v1, p7

    if-lez v1, :cond_0

    .line 55
    array-length v1, p7

    new-array v1, v1, [Lcom/google/android/gms/common/api/Scope;

    iput-object v1, p0, Lcom/google/games/bridge/SignInRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    .line 56
    const/4 v0, 0x0

    .local v0, "i":I
    :goto_0
    array-length v1, p7

    if-ge v0, v1, :cond_1

    .line 57
    iget-object v1, p0, Lcom/google/games/bridge/SignInRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    new-instance v2, Lcom/google/android/gms/common/api/Scope;

    aget-object v3, p7, v0

    invoke-direct {v2, v3}, Lcom/google/android/gms/common/api/Scope;-><init>(Ljava/lang/String;)V

    aput-object v2, v1, v0

    .line 56
    add-int/lit8 v0, v0, 0x1

    goto :goto_0

    .line 60
    .end local v0    # "i":I
    :cond_0
    const/4 v1, 0x0

    iput-object v1, p0, Lcom/google/games/bridge/SignInRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    .line 62
    :cond_1
    return-void
.end method

.method static synthetic access$000(Lcom/google/games/bridge/SignInRequest;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V
    .locals 0
    .param p0, "x0"    # Lcom/google/games/bridge/SignInRequest;
    .param p1, "x1"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    .prologue
    .line 25
    invoke-direct {p0, p1}, Lcom/google/games/bridge/SignInRequest;->setSuccess(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V

    return-void
.end method

.method static synthetic access$100(Lcom/google/games/bridge/SignInRequest;)V
    .locals 0
    .param p0, "x0"    # Lcom/google/games/bridge/SignInRequest;

    .prologue
    .line 25
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->signIn()V

    return-void
.end method

.method static synthetic access$200(Lcom/google/games/bridge/SignInRequest;)Z
    .locals 1
    .param p0, "x0"    # Lcom/google/games/bridge/SignInRequest;

    .prologue
    .line 25
    iget-boolean v0, p0, Lcom/google/games/bridge/SignInRequest;->silent:Z

    return v0
.end method

.method static synthetic access$300(Lcom/google/games/bridge/SignInRequest;)Lcom/google/games/bridge/HelperFragment;
    .locals 1
    .param p0, "x0"    # Lcom/google/games/bridge/SignInRequest;

    .prologue
    .line 25
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    return-object v0
.end method

.method private buildClient()Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;
    .locals 9

    .prologue
    const/4 v3, 0x0

    const/16 v8, 0xa

    const/4 v4, 0x0

    .line 195
    const-string v5, "SignInRequest"

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "Building client for: "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v6, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v6

    invoke-static {v5, v6}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 196
    new-instance v0, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    invoke-direct {v0}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;-><init>()V

    .line 197
    .local v0, "builder":Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;
    iget-boolean v5, p0, Lcom/google/games/bridge/SignInRequest;->doAuthCode:Z

    if-eqz v5, :cond_0

    .line 198
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->getWebClientId()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/String;->isEmpty()Z

    move-result v5

    if-nez v5, :cond_3

    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->getWebClientId()Ljava/lang/String;

    move-result-object v5

    const-string v6, "__WEB_CLIENTID__"

    invoke-virtual {v5, v6}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v5

    if-nez v5, :cond_3

    .line 199
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->getWebClientId()Ljava/lang/String;

    move-result-object v5

    iget-boolean v6, p0, Lcom/google/games/bridge/SignInRequest;->forceRefresh:Z

    invoke-virtual {v0, v5, v6}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->requestServerAuthCode(Ljava/lang/String;Z)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 207
    :cond_0
    iget-boolean v5, p0, Lcom/google/games/bridge/SignInRequest;->doEmail:Z

    if-eqz v5, :cond_1

    .line 208
    invoke-virtual {v0}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->requestEmail()Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 211
    :cond_1
    iget-boolean v5, p0, Lcom/google/games/bridge/SignInRequest;->doIdToken:Z

    if-eqz v5, :cond_2

    .line 212
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->getWebClientId()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v5}, Ljava/lang/String;->isEmpty()Z

    move-result v5

    if-nez v5, :cond_4

    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->getWebClientId()Ljava/lang/String;

    move-result-object v5

    const-string v6, "__WEB_CLIENTID__"

    invoke-virtual {v5, v6}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v5

    if-nez v5, :cond_4

    .line 213
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->getWebClientId()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v0, v3}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->requestIdToken(Ljava/lang/String;)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 220
    :cond_2
    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    if-eqz v3, :cond_5

    .line 221
    iget-object v5, p0, Lcom/google/games/bridge/SignInRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    array-length v6, v5

    move v3, v4

    :goto_0
    if-ge v3, v6, :cond_5

    aget-object v2, v5, v3

    .line 222
    .local v2, "s":Lcom/google/android/gms/common/api/Scope;
    new-array v7, v4, [Lcom/google/android/gms/common/api/Scope;

    invoke-virtual {v0, v2, v7}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->requestScopes(Lcom/google/android/gms/common/api/Scope;[Lcom/google/android/gms/common/api/Scope;)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 221
    add-int/lit8 v3, v3, 0x1

    goto :goto_0

    .line 201
    .end local v2    # "s":Lcom/google/android/gms/common/api/Scope;
    :cond_3
    const-string v4, "SignInRequest"

    const-string v5, "Web client ID is needed for Auth Code"

    invoke-static {v4, v5}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 202
    invoke-virtual {p0, v8}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    .line 236
    :goto_1
    return-object v3

    .line 215
    :cond_4
    const-string v4, "SignInRequest"

    const-string v5, "Web client ID is needed for ID Token"

    invoke-static {v4, v5}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 216
    invoke-virtual {p0, v8}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_1

    .line 226
    :cond_5
    iget-boolean v3, p0, Lcom/google/games/bridge/SignInRequest;->hidePopups:Z

    if-eqz v3, :cond_6

    .line 227
    const-string v3, "SignInRequest"

    const-string v5, "hiding popup views for games API"

    invoke-static {v3, v5}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 228
    invoke-static {}, Lcom/google/android/gms/games/Games$GamesOptions;->builder()Lcom/google/android/gms/games/Games$GamesOptions$Builder;

    move-result-object v3

    invoke-virtual {v3, v4}, Lcom/google/android/gms/games/Games$GamesOptions$Builder;->setShowConnectingPopup(Z)Lcom/google/android/gms/games/Games$GamesOptions$Builder;

    move-result-object v3

    invoke-virtual {v3}, Lcom/google/android/gms/games/Games$GamesOptions$Builder;->build()Lcom/google/android/gms/games/Games$GamesOptions;

    move-result-object v3

    invoke-virtual {v0, v3}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->addExtension(Lcom/google/android/gms/auth/api/signin/GoogleSignInOptionsExtension;)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 231
    :cond_6
    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->accountName:Ljava/lang/String;

    if-eqz v3, :cond_7

    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->accountName:Ljava/lang/String;

    invoke-virtual {v3}, Ljava/lang/String;->isEmpty()Z

    move-result v3

    if-nez v3, :cond_7

    .line 232
    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->accountName:Ljava/lang/String;

    invoke-virtual {v0, v3}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->setAccountName(Ljava/lang/String;)Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;

    .line 235
    :cond_7
    invoke-virtual {v0}, Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions$Builder;->build()Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;

    move-result-object v1

    .line 236
    .local v1, "options":Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;
    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    invoke-virtual {v3}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v3

    invoke-static {v3, v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInOptions;)Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;

    move-result-object v3

    goto :goto_1
.end method

.method private canReuseAccount()Z
    .locals 1

    .prologue
    .line 240
    iget-boolean v0, p0, Lcom/google/games/bridge/SignInRequest;->doAuthCode:Z

    if-nez v0, :cond_0

    iget-boolean v0, p0, Lcom/google/games/bridge/SignInRequest;->doIdToken:Z

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method private getWebClientId()Ljava/lang/String;
    .locals 1

    .prologue
    .line 244
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->webClientId:Ljava/lang/String;

    if-nez v0, :cond_0

    const-string v0, ""

    :goto_0
    return-object v0

    :cond_0
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->webClientId:Ljava/lang/String;

    goto :goto_0
.end method

.method private setSuccess(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V
    .locals 2
    .param p1, "account"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    .prologue
    .line 255
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    .line 256
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->pendingResponse:Lcom/google/games/bridge/TokenPendingResult;

    invoke-virtual {v0, p1}, Lcom/google/games/bridge/TokenPendingResult;->setAccount(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V

    .line 257
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->pendingResponse:Lcom/google/games/bridge/TokenPendingResult;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V

    .line 258
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 259
    return-void
.end method

.method private signIn()V
    .locals 6

    .prologue
    .line 98
    const-string v3, "SignInRequest"

    const-string v4, "signIn"

    invoke-static {v3, v4}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 100
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->buildClient()Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;

    move-result-object v2

    .line 102
    .local v2, "signInClient":Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;
    if-nez v2, :cond_0

    .line 192
    :goto_0
    return-void

    .line 106
    :cond_0
    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    invoke-virtual {v3}, Lcom/google/games/bridge/HelperFragment;->getActivity()Landroid/app/Activity;

    move-result-object v1

    .line 107
    .local v1, "activity":Landroid/app/Activity;
    const-string v3, "SignInRequest"

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "canReuseAccount: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->canReuseAccount()Z

    move-result v5

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v4

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-static {v3, v4}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 108
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->canReuseAccount()Z

    move-result v3

    if-eqz v3, :cond_2

    .line 109
    invoke-static {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->getLastSignedInAccount(Landroid/content/Context;)Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 110
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    const-string v4, "SignInRequest"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "lastSignedInAccount is "

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v5

    if-eqz v0, :cond_1

    const-string v3, "not null"

    :goto_1
    invoke-virtual {v5, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {v4, v3}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 111
    iget-object v3, p0, Lcom/google/games/bridge/SignInRequest;->scopes:[Lcom/google/android/gms/common/api/Scope;

    invoke-static {v0, v3}, Lcom/google/android/gms/auth/api/signin/GoogleSignIn;->hasPermissions(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;[Lcom/google/android/gms/common/api/Scope;)Z

    move-result v3

    if-eqz v3, :cond_2

    .line 112
    const-string v3, "SignInRequest"

    const-string v4, "Checking the last signed-in account if it can be used."

    invoke-static {v3, v4}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 113
    invoke-static {v1, v0}, Lcom/google/android/gms/games/Games;->getGamesClient(Landroid/app/Activity;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)Lcom/google/android/gms/games/GamesClient;

    move-result-object v3

    .line 114
    invoke-virtual {v3}, Lcom/google/android/gms/games/GamesClient;->getAppId()Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/SignInRequest$1;

    invoke-direct {v4, p0, v0, v2}, Lcom/google/games/bridge/SignInRequest$1;-><init>(Lcom/google/games/bridge/SignInRequest;Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;)V

    .line 115
    invoke-virtual {v3, v4}, Lcom/google/android/gms/tasks/Task;->addOnCompleteListener(Lcom/google/android/gms/tasks/OnCompleteListener;)Lcom/google/android/gms/tasks/Task;

    goto :goto_0

    .line 110
    :cond_1
    const-string v3, "null"

    goto :goto_1

    .line 153
    .end local v0    # "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    :cond_2
    const-string v3, "SignInRequest"

    const-string v4, "signInClient.silentSignIn"

    invoke-static {v3, v4}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 155
    invoke-virtual {v2}, Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;->silentSignIn()Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/SignInRequest$3;

    invoke-direct {v4, p0}, Lcom/google/games/bridge/SignInRequest$3;-><init>(Lcom/google/games/bridge/SignInRequest;)V

    .line 156
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnSuccessListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnSuccessListener;)Lcom/google/android/gms/tasks/Task;

    move-result-object v3

    new-instance v4, Lcom/google/games/bridge/SignInRequest$2;

    invoke-direct {v4, p0, v2}, Lcom/google/games/bridge/SignInRequest$2;-><init>(Lcom/google/games/bridge/SignInRequest;Lcom/google/android/gms/auth/api/signin/GoogleSignInClient;)V

    .line 165
    invoke-virtual {v3, v1, v4}, Lcom/google/android/gms/tasks/Task;->addOnFailureListener(Landroid/app/Activity;Lcom/google/android/gms/tasks/OnFailureListener;)Lcom/google/android/gms/tasks/Task;

    goto/16 :goto_0
.end method


# virtual methods
.method public getPendingResponse()Lcom/google/android/gms/common/api/PendingResult;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Lcom/google/android/gms/common/api/PendingResult",
            "<",
            "Lcom/google/games/bridge/TokenResult;",
            ">;"
        }
    .end annotation

    .prologue
    .line 69
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->pendingResponse:Lcom/google/games/bridge/TokenPendingResult;

    return-object v0
.end method

.method public getTask()Lcom/google/android/gms/tasks/Task;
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
    .line 65
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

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
    .line 78
    const/16 v2, 0x232a

    if-ne p1, v2, :cond_0

    .line 79
    sget-object v2, Lcom/google/android/gms/auth/api/Auth;->GoogleSignInApi:Lcom/google/android/gms/auth/api/signin/GoogleSignInApi;

    invoke-interface {v2, p3}, Lcom/google/android/gms/auth/api/signin/GoogleSignInApi;->getSignInResultFromIntent(Landroid/content/Intent;)Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;

    move-result-object v1

    .line 80
    .local v1, "result":Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;
    if-eqz v1, :cond_1

    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->isSuccess()Z

    move-result v2

    if-eqz v2, :cond_1

    .line 81
    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->getSignInAccount()Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    move-result-object v0

    .line 82
    .local v0, "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    invoke-direct {p0, v0}, Lcom/google/games/bridge/SignInRequest;->setSuccess(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V

    .line 95
    .end local v0    # "account":Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;
    .end local v1    # "result":Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;
    :cond_0
    :goto_0
    return-void

    .line 83
    .restart local v1    # "result":Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;
    :cond_1
    if-nez p2, :cond_2

    .line 84
    const/16 v2, 0x10

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_0

    .line 85
    :cond_2
    if-eqz v1, :cond_3

    .line 86
    const-string v2, "SignInRequest"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "GoogleSignInResult error status code: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->getStatus()Lcom/google/android/gms/common/api/Status;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 87
    invoke-virtual {v1}, Lcom/google/android/gms/auth/api/signin/GoogleSignInResult;->getStatus()Lcom/google/android/gms/common/api/Status;

    move-result-object v2

    invoke-virtual {v2}, Lcom/google/android/gms/common/api/Status;->getStatusCode()I

    move-result v2

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_0

    .line 89
    :cond_3
    const-string v2, "SignInRequest"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Google SignIn Result is null, resultCode is "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, "("

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    .line 91
    invoke-static {p2}, Lcom/google/android/gms/auth/api/signin/GoogleSignInStatusCodes;->getStatusCodeString(I)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    const-string v4, ")"

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    .line 89
    invoke-static {v2, v3}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 92
    const/16 v2, 0xd

    invoke-virtual {p0, v2}, Lcom/google/games/bridge/SignInRequest;->setFailure(I)V

    goto :goto_0
.end method

.method public process(Lcom/google/games/bridge/HelperFragment;)V
    .locals 0
    .param p1, "helperFragment"    # Lcom/google/games/bridge/HelperFragment;

    .prologue
    .line 73
    iput-object p1, p0, Lcom/google/games/bridge/SignInRequest;->helperFragment:Lcom/google/games/bridge/HelperFragment;

    .line 74
    invoke-direct {p0}, Lcom/google/games/bridge/SignInRequest;->signIn()V

    .line 75
    return-void
.end method

.method setFailure(I)V
    .locals 3
    .param p1, "code"    # I

    .prologue
    .line 248
    const-string v0, "SignInRequest"

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Setting result error status code to: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    .line 249
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->pendingResponse:Lcom/google/games/bridge/TokenPendingResult;

    invoke-virtual {v0, p1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V

    .line 250
    iget-object v0, p0, Lcom/google/games/bridge/SignInRequest;->resultTaskSource:Lcom/google/android/gms/tasks/TaskCompletionSource;

    new-instance v1, Lcom/google/android/gms/common/api/ApiException;

    new-instance v2, Lcom/google/android/gms/common/api/Status;

    invoke-direct {v2, p1}, Lcom/google/android/gms/common/api/Status;-><init>(I)V

    invoke-direct {v1, v2}, Lcom/google/android/gms/common/api/ApiException;-><init>(Lcom/google/android/gms/common/api/Status;)V

    invoke-virtual {v0, v1}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 251
    invoke-static {p0}, Lcom/google/games/bridge/HelperFragment;->finishRequest(Lcom/google/games/bridge/HelperFragment$Request;)V

    .line 252
    return-void
.end method

.method public toString()Ljava/lang/String;
    .locals 2

    .prologue
    .line 263
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p0}, Ljava/lang/Object;->hashCode()I

    move-result v1

    invoke-static {v1}, Ljava/lang/Integer;->toHexString(I)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " (a:"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    iget-boolean v1, p0, Lcom/google/games/bridge/SignInRequest;->doAuthCode:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " e:"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    iget-boolean v1, p0, Lcom/google/games/bridge/SignInRequest;->doEmail:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " i:"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    iget-boolean v1, p0, Lcom/google/games/bridge/SignInRequest;->doIdToken:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " wc: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    iget-object v1, p0, Lcom/google/games/bridge/SignInRequest;->webClientId:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, " f: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    iget-boolean v1, p0, Lcom/google/games/bridge/SignInRequest;->forceRefresh:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    move-result-object v0

    const-string v1, ")"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method
