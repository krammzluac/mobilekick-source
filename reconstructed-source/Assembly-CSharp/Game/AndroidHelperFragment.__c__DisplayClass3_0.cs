// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4032 | Namespace: (global) | Type: AndroidHelperFragment.<>c__DisplayClass3_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidHelperFragment.<>c__DisplayClass3_0
{
	// Fields
	public Action<UIStatus> cb; // 0x10

	// Methods

	// RVA: 0x7514E8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass3_0$$.ctor @ 0x7514E8
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007517d0) */
		//
		// undefined8 FUN_007514e8(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   uint *puVar5;
		//   long *unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//                     /* try { // try from 007514f8 to 007514ff has its CatchHandler @ 00751854 */
		//   in_stack_00000008 = FUN_00ccb9a4();
		//                     /* try { // try from 00751510 to 0075151f has its CatchHandler @ 00751850 */
		//   uVar1 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145da50,&stack0x00000008);
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar3 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto LAB_007517c0;
		//         }
		//         uVar4 = uVar4 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_007517c0:
		//     (*(code *)*puVar2)();
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x75367C
	internal void <ShowAchievementsUI>b__0(int uiCode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass3_0$$<ShowAchievementsUI>b__0 @ 0x75367C
		// // internal void <ShowAchievementsUI>b__0(int uiCode) { }
		//
		// void FUN_0075367c(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   FUN_004e2a50();
		//   uVar1 = FUN_00bdc478();
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//   FUN_007c13bc(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_014292d0);
		// }
	}

	// RVA: 0x753758
	internal void <ShowAchievementsUI>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass3_0$$<ShowAchievementsUI>b__1 @ 0x753758
		// // internal void <ShowAchievementsUI>b__1(AndroidJavaObject exception) { }
		//
		// undefined8 thunk_FUN_007533d4(void)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   undefined8 uVar8;
		//   undefined8 unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long *unaff_x25;
		//   int unaff_w26;
		//
		//   if (unaff_x23 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c();
		//   }
		//   if (unaff_w26 != -1) {
		//     return unaff_x22;
		//   }
		//   uVar8 = *(undefined8 *)PTR_DAT_01430cb8;
		//   if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = FUN_008f1c98(uVar8,0);
		//   lVar7 = *unaff_x25;
		//   if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar7);
		//   }
		//   uVar4 = FUN_00c234a8(uVar8);
		//   if ((uVar4 & 1) == 0) {
		//     uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,6);
		//     FUN_004e25e0(uVar8,0);
		//     puVar2 = PTR_DAT_0142a658;
		//     FUN_004e26cc(uVar8,*(undefined8 *)PTR_DAT_0142a658);
		//     FUN_004e2a50(uVar8,0,*(undefined8 *)puVar2);
		//     FUN_004e25e0(uVar8,0);
		//     FUN_004e26cc(uVar8);
		//     FUN_004e2a50(uVar8,1);
		//     FUN_004e25e0(uVar8,0);
		//     puVar2 = PTR_DAT_0145c298;
		//     FUN_004e26cc(uVar8,*(undefined8 *)PTR_DAT_0145c298);
		//     FUN_004e2a50(uVar8,2,*(undefined8 *)puVar2);
		//     FUN_004e25e0(uVar8,0);
		//     FUN_004e26cc(uVar8);
		//     FUN_004e2a50(uVar8,3);
		//     FUN_004e25e0(uVar8,0);
		//     puVar2 = PTR_DAT_01438298;
		//     FUN_004e26cc(uVar8,*(undefined8 *)PTR_DAT_01438298);
		//     FUN_004e2a50(uVar8,4,*(undefined8 *)puVar2);
		//     puVar1 = (undefined8 *)PTR_DAT_0145f208;
		//     if (unaff_x19 != unaff_x20) {
		//       puVar1 = (undefined8 *)PTR_DAT_014212d0;
		//     }
		//     uVar6 = *puVar1;
		//     FUN_004e25e0(uVar8,0);
		//     FUN_004e26cc(uVar8,uVar6);
		//     FUN_004e2a50(uVar8,5,uVar6);
		//     uVar8 = FUN_00bdc478(uVar8,0);
		//     uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//     FUN_007c13bc(uVar6,uVar8,0);
		//   }
		//   else {
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = (**(code **)(*unaff_x19 + 0x2e8))();
		//     if (iVar3 == 1) {
		//       plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450040);
		//       FUN_00c5814c(plVar5,0);
		//       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00c57bd0(plVar5,0x5b,0);
		//       (**(code **)(*unaff_x19 + 0x768))();
		//       uVar8 = FUN_00752c2c();
		//       if (plVar5 != (long *)0x0) {
		//         FUN_00c5667c(plVar5,uVar8,0);
		//         uVar8 = (**(code **)(*plVar5 + 0x158))(plVar5,*(undefined8 *)(*plVar5 + 0x160));
		//         return uVar8;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//     FUN_007c13bc(uVar6,*(undefined8 *)PTR_DAT_01423cb8,0);
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_014292d0);
		// }
	}
}
