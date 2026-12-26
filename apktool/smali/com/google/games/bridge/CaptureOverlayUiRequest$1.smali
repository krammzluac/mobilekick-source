.class Lcom/google/games/bridge/CaptureOverlayUiRequest$1;
.super Ljava/lang/Object;
.source "CaptureOverlayUiRequest.java"

# interfaces
.implements Lcom/google/android/gms/tasks/OnFailureListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/games/bridge/CaptureOverlayUiRequest;->process(Lcom/google/games/bridge/HelperFragment;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/google/games/bridge/CaptureOverlayUiRequest;


# direct methods
.method constructor <init>(Lcom/google/games/bridge/CaptureOverlayUiRequest;)V
    .locals 0
    .param p1, "this$0"    # Lcom/google/games/bridge/CaptureOverlayUiRequest;

    .prologue
    .line 34
    iput-object p1, p0, Lcom/google/games/bridge/CaptureOverlayUiRequest$1;->this$0:Lcom/google/games/bridge/CaptureOverlayUiRequest;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onFailure(Ljava/lang/Exception;)V
    .locals 2
    .param p1, "e"    # Ljava/lang/Exception;

    .prologue
    .line 37
    const-string v0, "CaptureOverlayUiRequest"

    const-string v1, "Show CaptureOverlay UI failed"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 38
    return-void
.end method
