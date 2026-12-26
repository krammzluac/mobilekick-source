// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3931 | Namespace: (global) | Type: Menu_KupaBaslat
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_KupaBaslat : BaseGUIMenu
{
	// Fields
	public static Menu_KupaBaslat current; // 0x0
	public GridController grid; // 0x50
	public BitControl btn_n; // 0x58
	public BitControl btn_b; // 0x60
	private DataOrg _org; // 0x68
	private DataTeam _myTeam; // 0x70
	private List<DataTeam> _teams; // 0x78
	private int _limit; // 0x80
	private int _start; // 0x84
	private GridRow _selRow; // 0x88

	// Methods

	// RVA: 0x53D8FC
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$OnAwake @ 0x53D8FC
		// // void Menu_KupaBaslat__OnAwake (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_0053d8fc(void)
		//
		// {
		//   func_0x005fdc8c();
		//   return;
		// }
	}

	// RVA: 0x53D958
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$OnStart @ 0x53D958
		// // void Menu_KupaBaslat__OnStart (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053d958(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   uint uVar2;
		//   long in_x9;
		//   long *unaff_x19;
		//   uint *unaff_x20;
		//   long unaff_x21;
		//
		//   uVar1 = 5;
		//   if ((((uint)(param_1 >> 0x10) & 0xffff) < 0x11) &&
		//      (uVar2 = (uint)param_1, (uVar2 & 0xfffff800) != 0xd800)) {
		//     if (uVar2 < 0x80) {
		//       if (in_x9 != 1) goto code_r0x0053da50;
		//     }
		//     else if (uVar2 < 0x800) {
		//       if (in_x9 != 2) {
		// code_r0x0053da50:
		//         uVar1 = 4;
		//         goto code_r0x0053da7c;
		//       }
		//     }
		//     else if (((param_1 & 0xffff0000) == 0) && (in_x9 != 3)) goto code_r0x0053da50;
		//     *unaff_x20 = uVar2;
		//     uVar1 = 0;
		//     *unaff_x19 = *unaff_x19 + 1;
		//   }
		//   else {
		// code_r0x0053da7c:
		//     *unaff_x19 = unaff_x21;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x53DAA8
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$OnShow @ 0x53DAA8
		// // void Menu_KupaBaslat__OnShow (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053daa8(long param_1,long *param_2,byte *param_3,uint *param_4)
		//
		// {
		//   byte *pbVar1;
		//
		//   pbVar1 = (byte *)(param_1 + 1);
		//   *param_2 = (long)pbVar1;
		//   if (pbVar1 == param_3) {
		//     return 1;
		//   }
		//   if ((*pbVar1 & 0xc0) == 0x80) {
		//     *param_4 = (*param_4 & 0xf) << 0xc | (*pbVar1 & 0x3f) << 6;
		//     pbVar1 = (byte *)(*param_2 + 1);
		//     *param_2 = (long)pbVar1;
		//     if (pbVar1 == param_3) {
		//       return 1;
		//     }
		//     if ((*pbVar1 & 0xc0) == 0x80) {
		//       *param_4 = *param_4 + (*pbVar1 & 0x3f);
		//       return 0;
		//     }
		//   }
		//   return 3;
		// }
	}

	// RVA: 0x53DE60
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$OnBackClick @ 0x53DE60
		// // void Menu_KupaBaslat__OnBackClick (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_0053de60(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53DEDC
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$OnNextClick @ 0x53DEDC
		// // void Menu_KupaBaslat__OnNextClick (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// int FUN_0053dedc(int *param_1,int param_2)
		//
		// {
		//   int iVar1;
		//   char cVar2;
		//   bool bVar3;
		//
		//   do {
		//     ClearExclusiveLocal();
		//     iVar1 = *param_1;
		//     while (*param_1 == iVar1) {
		//       cVar2 = '\x01';
		//       bVar3 = (bool)ExclusiveMonitorPass(param_1,0x10);
		//       if (bVar3) {
		//         *param_1 = param_2;
		//         cVar2 = ExclusiveMonitorsStatus();
		//       }
		//       if (cVar2 == '\0') {
		//         return iVar1;
		//       }
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x53E3AC
	private void Btn_n1_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$Btn_n1_MouseClick @ 0x53E3AC
		// // void Menu_KupaBaslat__Btn_n1_MouseClick (Menu_KupaBaslat_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053e3ac(undefined8 param_1)
		//
		// {
		//   long unaff_x21;
		//   undefined8 uStack0000000000000008;
		//
		//   uStack0000000000000008 = param_1;
		//   FUN_0053e4a4(*(undefined8 *)(unaff_x21 + 0x9a0));
		//   FUN_005558b0(0x14ca998);
		//   return;
		// }
	}

	// RVA: 0x53E444
	private void Btn_b1_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$Btn_b1_MouseClick @ 0x53E444
		// // void Menu_KupaBaslat__Btn_b1_MouseClick (Menu_KupaBaslat_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// bool FUN_0053e444(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   bool bVar3;
		//   undefined8 *unaff_x19;
		//   long unaff_x20;
		//   undefined8 uStack0000000000000008;
		//   undefined8 in_stack_00000018;
		//   long in_stack_00000020;
		//
		//   uStack0000000000000008 = param_1;
		//   FUN_0053ef24();
		//   lVar1 = *(long *)(unaff_x20 + 0x58);
		//   lVar2 = *(long *)(unaff_x20 + 0x60);
		//   FUN_0053f0cc(&stack0x00000018);
		//   bVar3 = in_stack_00000020 != lVar1 + lVar2 * 0x20;
		//   if (bVar3) {
		//     *unaff_x19 = *(undefined8 *)
		//                   (*(long *)(unaff_x20 + 0x88) + *(long *)(in_stack_00000020 + 0x18) * 8);
		//   }
		//   return bVar3;
		// }
	}

	// RVA: 0x53DBD4
	private void LoadTeams(GridController grid, int start) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$LoadTeams @ 0x53DBD4
		// // void Menu_KupaBaslat__LoadTeams (Menu_KupaBaslat_o* __this, GridController_o* grid, int32_t start, const MethodInfo* method);
		//
		// void FUN_0053dbd4(undefined8 param_1,undefined8 param_2,undefined4 *param_3)
		//
		// {
		//   undefined4 in_w8;
		//
		//   *param_3 = in_w8;
		//   return;
		// }
	}

	// RVA: 0x53E558
	private void Row_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$Row_MouseClick @ 0x53E558
		// // void Menu_KupaBaslat__Row_MouseClick (Menu_KupaBaslat_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_0053e558(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   undefined8 unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 unaff_x25;
		//   undefined4 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   long lStack0000000000000038;
		//   long in_stack_00000040;
		//
		//   lStack0000000000000038 = *(long *)(unaff_x20 + 0x90) << 3;
		//   FUN_005336a0(param_1,&stack0x00000028);
		//   FUN_00533690(*(undefined8 *)(unaff_x20 + 0x88));
		//   *(undefined8 *)(unaff_x20 + 0x88) = unaff_x22;
		//   *(undefined8 *)(unaff_x20 + 0x90) = unaff_x25;
		//   lVar1 = *unaff_x23;
		//   lVar2 = *unaff_x24;
		//   in_stack_00000030 = *unaff_x21;
		//   lStack0000000000000038 = unaff_x21[1];
		//   in_stack_00000028 = 0;
		//   in_stack_00000040 = lVar1 - lVar2;
		//   FUN_0053f168();
		//   FUN_0053f280(&stack0x00000008);
		//   *(undefined8 *)(*(long *)(unaff_x20 + 0x88) + (lVar1 - lVar2) * 8) = unaff_x19;
		//   return 1;
		// }
	}

	// RVA: 0x53E718
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$NewRowAdded @ 0x53E718
		// // void Menu_KupaBaslat__NewRowAdded (Menu_KupaBaslat_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0053e718(void)
		//
		// {
		//   _ZdlPv();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x53DF48
	private void CreatePlayoff() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$CreatePlayoff @ 0x53DF48
		// // void Menu_KupaBaslat__CreatePlayoff (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// int FUN_0053df48(int *param_1)
		//
		// {
		//   int iVar1;
		//   char cVar2;
		//   bool bVar3;
		//   int in_w8;
		//
		//   do {
		//     iVar1 = *param_1;
		//     while (*param_1 == iVar1) {
		//       cVar2 = '\x01';
		//       bVar3 = (bool)ExclusiveMonitorPass(param_1,0x10);
		//       if (bVar3) {
		//         *param_1 = in_w8;
		//         cVar2 = ExclusiveMonitorsStatus();
		//       }
		//       if (cVar2 == '\0') {
		//         return iVar1;
		//       }
		//     }
		//     ClearExclusiveLocal();
		//   } while( true );
		// }
	}

	// RVA: 0x53E8F4
	private void DoStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$DoStart @ 0x53E8F4
		// // void Menu_KupaBaslat__DoStart (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_0053e8f4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53EAB0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_KupaBaslat$$.ctor @ 0x53EAB0
		// // void Menu_KupaBaslat___ctor (Menu_KupaBaslat_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// void FUN_0053eab0(undefined8 param_1,long param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_x9;
		//   undefined8 uVar2;
		//   undefined8 *in_x10;
		//   undefined8 *in_x11;
		//   undefined1 auVar3 [16];
		//   undefined1 auVar4 [16];
		//   float fVar5;
		//   float fVar6;
		//
		//   *(undefined8 *)(param_3 + 0x60) = in_x9;
		//   uVar2 = *(undefined8 *)(param_2 + 0x68);
		//   *(undefined8 *)(param_2 + 0x68) = param_1;
		//   uVar1 = _UNK_00f10068;
		//   *(undefined8 *)(param_3 + 0x68) = uVar2;
		//   auVar3._8_8_ = *in_x10;
		//   auVar3._0_8_ = *in_x10;
		//   *(undefined1 *)(param_2 + 0x80) = 0;
		//   auVar3 = NEON_ucvtf(auVar3,8);
		//   fVar5 = (float)uVar1;
		//   fVar6 = (float)((ulong)uVar1 >> 0x20);
		//   *(long *)(param_2 + 0x78) = (long)((float)auVar3._8_8_ * fVar6);
		//   *(long *)(param_2 + 0x70) = (long)((float)auVar3._0_8_ * fVar5);
		//   auVar4._8_8_ = *in_x11;
		//   auVar4._0_8_ = *in_x11;
		//   *(undefined1 *)(param_3 + 0x80) = 0;
		//   auVar3 = NEON_ucvtf(auVar4,8);
		//   *(long *)(param_3 + 0x78) = (long)((float)auVar3._8_8_ * fVar6);
		//   *(long *)(param_3 + 0x70) = (long)((float)auVar3._0_8_ * fVar5);
		//   return;
		// }
	}
}
