// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3928 | Namespace: (global) | Type: Menu_HaftaSonuc
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_HaftaSonuc : BaseGUIMenu
{
	// Fields
	public static Menu_HaftaSonuc current; // 0x0
	public GridController grid; // 0x50

	// Methods

	// RVA: 0x53B998
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$OnAwake @ 0x53B998
		// // void Menu_HaftaSonuc__OnAwake (Menu_HaftaSonuc_o* __this, const MethodInfo* method);
		//
		// void FUN_0053b998(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53B9F4
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$OnStart @ 0x53B9F4
		// // void Menu_HaftaSonuc__OnStart (Menu_HaftaSonuc_o* __this, const MethodInfo* method);
		//
		// uint FUN_0053b9f4(void)
		//
		// {
		//   char in_NG;
		//   bool in_ZR;
		//   char in_OV;
		//   uint uVar1;
		//
		//   uVar1 = (uint)!in_ZR;
		//   if (in_NG != in_OV) {
		//     uVar1 = 0xffffffff;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x53BA7C
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$OnShow @ 0x53BA7C
		// // void Menu_HaftaSonuc__OnShow (Menu_HaftaSonuc_o* __this, const MethodInfo* method);
		//
		// void FUN_0053ba7c(void)
		//
		// {
		//   char cVar1;
		//   char cVar2;
		//   char *pcVar3;
		//   long lVar4;
		//   byte in_w12;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   lVar4 = 0;
		//   pcVar3 = (char *)(unaff_x19 + 0x21);
		//   while( true ) {
		//     cVar1 = '0';
		//     if (0x9f < in_w12) {
		//       cVar1 = 'W';
		//     }
		//     cVar2 = '0';
		//     if (9 < (in_w12 & 0xf)) {
		//       cVar2 = 'W';
		//     }
		//     pcVar3[-1] = cVar1 + (in_w12 >> 4);
		//     *pcVar3 = cVar2 + (in_w12 & 0xf);
		//     if (lVar4 == 7) break;
		//     in_w12 = *(byte *)(unaff_x20 + 0x35 + lVar4);
		//     lVar4 = lVar4 + 1;
		//     pcVar3 = pcVar3 + 2;
		//   }
		//   return;
		// }
	}

	// RVA: 0x53C078
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$OnBackClick @ 0x53C078
		// // void Menu_HaftaSonuc__OnBackClick (Menu_HaftaSonuc_o* __this, const MethodInfo* method);
		//
		// void FUN_0053c078(long param_1,long param_2,long param_3)
		//
		// {
		//   long *plVar1;
		//   int iVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//
		//   lVar6 = *(long *)(param_1 + 0x18);
		//   lVar3 = FUN_004e8724(*(undefined8 *)(lVar6 + 8),1);
		//   FUN_004e8b3c();
		//   if ((*(byte *)(*(long *)(lVar6 + 8) + 8) >> 4 & 1) != 0) {
		//     FUN_005013d0(*(undefined8 *)(lVar6 + 0x10));
		//     param_2 = *(long *)(*(long *)(lVar6 + 0x10) + 0xb8);
		//   }
		//   plVar1 = (long *)(param_2 + *(int *)(lVar6 + 0x18));
		//   if ((*(byte *)(lVar3 + 0x126) >> 1 & 1) == 0) {
		//     *plVar1 = param_3;
		//   }
		//   else {
		//     uVar4 = FUN_004e9b04(lVar3);
		//     if ((uVar4 & 1) == 0) {
		//       iVar2 = FUN_004e8ec0(lVar3);
		//       if (param_3 == 0) {
		//         (*(code *)PTR_memset_01461c40)(plVar1,0,iVar2 + -0x10);
		//         return;
		//       }
		//       uVar5 = FUN_0052cdd0(param_3);
		//       (*(code *)PTR_memcpy_014624b0)(plVar1,uVar5,iVar2 + -0x10);
		//       return;
		//     }
		//     FUN_004e9b34(lVar3);
		//     iVar2 = FUN_004e8ec0();
		//     if (param_3 != 0) {
		//       uVar5 = FUN_0052cdd0(param_3);
		//       memcpy(plVar1,uVar5,iVar2 - 0x10U);
		//     }
		//     *(bool *)((long)plVar1 + (ulong)(iVar2 - 0x10U)) = param_3 != 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x53C07C
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$OnNextClick @ 0x53C07C
		// // void Menu_HaftaSonuc__OnNextClick (Menu_HaftaSonuc_o* __this, const MethodInfo* method);
		//
		// void FUN_0053c07c(long param_1,long param_2,long param_3)
		//
		// {
		//   long *plVar1;
		//   int iVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//
		//   lVar6 = *(long *)(param_1 + 0x18);
		//   lVar3 = FUN_004e8724(*(undefined8 *)(lVar6 + 8),1);
		//   FUN_004e8b3c();
		//   if ((*(byte *)(*(long *)(lVar6 + 8) + 8) >> 4 & 1) != 0) {
		//     FUN_005013d0(*(undefined8 *)(lVar6 + 0x10));
		//     param_2 = *(long *)(*(long *)(lVar6 + 0x10) + 0xb8);
		//   }
		//   plVar1 = (long *)(param_2 + *(int *)(lVar6 + 0x18));
		//   if ((*(byte *)(lVar3 + 0x126) >> 1 & 1) == 0) {
		//     *plVar1 = param_3;
		//   }
		//   else {
		//     uVar4 = FUN_004e9b04(lVar3);
		//     if ((uVar4 & 1) == 0) {
		//       iVar2 = FUN_004e8ec0(lVar3);
		//       if (param_3 == 0) {
		//         (*(code *)PTR_memset_01461c40)(plVar1,0,iVar2 + -0x10);
		//         return;
		//       }
		//       uVar5 = FUN_0052cdd0(param_3);
		//       (*(code *)PTR_memcpy_014624b0)(plVar1,uVar5,iVar2 + -0x10);
		//       return;
		//     }
		//     FUN_004e9b34(lVar3);
		//     iVar2 = FUN_004e8ec0();
		//     if (param_3 != 0) {
		//       uVar5 = FUN_0052cdd0(param_3);
		//       memcpy(plVar1,uVar5,iVar2 - 0x10U);
		//     }
		//     *(bool *)((long)plVar1 + (ulong)(iVar2 - 0x10U)) = param_3 != 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x53C0F8
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$NewRowAdded @ 0x53C0F8
		// // void Menu_HaftaSonuc__NewRowAdded (Menu_HaftaSonuc_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0053c0f8(void)
		//
		// {
		//   long unaff_x20;
		//   ulong unaff_x21;
		//
		//   FUN_0052cdd0();
		//   memcpy();
		//   *(undefined1 *)(unaff_x20 + (unaff_x21 & 0xffffffff)) = 1;
		//   return;
		// }
	}

	// RVA: 0x53BC94
	private void LoadMatches(int week) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$LoadMatches @ 0x53BC94
		// // void Menu_HaftaSonuc__LoadMatches (Menu_HaftaSonuc_o* __this, int32_t week, const MethodInfo* method);
		//
		// void FUN_0053bc94(void)
		//
		// {
		//   long lVar1;
		//   char cVar2;
		//   byte bVar3;
		//   int iVar4;
		//   long lVar5;
		//   undefined8 *unaff_x20;
		//   long lVar6;
		//   long lVar7;
		//   long unaff_x29;
		//   long in_stack_00000008;
		//
		//   func_0x005fd644(&stack0x00000008,0x10,0x30,unaff_x29 + -0x48);
		//   lVar6 = 0;
		//   lVar7 = 0x34;
		//   do {
		//     bVar3 = *(byte *)((long)unaff_x20 + lVar7);
		//     cVar2 = '0';
		//     if (0x9f < bVar3) {
		//       cVar2 = 'W';
		//     }
		//     if (-1 < *(int *)(in_stack_00000008 + -8)) {
		//       func_0x005fe354(&stack0x00000008);
		//     }
		//     *(byte *)(in_stack_00000008 + lVar6) = cVar2 + (bVar3 >> 4);
		//     cVar2 = '0';
		//     if (9 < (bVar3 & 0xf)) {
		//       cVar2 = 'W';
		//     }
		//     if (-1 < *(int *)(in_stack_00000008 + -8)) {
		//       func_0x005fe354(&stack0x00000008);
		//     }
		//     lVar5 = lVar7 + -0x34;
		//     lVar1 = in_stack_00000008 + lVar6;
		//     lVar7 = lVar7 + 1;
		//     lVar6 = lVar6 + 2;
		//     *(byte *)(lVar1 + 1) = cVar2 + (bVar3 & 0xf);
		//   } while (lVar5 < 7);
		//   func_0x005fdb78();
		//   func_0x005fd748(&stack0x00000008);
		//   func_0x005fdc38();
		//   iVar4 = strcmp(*unaff_x20,"WindowsRuntimeMetadata");
		//   if (iVar4 == 0) {
		//     func_0x005fdc38();
		//   }
		//   return;
		// }
	}

	// RVA: 0x53C30C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HaftaSonuc$$.ctor @ 0x53C30C
		// // void Menu_HaftaSonuc___ctor (Menu_HaftaSonuc_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053c30c(long param_1,long param_2)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined8 in_x9;
		//   long *plVar2;
		//   int unaff_w19;
		//   long *unaff_x20;
		//
		//   *unaff_x20 = param_2;
		//   unaff_x20[1] = param_2;
		//   do {
		//     puVar1 = (undefined8 *)(param_2 + param_1);
		//     param_1 = param_1 + 0x10;
		//     *puVar1 = in_x9;
		//     puVar1[1] = 0;
		//   } while (param_1 != 0x400);
		//   plVar2 = (long *)*unaff_x20;
		//   plRam00000000014ca948 = unaff_x20;
		//   unaff_x20[1] = unaff_x20[2];
		//   *plVar2 = (long)unaff_w19;
		//   plVar2[1] = 1;
		//   return 1;
		// }
	}
}
