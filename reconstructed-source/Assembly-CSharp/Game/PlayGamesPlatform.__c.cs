// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3980 | Namespace: (global) | Type: PlayGamesPlatform.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class PlayGamesPlatform.<>c
{
	// Fields
	public static readonly PlayGamesPlatform.<>c <>9; // 0x0
	public static Action<SignInStatus> <>9__38_0; // 0x8

	// Methods

	// RVA: 0x6EA374
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c$$.cctor @ 0x6EA374
		// // private static void .cctor() { }
		//
		// void FUN_006ea374(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined1 param_4 [16])
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   uint unaff_w22;
		//   undefined8 *unaff_x24;
		//   long unaff_x29;
		//   undefined1 in_stack_00000008;
		//   undefined8 uStack0000000000000019;
		//   undefined7 uStack0000000000000021;
		//   undefined1 uStack0000000000000028;
		//   undefined7 uStack0000000000000029;
		//   undefined1 uStack0000000000000030;
		//   undefined8 uStack0000000000000031;
		//   undefined7 uStack0000000000000039;
		//   undefined1 uStack0000000000000040;
		//   undefined7 uStack0000000000000041;
		//   undefined8 uStack0000000000000049;
		//   undefined7 uStack0000000000000051;
		//   undefined1 uStack0000000000000058;
		//   undefined7 uStack0000000000000059;
		//   undefined2 uStack0000000000000061;
		//   undefined1 uStack0000000000000063;
		//   undefined4 uStack0000000000000064;
		//   undefined4 uStack0000000000000068;
		//
		//   uStack0000000000000019 = param_4._0_8_;
		//   uStack0000000000000061 = *(undefined2 *)(unaff_x29 + -0xd4);
		//   uStack0000000000000029 = (undefined7)((ulong)param_1 >> 8);
		//   uStack0000000000000021 = param_4._8_7_;
		//   uStack0000000000000028 = param_4[0xf];
		//   uStack0000000000000031 = unaff_x24[4];
		//   uStack0000000000000041 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0x2f) >> 8);
		//   uStack0000000000000063 = *(undefined1 *)(unaff_x29 + -0xd2);
		//   uStack0000000000000039 = (undefined7)unaff_x24[5];
		//   uStack0000000000000040 = (undefined1)((ulong)unaff_x24[5] >> 0x38);
		//   uStack0000000000000030 = in_stack_00000008;
		//   uStack0000000000000049 = *unaff_x24;
		//   uStack0000000000000059 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0xf) >> 8);
		//   uStack0000000000000051 = (undefined7)unaff_x24[1];
		//   uStack0000000000000058 = (undefined1)((ulong)unaff_x24[1] >> 0x38);
		//   uStack0000000000000064 = param_2;
		//   uStack0000000000000068 = param_3;
		//   FUN_006eb8d4();
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar2,0);
		//   (**(code **)(*unaff_x19 + 0x2c8))();
		//   uVar3 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar3 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar2 = FUN_006e0904();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_006e7aa8(lVar2);
		//   if ((unaff_w22 & uVar1 & 1) != 0) {
		//     lVar2 = FUN_0070ed34(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar2,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EA3D8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c$$.ctor @ 0x6EA3D8
		// // public void .ctor() { }
		//
		// void FUN_006ea3d8(void)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   uint unaff_w22;
		//
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar2,0);
		//   (**(code **)(*unaff_x19 + 0x2c8))();
		//   uVar3 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar3 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar2 = FUN_006e0904();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_006e7aa8(lVar2);
		//   if ((unaff_w22 & uVar1 & 1) != 0) {
		//     lVar2 = FUN_0070ed34(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar2,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EA3E0
	internal void <Authenticate>b__38_0(SignInStatus status) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c$$<Authenticate>b__38_0 @ 0x6EA3E0
		// // internal void <Authenticate>b__38_0(SignInStatus status) { }
		//
		// void FUN_006ea3e0(undefined1 param_1 [16],ulong param_2,long *param_3)
		//
		// {
		//   int *piVar1;
		//   long lVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined4 uVar5;
		//   int iVar6;
		//   int iVar7;
		//   undefined4 uVar8;
		//   uint uVar9;
		//   ulong uVar10;
		//   long lVar11;
		//   ulong uVar12;
		//   void *pvVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   code *pcVar16;
		//   undefined8 uVar17;
		//   undefined8 uVar18;
		//   bool bVar19;
		//   undefined8 uVar20;
		//   float fVar21;
		//   undefined1 auStack_3c8 [88];
		//   ulong uStack_370;
		//   undefined8 uStack_368;
		//   undefined8 uStack_360;
		//   undefined1 auStack_350 [88];
		//   undefined1 auStack_2f8 [88];
		//   undefined8 uStack_2a0;
		//   undefined8 uStack_298;
		//   undefined8 uStack_290;
		//   undefined1 auStack_280 [88];
		//   undefined1 auStack_228 [88];
		//   undefined8 uStack_1d0;
		//   ulong uStack_1c8;
		//   ulong uStack_1c0;
		//   undefined1 auStack_1b8 [88];
		//   undefined8 uStack_160;
		//   ulong uStack_158;
		//   ulong uStack_150;
		//   undefined1 auStack_140 [88];
		//   ulong uStack_e8;
		//   undefined8 uStack_e0;
		//   undefined8 uStack_d8;
		//   undefined8 uStack_d0;
		//   uint5 uStack_c8;
		//   undefined3 uStack_c3;
		//   undefined8 uStack_c0;
		//   undefined8 uStack_b8;
		//   undefined8 uStack_b0;
		//   undefined8 uStack_a8;
		//   undefined1 auStack_a0 [72];
		//   undefined1 auStack_58 [72];
		//   char cStack_10;
		//
		//   if ((DAT_014c8b12 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446910);
		//     DAT_014c8b12 = 1;
		//   }
		//   memset(auStack_58,0,0x58);
		//   memset(auStack_a0,0,0x44);
		//   uStack_a8 = 0;
		//   uStack_b0 = 0;
		//   uStack_b8 = 0;
		//   uStack_c0 = 0;
		//   _uStack_c8 = 0;
		//   uStack_d0 = 0;
		//   uStack_d8 = 0;
		//   uStack_e0 = 0;
		//   uStack_e8 = 0;
		//   uVar10 = (**(code **)(*param_3 + 0x198))(param_3,*(undefined8 *)(*param_3 + 0x1a0));
		//   if ((uVar10 & 1) == 0) {
		//     return;
		//   }
		//   uVar10 = FUN_006e7aa8(param_3);
		//   if ((uVar10 & 1) == 0) {
		//     return;
		//   }
		//   lVar11 = FUN_0070ed34(0);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar6 = FUN_0070e7c0(lVar11,0);
		//   if (iVar6 == 0xc) {
		//     return;
		//   }
		//   lVar11 = FUN_006e5658(param_3);
		//   puVar3 = PTR_DAT_0142e218;
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar17 = *(undefined8 *)(lVar11 + 0x388);
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_00b9efa4(uVar17,0,0);
		//   if ((uVar10 & 1) != 0) {
		//     lVar11 = FUN_006e5658(param_3);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar18 = *(undefined8 *)(lVar11 + 0x388);
		//     uVar17 = FUN_006e0904(param_3);
		//     lVar11 = *(long *)puVar3;
		//     if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar11);
		//     }
		//     uVar10 = FUN_00b9efa4(uVar18,uVar17,0);
		//     if ((uVar10 & 1) != 0) {
		//       return;
		//     }
		//   }
		//   lVar11 = FUN_006e5658(param_3);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((*(char *)(lVar11 + 0x378) != '\0') && (iVar6 = FUN_00c334d4(0), 0 < iVar6)) {
		//     lVar11 = FUN_00c33584(0);
		//     puVar4 = PTR_DAT_01438a40;
		//     uVar9 = 0;
		//     piVar1 = (int *)((long)param_3 + 0x21c);
		//     do {
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar11 + 0x18) <= (int)uVar9) break;
		//       if (*(uint *)(lVar11 + 0x18) <= uVar9) {
		//         uVar17 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar17,0,0);
		//       }
		//       memmove(auStack_a0,(void *)(lVar11 + (long)(int)uVar9 * 0x44 + 0x20),0x44);
		//       uVar17 = FUN_00bada0c(auStack_a0,0);
		//       uVar10 = param_2;
		//       iVar7 = FUN_00ba8208(0);
		//       iVar6 = *piVar1;
		//       fVar21 = (float)param_2;
		//       param_2 = uVar10;
		//       if (iVar6 == 0) {
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           param_2 = uVar10;
		//         }
		//         uVar10 = FUN_006dae58();
		//         if (((uVar10 & 1) == 0) || (iVar6 = FUN_00bada14(auStack_a0,0), iVar6 != 0)) {
		//           iVar6 = *piVar1;
		//           goto LAB_006ea634;
		//         }
		//         uVar10 = (ulong)(uint)((float)iVar7 - fVar21);
		//         *(undefined4 *)((long)param_3 + 0x21c) = 1;
		//         *(undefined1 *)((long)param_3 + 0x224) = 0;
		//         uVar8 = FUN_00bada04(auStack_a0,0);
		//         *(undefined4 *)(param_3 + 0x44) = uVar8;
		//         pcVar16 = *(code **)(*param_3 + 0x268);
		//         uVar18 = *(undefined8 *)(*param_3 + 0x270);
		// LAB_006ea79c:
		//         (*pcVar16)(uVar17,param_3,0,uVar18);
		//         param_2 = uVar10;
		//         break;
		//       }
		// LAB_006ea634:
		//       if (((iVar6 == 1) &&
		//           (lVar2 = param_3[0x44], iVar6 = FUN_00bada04(auStack_a0,0), (int)lVar2 == iVar6)) &&
		//          (iVar6 = FUN_00bada14(auStack_a0,0), iVar6 == 1)) {
		//         uVar10 = (ulong)(uint)((float)iVar7 - fVar21);
		//         if (*(char *)((long)param_3 + 0x224) == '\0') {
		//           *(undefined1 *)((long)param_3 + 0x224) = 1;
		//           if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar20 = FUN_0074cf38(0);
		//           pcVar16 = *(code **)(*param_3 + 0x2a8);
		//           uVar18 = *(undefined8 *)(*param_3 + 0x2b0);
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar20 = FUN_0074cf38(0);
		//           pcVar16 = *(code **)(*param_3 + 0x2b8);
		//           uVar18 = *(undefined8 *)(*param_3 + 0x2c0);
		//         }
		//         uVar12 = uVar10;
		//         (*pcVar16)(uVar17,uVar10,uVar20,param_2,param_3,0,uVar18);
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar14 = FUN_006dae58();
		//         param_2 = uVar12;
		//         if ((uVar14 & 1) != 0) {
		//           (**(code **)(*param_3 + 0x2c8))(uVar17,param_3,*(undefined8 *)(*param_3 + 0x2d0));
		//           param_2 = uVar10;
		//         }
		//         break;
		//       }
		//       if (((*piVar1 == 1) &&
		//           (lVar2 = param_3[0x44], iVar6 = FUN_00bada04(auStack_a0,0), (int)lVar2 == iVar6)) &&
		//          (iVar6 = FUN_00bada14(auStack_a0,0), iVar6 == 3)) {
		//         *(undefined1 *)((long)param_3 + 0x224) = 0;
		//         piVar1[0] = 0;
		//         piVar1[1] = 0;
		//         uVar10 = (ulong)(uint)((float)iVar7 - fVar21);
		//         param_2 = uVar10;
		//         (**(code **)(*param_3 + 0x278))(uVar17,param_3,0,*(undefined8 *)(*param_3 + 0x280));
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar12 = FUN_006dae58();
		//         if ((uVar12 & 1) != 0) {
		//           pcVar16 = *(code **)(*param_3 + 0x288);
		//           uVar18 = *(undefined8 *)(*param_3 + 0x290);
		//           goto LAB_006ea79c;
		//         }
		//         break;
		//       }
		//       uVar9 = uVar9 + 1;
		//     } while( true );
		//   }
		//   lVar11 = FUN_006e5658(param_3);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar11 + 0x378) != '\0') {
		//     return;
		//   }
		//   FUN_006eb798(auStack_58,param_3);
		//   uVar12 = FUN_006e7aa8(param_3);
		//   uVar10 = param_2;
		//   if ((uVar12 & 1) != 0) {
		//     pvVar13 = memcpy(auStack_140,auStack_58,0x58);
		//     FUN_006ebb44(pvVar13,auStack_140,&uStack_b8);
		//     uVar10 = param_2;
		//     if ((char)uStack_b8 != '\0') {
		//       if (uStack_b0._4_1_ == '\0') {
		//         uVar8 = uStack_b8._4_4_;
		//         uVar5 = (undefined4)uStack_b0;
		//         uVar12 = uStack_b0 & 0xffffffff;
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar17 = FUN_0070e29c(lVar11,0);
		//         puVar4 = PTR_DAT_0144ae48;
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = uVar12;
		//         uVar14 = FUN_0074d3ec(uVar8,uVar12,uVar17,param_2,0);
		//         if ((uVar14 & 1) == 0) goto LAB_006eabc4;
		//         uStack_b0._0_5_ = CONCAT14(1,(undefined4)uStack_b0);
		//         uStack_a8 = CONCAT44(uVar5,uVar8);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar17 = FUN_0070e29c(lVar11,0);
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar17,uVar10,uVar8,uVar12,0);
		//         uStack_150 = uStack_a8;
		//         uStack_158 = uStack_b0;
		//         uStack_160 = uStack_b8;
		//         FUN_006ebc0c(param_3,auStack_58,&uStack_160);
		//         memcpy(auStack_1b8,auStack_58,0x58);
		//         FUN_006eb8d4(param_3,auStack_1b8);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_0070e3d4(lVar11,0);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar11,0);
		//         (**(code **)(*param_3 + 0x2a8))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x2b0));
		//         param_2 = uVar10;
		//       }
		//       uVar14 = uStack_a8 & 0xffffffff;
		//       uVar12 = uStack_a8 >> 0x20;
		//       lVar11 = FUN_0070ed34(0);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar17 = FUN_0070e29c(lVar11,0);
		//       puVar4 = PTR_DAT_0144ae48;
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar10 = uVar12;
		//       uVar15 = FUN_0074d3ec(uVar14,uVar12,uVar17,param_2,0);
		//       if ((uVar15 & 1) != 0) {
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar17 = FUN_0070e29c(lVar11,0);
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar17,uVar10,uVar14,uVar12,0);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_0070e29c(lVar11,0);
		//         uStack_a8 = CONCAT44((int)uVar10,uVar8);
		//         uStack_1c0 = uStack_a8;
		//         uStack_1c8 = uStack_b0;
		//         uStack_1d0 = uStack_b8;
		//         FUN_006ebc0c(param_3,auStack_58,&uStack_1d0);
		//         memcpy(auStack_228,auStack_58,0x58);
		//         FUN_006eb8d4(param_3,auStack_228);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_0070e3d4(lVar11,0);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar11,0);
		//         (**(code **)(*param_3 + 0x2b8))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x2c0));
		//       }
		//     }
		//   }
		// LAB_006eabc4:
		//   uVar9 = (uint)uVar10;
		//   lVar11 = FUN_0070ed34(0);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar6 = FUN_0070e7c0(lVar11,0);
		//   if ((iVar6 == 0xb) || (iVar6 == 1)) {
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_0070e7c0(lVar11,0);
		//     puVar4 = PTR_DAT_01438a40;
		//     if (iVar6 == 0xb) {
		//       lVar11 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar11 = *(long *)puVar4;
		//       }
		//       if (*(int *)(*(long *)(lVar11 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar13 = memcpy(auStack_350,auStack_58,0x58);
		//     FUN_006ebb44(pvVar13,auStack_350,&uStack_e8);
		//     if ((char)uStack_e8 != '\0') {
		//       uStack_e8 = uStack_e8 & 0xffffffffffffff00;
		//       uStack_360 = uStack_d8;
		//       uStack_368 = uStack_e0;
		//       uStack_370 = uStack_e8;
		//       FUN_006ebc0c(param_3,auStack_58,&uStack_370);
		//       memcpy(auStack_3c8,auStack_58,0x58);
		//       FUN_006eb8d4(param_3,auStack_3c8);
		//       lVar11 = FUN_0070ed34(0);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar8 = FUN_0070e3d4(lVar11,0);
		//       lVar11 = FUN_0070ed34(0);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar11,0);
		//       (**(code **)(*param_3 + 0x278))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x280));
		//       if (cStack_10 != '\0') {
		//         lVar11 = param_3[0x3a];
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00b9efa4(lVar11,0,0);
		//         if ((uVar10 & 1) != 0) {
		//           lVar11 = param_3[0x39];
		//           if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar10 = FUN_00b9efa4(lVar11,0,0);
		//           if ((uVar10 & 1) != 0) {
		//             if (param_3[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(param_3[0x3b],param_3[0x3a],0);
		//           }
		//         }
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_0070e3d4(lVar11,0);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar11,0);
		//         (**(code **)(*param_3 + 0x288))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x290));
		//       }
		//     }
		//   }
		//   else if (iVar6 == 0) {
		//     pvVar13 = memcpy(auStack_280,auStack_58,0x58);
		//     FUN_006ebb44(pvVar13,auStack_280,&uStack_d0);
		//     if ((char)uStack_d0 == '\0') {
		//       bVar19 = true;
		//       if (cStack_10 != '\0') {
		//         uStack_d0 = CONCAT71(uStack_d0._1_7_,1);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_0070e29c(lVar11,0);
		//         uStack_d0 = CONCAT44(uVar8,(undefined4)uStack_d0);
		//         uStack_c8 = (uint5)uVar9;
		//         uStack_290 = uStack_c0;
		//         uStack_298 = _uStack_c8;
		//         uStack_2a0 = uStack_d0;
		//         FUN_006ebc0c(param_3,auStack_58,&uStack_2a0);
		//         memcpy(auStack_2f8,auStack_58,0x58);
		//         FUN_006eb8d4(param_3,auStack_2f8);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar8 = FUN_0070e3d4(lVar11,0);
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar11,0);
		//         (**(code **)(*param_3 + 0x268))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x270));
		//         lVar11 = FUN_0070ed34(0);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar6 = FUN_0070e520(lVar11,0);
		//         if (1 < iVar6) {
		//           lVar11 = FUN_0070ed34(0);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           uVar8 = FUN_0070e3d4(lVar11,0);
		//           lVar11 = FUN_0070ed34(0);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar11,0);
		//           (**(code **)(*param_3 + 0x298))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x2a0));
		//         }
		//         bVar19 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar19 = true;
		// LAB_006eaf84:
		//   lVar11 = FUN_006e0904(param_3);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar9 = FUN_006e7aa8(lVar11);
		//   if (!bVar19 && ((uVar9 ^ 0xffffffff) & 1) == 0) {
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar8 = FUN_0070e7c0(lVar11,0);
		//     uVar10 = (**(code **)(*param_3 + 0x358))(param_3,uVar8,*(undefined8 *)(*param_3 + 0x360));
		//     if ((uVar10 & 1) != 0) {
		//       lVar11 = FUN_0070ed34(0);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar11,0);
		//     }
		//   }
		//   return;
		// }
	}
}
