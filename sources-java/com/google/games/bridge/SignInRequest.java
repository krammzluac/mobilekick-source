package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import com.google.android.gms.auth.api.Auth;
import com.google.android.gms.auth.api.signin.GoogleSignIn;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.auth.api.signin.GoogleSignInClient;
import com.google.android.gms.auth.api.signin.GoogleSignInOptions;
import com.google.android.gms.auth.api.signin.GoogleSignInResult;
import com.google.android.gms.auth.api.signin.GoogleSignInStatusCodes;
import com.google.android.gms.common.api.ApiException;
import com.google.android.gms.common.api.PendingResult;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.games.Games;
import com.google.android.gms.games.GamesStatusCodes;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.OnFailureListener;
import com.google.android.gms.tasks.OnSuccessListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: loaded from: classes.dex */
class SignInRequest implements HelperFragment.Request {
    private static final String TAG = "SignInRequest";
    private final String accountName;
    private final boolean doAuthCode;
    private final boolean doEmail;
    private final boolean doIdToken;
    private final boolean forceRefresh;
    private HelperFragment helperFragment;
    private final boolean hidePopups;
    private final Scope[] scopes;
    private final boolean silent;
    private final String webClientId;
    private final TaskCompletionSource<GoogleSignInAccount> resultTaskSource = new TaskCompletionSource<>();
    private final TokenPendingResult pendingResponse = new TokenPendingResult();

    public SignInRequest(boolean silent, boolean fetchAuthCode, boolean fetchEmail, boolean fetchIdToken, String webClientId, boolean forceRefresh, String[] oAuthScopes, boolean hidePopups, String accountName) {
        this.silent = silent;
        this.doAuthCode = fetchAuthCode;
        this.doEmail = fetchEmail;
        this.doIdToken = fetchIdToken;
        this.webClientId = webClientId;
        this.forceRefresh = forceRefresh;
        this.hidePopups = hidePopups;
        this.accountName = accountName;
        if (oAuthScopes != null && oAuthScopes.length > 0) {
            this.scopes = new Scope[oAuthScopes.length];
            for (int i = 0; i < oAuthScopes.length; i++) {
                this.scopes[i] = new Scope(oAuthScopes[i]);
            }
            return;
        }
        this.scopes = null;
    }

    public Task<GoogleSignInAccount> getTask() {
        return this.resultTaskSource.getTask();
    }

