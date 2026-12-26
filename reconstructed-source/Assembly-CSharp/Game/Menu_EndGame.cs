// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3924 | Namespace: (global) | Type: Menu_EndGame
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_EndGame : BaseGUIMenu
{
	// Fields
	public static Menu_EndGame current; // 0x0
	public BitControl title; // 0x50
	public BitControl btn_lb; // 0x58
	public BitControl btn_restart; // 0x60
	public BitControl btn_again; // 0x68
	public BitControl btn_exit; // 0x70
	public BitControl score; // 0x78
	public BitControl old_score; // 0x80
	public BitControl best_score; // 0x88

	// Methods

	// RVA: 0x5376F4
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$OnAwake @ 0x5376F4
		// // void Menu_EndGame__OnAwake (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_005376f4(void)
		//
		// {
		//   undefined4 unaff_w20;
		//   long unaff_x23;
		//
		//   FUN_0055512c(0x1c);
		//   *(char *)(unaff_x23 + 0x7a4) = (char)unaff_w20;
		//   func_0x005feae8(0x14ca750);
		//   func_0x004e15e4(FUN_00537780);
		//   return unaff_w20;
		// }
	}

	// RVA: 0x537750
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$OnStart @ 0x537750
		// // void Menu_EndGame__OnStart (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00537750(void)
		//
		// {
		//   int iVar1;
		//   undefined4 in_stack_00000008;
		//
		//   iVar1 = ioctl(0,0x5413,&stack0x00000008);
		//   if (iVar1 != 0) {
		//     in_stack_00000008 = 0xffffffff;
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x53788C
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$OnShow @ 0x53788C
		// // void Menu_EndGame__OnShow (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// void FUN_0053788c(undefined4 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   int iVar1;
		//
		//   iVar1 = FUN_00537748();
		//   if (iVar1 != -1) {
		//     iRam00000000014ca758 = iVar1;
		//   }
		//   if (pcRam00000000014ca7f0 < (code *)0x2) {
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x005378f8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam00000000014ca7f0)(param_1,param_2,param_3);
		//   return;
		// }
	}

	// RVA: 0x5378F8
	private void Lb_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$Lb_Click @ 0x5378F8
		// // void Menu_EndGame__Lb_Click (Menu_EndGame_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005378f8(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x005378f8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x537944
	private void Restart_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$Restart_Click @ 0x537944
		// // void Menu_EndGame__Restart_Click (Menu_EndGame_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00537944(void)
		//
		// {
		//   long unaff_x29;
		//
		//   func_0x005feae8();
		//   func_0x005fd748(unaff_x29 + -0x18);
		//   func_0x005fd504(&stack0x00000010);
		//   func_0x005feae8();
		//   func_0x005fd748(&stack0x00000010);
		//   return;
		// }
	}

	// RVA: 0x5379B4
	private void Again_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$Again_Click @ 0x5379B4
		// // void Menu_EndGame__Again_Click (Menu_EndGame_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005379b4(undefined8 param_1)
		//
		// {
		//   func_0x005fd748();
		//   func_0x005fd748();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x537A2C
	private void Exit_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$Exit_Click @ 0x537A2C
		// // void Menu_EndGame__Exit_Click (Menu_EndGame_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_00537a2c(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined4 unaff_w19;
		//   undefined8 uVar3;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long lVar4;
		//   long unaff_x23;
		//   long unaff_x29;
		//   undefined1 auStack_4 [4];
		//
		//   memcpy();
		//   *(undefined1 *)(unaff_x23 + unaff_x22) = 0;
		//   lVar2 = dlopen();
		//   *(long *)(unaff_x29 + -0x28) = lVar2;
		//   if (lVar2 == 0) {
		//     lVar2 = FUN_00537b70();
		//     *(long *)(unaff_x29 + -0x28) = lVar2;
		//     if (lVar2 != 0) goto code_r0x00537a68;
		//     lVar4 = *(long *)(unaff_x21 + 8);
		//     lVar2 = lVar4 + -4;
		//     iVar1 = strncmp(unaff_x23 + lVar2,".dll",4);
		//     if (iVar1 != 0) {
		//       FUN_005558a8(0x14ca840);
		//       uVar3 = 0;
		//       goto code_r0x00537a88;
		//     }
		//     lVar4 = (long)&stack0x00000000 - (lVar4 + 0xcU & 0xfffffffffffffff0);
		//     memcpy(lVar4);
		//     *(undefined1 *)(lVar4 + lVar2) = 0;
		//     lVar2 = FUN_00537b70(lVar4,unaff_w19);
		//     *(long *)(unaff_x29 + -0x28) = lVar2;
		//     FUN_005558a8(0x14ca840);
		//     if (lVar2 == 0) {
		//       uVar3 = 0;
		//       goto code_r0x00537a88;
		//     }
		//   }
		//   else {
		// code_r0x00537a68:
		//     FUN_005558a8(0x14ca840);
		//   }
		//   _ZNSt8_Rb_treeIPvS0_St9_IdentityIS0_ESt4lessIS0_ESaIS0_EE16_M_insert_uniqueERKS0_
		//             (0x14ca810,unaff_x29 + -0x28);
		//   uVar3 = *(undefined8 *)(unaff_x29 + -0x28);
		// code_r0x00537a88:
		//   FUN_005558b0(0x14ca840);
		//   return uVar3;
		// }
	}

	// RVA: 0x537A9C
	public void ShowGameOver() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$ShowGameOver @ 0x537A9C
		// // void Menu_EndGame__ShowGameOver (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// void FUN_00537a9c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x537DB8
	public void ShowGameEnd() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$ShowGameEnd @ 0x537DB8
		// // void Menu_EndGame__ShowGameEnd (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00537db8(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x22;
		//   long unaff_x29;
		//
		//   if (-1 < *(int *)(param_1 + -8)) {
		//     func_0x005fe354(unaff_x29 + -0x28);
		//     param_1 = *(long *)(unaff_x29 + -0x28);
		//   }
		//   *(undefined1 *)(param_1 + unaff_x22) = 0x41;
		//   uVar1 = dlsym();
		//   func_0x005fd748(unaff_x29 + -0x28);
		//   return uVar1;
		// }
	}

	// RVA: 0x537BD8
	private void UpdateStat() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$UpdateStat @ 0x537BD8
		// // void Menu_EndGame__UpdateStat (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// long FUN_00537bd8(void)
		//
		// {
		//   long lVar1;
		//   undefined4 unaff_w19;
		//   long unaff_x21;
		//   long unaff_x23;
		//   undefined8 in_stack_00000018;
		//
		//   while( true ) {
		//     lVar1 = dlopen(in_stack_00000018,unaff_w19);
		//     func_0x005fd748(&stack0x00000018);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     unaff_x23 = unaff_x23 + 1;
		//     if (6 < unaff_x23) break;
		//     func_0x005fea58(&stack0x00000008,unaff_x21 + 0x10);
		//     strlen();
		//     func_0x005fdc38(&stack0x00000008);
		//     FUN_004ec708(&stack0x00000018,&stack0x00000008,unaff_x21 + 0x18);
		//     func_0x005fd748(&stack0x00000008);
		//     unaff_x21 = unaff_x21 + 0x10;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x537F04
	public void SaveScore() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$SaveScore @ 0x537F04
		// // void Menu_EndGame__SaveScore (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// undefined1  [16] FUN_00537f04(undefined8 param_1,long param_2,undefined8 param_3)
		//
		// {
		//   undefined1 auVar1 [16];
		//
		//   if (param_2 != 0) {
		//     param_3 = _ZNSt8_Rb_treeIPvS0_St9_IdentityIS0_ESt4lessIS0_ESaIS0_EE10_M_insert_EPSt18_Rb_tree_node_baseS8_RKS0_
		//                         ();
		//     param_2 = 1;
		//   }
		//   auVar1._8_8_ = param_2;
		//   auVar1._0_8_ = param_3;
		//   return auVar1;
		// }
	}

	// RVA: 0x5380D0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndGame$$.ctor @ 0x5380D0
		// // void Menu_EndGame___ctor (Menu_EndGame_o* __this, const MethodInfo* method);
		//
		// void FUN_005380d0(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//
		//   if (iRam0000000001462758 != 0) {
		//     do {
		//       if (iRam0000000001462758 == 1) {
		//         FUN_0055319c(0x1462758,0,1);
		//       }
		//       else {
		//         if (iRam0000000001462758 != 2) {
		//           do {
		//                     /* WARNING: Do nothing block with infinite loop */
		//           } while( true );
		//         }
		//         uVar2 = FUN_00500e58();
		//         if ((uVar2 & 1) != 0) {
		//           return;
		//         }
		//         iVar1 = FUN_0055319c(0x1462758,0,2);
		//         if (iVar1 == 2) {
		//           lVar3 = FUN_00514564(FUN_00538174,0,1,0x40000);
		//           if (lVar3 != 0) {
		//             return;
		//           }
		//           iRam0000000001462758 = 2;
		//           return;
		//         }
		//       }
		//     } while (iRam0000000001462758 != 0);
		//   }
		//   return;
		// }
	}
}
