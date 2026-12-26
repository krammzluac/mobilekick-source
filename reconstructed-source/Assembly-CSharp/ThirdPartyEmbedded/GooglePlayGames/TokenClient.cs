// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3996 | Namespace: GooglePlayGames | Type: TokenClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
internal interface TokenClient
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract string GetEmail();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract string GetAuthCode();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract string GetIdToken();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Signout();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void SetRequestAuthCode(bool flag, bool forceRefresh);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetRequestEmail(bool flag);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void SetRequestIdToken(bool flag);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void SetWebClientId(string webClientId);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void SetAccountName(string accountName);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void AddOauthScopes(string[] scopes);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void SetHidePopups(bool flag);

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void FetchTokens(bool silent, Action<int> callback);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract void RequestPermissions(string[] scopes, Action<SignInStatus> callback);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract bool HasPermissions(string[] scopes);
}
}
