package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.RealTimeMultiplayerClient;
import com.google.android.gms.games.multiplayer.Multiplayer;
import com.google.android.gms.games.multiplayer.realtime.Room;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: loaded from: classes.dex */
class ShowWaitingRoomUiRequest implements HelperFragment.Request {
    private static final String TAG = "ShowWaitingRoomRequest";
    static final int UI_STATUS_BUSY = -1;
    static final int UI_STATUS_CANCELLED = 2;
    static final int UI_STATUS_INVALID_ROOM = 4;
    static final int UI_STATUS_LEFT_ROOM = 3;
    static final int UI_STATUS_VALID = 1;
    private int minParticipantsToStart;
    private final TaskCompletionSource<Result> resultTaskSource = new TaskCompletionSource<>();
    private Room room;

    ShowWaitingRoomUiRequest(Room room, int minParticipantsToStart) {
        this.room = room;
        this.minParticipantsToStart = minParticipantsToStart;
    }

    public class Result {
        public Room room;
        public int status;

        Result(int status, Room room) {
            this.status = status;
            this.room = room;
        }
    }

    Task<Result> getTask() {
        return this.resultTaskSource.getTask();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(final HelperFragment helperFragment) {
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        RealTimeMultiplayerClient client = Games.getRealTimeMultiplayerClient(activity, account);
        client.getWaitingRoomIntent(this.room, this.minParticipantsToStart).addOnSuccessListener(activity, new OnSuccessListener<Intent>() { // from class: com.google.games.bridge.ShowWaitingRoomUiRequest.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Intent intent) {
                Utils.startActivityForResult(helperFragment, intent, 9008);
            }
        }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.ShowWaitingRoomUiRequest.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception e) {
                ShowWaitingRoomUiRequest.this.setFailure(e);
            }
        });
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9008) {
            Room room = (Room) data.getParcelableExtra(Multiplayer.EXTRA_ROOM);
            if (resultCode == -1) {
                setResult(1, room);
                return;
            }
            if (resultCode == 0) {
                setResult(2, room);
                return;
            }
            if (resultCode == 10005) {
                setResult(3, room);
            } else if (resultCode == 10008) {
                setResult(4, room);
            } else {
                Log.d(TAG, "onActivityResult unknown resultCode: " + resultCode);
                setResult(-2, room);
            }
        }
    }

    void setResult(int status, Room room) {
        Result result = new Result(status, room);
        this.resultTaskSource.setResult(result);
        HelperFragment.finishRequest(this);
    }

    void setFailure(Exception e) {
        this.resultTaskSource.setException(e);
        HelperFragment.finishRequest(this);
    }
}
