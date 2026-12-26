// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3830 | Namespace: (global) | Type: BlockController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class BlockController : BaseObject
{
	// Fields
	public static List<BlockController> objects; // 0x0
	public BlockType type; // 0x58
	public Renderer shadow; // 0x60
	public Texture[] textures; // 0x68
	public Action<BlockController> onCollisionEnter; // 0x70

	// Methods

	// RVA: 0x71E444
	public static BlockController Create(BlockType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$Create @ 0x71E444
		// // BlockController_o* BlockController__Create (int32_t type, const MethodInfo* method);
		//
		// void FUN_0071e444(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   bool in_ZR;
		//   undefined4 uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined4 unaff_w21;
		//   long lVar7;
		//   ulong uVar8;
		//   float fVar9;
		//   float fVar10;
		//   float fVar11;
		//
		//   if ((in_ZR) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//     fVar11 = 0.0;
		//     fVar10 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x80) = unaff_w21;
		//     *(undefined4 *)(unaff_x19 + 0x84) = unaff_w20;
		//   }
		//   else {
		//     lVar7 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = FUN_0071e644(lVar7);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar3 = func_0x00ba3b7c(lVar7,0);
		//     lVar7 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     iVar4 = func_0x00b98858(uVar3,unaff_w21,0);
		//     lVar7 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = FUN_0071e644(lVar7);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar10 = (float)iVar4;
		//     uVar6 = func_0x00ba3be8(lVar7,0);
		//     iVar4 = func_0x00b98858(uVar6,unaff_w20,0);
		//     fVar11 = (float)iVar4;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x10);
		//   fVar9 = *(float *)(unaff_x19 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = func_0x00b9884c(uVar3,fVar11 + fVar10 + fVar9,0);
		//   fVar9 = *(float *)(unaff_x19 + 0x14);
		//   *(int *)(unaff_x19 + 0x10) = (int)uVar8;
		//   if (fVar9 == 0.0) {
		//     iVar4 = *(int *)(unaff_x19 + 0x30);
		//     lVar7 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 100);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_0071ccdc(lVar7);
		//     uVar8 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//     fVar9 = fVar11 + fVar10 + *(float *)(unaff_x19 + 0x74);
		//     *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar4 + (uVar5 & 1);
		//     *(float *)(unaff_x19 + 0x14) = fVar9;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b9884c(fVar9,uVar8,0);
		//   lVar7 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar10 = (float)FUN_00717924(lVar7);
		//   if (fVar10 != 0.0) {
		//     lVar7 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00717924(lVar7);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E5E0
	public static void Destroy(BlockController obj, bool remove = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$Destroy @ 0x71E5E0
		// // void BlockController__Destroy (BlockController_o* obj, bool remove, const MethodInfo* method);
		//
		// void FUN_0071e5e0(float param_1)
		//
		// {
		//   long unaff_x19;
		//   long lVar1;
		//   undefined4 uVar2;
		//
		//   if (param_1 != 0.0) {
		//     lVar1 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_00717924(lVar1);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar2;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar2;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E704
	public static void DestroyAll() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$DestroyAll @ 0x71E704
		// // void BlockController__DestroyAll (const MethodInfo* method);
		//
		// void FUN_0071e704(undefined8 param_1,ulong param_2,long *param_3)
		//
		// {
		//   code *pcVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   int iVar7;
		//   int iVar8;
		//   int iVar9;
		//   int iVar10;
		//   ulong uVar11;
		//   long *plVar12;
		//   long *plVar13;
		//   undefined8 *puVar14;
		//   long lVar15;
		//   long lVar16;
		//   long lVar17;
		//   bool bVar18;
		//   undefined8 uVar19;
		//   double dVar20;
		//   float fVar21;
		//   float fVar22;
		//   float fVar23;
		//   float fVar24;
		//   float fVar25;
		//   float fVar26;
		//   double in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   double in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   double in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   double in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//
		//   if ((bRam00000000014c8e94 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01426b90);
		//     bRam00000000014c8e94 = 1;
		//   }
		//   in_stack_00000068 = 0;
		//   in_stack_00000070 = 0;
		//   in_stack_00000060 = 0.0;
		//   in_stack_00000048 = 0;
		//   in_stack_00000050 = 0;
		//   in_stack_00000040 = 0.0;
		//   in_stack_00000028 = 0;
		//   in_stack_00000030 = 0;
		//   in_stack_00000020 = 0.0;
		//   func_0x00ba3288(param_1,param_3 + 4,0);
		//   func_0x00ba33c4(param_2,param_3 + 4,0);
		//   lVar16 = param_3[8];
		//   fVar26 = 0.0;
		//   if (*(char *)((long)param_3 + 0x51) == '\0') {
		//     fVar26 = (float)param_1;
		//   }
		//   if (lVar16 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar16 = FUN_0071e644(lVar16);
		//   lVar17 = param_3[8];
		//   lVar15 = *(long *)PTR_DAT_01446000;
		//   fVar25 = (float)param_2;
		//   if ((char)param_3[10] == '\0') {
		//     if (((*(ushort *)(lVar15 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar15);
		//     }
		//     lVar15 = FUN_00717aec();
		//     if (lVar17 != lVar15) {
		//       if (lVar16 == 0) {
		//         FUN_0051ea2c(0);
		//         iVar7 = func_0x00ba3b7c(0,0);
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         iVar7 = func_0x00ba3b7c(lVar16,0);
		//       }
		//       iVar8 = func_0x00ba3be8(lVar16,0);
		//       plVar12 = param_3 + 9;
		//       lVar16 = *plVar12;
		//       if (lVar16 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       puVar2 = PTR_DAT_01443448;
		//       fVar22 = (float)iVar7;
		//       fVar24 = (float)iVar8;
		//       iVar7 = func_0x00e3bd78(lVar16,*(undefined8 *)PTR_DAT_01443448);
		//       if (iVar7 != 0) {
		//         lVar16 = *plVar12;
		//         if (lVar16 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         puVar3 = PTR_DAT_014462e0;
		//         plVar13 = (long *)func_0x00e3be18(lVar16,0,*(undefined8 *)PTR_DAT_014462e0);
		//         if (plVar13 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = (**(code **)(*plVar13 + 0x168))(plVar13,*(undefined8 *)(*plVar13 + 0x170));
		//         lVar16 = *(long *)PTR_DAT_01436900;
		//         if (((*(byte *)(lVar16 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar16 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar16);
		//         }
		//         fVar22 = (float)func_0x00b9884c(fVar22,(float)iVar7,0);
		//         lVar16 = *plVar12;
		//         if (lVar16 == 0) {
		//           FUN_0051ea2c(0);
		//           iVar7 = func_0x00e3bd78(0,*(undefined8 *)puVar2);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           iVar7 = func_0x00e3bd78(lVar16,*(undefined8 *)puVar2);
		//         }
		//         plVar12 = (long *)func_0x00e3be18(lVar16,iVar7 + -1,*(undefined8 *)puVar3);
		//         if (plVar12 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         fVar24 = (float)func_0x00b9884c(fVar24,(float)iVar7,0);
		//       }
		//       fVar26 = fVar26 + fVar22;
		//       param_2 = (ulong)(uint)(fVar25 - (fVar24 + fVar22));
		//     }
		//     lVar16 = param_3[9];
		//     fVar25 = *(float *)((long)param_3 + 0x54);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar7 = func_0x00e3bd78(lVar16,*(undefined8 *)PTR_DAT_01443448);
		//     fVar24 = *(float *)(param_3 + 0xe);
		//     fVar22 = *(float *)((long)param_3 + 0x74);
		//     fVar25 = (float)param_2 - fVar25 * (float)(iVar7 + -1);
		//     if (fVar24 == fVar22) {
		//       uVar19 = 0;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar19 = func_0x00b98cd4((fVar25 - fVar24) / (fVar22 - fVar24),0,0x3f800000,0);
		//       fVar22 = *(float *)((long)param_3 + 0x74);
		//     }
		//     fVar24 = 0.0;
		//     if ((fVar25 != fVar22 && fVar25 < fVar22 == (NAN(fVar25) || NAN(fVar22))) &&
		//        (fVar24 = 0.0, 0 < *(int *)((long)param_3 + 100))) {
		//       fVar24 = (fVar25 - fVar22) / (float)*(int *)((long)param_3 + 100);
		//     }
		//     lVar16 = param_3[9];
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x00e3ce98(&stack0x00000008,lVar16,*(undefined8 *)PTR_DAT_0144e8c0);
		//     puVar4 = PTR_DAT_01452950;
		//     puVar3 = PTR_DAT_01438828;
		//     puVar2 = PTR_DAT_01436900;
		//     in_stack_00000030 = in_stack_00000018;
		//     iVar7 = 0;
		//     bVar18 = true;
		//     in_stack_00000028 = in_stack_00000010;
		//     in_stack_00000020 = in_stack_00000008;
		//     while (uVar11 = func_0x00d03efc(&stack0x00000020,*(undefined8 *)puVar3), (uVar11 & 1) != 0) {
		//       plVar12 = (long *)func_0x00d04030(&stack0x00000020,*(undefined8 *)puVar4);
		//       if (plVar12 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//         uVar5 = uRam0000000000000010;
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         uVar5 = (undefined4)plVar12[2];
		//       }
		//       lVar16 = *(long *)puVar2;
		//       uVar6 = *(undefined4 *)((long)plVar12 + 0x14);
		//       if (((*(byte *)(lVar16 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar16 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar25 = (float)func_0x00b98d28(uVar5,uVar6,uVar19,0);
		//       lVar16 = plVar12[6];
		//       if ((char)plVar12[7] != '\0') {
		//         iVar9 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//         iVar8 = 0;
		//         if (!bVar18) {
		//           iVar8 = iVar9;
		//         }
		//         iVar9 = iVar7;
		//         if (iVar7 <= iVar8) {
		//           iVar9 = iVar8;
		//         }
		//         iVar7 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         bVar18 = false;
		//         fVar26 = fVar26 + (float)iVar9;
		//       }
		//       lVar15 = *(long *)puVar2;
		//       if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar25 = fVar25 + fVar24 * (float)(int)lVar16;
		//       dVar20 = (double)modf((double)fVar26,&stack0x00000008);
		//       if (fVar26 < 0.0 == NAN(fVar26)) {
		//         if (dVar20 == 0.5) {
		//           fVar22 = (float)in_stack_00000008 + 1.0;
		//           goto code_r0x0071ef14;
		//         }
		//         fVar23 = (float)(int)(fVar26 + 0.5);
		//       }
		//       else if (dVar20 == -0.5) {
		//         fVar22 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef14:
		//         fVar23 = (float)in_stack_00000008;
		//         if (((long)in_stack_00000008 & 1U) != 0) {
		//           fVar23 = fVar22;
		//         }
		//       }
		//       else {
		//         fVar23 = (float)(int)(fVar26 + -0.5);
		//       }
		//       dVar20 = (double)modf((double)fVar25,&stack0x00000008);
		//       if (fVar25 < 0.0 == NAN(fVar25)) {
		//         if (dVar20 == 0.5) {
		//           fVar22 = (float)in_stack_00000008 + 1.0;
		//           goto code_r0x0071ef88;
		//         }
		//         fVar21 = (float)(int)(fVar25 + 0.5);
		//       }
		//       else if (dVar20 == -0.5) {
		//         fVar22 = (float)in_stack_00000008 + -1.0;
		// code_r0x0071ef88:
		//         fVar21 = (float)in_stack_00000008;
		//         if (((long)in_stack_00000008 & 1U) != 0) {
		//           fVar21 = fVar22;
		//         }
		//       }
		//       else {
		//         fVar21 = (float)(int)(fVar25 + -0.5);
		//       }
		//       (**(code **)(*plVar12 + 0x1c8))(fVar23,fVar21,plVar12,*(undefined8 *)(*plVar12 + 0x1d0));
		//       fVar26 = fVar26 + fVar25 + *(float *)((long)param_3 + 0x54);
		//     }
		//     puVar14 = &stack0x00000020;
		//   }
		//   else {
		//     if (((*(ushort *)(lVar15 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar15);
		//     }
		//     lVar15 = FUN_00717aec();
		//     if (lVar17 == lVar15) {
		//       iVar7 = (**(code **)(*param_3 + 0x168))(param_3,*(undefined8 *)(*param_3 + 0x170));
		//       iVar8 = (**(code **)(*param_3 + 0x168))(param_3,*(undefined8 *)(*param_3 + 0x170));
		//       iVar9 = (**(code **)(*param_3 + 0x178))(param_3,*(undefined8 *)(*param_3 + 0x180));
		//       lVar16 = param_3[9];
		//       if (lVar16 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar25 = (float)(iVar9 + iVar8) + fVar25;
		//       func_0x00e3ce98(&stack0x00000008,lVar16,*(undefined8 *)PTR_DAT_0144e8c0);
		//       puVar4 = PTR_DAT_01452950;
		//       puVar3 = PTR_DAT_01438828;
		//       puVar2 = PTR_DAT_01436900;
		//       in_stack_00000050 = in_stack_00000018;
		//       in_stack_00000048 = in_stack_00000010;
		//       in_stack_00000040 = in_stack_00000008;
		//       while (uVar11 = func_0x00d03efc(&stack0x00000040,*(undefined8 *)puVar3), (uVar11 & 1) != 0) {
		//         plVar12 = (long *)func_0x00d04030(&stack0x00000040,*(undefined8 *)puVar4);
		//         if (plVar12 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         pcVar1 = *(code **)(*plVar12 + 0x168);
		//         if ((int)plVar12[6] == 0) {
		//           iVar8 = (*pcVar1)(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//           iVar9 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//           iVar10 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//           lVar16 = plVar12[2];
		//           uVar5 = *(undefined4 *)((long)plVar12 + 0x14);
		//           if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar19 = func_0x00b98cd4(fVar25 - (float)(iVar10 + iVar9),(int)lVar16,uVar5,0);
		//           (**(code **)(*plVar12 + 0x1c8))
		//                     ((fVar26 - (float)iVar7) + (float)iVar8,uVar19,plVar12,
		//                      *(undefined8 *)(*plVar12 + 0x1d0));
		//         }
		//         else {
		//           iVar8 = (*pcVar1)(plVar12);
		//           iVar9 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//           iVar10 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//           (**(code **)(*plVar12 + 0x1c8))
		//                     ((fVar26 - (float)iVar7) + (float)iVar8,fVar25 - (float)(iVar10 + iVar9),plVar12
		//                      ,*(undefined8 *)(*plVar12 + 0x1d0));
		//         }
		//       }
		//       puVar14 = &stack0x00000040;
		//     }
		//     else {
		//       lVar15 = param_3[9];
		//       if (lVar15 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x00e3ce98(&stack0x00000008,lVar15,*(undefined8 *)PTR_DAT_0144e8c0);
		//       puVar4 = PTR_DAT_01452950;
		//       puVar3 = PTR_DAT_01438828;
		//       puVar2 = PTR_DAT_01436900;
		//       in_stack_00000070 = in_stack_00000018;
		//       in_stack_00000068 = in_stack_00000010;
		//       in_stack_00000060 = in_stack_00000008;
		//       while (uVar11 = func_0x00d03efc(&stack0x00000060,*(undefined8 *)puVar3), (uVar11 & 1) != 0) {
		//         plVar12 = (long *)func_0x00d04030(&stack0x00000060,*(undefined8 *)puVar4);
		//         if (plVar12 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//         if (lVar16 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = func_0x00ba3b7c(lVar16,0);
		//         lVar15 = *(long *)puVar2;
		//         if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         iVar7 = func_0x00b98858(uVar5,uVar6,0);
		//         uVar5 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         if (lVar16 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = func_0x00ba3be8(lVar16,0);
		//         iVar8 = func_0x00b98858(uVar5,uVar6,0);
		//         fVar22 = fVar26 + (float)iVar7;
		//         fVar24 = (fVar25 - (float)iVar8) - (float)iVar7;
		//         if ((int)plVar12[6] == 0) {
		//           lVar17 = *(long *)puVar2;
		//           lVar15 = plVar12[2];
		//           uVar5 = *(undefined4 *)((long)plVar12 + 0x14);
		//           if (((*(byte *)(lVar17 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar17 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar19 = func_0x00b98cd4(fVar24,(int)lVar15,uVar5,0);
		//           (**(code **)(*plVar12 + 0x1c8))(fVar22,uVar19,plVar12,*(undefined8 *)(*plVar12 + 0x1d0));
		//         }
		//         else {
		//           (**(code **)(*plVar12 + 0x1c8))(fVar22,fVar24,plVar12,*(undefined8 *)(*plVar12 + 0x1d0));
		//         }
		//       }
		//       puVar14 = &stack0x00000060;
		//     }
		//   }
		//   func_0x00d03ef8(puVar14,*(undefined8 *)PTR_DAT_014231e8);
		//   return;
		// }
	}

	// RVA: 0x71E844
	public override void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$Initialize @ 0x71E844
		// // void BlockController__Initialize (BlockController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071e844(long *param_1)
		//
		// {
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   int iVar5;
		//   ulong uVar6;
		//   long unaff_x20;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   long *unaff_x25;
		//   undefined8 uVar7;
		//   float unaff_s8;
		//   float fVar8;
		//   float fVar9;
		//   float unaff_s13;
		//
		//   while( true ) {
		//     if (param_1 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*param_1 + 0x168))(param_1,*(undefined8 *)(*param_1 + 0x170));
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00ba3b7c();
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     iVar4 = func_0x00b98858(uVar2,uVar3,0);
		//     uVar2 = (**(code **)(*param_1 + 0x178))(param_1,*(undefined8 *)(*param_1 + 0x180));
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00ba3be8();
		//     iVar5 = func_0x00b98858(uVar2,uVar3,0);
		//     fVar8 = unaff_s13 + (float)iVar4;
		//     fVar9 = (unaff_s8 - (float)iVar5) - (float)iVar4;
		//     if ((int)param_1[6] == 0) {
		//       lVar1 = param_1[2];
		//       uVar2 = *(undefined4 *)((long)param_1 + 0x14);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar7 = func_0x00b98cd4(fVar9,(int)lVar1,uVar2,0);
		//       (**(code **)(*param_1 + 0x1c8))(fVar8,uVar7,param_1,*(undefined8 *)(*param_1 + 0x1d0));
		//     }
		//     else {
		//       (**(code **)(*param_1 + 0x1c8))(fVar8,fVar9,param_1,*(undefined8 *)(*param_1 + 0x1d0));
		//     }
		//     uVar6 = func_0x00d03efc(&stack0x00000060,*unaff_x23);
		//     if ((uVar6 & 1) == 0) break;
		//     param_1 = (long *)func_0x00d04030(&stack0x00000060,*unaff_x24);
		//   }
		//   func_0x00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//   return;
		// }
	}

	// RVA: 0x71E968
	private void OnCollisionEnter(Collision collision) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$OnCollisionEnter @ 0x71E968
		// // void BlockController__OnCollisionEnter (BlockController_o* __this, UnityEngine_Collision_o* collision, const MethodInfo* method);
		//
		// void FUN_0071e968(ulong param_1,undefined8 param_2,long *param_3,undefined8 param_4)
		//
		// {
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   int iVar5;
		//   ulong uVar6;
		//   code *in_x9;
		//   long unaff_x20;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   long *unaff_x25;
		//   float unaff_s8;
		//   float fVar7;
		//   float unaff_s13;
		//
		//   do {
		//     (*in_x9)(param_1,param_2,param_3,param_4);
		//     while( true ) {
		//       uVar6 = func_0x00d03efc(&stack0x00000060,*unaff_x23);
		//       if ((uVar6 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       param_3 = (long *)func_0x00d04030(&stack0x00000060,*unaff_x24);
		//       if (param_3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*param_3 + 0x168))(param_3,*(undefined8 *)(*param_3 + 0x170));
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = func_0x00ba3b7c();
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       iVar4 = func_0x00b98858(uVar2,uVar3,0);
		//       uVar2 = (**(code **)(*param_3 + 0x178))(param_3,*(undefined8 *)(*param_3 + 0x180));
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = func_0x00ba3be8();
		//       iVar5 = func_0x00b98858(uVar2,uVar3,0);
		//       param_1 = (ulong)(uint)(unaff_s13 + (float)iVar4);
		//       fVar7 = (unaff_s8 - (float)iVar5) - (float)iVar4;
		//       if ((int)param_3[6] == 0) break;
		//       (**(code **)(*param_3 + 0x1c8))(param_1,fVar7,param_3,*(undefined8 *)(*param_3 + 0x1d0));
		//     }
		//     lVar1 = param_3[2];
		//     uVar2 = *(undefined4 *)((long)param_3 + 0x14);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     param_2 = func_0x00b98cd4(fVar7,(int)lVar1,uVar2,0);
		//     in_x9 = *(code **)(*param_3 + 0x1c8);
		//     param_4 = *(undefined8 *)(*param_3 + 0x1d0);
		//   } while( true );
		// }
	}

	// RVA: 0x71EAA4
	private void DoDestroy() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$DoDestroy @ 0x71EAA4
		// // void BlockController__DoDestroy (BlockController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071eaa4(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   code *in_x9;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   long *unaff_x25;
		//   undefined4 uVar8;
		//   float unaff_s10;
		//   float unaff_s11;
		//
		//   do {
		//     iVar4 = (*in_x9)(unaff_x19,param_2);
		//     (**(code **)(*unaff_x19 + 0x1c8))
		//               (unaff_s10 + (float)unaff_w20,unaff_s11 - (float)(iVar4 + unaff_w21),unaff_x19,
		//                *(undefined8 *)(*unaff_x19 + 0x1d0));
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000040,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       unaff_x19 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x24);
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       pcVar1 = *(code **)(*unaff_x19 + 0x168);
		//       if ((int)unaff_x19[6] != 0) break;
		//       iVar4 = (*pcVar1)(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar5 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar6 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//       lVar3 = unaff_x19[2];
		//       uVar8 = *(undefined4 *)((long)unaff_x19 + 0x14);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = func_0x00b98cd4(unaff_s11 - (float)(iVar6 + iVar5),(int)lVar3,uVar8,0);
		//       (**(code **)(*unaff_x19 + 0x1c8))
		//                 (unaff_s10 + (float)iVar4,uVar2,unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1d0));
		//     }
		//     unaff_w20 = (*pcVar1)(unaff_x19);
		//     unaff_w21 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//     in_x9 = *(code **)(*unaff_x19 + 0x178);
		//     param_2 = *(undefined8 *)(*unaff_x19 + 0x180);
		//   } while( true );
		// }
	}

	// RVA: 0x71EAAC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BlockController$$.ctor @ 0x71EAAC
		// // void BlockController___ctor (BlockController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071eaac(int param_1)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   long *unaff_x25;
		//   undefined4 uVar8;
		//   float unaff_s10;
		//   float unaff_s11;
		//
		//   do {
		//     (**(code **)(*unaff_x19 + 0x1c8))
		//               (unaff_s10 + (float)unaff_w20,unaff_s11 - (float)(param_1 + unaff_w21),unaff_x19,
		//                *(undefined8 *)(*unaff_x19 + 0x1d0));
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000040,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       unaff_x19 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x24);
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       pcVar1 = *(code **)(*unaff_x19 + 0x168);
		//       if ((int)unaff_x19[6] != 0) break;
		//       iVar4 = (*pcVar1)(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar5 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//       iVar6 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//       lVar3 = unaff_x19[2];
		//       uVar8 = *(undefined4 *)((long)unaff_x19 + 0x14);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = func_0x00b98cd4(unaff_s11 - (float)(iVar6 + iVar5),(int)lVar3,uVar8,0);
		//       (**(code **)(*unaff_x19 + 0x1c8))
		//                 (unaff_s10 + (float)iVar4,uVar2,unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1d0));
		//     }
		//     unaff_w20 = (*pcVar1)(unaff_x19);
		//     unaff_w21 = (**(code **)(*unaff_x19 + 0x168))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x170));
		//     param_1 = (**(code **)(*unaff_x19 + 0x178))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x180));
		//   } while( true );
		// }
	}
}
