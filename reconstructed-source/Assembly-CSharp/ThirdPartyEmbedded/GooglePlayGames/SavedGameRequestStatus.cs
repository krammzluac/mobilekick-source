// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4183 | Namespace: GooglePlayGames.BasicApi.SavedGame | Type: SavedGameRequestStatus
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.SavedGame
{
public enum SavedGameRequestStatus
{
	// Fields
	public int value__; // 0x0
	public const SavedGameRequestStatus Success = 1;
	public const SavedGameRequestStatus TimeoutError = -1;
	public const SavedGameRequestStatus InternalError = -2;
	public const SavedGameRequestStatus AuthenticationError = -3;
	public const SavedGameRequestStatus BadInputError = -4;
}
}
