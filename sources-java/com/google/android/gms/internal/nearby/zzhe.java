package com.google.android.gms.internal.nearby;

import android.content.ContentResolver;
import android.database.Cursor;
import android.net.Uri;
import android.util.Log;
import java.util.HashMap;
import java.util.Map;
import java.util.TreeMap;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.regex.Pattern;

/* JADX INFO: loaded from: classes.dex */
public class zzhe {
    private static HashMap<String, String> zzjr;
    private static Object zzjw;
    private static boolean zzjx;
    private static final Uri CONTENT_URI = Uri.parse("content://com.google.android.gsf.gservices");
    private static final Uri zzjn = Uri.parse("content://com.google.android.gsf.gservices/prefix");
    private static final Pattern zzjo = Pattern.compile("^(1|true|t|on|yes|y)$", 2);
    private static final Pattern zzjp = Pattern.compile("^(0|false|f|off|no|n)$", 2);
    private static final AtomicBoolean zzjq = new AtomicBoolean();
    private static final HashMap<String, Boolean> zzjs = new HashMap<>();
    private static final HashMap<String, Integer> zzjt = new HashMap<>();
    private static final HashMap<String, Long> zzju = new HashMap<>();
    private static final HashMap<String, Float> zzjv = new HashMap<>();
    private static String[] zzjy = new String[0];

    private static <T> T zza(HashMap<String, T> map, String str, T t) {
        synchronized (zzhe.class) {
            if (!map.containsKey(str)) {
                return null;
            }
            T t2 = map.get(str);
            if (t2 == null) {
                t2 = t;
            }
            return t2;
        }
    }

    /* JADX WARN: Code duplicated, block: B:29:0x0060 A[Catch: all -> 0x005d, DONT_GENERATE, TRY_ENTER, TryCatch #1 {, blocks: (B:4:0x0006, B:6:0x0013, B:9:0x001e, B:11:0x0020, B:13:0x0026, B:15:0x002e, B:17:0x0032, B:29:0x0060, B:19:0x003a, B:21:0x0050, B:24:0x005b, B:31:0x0062, B:32:0x0065), top: B:56:0x0006 }] */
    /* JADX WARN: Code duplicated, block: B:37:0x007b A[Catch: all -> 0x00a0, TRY_LEAVE, TryCatch #0 {all -> 0x00a0, blocks: (B:35:0x0075, B:41:0x0086, B:43:0x008c, B:46:0x0094, B:37:0x007b), top: B:55:0x0075 }] */
    /* JADX WARN: Code duplicated, block: B:39:0x0081 A[DONT_GENERATE] */
    private static String zza(ContentResolver contentResolver, String str, String str2) {
        String str3 = null;
        synchronized (zzhe.class) {
            zza(contentResolver);
            Object obj = zzjw;
            if (zzjr.containsKey(str)) {
                String str4 = zzjr.get(str);
                str3 = str4 != null ? str4 : null;
            } else {
                for (String str5 : zzjy) {
                    if (str.startsWith(str5)) {
                        if (!zzjx || zzjr.isEmpty()) {
                            zzjr.putAll(zza(contentResolver, zzjy));
                            zzjx = true;
                            if (zzjr.containsKey(str)) {
                                String str6 = zzjr.get(str);
                                str3 = str6 != null ? str6 : null;
                            }
                        }
                    }
                }
                Cursor cursorQuery = contentResolver.query(CONTENT_URI, null, null, new String[]{str}, null);
                if (cursorQuery != null) {
                    try {
                        if (cursorQuery.moveToFirst()) {
                            String string = cursorQuery.getString(1);
                            if (string != null && string.equals(null)) {
                                string = null;
                            }
                            zza(obj, str, string);
                            str3 = string != null ? string : null;
                        } else {
                            zza(obj, str, (String) null);
                        }
                    } finally {
                        if (cursorQuery != null) {
                            cursorQuery.close();
                        }
                    }
                } else {
                    zza(obj, str, (String) null);
                }
            }
        }
        return str3;
    }

    private static Map<String, String> zza(ContentResolver contentResolver, String... strArr) {
        Cursor cursorQuery = contentResolver.query(zzjn, null, null, strArr, null);
        TreeMap treeMap = new TreeMap();
        if (cursorQuery != null) {
            while (cursorQuery.moveToNext()) {
                try {
                    treeMap.put(cursorQuery.getString(0), cursorQuery.getString(1));
                } catch (Throwable th) {
                    cursorQuery.close();
                    throw th;
                }
            }
            cursorQuery.close();
        }
        return treeMap;
    }

    private static void zza(ContentResolver contentResolver) {
        if (zzjr == null) {
            zzjq.set(false);
            zzjr = new HashMap<>();
            zzjw = new Object();
            zzjx = false;
            contentResolver.registerContentObserver(CONTENT_URI, true, new zzhf(null));
            return;
        }
        if (zzjq.getAndSet(false)) {
            zzjr.clear();
            zzjs.clear();
            zzjt.clear();
            zzju.clear();
            zzjv.clear();
            zzjw = new Object();
            zzjx = false;
        }
    }

    private static void zza(Object obj, String str, String str2) {
        synchronized (zzhe.class) {
            if (obj == zzjw) {
                zzjr.put(str, str2);
            }
        }
    }

    public static boolean zza(ContentResolver contentResolver, String str, boolean z) {
        boolean z2 = true;
        Object objZzb = zzb(contentResolver);
        Boolean bool = (Boolean) zza((HashMap<String, boolean>) zzjs, str, true);
        if (bool != null) {
            return bool.booleanValue();
        }
        String strZza = zza(contentResolver, str, (String) null);
        if (strZza != null && !strZza.equals("")) {
            if (zzjo.matcher(strZza).matches()) {
                bool = true;
            } else if (zzjp.matcher(strZza).matches()) {
                bool = false;
                z2 = false;
            } else {
                Log.w("Gservices", "attempt to read gservices key " + str + " (value \"" + strZza + "\") as boolean");
            }
        }
        HashMap<String, Boolean> map = zzjs;
        synchronized (zzhe.class) {
            if (objZzb == zzjw) {
                map.put(str, bool);
                zzjr.remove(str);
            }
        }
        return z2;
    }

    private static Object zzb(ContentResolver contentResolver) {
        Object obj;
        synchronized (zzhe.class) {
            zza(contentResolver);
            obj = zzjw;
        }
        return obj;
    }
}
