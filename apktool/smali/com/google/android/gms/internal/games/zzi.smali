.class final synthetic Lcom/google/android/gms/internal/games/zzi;
.super Ljava/lang/Object;
.source "com.google.android.gms:play-services-games@@19.0.0"

# interfaces
.implements Lcom/google/android/gms/common/api/internal/RemoteCall;


# instance fields
.field private final zzhy:Ljava/lang/String;


# direct methods
.method constructor <init>(Ljava/lang/String;)V
    .locals 0

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/google/android/gms/internal/games/zzi;->zzhy:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public final accept(Ljava/lang/Object;Ljava/lang/Object;)V
    .locals 2

    .prologue
    .line 1
    iget-object v0, p0, Lcom/google/android/gms/internal/games/zzi;->zzhy:Ljava/lang/String;

    check-cast p1, Lcom/google/android/gms/games/internal/zzg;

    check-cast p2, Lcom/google/android/gms/tasks/TaskCompletionSource;

    .line 2
    const/4 v1, 0x0

    invoke-virtual {p1, v1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/String;)V

    .line 3
    return-void
.end method
