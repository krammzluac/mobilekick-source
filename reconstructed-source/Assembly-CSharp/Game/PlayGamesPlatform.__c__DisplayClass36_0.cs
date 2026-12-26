// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3977 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass36_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass36_0
{
	// Fields
	public Action<bool> callback; // 0x10

	// Methods

	// RVA: 0x6E6B40
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass36_0$$.ctor @ 0x6E6B40
		// // public void .ctor() { }
		//
		// void FUN_006e6b40(long param_1)
		//
		// {
		//   FUN_006da71c();
		//   *(undefined1 *)(param_1 + 0x341) = 1;
		//   *(undefined1 *)(param_1 + 0x340) = 1;
		//   *(undefined1 *)(param_1 + 0x1f0) = 0;
		//   return;
		// }
	}

	// RVA: 0x6EA4E4
	internal void <Authenticate>b__0(bool success, string msg) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass36_0$$<Authenticate>b__0 @ 0x6EA4E4
		// // internal void <Authenticate>b__0(bool success, string msg) { }
		//
		// void FUN_006ea4e4(undefined1 param_1 [16],ulong param_2,long param_3)
		//
		// {
		//   int *piVar1;
		//   long lVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   undefined4 uVar6;
		//   uint uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   ulong uVar11;
		//   void *pvVar12;
		//   ulong uVar13;
		//   code *pcVar14;
		//   long *unaff_x19;
		//   undefined8 uVar15;
		//   bool bVar16;
		//   long *unaff_x22;
		//   long unaff_x29;
		//   undefined4 uVar17;
		//   float fVar18;
		//   long in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000130;
		//   ulong in_stack_00000138;
		//   undefined8 in_stack_00000140;
		//   char in_stack_000002e8;
		//   uint7 in_stack_000002e9;
		//   undefined8 in_stack_000002f0;
		//   undefined8 in_stack_000002f8;
		//   undefined4 in_stack_00000300;
		//   undefined4 in_stack_0000030c;
		//   undefined8 in_stack_00000310;
		//   char in_stack_00000318;
		//   undefined4 in_stack_0000031c;
		//   uint in_stack_00000320;
		//   char in_stack_00000324;
		//   undefined4 in_stack_00000328;
		//   uint in_stack_0000032c;
		//
		//   if (*(int *)(param_3 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = FUN_00b9efa4();
		//   if ((uVar8 & 1) != 0) {
		//     lVar9 = FUN_006e5658();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar15 = *(undefined8 *)(lVar9 + 0x388);
		//     uVar10 = FUN_006e0904();
		//     lVar9 = *unaff_x22;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     uVar8 = FUN_00b9efa4(uVar15,uVar10,0);
		//     if ((uVar8 & 1) != 0) {
		//       return;
		//     }
		//   }
		//   lVar9 = FUN_006e5658();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((*(char *)(lVar9 + 0x378) != '\0') && (iVar4 = FUN_00c334d4(0), 0 < iVar4)) {
		//     lVar9 = FUN_00c33584(0);
		//     puVar3 = PTR_DAT_01438a40;
		//     uVar7 = 0;
		//     piVar1 = (int *)((long)unaff_x19 + 0x21c);
		//     do {
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar9 + 0x18) <= (int)uVar7) break;
		//       if (*(uint *)(lVar9 + 0x18) <= uVar7) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       memmove(&stack0x00000330,(void *)(lVar9 + (long)(int)uVar7 * 0x44 + 0x20),0x44);
		//       uVar10 = FUN_00bada0c(&stack0x00000330,0);
		//       uVar8 = param_2;
		//       iVar5 = FUN_00ba8208(0);
		//       iVar4 = *piVar1;
		//       fVar18 = (float)param_2;
		//       param_2 = uVar8;
		//       if (iVar4 == 0) {
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           param_2 = uVar8;
		//         }
		//         uVar8 = FUN_006dae58();
		//         if (((uVar8 & 1) == 0) || (iVar4 = FUN_00bada14(&stack0x00000330,0), iVar4 != 0)) {
		//           iVar4 = *piVar1;
		//           goto LAB_006ea634;
		//         }
		//         uVar8 = (ulong)(uint)((float)iVar5 - fVar18);
		//         *(undefined4 *)((long)unaff_x19 + 0x21c) = 1;
		//         *(undefined1 *)((long)unaff_x19 + 0x224) = 0;
		//         uVar6 = FUN_00bada04(&stack0x00000330,0);
		//         *(undefined4 *)(unaff_x19 + 0x44) = uVar6;
		//         pcVar14 = *(code **)(*unaff_x19 + 0x268);
		// LAB_006ea79c:
		//         (*pcVar14)(uVar10);
		//         param_2 = uVar8;
		//         break;
		//       }
		// LAB_006ea634:
		//       if (((iVar4 == 1) &&
		//           (lVar2 = unaff_x19[0x44], iVar4 = FUN_00bada04(&stack0x00000330,0), (int)lVar2 == iVar4))
		//          && (iVar4 = FUN_00bada14(&stack0x00000330,0), iVar4 == 1)) {
		//         uVar8 = (ulong)(uint)((float)iVar5 - fVar18);
		//         if (*(char *)((long)unaff_x19 + 0x224) == '\0') {
		//           *(undefined1 *)((long)unaff_x19 + 0x224) = 1;
		//           if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = FUN_0074cf38(0);
		//           pcVar14 = *(code **)(*unaff_x19 + 0x2a8);
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = FUN_0074cf38(0);
		//           pcVar14 = *(code **)(*unaff_x19 + 0x2b8);
		//         }
		//         uVar11 = uVar8;
		//         (*pcVar14)(uVar10,uVar8,uVar15,param_2);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar13 = FUN_006dae58();
		//         param_2 = uVar11;
		//         if ((uVar13 & 1) != 0) {
		//           (**(code **)(*unaff_x19 + 0x2c8))(uVar10);
		//           param_2 = uVar8;
		//         }
		//         break;
		//       }
		//       if (((*piVar1 == 1) &&
		//           (lVar2 = unaff_x19[0x44], iVar4 = FUN_00bada04(&stack0x00000330,0), (int)lVar2 == iVar4))
		//          && (iVar4 = FUN_00bada14(&stack0x00000330,0), iVar4 == 3)) {
		//         *(undefined1 *)((long)unaff_x19 + 0x224) = 0;
		//         piVar1[0] = 0;
		//         piVar1[1] = 0;
		//         uVar8 = (ulong)(uint)((float)iVar5 - fVar18);
		//         param_2 = uVar8;
		//         (**(code **)(*unaff_x19 + 0x278))(uVar10);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar11 = FUN_006dae58();
		//         if ((uVar11 & 1) != 0) {
		//           pcVar14 = *(code **)(*unaff_x19 + 0x288);
		//           goto LAB_006ea79c;
		//         }
		//         break;
		//       }
		//       uVar7 = uVar7 + 1;
		//     } while( true );
		//   }
		//   lVar9 = FUN_006e5658();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar9 + 0x378) != '\0') {
		//     return;
		//   }
		//   FUN_006eb798(unaff_x29 + -200);
		//   uVar11 = FUN_006e7aa8();
		//   uVar8 = param_2;
		//   if ((uVar11 & 1) != 0) {
		//     pvVar12 = memcpy(&stack0x00000290,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar12,&stack0x00000290,&stack0x00000318);
		//     uVar8 = param_2;
		//     if (in_stack_00000318 != '\0') {
		//       if (in_stack_00000324 == '\0') {
		//         uVar11 = (ulong)in_stack_00000320;
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = FUN_0070e29c(lVar9,0);
		//         puVar3 = PTR_DAT_0144ae48;
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = uVar11;
		//         uVar13 = FUN_0074d3ec(in_stack_0000031c,uVar11,uVar10,param_2,0);
		//         if ((uVar13 & 1) == 0) goto LAB_006eabc4;
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = FUN_0070e29c(lVar9,0);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar10,uVar8,in_stack_0000031c,uVar11,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x00000218,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar9,0);
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar9,0);
		//         (**(code **)(*unaff_x19 + 0x2a8))();
		//         param_2 = uVar8;
		//         in_stack_00000328 = in_stack_0000031c;
		//         in_stack_0000032c = in_stack_00000320;
		//       }
		//       uVar11 = (ulong)in_stack_0000032c;
		//       lVar9 = FUN_0070ed34(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar10 = FUN_0070e29c(lVar9,0);
		//       puVar3 = PTR_DAT_0144ae48;
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar8 = uVar11;
		//       uVar13 = FUN_0074d3ec(in_stack_00000328,uVar11,uVar10,param_2,0);
		//       if ((uVar13 & 1) != 0) {
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = FUN_0070e29c(lVar9,0);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar10,uVar8,in_stack_00000328,uVar11,0);
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar9,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000001a8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar9,0);
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar9,0);
		//         (**(code **)(*unaff_x19 + 0x2b8))();
		//       }
		//     }
		//   }
		// LAB_006eabc4:
		//   uVar6 = (undefined4)uVar8;
		//   lVar9 = FUN_0070ed34(0);
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_0070e7c0(lVar9,0);
		//   if ((iVar4 == 0xb) || (iVar4 == 1)) {
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e7c0(lVar9,0);
		//     puVar3 = PTR_DAT_01438a40;
		//     if (iVar4 == 0xb) {
		//       lVar9 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar9 = *(long *)puVar3;
		//       }
		//       if (*(int *)(*(long *)(lVar9 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar12 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar12,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar9 = FUN_0070ed34(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar9,0);
		//       lVar9 = FUN_0070ed34(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar9,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar9 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00b9efa4(lVar9,0,0);
		//         if ((uVar8 & 1) != 0) {
		//           lVar9 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar8 = FUN_00b9efa4(lVar9,0,0);
		//           if ((uVar8 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar9,0);
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar9,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar4 == 0) {
		//     pvVar12 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar12,&stack0x00000150,&stack0x00000300);
		//     if ((char)in_stack_00000300 == '\0') {
		//       bVar16 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar17 = FUN_0070e29c(lVar9,0);
		//         in_stack_00000138 = CONCAT44(in_stack_0000030c,uVar6) & 0xffffff00ffffffff;
		//         in_stack_00000130 = CONCAT44(uVar17,CONCAT31((int3)((uint)in_stack_00000300 >> 8),1));
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar9,0);
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar9,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar9 = FUN_0070ed34(0);
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar4 = FUN_0070e520(lVar9,0);
		//         if (1 < iVar4) {
		//           lVar9 = FUN_0070ed34(0);
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar9,0);
		//           lVar9 = FUN_0070ed34(0);
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar9,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar16 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar16 = true;
		// LAB_006eaf84:
		//   lVar9 = FUN_006e0904();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar7 = FUN_006e7aa8(lVar9);
		//   if (!bVar16 && ((uVar7 ^ 0xffffffff) & 1) == 0) {
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar9,0);
		//     uVar8 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar8 & 1) != 0) {
		//       lVar9 = FUN_0070ed34(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar9,0);
		//     }
		//   }
		//   return;
		// }
	}
}
