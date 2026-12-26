package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.GamesStatusCodes;
import com.google.android.gms.games.InvitationsClient;
import com.google.android.gms.games.multiplayer.Invitation;
import com.google.android.gms.games.multiplayer.Multiplayer;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: loaded from: classes.dex */
class ShowInvitationInboxUIRequest implements HelperFragment.Request {
    private static final String TAG = "ShowInvitationInboxUI";
    private final TaskCompletionSource<Result> resultTaskSource = new TaskCompletionSource<>();

    public class Result {
        public Invitation invitation;
        public int status;

        Result(int status, Invitation invitation) {
            this.status = status;
            this.invitation = invitation;
        }
    }

    Task<Result> getTask() {
        return this.resultTaskSource.getTask();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(final HelperFragment helperFragment) {
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        InvitationsClient client = Games.getInvitationsClient(activity, account);
        client.getInvitationInboxIntent().addOnSuccessListener(activity, new OnSuccessListener<Intent>() { // from class: com.google.games.bridge.ShowInvitationInboxUIRequest.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Intent intent) {
                Utils.startActivityForResult(helperFragment, intent, GamesStatusCodes.STATUS_VIDEO_OUT_OF_DISK_SPACE);
            }
        }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.ShowInvitationInboxUIRequest.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception e) {
                ShowInvitationInboxUIRequest.this.setFailure(e);
            }
        });
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9009) {
            if (resultCode == -1) {
                Invitation invitation = (Invitation) data.getParcelableExtra(Multiplayer.EXTRA_INVITATION);
                setResult(1, invitation);
            } else if (resultCode == 0) {
                setResult(-6);
            } else if (resultCode == 10001) {
                setResult(-3);
            } else {
                Log.d(TAG, "onActivityResult unknown resultCode: " + resultCode);
                setResult(-2);
            }
        }
    }

    void setResult(int status, Invitation invitation) {
        Result result = new Result(status, invitation);
        this.resultTaskSource.setResult(result);
        HelperFragment.finishRequest(this);
    }

    void setResult(int status) {
        setResult(status, null);
    }

    void setFailure(Exception e) {
        this.resultTaskSource.setException(e);
        HelperFragment.finishRequest(this);
    }
}
