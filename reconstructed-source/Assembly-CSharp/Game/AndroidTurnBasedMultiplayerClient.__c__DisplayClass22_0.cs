// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4120 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass22_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass22_0
{
	// Fields
	public Action<bool> callback; // 0x10
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x18
	public TurnBasedMatch match; // 0x20
	public Action<AndroidJavaObject> <>9__1; // 0x28
	public Action<AndroidJavaObject> <>9__2; // 0x30

	// Methods

	// RVA: 0xA1A554
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass22_0$$.ctor @ 0xA1A554
		// // public void .ctor() { }
		//
		// void FUN_00a1a554(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}

	// RVA: 0xA1E204
	internal void <Leave>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass22_0$$<Leave>b__0 @ 0xA1E204
		// // internal void <Leave>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1e204(long param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   byte bVar7;
		//   undefined1 uVar8;
		//   char cVar9;
		//   char cVar10;
		//   undefined2 uVar11;
		//   short sVar12;
		//   short sVar13;
		//   uint uVar14;
		//   int iVar15;
		//   int iVar16;
		//   int iVar17;
		//   int iVar18;
		//   undefined4 uVar19;
		//   uint uVar20;
		//   undefined8 uVar21;
		//   ulong uVar22;
		//   long lVar23;
		//   long lVar24;
		//   int iVar25;
		//   byte *pbVar26;
		//   byte unaff_w19;
		//   byte unaff_w20;
		//   long lVar27;
		//   byte *unaff_x21;
		//   int unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   int iVar28;
		//   long lVar29;
		//   int unaff_w27;
		//   int unaff_w28;
		//   long unaff_x29;
		//   undefined1 *in_stack_00000008;
		//   undefined1 *in_stack_00000010;
		//   ulong in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   byte *in_stack_00000028;
		//   int iStack0000000000000030;
		//   int iStack0000000000000034;
		//   int iStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 uStack0000000000000040;
		//   int iStack0000000000000044;
		//   int iStack0000000000000048;
		//   int iStack000000000000004c;
		//   long in_stack_00000050;
		//   uint uStack0000000000000058;
		//   int iStack000000000000005c;
		//   uint uStack0000000000000060;
		//   int iStack0000000000000064;
		//   byte *in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   uint uStack0000000000000078;
		//   undefined4 uStack000000000000007c;
		//   int iStack0000000000000080;
		//   int iStack0000000000000084;
		//   int iStack0000000000000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		// code_r0x00a1e204:
		//   bVar7 = FUN_00a1bb50(param_1,uStack0000000000000078);
		//   *(byte **)(unaff_x29 + -0x78) = unaff_x21;
		//   unaff_x21[1] = bVar7;
		//   if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//     uVar8 = FUN_00a1bc08(unaff_x25,uStack0000000000000078,in_stack_00000070._4_4_);
		//     *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//   }
		//   if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//     uVar14 = *(uint *)(unaff_x29 + -0x84);
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//     uVar14 = *(uint *)(unaff_x29 + -0x84);
		//     *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//     if (3 < uVar14) {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       if (0x3040 < (uStack0000000000000078 & 0xffff)) {
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar6 = true;
		//           goto LAB_00a1e748;
		//         }
		//         uVar20 = uStack0000000000000078 >> 8 & 0xff;
		//         if (uVar20 < 0x33) {
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar6 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar20 < 0x31) {
		//               bVar6 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar6 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar6 = !bVar6;
		//           goto LAB_00a1e748;
		//         }
		//       }
		//     }
		//   }
		//   bVar6 = false;
		// LAB_00a1e748:
		//   if (1 < unaff_w20) {
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//   }
		//   iVar15 = 1;
		// LAB_00a1e270:
		//   if (iStack0000000000000064 == 0) {
		//     lVar27 = FUN_00a1be8c(unaff_x25,unaff_x24,unaff_w28,*(undefined4 *)(unaff_x29 + -0x68));
		//   }
		//   else {
		//     lVar27 = 0;
		//   }
		//   iVar17 = unaff_w23;
		//   if (in_stack_00000068 == (byte *)0x0) {
		//     if (lVar27 == 0) {
		//       in_stack_00000068 = *(byte **)(in_stack_00000050 + 0x20);
		//       *in_stack_00000068 = unaff_w19;
		//       bVar7 = FUN_00a1bb50(unaff_x25,uStack0000000000000060);
		//       in_stack_00000068[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar14)) {
		//         bVar7 = FUN_00a1bc08(unaff_x25,uStack0000000000000060,iStack0000000000000064);
		//         in_stack_00000068[2] = bVar7;
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       if (uVar14 < 3) {
		// LAB_00a1e978:
		//         bVar5 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         bVar7 = FUN_00a19bf4(uStack0000000000000060);
		//         in_stack_00000068[3] = bVar7;
		//         if (uVar14 < 4) goto LAB_00a1e978;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000060 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//         if ((uStack0000000000000060 + 0x9a & 0xffff) < 0x38) {
		//           bVar5 = true;
		//         }
		//         else {
		//           uVar20 = uStack0000000000000060 >> 8 & 0xff;
		//           if (0x32 < uVar20) goto LAB_00a1e978;
		//           if ((uStack0000000000000060 & 0xffff) < 0x309d) {
		//             bVar5 = 0x3098 < (uStack0000000000000060 & 0xffff);
		//           }
		//           else {
		//             if (uVar20 < 0x31) {
		//               bVar5 = (uStack0000000000000060 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e97c;
		//             }
		//             bVar5 = 0x2e < (uStack0000000000000060 - 0x32d0 & 0xffff);
		//           }
		//           bVar5 = !bVar5;
		//         }
		//       }
		// LAB_00a1e97c:
		//       if (1 < unaff_w19) {
		//         uStack0000000000000058 = uStack0000000000000060;
		//       }
		//       goto LAB_00a1e2ac;
		//     }
		//     if (*(long *)(lVar27 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar29 = *(long *)(lVar27 + 0x28);
		//     iVar16 = unaff_w28 + *(int *)(*(long *)(lVar27 + 0x18) + 0x18);
		//     if (lVar29 == 0) {
		//       if (*(long *)(unaff_x29 + -0x60) == 0) {
		//         if (*(long *)(lVar27 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar29 = *(long *)(lVar27 + 0x20);
		//         iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//         iStack000000000000004c = unaff_w28 + *(int *)(*(long *)(lVar27 + 0x18) + 0x18);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         iVar18 = FUN_00bd47c8(lVar29,0);
		//         iVar15 = *(int *)(unaff_x29 + -0x84);
		//         lVar27 = *(long *)(unaff_x29 + -0x58);
		//         iStack0000000000000048 = iStack000000000000005c;
		//         uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//         iVar16 = 0;
		//         *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//         lVar23 = *(long *)(unaff_x29 + -0x80);
		//         iStack000000000000005c = 0;
		//         lVar24 = unaff_x24;
		//         goto LAB_00a1eb94;
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       uVar14 = *(uint *)(unaff_x29 + -0x84);
		//       bVar5 = false;
		//       in_stack_00000068 = (byte *)0x0;
		//       unaff_x25 = in_stack_00000090;
		//     }
		//     else {
		//       uVar14 = 0;
		//       in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//       while( true ) {
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar29 + 0x18) <= (int)uVar14) break;
		//         lVar29 = *(long *)(lVar27 + 0x28);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar24 = (long)(int)uVar14;
		//         if (*(uint *)(lVar29 + 0x18) <= uVar14) {
		//           uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar21,0,0);
		//         }
		//         uVar14 = uVar14 + 1;
		//         in_stack_00000028[lVar24] = *(byte *)(lVar29 + lVar24 + 0x20);
		//         lVar29 = *(long *)(lVar27 + 0x28);
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       uVar14 = *(uint *)(unaff_x29 + -0x84);
		//       bVar5 = false;
		//       uStack0000000000000058 = 0xffffffff;
		//       unaff_x25 = in_stack_00000090;
		//       in_stack_00000068 = in_stack_00000028;
		//     }
		//   }
		//   else {
		//     lVar27 = *(long *)(unaff_x29 + -0x58);
		//     bVar5 = false;
		// LAB_00a1e2ac:
		//     iVar16 = unaff_w28 + 1;
		//   }
		//   unaff_w27 = iVar15 + unaff_w27;
		//   if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//     iVar15 = unaff_w27 - unaff_w23;
		//     while (iVar15 < 0 != SBORROW4(unaff_w27,unaff_w23)) {
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar27,unaff_w27,0);
		//       cVar10 = FUN_00a1ba98(unaff_x25,uVar11);
		//       if (cVar10 != '\x01') break;
		//       cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//       if (cVar10 == '\0') {
		//         cVar10 = '\x02';
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar27,unaff_w27,0);
		//       cVar9 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//       unaff_w27 = unaff_w27 + 1;
		//       *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//       iVar15 = unaff_w27 - unaff_w23;
		//     }
		//     if (iVar16 < *(int *)(unaff_x29 + -0x68)) {
		//       do {
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//         cVar10 = FUN_00a1ba98(unaff_x25,uVar11);
		//         if (cVar10 != '\x01') break;
		//         bVar7 = in_stack_00000068[2];
		//         if (bVar7 == 0) {
		//           bVar7 = 2;
		//           in_stack_00000068[2] = 2;
		//         }
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//         cVar10 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//         iVar15 = *(int *)(unaff_x29 + -0x68);
		//         in_stack_00000068[2] = cVar10 + bVar7;
		//         lVar27 = *(long *)(unaff_x29 + -0x58);
		//         iVar16 = iVar16 + 1;
		//       } while (iVar16 < iVar15);
		//     }
		//   }
		//   pbVar26 = *(byte **)(unaff_x29 + -0x78);
		//   iVar18 = *(int *)(unaff_x29 + -0x68);
		//   if ((uint)*pbVar26 - (uint)*in_stack_00000068 != 0) {
		//     return (uint)*pbVar26 - (uint)*in_stack_00000068;
		//   }
		//   if ((uint)pbVar26[1] - (uint)in_stack_00000068[1] != 0) {
		//     return (uint)pbVar26[1] - (uint)in_stack_00000068[1];
		//   }
		//   lVar23 = *(long *)(unaff_x29 + -0x80);
		//   iVar15 = 1;
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar29 = unaff_x24;
		//   if (uVar14 == 1) goto LAB_00a1eb94;
		//   unaff_w28 = iVar16;
		//   if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) &&
		//      ((uint)pbVar26[2] - (uint)in_stack_00000068[2] != 0)) {
		//     iVar18 = *(int *)(unaff_x29 + -0x68);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) == 0) {
		//       iVar15 = 1;
		//       if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//         iVar15 = 2;
		//       }
		//       lVar23 = *(long *)(unaff_x29 + -0x80);
		//       in_stack_00000020._4_4_ = (uint)pbVar26[2] - (uint)in_stack_00000068[2];
		// LAB_00a1ec28:
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       lVar29 = unaff_x24;
		//       iVar16 = unaff_w28;
		//       iVar17 = unaff_w23;
		// LAB_00a1eb94:
		//       unaff_w23 = iVar17;
		//       iVar28 = unaff_w27;
		//       unaff_x24 = lVar29;
		//       *(long *)(unaff_x29 + -0x60) = lVar24;
		//       *(long *)(unaff_x29 + -0x58) = lVar27;
		//       puVar3 = PTR_DAT_01433cb0;
		//       uVar14 = *(uint *)(unaff_x29 + -100);
		//       unaff_w28 = iVar16;
		//       if (iVar28 < unaff_w23) {
		//         if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar28,0);
		//         lVar27 = *(long *)puVar3;
		//         if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar27);
		//         }
		//         uVar22 = FUN_00a1c938(uVar11,uVar14);
		//         if ((uVar22 & 1) != 0) {
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           unaff_w27 = iVar28 + 1;
		//           goto LAB_00a1ec28;
		//         }
		//       }
		//       for (; unaff_w28 < iVar18; unaff_w28 = unaff_w28 + 1) {
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         lVar27 = *(long *)puVar3;
		//         if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar27);
		//         }
		//         uVar22 = FUN_00a1c938(uVar11,uVar14);
		//         if ((uVar22 & 1) == 0) {
		//           bVar6 = true;
		//           goto LAB_00a1ec94;
		//         }
		//       }
		//       bVar6 = false;
		// LAB_00a1ec94:
		//       lVar29 = unaff_x24;
		//       iVar16 = unaff_w28;
		//       if (unaff_w23 <= iVar28) {
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//         iStack000000000000008c = iStack0000000000000084;
		//         lVar4 = 0;
		//         lVar27 = lVar23;
		//         iVar1 = iVar18;
		//         iVar17 = iStack0000000000000080;
		//         unaff_w27 = iStack0000000000000088;
		//         lVar2 = lVar23;
		// joined_r0x00a1ee3c:
		//         lVar23 = lVar4;
		//         if (lVar2 == 0) {
		//           *(int *)(unaff_x29 + -0x84) = iVar15;
		//           puVar3 = PTR_DAT_01439928;
		//           if (iVar1 <= unaff_w28) goto LAB_00a1efd8;
		//           lVar27 = *(long *)(unaff_x29 + -0x58);
		//           if ((((unaff_w23 <= iVar28) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//               (uVar14 = *(uint *)(unaff_x29 + -100), (uVar14 >> 1 & 1) != 0)) ||
		//              (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//           goto LAB_00a1ee84;
		//         }
		//         goto LAB_00a1eb94;
		//       }
		//       *(int *)(unaff_x29 + -0x68) = iVar18;
		//       unaff_w27 = iVar28;
		//       iVar17 = unaff_w23;
		//       if (!bVar6) {
		//         lVar29 = *(long *)(unaff_x29 + -0x60);
		//         lVar27 = *(long *)(unaff_x29 + -0x58);
		//         iVar1 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = 0;
		//         *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//         lVar4 = lVar23;
		//         iVar16 = iStack000000000000004c;
		//         iVar18 = iStack0000000000000044;
		//         iStack000000000000005c = iStack0000000000000048;
		//         lVar2 = lVar29;
		//         goto joined_r0x00a1ee3c;
		//       }
		//       *(long *)(unaff_x29 + -0x80) = lVar23;
		//       if (*(int *)(unaff_x29 + -0x70) < iVar28) {
		//         lVar27 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_w28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         if (unaff_w28 < iVar18) {
		//           while( true ) {
		//             if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             sVar12 = FUN_00bd4a18(lVar27,unaff_w27,0);
		//             if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             sVar13 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//             if (sVar12 != sVar13) break;
		//             iVar16 = iVar16 + 1;
		//             unaff_w27 = unaff_w27 + 1;
		//             if ((iVar18 <= iVar16) || (unaff_w23 <= unaff_w27)) break;
		//           }
		//         }
		//         lVar23 = *(long *)(unaff_x29 + -0x80);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if ((iVar16 != iVar18) && (lVar27 = *(long *)(unaff_x29 + -0x58), unaff_w27 != unaff_w23)) {
		//           lVar27 = *(long *)(unaff_x29 + -0x58);
		//           iVar18 = *(int *)(unaff_x29 + -0x70);
		//           unaff_w28 = iVar16 + -1;
		//           iVar28 = unaff_w27;
		//           do {
		//             iVar28 = iVar28 + -1;
		//             if (iVar28 <= iVar18) break;
		//             if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar11 = FUN_00bd4a18(lVar27,iVar28,0);
		//             cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           } while (cVar10 == '\x01');
		//           do {
		//             if (unaff_w28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//             if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//             cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//             if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//             unaff_w28 = unaff_w28 + -1;
		//           } while( true );
		//         }
		//         goto LAB_00a1eb94;
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       goto LAB_00a1dda4;
		//     }
		//   }
		//   else {
		//     lVar23 = *(long *)(unaff_x29 + -0x80);
		//     iVar18 = *(int *)(unaff_x29 + -0x68);
		//     iVar15 = 2;
		//     lVar27 = *(long *)(unaff_x29 + -0x58);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//     if ((uint)pbVar26[3] - (uint)in_stack_00000068[3] == 0) {
		//       lVar23 = *(long *)(unaff_x29 + -0x80);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       iVar15 = 3;
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//       if ((bool)(bVar6 ^ bVar5)) {
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if ((in_stack_00000018 & 0x100000000) != 0) {
		//           return -1;
		//         }
		//         in_stack_00000020._4_4_ = -1;
		//         if (bVar6) {
		//           in_stack_00000020._4_4_ = 1;
		//         }
		//         lVar23 = *(long *)(unaff_x29 + -0x80);
		//         iVar15 = 3;
		//         goto LAB_00a1ec28;
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       lVar23 = *(long *)(unaff_x29 + -0x80);
		//       iVar15 = *(int *)(unaff_x29 + -0x84);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (!bVar6) goto LAB_00a1eb94;
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar14 = FUN_00a1a0c8(uStack0000000000000078);
		//       uVar20 = FUN_00a1a0c8(uStack0000000000000060);
		//       puVar3 = PTR_DAT_01433cb0;
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       if (((uVar14 ^ uVar20) & 1) == 0) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar14 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//         iVar15 = 4;
		//         if (in_stack_00000070._4_4_ == 3) {
		//           iVar15 = 5;
		//         }
		//         iVar28 = 3;
		//         if (uVar14 == 0 && in_stack_00000070._4_4_ != 0) {
		//           iVar28 = iVar15;
		//         }
		//         iVar15 = 4;
		//         if (iStack0000000000000064 == 3) {
		//           iVar15 = 5;
		//         }
		//         iVar1 = 3;
		//         if (uVar14 == 0 && iStack0000000000000064 != 0) {
		//           iVar1 = iVar15;
		//         }
		//         iVar25 = iVar28 - iVar1;
		//         if (iVar28 - iVar1 == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar14 = uStack0000000000000078 - 0x3041 & 0xffff;
		//           if (uVar14 < 0x54 == (uStack0000000000000060 - 0x3041 & 0xffff) < 0x54) {
		//             if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar19 = *(undefined4 *)(unaff_x29 + -100);
		//             uVar14 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar19);
		//             uVar20 = FUN_00a1be04(uStack0000000000000060 & 0xffff,uVar19);
		//             lVar23 = *(long *)(unaff_x29 + -0x80);
		//             iVar15 = *(int *)(unaff_x29 + -0x84);
		//             lVar27 = *(long *)(unaff_x29 + -0x58);
		//             lVar24 = *(long *)(unaff_x29 + -0x60);
		//             if (((uVar14 ^ uVar20) & 1) == 0) goto LAB_00a1eb94;
		//             iVar25 = 1;
		//             if ((uVar14 & 1) != 0) {
		//               iVar25 = -1;
		//             }
		//           }
		//           else {
		//             iVar25 = -1;
		//             if (uVar14 < 0x54) {
		//               iVar25 = 1;
		//             }
		//           }
		//         }
		//       }
		//       else {
		//         iVar25 = 1;
		//         if ((uVar14 & 1) != 0) {
		//           iVar25 = -1;
		//         }
		//       }
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       lVar23 = *(long *)(unaff_x29 + -0x80);
		//       iVar15 = 3;
		//       in_stack_00000020._4_4_ = iVar25;
		//     }
		//     else {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       lVar23 = *(long *)(unaff_x29 + -0x80);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       iVar15 = 2;
		//       in_stack_00000020._4_4_ = (uint)pbVar26[3] - (uint)in_stack_00000068[3];
		//     }
		//     lVar27 = *(long *)(unaff_x29 + -0x58);
		//     if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//   }
		//   return -1;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     iStack0000000000000064 = 0;
		//     if (unaff_w23 <= iVar28) break;
		// LAB_00a1ee84:
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar27,iVar28,0);
		//     lVar27 = *(long *)puVar3;
		//     if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar27);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     lVar27 = *(long *)puVar3;
		//     if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar27);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar28,0);
		//     uVar19 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     uVar20 = FUN_00a1bc08(in_stack_00000090,uVar19,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     uVar19 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     bVar7 = FUN_00a1bc08(in_stack_00000090,uVar19,iStack0000000000000064);
		//     in_stack_00000020._4_4_ = (uVar20 & 0xff) - (uint)bVar7;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar27 = *(long *)(unaff_x29 + -0x58);
		//     unaff_w28 = unaff_w28 + 1;
		//     iVar28 = iVar28 + 1;
		//     if (iVar1 <= unaff_w28) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (iVar28 <= iVar18) goto LAB_00a1dd10;
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar27,iVar28,0);
		//   uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar22 & 1) != 0) goto LAB_00a1dd10;
		//   iVar28 = iVar28 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar18 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar18 < unaff_w28; unaff_w28 = unaff_w28 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar22 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = iVar16;
		//   uVar14 = *(uint *)(unaff_x29 + -100);
		//   lVar23 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar15;
		//   uVar11 = FUN_00bd4a18(lVar27,iVar28,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//   uStack0000000000000060 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   iVar16 = unaff_w28;
		//   if (in_stack_00000070._4_4_ != 0) {
		//     if (*(int *)(in_stack_00000050 + 0x28) < 0) {
		//       lVar24 = *(long *)(in_stack_00000050 + 0x30);
		//       *(long *)(unaff_x29 + -0x78) = lVar24;
		//       if (lVar24 == 0) {
		//         iVar15 = *(int *)(unaff_x29 + -0x84);
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_w27 = iVar28 + 1;
		//         goto LAB_00a1eb94;
		//       }
		//       goto LAB_00a1de4c;
		//     }
		//     uStack0000000000000078 =
		//          FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_,
		//                       uVar14);
		//   }
		//   *(undefined8 *)(unaff_x29 + -0x78) = 0;
		// LAB_00a1de4c:
		//   iStack0000000000000064 = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000060);
		//   unaff_w27 = iVar28;
		//   if (iStack0000000000000064 == 0) {
		//     in_stack_00000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     in_stack_00000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       iVar15 = *(int *)(unaff_x29 + -0x84);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = unaff_w28 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uStack0000000000000060 =
		//          FUN_00a1c704(in_stack_00000090,uStack0000000000000058,iStack0000000000000064,uVar14);
		//     in_stack_00000068 = (byte *)0x0;
		//   }
		//   unaff_w20 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   unaff_w19 = FUN_00a1ba98(in_stack_00000090);
		//   if (unaff_w20 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar14 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar28 - iStack000000000000008c;
		//       if (lVar23 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar14 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar27 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar27);
		//       }
		//       iVar15 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar14 & 0xff) << (ulong)(iVar15 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     unaff_w27 = iVar28 + 1;
		//   }
		//   iVar15 = *(int *)(unaff_x29 + -0x84);
		//   if (unaff_w19 == 6) {
		//     if ((iVar15 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w28 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar14 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000060);
		//       lVar27 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar27);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000060);
		//       iStack0000000000000034 = (uVar14 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w28 + 1;
		//     uStack0000000000000058 = uStack0000000000000060;
		//   }
		//   else if (unaff_w20 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,unaff_w23
		//                            );
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) != 0) {
		//       iVar15 = 1;
		//       goto FUN_00a1e268;
		//     }
		//     if (lVar24 == 0) {
		//       unaff_x21 = *(byte **)(in_stack_00000050 + 0x18);
		//       *unaff_x21 = unaff_w20;
		//       param_1 = in_stack_00000090;
		//       unaff_x25 = in_stack_00000090;
		//       goto code_r0x00a1e204;
		//     }
		//     if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar27 = *(long *)(lVar24 + 0x28);
		//     iVar15 = *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//     if (lVar27 == 0) {
		//       if (*(long *)(unaff_x29 + -0x80) != 0) {
		//         *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         goto FUN_00a1e268;
		//       }
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//       if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar27 = *(long *)(lVar24 + 0x20);
		//       uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//       iStack0000000000000088 = iVar28 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar17 = FUN_00bd47c8(lVar27,0);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       iStack0000000000000084 = iStack000000000000008c;
		//       iVar15 = *(int *)(unaff_x29 + -0x84);
		//       *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//       iStack000000000000008c = 0;
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w27 = 0;
		//       iStack0000000000000080 = unaff_w23;
		//       goto LAB_00a1eb94;
		//     }
		//     uVar14 = 0;
		//     *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//     while( true ) {
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar27 + 0x18) <= (int)uVar14) break;
		//       lVar27 = *(long *)(lVar24 + 0x28);
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar29 = (long)(int)uVar14;
		//       if (*(uint *)(lVar27 + 0x18) <= uVar14) {
		//         uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar21,0,0);
		//       }
		//       uVar14 = uVar14 + 1;
		//       *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//            *(undefined1 *)(lVar27 + lVar29 + 0x20);
		//       lVar27 = *(long *)(lVar24 + 0x28);
		//     }
		//     *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//     *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		// FUN_00a1e268:
		//     bVar6 = false;
		//     uVar14 = *(uint *)(unaff_x29 + -0x84);
		//     unaff_x25 = in_stack_00000090;
		//     goto LAB_00a1e270;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar27 = *(long *)(unaff_x29 + -0x58);
		//   lVar23 = *(long *)(unaff_x29 + -0x80);
		//   iVar18 = *(int *)(unaff_x29 + -0x68);
		//   iVar16 = unaff_w28;
		//   if (iVar15 == 5) goto code_r0x00a1e09c;
		//   goto LAB_00a1eb94;
		// code_r0x00a1e09c:
		//   bVar6 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar17 = 0;
		//   if (bVar6) {
		//     iVar17 = iStack0000000000000034;
		//   }
		//   if (!bVar6) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   iVar15 = 4;
		//   iStack0000000000000034 = iVar17;
		//   if (!bVar6) {
		//     iVar15 = 5;
		//   }
		//   goto LAB_00a1ec28;
		// LAB_00a1efd8:
		//   lVar27 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; iVar28 < unaff_w23; iVar28 = iVar28 + 1) {
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar27,iVar28,0);
		//       lVar27 = *(long *)puVar3;
		//       if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar27);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar1 <= unaff_w28) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//       lVar27 = *(long *)puVar3;
		//       if (((*(byte *)(lVar27 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar27 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar27);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       unaff_w28 = unaff_w28 + 1;
		//     } while( true );
		//   }
		//   if (in_stack_00000020._4_4_ != 0) goto LAB_00a1f11c;
		// LAB_00a1f0a8:
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       in_stack_00000020._4_4_ = 1;
		//     }
		//     else {
		//       in_stack_00000020._4_4_ = iStack0000000000000038 - iStack000000000000003c;
		//       if ((in_stack_00000020._4_4_ == 0) &&
		//          (in_stack_00000020._4_4_ = iStack0000000000000030 - iStack0000000000000034,
		//          in_stack_00000020._4_4_ == 0)) {
		//         if (unaff_w28 == iVar1) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (iVar28 == unaff_w23) {
		//           in_stack_00000020._4_4_ = 0;
		//           *in_stack_00000008 = 1;
		//         }
		//         else {
		//           in_stack_00000020._4_4_ = 0;
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = -1;
		//   }
		// LAB_00a1f11c:
		//   if (iVar28 == unaff_w23) {
		//     if (unaff_w28 != iVar1) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// }
	}

	// RVA: 0xA1E4A8
	internal void <Leave>b__1(AndroidJavaObject v) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass22_0$$<Leave>b__1 @ 0xA1E4A8
		// // internal void <Leave>b__1(AndroidJavaObject v) { }
		//
		// int FUN_00a1e4a8(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   byte bVar6;
		//   byte bVar7;
		//   byte bVar8;
		//   undefined1 uVar9;
		//   char cVar10;
		//   char cVar11;
		//   undefined2 uVar12;
		//   short sVar13;
		//   short sVar14;
		//   uint uVar15;
		//   uint uVar16;
		//   int iVar17;
		//   int iVar18;
		//   int iVar19;
		//   uint uVar20;
		//   undefined4 uVar21;
		//   undefined8 uVar22;
		//   ulong uVar23;
		//   long lVar24;
		//   long lVar25;
		//   int in_w10;
		//   int iVar26;
		//   byte *pbVar27;
		//   int unaff_w20;
		//   long lVar28;
		//   int unaff_w23;
		//   long unaff_x24;
		//   long lVar29;
		//   int unaff_w27;
		//   int unaff_w28;
		//   long unaff_x29;
		//   undefined1 *in_stack_00000008;
		//   undefined1 *in_stack_00000010;
		//   ulong in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   byte *in_stack_00000028;
		//   int iStack0000000000000030;
		//   int iStack0000000000000034;
		//   int iStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 uStack0000000000000040;
		//   int iStack0000000000000044;
		//   int iStack0000000000000048;
		//   int iStack000000000000004c;
		//   long in_stack_00000050;
		//   uint uStack0000000000000058;
		//   int iStack000000000000005c;
		//   undefined8 in_stack_00000060;
		//   byte *pbStack0000000000000068;
		//   undefined8 in_stack_00000070;
		//   uint uStack0000000000000078;
		//   undefined4 uStack000000000000007c;
		//   int iStack0000000000000080;
		//   int iStack0000000000000084;
		//   int iStack0000000000000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		// code_r0x00a1e4a8:
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1ec28:
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   lVar24 = unaff_x24;
		//   iVar18 = unaff_w28;
		//   iVar19 = unaff_w23;
		// LAB_00a1eb94:
		//   unaff_w23 = iVar19;
		//   iVar26 = unaff_w27;
		//   unaff_x24 = lVar24;
		//   *(long *)(unaff_x29 + -0x60) = param_1;
		//   *(long *)(unaff_x29 + -0x58) = lVar29;
		//   puVar2 = PTR_DAT_01433cb0;
		//   uVar16 = *(uint *)(unaff_x29 + -100);
		//   unaff_w28 = iVar18;
		//   if (iVar26 < unaff_w23) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar26,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar23 = FUN_00a1c938(uVar12,uVar16);
		//     if ((uVar23 & 1) != 0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w27 = iVar26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   for (; unaff_w28 < unaff_w20; unaff_w28 = unaff_w28 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar23 = FUN_00a1c938(uVar12,uVar16);
		//     if ((uVar23 & 1) == 0) {
		//       bVar5 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar5 = false;
		// LAB_00a1ec94:
		//   lVar24 = unaff_x24;
		//   iVar18 = unaff_w28;
		//   if (unaff_w23 <= iVar26) {
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar3 = 0;
		//     lVar29 = lVar25;
		//     iVar17 = unaff_w20;
		//     iVar19 = iStack0000000000000080;
		//     unaff_w27 = iStack0000000000000088;
		//     lVar28 = lVar25;
		// joined_r0x00a1ee3c:
		//     lVar25 = lVar3;
		//     if (lVar28 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = in_w10;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar17 <= unaff_w28) goto LAB_00a1efd8;
		//       lVar25 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w23 <= iVar26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar16 = *(uint *)(unaff_x29 + -100), (uVar16 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = unaff_w20;
		//   unaff_w27 = iVar26;
		//   iVar19 = unaff_w23;
		//   if (!bVar5) {
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     iVar17 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar3 = lVar25;
		//     iVar18 = iStack000000000000004c;
		//     unaff_w20 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     lVar28 = lVar24;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = lVar25;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar26) {
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     if (unaff_w28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if (unaff_w28 < unaff_w20) {
		//       while( true ) {
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar14 = FUN_00bd4a18(unaff_x24,iVar18,0);
		//         if (sVar13 != sVar14) break;
		//         iVar18 = iVar18 + 1;
		//         unaff_w27 = unaff_w27 + 1;
		//         if ((unaff_w20 <= iVar18) || (unaff_w23 <= unaff_w27)) break;
		//       }
		//     }
		//     lVar25 = *(long *)(unaff_x29 + -0x80);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((iVar18 != unaff_w20) && (lVar29 = *(long *)(unaff_x29 + -0x58), unaff_w27 != unaff_w23)) {
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       iVar17 = *(int *)(unaff_x29 + -0x70);
		//       unaff_w28 = iVar18 + -1;
		//       iVar26 = unaff_w27;
		//       do {
		//         iVar26 = iVar26 + -1;
		//         if (iVar26 <= iVar17) break;
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(lVar29,iVar26,0);
		//         cVar11 = FUN_00a1ba98(in_stack_00000090,uVar12);
		//       } while (cVar11 == '\x01');
		//       do {
		//         if (unaff_w28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         cVar11 = FUN_00a1ba98(in_stack_00000090,uVar12);
		//         if (cVar11 != '\x01') goto LAB_00a1dcdc;
		//         unaff_w28 = unaff_w28 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   goto LAB_00a1dda4;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if (unaff_w23 <= iVar26) break;
		// LAB_00a1ee84:
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(lVar25,iVar26,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a19de8(uVar12);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a19de8(uVar12);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar26,0);
		//     uVar21 = FUN_00a1c494(in_stack_00000090,uVar12,uVar16);
		//     uVar15 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     uVar21 = FUN_00a1c494(in_stack_00000090,uVar12,uVar16);
		//     bVar6 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar15 & 0xff) - (uint)bVar6;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar25 = *(long *)(unaff_x29 + -0x58);
		//     unaff_w28 = unaff_w28 + 1;
		//     iVar26 = iVar26 + 1;
		//     if (iVar17 <= unaff_w28) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (iVar26 <= iVar17) goto LAB_00a1dd10;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar12 = FUN_00bd4a18(lVar29,iVar26,0);
		//   uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar12);
		//   if ((uVar23 & 1) != 0) goto LAB_00a1dd10;
		//   iVar26 = iVar26 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar17 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar17 < unaff_w28; unaff_w28 = unaff_w28 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar12);
		//     if ((uVar23 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = iVar18;
		//   uVar16 = *(uint *)(unaff_x29 + -100);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = in_w10;
		//   uVar12 = FUN_00bd4a18(lVar29,iVar26,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar12,uVar16);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//   uVar15 = FUN_00a1c494(in_stack_00000090,uVar12,uVar16);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   iVar18 = unaff_w28;
		//   if (in_stack_00000070._4_4_ == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_
		//                         ,uVar16);
		//       goto LAB_00a1de48;
		//     }
		//     lVar28 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar28;
		//     if (lVar28 == 0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       in_w10 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w27 = iVar26 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar15);
		//   unaff_w27 = iVar26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       in_w10 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = unaff_w28 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar15 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,uVar16);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar6 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar7 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar6 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar16 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar26 - iStack000000000000008c;
		//       if (lVar25 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar16 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar25 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       iVar17 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar16 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     unaff_w27 = iVar26 + 1;
		//   }
		//   in_w10 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar7 == 6) {
		//     if ((in_w10 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w28 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar16 = FUN_00a1bb50(in_stack_00000090,uVar15);
		//       lVar25 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       iVar18 = FUN_00a19bf4(uVar15);
		//       iStack0000000000000034 = (uVar16 & 0xff) << (ulong)(iVar18 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w28 + 1;
		//     uStack0000000000000058 = uVar15;
		// LAB_00a1e070:
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     lVar25 = *(long *)(unaff_x29 + -0x80);
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     iVar18 = unaff_w28;
		//     if (in_w10 == 5) goto code_r0x00a1e09c;
		//     goto LAB_00a1eb94;
		//   }
		//   if (bVar6 == 6) goto LAB_00a1e070;
		//   if (in_stack_00000070._4_4_ == 0) {
		//     lVar28 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,unaff_w23);
		//   }
		//   else {
		//     lVar28 = 0;
		//   }
		//   if (*(long *)(unaff_x29 + -0x78) == 0) {
		//     if (lVar28 != 0) {
		//       if (*(long *)(lVar28 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar25 = *(long *)(lVar28 + 0x28);
		//       iVar17 = *(int *)(*(long *)(lVar28 + 0x18) + 0x18);
		//       if (lVar25 == 0) {
		//         if (*(long *)(unaff_x29 + -0x80) == 0) {
		//           lVar25 = *(long *)(unaff_x29 + -0x58);
		//           if (*(long *)(lVar28 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = *(long *)(lVar28 + 0x20);
		//           uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//           iStack0000000000000088 = iVar26 + *(int *)(*(long *)(lVar28 + 0x18) + 0x18);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar19 = FUN_00bd47c8(lVar29,0);
		//           param_1 = *(long *)(unaff_x29 + -0x60);
		//           unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//           iStack0000000000000084 = iStack000000000000008c;
		//           in_w10 = *(int *)(unaff_x29 + -0x84);
		//           *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//           iStack000000000000008c = 0;
		//           unaff_w27 = 0;
		//           iStack0000000000000080 = unaff_w23;
		//           goto LAB_00a1eb94;
		//         }
		//         *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//       }
		//       else {
		//         uVar16 = 0;
		//         *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//         while( true ) {
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar25 + 0x18) <= (int)uVar16) break;
		//           lVar25 = *(long *)(lVar28 + 0x28);
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar16;
		//           if (*(uint *)(lVar25 + 0x18) <= uVar16) {
		//             uVar22 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar22,0,0);
		//           }
		//           uVar16 = uVar16 + 1;
		//           *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//                *(undefined1 *)(lVar25 + lVar29 + 0x20);
		//           lVar25 = *(long *)(lVar28 + 0x28);
		//         }
		//         *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//         *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//       }
		//       goto FUN_00a1e268;
		//     }
		//     pbVar27 = *(byte **)(in_stack_00000050 + 0x18);
		//     *pbVar27 = bVar6;
		//     bVar8 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//     *(byte **)(unaff_x29 + -0x78) = pbVar27;
		//     pbVar27[1] = bVar8;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//       uVar9 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//       *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar9;
		//     }
		//     if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//       uVar16 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//       bVar5 = false;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar9 = FUN_00a19bf4(uStack0000000000000078);
		//       uVar16 = *(uint *)(unaff_x29 + -0x84);
		//       *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar9;
		//       if (uVar16 < 4) goto LAB_00a1e744;
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//       if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//         bVar5 = true;
		//       }
		//       else {
		//         uVar20 = uStack0000000000000078 >> 8 & 0xff;
		//         if (0x32 < uVar20) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//           bVar5 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//         }
		//         else {
		//           if (uVar20 < 0x31) {
		//             bVar5 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//             goto LAB_00a1e748;
		//           }
		//           bVar5 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//         }
		//         bVar5 = !bVar5;
		//       }
		//     }
		// LAB_00a1e748:
		//     if (1 < bVar6) {
		//       *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     }
		//     iVar17 = 1;
		//   }
		//   else {
		//     iVar17 = 1;
		// FUN_00a1e268:
		//     bVar5 = false;
		//     uVar16 = *(uint *)(unaff_x29 + -0x84);
		//   }
		//   if (in_stack_00000060._4_4_ == 0) {
		//     lVar25 = FUN_00a1be8c(in_stack_00000090,unaff_x24,unaff_w28,*(undefined4 *)(unaff_x29 + -0x68));
		//   }
		//   else {
		//     lVar25 = 0;
		//   }
		//   if (pbStack0000000000000068 == (byte *)0x0) {
		//     if (lVar25 != 0) {
		//       if (*(long *)(lVar25 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar29 = *(long *)(lVar25 + 0x28);
		//       iVar18 = unaff_w28 + *(int *)(*(long *)(lVar25 + 0x18) + 0x18);
		//       if (lVar29 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar25 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar24 = *(long *)(lVar25 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = unaff_w28 + *(int *)(*(long *)(lVar25 + 0x18) + 0x18);
		//           if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w20 = FUN_00bd47c8(lVar24,0);
		//           in_w10 = *(int *)(unaff_x29 + -0x84);
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           lVar25 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           param_1 = unaff_x24;
		//           iVar18 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         uVar16 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar16 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar29 + 0x18) <= (int)uVar16) break;
		//           lVar29 = *(long *)(lVar25 + 0x28);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar28 = (long)(int)uVar16;
		//           if (*(uint *)(lVar29 + 0x18) <= uVar16) {
		//             uVar22 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar22,0,0);
		//           }
		//           uVar16 = uVar16 + 1;
		//           in_stack_00000028[lVar28] = *(byte *)(lVar29 + lVar28 + 0x20);
		//           lVar29 = *(long *)(lVar25 + 0x28);
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         uVar16 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//       goto LAB_00a1e2b0;
		//     }
		//     pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//     *pbStack0000000000000068 = bVar7;
		//     bVar6 = FUN_00a1bb50(in_stack_00000090,uVar15);
		//     pbStack0000000000000068[1] = bVar6;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar16)) {
		//       bVar6 = FUN_00a1bc08(in_stack_00000090,uVar15,in_stack_00000060._4_4_);
		//       pbStack0000000000000068[2] = bVar6;
		//     }
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     if (uVar16 < 3) {
		// LAB_00a1e978:
		//       bVar4 = false;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       bVar6 = FUN_00a19bf4(uVar15);
		//       pbStack0000000000000068[3] = bVar6;
		//       if (uVar16 < 4) goto LAB_00a1e978;
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       if ((uVar15 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//       if ((uVar15 + 0x9a & 0xffff) < 0x38) {
		//         bVar4 = true;
		//       }
		//       else {
		//         uVar20 = uVar15 >> 8 & 0xff;
		//         if (0x32 < uVar20) goto LAB_00a1e978;
		//         if ((uVar15 & 0xffff) < 0x309d) {
		//           bVar4 = 0x3098 < (uVar15 & 0xffff);
		//         }
		//         else {
		//           if (uVar20 < 0x31) {
		//             bVar4 = (uVar15 & 0xffff) != 0x30fb;
		//             goto LAB_00a1e97c;
		//           }
		//           bVar4 = 0x2e < (uVar15 - 0x32d0 & 0xffff);
		//         }
		//         bVar4 = !bVar4;
		//       }
		//     }
		// LAB_00a1e97c:
		//     if (1 < bVar7) {
		//       uStack0000000000000058 = uVar15;
		//     }
		//   }
		//   else {
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     bVar4 = false;
		//   }
		//   iVar18 = unaff_w28 + 1;
		// LAB_00a1e2b0:
		//   unaff_w27 = iVar17 + unaff_w27;
		//   unaff_w28 = iVar18;
		//   if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//     iVar26 = unaff_w27 - unaff_w23;
		//     while (iVar26 < 0 != SBORROW4(unaff_w27,unaff_w23)) {
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//       cVar11 = FUN_00a1ba98(in_stack_00000090,uVar12);
		//       if (cVar11 != '\x01') break;
		//       cVar11 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//       if (cVar11 == '\0') {
		//         cVar11 = '\x02';
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//       }
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//       cVar10 = FUN_00a1bc08(in_stack_00000090,uVar12,0);
		//       unaff_w27 = unaff_w27 + 1;
		//       *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar10 + cVar11;
		//       iVar26 = unaff_w27 - unaff_w23;
		//     }
		//     if (iVar18 < *(int *)(unaff_x29 + -0x68)) {
		//       do {
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(unaff_x24,iVar18,0);
		//         cVar11 = FUN_00a1ba98(in_stack_00000090,uVar12);
		//         unaff_w28 = iVar18;
		//         if (cVar11 != '\x01') break;
		//         bVar6 = pbStack0000000000000068[2];
		//         if (bVar6 == 0) {
		//           bVar6 = 2;
		//           pbStack0000000000000068[2] = 2;
		//         }
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(unaff_x24,iVar18,0);
		//         cVar11 = FUN_00a1bc08(in_stack_00000090,uVar12,0);
		//         iVar26 = *(int *)(unaff_x29 + -0x68);
		//         pbStack0000000000000068[2] = cVar11 + bVar6;
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         iVar18 = iVar18 + 1;
		//         unaff_w28 = iVar18;
		//       } while (iVar18 < iVar26);
		//     }
		//   }
		//   pbVar27 = *(byte **)(unaff_x29 + -0x78);
		//   unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//   if ((uint)*pbVar27 - (uint)*pbStack0000000000000068 != 0) {
		//     return (uint)*pbVar27 - (uint)*pbStack0000000000000068;
		//   }
		//   if ((uint)pbVar27[1] - (uint)pbStack0000000000000068[1] != 0) {
		//     return (uint)pbVar27[1] - (uint)pbStack0000000000000068[1];
		//   }
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		//   in_w10 = 1;
		//   param_1 = *(long *)(unaff_x29 + -0x60);
		//   iVar18 = unaff_w28;
		//   if (uVar16 != 1) {
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) &&
		//        (iVar26 = (uint)pbVar27[2] - (uint)pbStack0000000000000068[2], iVar26 != 0)) {
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       if ((in_stack_00000018 & 0x100000000) == 0) {
		//         in_w10 = 1;
		//         in_stack_00000020._4_4_ = iVar26;
		//         if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//           in_w10 = 2;
		//         }
		//         goto code_r0x00a1e4a8;
		//       }
		//     }
		//     else {
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_w10 = 2;
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar27[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 3;
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar5 ^ bVar4)) {
		//           unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//           param_1 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar5) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           lVar25 = *(long *)(unaff_x29 + -0x80);
		//           in_w10 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         in_w10 = *(int *)(unaff_x29 + -0x84);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar5) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar16 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar20 = FUN_00a1a0c8(uVar15);
		//         puVar2 = PTR_DAT_01433cb0;
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar16 ^ uVar20) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar16 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar26 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar26 = 5;
		//           }
		//           iVar17 = 3;
		//           if (uVar16 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar17 = iVar26;
		//           }
		//           iVar26 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar26 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar16 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar1 = iVar26;
		//           }
		//           iVar26 = iVar17 - iVar1;
		//           if (iVar17 - iVar1 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar16 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar16 < 0x54 == (uVar15 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar21 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar16 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar21);
		//               uVar15 = FUN_00a1be04(uVar15 & 0xffff,uVar21);
		//               lVar25 = *(long *)(unaff_x29 + -0x80);
		//               in_w10 = *(int *)(unaff_x29 + -0x84);
		//               lVar29 = *(long *)(unaff_x29 + -0x58);
		//               param_1 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar16 ^ uVar15) & 1) == 0) goto LAB_00a1eb94;
		//               iVar26 = 1;
		//               if ((uVar16 & 1) != 0) {
		//                 iVar26 = -1;
		//               }
		//             }
		//             else {
		//               iVar26 = -1;
		//               if (uVar16 < 0x54) {
		//                 iVar26 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar26 = 1;
		//           if ((uVar16 & 1) != 0) {
		//             iVar26 = -1;
		//           }
		//         }
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         in_w10 = 3;
		//         in_stack_00000020._4_4_ = iVar26;
		//       }
		//       else {
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar27[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//     }
		//     return -1;
		//   }
		//   goto LAB_00a1eb94;
		// code_r0x00a1e09c:
		//   bVar5 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar18 = 0;
		//   if (bVar5) {
		//     iVar18 = iStack0000000000000034;
		//   }
		//   if (!bVar5) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   in_w10 = 4;
		//   iStack0000000000000034 = iVar18;
		//   if (!bVar5) {
		//     in_w10 = 5;
		//   }
		//   goto LAB_00a1ec28;
		// LAB_00a1efd8:
		//   lVar25 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; iVar26 < unaff_w23; iVar26 = iVar26 + 1) {
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = FUN_00bd4a18(lVar25,iVar26,0);
		//       lVar25 = *(long *)puVar2;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       uVar23 = FUN_00a19de8(uVar12);
		//       if ((uVar23 & 1) == 0) break;
		//       lVar25 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar17 <= unaff_w28) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//       lVar25 = *(long *)puVar2;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       uVar23 = FUN_00a19de8(uVar12);
		//       if ((uVar23 & 1) == 0) break;
		//       unaff_w28 = unaff_w28 + 1;
		//     } while( true );
		//   }
		//   if (in_stack_00000020._4_4_ != 0) goto LAB_00a1f11c;
		// LAB_00a1f0a8:
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       in_stack_00000020._4_4_ = 1;
		//     }
		//     else {
		//       in_stack_00000020._4_4_ = iStack0000000000000038 - iStack000000000000003c;
		//       if ((in_stack_00000020._4_4_ == 0) &&
		//          (in_stack_00000020._4_4_ = iStack0000000000000030 - iStack0000000000000034,
		//          in_stack_00000020._4_4_ == 0)) {
		//         if (unaff_w28 == iVar17) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (iVar26 == unaff_w23) {
		//           in_stack_00000020._4_4_ = 0;
		//           *in_stack_00000008 = 1;
		//         }
		//         else {
		//           in_stack_00000020._4_4_ = 0;
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = -1;
		//   }
		// LAB_00a1f11c:
		//   if (iVar26 == unaff_w23) {
		//     if (unaff_w28 != iVar17) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// }
	}

	// RVA: 0xA1E50C
	internal void <Leave>b__2(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass22_0$$<Leave>b__2 @ 0xA1E50C
		// // internal void <Leave>b__2(AndroidJavaObject exception) { }
		//
		// void FUN_00a1e50c(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}
}
