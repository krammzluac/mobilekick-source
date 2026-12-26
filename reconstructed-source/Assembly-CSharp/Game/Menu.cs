// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3919 | Namespace: (global) | Type: Menu
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu : BaseGUIMenu
{
	// Fields
	public static bool sound; // 0x0
	public static Menu current; // 0x8
	private static BaseGUIMenu _lastMenu; // 0x10
	private static BaseGUIMenu _activeMenu; // 0x18
	public Texture[] starsL; // 0x50
	public Texture[] starsR; // 0x58
	public BitControl lbl_title; // 0x60
	public BitControl btn_sound; // 0x68
	public BitControl btn_settings; // 0x70
	public BitControl pnl_main; // 0x78
	public BitControl pnl_buttons; // 0x80
	public BitControl pnl_title; // 0x88
	public BitControl pnl_settings; // 0x90

	// Properties
	public static BaseGUIMenu lastMenu { get; }
	public static BaseGUIMenu activeMenu { get; }

	// Methods

	// RVA: 0x6F6F88
	public static BaseGUIMenu get_lastMenu() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$get_lastMenu @ 0x6F6F88
		// // BaseGUIMenu_o* Menu__get_lastMenu (const MethodInfo* method);
		//
		// void FUN_006f6f88(long param_1,ulong param_2)
		//
		// {
		//   undefined4 uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//
		//   if ((bRam00000000014c8b8c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01422688);
		//     bRam00000000014c8b8c = 1;
		//   }
		//   if (param_2 < 100000000) {
		//     if (param_2 == 0) {
		//       return;
		//     }
		//     goto code_r0x006f7070;
		//   }
		//   uVar3 = param_2 / 100000000;
		//   uVar2 = param_2 % 100000000;
		//   if (param_2 < 10000000000000000) {
		// code_r0x006f7034:
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar1 = FUN_006f6ec4(uVar3 & 0xffffffff);
		//     *(undefined4 *)(param_1 + 0x40) = uVar1;
		//   }
		//   else {
		//     uVar3 = uVar3 + (param_2 / 10000000000000000) * -100000000;
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar1 = FUN_006f6ec4(param_2 / 10000000000000000);
		//     *(undefined4 *)(param_1 + 0x44) = uVar1;
		//     if (uVar3 != 0) goto code_r0x006f7034;
		//   }
		//   param_2 = uVar2;
		//   if (uVar2 == 0) {
		//     return;
		//   }
		// code_r0x006f7070:
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_006f6ec4(param_2 & 0xffffffff);
		//   *(undefined4 *)(param_1 + 0x3c) = uVar1;
		//   return;
		// }
	}

	// RVA: 0x6F6FF0
	public static BaseGUIMenu get_activeMenu() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$get_activeMenu @ 0x6F6FF0
		// // BaseGUIMenu_o* Menu__get_activeMenu (const MethodInfo* method);
		//
		// void FUN_006f6ff0(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined4 uVar2;
		//   ulong in_x9;
		//   long unaff_x19;
		//   ulong uVar3;
		//   ulong unaff_x21;
		//   ulong unaff_x22;
		//
		//   uVar3 = unaff_x22 + unaff_x21 * param_1;
		//   if (in_x9 <= unaff_x22) {
		//     uVar1 = 0;
		//     if (in_x9 != 0) {
		//       uVar1 = unaff_x22 / in_x9;
		//     }
		//     unaff_x21 = unaff_x21 + uVar1 * param_1;
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar1 & 0xffffffff);
		//     *(undefined4 *)(unaff_x19 + 0x44) = uVar2;
		//     if (unaff_x21 == 0) goto code_r0x006f7060;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006f6ec4(unaff_x21 & 0xffffffff);
		//   *(undefined4 *)(unaff_x19 + 0x40) = uVar2;
		// code_r0x006f7060:
		//   if (uVar3 != 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar3 & 0xffffffff);
		//     *(undefined4 *)(unaff_x19 + 0x3c) = uVar2;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F7058
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$OnAwake @ 0x6F7058
		// // void Menu__OnAwake (Menu_o* __this, const MethodInfo* method);
		//
		// void FUN_006f7058(void)
		//
		// {
		//   undefined4 uVar1;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//
		//   uVar1 = FUN_006f6ec4();
		//   *(undefined4 *)(unaff_x19 + 0x40) = uVar1;
		//   if (unaff_x20 != 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar1 = FUN_006f6ec4(unaff_x20 & 0xffffffff);
		//     *(undefined4 *)(unaff_x19 + 0x3c) = uVar1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F70CC
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$OnStart @ 0x6F70CC
		// // void Menu__OnStart (Menu_o* __this, const MethodInfo* method);
		//
		// void FUN_006f70cc(long param_1,uint param_2,ulong param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined4 uVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   long unaff_x22;
		//
		//   if ((*(byte *)(unaff_x22 + 0xb8d) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01454bc0);
		//     *(undefined1 *)(unaff_x22 + 0xb8d) = 1;
		//   }
		//   puVar1 = PTR_DAT_0143fe00;
		//   if (param_2 != 0) {
		//     uVar3 = param_3 % 100000000 + (ulong)(param_2 % 100000000) * 0x91bf00;
		//     uVar4 = (ulong)(param_2 % 100000000) * 0x2af31dc461 + param_3 / 100000000 + uVar3 / 100000000;
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar3 % 100000000);
		//     uVar3 = uVar4 / 100000000;
		//     uVar4 = uVar4 % 100000000;
		//     *(undefined4 *)(param_1 + 0x3c) = uVar2;
		//     if (99999999 < param_2) {
		//       uVar4 = uVar4 + (ulong)(param_2 / 100000000) * 0x91bf00;
		//       uVar3 = uVar3 + (ulong)(param_2 / 100000000) * 0x2af31dc461 + uVar4 / 100000000;
		//       uVar4 = uVar4 % 100000000;
		//     }
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar4);
		//     *(undefined4 *)(param_1 + 0x40) = uVar2;
		//     if (99999999 < uVar3) {
		//       uVar4 = uVar3 / 100000000;
		//       uVar3 = uVar3 % 100000000;
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_006f6ec4(uVar4);
		//       *(undefined4 *)(param_1 + 0x48) = uVar2;
		//     }
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar3 & 0xffffffff);
		//     *(undefined4 *)(param_1 + 0x44) = uVar2;
		//     return;
		//   }
		//   if ((bRam00000000014c8b8c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01422688);
		//     bRam00000000014c8b8c = 1;
		//   }
		//   if (param_3 < 100000000) {
		//     if (param_3 == 0) {
		//       return;
		//     }
		//     goto code_r0x006f7070;
		//   }
		//   uVar4 = param_3 / 100000000;
		//   uVar3 = param_3 % 100000000;
		//   if (param_3 < 10000000000000000) {
		// code_r0x006f7034:
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar4 & 0xffffffff);
		//     *(undefined4 *)(param_1 + 0x40) = uVar2;
		//   }
		//   else {
		//     uVar4 = uVar4 + (param_3 / 10000000000000000) * -100000000;
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(param_3 / 10000000000000000);
		//     *(undefined4 *)(param_1 + 0x44) = uVar2;
		//     if (uVar4 != 0) goto code_r0x006f7034;
		//   }
		//   param_3 = uVar3;
		//   if (uVar3 == 0) {
		//     return;
		//   }
		// code_r0x006f7070:
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006f6ec4(param_3 & 0xffffffff);
		//   *(undefined4 *)(param_1 + 0x3c) = uVar2;
		//   return;
		// }
	}

	// RVA: 0x6F7190
	private void Sound_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$Sound_Click @ 0x6F7190
		// // void Menu__Sound_Click (Menu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_006f7190(void)
		//
		// {
		//   ulong uVar1;
		//   undefined4 uVar2;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   ulong uVar3;
		//   uint unaff_w21;
		//   ulong uVar4;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   ulong unaff_x24;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   ulong unaff_x28;
		//
		//   FUN_005013d0();
		//   uVar2 = FUN_006f6ec4(unaff_w20);
		//   uVar3 = 0;
		//   if (unaff_x24 != 0) {
		//     uVar3 = unaff_x25 / unaff_x24;
		//   }
		//   uVar4 = unaff_x25 + uVar3 * unaff_x23;
		//   *(undefined4 *)(unaff_x19 + 0x3c) = uVar2;
		//   if (unaff_w27 < unaff_w21) {
		//     uVar4 = uVar4 + (unaff_x28 & 0xffffffff) * unaff_x26;
		//     uVar1 = 0;
		//     if (unaff_x24 != 0) {
		//       uVar1 = uVar4 / unaff_x24;
		//     }
		//     uVar3 = uVar3 + (unaff_x28 & 0xffffffff) * 0x2af31dc461 + uVar1;
		//     uVar4 = uVar4 + uVar1 * unaff_x23;
		//   }
		//   if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006f6ec4(uVar4 & 0xffffffff);
		//   *(undefined4 *)(unaff_x19 + 0x40) = uVar2;
		//   if (unaff_x24 - 1 < uVar3) {
		//     uVar4 = 0;
		//     if (unaff_x24 != 0) {
		//       uVar4 = uVar3 / unaff_x24;
		//     }
		//     uVar3 = uVar3 + uVar4 * unaff_x23;
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_006f6ec4(uVar4 & 0xffffffff);
		//     *(undefined4 *)(unaff_x19 + 0x48) = uVar2;
		//   }
		//   if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006f6ec4(uVar3 & 0xffffffff);
		//   *(undefined4 *)(unaff_x19 + 0x44) = uVar2;
		//   return;
		// }
	}

	// RVA: 0x6F733C
	private void UpdateSoundIcon() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$UpdateSoundIcon @ 0x6F733C
		// // void Menu__UpdateSoundIcon (Menu_o* __this, const MethodInfo* method);
		//
		// int FUN_006f733c(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   uint unaff_w19;
		//
		//   iVar2 = 3;
		//   iVar1 = 1;
		//   if (0xfffff < unaff_w19) {
		//     iVar1 = 2;
		//   }
		//   if (unaff_w19 >> 0x1c != 0) {
		//     iVar2 = 4;
		//   }
		//   if (unaff_w19 >> 0x18 != 0) {
		//     iVar1 = iVar2;
		//   }
		//   return iVar1 + 4;
		// }
	}

	// RVA: 0x6F75E4
	private void Settings_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$Settings_Click @ 0x6F75E4
		// // void Menu__Settings_Click (Menu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// int FUN_006f75e4(void)
		//
		// {
		//   int iVar1;
		//   int unaff_w19;
		//   int unaff_w20;
		//
		//   if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   iVar1 = unaff_w20 + 1;
		//   if (unaff_w19 + 2 <= unaff_w20 + 1) {
		//     iVar1 = unaff_w19 + 2;
		//   }
		//   return iVar1;
		// }
	}

	// RVA: 0x6F765C
	public static void Show(BaseGUIMenu menu, int showMenuId = 0) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$Show @ 0x6F765C
		// // void Menu__Show (BaseGUIMenu_o* menu, int32_t showMenuId, const MethodInfo* method);
		//
		// int FUN_006f765c(void)
		//
		// {
		//   ushort uVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   int unaff_w22;
		//
		//   do {
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = func_0x00bd4a18();
		//     if (9 < (ushort)(uVar1 - 0x30)) {
		//       return -2;
		//     }
		//     unaff_w21 = unaff_w21 * unaff_w22 + (uint)uVar1 + -0x30;
		//     unaff_w20 = unaff_w20 + 1;
		//     if (99 < unaff_w21) {
		//       return -2;
		//     }
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = func_0x00bd47c8();
		//   } while (unaff_w20 < iVar2);
		//   return unaff_w21;
		// }
	}

	// RVA: 0x6F7AA0
	public static void ShowPanels(BaseGUIMenu menu) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$ShowPanels @ 0x6F7AA0
		// // void Menu__ShowPanels (BaseGUIMenu_o* menu, const MethodInfo* method);
		//
		// void FUN_006f7aa0(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//
		//   FUN_006f77e4();
		//   *(undefined4 *)(param_1 + 0x2c) = 0x13;
		//   *(byte *)(param_1 + 0x24) = (byte)((ulong)param_3 >> 0x3f) ^ 1;
		//   if ((param_3 == 0) || (*(short *)(param_1 + 0x26) == 0x58)) {
		//     *(int *)(param_1 + 0x3c) = (int)param_3;
		//     *(int *)(param_1 + 0x40) = (int)((ulong)param_3 >> 0x20);
		//     uVar2 = FUN_006f7384(param_1);
		//     uVar3 = uVar2;
		//     if (param_3 == 0) {
		//       uVar3 = 1;
		//     }
		//     *(undefined4 *)(param_1 + 0x30) = uVar2;
		//     *(undefined4 *)(param_1 + 0x38) = uVar3;
		//   }
		//   else {
		//     lVar1 = -param_3;
		//     if (-1 < param_3) {
		//       lVar1 = param_3;
		//     }
		//     FUN_006f6f88(param_1,lVar1);
		//     uVar3 = FUN_006f7384(param_1);
		//     *(undefined4 *)(param_1 + 0x30) = uVar3;
		//     *(undefined4 *)(param_1 + 0x38) = uVar3;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F79B8
	public static void SetTitle(string text) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$SetTitle @ 0x6F79B8
		// // void Menu__SetTitle (System_String_o* text, const MethodInfo* method);
		//
		// void FUN_006f79b8(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   *(int *)(unaff_x19 + 0x3c) = (int)unaff_x20;
		//   *(int *)(unaff_x19 + 0x40) = (int)((ulong)unaff_x20 >> 0x20);
		//   uVar2 = FUN_006f7384();
		//   uVar1 = uVar2;
		//   if (unaff_x20 == 0) {
		//     uVar1 = 1;
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x30) = uVar2;
		//   *(undefined4 *)(unaff_x19 + 0x38) = uVar1;
		//   return;
		// }
	}

	// RVA: 0x6F7F44
	public static Texture GetStarIcon(int starsId, int rate) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$GetStarIcon @ 0x6F7F44
		// // UnityEngine_Texture_o* Menu__GetStarIcon (int32_t starsId, int32_t rate, const MethodInfo* method);
		//
		// int FUN_006f7f44(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined4 unaff_w20;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   iVar1 = FUN_006f8950(unaff_w20);
		//   return iVar1 + 0x10;
		// }
	}

	// RVA: 0x6F73F4
	public static void PlayMusic(AudioClip clip) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$PlayMusic @ 0x6F73F4
		// // void Menu__PlayMusic (UnityEngine_AudioClip_o* clip, const MethodInfo* method);
		//
		// int FUN_006f73f4(void)
		//
		// {
		//   uint uVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long lVar4;
		//   int iVar5;
		//   long unaff_x19;
		//   int unaff_w20;
		//
		//   if (unaff_w20 == 0) {
		//     iVar3 = *(int *)(unaff_x19 + 0x40);
		//     if (iVar3 == 0) {
		//       uVar1 = *(uint *)(unaff_x19 + 0x3c);
		//       if (uVar1 != 0) {
		//         if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((bRam00000000014c8b90 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_014619f8);
		//           bRam00000000014c8b90 = 1;
		//         }
		//         lVar4 = *(long *)PTR_DAT_0143fe00;
		//         if ((uVar1 & 0xffff0000) == 0) {
		//           if (((*(ushort *)(lVar4 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((int)uVar1 < 0x100) {
		//             bVar2 = SBORROW4(uVar1,0x10);
		//             iVar5 = uVar1 - 0x10;
		//             iVar3 = 1;
		//           }
		//           else {
		//             bVar2 = SBORROW4(uVar1,0x1000);
		//             iVar5 = uVar1 - 0x1000;
		//             iVar3 = 3;
		//           }
		//           if (iVar5 < 0 == bVar2) {
		//             iVar3 = iVar3 + 1;
		//           }
		//         }
		//         else {
		//           if (((*(ushort *)(lVar4 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           iVar5 = 3;
		//           iVar3 = 1;
		//           if (0xfffff < uVar1) {
		//             iVar3 = 2;
		//           }
		//           if (uVar1 >> 0x1c != 0) {
		//             iVar5 = 4;
		//           }
		//           if (uVar1 >> 0x18 != 0) {
		//             iVar3 = iVar5;
		//           }
		//           iVar3 = iVar3 + 4;
		//         }
		//         return iVar3;
		//       }
		//       iVar3 = 0;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       iVar3 = FUN_006f72bc(iVar3);
		//       iVar3 = iVar3 + 8;
		//     }
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     iVar3 = FUN_006f72bc(unaff_w20);
		//     iVar3 = iVar3 + 0x10;
		//   }
		//   return iVar3;
		// }
	}

	// RVA: 0x6F7548
	public static void StopMusic() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$StopMusic @ 0x6F7548
		// // void Menu__StopMusic (const MethodInfo* method);
		//
		// int FUN_006f7548(long param_1)
		//
		// {
		//   int iVar1;
		//   short sVar2;
		//   int iVar3;
		//
		//   if ((bRam00000000014c8b93 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01428458);
		//     bRam00000000014c8b93 = 1;
		//   }
		//   sVar2 = *(short *)(param_1 + 0x26);
		//   if (sVar2 == 0x52) {
		//     iVar3 = *(int *)(param_1 + 0x2c) + 2;
		//   }
		//   else {
		//     iVar1 = *(int *)(param_1 + 0x28);
		//     iVar3 = *(int *)(param_1 + 0x2c);
		//     if (iVar3 <= iVar1) {
		//       if (sVar2 == 0x45) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         iVar1 = iVar1 + 1;
		//       }
		//       else {
		//         if (sVar2 != 0x47) {
		//           return iVar3;
		//         }
		//         if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//       }
		//       if (iVar3 + 2 <= iVar1) {
		//         iVar1 = iVar3 + 2;
		//       }
		//       return iVar1;
		//     }
		//   }
		//   return iVar3;
		// }
	}

	// RVA: 0x6F80B4
	public static void ShowScore(int score) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$ShowScore @ 0x6F80B4
		// // void Menu__ShowScore (int32_t score, const MethodInfo* method);
		//
		// void FUN_006f80b4(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   int in_w8;
		//   uint uVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//
		//   uVar1 = unaff_w21 >> 0x10 & 0x1f;
		//   if (in_w8 == 0) {
		//     if (*(uint *)(unaff_x20 + 0x18) < 2) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(int *)(unaff_x20 + 0x24) == 0) {
		//       if (*(uint *)(unaff_x20 + 0x18) < 3) {
		//         uVar3 = FUN_0051f84c();
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (*(int *)(unaff_x20 + 0x28) == 0) {
		//         *(uint *)(unaff_x19 + 0x38) = -uVar1;
		//         *(undefined1 *)(unaff_x19 + 0x24) = 1;
		//         *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         return;
		//       }
		//     }
		//   }
		//   uVar4 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//   if (uVar4 < 3) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//     uVar4 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//   }
		//   if (uVar4 < 2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//     uVar4 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//   }
		//   if (uVar4 == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   FUN_006f70ac();
		//   iVar2 = FUN_006f7384();
		//   *(int *)(unaff_x19 + 0x30) = iVar2;
		//   *(uint *)(unaff_x19 + 0x38) = iVar2 - uVar1;
		//   if ((*(int *)(unaff_x19 + 0x28) != -1) || (*(short *)(unaff_x19 + 0x26) != 0x47)) {
		//     iVar2 = FUN_006f7e8c();
		//     *(int *)(unaff_x19 + 0x30) = *(int *)(unaff_x19 + 0x30) - iVar2;
		//     *(int *)(unaff_x19 + 0x34) = iVar2;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F821C
	public static void HideScore() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$HideScore @ 0x6F821C
		// // void Menu__HideScore (const MethodInfo* method);
		//
		// void FUN_006f821c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//
		//   *(undefined4 *)(unaff_x19 + 0x4c) = 0;
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x21 + 0x18) < unaff_w20) {
		//     uVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,unaff_w20);
		//     *(undefined8 *)(unaff_x19 + 0x18) = uVar1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F7CC8
	public static void ClearButtons() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$ClearButtons @ 0x6F7CC8
		// // void Menu__ClearButtons (const MethodInfo* method);
		//
		// void FUN_006f7cc8(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   int iVar3;
		//   long lVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long lVar9;
		//   ulong uVar10;
		//
		//   puVar1 = PTR_DAT_0143fe00;
		//   iVar2 = -1;
		//   uVar10 = param_1 * 10 & 0xffffffff;
		//   lVar4 = *(long *)PTR_DAT_0143fe00;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar1;
		//   }
		//   uVar7 = (ulong)(param_1 * 10) >> 0x20;
		//   uVar6 = *(ulong *)(**(long **)(lVar4 + 0xb8) + unaff_x21 * 8);
		//   uVar8 = uVar6 >> 0x20;
		//   uVar6 = uVar6 & 0xffffffff;
		//   uVar10 = uVar6 * uVar7 + uVar8 * uVar10 + (uVar6 * uVar10 >> 0x20);
		//   for (lVar9 = uVar8 * uVar7 + (uVar10 >> 0x20); lVar9 < 10000000000000000;
		//       lVar9 = lVar9 * 10 + (uVar10 >> 0x20)) {
		//     uVar10 = ((uVar10 & 0xffffffff) * 4 + (uVar10 & 0xffffffff)) * 2;
		//     iVar2 = iVar2 + -1;
		//   }
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar1;
		//   }
		//   lVar9 = (uVar10 >> 0x1f & 1) + lVar9;
		//   *(int *)(unaff_x19 + 0x38) =
		//        iVar2 + *(int *)(*(long *)(*(long *)(lVar4 + 0xb8) + 8) + unaff_x21 * 4) + 0x11;
		//   iVar2 = FUN_006f753c();
		//   if (iVar2 < 0x11) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_006f6cbc(0x11 - iVar2);
		//     lVar4 = lVar9 + (lVar5 >> 1);
		//     lVar9 = 0;
		//     if (lVar5 != 0) {
		//       lVar9 = lVar4 / lVar5;
		//     }
		//   }
		//   else {
		//     iVar2 = 0x11;
		//   }
		//   if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar4 = FUN_006f6cbc(iVar2);
		//   if (lVar4 <= lVar9) {
		//     iVar2 = iVar2 + 1;
		//     *(int *)(unaff_x19 + 0x38) = *(int *)(unaff_x19 + 0x38) + 1;
		//   }
		//   FUN_006f6f88();
		//   iVar3 = FUN_006f7e8c();
		//   *(int *)(unaff_x19 + 0x30) = iVar2 - iVar3;
		//   *(int *)(unaff_x19 + 0x34) = iVar3;
		//   return;
		// }
	}

	// RVA: 0x6F82C4
	private static void StartLinePosition(BitControl btn) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$StartLinePosition @ 0x6F82C4
		// // void Menu__StartLinePosition (BitControl_o* btn, const MethodInfo* method);
		//
		// void FUN_006f82c4(long param_1,undefined2 param_2)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//
		//   lVar4 = *(long *)(param_1 + 0x18);
		//   iVar1 = *(int *)(param_1 + 0x4c);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (iVar1 == *(int *)(lVar4 + 0x18)) {
		//     FUN_006f8260(param_1,*(int *)(param_1 + 0x4c) + 10);
		//   }
		//   uVar2 = *(uint *)(param_1 + 0x4c);
		//   lVar4 = *(long *)(param_1 + 0x18);
		//   *(uint *)(param_1 + 0x4c) = uVar2 + 1;
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= uVar2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(undefined2 *)(lVar4 + (long)(int)uVar2 * 2 + 0x20) = param_2;
		//   return;
		// }
	}

	// RVA: 0x6F83FC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$.ctor @ 0x6F83FC
		// // void Menu___ctor (Menu_o* __this, const MethodInfo* method);
		//
		// void FUN_006f83fc(long param_1)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   undefined2 unaff_w20;
		//   int unaff_w21;
		//
		//   for (; *(undefined2 *)(param_1 + 0x20) = unaff_w20, 1 < unaff_w21; unaff_w21 = unaff_w21 + -1) {
		//     uVar1 = *(uint *)(unaff_x19 + 0x4c);
		//     param_1 = *(long *)(unaff_x19 + 0x18);
		//     *(uint *)(unaff_x19 + 0x4c) = uVar1 + 1;
		//     if (param_1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(param_1 + 0x18) <= uVar1) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     param_1 = param_1 + (long)(int)uVar1 * 2;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F8404
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu$$.cctor @ 0x6F8404
		// // void Menu___cctor (const MethodInfo* method);
		//
		// void FUN_006f8404(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   char in_NG;
		//   undefined1 in_ZR;
		//   char in_OV;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   undefined2 unaff_w20;
		//   int unaff_w21;
		//   long lVar4;
		//
		//   while (!(bool)in_ZR && in_NG == in_OV) {
		//     uVar1 = *(uint *)(unaff_x19 + 0x4c);
		//     lVar4 = *(long *)(unaff_x19 + 0x18);
		//     *(uint *)(unaff_x19 + 0x4c) = uVar1 + 1;
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar4 + 0x18) <= uVar1) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     iVar2 = unaff_w21 + -1;
		//     in_OV = SBORROW4(iVar2,1);
		//     in_NG = unaff_w21 + -2 < 0;
		//     *(undefined2 *)(lVar4 + (long)(int)uVar1 * 2 + 0x20) = unaff_w20;
		//     unaff_w21 = iVar2;
		//     in_ZR = iVar2 == 1;
		//   }
		//   return;
		// }
	}
}
