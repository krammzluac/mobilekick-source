// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3963 | Namespace: (global) | Type: MenuItem
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class MenuItem : MonoBehaviour
{
	// Fields
	public Texture[] icons; // 0x18
	public string[] buttons; // 0x20
	private BitControl _lastBtn; // 0x28

	// Methods

	// RVA: 0x6F86DC
	public void LoadButtons() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MenuItem$$LoadButtons @ 0x6F86DC
		// // void MenuItem__LoadButtons (MenuItem_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_006f86dc(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//
		//   iVar2 = FUN_006f7e8c();
		//   iVar1 = *(int *)(unaff_x19 + 0x30) - iVar2;
		//   *(int *)(unaff_x19 + 0x30) = iVar1;
		//   *(int *)(unaff_x19 + 0x34) = iVar2;
		//   if (iVar1 == 0) {
		//     *(undefined8 *)(unaff_x19 + 0x34) = 0x100000000;
		//     *(undefined1 *)(unaff_x19 + 0x24) = 1;
		//   }
		//   return unaff_w20;
		// }
	}

	// RVA: 0x6F8F74
	private void Btn_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MenuItem$$Btn_Click @ 0x6F8F74
		// // void MenuItem__Btn_Click (MenuItem_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00bd9014) */
		//
		// ulong FUN_006f8f74(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   int iVar3;
		//   bool bVar4;
		//   int iVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   ushort *puVar9;
		//   long lVar10;
		//   undefined8 *puVar11;
		//   ushort *puVar12;
		//   ushort uVar13;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar14;
		//
		//   uVar2 = *(uint *)(unaff_x20 + 0x28);
		//   if (uVar2 == 0) {
		//     uVar2 = *(uint *)(unaff_x20 + 0x2c);
		//   }
		//   else if (uVar2 == 0xffffffff) {
		//     uVar2 = *(uint *)(unaff_x20 + 0x2c);
		//     bVar4 = (uVar2 | 8) == 0xf;
		//     goto code_r0x006f98f8;
		//   }
		//   FUN_006f85b0();
		//   bVar4 = true;
		// code_r0x006f98f8:
		//   iVar3 = *(int *)(unaff_x20 + 0x38);
		//   iVar5 = *(int *)(unaff_x20 + 0x30);
		//   if ((bool)(bVar4 & ((int)uVar2 < iVar3 || iVar3 + 3 < 0 != SCARRY4(iVar3,3)))) {
		//     *(undefined4 *)(unaff_x20 + 0x38) = 1;
		//     FUN_006f81dc();
		//     if (*(char *)(unaff_x20 + 0x24) == '\0') {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x009a122c();
		//       FUN_006f841c();
		//     }
		//     FUN_006faf80();
		//     if (0 < iVar5 + -1) {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x009a123c();
		//       FUN_006f841c();
		//       FUN_006fa9b8();
		//     }
		//     FUN_006fb078();
		//     lVar10 = *(long *)(unaff_x20 + 0x18);
		//     iVar3 = *(int *)(unaff_x20 + 0x4c);
		//   }
		//   else {
		//     uVar2 = iVar5 - iVar3;
		//     FUN_006f81dc();
		//     if (*(char *)(unaff_x20 + 0x24) == '\0') {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x009a122c();
		//       FUN_006f841c();
		//     }
		//     if (iVar3 < 1) {
		//       FUN_006f82c0();
		//     }
		//     else {
		//       FUN_006fa9b8();
		//     }
		//     if (0 < (int)(uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU))) {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x009a123c();
		//       FUN_006f841c();
		//       FUN_006fa9b8();
		//     }
		//     lVar10 = *(long *)(unaff_x20 + 0x18);
		//     iVar3 = *(int *)(unaff_x20 + 0x4c);
		//   }
		//   if ((bRam00000000014f2623 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01431910);
		//     bRam00000000014f2623 = 1;
		//   }
		//   if (lVar10 == 0) {
		//     uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar8,*(undefined8 *)PTR_DAT_014329a8,0);
		//   }
		//   else {
		//     if (iVar3 < 0) {
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01433f50,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar11 = (undefined8 *)PTR_DAT_01449f48;
		//     }
		//     else {
		//       if (-1 < *(int *)(lVar10 + 0x18) - iVar3) {
		//         if (iVar3 < 1) {
		//           uVar6 = **(ulong **)(*(long *)PTR_DAT_01434ec0 + 0xb8);
		//         }
		//         else {
		//           uVar6 = FUN_00537318(iVar3);
		//           if (uVar6 == 0) {
		//             uVar6 = 0;
		//             lVar14 = 0;
		//           }
		//           else {
		//             iVar5 = FUN_0088fba8(0);
		//             lVar14 = uVar6 + (long)iVar5;
		//           }
		//           lVar1 = 0;
		//           if (*(int *)(lVar10 + 0x18) != 0) {
		//             lVar1 = lVar10 + 0x20;
		//           }
		//           func_0x009f2554(lVar14,lVar1,iVar3 << 1,0);
		//         }
		//         return uVar6;
		//       }
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01442af0,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar11 = (undefined8 *)PTR_DAT_01443af0;
		//     }
		//     func_0x009e6b60(uVar8,*puVar11,uVar7,0);
		//   }
		//   FUN_0051e99c(uVar8,0,*(undefined8 *)PTR_DAT_01426290);
		//   puVar9 = (ushort *)FUN_00557724();
		//   uVar13 = *puVar9;
		//   puVar12 = puVar9;
		//   while ((uVar13 != 0 && (((ulong)puVar12 & 3) != 0))) {
		//     puVar12 = puVar12 + 1;
		//     uVar13 = *puVar12;
		//   }
		//   if (uVar13 != 0) {
		//     while (((puVar12[1] & uVar13) != 0 || ((uVar13 != 0 && (puVar12[1] != 0))))) {
		//       puVar12 = puVar12 + 2;
		//       uVar13 = *puVar12;
		//     }
		//     while (uVar13 != 0) {
		//       puVar12 = puVar12 + 1;
		//       uVar13 = *puVar12;
		//     }
		//   }
		//   uVar6 = (long)puVar12 - (long)puVar9;
		//   if ((long)uVar6 < 0) {
		//     uVar6 = uVar6 + 1;
		//   }
		//   return uVar6 >> 1;
		// }
	}

	// RVA: 0x6F8E84
	public void OpenMenu(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MenuItem$$OpenMenu @ 0x6F8E84
		// // void MenuItem__OpenMenu (MenuItem_o* __this, int32_t id, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00bd9014) */
		// /* WARNING: Removing unreachable block (ram,0x006fa0dc) */
		// /* WARNING: Removing unreachable block (ram,0x006fa104) */
		// /* WARNING: Removing unreachable block (ram,0x006fa108) */
		// /* WARNING: Removing unreachable block (ram,0x006fa130) */
		// /* WARNING: Removing unreachable block (ram,0x006fa138) */
		// /* WARNING: Removing unreachable block (ram,0x006fa158) */
		// /* WARNING: Removing unreachable block (ram,0x006fa160) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1a8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa168) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1ac) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1b8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1c4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1cc) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1d8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1e4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1f0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa1f8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa204) */
		// /* WARNING: Removing unreachable block (ram,0x006fa210) */
		// /* WARNING: Removing unreachable block (ram,0x006fa218) */
		// /* WARNING: Removing unreachable block (ram,0x006fa224) */
		// /* WARNING: Removing unreachable block (ram,0x006fa234) */
		// /* WARNING: Removing unreachable block (ram,0x006fa23c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa278) */
		// /* WARNING: Removing unreachable block (ram,0x006fa248) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2b4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa250) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2b8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2c4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2dc) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2e4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2e8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2f4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa398) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3a4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3b0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa2fc) */
		// /* WARNING: Removing unreachable block (ram,0x006fa304) */
		// /* WARNING: Removing unreachable block (ram,0x006fa308) */
		// /* WARNING: Removing unreachable block (ram,0x006fa31c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa32c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3b4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3b8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3c0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3dc) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4f0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3e0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa510) */
		// /* WARNING: Removing unreachable block (ram,0x006fa534) */
		// /* WARNING: Removing unreachable block (ram,0x006fa53c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa550) */
		// /* WARNING: Removing unreachable block (ram,0x006fa558) */
		// /* WARNING: Removing unreachable block (ram,0x006fa55c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa568) */
		// /* WARNING: Removing unreachable block (ram,0x006fa580) */
		// /* WARNING: Removing unreachable block (ram,0x006fa56c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5a0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa33c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa348) */
		// /* WARNING: Removing unreachable block (ram,0x006fa354) */
		// /* WARNING: Removing unreachable block (ram,0x006fa35c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa360) */
		// /* WARNING: Removing unreachable block (ram,0x006fa368) */
		// /* WARNING: Removing unreachable block (ram,0x006fa380) */
		// /* WARNING: Removing unreachable block (ram,0x006fa3f4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa384) */
		// /* WARNING: Removing unreachable block (ram,0x006fa414) */
		// /* WARNING: Removing unreachable block (ram,0x006fa458) */
		// /* WARNING: Removing unreachable block (ram,0x006fa45c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa464) */
		// /* WARNING: Removing unreachable block (ram,0x006fa480) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4ac) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4b4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4bc) */
		// /* WARNING: Removing unreachable block (ram,0x006fa484) */
		// /* WARNING: Removing unreachable block (ram,0x006fa48c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa494) */
		// /* WARNING: Removing unreachable block (ram,0x006fa49c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4c8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4d0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa4d8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5b4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5c8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5d0) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5d4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5f4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5f8) */
		// /* WARNING: Removing unreachable block (ram,0x006fa600) */
		// /* WARNING: Removing unreachable block (ram,0x006fa620) */
		// /* WARNING: Removing unreachable block (ram,0x006fa628) */
		// /* WARNING: Removing unreachable block (ram,0x006fa630) */
		// /* WARNING: Removing unreachable block (ram,0x006fa648) */
		// /* WARNING: Removing unreachable block (ram,0x006fa664) */
		// /* WARNING: Removing unreachable block (ram,0x006fa64c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa688) */
		// /* WARNING: Removing unreachable block (ram,0x006fa69c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa5e4) */
		// /* WARNING: Removing unreachable block (ram,0x006fa438) */
		// /* WARNING: Removing unreachable block (ram,0x006fa43c) */
		// /* WARNING: Removing unreachable block (ram,0x006fa444) */
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// ulong FUN_006f8e84(ulong param_1,long param_2,long param_3,long param_4)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   char cVar3;
		//   bool bVar4;
		//   undefined4 uVar5;
		//   int iVar6;
		//   int iVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   ulong uVar10;
		//   ushort *puVar11;
		//   uint uVar12;
		//   long lVar13;
		//   undefined8 uVar14;
		//   long lVar15;
		//   undefined8 *puVar16;
		//   ushort *puVar17;
		//   ushort uVar18;
		//   long unaff_x22;
		//   long lVar19;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   undefined8 unaff_x29;
		//   undefined8 uVar20;
		//   code *pcVar21;
		//   double extraout_d0;
		//   double dVar22;
		//   undefined1 auVar23 [16];
		//   long in_stack_00000000;
		//   long in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   code *in_stack_00000028;
		//   undefined4 uStack_38;
		//   undefined1 auStack_34 [4];
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01461140);
		//     *(undefined1 *)(unaff_x22 + 0xba6) = 1;
		//   }
		//   lVar19 = in_stack_00000000;
		//   uVar18 = *(ushort *)(param_2 + 0x26);
		//   if (0x4e < uVar18) {
		//     if (uVar18 != 0x50) goto code_r0x006f8f18;
		//     iVar6 = *(int *)(param_2 + 0x28);
		//     if (iVar6 < 0) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar6 = func_0x009a1264(param_4,0);
		//     }
		//     iVar7 = *(int *)(param_2 + 0x38);
		//     if (*(int *)(param_2 + 0x30) != 0) {
		//       iVar7 = iVar7 + 2;
		//       *(int *)(param_2 + 0x38) = iVar7;
		//     }
		//     FUN_006f85b0(param_2,(*(int *)(param_2 + 0x30) - iVar6) - iVar7);
		//     iVar7 = *(int *)(param_2 + 0x38);
		//     if (iVar7 < 2) {
		//       iVar7 = 1;
		//     }
		//     FUN_006f81dc(param_2,iVar6 + iVar7 * 2 + 0x10);
		//     cVar3 = *(char *)(param_2 + 0x24);
		//     if (param_4 == 0) {
		//       FUN_0051ea2c(0);
		//       if (cVar3 != '\0') goto code_r0x006f9cd4;
		// code_r0x006f9cfc:
		//       iVar7 = func_0x009a121c(param_4,0);
		//       if (iVar7 == 2) {
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//           uVar8 = func_0x009a122c(0,0);
		//           FUN_006f841c(param_2,uVar8);
		// code_r0x006f9d78:
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           uVar8 = func_0x009a122c(param_4,0);
		//           FUN_006f841c(param_2,uVar8);
		//         }
		//         goto code_r0x006f9d80;
		//       }
		//       if ((iVar7 == 1) || (iVar7 == 0)) {
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = func_0x009a122c(param_4,0);
		//         goto code_r0x006f9d8c;
		//       }
		//     }
		//     else {
		//       if (cVar3 == '\0') goto code_r0x006f9cfc;
		// code_r0x006f9cd4:
		//       iVar7 = func_0x009a1214(param_4,0);
		//       if (iVar7 != 2) goto code_r0x006f9d98;
		//       if (param_4 == 0) goto code_r0x006f9d78;
		// code_r0x006f9d80:
		//       uVar8 = func_0x009a127c(param_4,0);
		// code_r0x006f9d8c:
		//       FUN_006f841c(param_2,uVar8);
		//     }
		// code_r0x006f9d98:
		//     if (param_4 == 0) {
		//       FUN_0051ea2c(0);
		//       uVar8 = func_0x009a1114(0,0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar8 = func_0x009a1114(param_4,0);
		//     }
		//     uVar9 = func_0x009a1274(param_4,0);
		//     FUN_006fa6e4(param_2,uVar8,uVar9);
		//     if (0 < iVar6) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a126c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006fa9b8(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38),
		//                    *(int *)(param_2 + 0x30) - *(int *)(param_2 + 0x38));
		//     }
		//     cVar3 = *(char *)(param_2 + 0x24);
		//     if (param_4 == 0) {
		//       FUN_0051ea2c(0);
		//       if (cVar3 != '\0') goto code_r0x006f9e40;
		// code_r0x006f9e78:
		//       iVar6 = func_0x009a121c(param_4,0);
		//       if (iVar6 == 1) goto joined_r0x006f9e8c;
		// code_r0x006f9e54:
		//       if (iVar6 == 0) {
		//         FUN_006f82c0(param_2,0x20);
		//         goto joined_r0x006f9e8c;
		//       }
		//     }
		//     else {
		//       if (cVar3 == '\0') goto code_r0x006f9e78;
		// code_r0x006f9e40:
		//       iVar6 = func_0x009a1214(param_4,0);
		//       if (iVar6 != 1) goto code_r0x006f9e54;
		// joined_r0x006f9e8c:
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a127c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//     }
		//     lVar13 = *(long *)(param_2 + 0x18);
		//     iVar6 = *(int *)(param_2 + 0x4c);
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000030;
		//     uVar8 = in_stack_00000018;
		//     uVar9 = in_stack_00000010;
		//     lVar15 = in_stack_00000008;
		//     lVar19 = in_stack_00000000;
		//     uVar20 = in_stack_00000020;
		//     pcVar21 = in_stack_00000028;
		//     goto DAT_00bd5674;
		//   }
		//   switch(uVar18) {
		//   case 0x43:
		//     iVar6 = *(int *)(param_2 + 0x28);
		//     if (iVar6 < 0) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar6 = func_0x009a0f4c(param_4,0);
		//     }
		//     FUN_006f85b0(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38));
		//     iVar7 = *(int *)(param_2 + 0x38);
		//     if (iVar7 < 2) {
		//       iVar7 = 1;
		//     }
		//     FUN_006f81dc(param_2,(iVar7 + iVar6) * 2 + 0x10);
		//     cVar3 = *(char *)(param_2 + 0x24);
		//     if (param_4 == 0) {
		//       FUN_0051ea2c(0);
		//       if (cVar3 != '\0') goto code_r0x006f919c;
		// code_r0x006f91dc:
		//       uVar5 = func_0x009a1204(param_4,0);
		//       switch(uVar5) {
		//       case 0:
		//         FUN_006f82c0(param_2,0x28);
		//         goto joined_r0x006f91b4;
		//       case 1:
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//           uVar8 = func_0x009a122c(0,0);
		//           FUN_006f841c(param_2,uVar8);
		//           goto code_r0x006f91b8;
		//         }
		//         uVar8 = func_0x009a122c(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//         goto code_r0x006f91c0;
		//       case 2:
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//           uVar8 = FUN_009a11f4(0,0);
		//           FUN_006f841c(param_2,uVar8);
		// code_r0x006f93a4:
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           uVar8 = FUN_009a11f4(param_4,0);
		//           FUN_006f841c(param_2,uVar8);
		//         }
		//         break;
		//       case 3:
		//         goto code_r0x006f91b4;
		//       case 4:
		//       case 0xf:
		//         uVar8 = 0x28;
		//         goto code_r0x006f92ec;
		//       case 5:
		//       case 8:
		//         if (param_4 == 0) goto code_r0x006f93a4;
		//         break;
		//       default:
		//         goto code_r0x006f92f4;
		//       case 9:
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//           uVar8 = func_0x009a122c(0,0);
		//           FUN_006f841c(param_2,uVar8);
		//           goto code_r0x006f92c8;
		//         }
		//         uVar8 = func_0x009a122c(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//         goto code_r0x006f92d0;
		//       case 0xc:
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//           uVar8 = FUN_009a11f4(0,0);
		//           FUN_006f841c(param_2,uVar8);
		//           FUN_006f82c0(param_2,0x20);
		//           goto code_r0x006f93a4;
		//         }
		//         uVar8 = FUN_009a11f4(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//         FUN_006f82c0(param_2,0x20);
		//         break;
		//       case 0xe:
		//         FUN_006f82c0(param_2,0x28);
		//       case 0xb:
		// code_r0x006f92c4:
		//         if (param_4 == 0) {
		// code_r0x006f92c8:
		//           FUN_0051ea2c(0);
		//         }
		// code_r0x006f92d0:
		//         uVar8 = FUN_009a11f4(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//         uVar8 = 0x20;
		// code_r0x006f92ec:
		//         FUN_006f82c0(param_2,uVar8);
		//         goto code_r0x006f92f4;
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//     }
		//     else {
		//       if (cVar3 == '\0') goto code_r0x006f91dc;
		// code_r0x006f919c:
		//       iVar7 = func_0x009a124c(param_4,0);
		//       if (iVar7 == 2) goto code_r0x006f92c4;
		//       if (iVar7 != 0) goto code_r0x006f92f4;
		// code_r0x006f91b4:
		// joined_r0x006f91b4:
		//       if (param_4 == 0) {
		// code_r0x006f91b8:
		//         FUN_0051ea2c(0);
		//       }
		// code_r0x006f91c0:
		//       uVar8 = FUN_009a11f4(param_4,0);
		//     }
		//     FUN_006f841c(param_2,uVar8);
		// joined_r0x006f92f4:
		//     if (param_4 == 0) {
		//       FUN_0051ea2c(0);
		//       uVar8 = func_0x009a0f64(0,0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       uVar8 = func_0x009a0f64(param_4,0);
		//     }
		//     uVar9 = func_0x009a11ec(param_4,0);
		//     FUN_006fa6e4(param_2,uVar8,uVar9);
		//     if (0 < iVar6) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a0f54(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006fa9b8(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38),
		//                    *(int *)(param_2 + 0x30) - *(int *)(param_2 + 0x38));
		//     }
		//     cVar3 = *(char *)(param_2 + 0x24);
		//     if (param_4 != 0) {
		//       if (cVar3 == '\0') goto code_r0x006f9484;
		// code_r0x006f9458:
		//       iVar6 = func_0x009a124c(param_4,0);
		//       if (iVar6 == 3) goto code_r0x006f94b8;
		//       if (iVar6 == 1) goto code_r0x006f94c4;
		//       goto code_r0x006f94e8;
		//     }
		//     FUN_0051ea2c(0);
		//     if (cVar3 != '\0') goto code_r0x006f9458;
		// code_r0x006f9484:
		//     uVar5 = func_0x009a1204(param_4,0);
		//     switch(uVar5) {
		//     case 0:
		//     case 0xe:
		//       goto code_r0x006f95f0;
		//     default:
		//       goto code_r0x006f94e8;
		//     case 3:
		//     case 0xb:
		//       if (param_4 == 0) goto code_r0x006f9550;
		//       goto code_r0x006f9584;
		//     case 6:
		//       if (param_4 != 0) {
		//         uVar8 = func_0x009a122c(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//         goto code_r0x006f94d0;
		//       }
		//       FUN_0051ea2c(0);
		//       uVar8 = func_0x009a122c(0,0);
		//       FUN_006f841c(param_2,uVar8);
		//       goto code_r0x006f94c8;
		//     case 7:
		//       goto joined_r0x006f9568;
		//     case 8:
		// code_r0x006f94b8:
		//       FUN_006f82c0(param_2,0x20);
		//     case 5:
		// code_r0x006f94c4:
		//       if (param_4 == 0) {
		// code_r0x006f94c8:
		//         FUN_0051ea2c(0);
		//       }
		// code_r0x006f94d0:
		//       uVar8 = FUN_009a11f4(param_4,0);
		//       break;
		//     case 10:
		//       FUN_006f82c0(param_2,0x20);
		// joined_r0x006f9568:
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//         uVar8 = FUN_009a11f4(0,0);
		//         FUN_006f841c(param_2,uVar8);
		// code_r0x006f9550:
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         uVar8 = FUN_009a11f4(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//       }
		// code_r0x006f9584:
		//       uVar8 = func_0x009a122c(param_4,0);
		//       break;
		//     case 0xd:
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//         uVar8 = func_0x009a122c(0,0);
		//         FUN_006f841c(param_2,uVar8);
		//         FUN_006f82c0(param_2,0x20);
		//         goto code_r0x006f94c8;
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006f82c0(param_2,0x20);
		//       goto code_r0x006f94d0;
		//     case 0xf:
		//       FUN_006f82c0(param_2,0x20);
		//     case 4:
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = FUN_009a11f4(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       goto code_r0x006f95f0;
		//     }
		//     FUN_006f841c(param_2,uVar8);
		//     goto code_r0x006f94e8;
		//   default:
		// code_r0x006f8f18:
		//     if (*(char *)(param_2 + 0x22) != '\0') {
		//       if ((bRam00000000014c8baa & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_0142dc68);
		//         bRam00000000014c8baa = 1;
		//       }
		//       auStack_34[0] = *(undefined1 *)(param_2 + 0x24);
		//       uStack_38 = 0;
		//       FUN_006fb1fc(param_3,auStack_34,*(int *)(param_2 + 0x30) == 0,&uStack_38,
		//                    &stack0xffffffffffffffc4);
		//       if (*(char *)(param_2 + 0x24) == '\0') {
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = func_0x009a122c(param_4,0);
		//       }
		//       else {
		//         uVar10 = **(ulong **)(*(long *)PTR_DAT_01434ec0 + 0xb8);
		//       }
		//       return uVar10;
		//     }
		//     uVar8 = func_0x00bd1804(*(undefined8 *)PTR_DAT_014255b0,param_3,*(undefined8 *)PTR_DAT_01450f30,
		//                             0);
		//     uVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//     FUN_007d27c4(uVar9,uVar8,0);
		//     FUN_0051e99c(uVar9,0,*(undefined8 *)PTR_DAT_0142da28);
		//     auVar23 = FUN_00557724();
		//     param_4 = auVar23._8_8_;
		//     lVar19 = auVar23._0_8_;
		//     if ((bRam00000000014c8ba9 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_014580c8);
		//       bRam00000000014c8ba9 = 1;
		//     }
		//     param_2 = FUN_006fadb4(lVar19);
		//     if ((extraout_d0 < _UNK_00f04c70 == (NAN(extraout_d0) || NAN(_UNK_00f04c70))) &&
		//        (extraout_d0 <= _UNK_00f04c78)) {
		//       uVar10 = FUN_006f98a0(lVar19,*(undefined4 *)(lVar19 + 0x2c),param_4);
		//       lVar15 = *(long *)PTR_DAT_01460400;
		//       if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar15);
		//       }
		//       dVar22 = (double)FUN_007ce454(uVar10,param_4,0);
		//       if (dVar22 == extraout_d0) {
		//         return uVar10;
		//       }
		//     }
		//     iVar6 = *(int *)(lVar19 + 0x2c);
		//     if (param_2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = iVar6 + 2;
		//     pcVar21 = FUN_006f9014;
		//     break;
		//   case 0x45:
		//     in_stack_00000000 = in_stack_00000008;
		//     uVar12 = 6;
		//     if (*(uint *)(param_2 + 0x28) != 0xffffffff) {
		//       uVar12 = *(uint *)(param_2 + 0x28);
		//     }
		//     FUN_006f85b0(param_2,*(int *)(param_2 + 0x30) + ~uVar12);
		//     uVar14 = 3;
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000030;
		//     uVar8 = in_stack_00000018;
		//     uVar9 = in_stack_00000010;
		//     lVar15 = in_stack_00000000;
		//     uVar20 = in_stack_00000020;
		//     pcVar21 = in_stack_00000028;
		//     goto FUN_006fae68;
		//   case 0x46:
		//     iVar6 = *(int *)(param_2 + 0x28);
		//     in_stack_00000000 = in_stack_00000008;
		//     if (iVar6 == -1) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar6 = func_0x009a1234(param_4,0);
		//     }
		//     FUN_006f85b0(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38));
		//     iVar7 = *(int *)(param_2 + 0x38);
		//     if (iVar7 < 2) {
		//       iVar7 = 1;
		//     }
		//     FUN_006f81dc(param_2,iVar6 + iVar7 + 2);
		//     if (*(char *)(param_2 + 0x24) == '\0') {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//     }
		//     iVar7 = *(int *)(param_2 + 0x38);
		//     if (iVar7 < 2) {
		//       iVar7 = 1;
		//     }
		//     FUN_006fad48(param_2,iVar7);
		//     if (0 < iVar6) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a123c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006fa9b8(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38),
		//                    *(int *)(param_2 + 0x30) - *(int *)(param_2 + 0x38));
		//     }
		//     lVar13 = *(long *)(param_2 + 0x18);
		//     iVar6 = *(int *)(param_2 + 0x4c);
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000030;
		//     uVar8 = in_stack_00000018;
		//     uVar9 = in_stack_00000010;
		//     lVar15 = in_stack_00000000;
		//     uVar20 = in_stack_00000020;
		//     pcVar21 = in_stack_00000028;
		//     goto DAT_00bd5674;
		//   case 0x47:
		//     uVar12 = *(uint *)(param_2 + 0x28);
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000030;
		//     uVar8 = in_stack_00000018;
		//     uVar9 = in_stack_00000010;
		//     param_3 = in_stack_00000008;
		//     unaff_x22 = in_stack_00000000;
		//     unaff_x29 = in_stack_00000020;
		//     pcVar21 = in_stack_00000028;
		//     break;
		//   case 0x4e:
		//     iVar6 = *(int *)(param_2 + 0x28);
		//     if (iVar6 < 0) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar6 = func_0x009a1234(param_4,0);
		//     }
		//     iVar7 = *(int *)(param_2 + 0x38);
		//     if (iVar7 < 2) {
		//       iVar7 = 1;
		//     }
		//     FUN_006f81dc(param_2,iVar7 * 3 + iVar6);
		//     FUN_006f85b0(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38));
		//     if (*(char *)(param_2 + 0x24) == '\0') {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar7 = func_0x009a120c(param_4,0);
		//       if (iVar7 == 2) {
		//         if (param_4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = func_0x009a122c(param_4,0);
		//         FUN_006f841c(param_2,uVar8);
		//         uVar8 = 0x20;
		// code_r0x006f9ae8:
		//         FUN_006f82c0(param_2,uVar8);
		//         goto code_r0x006f9af0;
		//       }
		//       if (iVar7 != 1) {
		//         if (iVar7 != 0) goto code_r0x006f9af0;
		//         uVar8 = 0x28;
		//         goto code_r0x006f9ae8;
		//       }
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       if (param_4 == 0) goto code_r0x006f9b30;
		// code_r0x006f9af4:
		//       uVar8 = func_0x009a103c(param_4,0);
		//     }
		//     else {
		// code_r0x006f9af0:
		//       if (param_4 != 0) goto code_r0x006f9af4;
		// code_r0x006f9b30:
		//       FUN_0051ea2c(0);
		//       uVar8 = func_0x009a103c(0,0);
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = func_0x009a1244(param_4,0);
		//     FUN_006fa6e4(param_2,uVar8,uVar9);
		//     if (0 < iVar6) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a123c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006fa9b8(param_2,(*(int *)(param_2 + 0x30) - iVar6) - *(int *)(param_2 + 0x38),
		//                    *(int *)(param_2 + 0x30) - *(int *)(param_2 + 0x38));
		//     }
		//     if (*(char *)(param_2 + 0x24) == '\0') {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar6 = func_0x009a120c(param_4,0);
		//       if (iVar6 == 4) {
		//         FUN_006f82c0(param_2,0x20);
		//       }
		//       else if (iVar6 != 3) {
		//         if (iVar6 == 0) {
		//           FUN_006f82c0(param_2,0x29);
		//         }
		//         goto code_r0x006f9c28;
		//       }
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//     }
		// code_r0x006f9c28:
		//     lVar13 = *(long *)(param_2 + 0x18);
		//     iVar6 = *(int *)(param_2 + 0x4c);
		//     register0x00000008 = (BADSPACEBASE *)&stack0x00000030;
		//     uVar8 = in_stack_00000018;
		//     uVar9 = in_stack_00000010;
		//     lVar15 = in_stack_00000008;
		//     lVar19 = in_stack_00000000;
		//     uVar20 = in_stack_00000020;
		//     pcVar21 = in_stack_00000028;
		//     goto DAT_00bd5674;
		//   }
		//   *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x24;
		//   *(undefined8 *)((long)register0x00000008 + -0x38) = unaff_x23;
		//   *(long *)((long)register0x00000008 + -0x30) = unaff_x22;
		//   *(long *)((long)register0x00000008 + -0x28) = param_3;
		//   *(undefined8 *)((long)register0x00000008 + -0x20) = uVar9;
		//   *(undefined8 *)((long)register0x00000008 + -0x18) = uVar8;
		//   *(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x29;
		//   *(code **)((long)register0x00000008 + -8) = pcVar21;
		//   if (uVar12 == 0) {
		//     uVar12 = *(uint *)(param_2 + 0x2c);
		// code_r0x006f98e4:
		//     FUN_006f85b0(param_2,*(int *)(param_2 + 0x30) - uVar12);
		//     bVar4 = true;
		//   }
		//   else {
		//     if (uVar12 != 0xffffffff) goto code_r0x006f98e4;
		//     uVar12 = *(uint *)(param_2 + 0x2c);
		//     bVar4 = (uVar12 | 8) == 0xf;
		//   }
		//   uVar2 = *(uint *)(param_2 + 0x38);
		//   iVar6 = *(int *)(param_2 + 0x30);
		//   if ((bool)(bVar4 & ((int)uVar12 < (int)uVar2 || (int)(uVar2 + 3) < 0 != SCARRY4(uVar2,3)))) {
		//     uVar12 = iVar6 - 1;
		//     lVar19 = *(long *)((long)register0x00000008 + -0x30);
		//     uVar14 = 2;
		//     unaff_x24 = *(undefined8 *)((long)register0x00000008 + -0x40);
		//     unaff_x23 = *(undefined8 *)((long)register0x00000008 + -0x38);
		//     uVar8 = *(undefined8 *)((long)register0x00000008 + -0x18);
		//     uVar9 = *(undefined8 *)((long)register0x00000008 + -0x20);
		//     lVar15 = *(long *)((long)register0x00000008 + -0x28);
		//     uVar20 = *(undefined8 *)((long)register0x00000008 + -0x10);
		//     pcVar21 = *(code **)((long)register0x00000008 + -8);
		// FUN_006fae68:
		//     *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x24;
		//     *(undefined8 *)((long)register0x00000008 + -0x38) = unaff_x23;
		//     *(long *)((long)register0x00000008 + -0x30) = lVar19;
		//     *(long *)((long)register0x00000008 + -0x28) = lVar15;
		//     *(undefined8 *)((long)register0x00000008 + -0x20) = uVar9;
		//     *(undefined8 *)((long)register0x00000008 + -0x18) = uVar8;
		//     *(undefined8 *)((long)register0x00000008 + -0x10) = uVar20;
		//     *(code **)((long)register0x00000008 + -8) = pcVar21;
		//     iVar6 = *(int *)(param_2 + 0x38);
		//     iVar7 = *(int *)(param_2 + 0x30);
		//     *(undefined4 *)(param_2 + 0x38) = 1;
		//     FUN_006f81dc(param_2,uVar12 + 8,param_4,uVar14);
		//     if (*(char *)(param_2 + 0x24) == '\0') {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//     }
		//     FUN_006faf80(param_2,iVar7 + -1);
		//     if (0 < (int)uVar12) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a123c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006fa9b8(param_2,iVar7 + ~uVar12,iVar7 - *(int *)(param_2 + 0x38));
		//     }
		//     FUN_006fb078(param_2,param_4,iVar6 + -1,uVar14);
		//     lVar13 = *(long *)(param_2 + 0x18);
		//     iVar6 = *(int *)(param_2 + 0x4c);
		//     unaff_x23 = *(undefined8 *)((long)register0x00000008 + -0x38);
		//     uVar8 = *(undefined8 *)((long)register0x00000008 + -0x18);
		//     uVar9 = *(undefined8 *)((long)register0x00000008 + -0x20);
		//     lVar15 = *(long *)((long)register0x00000008 + -0x28);
		//     lVar19 = *(long *)((long)register0x00000008 + -0x30);
		//     uVar20 = *(undefined8 *)((long)register0x00000008 + -0x10);
		//     pcVar21 = *(code **)((long)register0x00000008 + -8);
		//   }
		//   else {
		//     uVar12 = iVar6 - uVar2 & ((int)(iVar6 - uVar2) >> 0x1f ^ 0xffffffffU);
		//     uVar1 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
		//     FUN_006f81dc(param_2,uVar1 + uVar12 + 3);
		//     if (*(char *)(param_2 + 0x24) == '\0') {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a122c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//     }
		//     if ((int)uVar2 < 1) {
		//       FUN_006f82c0(param_2,0x30);
		//     }
		//     else {
		//       FUN_006fa9b8(param_2,iVar6 - uVar1,iVar6);
		//     }
		//     if (0 < (int)uVar12) {
		//       if (param_4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = func_0x009a123c(param_4,0);
		//       FUN_006f841c(param_2,uVar8);
		//       FUN_006fa9b8(param_2,0,uVar12);
		//     }
		//     lVar13 = *(long *)(param_2 + 0x18);
		//     iVar6 = *(int *)(param_2 + 0x4c);
		//     unaff_x23 = *(undefined8 *)((long)register0x00000008 + -0x38);
		//     uVar8 = *(undefined8 *)((long)register0x00000008 + -0x18);
		//     uVar9 = *(undefined8 *)((long)register0x00000008 + -0x20);
		//     lVar15 = *(long *)((long)register0x00000008 + -0x28);
		//     lVar19 = *(long *)((long)register0x00000008 + -0x30);
		//     uVar20 = *(undefined8 *)((long)register0x00000008 + -0x10);
		//     pcVar21 = *(code **)((long)register0x00000008 + -8);
		//   }
		// DAT_00bd5674:
		//   *(undefined8 *)((long)register0x00000008 + -0x40) = unaff_x23;
		//   *(long *)((long)register0x00000008 + -0x30) = lVar19;
		//   *(long *)((long)register0x00000008 + -0x28) = lVar15;
		//   *(undefined8 *)((long)register0x00000008 + -0x20) = uVar9;
		//   *(undefined8 *)((long)register0x00000008 + -0x18) = uVar8;
		//   *(undefined8 *)((long)register0x00000008 + -0x10) = uVar20;
		//   *(code **)((long)register0x00000008 + -8) = pcVar21;
		//   if ((bRam00000000014f2623 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01431910);
		//     bRam00000000014f2623 = 1;
		//   }
		//   if (lVar13 == 0) {
		//     uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar8,*(undefined8 *)PTR_DAT_014329a8,0);
		//   }
		//   else {
		//     if (iVar6 < 0) {
		//       uVar9 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01433f50,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar16 = (undefined8 *)PTR_DAT_01449f48;
		//     }
		//     else {
		//       if (-1 < *(int *)(lVar13 + 0x18) - iVar6) {
		//         if (iVar6 < 1) {
		//           uVar10 = **(ulong **)(*(long *)PTR_DAT_01434ec0 + 0xb8);
		//         }
		//         else {
		//           uVar10 = FUN_00537318(iVar6);
		//           if (uVar10 == 0) {
		//             uVar10 = 0;
		//             lVar19 = 0;
		//           }
		//           else {
		//             iVar7 = FUN_0088fba8(0);
		//             lVar19 = uVar10 + (long)iVar7;
		//           }
		//           lVar15 = 0;
		//           if (*(int *)(lVar13 + 0x18) != 0) {
		//             lVar15 = lVar13 + 0x20;
		//           }
		//           func_0x009f2554(lVar19,lVar15,iVar6 << 1,0);
		//         }
		//         return uVar10;
		//       }
		//       uVar9 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01442af0,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar16 = (undefined8 *)PTR_DAT_01443af0;
		//     }
		//     func_0x009e6b60(uVar8,*puVar16,uVar9,0);
		//   }
		//   FUN_0051e99c(uVar8,0,*(undefined8 *)PTR_DAT_01426290);
		//   puVar11 = (ushort *)FUN_00557724();
		//   uVar18 = *puVar11;
		//   puVar17 = puVar11;
		//   while ((uVar18 != 0 && (((ulong)puVar17 & 3) != 0))) {
		//     puVar17 = puVar17 + 1;
		//     uVar18 = *puVar17;
		//   }
		//   if (uVar18 != 0) {
		//     while (((puVar17[1] & uVar18) != 0 || ((uVar18 != 0 && (puVar17[1] != 0))))) {
		//       puVar17 = puVar17 + 2;
		//       uVar18 = *puVar17;
		//     }
		//     while (uVar18 != 0) {
		//       puVar17 = puVar17 + 1;
		//       uVar18 = *puVar17;
		//     }
		//   }
		//   uVar10 = (long)puVar17 - (long)puVar11;
		//   if ((long)uVar10 < 0) {
		//     uVar10 = uVar10 + 1;
		//   }
		//   return uVar10 >> 1;
		// code_r0x006f92f4:
		//   goto joined_r0x006f92f4;
		// code_r0x006f95f0:
		//   FUN_006f82c0(param_2,0x29);
		// code_r0x006f94e8:
		//   lVar13 = *(long *)(param_2 + 0x18);
		//   iVar6 = *(int *)(param_2 + 0x4c);
		//   register0x00000008 = (BADSPACEBASE *)&stack0x00000030;
		//   uVar8 = in_stack_00000018;
		//   uVar9 = in_stack_00000010;
		//   lVar15 = in_stack_00000008;
		//   lVar19 = in_stack_00000000;
		//   uVar20 = in_stack_00000020;
		//   pcVar21 = in_stack_00000028;
		//   goto DAT_00bd5674;
		// }
	}

	// RVA: 0x6F92B4
	public void ShowIcon(int id, bool show) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MenuItem$$ShowIcon @ 0x6F92B4
		// // void MenuItem__ShowIcon (MenuItem_o* __this, int32_t id, bool show, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00bd9014) */
		//
		// ulong FUN_006f92b4(void)
		//
		// {
		//   long lVar1;
		//   char cVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   ushort *puVar9;
		//   long lVar10;
		//   undefined8 *puVar11;
		//   ushort *puVar12;
		//   ushort uVar13;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long lVar14;
		//
		//   func_0x009a122c();
		//   FUN_006f841c();
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//     func_0x009a0f64(0,0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     func_0x009a0f64();
		//   }
		//   func_0x009a11ec();
		//   FUN_006fa6e4();
		//   if (0 < unaff_w21) {
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x009a0f54();
		//     FUN_006f841c();
		//     FUN_006fa9b8();
		//   }
		//   cVar2 = *(char *)(unaff_x19 + 0x24);
		//   if (unaff_x20 != 0) {
		//     if (cVar2 == '\0') goto code_r0x006f9484;
		// code_r0x006f9458:
		//     iVar3 = func_0x009a124c();
		//     if (iVar3 == 3) goto code_r0x006f94b8;
		//     if (iVar3 != 1) goto code_r0x006f94e8;
		//     goto code_r0x006f94c4;
		//   }
		//   FUN_0051ea2c(0);
		//   if (cVar2 != '\0') goto code_r0x006f9458;
		// code_r0x006f9484:
		//   uVar4 = func_0x009a1204();
		//   switch(uVar4) {
		//   case 0:
		//   case 0xe:
		//     goto code_r0x006f95f0;
		//   default:
		//     goto code_r0x006f94e8;
		//   case 3:
		//   case 0xb:
		//     if (unaff_x20 == 0) goto code_r0x006f9550;
		//     goto code_r0x006f9584;
		//   case 6:
		//     if (unaff_x20 != 0) {
		//       func_0x009a122c();
		//       FUN_006f841c();
		//       goto code_r0x006f94d0;
		//     }
		//     FUN_0051ea2c(0);
		//     func_0x009a122c(0,0);
		//     FUN_006f841c();
		//     goto code_r0x006f94c8;
		//   case 7:
		//     goto joined_r0x006f9568;
		//   case 8:
		// code_r0x006f94b8:
		//     FUN_006f82c0();
		//   case 5:
		// code_r0x006f94c4:
		//     if (unaff_x20 == 0) {
		// code_r0x006f94c8:
		//       FUN_0051ea2c(0);
		//     }
		// code_r0x006f94d0:
		//     FUN_009a11f4();
		//     break;
		//   case 10:
		//     FUN_006f82c0();
		// joined_r0x006f9568:
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//       FUN_009a11f4(0,0);
		//       FUN_006f841c();
		// code_r0x006f9550:
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       FUN_009a11f4();
		//       FUN_006f841c();
		//     }
		// code_r0x006f9584:
		//     func_0x009a122c();
		//     break;
		//   case 0xd:
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//       func_0x009a122c(0,0);
		//       FUN_006f841c();
		//       FUN_006f82c0();
		//       goto code_r0x006f94c8;
		//     }
		//     func_0x009a122c();
		//     FUN_006f841c();
		//     FUN_006f82c0();
		//     goto code_r0x006f94d0;
		//   case 0xf:
		//     FUN_006f82c0();
		//   case 4:
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_009a11f4();
		//     FUN_006f841c();
		//     goto code_r0x006f95f0;
		//   }
		//   FUN_006f841c();
		//   goto code_r0x006f94e8;
		// code_r0x006f95f0:
		//   FUN_006f82c0();
		// code_r0x006f94e8:
		//   lVar10 = *(long *)(unaff_x19 + 0x18);
		//   iVar3 = *(int *)(unaff_x19 + 0x4c);
		//   if ((bRam00000000014f2623 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01431910);
		//     bRam00000000014f2623 = 1;
		//   }
		//   if (lVar10 == 0) {
		//     uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar8,*(undefined8 *)PTR_DAT_014329a8,0);
		//   }
		//   else {
		//     if (iVar3 < 0) {
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01433f50,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar11 = (undefined8 *)PTR_DAT_01449f48;
		//     }
		//     else {
		//       if (-1 < *(int *)(lVar10 + 0x18) - iVar3) {
		//         if (iVar3 < 1) {
		//           uVar6 = **(ulong **)(*(long *)PTR_DAT_01434ec0 + 0xb8);
		//         }
		//         else {
		//           uVar6 = FUN_00537318(iVar3);
		//           if (uVar6 == 0) {
		//             uVar6 = 0;
		//             lVar14 = 0;
		//           }
		//           else {
		//             iVar5 = FUN_0088fba8(0);
		//             lVar14 = uVar6 + (long)iVar5;
		//           }
		//           lVar1 = 0;
		//           if (*(int *)(lVar10 + 0x18) != 0) {
		//             lVar1 = lVar10 + 0x20;
		//           }
		//           func_0x009f2554(lVar14,lVar1,iVar3 << 1,0);
		//         }
		//         return uVar6;
		//       }
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01442af0,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar11 = (undefined8 *)PTR_DAT_01443af0;
		//     }
		//     func_0x009e6b60(uVar8,*puVar11,uVar7,0);
		//   }
		//   FUN_0051e99c(uVar8,0,*(undefined8 *)PTR_DAT_01426290);
		//   puVar9 = (ushort *)FUN_00557724();
		//   uVar13 = *puVar9;
		//   puVar12 = puVar9;
		//   while ((uVar13 != 0 && (((ulong)puVar12 & 3) != 0))) {
		//     puVar12 = puVar12 + 1;
		//     uVar13 = *puVar12;
		//   }
		//   if (uVar13 != 0) {
		//     while (((puVar12[1] & uVar13) != 0 || ((uVar13 != 0 && (puVar12[1] != 0))))) {
		//       puVar12 = puVar12 + 2;
		//       uVar13 = *puVar12;
		//     }
		//     while (uVar13 != 0) {
		//       puVar12 = puVar12 + 1;
		//       uVar13 = *puVar12;
		//     }
		//   }
		//   uVar6 = (long)puVar12 - (long)puVar9;
		//   if ((long)uVar6 < 0) {
		//     uVar6 = uVar6 + 1;
		//   }
		//   return uVar6 >> 1;
		// }
	}

	// RVA: 0x6F94D0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MenuItem$$.ctor @ 0x6F94D0
		// // void MenuItem___ctor (MenuItem_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00bd9014) */
		//
		// ulong FUN_006f94d0(void)
		//
		// {
		//   long lVar1;
		//   int iVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   ushort *puVar7;
		//   long lVar8;
		//   undefined8 *puVar9;
		//   ushort *puVar10;
		//   ushort uVar11;
		//   long unaff_x19;
		//   long lVar12;
		//
		//   FUN_009a11f4();
		//   FUN_006f841c();
		//   lVar8 = *(long *)(unaff_x19 + 0x18);
		//   iVar2 = *(int *)(unaff_x19 + 0x4c);
		//   if ((bRam00000000014f2623 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01431910);
		//     bRam00000000014f2623 = 1;
		//   }
		//   if (lVar8 == 0) {
		//     uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar6,*(undefined8 *)PTR_DAT_014329a8,0);
		//   }
		//   else {
		//     if (iVar2 < 0) {
		//       uVar5 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01433f50,0);
		//       uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar9 = (undefined8 *)PTR_DAT_01449f48;
		//     }
		//     else {
		//       if (-1 < *(int *)(lVar8 + 0x18) - iVar2) {
		//         if (iVar2 < 1) {
		//           uVar4 = **(ulong **)(*(long *)PTR_DAT_01434ec0 + 0xb8);
		//         }
		//         else {
		//           uVar4 = FUN_00537318(iVar2);
		//           if (uVar4 == 0) {
		//             uVar4 = 0;
		//             lVar12 = 0;
		//           }
		//           else {
		//             iVar3 = FUN_0088fba8(0);
		//             lVar12 = uVar4 + (long)iVar3;
		//           }
		//           lVar1 = 0;
		//           if (*(int *)(lVar8 + 0x18) != 0) {
		//             lVar1 = lVar8 + 0x20;
		//           }
		//           func_0x009f2554(lVar12,lVar1,iVar2 << 1,0);
		//         }
		//         return uVar4;
		//       }
		//       uVar5 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01442af0,0);
		//       uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0145ba08);
		//       puVar9 = (undefined8 *)PTR_DAT_01443af0;
		//     }
		//     func_0x009e6b60(uVar6,*puVar9,uVar5,0);
		//   }
		//   FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_01426290);
		//   puVar7 = (ushort *)FUN_00557724();
		//   uVar11 = *puVar7;
		//   puVar10 = puVar7;
		//   while ((uVar11 != 0 && (((ulong)puVar10 & 3) != 0))) {
		//     puVar10 = puVar10 + 1;
		//     uVar11 = *puVar10;
		//   }
		//   if (uVar11 != 0) {
		//     while (((puVar10[1] & uVar11) != 0 || ((uVar11 != 0 && (puVar10[1] != 0))))) {
		//       puVar10 = puVar10 + 2;
		//       uVar11 = *puVar10;
		//     }
		//     while (uVar11 != 0) {
		//       puVar10 = puVar10 + 1;
		//       uVar11 = *puVar10;
		//     }
		//   }
		//   uVar4 = (long)puVar10 - (long)puVar7;
		//   if ((long)uVar4 < 0) {
		//     uVar4 = uVar4 + 1;
		//   }
		//   return uVar4 >> 1;
		// }
	}
}