    public PendingResult<TokenResult> getPendingResponse() {
        return this.pendingResponse;
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(HelperFragment helperFragment) {
        this.helperFragment = helperFragment;
        signIn();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9002) {
            GoogleSignInResult result = Auth.GoogleSignInApi.getSignInResultFromIntent(data);
            if (result != null && result.isSuccess()) {
                GoogleSignInAccount account = result.getSignInAccount();
                setSuccess(account);
            } else if (resultCode == 0) {
                setFailure(16);
            } else if (result != null) {
                Log.e(TAG, "GoogleSignInResult error status code: " + result.getStatus());
                setFailure(result.getStatus().getStatusCode());
            } else {
                Log.e(TAG, "Google SignIn Result is null, resultCode is " + resultCode + "(" + GoogleSignInStatusCodes.getStatusCodeString(resultCode) + ")");
                setFailure(13);
            }
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void signIn() {
        Log.d(TAG, "signIn");
        final GoogleSignInClient signInClient = buildClient();
        if (signInClient != null) {
            Activity activity = this.helperFragment.getActivity();
            Log.d(TAG, "canReuseAccount: " + canReuseAccount());
            if (canReuseAccount()) {
                final GoogleSignInAccount account = GoogleSignIn.getLastSignedInAccount(activity);
                Log.d(TAG, "lastSignedInAccount is " + (account != null ? "not null" : "null"));
                if (GoogleSignIn.hasPermissions(account, this.scopes)) {
                    Log.d(TAG, "Checking the last signed-in account if it can be used.");
                    Games.getGamesClient(activity, account).getAppId().addOnCompleteListener(new OnCompleteListener<String>() { // from class: com.google.games.bridge.SignInRequest.1
                        @Override // com.google.android.gms.tasks.OnCompleteListener
                        public void onComplete(Task<String> task) {
                            if (task.isSuccessful()) {
                                Log.d(SignInRequest.TAG, "Signed-in with the last signed-in account.");
                                SignInRequest.this.setSuccess(account);
                            } else {
                                Log.d(SignInRequest.TAG, "getAppId task is not successful.Trying to sign out.");
                                signInClient.signOut().addOnCompleteListener(new OnCompleteListener<Void>() { // from class: com.google.games.bridge.SignInRequest.1.1
                                    @Override // com.google.android.gms.tasks.OnCompleteListener
                                    public void onComplete(Task<Void> task2) {
                                        if (task2.isSuccessful()) {
                                            Log.d(SignInRequest.TAG, "Can't reuse the last signed-in account. Second attempt after sign out.");
                                            SignInRequest.this.signIn();
                                        } else {
                                            Log.e(SignInRequest.TAG, "Can't reuse the last signed-in account and sign out failed.");
                                            SignInRequest.this.setFailure(4);
                                        }
                                    }
                                });
                            }
                        }
                    });
                    return;
                }
            }
            Log.d(TAG, "signInClient.silentSignIn");
            signInClient.silentSignIn().addOnSuccessListener(activity, new OnSuccessListener<GoogleSignInAccount>() { // from class: com.google.games.bridge.SignInRequest.3
                @Override // com.google.android.gms.tasks.OnSuccessListener
                public void onSuccess(GoogleSignInAccount result) {
                    Log.d(SignInRequest.TAG, "silentSignIn.onSuccess");
                    SignInRequest.this.setSuccess(result);
                }
            }).addOnFailureListener(activity, new OnFailureListener() { // from class: com.google.games.bridge.SignInRequest.2
                @Override // com.google.android.gms.tasks.OnFailureListener
                public void onFailure(Exception exception) {
                    Log.d(SignInRequest.TAG, "silentSignIn.onFailure");
                    int statusCode = 8;
                    if (exception instanceof ApiException) {
                        statusCode = ((ApiException) exception).getStatusCode();
                    }
                    if (statusCode == 4 || statusCode == 8 || statusCode == 6) {
                        if (!SignInRequest.this.silent) {
                            Intent signInIntent = signInClient.getSignInIntent();
                            SignInRequest.this.helperFragment.startActivityForResult(signInIntent, GamesStatusCodes.STATUS_VIDEO_PERMISSION_ERROR);
                            return;
                        } else {
                            Log.i(SignInRequest.TAG, "Sign-in failed. Run in silent mode and UI sign-in required.");
                            SignInRequest.this.setFailure(4);
                            return;
                        }
                    }
                    Log.e(SignInRequest.TAG, "Sign-in failed with status code: " + statusCode);
                    SignInRequest.this.setFailure(statusCode);
                }
            });
        }
    }

    private GoogleSignInClient buildClient() {
        Log.d(TAG, "Building client for: " + this);
        GoogleSignInOptions.Builder builder = new GoogleSignInOptions.Builder();
        if (this.doAuthCode) {
            if (!getWebClientId().isEmpty() && !getWebClientId().equals("__WEB_CLIENTID__")) {
                builder.requestServerAuthCode(getWebClientId(), this.forceRefresh);
            } else {
                Log.e(TAG, "Web client ID is needed for Auth Code");
                setFailure(10);
                return null;
            }
        }
        if (this.doEmail) {
            builder.requestEmail();
        }
        if (this.doIdToken) {
            if (!getWebClientId().isEmpty() && !getWebClientId().equals("__WEB_CLIENTID__")) {
                builder.requestIdToken(getWebClientId());
            } else {
                Log.e(TAG, "Web client ID is needed for ID Token");
                setFailure(10);
                return null;
            }
        }
        if (this.scopes != null) {
            for (Scope s : this.scopes) {
                builder.requestScopes(s, new Scope[0]);
            }
        }
        if (this.hidePopups) {
            Log.d(TAG, "hiding popup views for games API");
            builder.addExtension(Games.GamesOptions.builder().setShowConnectingPopup(false).build());
        }
        if (this.accountName != null && !this.accountName.isEmpty()) {
            builder.setAccountName(this.accountName);
        }
        GoogleSignInOptions options = builder.build();
        return GoogleSignIn.getClient(this.helperFragment.getActivity(), options);
    }

    private boolean canReuseAccount() {
        return (this.doAuthCode || this.doIdToken) ? false : true;
    }

    private String getWebClientId() {
        return this.webClientId == null ? "" : this.webClientId;
    }

    void setFailure(int code) {
        Log.e(TAG, "Setting result error status code to: " + code);
        this.pendingResponse.setStatus(code);
        this.resultTaskSource.setException(new ApiException(new Status(code)));
        HelperFragment.finishRequest(this);
    }

    /* JADX INFO: Access modifiers changed from: private */
    public void setSuccess(GoogleSignInAccount account) {
        this.resultTaskSource.setResult(account);
        this.pendingResponse.setAccount(account);
        this.pendingResponse.setStatus(0);
        HelperFragment.finishRequest(this);
    }

    public String toString() {
        return Integer.toHexString(hashCode()) + " (a:" + this.doAuthCode + " e:" + this.doEmail + " i:" + this.doIdToken + " wc: " + this.webClientId + " f: " + this.forceRefresh + ")";
    }
}
