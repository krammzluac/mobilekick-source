.class final Lcom/google/android/gms/internal/games/zzaq;
.super Lcom/google/android/gms/internal/games/zzap;
.source "com.google.android.gms:play-services-games@@19.0.0"


# direct methods
.method constructor <init>(Lcom/google/android/gms/internal/games/zzan;Lcom/google/android/gms/common/api/GoogleApiClient;)V
    .locals 1

    .prologue
    .line 1
    const/4 v0, 0x0

    invoke-direct {p0, p2, v0}, Lcom/google/android/gms/internal/games/zzap;-><init>(Lcom/google/android/gms/common/api/GoogleApiClient;Lcom/google/android/gms/internal/games/zzaq;)V

    return-void
.end method


# virtual methods
.method protected final synthetic doExecute(Lcom/google/android/gms/common/api/Api$AnyClient;)V
    .locals 0
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 2
    check-cast p1, Lcom/google/android/gms/games/internal/zzg;

    .line 3
    invoke-virtual {p1, p0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 4
    return-void
.end method
