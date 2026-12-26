package com.google.games.bridge;

import android.app.Activity;
import android.app.Fragment;
import android.app.FragmentTransaction;
import android.content.Intent;
import android.util.Log;
import android.view.View;
import com.google.android.gms.auth.api.signin.GoogleSignIn;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.auth.api.signin.GoogleSignInClient;
import com.google.android.gms.auth.api.signin.GoogleSignInOptions;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.games.multiplayer.realtime.Room;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;

/* JADX INFO: loaded from: classes.dex */
public class HelperFragment extends Fragment {
    private static final String FRAGMENT_TAG = "gpg.HelperFragment";
    static final int RC_CAPTURE_OVERLAY_UI = 9005;
    static final int RC_INBOX_UI = 9007;
    static final int RC_SELECT_OPPONENTS_UI = 9006;
    static final int RC_SELECT_SNAPSHOT_UI = 9004;
    static final int RC_SHOW_INVITATION_INBOX_UI = 9009;
    static final int RC_SHOW_REQUEST_PERMISSIONS_UI = 9010;
    static final int RC_SHOW_WAITING_ROOM_UI = 9008;
    static final int RC_SIGN_IN = 9002;
    static final int RC_SIMPLE_UI = 9003;
    private static final String TAG = "HelperFragment";
    private static HelperFragment helperFragment;
    private static final Object lock = new Object();
    private static boolean mStartUpSignInCheckPerformed = false;
    private static Request pendingRequest;
    private static Request runningRequest;

    interface Request {
        void onActivityResult(int i, int i2, Intent intent);

        void process(HelperFragment helperFragment);
    }

    public static PendingResult fetchToken(Activity parentActivity, boolean silent, boolean requestAuthCode, boolean requestEmail, boolean requestIdToken, String webClientId, boolean forceRefreshToken, String[] additionalScopes, boolean hidePopups, String accountName) {
        SignInRequest request = new SignInRequest(silent, requestAuthCode, requestEmail, requestIdToken, webClientId, forceRefreshToken, additionalScopes, hidePopups, accountName);
        if (!startRequest(parentActivity, request)) {
            request.setFailure(10);
        }
        return request.getPendingResponse();
    }

