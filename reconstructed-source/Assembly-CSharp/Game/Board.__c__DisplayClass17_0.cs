// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3889 | Namespace: (global) | Type: Board.<>c__DisplayClass17_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Board.<>c__DisplayClass17_0
{
	// Fields
	public int score; // 0x10
	public string code; // 0x18
	public Action callback; // 0x20
	public Action<bool> <>9__1; // 0x28

	// Methods

	// RVA: 0x71F7A8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass17_0$$.ctor @ 0x71F7A8
		// // public void .ctor() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x7202AC
	internal void <PostScore>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass17_0$$<PostScore>b__0 @ 0x7202AC
		// // internal void <PostScore>b__0() { }
		//
		// void FUN_007202ac(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0x7203A4
	internal void <PostScore>b__1(bool success) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass17_0$$<PostScore>b__1 @ 0x7203A4
		// // internal void <PostScore>b__1(bool success) { }
		//
		// undefined8 FUN_007203a4(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   undefined8 uVar9;
		//   long unaff_x20;
		//   long unaff_x22;
		//   long *unaff_x23;
		//   undefined4 uStack000000000000002c;
		//
		//   plVar4 = (long *)FUN_005331c4(**(undefined8 **)(param_1 + 0xa88),5);
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x22 != 0) && (lVar5 = FUN_0052cb94(), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if ((int)plVar4[3] == 0) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[4] = unaff_x22;
		//   lVar5 = FUN_0071cfd8();
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 2) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[5] = lVar5;
		//   puVar1 = PTR_DAT_01452518;
		//   if ((*(long *)PTR_DAT_01452518 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_01452518,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 3) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[6] = *(long *)puVar1;
		//   uStack000000000000002c = *(undefined4 *)(unaff_x20 + 0x78);
		//   lVar5 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0142edc8,&stack0x0000002c);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 4) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[7] = lVar5;
		//   puVar1 = PTR_DAT_0144cde0;
		//   if ((*(long *)PTR_DAT_0144cde0 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0144cde0,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 5) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[8] = *(long *)puVar1;
		//   uVar6 = FUN_00bdc478(plVar4,0);
		//   lVar5 = *unaff_x23;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//     lVar5 = *unaff_x23;
		//   }
		//   *(int *)(*(long *)(lVar5 + 0xb8) + 0x10) = *(int *)(*(long *)(lVar5 + 0xb8) + 0x10) + 4;
		//   if (*(long *)(unaff_x20 + 0x48) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3ce98(&stack0x00000008,*(long *)(unaff_x20 + 0x48),*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar3 = PTR_DAT_01452950;
		//   puVar2 = PTR_DAT_01438828;
		//   puVar1 = PTR_DAT_01435388;
		//   while( true ) {
		//                     /* try { // try from 007205f0 to 0072060b has its CatchHandler @ 00720664 */
		//     uVar8 = FUN_00d03efc(&stack0x00000008,*(undefined8 *)puVar2);
		//     if ((uVar8 & 1) == 0) {
		//       FUN_00d03ef8(&stack0x00000008,*(undefined8 *)PTR_DAT_014231e8);
		//       uVar6 = FUN_00bd1804(uVar6);
		//       lVar5 = *unaff_x23;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//         lVar5 = *unaff_x23;
		//       }
		//       *(int *)(*(long *)(lVar5 + 0xb8) + 0x10) = *(int *)(*(long *)(lVar5 + 0xb8) + 0x10) + -4;
		//       return uVar6;
		//     }
		//     plVar4 = (long *)FUN_00d04030(&stack0x00000008,*(undefined8 *)puVar3);
		//     if (plVar4 == (long *)0x0) break;
		//     uVar9 = (**(code **)(*plVar4 + 0x158))(plVar4,*(undefined8 *)(*plVar4 + 0x160));
		//                     /* try { // try from 00720630 to 0072063f has its CatchHandler @ 0072065c */
		//     uVar6 = FUN_00bd1804(uVar6,uVar9,*(undefined8 *)puVar1,0);
		//   }
		//                     /* try { // try from 00720610 to 0072062b has its CatchHandler @ 00720660 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
