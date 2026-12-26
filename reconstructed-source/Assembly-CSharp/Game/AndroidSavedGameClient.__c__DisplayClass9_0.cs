// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4084 | Namespace: (global) | Type: AndroidSavedGameClient.<>c__DisplayClass9_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidSavedGameClient.<>c__DisplayClass9_0
{
	// Fields
	public Action<SavedGameRequestStatus, ISavedGameMetadata> callback; // 0x10
	public AndroidSavedGameClient <>4__this; // 0x18

	// Methods

	// RVA: 0xA11758
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass9_0$$.ctor @ 0xA11758
		// // public void .ctor() { }
		//
		// void FUN_00a11758(void)
		//
		// {
		//                     /* try { // try from 00a11758 to 00a1177b has its CatchHandler @ 00a11840 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA13C58
	internal void <CommitUpdate>b__0(AndroidJavaObject snapshotMetadata) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass9_0$$<CommitUpdate>b__0 @ 0xA13C58
		// // internal void <CommitUpdate>b__0(AndroidJavaObject snapshotMetadata) { }
		//
		// void FUN_00a13c58(long param_1)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   uint uVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar5;
		//   long unaff_x22;
		//
		//   while( true ) {
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((param_1 != 0) &&
		//        (lVar2 = FUN_0052cb94(param_1,*(undefined8 *)(*unaff_x19 + 0x40)), lVar2 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(unaff_x19 + 3) <= (uint)unaff_x22) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_x19[unaff_x22 + 4] = param_1;
		//     uVar1 = (uint)unaff_x22 + 1;
		//     uVar4 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//     if ((int)uVar4 <= (int)uVar1) break;
		//     unaff_x22 = (long)(int)uVar1;
		//     if (uVar4 <= uVar1) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar5 = *(long **)(unaff_x20 + unaff_x22 * 8 + 0x20);
		//     if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = (**(code **)(*plVar5 + 0x1a8))(plVar5,*(undefined8 *)(*plVar5 + 0x1b0));
		//   }
		//   return;
		// }
	}

	// RVA: 0xA13D24
	internal void <CommitUpdate>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass9_0$$<CommitUpdate>b__1 @ 0xA13D24
		// // internal void <CommitUpdate>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a13d24(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}
}
