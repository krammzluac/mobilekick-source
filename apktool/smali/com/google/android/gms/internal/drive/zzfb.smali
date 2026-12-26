.class public final Lcom/google/android/gms/internal/drive/zzfb;
.super Lcom/google/android/gms/internal/drive/zzkk;

# interfaces
.implements Lcom/google/android/gms/internal/drive/zzls;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/android/gms/internal/drive/zzfb$zza;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/android/gms/internal/drive/zzkk",
        "<",
        "Lcom/google/android/gms/internal/drive/zzfb;",
        "Lcom/google/android/gms/internal/drive/zzfb$zza;",
        ">;",
        "Lcom/google/android/gms/internal/drive/zzls;"
    }
.end annotation


# static fields
.field private static volatile zzhk:Lcom/google/android/gms/internal/drive/zzmb;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Lcom/google/android/gms/internal/drive/zzmb",
            "<",
            "Lcom/google/android/gms/internal/drive/zzfb;",
            ">;"
        }
    .end annotation
.end field

.field private static final zzhp:Lcom/google/android/gms/internal/drive/zzfb;


# instance fields
.field private zzhd:I

.field private zzhe:I

.field private zzhg:J

.field private zzhi:B

.field private zzhm:Ljava/lang/String;

.field private zzhn:J

.field private zzho:I


# direct methods
.method static constructor <clinit>()V
    .locals 2

    .prologue
    .line 58
    new-instance v0, Lcom/google/android/gms/internal/drive/zzfb;

    invoke-direct {v0}, Lcom/google/android/gms/internal/drive/zzfb;-><init>()V

    sput-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    .line 59
    const-class v0, Lcom/google/android/gms/internal/drive/zzfb;

    sget-object v1, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    invoke-static {v0, v1}, Lcom/google/android/gms/internal/drive/zzkk;->zza(Ljava/lang/Class;Lcom/google/android/gms/internal/drive/zzkk;)V

    .line 60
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

    iput-byte v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhi:B

    .line 3
    const/4 v0, 0x1

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhe:I

    .line 4
    const-string v0, ""

    iput-object v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhm:Ljava/lang/String;

    .line 5
    iput-wide v2, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhn:J

    .line 6
    iput-wide v2, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhg:J

    .line 7
    const/4 v0, -0x1

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzho:I

    .line 8
    return-void
.end method

