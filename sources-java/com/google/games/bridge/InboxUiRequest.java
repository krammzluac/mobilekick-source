package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.TurnBasedMultiplayerClient;
import com.google.android.gms.games.multiplayer.Multiplayer;
import com.google.android.gms.games.multiplayer.turnbased.TurnBasedMatch;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: loaded from: classes.dex */
class InboxUiRequest implements HelperFragment.Request {
    private static final String TAG = "SimpleUiRequest";
    private final TaskCompletionSource<Result> resultTaskSource = new TaskCompletionSource<>();

    InboxUiRequest() {
    }

    public class Result {
        public int status;
        public TurnBasedMatch turnBasedMatch;

        Result(int status, TurnBasedMatch turnBasedMatch) {
            this.status = status;
            this.turnBasedMatch = turnBasedMatch;
        }
    }

    public Task<Result> getTask() {
        return this.resultTaskSource.getTask();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(final HelperFragment helperFragment) {
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        TurnBasedMultiplayerClient client = Games.getTurnBasedMultiplayerClient(activity, account);
        client.getInboxIntent().addOnSuccessListener(activity, new OnSuccessListener<Intent>() { // from class: com.google.games.bridge.InboxUiRequest.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Intent intent) {
                Utils.startActivityForResult(helperFragment, intent, 9007);
            }
        }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.InboxUiRequest.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception e) {
                InboxUiRequest.this.setFailure(e);
            }
        });
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9007) {
            if (resultCode == -1) {
                setResult(1, (TurnBasedMatch) data.getParcelableExtra(Multiplayer.EXTRA_TURN_BASED_MATCH));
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

    void setResult(int status, TurnBasedMatch turnBasedMatch) {
        Result result = new Result(status, turnBasedMatch);
        this.resultTaskSource.setResult(result);
        HelperFragment.finishRequest(this);
    }

    void setResult(int result) {
        setResult(result, null);
    }

    void setFailure(Exception e) {
        this.resultTaskSource.setException(e);
        HelperFragment.finishRequest(this);
    }
}
