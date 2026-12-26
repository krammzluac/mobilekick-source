// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3917 | Namespace: (global) | Type: Loading
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Loading : BaseGUIMenu
{
	// Fields
	private static Loading _current; // 0x0
	private BitControl _label; // 0x50
	private BitControl _loading; // 0x58

	// Methods

	// RVA: 0x6F6A20
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$OnAwake @ 0x6F6A20
		// // void Loading__OnAwake (Loading_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f6a20(undefined8 param_1,uint param_2,undefined8 param_3,undefined4 *param_4)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   ulong uStack_20;
		//   ulong uStack_18;
		//   undefined8 uStack_10;
		//   ulong uStack_8;
		//
		//   if ((bRam00000000014c8b87 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142c5d8);
		//     bRam00000000014c8b87 = 1;
		//   }
		//   puVar1 = PTR_DAT_014584c8;
		//   uStack_18 = 0;
		//   uStack_20 = 0;
		//   uStack_8 = 0;
		//   uStack_10 = 0;
		//   lVar2 = *(long *)PTR_DAT_014584c8;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   uVar3 = (long)&uStack_20 - ((long)**(int **)(lVar2 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar3,0);
		//   uStack_18 = uVar3 | 0xc;
		//   uStack_8 = uStack_8 & 0xffffffffffffff00;
		//   uStack_10 = 0;
		//   *param_4 = 0;
		//   uStack_20 = uVar3;
		//   uVar3 = FUN_006f6b3c(param_1,param_2,&uStack_20,0,param_3,0);
		//   uVar4 = 0;
		//   if ((uVar3 & 1) != 0) {
		//     if ((param_2 >> 9 & 1) == 0) {
		//       uVar3 = FUN_006f4e44(&uStack_20,param_4);
		//     }
		//     else {
		//       uVar3 = FUN_006f4b94(&uStack_20,param_4);
		//     }
		//     if ((uVar3 & 1) == 0) {
		//       uVar4 = 0;
		//     }
		//     else {
		//       uVar4 = 1;
		//     }
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0x6F6A7C
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$OnStart @ 0x6F6A7C
		// // void Loading__OnStart (Loading_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f6a7c(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   uint in_w8;
		//   undefined4 *unaff_x19;
		//   uint unaff_w20;
		//   long *unaff_x23;
		//   long unaff_x29;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x23;
		//   }
		//   uVar1 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar1,0);
		//   *(ulong *)(unaff_x29 + -0x50) = uVar1;
		//   *(ulong *)(unaff_x29 + -0x48) = uVar1 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *unaff_x19 = 0;
		//   uVar1 = FUN_006f6b3c();
		//   uVar2 = 0;
		//   if ((uVar1 & 1) != 0) {
		//     if ((unaff_w20 >> 9 & 1) == 0) {
		//       uVar1 = FUN_006f4e44(unaff_x29 + -0x50);
		//     }
		//     else {
		//       uVar1 = FUN_006f4b94(unaff_x29 + -0x50);
		//     }
		//     if ((uVar1 & 1) == 0) {
		//       uVar2 = 0;
		//     }
		//     else {
		//       uVar2 = 1;
		//     }
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x6F6B24
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$OnShow @ 0x6F6B24
		// // void Loading__OnShow (Loading_o* __this, const MethodInfo* method);
		//
		// void FUN_006f6b24(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6F6B84
	protected override void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$OnClose @ 0x6F6B84
		// // void Loading__OnClose (Loading_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x006f6bbc) */
		//
		// undefined8 FUN_006f6b84(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined4 unaff_w24;
		//
		//   uVar2 = FUN_006f5914(&stack0x00000008,unaff_w24);
		//   if (((uVar2 & 1) == 0) ||
		//      ((iVar1 = func_0x00bd47c8(), 0 < iVar1 && (uVar2 = FUN_006f64c4(), (uVar2 & 1) == 0)))) {
		//     uVar3 = 0;
		//   }
		//   else {
		//     uVar3 = 1;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x6F6BCC
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$Update @ 0x6F6BCC
		// // void Loading__Update (Loading_o* __this, const MethodInfo* method);
		//
		// bool FUN_006f6bcc(void)
		//
		// {
		//   ulong uVar1;
		//
		//   uVar1 = FUN_006f64c4();
		//   return (uVar1 & 1) != 0;
		// }
	}

	// RVA: 0x6F084C
	public static void Show(string text, float time, NotifyEvent callback, bool afterClose = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$Show @ 0x6F084C
		// // void Loading__Show (System_String_o* text, float time, NotifyEvent_o* callback, bool afterClose, const MethodInfo* method);
		//
		// void FUN_006f084c(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long lVar6;
		//   long *unaff_x22;
		//   uint uVar7;
		//   undefined8 uVar8;
		//   undefined4 uVar9;
		//
		//   lVar2 = FUN_00884af4();
		//   puVar1 = PTR_DAT_01436900;
		//   uVar7 = 0;
		//   uVar8 = 0;
		//   while( true ) {
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(lVar2 + 0x18) <= (int)uVar7) break;
		//     if (*(uint *)(lVar2 + 0x18) <= uVar7) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar6 = *(long *)(lVar2 + (long)(int)uVar7 * 8 + 0x20);
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = func_0x00b9efa4(lVar6);
		//     if ((uVar4 & 1) != 0) {
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = *(long *)puVar1;
		//       uVar9 = *(undefined4 *)(lVar6 + 0x304);
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar8 = func_0x00b9884c(uVar9,uVar8,0);
		//     }
		//     uVar7 = uVar7 + 1;
		//   }
		//   lVar2 = *(long *)puVar1;
		//   uVar9 = *(undefined4 *)(unaff_x19 + 0x304);
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = func_0x00b9884c((float)uVar8 + 1.0,uVar9,0);
		//   *(undefined4 *)(unaff_x19 + 0x304) = uVar9;
		//   return;
		// }
	}

	// RVA: 0x6F6C80
	public static void Show(string text) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$Show @ 0x6F6C80
		// // void Loading__Show (System_String_o* text, const MethodInfo* method);
		//
		// void FUN_006f6c80(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long unaff_x19;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x19 + 0xb89) = 1;
		//   puVar1 = *(undefined8 **)(*(long *)PTR_DAT_0143fe00 + 0xb8);
		//   *puVar1 = &UNK_00fa5490;
		//   puVar1[1] = &UNK_00fa9490;
		//   puVar1[2] = &UNK_00fab490;
		//   puVar1[3] = &UNK_00fab4b0;
		//   puVar1[4] = &UNK_00fab4d0;
		//   puVar1[5] = &UNK_00fab568;
		//   return;
		// }
	}

	// RVA: 0x6F6DE4
	public static void Hide() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$Hide @ 0x6F6DE4
		// // void Loading__Hide (const MethodInfo* method);
		//
		// void FUN_006f6de4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6F6E48
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Loading$$.ctor @ 0x6F6E48
		// // void Loading___ctor (Loading_o* __this, const MethodInfo* method);
		//
		// uint FUN_006f6e48(void)
		//
		// {
		//   long lVar1;
		//   int unaff_w19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//
		//   lVar1 = *unaff_x21;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar1 = *unaff_x21;
		//   }
		//   lVar1 = *(long *)(*(long *)(lVar1 + 0xb8) + 0x28);
		//   return *(uint *)(lVar1 + (long)(unaff_w19 + unaff_w20 * -100) * 4) |
		//          *(int *)(lVar1 + (long)unaff_w20 * 4) << 8;
		// }
	}
}
