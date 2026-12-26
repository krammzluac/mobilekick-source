// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4212 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: RealTimeMultiplayerListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public interface RealTimeMultiplayerListener
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnRoomSetupProgress(float percent);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnRoomConnected(bool success);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnLeftRoom();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnParticipantLeft(Participant participant);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void OnPeersConnected(string[] participantIds);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void OnPeersDisconnected(string[] participantIds);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data);
}
}
