.class final Lcom/android/billingclient/api/zzaf;
.super Ljava/lang/Object;
.source "com.android.billingclient:billing@@3.0.3"

# interfaces
.implements Ljava/util/concurrent/Callable;


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Ljava/util/concurrent/Callable",
        "<",
        "Ljava/lang/Void;",
        ">;"
    }
.end annotation


# instance fields
.field final synthetic zza:Lcom/android/billingclient/api/zzah;


# direct methods
.method constructor <init>(Lcom/android/billingclient/api/zzah;)V
    .locals 0

    iput-object p1, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final bridge synthetic call()Ljava/lang/Object;
    .locals 10
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .prologue
    const/4 v9, 0x0

    const/16 v5, 0x10

    const/4 v1, 0x3

    const/4 v2, 0x1

    const/4 v3, 0x0

    iget-object v0, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    invoke-static {v0}, Lcom/android/billingclient/api/zzah;->zzb(Lcom/android/billingclient/api/zzah;)Ljava/lang/Object;

    move-result-object v4

    monitor-enter v4

    :try_start_0
    iget-object v0, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    invoke-static {v0}, Lcom/android/billingclient/api/zzah;->zzd(Lcom/android/billingclient/api/zzah;)Z

    move-result v0

    if-eqz v0, :cond_0

    .line 1
    monitor-exit v4

    :goto_0
    return-object v9

    .line 2
    :cond_0
    monitor-exit v4
    :try_end_0
    .catchall {:try_start_0 .. :try_end_0} :catchall_0

    :try_start_1
    iget-object v0, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v0, v0, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v0}, Lcom/android/billingclient/api/BillingClientImpl;->zzb(Lcom/android/billingclient/api/BillingClientImpl;)Landroid/content/Context;

    move-result-object v0

    .line 3
    invoke-virtual {v0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;
    :try_end_1
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_1} :catch_1

    move-result-object v7

    move v4, v5

    move v0, v1

    :goto_1
    if-lt v4, v1, :cond_12

    :try_start_2
    iget-object v6, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v6, v6, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v6}, Lcom/android/billingclient/api/BillingClientImpl;->zzc(Lcom/android/billingclient/api/BillingClientImpl;)Lcom/google/android/gms/internal/play_billing/zzd;

    move-result-object v6

    const-string v8, "subs"

    .line 4
    invoke-interface {v6, v4, v7, v8}, Lcom/google/android/gms/internal/play_billing/zzd;->zza(ILjava/lang/String;Ljava/lang/String;)I
    :try_end_2
    .catch Ljava/lang/Exception; {:try_start_2 .. :try_end_2} :catch_5

    move-result v0

    if-nez v0, :cond_11

    move v6, v4

    :goto_2
    :try_start_3
    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v8, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    const/4 v4, 0x5

    if-lt v6, v4, :cond_10

    move v4, v2

    .line 5
    :goto_3
    invoke-static {v8, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzk(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v8, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    if-lt v6, v1, :cond_f

    move v4, v2

    .line 6
    :goto_4
    invoke-static {v8, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzl(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    if-ge v6, v1, :cond_e

    const-string v4, "BillingClient"

    const-string v6, "In-app billing API does not support subscription on this device."

    .line 7
    invoke-static {v4, v6}, Lcom/google/android/gms/internal/play_billing/zza;->zza(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_3
    .catch Ljava/lang/Exception; {:try_start_3 .. :try_end_3} :catch_4

    move v4, v5

    :goto_5
    if-lt v4, v1, :cond_1

    :try_start_4
    iget-object v6, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v6, v6, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v6}, Lcom/android/billingclient/api/BillingClientImpl;->zzc(Lcom/android/billingclient/api/BillingClientImpl;)Lcom/google/android/gms/internal/play_billing/zzd;

    move-result-object v6

    const-string v8, "inapp"

    .line 8
    invoke-interface {v6, v4, v7, v8}, Lcom/google/android/gms/internal/play_billing/zzd;->zza(ILjava/lang/String;Ljava/lang/String;)I
    :try_end_4
    .catch Ljava/lang/Exception; {:try_start_4 .. :try_end_4} :catch_3

    move-result v0

    if-nez v0, :cond_d

    :try_start_5
    iget-object v6, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v6, v6, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    .line 9
    invoke-static {v6, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzm(Lcom/android/billingclient/api/BillingClientImpl;I)I
    :try_end_5
    .catch Ljava/lang/Exception; {:try_start_5 .. :try_end_5} :catch_2

    :cond_1
    :try_start_6
    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v6, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v6}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    if-lt v4, v5, :cond_c

    move v4, v2

    .line 10
    :goto_6
    invoke-static {v6, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzn(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v5, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v5}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    const/16 v6, 0xf

    if-lt v4, v6, :cond_b

    move v4, v2

    .line 11
    :goto_7
    invoke-static {v5, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzp(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v5, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v5}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    const/16 v6, 0xe

    if-lt v4, v6, :cond_a

    move v4, v2

    .line 12
    :goto_8
    invoke-static {v5, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzq(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v5, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v5}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    const/16 v6, 0xc

    if-lt v4, v6, :cond_9

    move v4, v2

    .line 13
    :goto_9
    invoke-static {v5, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzr(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v5, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v5}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    const/16 v6, 0xa

    if-lt v4, v6, :cond_8

    move v4, v2

    .line 14
    :goto_a
    invoke-static {v5, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzs(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v5, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v5}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    const/16 v6, 0x9

    if-lt v4, v6, :cond_7

    move v4, v2

    .line 15
    :goto_b
    invoke-static {v5, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzt(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v5, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v5}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v4

    const/16 v6, 0x8

    if-lt v4, v6, :cond_6

    move v4, v2

    .line 16
    :goto_c
    invoke-static {v5, v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzu(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v4, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v4, v4, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v4}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v5

    const/4 v6, 0x6

    if-lt v5, v6, :cond_5

    .line 17
    :goto_d
    invoke-static {v4, v2}, Lcom/android/billingclient/api/BillingClientImpl;->zzv(Lcom/android/billingclient/api/BillingClientImpl;Z)Z

    iget-object v2, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v2, v2, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    invoke-static {v2}, Lcom/android/billingclient/api/BillingClientImpl;->zzo(Lcom/android/billingclient/api/BillingClientImpl;)I

    move-result v2

    if-ge v2, v1, :cond_2

    const-string v1, "BillingClient"

    const-string v2, "In-app billing API version 3 is not supported on this device."

    .line 18
    invoke-static {v1, v2}, Lcom/google/android/gms/internal/play_billing/zza;->zzb(Ljava/lang/String;Ljava/lang/String;)V

    :cond_2
    if-nez v0, :cond_4

    iget-object v1, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v1, v1, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    const/4 v2, 0x2

    .line 19
    invoke-static {v1, v2}, Lcom/android/billingclient/api/BillingClientImpl;->zzj(Lcom/android/billingclient/api/BillingClientImpl;I)I
    :try_end_6
    .catch Ljava/lang/Exception; {:try_start_6 .. :try_end_6} :catch_0

    :goto_e
    if-nez v0, :cond_3

    iget-object v0, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    .line 25
    sget-object v1, Lcom/android/billingclient/api/zzam;->zzp:Lcom/android/billingclient/api/BillingResult;

    invoke-static {v0, v1}, Lcom/android/billingclient/api/zzah;->zze(Lcom/android/billingclient/api/zzah;Lcom/android/billingclient/api/BillingResult;)V

    goto/16 :goto_0

    :cond_3
    iget-object v0, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    .line 26
    sget-object v1, Lcom/android/billingclient/api/zzam;->zza:Lcom/android/billingclient/api/BillingResult;

    invoke-static {v0, v1}, Lcom/android/billingclient/api/zzah;->zze(Lcom/android/billingclient/api/zzah;Lcom/android/billingclient/api/BillingResult;)V

    goto/16 :goto_0

    :cond_4
    :try_start_7
    iget-object v1, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v1, v1, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    const/4 v2, 0x0

    .line 20
    invoke-static {v1, v2}, Lcom/android/billingclient/api/BillingClientImpl;->zzj(Lcom/android/billingclient/api/BillingClientImpl;I)I

    iget-object v1, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v1, v1, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    const/4 v2, 0x0

    .line 21
    invoke-static {v1, v2}, Lcom/android/billingclient/api/BillingClientImpl;->zzi(Lcom/android/billingclient/api/BillingClientImpl;Lcom/google/android/gms/internal/play_billing/zzd;)Lcom/google/android/gms/internal/play_billing/zzd;
    :try_end_7
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_7} :catch_0

    goto :goto_e

    .line 24
    :catch_0
    move-exception v1

    .line 2
    :goto_f
    const-string v1, "BillingClient"

    const-string v2, "Exception while checking if billing is supported; try to reconnect"

    .line 22
    invoke-static {v1, v2}, Lcom/google/android/gms/internal/play_billing/zza;->zzb(Ljava/lang/String;Ljava/lang/String;)V

    iget-object v1, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v1, v1, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    .line 23
    invoke-static {v1, v3}, Lcom/android/billingclient/api/BillingClientImpl;->zzj(Lcom/android/billingclient/api/BillingClientImpl;I)I

    iget-object v1, p0, Lcom/android/billingclient/api/zzaf;->zza:Lcom/android/billingclient/api/zzah;

    iget-object v1, v1, Lcom/android/billingclient/api/zzah;->zza:Lcom/android/billingclient/api/BillingClientImpl;

    .line 24
    invoke-static {v1, v9}, Lcom/android/billingclient/api/BillingClientImpl;->zzi(Lcom/android/billingclient/api/BillingClientImpl;Lcom/google/android/gms/internal/play_billing/zzd;)Lcom/google/android/gms/internal/play_billing/zzd;

    goto :goto_e

    :cond_5
    move v2, v3

    .line 21
    goto :goto_d

    :cond_6
    move v4, v3

    goto :goto_c

    :cond_7
    move v4, v3

    goto :goto_b

    :cond_8
    move v4, v3

    goto/16 :goto_a

    :cond_9
    move v4, v3

    goto/16 :goto_9

    :cond_a
    move v4, v3

    goto/16 :goto_8

    :cond_b
    move v4, v3

    goto/16 :goto_7

    :cond_c
    move v4, v3

    goto/16 :goto_6

    :cond_d
    add-int/lit8 v4, v4, -0x1

    goto/16 :goto_5

    :cond_e
    move v4, v5

    goto/16 :goto_5

    :cond_f
    move v4, v3

    goto/16 :goto_4

    :cond_10
    move v4, v3

    goto/16 :goto_3

    :cond_11
    add-int/lit8 v4, v4, -0x1

    goto/16 :goto_1

    :cond_12
    move v6, v3

    goto/16 :goto_2

    :catchall_0
    move-exception v0

    .line 2
    :try_start_8
    monitor-exit v4
    :try_end_8
    .catchall {:try_start_8 .. :try_end_8} :catchall_0

    throw v0

    :catch_1
    move-exception v0

    move v0, v1

    goto :goto_f

    .line 24
    :catch_2
    move-exception v1

    goto :goto_f

    :catch_3
    move-exception v1

    goto :goto_f

    :catch_4
    move-exception v1

    goto :goto_f

    :catch_5
    move-exception v1

    goto :goto_f
.end method
