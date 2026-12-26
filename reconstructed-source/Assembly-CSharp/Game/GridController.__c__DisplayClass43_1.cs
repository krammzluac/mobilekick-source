// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3900 | Namespace: (global) | Type: GridController.<>c__DisplayClass43_1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class GridController.<>c__DisplayClass43_1
{
	// Fields
	public float velFade; // 0x10
	public GridController.<>c__DisplayClass43_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x6EDCE4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridController.<>c__DisplayClass43_1$$.ctor @ 0x6EDCE4
		// // public void .ctor() { }
		//
		// void FUN_006edce4(void)
		//
		// {
		//   bool bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     plVar2 = (long *)FUN_00783a9c(unaff_x21);
		//     if (plVar2 != (long *)0x0) {
		//       if (*plVar2 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40));
		//                     /* try { // try from 006edd1c to 006edd1f has its CatchHandler @ 006edd6c */
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006edd20 to 006edd2b has its CatchHandler @ 006edd68 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//     }
		//     lVar4 = FUN_0053dd1c();
		//     bVar1 = unaff_x21 != lVar4;
		//     unaff_x21 = lVar4;
		//   } while (bVar1);
		//   return;
		// }
	}

	// RVA: 0x6EE368
	internal void <AddNewRow>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridController.<>c__DisplayClass43_1$$<AddNewRow>b__0 @ 0x6EE368
		// // internal void <AddNewRow>b__0(BitControl <p0>) { }
		//
		// void FUN_006ee368(undefined8 param_1)
		//
		// {
		//                     /* catch() { ... } // from try @ 006ee318 with catch @ 006ee368 */
		//                     /* try { // try from 006ee36c to 006ee373 has its CatchHandler @ 006ee37c */
		//   FUN_005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x6EE47C
	internal void <AddNewRow>b__1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridController.<>c__DisplayClass43_1$$<AddNewRow>b__1 @ 0x6EE47C
		// // internal void <AddNewRow>b__1(BitControl <p0>) { }
		//
		// void FUN_006ee47c(long param_1,undefined8 param_2)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((DAT_014c8b43 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014384d8);
		//     DAT_014c8b43 = 1;
		//   }
		//   puVar1 = PTR_DAT_01454358;
		//   lVar6 = *(long *)(param_1 + 0x2b0);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6,param_2,0);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//                     /* try { // try from 006ee4f8 to 006ee4fb has its CatchHandler @ 006ee548 */
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006ee4fc to 006ee507 has its CatchHandler @ 006ee544 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(param_1 + 0x2b0,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}
}
