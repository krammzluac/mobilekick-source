package com.unity.purchasing.common;

import com.unity3d.ads.metadata.InAppPurchaseMetaData;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
public class PurchaseFailedEvent {
    public static String jsonEncodePurchaseFailure(String productId, PurchaseFailureReason reason, String message) {
        JSONObject json = new JSONObject();
        try {
            json.put(InAppPurchaseMetaData.KEY_PRODUCT_ID, productId);
            json.put("reason", reason);
            json.put("message", message);
            return json.toString();
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
    }
}
