// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3847 | Namespace: (global) | Type: Game.<>c__DisplayClass70_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Game.<>c__DisplayClass70_0
{
	// Fields
	public Renderer point; // 0x10
	public float showTime; // 0x18

	// Methods

	// RVA: 0x72BD70
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game.<>c__DisplayClass70_0$$.ctor @ 0x72BD70
		// // public void .ctor() { }
		//
		// void FUN_0072bd70(void)
		//
		// {
		//   FUN_00728e74();
		//   return;
		// }
	}

	// RVA: 0x72EAD8
	internal void <ShowPoint>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game.<>c__DisplayClass70_0$$<ShowPoint>b__0 @ 0x72EAD8
		// // internal void <ShowPoint>b__0(BitControl <p0>) { }
		//
		// long FUN_0072ead8(undefined8 *param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long lVar5;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_005331c4(*param_1,2);
		//   if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar5 = *(long *)(unaff_x23 + 0x20);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)plVar1[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar1[4] = lVar5;
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar5 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar1 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar1[5] = lVar5;
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(int *)(lVar5 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(lVar5 + 0x20) = unaff_x20;
		//   plVar1 = (long *)FUN_007ca114(uVar2,lVar5,0);
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar1 == (long *)0x0) {
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052cb94(plVar1,lVar5);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar5);
		//                     /* try { // try from 0072ecb8 to 0072ecbb has its CatchHandler @ 0072f330 */
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0072ecbc to 0072ecc7 has its CatchHandler @ 0072f32c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x72EB80
	internal void <ShowPoint>b__1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game.<>c__DisplayClass70_0$$<ShowPoint>b__1 @ 0x72EB80
		// // internal void <ShowPoint>b__1(BitControl <p0>) { }
		//
		// long FUN_0072eb80(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long lVar5;
		//   undefined8 in_stack_00000008;
		//
		//   lVar5 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar5 != 0) && (lVar1 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar1 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[5] = lVar5;
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(int *)(lVar5 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(lVar5 + 0x20) = unaff_x20;
		//   plVar3 = (long *)FUN_007ca114(uVar2,lVar5,0);
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar5);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//                     /* try { // try from 0072ecb8 to 0072ecbb has its CatchHandler @ 0072f330 */
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0072ecbc to 0072ecc7 has its CatchHandler @ 0072f32c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}
}
