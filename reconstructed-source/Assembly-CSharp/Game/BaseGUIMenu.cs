// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3885 | Namespace: (global) | Type: BaseGUIMenu
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class BaseGUIMenu : MonoBehaviour
{
	// Fields
	private bool _isFirstShow; // 0x18
	private BitControl _control; // 0x20
	public Texture2D bg; // 0x28
	public AudioClip clip; // 0x30
	public bool showPanel; // 0x38
	public bool showSettings; // 0x39
	public string titleText; // 0x40
	public string infoText; // 0x48

	// Properties
	public bool isVisible { get; }
	public bool isFirstShow { get; }
	public BitControl control { get; }
	public BitWindow window { get; }

	// Methods

	// RVA: 0x71BA88
	public bool get_isVisible() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$get_isVisible @ 0x71BA88
		// // bool BaseGUIMenu__get_isVisible (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071ba88(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long *plVar8;
		//   undefined4 uStack000000000000000c;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   uStack000000000000000c = FUN_0070e7c0();
		//   uVar4 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//   uVar4 = func_0x00bdc19c(*(undefined8 *)PTR_DAT_0145a9c8,uVar4,0);
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar5,uVar4,0);
		//   FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_01449240);
		//   FUN_00557724();
		//   uStack_20 = uVar5;
		//   uStack_18 = uVar4;
		//   if ((bRam00000000014c8e84 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014553f8);
		//     bRam00000000014c8e84 = 1;
		//   }
		//   FUN_00711e58();
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar7 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar7);
		//   puVar2 = PTR_DAT_0143e520;
		//   if (iVar3 != 0xc) {
		//     lVar7 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar7 = *(long *)puVar2;
		//     }
		//     lVar7 = *(long *)(*(long *)(lVar7 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//     lVar7 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)(**(code **)(*plVar8 + 0x238))(plVar8,*(undefined8 *)(*plVar8 + 0x240));
		//     if (plVar8 != (long *)0x0) {
		//       lVar6 = *plVar8;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&uStack_28,*(undefined8 *)(lVar6 + 0x40));
		//         uVar4 = FUN_0051f818(uStack_28);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&uStack_28);
		//         plVar8 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar7 + 0x10) = plVar8;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00711e58();
		//     FUN_0071808c();
		//   }
		//   return;
		// }
	}

	// RVA: 0x71BABC
	public bool get_isFirstShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$get_isFirstShow @ 0x71BABC
		// // bool BaseGUIMenu__get_isFirstShow (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071babc(undefined8 *param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long *plVar8;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   uVar4 = func_0x00bdc19c(*param_1);
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar5,uVar4,0);
		//   FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_01449240);
		//   FUN_00557724();
		//   uStack_20 = uVar5;
		//   uStack_18 = uVar4;
		//   if ((bRam00000000014c8e84 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014553f8);
		//     bRam00000000014c8e84 = 1;
		//   }
		//   FUN_00711e58();
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar7 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar7);
		//   puVar2 = PTR_DAT_0143e520;
		//   if (iVar3 != 0xc) {
		//     lVar7 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar7 = *(long *)puVar2;
		//     }
		//     lVar7 = *(long *)(*(long *)(lVar7 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//     lVar7 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)(**(code **)(*plVar8 + 0x238))(plVar8,*(undefined8 *)(*plVar8 + 0x240));
		//     if (plVar8 != (long *)0x0) {
		//       lVar6 = *plVar8;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&uStack_28,*(undefined8 *)(lVar6 + 0x40));
		//         uVar4 = FUN_0051f818(uStack_28);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&uStack_28);
		//         plVar8 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar7 + 0x10) = plVar8;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00711e58();
		//     FUN_0071808c();
		//   }
		//   return;
		// }
	}

	// RVA: 0x71BAC4
	public BitControl get_control() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$get_control @ 0x71BAC4
		// // BitControl_o* BaseGUIMenu__get_control (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bac4(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long *plVar8;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   uVar4 = func_0x00bdc19c();
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar5,uVar4,0);
		//   FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_01449240);
		//   FUN_00557724();
		//   uStack_20 = uVar5;
		//   uStack_18 = uVar4;
		//   if ((bRam00000000014c8e84 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014553f8);
		//     bRam00000000014c8e84 = 1;
		//   }
		//   FUN_00711e58();
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar7 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar7);
		//   puVar2 = PTR_DAT_0143e520;
		//   if (iVar3 != 0xc) {
		//     lVar7 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar7 = *(long *)puVar2;
		//     }
		//     lVar7 = *(long *)(*(long *)(lVar7 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//     lVar7 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)(**(code **)(*plVar8 + 0x238))(plVar8,*(undefined8 *)(*plVar8 + 0x240));
		//     if (plVar8 != (long *)0x0) {
		//       lVar6 = *plVar8;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&uStack_28,*(undefined8 *)(lVar6 + 0x40));
		//         uVar4 = FUN_0051f818(uStack_28);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&uStack_28);
		//         plVar8 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar7 + 0x10) = plVar8;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00711e58();
		//     FUN_0071808c();
		//   }
		//   return;
		// }
	}

	// RVA: 0x71BACC
	public BitWindow get_window() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$get_window @ 0x71BACC
		// // BitWindow_o* BaseGUIMenu__get_window (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bacc(long param_1,undefined8 param_2)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long *plVar7;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   uVar4 = FUN_0052c8f8(**(undefined8 **)(param_1 + 0x3a8));
		//   func_0x009de5b8(uVar4,param_2,0);
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01449240);
		//   FUN_00557724();
		//   uStack_20 = uVar4;
		//   uStack_18 = param_2;
		//   if ((bRam00000000014c8e84 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014553f8);
		//     bRam00000000014c8e84 = 1;
		//   }
		//   FUN_00711e58();
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   puVar2 = PTR_DAT_0143e520;
		//   if (iVar3 != 0xc) {
		//     lVar6 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *(long *)puVar2;
		//     }
		//     lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = *(long **)(lVar6 + 0x18);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar7 + 0x248))(plVar7,*(undefined8 *)(*plVar7 + 0x250));
		//     lVar6 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = *(long **)(lVar6 + 0x18);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = (long *)(**(code **)(*plVar7 + 0x238))(plVar7,*(undefined8 *)(*plVar7 + 0x240));
		//     if (plVar7 != (long *)0x0) {
		//       lVar5 = *plVar7;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&uStack_28,*(undefined8 *)(lVar5 + 0x40));
		//         uVar4 = FUN_0051f818(uStack_28);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&uStack_28);
		//         plVar7 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar6 + 0x10) = plVar7;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00711e58();
		//     FUN_0071808c();
		//   }
		//   return;
		// }
	}

	// RVA: 0x71BB50
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$Awake @ 0x71BB50
		// // void BaseGUIMenu__Awake (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bb50(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long lVar6;
		//   long *plVar7;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//   *(undefined1 *)(unaff_x19 + 0xd62) = 1;
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   puVar2 = PTR_DAT_0143e520;
		//   if (iVar3 != 0xc) {
		//     lVar6 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *(long *)puVar2;
		//     }
		//     lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = *(long **)(lVar6 + 0x18);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar7 + 0x248))(plVar7,*(undefined8 *)(*plVar7 + 0x250));
		//     lVar6 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = *(long **)(lVar6 + 0x18);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = (long *)(**(code **)(*plVar7 + 0x238))(plVar7,*(undefined8 *)(*plVar7 + 0x240));
		//     if (plVar7 != (long *)0x0) {
		//       lVar5 = *plVar7;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar5 + 0x40));
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar7 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar6 + 0x10) = plVar7;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00711e58();
		//     FUN_0071808c();
		//   }
		//   return;
		// }
	}

	// RVA: 0x71BBDC
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$Start @ 0x71BBDC
		// // void BaseGUIMenu__Start (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bbdc(void)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//   long *plVar4;
		//   long *unaff_x20;
		//   long lVar5;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051ea2c();
		//   (**(code **)(*unaff_x19 + 0x248))();
		//   lVar5 = *(long *)(*(long *)(*unaff_x20 + 0xb8) + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = *(long **)(lVar5 + 0x18);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = (long *)(**(code **)(*plVar4 + 0x238))(plVar4,*(undefined8 *)(*plVar4 + 0x240));
		//   if (plVar4 != (long *)0x0) {
		//     lVar3 = *plVar4;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//     if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar3 + 0x40));
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar2,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   *(long **)(lVar5 + 0x10) = plVar4;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711e58();
		//   FUN_0071808c();
		//   return;
		// }
	}

	// RVA: 0x71BBE8
	public void Show() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$Show @ 0x71BBE8
		// // void BaseGUIMenu__Show (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bbe8(long param_1,undefined8 param_2)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long *unaff_x20;
		//   long lVar5;
		//   undefined8 in_stack_00000008;
		//
		//   (**(code **)(param_1 + 0x248))(param_2,*(undefined8 *)(param_1 + 0x250));
		//   lVar5 = *(long *)(*(long *)(*unaff_x20 + 0xb8) + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = *(long **)(lVar5 + 0x18);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar4 = (long *)(**(code **)(*plVar4 + 0x238))(plVar4,*(undefined8 *)(*plVar4 + 0x240));
		//   if (plVar4 != (long *)0x0) {
		//     lVar3 = *plVar4;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//     if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar3 + 0x40));
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar2,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   *(long **)(lVar5 + 0x10) = plVar4;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711e58();
		//   FUN_0071808c();
		//   return;
		// }
	}

	// RVA: 0x71BC60
	public void ResetFirstShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$ResetFirstShow @ 0x71BC60
		// // void BaseGUIMenu__ResetFirstShow (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bc60(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long in_x9;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_x9 != param_3) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     param_2 = 0;
		//   }
		//   *(undefined8 *)(unaff_x20 + 0x10) = param_2;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711e58();
		//   FUN_0071808c();
		//   return;
		// }
	}

	// RVA: 0x71BC6C
	public void Close() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$Close @ 0x71BC6C
		// // void BaseGUIMenu__Close (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071bc6c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc(&stack0x00000008);
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//   FUN_0051e99c(uVar1,0,0);
		//   func_0x005fd748(&stack0x00000008);
		//   *(undefined8 *)(unaff_x20 + 0x10) = 0;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711e58();
		//   FUN_0071808c();
		//   return;
		// }
	}

	// RVA: 0x71BCE8
	public BitControl GetControl(string controlName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$GetControl @ 0x71BCE8
		// // BitControl_o* BaseGUIMenu__GetControl (BaseGUIMenu_o* __this, System_String_o* controlName, const MethodInfo* method);
		//
		// void FUN_0071bce8(undefined1 param_1 [16],undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   undefined8 extraout_d0;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   undefined4 uStack_a0;
		//   undefined4 uStack_9c;
		//   undefined4 uStack_98;
		//   undefined4 uStack_94;
		//
		//   uVar4 = FUN_004e15fc();
		//   if ((bRam00000000014c8e85 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014380d0);
		//     bRam00000000014c8e85 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00711f98();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar8 = *(long *)(lVar5 + 0x78);
		//   lVar5 = FUN_00711f98();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar9 = *(long *)(lVar5 + 0x98);
		//   lVar5 = FUN_00711f98();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar7 = *(undefined8 *)(lVar5 + 0xb8);
		//   if ((bRam00000000014c8e86 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014515d0);
		//     bRam00000000014c8e86 = 1;
		//   }
		//   FUN_00711e58();
		//   uVar10 = *(undefined8 *)PTR_DAT_01455be8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_008f1c98(uVar10,0);
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   plVar6 = (long *)FUN_0071c12c(uVar7,0,uVar10);
		//   if (plVar6 != (long *)0x0) {
		//     if (*plVar6 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&uStack_a0,*(undefined8 *)(*plVar6 + 0x40));
		//       uVar10 = FUN_0051f818(CONCAT44(uStack_9c,uStack_a0));
		//       FUN_0051e99c(uVar10,0,0);
		//       func_0x005fd748(&uStack_a0);
		//       plVar6 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar5);
		//   if (iVar3 == 8) {
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = lVar9;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = lVar8;
		//       FUN_0051ea2c(0);
		//       uRam00000000000000ab = 0;
		//       FUN_0051ea2c(0);
		//       uRam00000000000000aa = 0;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar6[0x16] = lVar8;
		//       plVar6[0x17] = lVar9;
		//       *(undefined2 *)(plVar6 + 10) = 0x101;
		//       plVar6[6] = 0x100000001;
		//       *(undefined1 *)((long)plVar6 + 0xab) = 0;
		//       *(undefined1 *)((long)plVar6 + 0xaa) = 0;
		//     }
		//     (**(code **)(*plVar6 + 0x1f8))(plVar6,uVar4,*(undefined8 *)(*plVar6 + 0x200));
		//     bVar2 = plVar6 == (long *)0x0;
		//   }
		//   else if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar5 = plVar6[4];
		//   uVar11 = *(undefined4 *)((long)plVar6 + 0x24);
		//   lVar1 = plVar6[5];
		//   uVar12 = *(undefined4 *)((long)plVar6 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar13 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar13 = (undefined4)plVar6[0x14];
		//   }
		//   uStack_a0 = 0;
		//   uStack_9c = 0;
		//   uStack_98 = 0;
		//   uStack_94 = 0;
		//   func_0x00ba323c(0,0,uVar13,*(undefined4 *)((long)plVar6 + 0xa4),&uStack_a0,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00718204((int)lVar5,uVar11,(int)lVar1,uVar12,extraout_d0,param_2,0,0,lVar8,lVar9,uVar7);
		//   return;
		// }
	}

	// RVA: 0x71BD20
	public void AddClick(string controlName, MouseClickEventHandler e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$AddClick @ 0x71BD20
		// // void BaseGUIMenu__AddClick (BaseGUIMenu_o* __this, System_String_o* controlName, Bitverse_Unity_Gui_MouseClickEventHandler_o* e, const MethodInfo* method);
		//
		// void FUN_0071bd20(undefined4 *param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long lVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   long unaff_x20;
		//   long lVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uStack_60;
		//   undefined4 uStack_5c;
		//   undefined4 uStack_58;
		//   undefined4 uStack_54;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x20 + 0xe85) = 1;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar4 = FUN_00711f98();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = *(long *)(lVar4 + 0x78);
		//   lVar4 = FUN_00711f98();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar8 = *(long *)(lVar4 + 0x98);
		//   lVar4 = FUN_00711f98();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar6 = *(undefined8 *)(lVar4 + 0xb8);
		//   if ((bRam00000000014c8e86 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014515d0);
		//     bRam00000000014c8e86 = 1;
		//   }
		//   FUN_00711e58();
		//   uVar9 = *(undefined8 *)PTR_DAT_01455be8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_008f1c98(uVar9,0);
		//   lVar4 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   plVar5 = (long *)FUN_0071c12c(uVar6,0,uVar9);
		//   if (plVar5 != (long *)0x0) {
		//     if (*plVar5 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&uStack_60,*(undefined8 *)(*plVar5 + 0x40));
		//       uVar9 = FUN_0051f818(CONCAT44(uStack_5c,uStack_60));
		//       FUN_0051e99c(uVar9,0,0);
		//       func_0x005fd748(&uStack_60);
		//       plVar5 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar4 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar4);
		//   if (iVar3 == 8) {
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = lVar8;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = lVar7;
		//       FUN_0051ea2c(0);
		//       uRam00000000000000ab = 0;
		//       FUN_0051ea2c(0);
		//       uRam00000000000000aa = 0;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar5[0x16] = lVar7;
		//       plVar5[0x17] = lVar8;
		//       *(undefined2 *)(plVar5 + 10) = 0x101;
		//       plVar5[6] = 0x100000001;
		//       *(undefined1 *)((long)plVar5 + 0xab) = 0;
		//       *(undefined1 *)((long)plVar5 + 0xaa) = 0;
		//     }
		//     (**(code **)(*plVar5 + 0x1f8))(plVar5);
		//     bVar2 = plVar5 == (long *)0x0;
		//   }
		//   else if (plVar5 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar4 = plVar5[4];
		//   uVar10 = *(undefined4 *)((long)plVar5 + 0x24);
		//   lVar1 = plVar5[5];
		//   uVar11 = *(undefined4 *)((long)plVar5 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar12 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar12 = (undefined4)plVar5[0x14];
		//   }
		//   uStack_60 = 0;
		//   uStack_5c = 0;
		//   uStack_58 = 0;
		//   uStack_54 = 0;
		//   func_0x00ba323c(0,0,uVar12,*(undefined4 *)((long)plVar5 + 0xa4),&uStack_60,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00718204((int)lVar4,uVar10,(int)lVar1,uVar11,0,0,lVar7,lVar8,uVar6);
		//   return;
		// }
	}

	// RVA: 0x71BD80
	public void AddClick(BitControl control, MouseClickEventHandler e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$AddClick @ 0x71BD80
		// // void BaseGUIMenu__AddClick (BaseGUIMenu_o* __this, BitControl_o* control, Bitverse_Unity_Gui_MouseClickEventHandler_o* e, const MethodInfo* method);
		//
		// void FUN_0071bd80(void)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   undefined8 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uStack_60;
		//   undefined4 uStack_5c;
		//   undefined4 uStack_58;
		//   undefined4 uStack_54;
		//
		//   if (unaff_x22 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar5 = *(undefined8 *)(unaff_x22 + 0xb8);
		//   if ((bRam00000000014c8e86 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014515d0);
		//     bRam00000000014c8e86 = 1;
		//   }
		//   FUN_00711e58();
		//   uVar7 = *(undefined8 *)PTR_DAT_01455be8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar7 = FUN_008f1c98(uVar7,0);
		//   lVar6 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c(uVar5,0,uVar7);
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&uStack_60,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack_5c,uStack_60));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&uStack_60);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       uRam00000000000000ab = 0;
		//       FUN_0051ea2c(0);
		//       uRam00000000000000aa = 0;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x20;
		//       plVar4[0x17] = unaff_x21;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(undefined1 *)((long)plVar4 + 0xab) = 0;
		//       *(undefined1 *)((long)plVar4 + 0xaa) = 0;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar9 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar10 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar10 = (undefined4)plVar4[0x14];
		//   }
		//   uStack_60 = 0;
		//   uStack_5c = 0;
		//   uStack_58 = 0;
		//   uStack_54 = 0;
		//   func_0x00ba323c(0,0,uVar10,*(undefined4 *)((long)plVar4 + 0xa4),&uStack_60,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00718204((int)lVar6,uVar8,(int)lVar1,uVar9,0,0);
		//   return;
		// }
	}

	// RVA: 0x71BDB8
	public void AddDown(BitControl control, MouseDownEventHandler e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$AddDown @ 0x71BDB8
		// // void BaseGUIMenu__AddDown (BaseGUIMenu_o* __this, BitControl_o* control, Bitverse_Unity_Gui_MouseDownEventHandler_o* e, const MethodInfo* method);
		//
		// void FUN_0071bdb8(undefined8 param_1,undefined8 param_2,byte param_3,byte param_4,long param_5,
		//                  long param_6,undefined8 param_7,undefined8 param_8)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uStack_a0;
		//   undefined4 uStack_9c;
		//   undefined4 uStack_98;
		//   undefined4 uStack_94;
		//
		//   if ((bRam00000000014c8e86 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014515d0);
		//     bRam00000000014c8e86 = 1;
		//   }
		//   FUN_00711e58();
		//   uVar6 = *(undefined8 *)PTR_DAT_01455be8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar6 = FUN_008f1c98(uVar6,0);
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   plVar4 = (long *)FUN_0071c12c(param_7,0,uVar6);
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&uStack_a0,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar6 = FUN_0051f818(CONCAT44(uStack_9c,uStack_a0));
		//       FUN_0051e99c(uVar6,0,0);
		//       func_0x005fd748(&uStack_a0);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar5);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = param_6;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = param_5;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = param_4 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = param_3 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = param_5;
		//       plVar4[0x17] = param_6;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = param_4 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = param_3 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4,param_8,*(undefined8 *)(*plVar4 + 0x200));
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar5 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack_a0 = 0;
		//   uStack_9c = 0;
		//   uStack_98 = 0;
		//   uStack_94 = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&uStack_a0,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00718204((int)lVar5,uVar7,(int)lVar1,uVar8,param_1,param_2,param_3 & 1,param_4 & 1,param_5,
		//                param_6,param_7);
		//   return;
		// }
	}

	// RVA: 0x71BDF0
	public void AddUp(BitControl control, MouseUpEventHandler e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$AddUp @ 0x71BDF0
		// // void BaseGUIMenu__AddUp (BaseGUIMenu_o* __this, BitControl_o* control, Bitverse_Unity_Gui_MouseUpEventHandler_o* e, const MethodInfo* method);
		//
		// void FUN_0071bdf0(ulong param_1,undefined8 param_2,undefined8 param_3,byte param_4,byte param_5,
		//                  long param_6,long param_7,undefined8 param_8,undefined8 param_9)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long unaff_x25;
		//   undefined8 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014515d0);
		//     *(undefined1 *)(unaff_x25 + 0xe86) = 1;
		//   }
		//   FUN_00711e58();
		//   uVar6 = *(undefined8 *)PTR_DAT_01455be8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar6 = FUN_008f1c98(uVar6,0);
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   plVar4 = (long *)FUN_0071c12c(param_8,0,uVar6);
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar6 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar6,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar5);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = param_7;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = param_6;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = param_5 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = param_4 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = param_6;
		//       plVar4[0x17] = param_7;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = param_5 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = param_4 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4,param_9,*(undefined8 *)(*plVar4 + 0x200));
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar5 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar5,uVar7,(int)lVar1,uVar8,param_2,param_3,param_4 & 1,param_5 & 1,param_6,
		//                param_7,param_8);
		//   return;
		// }
	}

	// RVA: 0x71BE28
	public void AddEnter(BitControl control, MouseEnterEventHandler e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$AddEnter @ 0x71BE28
		// // void BaseGUIMenu__AddEnter (BaseGUIMenu_o* __this, BitControl_o* control, Bitverse_Unity_Gui_MouseEnterEventHandler_o* e, const MethodInfo* method);
		//
		// void FUN_0071be28(void)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined1 in_w8;
		//   long lVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   long unaff_x25;
		//   undefined8 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   *(undefined1 *)(unaff_x25 + 0xe86) = in_w8;
		//   FUN_00711e58();
		//   uVar6 = *(undefined8 *)PTR_DAT_01455be8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar6,0);
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar6 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar6,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar5);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar5 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar5,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE60
	protected virtual void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnAwake @ 0x71BE60
		// // void BaseGUIMenu__OnAwake (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be60(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_008f1c98(param_1,0);
		//   lVar6 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE64
	protected virtual void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnStart @ 0x71BE64
		// // void BaseGUIMenu__OnStart (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be64(void)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_008f1c98();
		//   lVar6 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE68
	protected virtual void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnShow @ 0x71BE68
		// // void BaseGUIMenu__OnShow (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be68(void)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar6 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE6C
	protected virtual void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnClose @ 0x71BE6C
		// // void BaseGUIMenu__OnClose (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be6c(long param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar6 = **(long **)(param_1 + 0x520);
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE70
	public virtual void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnBackClick @ 0x71BE70
		// // void BaseGUIMenu__OnBackClick (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be70(long *param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar6 = *param_1;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE74
	public virtual void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnNextClick @ 0x71BE74
		// // void BaseGUIMenu__OnNextClick (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be74(long *param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar6 = *param_1;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE78
	public virtual int OnGetMenuId() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnGetMenuId @ 0x71BE78
		// // int32_t BaseGUIMenu__OnGetMenuId (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be78(long param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   long lVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE80
	public virtual bool OnMenuClick(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$OnMenuClick @ 0x71BE80
		// // bool BaseGUIMenu__OnMenuClick (BaseGUIMenu_o* __this, int32_t id, const MethodInfo* method);
		//
		// void FUN_0071be80(long param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   long lVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0(param_1);
		//   }
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}

	// RVA: 0x71BE88
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BaseGUIMenu$$.ctor @ 0x71BE88
		// // void BaseGUIMenu___ctor (BaseGUIMenu_o* __this, const MethodInfo* method);
		//
		// void FUN_0071be88(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   byte unaff_w22;
		//   byte unaff_w23;
		//   long lVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_005013d0(param_1);
		//   plVar4 = (long *)FUN_0071c12c();
		//   if (plVar4 != (long *)0x0) {
		//     if (*plVar4 != *(long *)PTR_DAT_014529c8) {
		//       FUN_005555dc(&stack0x00000010,*(undefined8 *)(*plVar4 + 0x40));
		//       uVar5 = FUN_0051f818(CONCAT44(uStack0000000000000014,uStack0000000000000010));
		//       FUN_0051e99c(uVar5,0,0);
		//       func_0x005fd748(&stack0x00000010);
		//       plVar4 = (long *)0x0;
		//     }
		//   }
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 8) {
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000050 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000030 = 1;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000034 = 1;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b8 = unaff_x20;
		//       FUN_0051ea2c(0);
		//       lRam00000000000000b0 = unaff_x21;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000ab = unaff_w22 & 1;
		//       FUN_0051ea2c(0);
		//       bRam00000000000000aa = unaff_w23 & 1;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       plVar4[0x16] = unaff_x21;
		//       plVar4[0x17] = unaff_x20;
		//       *(undefined2 *)(plVar4 + 10) = 0x101;
		//       plVar4[6] = 0x100000001;
		//       *(byte *)((long)plVar4 + 0xab) = unaff_w22 & 1;
		//       *(byte *)((long)plVar4 + 0xaa) = unaff_w23 & 1;
		//     }
		//     (**(code **)(*plVar4 + 0x1f8))(plVar4);
		//     bVar2 = plVar4 == (long *)0x0;
		//   }
		//   else if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     bVar2 = true;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   lVar6 = plVar4[4];
		//   uVar7 = *(undefined4 *)((long)plVar4 + 0x24);
		//   lVar1 = plVar4[5];
		//   uVar8 = *(undefined4 *)((long)plVar4 + 0x2c);
		//   if (bVar2) {
		//     FUN_0051ea2c(0);
		//     uVar9 = uRam00000000000000a0;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar9 = (undefined4)plVar4[0x14];
		//   }
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   in_stack_00000018 = 0;
		//   uStack000000000000001c = 0;
		//   func_0x00ba323c(0,0,uVar9,*(undefined4 *)((long)plVar4 + 0xa4),&stack0x00000010,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = CONCAT44(in_stack_00000018,uStack0000000000000014);
		//   uStack000000000000000c = uStack000000000000001c;
		//   FUN_00718204((int)lVar6,uVar7,(int)lVar1,uVar8,unaff_w23 & 1,unaff_w22 & 1);
		//   return;
		// }
	}
}
