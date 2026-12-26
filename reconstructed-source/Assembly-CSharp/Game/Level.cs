// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3865 | Namespace: (global) | Type: Level
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Level
{
	// Fields
	public static Level current; // 0x0
	public static List<Level> levels; // 0x8
	public static Action OnLevelChanged; // 0x10
	public int num; // 0x10
	public float time; // 0x14
	public float distance; // 0x18
	public int shotCount; // 0x1C
	public int startScore; // 0x20
	public int score; // 0x24
	public int ballLimit; // 0x28
	public int ballCount; // 0x2C
	public int targetLimit; // 0x30
	public int targetCount; // 0x34
	public bool useBlocks; // 0x38
	public bool useGk; // 0x39

	// Properties
	public Game game { get; }
	public StadiumController stadium { get; }
	public CameraController cam { get; }
	public Goal goal { get; }
	public Ball ball { get; }
	public GkController goalkeeper { get; }
	public PlayerController player { get; }

	// Methods

	// RVA: 0x6F4EA0
	public static void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$Initialize @ 0x6F4EA0
		// // void Level__Initialize (const MethodInfo* method);
		//
		// undefined8 FUN_006f4ea0(undefined8 param_1,uint *param_2)
		//
		// {
		//   int in_w8;
		//   ushort *in_x9;
		//   uint in_w10;
		//   uint uVar1;
		//   uint in_w11;
		//   uint in_w12;
		//
		//   while( true ) {
		//     uVar1 = in_w11;
		//     if (in_w12 != 0) {
		//       uVar1 = (in_w11 + in_w12) - 0x30;
		//       in_x9 = in_x9 + 1;
		//       if (uVar1 < in_w11) {
		//         return 0;
		//       }
		//     }
		//     in_w8 = in_w8 + -1;
		//     if (in_w8 < 0) break;
		//     if (in_w10 < uVar1) {
		//       return 0;
		//     }
		//     in_w12 = (uint)*in_x9;
		//     in_w11 = uVar1 * 10;
		//   }
		//   *param_2 = uVar1;
		//   return 1;
		// }
	}

	// RVA: 0x6F4F28
	public static Level1 Create(float time, float distance, int ballLimit, int targetLimit, bool useBlocks, bool useGk) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$Create @ 0x6F4F28
		// // Level1_o* Level__Create (float time, float distance, int32_t ballLimit, int32_t targetLimit, bool useBlocks, bool useGk, const MethodInfo* method);
		//
		// undefined8 FUN_006f4f28(undefined8 param_1,ulong *param_2)
		//
		// {
		//   int in_w8;
		//   ushort *in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   ulong uVar1;
		//   ulong in_x12;
		//
		//   while( true ) {
		//     uVar1 = in_x11 * 10;
		//     in_x11 = uVar1;
		//     if (in_x12 != 0) {
		//       in_x11 = (uVar1 + in_x12) - 0x30;
		//       in_x9 = in_x9 + 1;
		//       if (in_x11 < uVar1) {
		//         return 0;
		//       }
		//     }
		//     in_w8 = in_w8 + -1;
		//     if (in_w8 < 0) break;
		//     if (in_x10 < in_x11) {
		//       return 0;
		//     }
		//     in_x12 = (ulong)*in_x9;
		//   }
		//   *param_2 = in_x11;
		//   return 1;
		// }
	}

	// RVA: 0x6F5124
	public static Level GetLevel(int num) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$GetLevel @ 0x6F5124
		// // Level_o* Level__GetLevel (int32_t num, const MethodInfo* method);
		//
		// void FUN_006f5124(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6F5198
	public static void SetLevel(Level level) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$SetLevel @ 0x6F5198
		// // void Level__SetLevel (Level_o* level, const MethodInfo* method);
		//
		// ulong FUN_006f5198(long param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4,
		//                   uint param_5)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   ulong *puVar5;
		//   long lVar6;
		//   undefined4 *puVar7;
		//   long lStack_48;
		//
		//   if ((bRam00000000014c8b82 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145ac38);
		//     bRam00000000014c8b82 = 1;
		//   }
		//   lStack_48 = 0;
		//   if (param_1 == 0) {
		//     uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar4,*(undefined8 *)PTR_DAT_0142f998,0);
		//   }
		//   else {
		//     iVar1 = FUN_0088fba8(0);
		//     lStack_48 = param_1 + iVar1;
		//     uVar2 = FUN_006f5914(&lStack_48,param_2,param_3,0,param_4,param_5 & 1);
		//     lVar6 = lStack_48;
		//     if ((uVar2 & 1) != 0) {
		//       uVar2 = func_0x00bd47c8(param_1,0);
		//       lVar6 = lVar6 - (param_1 + iVar1);
		//       if (lVar6 < 0) {
		//         lVar6 = lVar6 + 1;
		//       }
		//       if (((long)(int)uVar2 <= lVar6 >> 1) || (uVar2 = FUN_006f64c4(param_1), (uVar2 & 1) != 0)) {
		//         return uVar2;
		//       }
		//     }
		//     uVar3 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//     uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//     FUN_007d27c4(uVar4,uVar3,0);
		//   }
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01425578);
		//   puVar5 = (ulong *)FUN_00557724();
		//   puVar7 = (undefined4 *)*puVar5;
		//   *puVar7 = (int)puVar5[2];
		//   puVar7[1] = *(undefined4 *)((long)puVar5 + 0x14);
		//   puVar7[2] = (uint)(byte)puVar5[3];
		//   return *puVar5;
		// }
	}

	// RVA: 0x6F52E8
	public static void SetLevel(int num) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$SetLevel @ 0x6F52E8
		// // void Level__SetLevel (int32_t num, const MethodInfo* method);
		//
		// undefined8 FUN_006f52e8(void)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined4 *puVar2;
		//
		//   FUN_0051e99c();
		//   puVar1 = (undefined8 *)FUN_00557724();
		//   puVar2 = (undefined4 *)*puVar1;
		//   *puVar2 = *(undefined4 *)(puVar1 + 2);
		//   puVar2[1] = *(undefined4 *)((long)puVar1 + 0x14);
		//   puVar2[2] = (uint)*(byte *)(puVar1 + 3);
		//   return *puVar1;
		// }
	}

	// RVA: 0x6F52FC
	public static void NextLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$NextLevel @ 0x6F52FC
		// // void Level__NextLevel (const MethodInfo* method);
		//
		// undefined8 FUN_006f52fc(undefined8 *param_1)
		//
		// {
		//   undefined4 *puVar1;
		//
		//   puVar1 = (undefined4 *)*param_1;
		//   *puVar1 = *(undefined4 *)(param_1 + 2);
		//   puVar1[1] = *(undefined4 *)((long)param_1 + 0x14);
		//   puVar1[2] = (uint)*(byte *)(param_1 + 3);
		//   return *param_1;
		// }
	}

	// RVA: 0x6F5364
	public static void RestartLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$RestartLevel @ 0x6F5364
		// // void Level__RestartLevel (const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// ulong FUN_006f5364(long param_1,ulong param_2,long param_3,undefined8 param_4,uint param_5)
		//
		// {
		//   undefined *puVar1;
		//   undefined1 *puVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   ulong uVar9;
		//   undefined8 uVar10;
		//   undefined4 *puVar11;
		//   undefined8 uVar12;
		//   undefined1 *puVar13;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   undefined8 unaff_x25;
		//   long unaff_x29;
		//   undefined1 auVar14 [16];
		//   undefined1 auStack_30 [48];
		//
		//   puVar2 = auStack_30;
		//   param_2 = param_2 & 0xffffffff;
		//   if ((bRam00000000014c8b7c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423128);
		//     bRam00000000014c8b7c = 1;
		//   }
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x28) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   puVar1 = PTR_DAT_014584c8;
		//   if (param_1 == 0) {
		//     uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009dcac8(uVar8,*(undefined8 *)PTR_DAT_014329a8,0);
		//     uVar7 = uVar8;
		//     uVar12 = 0;
		//     puVar13 = (undefined1 *)0x14c8000;
		//   }
		//   else {
		//     lVar5 = *(long *)PTR_DAT_014584c8;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar1;
		//     }
		//     puVar2 = auStack_30 + -((long)**(int **)(lVar5 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//     memset(puVar2,0);
		//     param_4 = 0;
		//     *(undefined1 **)(unaff_x29 + -0x40) = puVar2;
		//     *(ulong *)(unaff_x29 + -0x38) = (ulong)puVar2 | 0xc;
		//     *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//     *(undefined1 *)(unaff_x29 + -0x28) = 0;
		//     *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//     lVar5 = param_3;
		//     uVar6 = FUN_006f6b3c(param_1,param_2,unaff_x29 + -0x40,0,param_3,0);
		//     param_5 = (uint)lVar5;
		//     puVar13 = puVar2;
		//     if ((uVar6 & 1) == 0) {
		//       lVar5 = func_0x00bd5e74(param_1,0);
		//       if (param_3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = func_0x009a1254(param_3,0);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = func_0x00bd5e7c(lVar5,uVar7,0);
		//       if ((uVar6 & 1) != 0) {
		//         return uVar6;
		//       }
		//       if (param_3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       param_2 = func_0x009a1224(param_3,0);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = func_0x00bd5e7c(lVar5,param_2,0);
		//       if ((uVar6 & 1) != 0) {
		//         return uVar6;
		//       }
		//       if (param_3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = func_0x009a11fc(param_3,0);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = func_0x00bd5e7c(lVar5,uVar7,0);
		//       if ((uVar6 & 1) != 0) {
		//         return uVar6;
		//       }
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//       FUN_007d27c4(uVar8,uVar7,0);
		//       uVar12 = uVar8;
		//     }
		//     else {
		//       puVar11 = *(undefined4 **)(unaff_x29 + -0x40);
		//       *puVar11 = *(undefined4 *)(unaff_x29 + -0x30);
		//       puVar11[1] = *(undefined4 *)(unaff_x29 + -0x2c);
		//       puVar11[2] = (uint)*(byte *)(unaff_x29 + -0x28);
		//       uVar6 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x40),unaff_x29 + -0x48);
		//       if ((uVar6 & 1) != 0) {
		//         return uVar6;
		//       }
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_014556c0,0);
		//       uVar8 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//       FUN_006f5320(uVar8,uVar7);
		//       uVar12 = uVar8;
		//     }
		//   }
		//   uVar10 = *(undefined8 *)PTR_DAT_01461150;
		//   FUN_0051e99c(uVar8,0,uVar10);
		//   auVar14 = FUN_00557724();
		//   uVar6 = auVar14._0_8_;
		//   *(undefined8 *)(puVar2 + -0x50) = unaff_x25;
		//   *(undefined8 *)(puVar2 + -0x40) = unaff_x24;
		//   *(undefined8 *)(puVar2 + -0x38) = unaff_x23;
		//   *(undefined1 **)(puVar2 + -0x30) = puVar13;
		//   *(ulong *)(puVar2 + -0x28) = param_2;
		//   *(undefined8 *)(puVar2 + -0x20) = uVar12;
		//   *(undefined8 *)(puVar2 + -0x18) = uVar7;
		//   *(long *)(puVar2 + -0x10) = unaff_x29;
		//   *(code **)(puVar2 + -8) = FUN_006f5620;
		//   *(undefined8 *)(puVar2 + -0x48) = 0;
		//   if (uVar6 != 0) {
		//     iVar3 = FUN_0088fba8(0);
		//     *(ulong *)(puVar2 + -0x48) = uVar6 + (long)iVar3;
		//     uVar9 = FUN_006f5914(puVar2 + -0x48,auVar14._8_8_ & 0xffffffff,uVar10,0,param_4,param_5 & 1);
		//     if ((uVar9 & 1) != 0) {
		//       lVar5 = *(long *)(puVar2 + -0x48);
		//       iVar4 = func_0x00bd47c8(uVar6,0);
		//       lVar5 = lVar5 - (uVar6 + (long)iVar3);
		//       if (lVar5 < 0) {
		//         lVar5 = lVar5 + 1;
		//       }
		//       if (((long)iVar4 <= lVar5 >> 1) || (uVar6 = FUN_006f64c4(uVar6), (uVar6 & 1) != 0)) {
		//         return 1;
		//       }
		//     }
		//     uVar6 = 0;
		//   }
		//   return uVar6;
		// }
	}

	// RVA: 0x6F53B4
	public Game get_game() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_game @ 0x6F53B4
		// // Game_o* Level__get_game (Level_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// ulong FUN_006f53b4(long param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   uint uVar9;
		//   undefined4 *puVar10;
		//   long unaff_x19;
		//   long lVar11;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   ulong uVar12;
		//   undefined8 unaff_x23;
		//   undefined8 unaff_x24;
		//   undefined8 unaff_x25;
		//   long unaff_x29;
		//   undefined1 auVar13 [16];
		//   undefined8 uStack_50;
		//   long alStack_48 [9];
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   uVar12 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar12,0);
		//   uVar8 = 0;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar12;
		//   *(ulong *)(unaff_x29 + -0x38) = uVar12 | 0xc;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined1 *)(unaff_x29 + -0x28) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar11 = unaff_x19;
		//   uVar3 = FUN_006f6b3c();
		//   uVar9 = (uint)lVar11;
		//   if ((uVar3 & 1) == 0) {
		//     lVar11 = func_0x00bd5e74();
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = func_0x009a1254();
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd5e7c(lVar11,uVar4,0);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     unaff_x21 = func_0x009a1224();
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd5e7c(lVar11,unaff_x21,0);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = func_0x009a11fc();
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd5e7c(lVar11,uVar4,0);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     uVar4 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//     uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//     FUN_007d27c4(uVar5,uVar4,0);
		//   }
		//   else {
		//     puVar10 = *(undefined4 **)(unaff_x29 + -0x40);
		//     *puVar10 = *(undefined4 *)(unaff_x29 + -0x30);
		//     puVar10[1] = *(undefined4 *)(unaff_x29 + -0x2c);
		//     puVar10[2] = (uint)*(byte *)(unaff_x29 + -0x28);
		//     uVar3 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x40),unaff_x29 + -0x48);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     uVar4 = FUN_007c13b8(*(undefined8 *)PTR_DAT_014556c0,0);
		//     uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//     FUN_006f5320(uVar5,uVar4);
		//   }
		//   uVar7 = *(undefined8 *)PTR_DAT_01461150;
		//   FUN_0051e99c(uVar5,0,uVar7);
		//   auVar13 = FUN_00557724();
		//   uVar3 = auVar13._0_8_;
		//   *(undefined8 *)(uVar12 - 0x50) = unaff_x25;
		//   *(undefined8 *)(uVar12 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar12 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar12 - 0x30) = uVar12;
		//   *(undefined8 *)(uVar12 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar12 - 0x20) = uVar5;
		//   *(undefined8 *)(uVar12 - 0x18) = uVar4;
		//   *(long *)(uVar12 - 0x10) = unaff_x29;
		//   *(code **)(uVar12 - 8) = FUN_006f5620;
		//   *(undefined8 *)(uVar12 - 0x48) = 0;
		//   if (uVar3 != 0) {
		//     iVar1 = FUN_0088fba8(0);
		//     *(ulong *)(uVar12 - 0x48) = uVar3 + (long)iVar1;
		//     uVar6 = FUN_006f5914(uVar12 - 0x48,auVar13._8_8_ & 0xffffffff,uVar7,0,uVar8,uVar9 & 1);
		//     if ((uVar6 & 1) != 0) {
		//       lVar11 = *(long *)(uVar12 - 0x48);
		//       iVar2 = func_0x00bd47c8(uVar3,0);
		//       lVar11 = lVar11 - (uVar3 + (long)iVar1);
		//       if (lVar11 < 0) {
		//         lVar11 = lVar11 + 1;
		//       }
		//       if (((long)iVar2 <= lVar11 >> 1) || (uVar3 = FUN_006f64c4(uVar3), (uVar3 & 1) != 0)) {
		//         return 1;
		//       }
		//     }
		//     uVar3 = 0;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x6F5404
	public StadiumController get_stadium() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_stadium @ 0x6F5404
		// // StadiumController_o* Level__get_stadium (Level_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// ulong FUN_006f5404(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   uint uVar8;
		//   undefined4 *puVar9;
		//   long lVar10;
		//   long unaff_x19;
		//   undefined8 unaff_x22;
		//   long unaff_x29;
		//   undefined1 auVar11 [16];
		//   long lStack_48;
		//
		//   uVar7 = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = unaff_x22;
		//   *(undefined8 *)(unaff_x29 + -0x38) = param_1;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined1 *)(unaff_x29 + -0x28) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = unaff_x19;
		//   uVar3 = FUN_006f6b3c();
		//   uVar8 = (uint)lVar10;
		//   if ((uVar3 & 1) == 0) {
		//     lVar10 = func_0x00bd5e74();
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x009a1254();
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd5e7c(lVar10,uVar5,0);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x009a1224();
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd5e7c(lVar10,uVar5,0);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x009a11fc();
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd5e7c(lVar10,uVar5,0);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     uVar4 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//     uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//     FUN_007d27c4(uVar5,uVar4,0);
		//   }
		//   else {
		//     puVar9 = *(undefined4 **)(unaff_x29 + -0x40);
		//     *puVar9 = *(undefined4 *)(unaff_x29 + -0x30);
		//     puVar9[1] = *(undefined4 *)(unaff_x29 + -0x2c);
		//     puVar9[2] = (uint)*(byte *)(unaff_x29 + -0x28);
		//     uVar3 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x40),unaff_x29 + -0x48);
		//     if ((uVar3 & 1) != 0) {
		//       return uVar3;
		//     }
		//     uVar4 = FUN_007c13b8(*(undefined8 *)PTR_DAT_014556c0,0);
		//     uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//     FUN_006f5320(uVar5,uVar4);
		//   }
		//   uVar4 = *(undefined8 *)PTR_DAT_01461150;
		//   FUN_0051e99c(uVar5,0,uVar4);
		//   auVar11 = FUN_00557724();
		//   uVar3 = auVar11._0_8_;
		//   lStack_48 = 0;
		//   if (uVar3 != 0) {
		//     iVar1 = FUN_0088fba8(0);
		//     lStack_48 = uVar3 + (long)iVar1;
		//     uVar6 = FUN_006f5914(&lStack_48,auVar11._8_8_ & 0xffffffff,uVar4,0,uVar7,uVar8 & 1);
		//     lVar10 = lStack_48;
		//     if ((uVar6 & 1) != 0) {
		//       iVar2 = func_0x00bd47c8(uVar3,0);
		//       lVar10 = lVar10 - (uVar3 + (long)iVar1);
		//       if (lVar10 < 0) {
		//         lVar10 = lVar10 + 1;
		//       }
		//       if (((long)iVar2 <= lVar10 >> 1) || (uVar3 = FUN_006f64c4(uVar3), (uVar3 & 1) != 0)) {
		//         return 1;
		//       }
		//     }
		//     uVar3 = 0;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x6F5454
	public CameraController get_cam() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_cam @ 0x6F5454
		// // CameraController_o* Level__get_cam (Level_o* __this, const MethodInfo* method);
		//
		// undefined1  [16] FUN_006f5454(void)
		//
		// {
		//   long unaff_x29;
		//   undefined1 auVar1 [16];
		//
		//   auVar1._0_8_ = *(ulong *)(unaff_x29 + -0x48);
		//   auVar1._8_8_ = 0;
		//   return auVar1;
		// }
	}

	// RVA: 0x6F54A4
	public Goal get_goal() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_goal @ 0x6F54A4
		// // Goal_o* Level__get_goal (Level_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// ulong FUN_006f54a4(ulong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                   uint param_5)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined1 auVar8 [16];
		//   long lStack_48;
		//
		//   if ((param_1 & 1) == 0) {
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x009a1224();
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = func_0x00bd5e7c();
		//     if ((param_1 & 1) == 0) {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x009a11fc();
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       param_1 = func_0x00bd5e7c();
		//       if ((param_1 & 1) == 0) {
		//         uVar3 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//         uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//         FUN_007d27c4(uVar4,uVar3,0);
		//         uVar3 = *(undefined8 *)PTR_DAT_01461150;
		//         FUN_0051e99c(uVar4,0,uVar3);
		//         auVar8 = FUN_00557724();
		//         uVar6 = auVar8._0_8_;
		//         lStack_48 = 0;
		//         if (uVar6 != 0) {
		//           iVar1 = FUN_0088fba8(0);
		//           lStack_48 = uVar6 + (long)iVar1;
		//           uVar5 = FUN_006f5914(&lStack_48,auVar8._8_8_ & 0xffffffff,uVar3,0,param_4,param_5 & 1);
		//           lVar7 = lStack_48;
		//           if ((uVar5 & 1) != 0) {
		//             iVar2 = func_0x00bd47c8(uVar6,0);
		//             lVar7 = lVar7 - (uVar6 + (long)iVar1);
		//             if (lVar7 < 0) {
		//               lVar7 = lVar7 + 1;
		//             }
		//             if (((long)iVar2 <= lVar7 >> 1) || (uVar6 = FUN_006f64c4(uVar6), (uVar6 & 1) != 0)) {
		//               return 1;
		//             }
		//           }
		//           uVar6 = 0;
		//         }
		//         return uVar6;
		//       }
		//     }
		//   }
		//   return param_1;
		// }
	}

	// RVA: 0x6F54F4
	public Ball get_ball() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_ball @ 0x6F54F4
		// // Ball_o* Level__get_ball (Level_o* __this, const MethodInfo* method);
		//
		// undefined1  [16] FUN_006f54f4(long param_1)
		//
		// {
		//   undefined1 auVar1 [16];
		//
		//   auVar1._0_8_ = *(ulong *)(param_1 + 0xc60);
		//   auVar1._8_8_ = 0;
		//   return auVar1;
		// }
	}

	// RVA: 0x6F5544
	public GkController get_goalkeeper() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_goalkeeper @ 0x6F5544
		// // GkController_o* Level__get_goalkeeper (Level_o* __this, const MethodInfo* method);
		//
		// void FUN_006f5544(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6F5594
	public PlayerController get_player() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$get_player @ 0x6F5594
		// // PlayerController_o* Level__get_player (Level_o* __this, const MethodInfo* method);
		//
		// long FUN_006f5594(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 in_x3;
		//   uint in_w4;
		//   long lVar7;
		//   undefined1 auVar8 [16];
		//   long lStack_48;
		//
		//   uVar3 = FUN_007c13b8(*param_1,0);
		//   uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar4,uVar3);
		//   uVar3 = *(undefined8 *)PTR_DAT_01461150;
		//   FUN_0051e99c(uVar4,0,uVar3);
		//   auVar8 = FUN_00557724();
		//   lVar6 = auVar8._0_8_;
		//   lStack_48 = 0;
		//   if (lVar6 != 0) {
		//     iVar1 = FUN_0088fba8(0);
		//     lStack_48 = lVar6 + iVar1;
		//     uVar5 = FUN_006f5914(&lStack_48,auVar8._8_8_ & 0xffffffff,uVar3,0,in_x3,in_w4 & 1);
		//     lVar7 = lStack_48;
		//     if ((uVar5 & 1) != 0) {
		//       iVar2 = func_0x00bd47c8(lVar6,0);
		//       lVar7 = lVar7 - (lVar6 + iVar1);
		//       if (lVar7 < 0) {
		//         lVar7 = lVar7 + 1;
		//       }
		//       if (((long)iVar2 <= lVar7 >> 1) || (uVar5 = FUN_006f64c4(lVar6), (uVar5 & 1) != 0)) {
		//         return 1;
		//       }
		//     }
		//     lVar6 = 0;
		//   }
		//   return lVar6;
		// }
	}

	// RVA: 0x6F55E4
	public void ResetStates() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$ResetStates @ 0x6F55E4
		// // void Level__ResetStates (Level_o* __this, const MethodInfo* method);
		//
		// long FUN_006f55e4(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,uint param_6)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   undefined1 auVar8 [16];
		//   long lStack_48;
		//
		//   uVar3 = FUN_0052c8f8(*param_1);
		//   FUN_007d27c4(uVar3,param_2,0);
		//   uVar6 = *(undefined8 *)PTR_DAT_01461150;
		//   FUN_0051e99c(uVar3,0,uVar6);
		//   auVar8 = FUN_00557724();
		//   lVar5 = auVar8._0_8_;
		//   lStack_48 = 0;
		//   if (lVar5 != 0) {
		//     iVar1 = FUN_0088fba8(0);
		//     lStack_48 = lVar5 + iVar1;
		//     uVar4 = FUN_006f5914(&lStack_48,auVar8._8_8_ & 0xffffffff,uVar6,0,param_5,param_6 & 1);
		//     lVar7 = lStack_48;
		//     if ((uVar4 & 1) != 0) {
		//       iVar2 = func_0x00bd47c8(lVar5,0);
		//       lVar7 = lVar7 - (lVar5 + iVar1);
		//       if (lVar7 < 0) {
		//         lVar7 = lVar7 + 1;
		//       }
		//       if (((long)iVar2 <= lVar7 >> 1) || (uVar4 = FUN_006f64c4(lVar5), (uVar4 & 1) != 0)) {
		//         return 1;
		//       }
		//     }
		//     lVar5 = 0;
		//   }
		//   return lVar5;
		// }
	}

	// RVA: 0x6F5668
	public virtual void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnStart @ 0x6F5668
		// // void Level__OnStart (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5668(undefined4 *param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x22 + 0xb7d) = 1;
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *(long *)puVar8;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F566C
	public virtual void OnReset() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnReset @ 0x6F566C
		// // void Level__OnReset (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f566c(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x22 + 0xb7d) = 1;
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *(long *)puVar8;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5670
	public virtual void OnResetBall() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnResetBall @ 0x6F5670
		// // void Level__OnResetBall (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5670(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   *(undefined1 *)(unaff_x22 + 0xb7d) = 1;
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *(long *)puVar8;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5674
	public virtual void OnResetPlayer() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnResetPlayer @ 0x6F5674
		// // void Level__OnResetPlayer (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5674(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined1 in_w8;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   *(undefined1 *)(unaff_x22 + 0xb7d) = in_w8;
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *(long *)puVar8;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5678
	public virtual void OnResetPlayers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnResetPlayers @ 0x6F5678
		// // void Level__OnResetPlayers (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5678(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *(long *)puVar8;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F567C
	public virtual void OnResetObjects() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnResetObjects @ 0x6F567C
		// // void Level__OnResetObjects (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f567c(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long unaff_x22;
		//   long *plVar24;
		//   undefined8 unaff_x23;
		//   int iVar25;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar26;
		//   undefined8 unaff_x25;
		//   long lVar27;
		//   undefined8 unaff_x26;
		//   ushort *puVar28;
		//   ushort *puVar29;
		//   int iVar30;
		//   undefined8 unaff_x27;
		//   uint uVar31;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar32 [16];
		//   undefined1 auVar33 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   plVar24 = *(long **)(unaff_x22 + 0x4c8);
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *plVar24;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *plVar24;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar32._0_8_,auVar32._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar32._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar33 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar32._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar33._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar27 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar27 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar33._0_8_;
		//   puVar28 = (ushort *)*auVar33._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar28;
		//   if (((auVar33 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar27 == 0) || (lVar22 = FUN_006f4f64(puVar28,lVar27), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar30 = 0;
		//           do {
		//             uVar31 = (uint)uVar2;
		//             if (((uVar31 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar31 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar31 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar31 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar25 = iVar9;
		//                 if (iVar30 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar30 * 2) = uVar2;
		//                     iVar30 = iVar30 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar31,0);
		//                   }
		//                   iVar25 = iVar30;
		//                   if (uVar31 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar25 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar25;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar28,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar28,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar28,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar28,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar28 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar28 = puVar28 + 1;
		//             uVar2 = *puVar28;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar28);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar27 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar28,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar28 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar28 = puVar28 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar31 && (uVar31 < 0x3a))) {
		//     puVar29 = puVar29 + 1;
		//     uVar31 = (uint)*puVar29;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar30 = -iVar9;
		//   if (!bVar4) {
		//     iVar30 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar30 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar31 != 0x20 && 4 < (uVar31 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar31 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar27 == 0) || (lVar17 = FUN_006f4f64(puVar29,lVar27), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar29,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar27 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar29,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar29,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar29 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar31 = (uint)puVar29[1];
		//     puVar29 = puVar29 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar26 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar29 = puVar28;
		//   if (bVar4) {
		//     if (((uVar31 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar29 = puVar28 + 1;
		//     uVar2 = *puVar29;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar29,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar29,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar29 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar29 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar29;
		//     }
		//     uVar31 = (uint)uVar2;
		//     if (9 < uVar31 - 0x30) {
		//       uVar31 = (uint)*puVar28;
		//       puVar29 = puVar28;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar31;
		//       puVar29 = puVar29 + 1;
		//       uVar31 = (uint)*puVar29;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar31 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar26 = puVar29;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5680
	public virtual void OnResetGoalkeeper() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnResetGoalkeeper @ 0x6F5680
		// // void Level__OnResetGoalkeeper (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5680(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   *(undefined8 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   lVar10 = *unaff_x22;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5684
	public virtual void OnResetCamera() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnResetCamera @ 0x6F5684
		// // void Level__OnResetCamera (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5684(undefined1 param_1 [16])
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   *(long *)(unaff_x29 + -0x30) = param_1._8_8_;
		//   *(long *)(unaff_x29 + -0x38) = param_1._0_8_;
		//   *(long *)(unaff_x29 + -0x40) = param_1._8_8_;
		//   *(long *)(unaff_x29 + -0x48) = param_1._0_8_;
		//   lVar10 = *unaff_x22;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5688
	public virtual void OnUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnUpdate @ 0x6F5688
		// // void Level__OnUpdate (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f5688(undefined1 param_1 [16])
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   *(long *)(unaff_x29 + -0x40) = param_1._8_8_;
		//   *(long *)(unaff_x29 + -0x48) = param_1._0_8_;
		//   lVar10 = *unaff_x22;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F568C
	public virtual void OnShootout(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnShootout @ 0x6F568C
		// // void Level__OnShootout (Level_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// ulong FUN_006f568c(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   lVar10 = *unaff_x22;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar11 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar11 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar11 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar11 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar13,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar12;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar10 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar10 = *(long *)puVar8;
		//   }
		//   uVar11 = (uVar18 - 0x60) - ((long)**(int **)(lVar10 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar11,0);
		//   lVar10 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar11;
		//   *(ulong *)(uVar18 - 0x50) = uVar11 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar12 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar13 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar13,uVar12);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar13,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar11 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar11 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar11 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar11 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar11 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar11 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar11 - 0x30) = uVar11;
		//   *(long *)(uVar11 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar11 - 0x20) = uVar13;
		//   *(undefined8 *)(uVar11 - 0x18) = uVar12;
		//   *(ulong *)(uVar11 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar11 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar11 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar11 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 0;
		//     *(undefined8 *)(uVar11 - 0xa8) = 0;
		//     *(undefined8 *)(uVar11 - 0xa0) = 0;
		//     *(undefined8 *)(uVar11 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar10,0);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar11 - 0x70) = *(undefined8 *)(lVar10 + 0x60);
		//     uVar12 = func_0x009a123c(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa8) = uVar12;
		//     uVar12 = func_0x009a1244(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0xa0) = uVar12;
		//     uVar12 = func_0x009a0f54(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x90) = uVar12;
		//     uVar12 = func_0x009a11ec(lVar10,0);
		//     *(undefined8 *)(uVar11 - 0x88) = uVar12;
		//     *(undefined4 *)(uVar11 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar11 - 0x78);
		//   *(long **)(uVar11 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar11 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar11 - 0x70) == 0) {
		//           *(undefined8 *)(uVar11 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar11 - 100)) {
		//                   if (*(long *)(uVar11 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar11 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar11 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar11 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar11 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a125c(lVar10,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar12);
		//       if (lVar22 == 0) {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a122c(lVar10,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar12);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar10,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = func_0x009a125c(lVar10,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar12);
		//         if (lVar17 == 0) {
		//           if (lVar10 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = func_0x009a122c(lVar10,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar12);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar11 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar11 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar11 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar11 - 0xb0);
		//   lVar22 = *(long *)(uVar11 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = func_0x009a125c(lVar10,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar10 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = func_0x009a122c(lVar10,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar12);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5690
	public virtual void OnTouchStart(BallTouchAction ballAction) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnTouchStart @ 0x6F5690
		// // void Level__OnTouchStart (Level_o* __this, int32_t ballAction, const MethodInfo* method);
		//
		// ulong FUN_006f5690(long param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   ulong uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar10 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar10 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar10 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar10 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar12,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar11;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar13 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar13 = *(long *)puVar8;
		//   }
		//   uVar10 = (uVar18 - 0x60) - ((long)**(int **)(lVar13 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar10,0);
		//   lVar13 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar10;
		//   *(ulong *)(uVar18 - 0x50) = uVar10 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar12,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar10 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar10 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar10 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar10 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar10 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar10 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar10 - 0x30) = uVar10;
		//   *(long *)(uVar10 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar10 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar10 - 0x18) = uVar11;
		//   *(ulong *)(uVar10 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar10 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar10 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar10 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 0;
		//     *(undefined8 *)(uVar10 - 0xa8) = 0;
		//     *(undefined8 *)(uVar10 - 0xa0) = 0;
		//     *(undefined8 *)(uVar10 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar13,0);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar10 - 0x70) = *(undefined8 *)(lVar13 + 0x60);
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa8) = uVar11;
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa0) = uVar11;
		//     uVar11 = func_0x009a0f54(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     uVar11 = func_0x009a11ec(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar10 - 0x78);
		//   *(long **)(uVar10 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar10 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar10 - 0x70) == 0) {
		//           *(undefined8 *)(uVar10 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar10 - 100)) {
		//                   if (*(long *)(uVar10 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar10 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar10 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a125c(lVar13,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar11);
		//       if (lVar22 == 0) {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a122c(lVar13,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar11);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar13,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a125c(lVar13,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar11);
		//         if (lVar17 == 0) {
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = func_0x009a122c(lVar13,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar11);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar10 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar10 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar10 - 0xb0);
		//   lVar22 = *(long *)(uVar10 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a125c(lVar13,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a122c(lVar13,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5694
	public virtual void OnTouchContinue(BallTouchAction ballAction, Vector3 moveDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnTouchContinue @ 0x6F5694
		// // void Level__OnTouchContinue (Level_o* __this, int32_t ballAction, UnityEngine_Vector3_o moveDirection, const MethodInfo* method);
		//
		// ulong FUN_006f5694(long param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   ulong uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar10 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar10 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar10 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar10 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar12,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar11;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar13 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar13 = *(long *)puVar8;
		//   }
		//   uVar10 = (uVar18 - 0x60) - ((long)**(int **)(lVar13 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar10,0);
		//   lVar13 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar10;
		//   *(ulong *)(uVar18 - 0x50) = uVar10 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar12,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar10 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar10 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar10 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar10 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar10 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar10 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar10 - 0x30) = uVar10;
		//   *(long *)(uVar10 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar10 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar10 - 0x18) = uVar11;
		//   *(ulong *)(uVar10 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar10 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar10 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar10 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 0;
		//     *(undefined8 *)(uVar10 - 0xa8) = 0;
		//     *(undefined8 *)(uVar10 - 0xa0) = 0;
		//     *(undefined8 *)(uVar10 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar13,0);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar10 - 0x70) = *(undefined8 *)(lVar13 + 0x60);
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa8) = uVar11;
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa0) = uVar11;
		//     uVar11 = func_0x009a0f54(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     uVar11 = func_0x009a11ec(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar10 - 0x78);
		//   *(long **)(uVar10 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar10 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar10 - 0x70) == 0) {
		//           *(undefined8 *)(uVar10 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar10 - 100)) {
		//                   if (*(long *)(uVar10 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar10 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar10 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a125c(lVar13,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar11);
		//       if (lVar22 == 0) {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a122c(lVar13,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar11);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar13,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a125c(lVar13,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar11);
		//         if (lVar17 == 0) {
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = func_0x009a122c(lVar13,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar11);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar10 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar10 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar10 - 0xb0);
		//   lVar22 = *(long *)(uVar10 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a125c(lVar13,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a122c(lVar13,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5698
	public virtual void OnTouchEnd(BallTouchAction ballAction, ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$OnTouchEnd @ 0x6F5698
		// // void Level__OnTouchEnd (Level_o* __this, int32_t ballAction, ShootoutInfo_o info, const MethodInfo* method);
		//
		// ulong FUN_006f5698(long param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   ulong uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   uint in_w8;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar10 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar10 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar10 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar10 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar12,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar11;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar13 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar13 = *(long *)puVar8;
		//   }
		//   uVar10 = (uVar18 - 0x60) - ((long)**(int **)(lVar13 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar10,0);
		//   lVar13 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar10;
		//   *(ulong *)(uVar18 - 0x50) = uVar10 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar12,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar10 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar10 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar10 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar10 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar10 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar10 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar10 - 0x30) = uVar10;
		//   *(long *)(uVar10 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar10 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar10 - 0x18) = uVar11;
		//   *(ulong *)(uVar10 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar10 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar10 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar10 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 0;
		//     *(undefined8 *)(uVar10 - 0xa8) = 0;
		//     *(undefined8 *)(uVar10 - 0xa0) = 0;
		//     *(undefined8 *)(uVar10 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar13,0);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar10 - 0x70) = *(undefined8 *)(lVar13 + 0x60);
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa8) = uVar11;
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa0) = uVar11;
		//     uVar11 = func_0x009a0f54(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     uVar11 = func_0x009a11ec(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar10 - 0x78);
		//   *(long **)(uVar10 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar10 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar10 - 0x70) == 0) {
		//           *(undefined8 *)(uVar10 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar10 - 100)) {
		//                   if (*(long *)(uVar10 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar10 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar10 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a125c(lVar13,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar11);
		//       if (lVar22 == 0) {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a122c(lVar13,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar11);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar13,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a125c(lVar13,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar11);
		//         if (lVar17 == 0) {
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = func_0x009a122c(lVar13,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar11);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar10 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar10 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar10 - 0xb0);
		//   lVar22 = *(long *)(uVar10 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a125c(lVar13,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a122c(lVar13,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F569C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level$$.ctor @ 0x6F569C
		// // void Level___ctor (Level_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f569c(long param_1)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   ulong uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   uVar18 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar10 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar10 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar10 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar10 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar12,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar11;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar13 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar13 = *(long *)puVar8;
		//   }
		//   uVar10 = (uVar18 - 0x60) - ((long)**(int **)(lVar13 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar10,0);
		//   lVar13 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar10;
		//   *(ulong *)(uVar18 - 0x50) = uVar10 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar12,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar10 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar10 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar10 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar10 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar10 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar10 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar10 - 0x30) = uVar10;
		//   *(long *)(uVar10 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar10 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar10 - 0x18) = uVar11;
		//   *(ulong *)(uVar10 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar10 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar10 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar10 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 0;
		//     *(undefined8 *)(uVar10 - 0xa8) = 0;
		//     *(undefined8 *)(uVar10 - 0xa0) = 0;
		//     *(undefined8 *)(uVar10 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar13,0);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar10 - 0x70) = *(undefined8 *)(lVar13 + 0x60);
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa8) = uVar11;
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa0) = uVar11;
		//     uVar11 = func_0x009a0f54(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     uVar11 = func_0x009a11ec(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar10 - 0x78);
		//   *(long **)(uVar10 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar10 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar10 - 0x70) == 0) {
		//           *(undefined8 *)(uVar10 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar10 - 100)) {
		//                   if (*(long *)(uVar10 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar10 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar10 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a125c(lVar13,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar11);
		//       if (lVar22 == 0) {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a122c(lVar13,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar11);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar13,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a125c(lVar13,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar11);
		//         if (lVar17 == 0) {
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = func_0x009a122c(lVar13,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar11);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar10 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar10 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar10 - 0xb0);
		//   lVar22 = *(long *)(uVar10 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a125c(lVar13,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a122c(lVar13,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}
}
