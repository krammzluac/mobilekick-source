.class public Lcom/google/android/gms/games/internal/zzg;
.super Lcom/google/android/gms/common/internal/GmsClient;
.source "com.google.android.gms:play-services-games@@19.0.0"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/android/gms/games/internal/zzg$zzar;,
        Lcom/google/android/gms/games/internal/zzg$zzav;,
        Lcom/google/android/gms/games/internal/zzg$zzaq;,
        Lcom/google/android/gms/games/internal/zzg$zzao;,
        Lcom/google/android/gms/games/internal/zzg$zzx;,
        Lcom/google/android/gms/games/internal/zzg$zzan;,
        Lcom/google/android/gms/games/internal/zzg$zzu;,
        Lcom/google/android/gms/games/internal/zzg$zzg;,
        Lcom/google/android/gms/games/internal/zzg$zzh;,
        Lcom/google/android/gms/games/internal/zzg$zze;,
        Lcom/google/android/gms/games/internal/zzg$zzi;,
        Lcom/google/android/gms/games/internal/zzg$zzj;,
        Lcom/google/android/gms/games/internal/zzg$zzaj;,
        Lcom/google/android/gms/games/internal/zzg$zzag;,
        Lcom/google/android/gms/games/internal/zzg$zzaf;,
        Lcom/google/android/gms/games/internal/zzg$zzal;,
        Lcom/google/android/gms/games/internal/zzg$zzm;,
        Lcom/google/android/gms/games/internal/zzg$zzf;,
        Lcom/google/android/gms/games/internal/zzg$zzv;,
        Lcom/google/android/gms/games/internal/zzg$zzbc;,
        Lcom/google/android/gms/games/internal/zzg$zzp;,
        Lcom/google/android/gms/games/internal/zzg$zzaa;,
        Lcom/google/android/gms/games/internal/zzg$zzaz;,
        Lcom/google/android/gms/games/internal/zzg$zzau;,
        Lcom/google/android/gms/games/internal/zzg$zzae;,
        Lcom/google/android/gms/games/internal/zzg$zzad;,
        Lcom/google/android/gms/games/internal/zzg$zzab;,
        Lcom/google/android/gms/games/internal/zzg$zzac;,
        Lcom/google/android/gms/games/internal/zzg$zzah;,
        Lcom/google/android/gms/games/internal/zzg$zzq;,
        Lcom/google/android/gms/games/internal/zzg$zzy;,
        Lcom/google/android/gms/games/internal/zzg$zzz;,
        Lcom/google/android/gms/games/internal/zzg$zzba;,
        Lcom/google/android/gms/games/internal/zzg$zzw;,
        Lcom/google/android/gms/games/internal/zzg$zzn;,
        Lcom/google/android/gms/games/internal/zzg$zzat;,
        Lcom/google/android/gms/games/internal/zzg$zzas;,
        Lcom/google/android/gms/games/internal/zzg$zzam;,
        Lcom/google/android/gms/games/internal/zzg$zzap;,
        Lcom/google/android/gms/games/internal/zzg$zzaw;,
        Lcom/google/android/gms/games/internal/zzg$zzay;,
        Lcom/google/android/gms/games/internal/zzg$zzax;,
        Lcom/google/android/gms/games/internal/zzg$zzbb;,
        Lcom/google/android/gms/games/internal/zzg$zzak;,
        Lcom/google/android/gms/games/internal/zzg$zzai;,
        Lcom/google/android/gms/games/internal/zzg$zzo;,
        Lcom/google/android/gms/games/internal/zzg$zzr;,
        Lcom/google/android/gms/games/internal/zzg$zzt;,
        Lcom/google/android/gms/games/internal/zzg$zzs;,
        Lcom/google/android/gms/games/internal/zzg$zzl;,
        Lcom/google/android/gms/games/internal/zzg$zzc;,
        Lcom/google/android/gms/games/internal/zzg$zzd;,
        Lcom/google/android/gms/games/internal/zzg$zza;,
        Lcom/google/android/gms/games/internal/zzg$zzb;,
        Lcom/google/android/gms/games/internal/zzg$zzk;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/android/gms/common/internal/GmsClient",
        "<",
        "Lcom/google/android/gms/games/internal/zzbr;",
        ">;"
    }
.end annotation


# instance fields
.field private final zzgv:Lcom/google/android/gms/internal/games/zzef;

.field private final zzgw:Ljava/lang/String;

.field private zzgx:Lcom/google/android/gms/games/PlayerEntity;

.field private zzgy:Lcom/google/android/gms/games/GameEntity;

.field private final zzgz:Lcom/google/android/gms/games/internal/zzbv;

.field private zzha:Z

.field private final zzhb:Landroid/os/Binder;

.field private final zzhc:J

.field private zzhd:Z

.field private final zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

.field private zzhf:Landroid/os/Bundle;


# direct methods
.method public constructor <init>(Landroid/content/Context;Landroid/os/Looper;Lcom/google/android/gms/common/internal/ClientSettings;Lcom/google/android/gms/games/Games$GamesOptions;Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)V
    .locals 8

    .prologue
    const/4 v7, 0x0

    .line 1
    const/4 v3, 0x1

    move-object v0, p0

    move-object v1, p1

    move-object v2, p2

    move-object v4, p3

    move-object v5, p5

    move-object v6, p6

    invoke-direct/range {v0 .. v6}, Lcom/google/android/gms/common/internal/GmsClient;-><init>(Landroid/content/Context;Landroid/os/Looper;ILcom/google/android/gms/common/internal/ClientSettings;Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)V

    .line 2
    new-instance v0, Lcom/google/android/gms/games/internal/zzf;

    invoke-direct {v0, p0}, Lcom/google/android/gms/games/internal/zzf;-><init>(Lcom/google/android/gms/games/internal/zzg;)V

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgv:Lcom/google/android/gms/internal/games/zzef;

    .line 3
    iput-boolean v7, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    .line 4
    iput-boolean v7, p0, Lcom/google/android/gms/games/internal/zzg;->zzhd:Z

    .line 5
    invoke-virtual {p3}, Lcom/google/android/gms/common/internal/ClientSettings;->getRealClientPackageName()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgw:Ljava/lang/String;

    .line 6
    new-instance v0, Landroid/os/Binder;

    invoke-direct {v0}, Landroid/os/Binder;-><init>()V

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhb:Landroid/os/Binder;

    .line 7
    invoke-virtual {p3}, Lcom/google/android/gms/common/internal/ClientSettings;->getGravityForPopups()I

    move-result v0

    invoke-static {p0, v0}, Lcom/google/android/gms/games/internal/zzbv;->zza(Lcom/google/android/gms/games/internal/zzg;I)Lcom/google/android/gms/games/internal/zzbv;

    move-result-object v0

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 8
    invoke-virtual {p0}, Ljava/lang/Object;->hashCode()I

    move-result v0

    int-to-long v0, v0

    iput-wide v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    .line 9
    iput-object p4, p0, Lcom/google/android/gms/games/internal/zzg;->zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

    .line 10
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

    iget-boolean v0, v0, Lcom/google/android/gms/games/Games$GamesOptions;->zzau:Z

    if-nez v0, :cond_1

    .line 11
    invoke-virtual {p3}, Lcom/google/android/gms/common/internal/ClientSettings;->getViewForPopups()Landroid/view/View;

    move-result-object v0

    if-nez v0, :cond_0

    instance-of v0, p1, Landroid/app/Activity;

    if-eqz v0, :cond_1

    .line 12
    :cond_0
    invoke-virtual {p3}, Lcom/google/android/gms/common/internal/ClientSettings;->getViewForPopups()Landroid/view/View;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/view/View;)V

    .line 13
    :cond_1
    return-void
.end method

.method private static zza(Lcom/google/android/gms/common/data/DataHolder;Lcom/google/android/gms/games/internal/zzg$zzaq;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<T:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/common/data/DataHolder;",
            "Lcom/google/android/gms/games/internal/zzg$zzaq",
            "<TT;>;)",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier",
            "<TT;>;"
        }
    .end annotation

    .prologue
    .line 720
    new-instance v0, Lcom/google/android/gms/games/internal/zzt;

    invoke-direct {v0, p1, p0}, Lcom/google/android/gms/games/internal/zzt;-><init>(Lcom/google/android/gms/games/internal/zzg$zzaq;Lcom/google/android/gms/common/data/DataHolder;)V

    return-object v0
.end method

.method private static zza(Lcom/google/android/gms/common/data/DataHolder;Lcom/google/android/gms/games/internal/zzg$zzav;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<T:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/common/data/DataHolder;",
            "Lcom/google/android/gms/games/internal/zzg$zzav",
            "<TT;>;)",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier",
            "<TT;>;"
        }
    .end annotation

    .prologue
    .line 723
    new-instance v0, Lcom/google/android/gms/games/internal/zzv;

    invoke-direct {v0, p1, p0}, Lcom/google/android/gms/games/internal/zzv;-><init>(Lcom/google/android/gms/games/internal/zzg$zzav;Lcom/google/android/gms/common/data/DataHolder;)V

    return-object v0
.end method

