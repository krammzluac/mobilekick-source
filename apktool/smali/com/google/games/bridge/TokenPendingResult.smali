.class public Lcom/google/games/bridge/TokenPendingResult;
.super Lcom/google/android/gms/common/api/PendingResult;
.source "TokenPendingResult.java"


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/android/gms/common/api/PendingResult",
        "<",
        "Lcom/google/games/bridge/TokenResult;",
        ">;"
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "TokenPendingResult"


# instance fields
.field private latch:Ljava/util/concurrent/CountDownLatch;

.field result:Lcom/google/games/bridge/TokenResult;

.field private resultCallback:Lcom/google/android/gms/common/api/ResultCallback;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/common/api/ResultCallback",
            "<-",
            "Lcom/google/games/bridge/TokenResult;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>()V
    .locals 2

    .prologue
    .line 42
    invoke-direct {p0}, Lcom/google/android/gms/common/api/PendingResult;-><init>()V

    .line 37
    new-instance v0, Ljava/util/concurrent/CountDownLatch;

    const/4 v1, 0x1

    invoke-direct {v0, v1}, Ljava/util/concurrent/CountDownLatch;-><init>(I)V

    iput-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    .line 43
    new-instance v0, Lcom/google/games/bridge/TokenResult;

    invoke-direct {v0}, Lcom/google/games/bridge/TokenResult;-><init>()V

    iput-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->result:Lcom/google/games/bridge/TokenResult;

    .line 44
    return-void
.end method

.method private declared-synchronized getCallback()Lcom/google/android/gms/common/api/ResultCallback;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Lcom/google/android/gms/common/api/ResultCallback",
            "<-",
            "Lcom/google/games/bridge/TokenResult;",
            ">;"
        }
    .end annotation

    .prologue
    .line 117
    monitor-enter p0

    :try_start_0
    iget-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->resultCallback:Lcom/google/android/gms/common/api/ResultCallback;
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    monitor-exit p0

    return-object v0

    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method private declared-synchronized getResult()Lcom/google/games/bridge/TokenResult;
    .locals 1

    .prologue
    .line 121
    monitor-enter p0

    :try_start_0
    iget-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->result:Lcom/google/games/bridge/TokenResult;
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    monitor-exit p0

    return-object v0

    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method private declared-synchronized setCallback(Lcom/google/android/gms/common/api/ResultCallback;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/ResultCallback",
            "<-",
            "Lcom/google/games/bridge/TokenResult;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 113
    .local p1, "callback":Lcom/google/android/gms/common/api/ResultCallback;, "Lcom/google/android/gms/common/api/ResultCallback<-Lcom/google/games/bridge/TokenResult;>;"
    monitor-enter p0

    :try_start_0
    iput-object p1, p0, Lcom/google/games/bridge/TokenPendingResult;->resultCallback:Lcom/google/android/gms/common/api/ResultCallback;
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 114
    monitor-exit p0

    return-void

    .line 113
    :catchall_0
    move-exception v0

    monitor-exit p0

    throw v0
.end method


# virtual methods
.method public bridge synthetic await()Lcom/google/android/gms/common/api/Result;
    .locals 1

    .prologue
    .line 33
    invoke-virtual {p0}, Lcom/google/games/bridge/TokenPendingResult;->await()Lcom/google/games/bridge/TokenResult;

    move-result-object v0

    return-object v0
.end method

.method public bridge synthetic await(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/api/Result;
    .locals 1

    .prologue
    .line 33
    invoke-virtual {p0, p1, p2, p3}, Lcom/google/games/bridge/TokenPendingResult;->await(JLjava/util/concurrent/TimeUnit;)Lcom/google/games/bridge/TokenResult;

    move-result-object v0

    return-object v0
.end method

.method public await()Lcom/google/games/bridge/TokenResult;
    .locals 2

    .prologue
    .line 51
    :try_start_0
    iget-object v1, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v1}, Ljava/util/concurrent/CountDownLatch;->await()V
    :try_end_0
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 56
    :goto_0
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v1

    return-object v1

    .line 52
    :catch_0
    move-exception v0

    .line 53
    .local v0, "e":Ljava/lang/InterruptedException;
    const/16 v1, 0xe

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V

    goto :goto_0
.end method

.method public await(JLjava/util/concurrent/TimeUnit;)Lcom/google/games/bridge/TokenResult;
    .locals 3
    .param p1, "l"    # J
    .param p3, "timeUnit"    # Ljava/util/concurrent/TimeUnit;

    .prologue
    .line 63
    :try_start_0
    iget-object v1, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v1, p1, p2, p3}, Ljava/util/concurrent/CountDownLatch;->await(JLjava/util/concurrent/TimeUnit;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 64
    const/16 v1, 0xf

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V
    :try_end_0
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 69
    :cond_0
    :goto_0
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v1

    return-object v1

    .line 66
    :catch_0
    move-exception v0

    .line 67
    .local v0, "e":Ljava/lang/InterruptedException;
    const/16 v1, 0xe

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V

    goto :goto_0
.end method

.method public cancel()V
    .locals 1

    .prologue
    .line 74
    const/16 v0, 0x10

    invoke-virtual {p0, v0}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V

    .line 75
    iget-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v0}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    .line 76
    return-void
