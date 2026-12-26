// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4018 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass50_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass50_0
{
	// Fields
	public AndroidClient <>4__this; // 0x10
	public Action<UIStatus> callback; // 0x18

	// Methods

	// RVA: 0x747F28
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass50_0$$.ctor @ 0x747F28
		// // public void .ctor() { }
		//
		// long FUN_00747f28(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_007cda44();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94();
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x74F540
	internal void <GetUiSignOutCallbackOnGameThread>b__0(UIStatus status) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass50_0$$<GetUiSignOutCallbackOnGameThread>b__0 @ 0x74F540
		// // internal void <GetUiSignOutCallbackOnGameThread>b__0(UIStatus status) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x0074f754) */
		//
		// undefined8 FUN_0074f540(long *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 *puVar7;
		//   uint *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//
		//   if ((DAT_014c9169 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01451660);
		//     DAT_014c9169 = 1;
		//   }
		//   uVar2 = FUN_0093f26c(param_3,0,0);
		//   if ((uVar2 & 1) == 0) {
		//     uVar2 = 0;
		//   }
		//   else {
		//     uVar2 = FUN_00c20bac(param_3,0);
		//     uVar2 = uVar2 & 0xffffffff;
		//   }
		//   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01452808,uVar2);
		//   puVar1 = PTR_DAT_0144d0c8;
		//   if (0 < (int)uVar2) {
		//     uVar9 = 0;
		//     do {
		//       uVar4 = FUN_00c20b4c(param_3,uVar9 & 0xffffffff,0);
		//       uVar5 = FUN_0093f26c(uVar4,0,0);
		//       lVar10 = 0;
		//       if ((uVar5 & 1) != 0) {
		//         lVar10 = thunk_FUN_0052cc84(*(undefined8 *)puVar1);
		//         FUN_00c21554(lVar10,uVar4,0);
		//       }
		//       if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar10 != 0) &&
		//          (lVar6 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0)) {
		//         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) <= uVar9) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       plVar3[uVar9 + 4] = lVar10;
		//       uVar9 = uVar9 + 1;
		//     } while (uVar2 != uVar9);
		//   }
		//   uVar4 = FUN_00c1aed4(param_2,0);
		//   if (param_1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   plVar3 = (long *)(**(code **)(*param_1 + 0x178))
		//                              (param_1,uVar4,plVar3,*(undefined8 *)(*param_1 + 0x180));
		//   if (plVar3 == (long *)0x0) {
		//     uVar4 = 0;
		//   }
		//   else {
		//                     /* try { // try from 0074f6c4 to 0074f6cf has its CatchHandler @ 0074f788 */
		//     uVar4 = FUN_00c211ac(plVar3,0);
		//                     /* try { // try from 0074f6d0 to 0074f6db has its CatchHandler @ 0074f784 */
		//     uVar4 = FUN_00c1a864(uVar4,0);
		//     lVar10 = *plVar3;
		//     if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//       uVar2 = 0;
		//       puVar8 = (uint *)(*(long *)(lVar10 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar8 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar7 = (undefined8 *)(lVar10 + (ulong)*puVar8 * 0x10 + 0x128);
		//           goto LAB_0074f744;
		//         }
		//         uVar2 = uVar2 + 1;
		//         puVar8 = puVar8 + 4;
		//       } while (uVar2 < *(ushort *)(lVar10 + 0x11e));
		//     }
		//     puVar7 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_0074f744:
		//     (*(code *)*puVar7)(plVar3,puVar7[1]);
		//   }
		//   return uVar4;
		// }
	}
}
