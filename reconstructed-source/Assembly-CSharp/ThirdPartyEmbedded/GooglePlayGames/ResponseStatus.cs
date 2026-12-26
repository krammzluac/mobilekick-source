// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4154 | Namespace: GooglePlayGames.BasicApi | Type: ResponseStatus
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public enum ResponseStatus
{
	// Fields
	public int value__; // 0x0
	public const ResponseStatus Success = 1;
	public const ResponseStatus SuccessWithStale = 2;
	public const ResponseStatus LicenseCheckFailed = -1;
	public const ResponseStatus InternalError = -2;
	public const ResponseStatus NotAuthorized = -3;
	public const ResponseStatus VersionUpdateRequired = -4;
	public const ResponseStatus Timeout = -5;
}
}
