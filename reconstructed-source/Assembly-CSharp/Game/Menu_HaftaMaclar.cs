// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3927 | Namespace: (global) | Type: Menu_HaftaMaclar
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_HaftaMaclar : BaseGUIMenu
{
	// Fields
	public static Menu_HaftaMaclar current; // 0x0
	public GridController grid; // 0x50

	// Methods

	// RVA: 0x53AE1C
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$OnAwake @ 0x53AE1C
		// // void Menu_HaftaMaclar__OnAwake (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// void FUN_0053ae1c(undefined4 *param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined4 *puVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x22;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined4 *in_stack_00000008;
		//   undefined4 *in_stack_00000020;
		//
		//   while (param_1 != in_stack_00000008) {
		//     uVar5 = *(long *)(unaff_x20 + 0x50) - 1;
		//     uVar2 = FUN_00557b64();
		//     uVar2 = uVar2 & uVar5;
		//     uVar3 = FUN_0053afc0();
		//     if ((uVar3 & 1) == 0) {
		//       lVar6 = 1;
		//       do {
		//         uVar2 = uVar2 + lVar6 & uVar5;
		//         uVar3 = FUN_0053afc0();
		//         lVar6 = lVar6 + 1;
		//       } while ((uVar3 & 1) == 0);
		//     }
		//     puVar4 = (undefined4 *)(*(long *)(unaff_x20 + 0x48) + uVar2 * unaff_x22);
		//     *puVar4 = *in_stack_00000020;
		//     *(undefined8 *)(puVar4 + 2) = *(undefined8 *)(in_stack_00000020 + 2);
		//     *(undefined8 *)(puVar4 + 4) = *(undefined8 *)(in_stack_00000020 + 4);
		//     *(long *)(unaff_x20 + 0x58) = *(long *)(unaff_x20 + 0x58) + 1;
		//     in_stack_00000020 = in_stack_00000020 + 6;
		//     FUN_0053b010(&stack0x00000018);
		//     lVar6 = *(long *)(unaff_x19 + 0x48);
		//     lVar1 = *(long *)(unaff_x19 + 0x50);
		//     FUN_0053b010();
		//     param_1 = in_stack_00000020;
		//     in_stack_00000008 = (undefined4 *)(lVar6 + lVar1 * unaff_x22);
		//   }
		//   return;
		// }
	}

	// RVA: 0x53AE78
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$OnStart @ 0x53AE78
		// // void Menu_HaftaMaclar__OnStart (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// void FUN_0053ae78(long param_1,undefined4 *param_2)
		//
		// {
		//   undefined4 *puVar1;
		//   long unaff_x19;
		//
		//   if (param_1 != 0) {
		//     _ZdlPv(param_1);
		//   }
		//   *(undefined4 **)(unaff_x19 + 0x48) = param_2;
		//   if ((*(long *)(unaff_x19 + 0x50) * 3 & 0x1fffffffffffffffU) != 0) {
		//     puVar1 = param_2 + *(long *)(unaff_x19 + 0x50) * 6;
		//     do {
		//       *param_2 = *(undefined4 *)(unaff_x19 + 0x30);
		//       *(undefined8 *)(param_2 + 2) = *(undefined8 *)(unaff_x19 + 0x38);
		//       *(undefined8 *)(param_2 + 4) = *(undefined8 *)(unaff_x19 + 0x40);
		//       param_2 = param_2 + 6;
		//     } while (param_2 != puVar1);
		//   }
		//   *(undefined8 *)(unaff_x19 + 0x58) = 0;
		//   *(undefined8 *)(unaff_x19 + 8) = 0;
		//   return;
		// }
	}

	// RVA: 0x53AF00
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$OnShow @ 0x53AF00
		// // void Menu_HaftaMaclar__OnShow (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// ulong FUN_0053af00(void)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined4 *puVar2;
		//   bool in_CY;
		//   uint uVar3;
		//   undefined4 *puVar4;
		//   ulong uVar5;
		//   long *plVar6;
		//   ulong uVar7;
		//   undefined4 *puVar8;
		//   long *plVar9;
		//   long lVar10;
		//   undefined4 *puVar11;
		//   long lVar12;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//   undefined1 auVar13 [16];
		//   undefined4 auStack_60 [2];
		//   long lStack_58;
		//   undefined4 auStack_50 [2];
		//   long lStack_48;
		//   undefined4 auStack_40 [2];
		//   long lStack_38;
		//   undefined4 auStack_30 [2];
		//   long lStack_28;
		//
		//   if (!in_CY) {
		//     puVar4 = (undefined4 *)_Znwm(unaff_x20 * 0x18);
		//     uVar7 = *(ulong *)(unaff_x19 + 0x50);
		//     uVar5 = unaff_x20;
		//     if (uVar7 <= unaff_x20) {
		//       uVar5 = uVar7;
		//     }
		//     if ((uVar5 * 3 & 0x1fffffffffffffff) != 0) {
		//       puVar8 = *(undefined4 **)(unaff_x19 + 0x48);
		//       puVar2 = puVar8 + uVar5 * 6;
		//       puVar11 = puVar4;
		//       do {
		//         *puVar11 = *puVar8;
		//         *(undefined8 *)(puVar11 + 2) = *(undefined8 *)(puVar8 + 2);
		//         puVar1 = (undefined8 *)(puVar8 + 4);
		//         puVar8 = puVar8 + 6;
		//         *(undefined8 *)(puVar11 + 4) = *puVar1;
		//         puVar11 = puVar11 + 6;
		//       } while (puVar8 != puVar2);
		//       uVar7 = *(ulong *)(unaff_x19 + 0x50);
		//     }
		//     if (uVar7 * 0x18 + unaff_x20 * -0x18 != 0) {
		//       puVar8 = puVar4 + uVar7 * 6;
		//       do {
		//         *puVar8 = *(undefined4 *)(unaff_x19 + 0x30);
		//         *(undefined8 *)(puVar8 + 2) = *(undefined8 *)(unaff_x19 + 0x38);
		//         *(undefined8 *)(puVar8 + 4) = *(undefined8 *)(unaff_x19 + 0x40);
		//         puVar8 = puVar8 + 6;
		//       } while (puVar8 != puVar4 + unaff_x20 * 6);
		//     }
		//     uVar5 = _ZdlPv(*(undefined8 *)(unaff_x19 + 0x48));
		//     *(undefined4 **)(unaff_x19 + 0x48) = puVar4;
		//     return uVar5;
		//   }
		//   auVar13 = func_0x005fcb08();
		//   lVar10 = auVar13._0_8_;
		//   if (*(int *)(lVar10 + 0x30) != *(int *)(*(long *)(lVar10 + 0x48) + auVar13._8_8_ * 0x18)) {
		//     return 0;
		//   }
		//   if (*(int *)(lVar10 + 0x30) != 0) {
		//     return 1;
		//   }
		//   plVar9 = *(long **)(lVar10 + 0x38);
		//   plVar6 = *(long **)(*(long *)(lVar10 + 0x48) + auVar13._8_8_ * 0x18 + 8);
		//   if (*plVar9 != *plVar6) {
		//     return 0;
		//   }
		//   lVar12 = plVar9[1];
		//   lVar10 = plVar6[1];
		//   if (lVar12 == 0) {
		//     if (lVar10 == 0) goto code_r0x00555918;
		//   }
		//   else if (lVar10 != 0) {
		// code_r0x00555918:
		//     lStack_48 = plVar9[2];
		//     if (lStack_48 == 0) {
		//       if (plVar6[2] == 0) goto code_r0x00555928;
		//     }
		//     else if (plVar6[2] != 0) {
		// code_r0x00555928:
		//       if (lVar12 != 0) {
		//         auStack_30[0] = 0;
		//         auStack_40[0] = 0;
		//         lStack_38 = lVar10;
		//         lStack_28 = lVar12;
		//         uVar5 = FUN_00556350(auStack_30,auStack_40);
		//         uVar3 = 0;
		//         if ((uVar5 & 1) == 0) goto code_r0x0055598c;
		//         lStack_48 = plVar9[2];
		//       }
		//       if (lStack_48 == 0) {
		//         uVar3 = 1;
		//       }
		//       else {
		//         auStack_50[0] = 0;
		//         auStack_60[0] = 0;
		//         lStack_58 = plVar6[2];
		//         uVar3 = FUN_00556350(auStack_50,auStack_60);
		//       }
		//       goto code_r0x0055598c;
		//     }
		//   }
		//   uVar3 = 0;
		// code_r0x0055598c:
		//   return (ulong)(uVar3 & 1);
		// }
	}

	// RVA: 0x53B48C
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$OnBackClick @ 0x53B48C
		// // void Menu_HaftaMaclar__OnBackClick (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053b48c(void)
		//
		// {
		//   long in_stack_00000050;
		//
		//   FUN_0053ab78();
		//   if (in_stack_00000050 != 0) {
		//     _ZdlPv();
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x53B508
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$OnNextClick @ 0x53B508
		// // void Menu_HaftaMaclar__OnNextClick (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// void FUN_0053b508(void)
		//
		// {
		//   undefined4 *puVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined1 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 *unaff_x21;
		//   undefined1 auVar7 [16];
		//
		//   auVar7 = FUN_0053b19c();
		//   if (auVar7._0_8_ == -1) {
		//     uVar2 = FUN_0053b288();
		//     if ((uVar2 & 1) == 0) {
		//       *(long *)(unaff_x20 + 0x58) = *(long *)(unaff_x20 + 0x58) + 1;
		//     }
		//     else {
		//       FUN_0053b0a4();
		//       *(long *)(unaff_x20 + 8) = *(long *)(unaff_x20 + 8) + -1;
		//     }
		//     puVar1 = (undefined4 *)(*(long *)(unaff_x20 + 0x48) + auVar7._8_8_ * 0x18);
		//     *puVar1 = *unaff_x21;
		//     *(undefined8 *)(puVar1 + 2) = *(undefined8 *)(unaff_x21 + 2);
		//     *(undefined8 *)(puVar1 + 4) = *(undefined8 *)(unaff_x21 + 4);
		//     lVar3 = *(long *)(unaff_x20 + 0x48);
		//     uVar4 = 1;
		//     lVar5 = lVar3 + auVar7._8_8_ * 0x18;
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x20 + 0x48);
		//     uVar4 = 0;
		//     lVar5 = lVar3 + auVar7._0_8_ * 0x18;
		//   }
		//   lVar6 = *(long *)(unaff_x20 + 0x50);
		//   *unaff_x19 = unaff_x20;
		//   unaff_x19[1] = lVar5;
		//   *(undefined1 *)(unaff_x19 + 3) = uVar4;
		//   unaff_x19[2] = lVar3 + lVar6 * 0x18;
		//   return;
		// }
	}

	// RVA: 0x53B630
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$NewRowAdded @ 0x53B630
		// // void Menu_HaftaMaclar__NewRowAdded (Menu_HaftaMaclar_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// undefined8 FUN_0053b630(ulong param_1,undefined8 param_2,undefined8 param_3,ulong param_4)
		//
		// {
		//   bool bVar1;
		//   long in_x9;
		//   long unaff_x19;
		//   float fVar2;
		//   float fVar3;
		//   long in_stack_00000050;
		//
		//   fVar2 = (float)param_1;
		//   do {
		//     bVar1 = param_4 < 0x42;
		//     param_4 = param_4 >> 1;
		//     if (bVar1) break;
		//     fVar3 = (float)param_4 * *(float *)(in_x9 + 0xecc);
		//   } while (fVar3 != fVar2 && fVar3 < fVar2 == (NAN(fVar3) || NAN(fVar2)));
		//   FUN_0053ab14(&stack0x00000008);
		//   FUN_0053ab78();
		//   if (in_stack_00000050 != 0) {
		//     _ZdlPv();
		//   }
		//   *(undefined1 *)(unaff_x19 + 0x70) = 0;
		//   return 1;
		// }
	}

	// RVA: 0x53B0A8
	private void LoadMatches(int week) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$LoadMatches @ 0x53B0A8
		// // void Menu_HaftaMaclar__LoadMatches (Menu_HaftaMaclar_o* __this, int32_t week, const MethodInfo* method);
		//
		// uint FUN_0053b0a8(long param_1,long param_2)
		//
		// {
		//   uint uVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   int in_w8;
		//   long lVar5;
		//   long lVar6;
		//   undefined4 auStack_60 [2];
		//   long lStack_58;
		//   undefined4 auStack_50 [2];
		//   long lStack_48;
		//   undefined4 auStack_40 [2];
		//   long lStack_38;
		//   undefined4 auStack_30 [2];
		//   long lStack_28;
		//
		//   if ((in_w8 == 0) || (*(long *)(param_1 + 8) == 0)) {
		//     return 0;
		//   }
		//   if (*(int *)(param_1 + 0x18) != **(int **)(param_2 + 8)) {
		//     return 0;
		//   }
		//   if (*(int *)(param_1 + 0x18) != 0) {
		//     return 1;
		//   }
		//   plVar3 = *(long **)(param_1 + 0x20);
		//   plVar4 = *(long **)(*(int **)(param_2 + 8) + 2);
		//   if (*plVar3 != *plVar4) {
		//     return 0;
		//   }
		//   lVar6 = plVar3[1];
		//   lVar5 = plVar4[1];
		//   if (lVar6 == 0) {
		//     if (lVar5 == 0) goto code_r0x00555918;
		//   }
		//   else if (lVar5 != 0) {
		// code_r0x00555918:
		//     lStack_48 = plVar3[2];
		//     if (lStack_48 == 0) {
		//       if (plVar4[2] == 0) goto code_r0x00555928;
		//     }
		//     else if (plVar4[2] != 0) {
		// code_r0x00555928:
		//       if (lVar6 != 0) {
		//         auStack_30[0] = 0;
		//         auStack_40[0] = 0;
		//         lStack_38 = lVar5;
		//         lStack_28 = lVar6;
		//         uVar2 = FUN_00556350(auStack_30,auStack_40);
		//         uVar1 = 0;
		//         if ((uVar2 & 1) == 0) goto code_r0x0055598c;
		//         lStack_48 = plVar3[2];
		//       }
		//       if (lStack_48 == 0) {
		//         uVar1 = 1;
		//       }
		//       else {
		//         auStack_50[0] = 0;
		//         auStack_60[0] = 0;
		//         lStack_58 = plVar4[2];
		//         uVar1 = FUN_00556350(auStack_50,auStack_60);
		//       }
		//       goto code_r0x0055598c;
		//     }
		//   }
		//   uVar1 = 0;
		// code_r0x0055598c:
		//   return uVar1 & 1;
		// }
	}

	// RVA: 0x53B844
	private void StartMatch() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$StartMatch @ 0x53B844
		// // void Menu_HaftaMaclar__StartMatch (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// ulong FUN_0053b844(ulong param_1,ulong param_2)
		//
		// {
		//   long lVar1;
		//   ushort uVar2;
		//   ushort uVar3;
		//   int iVar4;
		//   int iVar5;
		//   ulong uVar6;
		//   uint uVar7;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   int unaff_w25;
		//   long unaff_x26;
		//   long unaff_x27;
		//
		//   while( true ) {
		//     uVar6 = FUN_0053b9ac(param_1,param_2,unaff_w19);
		//     if ((int)uVar6 != 0) {
		//       return uVar6;
		//     }
		//     lVar1 = unaff_x26 + 1;
		//     if (((unaff_x23 <= lVar1) || (unaff_x27 == unaff_x26)) || (unaff_x21 <= lVar1)) break;
		//     param_2 = (ulong)*(ushort *)(unaff_x22 + lVar1 * 2);
		//     param_1 = (ulong)*(ushort *)(unaff_x24 + lVar1 * 2);
		//     unaff_x26 = lVar1;
		//   }
		//   iVar4 = (int)lVar1;
		//   if (iVar4 == unaff_w25) {
		//     uVar2 = *(ushort *)(unaff_x22 + (long)(unaff_w25 + -1) * 2);
		//     uVar3 = *(ushort *)(unaff_x24 + (long)(unaff_w25 + -1) * 2);
		//   }
		//   else {
		//     if (unaff_x21 <= lVar1) {
		//       return (ulong)-(uint)(iVar4 < unaff_w20);
		//     }
		//     if (unaff_w20 <= iVar4) {
		//       return 1;
		//     }
		//     uVar2 = *(ushort *)(unaff_x22 + (long)iVar4 * 2);
		//     uVar3 = *(ushort *)(unaff_x24 + (long)iVar4 * 2);
		//   }
		//   if ((unaff_w19 >> 0x1e & 1) == 0) {
		//     if ((unaff_w19 & 1) == 0) {
		//       iVar4 = (uint)uVar3 - (uint)uVar2;
		//     }
		//     else {
		//       iVar4 = towlower();
		//       iVar5 = towlower(uVar2);
		//       iVar4 = iVar4 - iVar5;
		//     }
		//     uVar7 = (uint)(iVar4 != 0);
		//     if (iVar4 < 0) {
		//       uVar7 = 0xffffffff;
		//     }
		//   }
		//   else {
		//     uVar7 = (uint)uVar3 - (uint)uVar2;
		//   }
		//   return (ulong)uVar7;
		// }
	}

	// RVA: 0x53B990
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaMaclar$$.ctor @ 0x53B990
		// // void Menu_HaftaMaclar___ctor (Menu_HaftaMaclar_o* __this, const MethodInfo* method);
		//
		// void FUN_0053b990(void)
		//
		// {
		//   long unaff_x19;
		//   undefined8 unaff_x21;
		//
		//   memcpy();
		//   *(undefined8 *)(unaff_x19 + 0x18) = unaff_x21;
		//   return;
		// }
	}
}
