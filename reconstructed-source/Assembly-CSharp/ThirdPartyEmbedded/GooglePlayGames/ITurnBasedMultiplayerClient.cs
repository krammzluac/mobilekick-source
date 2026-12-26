// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4205 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: ITurnBasedMultiplayerClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public interface ITurnBasedMultiplayerClient
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void GetAllInvitations(Action<Invitation[]> callback);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void GetAllMatches(Action<TurnBasedMatch[]> callback);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void GetMatch(string matchId, Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void AcceptFromInbox(Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void RegisterMatchDelegate(MatchDelegate del);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void TakeTurn(TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract int GetMaxMatchDataSize();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void Finish(TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract void AcknowledgeFinished(TurnBasedMatch match, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract void Leave(TurnBasedMatch match, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 15
	public abstract void LeaveDuringTurn(TurnBasedMatch match, string pendingParticipantId, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 16
	public abstract void Cancel(TurnBasedMatch match, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void Dismiss(TurnBasedMatch match);

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void Rematch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback);

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void DeclineInvitation(string invitationId);
}
}