    public static Task<Integer> showAchievementUi(Activity parentActivity) {
        AchievementUiRequest request = new AchievementUiRequest();
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static void showCaptureOverlayUi(Activity parentActivity) {
        CaptureOverlayUiRequest request = new CaptureOverlayUiRequest();
        startRequest(parentActivity, request);
    }

    public static Task<Integer> showAllLeaderboardsUi(Activity parentActivity) {
        AllLeaderboardsUiRequest request = new AllLeaderboardsUiRequest();
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static Task<Integer> showLeaderboardUi(Activity parentActivity, String leaderboardId, int timeSpan) {
        LeaderboardUiRequest request = new LeaderboardUiRequest(leaderboardId, timeSpan);
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static Task<SelectSnapshotUiRequest.Result> showSelectSnapshotUi(Activity parentActivity, String title, boolean allowAddButton, boolean allowDelete, int maxSnapshots) {
        SelectSnapshotUiRequest request = new SelectSnapshotUiRequest(title, allowAddButton, allowDelete, maxSnapshots);
        if (!startRequest(parentActivity, request)) {
            request.setResult(-5);
        }
        return request.getTask();
    }

    public static Task<BaseSelectOpponentsUiRequest.Result> showRtmpSelectOpponentsUi(Activity parentActivity, int minOpponents, int maxOpponents) {
        RtmpSelectOpponentsUiRequest request = new RtmpSelectOpponentsUiRequest(minOpponents, maxOpponents);
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static Task<BaseSelectOpponentsUiRequest.Result> showTbmpSelectOpponentsUi(Activity parentActivity, int minOpponents, int maxOpponents) {
        TbmpSelectOpponentsUiRequest request = new TbmpSelectOpponentsUiRequest(minOpponents, maxOpponents);
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static Task<ShowWaitingRoomUiRequest.Result> showWaitingRoomUI(Activity parentActivity, Room room, int minParticipantsToStart) {
        ShowWaitingRoomUiRequest request = new ShowWaitingRoomUiRequest(room, minParticipantsToStart);
        if (!startRequest(parentActivity, request)) {
            request.setResult(-1, null);
        }
        return request.getTask();
    }

    public static Task<ShowInvitationInboxUIRequest.Result> showInvitationInboxUI(Activity parentActivity) {
        ShowInvitationInboxUIRequest request = new ShowInvitationInboxUIRequest();
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static Task<InboxUiRequest.Result> showInboxUi(Activity parentActivity) {
        InboxUiRequest request = new InboxUiRequest();
        if (!startRequest(parentActivity, request)) {
            request.setResult(-12);
        }
        return request.getTask();
    }

    public static Task<GoogleSignInAccount> showRequestPermissionsUi(Activity parentActivity, String[] scopes) {
        RequestPermissionsRequest request = new RequestPermissionsRequest(toScopeList(scopes));
        if (!startRequest(parentActivity, request)) {
            request.setFailure(-12);
        }
        return request.getTask();
    }

    public static boolean hasPermissions(Activity parentActivity, String[] scopes) {
        return GoogleSignIn.hasPermissions(getAccount(parentActivity), toScopeList(scopes));
    }

    private static Scope[] toScopeList(String[] scopeUris) {
        Scope[] scopes = new Scope[scopeUris.length];
        for (int i = 0; i < scopeUris.length; i++) {
            scopes[i] = new Scope(scopeUris[i]);
        }
        return scopes;
    }

    public static void signOut(Activity activity) {
        GoogleSignInClient signInClient = GoogleSignIn.getClient(activity, GoogleSignInOptions.DEFAULT_GAMES_SIGN_IN);
        signInClient.signOut().addOnSuccessListener(activity, new OnSuccessListener<Void>() { // from class: com.google.games.bridge.HelperFragment.2
            @Override // com.google.android.gms.tasks.OnSuccessListener
            public void onSuccess(Void v) {
                Log.d(HelperFragment.TAG, "signOut.onSuccess");
            }
        }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.HelperFragment.1
            @Override // com.google.android.gms.tasks.OnFailureListener
            public void onFailure(Exception exception) {
                Log.d(HelperFragment.TAG, "signOut.onFailure with " + exception.toString());
            }
        });
        synchronized (lock) {
            pendingRequest = null;
            runningRequest = null;
        }
    }

    private static boolean startRequest(Activity parentActivity, Request request) {
        boolean ok = false;
        synchronized (lock) {
            if (pendingRequest == null && runningRequest == null) {
                pendingRequest = request;
                ok = true;
            }
        }
        if (ok) {
            HelperFragment helperFragment2 = getHelperFragment(parentActivity);
            if (helperFragment2.isResumed()) {
                helperFragment2.processRequest();
            }
        }
        return ok;
    }

    private static HelperFragment getHelperFragment(Activity parentActivity) {
        HelperFragment fragment = (HelperFragment) parentActivity.getFragmentManager().findFragmentByTag(FRAGMENT_TAG);
        if (fragment == null) {
            try {
                Log.d(TAG, "Creating fragment");
                HelperFragment fragment2 = new HelperFragment();
                try {
                    FragmentTransaction trans = parentActivity.getFragmentManager().beginTransaction();
                    trans.add(fragment2, FRAGMENT_TAG);
                    trans.commit();
                    fragment = fragment2;
                } catch (Throwable th) {
                    th = th;
                    fragment = fragment2;
                    Log.e(TAG, "Cannot launch token fragment:" + th.getMessage(), th);
                    return null;
                }
            } catch (Throwable th2) {
                th = th2;
            }
        }
        return fragment;
    }

    private void processRequest() {
        synchronized (lock) {
            if (runningRequest == null) {
                Request request = pendingRequest;
                pendingRequest = null;
                runningRequest = request;
                if (request != null) {
                    request.process(this);
                }
            }
        }
    }

    @Override // android.app.Fragment
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        Request request;
        super.onActivityResult(requestCode, resultCode, data);
        synchronized (lock) {
            request = runningRequest;
        }
        if (request != null) {
            request.onActivityResult(requestCode, resultCode, data);
        }
    }

    @Override // android.app.Fragment
    public void onResume() {
        Log.d(TAG, "onResume called");
        super.onResume();
        if (helperFragment == null) {
            helperFragment = this;
        }
        processRequest();
    }

    static void finishRequest(Request request) {
        synchronized (lock) {
            if (runningRequest == request) {
                runningRequest = null;
            }
        }
    }

    public static GoogleSignInAccount getAccount(Activity activity) {
        return GoogleSignIn.getLastSignedInAccount(activity);
    }

    public static View createInvisibleView(Activity parentActivity) {
        View view = new View(parentActivity);
        view.setVisibility(4);
        view.setClickable(false);
        return view;
    }

    public static View getDecorView(Activity activity) {
        return activity.getWindow().getDecorView();
    }
}
