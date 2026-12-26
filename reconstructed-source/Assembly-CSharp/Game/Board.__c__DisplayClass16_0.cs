// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3888 | Namespace: (global) | Type: Board.<>c__DisplayClass16_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Board.<>c__DisplayClass16_0
{
	// Fields
	public string code; // 0x10

	// Methods

	// RVA: 0x71F6C4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass16_0$$.ctor @ 0x71F6C4
		// // public void .ctor() { }
		//
		// void FUN_0071f6c4(undefined4 param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   uint uVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined4 unaff_w21;
		//   ulong uVar9;
		//   undefined4 uVar10;
		//   float fVar11;
		//
		//   lVar8 = *(long *)PTR_DAT_01436900;
		//   if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar8);
		//   }
		//   iVar4 = FUN_00b98858(param_1,unaff_w21,0);
		//   if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644(*(long *)(unaff_x19 + 0x40));
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar7 = FUN_00ba3cc0(lVar8,0);
		//   iVar5 = FUN_00b98858(uVar7,unaff_w20,0);
		//   puVar3 = PTR_DAT_01436900;
		//   uVar10 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar11 = *(float *)(unaff_x19 + 0x78);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_00b9884c(uVar10,(float)iVar5 + (float)iVar4 + fVar11,0);
		//   fVar11 = *(float *)(unaff_x19 + 0x1c);
		//   *(int *)(unaff_x19 + 0x18) = (int)uVar9;
		//   if (fVar11 == 0.0) {
		//     iVar1 = *(int *)(unaff_x19 + 0x34);
		//     iVar2 = *(int *)(unaff_x19 + 0x68);
		//     if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071cd48(*(long *)(unaff_x19 + 0x40));
		//     uVar9 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//     fVar11 = (float)iVar5 + (float)iVar4 + *(float *)(unaff_x19 + 0x7c);
		//     *(uint *)(unaff_x19 + 0x34) = iVar2 + iVar1 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x1c) = fVar11;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_00b9884c(fVar11,uVar9,0);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar10;
		//   if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar11 = (float)FUN_00717990(*(long *)(unaff_x19 + 0x40));
		//   if (fVar11 != 0.0) {
		//     if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990(*(long *)(unaff_x19 + 0x40));
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar10;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar10;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x720218
	internal void <ShowLeaderboard>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass16_0$$<ShowLeaderboard>b__0 @ 0x720218
		// // internal void <ShowLeaderboard>b__0() { }
		//
		// void thunk_FUN_00720278(undefined8 param_1,int param_2)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//
		//                     /* catch() { ... } // from try @ 0071ffd4 with catch @ 00720218 */
		//   if (param_2 != 1) {
		//                     /* WARNING: Subroutine does not return */
		//     _Unwind_Resume();
		//   }
		//   plVar1 = (long *)__cxa_begin_catch();
		//   lVar2 = *plVar1;
		//   __cxa_end_catch();
		//   FUN_00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar2 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(lVar2,0,0);
		//   }
		//   return;
		// }
	}
}
