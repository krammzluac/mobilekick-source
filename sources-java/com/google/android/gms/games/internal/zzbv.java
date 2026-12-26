package com.google.android.gms.games.internal;

import android.R;
import android.annotation.TargetApi;
import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import android.os.IBinder;
import android.view.Display;
import android.view.View;
import android.view.ViewTreeObserver;
import com.google.android.gms.common.util.PlatformVersion;
import java.lang.ref.WeakReference;

/* JADX INFO: compiled from: com.google.android.gms:play-services-games@@19.0.0 */
/* JADX INFO: loaded from: classes.dex */
public final class zzbv implements View.OnAttachStateChangeListener, ViewTreeObserver.OnGlobalLayoutListener {
    private boolean zzha = false;
    private zzg zzjv;
    private zzbw zzjw;
    private WeakReference<View> zzjx;

    public static zzbv zza(zzg zzgVar, int i) {
        return new zzbv(zzgVar, i);
    }

    private zzbv(zzg zzgVar, int i) {
        this.zzjv = zzgVar;
        this.zzjw = new zzbw(i);
    }

    public final void setGravity(int i) {
        this.zzjw.gravity = i;
    }

    public final Bundle zzcq() {
        return this.zzjw.zzcu();
    }

    public final IBinder zzcr() {
        return this.zzjw.zzju;
    }

    public final zzbw zzcs() {
        return this.zzjw;
    }

    @TargetApi(16)
    public final void zzb(View view) {
        this.zzjv.zzcl();
        if (this.zzjx != null) {
            View decorView = this.zzjx.get();
            Context context = this.zzjv.getContext();
            if (decorView == null && (context instanceof Activity)) {
                decorView = ((Activity) context).getWindow().getDecorView();
            }
            if (decorView != null) {
                decorView.removeOnAttachStateChangeListener(this);
                ViewTreeObserver viewTreeObserver = decorView.getViewTreeObserver();
                if (PlatformVersion.isAtLeastJellyBean()) {
                    viewTreeObserver.removeOnGlobalLayoutListener(this);
                } else {
                    viewTreeObserver.removeGlobalOnLayoutListener(this);
                }
            }
        }
        this.zzjx = null;
        Context context2 = this.zzjv.getContext();
        if (view == null && (context2 instanceof Activity)) {
            View viewFindViewById = ((Activity) context2).findViewById(R.id.content);
            if (viewFindViewById == null) {
                viewFindViewById = ((Activity) context2).getWindow().getDecorView();
            }
            zzaz.w("PopupManager", "You have not specified a View to use as content view for popups. Falling back to the Activity content view. Note that this may not work as expected in multi-screen environments");
            view = viewFindViewById;
        }
        if (view != null) {
            zzc(view);
            this.zzjx = new WeakReference<>(view);
            view.addOnAttachStateChangeListener(this);
            view.getViewTreeObserver().addOnGlobalLayoutListener(this);
            return;
        }
        zzaz.e("PopupManager", "No content view usable to display popups. Popups will not be displayed in response to this client's calls. Use setViewForPopups() to set your content view.");
    }

    public final void zzct() {
        if (this.zzjw.zzju != null) {
            this.zzjv.zza(this.zzjw.zzju, this.zzjw.zzcu());
            this.zzha = false;
        } else {
            this.zzha = true;
        }
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewAttachedToWindow(View view) {
        zzc(view);
    }

    @Override // android.view.View.OnAttachStateChangeListener
    public final void onViewDetachedFromWindow(View view) {
        this.zzjv.zzcl();
        view.removeOnAttachStateChangeListener(this);
    }

    @Override // android.view.ViewTreeObserver.OnGlobalLayoutListener
    public final void onGlobalLayout() {
        View view;
        if (this.zzjx != null && (view = this.zzjx.get()) != null) {
            zzc(view);
        }
    }

    @TargetApi(17)
    private final void zzc(View view) {
        Display display;
        int displayId = -1;
        if (PlatformVersion.isAtLeastJellyBeanMR1() && (display = view.getDisplay()) != null) {
            displayId = display.getDisplayId();
        }
        IBinder windowToken = view.getWindowToken();
        int[] iArr = new int[2];
        view.getLocationInWindow(iArr);
        int width = view.getWidth();
        int height = view.getHeight();
        this.zzjw.zzjy = displayId;
        this.zzjw.zzju = windowToken;
        this.zzjw.left = iArr[0];
        this.zzjw.top = iArr[1];
        this.zzjw.right = iArr[0] + width;
        this.zzjw.bottom = iArr[1] + height;
        if (this.zzha) {
            zzct();
        }
    }
}
