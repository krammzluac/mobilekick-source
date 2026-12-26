package com.google.android.gms.common.server.response;

import android.util.Log;
import androidx.core.view.MotionEventCompat;
import com.google.android.gms.common.annotation.KeepForSdk;
import com.google.android.gms.common.internal.ShowFirstParty;
import com.google.android.gms.common.server.response.FastJsonResponse;
import com.google.android.gms.common.util.Base64Utils;
import com.google.android.gms.common.util.JsonUtils;
import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
import java.util.Stack;

/* JADX INFO: compiled from: com.google.android.gms:play-services-base@@17.1.0 */
/* JADX INFO: loaded from: classes.dex */
@ShowFirstParty
@KeepForSdk
public class FastParser<T extends FastJsonResponse> {
    private static final char[] zaqu = {'u', 'l', 'l'};
    private static final char[] zaqv = {'r', 'u', 'e'};
    private static final char[] zaqw = {'r', 'u', 'e', '\"'};
    private static final char[] zaqx = {'a', 'l', 's', 'e'};
    private static final char[] zaqy = {'a', 'l', 's', 'e', '\"'};
    private static final char[] zaqz = {'\n'};
    private static final zaa<Integer> zarb = new zab();
    private static final zaa<Long> zarc = new com.google.android.gms.common.server.response.zaa();
    private static final zaa<Float> zard = new zad();
    private static final zaa<Double> zare = new zac();
    private static final zaa<Boolean> zarf = new zaf();
    private static final zaa<String> zarg = new zae();
    private static final zaa<BigInteger> zarh = new zah();
    private static final zaa<BigDecimal> zari = new zag();
    private final char[] zaqp = new char[1];
    private final char[] zaqq = new char[32];
    private final char[] zaqr = new char[1024];
    private final StringBuilder zaqs = new StringBuilder(32);
    private final StringBuilder zaqt = new StringBuilder(1024);
    private final Stack<Integer> zara = new Stack<>();

    /* JADX INFO: Access modifiers changed from: private */
    /* JADX INFO: compiled from: com.google.android.gms:play-services-base@@17.1.0 */
    interface zaa<O> {
        O zah(FastParser fastParser, BufferedReader bufferedReader) throws ParseException, IOException;
    }

    /* JADX INFO: compiled from: com.google.android.gms:play-services-base@@17.1.0 */
    @ShowFirstParty
    @KeepForSdk
    public static class ParseException extends Exception {
        public ParseException(String str) {
            super(str);
        }

        public ParseException(String str, Throwable th) {
            super(str, th);
        }

        public ParseException(Throwable th) {
            super(th);
        }
    }

