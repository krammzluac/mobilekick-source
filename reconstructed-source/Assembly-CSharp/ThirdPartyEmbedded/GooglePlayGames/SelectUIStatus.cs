// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4184 | Namespace: GooglePlayGames.BasicApi.SavedGame | Type: SelectUIStatus
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.SavedGame
{
public enum SelectUIStatus
{
	// Fields
	public int value__; // 0x0
	public const SelectUIStatus SavedGameSelected = 1;
	public const SelectUIStatus UserClosedUI = 2;
	public const SelectUIStatus InternalError = -1;
	public const SelectUIStatus TimeoutError = -2;
	public const SelectUIStatus AuthenticationError = -3;
	public const SelectUIStatus BadInputError = -4;
	public const SelectUIStatus UiBusy = -5;
}
}
