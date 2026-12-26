package com.google.games.bridge;

import com.google.android.gms.games.multiplayer.turnbased.TurnBasedMatch;
import com.google.android.gms.games.multiplayer.turnbased.TurnBasedMatchUpdateCallback;

/* JADX INFO: loaded from: classes.dex */
public class TurnBasedMatchUpdateCallbackProxy extends TurnBasedMatchUpdateCallback {
    private Callback callback;

    public interface Callback {
        void onTurnBasedMatchReceived(TurnBasedMatch turnBasedMatch);

        void onTurnBasedMatchRemoved(String str);
    }

    public TurnBasedMatchUpdateCallbackProxy(Callback callback) {
        this.callback = callback;
    }

    @Override // com.google.android.gms.games.multiplayer.turnbased.TurnBasedMatchUpdateCallback, com.google.android.gms.games.multiplayer.turnbased.OnTurnBasedMatchUpdateReceivedListener
    public void onTurnBasedMatchReceived(TurnBasedMatch match) {
        this.callback.onTurnBasedMatchReceived(match);
    }

    @Override // com.google.android.gms.games.multiplayer.turnbased.TurnBasedMatchUpdateCallback, com.google.android.gms.games.multiplayer.turnbased.OnTurnBasedMatchUpdateReceivedListener
    public void onTurnBasedMatchRemoved(String matchId) {
        this.callback.onTurnBasedMatchRemoved(matchId);
    }
}
