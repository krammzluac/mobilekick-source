// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3789 | Namespace: (global) | Type: GameData
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class GameData
{
	// Fields
	public const int version = 1;
	public DataOrg org; // 0x10
	public DataTeam team; // 0x18
	public int fileVersion; // 0x20
	public Phase phase; // 0x24
	public int score; // 0x28
	public bool eliminated; // 0x2C
	public bool achievementOk; // 0x2D
	public int parentOrg_id; // 0x30
	public int org_id; // 0x34
	public int week; // 0x38
	public int weekCount; // 0x3C
	public DataMatch[] matches; // 0x40
	public int team_id; // 0x48
	public DataSquad squad; // 0x50
	public DataPlayerStats[] playerStats; // 0x58

	// Methods

	// RVA: 0x73A310
	public static void Save() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GameData$$Save @ 0x73A310
		// // void GameData__Save (const MethodInfo* method);
		//
		// long FUN_0073a310(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8();
		//   FUN_0078a850(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x73A5F0
	public static void Load(GameData data) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GameData$$Load @ 0x73A5F0
		// // void GameData__Load (GameData_o* data, const MethodInfo* method);
		//
		// long FUN_0073a5f0(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar5;
		//   long unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051e99c(param_1,param_2,0);
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(undefined8 *)(unaff_x23 + 0x20) = unaff_x20;
		//   plVar3 = (long *)FUN_007ca114();
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar5);
		//     if (plVar4 != (long *)0x0) goto code_r0x007394bc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar4 = (long *)0x0;
		// code_r0x007394bc:
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x73A5E8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GameData$$.ctor @ 0x73A5E8
		// // void GameData___ctor (GameData_o* __this, const MethodInfo* method);
		//
		// long FUN_0073a5e8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar5;
		//   long unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   uVar2 = FUN_0051fe50();
		//   FUN_0051e99c(uVar2,0,0);
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(undefined8 *)(unaff_x23 + 0x20) = unaff_x20;
		//   plVar3 = (long *)FUN_007ca114();
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar5);
		//     if (plVar4 != (long *)0x0) goto code_r0x007394bc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar4 = (long *)0x0;
		// code_r0x007394bc:
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}
}
