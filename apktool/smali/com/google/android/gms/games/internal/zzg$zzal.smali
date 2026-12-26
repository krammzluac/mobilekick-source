.class final Lcom/google/android/gms/games/internal/zzg$zzal;
.super Lcom/google/android/gms/games/internal/zzb;
.source "com.google.android.gms:play-services-games@@19.0.0"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/android/gms/games/internal/zzg;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1a
    name = "zzal"
.end annotation


# instance fields
.field private final zzhp:Lcom/google/android/gms/tasks/TaskCompletionSource;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/android/gms/games/AnnotatedData",
            "<",
            "Lcom/google/android/gms/games/stats/PlayerStats;",
            ">;>;"
        }
    .end annotation
.end field


# direct methods
.method constructor <init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V
    .locals 0
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/android/gms/games/AnnotatedData",
            "<",
            "Lcom/google/android/gms/games/stats/PlayerStats;",
            ">;>;)V"
        }
    .end annotation

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/android/gms/games/internal/zzb;-><init>()V

    .line 2
    iput-object p1, p0, Lcom/google/android/gms/games/internal/zzg$zzal;->zzhp:Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 3
    return-void
.end method


# virtual methods
.method public final zzao(Lcom/google/android/gms/common/data/DataHolder;)V
    .locals 6

    .prologue
    const/4 v5, 0x3

    const/4 v1, 0x0

    .line 4
    invoke-virtual {p1}, Lcom/google/android/gms/common/data/DataHolder;->getStatusCode()I

    move-result v2

    .line 5
    if-eqz v2, :cond_0

    if-eq v2, v5, :cond_0

    .line 6
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg$zzal;->zzhp:Lcom/google/android/gms/tasks/TaskCompletionSource;

    invoke-static {v0, v2}, Lcom/google/android/gms/games/internal/zzg;->zzb(Lcom/google/android/gms/tasks/TaskCompletionSource;I)V

    .line 16
    :goto_0
    return-void

    .line 8
    :cond_0
    const/4 v0, 0x0

    .line 9
    new-instance v3, Lcom/google/android/gms/games/stats/PlayerStatsBuffer;

    invoke-direct {v3, p1}, Lcom/google/android/gms/games/stats/PlayerStatsBuffer;-><init>(Lcom/google/android/gms/common/data/DataHolder;)V

    .line 10
    :try_start_0
    invoke-virtual {v3}, Lcom/google/android/gms/games/stats/PlayerStatsBuffer;->getCount()I

    move-result v4

    if-lez v4, :cond_1

    .line 11
    const/4 v0, 0x0

    invoke-virtual {v3, v0}, Lcom/google/android/gms/games/stats/PlayerStatsBuffer;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/stats/PlayerStats;

    invoke-interface {v0}, Lcom/google/android/gms/games/stats/PlayerStats;->freeze()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/stats/PlayerStats;
    :try_end_0
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_0} :catch_0

    .line 12
    :cond_1
    invoke-virtual {v3}, Lcom/google/android/gms/games/stats/PlayerStatsBuffer;->close()V

    .line 14
    if-ne v2, v5, :cond_2

    const/4 v1, 0x1

    .line 15
    :cond_2
    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg$zzal;->zzhp:Lcom/google/android/gms/tasks/TaskCompletionSource;

    new-instance v3, Lcom/google/android/gms/games/AnnotatedData;

    invoke-direct {v3, v0, v1}, Lcom/google/android/gms/games/AnnotatedData;-><init>(Ljava/lang/Object;Z)V

    invoke-virtual {v2, v3}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setResult(Ljava/lang/Object;)V

    goto :goto_0

    .line 13
    :catch_0
    move-exception v0

    :try_start_1
    invoke-virtual {v3}, Lcom/google/android/gms/games/stats/PlayerStatsBuffer;->close()V
    :try_end_1
    .catch Ljava/lang/Throwable; {:try_start_1 .. :try_end_1} :catch_1

    :goto_1
    throw v0

    :catch_1
    move-exception v1

    invoke-static {v0, v1}, Lcom/google/android/gms/internal/games/zzei;->zza(Ljava/lang/Throwable;Ljava/lang/Throwable;)V

    goto :goto_1
.end method
