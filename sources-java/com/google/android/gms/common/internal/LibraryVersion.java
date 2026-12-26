package com.google.android.gms.common.internal;

import androidx.annotation.NonNull;
import com.google.android.gms.common.annotation.KeepForSdk;
import com.google.android.gms.common.util.VisibleForTesting;
import com.unity3d.ads.metadata.MediationMetaData;
import java.io.IOException;
import java.io.InputStream;
import java.util.Properties;
import java.util.concurrent.ConcurrentHashMap;

/* JADX INFO: compiled from: com.google.android.gms:play-services-basement@@17.1.1 */
/* JADX INFO: loaded from: classes.dex */
@KeepForSdk
public class LibraryVersion {
    private static final GmsLogger zzfc = new GmsLogger("LibraryVersion", "");
    private static LibraryVersion zzfd = new LibraryVersion();
    private ConcurrentHashMap<String, String> zzfe = new ConcurrentHashMap<>();

    @KeepForSdk
    public static LibraryVersion getInstance() {
        return zzfd;
    }

    @VisibleForTesting
    protected LibraryVersion() {
    }

    @KeepForSdk
    public String getVersion(@NonNull String str) {
        String str2;
        Preconditions.checkNotEmpty(str, "Please provide a valid libraryName");
        if (this.zzfe.containsKey(str)) {
            return this.zzfe.get(str);
        }
        Properties properties = new Properties();
        try {
            InputStream resourceAsStream = LibraryVersion.class.getResourceAsStream(String.format("/%s.properties", str));
            if (resourceAsStream != null) {
                properties.load(resourceAsStream);
                String property = properties.getProperty(MediationMetaData.KEY_VERSION, null);
                zzfc.v("LibraryVersion", new StringBuilder(String.valueOf(str).length() + 12 + String.valueOf(property).length()).append(str).append(" version is ").append(property).toString());
                str2 = property;
            } else {
                GmsLogger gmsLogger = zzfc;
                String strValueOf = String.valueOf(str);
                gmsLogger.w("LibraryVersion", strValueOf.length() != 0 ? "Failed to get app version for libraryName: ".concat(strValueOf) : new String("Failed to get app version for libraryName: "));
                str2 = null;
            }
        } catch (IOException e) {
            GmsLogger gmsLogger2 = zzfc;
            String strValueOf2 = String.valueOf(str);
            gmsLogger2.e("LibraryVersion", strValueOf2.length() != 0 ? "Failed to get app version for libraryName: ".concat(strValueOf2) : new String("Failed to get app version for libraryName: "), e);
            str2 = null;
        }
        if (str2 == null) {
            str2 = "UNKNOWN";
            zzfc.d("LibraryVersion", ".properties file is dropped during release process. Failure to read app version isexpected druing Google internal testing where locally-built libraries are used");
        }
        this.zzfe.put(str, str2);
        return str2;
    }
}