.method public static zza([BLcom/google/android/gms/internal/drive/zzjx;)Lcom/google/android/gms/internal/drive/zzfb;
    .locals 1
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/google/android/gms/internal/drive/zzkq;
        }
    .end annotation

    .prologue
    .line 30
    sget-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    invoke-static {v0, p0, p1}, Lcom/google/android/gms/internal/drive/zzkk;->zza(Lcom/google/android/gms/internal/drive/zzkk;[BLcom/google/android/gms/internal/drive/zzjx;)Lcom/google/android/gms/internal/drive/zzkk;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/internal/drive/zzfb;

    return-object v0
.end method

.method private final zza(J)V
    .locals 1

    .prologue
    .line 23
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    or-int/lit8 v0, v0, 0x8

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    .line 24
    iput-wide p1, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhg:J

    .line 25
    return-void
.end method

.method static synthetic zza(Lcom/google/android/gms/internal/drive/zzfb;I)V
    .locals 1

    .prologue
    .line 53
    const/4 v0, 0x1

    invoke-direct {p0, v0}, Lcom/google/android/gms/internal/drive/zzfb;->zzj(I)V

    return-void
.end method

.method static synthetic zza(Lcom/google/android/gms/internal/drive/zzfb;J)V
    .locals 1

    .prologue
    .line 55
    invoke-direct {p0, p1, p2}, Lcom/google/android/gms/internal/drive/zzfb;->zzf(J)V

    return-void
.end method

.method static synthetic zza(Lcom/google/android/gms/internal/drive/zzfb;Ljava/lang/String;)V
    .locals 0

    .prologue
    .line 54
    invoke-direct {p0, p1}, Lcom/google/android/gms/internal/drive/zzfb;->zzd(Ljava/lang/String;)V

    return-void
.end method

.method public static zzan()Lcom/google/android/gms/internal/drive/zzfb$zza;
    .locals 1

    .prologue
    .line 31
    sget-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    invoke-virtual {v0}, Lcom/google/android/gms/internal/drive/zzkk;->zzcw()Lcom/google/android/gms/internal/drive/zzkk$zza;

    move-result-object v0

    check-cast v0, Lcom/google/android/gms/internal/drive/zzfb$zza;

    return-object v0
.end method

.method static synthetic zzao()Lcom/google/android/gms/internal/drive/zzfb;
    .locals 1

    .prologue
    .line 52
    sget-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    return-object v0
.end method

.method static synthetic zzb(Lcom/google/android/gms/internal/drive/zzfb;I)V
    .locals 0

    .prologue
    .line 57
    invoke-direct {p0, p1}, Lcom/google/android/gms/internal/drive/zzfb;->zzl(I)V

    return-void
.end method

.method static synthetic zzb(Lcom/google/android/gms/internal/drive/zzfb;J)V
    .locals 1

    .prologue
    .line 56
    invoke-direct {p0, p1, p2}, Lcom/google/android/gms/internal/drive/zzfb;->zza(J)V

    return-void
.end method

.method private final zzd(Ljava/lang/String;)V
    .locals 1

    .prologue
    .line 13
    if-nez p1, :cond_0

    .line 14
    new-instance v0, Ljava/lang/NullPointerException;

    invoke-direct {v0}, Ljava/lang/NullPointerException;-><init>()V

    throw v0

    .line 15
    :cond_0
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    or-int/lit8 v0, v0, 0x2

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    .line 16
    iput-object p1, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhm:Ljava/lang/String;

    .line 17
    return-void
.end method

.method private final zzf(J)V
    .locals 1

    .prologue
    .line 19
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    or-int/lit8 v0, v0, 0x4

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    .line 20
    iput-wide p1, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhn:J

    .line 21
    return-void
.end method

.method private final zzj(I)V
    .locals 1

    .prologue
    .line 9
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    or-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    .line 10
    iput p1, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhe:I

    .line 11
    return-void
.end method

.method private final zzl(I)V
    .locals 1

    .prologue
    .line 27
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    or-int/lit8 v0, v0, 0x10

    iput v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhd:I

    .line 28
    iput p1, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzho:I

    .line 29
    return-void
.end method


# virtual methods
.method public final getResourceId()Ljava/lang/String;
    .locals 1

    .prologue
    .line 12
    iget-object v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhm:Ljava/lang/String;

    return-object v0
.end method

.method public final getResourceType()I
    .locals 1

    .prologue
    .line 26
    iget v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzho:I

    return v0
.end method

.method protected final zza(ILjava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    .locals 5

    .prologue
    const/4 v2, 0x0

    const/4 v1, 0x1

    const/4 v0, 0x0

    .line 32
    sget-object v3, Lcom/google/android/gms/internal/drive/zzfc;->zzhl:[I

    add-int/lit8 v4, p1, -0x1

    aget v3, v3, v4

    packed-switch v3, :pswitch_data_0

    .line 51
    new-instance v0, Ljava/lang/UnsupportedOperationException;

    invoke-direct {v0}, Ljava/lang/UnsupportedOperationException;-><init>()V

    throw v0

    .line 33
    :pswitch_0
    new-instance v0, Lcom/google/android/gms/internal/drive/zzfb;

    invoke-direct {v0}, Lcom/google/android/gms/internal/drive/zzfb;-><init>()V

    .line 50
    :cond_0
    :goto_0
    return-object v0

    .line 34
    :pswitch_1
    new-instance v0, Lcom/google/android/gms/internal/drive/zzfb$zza;

    invoke-direct {v0, v2}, Lcom/google/android/gms/internal/drive/zzfb$zza;-><init>(Lcom/google/android/gms/internal/drive/zzfc;)V

    goto :goto_0

    .line 35
    :pswitch_2
    const/4 v2, 0x6

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "zzhd"

    aput-object v3, v2, v0

    const-string v0, "zzhe"

    aput-object v0, v2, v1

    const/4 v0, 0x2

    const-string v1, "zzhm"

    aput-object v1, v2, v0

    const/4 v0, 0x3

    const-string v1, "zzhn"

    aput-object v1, v2, v0

    const/4 v0, 0x4

    const-string v1, "zzhg"

    aput-object v1, v2, v0

    const/4 v0, 0x5

    const-string v1, "zzho"

    aput-object v1, v2, v0

    .line 36
    const-string v0, "\u0001\u0005\u0000\u0001\u0001\u0005\u0005\u0000\u0000\u0004\u0001\u0504\u0000\u0002\u0508\u0001\u0003\u0510\u0002\u0004\u0510\u0003\u0005\u0004\u0004"

    .line 37
    sget-object v1, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    invoke-static {v1, v0, v2}, Lcom/google/android/gms/internal/drive/zzfb;->zza(Lcom/google/android/gms/internal/drive/zzlq;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    goto :goto_0

    .line 38
    :pswitch_3
    sget-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    goto :goto_0

    .line 39
    :pswitch_4
    sget-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhk:Lcom/google/android/gms/internal/drive/zzmb;

    .line 40
    if-nez v0, :cond_0

    .line 41
    const-class v1, Lcom/google/android/gms/internal/drive/zzfb;

    monitor-enter v1

    .line 42
    :try_start_0
    sget-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhk:Lcom/google/android/gms/internal/drive/zzmb;

    .line 43
    if-nez v0, :cond_1

    .line 44
    new-instance v0, Lcom/google/android/gms/internal/drive/zzkk$zzb;

    sget-object v2, Lcom/google/android/gms/internal/drive/zzfb;->zzhp:Lcom/google/android/gms/internal/drive/zzfb;

    invoke-direct {v0, v2}, Lcom/google/android/gms/internal/drive/zzkk$zzb;-><init>(Lcom/google/android/gms/internal/drive/zzkk;)V

    .line 45
    sput-object v0, Lcom/google/android/gms/internal/drive/zzfb;->zzhk:Lcom/google/android/gms/internal/drive/zzmb;

    .line 46
    :cond_1
    monitor-exit v1

    goto :goto_0

    :catchall_0
    move-exception v0

    monitor-exit v1
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    throw v0

    .line 48
    :pswitch_5
    iget-byte v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhi:B

    invoke-static {v0}, Ljava/lang/Byte;->valueOf(B)Ljava/lang/Byte;

    move-result-object v0

    goto :goto_0

    .line 49
    :pswitch_6
    if-nez p2, :cond_2

    :goto_1
    int-to-byte v0, v0

    iput-byte v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhi:B

    move-object v0, v2

    .line 50
    goto :goto_0

    :cond_2
    move v0, v1

    .line 49
    goto :goto_1

    .line 32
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

.method public final zzal()J
    .locals 2

    .prologue
    .line 18
    iget-wide v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhn:J

    return-wide v0
.end method

.method public final zzam()J
    .locals 2

    .prologue
    .line 22
    iget-wide v0, p0, Lcom/google/android/gms/internal/drive/zzfb;->zzhg:J

    return-wide v0
.end method
