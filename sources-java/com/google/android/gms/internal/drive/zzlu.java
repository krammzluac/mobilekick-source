package com.google.android.gms.internal.drive;

import androidx.core.text.HtmlCompat;
import androidx.core.view.MotionEventCompat;
import com.google.android.gms.drive.DriveFile;
import java.io.IOException;
import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import sun.misc.Unsafe;

/* JADX INFO: loaded from: classes.dex */
final class zzlu<T> implements zzmf<T> {
    private static final int[] zzub = new int[0];
    private static final Unsafe zzuc = zznd.zzff();
    private final int[] zzud;
    private final Object[] zzue;
    private final int zzuf;
    private final int zzug;
    private final zzlq zzuh;
    private final boolean zzui;
    private final boolean zzuj;
    private final boolean zzuk;
    private final boolean zzul;
    private final int[] zzum;
    private final int zzun;
    private final int zzuo;
    private final zzly zzup;
    private final zzla zzuq;
    private final zzmx<?, ?> zzur;
    private final zzjy<?> zzus;
    private final zzll zzut;

    private zzlu(int[] iArr, Object[] objArr, int i, int i2, zzlq zzlqVar, boolean z, boolean z2, int[] iArr2, int i3, int i4, zzly zzlyVar, zzla zzlaVar, zzmx<?, ?> zzmxVar, zzjy<?> zzjyVar, zzll zzllVar) {
        this.zzud = iArr;
        this.zzue = objArr;
        this.zzuf = i;
        this.zzug = i2;
        this.zzuj = zzlqVar instanceof zzkk;
        this.zzuk = z;
        this.zzui = zzjyVar != null && zzjyVar.zze(zzlqVar);
        this.zzul = false;
        this.zzum = iArr2;
        this.zzun = i3;
        this.zzuo = i4;
        this.zzup = zzlyVar;
        this.zzuq = zzlaVar;
        this.zzur = zzmxVar;
        this.zzus = zzjyVar;
        this.zzuh = zzlqVar;
        this.zzut = zzllVar;
    }

    /* JADX WARN: Code duplicated, block: B:193:0x04cb  */
    static <T> zzlu<T> zza(Class<T> cls, zzlo zzloVar, zzly zzlyVar, zzla zzlaVar, zzmx<?, ?> zzmxVar, zzjy<?> zzjyVar, zzll zzllVar) {
        int i;
        int i2;
        int i3;
        int i4;
        int i5;
        int i6;
        int i7;
        int i8;
        int i9;
        int[] iArr;
        int i10;
        int i11;
        int i12;
        char cCharAt;
        char cCharAt2;
        char cCharAt3;
        char cCharAt4;
        char cCharAt5;
        char cCharAt6;
        char cCharAt7;
        char cCharAt8;
        int i13;
        int i14;
        int i15;
        int i16;
        int i17;
        int i18;
        int iObjectFieldOffset;
        int i19;
        int iObjectFieldOffset2;
        int i20;
        int i21;
        int i22;
        int i23;
        Field fieldZza;
        char cCharAt9;
        int i24;
        int i25;
        int i26;
        Field fieldZza2;
        Field fieldZza3;
        int i27;
        char cCharAt10;
        char cCharAt11;
        char cCharAt12;
        int i28;
        char cCharAt13;
        char cCharAt14;
        if (zzloVar instanceof zzme) {
            zzme zzmeVar = (zzme) zzloVar;
            boolean z = zzmeVar.zzec() == zzkk.zze.zzsg;
            String strZzek = zzmeVar.zzek();
            int length = strZzek.length();
            int i29 = 1;
            char cCharAt15 = strZzek.charAt(0);
            if (cCharAt15 >= 55296) {
                int i30 = cCharAt15 & 8191;
                int i31 = 13;
                while (true) {
                    i2 = i29 + 1;
                    cCharAt14 = strZzek.charAt(i29);
                    if (cCharAt14 < 55296) {
                        break;
                    }
                    i30 |= (cCharAt14 & 8191) << i31;
                    i31 += 13;
                    i29 = i2;
                }
                i = (cCharAt14 << i31) | i30;
            } else {
                i = cCharAt15;
                i2 = 1;
            }
            int i32 = i2 + 1;
            int iCharAt = strZzek.charAt(i2);
            if (iCharAt >= 55296) {
                int i33 = iCharAt & 8191;
                int i34 = 13;
                while (true) {
                    i28 = i32 + 1;
                    cCharAt13 = strZzek.charAt(i32);
                    if (cCharAt13 < 55296) {
                        break;
                    }
                    i33 |= (cCharAt13 & 8191) << i34;
                    i34 += 13;
                    i32 = i28;
                }
                iCharAt = (cCharAt13 << i34) | i33;
                i3 = i28;
            } else {
                i3 = i32;
            }
            if (iCharAt == 0) {
                i11 = 0;
                i5 = 0;
                i6 = 0;
                i7 = 0;
                i9 = 0;
                iArr = zzub;
                i10 = 0;
                i12 = 0;
            } else {
                int i35 = i3 + 1;
                int iCharAt2 = strZzek.charAt(i3);
                if (iCharAt2 >= 55296) {
                    int i36 = iCharAt2 & 8191;
                    int i37 = 13;
                    while (true) {
                        i4 = i35 + 1;
                        cCharAt8 = strZzek.charAt(i35);
                        if (cCharAt8 < 55296) {
                            break;
                        }
                        i36 |= (cCharAt8 & 8191) << i37;
                        i37 += 13;
                        i35 = i4;
                    }
                    iCharAt2 = (cCharAt8 << i37) | i36;
                } else {
                    i4 = i35;
                }
                int i38 = i4 + 1;
                int iCharAt3 = strZzek.charAt(i4);
                if (iCharAt3 >= 55296) {
                    int i39 = iCharAt3 & 8191;
                    int i40 = 13;
                    while (true) {
                        int i41 = i38;
                        i38 = i41 + 1;
                        cCharAt7 = strZzek.charAt(i41);
                        if (cCharAt7 < 55296) {
                            break;
                        }
                        i39 |= (cCharAt7 & 8191) << i40;
                        i40 += 13;
                    }
                    iCharAt3 = (cCharAt7 << i40) | i39;
                }
                int i42 = i38 + 1;
                int iCharAt4 = strZzek.charAt(i38);
                if (iCharAt4 >= 55296) {
                    int i43 = iCharAt4 & 8191;
                    int i44 = 13;
                    while (true) {
                        int i45 = i42;
                        i42 = i45 + 1;
                        cCharAt6 = strZzek.charAt(i45);
                        if (cCharAt6 < 55296) {
                            break;
                        }
                        i43 |= (cCharAt6 & 8191) << i44;
                        i44 += 13;
                    }
                    iCharAt4 = (cCharAt6 << i44) | i43;
                }
                int i46 = i42 + 1;
                char cCharAt16 = strZzek.charAt(i42);
                if (cCharAt16 >= 55296) {
                    int i47 = cCharAt16 & 8191;
                    int i48 = 13;
                    while (true) {
                        int i49 = i46;
                        i46 = i49 + 1;
                        cCharAt5 = strZzek.charAt(i49);
                        if (cCharAt5 < 55296) {
                            break;
                        }
                        i47 |= (cCharAt5 & 8191) << i48;
                        i48 += 13;
                    }
                    i5 = (cCharAt5 << i48) | i47;
                } else {
                    i5 = cCharAt16;
                }
                int i50 = i46 + 1;
                char cCharAt17 = strZzek.charAt(i46);
                if (cCharAt17 >= 55296) {
                    int i51 = cCharAt17 & 8191;
                    int i52 = 13;
                    while (true) {
                        int i53 = i50;
                        i50 = i53 + 1;
                        cCharAt4 = strZzek.charAt(i53);
                        if (cCharAt4 < 55296) {
                            break;
                        }
                        i51 |= (cCharAt4 & 8191) << i52;
                        i52 += 13;
                    }
                    i6 = (cCharAt4 << i52) | i51;
                } else {
                    i6 = cCharAt17;
                }
                int i54 = i50 + 1;
                char cCharAt18 = strZzek.charAt(i50);
                if (cCharAt18 >= 55296) {
                    int i55 = cCharAt18 & 8191;
                    int i56 = 13;
                    while (true) {
                        int i57 = i54;
                        i54 = i57 + 1;
                        cCharAt3 = strZzek.charAt(i57);
                        if (cCharAt3 < 55296) {
                            break;
                        }
                        i55 |= (cCharAt3 & 8191) << i56;
                        i56 += 13;
                    }
                    i7 = (cCharAt3 << i56) | i55;
                } else {
                    i7 = cCharAt18;
                }
                int i58 = i54 + 1;
                int iCharAt5 = strZzek.charAt(i54);
                if (iCharAt5 >= 55296) {
                    int i59 = iCharAt5 & 8191;
                    int i60 = 13;
                    while (true) {
                        i8 = i58 + 1;
                        cCharAt2 = strZzek.charAt(i58);
                        if (cCharAt2 < 55296) {
                            break;
                        }
                        i59 |= (cCharAt2 & 8191) << i60;
                        i60 += 13;
                        i58 = i8;
                    }
                    iCharAt5 = (cCharAt2 << i60) | i59;
                } else {
                    i8 = i58;
                }
                i3 = i8 + 1;
                char cCharAt19 = strZzek.charAt(i8);
                if (cCharAt19 >= 55296) {
                    int i61 = cCharAt19 & 8191;
                    int i62 = 13;
                    while (true) {
                        int i63 = i3;
                        i3 = i63 + 1;
                        cCharAt = strZzek.charAt(i63);
                        if (cCharAt < 55296) {
                            break;
                        }
                        i61 |= (cCharAt & 8191) << i62;
                        i62 += 13;
                    }
                    i9 = (cCharAt << i62) | i61;
                } else {
                    i9 = cCharAt19;
                }
                iArr = new int[iCharAt5 + i9 + i7];
                i10 = iCharAt3 + (iCharAt2 << 1);
                i11 = iCharAt4;
                i12 = iCharAt2;
            }
            Unsafe unsafe = zzuc;
            Object[] objArrZzel = zzmeVar.zzel();
            int i64 = 0;
            Class<?> cls2 = zzmeVar.zzee().getClass();
            int[] iArr2 = new int[i6 * 3];
            Object[] objArr = new Object[i6 << 1];
            int i65 = i9 + i7;
            int i66 = 0;
            int i67 = i9;
            int i68 = i10;
            while (i3 < length) {
                int i69 = i3 + 1;
                char cCharAt20 = strZzek.charAt(i3);
                if (cCharAt20 >= 55296) {
                    int i70 = cCharAt20 & 8191;
                    int i71 = 13;
                    while (true) {
                        i14 = i69 + 1;
                        cCharAt12 = strZzek.charAt(i69);
                        if (cCharAt12 < 55296) {
                            break;
                        }
                        i70 |= (cCharAt12 & 8191) << i71;
                        i71 += 13;
                        i69 = i14;
                    }
                    i13 = (cCharAt12 << i71) | i70;
                } else {
                    i13 = cCharAt20;
                    i14 = i69;
                }
                int i72 = i14 + 1;
                char cCharAt21 = strZzek.charAt(i14);
                if (cCharAt21 >= 55296) {
                    int i73 = cCharAt21 & 8191;
                    int i74 = 13;
                    while (true) {
                        int i75 = i72;
                        i72 = i75 + 1;
                        cCharAt11 = strZzek.charAt(i75);
                        if (cCharAt11 < 55296) {
                            break;
                        }
                        i73 |= (cCharAt11 & 8191) << i74;
                        i74 += 13;
                    }
                    i15 = (cCharAt11 << i74) | i73;
                    i16 = i72;
                } else {
                    i15 = cCharAt21;
                    i16 = i72;
                }
                int i76 = i15 & 255;
                if ((i15 & 1024) != 0) {
                    iArr[i64] = i66;
                    i17 = i64 + 1;
                } else {
                    i17 = i64;
                }
                if (i76 >= 51) {
                    int i77 = i16 + 1;
                    char cCharAt22 = strZzek.charAt(i16);
                    if (cCharAt22 >= 55296) {
                        int i78 = cCharAt22 & 8191;
                        int i79 = 13;
                        while (true) {
                            i27 = i77 + 1;
                            cCharAt10 = strZzek.charAt(i77);
                            if (cCharAt10 < 55296) {
                                break;
                            }
                            i78 |= (cCharAt10 & 8191) << i79;
                            i79 += 13;
                            i77 = i27;
                        }
                        i24 = (cCharAt10 << i79) | i78;
                        i25 = i27;
                    } else {
                        i24 = cCharAt22;
                        i25 = i77;
                    }
                    int i80 = i76 - 51;
                    if (i80 == 9 || i80 == 17) {
                        objArr[((i66 / 3) << 1) + 1] = objArrZzel[i68];
                        i26 = i68 + 1;
                    } else if (i80 == 12 && (i & 1) == 1) {
                        objArr[((i66 / 3) << 1) + 1] = objArrZzel[i68];
                        i26 = i68 + 1;
                    } else {
                        i26 = i68;
                    }
                    int i81 = i24 << 1;
                    Object obj = objArrZzel[i81];
                    if (obj instanceof Field) {
                        fieldZza2 = (Field) obj;
                    } else {
                        fieldZza2 = zza(cls2, (String) obj);
                        objArrZzel[i81] = fieldZza2;
                    }
                    iObjectFieldOffset2 = (int) unsafe.objectFieldOffset(fieldZza2);
                    int i82 = i81 + 1;
                    Object obj2 = objArrZzel[i82];
                    if (obj2 instanceof Field) {
                        fieldZza3 = (Field) obj2;
                    } else {
                        fieldZza3 = zza(cls2, (String) obj2);
                        objArrZzel[i82] = fieldZza3;
                    }
                    iObjectFieldOffset = (int) unsafe.objectFieldOffset(fieldZza3);
                    i19 = 0;
                    i20 = i67;
                    i21 = i26;
                    i16 = i25;
                } else {
                    int i83 = i68 + 1;
                    Field fieldZza4 = zza(cls2, (String) objArrZzel[i68]);
                    if (i76 == 9 || i76 == 17) {
                        objArr[((i66 / 3) << 1) + 1] = fieldZza4.getType();
                        i18 = i67;
                    } else if (i76 == 27 || i76 == 49) {
                        objArr[((i66 / 3) << 1) + 1] = objArrZzel[i83];
                        i18 = i67;
                        i83++;
                    } else if (i76 == 12 || i76 == 30 || i76 == 44) {
                        if ((i & 1) == 1) {
                            objArr[((i66 / 3) << 1) + 1] = objArrZzel[i83];
                            i18 = i67;
                            i83++;
                        } else {
                            i18 = i67;
                        }
                    } else if (i76 == 50) {
                        int i84 = i67 + 1;
                        iArr[i67] = i66;
                        int i85 = i83 + 1;
                        objArr[(i66 / 3) << 1] = objArrZzel[i83];
                        if ((i15 & 2048) != 0) {
                            i83 = i85 + 1;
                            objArr[((i66 / 3) << 1) + 1] = objArrZzel[i85];
                            i18 = i84;
                        } else {
                            i18 = i84;
                            i83 = i85;
                        }
                    } else {
                        i18 = i67;
                    }
                    int iObjectFieldOffset3 = (int) unsafe.objectFieldOffset(fieldZza4);
                    if ((i & 1) == 1 && i76 <= 17) {
                        int i86 = i16 + 1;
                        char cCharAt23 = strZzek.charAt(i16);
                        if (cCharAt23 >= 55296) {
                            int i87 = cCharAt23 & 8191;
                            int i88 = 13;
                            while (true) {
                                i23 = i86 + 1;
                                cCharAt9 = strZzek.charAt(i86);
                                if (cCharAt9 < 55296) {
                                    break;
                                }
                                i87 |= (cCharAt9 & 8191) << i88;
                                i88 += 13;
                                i86 = i23;
                            }
                            i22 = (cCharAt9 << i88) | i87;
                        } else {
                            i22 = cCharAt23;
                            i23 = i86;
                        }
                        int i89 = (i22 / 32) + (i12 << 1);
                        Object obj3 = objArrZzel[i89];
                        if (obj3 instanceof Field) {
                            fieldZza = (Field) obj3;
                        } else {
                            fieldZza = zza(cls2, (String) obj3);
                            objArrZzel[i89] = fieldZza;
                        }
                        iObjectFieldOffset = (int) unsafe.objectFieldOffset(fieldZza);
                        i19 = i22 % 32;
                        i16 = i23;
                    } else {
                        iObjectFieldOffset = 0;
                        i19 = 0;
                    }
                    if (i76 < 18 || i76 > 49) {
                        iObjectFieldOffset2 = iObjectFieldOffset3;
                        i20 = i18;
                        i21 = i83;
                    } else {
                        iArr[i65] = iObjectFieldOffset3;
                        iObjectFieldOffset2 = iObjectFieldOffset3;
                        i65++;
                        i20 = i18;
                        i21 = i83;
                    }
                }
                int i90 = i66 + 1;
                iArr2[i66] = i13;
                int i91 = i90 + 1;
                iArr2[i90] = ((i15 & 256) != 0 ? DriveFile.MODE_READ_ONLY : 0) | ((i15 & 512) != 0 ? 536870912 : 0) | (i76 << 20) | iObjectFieldOffset2;
                iArr2[i91] = iObjectFieldOffset | (i19 << 20);
                i66 = i91 + 1;
                i67 = i20;
                i64 = i17;
                i68 = i21;
                i3 = i16;
            }
            return new zzlu<>(iArr2, objArr, i11, i5, zzmeVar.zzee(), z, false, iArr, i9, i9 + i7, zzlyVar, zzlaVar, zzmxVar, zzjyVar, zzllVar);
        }
        if (((zzms) zzloVar).zzec() == zzkk.zze.zzsg) {
        }
        throw new NoSuchMethodError();
    }

