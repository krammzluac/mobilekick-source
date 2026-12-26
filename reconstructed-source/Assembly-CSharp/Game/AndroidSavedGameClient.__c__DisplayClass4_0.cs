// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4082 | Namespace: (global) | Type: AndroidSavedGameClient.<>c__DisplayClass4_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidSavedGameClient.<>c__DisplayClass4_0
{
	// Fields
	public ConflictResolutionStrategy resolutionStrategy; // 0x10
	public Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback; // 0x18

	// Methods

	// RVA: 0xA10524
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass4_0$$.ctor @ 0xA10524
		// // public void .ctor() { }
		//
		// void FUN_00a10524(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined1 in_w8;
		//   long lVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   *(undefined1 *)(unaff_x20 + 0xeee) = in_w8;
		//   if (((*(byte *)(*(long *)PTR_DAT_0143a960 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143a960 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a129ec();
		//   lVar2 = *(long *)PTR_DAT_0143da50;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   FUN_0092c12c(uVar1,*(undefined8 *)PTR_DAT_0144f508,0);
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00bdb97c();
		//   return;
		// }
	}

	// RVA: 0xA13074
	internal void <OpenWithAutomaticConflictResolution>b__0(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass4_0$$<OpenWithAutomaticConflictResolution>b__0 @ 0xA13074
		// // internal void <OpenWithAutomaticConflictResolution>b__0(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) { }
		//
		// undefined4 FUN_00a13074(void)
		//
		// {
		//   undefined4 *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//
		//   if (*(long *)(unaff_x19 + 0x28) != 0) {
		//     puVar1 = (undefined4 *)FUN_004e1608(*(long *)(unaff_x19 + 0x28),*(undefined8 *)PTR_DAT_01426500)
		//     ;
		//     return *puVar1;
		//   }
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_00940b60(uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0145b848);
		// }
	}
}
