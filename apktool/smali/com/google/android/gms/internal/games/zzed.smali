.class public abstract Lcom/google/android/gms/internal/games/zzed;
.super Ljava/lang/Object;
.source "com.google.android.gms:play-services-games@@19.0.0"


# instance fields
.field private final zzle:Ljava/lang/Object;

.field private zzlf:Landroid/os/Handler;

.field private zzlg:Z

.field private zzlh:Ljava/util/HashMap;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/HashMap",
            "<",
            "Ljava/lang/String;",
            "Ljava/util/concurrent/atomic/AtomicInteger;",
            ">;"
        }
    .end annotation
.end field

.field private zzli:I


# direct methods
.method public constructor <init>(Landroid/os/Looper;I)V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 2
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzle:Ljava/lang/Object;

    .line 3
    new-instance v0, Lcom/google/android/gms/internal/games/zzeh;

    invoke-direct {v0, p1}, Lcom/google/android/gms/internal/games/zzeh;-><init>(Landroid/os/Looper;)V

    iput-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlf:Landroid/os/Handler;

    .line 4
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    iput-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlh:Ljava/util/HashMap;

    .line 5
    const/16 v0, 0x3e8

    iput v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzli:I

    .line 6
    return-void
.end method

.method static synthetic zza(Lcom/google/android/gms/internal/games/zzed;)V
    .locals 0

    .prologue
    .line 27
    invoke-direct {p0}, Lcom/google/android/gms/internal/games/zzed;->zzcv()V

    return-void
.end method

.method private final zzcv()V
    .locals 2

    .prologue
    .line 23
    iget-object v1, p0, Lcom/google/android/gms/internal/games/zzed;->zzle:Ljava/lang/Object;

    monitor-enter v1

    .line 24
    const/4 v0, 0x0

    :try_start_0
    iput-boolean v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlg:Z

    .line 25
    invoke-virtual {p0}, Lcom/google/android/gms/internal/games/zzed;->flush()V

    .line 26
    monitor-exit v1

    return-void

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method


# virtual methods
.method public final flush()V
    .locals 4

    .prologue
    .line 17
    iget-object v2, p0, Lcom/google/android/gms/internal/games/zzed;->zzle:Ljava/lang/Object;

    monitor-enter v2

    .line 18
    :try_start_0
    iget-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlh:Ljava/util/HashMap;

    invoke-virtual {v0}, Ljava/util/HashMap;->entrySet()Ljava/util/Set;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v3

    :goto_0
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_0

    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/Map$Entry;

    .line 19
    invoke-interface {v0}, Ljava/util/Map$Entry;->getKey()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    invoke-interface {v0}, Ljava/util/Map$Entry;->getValue()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-virtual {v0}, Ljava/util/concurrent/atomic/AtomicInteger;->get()I

    move-result v0

    invoke-virtual {p0, v1, v0}, Lcom/google/android/gms/internal/games/zzed;->zzf(Ljava/lang/String;I)V

    goto :goto_0

    .line 22
    :catchall_0
    move-exception v0

    monitor-exit v2
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0

    .line 21
    :cond_0
    :try_start_1
    iget-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlh:Ljava/util/HashMap;

    invoke-virtual {v0}, Ljava/util/HashMap;->clear()V

    .line 22
    monitor-exit v2
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    return-void
.end method

.method protected abstract zzf(Ljava/lang/String;I)V
.end method

.method public final zzg(Ljava/lang/String;I)V
    .locals 6

    .prologue
    .line 7
    iget-object v1, p0, Lcom/google/android/gms/internal/games/zzed;->zzle:Ljava/lang/Object;

    monitor-enter v1

    .line 8
    :try_start_0
    iget-boolean v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlg:Z

    if-nez v0, :cond_0

    .line 9
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlg:Z

    .line 10
    iget-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlf:Landroid/os/Handler;

    new-instance v2, Lcom/google/android/gms/internal/games/zzeg;

    invoke-direct {v2, p0}, Lcom/google/android/gms/internal/games/zzeg;-><init>(Lcom/google/android/gms/internal/games/zzed;)V

    iget v3, p0, Lcom/google/android/gms/internal/games/zzed;->zzli:I

    int-to-long v4, v3

    invoke-virtual {v0, v2, v4, v5}, Landroid/os/Handler;->postDelayed(Ljava/lang/Runnable;J)Z

    .line 11
    :cond_0
    iget-object v0, p0, Lcom/google/android/gms/internal/games/zzed;->zzlh:Ljava/util/HashMap;

    invoke-virtual {v0, p1}, Ljava/util/HashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/concurrent/atomic/AtomicInteger;

    .line 12
    if-nez v0, :cond_1

    .line 13
    new-instance v0, Ljava/util/concurrent/atomic/AtomicInteger;

    invoke-direct {v0}, Ljava/util/concurrent/atomic/AtomicInteger;-><init>()V

    .line 14
    iget-object v2, p0, Lcom/google/android/gms/internal/games/zzed;->zzlh:Ljava/util/HashMap;

    invoke-virtual {v2, p1, v0}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 15
    :cond_1
    invoke-virtual {v0, p2}, Ljava/util/concurrent/atomic/AtomicInteger;->addAndGet(I)I

    .line 16
    monitor-exit v1

    return-void

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0
.end method
