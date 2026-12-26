// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3939 | Namespace: (global) | Type: Menu_MacSonu
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_MacSonu : BaseGUIMenu
{
	// Fields
	public static Menu_MacSonu current; // 0x0
	public BitControl pnl_score; // 0x50
	public BitControl btn_next; // 0x58
	public BitControl btn_again; // 0x60
	public GridController grid1; // 0x68
	public GridController grid2; // 0x70
	private int _score; // 0x78

	// Methods

	// RVA: 0x541238
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$OnAwake @ 0x541238
		// // void Menu_MacSonu__OnAwake (Menu_MacSonu_o* __this, const MethodInfo* method);
		//
		// bool FUN_00541238(ulong param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   ushort *puVar5;
		//   int unaff_w20;
		//   long unaff_x21;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   int iVar6;
		//   ulong unaff_x25;
		//   char *in_stack_00000008;
		//   char *in_stack_00000018;
		//
		// code_r0x00541238:
		//   iVar6 = (int)unaff_x25;
		//   if ((uint)param_1 < unaff_w22) goto code_r0x0054124c;
		//   puVar5 = (ushort *)(unaff_x23 + param_1 * 2 + unaff_x24);
		//   do {
		//     iVar6 = (int)unaff_x25;
		//     param_1 = (ulong)*puVar5;
		// code_r0x0054124c:
		//     if (iVar6 != (int)param_1) {
		//       return false;
		//     }
		//     if ((*in_stack_00000018 == '\0') || (*in_stack_00000008 == '\0')) {
		//       return *in_stack_00000018 == '\0' && *in_stack_00000008 == '\0';
		//     }
		//     uVar3 = FUN_0053dbec(&stack0x00000018);
		//     if (uVar3 < 0x10000) {
		//       unaff_x25 = 0;
		//     }
		//     else {
		//       unaff_x25 = (ulong)(uVar3 & 0x3ff | 0xdc00);
		//       uVar3 = unaff_w20 + (uVar3 >> 10);
		//     }
		//     uVar4 = FUN_0053dbec(&stack0x00000008);
		//     if (uVar4 < 0x10000) {
		//       param_1 = 0;
		//     }
		//     else {
		//       param_1 = (ulong)(uVar4 & 0x3ff | 0xdc00);
		//       uVar4 = unaff_w20 + (uVar4 >> 10);
		//     }
		//     uVar2 = (ushort)uVar4;
		//     uVar1 = uVar3 & 0xffff;
		//     if ((uVar3 >> 4 & 0xfff) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + (ulong)uVar1 * 2);
		// code_r0x005411c0:
		//       uVar3 = (uint)*puVar5;
		//     }
		//     else if (unaff_w22 <= uVar1) {
		//       puVar5 = (ushort *)(unaff_x23 + (ulong)uVar1 * 2 + unaff_x24);
		//       goto code_r0x005411c0;
		//     }
		//     uVar1 = uVar4 & 0xffff;
		//     if ((uVar4 >> 4 & 0xfff) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + (ulong)uVar1 * 2);
		// code_r0x005411ec:
		//       uVar2 = *puVar5;
		//     }
		//     else if (unaff_w22 <= uVar1) {
		//       puVar5 = (ushort *)(unaff_x23 + (ulong)uVar1 * 2 + unaff_x24);
		//       goto code_r0x005411ec;
		//     }
		//     if ((uVar3 & 0xffff) != (uint)uVar2) {
		//       return false;
		//     }
		//     if ((uint)(unaff_x25 >> 4) < 0x24d) {
		//       puVar5 = (ushort *)(unaff_x21 + unaff_x25 * 2);
		// code_r0x00541220:
		//       unaff_x25 = (ulong)*puVar5;
		//     }
		//     else if (unaff_w22 <= (uint)unaff_x25) {
		//       puVar5 = (ushort *)(unaff_x23 + unaff_x25 * 2 + unaff_x24);
		//       goto code_r0x00541220;
		//     }
		//     if (0x24c < (uint)(param_1 >> 4)) goto code_r0x00541238;
		//     puVar5 = (ushort *)(unaff_x21 + param_1 * 2);
		//   } while( true );
		// }
	}

	// RVA: 0x541294
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$OnStart @ 0x541294
		// // void Menu_MacSonu__OnStart (Menu_MacSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_00541294(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x541398
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$OnShow @ 0x541398
		// // void Menu_MacSonu__OnShow (Menu_MacSonu_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00541398(undefined8 param_1,undefined8 param_2,long param_3)
		//
		// {
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   FUN_005415c0(param_1,8,param_3 + 0xc1f);
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 0xba,10,&UNK_00f6fc1f);
		//   il2cpp_gc_wbarrier_set_field();
		//   il2cpp_string_new(&UNK_00f6fc1f + *(ushort *)(unaff_x22 + unaff_x21 * 0x108));
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 6,7,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 0x14,7,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 0x22,7,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 0x30,0xd,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 100,0xd,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 0x4a,0xd,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   FUN_005415c0(unaff_x22 + unaff_x21 * 0x108 + 0x7e,0xd,"");
		//   il2cpp_gc_wbarrier_set_field();
		//   func_0x005fd748(&stack0x00000008);
		//   return 1;
		// }
	}

	// RVA: 0x541C3C
	public void LoadPlayers(GridController grid, Team team) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$LoadPlayers @ 0x541C3C
		// // void Menu_MacSonu__LoadPlayers (Menu_MacSonu_o* __this, GridController_o* grid, Team_o* team, const MethodInfo* method);
		//
		// byte FUN_00541c3c(long param_1,undefined8 *param_2,undefined8 *param_3)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   undefined8 *puVar7;
		//   ulong *puVar8;
		//   byte bVar9;
		//   int iVar10;
		//   ulong uVar11;
		//   undefined8 uStack_70;
		//   undefined8 uStack_68;
		//
		//   lVar3 = FUN_004e926c();
		//   if (lVar3 == 0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_004e926c(param_1);
		//     lVar3 = lVar3 + -1;
		//   }
		//   puVar1 = PTR_DAT_0142f580;
		//   uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 0x68),lVar3);
		//   *param_2 = uVar4;
		//   uVar4 = FUN_0053319c(*(undefined8 *)(puVar1 + 0x88),lVar3);
		//   *param_3 = uVar4;
		//   if (*(long *)(param_1 + 0x60) != 0) {
		//     param_1 = FUN_00531498();
		//   }
		//   uStack_70 = 0;
		//   puVar5 = (undefined8 *)FUN_004e8d30(param_1,&uStack_70);
		//   if (puVar5 == (undefined8 *)0x0) {
		//     bVar9 = 1;
		//   }
		//   else {
		//     iVar10 = 0;
		//     bVar9 = 1;
		//     uVar11 = 0;
		//     do {
		//       while ((iVar2 = strcmp("value__",*puVar5), iVar2 != 0 &&
		//              (uVar6 = FUN_0052c54c(puVar5), (uVar6 & 1) == 0))) {
		//         puVar7 = (undefined8 *)FUN_00533298(*param_3,8,(long)iVar10);
		//         FUN_0052c1ec(puVar5);
		//         uVar4 = FUN_0053e084();
		//         *puVar7 = uVar4;
		//         uStack_68 = 0;
		//         puVar8 = (ulong *)FUN_004eb614(puVar5,&uStack_68);
		//         lVar3 = FUN_004e8c3c(param_1);
		//         switch(*(undefined1 *)(lVar3 + 10)) {
		//         case 3:
		//         case 7:
		//           uVar6 = (ulong)(ushort)*puVar8;
		//           break;
		//         case 4:
		//           uVar6 = (ulong)(char)*puVar8;
		//           break;
		//         case 5:
		//           uVar6 = (ulong)(byte)*puVar8;
		//           break;
		//         case 6:
		//           uVar6 = (ulong)(short)*puVar8;
		//           break;
		//         case 8:
		//           uVar6 = (ulong)(int)(uint)*puVar8;
		//           break;
		//         case 9:
		//           uVar6 = (ulong)(uint)*puVar8;
		//           break;
		//         case 10:
		//         case 0xb:
		//           uVar6 = *puVar8;
		//           break;
		//         default:
		//           uVar6 = 0;
		//         }
		//         puVar8 = (ulong *)FUN_00533298(*param_2,8,(long)iVar10);
		//         *puVar8 = uVar6;
		//         bVar9 = bVar9 & uVar11 <= uVar6;
		//         iVar10 = iVar10 + 1;
		//         puVar5 = (undefined8 *)FUN_004e8d30(param_1,&uStack_70);
		//         uVar11 = uVar6;
		//         if (puVar5 == (undefined8 *)0x0) {
		//           return bVar9;
		//         }
		//       }
		//       puVar5 = (undefined8 *)FUN_004e8d30(param_1,&uStack_70);
		//     } while (puVar5 != (undefined8 *)0x0);
		//   }
		//   return bVar9;
		// }
	}

	// RVA: 0x541DF0
	private Dictionary<string, object> CreateRow(BasePlayerController p) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$CreateRow @ 0x541DF0
		// // System_Collections_Generic_Dictionary_string__object__o* Menu_MacSonu__CreateRow (Menu_MacSonu_o* __this, BasePlayerController_o* p, const MethodInfo* method);
		//
		// byte FUN_00541df0(long param_1)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong *puVar5;
		//   long lVar6;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   ulong unaff_x25;
		//   byte unaff_w26;
		//   int unaff_w27;
		//   undefined8 in_stack_00000008;
		//
		//   while (param_1 != 0) {
		//     while ((iVar1 = strcmp(), iVar1 == 0 || (uVar2 = FUN_0052c54c(param_1), (uVar2 & 1) != 0))) {
		//       param_1 = FUN_004e8d30();
		//       if (param_1 == 0) goto code_r0x00541e04;
		//     }
		//     puVar3 = (undefined8 *)FUN_00533298(*unaff_x19,8,(long)unaff_w27);
		//     FUN_0052c1ec(param_1);
		//     uVar4 = FUN_0053e084();
		//     *puVar3 = uVar4;
		//     in_stack_00000008 = 0;
		//     puVar5 = (ulong *)FUN_004eb614(param_1,&stack0x00000008);
		//     lVar6 = FUN_004e8c3c();
		//     switch(*(undefined1 *)(lVar6 + 10)) {
		//     case 3:
		//     case 7:
		//       uVar2 = (ulong)(ushort)*puVar5;
		//       break;
		//     case 4:
		//       uVar2 = (ulong)(char)*puVar5;
		//       break;
		//     case 5:
		//       uVar2 = (ulong)(byte)*puVar5;
		//       break;
		//     case 6:
		//       uVar2 = (ulong)(short)*puVar5;
		//       break;
		//     case 8:
		//       uVar2 = (ulong)(int)(uint)*puVar5;
		//       break;
		//     case 9:
		//       uVar2 = (ulong)(uint)*puVar5;
		//       break;
		//     case 10:
		//     case 0xb:
		//       uVar2 = *puVar5;
		//       break;
		//     default:
		//       uVar2 = 0;
		//     }
		//     puVar5 = (ulong *)FUN_00533298(*unaff_x20,8,(long)unaff_w27);
		//     *puVar5 = uVar2;
		//     unaff_w26 = unaff_w26 & unaff_x25 <= uVar2;
		//     unaff_w27 = unaff_w27 + 1;
		//     param_1 = FUN_004e8d30();
		//     unaff_x25 = uVar2;
		//   }
		// code_r0x00541e04:
		//   return unaff_w26 & 1;
		// }
	}

	// RVA: 0x5421B8
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$NewRowAdded @ 0x5421B8
		// // void Menu_MacSonu__NewRowAdded (Menu_MacSonu_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_005421b8(void)
		//
		// {
		//   long unaff_x20;
		//
		//   func_0x005fd748(&stack0x00000010);
		//   if (*(long *)(*(long *)(unaff_x20 + 0x9f8) + -0x18) == 0) {
		//     func_0x005fd504();
		//   }
		//   else {
		//     func_0x005fea58();
		//   }
		//   return;
		// }
	}

	// RVA: 0x5423F8
	private void Next_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$Next_Click @ 0x5423F8
		// // void Menu_MacSonu__Next_Click (Menu_MacSonu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005423f8(long param_1,undefined8 param_2,undefined4 param_3)
		//
		// {
		//   long lVar1;
		//   undefined1 *puVar2;
		//
		//   FUN_00533db8(param_2,param_3,&stack0x0000000c);
		//   lVar1 = 0;
		//   puVar2 = &stack0x0000001f;
		//   do {
		//     *(undefined1 *)(param_1 + lVar1) = *puVar2;
		//     lVar1 = lVar1 + 1;
		//     puVar2 = puVar2 + -1;
		//   } while (lVar1 != 8);
		//   return;
		// }
	}

	// RVA: 0x542C60
	private void Again_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$Again_Click @ 0x542C60
		// // void Menu_MacSonu__Again_Click (Menu_MacSonu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00542c60(long param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   byte *pbVar4;
		//   int iVar5;
		//   uint uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x24;
		//   long lVar8;
		//   byte bVar9;
		//
		//   il2cpp_array_new_specific(param_2,*(undefined1 *)(param_1 + 0x4a));
		//   il2cpp_gc_wbarrier_set_field();
		//   il2cpp_array_new_specific
		//             (uRam00000000014caa28,*(undefined1 *)(*(long *)(unaff_x20 + 0x10) + 0x4a));
		//   il2cpp_gc_wbarrier_set_field();
		//   *(undefined8 *)(unaff_x24 + 0x48) = 0;
		//   *(undefined4 *)(unaff_x24 + 0x50) = 0;
		//   lVar1 = FUN_00551560((ulong)*(byte *)(*(long *)(unaff_x20 + 0x10) + 0x4a) << 3,8);
		//   lVar7 = *(long *)(unaff_x20 + 0x10);
		//   if (*(char *)(lVar7 + 0x4a) == '\0') {
		//     bVar9 = 0;
		//   }
		//   else {
		//     iVar5 = 0;
		//     do {
		//       *(undefined8 *)(lVar1 + (long)iVar5 * 8) =
		//            *(undefined8 *)(*(long *)(lVar7 + 0x28) + (long)iVar5 * 0x18);
		//       lVar7 = *(long *)(unaff_x20 + 0x10);
		//       iVar5 = iVar5 + 1;
		//       bVar9 = *(byte *)(lVar7 + 0x4a);
		//     } while (iVar5 < (int)(uint)bVar9);
		//   }
		//   il2cpp_array_new_specific(uRam00000000014caa30,bVar9);
		//   il2cpp_gc_wbarrier_set_field();
		//   if (*(char *)(*(long *)(unaff_x20 + 0x10) + 0x4a) != '\0') {
		//     iVar5 = 0;
		//     do {
		//       uVar2 = FUN_0053e084(*(undefined8 *)(lVar1 + (long)iVar5 * 8));
		//       puVar3 = (undefined8 *)FUN_00533298(*(undefined8 *)(unaff_x24 + 0x20),8,(long)iVar5);
		//       *puVar3 = uVar2;
		//       lVar7 = *(long *)(unaff_x20 + 0x10);
		//       iVar5 = iVar5 + 1;
		//     } while (iVar5 < (int)(uint)*(byte *)(lVar7 + 0x4a));
		//     if (*(byte *)(lVar7 + 0x4a) != 0) {
		//       iVar5 = 0;
		//       do {
		//         lVar8 = (long)iVar5;
		//         uVar6 = *(uint *)(*(long *)(*(long *)(lVar7 + 0x28) + (long)iVar5 * 0x18 + 0x10) + 8);
		//         if ((uVar6 >> 0x1e & 1) == 0) {
		//           bVar9 = (byte)(((uVar6 & 2) >> 1) << 2) | 1;
		//         }
		//         else {
		//           if (unaff_x19 != 0) {
		//             puVar3 = (undefined8 *)FUN_00533298();
		//             uVar2 = *puVar3;
		//             puVar3 = (undefined8 *)FUN_00533298(*(undefined8 *)(unaff_x24 + 0x18),8,lVar8);
		//             *puVar3 = uVar2;
		//             uVar6 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) + lVar8 * 0x18
		//                                        + 0x10) + 8);
		//           }
		//           bVar9 = (byte)(uVar6 >> 1) & 1 ^ 3;
		//         }
		//         pbVar4 = (byte *)FUN_00533298(*(undefined8 *)(unaff_x24 + 0x28),1,lVar8);
		//         *pbVar4 = bVar9;
		//         lVar7 = *(long *)(unaff_x20 + 0x10);
		//         iVar5 = iVar5 + 1;
		//       } while (iVar5 < (int)(uint)*(byte *)(lVar7 + 0x4a));
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0055158c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam0000000001462a88)(lVar1);
		//   return;
		// }
	}

	// RVA: 0x541700
	private void BuildAndShowScores() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$BuildAndShowScores @ 0x541700
		// // void Menu_MacSonu__BuildAndShowScores (Menu_MacSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_00541700(void)
		//
		// {
		//   int iVar1;
		//   long *in_stack_00000008;
		//
		//   iVar1 = FUN_00541754();
		//   if (-1 < iVar1) {
		//     (**(code **)(*in_stack_00000008 + 0x18))();
		//   }
		//   return;
		// }
	}

	// RVA: 0x542500
	private void SaveGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$SaveGame @ 0x542500
		// // void Menu_MacSonu__SaveGame (Menu_MacSonu_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00542500(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   undefined8 *unaff_x19;
		//   undefined1 *unaff_x20;
		//   undefined1 *unaff_x21;
		//   long unaff_x29;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 in_stack_00000058;
		//   undefined1 uStack0000000000000060;
		//   undefined4 uStack0000000000000064;
		//   undefined4 uStack0000000000000068;
		//   undefined4 uStack000000000000006c;
		//   undefined2 uStack0000000000000070;
		//   undefined2 uStack0000000000000072;
		//   undefined2 uStack0000000000000074;
		//   undefined2 uStack0000000000000076;
		//
		//   lVar1 = func_0x005fdde0(unaff_x29 + -0x18,"Version",0,7);
		//   if (lVar1 != -1) {
		//     *unaff_x21 = 1;
		//   }
		//   if (unaff_x20 != (undefined1 *)0x0) {
		//     *unaff_x20 = 0;
		//     lVar1 = func_0x005fdde0(unaff_x29 + -0x18,"PublicKeyToken",0,0xe);
		//     if (lVar1 != -1) {
		//       *unaff_x20 = 1;
		//     }
		//   }
		//   uVar2 = FUN_0053d798(in_stack_00000038);
		//   *unaff_x19 = uVar2;
		//   uVar3 = FUN_005412c0(in_stack_00000040,"neutral");
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = FUN_0053d798(in_stack_00000040);
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   unaff_x19[1] = uVar2;
		//   uVar2 = FUN_0053d798(in_stack_00000048);
		//   unaff_x19[3] = uVar2;
		//   *(undefined1 *)(unaff_x19 + 6) = uStack0000000000000060;
		//   unaff_x19[5] = in_stack_00000058;
		//   unaff_x19[4] = in_stack_00000050;
		//   *(undefined4 *)((long)unaff_x19 + 0x34) = uStack0000000000000064;
		//   *(undefined4 *)(unaff_x19 + 7) = uStack0000000000000068;
		//   *(undefined4 *)((long)unaff_x19 + 0x3c) = uStack000000000000006c;
		//   *(undefined2 *)(unaff_x19 + 8) = uStack0000000000000070;
		//   *(undefined2 *)((long)unaff_x19 + 0x42) = uStack0000000000000072;
		//   *(undefined2 *)((long)unaff_x19 + 0x44) = uStack0000000000000074;
		//   *(undefined2 *)((long)unaff_x19 + 0x46) = uStack0000000000000076;
		//   FUN_005164cc(&stack0x00000028);
		//   func_0x005fd748(unaff_x29 + -0x18);
		//   return 1;
		// }
	}

	// RVA: 0x542CF4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$.ctor @ 0x542CF4
		// // void Menu_MacSonu___ctor (Menu_MacSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_00542cf4(undefined8 param_1,uint param_2)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   byte *pbVar3;
		//   int in_w8;
		//   uint uVar4;
		//   long lVar5;
		//   long in_x9;
		//   int in_w10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   long unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x24;
		//   long lVar6;
		//   int iVar7;
		//   byte bVar8;
		//
		//   for (; in_w8 < (int)param_2; in_w8 = in_w8 + 1) {
		//     *(undefined8 *)(unaff_x22 + (long)in_w8 * 8) =
		//          *(undefined8 *)(*(long *)(in_x9 + 0x28) + (long)in_w8 * (long)in_w10);
		//     in_x9 = *(long *)(unaff_x20 + 0x10);
		//     param_2 = (uint)*(byte *)(in_x9 + 0x4a);
		//   }
		//   il2cpp_array_new_specific(uRam00000000014caa30);
		//   il2cpp_gc_wbarrier_set_field();
		//   if (*(char *)(*(long *)(unaff_x20 + 0x10) + 0x4a) != '\0') {
		//     iVar7 = 0;
		//     do {
		//       uVar1 = FUN_0053e084(*(undefined8 *)(unaff_x22 + (long)iVar7 * 8));
		//       puVar2 = (undefined8 *)FUN_00533298(*(undefined8 *)(unaff_x24 + 0x20),8,(long)iVar7);
		//       *puVar2 = uVar1;
		//       lVar5 = *(long *)(unaff_x20 + 0x10);
		//       iVar7 = iVar7 + 1;
		//     } while (iVar7 < (int)(uint)*(byte *)(lVar5 + 0x4a));
		//     if (*(byte *)(lVar5 + 0x4a) != 0) {
		//       iVar7 = 0;
		//       do {
		//         lVar6 = (long)iVar7;
		//         uVar4 = *(uint *)(*(long *)(*(long *)(lVar5 + 0x28) + (long)iVar7 * 0x18 + 0x10) + 8);
		//         if ((uVar4 >> 0x1e & 1) == 0) {
		//           bVar8 = (byte)(((uVar4 & 2) >> 1) << 2) | 1;
		//         }
		//         else {
		//           if (unaff_x19 != 0) {
		//             puVar2 = (undefined8 *)FUN_00533298();
		//             uVar1 = *puVar2;
		//             puVar2 = (undefined8 *)FUN_00533298(*unaff_x21,8,lVar6);
		//             *puVar2 = uVar1;
		//             uVar4 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) + lVar6 * 0x18
		//                                        + 0x10) + 8);
		//           }
		//           bVar8 = (byte)(uVar4 >> 1) & 1 ^ 3;
		//         }
		//         pbVar3 = (byte *)FUN_00533298(*unaff_x23,1,lVar6);
		//         *pbVar3 = bVar8;
		//         lVar5 = *(long *)(unaff_x20 + 0x10);
		//         iVar7 = iVar7 + 1;
		//       } while (iVar7 < (int)(uint)*(byte *)(lVar5 + 0x4a));
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0055158c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam0000000001462a88)();
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x542CFC
	private void <BuildAndShowScores>b__15_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$<BuildAndShowScores>b__15_0 @ 0x542CFC
		// // void Menu_MacSonu___BuildAndShowScores_b__15_0 (Menu_MacSonu_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// void FUN_00542cfc(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   byte *pbVar3;
		//   uint uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   long unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x24;
		//   long lVar6;
		//   int iVar7;
		//   byte bVar8;
		//
		//   il2cpp_array_new_specific(uRam00000000014caa30);
		//   il2cpp_gc_wbarrier_set_field();
		//   if (*(char *)(*(long *)(unaff_x20 + 0x10) + 0x4a) != '\0') {
		//     iVar7 = 0;
		//     do {
		//       uVar1 = FUN_0053e084(*(undefined8 *)(unaff_x22 + (long)iVar7 * 8));
		//       puVar2 = (undefined8 *)FUN_00533298(*(undefined8 *)(unaff_x24 + 0x20),8,(long)iVar7);
		//       *puVar2 = uVar1;
		//       lVar5 = *(long *)(unaff_x20 + 0x10);
		//       iVar7 = iVar7 + 1;
		//     } while (iVar7 < (int)(uint)*(byte *)(lVar5 + 0x4a));
		//     if (*(byte *)(lVar5 + 0x4a) != 0) {
		//       iVar7 = 0;
		//       do {
		//         lVar6 = (long)iVar7;
		//         uVar4 = *(uint *)(*(long *)(*(long *)(lVar5 + 0x28) + (long)iVar7 * 0x18 + 0x10) + 8);
		//         if ((uVar4 >> 0x1e & 1) == 0) {
		//           bVar8 = (byte)(((uVar4 & 2) >> 1) << 2) | 1;
		//         }
		//         else {
		//           if (unaff_x19 != 0) {
		//             puVar2 = (undefined8 *)FUN_00533298();
		//             uVar1 = *puVar2;
		//             puVar2 = (undefined8 *)FUN_00533298(*unaff_x21,8,lVar6);
		//             *puVar2 = uVar1;
		//             uVar4 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) + lVar6 * 0x18
		//                                        + 0x10) + 8);
		//           }
		//           bVar8 = (byte)(uVar4 >> 1) & 1 ^ 3;
		//         }
		//         pbVar3 = (byte *)FUN_00533298(*unaff_x23,1,lVar6);
		//         *pbVar3 = bVar8;
		//         lVar5 = *(long *)(unaff_x20 + 0x10);
		//         iVar7 = iVar7 + 1;
		//       } while (iVar7 < (int)(uint)*(byte *)(lVar5 + 0x4a));
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0055158c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam0000000001462a88)();
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x542D5C
	private void <BuildAndShowScores>b__15_1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$<BuildAndShowScores>b__15_1 @ 0x542D5C
		// // void Menu_MacSonu___BuildAndShowScores_b__15_1 (Menu_MacSonu_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// void FUN_00542d5c(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   byte *pbVar2;
		//   uint uVar3;
		//   int iVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   long unaff_x22;
		//   undefined8 *unaff_x23;
		//   long lVar5;
		//   undefined8 *unaff_x25;
		//   long unaff_x26;
		//   byte bVar6;
		//   undefined8 uVar7;
		//
		//   while( true ) {
		//     iVar4 = (int)unaff_x26 + 1;
		//     if ((int)(uint)*(byte *)(param_1 + 0x4a) <= iVar4) break;
		//     uVar7 = FUN_0053e084(*(undefined8 *)(unaff_x22 + (long)iVar4 * 8));
		//     unaff_x26 = (long)iVar4;
		//     puVar1 = (undefined8 *)FUN_00533298(*unaff_x25,8,unaff_x26);
		//     *puVar1 = uVar7;
		//     param_1 = *(long *)(unaff_x20 + 0x10);
		//   }
		//   if (*(byte *)(param_1 + 0x4a) != 0) {
		//     iVar4 = 0;
		//     do {
		//       lVar5 = (long)iVar4;
		//       uVar3 = *(uint *)(*(long *)(*(long *)(param_1 + 0x28) + (long)iVar4 * 0x18 + 0x10) + 8);
		//       if ((uVar3 >> 0x1e & 1) == 0) {
		//         bVar6 = (byte)(((uVar3 & 2) >> 1) << 2) | 1;
		//       }
		//       else {
		//         if (unaff_x19 != 0) {
		//           puVar1 = (undefined8 *)FUN_00533298();
		//           uVar7 = *puVar1;
		//           puVar1 = (undefined8 *)FUN_00533298(*unaff_x21,8,lVar5);
		//           *puVar1 = uVar7;
		//           uVar3 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) + lVar5 * 0x18 +
		//                                      0x10) + 8);
		//         }
		//         bVar6 = (byte)(uVar3 >> 1) & 1 ^ 3;
		//       }
		//       pbVar2 = (byte *)FUN_00533298(*unaff_x23,1,lVar5);
		//       *pbVar2 = bVar6;
		//       param_1 = *(long *)(unaff_x20 + 0x10);
		//       iVar4 = iVar4 + 1;
		//     } while (iVar4 < (int)(uint)*(byte *)(param_1 + 0x4a));
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0055158c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam0000000001462a88)();
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x542DBC
	private void <BuildAndShowScores>b__15_2(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$<BuildAndShowScores>b__15_2 @ 0x542DBC
		// // void Menu_MacSonu___BuildAndShowScores_b__15_2 (Menu_MacSonu_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// void FUN_00542dbc(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 *puVar2;
		//   undefined1 *puVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   undefined8 *unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint uVar4;
		//   undefined8 uVar5;
		//
		//   do {
		//     uVar5 = *param_1;
		//     puVar2 = (undefined8 *)FUN_00533298(*unaff_x21,8,unaff_x24);
		//     *puVar2 = uVar5;
		//     uVar4 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) +
		//                                 unaff_x24 * unaff_x26 + 0x10) + 8);
		//     do {
		//       uVar4 = uVar4 >> 1 & 1 ^ 3;
		//       while( true ) {
		//         puVar3 = (undefined1 *)FUN_00533298(*unaff_x23,1,unaff_x24);
		//         *puVar3 = (char)uVar4;
		//         iVar1 = (int)unaff_x24 + 1;
		//         if ((int)(uint)*(byte *)(*(long *)(unaff_x20 + 0x10) + 0x4a) <= iVar1) {
		//                     /* WARNING: Could not recover jumptable at 0x0055158c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//           (*pcRam0000000001462a88)();
		//           return;
		//         }
		//         unaff_x24 = (long)iVar1;
		//         uVar4 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) +
		//                                     (long)iVar1 * (long)(int)unaff_x26 + 0x10) + 8);
		//         if ((uVar4 >> 0x1e & 1) != 0) break;
		//         uVar4 = ((uVar4 & 2) >> 1) << 2 | 1;
		//       }
		//     } while (unaff_x19 == 0);
		//     param_1 = (undefined8 *)FUN_00533298();
		//   } while( true );
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x542E1C
	private void <BuildAndShowScores>b__15_3(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_MacSonu$$<BuildAndShowScores>b__15_3 @ 0x542E1C
		// // void Menu_MacSonu___BuildAndShowScores_b__15_3 (Menu_MacSonu_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// void FUN_00542e1c(long param_1)
		//
		// {
		//   char in_NG;
		//   char in_OV;
		//   undefined8 *puVar1;
		//   byte *pbVar2;
		//   uint uVar3;
		//   int in_w9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   undefined8 *unaff_x23;
		//   long lVar4;
		//   long unaff_x26;
		//   byte bVar5;
		//   undefined8 uVar6;
		//
		//   while (in_NG != in_OV) {
		//     lVar4 = (long)in_w9;
		//     uVar3 = *(uint *)(*(long *)(*(long *)(param_1 + 0x28) + (long)in_w9 * (long)(int)unaff_x26 +
		//                                0x10) + 8);
		//     if ((uVar3 >> 0x1e & 1) == 0) {
		//       bVar5 = (byte)(((uVar3 & 2) >> 1) << 2) | 1;
		//     }
		//     else {
		//       if (unaff_x19 != 0) {
		//         puVar1 = (undefined8 *)FUN_00533298();
		//         uVar6 = *puVar1;
		//         puVar1 = (undefined8 *)FUN_00533298(*unaff_x21,8,lVar4);
		//         *puVar1 = uVar6;
		//         uVar3 = *(uint *)(*(long *)(*(long *)(*(long *)(unaff_x20 + 0x10) + 0x28) +
		//                                     lVar4 * unaff_x26 + 0x10) + 8);
		//       }
		//       bVar5 = (byte)(uVar3 >> 1) & 1 ^ 3;
		//     }
		//     pbVar2 = (byte *)FUN_00533298(*unaff_x23,1,lVar4);
		//     *pbVar2 = bVar5;
		//     param_1 = *(long *)(unaff_x20 + 0x10);
		//     in_w9 = in_w9 + 1;
		//     in_OV = SBORROW4(in_w9,(uint)*(byte *)(param_1 + 0x4a));
		//     in_NG = (int)(in_w9 - (uint)*(byte *)(param_1 + 0x4a)) < 0;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0055158c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam0000000001462a88)();
		//   return;
		// }
	}
}
