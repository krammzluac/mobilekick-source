package com.unity3d.player;

import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.CookieHandler;
import java.net.CookieManager;
import java.net.CookieStore;
import java.net.HttpCookie;
import java.net.HttpURLConnection;
import java.net.MalformedURLException;
import java.net.ProtocolException;
import java.net.SocketTimeoutException;
import java.net.URI;
import java.net.URISyntaxException;
import java.net.URL;
import java.net.URLConnection;
import java.net.UnknownHostException;
import java.nio.ByteBuffer;
import java.nio.channels.Channels;
import java.nio.channels.ReadableByteChannel;
import java.security.cert.CertPathValidatorException;
import java.security.cert.CertificateException;
import java.security.cert.X509Certificate;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import javax.net.ssl.HostnameVerifier;
import javax.net.ssl.HttpsURLConnection;
import javax.net.ssl.SSLException;
import javax.net.ssl.SSLKeyException;
import javax.net.ssl.SSLPeerUnverifiedException;
import javax.net.ssl.SSLSession;
import javax.net.ssl.SSLSocketFactory;

/* JADX INFO: loaded from: classes.dex */
class UnityWebRequest implements Runnable {
    private static final HostnameVerifier m;
    private long a;
    private String b;
    private String c;
    private Map d;
    private boolean e;
    private int f;
    private long g;
    private long h;
    private boolean i;
    private boolean j;
    private Thread k;
    private boolean l;

    static {
        if (CookieHandler.getDefault() == null) {
            CookieHandler.setDefault(new CookieManager());
        }
        m = new HostnameVerifier() { // from class: com.unity3d.player.UnityWebRequest.1
            @Override // javax.net.ssl.HostnameVerifier
            public final boolean verify(String str, SSLSession sSLSession) {
                return true;
            }
        };
    }

