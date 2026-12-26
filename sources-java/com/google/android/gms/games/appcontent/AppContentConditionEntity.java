package com.google.android.gms.games.appcontent;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.apps.common.proguard.UsedByReflection;
import com.google.android.gms.common.internal.Objects;
import com.google.android.gms.common.internal.safeparcel.SafeParcelWriter;
import com.google.android.gms.common.internal.safeparcel.SafeParcelable;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
@UsedByReflection("GamesGmsClientImpl.java")
@SafeParcelable.Class(creator = "AppContentConditionEntityCreator")
@SafeParcelable.Reserved({1000})
public final class AppContentConditionEntity extends com.google.android.gms.games.internal.zzc implements zzf {
    public static final Parcelable.Creator<AppContentConditionEntity> CREATOR = new zzh();

    @SafeParcelable.Field(getter = "getDefaultValue", id = 1)
    private final String zzgh;

    @SafeParcelable.Field(getter = "getExpectedValue", id = 2)
    private final String zzgi;

    @SafeParcelable.Field(getter = "getPredicate", id = 3)
    private final String zzgj;

    @SafeParcelable.Field(getter = "getPredicateParameters", id = 4)
    private final Bundle zzgk;

    @SafeParcelable.Constructor
    AppContentConditionEntity(@SafeParcelable.Param(id = 1) String str, @SafeParcelable.Param(id = 2) String str2, @SafeParcelable.Param(id = 3) String str3, @SafeParcelable.Param(id = 4) Bundle bundle) {
        this.zzgh = str;
        this.zzgi = str2;
        this.zzgj = str3;
        this.zzgk = bundle;
    }

    @Override // com.google.android.gms.games.appcontent.zzf
    public final String zzat() {
        return this.zzgh;
    }

    @Override // com.google.android.gms.games.appcontent.zzf
    public final String zzau() {
        return this.zzgi;
    }

    @Override // com.google.android.gms.games.appcontent.zzf
    public final String zzav() {
        return this.zzgj;
    }

    @Override // com.google.android.gms.games.appcontent.zzf
    public final Bundle zzaw() {
        return this.zzgk;
    }

    @Override // com.google.android.gms.common.data.Freezable
    public final boolean isDataValid() {
        return true;
    }

    public final int hashCode() {
        return Objects.hashCode(zzat(), zzau(), zzav(), zzaw());
    }

    public final boolean equals(Object obj) {
        if (obj instanceof zzf) {
            if (this == obj) {
                return true;
            }
            zzf zzfVar = (zzf) obj;
            if (Objects.equal(zzfVar.zzat(), zzat()) && Objects.equal(zzfVar.zzau(), zzau()) && Objects.equal(zzfVar.zzav(), zzav()) && Objects.equal(zzfVar.zzaw(), zzaw())) {
                return true;
            }
        }
        return false;
    }

    public final String toString() {
        return Objects.toStringHelper(this).add("DefaultValue", zzat()).add("ExpectedValue", zzau()).add("Predicate", zzav()).add("PredicateParameters", zzaw()).toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iBeginObjectHeader = SafeParcelWriter.beginObjectHeader(parcel);
        SafeParcelWriter.writeString(parcel, 1, this.zzgh, false);
        SafeParcelWriter.writeString(parcel, 2, this.zzgi, false);
        SafeParcelWriter.writeString(parcel, 3, this.zzgj, false);
        SafeParcelWriter.writeBundle(parcel, 4, this.zzgk, false);
        SafeParcelWriter.finishObjectHeader(parcel, iBeginObjectHeader);
    }

    @Override // com.google.android.gms.common.data.Freezable
    public final /* bridge */ /* synthetic */ zzf freeze() {
        if (this == null) {
            throw null;
        }
        return this;
    }
}
