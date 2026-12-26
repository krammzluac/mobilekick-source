package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.VideosClient;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;

/* JADX INFO: loaded from: classes.dex */
class CaptureOverlayUiRequest implements HelperFragment.Request {
    private static final String TAG = "CaptureOverlayUiRequest";

    CaptureOverlayUiRequest() {
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(final HelperFragment helperFragment) {
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        VideosClient client = Games.getVideosClient(activity, account);
        client.getCaptureOverlayIntent().addOnSuccessListener(activity, new OnSuccessListener<Intent>() { // from class: com.google.games.bridge.CaptureOverlayUiRequest.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Intent intent) {
                Utils.startActivityForResult(helperFragment, intent, 9005);
                HelperFragment helperFragment2 = helperFragment;
                HelperFragment.finishRequest(CaptureOverlayUiRequest.this);
            }
        }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.CaptureOverlayUiRequest.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception e) {
                Log.d(CaptureOverlayUiRequest.TAG, "Show CaptureOverlay UI failed");
            }
        });
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
    }
}
