package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.GamesStatusCodes;
import com.google.android.gms.games.multiplayer.Multiplayer;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
abstract class BaseSelectOpponentsUiRequest implements HelperFragment.Request {
    private static final String TAG = "SelectOpponents";
    private final int maxPlayers;
    private final int minPlayers;
    private final TaskCompletionSource<Result> resultTaskSource = new TaskCompletionSource<>();

    abstract Task<Intent> getIntentTask(Activity activity, GoogleSignInAccount googleSignInAccount);

    public class Result {
        public int maxAutomatchingPlayers;
        public int minAutomatchingPlayers;
        public List<String> playerIdsToInvite;
        public int status;

        Result(int status, int minAutomatchingPlayers, int maxAutomatchingPlayers, List<String> playerIdsToInvite) {
            this.status = status;
            this.minAutomatchingPlayers = minAutomatchingPlayers;
            this.maxAutomatchingPlayers = maxAutomatchingPlayers;
            this.playerIdsToInvite = playerIdsToInvite;
        }
    }

    BaseSelectOpponentsUiRequest(int minPlayers, int maxPlayers) {
        this.minPlayers = minPlayers;
        this.maxPlayers = maxPlayers;
    }

    Task<Result> getTask() {
        return this.resultTaskSource.getTask();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(final HelperFragment helperFragment) {
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        getIntentTask(activity, account).addOnSuccessListener(new OnSuccessListener<Intent>() { // from class: com.google.games.bridge.BaseSelectOpponentsUiRequest.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Intent intent) {
                Utils.startActivityForResult(helperFragment, intent, GamesStatusCodes.STATUS_VIDEO_ALREADY_CAPTURING);
            }
        }).addOnFailureListener(new OnFailureListener() { // from class: com.google.games.bridge.BaseSelectOpponentsUiRequest.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception e) {
                BaseSelectOpponentsUiRequest.this.setFailure(e);
            }
        });
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9006) {
            if (resultCode == -1) {
                setResult(1, data.getIntExtra(Multiplayer.EXTRA_MIN_AUTOMATCH_PLAYERS, this.minPlayers), data.getIntExtra(Multiplayer.EXTRA_MAX_AUTOMATCH_PLAYERS, this.maxPlayers), data.getStringArrayListExtra(Games.EXTRA_PLAYER_IDS));
                return;
            }
            if (resultCode == 0) {
                setResult(-6);
            } else if (resultCode == 10001) {
                setResult(-3);
            } else {
                Log.d(TAG, "onActivityResult unknown resultCode: " + resultCode);
                setResult(-2);
            }
        }
    }

    protected int getMinPlayers() {
        return this.minPlayers;
    }

    protected int getMaxPlayers() {
        return this.maxPlayers;
    }

    void setResult(int status, int minAutomatchingPlayers, int maxAutomatchingPlayers, List<String> playerIdsToInvite) {
        Result result = new Result(status, minAutomatchingPlayers, maxAutomatchingPlayers, playerIdsToInvite);
        this.resultTaskSource.setResult(result);
        HelperFragment.finishRequest(this);
    }

    void setResult(int status) {
        setResult(status, 0, 0, null);
    }

    void setFailure(Exception e) {
        this.resultTaskSource.setException(e);
        HelperFragment.finishRequest(this);
    }
}
