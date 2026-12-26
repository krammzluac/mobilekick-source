.class public Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy;
.super Lcom/google/android/gms/nearby/connection/ConnectionLifecycleCallback;
.source "ConnectionLifecycleCallbackProxy.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;
    }
.end annotation


# instance fields
.field private callback:Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;


# direct methods
.method public constructor <init>(Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;)V
    .locals 0
    .param p1, "callback"    # Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;

    .prologue
    .line 10
    invoke-direct {p0}, Lcom/google/android/gms/nearby/connection/ConnectionLifecycleCallback;-><init>()V

    .line 11
    iput-object p1, p0, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy;->callback:Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;

    .line 12
    return-void
.end method


# virtual methods
.method public onConnectionInitiated(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/ConnectionInfo;)V
    .locals 1
    .param p1, "endpointId"    # Ljava/lang/String;
    .param p2, "connectionInfo"    # Lcom/google/android/gms/nearby/connection/ConnectionInfo;

    .prologue
    .line 23
    iget-object v0, p0, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy;->callback:Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;->onConnectionInitiated(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/ConnectionInfo;)V

    .line 24
    return-void
.end method

.method public onConnectionResult(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/ConnectionResolution;)V
    .locals 1
    .param p1, "endpointId"    # Ljava/lang/String;
    .param p2, "resolution"    # Lcom/google/android/gms/nearby/connection/ConnectionResolution;

    .prologue
    .line 15
    iget-object v0, p0, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy;->callback:Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;->onConnectionResult(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/ConnectionResolution;)V

    .line 16
    return-void
.end method

.method public onDisconnected(Ljava/lang/String;)V
    .locals 1
    .param p1, "endpointId"    # Ljava/lang/String;

    .prologue
    .line 19
    iget-object v0, p0, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy;->callback:Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;

    invoke-interface {v0, p1}, Lcom/google/games/bridge/ConnectionLifecycleCallbackProxy$Callback;->onDisconnected(Ljava/lang/String;)V

    .line 20
    return-void
.end method
