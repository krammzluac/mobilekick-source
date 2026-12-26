.class public final Lcom/google/android/gms/internal/drive/zzez;
.super Lcom/google/android/gms/internal/drive/zzkk;

# interfaces
.implements Lcom/google/android/gms/internal/drive/zzls;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/android/gms/internal/drive/zzez$zza;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/android/gms/internal/drive/zzkk",
        "<",
        "Lcom/google/android/gms/internal/drive/zzez;",
        "Lcom/google/android/gms/internal/drive/zzez$zza;",
        ">;",
        "Lcom/google/android/gms/internal/drive/zzls;"
    }
.end annotation


# static fields
.field private static final zzhj:Lcom/google/android/gms/internal/drive/zzez;

.field private static volatile zzhk:Lcom/google/android/gms/internal/drive/zzmb;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/internal/drive/zzmb",
            "<",
            "Lcom/google/android/gms/internal/drive/zzez;",
            ">;"
        }
    .end annotation
.end field


# instance fields
.field private zzhd:I

.field private zzhe:I

.field private zzhf:J

.field private zzhg:J

.field private zzhh:J

.field private zzhi:B


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 46
    new-instance v0, Lcom/google/android/gms/internal/drive/zzez;

    invoke-direct {v0}, Lcom/google/android/gms/internal/drive/zzez;-><init>()V

    sput-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    .line 47
    const-class v0, Lcom/google/android/gms/internal/drive/zzez;

    sget-object v1, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    invoke-static {v0, v1}, Lcom/google/android/gms/internal/drive/zzkk;->zza(Ljava/lang/Class;Lcom/google/android/gms/internal/drive/zzkk;)V

    .line 48
    return-void
.end method

.method private constructor <init>()V
    .locals 4

    .prologue
    const-wide/16 v2, -0x1

    .line 1
    invoke-direct {p0}, Lcom/google/android/gms/internal/drive/zzkk;-><init>()V

    .line 2
    const/4 v0, 0x2

    iput-byte v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhi:B

    .line 3
    const/4 v0, 0x1

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhe:I

    .line 4
    iput-wide v2, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhf:J

    .line 5
    iput-wide v2, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhg:J

    .line 6
    iput-wide v2, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhh:J

    .line 7
    return-void
.end method

.method private final setSequenceNumber(J)V
    .locals 1

    .prologue
    .line 11
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    .line 12
    iput-wide p1, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhf:J

    .line 13
    return-void
.end method

.method private final zza(J)V
    .locals 1

    .prologue
    .line 14
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    .line 15
    iput-wide p1, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhg:J

    .line 16
    return-void
.end method

.method static synthetic zza(Lcom/google/android/gms/internal/drive/zzez;I)V
    .locals 1

    .prologue
    .line 42
    const/4 v0, 0x1

    invoke-direct {p0, v0}, Lcom/google/android/gms/internal/drive/zzez;->zzj(I)V

    return-void
.end method

.method static synthetic zza(Lcom/google/android/gms/internal/drive/zzez;J)V
    .locals 1

    .prologue
    .line 43
    invoke-direct {p0, p1, p2}, Lcom/google/android/gms/internal/drive/zzez;->setSequenceNumber(J)V

    return-void
.end method

.method public static zzaj()Lcom/google/android/gms/internal/drive/zzez$zza;
    .locals 1

    .prologue
    .line 20
    sget-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    invoke-virtual {v0}, Lcom/google/android/gms/internal/drive/zzkk;->zzcw()Lcom/google/android/gms/internal/drive/zzkk$zza;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/internal/drive/zzez$zza;

    return-object v0
.end method

.method static synthetic zzak()Lcom/google/android/gms/internal/drive/zzez;
    .locals 1

    .prologue
    .line 41
    sget-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    return-object v0
.end method

.method private final zzb(J)V
    .locals 1

    .prologue
    .line 17
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    or-int/lit8 v0, v0, 0x8

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    .line 18
    iput-wide p1, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhh:J

    .line 19
    return-void
.end method

.method static synthetic zzb(Lcom/google/android/gms/internal/drive/zzez;J)V
    .locals 1

    .prologue
    .line 44
    invoke-direct {p0, p1, p2}, Lcom/google/android/gms/internal/drive/zzez;->zza(J)V

    return-void
.end method

.method static synthetic zzc(Lcom/google/android/gms/internal/drive/zzez;J)V
    .locals 1

    .prologue
    .line 45
    invoke-direct {p0, p1, p2}, Lcom/google/android/gms/internal/drive/zzez;->zzb(J)V

    return-void
