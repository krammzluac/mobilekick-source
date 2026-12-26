// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4196 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: EndpointDetails
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public struct EndpointDetails
{
	// Fields
	private readonly string mEndpointId; // 0x0
	private readonly string mName; // 0x8
	private readonly string mServiceId; // 0x10

	// Properties
	public string EndpointId { get; }
	public string Name { get; }
	public string ServiceId { get; }

	// Methods

	// RVA: 0x4EE5F0
	public void .ctor(string endpointId, string name, string serviceId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] EndpointDetails$$.ctor @ 0x4EE5F0
		// // public void .ctor(string endpointId, string name, string serviceId) { }
		//
		// undefined8 FUN_004ee5f0(void)
		//
		// {
		//   FUN_004edab0();
		//   return 0xfffffffd;
		// }
	}

	// RVA: 0x4EE5F8
	public string get_EndpointId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] EndpointDetails$$get_EndpointId @ 0x4EE5F8
		// // public string get_EndpointId() { }
		//
		// void thunk_FUN_004ee60c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x4EE600
	public string get_Name() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] EndpointDetails$$get_Name @ 0x4EE600
		// // public string get_Name() { }
		//
		// undefined8 FUN_004ee600(void *param_1)
		//
		// {
		//   undefined4 *unaff_x19;
		//   undefined4 unaff_w22;
		//
		//   free(param_1);
		//   *unaff_x19 = unaff_w22;
		//   return 0;
		// }
	}

	// RVA: 0x4EE608
	public string get_ServiceId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] EndpointDetails$$get_ServiceId @ 0x4EE608
		// // public string get_ServiceId() { }
		//
		// void FUN_004ee608(void)
		//
		// {
		//   undefined4 *unaff_x19;
		//   undefined4 unaff_w22;
		//
		//   *unaff_x19 = unaff_w22;
		//   return;
		// }
	}
}
}
