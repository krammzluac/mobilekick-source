package com.google.games.bridge;

import com.google.android.gms.games.multiplayer.realtime.Room;
import com.google.android.gms.games.multiplayer.realtime.RoomUpdateCallback;

/* JADX INFO: loaded from: classes.dex */
public class RoomUpdateCallbackProxy extends RoomUpdateCallback {
    private Callback callback;

    public interface Callback {
        void onJoinedRoom(int i, Room room);

        void onLeftRoom(int i, String str);

        void onRoomConnected(int i, Room room);

        void onRoomCreated(int i, Room room);
    }

    public RoomUpdateCallbackProxy(Callback callback) {
        this.callback = callback;
    }

    @Override // com.google.android.gms.games.multiplayer.realtime.RoomUpdateCallback, com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener
    public void onRoomCreated(int statusCode, Room room) {
        this.callback.onRoomCreated(statusCode, room);
    }

    @Override // com.google.android.gms.games.multiplayer.realtime.RoomUpdateCallback, com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener
    public void onJoinedRoom(int statusCode, Room room) {
        this.callback.onJoinedRoom(statusCode, room);
    }

    @Override // com.google.android.gms.games.multiplayer.realtime.RoomUpdateCallback, com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener
    public void onLeftRoom(int statusCode, String roomId) {
        this.callback.onLeftRoom(statusCode, roomId);
    }

    @Override // com.google.android.gms.games.multiplayer.realtime.RoomUpdateCallback, com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener
    public void onRoomConnected(int statusCode, Room room) {
        this.callback.onRoomConnected(statusCode, room);
    }
}
