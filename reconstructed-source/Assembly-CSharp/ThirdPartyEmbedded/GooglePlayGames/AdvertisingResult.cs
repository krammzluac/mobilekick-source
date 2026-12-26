// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4191 | Namespace: GooglePlayGames.BasicApi.Nearby | Type: AdvertisingResult
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Nearby
{
public struct AdvertisingResult
{
	// Fields
	private readonly ResponseStatus mStatus; // 0x0
	private readonly string mLocalEndpointName; // 0x8

	// Properties
	public bool Succeeded { get; }
	public ResponseStatus Status { get; }
	public string LocalEndpointName { get; }

	// Methods

	// RVA: 0x4EE128
	public void .ctor(ResponseStatus status, string localEndpointName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdvertisingResult$$.ctor @ 0x4EE128
		// // public void .ctor(ResponseStatus status, string localEndpointName) { }
		//
		// void FUN_004ee128(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x4EE130
	public bool get_Succeeded() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdvertisingResult$$get_Succeeded @ 0x4EE130
		// // public bool get_Succeeded() { }
		//
		// undefined8 FUN_004ee130(long param_1,int param_2)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//
		//   iVar1 = listen(*(int *)(param_1 + 4),param_2);
		//   if (iVar1 == -1) {
		//     FUN_004edab0(param_1);
		//     uVar2 = 0xfffffffd;
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x4EE140
	public ResponseStatus get_Status() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdvertisingResult$$get_Status @ 0x4EE140
		// // public ResponseStatus get_Status() { }
		//
		// undefined8 FUN_004ee140(int param_1,int param_2)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//
		//   iVar1 = listen(param_1,param_2);
		//   if (iVar1 == -1) {
		//     FUN_004edab0();
		//     uVar2 = 0xfffffffd;
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x4EE148
	public string get_LocalEndpointName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdvertisingResult$$get_LocalEndpointName @ 0x4EE148
		// // public string get_LocalEndpointName() { }
		//
		// undefined8 FUN_004ee148(void)
		//
		// {
		//   bool in_ZR;
		//   undefined8 uVar1;
		//
		//   if (in_ZR) {
		//     FUN_004edab0();
		//     uVar1 = 0xfffffffd;
		//   }
		//   else {
		//     uVar1 = 0;
		//   }
		//   return uVar1;
		// }
	}
}
}
