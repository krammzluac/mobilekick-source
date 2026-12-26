// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4019 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass50_1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass50_1
{
	// Fields
	public UIStatus status; // 0x10
	public AndroidClient.<>c__DisplayClass50_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x74F680
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass50_1$$.ctor @ 0x74F680
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x0074f754) */
		//
		// undefined8 FUN_0074f680(void)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   uint *puVar7;
		//   long *unaff_x19;
		//   long *unaff_x22;
		//   ulong unaff_x23;
		//   ulong unaff_x24;
		//   long unaff_x27;
		//   undefined8 *unaff_x28;
		//
		//   for (; unaff_x23 != unaff_x24; unaff_x24 = unaff_x24 + 1) {
		//     uVar3 = FUN_00c20b4c();
		//     uVar6 = FUN_0093f26c(uVar3,0,0);
		//     lVar5 = 0;
		//     if ((uVar6 & 1) != 0) {
		//       lVar5 = thunk_FUN_0052cc84(*unaff_x28);
		//       FUN_00c21554(lVar5,uVar3,0);
		//     }
		//     if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar5 != 0) && (lVar1 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar1 == 0)
		//        ) {
		//       uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) <= unaff_x24) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     *(long *)(unaff_x27 + unaff_x24 * 8) = lVar5;
		//   }
		//   FUN_00c1aed4();
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   plVar2 = (long *)(**(code **)(*unaff_x19 + 0x178))();
		//   if (plVar2 == (long *)0x0) {
		//     uVar3 = 0;
		//   }
		//   else {
		//                     /* try { // try from 0074f6c4 to 0074f6cf has its CatchHandler @ 0074f788 */
		//     uVar3 = FUN_00c211ac(plVar2,0);
		//                     /* try { // try from 0074f6d0 to 0074f6db has its CatchHandler @ 0074f784 */
		//     uVar3 = FUN_00c1a864(uVar3,0);
		//     lVar5 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//       uVar6 = 0;
		//       puVar7 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar7 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar4 = (undefined8 *)(lVar5 + (ulong)*puVar7 * 0x10 + 0x128);
		//           goto LAB_0074f744;
		//         }
		//         uVar6 = uVar6 + 1;
		//         puVar7 = puVar7 + 4;
		//       } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//     }
		//     puVar4 = (undefined8 *)FUN_004ebb78(plVar2,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_0074f744:
		//     (*(code *)*puVar4)(plVar2,puVar4[1]);
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x74F688
	internal void <GetUiSignOutCallbackOnGameThread>b__1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass50_1$$<GetUiSignOutCallbackOnGameThread>b__1 @ 0x74F688
		// // internal void <GetUiSignOutCallbackOnGameThread>b__1() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x0074f754) */
		//
		// undefined8 FUN_0074f688(void)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   uint *puVar6;
		//   long *unaff_x19;
		//
		//   FUN_00c1aed4();
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   plVar1 = (long *)(**(code **)(*unaff_x19 + 0x178))();
		//   if (plVar1 == (long *)0x0) {
		//     uVar2 = 0;
		//   }
		//   else {
		//                     /* try { // try from 0074f6c4 to 0074f6cf has its CatchHandler @ 0074f788 */
		//     uVar2 = FUN_00c211ac(plVar1,0);
		//                     /* try { // try from 0074f6d0 to 0074f6db has its CatchHandler @ 0074f784 */
		//     uVar2 = FUN_00c1a864(uVar2,0);
		//     lVar4 = *plVar1;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//           goto LAB_0074f744;
		//         }
		//         uVar5 = uVar5 + 1;
		//         puVar6 = puVar6 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar1,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_0074f744:
		//     (*(code *)*puVar3)(plVar1,puVar3[1]);
		//   }
		//   return uVar2;
		// }
	}
}
