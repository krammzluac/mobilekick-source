.class public final Lcom/google/android/gms/internal/drive/zzew;
.super Lcom/google/android/gms/internal/drive/zza;

# interfaces
.implements Lcom/google/android/gms/internal/drive/zzeu;


# direct methods
.method constructor <init>(Landroid/os/IBinder;)V
    .locals 1

    .prologue
    .line 1
    const-string v0, "com.google.android.gms.drive.internal.IEventReleaseCallback"

    invoke-direct {p0, p1, v0}, Lcom/google/android/gms/internal/drive/zza;-><init>(Landroid/os/IBinder;Ljava/lang/String;)V

    .line 2
    return-void
.end method


# virtual methods
.method public final zza(Z)V
    .locals 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Landroid/os/RemoteException;
        }
    .end annotation

    .prologue
    .line 3
    invoke-virtual {p0}, Lcom/google/android/gms/internal/drive/zza;->zza()Landroid/os/Parcel;

    move-result-object v0

    .line 4
    invoke-static {v0, p1}, Lcom/google/android/gms/internal/drive/zzc;->writeBoolean(Landroid/os/Parcel;Z)V

    .line 5
    const/4 v1, 0x1

    invoke-virtual {p0, v1, v0}, Lcom/google/android/gms/internal/drive/zza;->zzc(ILandroid/os/Parcel;)V

    .line 6
    return-void
.end method
