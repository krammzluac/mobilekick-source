.class public Lcom/google/games/bridge/PayloadCallbackProxy;
.super Lcom/google/android/gms/nearby/connection/PayloadCallback;
.source "PayloadCallbackProxy.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/PayloadCallbackProxy$Callback;
    }
.end annotation


# instance fields
.field private callback:Lcom/google/games/bridge/PayloadCallbackProxy$Callback;


# direct methods
.method public constructor <init>(Lcom/google/games/bridge/PayloadCallbackProxy$Callback;)V
    .locals 0
    .param p1, "callback"    # Lcom/google/games/bridge/PayloadCallbackProxy$Callback;

    .prologue
    .line 10
    invoke-direct {p0}, Lcom/google/android/gms/nearby/connection/PayloadCallback;-><init>()V

    .line 11
    iput-object p1, p0, Lcom/google/games/bridge/PayloadCallbackProxy;->callback:Lcom/google/games/bridge/PayloadCallbackProxy$Callback;

    .line 12
    return-void
.end method


# virtual methods
.method public onPayloadReceived(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/Payload;)V
    .locals 1
    .param p1, "endpointId"    # Ljava/lang/String;
    .param p2, "payload"    # Lcom/google/android/gms/nearby/connection/Payload;

    .prologue
    .line 15
    iget-object v0, p0, Lcom/google/games/bridge/PayloadCallbackProxy;->callback:Lcom/google/games/bridge/PayloadCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/PayloadCallbackProxy$Callback;->onPayloadReceived(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/Payload;)V

    .line 16
    return-void
.end method

.method public onPayloadTransferUpdate(Ljava/lang/String;Lcom/google/android/gms/nearby/connection/PayloadTransferUpdate;)V
    .locals 0
    .param p1, "endpointId"    # Ljava/lang/String;
    .param p2, "update"    # Lcom/google/android/gms/nearby/connection/PayloadTransferUpdate;

    .prologue
    .line 19
    return-void
.end method
