// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4072 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c__DisplayClass16_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.<>c__DisplayClass16_0
{
	// Fields
	public Action<Invitation[]> callback; // 0x10

	// Methods

	// RVA: 0xA0C804
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass16_0$$.ctor @ 0xA0C804
		// // public void .ctor() { }
		//
		// void FUN_00a0c804(ulong param_1)
		//
		// {
		//   int iVar1;
		//   byte bVar2;
		//   undefined1 uVar3;
		//   undefined2 uVar4;
		//   undefined2 uVar5;
		//   undefined *puVar6;
		//   ushort uVar7;
		//   int iVar8;
		//   uint uVar9;
		//   undefined8 uVar10;
		//   long *plVar11;
		//   ulong uVar12;
		//   undefined4 uVar13;
		//   long lVar14;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   uint uVar15;
		//   long unaff_x24;
		//   int unaff_w25;
		//   ushort *unaff_x26;
		//   int iVar16;
		//   int unaff_w28;
		//   long lVar17;
		//   int iStack0000000000000020;
		//   int iStack0000000000000024;
		//   char cStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		//   do {
		//     if ((param_1 & 1) == 0) goto LAB_00a0c884;
		//     iVar8 = iStack000000000000003c + 1;
		//     *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *unaff_x26;
		//     iStack000000000000003c = iStack000000000000003c + 2;
		//     *(undefined2 *)(unaff_x24 + (long)iVar8 * 2) = *(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2);
		// LAB_00a0c930:
		//     unaff_w25 = unaff_w28 + 1;
		//     if (unaff_w20 <= unaff_w25) {
		//       uVar12 = FUN_00891298(&stack0x00000040,0);
		//       if ((uVar12 & 1) != 0) {
		//         FUN_008914d4(&stack0x00000040,0);
		//       }
		//       thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//       return;
		//     }
		//     cStack0000000000000038 = '\0';
		//     unaff_x26 = (ushort *)(unaff_x21 + (long)unaff_w25 * 2);
		//     uVar7 = *unaff_x26;
		//     if (uVar7 == 0x25) {
		//       iVar8 = unaff_w28 + 3;
		//       if (iVar8 < unaff_w20) {
		//         uVar4 = *(undefined2 *)(unaff_x21 + (long)(unaff_w28 + 2) * 2);
		//         uVar5 = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = FUN_00d4cb88(uVar4,uVar5,0);
		//         if ((((uVar9 & 0xffff) != 0x25) && ((uVar9 & 0xffff) != 0xffff)) &&
		//            (uVar12 = FUN_00a0bfa0(uVar9,iStack0000000000000020), (uVar12 & 1) == 0)) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar12 = FUN_00d5046c(uVar9,0);
		//           if ((uVar12 & 1) == 0) {
		//             if ((uVar9 & 0xffff) < 0x80) {
		//               lVar14 = (long)iStack000000000000003c;
		//               iStack000000000000003c = iStack000000000000003c + 1;
		//               *(short *)(unaff_x24 + lVar14 * 2) = (short)uVar9;
		//               unaff_w28 = iVar8;
		//             }
		//             else {
		//               if ((unaff_x23 == 0) &&
		//                  (unaff_x23 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - unaff_w25),
		//                  unaff_x23 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c();
		//               }
		//               if (*(int *)(unaff_x23 + 0x18) == 0) {
		//                 uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar10,0,0);
		//               }
		//               *(char *)(unaff_x23 + 0x20) = (char)uVar9;
		//               if (unaff_w28 + 4 < unaff_w20) {
		//                 iVar16 = unaff_w25;
		//                 uVar15 = 1;
		//                 while ((uVar9 = uVar15, iVar8 = iVar16,
		//                        *(short *)(unaff_x21 + (long)(iVar16 + 3) * 2) == 0x25 &&
		//                        (iVar16 + 5 < unaff_w20))) {
		//                   uVar4 = *(undefined2 *)(unaff_x21 + (long)(iVar16 + 5) * 2);
		//                   uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar16 + 4) * 2);
		//                   if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar7 = FUN_00d4cb88(uVar5,uVar4,0);
		//                   if ((uVar7 == 0xffff) || (uVar7 < 0x80)) break;
		//                   uVar9 = uVar15 + 1;
		//                   if (*(uint *)(unaff_x23 + 0x18) <= uVar15) {
		//                     uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar10,0,0);
		//                   }
		//                   iVar8 = iVar16 + 3;
		//                   iVar1 = iVar16 + 6;
		//                   *(char *)(unaff_x23 + (int)uVar15 + 0x20) = (char)uVar7;
		//                   iVar16 = iVar8;
		//                   uVar15 = uVar9;
		//                   if (unaff_w20 <= iVar1) break;
		//                 }
		//               }
		//               else {
		//                 uVar9 = 1;
		//                 iVar8 = unaff_w25;
		//               }
		//               plVar11 = (long *)FUN_00c4f1f8(0);
		//               if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c();
		//               }
		//               plVar11 = (long *)(**(code **)(*plVar11 + 0x1a8))
		//                                           (plVar11,*(undefined8 *)(*plVar11 + 0x1b0));
		//               puVar6 = PTR_DAT_01449cd8;
		//               if (plVar11 != (long *)0x0) {
		//                 lVar14 = *plVar11;
		//                 bVar2 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//                 if ((*(byte *)(lVar14 + 0x120) < bVar2) ||
		//                    (*(long *)(*(long *)(lVar14 + 200) + (ulong)bVar2 * 8 + -8) !=
		//                     *(long *)PTR_DAT_01430588)) {
		//                   FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar14 + 0x40));
		//                   uVar10 = FUN_0051f818(in_stack_00000048);
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051e99c(uVar10,0,0);
		//                 }
		//               }
		//               uVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//               FUN_00c4d2a0(uVar10,*(undefined8 *)puVar6,0);
		//               if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               FUN_00c4fc10(plVar11,uVar10,0);
		//               uVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//               FUN_00be859c(uVar10,*(undefined8 *)puVar6,0);
		//               if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               unaff_w28 = iVar8 + 2;
		//               FUN_00c4fd04(plVar11,uVar10,0);
		//               uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,
		//                                     *(undefined4 *)(unaff_x23 + 0x18));
		//               if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               iVar8 = (**(code **)(*plVar11 + 0x2a8))
		//                                 (plVar11,unaff_x23,0,uVar9,uVar10,0,
		//                                  *(undefined8 *)(*plVar11 + 0x2b0));
		//               if (iVar8 == 0) {
		//                 for (; unaff_w25 <= unaff_w28; unaff_w25 = unaff_w25 + 1) {
		//                   lVar14 = (long)iStack000000000000003c;
		//                   iStack000000000000003c = iStack000000000000003c + 1;
		//                   *(undefined2 *)(unaff_x24 + lVar14 * 2) =
		//                        *(undefined2 *)(unaff_x21 + (long)unaff_w25 * 2);
		//                 }
		//               }
		//               else {
		//                 if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_00d504f4(unaff_x24,unaff_x22,(long)&stack0x00000038 + 4,uVar10,iVar8,unaff_x23,
		//                              uVar9,iStack0000000000000020 == 0x20);
		//               }
		//             }
		//             goto LAB_00a0c930;
		//           }
		//         }
		//         *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *unaff_x26;
		//         iVar16 = iStack000000000000003c + 2;
		//         *(undefined2 *)(unaff_x24 + (long)(iStack000000000000003c + 1) * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)(unaff_w28 + 2) * 2);
		//         iStack000000000000003c = iStack000000000000003c + 3;
		//         *(undefined2 *)(unaff_x24 + (long)iVar16 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2)
		//         ;
		//         unaff_w28 = iVar8;
		//       }
		//       else {
		// LAB_00a0c918:
		//         lVar14 = (long)iStack000000000000003c;
		//         iStack000000000000003c = iStack000000000000003c + 1;
		//         *(ushort *)(unaff_x24 + lVar14 * 2) = *unaff_x26;
		//         unaff_w28 = unaff_w25;
		//       }
		//       goto LAB_00a0c930;
		//     }
		//     if (uVar7 < 0x80) goto LAB_00a0c918;
		//     if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar9 = (uint)uVar7;
		//     uVar12 = FUN_00a4a974(uVar7,0);
		//     if (((uVar12 & 1) == 0) || (unaff_w28 = unaff_w28 + 2, unaff_w20 <= unaff_w28)) {
		//       uVar15 = (uint)uVar7;
		//       if (((uVar9 - 0xa0 >> 5 & 0x7ff) < 0x6bb) || ((uVar9 + 0x700 & 0xffff) < 0x4d0)) {
		// LAB_00a0c8e8:
		//         if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar12 = FUN_00d4d8f0(uVar15,0);
		//         unaff_w28 = unaff_w25;
		//         if ((uVar12 & 1) == 0) goto LAB_00a0c918;
		//       }
		//       else {
		//         if ((iStack0000000000000020 != 0x20) || ((uVar15 + 0x210 & 0xffff) < 0x200)) {
		//           if (0x1ff < (uVar15 + 0x210 & 0xffff)) goto LAB_00a0c884;
		//           goto LAB_00a0c8e8;
		//         }
		//         if ((uVar15 + 0x2000 >> 8 & 0xff) < 0x19) goto LAB_00a0c8e8;
		// LAB_00a0c884:
		//         if (iStack0000000000000024 < 0xc) {
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar8 = (int)*(undefined8 *)(unaff_x22 + 0x18);
		//           if (0x7fffffa5 < iVar8) {
		//             uVar10 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar10,0,*(undefined8 *)PTR_DAT_01431920);
		//           }
		//           unaff_x22 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar8 + 0x5a);
		//           lVar14 = unaff_x22;
		//           if (unaff_x22 != 0) {
		//             if (*(int *)(unaff_x22 + 0x18) == 0) {
		//               lVar14 = 0;
		//             }
		//             else {
		//               lVar14 = unaff_x22 + 0x20;
		//             }
		//           }
		//           iStack0000000000000024 = iStack0000000000000024 + 0x5a;
		//           FUN_009f2554(lVar14,unaff_x24,iStack000000000000003c << 1,0);
		//           uVar12 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar12 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           in_stack_00000040 = FUN_008914ac(unaff_x22,3,0);
		//           uVar10 = FUN_00891380(&stack0x00000040,0);
		//           unaff_x24 = FUN_0093f290(uVar10,0);
		//         }
		//         lVar14 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//         if ((lVar14 == 0) || (*(int *)(lVar14 + 0x18) == 0)) {
		//           lVar17 = 0;
		//         }
		//         else {
		//           lVar17 = lVar14 + 0x20;
		//         }
		//         plVar11 = (long *)FUN_00c4f1f8(0);
		//         uVar13 = 1;
		//         if (cStack0000000000000038 != '\0') {
		//           uVar13 = 2;
		//         }
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar9 = (**(code **)(*plVar11 + 600))
		//                           (plVar11,unaff_x26,uVar13,lVar17,4,*(undefined8 *)(*plVar11 + 0x260));
		//         iStack0000000000000024 = uVar9 * -3 + iStack0000000000000024;
		//         unaff_w28 = unaff_w25;
		//         if (0 < (int)uVar9) {
		//           uVar12 = 0;
		//           do {
		//             if (lVar14 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar14 + 0x18) <= uVar12) {
		//               uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar10,0,0);
		//             }
		//             uVar3 = *(undefined1 *)(lVar14 + 0x20 + uVar12);
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d500c8(uVar3,unaff_x22,(long)&stack0x00000038 + 4,0);
		//             uVar12 = uVar12 + 1;
		//           } while (uVar9 != uVar12);
		//         }
		//       }
		//       goto LAB_00a0c930;
		//     }
		//     param_1 = FUN_00a0bac8(uVar9,*(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2),&stack0x00000038,
		//                            iStack0000000000000020 == 0x20);
		//   } while( true );
		// }
	}

	// RVA: 0xA0C80C
	internal void <GetAllInvitations>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass16_0$$<GetAllInvitations>b__0 @ 0xA0C80C
		// // internal void <GetAllInvitations>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_00a0c80c(long param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   byte bVar3;
		//   undefined1 uVar4;
		//   undefined2 uVar5;
		//   undefined2 uVar6;
		//   undefined *puVar7;
		//   ushort uVar8;
		//   int iVar9;
		//   uint uVar10;
		//   undefined8 uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   undefined4 uVar14;
		//   long lVar15;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   uint uVar16;
		//   long unaff_x24;
		//   ushort *unaff_x26;
		//   int iVar17;
		//   int unaff_w28;
		//   long lVar18;
		//   int iStack0000000000000020;
		//   int iStack0000000000000024;
		//   char in_stack_00000038;
		//   int iStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		//   do {
		//     *(ushort *)(unaff_x24 + param_1 * 2) = *unaff_x26;
		//     iStack000000000000003c = (int)param_1 + 2;
		//     *(undefined2 *)(unaff_x24 + (long)((int)param_1 + 1) * 2) =
		//          *(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2);
		// LAB_00a0c930:
		//     while( true ) {
		//       iVar2 = unaff_w28 + 1;
		//       if (unaff_w20 <= iVar2) {
		//         uVar13 = FUN_00891298(&stack0x00000040,0);
		//         if ((uVar13 & 1) != 0) {
		//           FUN_008914d4(&stack0x00000040,0);
		//         }
		//         thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//         return;
		//       }
		//       in_stack_00000038 = '\0';
		//       unaff_x26 = (ushort *)(unaff_x21 + (long)iVar2 * 2);
		//       uVar8 = *unaff_x26;
		//       if (uVar8 != 0x25) break;
		//       iVar9 = unaff_w28 + 3;
		//       if (unaff_w20 <= iVar9) goto LAB_00a0c918;
		//       uVar5 = *(undefined2 *)(unaff_x21 + (long)(unaff_w28 + 2) * 2);
		//       uVar6 = *(undefined2 *)(unaff_x21 + (long)iVar9 * 2);
		//       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar10 = FUN_00d4cb88(uVar5,uVar6,0);
		//       if ((((uVar10 & 0xffff) == 0x25) || ((uVar10 & 0xffff) == 0xffff)) ||
		//          (uVar13 = FUN_00a0bfa0(uVar10,iStack0000000000000020), (uVar13 & 1) != 0)) {
		// LAB_00a0c750:
		//         *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *unaff_x26;
		//         iVar2 = iStack000000000000003c + 2;
		//         *(undefined2 *)(unaff_x24 + (long)(iStack000000000000003c + 1) * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)(unaff_w28 + 2) * 2);
		//         iStack000000000000003c = iStack000000000000003c + 3;
		//         *(undefined2 *)(unaff_x24 + (long)iVar2 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar9 * 2);
		//         unaff_w28 = iVar9;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar13 = FUN_00d5046c(uVar10,0);
		//         if ((uVar13 & 1) != 0) goto LAB_00a0c750;
		//         if ((uVar10 & 0xffff) < 0x80) {
		//           lVar15 = (long)iStack000000000000003c;
		//           iStack000000000000003c = iStack000000000000003c + 1;
		//           *(short *)(unaff_x24 + lVar15 * 2) = (short)uVar10;
		//           unaff_w28 = iVar9;
		//         }
		//         else {
		//           if ((unaff_x23 == 0) &&
		//              (unaff_x23 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - iVar2),
		//              unaff_x23 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           if (*(int *)(unaff_x23 + 0x18) == 0) {
		//             uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar11,0,0);
		//           }
		//           *(char *)(unaff_x23 + 0x20) = (char)uVar10;
		//           if (unaff_w28 + 4 < unaff_w20) {
		//             iVar17 = iVar2;
		//             uVar16 = 1;
		//             while ((uVar10 = uVar16, iVar9 = iVar17,
		//                    *(short *)(unaff_x21 + (long)(iVar17 + 3) * 2) == 0x25 &&
		//                    (iVar17 + 5 < unaff_w20))) {
		//               uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar17 + 5) * 2);
		//               uVar6 = *(undefined2 *)(unaff_x21 + (long)(iVar17 + 4) * 2);
		//               if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar8 = FUN_00d4cb88(uVar6,uVar5,0);
		//               if ((uVar8 == 0xffff) || (uVar8 < 0x80)) break;
		//               uVar10 = uVar16 + 1;
		//               if (*(uint *)(unaff_x23 + 0x18) <= uVar16) {
		//                 uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               iVar9 = iVar17 + 3;
		//               iVar1 = iVar17 + 6;
		//               *(char *)(unaff_x23 + (int)uVar16 + 0x20) = (char)uVar8;
		//               iVar17 = iVar9;
		//               uVar16 = uVar10;
		//               if (unaff_w20 <= iVar1) break;
		//             }
		//           }
		//           else {
		//             uVar10 = 1;
		//             iVar9 = iVar2;
		//           }
		//           plVar12 = (long *)FUN_00c4f1f8(0);
		//           if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           plVar12 = (long *)(**(code **)(*plVar12 + 0x1a8))
		//                                       (plVar12,*(undefined8 *)(*plVar12 + 0x1b0));
		//           puVar7 = PTR_DAT_01449cd8;
		//           if (plVar12 != (long *)0x0) {
		//             lVar15 = *plVar12;
		//             bVar3 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//             if ((*(byte *)(lVar15 + 0x120) < bVar3) ||
		//                (*(long *)(*(long *)(lVar15 + 200) + (ulong)bVar3 * 8 + -8) !=
		//                 *(long *)PTR_DAT_01430588)) {
		//               FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar15 + 0x40));
		//               uVar11 = FUN_0051f818(in_stack_00000048);
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//           }
		//           uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//           FUN_00c4d2a0(uVar11,*(undefined8 *)puVar7,0);
		//           if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00c4fc10(plVar12,uVar11,0);
		//           uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//           FUN_00be859c(uVar11,*(undefined8 *)puVar7,0);
		//           if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w28 = iVar9 + 2;
		//           FUN_00c4fd04(plVar12,uVar11,0);
		//           uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,*(undefined4 *)(unaff_x23 + 0x18));
		//           if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar9 = (**(code **)(*plVar12 + 0x2a8))
		//                             (plVar12,unaff_x23,0,uVar10,uVar11,0,*(undefined8 *)(*plVar12 + 0x2b0));
		//           if (iVar9 == 0) {
		//             for (; iVar2 <= unaff_w28; iVar2 = iVar2 + 1) {
		//               lVar15 = (long)iStack000000000000003c;
		//               iStack000000000000003c = iStack000000000000003c + 1;
		//               *(undefined2 *)(unaff_x24 + lVar15 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar2 * 2)
		//               ;
		//             }
		//           }
		//           else {
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d504f4(unaff_x24,unaff_x22,&stack0x0000003c,uVar11,iVar9,unaff_x23,uVar10,
		//                          iStack0000000000000020 == 0x20);
		//           }
		//         }
		//       }
		//     }
		//     if (uVar8 < 0x80) {
		// LAB_00a0c918:
		//       lVar15 = (long)iStack000000000000003c;
		//       iStack000000000000003c = iStack000000000000003c + 1;
		//       *(ushort *)(unaff_x24 + lVar15 * 2) = *unaff_x26;
		//       unaff_w28 = iVar2;
		//       goto LAB_00a0c930;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar10 = (uint)uVar8;
		//     uVar13 = FUN_00a4a974(uVar8,0);
		//     if (((uVar13 & 1) == 0) || (unaff_w28 = unaff_w28 + 2, unaff_w20 <= unaff_w28)) {
		//       uVar16 = (uint)uVar8;
		//       if ((0x6ba < (uVar10 - 0xa0 >> 5 & 0x7ff)) && (0x4cf < (uVar10 + 0x700 & 0xffff))) {
		//         if ((iStack0000000000000020 == 0x20) && (0x1ff < (uVar16 + 0x210 & 0xffff))) {
		//           if ((uVar16 + 0x2000 >> 8 & 0xff) < 0x19) goto LAB_00a0c8e8;
		//         }
		//         else if ((uVar16 + 0x210 & 0xffff) < 0x200) goto LAB_00a0c8e8;
		// LAB_00a0c884:
		//         if (iStack0000000000000024 < 0xc) {
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar9 = (int)*(undefined8 *)(unaff_x22 + 0x18);
		//           if (0x7fffffa5 < iVar9) {
		//             uVar11 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar11,0,*(undefined8 *)PTR_DAT_01431920);
		//           }
		//           unaff_x22 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar9 + 0x5a);
		//           lVar15 = unaff_x22;
		//           if (unaff_x22 != 0) {
		//             if (*(int *)(unaff_x22 + 0x18) == 0) {
		//               lVar15 = 0;
		//             }
		//             else {
		//               lVar15 = unaff_x22 + 0x20;
		//             }
		//           }
		//           iStack0000000000000024 = iStack0000000000000024 + 0x5a;
		//           FUN_009f2554(lVar15,unaff_x24,iStack000000000000003c << 1,0);
		//           uVar13 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar13 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           in_stack_00000040 = FUN_008914ac(unaff_x22,3,0);
		//           uVar11 = FUN_00891380(&stack0x00000040,0);
		//           unaff_x24 = FUN_0093f290(uVar11,0);
		//         }
		//         lVar15 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//         if ((lVar15 == 0) || (*(int *)(lVar15 + 0x18) == 0)) {
		//           lVar18 = 0;
		//         }
		//         else {
		//           lVar18 = lVar15 + 0x20;
		//         }
		//         plVar12 = (long *)FUN_00c4f1f8(0);
		//         uVar14 = 1;
		//         if (in_stack_00000038 != '\0') {
		//           uVar14 = 2;
		//         }
		//         if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = (**(code **)(*plVar12 + 600))
		//                            (plVar12,unaff_x26,uVar14,lVar18,4,*(undefined8 *)(*plVar12 + 0x260));
		//         iStack0000000000000024 = uVar10 * -3 + iStack0000000000000024;
		//         unaff_w28 = iVar2;
		//         if (0 < (int)uVar10) {
		//           uVar13 = 0;
		//           do {
		//             if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar15 + 0x18) <= uVar13) {
		//               uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             uVar4 = *(undefined1 *)(lVar15 + 0x20 + uVar13);
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d500c8(uVar4,unaff_x22,&stack0x0000003c,0);
		//             uVar13 = uVar13 + 1;
		//           } while (uVar10 != uVar13);
		//         }
		//         goto LAB_00a0c930;
		//       }
		// LAB_00a0c8e8:
		//       if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar13 = FUN_00d4d8f0(uVar16,0);
		//       unaff_w28 = iVar2;
		//       if ((uVar13 & 1) != 0) goto LAB_00a0c930;
		//       goto LAB_00a0c918;
		//     }
		//     uVar13 = FUN_00a0bac8(uVar10,*(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2),&stack0x00000038,
		//                           iStack0000000000000020 == 0x20);
		//     if ((uVar13 & 1) == 0) goto LAB_00a0c884;
		//     param_1 = (long)iStack000000000000003c;
		//   } while( true );
		// }
	}

	// RVA: 0xA0CC50
	internal void <GetAllInvitations>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass16_0$$<GetAllInvitations>b__1 @ 0xA0CC50
		// // internal void <GetAllInvitations>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a0cc50(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x218));
		//   *(undefined1 *)(unaff_x22 + 0xebd) = 1;
		//   if (unaff_x20 == 0) {
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//     puVar2 = (undefined8 *)PTR_DAT_01447a88;
		//   }
		//   else if (unaff_x19 == 0) {
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//     puVar2 = (undefined8 *)PTR_DAT_01420a18;
		//   }
		//   else {
		//     if (unaff_x21 != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0144bfb0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144bfb0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00a0cd28();
		//       return;
		//     }
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//     puVar2 = (undefined8 *)PTR_DAT_0143fe30;
		//   }
		//   FUN_009dcac8(uVar1,*puVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0144ee90);
		// }
	}
}
