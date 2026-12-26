package com.android.billingclient.api;

import java.util.concurrent.Callable;

/* JADX INFO: compiled from: com.android.billingclient:billing@@3.0.3 */
/* JADX INFO: loaded from: classes.dex */
final class zzaf implements Callable<Void> {
    final /* synthetic */ zzah zza;

    zzaf(zzah zzahVar) {
        this.zza = zzahVar;
    }

    /* JADX WARN: Code duplicated, block: B:58:0x010a  */
    /* JADX WARN: Code duplicated, block: B:59:0x0113  */
    @Override // java.util.concurrent.Callable
    public final /* bridge */ /* synthetic */ Void call() throws Exception {
        int iZza;
        int i;
        synchronized (this.zza.zzb) {
            if (!this.zza.zzc) {
                try {
                    String packageName = this.zza.zza.zzf.getPackageName();
                    int i2 = 16;
                    iZza = 3;
                    while (true) {
                        if (i2 < 3) {
                            i = 0;
                            break;
                        }
                        try {
                            iZza = this.zza.zza.zzg.zza(i2, packageName, BillingClient.SkuType.SUBS);
                            if (iZza == 0) {
                                i = i2;
                                break;
                            }
                            i2--;
                        } catch (Exception e) {
                            com.google.android.gms.internal.play_billing.zza.zzb("BillingClient", "Exception while checking if billing is supported; try to reconnect");
                            this.zza.zza.zza = 0;
                            this.zza.zza.zzg = null;
                            if (iZza == 0) {
                                this.zza.zzf(zzam.zzp);
                            } else {
                                this.zza.zzf(zzam.zza);
                            }
                            return null;
                        }
                    }
                    try {
                        this.zza.zza.zzj = i >= 5;
                        this.zza.zza.zzi = i >= 3;
                        if (i < 3) {
                            com.google.android.gms.internal.play_billing.zza.zza("BillingClient", "In-app billing API does not support subscription on this device.");
                        }
                        for (int i3 = 16; i3 >= 3; i3--) {
                            try {
                                iZza = this.zza.zza.zzg.zza(i3, packageName, BillingClient.SkuType.INAPP);
                                if (iZza == 0) {
                                    try {
                                        this.zza.zza.zzk = i3;
                                        break;
                                    } catch (Exception e2) {
                                        com.google.android.gms.internal.play_billing.zza.zzb("BillingClient", "Exception while checking if billing is supported; try to reconnect");
                                        this.zza.zza.zza = 0;
                                        this.zza.zza.zzg = null;
                                        if (iZza == 0) {
                                            this.zza.zzf(zzam.zzp);
                                        } else {
                                            this.zza.zzf(zzam.zza);
                                        }
                                        return null;
                                    }
                                }
                            } catch (Exception e3) {
                            }
                        }
                        try {
                            BillingClientImpl billingClientImpl = this.zza.zza;
                            billingClientImpl.zzs = billingClientImpl.zzk >= 16;
                            BillingClientImpl billingClientImpl2 = this.zza.zza;
                            billingClientImpl2.zzr = billingClientImpl2.zzk >= 15;
                            BillingClientImpl billingClientImpl3 = this.zza.zza;
                            billingClientImpl3.zzq = billingClientImpl3.zzk >= 14;
                            BillingClientImpl billingClientImpl4 = this.zza.zza;
                            billingClientImpl4.zzp = billingClientImpl4.zzk >= 12;
                            BillingClientImpl billingClientImpl5 = this.zza.zza;
                            billingClientImpl5.zzo = billingClientImpl5.zzk >= 10;
                            BillingClientImpl billingClientImpl6 = this.zza.zza;
                            billingClientImpl6.zzn = billingClientImpl6.zzk >= 9;
                            BillingClientImpl billingClientImpl7 = this.zza.zza;
                            billingClientImpl7.zzm = billingClientImpl7.zzk >= 8;
                            BillingClientImpl billingClientImpl8 = this.zza.zza;
                            billingClientImpl8.zzl = billingClientImpl8.zzk >= 6;
                            if (this.zza.zza.zzk < 3) {
                                com.google.android.gms.internal.play_billing.zza.zzb("BillingClient", "In-app billing API version 3 is not supported on this device.");
                            }
                            if (iZza == 0) {
                                this.zza.zza.zza = 2;
                            } else {
                                this.zza.zza.zza = 0;
                                this.zza.zza.zzg = null;
                            }
                        } catch (Exception e4) {
                            com.google.android.gms.internal.play_billing.zza.zzb("BillingClient", "Exception while checking if billing is supported; try to reconnect");
                            this.zza.zza.zza = 0;
                            this.zza.zza.zzg = null;
                        }
                    } catch (Exception e5) {
                    }
                } catch (Exception e6) {
                    iZza = 3;
                }
                if (iZza == 0) {
                    this.zza.zzf(zzam.zzp);
                } else {
                    this.zza.zzf(zzam.zza);
                }
            }
        }
        return null;
    }
}
