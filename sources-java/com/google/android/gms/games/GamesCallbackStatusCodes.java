package com.google.android.gms.games;

import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class GamesCallbackStatusCodes {

    @Deprecated
    public static final int CLIENT_RECONNECT_REQUIRED = 2;
    public static final int INTERNAL_ERROR = 1;
    public static final int MULTIPLAYER_DISABLED = 6003;
    public static final int OK = 0;
    public static final int REAL_TIME_CONNECTION_FAILED = 7000;
    public static final int REAL_TIME_MESSAGE_SEND_FAILED = 7001;
    public static final int REAL_TIME_ROOM_NOT_JOINED = 7004;

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    @Retention(RetentionPolicy.SOURCE)
    public @interface OnJoinedRoomStatusCodes {
    }

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    @Retention(RetentionPolicy.SOURCE)
    public @interface OnLeftRoomStatusCodes {
    }

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    @Retention(RetentionPolicy.SOURCE)
    public @interface OnRealTimeMessageSentStatusCodes {
    }

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    @Retention(RetentionPolicy.SOURCE)
    public @interface OnRoomConnectedStatusCodes {
    }

    /* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
    @Retention(RetentionPolicy.SOURCE)
    public @interface OnRoomCreatedStatusCodes {
    }

    public static String getStatusCodeString(int i) {
        switch (i) {
            case 0:
                return "OK";
            case 1:
                return "INTERNAL_ERROR";
            case 2:
                return "CLIENT_RECONNECT_REQUIRED";
            case 6003:
                return "MULTIPLAYER_DISABLED";
            case 7000:
                return "REAL_TIME_CONNECTION_FAILED";
            case 7001:
                return "REAL_TIME_MESSAGE_SEND_FAILED";
            case 7004:
                return "REAL_TIME_ROOM_NOT_JOINED";
            default:
                return new StringBuilder(47).append("unknown games callback status code: ").append(i).toString();
        }
    }

    private GamesCallbackStatusCodes() {
    }
}
