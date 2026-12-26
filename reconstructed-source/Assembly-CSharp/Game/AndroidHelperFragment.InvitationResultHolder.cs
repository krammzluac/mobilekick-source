// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4031 | Namespace: (global) | Type: AndroidHelperFragment.InvitationResultHolder
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class AndroidHelperFragment.InvitationResultHolder
{
	// Fields
	public int MinAutomatchingPlayers; // 0x10
	public int MaxAutomatchingPlayers; // 0x14
	public List<string> PlayerIdsToInvite; // 0x18

	// Methods

	// RVA: 0x752F2C
	public void .ctor(int MinAutomatchingPlayers, int MaxAutomatchingPlayers, List<string> PlayerIdsToInvite) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.InvitationResultHolder$$.ctor @ 0x752F2C
		// // public void .ctor(int MinAutomatchingPlayers, int MaxAutomatchingPlayers, List<string> PlayerIdsToInvite) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007533d8) */
		//
		// undefined8 FUN_00752f2c(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   undefined8 *puVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   uint *puVar9;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   undefined8 uVar10;
		//   long *unaff_x24;
		//   long *unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//   puVar6 = (undefined8 *)PTR_DAT_014293e0;
		//   if ((uVar4 & 1) == 0) {
		//     uVar10 = *(undefined8 *)PTR_DAT_014422b0;
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//     if ((uVar4 & 1) == 0) {
		//       uVar10 = *(undefined8 *)PTR_DAT_01430cb8;
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar10 = FUN_008f1c98(uVar10,0);
		//       lVar8 = *unaff_x25;
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       uVar4 = FUN_00c234a8(uVar10);
		//       if ((uVar4 & 1) == 0) {
		//         uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,6);
		//         FUN_004e25e0(uVar10,0);
		//         puVar2 = PTR_DAT_0142a658;
		//         FUN_004e26cc(uVar10,*(undefined8 *)PTR_DAT_0142a658);
		//         FUN_004e2a50(uVar10,0,*(undefined8 *)puVar2);
		//         FUN_004e25e0(uVar10,0);
		//         FUN_004e26cc(uVar10);
		//         FUN_004e2a50(uVar10,1);
		//         FUN_004e25e0(uVar10,0);
		//         puVar2 = PTR_DAT_0145c298;
		//         FUN_004e26cc(uVar10,*(undefined8 *)PTR_DAT_0145c298);
		//         FUN_004e2a50(uVar10,2,*(undefined8 *)puVar2);
		//         FUN_004e25e0(uVar10,0);
		//         FUN_004e26cc(uVar10);
		//         FUN_004e2a50(uVar10,3);
		//         FUN_004e25e0(uVar10,0);
		//         puVar2 = PTR_DAT_01438298;
		//         FUN_004e26cc(uVar10,*(undefined8 *)PTR_DAT_01438298);
		//         FUN_004e2a50(uVar10,4,*(undefined8 *)puVar2);
		//         puVar6 = (undefined8 *)PTR_DAT_0145f208;
		//         if (unaff_x19 != unaff_x20) {
		//           puVar6 = (undefined8 *)PTR_DAT_014212d0;
		//         }
		//         uVar7 = *puVar6;
		//         FUN_004e25e0(uVar10,0);
		//         FUN_004e26cc(uVar10,uVar7);
		//         FUN_004e2a50(uVar10,5,uVar7);
		//         uVar10 = FUN_00bdc478(uVar10,0);
		//         uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//         FUN_007c13bc(uVar7,uVar10,0);
		//       }
		//       else {
		//         if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         iVar3 = (**(code **)(*unaff_x19 + 0x2e8))();
		//         if (iVar3 == 1) {
		//           plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450040);
		//           FUN_00c5814c(plVar5,0);
		//           if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00c57bd0(plVar5,0x5b,0);
		//           (**(code **)(*unaff_x19 + 0x768))();
		//           uVar10 = FUN_00752c2c();
		//           if (plVar5 != (long *)0x0) {
		//             FUN_00c5667c(plVar5,uVar10,0);
		//             uVar10 = (**(code **)(*plVar5 + 0x158))(plVar5,*(undefined8 *)(*plVar5 + 0x160));
		//             return uVar10;
		//           }
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//         FUN_007c13bc(uVar7,*(undefined8 *)PTR_DAT_01423cb8,0);
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014292d0);
		//     }
		//     puVar6 = (undefined8 *)PTR_DAT_014586b0;
		//     if (unaff_x19 != unaff_x20) {
		//       lVar8 = *unaff_x20;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0144d0c8 + 0x120);
		//       if ((*(byte *)(lVar8 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar8 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0144d0c8)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar8 + 0x40));
		//                     /* try { // try from 00753044 to 00753047 has its CatchHandler @ 00753710 */
		//         uVar10 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00753048 to 00753053 has its CatchHandler @ 0075370c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//       plVar5 = (long *)FUN_00ccb9f4();
		//                     /* try { // try from 007530b0 to 007530bf has its CatchHandler @ 0075372c */
		//       uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//       if (plVar5 == (long *)0x0) {
		//                     /* try { // try from 007530c4 to 007530f3 has its CatchHandler @ 00753730 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = FUN_00ccb9f4(plVar5,*(undefined8 *)PTR_DAT_0145a5d8,uVar10,
		//                             *(undefined8 *)PTR_DAT_01422648);
		//                     /* try { // try from 0075310c to 00753117 has its CatchHandler @ 00753728 */
		//       uVar10 = FUN_00bd1804(*(undefined8 *)PTR_DAT_01458ce0,uVar10,*(undefined8 *)PTR_DAT_014430b8,0
		//                            );
		//       if (plVar5 == (long *)0x0) {
		//         return uVar10;
		//       }
		//       lVar8 = *plVar5;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         puVar9 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(puVar9 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//             puVar6 = (undefined8 *)(lVar8 + (ulong)*puVar9 * 0x10 + 0x128);
		//             goto LAB_007533c8;
		//           }
		//           uVar4 = uVar4 + 1;
		//           puVar9 = puVar9 + 4;
		//         } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar6 = (undefined8 *)FUN_004ebb78(plVar5,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_007533c8:
		//       (*(code *)*puVar6)(plVar5,puVar6[1]);
		//       return uVar10;
		//     }
		//   }
		//   return *puVar6;
		// }
	}
}
