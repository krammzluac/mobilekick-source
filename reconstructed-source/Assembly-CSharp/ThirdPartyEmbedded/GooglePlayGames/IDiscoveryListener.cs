// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4199 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: IDiscoveryListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public interface IDiscoveryListener
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnEndpointFound(EndpointDetails discoveredEndpoint);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnEndpointLost(string lostEndpointId);
}
}