.end method

.method private final zzj(I)V
    .locals 1

    .prologue
    .line 8
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhd:I

    .line 9
    iput p1, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhe:I

    .line 10
    return-void
.end method


# virtual methods
.method protected final zza(ILjava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    .locals 5

    .prologue
    const/4 v2, 0x0

    const/4 v1, 0x1

    const/4 v0, 0x0

    .line 21
    sget-object v3, Lcom/google/android/gms/internal/drive/zzfa;->zzhl:[I

    add-int/lit8 v4, p1, -0x1

    aget v3, v3, v4

    packed-switch v3, :pswitch_data_0

    .line 40
    new-instance v0, Ljava/lang/UnsupportedOperationException;

    invoke-direct {v0}, Ljava/lang/UnsupportedOperationException;-><init>()V

    throw v0

    .line 22
    :pswitch_0
    new-instance v0, Lcom/google/android/gms/internal/drive/zzez;

    invoke-direct {v0}, Lcom/google/android/gms/internal/drive/zzez;-><init>()V

    .line 39
    :cond_0
    :goto_0
    return-object v0

    .line 23
    :pswitch_1
    new-instance v0, Lcom/google/android/gms/internal/drive/zzez$zza;

    invoke-direct {v0, v2}, Lcom/google/android/gms/internal/drive/zzez$zza;-><init>(Lcom/google/android/gms/internal/drive/zzfa;)V

    goto :goto_0

    .line 24
    :pswitch_2
    const/4 v2, 0x5

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "zzhd"

    aput-object v3, v2, v0

    const-string v0, "zzhe"

    aput-object v0, v2, v1

    const/4 v0, 0x2

    const-string v1, "zzhf"

    aput-object v1, v2, v0

    const/4 v0, 0x3

    const-string v1, "zzhg"

    aput-object v1, v2, v0

    const/4 v0, 0x4

    const-string v1, "zzhh"

    aput-object v1, v2, v0

    .line 25
    const-string v0, "\u0001\u0004\u0000\u0001\u0001\u0004\u0004\u0000\u0000\u0004\u0001\u0504\u0000\u0002\u0510\u0001\u0003\u0510\u0002\u0004\u0510\u0003"

    .line 26
    sget-object v1, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    invoke-static {v1, v0, v2}, Lcom/google/android/gms/internal/drive/zzez;->zza(Lcom/google/android/gms/internal/drive/zzlq;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    goto :goto_0

    .line 27
    :pswitch_3
    sget-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    goto :goto_0

    .line 28
    :pswitch_4
    sget-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhk:Lcom/google/android/gms/internal/drive/zzmb;

    .line 29
    if-nez v0, :cond_0

    .line 30
    const-class v1, Lcom/google/android/gms/internal/drive/zzez;

    monitor-enter v1

    .line 31
    :try_start_0
    sget-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhk:Lcom/google/android/gms/internal/drive/zzmb;

    .line 32
    if-nez v0, :cond_1

    .line 33
    new-instance v0, Lcom/google/android/gms/internal/drive/zzkk$zzb;

    sget-object v2, Lcom/google/android/gms/internal/drive/zzez;->zzhj:Lcom/google/android/gms/internal/drive/zzez;

    invoke-direct {v0, v2}, Lcom/google/android/gms/internal/drive/zzkk$zzb;-><init>(Lcom/google/android/gms/internal/drive/zzkk;)V

    .line 34
    sput-object v0, Lcom/google/android/gms/internal/drive/zzez;->zzhk:Lcom/google/android/gms/internal/drive/zzmb;

    .line 35
    :cond_1
    monitor-exit v1

    goto :goto_0

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0

    .line 37
    :pswitch_5
    iget-byte v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhi:B

    invoke-static {v0}, Ljava/lang/Byte;->valueOf(B)Ljava/lang/Byte;

    move-result-object v0

    goto :goto_0

    .line 38
    :pswitch_6
    if-nez p2, :cond_2

    :goto_1
    int-to-byte v0, v0

    iput-byte v0, p0, Lcom/google/android/gms/internal/drive/zzez;->zzhi:B

    move-object v0, v2

    .line 39
    goto :goto_0

    :cond_2
    move v0, v1

    .line 38
    goto :goto_1

    .line 21
    nop

    :pswitch_data_0
    .packed-switch 0x1
        :pswitch_0
        :pswitch_1
        :pswitch_2
        :pswitch_3
        :pswitch_4
        :pswitch_5
        :pswitch_6
    .end packed-switch
.end method