.method private static zza(Lcom/google/android/gms/common/data/DataHolder;[Ljava/lang/String;Lcom/google/android/gms/games/internal/zzg$zzar;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<T:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/common/data/DataHolder;",
            "[",
            "Ljava/lang/String;",
            "Lcom/google/android/gms/games/internal/zzg$zzar",
            "<TT;>;)",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier",
            "<TT;>;"
        }
    .end annotation

    .prologue
    .line 721
    new-instance v0, Ljava/util/ArrayList;

    invoke-static {p1}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object v1

    invoke-direct {v0, v1}, Ljava/util/ArrayList;-><init>(Ljava/util/Collection;)V

    .line 722
    new-instance v1, Lcom/google/android/gms/games/internal/zzw;

    invoke-direct {v1, p2, p0, v0}, Lcom/google/android/gms/games/internal/zzw;-><init>(Lcom/google/android/gms/games/internal/zzg$zzar;Lcom/google/android/gms/common/data/DataHolder;Ljava/util/ArrayList;)V

    return-object v1
.end method

.method private static zza(Lcom/google/android/gms/games/internal/zzg$zzao;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<T:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/games/internal/zzg$zzao",
            "<TT;>;)",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier",
            "<TT;>;"
        }
    .end annotation

    .prologue
    .line 719
    new-instance v0, Lcom/google/android/gms/games/internal/zzu;

    invoke-direct {v0, p0}, Lcom/google/android/gms/games/internal/zzu;-><init>(Lcom/google/android/gms/games/internal/zzg$zzao;)V

    return-object v0
.end method

.method private static zza(Landroid/os/RemoteException;)V
    .locals 2

    .prologue
    .line 682
    const-string v0, "GamesGmsClientImpl"

    const-string v1, "service died"

    invoke-static {v0, v1, p0}, Lcom/google/android/gms/games/internal/zzaz;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 683
    return-void
.end method

.method private static zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<R:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<TR;>;",
            "Ljava/lang/SecurityException;",
            ")V"
        }
    .end annotation

    .prologue
    .line 686
    if-eqz p0, :cond_0

    .line 687
    const/4 v0, 0x4

    .line 688
    invoke-static {v0}, Lcom/google/android/gms/games/GamesClientStatusCodes;->zza(I)Lcom/google/android/gms/common/api/Status;

    move-result-object v0

    .line 689
    invoke-interface {p0, v0}, Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;->setFailedResult(Lcom/google/android/gms/common/api/Status;)V

    .line 690
    :cond_0
    return-void
.end method

.method private static zza(Lcom/google/android/gms/tasks/TaskCompletionSource;I)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<R:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<TR;>;I)V"
        }
    .end annotation

    .prologue
    .line 696
    .line 697
    invoke-static {p1}, Lcom/google/android/gms/games/GamesStatusCodes;->zza(I)Lcom/google/android/gms/common/api/Status;

    move-result-object v0

    invoke-static {v0}, Lcom/google/android/gms/games/GamesClientStatusCodes;->zza(Lcom/google/android/gms/common/api/Status;)Lcom/google/android/gms/common/api/Status;

    move-result-object v0

    .line 698
    invoke-static {v0}, Lcom/google/android/gms/common/internal/ApiExceptionUtil;->fromStatus(Lcom/google/android/gms/common/api/Status;)Lcom/google/android/gms/common/api/ApiException;

    move-result-object v0

    .line 699
    invoke-virtual {p0, v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 700
    return-void
.end method

.method private static zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V
    .locals 2
    .param p0    # Lcom/google/android/gms/tasks/TaskCompletionSource;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "<R:",
            "Ljava/lang/Object;",
            ">(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<TR;>;",
            "Ljava/lang/SecurityException;",
            ")V"
        }
    .end annotation

    .prologue
    .line 691
    if-eqz p0, :cond_0

    .line 692
    new-instance v0, Lcom/google/android/gms/common/api/ApiException;

    const/4 v1, 0x4

    .line 693
    invoke-static {v1}, Lcom/google/android/gms/games/GamesClientStatusCodes;->zza(I)Lcom/google/android/gms/common/api/Status;

    move-result-object v1

    invoke-direct {v0, v1}, Lcom/google/android/gms/common/api/ApiException;-><init>(Lcom/google/android/gms/common/api/Status;)V

    .line 694
    invoke-virtual {p0, v0}, Lcom/google/android/gms/tasks/TaskCompletionSource;->setException(Ljava/lang/Exception;)V

    .line 695
    :cond_0
    return-void
.end method

.method private static zza(Ljava/lang/SecurityException;)V
    .locals 2

    .prologue
    .line 684
    const-string v0, "GamesGmsClientImpl"

    const-string v1, "Is player signed out?"

    invoke-static {v0, v1, p0}, Lcom/google/android/gms/games/internal/zzaz;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 685
    return-void
.end method

.method private static zzay(Lcom/google/android/gms/common/data/DataHolder;)Lcom/google/android/gms/games/multiplayer/realtime/Room;
    .locals 3

    .prologue
    .line 701
    new-instance v1, Lcom/google/android/gms/games/multiplayer/realtime/zzb;

    invoke-direct {v1, p0}, Lcom/google/android/gms/games/multiplayer/realtime/zzb;-><init>(Lcom/google/android/gms/common/data/DataHolder;)V

    .line 702
    const/4 v0, 0x0

    .line 703
    :try_start_0
    invoke-virtual {v1}, Lcom/google/android/gms/games/multiplayer/realtime/zzb;->getCount()I

    move-result v2

    if-lez v2, :cond_0

    .line 704
    const/4 v0, 0x0

    invoke-virtual {v1, v0}, Lcom/google/android/gms/games/multiplayer/realtime/zzb;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/multiplayer/realtime/Room;

    invoke-interface {v0}, Lcom/google/android/gms/games/multiplayer/realtime/Room;->freeze()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/multiplayer/realtime/Room;
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    .line 705
    :cond_0
    invoke-virtual {v1}, Lcom/google/android/gms/games/multiplayer/realtime/zzb;->release()V

    .line 709
    return-object v0

    .line 707
    :catchall_0
    move-exception v0

    invoke-virtual {v1}, Lcom/google/android/gms/games/multiplayer/realtime/zzb;->release()V

    .line 708
    throw v0
.end method

.method static synthetic zzaz(Lcom/google/android/gms/common/data/DataHolder;)Lcom/google/android/gms/games/multiplayer/realtime/Room;
    .locals 1

    .prologue
    .line 756
    invoke-static {p0}, Lcom/google/android/gms/games/internal/zzg;->zzay(Lcom/google/android/gms/common/data/DataHolder;)Lcom/google/android/gms/games/multiplayer/realtime/Room;

    move-result-object v0

    return-object v0
.end method

