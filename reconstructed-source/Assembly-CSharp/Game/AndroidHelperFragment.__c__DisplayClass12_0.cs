// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4037 | Namespace: (global) | Type: AndroidHelperFragment.<>c__DisplayClass12_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidHelperFragment.<>c__DisplayClass12_0
{
	// Fields
	public Action<AndroidHelperFragment.WaitingRoomUIStatus, AndroidJavaObject> cb; // 0x10

	// Methods

	// RVA: 0x752434
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass12_0$$.ctor @ 0x752434
		// // public void .ctor() { }
		//
		// void FUN_00752434(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   uint uVar2;
		//
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00c57bd0();
		//   uVar2 = 0;
		//   while( true ) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(unaff_x20 + 0x18) <= (int)uVar2) {
		//       if (unaff_x19 != (long *)0x0) {
		//         FUN_00c5667c();
		//                     /* WARNING: Could not recover jumptable at 0x0075251c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//         (**(code **)(*unaff_x19 + 0x158))();
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     FUN_00752c2c(*(undefined8 *)(unaff_x20 + (long)(int)uVar2 * 8 + 0x20));
		//     if (unaff_x19 == (long *)0x0) break;
		//     FUN_00c5667c();
		//     uVar2 = uVar2 + 1;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x753008
	internal void <ShowWaitingRoomUI>b__0(AndroidJavaObject result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass12_0$$<ShowWaitingRoomUI>b__0 @ 0x753008
		// // internal void <ShowWaitingRoomUI>b__0(AndroidJavaObject result) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007533f0) */
		// /* WARNING: Removing unreachable block (ram,0x00753408) */
		// /* WARNING: Removing unreachable block (ram,0x00753410) */
		// /* WARNING: Removing unreachable block (ram,0x00753414) */
		// /* WARNING: Removing unreachable block (ram,0x00753430) */
		// /* WARNING: Removing unreachable block (ram,0x00753438) */
		// /* WARNING: Removing unreachable block (ram,0x00753440) */
		// /* WARNING: Removing unreachable block (ram,0x0075354c) */
		// /* WARNING: Removing unreachable block (ram,0x0075365c) */
		// /* WARNING: Removing unreachable block (ram,0x00753454) */
		// /* WARNING: Removing unreachable block (ram,0x00753458) */
		// /* WARNING: Removing unreachable block (ram,0x00753460) */
		// /* WARNING: Removing unreachable block (ram,0x0075347c) */
		// /* WARNING: Removing unreachable block (ram,0x0075349c) */
		// /* WARNING: Removing unreachable block (ram,0x007534a4) */
		// /* WARNING: Removing unreachable block (ram,0x007534e8) */
		// /* WARNING: Removing unreachable block (ram,0x007534d4) */
		// /* WARNING: Removing unreachable block (ram,0x007536c8) */
		// /* WARNING: Removing unreachable block (ram,0x007536fc) */
		// /* WARNING: Removing unreachable block (ram,0x007533d8) */
		//
		// undefined8 FUN_00753008(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   long *in_x9;
		//   ulong uVar6;
		//   uint *puVar7;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   lVar5 = *unaff_x20;
		//   bVar1 = *(byte *)(*in_x9 + 0x120);
		//   if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *in_x9)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar5 + 0x40));
		//                     /* try { // try from 00753044 to 00753047 has its CatchHandler @ 00753710 */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00753048 to 00753053 has its CatchHandler @ 0075370c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//   plVar3 = (long *)FUN_00ccb9f4();
		//                     /* try { // try from 007530b0 to 007530bf has its CatchHandler @ 0075372c */
		//   uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//   if (plVar3 == (long *)0x0) {
		//                     /* try { // try from 007530c4 to 007530f3 has its CatchHandler @ 00753730 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00ccb9f4(plVar3,*(undefined8 *)PTR_DAT_0145a5d8,uVar2,*(undefined8 *)PTR_DAT_01422648)
		//   ;
		//                     /* try { // try from 0075310c to 00753117 has its CatchHandler @ 00753728 */
		//   uVar2 = FUN_00bd1804(*(undefined8 *)PTR_DAT_01458ce0,uVar2,*(undefined8 *)PTR_DAT_014430b8,0);
		//   if (plVar3 != (long *)0x0) {
		//     lVar5 = *plVar3;
		//     if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//       uVar6 = 0;
		//       puVar7 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar7 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar4 = (undefined8 *)(lVar5 + (ulong)*puVar7 * 0x10 + 0x128);
		//           goto LAB_007533c8;
		//         }
		//         uVar6 = uVar6 + 1;
		//         puVar7 = puVar7 + 4;
		//       } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//     }
		//     puVar4 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_007533c8:
		//     (*(code *)*puVar4)(plVar3,puVar4[1]);
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x753100
	internal void <ShowWaitingRoomUI>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass12_0$$<ShowWaitingRoomUI>b__1 @ 0x753100
		// // internal void <ShowWaitingRoomUI>b__1(AndroidJavaObject exception) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007533f0) */
		// /* WARNING: Removing unreachable block (ram,0x00753408) */
		// /* WARNING: Removing unreachable block (ram,0x00753410) */
		// /* WARNING: Removing unreachable block (ram,0x00753414) */
		// /* WARNING: Removing unreachable block (ram,0x00753430) */
		// /* WARNING: Removing unreachable block (ram,0x00753438) */
		// /* WARNING: Removing unreachable block (ram,0x00753440) */
		// /* WARNING: Removing unreachable block (ram,0x0075354c) */
		// /* WARNING: Removing unreachable block (ram,0x0075365c) */
		// /* WARNING: Removing unreachable block (ram,0x00753454) */
		// /* WARNING: Removing unreachable block (ram,0x00753458) */
		// /* WARNING: Removing unreachable block (ram,0x00753460) */
		// /* WARNING: Removing unreachable block (ram,0x0075347c) */
		// /* WARNING: Removing unreachable block (ram,0x0075349c) */
		// /* WARNING: Removing unreachable block (ram,0x007534a4) */
		// /* WARNING: Removing unreachable block (ram,0x007534e8) */
		// /* WARNING: Removing unreachable block (ram,0x007534d4) */
		// /* WARNING: Removing unreachable block (ram,0x007536c8) */
		// /* WARNING: Removing unreachable block (ram,0x007536fc) */
		// /* WARNING: Removing unreachable block (ram,0x007533d8) */
		//
		// undefined8 FUN_00753100(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   long in_x9;
		//   ulong uVar4;
		//   uint *puVar5;
		//   long *unaff_x21;
		//
		//                     /* try { // try from 0075310c to 00753117 has its CatchHandler @ 00753728 */
		//   uVar1 = FUN_00bd1804(*param_1,param_3,**(undefined8 **)(in_x9 + 0xb8),0);
		//   if (unaff_x21 != (long *)0x0) {
		//     lVar3 = *unaff_x21;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto LAB_007533c8;
		//         }
		//         uVar4 = uVar4 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_007533c8:
		//     (*(code *)*puVar2)();
		//   }
		//   return uVar1;
		// }
	}
}
