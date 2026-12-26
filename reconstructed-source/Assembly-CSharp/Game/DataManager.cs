// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3768 | Namespace: (global) | Type: DataManager
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class DataManager
{
	// Methods

	// RVA: 0x724A80
	public static DataOrg CreateOrg(int org_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateOrg @ 0x724A80
		// // DataOrg_o* DataManager__CreateOrg (int32_t org_id, const MethodInfo* method);
		//
		// void FUN_00724a80(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   UNRECOVERED_JUMPTABLE =
		//        (code *)FUN_00554b40("UnityEngine.GUIStyle::Internal_GetCursorFlashOffset()");
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98("UnityEngine.GUIStyle::Internal_GetCursorFlashOffset()");
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x19 + 0xf90) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x00724abc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x724E38
	public static DataOrg CreateOrg(string code) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateOrg @ 0x724E38
		// // DataOrg_o* DataManager__CreateOrg (System_String_o* code, const MethodInfo* method);
		//
		// undefined8 FUN_00724e38(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   func_0x00ba3ad8();
		//   *(undefined8 *)(unaff_x19 + 0x58) = param_1;
		//   return param_1;
		// }
	}

	// RVA: 0x724F80
	public static List<DataOrg> CreateOrgs(TeamType team_type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateOrgs @ 0x724F80
		// // System_Collections_Generic_List_DataOrg__o* DataManager__CreateOrgs (int32_t team_type, const MethodInfo* method);
		//
		// void FUN_00724f80(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   bool in_ZR;
		//   undefined4 uStack0000000000000000;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//
		//   uStack0000000000000000 = param_1;
		//   uStack0000000000000004 = param_2;
		//   uStack0000000000000008 = param_3;
		//   uStack000000000000000c = param_4;
		//   if (in_ZR) {
		//     FUN_007241d8();
		//   }
		//   else {
		//     FUN_007242c8();
		//   }
		//   return;
		// }
	}

	// RVA: 0x72511C
	public static DataTeam CreateTeam(int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateTeam @ 0x72511C
		// // DataTeam_o* DataManager__CreateTeam (int32_t team_id, const MethodInfo* method);
		//
		// void FUN_0072511c(long param_1)
		//
		// {
		//   long lVar1;
		//   uint in_w8;
		//   long *unaff_x23;
		//   float fVar2;
		//   float unaff_s12;
		//   float unaff_s13;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar2 = (float)FUN_00724a68();
		//   fVar2 = (float)fmodf(unaff_s13 - fVar2);
		//   if ((unaff_s12 == 0.0) || (fVar2 / unaff_s12 < 0.5)) {
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar1 = FUN_00711f98();
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     if (*(long *)(lVar1 + 200) == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   FUN_00724364();
		//   return;
		// }
	}

	// RVA: 0x7256E8
	public static List<DataTeam> CreateTeams(int org_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateTeams @ 0x7256E8
		// // System_Collections_Generic_List_DataTeam__o* DataManager__CreateTeams (int32_t org_id, const MethodInfo* method);
		//
		// undefined4 FUN_007256e8(void)
		//
		// {
		//   undefined4 in_stack_00000008;
		//
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x7258E0
	public static List<DataTeam> CreateTeams(TeamType team_type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateTeams @ 0x7258E0
		// // System_Collections_Generic_List_DataTeam__o* DataManager__CreateTeams (int32_t team_type, const MethodInfo* method);
		//
		// void FUN_007258e0(code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x007258e0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x725A74
	public static List<DataTeam> CreateTeams(TeamType team_type, Zone zone) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateTeams @ 0x725A74
		// // System_Collections_Generic_List_DataTeam__o* DataManager__CreateTeams (int32_t team_type, int32_t zone, const MethodInfo* method);
		//
		// undefined1  [16] FUN_00725a74(ulong param_1)
		//
		// {
		//   undefined1 auVar1 [16];
		//
		//   if ((bRam00000000014c9031 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014534e0);
		//     bRam00000000014c9031 = 1;
		//   }
		//   if (*(long *)(param_1 + 0x18) == 0) {
		//     FUN_007259fc(param_1);
		//     *(undefined8 *)(param_1 + 0x10) = 0;
		//   }
		//   auVar1._8_8_ = 0;
		//   auVar1._0_8_ = param_1;
		//   return auVar1;
		// }
	}

	// RVA: 0x725C78
	public static DataSquad CreateSquad(int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateSquad @ 0x725C78
		// // DataSquad_o* DataManager__CreateSquad (int32_t team_id, const MethodInfo* method);
		//
		// ulong FUN_00725c78(long *param_1)
		//
		// {
		//   byte bVar1;
		//   code *pcVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long in_x9;
		//
		//   bVar1 = *(byte *)(**(long **)(in_x9 + 0xa08) + 0x120);
		//   if ((bVar1 <= *(byte *)(*param_1 + 0x120)) &&
		//      (*(long *)(*(long *)(*param_1 + 200) + (ulong)bVar1 * 8 + -8) == **(long **)(in_x9 + 0xa08))) {
		//     return (ulong)*(uint *)(param_1 + 2);
		//   }
		//   FUN_0051ea2c(0);
		//   pcVar2 = pcRam00000000014c9050;
		//   if ((pcRam00000000014c9050 == (code *)0x0) &&
		//      (pcVar2 = (code *)FUN_00554b40("UnityEngine.GUIUtility::get_guiDepth()"), pcVar2 == (code *)0x0
		//      )) {
		//     uVar3 = FUN_0051ff98("UnityEngine.GUIUtility::get_guiDepth()");
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   pcRam00000000014c9050 = pcVar2;
		//                     /* WARNING: Could not recover jumptable at 0x00725d0c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*pcRam00000000014c9050)();
		//   return uVar4;
		// }
	}

	// RVA: 0x7260FC
	public static List<Player> CreatePlayers(int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreatePlayers @ 0x7260FC
		// // System_Collections_Generic_List_Player__o* DataManager__CreatePlayers (int32_t team_id, const MethodInfo* method);
		//
		// void FUN_007260fc(long param_1)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//   undefined8 uVar1;
		//   long unaff_x21;
		//
		//   UNRECOVERED_JUMPTABLE = (code *)FUN_00554b40(param_1 + 0xf7f);
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98(
		//                         "UnityEngine.GUIUtility::InternalWindowToScreenPoint_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                         );
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x21 + 0xc0) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x00726144. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x726DD4
	public static List<DataMatch> CreateFixture(List<DataTeam> teams, int periodCount) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$CreateFixture @ 0x726DD4
		// // System_Collections_Generic_List_DataMatch__o* DataManager__CreateFixture (System_Collections_Generic_List_DataTeam__o* teams, int32_t periodCount, const MethodInfo* method);
		//
		// void FUN_00726dd4(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   float fVar3;
		//   float fVar4;
		//   float fStack0000000000000018;
		//   float fStack000000000000001c;
		//
		//   if ((bRam00000000014c90c9 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145c198);
		//     bRam00000000014c90c9 = 1;
		//   }
		//   if ((*(float *)(param_1 + 0x10) == 0.0) || (*(float *)(param_1 + 0x14) == 0.0)) {
		//     lVar1 = *(long *)(param_1 + 0x40);
		//     uVar2 = *(undefined8 *)(param_1 + 0x48);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     _fStack0000000000000018 = 0;
		//     FUN_00724970(lVar1,uVar2,&stack0x00000018);
		//     fVar3 = fStack0000000000000018;
		//     fVar4 = fStack000000000000001c;
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if (*(float *)(param_1 + 0x10) == 0.0) {
		//       *(int *)(param_1 + 0x10) = (int)fVar3;
		//     }
		//     if (*(float *)(param_1 + 0x14) == 0.0) {
		//       *(int *)(param_1 + 0x14) = (int)fVar4;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x7273EC
	private static int SelectRandomNum(int limit, List<int> list) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$SelectRandomNum @ 0x7273EC
		// // int32_t DataManager__SelectRandomNum (int32_t limit, System_Collections_Generic_List_int__o* list, const MethodInfo* method);
		//
		// undefined4 FUN_007273ec(void)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_007110b0();
		//   FUN_00725f08(0);
		//   return *(undefined4 *)(unaff_x19 + 0x10);
		// }
	}

	// RVA: 0x7274A0
	private static List<DataManager.Match> GenerateFixture(int teamCount, int periodCount) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataManager$$GenerateFixture @ 0x7274A0
		// // System_Collections_Generic_List_DataManager_Match__o* DataManager__GenerateFixture (int32_t teamCount, int32_t periodCount, const MethodInfo* method);
		//
		// undefined1  [16] FUN_007274a0(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   undefined8 *unaff_x19;
		//   long lVar8;
		//   undefined8 uVar9;
		//   long *unaff_x23;
		//   long unaff_x29;
		//   float fVar10;
		//   undefined8 uVar11;
		//   undefined1 auVar12 [16];
		//   float fVar13;
		//   undefined8 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   FUN_0051ea2c(0);
		//   FUN_00724f68();
		//   uVar7 = (ulong)(uint)*(float *)((long)unaff_x19 + 0x1c);
		//   if (((*(float *)(unaff_x19 + 3) != *(float *)((long)unaff_x19 + 0x1c)) &&
		//       (fVar13 = *(float *)(unaff_x19 + 2), fVar10 = (float)FUN_00727f3c(),
		//       fVar13 < fVar10 == (NAN(fVar13) || NAN(fVar10)))) &&
		//      (fVar13 = *(float *)(unaff_x19 + 2), fVar10 = (float)FUN_00727fb4(), fVar13 <= fVar10)) {
		//     lVar8 = unaff_x19[5];
		//     uVar11 = FUN_00728038();
		//     lVar6 = *unaff_x23;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *unaff_x23;
		//     }
		//     uVar1 = *(undefined4 *)((long)unaff_x19 + 0x34);
		//     uVar9 = *(undefined8 *)(*(long *)(lVar6 + 0xb8) + 0x18);
		//     if (lVar8 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00724f68(uVar11,uVar7,lVar8,uVar9,uVar1,0,0,0,0);
		//   }
		//   iVar4 = FUN_00725e58();
		//   if (iVar4 == *(int *)((long)unaff_x19 + 0x34)) {
		//     in_stack_00000028 = unaff_x19[1];
		//     in_stack_00000020 = *unaff_x19;
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     puVar2 = PTR_DAT_0142ee00;
		//     lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(unaff_x29 + -0x28) = 0;
		//     FUN_0070e2c4(lVar6,unaff_x29 + -0x28);
		//     uVar7 = func_0x00ba3464(*(undefined4 *)(unaff_x29 + -0x28),*(undefined4 *)(unaff_x29 + -0x24),
		//                             &stack0x00000020,0);
		//     if (((uVar7 & 1) != 0) &&
		//        (fStack0000000000000014 = *(float *)((long)unaff_x19 + 0x1c),
		//        *(float *)(unaff_x19 + 3) != fStack0000000000000014)) {
		//       in_stack_00000010 = FUN_00728038();
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar6 = **(long **)(*(long *)puVar2 + 0xb8);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined8 *)(unaff_x29 + -0x28) = 0;
		//       FUN_0070e2c4(lVar6,unaff_x29 + -0x28);
		//       uVar7 = func_0x00ba3464(*(undefined4 *)(unaff_x29 + -0x28),*(undefined4 *)(unaff_x29 + -0x24),
		//                               &stack0x00000010,0);
		//       puVar2 = PTR_DAT_0145a070;
		//       lVar6 = *(long *)PTR_DAT_0145a070;
		//       if ((uVar7 & 1) == 0) {
		//         if (((*(ushort *)(lVar6 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar6);
		//         }
		//         FUN_00711ad4();
		//         puVar3 = PTR_DAT_01439e70;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439e70 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439e70 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar11 = func_0x00babc04(0);
		//         uVar9 = FUN_00711d88();
		//         lVar6 = *(long *)PTR_DAT_01429458;
		//         if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar6);
		//         }
		//         uVar7 = func_0x00c07250(uVar11,uVar9,0);
		//         if ((uVar7 & 1) == 0) {
		//           iVar4 = FUN_00727abc();
		//           lVar6 = *(long *)puVar2;
		//           if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar6);
		//           }
		//           iVar5 = FUN_00711cb4();
		//           if (iVar4 == iVar5) {
		//             if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             in_stack_00000008 = func_0x00babc04(0);
		//             uVar11 = func_0x00c04930(0x403e000000000000,&stack0x00000008,0);
		//             lVar6 = *(long *)puVar2;
		//             if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar6);
		//             }
		//             FUN_00711420(uVar11);
		//             uVar7 = FUN_00727938();
		//             if ((uVar7 & 1) != 0) {
		//               lVar6 = FUN_007279b4();
		//               if (lVar6 == 0) {
		//                 FUN_0051ea2c();
		//               }
		//               *(undefined1 *)(lVar6 + 0x18) = 0;
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_007116a8(1);
		//               auVar12 = FUN_00727bac();
		//               return auVar12;
		//             }
		//             auVar12 = FUN_00727ccc(*(undefined4 *)(unaff_x19 + 2));
		//             return auVar12;
		//           }
		//         }
		//       }
		//       else {
		//         if (((*(ushort *)(lVar6 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar6);
		//         }
		//         iVar4 = FUN_00711cb4();
		//         if (iVar4 != 0) {
		//           FUN_00725f08(0);
		//         }
		//       }
		//     }
		//   }
		//   return ZEXT416(*(uint *)(unaff_x19 + 2));
		// }
	}
}
