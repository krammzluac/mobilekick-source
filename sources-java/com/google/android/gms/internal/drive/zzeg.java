package com.google.android.gms.internal.drive;

import android.content.Context;
import android.os.Looper;
import android.os.Message;
import android.util.Pair;
import com.google.android.gms.common.data.DataHolder;
import com.google.android.gms.drive.MetadataBuffer;
import com.google.android.gms.drive.events.ChangeEvent;
import com.google.android.gms.drive.events.ChangeListener;
import com.google.android.gms.drive.events.CompletionEvent;
import com.google.android.gms.drive.events.CompletionListener;
import com.google.android.gms.drive.events.DriveEvent;

/* JADX INFO: loaded from: classes.dex */
final class zzeg extends zzir {
    private final Context zzgw;

    private zzeg(Looper looper, Context context) {
        super(looper);
        this.zzgw = context;
    }

    @Override // android.os.Handler
    public final void handleMessage(Message message) {
        switch (message.what) {
            case 1:
                Pair pair = (Pair) message.obj;
                com.google.android.gms.drive.events.zzi zziVar = (com.google.android.gms.drive.events.zzi) pair.first;
                DriveEvent driveEvent = (DriveEvent) pair.second;
                switch (driveEvent.getType()) {
                    case 1:
                        ((ChangeListener) zziVar).onChange((ChangeEvent) driveEvent);
                        break;
                    case 2:
                        ((CompletionListener) zziVar).onCompletion((CompletionEvent) driveEvent);
                        break;
                    case 3:
                        com.google.android.gms.drive.events.zzq zzqVar = (com.google.android.gms.drive.events.zzq) zziVar;
                        com.google.android.gms.drive.events.zzo zzoVar = (com.google.android.gms.drive.events.zzo) driveEvent;
                        DataHolder dataHolderZzz = zzoVar.zzz();
                        if (dataHolderZzz != null) {
                            zzqVar.zza(new zzeh(new MetadataBuffer(dataHolderZzz)));
                        }
                        if (zzoVar.zzaa()) {
                            zzqVar.zzc(zzoVar.zzab());
                        }
                        break;
                    case 4:
                        ((com.google.android.gms.drive.events.zzd) zziVar).zza((com.google.android.gms.drive.events.zzb) driveEvent);
                        break;
                    case 5:
                    case 6:
                    case 7:
                    default:
                        zzee.zzbz.wfmt("EventCallback", "Unexpected event: %s", driveEvent);
                        break;
                    case 8:
                        ((com.google.android.gms.drive.events.zzl) zziVar).zza(new zze(((com.google.android.gms.drive.events.zzr) driveEvent).zzac()));
                        break;
                }
                break;
            default:
                zzee.zzbz.efmt("EventCallback", "Don't know how to handle this event in context %s", this.zzgw);
                break;
        }
    }
}
