package com.google.games.bridge;

import com.google.android.gms.games.multiplayer.realtime.OnRealTimeMessageReceivedListener;
import com.google.android.gms.games.multiplayer.realtime.RealTimeMessage;

/* JADX INFO: loaded from: classes.dex */
public class RealTimeMessageReceivedListenerProxy implements OnRealTimeMessageReceivedListener {
    private Callback callback;

    public interface Callback {
        void onRealTimeMessageReceived(boolean z, String str, byte[] bArr);
    }

    public RealTimeMessageReceivedListenerProxy(Callback callback) {
        this.callback = callback;
    }

    @Override // com.google.android.gms.games.multiplayer.realtime.OnRealTimeMessageReceivedListener, com.google.android.gms.games.multiplayer.realtime.RealTimeMessageReceivedListener
    public void onRealTimeMessageReceived(RealTimeMessage message) {
        this.callback.onRealTimeMessageReceived(message.isReliable(), message.getSenderParticipantId(), message.getMessageData());
    }
}