.method static synthetic zzb(Lcom/google/android/gms/common/data/DataHolder;Lcom/google/android/gms/games/internal/zzg$zzaq;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1

    .prologue
    .line 754
    invoke-static {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/data/DataHolder;Lcom/google/android/gms/games/internal/zzg$zzaq;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;

    move-result-object v0

    return-object v0
.end method

.method static synthetic zzb(Lcom/google/android/gms/common/data/DataHolder;Lcom/google/android/gms/games/internal/zzg$zzav;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1

    .prologue
    .line 752
    invoke-static {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/data/DataHolder;Lcom/google/android/gms/games/internal/zzg$zzav;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;

    move-result-object v0

    return-object v0
.end method

.method static synthetic zzb(Lcom/google/android/gms/common/data/DataHolder;[Ljava/lang/String;Lcom/google/android/gms/games/internal/zzg$zzar;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1

    .prologue
    .line 755
    invoke-static {p0, p1, p2}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/data/DataHolder;[Ljava/lang/String;Lcom/google/android/gms/games/internal/zzg$zzar;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;

    move-result-object v0

    return-object v0
.end method

.method static synthetic zzb(Lcom/google/android/gms/games/internal/zzg$zzao;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;
    .locals 1

    .prologue
    .line 753
    invoke-static {p0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/games/internal/zzg$zzao;)Lcom/google/android/gms/common/api/internal/ListenerHolder$Notifier;

    move-result-object v0

    return-object v0
.end method

.method static synthetic zzb(Landroid/os/RemoteException;)V
    .locals 0

    .prologue
    .line 749
    invoke-static {p0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    return-void
.end method

.method static synthetic zzb(Lcom/google/android/gms/tasks/TaskCompletionSource;I)V
    .locals 0

    .prologue
    .line 751
    invoke-static {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;I)V

    return-void
.end method

.method static synthetic zzb(Ljava/lang/SecurityException;)V
    .locals 0

    .prologue
    .line 750
    invoke-static {p0}, Lcom/google/android/gms/games/internal/zzg;->zza(Ljava/lang/SecurityException;)V

    return-void
.end method


# virtual methods
.method public connect(Lcom/google/android/gms/common/internal/BaseGmsClient$ConnectionProgressReportCallbacks;)V
    .locals 1

    .prologue
    const/4 v0, 0x0

    .line 34
    .line 35
    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;

    .line 36
    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgy:Lcom/google/android/gms/games/GameEntity;

    .line 37
    invoke-super {p0, p1}, Lcom/google/android/gms/common/internal/GmsClient;->connect(Lcom/google/android/gms/common/internal/BaseGmsClient$ConnectionProgressReportCallbacks;)V

    .line 38
    return-void
.end method

.method protected synthetic createServiceInterface(Landroid/os/IBinder;)Landroid/os/IInterface;
    .locals 2

    .prologue
    .line 740
    .line 742
    if-nez p1, :cond_0

    .line 743
    const/4 v0, 0x0

    .line 748
    :goto_0
    return-object v0

    .line 744
    :cond_0
    const-string v0, "com.google.android.gms.games.internal.IGamesService"

    invoke-interface {p1, v0}, Landroid/os/IBinder;->queryLocalInterface(Ljava/lang/String;)Landroid/os/IInterface;

    move-result-object v0

    .line 745
    instance-of v1, v0, Lcom/google/android/gms/games/internal/zzbr;

    if-eqz v1, :cond_1

    .line 746
    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    goto :goto_0

    .line 747
    :cond_1
    new-instance v0, Lcom/google/android/gms/games/internal/zzbq;

    invoke-direct {v0, p1}, Lcom/google/android/gms/games/internal/zzbq;-><init>(Landroid/os/IBinder;)V

    goto :goto_0
.end method

.method public disconnect()V
    .locals 4

    .prologue
    .line 39
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    .line 40
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->isConnected()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 41
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 42
    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcl()V

    .line 43
    iget-object v1, p0, Lcom/google/android/gms/games/internal/zzg;->zzgv:Lcom/google/android/gms/internal/games/zzef;

    invoke-virtual {v1}, Lcom/google/android/gms/internal/games/zzef;->flush()V

    .line 44
    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    invoke-interface {v0, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zza(J)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 48
    :cond_0
    :goto_0
    invoke-super {p0}, Lcom/google/android/gms/common/internal/GmsClient;->disconnect()V

    .line 49
    return-void

    .line 47
    :catch_0
    move-exception v0

    const-string v0, "GamesGmsClientImpl"

    const-string v1, "Failed to notify client disconnect."

    invoke-static {v0, v1}, Lcom/google/android/gms/games/internal/zzaz;->w(Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_0
.end method

.method public getConnectionHint()Landroid/os/Bundle;
    .locals 2

    .prologue
    .line 52
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->getConnectionHint()Landroid/os/Bundle;

    move-result-object v0

    .line 53
    if-eqz v0, :cond_0

    .line 54
    const-class v1, Lcom/google/android/gms/games/internal/zzg;

    invoke-virtual {v1}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/os/Bundle;->setClassLoader(Ljava/lang/ClassLoader;)V

    .line 55
    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhf:Landroid/os/Bundle;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 58
    :cond_0
    :goto_0
    return-object v0

    .line 57
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 58
    const/4 v0, 0x0

    goto :goto_0
.end method

.method protected getGetServiceRequestExtraArgs()Landroid/os/Bundle;
    .locals 4

    .prologue
    .line 64
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v0

    iget-object v0, v0, Landroid/content/res/Configuration;->locale:Ljava/util/Locale;

    invoke-virtual {v0}, Ljava/util/Locale;->toString()Ljava/lang/String;

    move-result-object v0

    .line 65
    iget-object v1, p0, Lcom/google/android/gms/games/internal/zzg;->zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

    invoke-virtual {v1}, Lcom/google/android/gms/games/Games$GamesOptions;->zzg()Landroid/os/Bundle;

    move-result-object v1

    .line 66
    const-string v2, "com.google.android.gms.games.key.gamePackageName"

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzgw:Ljava/lang/String;

    invoke-virtual {v1, v2, v3}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    .line 67
    const-string v2, "com.google.android.gms.games.key.desiredLocale"

    invoke-virtual {v1, v2, v0}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    .line 68
    const-string v0, "com.google.android.gms.games.key.popupWindowToken"

    new-instance v2, Lcom/google/android/gms/common/internal/BinderWrapper;

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 69
    invoke-virtual {v3}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v3

    invoke-direct {v2, v3}, Lcom/google/android/gms/common/internal/BinderWrapper;-><init>(Landroid/os/IBinder;)V

    .line 70
    invoke-virtual {v1, v0, v2}, Landroid/os/Bundle;->putParcelable(Ljava/lang/String;Landroid/os/Parcelable;)V

    .line 71
    const-string v0, "com.google.android.gms.games.key.API_VERSION"

    const/4 v2, 0x6

    invoke-virtual {v1, v0, v2}, Landroid/os/Bundle;->putInt(Ljava/lang/String;I)V

    .line 72
    const-string v0, "com.google.android.gms.games.key.signInOptions"

    .line 73
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getClientSettings()Lcom/google/android/gms/common/internal/ClientSettings;

    move-result-object v2

    invoke-static {v2}, Lcom/google/android/gms/signin/internal/SignInClientImpl;->createBundleFromClientSettings(Lcom/google/android/gms/common/internal/ClientSettings;)Landroid/os/Bundle;

    move-result-object v2

    .line 74
    invoke-virtual {v1, v0, v2}, Landroid/os/Bundle;->putBundle(Ljava/lang/String;Landroid/os/Bundle;)V

    .line 75
    return-object v1
.end method

.method public getMinApkVersion()I
    .locals 1

    .prologue
    .line 718
    const v0, 0xbdfcb8

    return v0
.end method

.method public getScopesForConnectionlessNonSignIn()Ljava/util/Set;
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Ljava/util/Set",
            "<",
            "Lcom/google/android/gms/common/api/Scope;",
            ">;"
        }
    .end annotation

    .prologue
    .line 16
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getScopes()Ljava/util/Set;

    move-result-object v0

    return-object v0
.end method

.method protected getServiceDescriptor()Ljava/lang/String;
    .locals 1

    .prologue
    .line 51
    const-string v0, "com.google.android.gms.games.internal.IGamesService"

    return-object v0
.end method

.method protected getStartServiceAction()Ljava/lang/String;
    .locals 1

    .prologue
    .line 50
    const-string v0, "com.google.android.gms.games.service.START"

    return-object v0
.end method

.method public synthetic onConnectedLocked(Landroid/os/IInterface;)V
    .locals 4
    .param p1    # Landroid/os/IInterface;
        .annotation build Landroidx/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 724
    check-cast p1, Lcom/google/android/gms/games/internal/zzbr;

    .line 725
    invoke-super {p0, p1}, Lcom/google/android/gms/common/internal/GmsClient;->onConnectedLocked(Landroid/os/IInterface;)V

    .line 726
    iget-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    if-eqz v0, :cond_0

    .line 727
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v0}, Lcom/google/android/gms/games/internal/zzbv;->zzct()V

    .line 728
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    .line 729
    :cond_0
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

    iget-boolean v0, v0, Lcom/google/android/gms/games/Games$GamesOptions;->zzan:Z

    if-nez v0, :cond_1

    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

    iget-boolean v0, v0, Lcom/google/android/gms/games/Games$GamesOptions;->zzau:Z

    if-nez v0, :cond_1

    .line 731
    :try_start_0
    new-instance v0, Lcom/google/android/gms/games/internal/zzbt;

    iget-object v1, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 732
    invoke-virtual {v1}, Lcom/google/android/gms/games/internal/zzbv;->zzcs()Lcom/google/android/gms/games/internal/zzbw;

    move-result-object v1

    invoke-direct {v0, v1}, Lcom/google/android/gms/games/internal/zzbt;-><init>(Lcom/google/android/gms/games/internal/zzbw;)V

    .line 734
    new-instance v1, Lcom/google/android/gms/games/internal/zzp;

    invoke-direct {v1, v0}, Lcom/google/android/gms/games/internal/zzp;-><init>(Lcom/google/android/gms/games/internal/zzbt;)V

    .line 735
    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    .line 736
    invoke-interface {p1, v1, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbp;J)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 739
    :cond_1
    :goto_0
    return-void

    .line 738
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public onConnectionFailed(Lcom/google/android/gms/common/ConnectionResult;)V
    .locals 1

    .prologue
    .line 17
    invoke-super {p0, p1}, Lcom/google/android/gms/common/internal/GmsClient;->onConnectionFailed(Lcom/google/android/gms/common/ConnectionResult;)V

    .line 18
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    .line 19
    return-void
.end method

.method protected onPostInitHandler(ILandroid/os/IBinder;Landroid/os/Bundle;I)V
    .locals 1

    .prologue
    .line 710
    if-nez p1, :cond_0

    if-eqz p3, :cond_0

    .line 711
    const-class v0, Lcom/google/android/gms/games/internal/zzg;

    invoke-virtual {v0}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v0

    invoke-virtual {p3, v0}, Landroid/os/Bundle;->setClassLoader(Ljava/lang/ClassLoader;)V

    .line 712
    const-string v0, "show_welcome_popup"

    invoke-virtual {p3, v0}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result v0

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    .line 713
    iget-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzha:Z

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhd:Z

    .line 714
    const-string v0, "com.google.android.gms.games.current_player"

    invoke-virtual {p3, v0}, Landroid/os/Bundle;->getParcelable(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/PlayerEntity;

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;

    .line 715
    const-string v0, "com.google.android.gms.games.current_game"

    invoke-virtual {p3, v0}, Landroid/os/Bundle;->getParcelable(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/GameEntity;

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgy:Lcom/google/android/gms/games/GameEntity;

    .line 716
    :cond_0
    invoke-super {p0, p1, p2, p3, p4}, Lcom/google/android/gms/common/internal/GmsClient;->onPostInitHandler(ILandroid/os/IBinder;Landroid/os/Bundle;I)V

    .line 717
    return-void
.end method

.method public onUserSignOut(Lcom/google/android/gms/common/internal/BaseGmsClient$SignOutCallbacks;)V
    .locals 1
    .param p1    # Lcom/google/android/gms/common/internal/BaseGmsClient$SignOutCallbacks;
        .annotation build Landroidx/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 374
    .line 375
    :try_start_0
    new-instance v0, Lcom/google/android/gms/games/internal/zzab;

    invoke-direct {v0, p1}, Lcom/google/android/gms/games/internal/zzab;-><init>(Lcom/google/android/gms/common/internal/BaseGmsClient$SignOutCallbacks;)V

    .line 376
    invoke-virtual {p0, v0}, Lcom/google/android/gms/games/internal/zzg;->zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 380
    :goto_0
    return-void

    .line 379
    :catch_0
    move-exception v0

    invoke-interface {p1}, Lcom/google/android/gms/common/internal/BaseGmsClient$SignOutCallbacks;->onSignOutComplete()V

    goto :goto_0
.end method

.method public requiresAccount()Z
    .locals 1

    .prologue
    .line 15
    const/4 v0, 0x1

    return v0
.end method

.method public requiresSignIn()Z
    .locals 1

    .prologue
    .line 14
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhe:Lcom/google/android/gms/games/Games$GamesOptions;

    iget-object v0, v0, Lcom/google/android/gms/games/Games$GamesOptions;->zzax:Ljava/lang/String;

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    return v0

    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method protected validateScopes(Ljava/util/Set;)Ljava/util/Set;
    .locals 8
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Set",
            "<",
            "Lcom/google/android/gms/common/api/Scope;",
            ">;)",
            "Ljava/util/Set",
            "<",
            "Lcom/google/android/gms/common/api/Scope;",
            ">;"
        }
    .end annotation

    .prologue
    const/4 v1, 0x1

    const/4 v2, 0x0

    .line 24
    new-instance v3, Ljava/util/HashSet;

    invoke-direct {v3, p1}, Ljava/util/HashSet;-><init>(Ljava/util/Collection;)V

    .line 25
    sget-object v0, Lcom/google/android/gms/games/Games;->SCOPE_GAMES:Lcom/google/android/gms/common/api/Scope;

    invoke-interface {p1, v0}, Ljava/util/Set;->contains(Ljava/lang/Object;)Z

    move-result v4

    .line 26
    sget-object v0, Lcom/google/android/gms/games/Games;->SCOPE_GAMES_LITE:Lcom/google/android/gms/common/api/Scope;

    invoke-interface {p1, v0}, Ljava/util/Set;->contains(Ljava/lang/Object;)Z

    move-result v5

    .line 27
    sget-object v0, Lcom/google/android/gms/games/Games;->zzai:Lcom/google/android/gms/common/api/Scope;

    invoke-interface {p1, v0}, Ljava/util/Set;->contains(Ljava/lang/Object;)Z

    move-result v0

    .line 28
    if-eqz v0, :cond_2

    .line 29
    if-nez v4, :cond_1

    move v0, v1

    :goto_0
    const-string v4, "Cannot have both %s and %s!"

    const/4 v5, 0x2

    new-array v5, v5, [Ljava/lang/Object;

    const-string v6, "https://www.googleapis.com/auth/games"

    aput-object v6, v5, v2

    const-string v2, "https://www.googleapis.com/auth/games.firstparty"

    aput-object v2, v5, v1

    invoke-static {v0, v4, v5}, Lcom/google/android/gms/common/internal/Preconditions;->checkState(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 33
    :cond_0
    :goto_1
    return-object v3

    :cond_1
    move v0, v2

    .line 29
    goto :goto_0

    .line 30
    :cond_2
    if-nez v4, :cond_3

    if-eqz v5, :cond_4

    :cond_3
    move v0, v1

    :goto_2
    const-string v6, "Games APIs requires %s function."

    new-array v1, v1, [Ljava/lang/Object;

    const-string v7, "https://www.googleapis.com/auth/games_lite"

    aput-object v7, v1, v2

    invoke-static {v0, v6, v1}, Lcom/google/android/gms/common/internal/Preconditions;->checkState(ZLjava/lang/String;[Ljava/lang/Object;)V

    .line 31
    if-eqz v5, :cond_0

    if-eqz v4, :cond_0

    .line 32
    sget-object v0, Lcom/google/android/gms/games/Games;->SCOPE_GAMES_LITE:Lcom/google/android/gms/common/api/Scope;

    invoke-interface {v3, v0}, Ljava/util/Set;->remove(Ljava/lang/Object;)Z

    goto :goto_1

    :cond_4
    move v0, v2

    .line 30
    goto :goto_2
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;[BLjava/lang/String;Ljava/lang/String;)I
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMultiplayer$ReliableMessageSentCallback;",
            ">;[B",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ")I"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 523
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzam;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzam;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    .line 524
    invoke-interface {v0, v1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;[BLjava/lang/String;Ljava/lang/String;)I

    move-result v0

    .line 525
    return v0
.end method

.method public final zza([BLjava/lang/String;)I
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 536
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    const/4 v1, 0x0

    invoke-interface {v0, p1, p2, v1}, Lcom/google/android/gms/games/internal/zzbr;->zzb([BLjava/lang/String;[Ljava/lang/String;)I

    move-result v0

    return v0
.end method

.method public final zza([BLjava/lang/String;[Ljava/lang/String;)I
    .locals 1

    .prologue
    .line 529
    const-string v0, "Participant IDs must not be null"

    invoke-static {p3, v0}, Lcom/google/android/gms/common/internal/Preconditions;->checkNotNull(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 531
    :try_start_0
    const-string v0, "Participant IDs must not be null"

    invoke-static {p3, v0}, Lcom/google/android/gms/common/internal/Preconditions;->checkNotNull(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 532
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zzb([BLjava/lang/String;[Ljava/lang/String;)I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 535
    :goto_0
    return v0

    .line 534
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 535
    const/4 v0, -0x1

    goto :goto_0
.end method

.method public final zza(IIZ)Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 414
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zza(IIZ)Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zza(Lcom/google/android/gms/games/PlayerEntity;)Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 349
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/PlayerEntity;)Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zza(Lcom/google/android/gms/games/multiplayer/realtime/Room;I)Landroid/content/Intent;
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 357
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 358
    invoke-interface {p1}, Lcom/google/android/gms/games/multiplayer/realtime/Room;->freeze()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/google/android/gms/games/multiplayer/realtime/RoomEntity;

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/multiplayer/realtime/RoomEntity;I)Landroid/content/Intent;

    move-result-object v0

    .line 359
    return-object v0
.end method

.method public final zza(Ljava/lang/String;II)Landroid/content/Intent;
    .locals 1

    .prologue
    .line 155
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Ljava/lang/String;II)Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 159
    :goto_0
    return-object v0

    .line 157
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 158
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zza(Ljava/lang/String;ZZI)Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 566
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzbr;->zza(Ljava/lang/String;ZZI)Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zza(Z)Ljava/lang/String;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 89
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;

    if-eqz v0, :cond_0

    .line 90
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;

    invoke-virtual {v0}, Lcom/google/android/gms/games/PlayerEntity;->getPlayerId()Ljava/lang/String;

    move-result-object v0

    .line 91
    :goto_0
    return-object v0

    :cond_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcm()Ljava/lang/String;

    move-result-object v0

    goto :goto_0
.end method

.method final zza(Landroid/os/IBinder;Landroid/os/Bundle;)V
    .locals 1

    .prologue
    .line 672
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->isConnected()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 673
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Landroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 676
    :cond_0
    :goto_0
    return-void

    .line 675
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zza(Landroid/view/View;)V
    .locals 1

    .prologue
    .line 22
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/games/internal/zzbv;->zzb(Landroid/view/View;)V

    .line 23
    return-void
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/GamesMetadata$LoadGamesResult;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 367
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 368
    new-instance v1, Lcom/google/android/gms/games/internal/zzac;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzac;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 369
    invoke-interface {v0, v1}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 373
    :goto_0
    return-void

    .line 371
    :catch_0
    move-exception v0

    .line 372
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;I)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/Invitations$LoadInvitationsResult;",
            ">;I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 397
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzr;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzr;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;I)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 401
    :goto_0
    return-void

    .line 399
    :catch_0
    move-exception v0

    .line 400
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;IZZ)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/Players$LoadPlayersResult;",
            ">;IZZ)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 131
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzak;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzak;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 132
    invoke-interface {v0, v1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;IZZ)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 136
    :goto_0
    return-void

    .line 134
    :catch_0
    move-exception v0

    .line 135
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;I[I)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$LoadMatchesResult;",
            ">;I[I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 481
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzbb;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzbb;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 482
    invoke-interface {v0, v1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;I[I)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 486
    :goto_0
    return-void

    .line 484
    :catch_0
    move-exception v0

    .line 485
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Lcom/google/android/gms/games/leaderboard/LeaderboardScoreBuffer;II)V
    .locals 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$LoadScoresResult;",
            ">;",
            "Lcom/google/android/gms/games/leaderboard/LeaderboardScoreBuffer;",
            "II)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 193
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzt;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzt;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 194
    invoke-virtual {p2}, Lcom/google/android/gms/games/leaderboard/LeaderboardScoreBuffer;->zzdk()Lcom/google/android/gms/games/leaderboard/zza;

    move-result-object v2

    invoke-virtual {v2}, Lcom/google/android/gms/games/leaderboard/zza;->zzdj()Landroid/os/Bundle;

    move-result-object v2

    .line 195
    invoke-interface {v0, v1, v2, p3, p4}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Landroid/os/Bundle;II)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 199
    :goto_0
    return-void

    .line 197
    :catch_0
    move-exception v0

    .line 198
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatchConfig;)V
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$InitiateMatchResult;",
            ">;",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatchConfig;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 418
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzax;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzax;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 419
    invoke-virtual {p2}, Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatchConfig;->getVariant()I

    move-result v2

    .line 420
    invoke-virtual {p2}, Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatchConfig;->zzdq()I

    move-result v3

    .line 421
    invoke-virtual {p2}, Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatchConfig;->getInvitedPlayerIds()[Ljava/lang/String;

    move-result-object v4

    .line 422
    invoke-virtual {p2}, Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMatchConfig;->getAutoMatchCriteria()Landroid/os/Bundle;

    move-result-object v5

    .line 423
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;II[Ljava/lang/String;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 427
    :goto_0
    return-void

    .line 425
    :catch_0
    move-exception v0

    .line 426
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Lcom/google/android/gms/games/snapshot/Snapshot;Lcom/google/android/gms/games/snapshot/SnapshotMetadataChange;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/snapshot/Snapshots$CommitSnapshotResult;",
            ">;",
            "Lcom/google/android/gms/games/snapshot/Snapshot;",
            "Lcom/google/android/gms/games/snapshot/SnapshotMetadataChange;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 581
    invoke-interface {p2}, Lcom/google/android/gms/games/snapshot/Snapshot;->getSnapshotContents()Lcom/google/android/gms/games/snapshot/SnapshotContents;

    move-result-object v1

    .line 582
    invoke-interface {v1}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->isClosed()Z

    move-result v0

    if-nez v0, :cond_1

    const/4 v0, 0x1

    :goto_0
    const-string v2, "Snapshot already closed"

    invoke-static {v0, v2}, Lcom/google/android/gms/common/internal/Preconditions;->checkState(ZLjava/lang/Object;)V

    .line 583
    invoke-interface {p3}, Lcom/google/android/gms/games/snapshot/SnapshotMetadataChange;->zzds()Lcom/google/android/gms/common/data/BitmapTeleporter;

    move-result-object v0

    .line 584
    if-eqz v0, :cond_0

    .line 585
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getContext()Landroid/content/Context;

    move-result-object v2

    invoke-virtual {v2}, Landroid/content/Context;->getCacheDir()Ljava/io/File;

    move-result-object v2

    invoke-virtual {v0, v2}, Lcom/google/android/gms/common/data/BitmapTeleporter;->setTempDir(Ljava/io/File;)V

    .line 586
    :cond_0
    invoke-interface {v1}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->zzdr()Lcom/google/android/gms/drive/Contents;

    move-result-object v2

    .line 587
    invoke-interface {v1}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->close()V

    .line 588
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 590
    new-instance v1, Lcom/google/android/gms/games/internal/zzm;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzm;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 592
    invoke-interface {p2}, Lcom/google/android/gms/games/snapshot/Snapshot;->getMetadata()Lcom/google/android/gms/games/snapshot/SnapshotMetadata;

    move-result-object v3

    invoke-interface {v3}, Lcom/google/android/gms/games/snapshot/SnapshotMetadata;->getSnapshotId()Ljava/lang/String;

    move-result-object v3

    check-cast p3, Lcom/google/android/gms/games/snapshot/SnapshotMetadataChangeEntity;

    .line 593
    invoke-interface {v0, v1, v3, p3, v2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Lcom/google/android/gms/games/snapshot/SnapshotMetadataChangeEntity;Lcom/google/android/gms/drive/Contents;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 597
    :goto_1
    return-void

    .line 582
    :cond_1
    const/4 v0, 0x0

    goto :goto_0

    .line 595
    :catch_0
    move-exception v0

    .line 596
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/achievement/Achievements$UpdateAchievementResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 234
    if-nez p1, :cond_0

    const/4 v0, 0x0

    move-object v1, v0

    .line 235
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 236
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v2

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v3}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v3

    .line 237
    invoke-interface {v0, v1, p2, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Landroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 241
    :goto_1
    return-void

    .line 234
    :cond_0
    new-instance v0, Lcom/google/android/gms/games/internal/zzg$zzb;

    invoke-direct {v0, p1}, Lcom/google/android/gms/games/internal/zzg$zzb;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v1, v0

    goto :goto_0

    .line 239
    :catch_0
    move-exception v0

    .line 240
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;I)V
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/achievement/Achievements$UpdateAchievementResult;",
            ">;",
            "Ljava/lang/String;",
            "I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 269
    if-nez p1, :cond_0

    const/4 v1, 0x0

    .line 270
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 271
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v4

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 272
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v5

    move-object v2, p2

    move v3, p3

    .line 273
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;ILandroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 277
    :goto_1
    return-void

    .line 269
    :cond_0
    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzb;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzb;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    goto :goto_0

    .line 275
    :catch_0
    move-exception v0

    .line 276
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;IIIZ)V
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$LoadScoresResult;",
            ">;",
            "Ljava/lang/String;",
            "IIIZ)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 181
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzt;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzt;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v2, p2

    move v3, p3

    move v4, p4

    move v5, p5

    move v6, p6

    .line 182
    invoke-interface/range {v0 .. v6}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;IIIZ)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 186
    :goto_0
    return-void

    .line 184
    :catch_0
    move-exception v0

    .line 185
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;IZZ)V
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/Players$LoadPlayersResult;",
            ">;",
            "Ljava/lang/String;",
            "IZZ)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 137
    const-string v0, "played_with"

    invoke-virtual {p2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_1

    sget-object v0, Lcom/google/android/gms/games/PlayersClient;->zzdc:Ljava/lang/String;

    .line 138
    invoke-virtual {p2, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_1

    .line 139
    new-instance v1, Ljava/lang/IllegalArgumentException;

    const-string v2, "Invalid player collection: "

    invoke-static {p2}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v3

    if-eqz v3, :cond_0

    invoke-virtual {v2, v0}, Ljava/lang/String;->concat(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    :goto_0
    invoke-direct {v1, v0}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v1

    :cond_0
    new-instance v0, Ljava/lang/String;

    invoke-direct {v0, v2}, Ljava/lang/String;-><init>(Ljava/lang/String;)V

    goto :goto_0

    .line 140
    :cond_1
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzak;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzak;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v2, p2

    move v3, p3

    move v4, p4

    move v5, p5

    .line 141
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;IZZ)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 145
    :goto_1
    return-void

    .line 143
    :catch_0
    move-exception v0

    .line 144
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;JLjava/lang/String;)V
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$SubmitScoreResult;",
            ">;",
            "Ljava/lang/String;",
            "J",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 200
    if-nez p1, :cond_0

    const/4 v2, 0x0

    .line 203
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v1

    check-cast v1, Lcom/google/android/gms/games/internal/zzbr;

    move-object v3, p2

    move-wide v4, p3

    move-object v6, p5

    invoke-interface/range {v1 .. v6}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;JLjava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 207
    :goto_1
    return-void

    .line 201
    :cond_0
    new-instance v2, Lcom/google/android/gms/games/internal/zzaa;

    invoke-direct {v2, p1}, Lcom/google/android/gms/games/internal/zzaa;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    goto :goto_0

    .line 205
    :catch_0
    move-exception v0

    .line 206
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$LeaveMatchResult;",
            ">;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 462
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzaw;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzaw;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 463
    invoke-interface {v0, v1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 467
    :goto_0
    return-void

    .line 465
    :catch_0
    move-exception v0

    .line 466
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;Ljava/lang/String;II)V
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$LoadPlayerScoreResult;",
            ">;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "II)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 172
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 174
    new-instance v1, Lcom/google/android/gms/games/internal/zzx;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzx;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 175
    const/4 v2, 0x0

    move-object v3, p3

    move v4, p4

    move v5, p5

    .line 176
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Ljava/lang/String;II)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 180
    :goto_0
    return-void

    .line 178
    :catch_0
    move-exception v0

    .line 179
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;Ljava/lang/String;Lcom/google/android/gms/games/snapshot/SnapshotMetadataChange;Lcom/google/android/gms/games/snapshot/SnapshotContents;)V
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/snapshot/Snapshots$OpenSnapshotResult;",
            ">;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Lcom/google/android/gms/games/snapshot/SnapshotMetadataChange;",
            "Lcom/google/android/gms/games/snapshot/SnapshotContents;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 615
    invoke-interface {p5}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->isClosed()Z

    move-result v1

    if-nez v1, :cond_1

    const/4 v1, 0x1

    :goto_0
    const-string v2, "SnapshotContents already closed"

    invoke-static {v1, v2}, Lcom/google/android/gms/common/internal/Preconditions;->checkState(ZLjava/lang/Object;)V

    .line 616
    invoke-interface {p4}, Lcom/google/android/gms/games/snapshot/SnapshotMetadataChange;->zzds()Lcom/google/android/gms/common/data/BitmapTeleporter;

    move-result-object v1

    .line 617
    if-eqz v1, :cond_0

    .line 618
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getContext()Landroid/content/Context;

    move-result-object v2

    invoke-virtual {v2}, Landroid/content/Context;->getCacheDir()Ljava/io/File;

    move-result-object v2

    invoke-virtual {v1, v2}, Lcom/google/android/gms/common/data/BitmapTeleporter;->setTempDir(Ljava/io/File;)V

    .line 619
    :cond_0
    invoke-interface {p5}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->zzdr()Lcom/google/android/gms/drive/Contents;

    move-result-object v6

    .line 620
    invoke-interface {p5}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->close()V

    .line 621
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v1

    check-cast v1, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v2, Lcom/google/android/gms/games/internal/zzg$zzat;

    invoke-direct {v2, p1}, Lcom/google/android/gms/games/internal/zzg$zzat;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v0, p4

    check-cast v0, Lcom/google/android/gms/games/snapshot/SnapshotMetadataChangeEntity;

    move-object v5, v0

    move-object v3, p2

    move-object v4, p3

    .line 622
    invoke-interface/range {v1 .. v6}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Ljava/lang/String;Lcom/google/android/gms/games/snapshot/SnapshotMetadataChangeEntity;Lcom/google/android/gms/drive/Contents;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 626
    :goto_1
    return-void

    .line 615
    :cond_1
    const/4 v1, 0x0

    goto :goto_0

    .line 624
    :catch_0
    move-exception v1

    .line 625
    invoke-static {p1, v1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/Players$LoadPlayersResult;",
            ">;",
            "Ljava/lang/String;",
            "Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 125
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzak;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzak;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 126
    invoke-interface {v0, v1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 130
    :goto_0
    return-void

    .line 128
    :catch_0
    move-exception v0

    .line 129
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;ZI)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/snapshot/Snapshots$OpenSnapshotResult;",
            ">;",
            "Ljava/lang/String;",
            "ZI)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 575
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzat;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzat;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 576
    invoke-interface {v0, v1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;ZI)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 580
    :goto_0
    return-void

    .line 578
    :catch_0
    move-exception v0

    .line 579
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;[BLjava/lang/String;[Lcom/google/android/gms/games/multiplayer/ParticipantResult;)V
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$UpdateMatchResult;",
            ">;",
            "Ljava/lang/String;",
            "[B",
            "Ljava/lang/String;",
            "[",
            "Lcom/google/android/gms/games/multiplayer/ParticipantResult;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 444
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzay;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzay;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v2, p2

    move-object v3, p3

    move-object v4, p4

    move-object v5, p5

    .line 445
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;[BLjava/lang/String;[Lcom/google/android/gms/games/multiplayer/ParticipantResult;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 449
    :goto_0
    return-void

    .line 447
    :catch_0
    move-exception v0

    .line 448
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;[B[Lcom/google/android/gms/games/multiplayer/ParticipantResult;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$UpdateMatchResult;",
            ">;",
            "Ljava/lang/String;",
            "[B[",
            "Lcom/google/android/gms/games/multiplayer/ParticipantResult;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 450
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzay;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzay;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 451
    invoke-interface {v0, v1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;[B[Lcom/google/android/gms/games/multiplayer/ParticipantResult;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 455
    :goto_0
    return-void

    .line 453
    :catch_0
    move-exception v0

    .line 454
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/Players$LoadPlayersResult;",
            ">;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 146
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzak;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzak;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzc(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 150
    :goto_0
    return-void

    .line 148
    :catch_0
    move-exception v0

    .line 149
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final varargs zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z[Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/event/Events$LoadEventsResult;",
            ">;Z[",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 304
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgv:Lcom/google/android/gms/internal/games/zzef;

    invoke-virtual {v0}, Lcom/google/android/gms/internal/games/zzef;->flush()V

    .line 305
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzl;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzl;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 306
    invoke-interface {v0, v1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Z[Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 310
    :goto_0
    return-void

    .line 308
    :catch_0
    move-exception v0

    .line 309
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/OnInvitationReceivedListener;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 323
    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzo;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzo;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    .line 324
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    invoke-interface {v0, v1, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;J)V

    .line 325
    return-void
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;)V
    .locals 10
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomStatusUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMessageReceivedListener;",
            ">;",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 498
    new-instance v2, Lcom/google/android/gms/games/internal/zzg$zzap;

    invoke-direct {v2, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzg$zzap;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    .line 499
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v1

    check-cast v1, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzhb:Landroid/os/Binder;

    .line 500
    invoke-virtual {p4}, Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;->getVariant()I

    move-result v4

    .line 501
    invoke-virtual {p4}, Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;->getInvitedPlayerIds()[Ljava/lang/String;

    move-result-object v5

    .line 502
    invoke-virtual {p4}, Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;->getAutoMatchCriteria()Landroid/os/Bundle;

    move-result-object v6

    const/4 v7, 0x0

    iget-wide v8, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    .line 503
    invoke-interface/range {v1 .. v9}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Landroid/os/IBinder;I[Ljava/lang/String;Landroid/os/Bundle;ZJ)V

    .line 504
    return-void
.end method

.method public final zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateListener;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .prologue
    .line 518
    .line 519
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzap;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzap;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 522
    :goto_0
    return-void

    .line 521
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/games/snapshot/Snapshot;)V
    .locals 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 598
    invoke-interface {p1}, Lcom/google/android/gms/games/snapshot/Snapshot;->getSnapshotContents()Lcom/google/android/gms/games/snapshot/SnapshotContents;

    move-result-object v1

    .line 599
    invoke-interface {v1}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->isClosed()Z

    move-result v0

    if-nez v0, :cond_0

    const/4 v0, 0x1

    :goto_0
    const-string v2, "Snapshot already closed"

    invoke-static {v0, v2}, Lcom/google/android/gms/common/internal/Preconditions;->checkState(ZLjava/lang/Object;)V

    .line 600
    invoke-interface {v1}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->zzdr()Lcom/google/android/gms/drive/Contents;

    move-result-object v2

    .line 601
    invoke-interface {v1}, Lcom/google/android/gms/games/snapshot/SnapshotContents;->close()V

    .line 602
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, v2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/drive/Contents;)V

    .line 603
    return-void

    .line 599
    :cond_0
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/String;)V
    .locals 4
    .param p1    # Lcom/google/android/gms/tasks/TaskCompletionSource;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Ljava/lang/Void;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 226
    if-nez p1, :cond_0

    const/4 v0, 0x0

    move-object v1, v0

    .line 227
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 228
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v2

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v3}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v3

    .line 229
    invoke-interface {v0, v1, p2, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Landroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 233
    :goto_1
    return-void

    .line 226
    :cond_0
    new-instance v0, Lcom/google/android/gms/games/internal/zzg$zzd;

    invoke-direct {v0, p1}, Lcom/google/android/gms/games/internal/zzg$zzd;-><init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V

    move-object v1, v0

    goto :goto_0

    .line 231
    :catch_0
    move-exception v0

    .line 232
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/String;I)V
    .locals 6
    .param p1    # Lcom/google/android/gms/tasks/TaskCompletionSource;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Ljava/lang/Boolean;",
            ">;",
            "Ljava/lang/String;",
            "I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 258
    if-nez p1, :cond_0

    .line 259
    const/4 v1, 0x0

    .line 261
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 262
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v4

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 263
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v5

    move-object v2, p2

    move v3, p3

    .line 264
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;ILandroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 268
    :goto_1
    return-void

    .line 260
    :cond_0
    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zza;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zza;-><init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V

    goto :goto_0

    .line 266
    :catch_0
    move-exception v0

    .line 267
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/android/gms/games/AnnotatedData",
            "<",
            "Lcom/google/android/gms/games/achievement/AchievementBuffer;",
            ">;>;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 213
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzc;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzc;-><init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V

    .line 214
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 218
    :goto_0
    return-void

    .line 216
    :catch_0
    move-exception v0

    .line 217
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zza(Ljava/lang/String;I)V
    .locals 1

    .prologue
    .line 311
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgv:Lcom/google/android/gms/internal/games/zzef;

    invoke-virtual {v0, p1, p2}, Lcom/google/android/gms/internal/games/zzef;->zza(Ljava/lang/String;I)V

    .line 312
    return-void
.end method

.method public final zza(Ljava/lang/String;Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/Games$GetServerAuthCodeResult;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 80
    const-string v0, "Please provide a valid serverClientId"

    invoke-static {p1, v0}, Lcom/google/android/gms/common/internal/Preconditions;->checkNotEmpty(Ljava/lang/String;Ljava/lang/Object;)Ljava/lang/String;

    .line 81
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 83
    new-instance v1, Lcom/google/android/gms/games/internal/zzy;

    invoke-direct {v1, p2}, Lcom/google/android/gms/games/internal/zzy;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 84
    invoke-interface {v0, p1, v1}, Lcom/google/android/gms/games/internal/zzbr;->zza(Ljava/lang/String;Lcom/google/android/gms/games/internal/zzbn;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 88
    :goto_0
    return-void

    .line 86
    :catch_0
    move-exception v0

    .line 87
    invoke-static {p2, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/ListenerHolder;[BLjava/lang/String;Ljava/lang/String;)I
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMultiplayer$ReliableMessageSentCallback;",
            ">;[B",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ")I"
        }
    .end annotation

    .prologue
    .line 526
    :try_start_0
    invoke-virtual {p0, p1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;[BLjava/lang/String;Ljava/lang/String;)I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 528
    :goto_0
    return v0

    .line 527
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 528
    const/4 v0, -0x1

    goto :goto_0
.end method

.method public final zzb([BLjava/lang/String;)I
    .locals 1

    .prologue
    .line 537
    :try_start_0
    invoke-virtual {p0, p1, p2}, Lcom/google/android/gms/games/internal/zzg;->zza([BLjava/lang/String;)I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 539
    :goto_0
    return v0

    .line 538
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 539
    const/4 v0, -0x1

    goto :goto_0
.end method

.method public final zzb(IIZ)Landroid/content/Intent;
    .locals 1

    .prologue
    .line 415
    :try_start_0
    invoke-virtual {p0, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzg;->zza(IIZ)Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 417
    :goto_0
    return-object v0

    .line 416
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 417
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/games/PlayerEntity;)Landroid/content/Intent;
    .locals 1

    .prologue
    .line 350
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/games/PlayerEntity;)Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 352
    :goto_0
    return-object v0

    .line 351
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 352
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/games/multiplayer/realtime/Room;I)Landroid/content/Intent;
    .locals 1

    .prologue
    .line 360
    :try_start_0
    invoke-virtual {p0, p1, p2}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/games/multiplayer/realtime/Room;I)Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 362
    :goto_0
    return-object v0

    .line 361
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 362
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzb(Ljava/lang/String;ZZI)Landroid/content/Intent;
    .locals 1

    .prologue
    .line 567
    :try_start_0
    invoke-virtual {p0, p1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzg;->zza(Ljava/lang/String;ZZI)Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 569
    :goto_0
    return-object v0

    .line 568
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 569
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzb(Z)Ljava/lang/String;
    .locals 1

    .prologue
    .line 92
    const/4 v0, 0x1

    :try_start_0
    invoke-virtual {p0, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Z)Ljava/lang/String;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 94
    :goto_0
    return-object v0

    .line 93
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 94
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/common/api/Status;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 381
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgv:Lcom/google/android/gms/internal/games/zzef;

    invoke-virtual {v0}, Lcom/google/android/gms/internal/games/zzef;->flush()V

    .line 382
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 383
    new-instance v1, Lcom/google/android/gms/games/internal/zzi;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzi;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 384
    invoke-interface {v0, v1}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 388
    :goto_0
    return-void

    .line 386
    :catch_0
    move-exception v0

    .line 387
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;I)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/video/Videos$CaptureAvailableResult;",
            ">;I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 645
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 646
    new-instance v1, Lcom/google/android/gms/games/internal/zzq;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzq;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 647
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;I)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 651
    :goto_0
    return-void

    .line 649
    :catch_0
    move-exception v0

    .line 650
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/achievement/Achievements$UpdateAchievementResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 250
    if-nez p1, :cond_0

    const/4 v0, 0x0

    move-object v1, v0

    .line 251
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 252
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v2

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v3}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v3

    .line 253
    invoke-interface {v0, v1, p2, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Landroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 257
    :goto_1
    return-void

    .line 250
    :cond_0
    new-instance v0, Lcom/google/android/gms/games/internal/zzg$zzb;

    invoke-direct {v0, p1}, Lcom/google/android/gms/games/internal/zzg$zzb;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v1, v0

    goto :goto_0

    .line 255
    :catch_0
    move-exception v0

    .line 256
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;I)V
    .locals 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/achievement/Achievements$UpdateAchievementResult;",
            ">;",
            "Ljava/lang/String;",
            "I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 289
    if-nez p1, :cond_0

    const/4 v1, 0x0

    .line 290
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 291
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v4

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 292
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v5

    move-object v2, p2

    move v3, p3

    .line 293
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;ILandroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 297
    :goto_1
    return-void

    .line 289
    :cond_0
    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzb;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzb;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    goto :goto_0

    .line 295
    :catch_0
    move-exception v0

    .line 296
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;IIIZ)V
    .locals 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$LoadScoresResult;",
            ">;",
            "Ljava/lang/String;",
            "IIIZ)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 187
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzt;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzt;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    move-object v2, p2

    move v3, p3

    move v4, p4

    move v5, p5

    move v6, p6

    .line 188
    invoke-interface/range {v0 .. v6}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;IIIZ)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 192
    :goto_0
    return-void

    .line 190
    :catch_0
    move-exception v0

    .line 191
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$LeaderboardMetadataResult;",
            ">;",
            "Ljava/lang/String;",
            "Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 166
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzs;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzs;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 167
    invoke-interface {v0, v1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 171
    :goto_0
    return-void

    .line 169
    :catch_0
    move-exception v0

    .line 170
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/leaderboard/Leaderboards$LeaderboardMetadataResult;",
            ">;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 160
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzs;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzs;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 161
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 165
    :goto_0
    return-void

    .line 163
    :catch_0
    move-exception v0

    .line 164
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/OnInvitationReceivedListener;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 326
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 329
    :goto_0
    return-void

    .line 328
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomStatusUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMessageReceivedListener;",
            ">;",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;",
            ")V"
        }
    .end annotation

    .prologue
    .line 505
    :try_start_0
    invoke-virtual {p0, p1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 508
    :goto_0
    return-void

    .line 507
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/games/snapshot/Snapshot;)V
    .locals 1

    .prologue
    .line 604
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/games/snapshot/Snapshot;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 607
    :goto_0
    return-void

    .line 606
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzb(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/String;)V
    .locals 4
    .param p1    # Lcom/google/android/gms/tasks/TaskCompletionSource;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Ljava/lang/Void;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 242
    if-nez p1, :cond_0

    const/4 v0, 0x0

    move-object v1, v0

    .line 243
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 244
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v2

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v3}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v3

    .line 245
    invoke-interface {v0, v1, p2, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;Landroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 249
    :goto_1
    return-void

    .line 242
    :cond_0
    new-instance v0, Lcom/google/android/gms/games/internal/zzg$zzd;

    invoke-direct {v0, p1}, Lcom/google/android/gms/games/internal/zzg$zzd;-><init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V

    move-object v1, v0

    goto :goto_0

    .line 247
    :catch_0
    move-exception v0

    .line 248
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zzb(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/String;I)V
    .locals 6
    .param p1    # Lcom/google/android/gms/tasks/TaskCompletionSource;
        .annotation build Landroidx/annotation/Nullable;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Ljava/lang/Boolean;",
            ">;",
            "Ljava/lang/String;",
            "I)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 278
    if-nez p1, :cond_0

    .line 279
    const/4 v1, 0x0

    .line 281
    :goto_0
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 282
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcr()Landroid/os/IBinder;

    move-result-object v4

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    .line 283
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbv;->zzcq()Landroid/os/Bundle;

    move-result-object v5

    move-object v2, p2

    move v3, p3

    .line 284
    invoke-interface/range {v0 .. v5}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;ILandroid/os/IBinder;Landroid/os/Bundle;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 288
    :goto_1
    return-void

    .line 280
    :cond_0
    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zza;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zza;-><init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V

    goto :goto_0

    .line 286
    :catch_0
    move-exception v0

    .line 287
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V

    goto :goto_1
.end method

.method public final zzb(Lcom/google/android/gms/tasks/TaskCompletionSource;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/tasks/TaskCompletionSource",
            "<",
            "Lcom/google/android/gms/games/AnnotatedData",
            "<",
            "Lcom/google/android/gms/games/stats/PlayerStats;",
            ">;>;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 546
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzal;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzal;-><init>(Lcom/google/android/gms/tasks/TaskCompletionSource;)V

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzf(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 550
    :goto_0
    return-void

    .line 548
    :catch_0
    move-exception v0

    .line 549
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/tasks/TaskCompletionSource;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzb(Ljava/lang/String;I)V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 402
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Ljava/lang/String;I)V

    .line 403
    return-void
.end method

.method public final zzbb()Landroid/os/Bundle;
    .locals 2
    .annotation build Landroidx/annotation/Nullable;
    .end annotation

    .prologue
    .line 59
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getConnectionHint()Landroid/os/Bundle;

    move-result-object v0

    .line 60
    if-nez v0, :cond_0

    .line 61
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzhf:Landroid/os/Bundle;

    .line 62
    :cond_0
    const/4 v1, 0x0

    iput-object v1, p0, Lcom/google/android/gms/games/internal/zzg;->zzhf:Landroid/os/Bundle;

    .line 63
    return-object v0
.end method

.method public final zzbc()Ljava/lang/String;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 76
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbc()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public final zzbd()Ljava/lang/String;
    .locals 1

    .prologue
    .line 77
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbc()Ljava/lang/String;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 79
    :goto_0
    return-object v0

    .line 78
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 79
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbe()Lcom/google/android/gms/games/Player;
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 95
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->checkConnected()V

    .line 96
    monitor-enter p0

    .line 97
    :try_start_0
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;

    if-nez v0, :cond_1

    .line 98
    new-instance v1, Lcom/google/android/gms/games/PlayerBuffer;

    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcn()Lcom/google/android/gms/common/data/DataHolder;

    move-result-object v0

    invoke-direct {v1, v0}, Lcom/google/android/gms/games/PlayerBuffer;-><init>(Lcom/google/android/gms/common/data/DataHolder;)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_1

    .line 99
    :try_start_1
    invoke-virtual {v1}, Lcom/google/android/gms/games/PlayerBuffer;->getCount()I

    move-result v0

    if-lez v0, :cond_0

    .line 100
    const/4 v0, 0x0

    invoke-virtual {v1, v0}, Lcom/google/android/gms/games/PlayerBuffer;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/Player;

    invoke-interface {v0}, Lcom/google/android/gms/games/Player;->freeze()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/PlayerEntity;

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 101
    :cond_0
    :try_start_2
    invoke-virtual {v1}, Lcom/google/android/gms/games/PlayerBuffer;->release()V

    .line 105
    :cond_1
    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    .line 106
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgx:Lcom/google/android/gms/games/PlayerEntity;

    return-object v0

    .line 103
    :catchall_0
    move-exception v0

    :try_start_3
    invoke-virtual {v1}, Lcom/google/android/gms/games/PlayerBuffer;->release()V

    .line 104
    throw v0

    .line 105
    :catchall_1
    move-exception v0

    monitor-exit p0
    :try_end_3
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    throw v0
.end method

.method public final zzbf()Lcom/google/android/gms/games/Player;
    .locals 1

    .prologue
    .line 107
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbe()Lcom/google/android/gms/games/Player;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 109
    :goto_0
    return-object v0

    .line 108
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 109
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbg()Lcom/google/android/gms/games/Game;
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 110
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->checkConnected()V

    .line 111
    monitor-enter p0

    .line 112
    :try_start_0
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgy:Lcom/google/android/gms/games/GameEntity;

    if-nez v0, :cond_1

    .line 113
    new-instance v1, Lcom/google/android/gms/games/GameBuffer;

    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzco()Lcom/google/android/gms/common/data/DataHolder;

    move-result-object v0

    invoke-direct {v1, v0}, Lcom/google/android/gms/games/GameBuffer;-><init>(Lcom/google/android/gms/common/data/DataHolder;)V
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_1

    .line 114
    :try_start_1
    invoke-virtual {v1}, Lcom/google/android/gms/games/GameBuffer;->getCount()I

    move-result v0

    if-lez v0, :cond_0

    .line 115
    const/4 v0, 0x0

    invoke-virtual {v1, v0}, Lcom/google/android/gms/games/GameBuffer;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/Game;

    invoke-interface {v0}, Lcom/google/android/gms/games/Game;->freeze()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/GameEntity;

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgy:Lcom/google/android/gms/games/GameEntity;
    :try_end_1
    .catchall {:try_start_1 .. :try_end_1} :catchall_0

    .line 116
    :cond_0
    :try_start_2
    invoke-virtual {v1}, Lcom/google/android/gms/games/GameBuffer;->release()V

    .line 120
    :cond_1
    monitor-exit p0
    :try_end_2
    .catchall {:try_start_2 .. :try_end_2} :catchall_1

    .line 121
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgy:Lcom/google/android/gms/games/GameEntity;

    return-object v0

    .line 118
    :catchall_0
    move-exception v0

    :try_start_3
    invoke-virtual {v1}, Lcom/google/android/gms/games/GameBuffer;->release()V

    .line 119
    throw v0

    .line 120
    :catchall_1
    move-exception v0

    monitor-exit p0
    :try_end_3
    .catchall {:try_start_3 .. :try_end_3} :catchall_1

    throw v0
.end method

.method public final zzbh()Lcom/google/android/gms/games/Game;
    .locals 1

    .prologue
    .line 122
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbg()Lcom/google/android/gms/games/Game;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 124
    :goto_0
    return-object v0

    .line 123
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 124
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbi()Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 151
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbi()Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zzbj()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 152
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbi()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 154
    :goto_0
    return-object v0

    .line 153
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 154
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbk()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 208
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbk()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 212
    :goto_0
    return-object v0

    .line 210
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 211
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbl()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 313
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbl()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 317
    :goto_0
    return-object v0

    .line 315
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 316
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbm()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 318
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbm()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 322
    :goto_0
    return-object v0

    .line 320
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 321
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbn()V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 330
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    invoke-interface {v0, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzb(J)V

    .line 331
    return-void
.end method

.method public final zzbo()V
    .locals 1

    .prologue
    .line 332
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbn()V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 335
    :goto_0
    return-void

    .line 334
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzbp()V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 343
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    invoke-interface {v0, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzc(J)V

    .line 344
    return-void
.end method

.method public final zzbq()V
    .locals 1

    .prologue
    .line 345
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbp()V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 348
    :goto_0
    return-void

    .line 347
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzbr()Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 353
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbr()Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zzbs()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 354
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbr()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 356
    :goto_0
    return-object v0

    .line 355
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 356
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbt()Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 363
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbt()Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zzbu()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 364
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbt()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 366
    :goto_0
    return-object v0

    .line 365
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 366
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbv()I
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 389
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbv()I

    move-result v0

    return v0
.end method

.method public final zzbw()I
    .locals 1

    .prologue
    .line 390
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbv()I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 392
    :goto_0
    return v0

    .line 391
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 392
    const/16 v0, 0x1110

    goto :goto_0
.end method

.method public final zzbx()Ljava/lang/String;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 393
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbx()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public final zzby()Ljava/lang/String;
    .locals 1

    .prologue
    .line 394
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbx()Ljava/lang/String;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 396
    :goto_0
    return-object v0

    .line 395
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 396
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzbz()I
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 440
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzbz()I

    move-result v0

    return v0
.end method

.method public final zzc(IIZ)Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 494
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzbr;->zzc(IIZ)Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zzc(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/video/Videos$CaptureCapabilitiesResult;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 627
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 628
    new-instance v1, Lcom/google/android/gms/games/internal/zzo;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzo;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 629
    invoke-interface {v0, v1}, Lcom/google/android/gms/games/internal/zzbr;->zzc(Lcom/google/android/gms/games/internal/zzbn;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 633
    :goto_0
    return-void

    .line 631
    :catch_0
    move-exception v0

    .line 632
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzc(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$InitiateMatchResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 428
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzax;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzax;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 429
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 433
    :goto_0
    return-void

    .line 431
    :catch_0
    move-exception v0

    .line 432
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzc(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/achievement/Achievements$LoadAchievementsResult;",
            ">;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 219
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 220
    new-instance v1, Lcom/google/android/gms/games/internal/zzz;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzz;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 221
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 225
    :goto_0
    return-void

    .line 223
    :catch_0
    move-exception v0

    .line 224
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzc(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/OnTurnBasedMatchUpdateReceivedListener;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 336
    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzai;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzai;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    .line 337
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    invoke-interface {v0, v1, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzb(Lcom/google/android/gms/games/internal/zzbn;J)V

    .line 338
    return-void
.end method

.method public final zzc(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;)V
    .locals 8
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomStatusUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMessageReceivedListener;",
            ">;",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 509
    new-instance v2, Lcom/google/android/gms/games/internal/zzg$zzap;

    invoke-direct {v2, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzg$zzap;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    .line 510
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v1

    check-cast v1, Lcom/google/android/gms/games/internal/zzbr;

    iget-object v3, p0, Lcom/google/android/gms/games/internal/zzg;->zzhb:Landroid/os/Binder;

    .line 511
    invoke-virtual {p4}, Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;->getInvitationId()Ljava/lang/String;

    move-result-object v4

    const/4 v5, 0x0

    iget-wide v6, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    .line 512
    invoke-interface/range {v1 .. v7}, Lcom/google/android/gms/games/internal/zzbr;->zza(Lcom/google/android/gms/games/internal/zzbn;Landroid/os/IBinder;Ljava/lang/String;ZJ)V

    .line 513
    return-void
.end method

.method public final zzc(Ljava/lang/String;)V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 475
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1}, Lcom/google/android/gms/games/internal/zzbr;->zze(Ljava/lang/String;)V

    .line 476
    return-void
.end method

.method public final zzc(Ljava/lang/String;I)V
    .locals 1

    .prologue
    .line 404
    :try_start_0
    invoke-virtual {p0, p1, p2}, Lcom/google/android/gms/games/internal/zzg;->zzb(Ljava/lang/String;I)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 407
    :goto_0
    return-void

    .line 406
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzca()I
    .locals 1

    .prologue
    .line 441
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzbz()I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 443
    :goto_0
    return v0

    .line 442
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 443
    const/4 v0, -0x1

    goto :goto_0
.end method

.method public final zzcb()I
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 558
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcb()I

    move-result v0

    return v0
.end method

.method public final zzcc()I
    .locals 1

    .prologue
    .line 559
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzcb()I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 561
    :goto_0
    return v0

    .line 560
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 561
    const/4 v0, -0x1

    goto :goto_0
.end method

.method public final zzcd()I
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 562
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcd()I

    move-result v0

    return v0
.end method

.method public final zzce()I
    .locals 1

    .prologue
    .line 563
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzcd()I
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 565
    :goto_0
    return v0

    .line 564
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 565
    const/4 v0, -0x1

    goto :goto_0
.end method

.method public final zzcf()Landroid/content/Intent;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 634
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcp()Landroid/content/Intent;

    move-result-object v0

    return-object v0
.end method

.method public final zzcg()Landroid/content/Intent;
    .locals 1

    .prologue
    .line 635
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzcf()Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 637
    :goto_0
    return-object v0

    .line 636
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 637
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzch()Z
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 652
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzch()Z

    move-result v0

    return v0
.end method

.method public final zzci()Z
    .locals 1

    .prologue
    .line 653
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzch()Z
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result v0

    .line 655
    :goto_0
    return v0

    .line 654
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 655
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzcj()V
    .locals 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 666
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    invoke-interface {v0, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzd(J)V

    .line 667
    return-void
.end method

.method public final zzck()V
    .locals 1

    .prologue
    .line 668
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->zzcj()V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 671
    :goto_0
    return-void

    .line 670
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method final zzcl()V
    .locals 1

    .prologue
    .line 677
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->isConnected()Z

    move-result v0

    if-eqz v0, :cond_0

    .line 678
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0}, Lcom/google/android/gms/games/internal/zzbr;->zzcl()V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 681
    :cond_0
    :goto_0
    return-void

    .line 680
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzd(IIZ)Landroid/content/Intent;
    .locals 1

    .prologue
    .line 495
    :try_start_0
    invoke-virtual {p0, p1, p2, p3}, Lcom/google/android/gms/games/internal/zzg;->zzc(IIZ)Landroid/content/Intent;
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    move-result-object v0

    .line 497
    :goto_0
    return-object v0

    .line 496
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    .line 497
    const/4 v0, 0x0

    goto :goto_0
.end method

.method public final zzd(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/video/Videos$CaptureStateResult;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 638
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 639
    new-instance v1, Lcom/google/android/gms/games/internal/zzn;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzn;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 640
    invoke-interface {v0, v1}, Lcom/google/android/gms/games/internal/zzbr;->zzd(Lcom/google/android/gms/games/internal/zzbn;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 644
    :goto_0
    return-void

    .line 642
    :catch_0
    move-exception v0

    .line 643
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzd(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$InitiateMatchResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 434
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzax;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzax;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 435
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzc(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 439
    :goto_0
    return-void

    .line 437
    :catch_0
    move-exception v0

    .line 438
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzd(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/event/Events$LoadEventsResult;",
            ">;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 298
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgv:Lcom/google/android/gms/internal/games/zzef;

    invoke-virtual {v0}, Lcom/google/android/gms/internal/games/zzef;->flush()V

    .line 299
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzl;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzl;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zze(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 303
    :goto_0
    return-void

    .line 301
    :catch_0
    move-exception v0

    .line 302
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzd(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/OnTurnBasedMatchUpdateReceivedListener;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 339
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zzc(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 342
    :goto_0
    return-void

    .line 341
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzd(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomStatusUpdateListener;",
            ">;",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<+",
            "Lcom/google/android/gms/games/multiplayer/realtime/RealTimeMessageReceivedListener;",
            ">;",
            "Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;",
            ")V"
        }
    .end annotation

    .prologue
    .line 514
    :try_start_0
    invoke-virtual {p0, p1, p2, p3, p4}, Lcom/google/android/gms/games/internal/zzg;->zzc(Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/common/api/internal/ListenerHolder;Lcom/google/android/gms/games/multiplayer/realtime/RoomConfig;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 517
    :goto_0
    return-void

    .line 516
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzd(Ljava/lang/String;)V
    .locals 1

    .prologue
    .line 477
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zzc(Ljava/lang/String;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 480
    :goto_0
    return-void

    .line 479
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzd(Ljava/lang/String;I)V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 408
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzd(Ljava/lang/String;I)V

    .line 409
    return-void
.end method

.method public final zze(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$LeaveMatchResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 456
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzaw;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzaw;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 457
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zze(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 461
    :goto_0
    return-void

    .line 459
    :catch_0
    move-exception v0

    .line 460
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zze(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/stats/Stats$LoadPlayerStatsResult;",
            ">;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 551
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 552
    new-instance v1, Lcom/google/android/gms/games/internal/zzj;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzj;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 553
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzf(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 557
    :goto_0
    return-void

    .line 555
    :catch_0
    move-exception v0

    .line 556
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zze(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    .locals 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/video/Videos$CaptureOverlayStateListener;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 656
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 658
    new-instance v1, Lcom/google/android/gms/games/internal/zzs;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzs;-><init>(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V

    .line 659
    iget-wide v2, p0, Lcom/google/android/gms/games/internal/zzg;->zzhc:J

    .line 660
    invoke-interface {v0, v1, v2, v3}, Lcom/google/android/gms/games/internal/zzbr;->zzc(Lcom/google/android/gms/games/internal/zzbn;J)V

    .line 661
    return-void
.end method

.method public final zze(Ljava/lang/String;I)V
    .locals 1

    .prologue
    .line 410
    :try_start_0
    invoke-virtual {p0, p1, p2}, Lcom/google/android/gms/games/internal/zzg;->zzd(Ljava/lang/String;I)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 413
    :goto_0
    return-void

    .line 412
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzf(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$CancelMatchResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 468
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 469
    new-instance v1, Lcom/google/android/gms/games/internal/zzh;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzh;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 470
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzd(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 474
    :goto_0
    return-void

    .line 472
    :catch_0
    move-exception v0

    .line 473
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzf(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/snapshot/Snapshots$LoadSnapshotsResult;",
            ">;Z)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 570
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    new-instance v1, Lcom/google/android/gms/games/internal/zzg$zzas;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzg$zzas;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzd(Lcom/google/android/gms/games/internal/zzbn;Z)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 574
    :goto_0
    return-void

    .line 572
    :catch_0
    move-exception v0

    .line 573
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzf(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    .locals 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/ListenerHolder",
            "<",
            "Lcom/google/android/gms/games/video/Videos$CaptureOverlayStateListener;",
            ">;)V"
        }
    .end annotation

    .prologue
    .line 662
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zze(Lcom/google/android/gms/common/api/internal/ListenerHolder;)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 665
    :goto_0
    return-void

    .line 664
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method

.method public final zzg(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/multiplayer/turnbased/TurnBasedMultiplayer$LoadMatchResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 487
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 488
    new-instance v1, Lcom/google/android/gms/games/internal/zzk;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzk;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 489
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzf(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 493
    :goto_0
    return-void

    .line 491
    :catch_0
    move-exception v0

    .line 492
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzh(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/String;)V
    .locals 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder",
            "<",
            "Lcom/google/android/gms/games/snapshot/Snapshots$DeleteSnapshotResult;",
            ">;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 608
    :try_start_0
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    .line 609
    new-instance v1, Lcom/google/android/gms/games/internal/zzl;

    invoke-direct {v1, p1}, Lcom/google/android/gms/games/internal/zzl;-><init>(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;)V

    .line 610
    invoke-interface {v0, v1, p2}, Lcom/google/android/gms/games/internal/zzbr;->zzg(Lcom/google/android/gms/games/internal/zzbn;Ljava/lang/String;)V
    :try_end_0
    .catch Ljava/lang/SecurityException; {:try_start_0 .. :try_end_0} :catch_0

    .line 614
    :goto_0
    return-void

    .line 612
    :catch_0
    move-exception v0

    .line 613
    invoke-static {p1, v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Lcom/google/android/gms/common/api/internal/BaseImplementation$ResultHolder;Ljava/lang/SecurityException;)V

    goto :goto_0
.end method

.method public final zzm(I)V
    .locals 1

    .prologue
    .line 20
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzg;->zzgz:Lcom/google/android/gms/games/internal/zzbv;

    invoke-virtual {v0, p1}, Lcom/google/android/gms/games/internal/zzbv;->setGravity(I)V

    .line 21
    return-void
.end method

.method public final zzn(I)V
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 540
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzg;->getService()Landroid/os/IInterface;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/games/internal/zzbr;

    invoke-interface {v0, p1}, Lcom/google/android/gms/games/internal/zzbr;->zzn(I)V

    .line 541
    return-void
.end method

.method public final zzo(I)V
    .locals 1

    .prologue
    .line 542
    :try_start_0
    invoke-virtual {p0, p1}, Lcom/google/android/gms/games/internal/zzg;->zzn(I)V
    :try_end_0
    .catch Landroid/os/RemoteException; {:try_start_0 .. :try_end_0} :catch_0

    .line 545
    :goto_0
    return-void

    .line 544
    :catch_0
    move-exception v0

    invoke-static {v0}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/RemoteException;)V

    goto :goto_0
.end method
