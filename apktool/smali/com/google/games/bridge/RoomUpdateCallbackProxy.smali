.class public Lcom/google/games/bridge/RoomUpdateCallbackProxy;
.super Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateCallback;
.source "RoomUpdateCallbackProxy.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;
    }
.end annotation


# instance fields
.field private callback:Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;


# direct methods
.method public constructor <init>(Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;)V
    .locals 0
    .param p1, "callback"    # Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;

    .prologue
    .line 13
    invoke-direct {p0}, Lcom/google/android/gms/games/multiplayer/realtime/RoomUpdateCallback;-><init>()V

    .line 14
    iput-object p1, p0, Lcom/google/games/bridge/RoomUpdateCallbackProxy;->callback:Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;

    .line 15
    return-void
.end method


# virtual methods
.method public onJoinedRoom(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V
    .locals 1
    .param p1, "statusCode"    # I
    .param p2, "room"    # Lcom/google/android/gms/games/multiplayer/realtime/Room;

    .prologue
    .line 22
    iget-object v0, p0, Lcom/google/games/bridge/RoomUpdateCallbackProxy;->callback:Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;->onJoinedRoom(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    .line 23
    return-void
.end method

.method public onLeftRoom(ILjava/lang/String;)V
    .locals 1
    .param p1, "statusCode"    # I
    .param p2, "roomId"    # Ljava/lang/String;

    .prologue
    .line 26
    iget-object v0, p0, Lcom/google/games/bridge/RoomUpdateCallbackProxy;->callback:Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;->onLeftRoom(ILjava/lang/String;)V

    .line 27
    return-void
.end method

.method public onRoomConnected(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V
    .locals 1
    .param p1, "statusCode"    # I
    .param p2, "room"    # Lcom/google/android/gms/games/multiplayer/realtime/Room;

    .prologue
    .line 30
    iget-object v0, p0, Lcom/google/games/bridge/RoomUpdateCallbackProxy;->callback:Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;->onRoomConnected(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    .line 31
    return-void
.end method

.method public onRoomCreated(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V
    .locals 1
    .param p1, "statusCode"    # I
    .param p2, "room"    # Lcom/google/android/gms/games/multiplayer/realtime/Room;

    .prologue
    .line 18
    iget-object v0, p0, Lcom/google/games/bridge/RoomUpdateCallbackProxy;->callback:Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;

    invoke-interface {v0, p1, p2}, Lcom/google/games/bridge/RoomUpdateCallbackProxy$Callback;->onRoomCreated(ILcom/google/android/gms/games/multiplayer/realtime/Room;)V

    .line 19
    return-void
.end method
