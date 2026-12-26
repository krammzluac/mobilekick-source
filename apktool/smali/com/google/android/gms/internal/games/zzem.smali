.class final Lcom/google/android/gms/internal/games/zzem;
.super Lcom/google/android/gms/internal/games/zzel;
.source "com.google.android.gms:play-services-games@@19.0.0"


# instance fields
.field private final zzsv:Lcom/google/android/gms/internal/games/zzek;


# direct methods
.method constructor <init>()V
    .locals 1

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/android/gms/internal/games/zzel;-><init>()V

    .line 2
    new-instance v0, Lcom/google/android/gms/internal/games/zzek;

    invoke-direct {v0}, Lcom/google/android/gms/internal/games/zzek;-><init>()V

    iput-object v0, p0, Lcom/google/android/gms/internal/games/zzem;->zzsv:Lcom/google/android/gms/internal/games/zzek;

    return-void
.end method


# virtual methods
.method public final zza(Ljava/lang/Throwable;Ljava/lang/Throwable;)V
    .locals 2

    .prologue
    .line 3
    if-ne p2, p1, :cond_0

    .line 4
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Self suppression is not allowed."

    invoke-direct {v0, v1, p2}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;Ljava/lang/Throwable;)V

    throw v0

    .line 5
    :cond_0
    if-nez p2, :cond_1

    .line 6
    new-instance v0, Ljava/lang/NullPointerException;

    const-string v1, "The suppressed exception cannot be null."

    invoke-direct {v0, v1}, Ljava/lang/NullPointerException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 7
    :cond_1
    iget-object v0, p0, Lcom/google/android/gms/internal/games/zzem;->zzsv:Lcom/google/android/gms/internal/games/zzek;

    const/4 v1, 0x1

    invoke-virtual {v0, p1, v1}, Lcom/google/android/gms/internal/games/zzek;->zza(Ljava/lang/Throwable;Z)Ljava/util/List;

    move-result-object v0

    invoke-interface {v0, p2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 8
    return-void
.end method
