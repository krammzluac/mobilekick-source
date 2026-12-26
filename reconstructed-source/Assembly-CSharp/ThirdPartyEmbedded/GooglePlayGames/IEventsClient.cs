// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4220 | Namespace: GooglePlayGames.BasicApi.Events | Type: IEventsClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Events
{
public interface IEventsClient
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void IncrementEvent(string eventId, uint stepsToIncrement);
}
}
