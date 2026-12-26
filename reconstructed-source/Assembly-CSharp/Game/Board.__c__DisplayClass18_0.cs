// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3890 | Namespace: (global) | Type: Board.<>c__DisplayClass18_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Board.<>c__DisplayClass18_0
{
	// Fields
	public string code; // 0x10
	public Action callback; // 0x18
	public Action<bool> <>9__1; // 0x20

	// Methods

	// RVA: 0x71F874
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass18_0$$.ctor @ 0x71F874
		// // public void .ctor() { }
		//
		// void FUN_0071f874(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined *puVar3;
		//   uint uVar4;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined4 unaff_w21;
		//   ulong uVar5;
		//   undefined4 uVar6;
		//   float fVar7;
		//
		//   *(undefined4 *)(unaff_x19 + 0x88) = unaff_w21;
		//   *(undefined4 *)(unaff_x19 + 0x8c) = unaff_w20;
		//   puVar3 = PTR_DAT_01436900;
		//   uVar6 = *(undefined4 *)(unaff_x19 + 0x18);
		//   fVar7 = *(float *)(unaff_x19 + 0x78);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_00b9884c(uVar6,fVar7 + 0.0 + 0.0,0);
		//   fVar7 = *(float *)(unaff_x19 + 0x1c);
		//   *(int *)(unaff_x19 + 0x18) = (int)uVar5;
		//   if (fVar7 == 0.0) {
		//     iVar1 = *(int *)(unaff_x19 + 0x34);
		//     iVar2 = *(int *)(unaff_x19 + 0x68);
		//     if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_0071cd48(*(long *)(unaff_x19 + 0x40));
		//     uVar5 = (ulong)*(uint *)(unaff_x19 + 0x18);
		//     fVar7 = *(float *)(unaff_x19 + 0x7c) + 0.0 + 0.0;
		//     *(uint *)(unaff_x19 + 0x34) = iVar2 + iVar1 + (uVar4 & 1);
		//     *(float *)(unaff_x19 + 0x1c) = fVar7;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar6 = FUN_00b9884c(fVar7,uVar5,0);
		//   *(undefined4 *)(unaff_x19 + 0x1c) = uVar6;
		//   if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar7 = (float)FUN_00717990(*(long *)(unaff_x19 + 0x40));
		//   if (fVar7 != 0.0) {
		//     if (*(long *)(unaff_x19 + 0x40) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_00717990(*(long *)(unaff_x19 + 0x40));
		//     *(undefined4 *)(unaff_x19 + 0x18) = uVar6;
		//     *(undefined4 *)(unaff_x19 + 0x1c) = uVar6;
		//     *(undefined4 *)(unaff_x19 + 0x34) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x7203BC
	internal void <PostAchievement>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass18_0$$<PostAchievement>b__0 @ 0x7203BC
		// // internal void <PostAchievement>b__0() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x720464
	internal void <PostAchievement>b__1(bool success) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass18_0$$<PostAchievement>b__1 @ 0x720464
		// // internal void <PostAchievement>b__1(bool success) { }
		//
		// undefined8 FUN_00720464(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   undefined8 uVar9;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   undefined4 uStack000000000000002c;
		//
		//   if ((param_1 != 0) &&
		//      (lVar4 = FUN_0052cb94(param_1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar4 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 3) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x21[6] = *unaff_x22;
		//   uStack000000000000002c = *(undefined4 *)(unaff_x20 + 0x78);
		//   lVar4 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0142edc8,&stack0x0000002c);
		//   if ((lVar4 != 0) && (lVar6 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x21 + 0x40)), lVar6 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 4) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x21[7] = lVar4;
		//   puVar1 = PTR_DAT_0144cde0;
		//   if ((*(long *)PTR_DAT_0144cde0 != 0) &&
		//      (lVar4 = FUN_0052cb94(*(long *)PTR_DAT_0144cde0,*(undefined8 *)(*unaff_x21 + 0x40)), lVar4 == 0
		//      )) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 5) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x21[8] = *(long *)puVar1;
		//   uVar5 = FUN_00bdc478();
		//   lVar4 = *unaff_x23;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//     lVar4 = *unaff_x23;
		//   }
		//   *(int *)(*(long *)(lVar4 + 0xb8) + 0x10) = *(int *)(*(long *)(lVar4 + 0xb8) + 0x10) + 4;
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
		//     uVar7 = FUN_00d03efc(&stack0x00000008,*(undefined8 *)puVar2);
		//     if ((uVar7 & 1) == 0) {
		//       FUN_00d03ef8(&stack0x00000008,*(undefined8 *)PTR_DAT_014231e8);
		//       uVar5 = FUN_00bd1804(uVar5);
		//       lVar4 = *unaff_x23;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *unaff_x23;
		//       }
		//       *(int *)(*(long *)(lVar4 + 0xb8) + 0x10) = *(int *)(*(long *)(lVar4 + 0xb8) + 0x10) + -4;
		//       return uVar5;
		//     }
		//     plVar8 = (long *)FUN_00d04030(&stack0x00000008,*(undefined8 *)puVar3);
		//     if (plVar8 == (long *)0x0) break;
		//     uVar9 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//                     /* try { // try from 00720630 to 0072063f has its CatchHandler @ 0072065c */
		//     uVar5 = FUN_00bd1804(uVar5,uVar9,*(undefined8 *)puVar1,0);
		//   }
		//                     /* try { // try from 00720610 to 0072062b has its CatchHandler @ 00720660 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
