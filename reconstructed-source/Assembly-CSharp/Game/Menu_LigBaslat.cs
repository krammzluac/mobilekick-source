// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3933 | Namespace: (global) | Type: Menu_LigBaslat
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_LigBaslat : BaseGUIMenu
{
	// Fields
	public static Menu_LigBaslat current; // 0x0
	public BitControl btn_hs; // 0x50
	public BitControl btn_fs; // 0x58
	private int _period; // 0x60

	// Methods

	// RVA: 0x53F4C0
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$OnAwake @ 0x53F4C0
		// // void Menu_LigBaslat__OnAwake (Menu_LigBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053f4c0(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   int iVar5;
		//   long lVar6;
		//
		//   lVar2 = il2cpp_class_from_il2cpp_type(param_2);
		//   lVar6 = *(long *)(unaff_x19 + 0x18);
		//   if (*(long *)(lVar6 + 0x60) != 0) {
		//     lVar6 = FUN_00531498(*(long *)(lVar6 + 0x60));
		//   }
		//   lVar3 = lVar2;
		//   if (*(long *)(lVar2 + 0x60) != 0) {
		//     lVar3 = FUN_00531498(*(long *)(lVar2 + 0x60));
		//   }
		//   if (lVar6 == lVar3) {
		//     lVar6 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar6 != lVar2) {
		//       if ((*(byte *)(unaff_x19 + 0x4b) >> 1 & 1) == 0) {
		// code_r0x0053f580:
		//         FUN_004e900c(lVar6);
		//         uVar1 = *(ushort *)(*(long *)(unaff_x19 + 0x18) + 0x110);
		//         if (uVar1 != 0) {
		//           iVar5 = 0;
		//           do {
		//             if (*(long *)(*(long *)(*(long *)(unaff_x19 + 0x18) + 0x98) + (long)iVar5 * 8) ==
		//                 unaff_x19) goto code_r0x0053f5b4;
		//             iVar5 = iVar5 + 1;
		//           } while (iVar5 < (int)(uint)uVar1);
		//         }
		//         iVar5 = -1;
		// code_r0x0053f5b4:
		//         FUN_004e900c(lVar2);
		//         unaff_x19 = *(long *)(*(long *)(lVar2 + 0x98) + (long)iVar5 * 8);
		//       }
		//       else {
		//         lVar6 = FUN_004f14c4();
		//         if (*(long *)(lVar6 + 8) == 0) {
		//           lVar6 = *(long *)(unaff_x19 + 0x18);
		//           goto code_r0x0053f580;
		//         }
		//         unaff_x19 = FUN_0052da6c();
		//       }
		//       if (unaff_x19 == 0) goto code_r0x0053f500;
		//     }
		//     uVar4 = il2cpp_method_get_object(unaff_x19,lVar2);
		//   }
		//   else {
		// code_r0x0053f500:
		//     uVar4 = 0;
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0x53F51C
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$OnStart @ 0x53F51C
		// // void Menu_LigBaslat__OnStart (Menu_LigBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053f51c(void)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int iVar4;
		//
		//   lVar2 = *(long *)(unaff_x19 + 0x18);
		//   if (lVar2 == unaff_x20) goto code_r0x0053f5c8;
		//   if ((*(byte *)(unaff_x19 + 0x4b) >> 1 & 1) == 0) {
		// code_r0x0053f580:
		//     FUN_004e900c(lVar2);
		//     uVar1 = *(ushort *)(*(long *)(unaff_x19 + 0x18) + 0x110);
		//     if (uVar1 != 0) {
		//       iVar4 = 0;
		//       do {
		//         if (*(long *)(*(long *)(*(long *)(unaff_x19 + 0x18) + 0x98) + (long)iVar4 * 8) == unaff_x19)
		//         goto code_r0x0053f5b4;
		//         iVar4 = iVar4 + 1;
		//       } while (iVar4 < (int)(uint)uVar1);
		//     }
		//     iVar4 = -1;
		// code_r0x0053f5b4:
		//     FUN_004e900c();
		//     unaff_x19 = *(long *)(*(long *)(unaff_x20 + 0x98) + (long)iVar4 * 8);
		//   }
		//   else {
		//     lVar2 = FUN_004f14c4();
		//     if (*(long *)(lVar2 + 8) == 0) {
		//       lVar2 = *(long *)(unaff_x19 + 0x18);
		//       goto code_r0x0053f580;
		//     }
		//     unaff_x19 = FUN_0052da6c();
		//   }
		//   if (unaff_x19 == 0) {
		//     return 0;
		//   }
		// code_r0x0053f5c8:
		//   uVar3 = il2cpp_method_get_object(unaff_x19);
		//   return uVar3;
		// }
	}

	// RVA: 0x53F5F0
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$OnShow @ 0x53F5F0
		// // void Menu_LigBaslat__OnShow (Menu_LigBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053f5f0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined1 *puVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   int in_stack_00000038;
		//
		//   uVar1 = getenv("ANDROID_DATA");
		//   func_0x005fd504(&stack0x00000038,"/misc/zoneinfo/tzdata",&stack0x00000018);
		//   FUN_004ec75c(&stack0x00000020,uVar1,&stack0x00000038);
		//   uVar1 = getenv("ANDROID_ROOT");
		//   func_0x005fd504(&stack0x00000010,"/usr/share/zoneinfo/tzdata",&stack0x00000008);
		//   FUN_004ec75c(&stack0x00000028,uVar1,&stack0x00000010);
		//   func_0x005fd748(&stack0x00000010);
		//   func_0x005fd748(&stack0x00000038);
		//   uVar3 = 0;
		//   puVar2 = &stack0x00000020;
		//   do {
		//     in_stack_00000038 = 0;
		//     uVar1 = FUN_0050864c(puVar2,3,1,1,0,&stack0x00000038);
		//     if (in_stack_00000038 == 0) goto code_r0x0053f6d8;
		//     uVar3 = uVar3 + 1;
		//     puVar2 = puVar2 + 8;
		//   } while (uVar3 < 2);
		//   uVar1 = 0;
		// code_r0x0053f6d8:
		//   lVar4 = 0;
		//   do {
		//     func_0x005fd748(&stack0x00000028 + lVar4);
		//     lVar4 = lVar4 + -8;
		//   } while (lVar4 != -0x10);
		//   return uVar1;
		// }
	}

	// RVA: 0x53F818
	private void Btn_HS_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$Btn_HS_Click @ 0x53F818
		// // void Menu_LigBaslat__Btn_HS_Click (Menu_LigBaslat_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_0053f818(void)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   uint in_w8;
		//   uint in_w9;
		//   long unaff_x20;
		//   long lVar5;
		//   ulong uVar6;
		//   undefined4 uStack0000000000000004;
		//   undefined8 uStack0000000000000008;
		//   long in_stack_00000018;
		//
		//   uStack0000000000000008 = 0;
		//   uVar1 = (in_w8 & 0xff00ff00) >> 8 | (in_w8 & 0xff00ff) << 8;
		//   uVar1 = uVar1 >> 0x10 | uVar1 << 0x10;
		//   uVar2 = (in_w9 & 0xff00ff00) >> 8 | (in_w9 & 0xff00ff) << 8;
		//   uVar2 = (uVar2 >> 0x10 | uVar2 << 0x10) - uVar1;
		//   if (0x33 < uVar2) {
		//     uVar6 = 0;
		//     lVar5 = unaff_x20 + (ulong)uVar1;
		//     do {
		//       uVar3 = FUN_00554460(lVar5);
		//       puVar4 = (undefined8 *)FUN_00521904(&stack0x00000008);
		//       uVar6 = uVar6 + 1;
		//       lVar5 = lVar5 + 0x34;
		//       *puVar4 = uVar3;
		//     } while (uVar6 < (ulong)uVar2 / 0x34);
		//   }
		//   FUN_00551920();
		//   uStack0000000000000004 = 0;
		//   FUN_00508874();
		//   uVar3 = FUN_0055640c(&stack0x00000008);
		//   if (-1 < in_stack_00000018) {
		//     FUN_00551580(uStack0000000000000008);
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x53F8A8
	private void Btn_FS_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$Btn_FS_Click @ 0x53F8A8
		// // void Menu_LigBaslat__Btn_FS_Click (Menu_LigBaslat_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053f8a8(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53F938
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$OnBackClick @ 0x53F938
		// // void Menu_LigBaslat__OnBackClick (Menu_LigBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053f938(void)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   undefined8 *unaff_x19;
		//
		//   uVar1 = __system_property_get();
		//   if ((int)uVar1 != 0) {
		//     uVar2 = FUN_0053f984();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = 0;
		//     }
		//     else {
		//       uVar1 = FUN_00554460();
		//       *unaff_x19 = uVar1;
		//       uVar1 = 1;
		//     }
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x53F9B4
	private void DoStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$DoStart @ 0x53F9B4
		// // void Menu_LigBaslat__DoStart (Menu_LigBaslat_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_0053f9b4(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   int iVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   undefined4 uVar9;
		//   uint *unaff_x21;
		//   undefined8 *unaff_x22;
		//   long lVar10;
		//   long lVar11;
		//   ulong uVar12;
		//   undefined4 uStack000000000000000c;
		//
		//   *unaff_x21 = 0;
		//   uStack000000000000000c = 0;
		//   lVar6 = FUN_0053f5e8();
		//   if (lVar6 == 0) {
		//     return 0;
		//   }
		//   lVar7 = FUN_00551910(lVar6);
		//   uVar2 = (*(uint *)(lVar7 + 0xc) & 0xff00ff00) >> 8 | (*(uint *)(lVar7 + 0xc) & 0xff00ff) << 8;
		//   uVar2 = uVar2 >> 0x10 | uVar2 << 0x10;
		//   uVar3 = (*(uint *)(lVar7 + 0x10) & 0xff00ff00) >> 8 | (*(uint *)(lVar7 + 0x10) & 0xff00ff) << 8;
		//   uVar3 = uVar3 >> 0x10 | uVar3 << 0x10;
		//   uVar4 = uVar3 - uVar2;
		//   if (0x33 < uVar4) {
		//     lVar10 = lVar7 + (ulong)uVar2;
		//     uVar12 = 1;
		//     lVar11 = 0;
		//     do {
		//       iVar5 = strcmp(lVar10);
		//       lVar1 = lVar10;
		//       if (iVar5 != 0) {
		//         lVar1 = lVar11;
		//       }
		//       if ((ulong)uVar4 / 0x34 <= uVar12) break;
		//       lVar10 = lVar10 + 0x34;
		//       uVar12 = uVar12 + 1;
		//       lVar11 = lVar1;
		//     } while (iVar5 != 0);
		//     if (lVar1 != 0) {
		//       uVar2 = (*(uint *)(lVar1 + 0x2c) & 0xff00ff00) >> 8 |
		//               (*(uint *)(lVar1 + 0x2c) & 0xff00ff) << 8;
		//       uVar2 = uVar2 >> 0x10 | uVar2 << 0x10;
		//       uVar4 = (*(uint *)(lVar1 + 0x28) & 0xff00ff00) >> 8 |
		//               (*(uint *)(lVar1 + 0x28) & 0xff00ff) << 8;
		//       *unaff_x21 = uVar2;
		//       uVar8 = FUN_00554454((long)(int)uVar2);
		//       *unaff_x22 = uVar8;
		//       memcpy(uVar8,lVar7 + (ulong)uVar3 + (ulong)(uVar4 >> 0x10 | uVar4 << 0x10),
		//              (long)(int)*unaff_x21);
		//       uVar9 = 1;
		//       goto code_r0x0053fa70;
		//     }
		//   }
		//   uVar9 = 0;
		// code_r0x0053fa70:
		//   FUN_00551920(lVar7);
		//   FUN_00508874(lVar6,&stack0x0000000c);
		//   return uVar9;
		// }
	}

	// RVA: 0x53FC5C
	private void SelectMixedTeams(int teamCount) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$SelectMixedTeams @ 0x53FC5C
		// // void Menu_LigBaslat__SelectMixedTeams (Menu_LigBaslat_o* __this, int32_t teamCount, const MethodInfo* method);
		//
		// ulong FUN_0053fc5c(long param_1,undefined8 param_2,byte *param_3,ulong param_4)
		//
		// {
		//   byte *pbVar1;
		//   long lVar2;
		//   long lVar3;
		//   long lVar4;
		//   long lVar5;
		//   long lVar6;
		//   long lVar7;
		//   long lVar8;
		//   long lVar9;
		//   long lVar10;
		//   long lVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   undefined1 auVar15 [16];
		//   undefined1 auVar16 [16];
		//   undefined1 auVar17 [16];
		//   undefined1 auVar18 [16];
		//   ulong uVar19;
		//   ulong in_x9;
		//   long in_x10;
		//   long in_x11;
		//   ulong uVar20;
		//   ulong in_x12;
		//   ulong uVar21;
		//   long in_x13;
		//   byte *pbVar22;
		//   long in_x14;
		//   long lVar23;
		//   int in_w15;
		//   long lVar24;
		//
		//   do {
		//     uVar19 = param_1 + in_x9;
		//     if (in_w15 == 0) {
		//       auVar15._8_8_ = 0;
		//       auVar15._0_8_ = in_x9;
		//       auVar17._8_8_ = 0;
		//       auVar17._0_8_ = in_x12;
		//       lVar23 = SUB168(auVar15 * auVar17,8);
		//       auVar16._8_8_ = 0;
		//       auVar16._0_8_ = uVar19;
		//       auVar18._8_8_ = 0;
		//       auVar18._0_8_ = in_x12;
		//       lVar24 = SUB168(auVar16 * auVar18,8);
		//       param_3 = param_3 + in_x11;
		//       in_x9 = in_x9 - (lVar23 + (in_x9 - lVar23 >> 1) >> 0xf) * in_x13;
		//       uVar19 = uVar19 - (lVar24 + (uVar19 - lVar24 >> 1) >> 0xf) * in_x13;
		//       if (param_4 >> 4 < 0x15b) break;
		//       in_x14 = 0;
		//       param_4 = param_4 + in_x10;
		//       in_w15 = -0x15b;
		//     }
		//     pbVar22 = param_3 + in_x14;
		//     in_w15 = in_w15 + 1;
		//     in_x14 = in_x14 + 0x10;
		//     lVar23 = in_x9 + *pbVar22 + (ulong)pbVar22[1];
		//     lVar24 = lVar23 + (ulong)pbVar22[2];
		//     lVar2 = lVar24 + (ulong)pbVar22[3];
		//     lVar3 = lVar2 + (ulong)pbVar22[4];
		//     lVar4 = lVar3 + (ulong)pbVar22[5];
		//     lVar5 = lVar4 + (ulong)pbVar22[6];
		//     lVar6 = lVar5 + (ulong)pbVar22[7];
		//     lVar7 = lVar6 + (ulong)pbVar22[8];
		//     lVar8 = lVar7 + (ulong)pbVar22[9];
		//     lVar9 = lVar8 + (ulong)pbVar22[10];
		//     lVar10 = lVar9 + (ulong)pbVar22[0xb];
		//     lVar11 = lVar10 + (ulong)pbVar22[0xc];
		//     lVar12 = lVar11 + (ulong)pbVar22[0xd];
		//     lVar13 = lVar12 + (ulong)pbVar22[0xe];
		//     param_1 = in_x9 + *pbVar22 + uVar19 + lVar23 + lVar24 + lVar2 + lVar3 + lVar4 + lVar5 + lVar6 +
		//               lVar7 + lVar8 + lVar9 + lVar10 + lVar11 + lVar12 + lVar13;
		//     in_x9 = lVar13 + (ulong)pbVar22[0xf];
		//   } while( true );
		//   if (param_4 == 0) goto code_r0x0053fde4;
		//   if (param_4 < 0x10) {
		// code_r0x0053fd94:
		//     do {
		//       param_4 = param_4 - 1;
		//       in_x9 = in_x9 + *param_3;
		//       uVar19 = in_x9 + uVar19;
		//       param_3 = param_3 + 1;
		//     } while (param_4 != 0);
		//   }
		//   else {
		//     uVar20 = param_4 - 0x10;
		//     uVar21 = uVar20 & 0xfffffffffffffff0;
		//     pbVar22 = param_3;
		//     do {
		//       param_4 = param_4 - 0x10;
		//       lVar23 = in_x9 + *pbVar22;
		//       lVar24 = lVar23 + (ulong)pbVar22[1];
		//       lVar2 = lVar24 + (ulong)pbVar22[2];
		//       lVar3 = lVar2 + (ulong)pbVar22[3];
		//       lVar4 = lVar3 + (ulong)pbVar22[4];
		//       lVar5 = lVar4 + (ulong)pbVar22[5];
		//       lVar6 = lVar5 + (ulong)pbVar22[6];
		//       lVar7 = lVar6 + (ulong)pbVar22[7];
		//       lVar8 = lVar7 + (ulong)pbVar22[8];
		//       lVar9 = lVar8 + (ulong)pbVar22[9];
		//       lVar10 = lVar9 + (ulong)pbVar22[10];
		//       lVar11 = lVar10 + (ulong)pbVar22[0xb];
		//       lVar12 = lVar11 + (ulong)pbVar22[0xc];
		//       lVar13 = lVar12 + (ulong)pbVar22[0xd];
		//       lVar14 = lVar13 + (ulong)pbVar22[0xe];
		//       pbVar1 = pbVar22 + 0xf;
		//       pbVar22 = pbVar22 + 0x10;
		//       in_x9 = lVar14 + (ulong)*pbVar1;
		//       uVar19 = lVar23 + uVar19 + lVar24 + lVar2 + lVar3 + lVar4 + lVar5 + lVar6 + lVar7 + lVar8 +
		//                lVar9 + lVar10 + lVar11 + lVar12 + lVar13 + lVar14 + in_x9;
		//     } while (0xf < param_4);
		//     param_4 = uVar20 - uVar21;
		//     if (param_4 != 0) {
		//       param_3 = param_3 + uVar21 + 0x10;
		//       goto code_r0x0053fd94;
		//     }
		//   }
		//   in_x9 = in_x9 % 0xfff1;
		//   uVar19 = uVar19 % 0xfff1;
		// code_r0x0053fde4:
		//   return in_x9 | uVar19 << 0x10;
		// }
	}

	// RVA: 0x53FEB0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_LigBaslat$$.ctor @ 0x53FEB0
		// // void Menu_LigBaslat___ctor (Menu_LigBaslat_o* __this, const MethodInfo* method);
		//
		// int FUN_0053feb0(void)
		//
		// {
		//   undefined8 uVar1;
		//   int iVar2;
		//   code *pcVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 *unaff_x19;
		//   long unaff_x29;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//
		//   pcVar3 = (code *)FUN_004f1624(in_stack_00000020);
		//   if (pcVar3 == (code *)0x0) {
		//     iVar2 = -0x7ffbfeac;
		//   }
		//   else {
		//     iVar2 = FUN_0054273c(*(undefined8 *)(unaff_x29 + -0x18),&stack0x00000018);
		//     if (-1 < iVar2) {
		//       plVar4 = (long *)(*pcVar3)();
		//       uVar1 = in_stack_00000018;
		//       lVar5 = FUN_005401d4(0x14ca9a8);
		//       (**(code **)(*plVar4 + 0x10))();
		//       FUN_00542748(uVar1);
		//       plVar4 = *(long **)(lVar5 + 0x28);
		//       (**(code **)(*plVar4 + 8))(plVar4);
		//       iVar2 = 0;
		//       *unaff_x19 = plVar4;
		//     }
		//   }
		//   func_0x005fd748(&stack0x00000020);
		//   FUN_005558b0(0x14ca9d8);
		//   return iVar2;
		// }
	}
}