    UnityWebRequest(long j, String str, Map map, String str2, boolean z, int i) {
        this.a = j;
        this.b = str2;
        this.c = str;
        this.d = map;
        this.e = z;
        this.f = i;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public synchronized boolean aborted() {
        return this.l;
    }

    static void clearCookieCache(String str, String str2) {
        CookieStore cookieStore;
        CookieHandler cookieHandler = CookieHandler.getDefault();
        if (cookieHandler == null || !(cookieHandler instanceof CookieManager) || (cookieStore = ((CookieManager) cookieHandler).getCookieStore()) == null) {
            return;
        }
        if (str == null) {
            cookieStore.removeAll();
            return;
        }
        try {
            URI uri = new URI(null, str, str2, null);
            List<HttpCookie> list = cookieStore.get(uri);
            if (list != null) {
                Iterator<HttpCookie> it = list.iterator();
                while (it.hasNext()) {
                    cookieStore.remove(uri, it.next());
                }
            }
        } catch (URISyntaxException e) {
            g.Log(6, String.format("UnityWebRequest: failed to parse URI %s", str));
        }
    }

    private static native void contentLengthCallback(long j, int i);

    private static native boolean downloadCallback(long j, ByteBuffer byteBuffer, int i);

    private static native void errorCallback(long j, int i, String str);

    private boolean hasTimedOut() {
        return this.f > 0 && System.currentTimeMillis() - this.g >= ((long) this.f);
    }

    private static native void headerCallback(long j, String str, String str2);

    private static native void responseCodeCallback(long j, int i);

    private void runSafe() {
        this.g = System.currentTimeMillis();
        try {
            URL url = new URL(this.b);
            URLConnection uRLConnectionOpenConnection = url.openConnection();
            uRLConnectionOpenConnection.setConnectTimeout(this.f);
            uRLConnectionOpenConnection.setReadTimeout(this.f);
            if (uRLConnectionOpenConnection instanceof HttpsURLConnection) {
                HttpsURLConnection httpsURLConnection = (HttpsURLConnection) uRLConnectionOpenConnection;
                b.AbstractC0007b abstractC0007b = null;
                if (this.e) {
                    abstractC0007b = new b.AbstractC0007b() { // from class: com.unity3d.player.UnityWebRequest.2
                        @Override // com.unity3d.player.b.AbstractC0007b, javax.net.ssl.X509TrustManager
                        public final void checkServerTrusted(X509Certificate[] x509CertificateArr, String str) throws CertificateException {
                            byte[] encoded = (x509CertificateArr == null || x509CertificateArr.length <= 0) ? new byte[0] : x509CertificateArr[0].getEncoded();
                            if (!UnityWebRequest.this.aborted() && !UnityWebRequest.this.validateCertificateCallback(encoded)) {
                                throw new CertificateException();
                            }
                        }
                    };
                    httpsURLConnection.setHostnameVerifier(m);
                }
                SSLSocketFactory sSLSocketFactoryA = b.a(abstractC0007b);
                if (sSLSocketFactoryA != null) {
                    httpsURLConnection.setSSLSocketFactory(sSLSocketFactoryA);
                }
            }
            if (url.getProtocol().equalsIgnoreCase("file") && !url.getHost().isEmpty()) {
                malformattedUrlCallback("file:// must use an absolute path");
                return;
            }
            if (uRLConnectionOpenConnection instanceof HttpURLConnection) {
                try {
                    HttpURLConnection httpURLConnection = (HttpURLConnection) uRLConnectionOpenConnection;
                    httpURLConnection.setRequestMethod(this.c);
                    httpURLConnection.setInstanceFollowRedirects(false);
                    if (this.h > 0) {
                        if (this.j) {
                            httpURLConnection.setChunkedStreamingMode(0);
                        } else {
                            httpURLConnection.setFixedLengthStreamingMode((int) this.h);
                        }
                        if (this.i) {
                            httpURLConnection.addRequestProperty("Expect", "100-continue");
                        }
                    }
                } catch (ProtocolException e) {
                    badProtocolCallback(e.toString());
                    return;
                }
            }
            if (this.d != null) {
                for (Map.Entry entry : this.d.entrySet()) {
                    uRLConnectionOpenConnection.addRequestProperty((String) entry.getKey(), (String) entry.getValue());
                }
            }
            ByteBuffer byteBufferAllocateDirect = ByteBuffer.allocateDirect(131072);
            if (uploadCallback(null) > 0) {
                uRLConnectionOpenConnection.setDoOutput(true);
                try {
                    OutputStream outputStream = uRLConnectionOpenConnection.getOutputStream();
                    int iUploadCallback = uploadCallback(byteBufferAllocateDirect);
                    while (iUploadCallback > 0) {
                        if (hasTimedOut()) {
                            outputStream.close();
                            errorCallback(this.a, 14, "WebRequest timed out.");
                            return;
                        } else {
                            outputStream.write(byteBufferAllocateDirect.array(), byteBufferAllocateDirect.arrayOffset(), iUploadCallback);
                            iUploadCallback = uploadCallback(byteBufferAllocateDirect);
                        }
                    }
                } catch (Exception e2) {
                    if (this.l) {
                        return;
                    }
                    errorCallback(e2.toString());
                    return;
                }
            }
            if (uRLConnectionOpenConnection instanceof HttpURLConnection) {
                try {
                    responseCodeCallback(((HttpURLConnection) uRLConnectionOpenConnection).getResponseCode());
                } catch (SocketTimeoutException e3) {
                    errorCallback(this.a, 14, e3.toString());
                    return;
                } catch (UnknownHostException e4) {
                    unknownHostCallback(e4.toString());
                    return;
                } catch (SSLException e5) {
                    sslCannotConnectCallback(e5);
                    return;
                } catch (IOException e6) {
                    if (this.l) {
                        return;
                    }
                    errorCallback(e6.toString());
                    return;
                }
            }
            Map<String, List<String>> headerFields = uRLConnectionOpenConnection.getHeaderFields();
            headerCallback(headerFields);
            if ((headerFields == null || !headerFields.containsKey("content-length")) && uRLConnectionOpenConnection.getContentLength() != -1) {
                headerCallback("content-length", String.valueOf(uRLConnectionOpenConnection.getContentLength()));
            }
            if ((headerFields == null || !headerFields.containsKey("content-type")) && uRLConnectionOpenConnection.getContentType() != null) {
                headerCallback("content-type", uRLConnectionOpenConnection.getContentType());
            }
            if (headerFields != null && headerFields.containsKey("Set-Cookie") && CookieHandler.getDefault() != null && (CookieHandler.getDefault() instanceof CookieManager)) {
                CookieStore cookieStore = ((CookieManager) CookieHandler.getDefault()).getCookieStore();
                for (String str : headerFields.get("Set-Cookie")) {
                    try {
                        HttpCookie httpCookie = HttpCookie.parse(str).get(0);
                        if (httpCookie.getPath() != null && !httpCookie.getPath().equals("") && (httpCookie.getDomain() == null || httpCookie.getDomain().equals(url.getHost()))) {
                            URI uri = new URI(url.getProtocol(), url.getHost(), httpCookie.getPath(), null);
                            httpCookie.setDomain(url.getHost());
                            cookieStore.add(uri, httpCookie);
                        }
                    } catch (IllegalArgumentException e7) {
                        g.Log(6, "UnityWebRequest: error parsing cookie '" + str + "': " + e7.getMessage());
                    } catch (URISyntaxException e8) {
                        g.Log(6, "UnityWebRequest: error constructing URI: " + e8.getMessage());
                    }
                }
            }
            contentLengthCallback(uRLConnectionOpenConnection.getContentLength());
            InputStream inputStream = null;
            try {
                if (uRLConnectionOpenConnection instanceof HttpURLConnection) {
                    HttpURLConnection httpURLConnection2 = (HttpURLConnection) uRLConnectionOpenConnection;
                    responseCodeCallback(httpURLConnection2.getResponseCode());
                    inputStream = httpURLConnection2.getErrorStream();
                }
                if (inputStream == null) {
                    inputStream = uRLConnectionOpenConnection.getInputStream();
                }
                ReadableByteChannel readableByteChannelNewChannel = Channels.newChannel(inputStream);
                for (int i = readableByteChannelNewChannel.read(byteBufferAllocateDirect); i != -1; i = readableByteChannelNewChannel.read(byteBufferAllocateDirect)) {
                    if (hasTimedOut()) {
                        readableByteChannelNewChannel.close();
                        errorCallback(this.a, 14, "WebRequest timed out.");
                        return;
                    } else {
                        if (!downloadCallback(byteBufferAllocateDirect, i)) {
                            break;
                        }
                        byteBufferAllocateDirect.clear();
                    }
                }
                readableByteChannelNewChannel.close();
            } catch (SocketTimeoutException e9) {
                errorCallback(this.a, 14, e9.toString());
            } catch (UnknownHostException e10) {
                unknownHostCallback(e10.toString());
            } catch (SSLException e11) {
                sslCannotConnectCallback(e11);
            } catch (IOException e12) {
                if (this.l) {
                    return;
                }
                errorCallback(this.a, 12, e12.toString());
            } catch (Exception e13) {
                errorCallback(e13.toString());
            }
        } catch (MalformedURLException e14) {
            malformattedUrlCallback(e14.toString());
        } catch (IOException e15) {
            if (this.l) {
                return;
            }
            errorCallback(e15.toString());
        }
    }

    private static native int uploadCallback(long j, ByteBuffer byteBuffer);

    private static native boolean validateCertificateCallback(long j, byte[] bArr);

    public void abort() {
        try {
            synchronized (this) {
                this.l = true;
                if (this.k != null) {
                    this.k.interrupt();
                }
            }
        } catch (Exception e) {
            g.Log(6, "UnityWebRequest: abort threw an exception " + e.getMessage());
        }
    }

    protected void badProtocolCallback(String str) {
        g.Log(6, String.format("UnityWebRequest: badProtocolCallback with error=%s url=%s", str, this.b));
        errorCallback(this.a, 4, str);
    }

    protected void contentLengthCallback(int i) {
        contentLengthCallback(this.a, i);
    }

    protected boolean downloadCallback(ByteBuffer byteBuffer, int i) {
        return downloadCallback(this.a, byteBuffer, i);
    }

    protected void errorCallback(String str) {
        g.Log(6, String.format("UnityWebRequest: errorCallback with error=%s url=%s", str, this.b));
        errorCallback(this.a, 2, str);
    }

    protected void headerCallback(String str, String str2) {
        headerCallback(this.a, str, str2);
    }

    protected void headerCallback(Map map) {
        if (map == null || map.size() == 0) {
            return;
        }
        for (Map.Entry entry : map.entrySet()) {
            String str = (String) entry.getKey();
            if (str == null) {
                str = "Status";
            }
            Iterator it = ((List) entry.getValue()).iterator();
            while (it.hasNext()) {
                headerCallback(str, (String) it.next());
            }
        }
    }

    protected void malformattedUrlCallback(String str) {
        g.Log(6, String.format("UnityWebRequest: malformattedUrlCallback with error=%s url=%s", str, this.b));
        errorCallback(this.a, 5, str);
    }

    protected void responseCodeCallback(int i) {
        responseCodeCallback(this.a, i);
    }

    @Override // java.lang.Runnable
    public void run() {
        try {
            try {
                synchronized (this) {
                    this.k = Thread.currentThread();
                }
                runSafe();
                synchronized (this) {
                    this.k = null;
                }
            } catch (Exception e) {
                errorCallback(e.toString());
                synchronized (this) {
                    this.k = null;
                }
            }
        } catch (Throwable th) {
            synchronized (this) {
                this.k = null;
                throw th;
            }
        }
    }

    void setupTransferSettings(long j, boolean z, boolean z2) {
        this.h = j;
        this.i = z;
        this.j = z2;
    }

    protected void sslCannotConnectCallback(SSLException sSLException) {
        String string = sSLException.toString();
        int i = 16;
        g.Log(6, String.format("UnityWebRequest: sslCannotConnectCallback with error=%s url=%s", string, this.b));
        for (Throwable cause = sSLException; cause != null; cause = cause.getCause()) {
            if (cause instanceof SSLKeyException) {
                i = 23;
                break;
            } else {
                if ((cause instanceof SSLPeerUnverifiedException) || (cause instanceof CertPathValidatorException)) {
                    i = 25;
                    break;
                }
            }
        }
        errorCallback(this.a, i, string);
    }

    protected void unknownHostCallback(String str) {
        g.Log(6, String.format("UnityWebRequest: unknownHostCallback with error=%s url=%s", str, this.b));
        errorCallback(this.a, 7, str);
    }

    protected int uploadCallback(ByteBuffer byteBuffer) {
        return uploadCallback(this.a, byteBuffer);
    }

    protected boolean validateCertificateCallback(byte[] bArr) {
        return validateCertificateCallback(this.a, bArr);
    }
}
