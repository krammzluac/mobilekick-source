// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3804 | Namespace: (global) | Type: League
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class League
{
	// Fields
	public static Phase phase; // 0x0
	public static int score; // 0x4
	public static bool eliminated; // 0x8
	public static bool achievementOk; // 0x9
	public static DataOrg parentOrg; // 0x10
	public static DataOrg org; // 0x18
	public static List<GroupManager> groups; // 0x20

	// Properties
	public static int parentOrgId { get; }
	public static int orgId { get; }
	public static GroupManager group { get; }

	// Methods

	// RVA: 0x6F2FA8
	public static int get_parentOrgId() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$get_parentOrgId @ 0x6F2FA8
		// // int32_t League__get_parentOrgId (const MethodInfo* method);
		//
		// void FUN_006f2fa8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f2fa8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3008
	public static int get_orgId() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$get_orgId @ 0x6F3008
		// // int32_t League__get_orgId (const MethodInfo* method);
		//
		// void FUN_006f3008(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3008);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3068
	public static GroupManager get_group() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$get_group @ 0x6F3068
		// // GroupManager_o* League__get_group (const MethodInfo* method);
		//
		// void FUN_006f3068(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3068);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F30D8
	public static void Initialize(DataOrg ParentOrg, DataOrg Org) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$Initialize @ 0x6F30D8
		// // void League__Initialize (DataOrg_o* ParentOrg, DataOrg_o* Org, const MethodInfo* method);
		//
		// void FUN_006f30d8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f30d8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3170
	public static void SetValues(Phase Phase = 0, int Score = 0, bool Eliminated = False, bool AchievementOk = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$SetValues @ 0x6F3170
		// // void League__SetValues (int32_t Phase, int32_t Score, bool Eliminated, bool AchievementOk, const MethodInfo* method);
		//
		// void FUN_006f3170(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3170);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3208
	public static void SetValues(GameData data) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$SetValues @ 0x6F3208
		// // void League__SetValues (GameData_o* data, const MethodInfo* method);
		//
		// void FUN_006f3208(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3208);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3284
	public static bool IsOrg(string shortName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$IsOrg @ 0x6F3284
		// // bool League__IsOrg (System_String_o* shortName, const MethodInfo* method);
		//
		// void FUN_006f3284(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3284);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F32F0
	public static GroupManager GetGroup(int group_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetGroup @ 0x6F32F0
		// // GroupManager_o* League__GetGroup (int32_t group_id, const MethodInfo* method);
		//
		// void FUN_006f32f0(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f32f0);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F33D4
	public static GroupManager GetGroup(Phase phase, DataTeam team) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetGroup @ 0x6F33D4
		// // GroupManager_o* League__GetGroup (int32_t phase, DataTeam_o* team, const MethodInfo* method);
		//
		// void FUN_006f33d4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f33d4);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F34D4
	public static GroupManager GetGroup(Phase phase, int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetGroup @ 0x6F34D4
		// // GroupManager_o* League__GetGroup (int32_t phase, int32_t team_id, const MethodInfo* method);
		//
		// void FUN_006f34d4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f34d4);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F35D4
	public static List<GroupManager> GetGroups(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetGroups @ 0x6F35D4
		// // System_Collections_Generic_List_GroupManager__o* League__GetGroups (int32_t phase, const MethodInfo* method);
		//
		// void FUN_006f35d4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f35d4);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F36B8
	public static List<DataMatch> GetGroupMatches(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetGroupMatches @ 0x6F36B8
		// // System_Collections_Generic_List_DataMatch__o* League__GetGroupMatches (int32_t phase, const MethodInfo* method);
		//
		// void FUN_006f36b8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f36b8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3834
	public static List<DataMatch> GetAllGroupMatches() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetAllGroupMatches @ 0x6F3834
		// // System_Collections_Generic_List_DataMatch__o* League__GetAllGroupMatches (const MethodInfo* method);
		//
		// void FUN_006f3834(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3834);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F39B8
	public static int GetWeek(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetWeek @ 0x6F39B8
		// // int32_t League__GetWeek (int32_t phase, const MethodInfo* method);
		//
		// void FUN_006f39b8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f39b8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3B0C
	public static int GetNextWeek(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$GetNextWeek @ 0x6F3B0C
		// // int32_t League__GetNextWeek (int32_t phase, const MethodInfo* method);
		//
		// void FUN_006f3b0c(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3b0c);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3C60
	public static DataTeam FindTeam(int team_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$FindTeam @ 0x6F3C60
		// // DataTeam_o* League__FindTeam (int32_t team_id, const MethodInfo* method);
		//
		// void FUN_006f3c60(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f3c60);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F3F34
	public static void UpdateGroupsStats(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$UpdateGroupsStats @ 0x6F3F34
		// // void League__UpdateGroupsStats (int32_t phase, const MethodInfo* method);
		//
		// undefined8 FUN_006f3f34(long param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   undefined8 uVar4;
		//
		//   uVar1 = (*in_x9)(param_2,*(undefined8 *)(param_1 + 0x790));
		//   lVar3 = *unaff_x20;
		//   uVar4 = *(undefined8 *)PTR_DAT_01454a30;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar4 = FUN_008f1c98(uVar4,0);
		//   uVar2 = FUN_00908a54(uVar1,uVar4,0);
		//   uVar1 = 0;
		//   if ((uVar2 & 1) != 0) {
		//     lVar3 = (**(code **)(*unaff_x19 + 0x778))();
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     if (*(int *)(lVar3 + 0x18) == 0) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     uVar1 = *(undefined8 *)(lVar3 + 0x20);
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x6F405C
	public static void UpdateAllGroupsStats() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$UpdateAllGroupsStats @ 0x6F405C
		// // void League__UpdateAllGroupsStats (const MethodInfo* method);
		//
		// undefined8 FUN_006f405c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x23;
		//
		//   *(undefined1 *)(unaff_x23 + 0xb74) = 1;
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8ba4 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143d628);
		//     bRam00000000014c8ba4 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_006f89a4();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//     FUN_006f7fb0(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     FUN_006f7fb0(lVar1);
		//   }
		//   if ((unaff_x19 != 0) || (*(long *)(lVar1 + 0x10) == 0)) {
		//     func_0x009a0ba4();
		//   }
		//   uVar2 = FUN_006f8e6c(lVar1);
		//   FUN_006f8b44(lVar1);
		//   return uVar2;
		// }
	}

	// RVA: 0x6F418C
	public static void IncGroupsWeek(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$IncGroupsWeek @ 0x6F418C
		// // void League__IncGroupsWeek (int32_t phase, const MethodInfo* method);
		//
		// void FUN_006f418c(void)
		//
		// {
		//   FUN_006f8b44();
		//   return;
		// }
	}

	// RVA: 0x6F42B8
	public static void PlayGroupsWeekMatches(Phase phase, int week, bool homeFactor, bool drawFactor) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$PlayGroupsWeekMatches @ 0x6F42B8
		// // void League__PlayGroupsWeekMatches (int32_t phase, int32_t week, bool homeFactor, bool drawFactor, const MethodInfo* method);
		//
		// undefined8 FUN_006f42b8(void)
		//
		// {
		//   char cVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//
		//   lVar2 = func_0x009a0ba4();
		//   if (*(char *)(unaff_x19 + 0x20) == '\0') {
		//     if (*(char *)(unaff_x19 + 0x21) == '\0') {
		//       if (*(short *)(unaff_x19 + 0x26) == 0x52) {
		//         uVar3 = FUN_006f9014();
		//       }
		//       else {
		//         uVar3 = FUN_006f8e6c();
		//       }
		//     }
		//     else {
		//       cVar1 = *(char *)(unaff_x19 + 0x24);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (cVar1 == '\0') {
		//         uVar3 = func_0x009a1224(lVar2,0);
		//       }
		//       else {
		//         uVar3 = func_0x009a1254(lVar2,0);
		//       }
		//     }
		//   }
		//   else {
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x009a11fc(lVar2,0);
		//   }
		//   FUN_006f8b44();
		//   return uVar3;
		// }
	}

	// RVA: 0x6F4408
	public static void CreateGroup(Phase phase, List<DataTeam> teams, int periodCount) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$CreateGroup @ 0x6F4408
		// // void League__CreateGroup (int32_t phase, System_Collections_Generic_List_DataTeam__o* teams, int32_t periodCount, const MethodInfo* method);
		//
		// undefined8 FUN_006f4408(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   undefined4 unaff_w21;
		//
		//   FUN_005013d0();
		//   if ((bRam00000000014c8b9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145e0d0,unaff_w21);
		//     bRam00000000014c8b9f = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_006f89a4();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//     FUN_006f7968(0);
		//     FUN_0051ea2c(0);
		//     uVar2 = FUN_006f8be4(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     FUN_006f7968(lVar1);
		//     uVar2 = FUN_006f8be4(lVar1);
		//   }
		//   FUN_006f8b44(lVar1);
		//   return uVar2;
		// }
	}

	// RVA: 0x6F46F8
	public static void LoadGroups(List<DataMatch> matches) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] League$$LoadGroups @ 0x6F46F8
		// // void League__LoadGroups (System_Collections_Generic_List_DataMatch__o* matches, const MethodInfo* method);
		//
		// undefined8 FUN_006f46f8(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//
		//   if ((bRam00000000014c8ba1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433c58);
		//     bRam00000000014c8ba1 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_006f89a4(param_3);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//     FUN_006f7a94(0,param_1);
		//     FUN_0051ea2c(0);
		//     uVar2 = FUN_006f8be4(0,param_1,param_3);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     FUN_006f7a94(lVar1,param_1);
		//     uVar2 = FUN_006f8be4(lVar1,param_1,param_3);
		//   }
		//   FUN_006f8b44(lVar1);
		//   return uVar2;
		// }
	}
}
