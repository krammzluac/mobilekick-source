// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3810 | Namespace: (global) | Type: Rival
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class Rival
{
	// Fields
	public static DataTeam team; // 0x0
	public static DataSquad squad; // 0x8
	public static List<Player> players; // 0x10

	// Methods

	// RVA: 0x9FD14C
	public static void SetupTeam(DataTeam Team) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Rival$$SetupTeam @ 0x9FD14C
		// // void Rival__SetupTeam (DataTeam_o* Team, const MethodInfo* method);
		//
		// void FUN_009fd14c(undefined8 param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long unaff_x20;
		//   long *plVar8;
		//   ulong uVar9;
		//   long *plVar10;
		//   undefined8 unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_008f1c98(param_1,0);
		//   func_0x00a2d060();
		//   func_0x009fafa4();
		//   FUN_008f1c98(*(undefined8 *)PTR_DAT_014343b0,0);
		//   func_0x00a2d060();
		//   plVar8 = *(long **)(unaff_x20 + 0x18);
		//   if (plVar8 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = (**(code **)(*plVar8 + 0x288))(plVar8,*(undefined8 *)(*plVar8 + 0x290));
		//   func_0x00a30c88();
		//   plVar8 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_014207d8,iVar3);
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,iVar3);
		//   puVar2 = PTR_DAT_0142f7a8;
		//   if (0 < iVar3) {
		//     uVar9 = 0;
		//     do {
		//       plVar10 = *(long **)(unaff_x20 + 0x18);
		//       if (plVar10 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar10 = (long *)(**(code **)(*plVar10 + 0x2d8))
		//                                   (plVar10,uVar9 & 0xffffffff,*(undefined8 *)(*plVar10 + 0x2e0));
		//       if (plVar10 == (long *)0x0) {
		// code_r0x009fd360:
		//         FUN_0051ea2c(0);
		//         plVar10 = (long *)0x0;
		//       }
		//       else {
		//         lVar7 = *plVar10;
		//         bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//         if ((*(byte *)(lVar7 + 0x120) < bVar1) ||
		//            (*(long *)(*(long *)(lVar7 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar7 + 0x40));
		//           uVar5 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar5,0,0);
		//           func_0x005fd748(&stack0x00000008);
		//           goto code_r0x009fd360;
		//         }
		//       }
		//       lVar7 = plVar10[2];
		//       if (plVar8 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar6 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar8 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar8 + 3) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar8[uVar9 + 4] = lVar7;
		//       lVar7 = plVar10[3];
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar6 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar4[uVar9 + 4] = lVar7;
		//       uVar9 = uVar9 + 1;
		//     } while ((long)uVar9 < (long)iVar3);
		//   }
		//   uVar5 = *(undefined8 *)PTR_DAT_014523f0;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_008f1c98(uVar5,0);
		//   func_0x00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_014243f8,plVar8,uVar5,0);
		//   uVar5 = FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//   func_0x00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_0145ea10,plVar4,uVar5,0);
		//   func_0x00a30c88(unaff_x25,*(undefined8 *)PTR_DAT_0145f028,*(undefined4 *)(unaff_x20 + 0x40),0);
		//   return;
		// }
	}

	// RVA: 0x9FD2D4
	public static Player GetPlayer(int player_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Rival$$GetPlayer @ 0x9FD2D4
		// // Player_o* Rival__GetPlayer (int32_t player_id, const MethodInfo* method);
		//
		// void FUN_009fd2d4(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long lVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   ulong unaff_x23;
		//   long *plVar5;
		//   long unaff_x26;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     plVar5 = *(long **)(unaff_x20 + 0x18);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = (long *)(**(code **)(*plVar5 + 0x2d8))
		//                                (plVar5,unaff_x23 & 0xffffffff,*(undefined8 *)(*plVar5 + 0x2e0));
		//     if (plVar5 == (long *)0x0) {
		// code_r0x009fd360:
		//       FUN_0051ea2c(0);
		//       plVar5 = (long *)0x0;
		//     }
		//     else {
		//       lVar4 = *plVar5;
		//       bVar1 = *(byte *)(*unaff_x19 + 0x120);
		//       if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x19)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         goto code_r0x009fd360;
		//       }
		//     }
		//     lVar4 = plVar5[2];
		//     if (unaff_x22 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar4 != 0) && (lVar3 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x22 + 3) <= unaff_x23) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x22[unaff_x23 + 4] = lVar4;
		//     lVar4 = plVar5[3];
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar4 != 0) && (lVar3 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x21 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x21 + 3) <= unaff_x23) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x21[unaff_x23 + 4] = lVar4;
		//     unaff_x23 = unaff_x23 + 1;
		//     if (unaff_x26 <= (long)unaff_x23) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014523f0;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       func_0x00a2d060(in_stack_00000000,*(undefined8 *)PTR_DAT_014243f8);
		//       FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//       func_0x00a2d060(in_stack_00000000,*(undefined8 *)PTR_DAT_0145ea10);
		//       func_0x00a30c88(in_stack_00000000,*(undefined8 *)PTR_DAT_0145f028,
		//                       *(undefined4 *)(unaff_x20 + 0x40),0);
		//       return;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x9FD3B8
	public static List<Player> GetAcePlayers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Rival$$GetAcePlayers @ 0x9FD3B8
		// // System_Collections_Generic_List_Player__o* Rival__GetAcePlayers (const MethodInfo* method);
		//
		// void FUN_009fd3b8(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   ulong unaff_x23;
		//   long *plVar4;
		//   long *unaff_x24;
		//   long lVar5;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//     do {
		//       *(long *)(unaff_x28 + unaff_x23 * 8) = unaff_x25;
		//       lVar5 = unaff_x24[3];
		//       if (unaff_x21 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar5 != 0) &&
		//          (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x21 + 0x40)), lVar3 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x21 + 3) <= unaff_x23) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       *(long *)(unaff_x27 + unaff_x23 * 8) = lVar5;
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x26 <= (long)unaff_x23) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014523f0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         func_0x00a2d060(in_stack_00000000,*(undefined8 *)PTR_DAT_014243f8);
		//         FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//         func_0x00a2d060(in_stack_00000000,*(undefined8 *)PTR_DAT_0145ea10);
		//         func_0x00a30c88(in_stack_00000000,*(undefined8 *)PTR_DAT_0145f028,
		//                         *(undefined4 *)(unaff_x20 + 0x40),0);
		//         return;
		//       }
		//       plVar4 = *(long **)(unaff_x20 + 0x18);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       unaff_x24 = (long *)(**(code **)(*plVar4 + 0x2d8))
		//                                     (plVar4,unaff_x23 & 0xffffffff,*(undefined8 *)(*plVar4 + 0x2e0))
		//       ;
		//       if (unaff_x24 == (long *)0x0) {
		// code_r0x009fd360:
		//         FUN_0051ea2c(0);
		//         unaff_x24 = (long *)0x0;
		//       }
		//       else {
		//         lVar5 = *unaff_x24;
		//         bVar1 = *(byte *)(*unaff_x19 + 0x120);
		//         if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//            (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x19)) {
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar5 + 0x40));
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		//           func_0x005fd748(&stack0x00000008);
		//           goto code_r0x009fd360;
		//         }
		//       }
		//       unaff_x25 = unaff_x24[2];
		//       if (unaff_x22 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((unaff_x25 != 0) &&
		//          (lVar5 = FUN_0052cb94(unaff_x25,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//     } while (unaff_x23 < *(uint *)(unaff_x22 + 3));
		//   } while( true );
		// }
	}
}
