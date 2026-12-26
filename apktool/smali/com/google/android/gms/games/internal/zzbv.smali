.class public final Lcom/google/android/gms/games/internal/zzbv;
.super Ljava/lang/Object;
.source "com.google.android.gms:play-services-games@@19.0.0"

# interfaces
.implements Landroid/view/View$OnAttachStateChangeListener;
.implements Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;


# instance fields
.field private zzha:Z

.field private zzjv:Lcom/google/android/gms/games/internal/zzg;

.field private zzjw:Lcom/google/android/gms/games/internal/zzbw;

.field private zzjx:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference",
            "<",
            "Landroid/view/View;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method private constructor <init>(Lcom/google/android/gms/games/internal/zzg;I)V
    .locals 2

    .prologue
    const/4 v1, 0x0

    .line 2
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 3
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzha:Z

    .line 4
    iput-object p1, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjv:Lcom/google/android/gms/games/internal/zzg;

    .line 5
    new-instance v0, Lcom/google/android/gms/games/internal/zzbw;

    invoke-direct {v0, p2, v1, v1}, Lcom/google/android/gms/games/internal/zzbw;-><init>(ILandroid/os/IBinder;Lcom/google/android/gms/games/internal/zzbu;)V

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    .line 6
    return-void
.end method

.method public static zza(Lcom/google/android/gms/games/internal/zzg;I)Lcom/google/android/gms/games/internal/zzbv;
    .locals 1

    .prologue
    .line 1
    new-instance v0, Lcom/google/android/gms/games/internal/zzbv;

    invoke-direct {v0, p0, p1}, Lcom/google/android/gms/games/internal/zzbv;-><init>(Lcom/google/android/gms/games/internal/zzg;I)V

    return-object v0
.end method

