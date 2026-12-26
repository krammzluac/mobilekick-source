package com.google.android.gms.internal.drive;

import java.util.Collections;
import java.util.List;
import java.util.Map;

/* JADX INFO: Add missing generic type declarations: [FieldDescriptorType] */
/* JADX INFO: loaded from: classes.dex */
final class zzmj<FieldDescriptorType> extends zzmi<FieldDescriptorType, Object> {
    zzmj(int i) {
        super(i, null);
    }

    @Override // com.google.android.gms.internal.drive.zzmi
    public final void zzbp() {
        if (!isImmutable()) {
            int i = 0;
            while (true) {
                int i2 = i;
                if (i2 >= zzer()) {
                    break;
                }
                Map.Entry<FieldDescriptorType, Object> entryZzaw = zzaw(i2);
                if (((zzkd) entryZzaw.getKey()).zzcs()) {
                    entryZzaw.setValue(Collections.unmodifiableList((List) entryZzaw.getValue()));
                }
                i = i2 + 1;
            }
            for (Map.Entry<FieldDescriptorType, Object> entry : zzes()) {
                if (((zzkd) entry.getKey()).zzcs()) {
                    entry.setValue(Collections.unmodifiableList((List) entry.getValue()));
                }
            }
        }
        super.zzbp();
    }
}
