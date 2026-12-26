.class public final Lcom/google/android/gms/auth/api/identity/Identity;
.super Ljava/lang/Object;
.source "com.google.android.gms:play-services-auth@@18.0.0"


# direct methods
.method private constructor <init>()V
    .locals 0

    .prologue
    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static getSignInClient(Landroid/app/Activity;)Lcom/google/android/gms/auth/api/identity/SignInClient;
    .locals 3
    .param p0    # Landroid/app/Activity;
        .annotation build Landroidx/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 2
    new-instance v1, Lcom/google/android/gms/internal/auth-api/zzaf;

    .line 3
    invoke-static {p0}, Lcom/google/android/gms/common/internal/Preconditions;->checkNotNull(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/app/Activity;

    invoke-static {}, Lcom/google/android/gms/auth/api/identity/SignInOptions;->builder()Lcom/google/android/gms/auth/api/identity/SignInOptions$Builder;

    move-result-object v2

    invoke-virtual {v2}, Lcom/google/android/gms/auth/api/identity/SignInOptions$Builder;->build()Lcom/google/android/gms/auth/api/identity/SignInOptions;

    move-result-object v2

    invoke-direct {v1, v0, v2}, Lcom/google/android/gms/internal/auth-api/zzaf;-><init>(Landroid/app/Activity;Lcom/google/android/gms/auth/api/identity/SignInOptions;)V

    .line 4
    return-object v1
.end method

.method public static getSignInClient(Landroid/content/Context;)Lcom/google/android/gms/auth/api/identity/SignInClient;
    .locals 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroidx/annotation/NonNull;
        .end annotation
    .end param

    .prologue
    .line 5
    new-instance v1, Lcom/google/android/gms/internal/auth-api/zzaf;

    .line 6
    invoke-static {p0}, Lcom/google/android/gms/common/internal/Preconditions;->checkNotNull(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/content/Context;

    invoke-static {}, Lcom/google/android/gms/auth/api/identity/SignInOptions;->builder()Lcom/google/android/gms/auth/api/identity/SignInOptions$Builder;

    move-result-object v2

    invoke-virtual {v2}, Lcom/google/android/gms/auth/api/identity/SignInOptions$Builder;->build()Lcom/google/android/gms/auth/api/identity/SignInOptions;

    move-result-object v2

    invoke-direct {v1, v0, v2}, Lcom/google/android/gms/internal/auth-api/zzaf;-><init>(Landroid/content/Context;Lcom/google/android/gms/auth/api/identity/SignInOptions;)V

    .line 7
    return-object v1
.end method