.end method

.method public isCanceled()Z
    .locals 1

    .prologue
    .line 80
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v0

    if-eqz v0, :cond_0

    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v0

    invoke-virtual {v0}, Lcom/google/games/bridge/TokenResult;->getStatus()Lcom/google/android/gms/common/api/Status;

    move-result-object v0

    invoke-virtual {v0}, Lcom/google/android/gms/common/api/Status;->isCanceled()Z

    move-result v0

    if-eqz v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public setAccount(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V
    .locals 1
    .param p1, "account"    # Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;

    .prologue
    .line 141
    iget-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->result:Lcom/google/games/bridge/TokenResult;

    invoke-virtual {v0, p1}, Lcom/google/games/bridge/TokenResult;->setAccount(Lcom/google/android/gms/auth/api/signin/GoogleSignInAccount;)V

    .line 142
    return-void
.end method

.method public setResultCallback(Lcom/google/android/gms/common/api/ResultCallback;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/ResultCallback",
            "<-",
            "Lcom/google/games/bridge/TokenResult;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 89
    .local p1, "resultCallback":Lcom/google/android/gms/common/api/ResultCallback;, "Lcom/google/android/gms/common/api/ResultCallback<-Lcom/google/games/bridge/TokenResult;>;"
    iget-object v0, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v0}, Ljava/util/concurrent/CountDownLatch;->getCount()J

    move-result-wide v0

    const-wide/16 v2, 0x0

    cmp-long v0, v0, v2

    if-nez v0, :cond_0

    .line 90
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v0

    invoke-interface {p1, v0}, Lcom/google/android/gms/common/api/ResultCallback;->onResult(Lcom/google/android/gms/common/api/Result;)V

    .line 94
    :goto_0
    return-void

    .line 92
    :cond_0
    invoke-direct {p0, p1}, Lcom/google/games/bridge/TokenPendingResult;->setCallback(Lcom/google/android/gms/common/api/ResultCallback;)V

    goto :goto_0
.end method

.method public setResultCallback(Lcom/google/android/gms/common/api/ResultCallback;JLjava/util/concurrent/TimeUnit;)V
    .locals 2
    .param p2, "l"    # J
    .param p4, "timeUnit"    # Ljava/util/concurrent/TimeUnit;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/ResultCallback",
            "<-",
            "Lcom/google/games/bridge/TokenResult;",
            ">;J",
            "Ljava/util/concurrent/TimeUnit;",
            ")V"
        }
    .end annotation

    .prologue
    .line 101
    .local p1, "resultCallback":Lcom/google/android/gms/common/api/ResultCallback;, "Lcom/google/android/gms/common/api/ResultCallback<-Lcom/google/games/bridge/TokenResult;>;"
    :try_start_0
    iget-object v1, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v1, p2, p3, p4}, Ljava/util/concurrent/CountDownLatch;->await(JLjava/util/concurrent/TimeUnit;)Z

    move-result v1

    if-nez v1, :cond_0

    .line 102
    const/16 v1, 0xf

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V
    :try_end_0
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_0} :catch_0

    .line 108
    :cond_0
    :goto_0
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v1

    invoke-interface {p1, v1}, Lcom/google/android/gms/common/api/ResultCallback;->onResult(Lcom/google/android/gms/common/api/Result;)V

    .line 110
    return-void

    .line 104
    :catch_0
    move-exception v0

    .line 105
    .local v0, "e":Ljava/lang/InterruptedException;
    const/16 v1, 0xe

    invoke-virtual {p0, v1}, Lcom/google/games/bridge/TokenPendingResult;->setStatus(I)V

    goto :goto_0
.end method

.method public setStatus(I)V
    .locals 3
    .param p1, "status"    # I

    .prologue
    .line 130
    iget-object v2, p0, Lcom/google/games/bridge/TokenPendingResult;->result:Lcom/google/games/bridge/TokenResult;

    invoke-virtual {v2, p1}, Lcom/google/games/bridge/TokenResult;->setStatus(I)V

    .line 131
    iget-object v2, p0, Lcom/google/games/bridge/TokenPendingResult;->latch:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v2}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    .line 132
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getCallback()Lcom/google/android/gms/common/api/ResultCallback;

    move-result-object v0

    .line 133
    .local v0, "cb":Lcom/google/android/gms/common/api/ResultCallback;, "Lcom/google/android/gms/common/api/ResultCallback<-Lcom/google/games/bridge/TokenResult;>;"
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getResult()Lcom/google/games/bridge/TokenResult;

    move-result-object v1

    .line 134
    .local v1, "res":Lcom/google/games/bridge/TokenResult;
    if-eqz v0, :cond_0

    .line 135
    invoke-direct {p0}, Lcom/google/games/bridge/TokenPendingResult;->getCallback()Lcom/google/android/gms/common/api/ResultCallback;

    move-result-object v2

    invoke-interface {v2, v1}, Lcom/google/android/gms/common/api/ResultCallback;->onResult(Lcom/google/android/gms/common/api/Result;)V

    .line 138
    :cond_0
    return-void
.end method
