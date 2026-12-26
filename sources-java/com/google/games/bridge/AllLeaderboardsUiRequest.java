package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.LeaderboardsClient;
import com.google.android.gms.tasks.Task;

/* JADX INFO: loaded from: classes.dex */
class AllLeaderboardsUiRequest extends SimpleUiRequest {
    private static final String TAG = "AllLeaderboardsUiRequest";

    AllLeaderboardsUiRequest() {
    }

    @Override // com.google.games.bridge.SimpleUiRequest
    protected Task<Intent> getIntent(Activity activity) {
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        LeaderboardsClient client = Games.getLeaderboardsClient(activity, account);
        return client.getAllLeaderboardsIntent();
    }
}
