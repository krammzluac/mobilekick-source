// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3794 | Namespace: (global) | Type: GroupManager
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class GroupManager
{
	// Fields
	private int _week; // 0x10
	public int id; // 0x14
	public Phase phase; // 0x18
	public List<DataTeam> teams; // 0x20
	public List<DataMatch> matches; // 0x28
	public List<DataMatchStats> stats; // 0x30

	// Properties
	public string name { get; }
	public int teamCount { get; }
	public int week { get; }
	public int nextWeek { get; }
	public int weekCount { get; }
	public bool isCompleted { get; }

	// Methods

	// RVA: 0x6EE97C
	public string get_name() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$get_name @ 0x6EE97C
		// // System_String_o* GroupManager__get_name (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006ee97c(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   bool in_ZR;
		//   undefined8 uVar1;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long lVar2;
		//   float fVar3;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   undefined8 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   float fStack000000000000001c;
		//   float in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   if ((!in_ZR) || (*(char *)(unaff_x21 + 0x3f8) == '\0')) {
		//     lVar2 = unaff_x19[0x3d];
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if (unaff_w20 != 0) {
		//       return;
		//     }
		//     if (*(char *)(lVar2 + 0x3f8) != '\0') {
		//       return;
		//     }
		//   }
		//   fVar6 = fStack0000000000000028;
		//   in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack000000000000001c = (float)param_2;
		//   in_stack_00000020 = (float)param_3;
		//   uStack0000000000000024 = param_4;
		//   fVar3 = (float)func_0x00ba3280(&stack0x00000018,0);
		//   fVar5 = fStack000000000000002c;
		//   in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack000000000000001c = (float)param_2;
		//   in_stack_00000020 = (float)param_3;
		//   uStack0000000000000024 = param_4;
		//   fVar4 = (float)func_0x00ba3290(&stack0x00000018,0);
		//   fVar6 = fVar6 - fVar3;
		//   fVar5 = fVar5 - fVar4;
		//   FUN_0074cc70(fVar6,&stack0x00000028,0);
		//   lVar2 = unaff_x19[0x3d];
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar3 = fStack0000000000000028;
		//   *(undefined1 *)(lVar2 + 0x3f9) = 0;
		//   lVar2 = unaff_x19[0x3d];
		//   in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3f8))();
		//   fStack000000000000001c = fVar5;
		//   in_stack_00000020 = fVar6;
		//   uStack0000000000000024 = param_4;
		//   fVar4 = (float)func_0x00ba3280(&stack0x00000018,0);
		//   in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3f8))();
		//   fStack000000000000001c = fVar5;
		//   in_stack_00000020 = fVar6;
		//   uStack0000000000000024 = param_4;
		//   fVar6 = (float)func_0x00ba3290(&stack0x00000018,0);
		//   in_stack_00000010 = 0;
		//   in_stack_00000008 = 0;
		//   func_0x00a935e4(fVar3 + fVar4,fStack000000000000002c + fVar6,&stack0x00000008,0);
		//   uVar1 = FUN_006dc15c();
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ddc60(lVar2,in_stack_00000008,in_stack_00000010,uVar1);
		//   return;
		// }
	}

	// RVA: 0x6EEA1C
	public int get_teamCount() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$get_teamCount @ 0x6EEA1C
		// // int32_t GroupManager__get_teamCount (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006eea1c(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   float fVar1;
		//   undefined8 uVar2;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long lVar3;
		//   float fVar4;
		//   float fVar5;
		//   undefined8 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar1 = fStack0000000000000028;
		//   *(undefined1 *)(unaff_x20 + 0x3f9) = 0;
		//   lVar3 = unaff_x19[0x3d];
		//   in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3f8))();
		//   uStack000000000000001c = param_2;
		//   in_stack_00000020 = param_3;
		//   uStack0000000000000024 = param_4;
		//   fVar4 = (float)func_0x00ba3280(&stack0x00000018,0);
		//   in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3f8))();
		//   uStack000000000000001c = param_2;
		//   in_stack_00000020 = param_3;
		//   uStack0000000000000024 = param_4;
		//   fVar5 = (float)func_0x00ba3290(&stack0x00000018,0);
		//   in_stack_00000010 = 0;
		//   in_stack_00000008 = 0;
		//   func_0x00a935e4(fVar1 + fVar4,fStack000000000000002c + fVar5,&stack0x00000008,0);
		//   uVar2 = FUN_006dc15c();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ddc60(lVar3,in_stack_00000008,in_stack_00000010,uVar2);
		//   return;
		// }
	}

	// RVA: 0x6EEA7C
	public int get_week() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$get_week @ 0x6EEA7C
		// // int32_t GroupManager__get_week (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006eea7c(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   long unaff_x20;
		//   float fVar1;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   undefined8 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 uStack0000000000000020;
		//   undefined4 uStack0000000000000024;
		//
		//   uStack0000000000000018 = param_1;
		//   uStack000000000000001c = param_2;
		//   uStack0000000000000020 = param_3;
		//   uStack0000000000000024 = param_4;
		//   fVar1 = (float)func_0x00ba3290(param_5,0);
		//   in_stack_00000010 = 0;
		//   in_stack_00000008 = 0;
		//   func_0x00a935e4(unaff_s9 + unaff_s8,unaff_s10 + fVar1,&stack0x00000008,0);
		//   FUN_006dc15c();
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ddc60();
		//   return;
		// }
	}

	// RVA: 0x6EEB80
	public int get_nextWeek() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$get_nextWeek @ 0x6EEB80
		// // int32_t GroupManager__get_nextWeek (GroupManager_o* __this, const MethodInfo* method);
		//
		// long * FUN_006eeb80(void)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x21;
		//   undefined8 in_stack_00000008;
		//
		//   func_0x00c31a84();
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//     func_0x00b9e668(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     func_0x00b9e668();
		//   }
		//   plVar2 = (long *)func_0x00c31bd0();
		//   if (plVar2 != (long *)0x0) {
		//     lVar4 = *plVar2;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_01438a40 + 0x120);
		//     if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_01438a40)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       plVar2 = (long *)0x0;
		//     }
		//   }
		//   return plVar2;
		// }
	}

	// RVA: 0x6EEB00
	public int get_weekCount() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$get_weekCount @ 0x6EEB00
		// // int32_t GroupManager__get_weekCount (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006eeb00(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EEC04
	public bool get_isCompleted() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$get_isCompleted @ 0x6EEC04
		// // bool GroupManager__get_isCompleted (GroupManager_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006eec04(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//   FUN_0051e99c(uVar1,0,0);
		//   func_0x005fd748(&stack0x00000008);
		//   return 0;
		// }
	}

	// RVA: 0x6EEC2C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$.ctor @ 0x6EEC2C
		// // void GroupManager___ctor (GroupManager_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006eec2c(void)
		//
		// {
		//   return 0;
		// }
	}

	// RVA: 0x6EECF0
	public void Create(List<DataTeam> Teams, int periodCount) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$Create @ 0x6EECF0
		// // void GroupManager__Create (GroupManager_o* __this, System_Collections_Generic_List_DataTeam__o* Teams, int32_t periodCount, const MethodInfo* method);
		//
		// long * FUN_006eecf0(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   long *plVar5;
		//   long *plVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   int iVar10;
		//   undefined1 auVar11 [16];
		//   undefined8 in_stack_00000008;
		//
		//   plVar5 = (long *)FUN_0088102c();
		//   puVar3 = PTR_DAT_01447398;
		//   lVar9 = *(long *)PTR_DAT_01447398;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar9);
		//   }
		//   auVar11 = func_0x009aa158(0);
		//   if (plVar5 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined1 (*) [16])(plVar5 + 0xf) = auVar11;
		//   lVar9 = func_0x009a9440((undefined1 (*) [16])(plVar5 + 0xf),0);
		//   plVar5[0x11] = lVar9;
		//   if (plVar5 != (long *)0x0) {
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0144b470 + 0x120);
		//     if ((bVar1 <= *(byte *)(*plVar5 + 0x120)) &&
		//        (*(long *)(*(long *)(*plVar5 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_0144b470)) {
		//       plVar6 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01430b50);
		//       func_0x00a4b02c(plVar6,0);
		//       FUN_006e3844(plVar5,plVar6);
		//       puVar2 = PTR_DAT_01438a40;
		//       iVar10 = 0;
		//       while( true ) {
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         iVar4 = (**(code **)(*plVar6 + 0x288))(plVar6,*(undefined8 *)(*plVar6 + 0x290));
		//         if (iVar4 <= iVar10) break;
		//         plVar7 = (long *)(**(code **)(*plVar6 + 0x2d8))
		//                                    (plVar6,iVar10,*(undefined8 *)(*plVar6 + 0x2e0));
		//         if (plVar7 != (long *)0x0) {
		//           lVar9 = *plVar7;
		//           bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//           if ((*(byte *)(lVar9 + 0x120) < bVar1) ||
		//              (*(long *)(*(long *)(lVar9 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar9 + 0x40));
		//             uVar8 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar8,0,0);
		//             func_0x005fd748(&stack0x00000008);
		//             plVar7 = (long *)0x0;
		//           }
		//         }
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         auVar11 = func_0x009aa158(0);
		//         if (plVar7 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 (*) [16])(plVar7 + 0xf) = auVar11;
		//         lVar9 = func_0x009a9440((undefined1 (*) [16])(plVar7 + 0xf),0);
		//         plVar7[0x11] = lVar9;
		//         iVar10 = iVar10 + 1;
		//       }
		//     }
		//   }
		//   return plVar5;
		// }
	}

	// RVA: 0x6EEE7C
	public void DefineTeamObj() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$DefineTeamObj @ 0x6EEE7C
		// // void GroupManager__DefineTeamObj (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006eee7c(void)
		//
		// {
		//   byte bVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long *unaff_x20;
		//   int unaff_w21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   long *unaff_x25;
		//   long *unaff_x26;
		//   undefined1 auVar5 [16];
		//   undefined8 in_stack_00000008;
		//
		//   auVar5._8_8_ = unaff_x24;
		//   auVar5._0_8_ = unaff_x23;
		//   while( true ) {
		//     *(undefined1 (*) [16])(unaff_x22 + 0xf) = auVar5;
		//     lVar4 = func_0x009a9440((undefined1 (*) [16])(unaff_x22 + 0xf),0);
		//     unaff_x22[0x11] = lVar4;
		//     unaff_w21 = unaff_w21 + 1;
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = (**(code **)(*unaff_x20 + 0x288))();
		//     if (iVar2 <= unaff_w21) break;
		//     unaff_x22 = (long *)(**(code **)(*unaff_x20 + 0x2d8))();
		//     if (unaff_x22 != (long *)0x0) {
		//       lVar4 = *unaff_x22;
		//       bVar1 = *(byte *)(*unaff_x26 + 0x120);
		//       if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x26)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         unaff_x22 = (long *)0x0;
		//       }
		//     }
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar5 = func_0x009aa158(0);
		//     if (unaff_x22 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EEFC0
	public void CreateStats() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$CreateStats @ 0x6EEFC0
		// // void GroupManager__CreateStats (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006eefc0(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long *plVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   undefined8 uVar6;
		//   code *pcVar7;
		//   undefined8 uVar8;
		//   uint *puVar9;
		//   long unaff_x19;
		//   long *plVar10;
		//   long *unaff_x21;
		//
		//   uVar5 = func_0x00b9c4f4(param_1,param_2,0);
		//   if ((uVar5 & 1) != 0) {
		//     return;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_006dc8c4();
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = func_0x00c2a248();
		//   if ((uVar5 & 1) != 0) {
		//     if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if ((bRam00000000014f1db0 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_014206b8,0);
		//       bRam00000000014f1db0 = 1;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     pcVar7 = pcRam00000000014f1da8;
		//     if ((pcRam00000000014f1da8 == (code *)0x0) &&
		//        (pcVar7 = (code *)FUN_00554b40(
		//                                      "UnityEngine.Object::DestroyImmediate(UnityEngine.Object,System.Boolean)"
		//                                      ), pcVar7 == (code *)0x0)) {
		//       uVar8 = FUN_0051ff98("UnityEngine.Object::DestroyImmediate(UnityEngine.Object,System.Boolean)"
		//                           );
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     pcRam00000000014f1da8 = pcVar7;
		//                     /* WARNING: Could not recover jumptable at 0x00b9ec98. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*pcRam00000000014f1da8)(uVar6,0);
		//     return;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01421e60 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01421e60 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c894e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01451c38,0);
		//     bRam00000000014c894e = 1;
		//   }
		//   puVar1 = PTR_DAT_01421e60;
		//   lVar2 = *(long *)PTR_DAT_01421e60;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   plVar10 = *(long **)(*(long *)(lVar2 + 0xb8) + 0x20);
		//   if (plVar10 == (long *)0x0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if ((bRam00000000014f1da0 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_014485c8,0);
		//       bRam00000000014f1da0 = 1;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     pcVar7 = pcRam00000000014f1d98;
		//     if ((pcRam00000000014f1d98 == (code *)0x0) &&
		//        (pcVar7 = (code *)FUN_00554b40(
		//                                      "UnityEngine.Object::Destroy(UnityEngine.Object,System.Single)"
		//                                      ), pcVar7 == (code *)0x0)) {
		//       uVar8 = FUN_0051ff98("UnityEngine.Object::Destroy(UnityEngine.Object,System.Single)");
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     pcRam00000000014f1d98 = pcVar7;
		//                     /* WARNING: Could not recover jumptable at 0x00b9ebbc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*pcRam00000000014f1d98)(0,uVar6);
		//     return;
		//   }
		//   plVar3 = plVar10;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     plVar10 = *(long **)(*(long *)(*(long *)puVar1 + 0xb8) + 0x20);
		//     plVar3 = plVar10;
		//     if (plVar10 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       plVar3 = (long *)0x0;
		//     }
		//   }
		//   lVar2 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     puVar9 = (uint *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar9 + -2) == *(long *)PTR_DAT_01425fb0) {
		//         puVar4 = (undefined8 *)(lVar2 + (ulong)*puVar9 * 0x10 + 0x128);
		//         goto code_r0x006b2e78;
		//       }
		//       uVar5 = uVar5 + 1;
		//       puVar9 = puVar9 + 4;
		//     } while (uVar5 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   puVar4 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)PTR_DAT_01425fb0,0);
		// code_r0x006b2e78:
		//                     /* WARNING: Could not recover jumptable at 0x006b2e90. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar4)(plVar10,uVar6,puVar4[1]);
		//   return;
		// }
	}

	// RVA: 0x6EF184
	public void UpdateStats() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$UpdateStats @ 0x6EF184
		// // void GroupManager__UpdateStats (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006ef184(void)
		//
		// {
		//   float extraout_w1;
		//   float unaff_s8;
		//
		//   FUN_006ef08c();
		//   if (unaff_s8 != extraout_w1 && unaff_s8 < extraout_w1 == (NAN(unaff_s8) || NAN(extraout_w1))) {
		//     FUN_006ef08c();
		//     FUN_006dd2e8();
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EEE74
	public void ResetWeek() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$ResetWeek @ 0x6EEE74
		// // void GroupManager__ResetWeek (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006eee74(void)
		//
		// {
		//   byte bVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long *unaff_x20;
		//   int unaff_w21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   long *unaff_x25;
		//   long *unaff_x26;
		//   undefined1 auVar5 [16];
		//   undefined8 in_stack_00000008;
		//
		//   auVar5._8_8_ = unaff_x24;
		//   auVar5._0_8_ = unaff_x23;
		//   do {
		//     FUN_0051ea2c(0);
		//     do {
		//       *(undefined1 (*) [16])(unaff_x22 + 0xf) = auVar5;
		//       lVar4 = func_0x009a9440((undefined1 (*) [16])(unaff_x22 + 0xf),0);
		//       unaff_x22[0x11] = lVar4;
		//       unaff_w21 = unaff_w21 + 1;
		//       if (unaff_x20 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar2 = (**(code **)(*unaff_x20 + 0x288))();
		//       if (iVar2 <= unaff_w21) {
		//         return;
		//       }
		//       unaff_x22 = (long *)(**(code **)(*unaff_x20 + 0x2d8))();
		//       if (unaff_x22 != (long *)0x0) {
		//         lVar4 = *unaff_x22;
		//         bVar1 = *(byte *)(*unaff_x26 + 0x120);
		//         if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//            (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x26)) {
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//           uVar3 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar3,0,0);
		//           func_0x005fd748(&stack0x00000008);
		//           unaff_x22 = (long *)0x0;
		//         }
		//       }
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       auVar5 = func_0x009aa158(0);
		//     } while (unaff_x22 != (long *)0x0);
		//   } while( true );
		// }
	}

	// RVA: 0x6EF77C
	public void IncWeek() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$IncWeek @ 0x6EF77C
		// // void GroupManager__IncWeek (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006ef77c(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   int iVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//   float fVar11;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar3 = param_3;
		//   uStack000000000000001c = param_4;
		//   in_stack_00000010 = (*in_x9)();
		//   in_stack_00000018 = uVar3;
		//   uStack0000000000000014 = param_2;
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_006dad48();
		//   if (lVar6 == 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   fVar8 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   fVar9 = (float)func_0x00ba3280(&stack0x00000010,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar7 = FUN_0071e644(lVar6,0);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3b7c(lVar7,0);
		//   fVar10 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar11 = (float)func_0x00ba3290(&stack0x00000010,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_0071e644(lVar6,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = func_0x00ba3c54(lVar6,0);
		//   uVar1 = func_0x00ba33bc(&stack0x00000020,0);
		//   uVar2 = func_0x00ba33cc(&stack0x00000020,0);
		//   func_0x00ba323c((fVar8 - fVar9) - (float)iVar4,(fVar10 - fVar11) - (float)iVar5,uVar1,uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6EF78C
	public int GetWeek() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetWeek @ 0x6EF78C
		// // int32_t GroupManager__GetWeek (GroupManager_o* __this, const MethodInfo* method);
		//
		// void FUN_006ef78c(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long lVar6;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//
		//   FUN_0051ea2c(0);
		//   lVar5 = FUN_006dad48();
		//   if (lVar5 == 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   fVar7 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   fVar8 = (float)func_0x00ba3280(&stack0x00000010,0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_0071e644(lVar5,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = func_0x00ba3b7c(lVar6,0);
		//   fVar9 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar10 = (float)func_0x00ba3290(&stack0x00000010,0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644(lVar5,0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3c54(lVar5,0);
		//   uVar1 = func_0x00ba33bc(&stack0x00000020,0);
		//   uVar2 = func_0x00ba33cc(&stack0x00000020,0);
		//   func_0x00ba323c((fVar7 - fVar8) - (float)iVar3,(fVar9 - fVar10) - (float)iVar4,uVar1,uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6EF774
	public void SetWeek(int value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$SetWeek @ 0x6EF774
		// // void GroupManager__SetWeek (GroupManager_o* __this, int32_t value, const MethodInfo* method);
		//
		// void FUN_006ef774(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   int iVar5;
		//   long lVar6;
		//   long lVar7;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//   float fVar11;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar3 = param_4;
		//   uStack000000000000001c = param_5;
		//   in_stack_00000010 = (**(code **)(param_1 + 0x3f8))(param_6,*(undefined8 *)(param_1 + 0x400));
		//   in_stack_00000018 = uVar3;
		//   uStack0000000000000014 = param_3;
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_006dad48();
		//   if (lVar6 == 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   fVar8 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   fVar9 = (float)func_0x00ba3280(&stack0x00000010,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar7 = FUN_0071e644(lVar6,0);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3b7c(lVar7,0);
		//   fVar10 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar11 = (float)func_0x00ba3290(&stack0x00000010,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_0071e644(lVar6,0);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = func_0x00ba3c54(lVar6,0);
		//   uVar1 = func_0x00ba33bc(&stack0x00000020,0);
		//   uVar2 = func_0x00ba33cc(&stack0x00000020,0);
		//   func_0x00ba323c((fVar8 - fVar9) - (float)iVar4,(fVar10 - fVar11) - (float)iVar5,uVar1,uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6EF5A0
	public DataTeam GetTeam(int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetTeam @ 0x6EF5A0
		// // DataTeam_o* GroupManager__GetTeam (GroupManager_o* __this, int32_t team_id, const MethodInfo* method);
		//
		// undefined4 FUN_006ef5a0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long unaff_x20;
		//   float fVar6;
		//   float fVar7;
		//   float unaff_s8;
		//   float unaff_s9;
		//
		//   FUN_0051ea2c();
		//   iVar3 = func_0x00ba3b7c();
		//   fVar6 = (float)func_0x00ba3290(&stack0x00000010,0);
		//   fVar7 = (float)func_0x00ba3290();
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3c54(lVar5,0);
		//   uVar1 = func_0x00ba33bc();
		//   uVar2 = func_0x00ba33cc();
		//   func_0x00ba323c(unaff_s8 + unaff_s9 + (float)iVar3,fVar6 + fVar7 + (float)iVar4,uVar1,uVar2);
		//   return 0;
		// }
	}

	// RVA: 0x6EF79C
	public DataMatchStats GetTeamStats(int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetTeamStats @ 0x6EF79C
		// // DataMatchStats_o* GroupManager__GetTeamStats (GroupManager_o* __this, int32_t team_id, const MethodInfo* method);
		//
		// void FUN_006ef79c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//
		//   if (param_1 == 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   fVar6 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   fVar7 = (float)func_0x00ba3280(&stack0x00000010,0);
		//   if (param_1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644(param_1,0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = func_0x00ba3b7c(lVar5,0);
		//   fVar8 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar9 = (float)func_0x00ba3290(&stack0x00000010,0);
		//   if (param_1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644(param_1,0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3c54(lVar5,0);
		//   uVar1 = func_0x00ba33bc(&stack0x00000020,0);
		//   uVar2 = func_0x00ba33cc(&stack0x00000020,0);
		//   func_0x00ba323c((fVar6 - fVar7) - (float)iVar3,(fVar8 - fVar9) - (float)iVar4,uVar1,uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6EF874
	public DataMatch GetMatch(int week, int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetMatch @ 0x6EF874
		// // DataMatch_o* GroupManager__GetMatch (GroupManager_o* __this, int32_t week, int32_t team_id, const MethodInfo* method);
		//
		// void FUN_006ef874(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//
		//   uVar1 = func_0x00ba33bc();
		//   uVar2 = func_0x00ba33cc(&stack0x00000020,0);
		//   func_0x00ba323c((unaff_s8 - unaff_s9) - (float)unaff_w21,
		//                   (unaff_s10 - unaff_s11) - (float)unaff_w20,uVar1,uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6EF968
	public List<DataMatch> GetMatches(MatchFindType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetMatches @ 0x6EF968
		// // System_Collections_Generic_List_DataMatch__o* GroupManager__GetMatches (GroupManager_o* __this, int32_t type, const MethodInfo* method);
		//
		// undefined1  [16] FUN_006ef968(void)
		//
		// {
		//   undefined1 auVar1 [16];
		//   undefined1 in_stack_00000000 [12];
		//
		//   auVar1._12_4_ = 0;
		//   auVar1._0_12_ = in_stack_00000000;
		//   return auVar1;
		// }
	}

	// RVA: 0x6EFA58
	public List<DataMatch> GetWeekMatches(int week) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetWeekMatches @ 0x6EFA58
		// // System_Collections_Generic_List_DataMatch__o* GroupManager__GetWeekMatches (GroupManager_o* __this, int32_t week, const MethodInfo* method);
		//
		// void FUN_006efa58(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
		//
		// {
		//   uint uVar1;
		//   long *unaff_x19;
		//   float fVar2;
		//   float fVar3;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   in_stack_00000010 = (**(code **)(param_1 + 0x3d8))();
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   (**(code **)(*unaff_x19 + 0x3d8))();
		//   uVar1 = *(uint *)((long)unaff_x19 + 0x324);
		//   uStack0000000000000004 = param_3;
		//   uStack000000000000000c = param_5;
		//   if (uVar1 == 0) {
		//     fVar2 = (float)func_0x00ba3280();
		//     fVar3 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     *(float *)((long)unaff_x19 + 0x32c) = fVar2 / fVar3;
		//     fVar2 = (float)func_0x00ba3290();
		//     fVar3 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//     *(float *)((long)unaff_x19 + 0x334) = fVar2 / fVar3;
		//   }
		//   else {
		//     if ((uVar1 & 1) == 0) {
		//       fVar2 = (float)func_0x00ba3290();
		//       fVar3 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//       uVar1 = *(uint *)((long)unaff_x19 + 0x324);
		//       *(float *)((long)unaff_x19 + 0x334) = fVar2 / fVar3;
		//     }
		//     if ((uVar1 >> 1 & 1) == 0) {
		//       fVar2 = (float)func_0x00ba3280();
		//       fVar3 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//       *(float *)((long)unaff_x19 + 0x32c) = fVar2 / fVar3;
		//     }
		//     fVar2 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     fVar3 = (float)func_0x00ba339c();
		//     *(float *)(unaff_x19 + 0x66) = fVar2 - fVar3;
		//     fVar2 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//     fVar3 = (float)func_0x00ba33ac();
		//     *(float *)(unaff_x19 + 0x65) = fVar2 - fVar3;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EF670
	public List<DataMatch> GetTeamMatches(MatchFindType type, int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetTeamMatches @ 0x6EF670
		// // System_Collections_Generic_List_DataMatch__o* GroupManager__GetTeamMatches (GroupManager_o* __this, int32_t type, int32_t team_id, const MethodInfo* method);
		//
		// void FUN_006ef670(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EFB38
	public void PlayWeekMatches(int week, bool homeFactor, bool drawFactor) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$PlayWeekMatches @ 0x6EFB38
		// // void GroupManager__PlayWeekMatches (GroupManager_o* __this, int32_t week, bool homeFactor, bool drawFactor, const MethodInfo* method);
		//
		// void FUN_006efb38(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//   float fVar1;
		//   float fVar2;
		//
		//   fVar1 = (float)func_0x00ba3280(param_1,0);
		//   fVar2 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   *(float *)(unaff_x19 + 0x32c) = fVar1 / fVar2;
		//   fVar1 = (float)func_0x00ba3290();
		//   fVar2 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//   *(float *)(unaff_x19 + 0x334) = fVar1 / fVar2;
		//   return;
		// }
	}

	// RVA: 0x6F0184
	private static GroupManager.Guc GetGuc(int value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetGuc @ 0x6F0184
		// // int32_t GroupManager__GetGuc (int32_t value, const MethodInfo* method);
		//
		// void FUN_006f0184(undefined1 param_1 [16],undefined8 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   uint extraout_var;
		//   int iVar4;
		//   long *unaff_x19;
		//   int unaff_w22;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   undefined4 uVar11;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack0000000000000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 uStack0000000000000028;
		//   undefined4 uStack000000000000002c;
		//
		//   uVar3 = FUN_00723bd4();
		//   if ((uVar3 & 1) == 0) {
		//     if (unaff_w22 != 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_007256d0();
		//   }
		//   else {
		//     uVar3 = func_0x00ba33bc((long)unaff_x19 + 0x2f4,0);
		//     uVar11 = (undefined4)param_2;
		//     uStack0000000000000020 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000024 = uVar11;
		//     uStack0000000000000028 = param_3;
		//     uStack000000000000002c = param_4;
		//     uVar8 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (unaff_w22 != 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_2 = FUN_007256f8(uVar8);
		//   }
		//   iVar4 = (int)unaff_x19[0x41];
		//   fVar7 = (float)param_2;
		//   fVar5 = (float)uVar3;
		//   if (iVar4 == 0) {
		//     lVar1 = (long)unaff_x19 + 0x2f4;
		//     fVar6 = (float)func_0x00ba33cc(lVar1,0);
		//     if ((fVar6 == fVar7) && (fVar6 = (float)func_0x00ba33bc(lVar1,0), fVar6 == fVar5)) {
		//       return;
		//     }
		//     iVar4 = (int)unaff_x19[0x41];
		//     if (iVar4 == 0) {
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//       uVar10 = func_0x00ba3280(lVar1,0);
		//       if ((uVar2 >> 3 & 1) != 0) {
		//         fVar6 = (float)func_0x00ba33bc(lVar1,0);
		//         uVar10 = (ulong)(uint)((float)uVar10 - (fVar5 - fVar6));
		//       }
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//       uVar9 = func_0x00ba3290(lVar1,0);
		//       if ((uVar2 >> 2 & 1) != 0) {
		//         fVar5 = (float)func_0x00ba33cc(lVar1,0);
		//         uVar9 = (ulong)(uint)((float)uVar9 - (fVar7 - fVar5));
		//       }
		//       in_stack_00000018 = 0;
		//       in_stack_00000010 = 0;
		//       func_0x00a935e4(uVar10,uVar9,&stack0x00000010,0);
		//       FUN_006ddfd0();
		//       goto code_r0x006f0420;
		//     }
		//   }
		//   if (iVar4 == 2) {
		//     uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//     lVar1 = (long)unaff_x19 + 0x2f4;
		//     uVar10 = func_0x00ba3280(lVar1,0);
		//     if ((uVar2 >> 3 & 1) != 0) {
		//       fVar7 = (float)func_0x00ba33bc(lVar1,0);
		//       uVar10 = (ulong)(uint)((float)uVar10 - (fVar5 - fVar7));
		//     }
		//     uVar8 = func_0x00ba3290(lVar1,0);
		//     in_stack_00000018 = 0;
		//     in_stack_00000010 = 0;
		//     func_0x00a935e4(uVar10,uVar8,&stack0x00000010,0);
		//     FUN_006ddfd0();
		//     param_2 = func_0x00ba33cc(lVar1,0);
		//   }
		//   else {
		//     if (iVar4 != 1) {
		//       return;
		//     }
		//     lVar1 = (long)unaff_x19 + 0x2f4;
		//     uVar8 = func_0x00ba3280(lVar1,0);
		//     uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//     uVar3 = func_0x00ba3290(lVar1,0);
		//     if ((uVar2 >> 2 & 1) != 0) {
		//       fVar5 = (float)func_0x00ba33cc(lVar1,0);
		//       uVar3 = (ulong)(uint)((float)uVar3 - (fVar7 - fVar5));
		//     }
		//     in_stack_00000018 = 0;
		//     in_stack_00000010 = 0;
		//     func_0x00a935e4(uVar8,uVar3,&stack0x00000010,0);
		//     FUN_006ddfd0();
		//     FUN_006e9968();
		//     uVar3 = (ulong)extraout_var;
		//   }
		// code_r0x006f0420:
		//   func_0x00a88190(uVar3,param_2);
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6F01A0
	private static GroupManager.Denklik GetDenklik(int value1, int value2) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$GetDenklik @ 0x6F01A0
		// // int32_t GroupManager__GetDenklik (int32_t value1, int32_t value2, const MethodInfo* method);
		//
		// void FUN_006f01a0(ulong param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   uint extraout_var;
		//   int iVar3;
		//   long *unaff_x19;
		//   int unaff_w22;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		//   uStack0000000000000024 = param_2;
		//   in_stack_00000020 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   in_stack_00000028 = param_3;
		//   uStack000000000000002c = param_4;
		//   uVar7 = func_0x00ba33bc(&stack0x00000020,0);
		//   if (unaff_w22 != 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = FUN_007256f8(uVar7);
		//   iVar3 = (int)unaff_x19[0x41];
		//   fVar6 = (float)uVar7;
		//   fVar4 = (float)param_1;
		//   if (iVar3 == 0) {
		//     lVar1 = (long)unaff_x19 + 0x2f4;
		//     fVar5 = (float)func_0x00ba33cc(lVar1,0);
		//     if ((fVar5 == fVar6) && (fVar5 = (float)func_0x00ba33bc(lVar1,0), fVar5 == fVar4)) {
		//       return;
		//     }
		//     iVar3 = (int)unaff_x19[0x41];
		//     if (iVar3 == 0) {
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//       uVar9 = func_0x00ba3280(lVar1,0);
		//       if ((uVar2 >> 3 & 1) != 0) {
		//         fVar5 = (float)func_0x00ba33bc(lVar1,0);
		//         uVar9 = (ulong)(uint)((float)uVar9 - (fVar4 - fVar5));
		//       }
		//       uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//       uVar10 = func_0x00ba3290(lVar1,0);
		//       if ((uVar2 >> 2 & 1) != 0) {
		//         fVar4 = (float)func_0x00ba33cc(lVar1,0);
		//         uVar10 = (ulong)(uint)((float)uVar10 - (fVar6 - fVar4));
		//       }
		//       in_stack_00000018 = 0;
		//       in_stack_00000010 = 0;
		//       func_0x00a935e4(uVar9,uVar10,&stack0x00000010,0);
		//       FUN_006ddfd0();
		//       goto code_r0x006f0420;
		//     }
		//   }
		//   if (iVar3 == 2) {
		//     uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//     lVar1 = (long)unaff_x19 + 0x2f4;
		//     uVar9 = func_0x00ba3280(lVar1,0);
		//     if ((uVar2 >> 3 & 1) != 0) {
		//       fVar6 = (float)func_0x00ba33bc(lVar1,0);
		//       uVar9 = (ulong)(uint)((float)uVar9 - (fVar4 - fVar6));
		//     }
		//     uVar7 = func_0x00ba3290(lVar1,0);
		//     in_stack_00000018 = 0;
		//     in_stack_00000010 = 0;
		//     func_0x00a935e4(uVar9,uVar7,&stack0x00000010,0);
		//     FUN_006ddfd0();
		//     uVar7 = func_0x00ba33cc(lVar1,0);
		//   }
		//   else {
		//     if (iVar3 != 1) {
		//       return;
		//     }
		//     lVar1 = (long)unaff_x19 + 0x2f4;
		//     uVar8 = func_0x00ba3280(lVar1,0);
		//     uVar2 = *(uint *)((long)unaff_x19 + 0x324);
		//     uVar9 = func_0x00ba3290(lVar1,0);
		//     if ((uVar2 >> 2 & 1) != 0) {
		//       fVar4 = (float)func_0x00ba33cc(lVar1,0);
		//       uVar9 = (ulong)(uint)((float)uVar9 - (fVar6 - fVar4));
		//     }
		//     in_stack_00000018 = 0;
		//     in_stack_00000010 = 0;
		//     func_0x00a935e4(uVar8,uVar9,&stack0x00000010,0);
		//     FUN_006ddfd0();
		//     FUN_006e9968();
		//     param_1 = (ulong)extraout_var;
		//   }
		// code_r0x006f0420:
		//   func_0x00a88190(param_1,uVar7);
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6EFC74
	private static void PlayMatch(DataMatch match, bool homeFactor, bool drawFactor) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GroupManager$$PlayMatch @ 0x6EFC74
		// // void GroupManager__PlayMatch (DataMatch_o* match, bool homeFactor, bool drawFactor, const MethodInfo* method);
		//
		// void FUN_006efc74(void)
		//
		// {
		//   long unaff_x19;
		//   undefined4 uVar1;
		//
		//   uVar1 = func_0x00b98cd4(0);
		//   *(undefined4 *)(unaff_x19 + 8) = uVar1;
		//   return;
		// }
	}
}
