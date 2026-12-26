package com.google.android.gms.games.multiplayer.turnbased;

import android.os.Bundle;
import com.google.android.gms.common.data.DataHolder;
import com.google.android.gms.games.internal.zzaz;
import com.google.android.gms.games.multiplayer.InvitationBuffer;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class LoadMatchesResponse {
    private final InvitationBuffer zzqi;
    private final TurnBasedMatchBuffer zzqj;
    private final TurnBasedMatchBuffer zzqk;
    private final TurnBasedMatchBuffer zzql;

    public LoadMatchesResponse(Bundle bundle) {
        DataHolder dataHolderZza = zza(bundle, 0);
        if (dataHolderZza != null) {
            this.zzqi = new InvitationBuffer(dataHolderZza);
        } else {
            this.zzqi = null;
        }
        DataHolder dataHolderZza2 = zza(bundle, 1);
        if (dataHolderZza2 != null) {
            this.zzqj = new TurnBasedMatchBuffer(dataHolderZza2);
        } else {
            this.zzqj = null;
        }
        DataHolder dataHolderZza3 = zza(bundle, 2);
        if (dataHolderZza3 != null) {
            this.zzqk = new TurnBasedMatchBuffer(dataHolderZza3);
        } else {
            this.zzqk = null;
        }
        DataHolder dataHolderZza4 = zza(bundle, 3);
        if (dataHolderZza4 != null) {
            this.zzql = new TurnBasedMatchBuffer(dataHolderZza4);
        } else {
            this.zzql = null;
        }
    }

    private static DataHolder zza(Bundle bundle, int i) {
        String str;
        switch (i) {
            case 0:
                str = "TURN_STATUS_INVITED";
                break;
            case 1:
                str = "TURN_STATUS_MY_TURN";
                break;
            case 2:
                str = "TURN_STATUS_THEIR_TURN";
                break;
            case 3:
                str = "TURN_STATUS_COMPLETE";
                break;
            default:
                zzaz.e("MatchTurnStatus", new StringBuilder(38).append("Unknown match turn status: ").append(i).toString());
                str = "TURN_STATUS_UNKNOWN";
                break;
        }
        if (!bundle.containsKey(str)) {
            return null;
        }
        return (DataHolder) bundle.getParcelable(str);
    }

    public final InvitationBuffer getInvitations() {
        return this.zzqi;
    }

    public final TurnBasedMatchBuffer getMyTurnMatches() {
        return this.zzqj;
    }

    public final TurnBasedMatchBuffer getTheirTurnMatches() {
        return this.zzqk;
    }

    public final TurnBasedMatchBuffer getCompletedMatches() {
        return this.zzql;
    }

    @Deprecated
    public final void close() {
        release();
    }

    public final void release() {
        if (this.zzqi != null) {
            this.zzqi.release();
        }
        if (this.zzqj != null) {
            this.zzqj.release();
        }
        if (this.zzqk != null) {
            this.zzqk.release();
        }
        if (this.zzql != null) {
            this.zzql.release();
        }
    }

    public final boolean hasData() {
        if (this.zzqi != null && this.zzqi.getCount() > 0) {
            return true;
        }
        if (this.zzqj != null && this.zzqj.getCount() > 0) {
            return true;
        }
        if (this.zzqk == null || this.zzqk.getCount() <= 0) {
            return this.zzql != null && this.zzql.getCount() > 0;
        }
        return true;
    }
}