    private static Field zza(Class<?> cls, String str) {
        try {
            return cls.getDeclaredField(str);
        } catch (NoSuchFieldException e) {
            Field[] declaredFields = cls.getDeclaredFields();
            for (Field field : declaredFields) {
                if (str.equals(field.getName())) {
                    return field;
                }
            }
            String name = cls.getName();
            String string = Arrays.toString(declaredFields);
            throw new RuntimeException(new StringBuilder(String.valueOf(str).length() + 40 + String.valueOf(name).length() + String.valueOf(string).length()).append("Field ").append(str).append(" for ").append(name).append(" not found. Known fields are ").append(string).toString());
        }
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final T newInstance() {
        return (T) this.zzup.newInstance(this.zzuh);
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final boolean equals(T t, T t2) {
        boolean zZzd;
        int length = this.zzud.length;
        for (int i = 0; i < length; i += 3) {
            int iZzas = zzas(i);
            long j = iZzas & 1048575;
            switch ((iZzas & 267386880) >>> 20) {
                case 0:
                    zZzd = zzc(t, t2, i) && Double.doubleToLongBits(zznd.zzn(t, j)) == Double.doubleToLongBits(zznd.zzn(t2, j));
                    break;
                case 1:
                    zZzd = zzc(t, t2, i) && Float.floatToIntBits(zznd.zzm(t, j)) == Float.floatToIntBits(zznd.zzm(t2, j));
                    break;
                case 2:
                    zZzd = zzc(t, t2, i) && zznd.zzk(t, j) == zznd.zzk(t2, j);
                    break;
                case 3:
                    zZzd = zzc(t, t2, i) && zznd.zzk(t, j) == zznd.zzk(t2, j);
                    break;
                case 4:
                    zZzd = zzc(t, t2, i) && zznd.zzj(t, j) == zznd.zzj(t2, j);
                    break;
                case 5:
                    zZzd = zzc(t, t2, i) && zznd.zzk(t, j) == zznd.zzk(t2, j);
                    break;
                case 6:
                    zZzd = zzc(t, t2, i) && zznd.zzj(t, j) == zznd.zzj(t2, j);
                    break;
                case 7:
                    zZzd = zzc(t, t2, i) && zznd.zzl(t, j) == zznd.zzl(t2, j);
                    break;
                case 8:
                    zZzd = zzc(t, t2, i) && zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                case 9:
                    zZzd = zzc(t, t2, i) && zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                case 10:
                    zZzd = zzc(t, t2, i) && zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                case 11:
                    zZzd = zzc(t, t2, i) && zznd.zzj(t, j) == zznd.zzj(t2, j);
                    break;
                case MotionEventCompat.AXIS_RX /* 12 */:
                    zZzd = zzc(t, t2, i) && zznd.zzj(t, j) == zznd.zzj(t2, j);
                    break;
                case 13:
                    zZzd = zzc(t, t2, i) && zznd.zzj(t, j) == zznd.zzj(t2, j);
                    break;
                case 14:
                    zZzd = zzc(t, t2, i) && zznd.zzk(t, j) == zznd.zzk(t2, j);
                    break;
                case 15:
                    zZzd = zzc(t, t2, i) && zznd.zzj(t, j) == zznd.zzj(t2, j);
                    break;
                case 16:
                    zZzd = zzc(t, t2, i) && zznd.zzk(t, j) == zznd.zzk(t2, j);
                    break;
                case 17:
                    zZzd = zzc(t, t2, i) && zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                case 18:
                case 19:
                case 20:
                case MotionEventCompat.AXIS_WHEEL /* 21 */:
                case MotionEventCompat.AXIS_GAS /* 22 */:
                case MotionEventCompat.AXIS_BRAKE /* 23 */:
                case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                case 25:
                case MotionEventCompat.AXIS_SCROLL /* 26 */:
                case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                case 29:
                case 30:
                case 31:
                case 32:
                case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                case 48:
                case 49:
                    zZzd = zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                case 50:
                    zZzd = zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                case 51:
                case 52:
                case 53:
                case 54:
                case 55:
                case 56:
                case 57:
                case 58:
                case 59:
                case 60:
                case 61:
                case 62:
                case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                case 64:
                case 65:
                case 66:
                case 67:
                case 68:
                    int iZzat = zzat(i);
                    zZzd = zznd.zzj(t, iZzat & 1048575) == zznd.zzj(t2, iZzat & 1048575) && zzmh.zzd(zznd.zzo(t, j), zznd.zzo(t2, j));
                    break;
                default:
                    zZzd = true;
                    break;
            }
            if (!zZzd) {
                return false;
            }
        }
        if (!this.zzur.zzr(t).equals(this.zzur.zzr(t2))) {
            return false;
        }
        if (this.zzui) {
            return this.zzus.zzb(t).equals(this.zzus.zzb(t2));
        }
        return true;
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final int hashCode(T t) {
        int length = this.zzud.length;
        int i = 0;
        int iHashCode = 0;
        while (i < length) {
            int iZzas = zzas(i);
            int i2 = this.zzud[i];
            long j = 1048575 & iZzas;
            switch ((iZzas & 267386880) >>> 20) {
                case 0:
                    iHashCode = (iHashCode * 53) + zzkm.zzu(Double.doubleToLongBits(zznd.zzn(t, j)));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 1:
                    iHashCode = (iHashCode * 53) + Float.floatToIntBits(zznd.zzm(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 2:
                    iHashCode = (iHashCode * 53) + zzkm.zzu(zznd.zzk(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 3:
                    iHashCode = (iHashCode * 53) + zzkm.zzu(zznd.zzk(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 4:
                    iHashCode = (iHashCode * 53) + zznd.zzj(t, j);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 5:
                    iHashCode = (iHashCode * 53) + zzkm.zzu(zznd.zzk(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 6:
                    iHashCode = (iHashCode * 53) + zznd.zzj(t, j);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 7:
                    iHashCode = (iHashCode * 53) + zzkm.zze(zznd.zzl(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 8:
                    iHashCode = ((String) zznd.zzo(t, j)).hashCode() + (iHashCode * 53);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 9:
                    Object objZzo = zznd.zzo(t, j);
                    iHashCode = (objZzo != null ? objZzo.hashCode() : 37) + (iHashCode * 53);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 10:
                    iHashCode = (iHashCode * 53) + zznd.zzo(t, j).hashCode();
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 11:
                    iHashCode = (iHashCode * 53) + zznd.zzj(t, j);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case MotionEventCompat.AXIS_RX /* 12 */:
                    iHashCode = (iHashCode * 53) + zznd.zzj(t, j);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 13:
                    iHashCode = (iHashCode * 53) + zznd.zzj(t, j);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 14:
                    iHashCode = (iHashCode * 53) + zzkm.zzu(zznd.zzk(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 15:
                    iHashCode = (iHashCode * 53) + zznd.zzj(t, j);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 16:
                    iHashCode = (iHashCode * 53) + zzkm.zzu(zznd.zzk(t, j));
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 17:
                    Object objZzo2 = zznd.zzo(t, j);
                    iHashCode = (objZzo2 != null ? objZzo2.hashCode() : 37) + (iHashCode * 53);
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 18:
                case 19:
                case 20:
                case MotionEventCompat.AXIS_WHEEL /* 21 */:
                case MotionEventCompat.AXIS_GAS /* 22 */:
                case MotionEventCompat.AXIS_BRAKE /* 23 */:
                case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                case 25:
                case MotionEventCompat.AXIS_SCROLL /* 26 */:
                case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                case 29:
                case 30:
                case 31:
                case 32:
                case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                case 48:
                case 49:
                    iHashCode = (iHashCode * 53) + zznd.zzo(t, j).hashCode();
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 50:
                    iHashCode = (iHashCode * 53) + zznd.zzo(t, j).hashCode();
                    continue;
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 51:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zzu(Double.doubleToLongBits(zze(t, j)));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 52:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + Float.floatToIntBits(zzf(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 53:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zzu(zzh(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 54:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zzu(zzh(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 55:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzg(t, j);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 56:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zzu(zzh(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 57:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzg(t, j);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 58:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zze(zzi(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 59:
                    if (zza(t, i2, i)) {
                        iHashCode = ((String) zznd.zzo(t, j)).hashCode() + (iHashCode * 53);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 60:
                    if (zza(t, i2, i)) {
                        iHashCode = zznd.zzo(t, j).hashCode() + (iHashCode * 53);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 61:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zznd.zzo(t, j).hashCode();
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 62:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzg(t, j);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzg(t, j);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 64:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzg(t, j);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 65:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zzu(zzh(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 66:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzg(t, j);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 67:
                    if (zza(t, i2, i)) {
                        iHashCode = (iHashCode * 53) + zzkm.zzu(zzh(t, j));
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
                case 68:
                    if (zza(t, i2, i)) {
                        iHashCode = zznd.zzo(t, j).hashCode() + (iHashCode * 53);
                    }
                    i += 3;
                    iHashCode = iHashCode;
                    break;
            }
            i += 3;
            iHashCode = iHashCode;
        }
        int iHashCode2 = (iHashCode * 53) + this.zzur.zzr(t).hashCode();
        if (this.zzui) {
            return (iHashCode2 * 53) + this.zzus.zzb(t).hashCode();
        }
        return iHashCode2;
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final void zzc(T t, T t2) {
        if (t2 == null) {
            throw new NullPointerException();
        }
        for (int i = 0; i < this.zzud.length; i += 3) {
            int iZzas = zzas(i);
            long j = 1048575 & iZzas;
            int i2 = this.zzud[i];
            switch ((iZzas & 267386880) >>> 20) {
                case 0:
                    if (zza(t2, i)) {
                        zznd.zza(t, j, zznd.zzn(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 1:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzm(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 2:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzk(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 3:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzk(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 4:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzj(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 5:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzk(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 6:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzj(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 7:
                    if (zza(t2, i)) {
                        zznd.zza(t, j, zznd.zzl(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 8:
                    if (zza(t2, i)) {
                        zznd.zza(t, j, zznd.zzo(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 9:
                    zza(t, t2, i);
                    break;
                case 10:
                    if (zza(t2, i)) {
                        zznd.zza(t, j, zznd.zzo(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 11:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzj(t2, j));
                        zzb(t, i);
                    }
                    break;
                case MotionEventCompat.AXIS_RX /* 12 */:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzj(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 13:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzj(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 14:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzk(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 15:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzj(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 16:
                    if (zza(t2, i)) {
                        zznd.zza((Object) t, j, zznd.zzk(t2, j));
                        zzb(t, i);
                    }
                    break;
                case 17:
                    zza(t, t2, i);
                    break;
                case 18:
                case 19:
                case 20:
                case MotionEventCompat.AXIS_WHEEL /* 21 */:
                case MotionEventCompat.AXIS_GAS /* 22 */:
                case MotionEventCompat.AXIS_BRAKE /* 23 */:
                case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                case 25:
                case MotionEventCompat.AXIS_SCROLL /* 26 */:
                case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                case 29:
                case 30:
                case 31:
                case 32:
                case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                case 48:
                case 49:
                    this.zzuq.zza(t, t2, j);
                    break;
                case 50:
                    zzmh.zza(this.zzut, t, t2, j);
                    break;
                case 51:
                case 52:
                case 53:
                case 54:
                case 55:
                case 56:
                case 57:
                case 58:
                case 59:
                    if (zza(t2, i2, i)) {
                        zznd.zza(t, j, zznd.zzo(t2, j));
                        zzb(t, i2, i);
                    }
                    break;
                case 60:
                    zzb(t, t2, i);
                    break;
                case 61:
                case 62:
                case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                case 64:
                case 65:
                case 66:
                case 67:
                    if (zza(t2, i2, i)) {
                        zznd.zza(t, j, zznd.zzo(t2, j));
                        zzb(t, i2, i);
                    }
                    break;
                case 68:
                    zzb(t, t2, i);
                    break;
            }
        }
        if (!this.zzuk) {
            zzmh.zza(this.zzur, t, t2);
            if (this.zzui) {
                zzmh.zza(this.zzus, t, t2);
            }
        }
    }

    private final void zza(T t, T t2, int i) {
        long jZzas = zzas(i) & 1048575;
        if (zza(t2, i)) {
            Object objZzo = zznd.zzo(t, jZzas);
            Object objZzo2 = zznd.zzo(t2, jZzas);
            if (objZzo != null && objZzo2 != null) {
                zznd.zza(t, jZzas, zzkm.zza(objZzo, objZzo2));
                zzb(t, i);
            } else if (objZzo2 != null) {
                zznd.zza(t, jZzas, objZzo2);
                zzb(t, i);
            }
        }
    }

    private final void zzb(T t, T t2, int i) {
        int iZzas = zzas(i);
        int i2 = this.zzud[i];
        long j = iZzas & 1048575;
        if (zza(t2, i2, i)) {
            Object objZzo = zznd.zzo(t, j);
            Object objZzo2 = zznd.zzo(t2, j);
            if (objZzo != null && objZzo2 != null) {
                zznd.zza(t, j, zzkm.zza(objZzo, objZzo2));
                zzb(t, i2, i);
            } else if (objZzo2 != null) {
                zznd.zza(t, j, objZzo2);
                zzb(t, i2, i);
            }
        }
    }

    /* JADX WARN: Type inference fix 'apply assigned field type' failed
    java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$PrimitiveArg
    	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
    	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
    	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
    	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
     */
    @Override // com.google.android.gms.internal.drive.zzmf
    public final int zzn(T t) {
        int i;
        int i2;
        if (this.zzuk) {
            Unsafe unsafe = zzuc;
            int iZzc = 0;
            int i3 = 0;
            while (true) {
                int i4 = i3;
                if (i4 < this.zzud.length) {
                    int iZzas = zzas(i4);
                    int i5 = (267386880 & iZzas) >>> 20;
                    int i6 = this.zzud[i4];
                    long j = iZzas & 1048575;
                    if (i5 >= zzke.DOUBLE_LIST_PACKED.id() && i5 <= zzke.SINT64_LIST_PACKED.id()) {
                        i2 = this.zzud[i4 + 2] & 1048575;
                    } else {
                        i2 = 0;
                    }
                    switch (i5) {
                        case 0:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzb(i6, 0.0d);
                            }
                            break;
                        case 1:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzb(i6, 0.0f);
                            }
                            break;
                        case 2:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzd(i6, zznd.zzk(t, j));
                            }
                            break;
                        case 3:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zze(i6, zznd.zzk(t, j));
                            }
                            break;
                        case 4:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzg(i6, zznd.zzj(t, j));
                            }
                            break;
                        case 5:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzg(i6, 0L);
                            }
                            break;
                        case 6:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzj(i6, 0);
                            }
                            break;
                        case 7:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzc(i6, true);
                            }
                            break;
                        case 8:
                            if (zza(t, i4)) {
                                Object objZzo = zznd.zzo(t, j);
                                if (objZzo instanceof zzjc) {
                                    iZzc += zzjr.zzc(i6, (zzjc) objZzo);
                                } else {
                                    iZzc += zzjr.zzb(i6, (String) objZzo);
                                }
                            }
                            break;
                        case 9:
                            if (zza(t, i4)) {
                                iZzc += zzmh.zzc(i6, zznd.zzo(t, j), zzap(i4));
                            }
                            break;
                        case 10:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzc(i6, (zzjc) zznd.zzo(t, j));
                            }
                            break;
                        case 11:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzh(i6, zznd.zzj(t, j));
                            }
                            break;
                        case MotionEventCompat.AXIS_RX /* 12 */:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzl(i6, zznd.zzj(t, j));
                            }
                            break;
                        case 13:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzk(i6, 0);
                            }
                            break;
                        case 14:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzh(i6, 0L);
                            }
                            break;
                        case 15:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzi(i6, zznd.zzj(t, j));
                            }
                            break;
                        case 16:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzf(i6, zznd.zzk(t, j));
                            }
                            break;
                        case 17:
                            if (zza(t, i4)) {
                                iZzc += zzjr.zzc(i6, (zzlq) zznd.zzo(t, j), zzap(i4));
                            }
                            break;
                        case 18:
                            iZzc += zzmh.zzw(i6, zzd(t, j), false);
                            break;
                        case 19:
                            iZzc += zzmh.zzv(i6, zzd(t, j), false);
                            break;
                        case 20:
                            iZzc += zzmh.zzo(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_WHEEL /* 21 */:
                            iZzc += zzmh.zzp(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_GAS /* 22 */:
                            iZzc += zzmh.zzs(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_BRAKE /* 23 */:
                            iZzc += zzmh.zzw(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                            iZzc += zzmh.zzv(i6, zzd(t, j), false);
                            break;
                        case 25:
                            iZzc += zzmh.zzx(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_SCROLL /* 26 */:
                            iZzc += zzmh.zzc(i6, zzd(t, j));
                            break;
                        case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                            iZzc += zzmh.zzc(i6, (List<?>) zzd(t, j), zzap(i4));
                            break;
                        case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                            iZzc += zzmh.zzd(i6, (List<zzjc>) zzd(t, j));
                            break;
                        case 29:
                            iZzc += zzmh.zzt(i6, zzd(t, j), false);
                            break;
                        case 30:
                            iZzc += zzmh.zzr(i6, zzd(t, j), false);
                            break;
                        case 31:
                            iZzc += zzmh.zzv(i6, zzd(t, j), false);
                            break;
                        case 32:
                            iZzc += zzmh.zzw(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                            iZzc += zzmh.zzu(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                            iZzc += zzmh.zzq(i6, zzd(t, j), false);
                            break;
                        case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                            int iZzi = zzmh.zzi((List) unsafe.getObject(t, j));
                            if (iZzi > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzi);
                                }
                                iZzc += iZzi + zzjr.zzab(i6) + zzjr.zzad(iZzi);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                            int iZzh = zzmh.zzh((List) unsafe.getObject(t, j));
                            if (iZzh > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzh);
                                }
                                iZzc += iZzh + zzjr.zzab(i6) + zzjr.zzad(iZzh);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                            int iZza = zzmh.zza((List) unsafe.getObject(t, j));
                            if (iZza > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZza);
                                }
                                iZzc += iZza + zzjr.zzab(i6) + zzjr.zzad(iZza);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                            int iZzb = zzmh.zzb((List) unsafe.getObject(t, j));
                            if (iZzb > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzb);
                                }
                                iZzc += iZzb + zzjr.zzab(i6) + zzjr.zzad(iZzb);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                            int iZze = zzmh.zze((List) unsafe.getObject(t, j));
                            if (iZze > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZze);
                                }
                                iZzc += iZze + zzjr.zzab(i6) + zzjr.zzad(iZze);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                            int iZzi2 = zzmh.zzi((List) unsafe.getObject(t, j));
                            if (iZzi2 > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzi2);
                                }
                                iZzc += iZzi2 + zzjr.zzab(i6) + zzjr.zzad(iZzi2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                            int iZzh2 = zzmh.zzh((List) unsafe.getObject(t, j));
                            if (iZzh2 > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzh2);
                                }
                                iZzc += iZzh2 + zzjr.zzab(i6) + zzjr.zzad(iZzh2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                            int iZzj = zzmh.zzj((List) unsafe.getObject(t, j));
                            if (iZzj > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzj);
                                }
                                iZzc += iZzj + zzjr.zzab(i6) + zzjr.zzad(iZzj);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                            int iZzf = zzmh.zzf((List<Integer>) unsafe.getObject(t, j));
                            if (iZzf > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzf);
                                }
                                iZzc += iZzf + zzjr.zzab(i6) + zzjr.zzad(iZzf);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                            int iZzd = zzmh.zzd((List) unsafe.getObject(t, j));
                            if (iZzd > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzd);
                                }
                                iZzc += iZzd + zzjr.zzab(i6) + zzjr.zzad(iZzd);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                            int iZzh3 = zzmh.zzh((List) unsafe.getObject(t, j));
                            if (iZzh3 > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzh3);
                                }
                                iZzc += iZzh3 + zzjr.zzab(i6) + zzjr.zzad(iZzh3);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                            int iZzi3 = zzmh.zzi((List) unsafe.getObject(t, j));
                            if (iZzi3 > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzi3);
                                }
                                iZzc += iZzi3 + zzjr.zzab(i6) + zzjr.zzad(iZzi3);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                            int iZzg = zzmh.zzg((List<Integer>) unsafe.getObject(t, j));
                            if (iZzg > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzg);
                                }
                                iZzc += iZzg + zzjr.zzab(i6) + zzjr.zzad(iZzg);
                            }
                            break;
                        case 48:
                            int iZzc2 = zzmh.zzc((List) unsafe.getObject(t, j));
                            if (iZzc2 > 0) {
                                if (this.zzul) {
                                    unsafe.putInt(t, i2, iZzc2);
                                }
                                iZzc += iZzc2 + zzjr.zzab(i6) + zzjr.zzad(iZzc2);
                            }
                            break;
                        case 49:
                            iZzc += zzmh.zzd(i6, zzd(t, j), zzap(i4));
                            break;
                        case 50:
                            iZzc += this.zzut.zzb(i6, zznd.zzo(t, j), zzaq(i4));
                            break;
                        case 51:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzb(i6, 0.0d);
                            }
                            break;
                        case 52:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzb(i6, 0.0f);
                            }
                            break;
                        case 53:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzd(i6, zzh(t, j));
                            }
                            break;
                        case 54:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zze(i6, zzh(t, j));
                            }
                            break;
                        case 55:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzg(i6, zzg(t, j));
                            }
                            break;
                        case 56:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzg(i6, 0L);
                            }
                            break;
                        case 57:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzj(i6, 0);
                            }
                            break;
                        case 58:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzc(i6, true);
                            }
                            break;
                        case 59:
                            if (zza(t, i6, i4)) {
                                Object objZzo2 = zznd.zzo(t, j);
                                if (objZzo2 instanceof zzjc) {
                                    iZzc += zzjr.zzc(i6, (zzjc) objZzo2);
                                } else {
                                    iZzc += zzjr.zzb(i6, (String) objZzo2);
                                }
                            }
                            break;
                        case 60:
                            if (zza(t, i6, i4)) {
                                iZzc += zzmh.zzc(i6, zznd.zzo(t, j), zzap(i4));
                            }
                            break;
                        case 61:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzc(i6, (zzjc) zznd.zzo(t, j));
                            }
                            break;
                        case 62:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzh(i6, zzg(t, j));
                            }
                            break;
                        case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzl(i6, zzg(t, j));
                            }
                            break;
                        case 64:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzk(i6, 0);
                            }
                            break;
                        case 65:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzh(i6, 0L);
                            }
                            break;
                        case 66:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzi(i6, zzg(t, j));
                            }
                            break;
                        case 67:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzf(i6, zzh(t, j));
                            }
                            break;
                        case 68:
                            if (zza(t, i6, i4)) {
                                iZzc += zzjr.zzc(i6, (zzlq) zznd.zzo(t, j), zzap(i4));
                            }
                            break;
                    }
                    i3 = i4 + 3;
                } else {
                    return zza(this.zzur, t) + iZzc;
                }
            }
        } else {
            int iZzc3 = 0;
            Unsafe unsafe2 = zzuc;
            int i7 = -1;
            int i8 = 0;
            int i9 = 0;
            while (true) {
                int i10 = i9;
                if (i10 < this.zzud.length) {
                    int iZzas2 = zzas(i10);
                    int i11 = this.zzud[i10];
                    int i12 = (267386880 & iZzas2) >>> 20;
                    int i13 = 0;
                    if (i12 <= 17) {
                        i = this.zzud[i10 + 2];
                        int i14 = 1048575 & i;
                        int i15 = 1 << (i >>> 20);
                        if (i14 != i7) {
                            i8 = unsafe2.getInt(t, i14);
                            i7 = i14;
                        }
                        i13 = i15;
                    } else if (!this.zzul || i12 < zzke.DOUBLE_LIST_PACKED.id() || i12 > zzke.SINT64_LIST_PACKED.id()) {
                        i = 0;
                    } else {
                        i = this.zzud[i10 + 2] & 1048575;
                    }
                    long j2 = 1048575 & iZzas2;
                    switch (i12) {
                        case 0:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzb(i11, 0.0d);
                            }
                            break;
                        case 1:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzb(i11, 0.0f);
                            }
                            break;
                        case 2:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzd(i11, unsafe2.getLong(t, j2));
                            }
                            break;
                        case 3:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zze(i11, unsafe2.getLong(t, j2));
                            }
                            break;
                        case 4:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzg(i11, unsafe2.getInt(t, j2));
                            }
                            break;
                        case 5:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzg(i11, 0L);
                            }
                            break;
                        case 6:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzj(i11, 0);
                            }
                            break;
                        case 7:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzc(i11, true);
                            }
                            break;
                        case 8:
                            if ((i13 & i8) != 0) {
                                Object object = unsafe2.getObject(t, j2);
                                if (object instanceof zzjc) {
                                    iZzc3 += zzjr.zzc(i11, (zzjc) object);
                                } else {
                                    iZzc3 += zzjr.zzb(i11, (String) object);
                                }
                            }
                            break;
                        case 9:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzmh.zzc(i11, unsafe2.getObject(t, j2), zzap(i10));
                            }
                            break;
                        case 10:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzc(i11, (zzjc) unsafe2.getObject(t, j2));
                            }
                            break;
                        case 11:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzh(i11, unsafe2.getInt(t, j2));
                            }
                            break;
                        case MotionEventCompat.AXIS_RX /* 12 */:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzl(i11, unsafe2.getInt(t, j2));
                            }
                            break;
                        case 13:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzk(i11, 0);
                            }
                            break;
                        case 14:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzh(i11, 0L);
                            }
                            break;
                        case 15:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzi(i11, unsafe2.getInt(t, j2));
                            }
                            break;
                        case 16:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzf(i11, unsafe2.getLong(t, j2));
                            }
                            break;
                        case 17:
                            if ((i13 & i8) != 0) {
                                iZzc3 += zzjr.zzc(i11, (zzlq) unsafe2.getObject(t, j2), zzap(i10));
                            }
                            break;
                        case 18:
                            iZzc3 += zzmh.zzw(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case 19:
                            iZzc3 += zzmh.zzv(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case 20:
                            iZzc3 += zzmh.zzo(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_WHEEL /* 21 */:
                            iZzc3 += zzmh.zzp(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_GAS /* 22 */:
                            iZzc3 += zzmh.zzs(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_BRAKE /* 23 */:
                            iZzc3 += zzmh.zzw(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                            iZzc3 += zzmh.zzv(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case 25:
                            iZzc3 += zzmh.zzx(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_SCROLL /* 26 */:
                            iZzc3 += zzmh.zzc(i11, (List) unsafe2.getObject(t, j2));
                            break;
                        case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                            iZzc3 += zzmh.zzc(i11, (List<?>) unsafe2.getObject(t, j2), zzap(i10));
                            break;
                        case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                            iZzc3 += zzmh.zzd(i11, (List<zzjc>) unsafe2.getObject(t, j2));
                            break;
                        case 29:
                            iZzc3 += zzmh.zzt(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case 30:
                            iZzc3 += zzmh.zzr(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case 31:
                            iZzc3 += zzmh.zzv(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case 32:
                            iZzc3 += zzmh.zzw(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                            iZzc3 += zzmh.zzu(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                            iZzc3 += zzmh.zzq(i11, (List) unsafe2.getObject(t, j2), false);
                            break;
                        case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                            int iZzi4 = zzmh.zzi((List) unsafe2.getObject(t, j2));
                            if (iZzi4 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzi4);
                                }
                                iZzc3 += iZzi4 + zzjr.zzab(i11) + zzjr.zzad(iZzi4);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                            int iZzh4 = zzmh.zzh((List) unsafe2.getObject(t, j2));
                            if (iZzh4 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzh4);
                                }
                                iZzc3 += iZzh4 + zzjr.zzab(i11) + zzjr.zzad(iZzh4);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                            int iZza2 = zzmh.zza((List) unsafe2.getObject(t, j2));
                            if (iZza2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZza2);
                                }
                                iZzc3 += iZza2 + zzjr.zzab(i11) + zzjr.zzad(iZza2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                            int iZzb2 = zzmh.zzb((List) unsafe2.getObject(t, j2));
                            if (iZzb2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzb2);
                                }
                                iZzc3 += iZzb2 + zzjr.zzab(i11) + zzjr.zzad(iZzb2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                            int iZze2 = zzmh.zze((List) unsafe2.getObject(t, j2));
                            if (iZze2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZze2);
                                }
                                iZzc3 += iZze2 + zzjr.zzab(i11) + zzjr.zzad(iZze2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                            int iZzi5 = zzmh.zzi((List) unsafe2.getObject(t, j2));
                            if (iZzi5 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzi5);
                                }
                                iZzc3 += iZzi5 + zzjr.zzab(i11) + zzjr.zzad(iZzi5);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                            int iZzh5 = zzmh.zzh((List) unsafe2.getObject(t, j2));
                            if (iZzh5 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzh5);
                                }
                                iZzc3 += iZzh5 + zzjr.zzab(i11) + zzjr.zzad(iZzh5);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                            int iZzj2 = zzmh.zzj((List) unsafe2.getObject(t, j2));
                            if (iZzj2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzj2);
                                }
                                iZzc3 += iZzj2 + zzjr.zzab(i11) + zzjr.zzad(iZzj2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                            int iZzf2 = zzmh.zzf((List<Integer>) unsafe2.getObject(t, j2));
                            if (iZzf2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzf2);
                                }
                                iZzc3 += iZzf2 + zzjr.zzab(i11) + zzjr.zzad(iZzf2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                            int iZzd2 = zzmh.zzd((List) unsafe2.getObject(t, j2));
                            if (iZzd2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzd2);
                                }
                                iZzc3 += iZzd2 + zzjr.zzab(i11) + zzjr.zzad(iZzd2);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                            int iZzh6 = zzmh.zzh((List) unsafe2.getObject(t, j2));
                            if (iZzh6 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzh6);
                                }
                                iZzc3 += iZzh6 + zzjr.zzab(i11) + zzjr.zzad(iZzh6);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                            int iZzi6 = zzmh.zzi((List) unsafe2.getObject(t, j2));
                            if (iZzi6 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzi6);
                                }
                                iZzc3 += iZzi6 + zzjr.zzab(i11) + zzjr.zzad(iZzi6);
                            }
                            break;
                        case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                            int iZzg2 = zzmh.zzg((List<Integer>) unsafe2.getObject(t, j2));
                            if (iZzg2 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzg2);
                                }
                                iZzc3 += iZzg2 + zzjr.zzab(i11) + zzjr.zzad(iZzg2);
                            }
                            break;
                        case 48:
                            int iZzc4 = zzmh.zzc((List) unsafe2.getObject(t, j2));
                            if (iZzc4 > 0) {
                                if (this.zzul) {
                                    unsafe2.putInt(t, i, iZzc4);
                                }
                                iZzc3 += iZzc4 + zzjr.zzab(i11) + zzjr.zzad(iZzc4);
                            }
                            break;
                        case 49:
                            iZzc3 += zzmh.zzd(i11, (List) unsafe2.getObject(t, j2), zzap(i10));
                            break;
                        case 50:
                            iZzc3 += this.zzut.zzb(i11, unsafe2.getObject(t, j2), zzaq(i10));
                            break;
                        case 51:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzb(i11, 0.0d);
                            }
                            break;
                        case 52:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzb(i11, 0.0f);
                            }
                            break;
                        case 53:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzd(i11, zzh(t, j2));
                            }
                            break;
                        case 54:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zze(i11, zzh(t, j2));
                            }
                            break;
                        case 55:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzg(i11, zzg(t, j2));
                            }
                            break;
                        case 56:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzg(i11, 0L);
                            }
                            break;
                        case 57:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzj(i11, 0);
                            }
                            break;
                        case 58:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzc(i11, true);
                            }
                            break;
                        case 59:
                            if (zza(t, i11, i10)) {
                                Object object2 = unsafe2.getObject(t, j2);
                                if (object2 instanceof zzjc) {
                                    iZzc3 += zzjr.zzc(i11, (zzjc) object2);
                                } else {
                                    iZzc3 += zzjr.zzb(i11, (String) object2);
                                }
                            }
                            break;
                        case 60:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzmh.zzc(i11, unsafe2.getObject(t, j2), zzap(i10));
                            }
                            break;
                        case 61:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzc(i11, (zzjc) unsafe2.getObject(t, j2));
                            }
                            break;
                        case 62:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzh(i11, zzg(t, j2));
                            }
                            break;
                        case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzl(i11, zzg(t, j2));
                            }
                            break;
                        case 64:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzk(i11, 0);
                            }
                            break;
                        case 65:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzh(i11, 0L);
                            }
                            break;
                        case 66:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzi(i11, zzg(t, j2));
                            }
                            break;
                        case 67:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzf(i11, zzh(t, j2));
                            }
                            break;
                        case 68:
                            if (zza(t, i11, i10)) {
                                iZzc3 += zzjr.zzc(i11, (zzlq) unsafe2.getObject(t, j2), zzap(i10));
                            }
                            break;
                    }
                    i9 = i10 + 3;
                } else {
                    int iZza3 = iZzc3 + zza(this.zzur, t);
                    if (!this.zzui) {
                        return iZza3;
                    }
                    zzkb<T> zzkbVarZzb = this.zzus.zzb(t);
                    int iZzb3 = 0;
                    int i16 = 0;
                    while (true) {
                        int i17 = i16;
                        if (i17 < zzkbVarZzb.zzos.zzer()) {
                            Map.Entry entryZzaw = zzkbVarZzb.zzos.zzaw(i17);
                            iZzb3 += zzkb.zzb((zzkd<?>) entryZzaw.getKey(), entryZzaw.getValue());
                            i16 = i17 + 1;
                        } else {
                            for (Map.Entry entry : zzkbVarZzb.zzos.zzes()) {
                                iZzb3 += zzkb.zzb((zzkd<?>) entry.getKey(), entry.getValue());
                            }
                            return iZza3 + iZzb3;
                        }
                    }
                }
            }
        }
    }

    private static <UT, UB> int zza(zzmx<UT, UB> zzmxVar, T t) {
        return zzmxVar.zzn(zzmxVar.zzr(t));
    }

    private static <E> List<E> zzd(Object obj, long j) {
        return (List) zznd.zzo(obj, j);
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final void zza(T t, zzns zznsVar) throws IOException {
        if (zznsVar.zzcd() == zzkk.zze.zzsj) {
            zza(this.zzur, t, zznsVar);
            Iterator itDescendingIterator = null;
            Map.Entry<?, ?> entry = null;
            if (this.zzui) {
                zzkb<T> zzkbVarZzb = this.zzus.zzb(t);
                if (!zzkbVarZzb.zzos.isEmpty()) {
                    itDescendingIterator = zzkbVarZzb.descendingIterator();
                    entry = (Map.Entry) itDescendingIterator.next();
                }
            }
            int length = this.zzud.length - 3;
            while (length >= 0) {
                int iZzas = zzas(length);
                int i = this.zzud[length];
                Map.Entry<?, ?> entry2 = entry;
                while (entry2 != null && this.zzus.zza(entry2) > i) {
                    this.zzus.zza(zznsVar, entry2);
                    entry2 = itDescendingIterator.hasNext() ? (Map.Entry) itDescendingIterator.next() : null;
                }
                switch ((267386880 & iZzas) >>> 20) {
                    case 0:
                        if (zza(t, length)) {
                            zznsVar.zza(i, zznd.zzn(t, 1048575 & iZzas));
                        }
                        break;
                    case 1:
                        if (zza(t, length)) {
                            zznsVar.zza(i, zznd.zzm(t, 1048575 & iZzas));
                        }
                        break;
                    case 2:
                        if (zza(t, length)) {
                            zznsVar.zzi(i, zznd.zzk(t, 1048575 & iZzas));
                        }
                        break;
                    case 3:
                        if (zza(t, length)) {
                            zznsVar.zza(i, zznd.zzk(t, 1048575 & iZzas));
                        }
                        break;
                    case 4:
                        if (zza(t, length)) {
                            zznsVar.zzc(i, zznd.zzj(t, 1048575 & iZzas));
                        }
                        break;
                    case 5:
                        if (zza(t, length)) {
                            zznsVar.zzc(i, zznd.zzk(t, 1048575 & iZzas));
                        }
                        break;
                    case 6:
                        if (zza(t, length)) {
                            zznsVar.zzf(i, zznd.zzj(t, 1048575 & iZzas));
                        }
                        break;
                    case 7:
                        if (zza(t, length)) {
                            zznsVar.zzb(i, zznd.zzl(t, 1048575 & iZzas));
                        }
                        break;
                    case 8:
                        if (zza(t, length)) {
                            zza(i, zznd.zzo(t, 1048575 & iZzas), zznsVar);
                        }
                        break;
                    case 9:
                        if (zza(t, length)) {
                            zznsVar.zza(i, zznd.zzo(t, 1048575 & iZzas), zzap(length));
                        }
                        break;
                    case 10:
                        if (zza(t, length)) {
                            zznsVar.zza(i, (zzjc) zznd.zzo(t, 1048575 & iZzas));
                        }
                        break;
                    case 11:
                        if (zza(t, length)) {
                            zznsVar.zzd(i, zznd.zzj(t, 1048575 & iZzas));
                        }
                        break;
                    case MotionEventCompat.AXIS_RX /* 12 */:
                        if (zza(t, length)) {
                            zznsVar.zzn(i, zznd.zzj(t, 1048575 & iZzas));
                        }
                        break;
                    case 13:
                        if (zza(t, length)) {
                            zznsVar.zzm(i, zznd.zzj(t, 1048575 & iZzas));
                        }
                        break;
                    case 14:
                        if (zza(t, length)) {
                            zznsVar.zzj(i, zznd.zzk(t, 1048575 & iZzas));
                        }
                        break;
                    case 15:
                        if (zza(t, length)) {
                            zznsVar.zze(i, zznd.zzj(t, 1048575 & iZzas));
                        }
                        break;
                    case 16:
                        if (zza(t, length)) {
                            zznsVar.zzb(i, zznd.zzk(t, 1048575 & iZzas));
                        }
                        break;
                    case 17:
                        if (zza(t, length)) {
                            zznsVar.zzb(i, zznd.zzo(t, 1048575 & iZzas), zzap(length));
                        }
                        break;
                    case 18:
                        zzmh.zza(this.zzud[length], (List<Double>) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case 19:
                        zzmh.zzb(this.zzud[length], (List<Float>) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case 20:
                        zzmh.zzc(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_WHEEL /* 21 */:
                        zzmh.zzd(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GAS /* 22 */:
                        zzmh.zzh(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_BRAKE /* 23 */:
                        zzmh.zzf(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                        zzmh.zzk(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case 25:
                        zzmh.zzn(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_SCROLL /* 26 */:
                        zzmh.zza(this.zzud[length], (List<String>) zznd.zzo(t, 1048575 & iZzas), zznsVar);
                        break;
                    case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                        zzmh.zza(this.zzud[length], (List<?>) zznd.zzo(t, 1048575 & iZzas), zznsVar, zzap(length));
                        break;
                    case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                        zzmh.zzb(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar);
                        break;
                    case 29:
                        zzmh.zzi(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case 30:
                        zzmh.zzm(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case 31:
                        zzmh.zzl(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case 32:
                        zzmh.zzg(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                        zzmh.zzj(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                        zzmh.zze(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                        zzmh.zza(this.zzud[length], (List<Double>) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                        zzmh.zzb(this.zzud[length], (List<Float>) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                        zzmh.zzc(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                        zzmh.zzd(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                        zzmh.zzh(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                        zzmh.zzf(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                        zzmh.zzk(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                        zzmh.zzn(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                        zzmh.zzi(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                        zzmh.zzm(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                        zzmh.zzl(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                        zzmh.zzg(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                        zzmh.zzj(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case 48:
                        zzmh.zze(this.zzud[length], (List) zznd.zzo(t, 1048575 & iZzas), zznsVar, true);
                        break;
                    case 49:
                        zzmh.zzb(this.zzud[length], (List<?>) zznd.zzo(t, 1048575 & iZzas), zznsVar, zzap(length));
                        break;
                    case 50:
                        zza(zznsVar, i, zznd.zzo(t, 1048575 & iZzas), length);
                        break;
                    case 51:
                        if (zza(t, i, length)) {
                            zznsVar.zza(i, zze(t, 1048575 & iZzas));
                        }
                        break;
                    case 52:
                        if (zza(t, i, length)) {
                            zznsVar.zza(i, zzf(t, 1048575 & iZzas));
                        }
                        break;
                    case 53:
                        if (zza(t, i, length)) {
                            zznsVar.zzi(i, zzh(t, 1048575 & iZzas));
                        }
                        break;
                    case 54:
                        if (zza(t, i, length)) {
                            zznsVar.zza(i, zzh(t, 1048575 & iZzas));
                        }
                        break;
                    case 55:
                        if (zza(t, i, length)) {
                            zznsVar.zzc(i, zzg(t, 1048575 & iZzas));
                        }
                        break;
                    case 56:
                        if (zza(t, i, length)) {
                            zznsVar.zzc(i, zzh(t, 1048575 & iZzas));
                        }
                        break;
                    case 57:
                        if (zza(t, i, length)) {
                            zznsVar.zzf(i, zzg(t, 1048575 & iZzas));
                        }
                        break;
                    case 58:
                        if (zza(t, i, length)) {
                            zznsVar.zzb(i, zzi(t, 1048575 & iZzas));
                        }
                        break;
                    case 59:
                        if (zza(t, i, length)) {
                            zza(i, zznd.zzo(t, 1048575 & iZzas), zznsVar);
                        }
                        break;
                    case 60:
                        if (zza(t, i, length)) {
                            zznsVar.zza(i, zznd.zzo(t, 1048575 & iZzas), zzap(length));
                        }
                        break;
                    case 61:
                        if (zza(t, i, length)) {
                            zznsVar.zza(i, (zzjc) zznd.zzo(t, 1048575 & iZzas));
                        }
                        break;
                    case 62:
                        if (zza(t, i, length)) {
                            zznsVar.zzd(i, zzg(t, 1048575 & iZzas));
                        }
                        break;
                    case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                        if (zza(t, i, length)) {
                            zznsVar.zzn(i, zzg(t, 1048575 & iZzas));
                        }
                        break;
                    case 64:
                        if (zza(t, i, length)) {
                            zznsVar.zzm(i, zzg(t, 1048575 & iZzas));
                        }
                        break;
                    case 65:
                        if (zza(t, i, length)) {
                            zznsVar.zzj(i, zzh(t, 1048575 & iZzas));
                        }
                        break;
                    case 66:
                        if (zza(t, i, length)) {
                            zznsVar.zze(i, zzg(t, 1048575 & iZzas));
                        }
                        break;
                    case 67:
                        if (zza(t, i, length)) {
                            zznsVar.zzb(i, zzh(t, 1048575 & iZzas));
                        }
                        break;
                    case 68:
                        if (zza(t, i, length)) {
                            zznsVar.zzb(i, zznd.zzo(t, 1048575 & iZzas), zzap(length));
                        }
                        break;
                }
                length -= 3;
                entry = entry2;
            }
            while (entry != null) {
                this.zzus.zza(zznsVar, entry);
                entry = itDescendingIterator.hasNext() ? (Map.Entry) itDescendingIterator.next() : null;
            }
            return;
        }
        if (this.zzuk) {
            Iterator it = null;
            Map.Entry<?, ?> entry3 = null;
            if (this.zzui) {
                zzkb<T> zzkbVarZzb2 = this.zzus.zzb(t);
                if (!zzkbVarZzb2.zzos.isEmpty()) {
                    it = zzkbVarZzb2.iterator();
                    entry3 = (Map.Entry) it.next();
                }
            }
            int length2 = this.zzud.length;
            int i2 = 0;
            while (i2 < length2) {
                int iZzas2 = zzas(i2);
                int i3 = this.zzud[i2];
                Map.Entry<?, ?> entry4 = entry3;
                while (entry4 != null && this.zzus.zza(entry4) <= i3) {
                    this.zzus.zza(zznsVar, entry4);
                    entry4 = it.hasNext() ? (Map.Entry) it.next() : null;
                }
                switch ((267386880 & iZzas2) >>> 20) {
                    case 0:
                        if (zza(t, i2)) {
                            zznsVar.zza(i3, zznd.zzn(t, 1048575 & iZzas2));
                        }
                        break;
                    case 1:
                        if (zza(t, i2)) {
                            zznsVar.zza(i3, zznd.zzm(t, 1048575 & iZzas2));
                        }
                        break;
                    case 2:
                        if (zza(t, i2)) {
                            zznsVar.zzi(i3, zznd.zzk(t, 1048575 & iZzas2));
                        }
                        break;
                    case 3:
                        if (zza(t, i2)) {
                            zznsVar.zza(i3, zznd.zzk(t, 1048575 & iZzas2));
                        }
                        break;
                    case 4:
                        if (zza(t, i2)) {
                            zznsVar.zzc(i3, zznd.zzj(t, 1048575 & iZzas2));
                        }
                        break;
                    case 5:
                        if (zza(t, i2)) {
                            zznsVar.zzc(i3, zznd.zzk(t, 1048575 & iZzas2));
                        }
                        break;
                    case 6:
                        if (zza(t, i2)) {
                            zznsVar.zzf(i3, zznd.zzj(t, 1048575 & iZzas2));
                        }
                        break;
                    case 7:
                        if (zza(t, i2)) {
                            zznsVar.zzb(i3, zznd.zzl(t, 1048575 & iZzas2));
                        }
                        break;
                    case 8:
                        if (zza(t, i2)) {
                            zza(i3, zznd.zzo(t, 1048575 & iZzas2), zznsVar);
                        }
                        break;
                    case 9:
                        if (zza(t, i2)) {
                            zznsVar.zza(i3, zznd.zzo(t, 1048575 & iZzas2), zzap(i2));
                        }
                        break;
                    case 10:
                        if (zza(t, i2)) {
                            zznsVar.zza(i3, (zzjc) zznd.zzo(t, 1048575 & iZzas2));
                        }
                        break;
                    case 11:
                        if (zza(t, i2)) {
                            zznsVar.zzd(i3, zznd.zzj(t, 1048575 & iZzas2));
                        }
                        break;
                    case MotionEventCompat.AXIS_RX /* 12 */:
                        if (zza(t, i2)) {
                            zznsVar.zzn(i3, zznd.zzj(t, 1048575 & iZzas2));
                        }
                        break;
                    case 13:
                        if (zza(t, i2)) {
                            zznsVar.zzm(i3, zznd.zzj(t, 1048575 & iZzas2));
                        }
                        break;
                    case 14:
                        if (zza(t, i2)) {
                            zznsVar.zzj(i3, zznd.zzk(t, 1048575 & iZzas2));
                        }
                        break;
                    case 15:
                        if (zza(t, i2)) {
                            zznsVar.zze(i3, zznd.zzj(t, 1048575 & iZzas2));
                        }
                        break;
                    case 16:
                        if (zza(t, i2)) {
                            zznsVar.zzb(i3, zznd.zzk(t, 1048575 & iZzas2));
                        }
                        break;
                    case 17:
                        if (zza(t, i2)) {
                            zznsVar.zzb(i3, zznd.zzo(t, 1048575 & iZzas2), zzap(i2));
                        }
                        break;
                    case 18:
                        zzmh.zza(this.zzud[i2], (List<Double>) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case 19:
                        zzmh.zzb(this.zzud[i2], (List<Float>) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case 20:
                        zzmh.zzc(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_WHEEL /* 21 */:
                        zzmh.zzd(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GAS /* 22 */:
                        zzmh.zzh(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_BRAKE /* 23 */:
                        zzmh.zzf(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                        zzmh.zzk(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case 25:
                        zzmh.zzn(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_SCROLL /* 26 */:
                        zzmh.zza(this.zzud[i2], (List<String>) zznd.zzo(t, 1048575 & iZzas2), zznsVar);
                        break;
                    case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                        zzmh.zza(this.zzud[i2], (List<?>) zznd.zzo(t, 1048575 & iZzas2), zznsVar, zzap(i2));
                        break;
                    case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                        zzmh.zzb(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar);
                        break;
                    case 29:
                        zzmh.zzi(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case 30:
                        zzmh.zzm(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case 31:
                        zzmh.zzl(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case 32:
                        zzmh.zzg(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                        zzmh.zzj(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                        zzmh.zze(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, false);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                        zzmh.zza(this.zzud[i2], (List<Double>) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                        zzmh.zzb(this.zzud[i2], (List<Float>) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                        zzmh.zzc(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                        zzmh.zzd(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                        zzmh.zzh(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                        zzmh.zzf(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                        zzmh.zzk(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                        zzmh.zzn(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                        zzmh.zzi(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                        zzmh.zzm(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                        zzmh.zzl(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                        zzmh.zzg(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                        zzmh.zzj(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case 48:
                        zzmh.zze(this.zzud[i2], (List) zznd.zzo(t, 1048575 & iZzas2), zznsVar, true);
                        break;
                    case 49:
                        zzmh.zzb(this.zzud[i2], (List<?>) zznd.zzo(t, 1048575 & iZzas2), zznsVar, zzap(i2));
                        break;
                    case 50:
                        zza(zznsVar, i3, zznd.zzo(t, 1048575 & iZzas2), i2);
                        break;
                    case 51:
                        if (zza(t, i3, i2)) {
                            zznsVar.zza(i3, zze(t, 1048575 & iZzas2));
                        }
                        break;
                    case 52:
                        if (zza(t, i3, i2)) {
                            zznsVar.zza(i3, zzf(t, 1048575 & iZzas2));
                        }
                        break;
                    case 53:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzi(i3, zzh(t, 1048575 & iZzas2));
                        }
                        break;
                    case 54:
                        if (zza(t, i3, i2)) {
                            zznsVar.zza(i3, zzh(t, 1048575 & iZzas2));
                        }
                        break;
                    case 55:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzc(i3, zzg(t, 1048575 & iZzas2));
                        }
                        break;
                    case 56:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzc(i3, zzh(t, 1048575 & iZzas2));
                        }
                        break;
                    case 57:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzf(i3, zzg(t, 1048575 & iZzas2));
                        }
                        break;
                    case 58:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzb(i3, zzi(t, 1048575 & iZzas2));
                        }
                        break;
                    case 59:
                        if (zza(t, i3, i2)) {
                            zza(i3, zznd.zzo(t, 1048575 & iZzas2), zznsVar);
                        }
                        break;
                    case 60:
                        if (zza(t, i3, i2)) {
                            zznsVar.zza(i3, zznd.zzo(t, 1048575 & iZzas2), zzap(i2));
                        }
                        break;
                    case 61:
                        if (zza(t, i3, i2)) {
                            zznsVar.zza(i3, (zzjc) zznd.zzo(t, 1048575 & iZzas2));
                        }
                        break;
                    case 62:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzd(i3, zzg(t, 1048575 & iZzas2));
                        }
                        break;
                    case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzn(i3, zzg(t, 1048575 & iZzas2));
                        }
                        break;
                    case 64:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzm(i3, zzg(t, 1048575 & iZzas2));
                        }
                        break;
                    case 65:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzj(i3, zzh(t, 1048575 & iZzas2));
                        }
                        break;
                    case 66:
                        if (zza(t, i3, i2)) {
                            zznsVar.zze(i3, zzg(t, 1048575 & iZzas2));
                        }
                        break;
                    case 67:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzb(i3, zzh(t, 1048575 & iZzas2));
                        }
                        break;
                    case 68:
                        if (zza(t, i3, i2)) {
                            zznsVar.zzb(i3, zznd.zzo(t, 1048575 & iZzas2), zzap(i2));
                        }
                        break;
                }
                i2 += 3;
                entry3 = entry4;
            }
            while (entry3 != null) {
                this.zzus.zza(zznsVar, entry3);
                entry3 = it.hasNext() ? (Map.Entry) it.next() : null;
            }
            zza(this.zzur, t, zznsVar);
            return;
        }
        zzb(t, zznsVar);
    }

    private final void zzb(T t, zzns zznsVar) throws IOException {
        int i;
        int i2;
        int i3;
        Iterator it = null;
        Map.Entry<?, ?> entry = null;
        if (this.zzui) {
            zzkb<T> zzkbVarZzb = this.zzus.zzb(t);
            if (!zzkbVarZzb.zzos.isEmpty()) {
                it = zzkbVarZzb.iterator();
                entry = (Map.Entry) it.next();
            }
        }
        int i4 = -1;
        int i5 = 0;
        int length = this.zzud.length;
        Unsafe unsafe = zzuc;
        int i6 = 0;
        Map.Entry<?, ?> entry2 = entry;
        while (i6 < length) {
            int iZzas = zzas(i6);
            int i7 = this.zzud[i6];
            int i8 = (267386880 & iZzas) >>> 20;
            if (this.zzuk || i8 > 17) {
                i = 0;
                i2 = i5;
            } else {
                int i9 = this.zzud[i6 + 2];
                int i10 = i9 & 1048575;
                if (i10 != i4) {
                    i3 = unsafe.getInt(t, i10);
                } else {
                    i3 = i5;
                    i10 = i4;
                }
                i = 1 << (i9 >>> 20);
                i2 = i3;
                i4 = i10;
            }
            while (entry2 != null && this.zzus.zza(entry2) <= i7) {
                this.zzus.zza(zznsVar, entry2);
                entry2 = it.hasNext() ? (Map.Entry) it.next() : null;
            }
            long j = 1048575 & iZzas;
            switch (i8) {
                case 0:
                    if ((i2 & i) != 0) {
                        zznsVar.zza(i7, zznd.zzn(t, j));
                    }
                    break;
                case 1:
                    if ((i2 & i) != 0) {
                        zznsVar.zza(i7, zznd.zzm(t, j));
                    }
                    break;
                case 2:
                    if ((i2 & i) != 0) {
                        zznsVar.zzi(i7, unsafe.getLong(t, j));
                    }
                    break;
                case 3:
                    if ((i2 & i) != 0) {
                        zznsVar.zza(i7, unsafe.getLong(t, j));
                    }
                    break;
                case 4:
                    if ((i2 & i) != 0) {
                        zznsVar.zzc(i7, unsafe.getInt(t, j));
                    }
                    break;
                case 5:
                    if ((i2 & i) != 0) {
                        zznsVar.zzc(i7, unsafe.getLong(t, j));
                    }
                    break;
                case 6:
                    if ((i2 & i) != 0) {
                        zznsVar.zzf(i7, unsafe.getInt(t, j));
                    }
                    break;
                case 7:
                    if ((i2 & i) != 0) {
                        zznsVar.zzb(i7, zznd.zzl(t, j));
                    }
                    break;
                case 8:
                    if ((i2 & i) != 0) {
                        zza(i7, unsafe.getObject(t, j), zznsVar);
                    }
                    break;
                case 9:
                    if ((i2 & i) != 0) {
                        zznsVar.zza(i7, unsafe.getObject(t, j), zzap(i6));
                    }
                    break;
                case 10:
                    if ((i2 & i) != 0) {
                        zznsVar.zza(i7, (zzjc) unsafe.getObject(t, j));
                    }
                    break;
                case 11:
                    if ((i2 & i) != 0) {
                        zznsVar.zzd(i7, unsafe.getInt(t, j));
                    }
                    break;
                case MotionEventCompat.AXIS_RX /* 12 */:
                    if ((i2 & i) != 0) {
                        zznsVar.zzn(i7, unsafe.getInt(t, j));
                    }
                    break;
                case 13:
                    if ((i2 & i) != 0) {
                        zznsVar.zzm(i7, unsafe.getInt(t, j));
                    }
                    break;
                case 14:
                    if ((i2 & i) != 0) {
                        zznsVar.zzj(i7, unsafe.getLong(t, j));
                    }
                    break;
                case 15:
                    if ((i2 & i) != 0) {
                        zznsVar.zze(i7, unsafe.getInt(t, j));
                    }
                    break;
                case 16:
                    if ((i2 & i) != 0) {
                        zznsVar.zzb(i7, unsafe.getLong(t, j));
                    }
                    break;
                case 17:
                    if ((i2 & i) != 0) {
                        zznsVar.zzb(i7, unsafe.getObject(t, j), zzap(i6));
                    }
                    break;
                case 18:
                    zzmh.zza(this.zzud[i6], (List<Double>) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case 19:
                    zzmh.zzb(this.zzud[i6], (List<Float>) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case 20:
                    zzmh.zzc(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_WHEEL /* 21 */:
                    zzmh.zzd(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_GAS /* 22 */:
                    zzmh.zzh(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_BRAKE /* 23 */:
                    zzmh.zzf(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_DISTANCE /* 24 */:
                    zzmh.zzk(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case 25:
                    zzmh.zzn(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_SCROLL /* 26 */:
                    zzmh.zza(this.zzud[i6], (List<String>) unsafe.getObject(t, j), zznsVar);
                    break;
                case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                    zzmh.zza(this.zzud[i6], (List<?>) unsafe.getObject(t, j), zznsVar, zzap(i6));
                    break;
                case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                    zzmh.zzb(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar);
                    break;
                case 29:
                    zzmh.zzi(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case 30:
                    zzmh.zzm(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case 31:
                    zzmh.zzl(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case 32:
                    zzmh.zzg(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
                    zzmh.zzj(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
                    zzmh.zze(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, false);
                    break;
                case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                    zzmh.zza(this.zzud[i6], (List<Double>) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                    zzmh.zzb(this.zzud[i6], (List<Float>) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
                    zzmh.zzc(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                    zzmh.zzd(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
                    zzmh.zzh(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
                    zzmh.zzf(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
                    zzmh.zzk(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                    zzmh.zzn(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                    zzmh.zzi(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                    zzmh.zzm(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                    zzmh.zzl(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                    zzmh.zzg(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                    zzmh.zzj(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case 48:
                    zzmh.zze(this.zzud[i6], (List) unsafe.getObject(t, j), zznsVar, true);
                    break;
                case 49:
                    zzmh.zzb(this.zzud[i6], (List<?>) unsafe.getObject(t, j), zznsVar, zzap(i6));
                    break;
                case 50:
                    zza(zznsVar, i7, unsafe.getObject(t, j), i6);
                    break;
                case 51:
                    if (zza(t, i7, i6)) {
                        zznsVar.zza(i7, zze(t, j));
                    }
                    break;
                case 52:
                    if (zza(t, i7, i6)) {
                        zznsVar.zza(i7, zzf(t, j));
                    }
                    break;
                case 53:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzi(i7, zzh(t, j));
                    }
                    break;
                case 54:
                    if (zza(t, i7, i6)) {
                        zznsVar.zza(i7, zzh(t, j));
                    }
                    break;
                case 55:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzc(i7, zzg(t, j));
                    }
                    break;
                case 56:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzc(i7, zzh(t, j));
                    }
                    break;
                case 57:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzf(i7, zzg(t, j));
                    }
                    break;
                case 58:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzb(i7, zzi(t, j));
                    }
                    break;
                case 59:
                    if (zza(t, i7, i6)) {
                        zza(i7, unsafe.getObject(t, j), zznsVar);
                    }
                    break;
                case 60:
                    if (zza(t, i7, i6)) {
                        zznsVar.zza(i7, unsafe.getObject(t, j), zzap(i6));
                    }
                    break;
                case 61:
                    if (zza(t, i7, i6)) {
                        zznsVar.zza(i7, (zzjc) unsafe.getObject(t, j));
                    }
                    break;
                case 62:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzd(i7, zzg(t, j));
                    }
                    break;
                case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzn(i7, zzg(t, j));
                    }
                    break;
                case 64:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzm(i7, zzg(t, j));
                    }
                    break;
                case 65:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzj(i7, zzh(t, j));
                    }
                    break;
                case 66:
                    if (zza(t, i7, i6)) {
                        zznsVar.zze(i7, zzg(t, j));
                    }
                    break;
                case 67:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzb(i7, zzh(t, j));
                    }
                    break;
                case 68:
                    if (zza(t, i7, i6)) {
                        zznsVar.zzb(i7, unsafe.getObject(t, j), zzap(i6));
                    }
                    break;
            }
            i6 += 3;
            i5 = i2;
        }
        Map.Entry<?, ?> entry3 = entry2;
        while (entry3 != null) {
            this.zzus.zza(zznsVar, entry3);
            entry3 = it.hasNext() ? (Map.Entry) it.next() : null;
        }
        zza(this.zzur, t, zznsVar);
    }

    private final <K, V> void zza(zzns zznsVar, int i, Object obj, int i2) throws IOException {
        if (obj != null) {
            zznsVar.zza(i, this.zzut.zzm(zzaq(i2)), this.zzut.zzi(obj));
        }
    }

    private static <UT, UB> void zza(zzmx<UT, UB> zzmxVar, T t, zzns zznsVar) throws IOException {
        zzmxVar.zza(zzmxVar.zzr(t), zznsVar);
    }

    private static zzmy zzo(Object obj) {
        zzmy zzmyVar = ((zzkk) obj).zzrq;
        if (zzmyVar == zzmy.zzfa()) {
            zzmy zzmyVarZzfb = zzmy.zzfb();
            ((zzkk) obj).zzrq = zzmyVarZzfb;
            return zzmyVarZzfb;
        }
        return zzmyVar;
    }

    private static int zza(byte[] bArr, int i, int i2, zznm zznmVar, Class<?> cls, zziz zzizVar) throws IOException {
        switch (zzlv.zzox[zznmVar.ordinal()]) {
            case 1:
                int iZzb = zziy.zzb(bArr, i, zzizVar);
                zzizVar.zznm = Boolean.valueOf(zzizVar.zznl != 0);
                return iZzb;
            case 2:
                return zziy.zze(bArr, i, zzizVar);
            case 3:
                zzizVar.zznm = Double.valueOf(zziy.zzc(bArr, i));
                return i + 8;
            case 4:
            case 5:
                zzizVar.zznm = Integer.valueOf(zziy.zza(bArr, i));
                return i + 4;
            case 6:
            case 7:
                zzizVar.zznm = Long.valueOf(zziy.zzb(bArr, i));
                return i + 8;
            case 8:
                zzizVar.zznm = Float.valueOf(zziy.zzd(bArr, i));
                return i + 4;
            case 9:
            case 10:
            case 11:
                int iZza = zziy.zza(bArr, i, zzizVar);
                zzizVar.zznm = Integer.valueOf(zzizVar.zznk);
                return iZza;
            case MotionEventCompat.AXIS_RX /* 12 */:
            case 13:
                int iZzb2 = zziy.zzb(bArr, i, zzizVar);
                zzizVar.zznm = Long.valueOf(zzizVar.zznl);
                return iZzb2;
            case 14:
                return zziy.zza(zzmd.zzej().zzf(cls), bArr, i, i2, zzizVar);
            case 15:
                int iZza2 = zziy.zza(bArr, i, zzizVar);
                zzizVar.zznm = Integer.valueOf(zzjo.zzw(zzizVar.zznk));
                return iZza2;
            case 16:
                int iZzb3 = zziy.zzb(bArr, i, zzizVar);
                zzizVar.zznm = Long.valueOf(zzjo.zzk(zzizVar.zznl));
                return iZzb3;
            case 17:
                return zziy.zzd(bArr, i, zzizVar);
            default:
                throw new RuntimeException("unsupported field type.");
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    private final int zza(T t, byte[] bArr, int i, int i2, int i3, int i4, int i5, int i6, long j, int i7, long j2, zziz zzizVar) throws IOException {
        zzkp zzkpVarZzr;
        int iZza;
        zzkp zzkpVar = (zzkp) zzuc.getObject(t, j2);
        if (zzkpVar.zzbo()) {
            zzkpVarZzr = zzkpVar;
        } else {
            int size = zzkpVar.size();
            zzkpVarZzr = zzkpVar.zzr(size == 0 ? 10 : size << 1);
            zzuc.putObject(t, j2, zzkpVarZzr);
        }
        switch (i7) {
            case 18:
            case MotionEventCompat.AXIS_GENERIC_4 /* 35 */:
                if (i5 == 2) {
                    zzju zzjuVar = (zzju) zzkpVarZzr;
                    int iZza2 = zziy.zza(bArr, i, zzizVar);
                    int i8 = zzizVar.zznk + iZza2;
                    while (iZza2 < i8) {
                        zzjuVar.zzc(zziy.zzc(bArr, iZza2));
                        iZza2 += 8;
                    }
                    if (iZza2 != i8) {
                        throw zzkq.zzdi();
                    }
                    return iZza2;
                }
                if (i5 == 1) {
                    zzju zzjuVar2 = (zzju) zzkpVarZzr;
                    zzjuVar2.zzc(zziy.zzc(bArr, i));
                    int i9 = i + 8;
                    while (i9 < i2) {
                        int iZza3 = zziy.zza(bArr, i9, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            zzjuVar2.zzc(zziy.zzc(bArr, iZza3));
                            i9 = iZza3 + 8;
                        } else {
                            return i9;
                        }
                    }
                    return i9;
                }
                return i;
            case 19:
            case MotionEventCompat.AXIS_GENERIC_5 /* 36 */:
                if (i5 == 2) {
                    zzkh zzkhVar = (zzkh) zzkpVarZzr;
                    int iZza4 = zziy.zza(bArr, i, zzizVar);
                    int i10 = zzizVar.zznk + iZza4;
                    while (iZza4 < i10) {
                        zzkhVar.zzc(zziy.zzd(bArr, iZza4));
                        iZza4 += 4;
                    }
                    if (iZza4 != i10) {
                        throw zzkq.zzdi();
                    }
                    return iZza4;
                }
                if (i5 == 5) {
                    zzkh zzkhVar2 = (zzkh) zzkpVarZzr;
                    zzkhVar2.zzc(zziy.zzd(bArr, i));
                    int i11 = i + 4;
                    while (i11 < i2) {
                        int iZza5 = zziy.zza(bArr, i11, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            zzkhVar2.zzc(zziy.zzd(bArr, iZza5));
                            i11 = iZza5 + 4;
                        } else {
                            return i11;
                        }
                    }
                    return i11;
                }
                return i;
            case 20:
            case MotionEventCompat.AXIS_WHEEL /* 21 */:
            case MotionEventCompat.AXIS_GENERIC_6 /* 37 */:
            case MotionEventCompat.AXIS_GENERIC_7 /* 38 */:
                if (i5 == 2) {
                    zzle zzleVar = (zzle) zzkpVarZzr;
                    int iZza6 = zziy.zza(bArr, i, zzizVar);
                    int i12 = zzizVar.zznk + iZza6;
                    while (iZza6 < i12) {
                        iZza6 = zziy.zzb(bArr, iZza6, zzizVar);
                        zzleVar.zzv(zzizVar.zznl);
                    }
                    if (iZza6 != i12) {
                        throw zzkq.zzdi();
                    }
                    return iZza6;
                }
                if (i5 == 0) {
                    zzle zzleVar2 = (zzle) zzkpVarZzr;
                    int iZzb = zziy.zzb(bArr, i, zzizVar);
                    zzleVar2.zzv(zzizVar.zznl);
                    while (iZzb < i2) {
                        int iZza7 = zziy.zza(bArr, iZzb, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZzb = zziy.zzb(bArr, iZza7, zzizVar);
                            zzleVar2.zzv(zzizVar.zznl);
                        } else {
                            return iZzb;
                        }
                    }
                    return iZzb;
                }
                return i;
            case MotionEventCompat.AXIS_GAS /* 22 */:
            case 29:
            case MotionEventCompat.AXIS_GENERIC_8 /* 39 */:
            case MotionEventCompat.AXIS_GENERIC_12 /* 43 */:
                if (i5 == 2) {
                    return zziy.zza(bArr, i, (zzkp<?>) zzkpVarZzr, zzizVar);
                }
                if (i5 == 0) {
                    return zziy.zza(i3, bArr, i, i2, (zzkp<?>) zzkpVarZzr, zzizVar);
                }
                return i;
            case MotionEventCompat.AXIS_BRAKE /* 23 */:
            case 32:
            case MotionEventCompat.AXIS_GENERIC_9 /* 40 */:
            case MotionEventCompat.AXIS_GENERIC_15 /* 46 */:
                if (i5 == 2) {
                    zzle zzleVar3 = (zzle) zzkpVarZzr;
                    int iZza8 = zziy.zza(bArr, i, zzizVar);
                    int i13 = zzizVar.zznk + iZza8;
                    while (iZza8 < i13) {
                        zzleVar3.zzv(zziy.zzb(bArr, iZza8));
                        iZza8 += 8;
                    }
                    if (iZza8 != i13) {
                        throw zzkq.zzdi();
                    }
                    return iZza8;
                }
                if (i5 == 1) {
                    zzle zzleVar4 = (zzle) zzkpVarZzr;
                    zzleVar4.zzv(zziy.zzb(bArr, i));
                    int i14 = i + 8;
                    while (i14 < i2) {
                        int iZza9 = zziy.zza(bArr, i14, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            zzleVar4.zzv(zziy.zzb(bArr, iZza9));
                            i14 = iZza9 + 8;
                        } else {
                            return i14;
                        }
                    }
                    return i14;
                }
                return i;
            case MotionEventCompat.AXIS_DISTANCE /* 24 */:
            case 31:
            case MotionEventCompat.AXIS_GENERIC_10 /* 41 */:
            case MotionEventCompat.AXIS_GENERIC_14 /* 45 */:
                if (i5 == 2) {
                    zzkl zzklVar = (zzkl) zzkpVarZzr;
                    int iZza10 = zziy.zza(bArr, i, zzizVar);
                    int i15 = zzizVar.zznk + iZza10;
                    while (iZza10 < i15) {
                        zzklVar.zzam(zziy.zza(bArr, iZza10));
                        iZza10 += 4;
                    }
                    if (iZza10 != i15) {
                        throw zzkq.zzdi();
                    }
                    return iZza10;
                }
                if (i5 == 5) {
                    zzkl zzklVar2 = (zzkl) zzkpVarZzr;
                    zzklVar2.zzam(zziy.zza(bArr, i));
                    int i16 = i + 4;
                    while (i16 < i2) {
                        int iZza11 = zziy.zza(bArr, i16, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            zzklVar2.zzam(zziy.zza(bArr, iZza11));
                            i16 = iZza11 + 4;
                        } else {
                            return i16;
                        }
                    }
                    return i16;
                }
                return i;
            case 25:
            case MotionEventCompat.AXIS_GENERIC_11 /* 42 */:
                if (i5 == 2) {
                    zzja zzjaVar = (zzja) zzkpVarZzr;
                    int iZza12 = zziy.zza(bArr, i, zzizVar);
                    int i17 = iZza12 + zzizVar.zznk;
                    while (iZza12 < i17) {
                        iZza12 = zziy.zzb(bArr, iZza12, zzizVar);
                        zzjaVar.addBoolean(zzizVar.zznl != 0);
                    }
                    if (iZza12 != i17) {
                        throw zzkq.zzdi();
                    }
                    return iZza12;
                }
                if (i5 == 0) {
                    zzja zzjaVar2 = (zzja) zzkpVarZzr;
                    int iZzb2 = zziy.zzb(bArr, i, zzizVar);
                    zzjaVar2.addBoolean(zzizVar.zznl != 0);
                    while (iZzb2 < i2) {
                        int iZza13 = zziy.zza(bArr, iZzb2, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZzb2 = zziy.zzb(bArr, iZza13, zzizVar);
                            zzjaVar2.addBoolean(zzizVar.zznl != 0);
                        } else {
                            return iZzb2;
                        }
                    }
                    return iZzb2;
                }
                return i;
            case MotionEventCompat.AXIS_SCROLL /* 26 */:
                if (i5 != 2) {
                    return i;
                }
                if ((536870912 & j) == 0) {
                    int iZza14 = zziy.zza(bArr, i, zzizVar);
                    int i18 = zzizVar.zznk;
                    if (i18 < 0) {
                        throw zzkq.zzdj();
                    }
                    if (i18 == 0) {
                        zzkpVarZzr.add("");
                    } else {
                        zzkpVarZzr.add(new String(bArr, iZza14, i18, zzkm.UTF_8));
                        iZza14 += i18;
                    }
                    while (iZza14 < i2) {
                        int iZza15 = zziy.zza(bArr, iZza14, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZza14 = zziy.zza(bArr, iZza15, zzizVar);
                            int i19 = zzizVar.zznk;
                            if (i19 < 0) {
                                throw zzkq.zzdj();
                            }
                            if (i19 == 0) {
                                zzkpVarZzr.add("");
                            } else {
                                zzkpVarZzr.add(new String(bArr, iZza14, i19, zzkm.UTF_8));
                                iZza14 += i19;
                            }
                        } else {
                            return iZza14;
                        }
                    }
                    return iZza14;
                }
                int iZza16 = zziy.zza(bArr, i, zzizVar);
                int i20 = zzizVar.zznk;
                if (i20 < 0) {
                    throw zzkq.zzdj();
                }
                if (i20 == 0) {
                    zzkpVarZzr.add("");
                } else {
                    if (!zznf.zze(bArr, iZza16, iZza16 + i20)) {
                        throw zzkq.zzdn();
                    }
                    zzkpVarZzr.add(new String(bArr, iZza16, i20, zzkm.UTF_8));
                    iZza16 += i20;
                }
                while (iZza16 < i2) {
                    int iZza17 = zziy.zza(bArr, iZza16, zzizVar);
                    if (i3 == zzizVar.zznk) {
                        iZza16 = zziy.zza(bArr, iZza17, zzizVar);
                        int i21 = zzizVar.zznk;
                        if (i21 < 0) {
                            throw zzkq.zzdj();
                        }
                        if (i21 == 0) {
                            zzkpVarZzr.add("");
                        } else {
                            if (!zznf.zze(bArr, iZza16, iZza16 + i21)) {
                                throw zzkq.zzdn();
                            }
                            zzkpVarZzr.add(new String(bArr, iZza16, i21, zzkm.UTF_8));
                            iZza16 += i21;
                        }
                    } else {
                        return iZza16;
                    }
                }
                return iZza16;
            case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                if (i5 == 2) {
                    return zziy.zza(zzap(i6), i3, bArr, i, i2, zzkpVarZzr, zzizVar);
                }
                return i;
            case MotionEventCompat.AXIS_RELATIVE_Y /* 28 */:
                if (i5 == 2) {
                    int iZza18 = zziy.zza(bArr, i, zzizVar);
                    int i22 = zzizVar.zznk;
                    if (i22 < 0) {
                        throw zzkq.zzdj();
                    }
                    if (i22 > bArr.length - iZza18) {
                        throw zzkq.zzdi();
                    }
                    if (i22 == 0) {
                        zzkpVarZzr.add(zzjc.zznq);
                    } else {
                        zzkpVarZzr.add(zzjc.zzb(bArr, iZza18, i22));
                        iZza18 += i22;
                    }
                    while (iZza18 < i2) {
                        int iZza19 = zziy.zza(bArr, iZza18, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZza18 = zziy.zza(bArr, iZza19, zzizVar);
                            int i23 = zzizVar.zznk;
                            if (i23 < 0) {
                                throw zzkq.zzdj();
                            }
                            if (i23 > bArr.length - iZza18) {
                                throw zzkq.zzdi();
                            }
                            if (i23 == 0) {
                                zzkpVarZzr.add(zzjc.zznq);
                            } else {
                                zzkpVarZzr.add(zzjc.zzb(bArr, iZza18, i23));
                                iZza18 += i23;
                            }
                        } else {
                            return iZza18;
                        }
                    }
                    return iZza18;
                }
                return i;
            case 30:
            case MotionEventCompat.AXIS_GENERIC_13 /* 44 */:
                if (i5 == 2) {
                    iZza = zziy.zza(bArr, i, (zzkp<?>) zzkpVarZzr, zzizVar);
                } else if (i5 == 0) {
                    iZza = zziy.zza(i3, bArr, i, i2, (zzkp<?>) zzkpVarZzr, zzizVar);
                } else {
                    return i;
                }
                zzmy zzmyVar = ((zzkk) t).zzrq;
                if (zzmyVar == zzmy.zzfa()) {
                    zzmyVar = null;
                }
                zzmy zzmyVar2 = (zzmy) zzmh.zza(i4, zzkpVarZzr, zzar(i6), zzmyVar, this.zzur);
                if (zzmyVar2 == null) {
                    return iZza;
                }
                ((zzkk) t).zzrq = zzmyVar2;
                return iZza;
            case MotionEventCompat.AXIS_GENERIC_2 /* 33 */:
            case MotionEventCompat.AXIS_GENERIC_16 /* 47 */:
                if (i5 == 2) {
                    zzkl zzklVar3 = (zzkl) zzkpVarZzr;
                    int iZza20 = zziy.zza(bArr, i, zzizVar);
                    int i24 = zzizVar.zznk + iZza20;
                    while (iZza20 < i24) {
                        iZza20 = zziy.zza(bArr, iZza20, zzizVar);
                        zzklVar3.zzam(zzjo.zzw(zzizVar.zznk));
                    }
                    if (iZza20 != i24) {
                        throw zzkq.zzdi();
                    }
                    return iZza20;
                }
                if (i5 == 0) {
                    zzkl zzklVar4 = (zzkl) zzkpVarZzr;
                    int iZza21 = zziy.zza(bArr, i, zzizVar);
                    zzklVar4.zzam(zzjo.zzw(zzizVar.zznk));
                    while (iZza21 < i2) {
                        int iZza22 = zziy.zza(bArr, iZza21, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZza21 = zziy.zza(bArr, iZza22, zzizVar);
                            zzklVar4.zzam(zzjo.zzw(zzizVar.zznk));
                        } else {
                            return iZza21;
                        }
                    }
                    return iZza21;
                }
                return i;
            case MotionEventCompat.AXIS_GENERIC_3 /* 34 */:
            case 48:
                if (i5 == 2) {
                    zzle zzleVar5 = (zzle) zzkpVarZzr;
                    int iZza23 = zziy.zza(bArr, i, zzizVar);
                    int i25 = zzizVar.zznk + iZza23;
                    while (iZza23 < i25) {
                        iZza23 = zziy.zzb(bArr, iZza23, zzizVar);
                        zzleVar5.zzv(zzjo.zzk(zzizVar.zznl));
                    }
                    if (iZza23 != i25) {
                        throw zzkq.zzdi();
                    }
                    return iZza23;
                }
                if (i5 == 0) {
                    zzle zzleVar6 = (zzle) zzkpVarZzr;
                    int iZzb3 = zziy.zzb(bArr, i, zzizVar);
                    zzleVar6.zzv(zzjo.zzk(zzizVar.zznl));
                    while (iZzb3 < i2) {
                        int iZza24 = zziy.zza(bArr, iZzb3, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZzb3 = zziy.zzb(bArr, iZza24, zzizVar);
                            zzleVar6.zzv(zzjo.zzk(zzizVar.zznl));
                        } else {
                            return iZzb3;
                        }
                    }
                    return iZzb3;
                }
                return i;
            case 49:
                if (i5 == 3) {
                    zzmf zzmfVarZzap = zzap(i6);
                    int i26 = (i3 & (-8)) | 4;
                    int iZza25 = zziy.zza(zzmfVarZzap, bArr, i, i2, i26, zzizVar);
                    zzkpVarZzr.add(zzizVar.zznm);
                    while (iZza25 < i2) {
                        int iZza26 = zziy.zza(bArr, iZza25, zzizVar);
                        if (i3 == zzizVar.zznk) {
                            iZza25 = zziy.zza(zzmfVarZzap, bArr, iZza26, i2, i26, zzizVar);
                            zzkpVarZzr.add(zzizVar.zznm);
                        } else {
                            return iZza25;
                        }
                    }
                    return iZza25;
                }
                return i;
            default:
                return i;
        }
    }

    private final <K, V> int zza(T t, byte[] bArr, int i, int i2, int i3, long j, zziz zzizVar) throws IOException {
        Object objZzl;
        Unsafe unsafe = zzuc;
        Object objZzaq = zzaq(i3);
        Object object = unsafe.getObject(t, j);
        if (this.zzut.zzj(object)) {
            objZzl = this.zzut.zzl(objZzaq);
            this.zzut.zzb(objZzl, object);
            unsafe.putObject(t, j, objZzl);
        } else {
            objZzl = object;
        }
        zzlj<?, ?> zzljVarZzm = this.zzut.zzm(objZzaq);
        Map<?, ?> mapZzh = this.zzut.zzh(objZzl);
        int iZza = zziy.zza(bArr, i, zzizVar);
        int i4 = zzizVar.zznk;
        if (i4 < 0 || i4 > i2 - iZza) {
            throw zzkq.zzdi();
        }
        int i5 = iZza + i4;
        K k = zzljVarZzm.zztv;
        Object obj = zzljVarZzm.zztx;
        Object obj2 = k;
        while (iZza < i5) {
            int iZza2 = iZza + 1;
            int i6 = bArr[iZza];
            if (i6 < 0) {
                iZza2 = zziy.zza(i6, bArr, iZza2, zzizVar);
                i6 = zzizVar.zznk;
            }
            int i7 = i6 & 7;
            switch (i6 >>> 3) {
                case 1:
                    if (i7 == zzljVarZzm.zztu.zzfk()) {
                        int iZza3 = zza(bArr, iZza2, i2, zzljVarZzm.zztu, (Class<?>) null, zzizVar);
                        obj2 = zzizVar.zznm;
                        iZza = iZza3;
                    } else {
                        iZza = zziy.zza(i6, bArr, iZza2, i2, zzizVar);
                    }
                    break;
                case 2:
                    if (i7 == zzljVarZzm.zztw.zzfk()) {
                        int iZza4 = zza(bArr, iZza2, i2, zzljVarZzm.zztw, zzljVarZzm.zztx.getClass(), zzizVar);
                        obj = zzizVar.zznm;
                        iZza = iZza4;
                    } else {
                        iZza = zziy.zza(i6, bArr, iZza2, i2, zzizVar);
                    }
                    break;
                default:
                    iZza = zziy.zza(i6, bArr, iZza2, i2, zzizVar);
                    break;
            }
        }
        if (iZza != i5) {
            throw zzkq.zzdm();
        }
        mapZzh.put(obj2, obj);
        return i5;
    }

    private final int zza(T t, byte[] bArr, int i, int i2, int i3, int i4, int i5, int i6, int i7, long j, int i8, zziz zzizVar) throws IOException {
        int iZza;
        Object object;
        Object object2;
        Unsafe unsafe = zzuc;
        long j2 = this.zzud[i8 + 2] & 1048575;
        switch (i7) {
            case 51:
                if (i5 == 1) {
                    unsafe.putObject(t, j, Double.valueOf(zziy.zzc(bArr, i)));
                    iZza = i + 8;
                } else {
                    return i;
                }
                break;
            case 52:
                if (i5 == 5) {
                    unsafe.putObject(t, j, Float.valueOf(zziy.zzd(bArr, i)));
                    iZza = i + 4;
                } else {
                    return i;
                }
                break;
            case 53:
            case 54:
                if (i5 == 0) {
                    iZza = zziy.zzb(bArr, i, zzizVar);
                    unsafe.putObject(t, j, Long.valueOf(zzizVar.zznl));
                } else {
                    return i;
                }
                break;
            case 55:
            case 62:
                if (i5 == 0) {
                    iZza = zziy.zza(bArr, i, zzizVar);
                    unsafe.putObject(t, j, Integer.valueOf(zzizVar.zznk));
                } else {
                    return i;
                }
                break;
            case 56:
            case 65:
                if (i5 == 1) {
                    unsafe.putObject(t, j, Long.valueOf(zziy.zzb(bArr, i)));
                    iZza = i + 8;
                } else {
                    return i;
                }
                break;
            case 57:
            case 64:
                if (i5 == 5) {
                    unsafe.putObject(t, j, Integer.valueOf(zziy.zza(bArr, i)));
                    iZza = i + 4;
                } else {
                    return i;
                }
                break;
            case 58:
                if (i5 == 0) {
                    int iZzb = zziy.zzb(bArr, i, zzizVar);
                    unsafe.putObject(t, j, Boolean.valueOf(zzizVar.zznl != 0));
                    iZza = iZzb;
                } else {
                    return i;
                }
                break;
            case 59:
                if (i5 == 2) {
                    int iZza2 = zziy.zza(bArr, i, zzizVar);
                    int i9 = zzizVar.zznk;
                    if (i9 == 0) {
                        unsafe.putObject(t, j, "");
                    } else {
                        if ((536870912 & i6) != 0 && !zznf.zze(bArr, iZza2, iZza2 + i9)) {
                            throw zzkq.zzdn();
                        }
                        unsafe.putObject(t, j, new String(bArr, iZza2, i9, zzkm.UTF_8));
                        iZza2 += i9;
                    }
                    unsafe.putInt(t, j2, i4);
                    return iZza2;
                }
                return i;
            case 60:
                if (i5 == 2) {
                    int iZza3 = zziy.zza(zzap(i8), bArr, i, i2, zzizVar);
                    if (unsafe.getInt(t, j2) == i4) {
                        object2 = unsafe.getObject(t, j);
                    } else {
                        object2 = null;
                    }
                    if (object2 == null) {
                        unsafe.putObject(t, j, zzizVar.zznm);
                    } else {
                        unsafe.putObject(t, j, zzkm.zza(object2, zzizVar.zznm));
                    }
                    unsafe.putInt(t, j2, i4);
                    return iZza3;
                }
                return i;
            case 61:
                if (i5 == 2) {
                    iZza = zziy.zze(bArr, i, zzizVar);
                    unsafe.putObject(t, j, zzizVar.zznm);
                } else {
                    return i;
                }
                break;
            case HtmlCompat.FROM_HTML_MODE_COMPACT /* 63 */:
                if (i5 == 0) {
                    iZza = zziy.zza(bArr, i, zzizVar);
                    int i10 = zzizVar.zznk;
                    zzko zzkoVarZzar = zzar(i8);
                    if (zzkoVarZzar == null || zzkoVarZzar.zzan(i10)) {
                        unsafe.putObject(t, j, Integer.valueOf(i10));
                    } else {
                        zzo(t).zzb(i3, Long.valueOf(i10));
                        return iZza;
                    }
                } else {
                    return i;
                }
                break;
            case 66:
                if (i5 == 0) {
                    iZza = zziy.zza(bArr, i, zzizVar);
                    unsafe.putObject(t, j, Integer.valueOf(zzjo.zzw(zzizVar.zznk)));
                } else {
                    return i;
                }
                break;
            case 67:
                if (i5 == 0) {
                    iZza = zziy.zzb(bArr, i, zzizVar);
                    unsafe.putObject(t, j, Long.valueOf(zzjo.zzk(zzizVar.zznl)));
                } else {
                    return i;
                }
                break;
            case 68:
                if (i5 == 3) {
                    iZza = zziy.zza(zzap(i8), bArr, i, i2, (i3 & (-8)) | 4, zzizVar);
                    if (unsafe.getInt(t, j2) == i4) {
                        object = unsafe.getObject(t, j);
                    } else {
                        object = null;
                    }
                    if (object == null) {
                        unsafe.putObject(t, j, zzizVar.zznm);
                    } else {
                        unsafe.putObject(t, j, zzkm.zza(object, zzizVar.zznm));
                    }
                } else {
                    return i;
                }
                break;
            default:
                return i;
        }
        unsafe.putInt(t, j2, i4);
        return iZza;
    }

    private final zzmf zzap(int i) {
        int i2 = (i / 3) << 1;
        zzmf zzmfVar = (zzmf) this.zzue[i2];
        if (zzmfVar == null) {
            zzmf<T> zzmfVarZzf = zzmd.zzej().zzf((Class) this.zzue[i2 + 1]);
            this.zzue[i2] = zzmfVarZzf;
            return zzmfVarZzf;
        }
        return zzmfVar;
    }

    private final Object zzaq(int i) {
        return this.zzue[(i / 3) << 1];
    }

    private final zzko zzar(int i) {
        return (zzko) this.zzue[((i / 3) << 1) + 1];
    }

    /* JADX WARN: Multi-variable type inference failed */
    final int zza(T t, byte[] bArr, int i, int i2, int i3, zziz zzizVar) throws IOException {
        int i4;
        int i5;
        int i6;
        zzko zzkoVarZzar;
        int i7;
        int i8;
        int iZzd;
        zzkp zzkpVarZzr;
        Unsafe unsafe = zzuc;
        int i9 = -1;
        int i10 = 0;
        int i11 = 0;
        int iZzau = 0;
        int i12 = -1;
        int iZza = i;
        while (true) {
            if (iZza < i2) {
                int iZza2 = iZza + 1;
                i11 = bArr[iZza];
                if (i11 < 0) {
                    iZza2 = zziy.zza(i11, bArr, iZza2, zzizVar);
                    i11 = zzizVar.zznk;
                }
                i12 = (i11 == true ? 1 : 0) >>> 3;
                int i13 = (i11 == true ? 1 : 0) & 7;
                if (i12 > i12) {
                    iZzau = zzp(i12, iZzau / 3);
                } else {
                    iZzau = zzau(i12);
                }
                if (iZzau == -1) {
                    iZzau = 0;
                    i7 = i10;
                    i8 = i9;
                    iZza = iZza2;
                } else {
                    int i14 = this.zzud[iZzau + 1];
                    int i15 = (267386880 & i14) >>> 20;
                    long j = 1048575 & i14;
                    if (i15 <= 17) {
                        int i16 = this.zzud[iZzau + 2];
                        int i17 = 1 << (i16 >>> 20);
                        int i18 = i16 & 1048575;
                        if (i18 != i9) {
                            if (i9 != -1) {
                                unsafe.putInt(t, i9, i10);
                            }
                            i10 = unsafe.getInt(t, i18);
                            i9 = i18;
                        }
                        switch (i15) {
                            case 0:
                                if (i13 != 1) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    zznd.zza(t, j, zziy.zzc(bArr, iZza2));
                                    iZza = iZza2 + 8;
                                    i10 |= i17;
                                }
                                break;
                            case 1:
                                if (i13 != 5) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    zznd.zza((Object) t, j, zziy.zzd(bArr, iZza2));
                                    iZza = iZza2 + 4;
                                    i10 |= i17;
                                }
                                break;
                            case 2:
                            case 3:
                                if (i13 != 0) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZzb = zziy.zzb(bArr, iZza2, zzizVar);
                                    unsafe.putLong(t, j, zzizVar.zznl);
                                    i10 |= i17;
                                    iZza = iZzb;
                                }
                                break;
                            case 4:
                            case 11:
                                if (i13 != 0) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZza3 = zziy.zza(bArr, iZza2, zzizVar);
                                    unsafe.putInt(t, j, zzizVar.zznk);
                                    i10 |= i17;
                                    iZza = iZza3;
                                }
                                break;
                            case 5:
                            case 14:
                                if (i13 != 1) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    unsafe.putLong(t, j, zziy.zzb(bArr, iZza2));
                                    iZza = iZza2 + 8;
                                    i10 |= i17;
                                }
                                break;
                            case 6:
                            case 13:
                                if (i13 != 5) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    unsafe.putInt(t, j, zziy.zza(bArr, iZza2));
                                    iZza = iZza2 + 4;
                                    i10 |= i17;
                                }
                                break;
                            case 7:
                                if (i13 != 0) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZzb2 = zziy.zzb(bArr, iZza2, zzizVar);
                                    zznd.zza(t, j, zzizVar.zznl != 0);
                                    i10 |= i17;
                                    iZza = iZzb2;
                                }
                                break;
                            case 8:
                                if (i13 != 2) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    if ((536870912 & i14) == 0) {
                                        iZzd = zziy.zzc(bArr, iZza2, zzizVar);
                                    } else {
                                        iZzd = zziy.zzd(bArr, iZza2, zzizVar);
                                    }
                                    unsafe.putObject(t, j, zzizVar.zznm);
                                    i10 |= i17;
                                    iZza = iZzd;
                                }
                                break;
                            case 9:
                                if (i13 != 2) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZza4 = zziy.zza(zzap(iZzau), bArr, iZza2, i2, zzizVar);
                                    if ((i10 & i17) == 0) {
                                        unsafe.putObject(t, j, zzizVar.zznm);
                                    } else {
                                        unsafe.putObject(t, j, zzkm.zza(unsafe.getObject(t, j), zzizVar.zznm));
                                    }
                                    i10 |= i17;
                                    iZza = iZza4;
                                }
                                break;
                            case 10:
                                if (i13 != 2) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZze = zziy.zze(bArr, iZza2, zzizVar);
                                    unsafe.putObject(t, j, zzizVar.zznm);
                                    i10 |= i17;
                                    iZza = iZze;
                                }
                                break;
                            case MotionEventCompat.AXIS_RX /* 12 */:
                                if (i13 != 0) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZza5 = zziy.zza(bArr, iZza2, zzizVar);
                                    int i19 = zzizVar.zznk;
                                    zzko zzkoVarZzar2 = zzar(iZzau);
                                    if (zzkoVarZzar2 == null || zzkoVarZzar2.zzan(i19)) {
                                        unsafe.putInt(t, j, i19);
                                        i10 |= i17;
                                        iZza = iZza5;
                                    } else {
                                        zzo(t).zzb((i11 == true ? 1 : 0) == true ? 1 : 0, Long.valueOf(i19));
                                        iZza = iZza5;
                                    }
                                }
                                break;
                            case 15:
                                if (i13 != 0) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZza6 = zziy.zza(bArr, iZza2, zzizVar);
                                    unsafe.putInt(t, j, zzjo.zzw(zzizVar.zznk));
                                    i10 |= i17;
                                    iZza = iZza6;
                                }
                                break;
                            case 16:
                                if (i13 != 0) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZzb3 = zziy.zzb(bArr, iZza2, zzizVar);
                                    unsafe.putLong(t, j, zzjo.zzk(zzizVar.zznl));
                                    i10 |= i17;
                                    iZza = iZzb3;
                                }
                                break;
                            case 17:
                                if (i13 != 3) {
                                    i7 = i10;
                                    i8 = i9;
                                    iZza = iZza2;
                                } else {
                                    int iZza7 = zziy.zza(zzap(iZzau), bArr, iZza2, i2, (i12 << 3) | 4, zzizVar);
                                    if ((i10 & i17) == 0) {
                                        unsafe.putObject(t, j, zzizVar.zznm);
                                    } else {
                                        unsafe.putObject(t, j, zzkm.zza(unsafe.getObject(t, j), zzizVar.zznm));
                                    }
                                    i10 |= i17;
                                    iZza = iZza7;
                                }
                                break;
                            default:
                                i7 = i10;
                                i8 = i9;
                                iZza = iZza2;
                                break;
                        }
                    } else if (i15 == 27) {
                        if (i13 == 2) {
                            zzkp zzkpVar = (zzkp) unsafe.getObject(t, j);
                            if (zzkpVar.zzbo()) {
                                zzkpVarZzr = zzkpVar;
                            } else {
                                int size = zzkpVar.size();
                                zzkpVarZzr = zzkpVar.zzr(size == 0 ? 10 : size << 1);
                                unsafe.putObject(t, j, zzkpVarZzr);
                            }
                            iZza = zziy.zza(zzap(iZzau), (i11 == true ? 1 : 0) == true ? 1 : 0, bArr, iZza2, i2, zzkpVarZzr, zzizVar);
                        } else {
                            i7 = i10;
                            i8 = i9;
                            iZza = iZza2;
                        }
                    } else if (i15 <= 49) {
                        iZza = zza(t, bArr, iZza2, i2, i11 == true ? 1 : 0, i12, i13, iZzau, i14, i15, j, zzizVar);
                        if (iZza == iZza2) {
                            i7 = i10;
                            i8 = i9;
                        }
                    } else if (i15 == 50) {
                        if (i13 == 2) {
                            iZza = zza(t, bArr, iZza2, i2, iZzau, j, zzizVar);
                            if (iZza == iZza2) {
                                i7 = i10;
                                i8 = i9;
                            }
                        } else {
                            i7 = i10;
                            i8 = i9;
                            iZza = iZza2;
                        }
                    } else {
                        iZza = zza(t, bArr, iZza2, i2, (i11 == true ? 1 : 0) == true ? 1 : 0, i12, i13, i14, i15, j, iZzau, zzizVar);
                        if (iZza == iZza2) {
                            i7 = i10;
                            i8 = i9;
                        }
                    }
                }
                if ((i11 == true ? 1 : 0) == i3 && i3 != 0) {
                    i4 = i7;
                    i5 = i8;
                    i6 = iZza;
                } else if (this.zzui && zzizVar.zznn != zzjx.zzci()) {
                    if (zzizVar.zznn.zza(this.zzuh, (i11 == true ? 1 : 0) >>> 3) == null) {
                        iZza = zziy.zza((i11 == true ? 1 : 0) == true ? 1 : 0, bArr, iZza, i2, zzo(t), zzizVar);
                        i10 = i7;
                        i9 = i8;
                    } else {
                        ((zzkk.zzc) t).zzdg();
                        zzkb<Object> zzkbVar = ((zzkk.zzc) t).zzrw;
                        throw new NoSuchMethodError();
                    }
                } else {
                    iZza = zziy.zza((i11 == true ? 1 : 0) == true ? 1 : 0, bArr, iZza, i2, zzo(t), zzizVar);
                    i10 = i7;
                    i9 = i8;
                }
            } else {
                i4 = i10;
                i5 = i9;
                i6 = iZza;
            }
        }
        if (i5 != -1) {
            unsafe.putInt(t, i5, i4);
        }
        Object objZza = null;
        int i20 = this.zzun;
        while (i20 < this.zzuo) {
            int i21 = this.zzum[i20];
            zzmx zzmxVar = this.zzur;
            int i22 = this.zzud[i21];
            Object objZzo = zznd.zzo(t, zzas(i21) & 1048575);
            if (objZzo != null && (zzkoVarZzar = zzar(i21)) != null) {
                objZza = zza(i21, i22, this.zzut.zzh(objZzo), zzkoVarZzar, objZza, (zzmx<UT, Object>) zzmxVar);
            }
            i20++;
            objZza = (zzmy) objZza;
        }
        if (objZza != null) {
            this.zzur.zzf(t, objZza);
        }
        if (i3 == 0) {
            if (i6 != i2) {
                throw zzkq.zzdm();
            }
        } else if (i6 > i2 || i11 != i3) {
            throw zzkq.zzdm();
        }
        return i6;
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final void zza(T t, byte[] bArr, int i, int i2, zziz zzizVar) throws IOException {
        int iZzd;
        zzkp zzkpVarZzr;
        if (this.zzuk) {
            Unsafe unsafe = zzuc;
            int iZzau = 0;
            int i3 = -1;
            int iZza = i;
            while (iZza < i2) {
                int iZza2 = iZza + 1;
                int i4 = bArr[iZza];
                if (i4 < 0) {
                    iZza2 = zziy.zza(i4, bArr, iZza2, zzizVar);
                    i4 = zzizVar.zznk;
                }
                i3 = i4 >>> 3;
                int i5 = i4 & 7;
                if (i3 > i3) {
                    iZzau = zzp(i3, iZzau / 3);
                } else {
                    iZzau = zzau(i3);
                }
                if (iZzau == -1) {
                    iZzau = 0;
                    iZza = iZza2;
                } else {
                    int i6 = this.zzud[iZzau + 1];
                    int i7 = (267386880 & i6) >>> 20;
                    long j = 1048575 & i6;
                    if (i7 <= 17) {
                        switch (i7) {
                            case 0:
                                if (i5 != 1) {
                                    iZza = iZza2;
                                } else {
                                    zznd.zza(t, j, zziy.zzc(bArr, iZza2));
                                    iZza = iZza2 + 8;
                                }
                                break;
                            case 1:
                                if (i5 != 5) {
                                    iZza = iZza2;
                                } else {
                                    zznd.zza((Object) t, j, zziy.zzd(bArr, iZza2));
                                    iZza = iZza2 + 4;
                                }
                                break;
                            case 2:
                            case 3:
                                if (i5 != 0) {
                                    iZza = iZza2;
                                } else {
                                    int iZzb = zziy.zzb(bArr, iZza2, zzizVar);
                                    unsafe.putLong(t, j, zzizVar.zznl);
                                    iZza = iZzb;
                                }
                                break;
                            case 4:
                            case 11:
                                if (i5 != 0) {
                                    iZza = iZza2;
                                } else {
                                    int iZza3 = zziy.zza(bArr, iZza2, zzizVar);
                                    unsafe.putInt(t, j, zzizVar.zznk);
                                    iZza = iZza3;
                                }
                                break;
                            case 5:
                            case 14:
                                if (i5 != 1) {
                                    iZza = iZza2;
                                } else {
                                    unsafe.putLong(t, j, zziy.zzb(bArr, iZza2));
                                    iZza = iZza2 + 8;
                                }
                                break;
                            case 6:
                            case 13:
                                if (i5 != 5) {
                                    iZza = iZza2;
                                } else {
                                    unsafe.putInt(t, j, zziy.zza(bArr, iZza2));
                                    iZza = iZza2 + 4;
                                }
                                break;
                            case 7:
                                if (i5 != 0) {
                                    iZza = iZza2;
                                } else {
                                    int iZzb2 = zziy.zzb(bArr, iZza2, zzizVar);
                                    zznd.zza(t, j, zzizVar.zznl != 0);
                                    iZza = iZzb2;
                                }
                                break;
                            case 8:
                                if (i5 != 2) {
                                    iZza = iZza2;
                                } else {
                                    if ((536870912 & i6) == 0) {
                                        iZzd = zziy.zzc(bArr, iZza2, zzizVar);
                                    } else {
                                        iZzd = zziy.zzd(bArr, iZza2, zzizVar);
                                    }
                                    unsafe.putObject(t, j, zzizVar.zznm);
                                    iZza = iZzd;
                                }
                                break;
                            case 9:
                                if (i5 != 2) {
                                    iZza = iZza2;
                                } else {
                                    int iZza4 = zziy.zza(zzap(iZzau), bArr, iZza2, i2, zzizVar);
                                    Object object = unsafe.getObject(t, j);
                                    if (object == null) {
                                        unsafe.putObject(t, j, zzizVar.zznm);
                                        iZza = iZza4;
                                    } else {
                                        unsafe.putObject(t, j, zzkm.zza(object, zzizVar.zznm));
                                        iZza = iZza4;
                                    }
                                }
                                break;
                            case 10:
                                if (i5 != 2) {
                                    iZza = iZza2;
                                } else {
                                    int iZze = zziy.zze(bArr, iZza2, zzizVar);
                                    unsafe.putObject(t, j, zzizVar.zznm);
                                    iZza = iZze;
                                }
                                break;
                            case MotionEventCompat.AXIS_RX /* 12 */:
                                if (i5 != 0) {
                                    iZza = iZza2;
                                } else {
                                    int iZza5 = zziy.zza(bArr, iZza2, zzizVar);
                                    unsafe.putInt(t, j, zzizVar.zznk);
                                    iZza = iZza5;
                                }
                                break;
                            case 15:
                                if (i5 != 0) {
                                    iZza = iZza2;
                                } else {
                                    int iZza6 = zziy.zza(bArr, iZza2, zzizVar);
                                    unsafe.putInt(t, j, zzjo.zzw(zzizVar.zznk));
                                    iZza = iZza6;
                                }
                                break;
                            case 16:
                                if (i5 != 0) {
                                    iZza = iZza2;
                                } else {
                                    int iZzb3 = zziy.zzb(bArr, iZza2, zzizVar);
                                    unsafe.putLong(t, j, zzjo.zzk(zzizVar.zznl));
                                    iZza = iZzb3;
                                }
                                break;
                            default:
                                iZza = iZza2;
                                break;
                        }
                    } else if (i7 == 27) {
                        if (i5 == 2) {
                            zzkp zzkpVar = (zzkp) unsafe.getObject(t, j);
                            if (zzkpVar.zzbo()) {
                                zzkpVarZzr = zzkpVar;
                            } else {
                                int size = zzkpVar.size();
                                zzkpVarZzr = zzkpVar.zzr(size == 0 ? 10 : size << 1);
                                unsafe.putObject(t, j, zzkpVarZzr);
                            }
                            iZza = zziy.zza(zzap(iZzau), i4 == true ? 1 : 0, bArr, iZza2, i2, zzkpVarZzr, zzizVar);
                        } else {
                            iZza = iZza2;
                        }
                    } else if (i7 <= 49) {
                        iZza = zza(t, bArr, iZza2, i2, i4, i3, i5, iZzau, i6, i7, j, zzizVar);
                        if (iZza != iZza2) {
                        }
                    } else if (i7 == 50) {
                        if (i5 == 2) {
                            iZza = zza(t, bArr, iZza2, i2, iZzau, j, zzizVar);
                            if (iZza == iZza2) {
                            }
                        } else {
                            iZza = iZza2;
                        }
                    } else {
                        iZza = zza(t, bArr, iZza2, i2, i4 == true ? 1 : 0, i3, i5, i6, i7, j, iZzau, zzizVar);
                        if (iZza == iZza2) {
                        }
                    }
                }
                iZza = zziy.zza(i4 == true ? 1 : 0, bArr, iZza, i2, zzo(t), zzizVar);
            }
            if (iZza != i2) {
                throw zzkq.zzdm();
            }
            return;
        }
        zza(t, bArr, i, i2, 0, zzizVar);
    }

    @Override // com.google.android.gms.internal.drive.zzmf
    public final void zzd(T t) {
        for (int i = this.zzun; i < this.zzuo; i++) {
            long jZzas = zzas(this.zzum[i]) & 1048575;
            Object objZzo = zznd.zzo(t, jZzas);
            if (objZzo != null) {
                zznd.zza(t, jZzas, this.zzut.zzk(objZzo));
            }
        }
        int length = this.zzum.length;
        for (int i2 = this.zzuo; i2 < length; i2++) {
            this.zzuq.zza(t, this.zzum[i2]);
        }
        this.zzur.zzd(t);
        if (this.zzui) {
            this.zzus.zzd(t);
        }
    }

    private final <K, V, UT, UB> UB zza(int i, int i2, Map<K, V> map, zzko zzkoVar, UB ub, zzmx<UT, UB> zzmxVar) {
        zzlj<?, ?> zzljVarZzm = this.zzut.zzm(zzaq(i));
        Iterator<Map.Entry<K, V>> it = map.entrySet().iterator();
        while (it.hasNext()) {
            Map.Entry<K, V> next = it.next();
            if (!zzkoVar.zzan(((Integer) next.getValue()).intValue())) {
                if (ub == null) {
                    ub = zzmxVar.zzez();
                }
                zzjk zzjkVarZzu = zzjc.zzu(zzli.zza(zzljVarZzm, next.getKey(), next.getValue()));
                try {
                    zzli.zza(zzjkVarZzu.zzby(), zzljVarZzm, next.getKey(), next.getValue());
                    zzmxVar.zza(ub, i2, zzjkVarZzu.zzbx());
                    it.remove();
                } catch (IOException e) {
                    throw new RuntimeException(e);
                }
            }
        }
        return ub;
    }

    /* JADX WARN: Code duplicated, block: B:58:0x00f3  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v24 */
    /* JADX WARN: Type inference failed for: r0v25 */
    /* JADX WARN: Type inference failed for: r0v26, types: [com.google.android.gms.internal.drive.zzmf] */
    /* JADX WARN: Type inference failed for: r0v49 */
    /* JADX WARN: Type inference failed for: r0v50 */
    /* JADX WARN: Type inference failed for: r7v5, types: [com.google.android.gms.internal.drive.zzmf] */
    @Override // com.google.android.gms.internal.drive.zzmf
    public final boolean zzp(T t) {
        int i;
        boolean z;
        boolean z2;
        int i2 = 0;
        int i3 = -1;
        for (int i4 = 0; i4 < this.zzun; i4++) {
            int i5 = this.zzum[i4];
            int i6 = this.zzud[i5];
            int iZzas = zzas(i5);
            if (this.zzuk) {
                i = 0;
            } else {
                int i7 = this.zzud[i5 + 2];
                int i8 = i7 & 1048575;
                int i9 = 1 << (i7 >>> 20);
                if (i8 != i3) {
                    i2 = zzuc.getInt(t, i8);
                    i = i9;
                    i3 = i8;
                } else {
                    i = i9;
                }
            }
            if (((268435456 & iZzas) != 0) && !zza(t, i5, i2, i)) {
                return false;
            }
            switch ((267386880 & iZzas) >>> 20) {
                case 9:
                case 17:
                    if (zza(t, i5, i2, i) && !zza(t, iZzas, zzap(i5))) {
                        return false;
                    }
                    break;
                    break;
                case MotionEventCompat.AXIS_RELATIVE_X /* 27 */:
                case 49:
                    List list = (List) zznd.zzo(t, iZzas & 1048575);
                    if (list.isEmpty()) {
                        z2 = true;
                    } else {
                        ?? Zzap = zzap(i5);
                        int i10 = 0;
                        while (true) {
                            if (i10 >= list.size()) {
                                z2 = true;
                            } else if (Zzap.zzp(list.get(i10))) {
                                i10++;
                            } else {
                                z2 = false;
                            }
                        }
                    }
                    if (!z2) {
                        return false;
                    }
                    break;
                    break;
                case 50:
                    Map<?, ?> mapZzi = this.zzut.zzi(zznd.zzo(t, iZzas & 1048575));
                    if (mapZzi.isEmpty()) {
                        z = true;
                    } else if (this.zzut.zzm(zzaq(i5)).zztw.zzfj() == zznr.MESSAGE) {
                        ?? Zzf = 0;
                        Iterator<?> it = mapZzi.values().iterator();
                        while (true) {
                            if (it.hasNext()) {
                                Object next = it.next();
                                Zzf = Zzf;
                                if (Zzf == 0) {
                                    Zzf = zzmd.zzej().zzf(next.getClass());
                                }
                                if (!Zzf.zzp(next)) {
                                    z = false;
                                }
                            } else {
                                z = true;
                            }
                        }
                    } else {
                        z = true;
                    }
                    if (!z) {
                        return false;
                    }
                    break;
                    break;
                case 60:
                case 68:
                    if (zza(t, i6, i5) && !zza(t, iZzas, zzap(i5))) {
                        return false;
                    }
                    break;
                    break;
            }
        }
        return !this.zzui || this.zzus.zzb(t).isInitialized();
    }

    /* JADX WARN: Multi-variable type inference failed */
    private static boolean zza(Object obj, int i, zzmf zzmfVar) {
        return zzmfVar.zzp(zznd.zzo(obj, 1048575 & i));
    }

    private static void zza(int i, Object obj, zzns zznsVar) throws IOException {
        if (obj instanceof String) {
            zznsVar.zza(i, (String) obj);
        } else {
            zznsVar.zza(i, (zzjc) obj);
        }
    }

    private final int zzas(int i) {
        return this.zzud[i + 1];
    }

    private final int zzat(int i) {
        return this.zzud[i + 2];
    }

    private static <T> double zze(T t, long j) {
        return ((Double) zznd.zzo(t, j)).doubleValue();
    }

    private static <T> float zzf(T t, long j) {
        return ((Float) zznd.zzo(t, j)).floatValue();
    }

    private static <T> int zzg(T t, long j) {
        return ((Integer) zznd.zzo(t, j)).intValue();
    }

    private static <T> long zzh(T t, long j) {
        return ((Long) zznd.zzo(t, j)).longValue();
    }

    private static <T> boolean zzi(T t, long j) {
        return ((Boolean) zznd.zzo(t, j)).booleanValue();
    }

    private final boolean zzc(T t, T t2, int i) {
        return zza(t, i) == zza(t2, i);
    }

    private final boolean zza(T t, int i, int i2, int i3) {
        if (this.zzuk) {
            return zza(t, i);
        }
        return (i2 & i3) != 0;
    }

    private final boolean zza(T t, int i) {
        if (this.zzuk) {
            int iZzas = zzas(i);
            long j = iZzas & 1048575;
            switch ((iZzas & 267386880) >>> 20) {
                case 0:
                    return zznd.zzn(t, j) != 0.0d;
                case 1:
                    return zznd.zzm(t, j) != 0.0f;
                case 2:
                    return zznd.zzk(t, j) != 0;
                case 3:
                    return zznd.zzk(t, j) != 0;
                case 4:
                    return zznd.zzj(t, j) != 0;
                case 5:
                    return zznd.zzk(t, j) != 0;
                case 6:
                    return zznd.zzj(t, j) != 0;
                case 7:
                    return zznd.zzl(t, j);
                case 8:
                    Object objZzo = zznd.zzo(t, j);
                    if (objZzo instanceof String) {
                        return !((String) objZzo).isEmpty();
                    }
                    if (objZzo instanceof zzjc) {
                        return !zzjc.zznq.equals(objZzo);
                    }
                    throw new IllegalArgumentException();
                case 9:
                    return zznd.zzo(t, j) != null;
                case 10:
                    return !zzjc.zznq.equals(zznd.zzo(t, j));
                case 11:
                    return zznd.zzj(t, j) != 0;
                case MotionEventCompat.AXIS_RX /* 12 */:
                    return zznd.zzj(t, j) != 0;
                case 13:
                    return zznd.zzj(t, j) != 0;
                case 14:
                    return zznd.zzk(t, j) != 0;
                case 15:
                    return zznd.zzj(t, j) != 0;
                case 16:
                    return zznd.zzk(t, j) != 0;
                case 17:
                    return zznd.zzo(t, j) != null;
                default:
                    throw new IllegalArgumentException();
            }
        }
        int iZzat = zzat(i);
        return (zznd.zzj(t, (long) (iZzat & 1048575)) & (1 << (iZzat >>> 20))) != 0;
    }

    private final void zzb(T t, int i) {
        if (!this.zzuk) {
            int iZzat = zzat(i);
            long j = iZzat & 1048575;
            zznd.zza((Object) t, j, zznd.zzj(t, j) | (1 << (iZzat >>> 20)));
        }
    }

    private final boolean zza(T t, int i, int i2) {
        return zznd.zzj(t, (long) (zzat(i2) & 1048575)) == i;
    }

    private final void zzb(T t, int i, int i2) {
        zznd.zza((Object) t, zzat(i2) & 1048575, i);
    }

    private final int zzau(int i) {
        if (i < this.zzuf || i > this.zzug) {
            return -1;
        }
        return zzq(i, 0);
    }

    private final int zzp(int i, int i2) {
        if (i < this.zzuf || i > this.zzug) {
            return -1;
        }
        return zzq(i, i2);
    }

    private final int zzq(int i, int i2) {
        int length = (this.zzud.length / 3) - 1;
        while (i2 <= length) {
            int i3 = (length + i2) >>> 1;
            int i4 = i3 * 3;
            int i5 = this.zzud[i4];
            if (i != i5) {
                if (i < i5) {
                    length = i3 - 1;
                } else {
                    i2 = i3 + 1;
                }
            } else {
                return i4;
            }
        }
        return -1;
    }
}
