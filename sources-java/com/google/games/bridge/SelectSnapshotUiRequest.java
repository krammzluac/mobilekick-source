package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.GamesStatusCodes;
import com.google.android.gms.games.SnapshotsClient;
import com.google.android.gms.games.snapshot.SnapshotMetadata;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: loaded from: classes.dex */
class SelectSnapshotUiRequest implements HelperFragment.Request {
    static final int SELECT_UI_STATUS_AUTHENTICATION_ERROR = -3;
    static final int SELECT_UI_STATUS_GAME_SELECTED = 1;
    static final int SELECT_UI_STATUS_INTERNAL_ERROR = -1;
    static final int SELECT_UI_STATUS_UI_BUSY = -5;
    static final int SELECT_UI_STATUS_USER_CLOSED_UI = 2;
    private static final String TAG = "SelectSnapshotUiRequest";
    private boolean allowAddButton;
    private boolean allowDelete;
    private int maxSnapshots;
    private final TaskCompletionSource<Result> resultTaskSource = new TaskCompletionSource<>();
    private String title;

    public class Result {
        public SnapshotMetadata metadata;
        public int status;

        Result(int status, SnapshotMetadata metadata) {
            this.status = status;
            this.metadata = metadata;
        }
    }

    SelectSnapshotUiRequest(String title, boolean allowAddButton, boolean allowDelete, int maxSnapshots) {
        this.title = title;
        this.allowAddButton = allowAddButton;
        this.allowDelete = allowDelete;
        this.maxSnapshots = maxSnapshots;
    }

    Task<Result> getTask() {
        return this.resultTaskSource.getTask();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(final HelperFragment helperFragment) {
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        SnapshotsClient client = Games.getSnapshotsClient(activity, account);
        client.getSelectSnapshotIntent(this.title, this.allowAddButton, this.allowDelete, this.maxSnapshots).addOnSuccessListener(activity, new OnSuccessListener<Intent>() { // from class: com.google.games.bridge.SelectSnapshotUiRequest.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Intent intent) {
                Utils.startActivityForResult(helperFragment, intent, GamesStatusCodes.STATUS_VIDEO_UNEXPECTED_CAPTURE_ERROR);
            }
        }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.SelectSnapshotUiRequest.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception e) {
                SelectSnapshotUiRequest.this.setFailure(e);
            }
        });
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9004) {
            if (resultCode == -1) {
                setResult(1, (SnapshotMetadata) data.getParcelableExtra("com.google.android.gms.games.SNAPSHOT_METADATA"));
                return;
            }
            if (resultCode == 0) {
                setResult(2);
            } else if (resultCode == 10001) {
                setResult(-3);
            } else {
                Log.d(TAG, "onActivityResult unknown resultCode: " + resultCode);
                setResult(-1);
            }
        }
    }

    void setResult(int status, SnapshotMetadata metadata) {
        Result result = new Result(status, metadata);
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
