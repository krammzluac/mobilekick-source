// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3934 | Namespace: (global) | Type: Menu_Login
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Login : BaseGUIMenu
{
	// Fields
	public static Menu_Login current; // 0x0
	public BitControl panel; // 0x50
	public BitControl btn_1; // 0x58
	public BitControl btn_2; // 0x60

	// Methods

	// RVA: 0x53FEB8
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$OnAwake @ 0x53FEB8
		// // void Menu_Login__OnAwake (Menu_Login_o* __this, const MethodInfo* method);
		//
		// int FUN_0053feb8(code *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   int iVar2;
		//   long *plVar3;
		//   long lVar4;
		//   undefined8 *unaff_x19;
		//   long unaff_x29;
		//   undefined8 in_stack_00000018;
		//
		//   if (param_1 == (code *)0x0) {
		//     iVar2 = -0x7ffbfeac;
		//   }
		//   else {
		//     iVar2 = FUN_0054273c(*(undefined8 *)(unaff_x29 + -0x18),&stack0x00000018);
		//     if (-1 < iVar2) {
		//       plVar3 = (long *)(*param_1)();
		//       uVar1 = in_stack_00000018;
		//       lVar4 = FUN_005401d4(0x14ca9a8);
		//       (**(code **)(*plVar3 + 0x10))();
		//       FUN_00542748(uVar1);
		//       plVar3 = *(long **)(lVar4 + 0x28);
		//       (**(code **)(*plVar3 + 8))(plVar3);
		//       iVar2 = 0;
		//       *unaff_x19 = plVar3;
		//     }
		//   }
		//   func_0x005fd748(&stack0x00000020);
		//   FUN_005558b0(0x14ca9d8);
		//   return iVar2;
		// }
	}

	// RVA: 0x53FF14
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$OnStart @ 0x53FF14
		// // void Menu_Login__OnStart (Menu_Login_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053ff14(void)
		//
		// {
		//   undefined8 *unaff_x19;
		//   long unaff_x20;
		//   long *plVar1;
		//
		//   plVar1 = *(long **)(unaff_x20 + 0x28);
		//   (**(code **)(*plVar1 + 8))(plVar1);
		//   *unaff_x19 = plVar1;
		//   func_0x005fd748(&stack0x00000020);
		//   FUN_005558b0(0x14ca9d8);
		//   return 0;
		// }
	}

	// RVA: 0x53FFFC
	public void LoginStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$LoginStart @ 0x53FFFC
		// // void Menu_Login__LoginStart (Menu_Login_o* __this, const MethodInfo* method);
		//
		// void FUN_0053fffc(void)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_0054002c(unaff_x19 + 0x9a8,*(undefined8 *)(unaff_x19 + 0x9b8));
		//   *(long *)(unaff_x19 + 0x9c0) = unaff_x19 + 0x9b0;
		//   *(undefined8 *)(unaff_x19 + 0x9b8) = 0;
		//   *(long *)(unaff_x19 + 0x9c8) = unaff_x19 + 0x9b0;
		//   *(undefined8 *)(unaff_x19 + 0x9d0) = 0;
		//   return;
		// }
	}

	// RVA: 0x540090
	private void Btn1_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$Btn1_Click @ 0x540090
		// // void Menu_Login__Btn1_Click (Menu_Login_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// long FUN_00540090(long param_1,undefined8 *param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//
		//   lVar3 = param_1 + 8;
		//   lVar1 = FUN_005400f4(param_1,*(undefined8 *)(param_1 + 0x10),lVar3,param_2);
		//   if ((lVar3 != lVar1) &&
		//      (uVar2 = FUN_00540160(param_1,*param_2,*(undefined8 *)(lVar1 + 0x20)), (uVar2 & 1) == 0)) {
		//     lVar3 = lVar1;
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x540118
	private void Btn2_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$Btn2_Click @ 0x540118
		// // void Menu_Login__Btn2_Click (Menu_Login_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// long FUN_00540118(void)
		//
		// {
		//   ulong uVar1;
		//   long unaff_x20;
		//   long unaff_x22;
		//   long lVar2;
		//
		//   do {
		//     while (lVar2 = unaff_x22, uVar1 = FUN_00540160(), (uVar1 & 1) != 0) {
		//       unaff_x22 = *(long *)(lVar2 + 0x18);
		//       if (*(long *)(lVar2 + 0x18) == 0) {
		//         return unaff_x20;
		//       }
		//     }
		//     unaff_x20 = lVar2;
		//     unaff_x22 = *(long *)(lVar2 + 0x10);
		//   } while (*(long *)(lVar2 + 0x10) != 0);
		//   return lVar2;
		// }
	}

	// RVA: 0x540204
	private void DoLogin(bool showErrors) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$DoLogin @ 0x540204
		// // void Menu_Login__DoLogin (Menu_Login_o* __this, bool showErrors, const MethodInfo* method);
		//
		// undefined1  [16] FUN_00540204(void)
		//
		// {
		//   undefined1 auVar1 [16];
		//
		//   auVar1._0_8_ = FUN_005402d0();
		//   auVar1._8_8_ = 1;
		//   return auVar1;
		// }
	}

	// RVA: 0x54035C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$.ctor @ 0x54035C
		// // void Menu_Login___ctor (Menu_Login_o* __this, const MethodInfo* method);
		//
		// void FUN_0054035c(void)
		//
		// {
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x540364
	private void <LoginStart>b__6_0() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$<LoginStart>b__6_0 @ 0x540364
		// // void Menu_Login___LoginStart_b__6_0 (Menu_Login_o* __this, const MethodInfo* method);
		//
		// long FUN_00540364(undefined8 param_1,undefined8 *param_2)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//
		//   lVar1 = _Znwm(0x38);
		//   *(undefined8 *)(lVar1 + 0x20) = *param_2;
		//   FUN_0054273c(param_2[2],lVar1 + 0x30);
		//   plVar2 = (long *)param_2[1];
		//   *(long **)(lVar1 + 0x28) = plVar2;
		//   (**(code **)(*plVar2 + 8))();
		//   return lVar1;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x54036C
	private void <Btn1_Click>b__7_0() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Login$$<Btn1_Click>b__7_0 @ 0x54036C
		// // void Menu_Login___Btn1_Click_b__7_0 (Menu_Login_o* __this, const MethodInfo* method);
		//
		// long FUN_0054036c(undefined8 param_1,undefined8 *param_2)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//
		//   lVar1 = _Znwm(0x38);
		//   *(undefined8 *)(lVar1 + 0x20) = *param_2;
		//   FUN_0054273c(param_2[2],lVar1 + 0x30);
		//   plVar2 = (long *)param_2[1];
		//   *(long **)(lVar1 + 0x28) = plVar2;
		//   (**(code **)(*plVar2 + 8))();
		//   return lVar1;
		// }
	}
}
