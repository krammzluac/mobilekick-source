// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4087 | Namespace: (global) | Type: AndroidSavedGameClient.<>c__DisplayClass13_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidSavedGameClient.<>c__DisplayClass13_0
{
	// Fields
	public ConflictCallback conflictCallback; // 0x10

	// Methods

	// RVA: 0xA12688
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass13_0$$.ctor @ 0xA12688
		// // public void .ctor() { }
		//
		// void FUN_00a12688(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   uint *puVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//
		//                     /* try { // try from 00a12688 to 00a1268b has its CatchHandler @ 00a12694 */
		//   __cxa_end_catch();
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar2 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar4 = (uint *)(*(long *)(lVar2 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar4 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar1 = (undefined8 *)(lVar2 + (ulong)*puVar4 * 0x10 + 0x128);
		//           goto LAB_00a12628;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar4 = puVar4 + 4;
		//       } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//     }
		//     puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a12628:
		//     (*(code *)*puVar1)();
		//   }
		//   if (unaff_x20 == 0) {
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA12E78
	internal void <ToOnGameThread>b__0(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass13_0$$<ToOnGameThread>b__0 @ 0xA12E78
		// // internal void <ToOnGameThread>b__0(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a12e2c) */
		//
		// undefined8 FUN_00a12e78(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long *unaff_x24;
		//   undefined1 auVar5 [16];
		//   undefined8 in_stack_00000000;
		//
		//                     /* try { // try from 00a12e78 to 00a12e83 has its CatchHandler @ 00a12ff4 */
		//   FUN_005013d0();
		//   uVar2 = FUN_00a1270c();
		//                     /* try { // try from 00a12e90 to 00a12e9b has its CatchHandler @ 00a12fa8 */
		//   plVar3 = (long *)FUN_0052c85c(*(undefined8 *)PTR_DAT_01426500);
		//   if (plVar3 == (long *)0x0) {
		//                     /* try { // try from 00a12ea0 to 00a12ebb has its CatchHandler @ 00a12fb0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = (**(code **)(*plVar3 + 0x158))(plVar3,*(undefined8 *)(*plVar3 + 0x160));
		//                     /* try { // try from 00a12ebc to 00a12eff has its CatchHandler @ 00a12fb4 */
		//   FUN_0052cdd0(plVar3);
		//   if (((*(byte *)(*(long *)PTR_DAT_0143da50 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143da50 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_0092c12c(uVar2,uVar4,0);
		//                     /* try { // try from 00a12f04 to 00a12f0b has its CatchHandler @ 00a12fa4 */
		//   auVar5 = thunk_FUN_0052cc84(*unaff_x24);
		//   uVar4 = auVar5._0_8_;
		//                     /* try { // try from 00a12f0c to 00a12f1b has its CatchHandler @ 00a12fa0 */
		//   FUN_00a10318(uVar4,auVar5._8_8_,uVar2,0);
		//   plVar3 = *(long **)(*(long *)(*unaff_x24 + 0xb8) + 8);
		//   if (plVar3 != (long *)0x0) {
		//     (**(code **)(*plVar3 + 0x2a8))(plVar3,uVar2,uVar4,*(undefined8 *)(*plVar3 + 0x2b0));
		//     lVar1 = *unaff_x24;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar1 = *unaff_x24;
		//     }
		//     plVar3 = (long *)**(undefined8 **)(lVar1 + 0xb8);
		//     if (plVar3 != (long *)0x0) {
		//       (**(code **)(*plVar3 + 0x2a8))(plVar3);
		//       if (in_stack_00000000._4_1_ != '\0') {
		//         thunk_FUN_005529fc();
		//       }
		//       return uVar4;
		//     }
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a12f2c to 00a12f4f has its CatchHandler @ 00a12fac */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
