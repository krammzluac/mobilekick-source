// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3791 | Namespace: (global) | Type: HSGameData
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class HSGameData
{
	// Fields
	public const int version = 1;
	public static HSGameData current; // 0x0
	public int fileVersion; // 0x10
	public int score; // 0x14
	public int level; // 0x18

	// Methods

	// RVA: 0x6F0534
	public static void Save() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] HSGameData$$Save @ 0x6F0534
		// // void HSGameData__Save (const MethodInfo* method);
		//
		// void FUN_006f0534(undefined8 param_1)
		//
		// {
		//   long unaff_x29;
		//   float fVar1;
		//   float fVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   ulong in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack0000000000000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   ulong in_stack_00000030;
		//   undefined4 in_stack_00000038;
		//   undefined4 uStack0000000000000040;
		//   undefined4 uStack0000000000000044;
		//   undefined4 in_stack_00000048;
		//   ulong in_stack_00000050;
		//   undefined4 in_stack_00000058;
		//
		//   uVar3 = func_0x00ba339c(param_1,0);
		//   uVar4 = func_0x00ba3290(unaff_x29 + -0x20,0);
		//   *(undefined4 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   FUN_0074d490(uVar3,0,uVar4,unaff_x29 + -0x40,0);
		//   func_0x00c32224(*(undefined4 *)(unaff_x29 + -0x30),*(undefined4 *)(unaff_x29 + -0x2c),
		//                   *(undefined4 *)(unaff_x29 + -0x28),*(undefined4 *)(unaff_x29 + -0x40),
		//                   *(undefined4 *)(unaff_x29 + -0x3c),*(undefined4 *)(unaff_x29 + -0x38),0);
		//   uVar3 = func_0x00ba339c(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba3290(unaff_x29 + -0x20,0);
		//   in_stack_00000058 = 0;
		//   in_stack_00000050 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000050,0);
		//   uVar3 = func_0x00ba339c(unaff_x29 + -0x20,0);
		//   fVar1 = (float)func_0x00ba3290(unaff_x29 + -0x20,0);
		//   fVar2 = (float)func_0x00ba33cc(unaff_x29 + -0x20,0);
		//   in_stack_00000048 = 0;
		//   _uStack0000000000000040 = 0;
		//   FUN_0074d490(uVar3,0,fVar1 + fVar2,&stack0x00000040,0);
		//   func_0x00c32224(in_stack_00000050 & 0xffffffff,in_stack_00000050._4_4_,in_stack_00000058,
		//                   uStack0000000000000040,uStack0000000000000044,in_stack_00000048,0);
		//   uVar3 = func_0x00ba339c(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000038 = 0;
		//   in_stack_00000030 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000030,0);
		//   uVar3 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000028 = 0;
		//   _uStack0000000000000020 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000020,0);
		//   func_0x00c32224(in_stack_00000030 & 0xffffffff,in_stack_00000030._4_4_,in_stack_00000038,
		//                   uStack0000000000000020,uStack0000000000000024,in_stack_00000028,0);
		//   uVar3 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000010,0);
		//   uVar3 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba3290(unaff_x29 + -0x20,0);
		//   FUN_0074d490(uVar3,0,uVar4);
		//   func_0x00c32224(in_stack_00000010 & 0xffffffff,in_stack_00000010._4_4_,in_stack_00000018,0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6F05BC
	public static void Load() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] HSGameData$$Load @ 0x6F05BC
		// // void HSGameData__Load (const MethodInfo* method);
		//
		// void FUN_006f05bc(void)
		//
		// {
		//   long unaff_x29;
		//   float fVar1;
		//   float fVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   ulong in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack0000000000000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   ulong in_stack_00000030;
		//   undefined4 in_stack_00000038;
		//   undefined4 uStack0000000000000040;
		//   undefined4 uStack0000000000000044;
		//   undefined4 in_stack_00000048;
		//   undefined4 uStack0000000000000050;
		//   undefined4 uStack0000000000000054;
		//   undefined4 in_stack_00000058;
		//
		//   FUN_0074d490();
		//   uVar3 = func_0x00ba339c(unaff_x29 + -0x20,0);
		//   fVar1 = (float)func_0x00ba3290(unaff_x29 + -0x20,0);
		//   fVar2 = (float)func_0x00ba33cc(unaff_x29 + -0x20,0);
		//   in_stack_00000048 = 0;
		//   _uStack0000000000000040 = 0;
		//   FUN_0074d490(uVar3,0,fVar1 + fVar2,&stack0x00000040,0);
		//   func_0x00c32224(uStack0000000000000050,uStack0000000000000054,in_stack_00000058,
		//                   uStack0000000000000040,uStack0000000000000044,in_stack_00000048,0);
		//   uVar3 = func_0x00ba339c(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000038 = 0;
		//   in_stack_00000030 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000030,0);
		//   uVar3 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000028 = 0;
		//   _uStack0000000000000020 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000020,0);
		//   func_0x00c32224(in_stack_00000030 & 0xffffffff,in_stack_00000030._4_4_,in_stack_00000038,
		//                   uStack0000000000000020,uStack0000000000000024,in_stack_00000028,0);
		//   uVar3 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_0074d490(uVar3,0,uVar4,&stack0x00000010,0);
		//   uVar3 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar4 = func_0x00ba3290(unaff_x29 + -0x20,0);
		//   FUN_0074d490(uVar3,0,uVar4);
		//   func_0x00c32224(in_stack_00000010 & 0xffffffff,in_stack_00000010._4_4_,in_stack_00000018,0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6F0654
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] HSGameData$$.ctor @ 0x6F0654
		// // void HSGameData___ctor (HSGameData_o* __this, const MethodInfo* method);
		//
		// void FUN_006f0654(void)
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
		//   ulong uStack0000000000000030;
		//   undefined4 uStack0000000000000038;
		//
		//   uStack0000000000000038 = 0;
		//   uStack0000000000000030 = 0;
		//   FUN_0074d490();
		//   uVar1 = func_0x00ba3280(unaff_x29 + -0x20,0);
		//   uVar2 = func_0x00ba33ac(unaff_x29 + -0x20,0);
		//   in_stack_00000028 = 0;
		//   _uStack0000000000000020 = 0;
		//   FUN_0074d490(uVar1,0,uVar2,&stack0x00000020,0);
		//   func_0x00c32224(uStack0000000000000030 & 0xffffffff,uStack0000000000000030._4_4_,
		//                   uStack0000000000000038,uStack0000000000000020,uStack0000000000000024,
		//                   in_stack_00000028,0);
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
}
