// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3907 | Namespace: (global) | Type: Init
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Init : MonoBehaviour
{
	// Fields
	private bool _starting; // 0x18

	// Methods

	// RVA: 0x6F065C
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Init$$Start @ 0x6F065C
		// // void Init__Start (Init_o* __this, const MethodInfo* method);
		//
		// void FUN_006f065c(void)
		//
		// {
		//   long unaff_x29;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   ulong in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack0000000000000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 in_stack_00000038;
		//
		//   FUN_0074d490();
		//   uVar1 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar2 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000028 = 0;
		//   _uStack0000000000000020 = 0;
		//   FUN_0074d490(uVar1,0,uVar2,&stack0x00000020,0);
		//   func_0x00c32224(uStack0000000000000030,uStack0000000000000034,in_stack_00000038,
		//                   uStack0000000000000020,uStack0000000000000024,in_stack_00000028,0);
		//   uVar1 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar2 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_0074d490(uVar1,0,uVar2,&stack0x00000010,0);
		//   uVar1 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar2 = func_0x00ba3290(unaff_x29 + -0x20,0);
		//   FUN_0074d490(uVar1,0,uVar2);
		//   func_0x00c32224(in_stack_00000010 & 0xffffffff,in_stack_00000010._4_4_,in_stack_00000018,0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6F0730
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Init$$Update @ 0x6F0730
		// // void Init__Update (Init_o* __this, const MethodInfo* method);
		//
		// void FUN_006f0730(undefined1 param_1 [16],undefined1 param_2 [16])
		//
		// {
		//   undefined4 uStack0000000000000000;
		//   undefined4 uStack0000000000000004;
		//   undefined4 in_stack_00000008;
		//   undefined4 in_stack_00000018;
		//
		//   func_0x00c32224(param_1,param_2,in_stack_00000018,uStack0000000000000000,uStack0000000000000004,
		//                   in_stack_00000008,0);
		//   return;
		// }
	}

	// RVA: 0x6F0990
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Init$$.ctor @ 0x6F0990
		// // void Init___ctor (Init_o* __this, const MethodInfo* method);
		//
		// void FUN_006f0990(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar8;
		//   uint uVar9;
		//   undefined4 uVar10;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x20 + 0xb60) = 1;
		//   uVar3 = FUN_006e5bb8();
		//   puVar1 = PTR_DAT_0142e218;
		//   lVar7 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar7);
		//   }
		//   uVar4 = func_0x00b9efa4(uVar3,0,0);
		//   if ((uVar4 & 1) != 0) {
		//     lVar7 = FUN_006e5bb8();
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar7 = func_0x00c2a1dc(lVar7,0);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar7 = FUN_00884af4(lVar7,*(undefined8 *)PTR_DAT_01429d30);
		//     puVar2 = PTR_DAT_01436900;
		//     uVar9 = 0;
		//     uVar3 = 0;
		//     while( true ) {
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar7 + 0x18) <= (int)uVar9) break;
		//       if (*(uint *)(lVar7 + 0x18) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       lVar8 = *(long *)(lVar7 + (long)(int)uVar9 * 8 + 0x20);
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = func_0x00b9efa4(lVar8);
		//       if ((uVar4 & 1) != 0) {
		//         if (lVar8 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar6 = *(long *)puVar2;
		//         uVar10 = *(undefined4 *)(lVar8 + 0x304);
		//         if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = func_0x00b98834(uVar10,uVar3,0);
		//       }
		//       uVar9 = uVar9 + 1;
		//     }
		//     lVar7 = *(long *)puVar2;
		//     uVar10 = *(undefined4 *)(unaff_x19 + 0x304);
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar10 = func_0x00b98834((float)uVar3 + -1.0,uVar10,0);
		//     *(undefined4 *)(unaff_x19 + 0x304) = uVar10;
		//   }
		//   return;
		// }
	}
}
