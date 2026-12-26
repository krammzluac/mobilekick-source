// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4187 | Namespace: GooglePlayGames.BasicApi.SavedGame | Type: IConflictResolver
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.SavedGame
{
public interface IConflictResolver
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void ChooseMetadata(ISavedGameMetadata chosenMetadata);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData);
}
}
