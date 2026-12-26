// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3979 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass38_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass38_0
{
	// Fields
	public Action<SignInStatus> callback; // 0x10
	public PlayGamesPlatform <>4__this; // 0x18
	public Action<SignInStatus> <>9__5; // 0x20

	// Methods

	// RVA: 0x6E6F54
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass38_0$$.ctor @ 0x6E6F54
		// // public void .ctor() { }
		//
		// void FUN_006e6f54(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc();
		//                     /* try { // try from 006e6f5c to 006e6f5f has its CatchHandler @ 006e6ff0 */
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006e6f60 to 006e6f6b has its CatchHandler @ 006e6fec */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x6EA6B4
	internal void <Authenticate>b__1(SignInStatus code) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass38_0$$<Authenticate>b__1 @ 0x6EA6B4
		// // internal void <Authenticate>b__1(SignInStatus code) { }
		//
		// void FUN_006ea6b4(undefined1 param_1 [16],ulong param_2)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   void *pvVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   uint in_w8;
		//   code *pcVar11;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   bool bVar12;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   int *unaff_x24;
		//   uint unaff_w25;
		//   long unaff_x26;
		//   long unaff_x29;
		//   undefined4 uVar13;
		//   undefined8 uVar14;
		//   undefined8 uVar15;
		//   float fVar16;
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
		//   while ((int)unaff_w25 < (int)in_w8) {
		//     if (in_w8 <= unaff_w25) {
		//       uVar15 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar15,0,0);
		//     }
		//     memmove(&stack0x00000330,(void *)(unaff_x20 + (int)unaff_w25 * unaff_x26 + 0x20),0x44);
		//     uVar15 = FUN_00bada0c(&stack0x00000330,0);
		//     uVar10 = param_2;
		//     iVar2 = FUN_00ba8208(0);
		//     iVar4 = *unaff_x24;
		//     fVar16 = (float)param_2;
		//     param_2 = uVar10;
		//     if (iVar4 == 0) {
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         param_2 = uVar10;
		//       }
		//       uVar10 = FUN_006dae58();
		//       if (((uVar10 & 1) == 0) || (iVar4 = FUN_00bada14(&stack0x00000330,0), iVar4 != 0)) {
		//         iVar4 = *unaff_x24;
		//         goto LAB_006ea634;
		//       }
		//       uVar10 = (ulong)(uint)((float)iVar2 - fVar16);
		//       *(undefined4 *)((long)unaff_x19 + 0x21c) = 1;
		//       *(undefined1 *)((long)unaff_x19 + 0x224) = 0;
		//       uVar3 = FUN_00bada04(&stack0x00000330,0);
		//       *(undefined4 *)(unaff_x19 + 0x44) = uVar3;
		//       pcVar11 = *(code **)(*unaff_x19 + 0x268);
		// LAB_006ea79c:
		//       (*pcVar11)(uVar15);
		//       param_2 = uVar10;
		//       break;
		//     }
		// LAB_006ea634:
		//     if (((iVar4 == 1) &&
		//         (lVar6 = unaff_x19[0x44], iVar4 = FUN_00bada04(&stack0x00000330,0), (int)lVar6 == iVar4)) &&
		//        (iVar4 = FUN_00bada14(&stack0x00000330,0), iVar4 == 1)) {
		//       uVar10 = (ulong)(uint)((float)iVar2 - fVar16);
		//       if (*(char *)((long)unaff_x19 + 0x224) == '\0') {
		//         *(undefined1 *)((long)unaff_x19 + 0x224) = 1;
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar14 = FUN_0074cf38(0);
		//         pcVar11 = *(code **)(*unaff_x19 + 0x2a8);
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar14 = FUN_0074cf38(0);
		//         pcVar11 = *(code **)(*unaff_x19 + 0x2b8);
		//       }
		//       uVar7 = uVar10;
		//       (*pcVar11)(uVar15,uVar10,uVar14,param_2);
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar9 = FUN_006dae58();
		//       param_2 = uVar7;
		//       if ((uVar9 & 1) != 0) {
		//         (**(code **)(*unaff_x19 + 0x2c8))(uVar15);
		//         param_2 = uVar10;
		//       }
		//       break;
		//     }
		//     if (((*unaff_x24 == 1) &&
		//         (lVar6 = unaff_x19[0x44], iVar4 = FUN_00bada04(&stack0x00000330,0), (int)lVar6 == iVar4)) &&
		//        (iVar4 = FUN_00bada14(&stack0x00000330,0), iVar4 == 3)) {
		//       *(undefined1 *)(unaff_x24 + 2) = 0;
		//       unaff_x24[0] = 0;
		//       unaff_x24[1] = 0;
		//       uVar10 = (ulong)(uint)((float)iVar2 - fVar16);
		//       param_2 = uVar10;
		//       (**(code **)(*unaff_x19 + 0x278))(uVar15);
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar7 = FUN_006dae58();
		//       if ((uVar7 & 1) != 0) {
		//         pcVar11 = *(code **)(*unaff_x19 + 0x288);
		//         goto LAB_006ea79c;
		//       }
		//       break;
		//     }
		//     unaff_w25 = unaff_w25 + 1;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_w8 = *(uint *)(unaff_x20 + 0x18);
		//   }
		//   lVar6 = FUN_006e5658();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar6 + 0x378) != '\0') {
		//     return;
		//   }
		//   FUN_006eb798(unaff_x29 + -200);
		//   uVar7 = FUN_006e7aa8();
		//   uVar10 = param_2;
		//   if ((uVar7 & 1) != 0) {
		//     pvVar8 = memcpy(&stack0x00000290,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar8,&stack0x00000290,&stack0x00000318);
		//     uVar10 = param_2;
		//     if (in_stack_00000318 != '\0') {
		//       if (in_stack_00000324 == '\0') {
		//         uVar7 = (ulong)in_stack_00000320;
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar15 = FUN_0070e29c(lVar6,0);
		//         puVar1 = PTR_DAT_0144ae48;
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = uVar7;
		//         uVar9 = FUN_0074d3ec(in_stack_0000031c,uVar7,uVar15,param_2,0);
		//         if ((uVar9 & 1) == 0) goto LAB_006eabc4;
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar15 = FUN_0070e29c(lVar6,0);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar15,uVar10,in_stack_0000031c,uVar7,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x00000218,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar6,0);
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar6,0);
		//         (**(code **)(*unaff_x19 + 0x2a8))();
		//         param_2 = uVar10;
		//         in_stack_00000328 = in_stack_0000031c;
		//         in_stack_0000032c = in_stack_00000320;
		//       }
		//       uVar7 = (ulong)in_stack_0000032c;
		//       lVar6 = FUN_0070ed34(0);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar15 = FUN_0070e29c(lVar6,0);
		//       puVar1 = PTR_DAT_0144ae48;
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar10 = uVar7;
		//       uVar9 = FUN_0074d3ec(in_stack_00000328,uVar7,uVar15,param_2,0);
		//       if ((uVar9 & 1) != 0) {
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar15 = FUN_0070e29c(lVar6,0);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar15,uVar10,in_stack_00000328,uVar7,0);
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar6,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000001a8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar6,0);
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar6,0);
		//         (**(code **)(*unaff_x19 + 0x2b8))();
		//       }
		//     }
		//   }
		// LAB_006eabc4:
		//   uVar3 = (undefined4)uVar10;
		//   lVar6 = FUN_0070ed34(0);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_0070e7c0(lVar6,0);
		//   if ((iVar4 == 0xb) || (iVar4 == 1)) {
		//     lVar6 = FUN_0070ed34(0);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e7c0(lVar6,0);
		//     puVar1 = PTR_DAT_01438a40;
		//     if (iVar4 == 0xb) {
		//       lVar6 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar6 = *(long *)puVar1;
		//       }
		//       if (*(int *)(*(long *)(lVar6 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar8 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar8,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar6 = FUN_0070ed34(0);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar6,0);
		//       lVar6 = FUN_0070ed34(0);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar6,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar6 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00b9efa4(lVar6,0,0);
		//         if ((uVar10 & 1) != 0) {
		//           lVar6 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar10 = FUN_00b9efa4(lVar6,0,0);
		//           if ((uVar10 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar6,0);
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar6,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar4 == 0) {
		//     pvVar8 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar8,&stack0x00000150,&stack0x00000300);
		//     if ((char)in_stack_00000300 == '\0') {
		//       bVar12 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar13 = FUN_0070e29c(lVar6,0);
		//         in_stack_00000138 = CONCAT44(in_stack_0000030c,uVar3) & 0xffffff00ffffffff;
		//         in_stack_00000130 = CONCAT44(uVar13,CONCAT31((int3)((uint)in_stack_00000300 >> 8),1));
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar6,0);
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar6,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar6 = FUN_0070ed34(0);
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar4 = FUN_0070e520(lVar6,0);
		//         if (1 < iVar4) {
		//           lVar6 = FUN_0070ed34(0);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar6,0);
		//           lVar6 = FUN_0070ed34(0);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar6,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar12 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar12 = true;
		// LAB_006eaf84:
		//   lVar6 = FUN_006e0904();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar5 = FUN_006e7aa8(lVar6);
		//   if (!bVar12 && ((uVar5 ^ 0xffffffff) & 1) == 0) {
		//     lVar6 = FUN_0070ed34(0);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar6,0);
		//     uVar10 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar10 & 1) != 0) {
		//       lVar6 = FUN_0070ed34(0);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar6,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EA75C
	internal void <Authenticate>b__2(SignInStatus code) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass38_0$$<Authenticate>b__2 @ 0x6EA75C
		// // internal void <Authenticate>b__2(SignInStatus code) { }
		//
		// void FUN_006ea75c(void)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   uint uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   void *pvVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long *unaff_x19;
		//   bool bVar9;
		//   long *unaff_x22;
		//   long unaff_x29;
		//   undefined4 uVar10;
		//   undefined8 uVar11;
		//   undefined4 uVar12;
		//   ulong unaff_d9;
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
		//   (**(code **)(*unaff_x19 + 0x288))();
		//   lVar4 = FUN_006e5658();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar4 + 0x378) != '\0') {
		//     return;
		//   }
		//   FUN_006eb798(unaff_x29 + -200);
		//   uVar5 = FUN_006e7aa8();
		//   uVar8 = unaff_d9;
		//   if ((uVar5 & 1) != 0) {
		//     pvVar6 = memcpy(&stack0x00000290,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar6,&stack0x00000290,&stack0x00000318);
		//     uVar8 = unaff_d9;
		//     if (in_stack_00000318 != '\0') {
		//       if (in_stack_00000324 == '\0') {
		//         uVar5 = (ulong)in_stack_00000320;
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = FUN_0070e29c(lVar4,0);
		//         puVar1 = PTR_DAT_0144ae48;
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = uVar5;
		//         uVar7 = FUN_0074d3ec(in_stack_0000031c,uVar5,uVar11,unaff_d9,0);
		//         if ((uVar7 & 1) == 0) goto LAB_006eabc4;
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = FUN_0070e29c(lVar4,0);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar11,uVar8,in_stack_0000031c,uVar5,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x00000218,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x2a8))();
		//         unaff_d9 = uVar8;
		//         in_stack_00000328 = in_stack_0000031c;
		//         in_stack_0000032c = in_stack_00000320;
		//       }
		//       uVar5 = (ulong)in_stack_0000032c;
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar11 = FUN_0070e29c(lVar4,0);
		//       puVar1 = PTR_DAT_0144ae48;
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar8 = uVar5;
		//       uVar7 = FUN_0074d3ec(in_stack_00000328,uVar5,uVar11,unaff_d9,0);
		//       if ((uVar7 & 1) != 0) {
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = FUN_0070e29c(lVar4,0);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar11,uVar8,in_stack_00000328,uVar5,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000001a8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x2b8))();
		//       }
		//     }
		//   }
		// LAB_006eabc4:
		//   uVar12 = (undefined4)uVar8;
		//   lVar4 = FUN_0070ed34(0);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = FUN_0070e7c0(lVar4,0);
		//   if ((iVar2 == 0xb) || (iVar2 == 1)) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = FUN_0070e7c0(lVar4,0);
		//     puVar1 = PTR_DAT_01438a40;
		//     if (iVar2 == 0xb) {
		//       lVar4 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *(long *)puVar1;
		//       }
		//       if (*(int *)(*(long *)(lVar4 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar6 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar6,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar4,0);
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar4,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar4 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00b9efa4(lVar4,0,0);
		//         if ((uVar8 & 1) != 0) {
		//           lVar4 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar8 = FUN_00b9efa4(lVar4,0,0);
		//           if ((uVar8 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar2 == 0) {
		//     pvVar6 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar6,&stack0x00000150,&stack0x00000300);
		//     if ((char)in_stack_00000300 == '\0') {
		//       bVar9 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = FUN_0070e29c(lVar4,0);
		//         in_stack_00000138 = CONCAT44(in_stack_0000030c,uVar12) & 0xffffff00ffffffff;
		//         in_stack_00000130 = CONCAT44(uVar10,CONCAT31((int3)((uint)in_stack_00000300 >> 8),1));
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar2 = FUN_0070e520(lVar4,0);
		//         if (1 < iVar2) {
		//           lVar4 = FUN_0070ed34(0);
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar4,0);
		//           lVar4 = FUN_0070ed34(0);
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar4,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar9 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar9 = true;
		// LAB_006eaf84:
		//   lVar4 = FUN_006e0904();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = FUN_006e7aa8(lVar4);
		//   if (!bVar9 && ((uVar3 ^ 0xffffffff) & 1) == 0) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar4,0);
		//     uVar8 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar8 & 1) != 0) {
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar4,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EA804
	internal void <Authenticate>b__3(SignInStatus silentSignInResultCode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass38_0$$<Authenticate>b__3 @ 0x6EA804
		// // internal void <Authenticate>b__3(SignInStatus silentSignInResultCode) { }
		//
		// void FUN_006ea804(void)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   uint uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   void *pvVar7;
		//   ulong uVar8;
		//   code *in_x9;
		//   long *unaff_x19;
		//   bool bVar9;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   long unaff_x29;
		//   undefined4 uVar10;
		//   undefined8 uVar11;
		//   undefined4 uVar12;
		//   ulong unaff_d9;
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
		//   uVar8 = unaff_d9;
		//   (*in_x9)();
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_006dae58();
		//   if ((uVar4 & 1) != 0) {
		//     (**(code **)(*unaff_x19 + 0x2c8))();
		//     uVar8 = unaff_d9;
		//   }
		//   lVar5 = FUN_006e5658();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar5 + 0x378) != '\0') {
		//     return;
		//   }
		//   FUN_006eb798(unaff_x29 + -200);
		//   uVar6 = FUN_006e7aa8();
		//   uVar4 = uVar8;
		//   if ((uVar6 & 1) != 0) {
		//     pvVar7 = memcpy(&stack0x00000290,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar7,&stack0x00000290,&stack0x00000318);
		//     uVar4 = uVar8;
		//     if (in_stack_00000318 != '\0') {
		//       if (in_stack_00000324 == '\0') {
		//         uVar6 = (ulong)in_stack_00000320;
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = FUN_0070e29c(lVar5,0);
		//         puVar1 = PTR_DAT_0144ae48;
		//         if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = uVar6;
		//         uVar8 = FUN_0074d3ec(in_stack_0000031c,uVar6,uVar11,uVar8,0);
		//         if ((uVar8 & 1) == 0) goto LAB_006eabc4;
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = FUN_0070e29c(lVar5,0);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar11,uVar4,in_stack_0000031c,uVar6,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x00000218,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar5,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         (**(code **)(*unaff_x19 + 0x2a8))();
		//         uVar8 = uVar4;
		//         in_stack_00000328 = in_stack_0000031c;
		//         in_stack_0000032c = in_stack_00000320;
		//       }
		//       uVar6 = (ulong)in_stack_0000032c;
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar11 = FUN_0070e29c(lVar5,0);
		//       puVar1 = PTR_DAT_0144ae48;
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = uVar6;
		//       uVar8 = FUN_0074d3ec(in_stack_00000328,uVar6,uVar11,uVar8,0);
		//       if ((uVar8 & 1) != 0) {
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = FUN_0070e29c(lVar5,0);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0074d2f4(uVar11,uVar4,in_stack_00000328,uVar6,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000001a8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar5,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         (**(code **)(*unaff_x19 + 0x2b8))();
		//       }
		//     }
		//   }
		// LAB_006eabc4:
		//   uVar12 = (undefined4)uVar4;
		//   lVar5 = FUN_0070ed34(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = FUN_0070e7c0(lVar5,0);
		//   if ((iVar2 == 0xb) || (iVar2 == 1)) {
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = FUN_0070e7c0(lVar5,0);
		//     puVar1 = PTR_DAT_01438a40;
		//     if (iVar2 == 0xb) {
		//       lVar5 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar1;
		//       }
		//       if (*(int *)(*(long *)(lVar5 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar7 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar7,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar5,0);
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar5,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar5 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00b9efa4(lVar5,0,0);
		//         if ((uVar8 & 1) != 0) {
		//           lVar5 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar8 = FUN_00b9efa4(lVar5,0,0);
		//           if ((uVar8 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar5,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar2 == 0) {
		//     pvVar7 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar7,&stack0x00000150,&stack0x00000300);
		//     if ((char)in_stack_00000300 == '\0') {
		//       bVar9 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = FUN_0070e29c(lVar5,0);
		//         in_stack_00000138 = CONCAT44(in_stack_0000030c,uVar12) & 0xffffff00ffffffff;
		//         in_stack_00000130 = CONCAT44(uVar10,CONCAT31((int3)((uint)in_stack_00000300 >> 8),1));
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar5,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar2 = FUN_0070e520(lVar5,0);
		//         if (1 < iVar2) {
		//           lVar5 = FUN_0070ed34(0);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar5,0);
		//           lVar5 = FUN_0070ed34(0);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar5,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar9 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar9 = true;
		// LAB_006eaf84:
		//   lVar5 = FUN_006e0904();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = FUN_006e7aa8(lVar5);
		//   if (!bVar9 && ((uVar3 ^ 0xffffffff) & 1) == 0) {
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar5,0);
		//     uVar8 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar8 & 1) != 0) {
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar5,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EAA68
	internal void <Authenticate>b__5(SignInStatus interactiveSignInResultCode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass38_0$$<Authenticate>b__5 @ 0x6EAA68
		// // internal void <Authenticate>b__5(SignInStatus interactiveSignInResultCode) { }
		//
		// void FUN_006eaa68(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   uint uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   void *pvVar6;
		//   long *unaff_x19;
		//   bool bVar7;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x29;
		//   undefined8 uVar8;
		//   long in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000140;
		//   char in_stack_000002e8;
		//   uint7 in_stack_000002e9;
		//   undefined8 in_stack_000002f0;
		//   undefined8 in_stack_000002f8;
		//   char in_stack_00000300;
		//   undefined8 in_stack_00000310;
		//   undefined8 in_stack_00000318;
		//   undefined8 in_stack_00000320;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_0074d3ec(0);
		//   if ((uVar4 & 1) != 0) {
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar8 = FUN_0070e29c(lVar5,0);
		//     if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0074d2f4(uVar8,0);
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar5,0);
		//     unaff_x23[0x1b] = in_stack_00000320;
		//     unaff_x23[0x1a] = in_stack_00000318;
		//     FUN_006ebc0c();
		//     memcpy(&stack0x000001a8,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006eb8d4();
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e3d4(lVar5,0);
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar5,0);
		//     (**(code **)(*unaff_x19 + 0x2b8))();
		//   }
		//   lVar5 = FUN_0070ed34(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = FUN_0070e7c0(lVar5,0);
		//   if ((iVar2 == 0xb) || (iVar2 == 1)) {
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = FUN_0070e7c0(lVar5,0);
		//     puVar1 = PTR_DAT_01438a40;
		//     if (iVar2 == 0xb) {
		//       lVar5 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar1;
		//       }
		//       if (*(int *)(*(long *)(lVar5 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar6 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar6,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar5,0);
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar5,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar5 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = FUN_00b9efa4(lVar5,0,0);
		//         if ((uVar4 & 1) != 0) {
		//           lVar5 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar4 = FUN_00b9efa4(lVar5,0,0);
		//           if ((uVar4 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar5,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar2 == 0) {
		//     pvVar6 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar6,&stack0x00000150,&stack0x00000300);
		//     if (in_stack_00000300 == '\0') {
		//       bVar7 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         unaff_x23[1] = unaff_x23[0x3b];
		//         *unaff_x23 = unaff_x23[0x3a];
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar5,0);
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar5,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar5 = FUN_0070ed34(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar2 = FUN_0070e520(lVar5,0);
		//         if (1 < iVar2) {
		//           lVar5 = FUN_0070ed34(0);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar5,0);
		//           lVar5 = FUN_0070ed34(0);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar5,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar7 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar7 = true;
		// LAB_006eaf84:
		//   lVar5 = FUN_006e0904();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = FUN_006e7aa8(lVar5);
		//   if (!bVar7 && ((uVar3 ^ 0xffffffff) & 1) == 0) {
		//     lVar5 = FUN_0070ed34(0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar5,0);
		//     uVar4 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar4 & 1) != 0) {
		//       lVar5 = FUN_0070ed34(0);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar5,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EAB38
	internal void <Authenticate>b__4() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass38_0$$<Authenticate>b__4 @ 0x6EAB38
		// // internal void <Authenticate>b__4() { }
		//
		// void FUN_006eab38(undefined1 param_1 [16])
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   uint uVar3;
		//   long lVar4;
		//   void *pvVar5;
		//   ulong uVar6;
		//   long *unaff_x19;
		//   bool bVar7;
		//   long *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x29;
		//   long in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000140;
		//   char in_stack_000002e8;
		//   uint7 in_stack_000002e9;
		//   undefined8 in_stack_000002f0;
		//   undefined8 in_stack_000002f8;
		//   char in_stack_00000300;
		//   undefined8 in_stack_00000310;
		//
		//   unaff_x23[0x1b] = param_1._8_8_;
		//   unaff_x23[0x1a] = param_1._0_8_;
		//   FUN_006ebc0c();
		//   memcpy(&stack0x000001a8,(void *)(unaff_x29 + -200),0x58);
		//   FUN_006eb8d4();
		//   lVar4 = FUN_0070ed34(0);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e3d4(lVar4,0);
		//   lVar4 = FUN_0070ed34(0);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar4,0);
		//   (**(code **)(*unaff_x19 + 0x2b8))();
		//   lVar4 = FUN_0070ed34(0);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = FUN_0070e7c0(lVar4,0);
		//   if ((iVar2 == 0xb) || (iVar2 == 1)) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = FUN_0070e7c0(lVar4,0);
		//     puVar1 = PTR_DAT_01438a40;
		//     if (iVar2 == 0xb) {
		//       lVar4 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *(long *)puVar1;
		//       }
		//       if (*(int *)(*(long *)(lVar4 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar5 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar5,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar4,0);
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar4,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar4 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_00b9efa4(lVar4,0,0);
		//         if ((uVar6 & 1) != 0) {
		//           lVar4 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar6 = FUN_00b9efa4(lVar4,0,0);
		//           if ((uVar6 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar2 == 0) {
		//     pvVar5 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar5,&stack0x00000150,&stack0x00000300);
		//     if (in_stack_00000300 == '\0') {
		//       bVar7 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         unaff_x23[1] = unaff_x23[0x3b];
		//         *unaff_x23 = unaff_x23[0x3a];
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar2 = FUN_0070e520(lVar4,0);
		//         if (1 < iVar2) {
		//           lVar4 = FUN_0070ed34(0);
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar4,0);
		//           lVar4 = FUN_0070ed34(0);
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar4,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar7 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar7 = true;
		// LAB_006eaf84:
		//   lVar4 = FUN_006e0904();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = FUN_006e7aa8(lVar4);
		//   if (!bVar7 && ((uVar3 ^ 0xffffffff) & 1) == 0) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar4,0);
		//     uVar6 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar6 & 1) != 0) {
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar4,0);
		//     }
		//   }
		//   return;
		// }
	}
}
