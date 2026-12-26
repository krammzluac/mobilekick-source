.class final Lcom/google/android/gms/internal/drive/zzmz;
.super Lcom/google/android/gms/internal/drive/zzmx;


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/google/android/gms/internal/drive/zzmx",
        "<",
        "Lcom/google/android/gms/internal/drive/zzmy;",
        "Lcom/google/android/gms/internal/drive/zzmy;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Lcom/google/android/gms/internal/drive/zzmx;-><init>()V

    return-void
.end method

.method private static zza(Ljava/lang/Object;Lcom/google/android/gms/internal/drive/zzmy;)V
    .locals 0

    .prologue
    .line 2
    check-cast p0, Lcom/google/android/gms/internal/drive/zzkk;

    iput-object p1, p0, Lcom/google/android/gms/internal/drive/zzkk;->zzrq:Lcom/google/android/gms/internal/drive/zzmy;

    .line 3
    return-void
.end method


# virtual methods
.method final synthetic zza(Ljava/lang/Object;IJ)V
    .locals 3

    .prologue
    .line 39
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    .line 41
    shl-int/lit8 v0, p2, 0x3

    .line 42
    invoke-static {p3, p4}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v1

    invoke-virtual {p1, v0, v1}, Lcom/google/android/gms/internal/drive/zzmy;->zzb(ILjava/lang/Object;)V

    .line 43
    return-void
.end method

.method final synthetic zza(Ljava/lang/Object;ILcom/google/android/gms/internal/drive/zzjc;)V
    .locals 1

    .prologue
    .line 34
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    .line 36
    shl-int/lit8 v0, p2, 0x3

    or-int/lit8 v0, v0, 0x2

    .line 37
    invoke-virtual {p1, v0, p3}, Lcom/google/android/gms/internal/drive/zzmy;->zzb(ILjava/lang/Object;)V

    .line 38
    return-void
.end method

.method final synthetic zza(Ljava/lang/Object;Lcom/google/android/gms/internal/drive/zzns;)V
    .locals 0
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 22
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    .line 23
    invoke-virtual {p1, p2}, Lcom/google/android/gms/internal/drive/zzmy;->zzb(Lcom/google/android/gms/internal/drive/zzns;)V

    .line 24
    return-void
.end method

.method final synthetic zzc(Ljava/lang/Object;Lcom/google/android/gms/internal/drive/zzns;)V
    .locals 0
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .prologue
    .line 19
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    .line 20
    invoke-virtual {p1, p2}, Lcom/google/android/gms/internal/drive/zzmy;->zza(Lcom/google/android/gms/internal/drive/zzns;)V

    .line 21
    return-void
.end method

.method final zzd(Ljava/lang/Object;)V
    .locals 1

    .prologue
    .line 4
    .line 5
    check-cast p1, Lcom/google/android/gms/internal/drive/zzkk;

    iget-object v0, p1, Lcom/google/android/gms/internal/drive/zzkk;->zzrq:Lcom/google/android/gms/internal/drive/zzmy;

    .line 6
    invoke-virtual {v0}, Lcom/google/android/gms/internal/drive/zzmy;->zzbp()V

    .line 7
    return-void
.end method

.method final synthetic zze(Ljava/lang/Object;Ljava/lang/Object;)V
    .locals 0

    .prologue
    .line 31
    check-cast p2, Lcom/google/android/gms/internal/drive/zzmy;

    invoke-static {p1, p2}, Lcom/google/android/gms/internal/drive/zzmz;->zza(Ljava/lang/Object;Lcom/google/android/gms/internal/drive/zzmy;)V

    return-void
.end method

.method final synthetic zzez()Ljava/lang/Object;
    .locals 1

    .prologue
    .line 32
    invoke-static {}, Lcom/google/android/gms/internal/drive/zzmy;->zzfb()Lcom/google/android/gms/internal/drive/zzmy;

    move-result-object v0

    .line 33
    return-object v0
.end method

.method final synthetic zzf(Ljava/lang/Object;Ljava/lang/Object;)V
    .locals 0

    .prologue
    .line 25
    check-cast p2, Lcom/google/android/gms/internal/drive/zzmy;

    .line 26
    invoke-static {p1, p2}, Lcom/google/android/gms/internal/drive/zzmz;->zza(Ljava/lang/Object;Lcom/google/android/gms/internal/drive/zzmy;)V

    .line 27
    return-void
.end method

.method final synthetic zzg(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 14
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    check-cast p2, Lcom/google/android/gms/internal/drive/zzmy;

    .line 15
    invoke-static {}, Lcom/google/android/gms/internal/drive/zzmy;->zzfa()Lcom/google/android/gms/internal/drive/zzmy;

    move-result-object v0

    invoke-virtual {p2, v0}, Lcom/google/android/gms/internal/drive/zzmy;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 18
    :goto_0
    return-object p1

    .line 17
    :cond_0
    invoke-static {p1, p2}, Lcom/google/android/gms/internal/drive/zzmy;->zza(Lcom/google/android/gms/internal/drive/zzmy;Lcom/google/android/gms/internal/drive/zzmy;)Lcom/google/android/gms/internal/drive/zzmy;

    move-result-object p1

    goto :goto_0
.end method

.method final synthetic zzn(Ljava/lang/Object;)I
    .locals 1

    .prologue
    .line 8
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    .line 9
    invoke-virtual {p1}, Lcom/google/android/gms/internal/drive/zzmy;->zzcx()I

    move-result v0

    .line 10
    return v0
.end method

.method final synthetic zzr(Ljava/lang/Object;)Ljava/lang/Object;
    .locals 1

    .prologue
    .line 28
    .line 29
    check-cast p1, Lcom/google/android/gms/internal/drive/zzkk;

    iget-object v0, p1, Lcom/google/android/gms/internal/drive/zzkk;->zzrq:Lcom/google/android/gms/internal/drive/zzmy;

    .line 30
    return-object v0
.end method

.method final synthetic zzs(Ljava/lang/Object;)I
    .locals 1

    .prologue
    .line 11
    check-cast p1, Lcom/google/android/gms/internal/drive/zzmy;

    .line 12
    invoke-virtual {p1}, Lcom/google/android/gms/internal/drive/zzmy;->zzfc()I

    move-result v0

    .line 13
    return v0
.end method
