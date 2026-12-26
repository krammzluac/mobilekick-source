// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4119 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass21_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass21_0
{
	// Fields
	public Action<bool> callback; // 0x10
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x18
	public Action<AndroidJavaObject> <>9__1; // 0x20
	public Action<AndroidJavaObject> <>9__2; // 0x28

	// Methods

	// RVA: 0xA1A30C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass21_0$$.ctor @ 0xA1A30C
		// // public void .ctor() { }
		//
		// void FUN_00a1a30c(long param_1)
		//
		// {
		//   char cVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   uint uVar8;
		//   undefined8 uVar9;
		//   ulong uVar10;
		//   char *pcVar11;
		//   char *pcVar12;
		//   long lVar13;
		//   long lVar14;
		//   long unaff_x19;
		//   uint uVar15;
		//   long lVar16;
		//   long *plVar17;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0xee0));
		//   *(undefined1 *)(unaff_x19 + 0xfbe) = 1;
		//   puVar2 = PTR_DAT_01439928;
		//   **(undefined4 **)(*(long *)PTR_DAT_01439928 + 0xb8) = 3;
		//   uVar9 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01432388);
		//   FUN_006f7784(uVar9,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x88) = uVar9;
		//   uVar9 = FUN_00a1a220(*(undefined8 *)PTR_DAT_01460cc0);
		//   uVar10 = FUN_0093f260(uVar9,0,0);
		//   if ((uVar10 & 1) == 0) {
		//     pcVar11 = (char *)FUN_0093f290(uVar9,0);
		//     uVar9 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0145b8e0);
		//     uVar10 = FUN_0093f260(uVar9,0,0);
		//     if (((((uVar10 & 1) == 0) && (pcVar12 = (char *)FUN_0093f290(uVar9,0), pcVar11 != (char *)0x0))
		//         && (pcVar12 != (char *)0x0)) && ((*pcVar11 == '\x03' && (*pcVar12 == '\x03')))) {
		//       lVar16 = *(long *)puVar2;
		//       iVar4 = *(int *)(pcVar11 + 1);
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 8) = pcVar11 + 5;
		//       iVar3 = FUN_00a1a2b0(pcVar11,iVar4 + 5);
		//       uVar8 = iVar4 + 9;
		//       iVar3 = iVar3 + uVar8;
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x10) = pcVar11 + uVar8;
		//       iVar4 = FUN_00a1a2b0(pcVar11,iVar3);
		//       uVar8 = iVar3 + 4;
		//       iVar4 = iVar4 + uVar8;
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x18) = pcVar11 + uVar8;
		//       iVar3 = FUN_00a1a2b0(pcVar11,iVar4);
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x20) = pcVar11 + (iVar4 + 4);
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x28) = pcVar11 + (iVar4 + iVar3 + 8);
		//       uVar10 = (ulong)*(uint *)(pcVar12 + 1);
		//       uVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_014539e0,uVar10);
		//       *(undefined8 *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x80) = uVar9;
		//       if (uVar10 == 0) {
		//         iVar3 = 5;
		//       }
		//       else {
		//         lVar16 = 0;
		//         uVar8 = 0x11;
		//         do {
		//           uVar15 = uVar8;
		//           uVar5 = FUN_00a1a2b0(pcVar12,uVar15 - 0xc);
		//           uVar6 = FUN_00a1a2b0(pcVar12,uVar15 - 8);
		//           uVar7 = FUN_00a1a2b0(pcVar12,uVar15 - 4);
		//           cVar1 = pcVar12[uVar15];
		//           lVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142fed8);
		//           FUN_006f7784(lVar13,0);
		//           *(undefined4 *)(lVar13 + 0x10) = uVar5;
		//           *(undefined4 *)(lVar13 + 0x14) = uVar6;
		//           *(undefined4 *)(lVar13 + 0x18) = uVar7;
		//           *(bool *)(lVar13 + 0x1c) = cVar1 != '\0';
		//           plVar17 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x80);
		//           if (plVar17 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar13 != 0) &&
		//              (lVar14 = FUN_0052cb94(lVar13,*(undefined8 *)(*plVar17 + 0x40)), lVar14 == 0)) {
		//             uVar9 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar9,0,0);
		//           }
		//           if (*(uint *)(plVar17 + 3) <= (uint)lVar16) {
		//             uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar9,0,0);
		//           }
		//           iVar3 = (uint)lVar16 + 1;
		//           plVar17[lVar16 + 4] = lVar13;
		//           lVar16 = (long)iVar3;
		//           uVar8 = uVar15 + 0xd;
		//         } while ((long)iVar3 < (long)uVar10);
		//         iVar3 = uVar15 + 1;
		//       }
		//       uVar8 = FUN_00a1a2b0(pcVar12,iVar3 + 2);
		//       uVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,(ulong)uVar8);
		//       lVar16 = *(long *)puVar2;
		//       *(undefined8 *)(*(long *)(lVar16 + 0xb8) + 0x78) = uVar9;
		//       lVar16 = *(long *)(lVar16 + 0xb8);
		//       if (uVar8 != 0) {
		//         lVar13 = 0;
		//         uVar15 = iVar3 + 6;
		//         do {
		//           lVar16 = *(long *)(lVar16 + 0x78);
		//           if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar16 + 0x18) <= (uint)lVar13) {
		//             uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar9,0,0);
		//           }
		//           *(ushort *)(lVar16 + lVar13 * 2 + 0x20) =
		//                CONCAT11(pcVar12[(int)(uVar15 + 1)],pcVar12[uVar15]);
		//           lVar13 = (long)(int)((uint)lVar13 + 1);
		//           lVar16 = *(long *)(*(long *)puVar2 + 0xb8);
		//           uVar15 = uVar15 + 2;
		//         } while (lVar13 < (long)(ulong)uVar8);
		//       }
		//       *(undefined1 *)(lVar16 + 0x90) = 1;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1DE8C
	internal void <AcknowledgeFinished>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass21_0$$<AcknowledgeFinished>b__0 @ 0xA1DE8C
		// // internal void <AcknowledgeFinished>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// int thunk_FUN_00a1ded4(void)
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
		//   int iVar16;
		//   int iVar17;
		//   int iVar18;
		//   undefined4 uVar19;
		//   uint uVar20;
		//   undefined8 uVar21;
		//   ulong uVar22;
		//   int iVar23;
		//   long lVar24;
		//   long lVar25;
		//   int iVar26;
		//   byte *pbVar27;
		//   int iVar28;
		//   uint unaff_w20;
		//   int unaff_w21;
		//   uint unaff_w22;
		//   uint unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long lVar29;
		//   int unaff_w26;
		//   long lVar30;
		//   long unaff_x27;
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
		// FUN_00a1ded4:
		//   bVar6 = FUN_00a1ba98(unaff_x25,unaff_w23);
		//   bVar7 = FUN_00a1ba98(unaff_x25);
		//   iVar16 = unaff_w26;
		//   if (bVar6 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((unaff_w22 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (unaff_x27 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(unaff_x25,unaff_w23);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar16 = FUN_00a19bf4(unaff_w23);
		//       iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = unaff_w23;
		//     iVar16 = unaff_w26 + 1;
		//   }
		//   iVar23 = *(int *)(unaff_x29 + -0x84);
		//   lVar24 = unaff_x24;
		//   iVar18 = unaff_w21;
		//   if (bVar7 == 6) {
		//     if ((iVar23 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w28 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(unaff_x25,unaff_w20);
		//       lVar25 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       iVar17 = FUN_00a19bf4(unaff_w20);
		//       iStack0000000000000034 = (uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w28 + 1;
		//     uStack0000000000000058 = unaff_w20;
		//   }
		//   else if (bVar6 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar25 = FUN_00a1be8c(unaff_x25,*(undefined8 *)(unaff_x29 + -0x58),iVar16,unaff_w21);
		//     }
		//     else {
		//       lVar25 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar25 != 0) {
		//         if (*(long *)(lVar25 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar29 = *(long *)(lVar25 + 0x28);
		//         iVar23 = *(int *)(*(long *)(lVar25 + 0x18) + 0x18);
		//         if (lVar29 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar25 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar29 = *(long *)(lVar25 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = unaff_w26 + *(int *)(*(long *)(lVar25 + 0x18) + 0x18);
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar18 = FUN_00bd47c8(lVar29,0);
		//             lVar25 = *(long *)(unaff_x29 + -0x60);
		//             iVar17 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             iVar23 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             iVar16 = 0;
		//             iStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         else {
		//           uVar15 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar29 + 0x18) <= (int)uVar15) break;
		//             lVar29 = *(long *)(lVar25 + 0x28);
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar30 = (long)(int)uVar15;
		//             if (*(uint *)(lVar29 + 0x18) <= uVar15) {
		//               uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar21,0,0);
		//             }
		//             uVar15 = uVar15 + 1;
		//             *(undefined1 *)(lVar30 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar29 + lVar30 + 0x20);
		//             lVar29 = *(long *)(lVar25 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         goto LAB_00a1e268;
		//       }
		//       pbVar27 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar27 = bVar6;
		//       bVar8 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar27;
		//       pbVar27[1] = bVar8;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar9 = FUN_00a1bc08(unaff_x25,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar9;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar5 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar9;
		//         if (uVar15 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar5 = true;
		//         }
		//         else {
		//           uVar20 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar20) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar5 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar20 < 0x31) {
		//               bVar5 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar5 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar5 = !bVar5;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar6) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar23 = 1;
		//     }
		//     else {
		//       iVar23 = 1;
		// LAB_00a1e268:
		//       bVar5 = false;
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar25 = FUN_00a1be8c(unaff_x25,unaff_x24,unaff_w28,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar25 = 0;
		//     }
		//     if (in_stack_00000068 == (byte *)0x0) {
		//       if (lVar25 == 0) {
		//         in_stack_00000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *in_stack_00000068 = bVar7;
		//         bVar6 = FUN_00a1bb50(unaff_x25,unaff_w20);
		//         in_stack_00000068[1] = bVar6;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//           bVar6 = FUN_00a1bc08(unaff_x25,unaff_w20,in_stack_00000060._4_4_);
		//           in_stack_00000068[2] = bVar6;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar15 < 3) {
		// LAB_00a1e978:
		//           bVar4 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar6 = FUN_00a19bf4(unaff_w20);
		//           in_stack_00000068[3] = bVar6;
		//           if (uVar15 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((unaff_w20 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((unaff_w20 + 0x9a & 0xffff) < 0x38) {
		//             bVar4 = true;
		//           }
		//           else {
		//             uVar20 = unaff_w20 >> 8 & 0xff;
		//             if (0x32 < uVar20) goto LAB_00a1e978;
		//             if ((unaff_w20 & 0xffff) < 0x309d) {
		//               bVar4 = 0x3098 < (unaff_w20 & 0xffff);
		//             }
		//             else {
		//               if (uVar20 < 0x31) {
		//                 bVar4 = (unaff_w20 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar4 = 0x2e < (unaff_w20 - 0x32d0 & 0xffff);
		//             }
		//             bVar4 = !bVar4;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar7) {
		//           uStack0000000000000058 = unaff_w20;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar25 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar29 = *(long *)(lVar25 + 0x28);
		//       iVar17 = unaff_w28 + *(int *)(*(long *)(lVar25 + 0x18) + 0x18);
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
		//           iVar17 = FUN_00bd47c8(lVar24,0);
		//           iVar23 = *(int *)(unaff_x29 + -0x84);
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           unaff_w28 = 0;
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar25 = unaff_x24;
		//           goto LAB_00a1eb94;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         in_stack_00000068 = (byte *)0x0;
		//         unaff_x25 = in_stack_00000090;
		//       }
		//       else {
		//         uVar15 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar29 + 0x18) <= (int)uVar15) break;
		//           lVar29 = *(long *)(lVar25 + 0x28);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar30 = (long)(int)uVar15;
		//           if (*(uint *)(lVar29 + 0x18) <= uVar15) {
		//             uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar21,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           in_stack_00000028[lVar30] = *(byte *)(lVar29 + lVar30 + 0x20);
		//           lVar29 = *(long *)(lVar25 + 0x28);
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         unaff_x25 = in_stack_00000090;
		//         in_stack_00000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       bVar4 = false;
		// LAB_00a1e2ac:
		//       iVar17 = unaff_w28 + 1;
		//     }
		//     iVar16 = iVar23 + iVar16;
		//     unaff_w28 = iVar17;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar23 = iVar16 - unaff_w21;
		//       while (iVar23 < 0 != SBORROW4(iVar16,unaff_w21)) {
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(lVar29,iVar16,0);
		//         cVar11 = FUN_00a1ba98(unaff_x25,uVar12);
		//         if (cVar11 != '\x01') break;
		//         cVar11 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar11 == '\0') {
		//           cVar11 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(lVar29,iVar16,0);
		//         cVar10 = FUN_00a1bc08(unaff_x25,uVar12,0);
		//         iVar16 = iVar16 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar10 + cVar11;
		//         iVar23 = iVar16 - unaff_w21;
		//       }
		//       if (iVar17 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = FUN_00bd4a18(unaff_x24,iVar17,0);
		//           cVar11 = FUN_00a1ba98(unaff_x25,uVar12);
		//           unaff_w28 = iVar17;
		//           if (cVar11 != '\x01') break;
		//           bVar6 = in_stack_00000068[2];
		//           if (bVar6 == 0) {
		//             bVar6 = 2;
		//             in_stack_00000068[2] = 2;
		//           }
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar12 = FUN_00bd4a18(unaff_x24,iVar17,0);
		//           cVar11 = FUN_00a1bc08(unaff_x25,uVar12,0);
		//           iVar23 = *(int *)(unaff_x29 + -0x68);
		//           in_stack_00000068[2] = cVar11 + bVar6;
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           iVar17 = iVar17 + 1;
		//           unaff_w28 = iVar17;
		//         } while (iVar17 < iVar23);
		//       }
		//     }
		//     pbVar27 = *(byte **)(unaff_x29 + -0x78);
		//     iVar17 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar27 - (uint)*in_stack_00000068 != 0) {
		//       return (uint)*pbVar27 - (uint)*in_stack_00000068;
		//     }
		//     if ((uint)pbVar27[1] - (uint)in_stack_00000068[1] != 0) {
		//       return (uint)pbVar27[1] - (uint)in_stack_00000068[1];
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     iVar23 = 1;
		//     lVar25 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar15 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar27[2] - (uint)in_stack_00000068[2] == 0)) {
		//       unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//       iVar17 = *(int *)(unaff_x29 + -0x68);
		//       iVar23 = 2;
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       lVar25 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar27[3] - (uint)in_stack_00000068[3] == 0) {
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar17 = *(int *)(unaff_x29 + -0x68);
		//         iVar23 = 3;
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         lVar25 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar5 ^ bVar4)) {
		//           iVar17 = *(int *)(unaff_x29 + -0x68);
		//           lVar25 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar5) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iVar23 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar23 = *(int *)(unaff_x29 + -0x84);
		//         iVar17 = *(int *)(unaff_x29 + -0x68);
		//         lVar25 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar5) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar20 = FUN_00a1a0c8(unaff_w20);
		//         puVar2 = PTR_DAT_01433cb0;
		//         iVar17 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar20) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar23 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar23 = 5;
		//           }
		//           iVar28 = 3;
		//           if (uVar15 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar28 = iVar23;
		//           }
		//           iVar23 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar23 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar15 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar1 = iVar23;
		//           }
		//           iVar26 = iVar28 - iVar1;
		//           if (iVar28 - iVar1 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (unaff_w20 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar19 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar19);
		//               uVar20 = FUN_00a1be04(unaff_w20 & 0xffff,uVar19);
		//               unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//               iVar23 = *(int *)(unaff_x29 + -0x84);
		//               lVar29 = *(long *)(unaff_x29 + -0x58);
		//               lVar25 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar15 ^ uVar20) & 1) == 0) goto LAB_00a1eb94;
		//               iVar26 = 1;
		//               if ((uVar15 & 1) != 0) {
		//                 iVar26 = -1;
		//               }
		//             }
		//             else {
		//               iVar26 = -1;
		//               if (uVar15 < 0x54) {
		//                 iVar26 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar26 = 1;
		//           if ((uVar15 & 1) != 0) {
		//             iVar26 = -1;
		//           }
		//         }
		//         lVar25 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar23 = 3;
		//         in_stack_00000020._4_4_ = iVar26;
		//       }
		//       else {
		//         lVar25 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar17 = *(int *)(unaff_x29 + -0x68);
		//         iVar23 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar27[3] - (uint)in_stack_00000068[3];
		//       }
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//       return -1;
		//     }
		//     iVar17 = *(int *)(unaff_x29 + -0x68);
		//     lVar25 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     iVar23 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       iVar23 = 2;
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar27[2] - (uint)in_stack_00000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   lVar25 = *(long *)(unaff_x29 + -0x60);
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//   iVar17 = *(int *)(unaff_x29 + -0x68);
		//   if (iVar23 != 5) goto LAB_00a1eb94;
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
		//   iVar23 = 4;
		//   iStack0000000000000034 = iVar18;
		//   if (!bVar5) {
		//     iVar23 = 5;
		//   }
		// LAB_00a1ec28:
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   lVar24 = unaff_x24;
		//   iVar18 = unaff_w21;
		// LAB_00a1eb94:
		//   unaff_w21 = iVar18;
		//   unaff_w26 = iVar16;
		//   unaff_x24 = lVar24;
		//   *(long *)(unaff_x29 + -0x60) = lVar25;
		//   *(long *)(unaff_x29 + -0x58) = lVar29;
		//   puVar2 = PTR_DAT_01433cb0;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   iVar28 = unaff_w28;
		//   if (unaff_w26 < unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a1c938(uVar12,unaff_w22);
		//     if ((uVar22 & 1) != 0) {
		//       lVar25 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = unaff_w26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   for (; iVar28 < iVar17; iVar28 = iVar28 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a1c938(uVar12,unaff_w22);
		//     if ((uVar22 & 1) == 0) {
		//       bVar5 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar5 = false;
		// LAB_00a1ec94:
		//   lVar24 = unaff_x24;
		//   unaff_w28 = iVar28;
		//   if (unaff_w21 <= unaff_w26) {
		//     lVar25 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar3 = 0;
		//     lVar29 = unaff_x27;
		//     iVar1 = iVar17;
		//     iVar18 = iStack0000000000000080;
		//     iVar16 = iStack0000000000000088;
		//     lVar30 = unaff_x27;
		// joined_r0x00a1ee3c:
		//     unaff_x27 = lVar3;
		//     if (lVar30 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = iVar23;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar1 <= iVar28) goto LAB_00a1efd8;
		//       lVar24 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w21 <= unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = iVar17;
		//   iVar16 = unaff_w26;
		//   iVar18 = unaff_w21;
		//   if (!bVar5) {
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     iVar1 = *(int *)(unaff_x29 + -0x68);
		//     lVar25 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar3 = unaff_x27;
		//     unaff_w28 = iStack000000000000004c;
		//     iVar17 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     lVar30 = lVar24;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = unaff_x27;
		//   if (*(int *)(unaff_x29 + -0x70) < unaff_w26) {
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     iVar17 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar28 < iVar17) {
		//       while( true ) {
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(lVar29,iVar16,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar14 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar13 != sVar14) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         iVar16 = iVar16 + 1;
		//         if ((iVar17 <= unaff_w28) || (unaff_w21 <= iVar16)) break;
		//       }
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     lVar25 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w28 != iVar17) && (lVar29 = *(long *)(unaff_x29 + -0x58), iVar16 != unaff_w21)) {
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       iVar17 = *(int *)(unaff_x29 + -0x70);
		//       iVar28 = unaff_w28 + -1;
		//       unaff_w26 = iVar16;
		//       do {
		//         unaff_w26 = unaff_w26 + -1;
		//         if (unaff_w26 <= iVar17) break;
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(lVar29,unaff_w26,0);
		//         cVar11 = FUN_00a1ba98(in_stack_00000090,uVar12);
		//       } while (cVar11 == '\x01');
		//       do {
		//         if (iVar28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//         cVar11 = FUN_00a1ba98(in_stack_00000090,uVar12);
		//         if (cVar11 != '\x01') goto LAB_00a1dcdc;
		//         iVar28 = iVar28 + -1;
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
		//     if (unaff_w21 <= unaff_w26) break;
		// LAB_00a1ee84:
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(lVar24,unaff_w26,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a19de8(uVar12);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a19de8(uVar12);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     uVar19 = FUN_00a1c494(in_stack_00000090,uVar12,uVar15);
		//     uVar20 = FUN_00a1bc08(in_stack_00000090,uVar19,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     uVar19 = FUN_00a1c494(in_stack_00000090,uVar12,uVar15);
		//     bVar6 = FUN_00a1bc08(in_stack_00000090,uVar19,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar20 & 0xff) - (uint)bVar6;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar24 = *(long *)(unaff_x29 + -0x58);
		//     iVar28 = iVar28 + 1;
		//     unaff_w26 = unaff_w26 + 1;
		//     if (iVar1 <= iVar28) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (unaff_w26 <= iVar17) goto LAB_00a1dd10;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar12 = FUN_00bd4a18(lVar29,unaff_w26,0);
		//   uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar12);
		//   if ((uVar22 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w26 = unaff_w26 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar17 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar17 < iVar28; iVar28 = iVar28 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar12);
		//     if ((uVar22 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = iVar16;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar23;
		//   uVar12 = FUN_00bd4a18(lVar29,unaff_w26,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar12,unaff_w22);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//   unaff_w20 = FUN_00a1c494(in_stack_00000090,uVar12,unaff_w22);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w28 = iVar28;
		//   if (in_stack_00000070._4_4_ != 0) {
		//     if (*(int *)(in_stack_00000050 + 0x28) < 0) {
		//       lVar25 = *(long *)(in_stack_00000050 + 0x30);
		//       *(long *)(unaff_x29 + -0x78) = lVar25;
		//       if (lVar25 != 0) goto LAB_00a1de4c;
		//       iVar23 = *(int *)(unaff_x29 + -0x84);
		//       iVar17 = *(int *)(unaff_x29 + -0x68);
		//       lVar25 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = unaff_w26 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//     uStack0000000000000078 =
		//          FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_,
		//                       unaff_w22);
		//   }
		//   *(undefined8 *)(unaff_x29 + -0x78) = 0;
		// LAB_00a1de4c:
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,unaff_w20);
		//   unaff_w23 = uStack0000000000000078;
		//   if (in_stack_00000060._4_4_ != 0) {
		//     if (-1 < (int)uStack0000000000000058) {
		//       unaff_w20 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,
		//                                unaff_w22);
		//       in_stack_00000068 = (byte *)0x0;
		//       unaff_x25 = in_stack_00000090;
		//       goto FUN_00a1ded4;
		//     }
		//     in_stack_00000068 = in_stack_00000028;
		//     unaff_x25 = in_stack_00000090;
		//     if (in_stack_00000028 != (byte *)0x0) goto FUN_00a1ded4;
		//     lVar25 = *(long *)(unaff_x29 + -0x60);
		//     iVar23 = *(int *)(unaff_x29 + -0x84);
		//     iVar17 = *(int *)(unaff_x29 + -0x68);
		//     in_stack_00000028 = (byte *)0x0;
		//     unaff_w28 = iVar28 + 1;
		//     iVar16 = unaff_w26;
		//     goto LAB_00a1ec28;
		//   }
		//   in_stack_00000068 = (byte *)0x0;
		//   unaff_x25 = in_stack_00000090;
		//   goto FUN_00a1ded4;
		// LAB_00a1efd8:
		//   lVar24 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; unaff_w26 < unaff_w21; unaff_w26 = unaff_w26 + 1) {
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = FUN_00bd4a18(lVar24,unaff_w26,0);
		//       lVar24 = *(long *)puVar2;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       uVar22 = FUN_00a19de8(uVar12);
		//       if ((uVar22 & 1) == 0) break;
		//       lVar24 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar1 <= iVar28) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//       lVar24 = *(long *)puVar2;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       uVar22 = FUN_00a19de8(uVar12);
		//       if ((uVar22 & 1) == 0) break;
		//       iVar28 = iVar28 + 1;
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
		//         if (iVar28 == iVar1) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (unaff_w26 == unaff_w21) {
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
		//   if (unaff_w26 == unaff_w21) {
		//     if (iVar28 != iVar1) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// }
	}

	// RVA: 0xA1E13C
	internal void <AcknowledgeFinished>b__1(AndroidJavaObject v) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass21_0$$<AcknowledgeFinished>b__1 @ 0xA1E13C
		// // internal void <AcknowledgeFinished>b__1(AndroidJavaObject v) { }
		//
		// int thunk_FUN_00a1e268(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   bool bVar5;
		//   byte bVar6;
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
		//   long lVar27;
		//   int unaff_w22;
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
		//   uint uStack0000000000000020;
		//   int iStack0000000000000024;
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
		// FUN_00a1e268:
		//   uVar14 = *(uint *)(unaff_x29 + -0x84);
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
		//       bVar6 = FUN_00a1bb50(unaff_x25,uStack0000000000000060);
		//       in_stack_00000068[1] = bVar6;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar14)) {
		//         bVar6 = FUN_00a1bc08(unaff_x25,uStack0000000000000060,iStack0000000000000064);
		//         in_stack_00000068[2] = bVar6;
		//       }
		//       lVar27 = *(long *)(unaff_x29 + -0x58);
		//       if (uVar14 < 3) {
		// LAB_00a1e978:
		//         uVar20 = 0;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         bVar6 = FUN_00a19bf4(uStack0000000000000060);
		//         in_stack_00000068[3] = bVar6;
		//         if (uVar14 < 4) goto LAB_00a1e978;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000060 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//         if ((uStack0000000000000060 + 0x9a & 0xffff) < 0x38) {
		//           uVar20 = 1;
		//         }
		//         else {
		//           uVar20 = uStack0000000000000060 >> 8 & 0xff;
		//           if (0x32 < uVar20) goto LAB_00a1e978;
		//           if ((uStack0000000000000060 & 0xffff) < 0x309d) {
		//             bVar5 = 0x3098 < (uStack0000000000000060 & 0xffff);
		//           }
		//           else {
		//             if (uVar20 < 0x31) {
		//               uVar20 = (uint)((uStack0000000000000060 & 0xffff) != 0x30fb);
		//               goto LAB_00a1e97c;
		//             }
		//             bVar5 = 0x2e < (uStack0000000000000060 - 0x32d0 & 0xffff);
		//           }
		//           uVar20 = (uint)!bVar5;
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
		//       uVar20 = 0;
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
		//       uVar20 = 0;
		//       uStack0000000000000058 = 0xffffffff;
		//       unaff_x25 = in_stack_00000090;
		//       in_stack_00000068 = in_stack_00000028;
		//     }
		//   }
		//   else {
		//     lVar27 = *(long *)(unaff_x29 + -0x58);
		//     uVar20 = 0;
		// LAB_00a1e2ac:
		//     iVar16 = unaff_w28 + 1;
		//   }
		//   unaff_w27 = unaff_w22 + unaff_w27;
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
		//         bVar6 = in_stack_00000068[2];
		//         if (bVar6 == 0) {
		//           bVar6 = 2;
		//           in_stack_00000068[2] = 2;
		//         }
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//         cVar10 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//         iVar15 = *(int *)(unaff_x29 + -0x68);
		//         in_stack_00000068[2] = cVar10 + bVar6;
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
		//       iStack0000000000000024 = (uint)pbVar26[2] - (uint)in_stack_00000068[2];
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
		//           bVar5 = true;
		//           goto LAB_00a1ec94;
		//         }
		//       }
		//       bVar5 = false;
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
		//              (iStack0000000000000024 == 0)) goto LAB_00a1efdc;
		//           goto LAB_00a1ee84;
		//         }
		//         goto LAB_00a1eb94;
		//       }
		//       *(int *)(unaff_x29 + -0x68) = iVar18;
		//       unaff_w27 = iVar28;
		//       iVar17 = unaff_w23;
		//       if (!bVar5) {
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
		//       if ((uStack0000000000000020 ^ uVar20) == 1) {
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if ((in_stack_00000018 & 0x100000000) != 0) {
		//           return -1;
		//         }
		//         iStack0000000000000024 = -1;
		//         if (uStack0000000000000020 != 0) {
		//           iStack0000000000000024 = 1;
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
		//       if (uStack0000000000000020 == 0) goto LAB_00a1eb94;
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
		//       iStack0000000000000024 = iVar25;
		//     }
		//     else {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       lVar23 = *(long *)(unaff_x29 + -0x80);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       iVar15 = 2;
		//       iStack0000000000000024 = (uint)pbVar26[3] - (uint)in_stack_00000068[3];
		//     }
		//     lVar27 = *(long *)(unaff_x29 + -0x58);
		//     if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//   }
		//   return -1;
		//   while( true ) {
		//     iStack0000000000000024 = 0;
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
		//     bVar6 = FUN_00a1bc08(in_stack_00000090,uVar19,iStack0000000000000064);
		//     iStack0000000000000024 = (uVar20 & 0xff) - (uint)bVar6;
		//     if (iStack0000000000000024 != 0) goto LAB_00a1efd8;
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
		//   bVar6 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   unaff_w19 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar6 == 6) {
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
		//   else if (bVar6 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,unaff_w23
		//                            );
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) != 0) {
		//       uStack0000000000000020 = 0;
		//       unaff_w22 = 1;
		//       unaff_x25 = in_stack_00000090;
		//       goto FUN_00a1e268;
		//     }
		//     if (lVar24 == 0) goto LAB_00a1e1f4;
		//     if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar27 = *(long *)(lVar24 + 0x28);
		//     unaff_w22 = *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//     if (lVar27 == 0) {
		//       if (*(long *)(unaff_x29 + -0x80) != 0) {
		//         *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         goto LAB_00a1e264;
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
		// LAB_00a1e264:
		//     uStack0000000000000020 = 0;
		//     unaff_x25 = in_stack_00000090;
		//     goto FUN_00a1e268;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar27 = *(long *)(unaff_x29 + -0x58);
		//   lVar23 = *(long *)(unaff_x29 + -0x80);
		//   iVar18 = *(int *)(unaff_x29 + -0x68);
		//   iVar16 = unaff_w28;
		//   if (iVar15 == 5) goto code_r0x00a1e09c;
		//   goto LAB_00a1eb94;
		// LAB_00a1e1f4:
		//   pbVar26 = *(byte **)(in_stack_00000050 + 0x18);
		//   *pbVar26 = bVar6;
		//   bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//   *(byte **)(unaff_x29 + -0x78) = pbVar26;
		//   pbVar26[1] = bVar7;
		//   if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//     uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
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
		//           uStack0000000000000020 = 1;
		//           goto LAB_00a1e748;
		//         }
		//         uVar20 = uStack0000000000000078 >> 8 & 0xff;
		//         if (uVar20 < 0x33) {
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar5 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar20 < 0x31) {
		//               uStack0000000000000020 = (uint)((uStack0000000000000078 & 0xffff) != 0x30fb);
		//               goto LAB_00a1e748;
		//             }
		//             bVar5 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           uStack0000000000000020 = (uint)!bVar5;
		//           goto LAB_00a1e748;
		//         }
		//       }
		//     }
		//   }
		//   uStack0000000000000020 = 0;
		// LAB_00a1e748:
		//   if (1 < bVar6) {
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//   }
		//   unaff_w22 = 1;
		//   unaff_x25 = in_stack_00000090;
		//   goto LAB_00a1e270;
		// code_r0x00a1e09c:
		//   bVar5 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar17 = 0;
		//   if (bVar5) {
		//     iVar17 = iStack0000000000000034;
		//   }
		//   if (!bVar5) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   iVar15 = 4;
		//   iStack0000000000000034 = iVar17;
		//   if (!bVar5) {
		//     iVar15 = 5;
		//   }
		//   goto LAB_00a1ec28;
		// LAB_00a1efd8:
		//   lVar27 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (iStack0000000000000024 != 0)) {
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
		//   if (iStack0000000000000024 != 0) goto LAB_00a1f11c;
		// LAB_00a1f0a8:
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       iStack0000000000000024 = 1;
		//     }
		//     else {
		//       iStack0000000000000024 = iStack0000000000000038 - iStack000000000000003c;
		//       if ((iStack0000000000000024 == 0) &&
		//          (iStack0000000000000024 = iStack0000000000000030 - iStack0000000000000034,
		//          iStack0000000000000024 == 0)) {
		//         if (unaff_w28 == iVar1) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (iVar28 == unaff_w23) {
		//           iStack0000000000000024 = 0;
		//           *in_stack_00000008 = 1;
		//         }
		//         else {
		//           iStack0000000000000024 = 0;
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     iStack0000000000000024 = -1;
		//   }
		// LAB_00a1f11c:
		//   if (iVar28 == unaff_w23) {
		//     if (unaff_w28 != iVar1) {
		//       iStack0000000000000024 = -1;
		//     }
		//   }
		//   else {
		//     iStack0000000000000024 = 1;
		//   }
		//   return iStack0000000000000024;
		// }
	}

	// RVA: 0xA1E1A0
	internal void <AcknowledgeFinished>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass21_0$$<AcknowledgeFinished>b__2 @ 0xA1E1A0
		// // internal void <AcknowledgeFinished>b__2(AndroidJavaObject e) { }
		//
		// void FUN_00a1e1a0(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}
}
