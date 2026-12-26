.class public Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;
.super Ljava/lang/Object;
.source "SelectSnapshotUiRequest.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/games/bridge/SelectSnapshotUiRequest;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1
    name = "Result"
.end annotation


# instance fields
.field public metadata:Lcom/google/android/gms/games/snapshot/SnapshotMetadata;

.field public status:I

.field final synthetic this$0:Lcom/google/games/bridge/SelectSnapshotUiRequest;


# direct methods
.method constructor <init>(Lcom/google/games/bridge/SelectSnapshotUiRequest;ILcom/google/android/gms/games/snapshot/SnapshotMetadata;)V
    .locals 0
    .param p1, "this$0"    # Lcom/google/games/bridge/SelectSnapshotUiRequest;
    .param p2, "status"    # I
    .param p3, "metadata"    # Lcom/google/android/gms/games/snapshot/SnapshotMetadata;

    .prologue
    .line 44
    iput-object p1, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;->this$0:Lcom/google/games/bridge/SelectSnapshotUiRequest;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 45
    iput p2, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;->status:I

    .line 46
    iput-object p3, p0, Lcom/google/games/bridge/SelectSnapshotUiRequest$Result;->metadata:Lcom/google/android/gms/games/snapshot/SnapshotMetadata;

    .line 47
    return-void
.end method
