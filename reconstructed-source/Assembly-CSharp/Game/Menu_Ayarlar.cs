// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3923 | Namespace: (global) | Type: Menu_Ayarlar
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Ayarlar : BaseGUIMenu
{
	// Fields
	public static Menu_Ayarlar current; // 0x0
	public BitControl btn_n1; // 0x50
	public BitControl btn_b1; // 0x58
	public BitControl btn_n2; // 0x60
	public BitControl btn_b2; // 0x68
	public BitControl set1_value; // 0x70
	public BitControl set2_value; // 0x78
	public Texture img_easy; // 0x80
	public Texture img_hard; // 0x88

	// Methods

	// RVA: 0x536E2C
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$OnAwake @ 0x536E2C
		// // void Menu_Ayarlar__OnAwake (Menu_Ayarlar_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00536e2c(undefined8 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = pthread_self();
		//   *param_1 = uVar1;
		//   pthread_detach();
		//   (*(code *)param_1[2])(param_1[3]);
		//   return 0;
		// }
	}

	// RVA: 0x536F9C
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$OnStart @ 0x536F9C
		// // void Menu_Ayarlar__OnStart (Menu_Ayarlar_o* __this, const MethodInfo* method);
		//
		// void FUN_00536f9c(void)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   undefined8 *in_x10;
		//   long unaff_x20;
		//   undefined8 unaff_x21;
		//   code *unaff_x22;
		//
		//   while( true ) {
		//     *(undefined8 **)(unaff_x20 + 0x50) = in_x10 + -2;
		//     pthread_mutex_unlock();
		//     (*unaff_x22)(unaff_x21);
		//     pthread_mutex_lock();
		//     puVar2 = *(undefined8 **)(unaff_x20 + 0x48);
		//     puVar1 = *(undefined8 **)(unaff_x20 + 0x50);
		//     if (puVar2 == puVar1) break;
		//     unaff_x22 = (code *)*puVar2;
		//     unaff_x21 = puVar2[1];
		//     in_x10 = puVar2 + 2;
		//     if ((in_x10 != puVar1) &&
		//        (uVar4 = (long)puVar1 - (long)in_x10, in_x10 = puVar1, 0 < (long)uVar4)) {
		//       lVar3 = (uVar4 >> 4) + 1;
		//       do {
		//         lVar3 = lVar3 + -1;
		//         puVar2[1] = puVar2[3];
		//         *puVar2 = puVar2[2];
		//         puVar2 = puVar2 + 2;
		//       } while (1 < lVar3);
		//       in_x10 = *(undefined8 **)(unaff_x20 + 0x50);
		//     }
		//   }
		//   (*(code *)PTR_pthread_mutex_unlock_01462570)();
		//   return;
		// }
	}

	// RVA: 0x537168
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$OnShow @ 0x537168
		// // void Menu_Ayarlar__OnShow (Menu_Ayarlar_o* __this, const MethodInfo* method);
		//
		// void FUN_00537168(undefined8 *param_1,undefined1 param_2 [16])
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   undefined8 *unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x22;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//
		//   param_1[1] = param_2._8_8_;
		//   *param_1 = param_2._0_8_;
		//   lVar1 = *(long *)(unaff_x20 + 8);
		//   *(long *)(unaff_x20 + 8) = lVar1 + 0x10;
		//   uVar5 = unaff_x22[1];
		//   uVar4 = *unaff_x22;
		//   puVar2 = (undefined8 *)(lVar1 + -0x10);
		//   uVar3 = (long)puVar2 - (long)unaff_x19;
		//   if (0 < (long)uVar3) {
		//     lVar1 = (uVar3 >> 4) + 1;
		//     do {
		//       lVar1 = lVar1 + -1;
		//       puVar2[1] = puVar2[-1];
		//       *puVar2 = puVar2[-2];
		//       puVar2 = puVar2 + -2;
		//     } while (1 < lVar1);
		//   }
		//   unaff_x19[1] = uVar5;
		//   *unaff_x19 = uVar4;
		//   return;
		// }
	}

	// RVA: 0x5371D4
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$OnNextClick @ 0x5371D4
		// // void Menu_Ayarlar__OnNextClick (Menu_Ayarlar_o* __this, const MethodInfo* method);
		//
		// void FUN_005371d4(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 *puVar4;
		//   undefined8 *unaff_x19;
		//   undefined8 *puVar5;
		//   long *unaff_x20;
		//   undefined8 *unaff_x22;
		//   undefined8 *puVar6;
		//   undefined8 uVar7;
		//
		//   lVar2 = *unaff_x20;
		//   puVar1 = (undefined8 *)FUN_005372c4();
		//   uVar7 = *unaff_x22;
		//   puVar6 = (undefined8 *)((long)puVar1 + ((long)unaff_x19 - lVar2));
		//   puVar6[1] = unaff_x22[1];
		//   *puVar6 = uVar7;
		//   puVar6 = puVar1;
		//   for (puVar3 = (undefined8 *)*unaff_x20; puVar3 != unaff_x19; puVar3 = puVar3 + 2) {
		//     uVar7 = *puVar3;
		//     puVar6[1] = puVar3[1];
		//     *puVar6 = uVar7;
		//     puVar6 = puVar6 + 2;
		//   }
		//   puVar4 = (undefined8 *)unaff_x20[1];
		//   puVar6 = puVar6 + 2;
		//   puVar3 = puVar6;
		//   if (puVar4 != unaff_x19) {
		//     do {
		//       puVar5 = unaff_x19 + 2;
		//       uVar7 = *unaff_x19;
		//       puVar6 = puVar3 + 2;
		//       puVar3[1] = unaff_x19[1];
		//       *puVar3 = uVar7;
		//       unaff_x19 = puVar5;
		//       puVar3 = puVar6;
		//     } while (puVar4 != puVar5);
		//   }
		//   if (*unaff_x20 != 0) {
		//     _ZdlPv();
		//   }
		//   *unaff_x20 = (long)puVar1;
		//   unaff_x20[1] = (long)puVar6;
		//   unaff_x20[2] = (long)(puVar1 + param_1 * 2);
		//   return;
		// }
	}

	// RVA: 0x5374AC
	private void btn_1_click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$btn_1_click @ 0x5374AC
		// // void Menu_Ayarlar__btn_1_click (Menu_Ayarlar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined4
		// FUN_005374ac(undefined8 param_1,undefined8 param_2,undefined1 *param_3,undefined8 *param_4)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined8 uStack_a0;
		//   code *pcStack_98;
		//   undefined8 uStack_90;
		//   undefined8 uStack_88;
		//   ulong uStack_80;
		//   code *pcStack_78;
		//   undefined8 uStack_70;
		//   undefined8 uStack_68;
		//   undefined8 uStack_60;
		//   code *pcStack_58;
		//   undefined8 uStack_50;
		//   undefined8 uStack_48;
		//
		//   uRam00000000014ca758 = FUN_00537748();
		//   if (uRam00000000014ca758 == 0xffffffff) {
		//     lVar2 = getenv("COLUMNS");
		//     if (lVar2 == 0) {
		//       iVar1 = 0;
		//     }
		//     else {
		//       iVar1 = atoi();
		//     }
		//     lVar2 = getenv("LINES");
		//     if (lVar2 != 0) {
		//       lVar2 = atoi();
		//     }
		//     uRam00000000014ca758 = (uint)lVar2 | iVar1 << 0x10;
		//     if ((uint)lVar2 == 0 || iVar1 == 0) {
		//       uRam00000000014ca758 = 0xffffffff;
		//     }
		//   }
		//   *param_4 = 0x14ca758;
		//   iVar1 = tcgetattr(0,0x14ca75c);
		//   if (iVar1 != -1) {
		//     _uRam00000000014ca798 = uRam00000000014ca774;
		//     _uRam00000000014ca7a0 = uRam00000000014ca77c;
		//     uRam00000000014ca788 = uRam00000000014ca764 & 0xfffffffdffffffff;
		//     uRam00000000014ca780 = uRam00000000014ca75c & 0xffffffffffffebff;
		//     _uRam00000000014ca790 = CONCAT26(0x100,(int6)uRam00000000014ca76c);
		//     iVar1 = tcsetattr(0,0,0x14ca780);
		//     if (iVar1 != -1) {
		//       func_0x005feae8(0x14ca748,param_1);
		//       *param_3 = uRam00000000014ca790._1_1_;
		//       param_3[1] = uRam00000000014ca792;
		//       param_3[2] = uRam00000000014ca793;
		//       param_3[3] = uRam00000000014ca794;
		//       param_3[4] = uRam00000000014ca795;
		//       param_3[5] = uRam00000000014ca796;
		//       param_3[6] = uRam00000000014ca797;
		//       param_3[7] = (undefined1)uRam00000000014ca798;
		//       param_3[8] = uRam00000000014ca798._1_1_;
		//       param_3[9] = uRam00000000014ca79a;
		//       param_3[10] = uRam00000000014ca79b;
		//       param_3[0xb] = uRam00000000014ca79c;
		//       param_3[0xc] = uRam00000000014ca79d;
		//       param_3[0xd] = uRam00000000014ca79e;
		//       param_3[0xe] = uRam00000000014ca79f;
		//       param_3[0xf] = (undefined1)uRam00000000014ca7a0;
		//       param_3[0x10] = uRam00000000014ca7a0._1_1_;
		//       if ((bRam00000000014ca7a4 & 1) != 0) {
		//         return 1;
		//       }
		//       uStack_a0 = 0;
		//       pcStack_98 = (code *)0x0;
		//       uStack_90 = 0;
		//       uStack_88 = 0;
		//       uStack_48 = 0;
		//       uStack_50 = 0;
		//       pcStack_58 = FUN_005377f0;
		//       pcStack_78 = (code *)0x0;
		//       uStack_80 = 0;
		//       uStack_68 = 0;
		//       uStack_70 = 0;
		//       uStack_60 = 4;
		//       sigemptyset(&uStack_50);
		//       FUN_0055512c(0x12,&uStack_60,0x14ca7a8);
		//       pcStack_78 = FUN_00537878;
		//       uStack_80 = uStack_80 & 0xffffffff00000000;
		//       sigemptyset(&uStack_70);
		//       FUN_0055512c(2,&uStack_80,0x14ca7c8);
		//       pcStack_98 = FUN_0053788c;
		//       uStack_a0 = CONCAT44(uStack_a0._4_4_,4);
		//       sigemptyset(&uStack_90);
		//       FUN_0055512c(0x1c,&uStack_a0,0x14ca7e8);
		//       bRam00000000014ca7a4 = 1;
		//       func_0x005feae8(0x14ca750,param_2);
		//       func_0x004e15e4(FUN_00537780);
		//       return 1;
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x5375AC
	private void btn_2_click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$btn_2_click @ 0x5375AC
		// // void Menu_Ayarlar__btn_2_click (Menu_Ayarlar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_005375ac(void)
		//
		// {
		//   undefined1 *unaff_x20;
		//   long unaff_x22;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   ulong in_stack_00000020;
		//   code *in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   code *in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 in_stack_00000058;
		//
		//   func_0x005feae8(0x14ca748);
		//   *unaff_x20 = *(undefined1 *)(unaff_x22 + 0x11);
		//   unaff_x20[1] = *(undefined1 *)(unaff_x22 + 0x12);
		//   unaff_x20[2] = *(undefined1 *)(unaff_x22 + 0x13);
		//   unaff_x20[3] = *(undefined1 *)(unaff_x22 + 0x14);
		//   unaff_x20[4] = *(undefined1 *)(unaff_x22 + 0x15);
		//   unaff_x20[5] = *(undefined1 *)(unaff_x22 + 0x16);
		//   unaff_x20[6] = *(undefined1 *)(unaff_x22 + 0x17);
		//   unaff_x20[7] = *(undefined1 *)(unaff_x22 + 0x18);
		//   unaff_x20[8] = *(undefined1 *)(unaff_x22 + 0x19);
		//   unaff_x20[9] = *(undefined1 *)(unaff_x22 + 0x1a);
		//   unaff_x20[10] = *(undefined1 *)(unaff_x22 + 0x1b);
		//   unaff_x20[0xb] = *(undefined1 *)(unaff_x22 + 0x1c);
		//   unaff_x20[0xc] = *(undefined1 *)(unaff_x22 + 0x1d);
		//   unaff_x20[0xd] = *(undefined1 *)(unaff_x22 + 0x1e);
		//   unaff_x20[0xe] = *(undefined1 *)(unaff_x22 + 0x1f);
		//   unaff_x20[0xf] = *(undefined1 *)(unaff_x22 + 0x20);
		//   unaff_x20[0x10] = *(undefined1 *)(unaff_x22 + 0x21);
		//   if ((bRam00000000014ca7a4 & 1) == 0) {
		//     in_stack_00000010 = 0;
		//     in_stack_00000018 = 0;
		//     in_stack_00000058 = 0;
		//     in_stack_00000050 = 0;
		//     in_stack_00000048 = FUN_005377f0;
		//     in_stack_00000028 = (code *)0x0;
		//     in_stack_00000020 = 0;
		//     in_stack_00000038 = 0;
		//     in_stack_00000030 = 0;
		//     in_stack_00000040 = 4;
		//     sigemptyset(&stack0x00000050);
		//     FUN_0055512c(0x12,&stack0x00000040,0x14ca7a8);
		//     in_stack_00000028 = FUN_00537878;
		//     in_stack_00000020 = in_stack_00000020 & 0xffffffff00000000;
		//     sigemptyset(&stack0x00000030);
		//     FUN_0055512c(2,&stack0x00000020,0x14ca7c8);
		//     sigemptyset(&stack0x00000010);
		//     FUN_0055512c(0x1c);
		//     bRam00000000014ca7a4 = 1;
		//     func_0x005feae8(0x14ca750);
		//     func_0x004e15e4(FUN_00537780);
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x5370F0
	private void UpdateQualitySettings() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$UpdateQualitySettings @ 0x5370F0
		// // void Menu_Ayarlar__UpdateQualitySettings (Menu_Ayarlar_o* __this, const MethodInfo* method);
		//
		// void FUN_005370f0(void)
		//
		// {
		//   undefined4 in_w8;
		//
		//   (*(code *)PTR_pthread_setspecific_01461fa8)(in_w8);
		//   return;
		// }
	}

	// RVA: 0x5376EC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ayarlar$$.ctor @ 0x5376EC
		// // void Menu_Ayarlar___ctor (Menu_Ayarlar_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_005376ec(void)
		//
		// {
		//   undefined4 unaff_w20;
		//   long unaff_x23;
		//
		//   sigemptyset();
		//   FUN_0055512c(0x1c);
		//   *(char *)(unaff_x23 + 0x7a4) = (char)unaff_w20;
		//   func_0x005feae8(0x14ca750);
		//   func_0x004e15e4(FUN_00537780);
		//   return unaff_w20;
		// }
	}
}
