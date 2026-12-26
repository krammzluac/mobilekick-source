// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3906 | Namespace: (global) | Type: GridRow
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[DefaultMemberAttribute]
public class GridRow
{
	// Fields
	public int id; // 0x10
	public int rowIndex; // 0x14
	public Vector2 position; // 0x18
	public object data; // 0x20
	public BitGroup control; // 0x28
	public GridController grid; // 0x30
	public Dictionary<string, object> items; // 0x38

	// Properties
	public BitControl Item { get; }

	// Methods

	// RVA: 0x6EDB24
	public BitControl get_Item(string key) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$get_Item @ 0x6EDB24
		// // public BitControl get_Item(string key) { }
		//
		// void FUN_006edb24(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//
		//   if ((DAT_014c8b36 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143c8a8);
		//     DAT_014c8b36 = 1;
		//   }
		//   lVar2 = *(long *)(param_1 + 0x280);
		//   if (lVar2 != 0) {
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01446158);
		//     FUN_00a8cde4(uVar1,0);
		//     FUN_00a8cdfc(lVar2,param_1,uVar1,0);
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EE590
	public string value(string key) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$value @ 0x6EE590
		// // public string value(string key) { }
		//
		// void FUN_006ee590(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x20 + 0xb45) = 1;
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_007231ec();
		//   puVar1 = PTR_DAT_01438a40;
		//   lVar5 = *(long *)PTR_DAT_01438a40;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar3 = FUN_006daf28();
		//   lVar5 = *(long *)puVar1;
		//   if ((uVar3 & 1) == 0) {
		//     if (((*(ushort *)(lVar5 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     uVar3 = FUN_006daec0();
		//     if ((uVar3 & 1) == 0) {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_006dae58();
		//       if ((uVar3 & 1) == 0) {
		//         if (*(char *)(unaff_x21 + 0x2d0) != '\0') {
		//           if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar2 = FUN_00724d4c();
		//         }
		//       }
		//       else {
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = FUN_00724c0c();
		//       }
		//     }
		//     else {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = FUN_00724c4c();
		//     }
		//   }
		//   else {
		//     if (((*(ushort *)(lVar5 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     uVar3 = FUN_006daec0();
		//     if ((uVar3 & 1) == 0) {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_006dae58();
		//       if ((uVar3 & 1) == 0) {
		//         if (*(char *)(unaff_x21 + 0x2d0) != '\0') {
		//           if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar2 = FUN_00724d8c();
		//         }
		//       }
		//       else {
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = FUN_00724ccc();
		//       }
		//     }
		//     else {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = FUN_00724d0c();
		//     }
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_0072591c(lVar2,0);
		//     lVar5 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     uVar3 = FUN_00b9c4f4(uVar4,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = FUN_00724c8c();
		//     }
		//   }
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_0072591c(lVar2,0);
		//   lVar5 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar3 = FUN_00b9c4f4(uVar4,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = FUN_007231ec();
		//   }
		//   if (lVar2 != 0) {
		//     FUN_0072591c(lVar2,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6EE61C
	public bool boolValue(string key) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$boolValue @ 0x6EE61C
		// // public bool boolValue(string key) { }
		//
		// void FUN_006ee61c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long unaff_x19;
		//
		//   lVar1 = FUN_00724d0c();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0072591c(lVar1,0);
		//   lVar4 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar3 = FUN_00b9c4f4(uVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar1 = FUN_00724c8c();
		//   }
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0072591c(lVar1,0);
		//   lVar4 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar3 = FUN_00b9c4f4(uVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar1 = FUN_007231ec();
		//   }
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0072591c(lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6EE6DC
	public byte byteValue(string key) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$byteValue @ 0x6EE6DC
		// // public byte byteValue(string key) { }
		//
		// void FUN_006ee6dc(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long unaff_x19;
		//
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar1 = FUN_00724d8c();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0072591c(lVar1,0);
		//   lVar4 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar3 = FUN_00b9c4f4(uVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar1 = FUN_00724c8c();
		//   }
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0072591c(lVar1,0);
		//   lVar4 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar3 = FUN_00b9c4f4(uVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar1 = FUN_007231ec();
		//   }
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0072591c(lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6EE79C
	public int intValue(string key) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$intValue @ 0x6EE79C
		// // public int intValue(string key) { }
		//
		// void FUN_006ee79c(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   uVar1 = FUN_0072591c(param_1,0);
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar2 = FUN_00b9c4f4(uVar1,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     unaff_x20 = FUN_007231ec();
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0072591c(unaff_x20,0);
		//   return;
		// }
	}

	// RVA: 0x6EE85C
	public float floatValue(string key) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$floatValue @ 0x6EE85C
		// // public float floatValue(string key) { }
		//
		// float FUN_006ee85c(float param_1,float param_2,float param_3,float param_4,float param_5)
		//
		// {
		//   return param_4 + ((param_1 - param_4) * (param_3 - param_5)) / (param_2 - param_5);
		// }
	}

	// RVA: 0x6EE91C
	public BitControl[] GetControls() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$GetControls @ 0x6EE91C
		// // public BitControl[] GetControls() { }
		//
		// void FUN_006ee91c(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   long lVar3;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   float fStack000000000000001c;
		//   float in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   FUN_005013d0();
		//   uVar1 = FUN_00b9efa4();
		//   if ((uVar1 & 1) != 0) {
		//     in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack000000000000001c = (float)param_2;
		//     in_stack_00000020 = (float)param_3;
		//     uStack0000000000000024 = param_4;
		//     uVar1 = FUN_00ba3464(&stack0x00000018,0);
		//     fVar7 = fStack0000000000000028;
		//     if ((uVar1 & 1) != 0) {
		//       if (unaff_x19[0x3d] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((unaff_w20 != 1) || (*(char *)(unaff_x19[0x3d] + 0x3f8) == '\0')) {
		//         if (unaff_x19[0x3d] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (unaff_w20 != 0) {
		//           return;
		//         }
		//         if (*(char *)(unaff_x19[0x3d] + 0x3f8) != '\0') {
		//           return;
		//         }
		//       }
		//       in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       in_stack_00000020 = (float)param_3;
		//       uStack0000000000000024 = param_4;
		//       fVar4 = (float)FUN_00ba3280(&stack0x00000018,0);
		//       fVar6 = fStack000000000000002c;
		//       in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       in_stack_00000020 = (float)param_3;
		//       uStack0000000000000024 = param_4;
		//       fVar5 = (float)FUN_00ba3290(&stack0x00000018,0);
		//       fVar7 = fVar7 - fVar4;
		//       fVar6 = fVar6 - fVar5;
		//       FUN_0074cc70(fVar7,&stack0x00000028,0);
		//       fVar4 = fStack0000000000000028;
		//       if (unaff_x19[0x3d] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(unaff_x19[0x3d] + 0x3f9) = 0;
		//       lVar3 = unaff_x19[0x3d];
		//       in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3f8))();
		//       fStack000000000000001c = fVar6;
		//       in_stack_00000020 = fVar7;
		//       uStack0000000000000024 = param_4;
		//       fVar5 = (float)FUN_00ba3280(&stack0x00000018,0);
		//       in_stack_00000018 = (**(code **)(*unaff_x19 + 0x3f8))();
		//       fStack000000000000001c = fVar6;
		//       in_stack_00000020 = fVar7;
		//       uStack0000000000000024 = param_4;
		//       fVar7 = (float)FUN_00ba3290(&stack0x00000018,0);
		//       in_stack_00000010 = 0;
		//       in_stack_00000008 = 0;
		//       FUN_00a935e4(fVar4 + fVar5,fStack000000000000002c + fVar7,&stack0x00000008,0);
		//       uVar2 = FUN_006dc15c();
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_006ddc60(lVar3,in_stack_00000008,in_stack_00000010,uVar2);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EDB1C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GridRow$$.ctor @ 0x6EDB1C
		// // public void .ctor() { }
		//
		// void FUN_006edb1c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//
		//   if ((DAT_014c8b36 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143c8a8);
		//     DAT_014c8b36 = 1;
		//   }
		//   lVar2 = *(long *)(param_1 + 0x280);
		//   if (lVar2 != 0) {
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01446158);
		//     FUN_00a8cde4(uVar1,0);
		//     FUN_00a8cdfc(lVar2,param_1,uVar1,0);
		//     return;
		//   }
		//   return;
		// }
	}
}
