package com.google.games.bridge;

import android.app.Activity;
import android.content.Intent;
import com.google.android.gms.auth.api.Auth;
import com.google.android.gms.auth.api.signin.GoogleSignIn;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.auth.api.signin.GoogleSignInOptions;
import com.google.android.gms.auth.api.signin.GoogleSignInResult;
import com.google.android.gms.common.api.ApiException;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import java.util.ArrayList;

/* JADX INFO: loaded from: classes.dex */
class RequestPermissionsRequest implements HelperFragment.Request {
    private static final String TAG = "RequestPermissions";
    private HelperFragment helperFragment;
    private final TaskCompletionSource<GoogleSignInAccount> resultTaskSource = new TaskCompletionSource<>();
    private Scope[] scopes;

    public RequestPermissionsRequest(Scope[] scopes) {
        this.scopes = scopes;
    }

    Task<GoogleSignInAccount> getTask() {
        return this.resultTaskSource.getTask();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void process(HelperFragment helperFragment) {
        this.helperFragment = helperFragment;
        Activity activity = helperFragment.getActivity();
        GoogleSignInAccount account = HelperFragment.getAccount(activity);
        Scope[] unauthorizedScopes = getUnauthorizedScopes(account, this.scopes);
        if (unauthorizedScopes.length == 0) {
            setSuccess(GoogleSignIn.getAccountForScopes(activity, this.scopes[0], this.scopes));
        } else {
            Intent intent = getSignInIntentForAccountAndScopes(activity, account, unauthorizedScopes);
            helperFragment.startActivityForResult(intent, 9010);
        }
    }

    private Scope[] getUnauthorizedScopes(GoogleSignInAccount account, Scope[] scopes) {
        ArrayList<Scope> unauthorizedScopes = new ArrayList<>();
        for (Scope scope : scopes) {
            if (!GoogleSignIn.hasPermissions(account, scope)) {
                unauthorizedScopes.add(scope);
            }
        }
        return (Scope[]) unauthorizedScopes.toArray(new Scope[unauthorizedScopes.size()]);
    }

    private static Intent getSignInIntentForAccountAndScopes(Activity activity, GoogleSignInAccount account, Scope... scopes) {
        GoogleSignInOptions.Builder optionsBuilder = new GoogleSignInOptions.Builder();
        if (scopes.length > 0) {
            optionsBuilder.requestScopes(scopes[0], scopes);
        }
        if (account != null && account.getEmail() != null) {
            optionsBuilder.setAccountName(account.getEmail());
        }
        return GoogleSignIn.getClient(activity, optionsBuilder.build()).getSignInIntent();
    }

    @Override // com.google.games.bridge.HelperFragment.Request
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        if (requestCode == 9010) {
            GoogleSignInResult result = Auth.GoogleSignInApi.getSignInResultFromIntent(data);
            if (result != null && result.isSuccess()) {
                GoogleSignInAccount account = GoogleSignIn.getAccountForScopes(this.helperFragment.getActivity(), this.scopes[0], this.scopes);
                setSuccess(account);
            } else {
                if (resultCode == 0) {
                    if (result != null) {
                        setFailure(result.getStatus().getStatusCode());
                        return;
                    } else {
                        setFailure(16);
                        return;
                    }
                }
                if (result != null) {
                    setFailure(result.getStatus().getStatusCode());
                } else {
                    setFailure(13);
                }
            }
        }
    }

    void setFailure(int code) {
        this.resultTaskSource.setException(new ApiException(new Status(code)));
        HelperFragment.finishRequest(this);
    }

    private void setSuccess(GoogleSignInAccount account) {
        this.resultTaskSource.setResult(account);
        HelperFragment.finishRequest(this);
    }
}
