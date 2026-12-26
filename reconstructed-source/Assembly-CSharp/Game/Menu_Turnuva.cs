// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3953 | Namespace: (global) | Type: Menu_Turnuva
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Turnuva : BaseGUIMenu
{
	// Fields
	public static Menu_Turnuva current; // 0x0
	private BitControl _lastBtn; // 0x50

	// Methods

	// RVA: 0x550CBC
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnAwake @ 0x550CBC
		// // void Menu_Turnuva__OnAwake (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00550cbc(long *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long in_x9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   long unaff_x22;
		//
		//   do {
		//     if (in_x9 == unaff_x20) {
		//       if ((*(byte *)(param_1 + 4) & 1) == 0) {
		//         if (*(int *)(unaff_x22 + 0xa90) != 0) {
		//           *unaff_x21 = 0;
		//         }
		//         uVar2 = 1;
		//       }
		//       else {
		//         param_1[3] = *unaff_x19;
		//         lVar1 = *unaff_x19;
		//         param_1[5] = lVar1;
		//         if (lVar1 == 0) {
		//           (*pcRam0000000001462778)("Bad stack base in GC_register_my_thread");
		//                     /* WARNING: Subroutine does not return */
		//           abort();
		//         }
		//         *(byte *)(param_1 + 4) = *(byte *)(param_1 + 4) & 0xfe;
		// code_r0x00550ce4:
		//         if (*(int *)(unaff_x22 + 0xa90) == 0) {
		//           uVar2 = 0;
		//         }
		//         else {
		//           uVar2 = 0;
		//           *unaff_x21 = 0;
		//         }
		//       }
		//       return uVar2;
		//     }
		//     param_1 = (long *)*param_1;
		//     if (param_1 == (long *)0x0) {
		//       lVar1 = FUN_00550bc4();
		//       *(byte *)(lVar1 + 0x20) = *(byte *)(lVar1 + 0x20) | 2;
		//       goto code_r0x00550ce4;
		//     }
		//     in_x9 = param_1[1];
		//   } while( true );
		// }
	}

	// RVA: 0x550D18
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnShow @ 0x550D18
		// // void Menu_Turnuva__OnShow (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// void FUN_00550d18(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x5515C4
	public override int OnGetMenuId() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnGetMenuId @ 0x5515C4
		// // int32_t Menu_Turnuva__OnGetMenuId (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// bool FUN_005515c4(long param_1)
		//
		// {
		//   int iVar1;
		//
		//   iVar1 = FUN_005575e4(*(undefined8 *)(param_1 + 8));
		//   return iVar1 == 0;
		// }
	}

	// RVA: 0x5517DC
	public override bool OnMenuClick(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnMenuClick @ 0x5517DC
		// // bool Menu_Turnuva__OnMenuClick (Menu_Turnuva_o* __this, int32_t id, const MethodInfo* method);
		//
		// void FUN_005517dc(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x551A08
	protected override void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnClose @ 0x551A08
		// // void Menu_Turnuva__OnClose (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// uint FUN_00551a08(long param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   ulong in_x9;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   while( true ) {
		//     if (in_x9 < unaff_x19) {
		//       lVar1 = *(long *)(unaff_x20 + 0x18);
		//     }
		//     else {
		//       lVar1 = *(long *)(unaff_x20 + 0x10);
		//       param_2 = unaff_x20;
		//     }
		//     unaff_x20 = lVar1;
		//     if (unaff_x20 == 0) break;
		//     in_x9 = *(ulong *)(unaff_x20 + 0x20);
		//   }
		//   if ((param_2 == param_1) || (unaff_x19 < *(ulong *)(param_2 + 0x20))) {
		//     uVar2 = 1;
		//   }
		//   else {
		//     uVar2 = FUN_00531cf0(*(undefined8 *)(param_2 + 0x28));
		//     func_0x005fa864(param_2,unaff_x21 + 8);
		//     _ZdlPv();
		//     *(long *)(unaff_x21 + 0x28) = *(long *)(unaff_x21 + 0x28) + -1;
		//   }
		//   FUN_005558b0(0x14cbbe0);
		//   return uVar2 & 1;
		// }
	}

	// RVA: 0x551B10
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnBackClick @ 0x551B10
		// // void Menu_Turnuva__OnBackClick (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// long FUN_00551b10(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   long unaff_x29;
		//   undefined8 in_stack_00000010;
		//
		//   uVar1 = FUN_005319f4();
		//   if (in_stack_00000010._4_4_ == 0) {
		//     lVar3 = FUN_00531bb0(uVar1,unaff_x29 + -0x18);
		//     if (lVar3 != 0) {
		//       puVar2 = (undefined8 *)FUN_00551be0(0x14cbbe8);
		//       *puVar2 = uVar1;
		//       uVar1 = *(undefined8 *)(unaff_x29 + -0x18);
		//       puVar2 = (undefined8 *)FUN_00551c7c(0x14cbc18);
		//       *puVar2 = uVar1;
		//       goto code_r0x00551b98;
		//     }
		//   }
		//   lVar3 = 0;
		// code_r0x00551b98:
		//   FUN_005558b0(0x14cbbe0);
		//   return lVar3;
		// }
	}

	// RVA: 0x551C34
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$OnNextClick @ 0x551C34
		// // void Menu_Turnuva__OnNextClick (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// long FUN_00551c34(long param_1,undefined8 param_2,ulong *param_3)
		//
		// {
		//   ulong auStack_20 [2];
		//
		//   auStack_20[0] = *param_3;
		//   if (auStack_20[0] < *(ulong *)(param_1 + 0x20)) {
		//     auStack_20[1] = 0;
		//     param_1 = FUN_00551db0(param_2,param_1,auStack_20);
		//   }
		//   return param_1 + 0x28;
		// }
	}

	// RVA: 0x5513B4
	public void UpdatePanelColors(string skin) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$UpdatePanelColors @ 0x5513B4
		// // void Menu_Turnuva__UpdatePanelColors (Menu_Turnuva_o* __this, System_String_o* skin, const MethodInfo* method);
		//
		// undefined8 FUN_005513b4(void)
		//
		// {
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   FUN_0053e084();
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_0053e084(unaff_x22 + (ulong)*(ushort *)(unaff_x21 + unaff_x20 * 0x14 + 0x10));
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_0053e084(unaff_x22 + (ulong)*(ushort *)(unaff_x21 + unaff_x20 * 0x14 + 0x12));
		//   il2cpp_gc_wbarrier_set_field();
		//   func_0x005fd748(&stack0x00000008);
		//   return 1;
		// }
	}

	// RVA: 0x551E60
	private void Menu_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$Menu_Click @ 0x551E60
		// // void Menu_Turnuva__Menu_Click (Menu_Turnuva_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined1  [16] FUN_00551e60(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   bool in_ZR;
		//   undefined8 unaff_x19;
		//   undefined1 auVar2 [16];
		//
		//   uVar1 = 0;
		//   if (!in_ZR) {
		//     param_1 = unaff_x19;
		//     uVar1 = unaff_x19;
		//   }
		//   auVar2._8_8_ = param_1;
		//   auVar2._0_8_ = uVar1;
		//   return auVar2;
		// }
	}

	// RVA: 0x552108
	private void StartMatch() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$StartMatch @ 0x552108
		// // void Menu_Turnuva__StartMatch (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00552108(void)
		//
		// {
		//   bool in_CY;
		//   undefined8 uVar1;
		//
		//   if (in_CY) {
		//     uVar1 = _ZNSt8_Rb_treeIPvSt4pairIKS0_lESt10_Select1stIS3_ESt4lessIS0_ESaIS3_EE24_M_get_insert_unique_posERS2_
		//                       ();
		//   }
		//   else {
		//     uVar1 = 0;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x551170
	private void CheckTournamentStatus() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$CheckTournamentStatus @ 0x551170
		// // void Menu_Turnuva__CheckTournamentStatus (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// void FUN_00551170(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x552C5C
	private DataTeam GetStatsTeam(GroupManager group, int num) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$GetStatsTeam @ 0x552C5C
		// // DataTeam_o* Menu_Turnuva__GetStatsTeam (Menu_Turnuva_o* __this, GroupManager_o* group, int32_t num, const MethodInfo* method);
		//
		// void FUN_00552c5c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x552254
	private void CreateGroups(Phase oldPhase, Phase nextPhase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$CreateGroups @ 0x552254
		// // void Menu_Turnuva__CreateGroups (Menu_Turnuva_o* __this, int32_t oldPhase, int32_t nextPhase, const MethodInfo* method);
		//
		// undefined1  [16] FUN_00552254(ulong param_1,long param_2)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long lVar3;
		//   long in_x9;
		//   ulong in_x10;
		//   long unaff_x19;
		//   ulong *unaff_x20;
		//   undefined1 auVar4 [16];
		//
		//   while (lVar2 = in_x9, lVar2 != 0) {
		//     in_x10 = *(ulong *)(lVar2 + 0x20);
		//     plVar1 = (long *)(lVar2 + 0x10);
		//     if (in_x10 <= param_1) {
		//       plVar1 = (long *)(lVar2 + 0x18);
		//     }
		//     unaff_x19 = lVar2;
		//     in_x9 = *plVar1;
		//   }
		//   lVar2 = unaff_x19;
		//   if (param_1 < in_x10) {
		//     if (unaff_x19 == *(long *)(param_2 + 0x18)) {
		//       lVar3 = 0;
		//       goto code_r0x005522a0;
		//     }
		//     lVar2 = func_0x005fa634(unaff_x19);
		//   }
		//   lVar3 = 0;
		//   if (*unaff_x20 <= *(ulong *)(lVar2 + 0x20)) {
		//     unaff_x19 = 0;
		//     lVar3 = lVar2;
		//   }
		// code_r0x005522a0:
		//   auVar4._8_8_ = unaff_x19;
		//   auVar4._0_8_ = lVar3;
		//   return auVar4;
		// }
	}

	// RVA: 0x552DA4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Turnuva$$.ctor @ 0x552DA4
		// // void Menu_Turnuva___ctor (Menu_Turnuva_o* __this, const MethodInfo* method);
		//
		// long FUN_00552da4(undefined8 param_1)
		//
		// {
		//   undefined *puVar1;
		//   long in_stack_00000008;
		//
		//   puVar1 = PTR_DAT_0142f580;
		//   if (lRam00000000014cbc50 == 0 && lRam00000000014cbc58 == 0) {
		//     lRam00000000014cbc50 = FUN_004e8e04(*(undefined8 *)(PTR_DAT_0142f580 + 0xb8),"Handle");
		//     lRam00000000014cbc58 = FUN_004e8e04(*(undefined8 *)(puVar1 + 0xb8),"safeWaitHandle");
		//   }
		//   if (lRam00000000014cbc50 == 0) {
		//     FUN_0052c210(param_1,lRam00000000014cbc58,&stack0x00000008);
		//     in_stack_00000008 = *(long *)(in_stack_00000008 + 0x10);
		//   }
		//   else {
		//     FUN_0052c210(param_1,lRam00000000014cbc50,&stack0x00000008);
		//   }
		//   return in_stack_00000008;
		// }
	}
}
