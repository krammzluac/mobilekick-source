package com.google.android.gms.games.appcontent;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import androidx.core.view.MotionEventCompat;
import com.google.android.gms.common.internal.safeparcel.SafeParcelReader;
import java.util.ArrayList;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzk implements Parcelable.Creator<AppContentSectionEntity> {
    @Override // android.os.Parcelable.Creator
    public final /* synthetic */ AppContentSectionEntity[] newArray(int i) {
        return new AppContentSectionEntity[i];
    }

    @Override // android.os.Parcelable.Creator
    public final /* synthetic */ AppContentSectionEntity createFromParcel(Parcel parcel) {
        int iValidateObjectHeader = SafeParcelReader.validateObjectHeader(parcel);
        ArrayList arrayListCreateTypedList = null;
        String strCreateString = null;
        String strCreateString2 = null;
        String strCreateString3 = null;
        String strCreateString4 = null;
        String strCreateString5 = null;
        Bundle bundleCreateBundle = null;
        String strCreateString6 = null;
        ArrayList arrayListCreateTypedList2 = null;
        ArrayList arrayListCreateTypedList3 = null;
        while (parcel.dataPosition() < iValidateObjectHeader) {
            int header = SafeParcelReader.readHeader(parcel);
            switch (SafeParcelReader.getFieldId(header)) {
                case 1:
                    arrayListCreateTypedList3 = SafeParcelReader.createTypedList(parcel, header, AppContentActionEntity.CREATOR);
                    break;
                case 2:
                case 11:
                case MotionEventCompat.AXIS_RX /* 12 */:
                case 13:
                default:
                    SafeParcelReader.skipUnknownField(parcel, header);
                    break;
                case 3:
                    arrayListCreateTypedList2 = SafeParcelReader.createTypedList(parcel, header, AppContentCardEntity.CREATOR);
                    break;
                case 4:
                    strCreateString6 = SafeParcelReader.createString(parcel, header);
                    break;
                case 5:
                    bundleCreateBundle = SafeParcelReader.createBundle(parcel, header);
                    break;
                case 6:
                    strCreateString5 = SafeParcelReader.createString(parcel, header);
                    break;
                case 7:
                    strCreateString4 = SafeParcelReader.createString(parcel, header);
                    break;
                case 8:
                    strCreateString3 = SafeParcelReader.createString(parcel, header);
                    break;
                case 9:
                    strCreateString2 = SafeParcelReader.createString(parcel, header);
                    break;
                case 10:
                    strCreateString = SafeParcelReader.createString(parcel, header);
                    break;
                case 14:
                    arrayListCreateTypedList = SafeParcelReader.createTypedList(parcel, header, AppContentAnnotationEntity.CREATOR);
                    break;
            }
        }
        SafeParcelReader.ensureAtEnd(parcel, iValidateObjectHeader);
        return new AppContentSectionEntity(arrayListCreateTypedList3, arrayListCreateTypedList2, strCreateString6, bundleCreateBundle, strCreateString5, strCreateString4, strCreateString3, strCreateString2, strCreateString, arrayListCreateTypedList);
    }
}