    @KeepForSdk
    public void parse(InputStream inputStream, T t) throws ParseException {
        BufferedReader bufferedReader = new BufferedReader(new InputStreamReader(inputStream), 1024);
        try {
            try {
                this.zara.push(0);
                char cZaj = zaj(bufferedReader);
                switch (cZaj) {
                    case 0:
                        throw new ParseException("No data to parse");
                    case '[':
                        this.zara.push(5);
                        Map<String, FastJsonResponse.Field<?, ?>> fieldMappings = t.getFieldMappings();
                        if (fieldMappings.size() != 1) {
                            throw new ParseException("Object array response class must have a single Field");
                        }
                        FastJsonResponse.Field<?, ?> value = fieldMappings.entrySet().iterator().next().getValue();
                        t.addConcreteTypeArrayInternal(value, value.zaqj, zaa(bufferedReader, value));
                        break;
                        break;
                    case '{':
                        this.zara.push(1);
                        zaa(bufferedReader, t);
                        break;
                    default:
                        throw new ParseException(new StringBuilder(19).append("Unexpected token: ").append(cZaj).toString());
                }
                zak(0);
                try {
                    bufferedReader.close();
                } catch (IOException e) {
                    Log.w("FastParser", "Failed to close reader while parsing.");
                }
            } catch (IOException e2) {
                throw new ParseException(e2);
            }
        } catch (Throwable th) {
            try {
                bufferedReader.close();
            } catch (IOException e3) {
                Log.w("FastParser", "Failed to close reader while parsing.");
            }
            throw th;
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    private final boolean zaa(BufferedReader bufferedReader, FastJsonResponse fastJsonResponse) throws ParseException, IOException {
        HashMap map;
        Map<String, FastJsonResponse.Field<?, ?>> fieldMappings = fastJsonResponse.getFieldMappings();
        String strZaa = zaa(bufferedReader);
        if (strZaa == null) {
            zak(1);
            return false;
        }
        while (strZaa != null) {
            FastJsonResponse.Field<?, ?> field = fieldMappings.get(strZaa);
            if (field == null) {
                strZaa = zab(bufferedReader);
            } else {
                this.zara.push(4);
                switch (field.zaqf) {
                    case 0:
                        if (field.zaqg) {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, (ArrayList<Integer>) zaa(bufferedReader, zarb));
                        } else {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, zad(bufferedReader));
                        }
                        break;
                    case 1:
                        if (field.zaqg) {
                            fastJsonResponse.zab((FastJsonResponse.Field) field, (ArrayList<BigInteger>) zaa(bufferedReader, zarh));
                        } else {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, zaf(bufferedReader));
                        }
                        break;
                    case 2:
                        if (field.zaqg) {
                            fastJsonResponse.zac(field, zaa(bufferedReader, zarc));
                        } else {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, zae(bufferedReader));
                        }
                        break;
                    case 3:
                        if (field.zaqg) {
                            fastJsonResponse.zad(field, zaa(bufferedReader, zard));
                        } else {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, zag(bufferedReader));
                        }
                        break;
                    case 4:
                        if (field.zaqg) {
                            fastJsonResponse.zae(field, zaa(bufferedReader, zare));
                        } else {
                            fastJsonResponse.zaa(field, zah(bufferedReader));
                        }
                        break;
                    case 5:
                        if (field.zaqg) {
                            fastJsonResponse.zaf(field, zaa(bufferedReader, zari));
                        } else {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, zai(bufferedReader));
                        }
                        break;
                    case 6:
                        if (field.zaqg) {
                            fastJsonResponse.zag(field, zaa(bufferedReader, zarf));
                        } else {
                            fastJsonResponse.zaa(field, zaa(bufferedReader, false));
                        }
                        break;
                    case 7:
                        if (field.zaqg) {
                            fastJsonResponse.zah(field, zaa(bufferedReader, zarg));
                        } else {
                            fastJsonResponse.zaa((FastJsonResponse.Field) field, zac(bufferedReader));
                        }
                        break;
                    case 8:
                        fastJsonResponse.zaa((FastJsonResponse.Field) field, Base64Utils.decode(zaa(bufferedReader, this.zaqr, this.zaqt, zaqz)));
                        break;
                    case 9:
                        fastJsonResponse.zaa((FastJsonResponse.Field) field, Base64Utils.decodeUrlSafe(zaa(bufferedReader, this.zaqr, this.zaqt, zaqz)));
                        break;
                    case 10:
                        char cZaj = zaj(bufferedReader);
                        if (cZaj == 'n') {
                            zab(bufferedReader, zaqu);
                            map = null;
                        } else {
                            if (cZaj != '{') {
                                throw new ParseException("Expected start of a map object");
                            }
                            this.zara.push(1);
                            map = new HashMap();
                            while (true) {
                                switch (zaj(bufferedReader)) {
                                    case 0:
                                        throw new ParseException("Unexpected EOF");
                                    case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                                        String strZab = zab(bufferedReader, this.zaqq, this.zaqs, null);
                                        if (zaj(bufferedReader) != ':') {
                                            String strValueOf = String.valueOf(strZab);
                                            throw new ParseException(strValueOf.length() != 0 ? "No map value found for key ".concat(strValueOf) : new String("No map value found for key "));
                                        }
                                        if (zaj(bufferedReader) != '\"') {
                                            String strValueOf2 = String.valueOf(strZab);
                                            throw new ParseException(strValueOf2.length() != 0 ? "Expected String value for key ".concat(strValueOf2) : new String("Expected String value for key "));
                                        }
                                        map.put(strZab, zab(bufferedReader, this.zaqq, this.zaqs, null));
                                        char cZaj2 = zaj(bufferedReader);
                                        if (cZaj2 != ',') {
                                            if (cZaj2 == '}') {
                                                zak(1);
                                            } else {
                                                throw new ParseException(new StringBuilder(48).append("Unexpected character while parsing string map: ").append(cZaj2).toString());
                                            }
                                        }
                                        break;
                                        break;
                                    case '}':
                                        zak(1);
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        fastJsonResponse.zaa((FastJsonResponse.Field) field, (Map<String, String>) map);
                        break;
                    case 11:
                        if (field.zaqg) {
                            char cZaj3 = zaj(bufferedReader);
                            if (cZaj3 == 'n') {
                                zab(bufferedReader, zaqu);
                                fastJsonResponse.addConcreteTypeArrayInternal(field, field.zaqj, null);
                            } else {
                                this.zara.push(5);
                                if (cZaj3 != '[') {
                                    throw new ParseException("Expected array start");
                                }
                                fastJsonResponse.addConcreteTypeArrayInternal(field, field.zaqj, zaa(bufferedReader, field));
                            }
                        } else {
                            char cZaj4 = zaj(bufferedReader);
                            if (cZaj4 == 'n') {
                                zab(bufferedReader, zaqu);
                                fastJsonResponse.addConcreteTypeInternal(field, field.zaqj, null);
                            } else {
                                this.zara.push(1);
                                if (cZaj4 != '{') {
                                    throw new ParseException("Expected start of object");
                                }
                                try {
                                    FastJsonResponse fastJsonResponseZacn = field.zacn();
                                    zaa(bufferedReader, fastJsonResponseZacn);
                                    fastJsonResponse.addConcreteTypeInternal(field, field.zaqj, fastJsonResponseZacn);
                                } catch (IllegalAccessException e) {
                                    throw new ParseException("Error instantiating inner object", e);
                                } catch (InstantiationException e2) {
                                    throw new ParseException("Error instantiating inner object", e2);
                                }
                            }
                        }
                        break;
                    default:
                        throw new ParseException(new StringBuilder(30).append("Invalid field type ").append(field.zaqf).toString());
                }
                zak(4);
                zak(2);
                char cZaj5 = zaj(bufferedReader);
                switch (cZaj5) {
                    case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                        strZaa = zaa(bufferedReader);
                        break;
                    case '}':
                        strZaa = null;
                        break;
                    default:
                        throw new ParseException(new StringBuilder(55).append("Expected end of object or field separator, but found: ").append(cZaj5).toString());
                }
            }
        }
        zak(1);
        return true;
    }

    private final String zaa(BufferedReader bufferedReader) throws ParseException, IOException {
        String strZab = null;
        this.zara.push(2);
        char cZaj = zaj(bufferedReader);
        switch (cZaj) {
            case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                this.zara.push(3);
                strZab = zab(bufferedReader, this.zaqq, this.zaqs, null);
                zak(3);
                if (zaj(bufferedReader) != ':') {
                    throw new ParseException("Expected key/value separator");
                }
                return strZab;
            case ']':
                zak(2);
                zak(1);
                zak(5);
                return strZab;
            case '}':
                zak(2);
                return strZab;
            default:
                throw new ParseException(new StringBuilder(19).append("Unexpected token: ").append(cZaj).toString());
        }
    }

    private final String zab(BufferedReader bufferedReader) throws ParseException, IOException {
        bufferedReader.mark(1024);
        switch (zaj(bufferedReader)) {
            case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                if (bufferedReader.read(this.zaqp) == -1) {
                    throw new ParseException("Unexpected EOF while parsing string");
                }
                char c = this.zaqp[0];
                boolean z = false;
                while (true) {
                    if (c != '\"' || z) {
                        boolean z2 = c == '\\' && !z;
                        if (bufferedReader.read(this.zaqp) == -1) {
                            throw new ParseException("Unexpected EOF while parsing string");
                        }
                        c = this.zaqp[0];
                        if (Character.isISOControl(c)) {
                            throw new ParseException("Unexpected control character while reading string");
                        }
                        z = z2;
                    }
                    break;
                }
                break;
            case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                throw new ParseException("Missing value");
            case '[':
                this.zara.push(5);
                bufferedReader.mark(32);
                if (zaj(bufferedReader) == ']') {
                    zak(5);
                } else {
                    bufferedReader.reset();
                    int i = 1;
                    boolean z3 = false;
                    boolean z4 = false;
                    while (i > 0) {
                        char cZaj = zaj(bufferedReader);
                        if (cZaj == 0) {
                            throw new ParseException("Unexpected EOF while parsing array");
                        }
                        if (Character.isISOControl(cZaj)) {
                            throw new ParseException("Unexpected control character while reading array");
                        }
                        if (cZaj == '\"' && !z4) {
                            z3 = !z3;
                        }
                        int i2 = (cZaj != '[' || z3) ? i : i + 1;
                        i = (cZaj != ']' || z3) ? i2 : i2 - 1;
                        if (cZaj == '\\' && z3) {
                            z4 = !z4;
                        } else {
                            z4 = false;
                        }
                    }
                    zak(5);
                }
                break;
            case '{':
                this.zara.push(1);
                bufferedReader.mark(32);
                char cZaj2 = zaj(bufferedReader);
                if (cZaj2 == '}') {
                    zak(1);
                } else if (cZaj2 == '\"') {
                    bufferedReader.reset();
                    zaa(bufferedReader);
                    while (zab(bufferedReader) != null) {
                    }
                    zak(1);
                } else {
                    throw new ParseException(new StringBuilder(18).append("Unexpected token ").append(cZaj2).toString());
                }
                break;
            default:
                bufferedReader.reset();
                zaa(bufferedReader, this.zaqr);
                break;
        }
        char cZaj3 = zaj(bufferedReader);
        switch (cZaj3) {
            case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                zak(2);
                return zaa(bufferedReader);
            case '}':
                zak(2);
                return null;
            default:
                throw new ParseException(new StringBuilder(18).append("Unexpected token ").append(cZaj3).toString());
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final String zac(BufferedReader bufferedReader) throws ParseException, IOException {
        return zaa(bufferedReader, this.zaqq, this.zaqs, null);
    }

    private final <O> ArrayList<O> zaa(BufferedReader bufferedReader, zaa<O> zaaVar) throws ParseException, IOException {
        char cZaj = zaj(bufferedReader);
        if (cZaj == 'n') {
            zab(bufferedReader, zaqu);
            return null;
        }
        if (cZaj != '[') {
            throw new ParseException("Expected start of array");
        }
        this.zara.push(5);
        ArrayList<O> arrayList = new ArrayList<>();
        while (true) {
            bufferedReader.mark(1024);
            switch (zaj(bufferedReader)) {
                case 0:
                    throw new ParseException("Unexpected EOF");
                case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                    break;
                case ']':
                    zak(5);
                    return arrayList;
                default:
                    bufferedReader.reset();
                    arrayList.add(zaaVar.zah(this, bufferedReader));
                    break;
            }
        }
    }

    private final String zaa(BufferedReader bufferedReader, char[] cArr, StringBuilder sb, char[] cArr2) throws ParseException, IOException {
        switch (zaj(bufferedReader)) {
            case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                return zab(bufferedReader, cArr, sb, cArr2);
            case 'n':
                zab(bufferedReader, zaqu);
                return null;
            default:
                throw new ParseException("Expected string");
        }
    }

    private static String zab(BufferedReader bufferedReader, char[] cArr, StringBuilder sb, char[] cArr2) throws ParseException, IOException {
        boolean z;
        boolean z2;
        sb.setLength(0);
        bufferedReader.mark(cArr.length);
        boolean z3 = false;
        boolean z4 = false;
        while (true) {
            int i = bufferedReader.read(cArr);
            if (i != -1) {
                int i2 = 0;
                while (i2 < i) {
                    char c = cArr[i2];
                    if (Character.isISOControl(c)) {
                        if (cArr2 == null) {
                            z2 = false;
                            break;
                        }
                        int i3 = 0;
                        while (true) {
                            if (i3 >= cArr2.length) {
                                z2 = false;
                                break;
                            }
                            if (cArr2[i3] == c) {
                                z2 = true;
                                break;
                            }
                            i3++;
                        }
                        if (!z2) {
                            throw new ParseException("Unexpected control character while reading string");
                        }
                    }
                    if (c == '\"' && !z4) {
                        sb.append(cArr, 0, i2);
                        bufferedReader.reset();
                        bufferedReader.skip(i2 + 1);
                        return z3 ? JsonUtils.unescapeString(sb.toString()) : sb.toString();
                    }
                    if (c == '\\') {
                        z = true;
                        z4 = !z4;
                    } else {
                        z = z3;
                        z4 = false;
                    }
                    i2++;
                    z3 = z;
                }
                sb.append(cArr, 0, i);
                bufferedReader.mark(cArr.length);
            } else {
                throw new ParseException("Unexpected EOF while parsing string");
            }
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final int zad(BufferedReader bufferedReader) throws ParseException, IOException {
        int i;
        int i2;
        boolean z;
        int i3;
        int i4 = 0;
        int iZaa = zaa(bufferedReader, this.zaqr);
        if (iZaa == 0) {
            return 0;
        }
        char[] cArr = this.zaqr;
        if (iZaa > 0) {
            if (cArr[0] == '-') {
                i = Integer.MIN_VALUE;
                i2 = 1;
                z = true;
            } else {
                i = -2147483647;
                i2 = 0;
                z = false;
            }
            if (i2 < iZaa) {
                i3 = i2 + 1;
                int iDigit = Character.digit(cArr[i2], 10);
                if (iDigit < 0) {
                    throw new ParseException("Unexpected non-digit character");
                }
                i4 = -iDigit;
            } else {
                i3 = i2;
            }
            while (i3 < iZaa) {
                int i5 = i3 + 1;
                int iDigit2 = Character.digit(cArr[i3], 10);
                if (iDigit2 < 0) {
                    throw new ParseException("Unexpected non-digit character");
                }
                if (i4 < -214748364) {
                    throw new ParseException("Number too large");
                }
                int i6 = i4 * 10;
                if (i6 < i + iDigit2) {
                    throw new ParseException("Number too large");
                }
                i4 = i6 - iDigit2;
                i3 = i5;
            }
            if (z) {
                if (i3 <= 1) {
                    throw new ParseException("No digits to parse");
                }
                return i4;
            }
            return -i4;
        }
        throw new ParseException("No number to parse");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final long zae(BufferedReader bufferedReader) throws ParseException, IOException {
        long j;
        int i;
        boolean z;
        int i2;
        long j2 = 0;
        int iZaa = zaa(bufferedReader, this.zaqr);
        if (iZaa == 0) {
            return 0L;
        }
        char[] cArr = this.zaqr;
        if (iZaa > 0) {
            if (cArr[0] == '-') {
                j = Long.MIN_VALUE;
                i = 1;
                z = true;
            } else {
                j = -9223372036854775807L;
                i = 0;
                z = false;
            }
            if (i < iZaa) {
                i2 = i + 1;
                int iDigit = Character.digit(cArr[i], 10);
                if (iDigit < 0) {
                    throw new ParseException("Unexpected non-digit character");
                }
                j2 = -iDigit;
            } else {
                i2 = i;
            }
            while (i2 < iZaa) {
                int i3 = i2 + 1;
                int iDigit2 = Character.digit(cArr[i2], 10);
                if (iDigit2 < 0) {
                    throw new ParseException("Unexpected non-digit character");
                }
                if (j2 < -922337203685477580L) {
                    throw new ParseException("Number too large");
                }
                long j3 = j2 * 10;
                if (j3 < ((long) iDigit2) + j) {
                    throw new ParseException("Number too large");
                }
                j2 = j3 - ((long) iDigit2);
                i2 = i3;
            }
            if (z) {
                if (i2 <= 1) {
                    throw new ParseException("No digits to parse");
                }
                return j2;
            }
            return -j2;
        }
        throw new ParseException("No number to parse");
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final BigInteger zaf(BufferedReader bufferedReader) throws ParseException, IOException {
        int iZaa = zaa(bufferedReader, this.zaqr);
        if (iZaa == 0) {
            return null;
        }
        return new BigInteger(new String(this.zaqr, 0, iZaa));
    }

    /* JADX INFO: Access modifiers changed from: private */
    /* JADX WARN: Switch 'out' block B:3:0x0002 for B:4:0x0006 already processed. Defaulting to fallback option. */
    public final boolean zaa(BufferedReader bufferedReader, boolean z) throws ParseException, IOException {
        while (true) {
            char cZaj = zaj(bufferedReader);
            switch (cZaj) {
                case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                    if (z) {
                        throw new ParseException("No boolean value found in string");
                    }
                    z = true;
                    break;
                case 'f':
                    zab(bufferedReader, z ? zaqy : zaqx);
                    return false;
                case 'n':
                    zab(bufferedReader, zaqu);
                    return false;
                case 't':
                    zab(bufferedReader, z ? zaqw : zaqv);
                    return true;
                default:
                    throw new ParseException(new StringBuilder(19).append("Unexpected token: ").append(cZaj).toString());
            }
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final float zag(BufferedReader bufferedReader) throws ParseException, IOException {
        int iZaa = zaa(bufferedReader, this.zaqr);
        if (iZaa == 0) {
            return 0.0f;
        }
        return Float.parseFloat(new String(this.zaqr, 0, iZaa));
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final double zah(BufferedReader bufferedReader) throws ParseException, IOException {
        int iZaa = zaa(bufferedReader, this.zaqr);
        if (iZaa == 0) {
            return 0.0d;
        }
        return Double.parseDouble(new String(this.zaqr, 0, iZaa));
    }

    /* JADX INFO: Access modifiers changed from: private */
    public final BigDecimal zai(BufferedReader bufferedReader) throws ParseException, IOException {
        int iZaa = zaa(bufferedReader, this.zaqr);
        if (iZaa == 0) {
            return null;
        }
        return new BigDecimal(new String(this.zaqr, 0, iZaa));
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Switch 'out' block B:29:0x0036 for B:13:0x0047 already processed. Defaulting to fallback option. */
    private final <T extends FastJsonResponse> ArrayList<T> zaa(BufferedReader bufferedReader, FastJsonResponse.Field<?, ?> field) throws ParseException, IOException {
        ArrayList<T> arrayList = (ArrayList<T>) new ArrayList();
        char cZaj = zaj(bufferedReader);
        switch (cZaj) {
            case ']':
                zak(5);
                return arrayList;
            case 'n':
                zab(bufferedReader, zaqu);
                zak(5);
                return null;
            case '{':
                this.zara.push(1);
                while (true) {
                    try {
                        FastJsonResponse fastJsonResponseZacn = field.zacn();
                        if (zaa(bufferedReader, fastJsonResponseZacn)) {
                            arrayList.add(fastJsonResponseZacn);
                            char cZaj2 = zaj(bufferedReader);
                            switch (cZaj2) {
                                case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                                    if (zaj(bufferedReader) != '{') {
                                        throw new ParseException("Expected start of next object in array");
                                    }
                                    this.zara.push(1);
                                    break;
                                    break;
                                case ']':
                                    zak(5);
                                    return arrayList;
                                default:
                                    throw new ParseException(new StringBuilder(19).append("Unexpected token: ").append(cZaj2).toString());
                            }
                        } else {
                            return arrayList;
                        }
                    } catch (IllegalAccessException e) {
                        throw new ParseException("Error instantiating inner object", e);
                    } catch (InstantiationException e2) {
                        throw new ParseException("Error instantiating inner object", e2);
                    }
                }
                break;
            default:
                throw new ParseException(new StringBuilder(19).append("Unexpected token: ").append(cZaj).toString());
        }
    }

    private final char zaj(BufferedReader bufferedReader) throws ParseException, IOException {
        if (bufferedReader.read(this.zaqp) == -1) {
            return (char) 0;
        }
        while (Character.isWhitespace(this.zaqp[0])) {
            if (bufferedReader.read(this.zaqp) == -1) {
                return (char) 0;
            }
        }
        return this.zaqp[0];
    }

    private final int zaa(BufferedReader bufferedReader, char[] cArr) throws ParseException, IOException {
        int i;
        char cZaj = zaj(bufferedReader);
        if (cZaj == 0) {
            throw new ParseException("Unexpected EOF");
        }
        if (cZaj == ',') {
            throw new ParseException("Missing value");
        }
        if (cZaj == 'n') {
            zab(bufferedReader, zaqu);
            return 0;
        }
        bufferedReader.mark(1024);
        if (cZaj == '\"') {
            boolean z = false;
            int i2 = 0;
            while (i2 < cArr.length && bufferedReader.read(cArr, i2, 1) != -1) {
                char c = cArr[i2];
                if (Character.isISOControl(c)) {
                    throw new ParseException("Unexpected control character while reading string");
                }
                if (c == '\"' && !z) {
                    bufferedReader.reset();
                    bufferedReader.skip(i2 + 1);
                    return i2;
                }
                if (c == '\\') {
                    z = !z;
                } else {
                    z = false;
                }
                i2++;
            }
            i = i2;
        } else {
            cArr[0] = cZaj;
            i = 1;
            while (i < cArr.length && bufferedReader.read(cArr, i, 1) != -1) {
                if (cArr[i] == '}' || cArr[i] == ',' || Character.isWhitespace(cArr[i]) || cArr[i] == ']') {
                    bufferedReader.reset();
                    bufferedReader.skip(i - 1);
                    cArr[i] = 0;
                    return i;
                }
                i++;
            }
        }
        if (i == cArr.length) {
            throw new ParseException("Absurdly long value");
        }
        throw new ParseException("Unexpected EOF");
    }

    private final void zab(BufferedReader bufferedReader, char[] cArr) throws ParseException, IOException {
        int i = 0;
        while (i < cArr.length) {
            int i2 = bufferedReader.read(this.zaqq, 0, cArr.length - i);
            if (i2 == -1) {
                throw new ParseException("Unexpected EOF");
            }
            for (int i3 = 0; i3 < i2; i3++) {
                if (cArr[i3 + i] != this.zaqq[i3]) {
                    throw new ParseException("Unexpected character");
                }
            }
            i += i2;
        }
    }

    private final void zak(int i) throws ParseException {
        if (this.zara.isEmpty()) {
            throw new ParseException(new StringBuilder(46).append("Expected state ").append(i).append(" but had empty stack").toString());
        }
        int iIntValue = this.zara.pop().intValue();
        if (iIntValue != i) {
            throw new ParseException(new StringBuilder(46).append("Expected state ").append(i).append(" but had ").append(iIntValue).toString());
        }
    }
}
