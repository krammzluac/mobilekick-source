// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4085 | Namespace: (global) | Type: AndroidSavedGameClient.<>c__DisplayClass10_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidSavedGameClient.<>c__DisplayClass10_0
{
	// Fields
	public Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback; // 0x10
	public AndroidSavedGameClient <>4__this; // 0x18

	// Methods

	// RVA: 0xA1249C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass10_0$$.ctor @ 0xA1249C
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a1249c(long *param_1)
		//
		// {
		//   ulong uVar1;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   if (param_1 != (long *)0x0) {
		//     (**(code **)(*param_1 + 0x268))(param_1,*(undefined8 *)PTR_DAT_01441050);
		//     if (unaff_x20 == 0) {
		//       in_stack_00000008 = 0xffffffffffffffff;
		//     }
		//     else {
		//       uVar1 = FUN_0093e8a4();
		//       if ((uVar1 & 1) == 0) {
		//         in_stack_00000008 = 0xffffffffffffffff;
		//       }
		//     }
		//     return in_stack_00000008;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA12708
	internal void <FetchAllSavedGames>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass10_0$$<FetchAllSavedGames>b__0 @ 0xA12708
		// // internal void <FetchAllSavedGames>b__0(AndroidJavaObject annotatedData) { }
		//
		// void thunk_FUN_004e15fc(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//                     /* catch() { ... } // from try @ 00a126fc with catch @ 00a12708 */
		//   FUN_004e15fc();
		// }
	}

	// RVA: 0xA12C14
	internal void <FetchAllSavedGames>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass10_0$$<FetchAllSavedGames>b__1 @ 0xA12C14
		// // internal void <FetchAllSavedGames>b__1(AndroidJavaObject exception) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a12e2c) */
		//
		// long * FUN_00a12c14(long param_1)
		//
		// {
		//   byte bVar1;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x20;
		//   long *plVar6;
		//   ulong unaff_x22;
		//   long *plVar7;
		//   long *unaff_x24;
		//   undefined1 auVar8 [16];
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//
		//   plVar6 = (long *)**(undefined8 **)(param_1 + 0xb8);
		//   if (plVar6 == (long *)0x0) {
		//                     /* try { // try from 00a12c20 to 00a12c43 has its CatchHandler @ 00a13004 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   plVar6 = (long *)(**(code **)(*plVar6 + 0x298))(plVar6);
		//   if (plVar6 == (long *)0x0) {
		//     if (unaff_x20 == 0) {
		//                     /* try { // try from 00a12ca0 to 00a12ca7 has its CatchHandler @ 00a12fb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     plVar6 = (long *)0x0;
		//     if ((*(long *)(unaff_x20 + 0x28) != 0) && ((unaff_x22 & 1) != 0)) {
		//                     /* try { // try from 00a12cbc to 00a12cc3 has its CatchHandler @ 00a12fc8 */
		//       uVar2 = FUN_00a13040();
		//       uVar2 = uVar2 ^ 0x80000000;
		//       if ((uVar2 - 2 < 5) || (uVar2 == 0)) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12cec to 00a12cf7 has its CatchHandler @ 00a12ff4 */
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_00a12818();
		//                     /* try { // try from 00a12d04 to 00a12d0f has its CatchHandler @ 00a12fc4 */
		//         plVar6 = (long *)FUN_0052c85c(*(undefined8 *)PTR_DAT_01426500);
		//         if (plVar6 == (long *)0x0) {
		//                     /* try { // try from 00a12d14 to 00a12d2f has its CatchHandler @ 00a12fec */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = (**(code **)(*plVar6 + 0x158))(plVar6,*(undefined8 *)(*plVar6 + 0x160));
		//                     /* try { // try from 00a12d30 to 00a12d73 has its CatchHandler @ 00a12ff8 */
		//         FUN_0052cdd0(plVar6);
		//         if (((*(byte *)(*(long *)PTR_DAT_0143da50 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143da50 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_0092c12c(uVar3,uVar4,0);
		//                     /* try { // try from 00a12d78 to 00a12d7f has its CatchHandler @ 00a12fc0 */
		//         auVar8 = thunk_FUN_0052cc84(*unaff_x24);
		//         plVar6 = auVar8._0_8_;
		//                     /* try { // try from 00a12d80 to 00a12d8f has its CatchHandler @ 00a12fbc */
		//         FUN_00a10318(plVar6,auVar8._8_8_,uVar3,0);
		//         plVar7 = *(long **)(*(long *)(*unaff_x24 + 0xb8) + 8);
		//         if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a12da0 to 00a12dc3 has its CatchHandler @ 00a12fe8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar7 + 0x2a8))(plVar7,uVar3,plVar6,*(undefined8 *)(*plVar7 + 0x2b0));
		//       }
		//       else {
		//         if (uVar2 != 1) {
		//                     /* try { // try from 00a12f60 to 00a12f67 has its CatchHandler @ 00a12ff4 */
		//           uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//                     /* try { // try from 00a12f74 to 00a12f9b has its CatchHandler @ 00a12f9c */
		//           FUN_007c13bc(uVar3,*(undefined8 *)PTR_DAT_0145ddd0,0);
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01454148);
		//         }
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12e78 to 00a12e83 has its CatchHandler @ 00a12ff4 */
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_00a1270c();
		//                     /* try { // try from 00a12e90 to 00a12e9b has its CatchHandler @ 00a12fa8 */
		//         plVar6 = (long *)FUN_0052c85c(*(undefined8 *)PTR_DAT_01426500);
		//         if (plVar6 == (long *)0x0) {
		//                     /* try { // try from 00a12ea0 to 00a12ebb has its CatchHandler @ 00a12fb0 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = (**(code **)(*plVar6 + 0x158))(plVar6,*(undefined8 *)(*plVar6 + 0x160));
		//                     /* try { // try from 00a12ebc to 00a12eff has its CatchHandler @ 00a12fb4 */
		//         FUN_0052cdd0(plVar6);
		//         if (((*(byte *)(*(long *)PTR_DAT_0143da50 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143da50 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_0092c12c(uVar3,uVar4,0);
		//                     /* try { // try from 00a12f04 to 00a12f0b has its CatchHandler @ 00a12fa4 */
		//         auVar8 = thunk_FUN_0052cc84(*unaff_x24);
		//         plVar6 = auVar8._0_8_;
		//                     /* try { // try from 00a12f0c to 00a12f1b has its CatchHandler @ 00a12fa0 */
		//         FUN_00a10318(plVar6,auVar8._8_8_,uVar3,0);
		//         plVar7 = *(long **)(*(long *)(*unaff_x24 + 0xb8) + 8);
		//         if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a12f2c to 00a12f4f has its CatchHandler @ 00a12fac */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar7 + 0x2a8))(plVar7,uVar3,plVar6,*(undefined8 *)(*plVar7 + 0x2b0));
		//       }
		//       lVar5 = *unaff_x24;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12dd8 to 00a12ddb has its CatchHandler @ 00a12ff4 */
		//         FUN_005013d0();
		//         lVar5 = *unaff_x24;
		//       }
		//       plVar7 = (long *)**(undefined8 **)(lVar5 + 0xb8);
		//       if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a12dec to 00a12e0f has its CatchHandler @ 00a12ff0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar7 + 0x2a8))(plVar7);
		//     }
		//   }
		//   else {
		//     lVar5 = *plVar6;
		//     bVar1 = *(byte *)(*unaff_x24 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x24)) {
		//                     /* try { // try from 00a12c78 to 00a12c7f has its CatchHandler @ 00a12ffc */
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar5 + 0x40));
		//                     /* try { // try from 00a12c84 to 00a12c87 has its CatchHandler @ 00a12fd0 */
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a12c88 to 00a12c93 has its CatchHandler @ 00a12fcc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   if (in_stack_00000000._4_1_ != '\0') {
		//     thunk_FUN_005529fc();
		//   }
		//   return plVar6;
		// }
	}
}
