// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4178 | Namespace: GooglePlayGames.BasicApi.Video | Type: IVideoClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Video
{
public interface IVideoClient
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ShowCaptureOverlay();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool IsCaptureSupported();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void UnregisterCaptureOverlayStateChangedListener();
}
}
