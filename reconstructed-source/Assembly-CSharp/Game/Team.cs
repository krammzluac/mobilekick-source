// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3880 | Namespace: (global) | Type: Team
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Team
{
	// Fields
	public int score; // 0x10
	public int shotCount; // 0x14
	public DataTeam data; // 0x18
	public GkController gkPlayer; // 0x20
	public List<PlayerController> players; // 0x28
	public Team rivalTeam; // 0x30

	// Properties
	public bool isHomeTeam { get; }
	public bool isAwayTeam { get; }

	// Methods

	// RVA: 0xA07B34
	public bool get_isHomeTeam() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Team$$get_isHomeTeam @ 0xA07B34
		// // bool Team__get_isHomeTeam (Team_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07b34(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		//                     /* WARNING: Could not recover jumptable at 0x00a07adc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA07B90
	public bool get_isAwayTeam() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Team$$get_isAwayTeam @ 0xA07B90
		// // bool Team__get_isAwayTeam (Team_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07b90(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *in_x12;
		//   long in_x13;
		//   int unaff_w22;
		//
		//   do {
		//     if (in_x13 == param_1) {
		//       puVar1 = (undefined8 *)(in_x9 + (ulong)(uint)(*in_x12 + unaff_w22) * 0x10 + 0x128);
		// code_r0x00a07c88:
		//                     /* WARNING: Could not recover jumptable at 0x00a07a0c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar1)();
		//       return;
		//     }
		//     in_x11 = in_x11 + 1;
		//     if (in_x10 <= in_x11) {
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		//       goto code_r0x00a07c88;
		//     }
		//     in_x13 = *(long *)(in_x12 + 2);
		//     in_x12 = in_x12 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xA07BEC
	public void .ctor(DataTeam Data) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Team$$.ctor @ 0xA07BEC
		// // void Team___ctor (Team_o* __this, DataTeam_o* Data, const MethodInfo* method);
		//
		// void FUN_00a07bec(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104(*(undefined8 *)(param_1 + 0x130));
		//                     /* WARNING: Could not recover jumptable at 0x00a07adc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA07C70
	public PlayerController GetNextShooter() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Team$$GetNextShooter @ 0xA07C70
		// // PlayerController_o* Team__GetNextShooter (Team_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07c70(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00a07a0c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xA07CF4
	public List<PlayerController> SelectRandomPlayers(int count, PlayerController exceptPlayer) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Team$$SelectRandomPlayers @ 0xA07CF4
		// // System_Collections_Generic_List_PlayerController__o* Team__SelectRandomPlayers (Team_o* __this, int32_t count, PlayerController_o* exceptPlayer, const MethodInfo* method);
		//
		// undefined8 FUN_00a07cf4(void)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//
		//   plVar2 = (long *)FUN_008912a8(&stack0x00000008,0);
		//   if (plVar2 != (long *)0x0) {
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0145f0d0 + 0x120);
		//     if ((bVar1 <= *(byte *)(*plVar2 + 0x120)) &&
		//        (*(long *)(*(long *)(*plVar2 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_0145f0d0)) {
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = func_0x00a081e0(plVar2);
		//       return uVar3;
		//     }
		//   }
		//   return 0xffffffff;
		// }
	}

	// RVA: 0xA07EE8
	public PlayerController SelectRandomPlayer(PlayerController exceptPlayer) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Team$$SelectRandomPlayer @ 0xA07EE8
		// // PlayerController_o* Team__SelectRandomPlayer (Team_o* __this, PlayerController_o* exceptPlayer, const MethodInfo* method);
		//
		// void FUN_00a07ee8(void)
		//
		// {
		//   return;
		// }
	}
}
