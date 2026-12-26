// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4038 | Namespace: (global) | Type: AndroidHelperFragment.<>c__DisplayClass13_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidHelperFragment.<>c__DisplayClass13_0
{
	// Fields
	public Action<UIStatus, TurnBasedMatch> cb; // 0x10

	// Methods

	// RVA: 0x752794
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass13_0$$.ctor @ 0x752794
		// // public void .ctor() { }
		//
		// undefined8 FUN_00752794(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//                     /* try { // try from 007527a4 to 007527c3 has its CatchHandler @ 00752808 */
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00c236f8();
		//                     /* try { // try from 007527c4 to 007527d3 has its CatchHandler @ 007527fc */
		//   uVar2 = FUN_00c1ebe4(uVar1,0);
		//   FUN_00c1e87c(uVar1,0);
		//   return uVar2;
		// }
	}

	// RVA: 0x75319C
	internal void <ShowInboxUI>b__0(AndroidJavaObject result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass13_0$$<ShowInboxUI>b__0 @ 0x75319C
		// // internal void <ShowInboxUI>b__0(AndroidJavaObject result) { }
		//
		// void FUN_0075319c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x753370
	internal void <ShowInboxUI>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass13_0$$<ShowInboxUI>b__1 @ 0x753370
		// // internal void <ShowInboxUI>b__1(AndroidJavaObject exception) { }
		//
		// undefined8 FUN_00753370(undefined8 *param_1,long param_2)
		//
		// {
		//   ulong uVar1;
		//   undefined8 *puVar2;
		//   long *unaff_x19;
		//   undefined8 uVar3;
		//
		//   uVar3 = *param_1;
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar3,0);
		//   uVar1 = (**(code **)(*unaff_x19 + 0x858))();
		//   puVar2 = (undefined8 *)PTR_DAT_01449cd8;
		//   if ((uVar1 & 1) != 0) {
		//     puVar2 = (undefined8 *)PTR_DAT_0143fc30;
		//   }
		//   return *puVar2;
		// }
	}
}
