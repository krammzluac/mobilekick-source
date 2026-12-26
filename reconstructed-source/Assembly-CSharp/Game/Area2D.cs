// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3875 | Namespace: (global) | Type: Area2D
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Area2D
{
	// Fields
	public int id; // 0x10
	public int level; // 0x14
	public string name; // 0x18
	public Vector2[] points; // 0x20

	// Methods

	// RVA: 0x719488
	public bool In(Vector2 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Area2D$$In @ 0x719488
		// // bool Area2D__In (Area2D_o* __this, UnityEngine_Vector2_o point, const MethodInfo* method);
		//
		// void FUN_00719488(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   float fVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//   long lVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//   float fVar9;
		//   float fStack0000000000000008;
		//   float fStack000000000000000c;
		//
		//   (**(code **)(param_1 + 0x248))();
		//   if ((unaff_x20 & 1) != 0) {
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     puVar1 = PTR_DAT_0142ee00;
		//     lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_0070e7c0(lVar5);
		//     if (iVar3 == 6) {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       _fStack0000000000000008 = 0;
		//       FUN_0070e2c4(lVar5,&stack0x00000008);
		//       uVar4 = func_0x00ba3464(_fStack0000000000000008 & 0xffffffff,fStack000000000000000c,
		//                               unaff_x19 + 0x10,0);
		//       if ((uVar4 & 1) != 0) {
		//         if (unaff_x19 == 0) {
		//           FUN_0051ea2c(0);
		//           FUN_0051ea2c(0);
		//         }
		//         fVar9 = *(float *)(unaff_x19 + 0x40);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         _fStack0000000000000008 = 0;
		//         FUN_0070e360(lVar5,&stack0x00000008);
		//         fVar2 = fStack0000000000000008;
		//         fVar6 = (float)func_0x00ba33bc(unaff_x19 + 0x30,0);
		//         fVar7 = (float)func_0x00ba33bc(unaff_x19 + 0x20,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = func_0x00b98cd4(fVar9 + fVar2 * 20.0,0,fVar6 - fVar7,0);
		//         *(undefined4 *)(unaff_x19 + 0x40) = uVar8;
		//         fVar9 = *(float *)(unaff_x19 + 0x44);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         _fStack0000000000000008 = 0;
		//         FUN_0070e360(lVar5,&stack0x00000008);
		//         fVar2 = fStack000000000000000c;
		//         fVar6 = (float)func_0x00ba33cc(unaff_x19 + 0x30,0);
		//         fVar7 = (float)func_0x00ba33cc(unaff_x19 + 0x20,0);
		//         fVar9 = (float)func_0x00b98cd4(fVar9 + fVar2 * 20.0,0,fVar6 - fVar7,0);
		//         *(float *)(unaff_x19 + 0x44) = fVar9;
		//         if (*(float *)(unaff_x19 + 0x40) < 0.0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = 0;
		//         }
		//         if (fVar9 < 0.0) {
		//           *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//         }
		//         *(undefined1 *)(unaff_x19 + 0x48) = 1;
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_007110b0(lVar5);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x71950C
	public bool In(Vector3 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Area2D$$In @ 0x71950C
		// // bool Area2D__In (Area2D_o* __this, UnityEngine_Vector3_o point, const MethodInfo* method);
		//
		// void FUN_0071950c(long param_1)
		//
		// {
		//   float fVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   float fVar4;
		//   float fVar5;
		//   undefined4 uVar6;
		//   float fVar7;
		//   float fStack0000000000000008;
		//   float fStack000000000000000c;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x828));
		//   *(undefined1 *)(unaff_x23 + 0xd62) = 1;
		//   lVar3 = **(long **)(*unaff_x24 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   _fStack0000000000000008 = 0;
		//   FUN_0070e2c4(lVar3,&stack0x00000008);
		//   uVar2 = func_0x00ba3464(_fStack0000000000000008 & 0xffffffff,fStack000000000000000c);
		//   if ((uVar2 & 1) != 0) {
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = *(float *)(unaff_x19 + 0x40);
		//     if ((*(byte *)(unaff_x23 + 0xd62) & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       *(undefined1 *)(unaff_x23 + 0xd62) = 1;
		//     }
		//     lVar3 = **(long **)(*unaff_x24 + 0xb8);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     _fStack0000000000000008 = 0;
		//     FUN_0070e360(lVar3,&stack0x00000008);
		//     fVar1 = fStack0000000000000008;
		//     fVar4 = (float)func_0x00ba33bc(unaff_x19 + 0x30,0);
		//     fVar5 = (float)func_0x00ba33bc(unaff_x19 + 0x20,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar6 = func_0x00b98cd4(fVar7 + fVar1 * 20.0,0,fVar4 - fVar5,0);
		//     *(undefined4 *)(unaff_x19 + 0x40) = uVar6;
		//     fVar7 = *(float *)(unaff_x19 + 0x44);
		//     if ((*(byte *)(unaff_x23 + 0xd62) & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       *(undefined1 *)(unaff_x23 + 0xd62) = 1;
		//     }
		//     lVar3 = **(long **)(*unaff_x24 + 0xb8);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     _fStack0000000000000008 = 0;
		//     FUN_0070e360(lVar3,&stack0x00000008);
		//     fVar1 = fStack000000000000000c;
		//     fVar4 = (float)func_0x00ba33cc(unaff_x19 + 0x30,0);
		//     fVar5 = (float)func_0x00ba33cc(unaff_x19 + 0x20,0);
		//     fVar7 = (float)func_0x00b98cd4(fVar7 + fVar1 * 20.0,0,fVar4 - fVar5,0);
		//     *(float *)(unaff_x19 + 0x44) = fVar7;
		//     if (*(float *)(unaff_x19 + 0x40) < 0.0) {
		//       *(undefined4 *)(unaff_x19 + 0x40) = 0;
		//     }
		//     if (fVar7 < 0.0) {
		//       *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//     }
		//     *(undefined1 *)(unaff_x19 + 0x48) = 1;
		//     if ((*(byte *)(unaff_x23 + 0xd62) & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       *(undefined1 *)(unaff_x23 + 0xd62) = 1;
		//     }
		//     lVar3 = **(long **)(*unaff_x24 + 0xb8);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007110b0(lVar3);
		//   }
		//   return;
		// }
	}

	// RVA: 0x7195A0
	public void Rotate(Vector2 axis, float angle) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Area2D$$Rotate @ 0x7195A0
		// // void Area2D__Rotate (Area2D_o* __this, UnityEngine_Vector2_o axis, float angle, const MethodInfo* method);
		//
		// void FUN_007195a0(void)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar1;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   float fVar2;
		//   float fVar3;
		//   undefined4 uVar4;
		//   float fVar5;
		//   float fVar6;
		//   float unaff_s10;
		//   float fStack0000000000000008;
		//   float fStack000000000000000c;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   _fStack0000000000000008 = 0;
		//   FUN_0070e360();
		//   fVar6 = fStack0000000000000008;
		//   fVar2 = (float)func_0x00ba33bc(unaff_x19 + 0x30,0);
		//   fVar3 = (float)func_0x00ba33bc(unaff_x19 + 0x20,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = func_0x00b98cd4(unaff_s10 + fVar6 * 20.0,0,fVar2 - fVar3,0);
		//   *(undefined4 *)(unaff_x19 + 0x40) = uVar4;
		//   fVar6 = *(float *)(unaff_x19 + 0x44);
		//   if ((*(byte *)(unaff_x23 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x23 + 0xd62) = 1;
		//   }
		//   lVar1 = **(long **)(*unaff_x24 + 0xb8);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   _fStack0000000000000008 = 0;
		//   FUN_0070e360(lVar1,&stack0x00000008);
		//   fVar2 = fStack000000000000000c;
		//   fVar3 = (float)func_0x00ba33cc(unaff_x19 + 0x30,0);
		//   fVar5 = (float)func_0x00ba33cc(unaff_x19 + 0x20,0);
		//   fVar6 = (float)func_0x00b98cd4(fVar6 + fVar2 * 20.0,0,fVar3 - fVar5,0);
		//   *(float *)(unaff_x19 + 0x44) = fVar6;
		//   if (*(float *)(unaff_x19 + 0x40) < 0.0) {
		//     *(undefined4 *)(unaff_x19 + 0x40) = 0;
		//   }
		//   if (fVar6 < 0.0) {
		//     *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//   }
		//   *(undefined1 *)(unaff_x19 + 0x48) = 1;
		//   if ((*(byte *)(unaff_x23 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x23 + 0xd62) = 1;
		//   }
		//   lVar1 = **(long **)(*unaff_x24 + 0xb8);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar1);
		//   return;
		// }
	}

	// RVA: 0x7196E4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Area2D$$.ctor @ 0x7196E4
		// // void Area2D___ctor (Area2D_o* __this, const MethodInfo* method);
		//
		// void FUN_007196e4(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined1 unaff_w20;
		//   long unaff_x23;
		//   long *unaff_x24;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x828));
		//   *(undefined1 *)(unaff_x23 + 0xd62) = unaff_w20;
		//   lVar1 = **(long **)(*unaff_x24 + 0xb8);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar1);
		//   return;
		// }
	}
}