.method private final zzc(Landroid/view/View;)V
    .locals 8
    .annotation build Landroid/annotation/TargetApi;
        value = 0x11
    .end annotation

    .prologue
    const/4 v7, 0x1

    const/4 v6, 0x0

    const/4 v0, -0x1

    .line 61
    .line 62
    invoke-static {}, Lcom/google/android/gms/common/util/PlatformVersion;->isAtLeastJellyBeanMR1()Z

    move-result v1

    if-eqz v1, :cond_0

    .line 63
    invoke-virtual {p1}, Landroid/view/View;->getDisplay()Landroid/view/Display;

    move-result-object v1

    .line 64
    if-eqz v1, :cond_0

    .line 65
    invoke-virtual {v1}, Landroid/view/Display;->getDisplayId()I

    move-result v0

    .line 67
    :cond_0
    invoke-virtual {p1}, Landroid/view/View;->getWindowToken()Landroid/os/IBinder;

    move-result-object v1

    .line 68
    const/4 v2, 0x2

    new-array v2, v2, [I

    .line 69
    invoke-virtual {p1, v2}, Landroid/view/View;->getLocationInWindow([I)V

    .line 70
    invoke-virtual {p1}, Landroid/view/View;->getWidth()I

    move-result v3

    .line 71
    invoke-virtual {p1}, Landroid/view/View;->getHeight()I

    move-result v4

    .line 72
    iget-object v5, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    iput v0, v5, Lcom/google/android/gms/games/internal/zzbw;->zzjy:I

    .line 73
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    iput-object v1, v0, Lcom/google/android/gms/games/internal/zzbw;->zzju:Landroid/os/IBinder;

    .line 74
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    aget v1, v2, v6

    iput v1, v0, Lcom/google/android/gms/games/internal/zzbw;->left:I

    .line 75
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    aget v1, v2, v7

    iput v1, v0, Lcom/google/android/gms/games/internal/zzbw;->top:I

    .line 76
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    aget v1, v2, v6

    add-int/2addr v1, v3

    iput v1, v0, Lcom/google/android/gms/games/internal/zzbw;->right:I

    .line 77
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    aget v1, v2, v7

    add-int/2addr v1, v4

    iput v1, v0, Lcom/google/android/gms/games/internal/zzbw;->bottom:I

    .line 78
    iget-boolean v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzha:Z

    if-eqz v0, :cond_1

    .line 79
    invoke-virtual {p0}, Lcom/google/android/gms/games/internal/zzbv;->zzct()V

    .line 80
    :cond_1
    return-void
.end method


# virtual methods
.method public final onGlobalLayout()V
    .locals 1

    .prologue
    .line 54
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjx:Ljava/lang/ref/WeakReference;

    if-nez v0, :cond_1

    .line 60
    :cond_0
    :goto_0
    return-void

    .line 56
    :cond_1
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjx:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/view/View;

    .line 57
    if-eqz v0, :cond_0

    .line 59
    invoke-direct {p0, v0}, Lcom/google/android/gms/games/internal/zzbv;->zzc(Landroid/view/View;)V

    goto :goto_0
.end method

.method public final onViewAttachedToWindow(Landroid/view/View;)V
    .locals 0

    .prologue
    .line 49
    invoke-direct {p0, p1}, Lcom/google/android/gms/games/internal/zzbv;->zzc(Landroid/view/View;)V

    .line 50
    return-void
.end method

.method public final onViewDetachedFromWindow(Landroid/view/View;)V
    .locals 1

    .prologue
    .line 51
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjv:Lcom/google/android/gms/games/internal/zzg;

    invoke-virtual {v0}, Lcom/google/android/gms/games/internal/zzg;->zzcl()V

    .line 52
    invoke-virtual {p1, p0}, Landroid/view/View;->removeOnAttachStateChangeListener(Landroid/view/View$OnAttachStateChangeListener;)V

    .line 53
    return-void
.end method

.method public final setGravity(I)V
    .locals 1

    .prologue
    .line 7
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    iput p1, v0, Lcom/google/android/gms/games/internal/zzbw;->gravity:I

    .line 8
    return-void
.end method

.method public final zzb(Landroid/view/View;)V
    .locals 3
    .annotation build Landroid/annotation/TargetApi;
        value = 0x10
    .end annotation

    .prologue
    .line 12
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjv:Lcom/google/android/gms/games/internal/zzg;

    invoke-virtual {v0}, Lcom/google/android/gms/games/internal/zzg;->zzcl()V

    .line 13
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjx:Ljava/lang/ref/WeakReference;

    if-eqz v0, :cond_1

    .line 14
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjx:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/view/View;

    .line 15
    iget-object v1, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjv:Lcom/google/android/gms/games/internal/zzg;

    invoke-virtual {v1}, Lcom/google/android/gms/games/internal/zzg;->getContext()Landroid/content/Context;

    move-result-object v1

    .line 16
    if-nez v0, :cond_0

    instance-of v2, v1, Landroid/app/Activity;

    if-eqz v2, :cond_0

    move-object v0, v1

    .line 17
    check-cast v0, Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/Window;->getDecorView()Landroid/view/View;

    move-result-object v0

    .line 18
    :cond_0
    if-eqz v0, :cond_1

    .line 19
    invoke-virtual {v0, p0}, Landroid/view/View;->removeOnAttachStateChangeListener(Landroid/view/View$OnAttachStateChangeListener;)V

    .line 20
    invoke-virtual {v0}, Landroid/view/View;->getViewTreeObserver()Landroid/view/ViewTreeObserver;

    move-result-object v0

    .line 21
    invoke-static {}, Lcom/google/android/gms/common/util/PlatformVersion;->isAtLeastJellyBean()Z

    move-result v1

    if-eqz v1, :cond_4

    .line 22
    invoke-virtual {v0, p0}, Landroid/view/ViewTreeObserver;->removeOnGlobalLayoutListener(Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;)V

    .line 24
    :cond_1
    :goto_0
    const/4 v0, 0x0

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjx:Ljava/lang/ref/WeakReference;

    .line 25
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjv:Lcom/google/android/gms/games/internal/zzg;

    invoke-virtual {v0}, Lcom/google/android/gms/games/internal/zzg;->getContext()Landroid/content/Context;

    move-result-object v1

    .line 26
    if-nez p1, :cond_3

    instance-of v0, v1, Landroid/app/Activity;

    if-eqz v0, :cond_3

    move-object v0, v1

    .line 27
    check-cast v0, Landroid/app/Activity;

    .line 28
    const v2, 0x1020002

    invoke-virtual {v0, v2}, Landroid/app/Activity;->findViewById(I)Landroid/view/View;

    move-result-object v0

    .line 29
    if-nez v0, :cond_2

    .line 30
    check-cast v1, Landroid/app/Activity;

    invoke-virtual {v1}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/Window;->getDecorView()Landroid/view/View;

    move-result-object v0

    .line 31
    :cond_2
    const-string v1, "PopupManager"

    const-string v2, "You have not specified a View to use as content view for popups. Falling back to the Activity content view. Note that this may not work as expected in multi-screen environments"

    invoke-static {v1, v2}, Lcom/google/android/gms/games/internal/zzaz;->w(Ljava/lang/String;Ljava/lang/String;)V

    move-object p1, v0

    .line 32
    :cond_3
    if-eqz p1, :cond_5

    .line 33
    invoke-direct {p0, p1}, Lcom/google/android/gms/games/internal/zzbv;->zzc(Landroid/view/View;)V

    .line 34
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjx:Ljava/lang/ref/WeakReference;

    .line 35
    invoke-virtual {p1, p0}, Landroid/view/View;->addOnAttachStateChangeListener(Landroid/view/View$OnAttachStateChangeListener;)V

    .line 36
    invoke-virtual {p1}, Landroid/view/View;->getViewTreeObserver()Landroid/view/ViewTreeObserver;

    move-result-object v0

    .line 37
    invoke-virtual {v0, p0}, Landroid/view/ViewTreeObserver;->addOnGlobalLayoutListener(Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;)V

    .line 40
    :goto_1
    return-void

    .line 23
    :cond_4
    invoke-virtual {v0, p0}, Landroid/view/ViewTreeObserver;->removeGlobalOnLayoutListener(Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;)V

    goto :goto_0

    .line 39
    :cond_5
    const-string v0, "PopupManager"

    const-string v1, "No content view usable to display popups. Popups will not be displayed in response to this client\'s calls. Use setViewForPopups() to set your content view."

    invoke-static {v0, v1}, Lcom/google/android/gms/games/internal/zzaz;->e(Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_1
.end method

.method public final zzcq()Landroid/os/Bundle;
    .locals 1

    .prologue
    .line 9
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    invoke-virtual {v0}, Lcom/google/android/gms/games/internal/zzbw;->zzcu()Landroid/os/Bundle;

    move-result-object v0

    return-object v0
.end method

.method public final zzcr()Landroid/os/IBinder;
    .locals 1

    .prologue
    .line 10
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    iget-object v0, v0, Lcom/google/android/gms/games/internal/zzbw;->zzju:Landroid/os/IBinder;

    return-object v0
.end method

.method public final zzcs()Lcom/google/android/gms/games/internal/zzbw;
    .locals 1

    .prologue
    .line 11
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    return-object v0
.end method

.method public final zzct()V
    .locals 3

    .prologue
    .line 41
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    iget-object v0, v0, Lcom/google/android/gms/games/internal/zzbw;->zzju:Landroid/os/IBinder;

    if-eqz v0, :cond_0

    .line 42
    iget-object v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjv:Lcom/google/android/gms/games/internal/zzg;

    iget-object v1, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    iget-object v1, v1, Lcom/google/android/gms/games/internal/zzbw;->zzju:Landroid/os/IBinder;

    iget-object v2, p0, Lcom/google/android/gms/games/internal/zzbv;->zzjw:Lcom/google/android/gms/games/internal/zzbw;

    .line 43
    invoke-virtual {v2}, Lcom/google/android/gms/games/internal/zzbw;->zzcu()Landroid/os/Bundle;

    move-result-object v2

    .line 44
    invoke-virtual {v0, v1, v2}, Lcom/google/android/gms/games/internal/zzg;->zza(Landroid/os/IBinder;Landroid/os/Bundle;)V

    .line 45
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzha:Z

    .line 48
    :goto_0
    return-void

    .line 47
    :cond_0
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/google/android/gms/games/internal/zzbv;->zzha:Z

    goto :goto_0
.end method
