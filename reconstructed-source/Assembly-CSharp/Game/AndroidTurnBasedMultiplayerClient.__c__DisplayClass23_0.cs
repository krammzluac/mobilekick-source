// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4121 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass23_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass23_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public TurnBasedMatch match; // 0x18
	public string pendingParticipantId; // 0x20
	public Action<bool> callback; // 0x28
	public Action<AndroidJavaObject> <>9__1; // 0x30
	public Action<AndroidJavaObject> <>9__2; // 0x38

	// Methods

	// RVA: 0xA1A6E4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass23_0$$.ctor @ 0xA1A6E4
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a1a7c4) */
		//
		// void FUN_00a1a6e4(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 extraout_x1;
		//   undefined8 extraout_x1_00;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   undefined8 uVar4;
		//   char cStack000000000000000c;
		//
		//   if ((*(byte *)(unaff_x19 + 0xfbf) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014273e8);
		//     *(undefined1 *)(unaff_x19 + 0xfbf) = 1;
		//   }
		//   puVar1 = PTR_DAT_01439928;
		//   cStack000000000000000c = 0;
		//   lVar2 = *(long *)PTR_DAT_01439928;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   uVar4 = *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x88);
		//   cStack000000000000000c = '\0';
		//                     /* try { // try from 00a1a750 to 00a1a75f has its CatchHandler @ 00a1a7f4 */
		//   FUN_00b88950(uVar4,&stack0x0000000c,0);
		//   lVar2 = *(long *)puVar1;
		//   uVar3 = extraout_x1;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a1a774 to 00a1a78b has its CatchHandler @ 00a1a7f8 */
		//     FUN_005013d0();
		//     uVar3 = extraout_x1_00;
		//   }
		//   FUN_00a1a814(param_1,uVar3,param_3,param_4);
		//                     /* try { // try from 00a1a78c to 00a1a7a7 has its CatchHandler @ 00a1a7f0 */
		//   FUN_00a19724(param_1,param_2,param_3,param_4,param_5,param_6);
		//   if (cStack000000000000000c != '\0') {
		//     thunk_FUN_005529fc(uVar4,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1E570
	internal void <LeaveDuringTurn>b__0(Participant pendingParticipant, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass23_0$$<LeaveDuringTurn>b__0 @ 0xA1E570
		// // internal void <LeaveDuringTurn>b__0(Participant pendingParticipant, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1e570(void)
		//
		// {
		//   long lVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   bool bVar4;
		//   byte bVar5;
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
		//   undefined4 uVar18;
		//   uint uVar19;
		//   undefined8 uVar20;
		//   ulong uVar21;
		//   int in_w8;
		//   long lVar22;
		//   long lVar23;
		//   long lVar24;
		//   int iVar25;
		//   byte *in_x13;
		//   int iVar26;
		//   byte *pbVar27;
		//   int unaff_w23;
		//   long unaff_x24;
		//   long lVar28;
		//   int iVar29;
		//   uint unaff_w26;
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
		// code_r0x00a1e570:
		//   lVar24 = *(long *)(unaff_x29 + -0x80);
		//   iVar16 = *(int *)(unaff_x29 + -0x68);
		//   iVar15 = 2;
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   lVar22 = *(long *)(unaff_x29 + -0x60);
		//   lVar23 = unaff_x24;
		//   iVar17 = unaff_w23;
		//   if (in_w8 != 2) {
		//     if ((uint)in_x13[3] - (uint)in_stack_00000068[3] == 0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x80);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       iVar15 = 3;
		//       lVar22 = *(long *)(unaff_x29 + -0x60);
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       if (*(int *)(unaff_x29 + -0x84) != 3) {
		//         if ((uStack0000000000000020 ^ unaff_w26) == 1) {
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           lVar22 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           iStack0000000000000024 = -1;
		//           if (uStack0000000000000020 != 0) {
		//             iStack0000000000000024 = 1;
		//           }
		//           lVar24 = *(long *)(unaff_x29 + -0x80);
		//           iVar15 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         lVar22 = *(long *)(unaff_x29 + -0x60);
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         lVar24 = *(long *)(unaff_x29 + -0x80);
		//         iVar15 = *(int *)(unaff_x29 + -0x84);
		//         iVar16 = *(int *)(unaff_x29 + -0x68);
		//         if (uStack0000000000000020 != 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar14 = FUN_00a1a0c8(uStack0000000000000078);
		//           uVar19 = FUN_00a1a0c8(uStack0000000000000060);
		//           puVar2 = PTR_DAT_01433cb0;
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           if (((uVar14 ^ uVar19) & 1) == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar14 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//             iVar15 = 4;
		//             if (in_stack_00000070._4_4_ == 3) {
		//               iVar15 = 5;
		//             }
		//             iVar26 = 3;
		//             if (uVar14 == 0 && in_stack_00000070._4_4_ != 0) {
		//               iVar26 = iVar15;
		//             }
		//             iVar15 = 4;
		//             if (iStack0000000000000064 == 3) {
		//               iVar15 = 5;
		//             }
		//             iVar29 = 3;
		//             if (uVar14 == 0 && iStack0000000000000064 != 0) {
		//               iVar29 = iVar15;
		//             }
		//             iVar25 = iVar26 - iVar29;
		//             if (iVar26 - iVar29 == 0) {
		//               if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar14 = uStack0000000000000078 - 0x3041 & 0xffff;
		//               if (uVar14 < 0x54 == (uStack0000000000000060 - 0x3041 & 0xffff) < 0x54) {
		//                 if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar18 = *(undefined4 *)(unaff_x29 + -100);
		//                 uVar14 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar18);
		//                 uVar19 = FUN_00a1be04(uStack0000000000000060 & 0xffff,uVar18);
		//                 lVar24 = *(long *)(unaff_x29 + -0x80);
		//                 iVar15 = *(int *)(unaff_x29 + -0x84);
		//                 lVar22 = *(long *)(unaff_x29 + -0x60);
		//                 lVar28 = *(long *)(unaff_x29 + -0x58);
		//                 if (((uVar14 ^ uVar19) & 1) == 0) goto LAB_00a1eb94;
		//                 iVar25 = 1;
		//                 if ((uVar14 & 1) != 0) {
		//                   iVar25 = -1;
		//                 }
		//               }
		//               else {
		//                 iVar25 = -1;
		//                 if (uVar14 < 0x54) {
		//                   iVar25 = 1;
		//                 }
		//               }
		//             }
		//           }
		//           else {
		//             iVar25 = 1;
		//             if ((uVar14 & 1) != 0) {
		//               iVar25 = -1;
		//             }
		//           }
		//           lVar22 = *(long *)(unaff_x29 + -0x60);
		//           lVar24 = *(long *)(unaff_x29 + -0x80);
		//           iVar15 = 3;
		//           iStack0000000000000024 = iVar25;
		//           goto LAB_00a1e5bc;
		//         }
		//       }
		//     }
		//     else {
		//       lVar22 = *(long *)(unaff_x29 + -0x60);
		//       lVar24 = *(long *)(unaff_x29 + -0x80);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       iVar15 = 2;
		//       iStack0000000000000024 = (uint)in_x13[3] - (uint)in_stack_00000068[3];
		// LAB_00a1e5bc:
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//     }
		//   }
		// LAB_00a1eb94:
		//   unaff_w23 = iVar17;
		//   iVar29 = unaff_w27;
		//   unaff_x24 = lVar23;
		//   *(long *)(unaff_x29 + -0x60) = lVar22;
		//   *(long *)(unaff_x29 + -0x58) = lVar28;
		//   puVar2 = PTR_DAT_01433cb0;
		//   uVar14 = *(uint *)(unaff_x29 + -100);
		//   iVar26 = unaff_w28;
		//   if (iVar29 < unaff_w23) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar29,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,uVar14);
		//     if ((uVar21 & 1) == 0) goto LAB_00a1ec34;
		//     lVar22 = *(long *)(unaff_x29 + -0x60);
		//     unaff_w27 = iVar29 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar26 < iVar16; iVar26 = iVar26 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,uVar14);
		//     if ((uVar21 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   lVar23 = unaff_x24;
		//   unaff_w28 = iVar26;
		//   if (unaff_w23 <= iVar29) {
		//     lVar22 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar3 = 0;
		//     lVar28 = lVar24;
		//     iVar25 = iVar16;
		//     iVar17 = iStack0000000000000080;
		//     unaff_w27 = iStack0000000000000088;
		//     lVar1 = lVar24;
		// joined_r0x00a1ee3c:
		//     lVar24 = lVar3;
		//     if (lVar1 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = iVar15;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar25 <= iVar26) goto LAB_00a1efd8;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w23 <= iVar29) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar14 = *(uint *)(unaff_x29 + -100), (uVar14 >> 1 & 1) != 0)) ||
		//          (iStack0000000000000024 == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = iVar16;
		//   unaff_w27 = iVar29;
		//   iVar17 = unaff_w23;
		//   if (!bVar4) {
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     iVar25 = *(int *)(unaff_x29 + -0x68);
		//     lVar22 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar3 = lVar24;
		//     unaff_w28 = iStack000000000000004c;
		//     iVar16 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     lVar1 = lVar23;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = lVar24;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar29) {
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar26 < iVar16) {
		//       while( true ) {
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(lVar28,unaff_w27,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar12 != sVar13) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         unaff_w27 = unaff_w27 + 1;
		//         if ((iVar16 <= unaff_w28) || (unaff_w23 <= unaff_w27)) break;
		//       }
		//     }
		//     lVar24 = *(long *)(unaff_x29 + -0x80);
		//     lVar22 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w28 != iVar16) && (lVar28 = *(long *)(unaff_x29 + -0x58), unaff_w27 != unaff_w23)) {
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       iVar16 = *(int *)(unaff_x29 + -0x70);
		//       iVar26 = unaff_w28 + -1;
		//       iVar29 = unaff_w27;
		//       do {
		//         iVar29 = iVar29 + -1;
		//         if (iVar29 <= iVar16) break;
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar28,iVar29,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       } while (cVar10 == '\x01');
		//       do {
		//         if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//         iVar26 = iVar26 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   goto LAB_00a1dda4;
		//   while( true ) {
		//     iStack0000000000000024 = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     iStack0000000000000064 = 0;
		//     if (unaff_w23 <= iVar29) break;
		// LAB_00a1ee84:
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar23,iVar29,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a19de8(uVar11);
		//     if ((uVar21 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a19de8(uVar11);
		//     if ((uVar21 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar29,0);
		//     uVar18 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     uVar19 = FUN_00a1bc08(in_stack_00000090,uVar18,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//     uVar18 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar18,iStack0000000000000064);
		//     iStack0000000000000024 = (uVar19 & 0xff) - (uint)bVar5;
		//     if (iStack0000000000000024 != 0) goto LAB_00a1efd8;
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		//     iVar26 = iVar26 + 1;
		//     iVar29 = iVar29 + 1;
		//     if (iVar25 <= iVar26) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (iVar29 <= iVar16) goto LAB_00a1dd10;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar28,iVar29,0);
		//   uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar21 & 1) != 0) goto LAB_00a1dd10;
		//   iVar29 = iVar29 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar16 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar16 < iVar26; iVar26 = iVar26 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//     uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar21 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   uVar14 = *(uint *)(unaff_x29 + -100);
		//   lVar24 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar15;
		//   uVar11 = FUN_00bd4a18(lVar28,iVar29,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//   uStack0000000000000060 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w28 = iVar26;
		//   if (in_stack_00000070._4_4_ == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_
		//                         ,uVar14);
		//       goto LAB_00a1de48;
		//     }
		//     lVar22 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar22;
		//     if (lVar22 == 0) {
		//       lVar22 = *(long *)(unaff_x29 + -0x60);
		//       iVar15 = *(int *)(unaff_x29 + -0x84);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w27 = iVar29 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   iStack0000000000000064 = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000060);
		//   unaff_w27 = iVar29;
		//   if (iStack0000000000000064 == 0) {
		//     in_stack_00000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     in_stack_00000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar22 = *(long *)(unaff_x29 + -0x60);
		//       iVar15 = *(int *)(unaff_x29 + -0x84);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = iVar26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uStack0000000000000060 =
		//          FUN_00a1c704(in_stack_00000090,uStack0000000000000058,iStack0000000000000064,uVar14);
		//     in_stack_00000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar14 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar29 - iStack000000000000008c;
		//       if (lVar24 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar14 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar22 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar22 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar22 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar22);
		//       }
		//       iVar15 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar14 & 0xff) << (ulong)(iVar15 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     unaff_w27 = iVar29 + 1;
		//   }
		//   iVar15 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((iVar15 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar26 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar14 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000060);
		//       lVar22 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar22 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar22 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar22);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000060);
		//       iStack0000000000000034 = (uVar14 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     iVar26 = iVar26 + 1;
		//     uStack0000000000000058 = uStack0000000000000060;
		//   }
		//   else if (bVar5 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar22 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,unaff_w23
		//                            );
		//     }
		//     else {
		//       lVar22 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar22 != 0) {
		//         if (*(long *)(lVar22 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar28 = *(long *)(lVar22 + 0x28);
		//         iVar15 = *(int *)(*(long *)(lVar22 + 0x18) + 0x18);
		//         if (lVar28 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             lVar24 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar22 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar28 = *(long *)(lVar22 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = iVar29 + *(int *)(*(long *)(lVar22 + 0x18) + 0x18);
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar17 = FUN_00bd47c8(lVar28,0);
		//             lVar22 = *(long *)(unaff_x29 + -0x60);
		//             iVar16 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             iVar15 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             unaff_w27 = 0;
		//             iStack0000000000000080 = unaff_w23;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar14 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar28 + 0x18) <= (int)uVar14) break;
		//             lVar28 = *(long *)(lVar22 + 0x28);
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar24 = (long)(int)uVar14;
		//             if (*(uint *)(lVar28 + 0x18) <= uVar14) {
		//               uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar20,0,0);
		//             }
		//             uVar14 = uVar14 + 1;
		//             *(undefined1 *)(lVar24 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar28 + lVar24 + 0x20);
		//             lVar28 = *(long *)(lVar22 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto FUN_00a1e268;
		//       }
		//       pbVar27 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar27 = bVar5;
		//       bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar27;
		//       pbVar27[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         uStack0000000000000020 = 0;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//         if (uVar14 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           uStack0000000000000020 = 1;
		//         }
		//         else {
		//           uVar19 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar19) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar19 < 0x31) {
		//               uStack0000000000000020 = (uint)((uStack0000000000000078 & 0xffff) != 0x30fb);
		//               goto LAB_00a1e748;
		//             }
		//             bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           uStack0000000000000020 = (uint)!bVar4;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar5) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar15 = 1;
		//     }
		//     else {
		//       iVar15 = 1;
		// FUN_00a1e268:
		//       uStack0000000000000020 = 0;
		//       uVar14 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (iStack0000000000000064 == 0) {
		//       lVar22 = FUN_00a1be8c(in_stack_00000090,unaff_x24,iVar26,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar22 = 0;
		//     }
		//     if (in_stack_00000068 == (byte *)0x0) {
		//       if (lVar22 == 0) {
		//         in_stack_00000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *in_stack_00000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000060);
		//         in_stack_00000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar14)) {
		//           bVar5 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000060,iStack0000000000000064);
		//           in_stack_00000068[2] = bVar5;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar14 < 3) {
		// LAB_00a1e978:
		//           unaff_w26 = 0;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar5 = FUN_00a19bf4(uStack0000000000000060);
		//           in_stack_00000068[3] = bVar5;
		//           if (uVar14 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uStack0000000000000060 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uStack0000000000000060 + 0x9a & 0xffff) < 0x38) {
		//             unaff_w26 = 1;
		//           }
		//           else {
		//             uVar19 = uStack0000000000000060 >> 8 & 0xff;
		//             if (0x32 < uVar19) goto LAB_00a1e978;
		//             if ((uStack0000000000000060 & 0xffff) < 0x309d) {
		//               bVar4 = 0x3098 < (uStack0000000000000060 & 0xffff);
		//             }
		//             else {
		//               if (uVar19 < 0x31) {
		//                 unaff_w26 = (uint)((uStack0000000000000060 & 0xffff) != 0x30fb);
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar4 = 0x2e < (uStack0000000000000060 - 0x32d0 & 0xffff);
		//             }
		//             unaff_w26 = (uint)!bVar4;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           uStack0000000000000058 = uStack0000000000000060;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar22 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar28 = *(long *)(lVar22 + 0x28);
		//       unaff_w28 = iVar26 + *(int *)(*(long *)(lVar22 + 0x18) + 0x18);
		//       if (lVar28 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar22 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar23 = *(long *)(lVar22 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = iVar26 + *(int *)(*(long *)(lVar22 + 0x18) + 0x18);
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar16 = FUN_00bd47c8(lVar23,0);
		//           iVar15 = *(int *)(unaff_x29 + -0x84);
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           lVar24 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar22 = unaff_x24;
		//           unaff_w28 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		//         unaff_w26 = 0;
		//         in_stack_00000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar14 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar28 + 0x18) <= (int)uVar14) break;
		//           lVar28 = *(long *)(lVar22 + 0x28);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar24 = (long)(int)uVar14;
		//           if (*(uint *)(lVar28 + 0x18) <= uVar14) {
		//             uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar20,0,0);
		//           }
		//           uVar14 = uVar14 + 1;
		//           in_stack_00000028[lVar24] = *(byte *)(lVar28 + lVar24 + 0x20);
		//           lVar28 = *(long *)(lVar22 + 0x28);
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		//         unaff_w26 = 0;
		//         uStack0000000000000058 = 0xffffffff;
		//         in_stack_00000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       unaff_w26 = 0;
		// LAB_00a1e2ac:
		//       unaff_w28 = iVar26 + 1;
		//     }
		//     unaff_w27 = iVar15 + unaff_w27;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar15 = unaff_w27 - unaff_w23;
		//       while (iVar15 < 0 != SBORROW4(unaff_w27,unaff_w23)) {
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar28,unaff_w27,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar28,unaff_w27,0);
		//         cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//         unaff_w27 = unaff_w27 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar15 = unaff_w27 - unaff_w23;
		//       }
		//       if (unaff_w28 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           if (cVar10 != '\x01') break;
		//           bVar5 = in_stack_00000068[2];
		//           if (bVar5 == 0) {
		//             bVar5 = 2;
		//             in_stack_00000068[2] = 2;
		//           }
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//           iVar15 = *(int *)(unaff_x29 + -0x68);
		//           in_stack_00000068[2] = cVar10 + bVar5;
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           unaff_w28 = unaff_w28 + 1;
		//         } while (unaff_w28 < iVar15);
		//       }
		//     }
		//     in_x13 = *(byte **)(unaff_x29 + -0x78);
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*in_x13 - (uint)*in_stack_00000068 != 0) {
		//       return (uint)*in_x13 - (uint)*in_stack_00000068;
		//     }
		//     if ((uint)in_x13[1] - (uint)in_stack_00000068[1] != 0) {
		//       return (uint)in_x13[1] - (uint)in_stack_00000068[1];
		//     }
		//     lVar24 = *(long *)(unaff_x29 + -0x80);
		//     iVar15 = 1;
		//     lVar22 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar14 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)in_x13[2] - (uint)in_stack_00000068[2] == 0)) goto LAB_00a1e56c;
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     lVar22 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     iVar15 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       iVar15 = 2;
		//     }
		//     lVar24 = *(long *)(unaff_x29 + -0x80);
		//     iStack0000000000000024 = (uint)in_x13[2] - (uint)in_stack_00000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   lVar22 = *(long *)(unaff_x29 + -0x60);
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   lVar24 = *(long *)(unaff_x29 + -0x80);
		//   iVar16 = *(int *)(unaff_x29 + -0x68);
		//   unaff_w28 = iVar26;
		//   if (iVar15 != 5) goto LAB_00a1eb94;
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar17 = 0;
		//   if (bVar4) {
		//     iVar17 = iStack0000000000000034;
		//   }
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   iVar15 = 4;
		//   iStack0000000000000034 = iVar17;
		//   if (!bVar4) {
		//     iVar15 = 5;
		//   }
		// LAB_00a1ec28:
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   lVar23 = unaff_x24;
		//   iVar17 = unaff_w23;
		//   goto LAB_00a1eb94;
		// LAB_00a1e56c:
		//   in_w8 = *(int *)(unaff_x29 + -0x84);
		//   goto code_r0x00a1e570;
		// LAB_00a1efd8:
		//   lVar23 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (iStack0000000000000024 != 0)) {
		//     for (; iVar29 < unaff_w23; iVar29 = iVar29 + 1) {
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar23,iVar29,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) break;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar25 <= iVar26) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) break;
		//       iVar26 = iVar26 + 1;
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
		//         if (iVar26 == iVar25) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (iVar29 == unaff_w23) {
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
		//   if (iVar29 == unaff_w23) {
		//     if (iVar26 != iVar25) {
		//       iStack0000000000000024 = -1;
		//     }
		//   }
		//   else {
		//     iStack0000000000000024 = 1;
		//   }
		//   return iStack0000000000000024;
		// }
	}

	// RVA: 0xA1E830
	internal void <LeaveDuringTurn>b__1(AndroidJavaObject v) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass23_0$$<LeaveDuringTurn>b__1 @ 0xA1E830
		// // internal void <LeaveDuringTurn>b__1(AndroidJavaObject v) { }
		//
		// int FUN_00a1e830(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   bool bVar3;
		//   bool bVar4;
		//   byte bVar5;
		//   byte bVar6;
		//   byte bVar7;
		//   undefined1 uVar8;
		//   char cVar9;
		//   char cVar10;
		//   undefined2 uVar11;
		//   short sVar12;
		//   short sVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   int iVar16;
		//   uint uVar17;
		//   undefined4 uVar18;
		//   undefined8 uVar19;
		//   ulong uVar20;
		//   long lVar21;
		//   long in_x9;
		//   int in_w10;
		//   int iVar22;
		//   byte *pbVar23;
		//   int unaff_w20;
		//   int unaff_w21;
		//   int iVar24;
		//   long lVar25;
		//   long unaff_x24;
		//   long lVar26;
		//   long unaff_x25;
		//   long lVar27;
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
		//   int in_stack_00000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		// code_r0x00a1e830:
		//   *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//   iStack000000000000008c = 0;
		//   lVar25 = unaff_x24;
		//   iVar16 = unaff_w28;
		// LAB_00a1eb94:
		//   iVar24 = unaff_w21;
		//   iVar22 = unaff_w27;
		//   unaff_x24 = lVar25;
		//   *(long *)(unaff_x29 + -0x60) = param_1;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x25;
		//   puVar2 = PTR_DAT_01433cb0;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   unaff_w28 = iVar16;
		//   lVar25 = unaff_x24;
		//   unaff_w21 = iVar24;
		//   if (iVar22 < iVar24) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar22,0);
		//     lVar21 = *(long *)puVar2;
		//     if (((*(byte *)(lVar21 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar21 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar21);
		//     }
		//     uVar20 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar20 & 1) == 0) goto LAB_00a1ec34;
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     unaff_w27 = iVar22 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; unaff_w28 < unaff_w20; unaff_w28 = unaff_w28 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     lVar21 = *(long *)puVar2;
		//     if (((*(byte *)(lVar21 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar21 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar21);
		//     }
		//     uVar20 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar20 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   iVar16 = unaff_w28;
		//   if (iVar24 <= iVar22) {
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar26 = 0;
		//     unaff_x25 = in_x9;
		//     iVar1 = unaff_w20;
		//     unaff_w21 = iStack0000000000000080;
		//     unaff_w27 = in_stack_00000088;
		//     lVar21 = in_x9;
		// joined_r0x00a1ee3c:
		//     in_x9 = lVar26;
		//     if (lVar21 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = in_w10;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar1 <= unaff_w28) goto LAB_00a1efd8;
		//       lVar25 = *(long *)(unaff_x29 + -0x58);
		//       if ((((iVar24 <= iVar22) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = unaff_w20;
		//   unaff_w27 = iVar22;
		//   if (!bVar4) {
		//     lVar25 = *(long *)(unaff_x29 + -0x60);
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     iVar1 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar26 = in_x9;
		//     iVar16 = iStack000000000000004c;
		//     unaff_w20 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     lVar21 = lVar25;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = in_x9;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar22) {
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     if (unaff_w28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if (unaff_w28 < unaff_w20) {
		//       while( true ) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(unaff_x25,unaff_w27,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//         if (sVar12 != sVar13) break;
		//         iVar16 = iVar16 + 1;
		//         unaff_w27 = unaff_w27 + 1;
		//         if ((unaff_w20 <= iVar16) || (iVar24 <= unaff_w27)) break;
		//       }
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((iVar16 != unaff_w20) && (unaff_x25 = *(long *)(unaff_x29 + -0x58), unaff_w27 != iVar24)) {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       iVar1 = *(int *)(unaff_x29 + -0x70);
		//       unaff_w28 = iVar16 + -1;
		//       iVar22 = unaff_w27;
		//       do {
		//         iVar22 = iVar22 + -1;
		//         if (iVar22 <= iVar1) break;
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,iVar22,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       } while (cVar10 == '\x01');
		//       do {
		//         if (unaff_w28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//         unaff_w28 = unaff_w28 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   goto LAB_00a1dda4;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if (iVar24 <= iVar22) break;
		// LAB_00a1ee84:
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar25,iVar22,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar20 = FUN_00a19de8(uVar11);
		//     if ((uVar20 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar20 = FUN_00a19de8(uVar11);
		//     if ((uVar20 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar22,0);
		//     uVar18 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//     uVar14 = FUN_00a1bc08(in_stack_00000090,uVar18,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     uVar18 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar18,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar14 & 0xff) - (uint)bVar5;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar25 = *(long *)(unaff_x29 + -0x58);
		//     unaff_w28 = unaff_w28 + 1;
		//     iVar22 = iVar22 + 1;
		//     if (iVar1 <= unaff_w28) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (iVar22 <= iVar1) goto LAB_00a1dd10;
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar22,0);
		//   uVar20 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar20 & 1) != 0) goto LAB_00a1dd10;
		//   iVar22 = iVar22 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar1 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar1 < unaff_w28; unaff_w28 = unaff_w28 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//     uVar20 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar20 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = iVar16;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = in_w10;
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar22,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//   uVar14 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   if (in_stack_00000070._4_4_ == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_
		//                         ,uVar15);
		//       goto LAB_00a1de48;
		//     }
		//     lVar21 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar21;
		//     if (lVar21 == 0) {
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       in_w10 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w27 = iVar22 + 1;
		//       iVar16 = unaff_w28;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar14);
		//   unaff_w27 = iVar22;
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
		//     uVar14 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,uVar15);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar15 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar22 - iStack000000000000008c;
		//       if (in_x9 != 0) {
		//         iStack0000000000000038 = in_stack_00000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar21 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar21 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar21 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar21);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     unaff_w27 = iVar22 + 1;
		//   }
		//   in_w10 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((in_w10 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w28 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//       lVar21 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar21 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar21 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar21);
		//       }
		//       iVar16 = FUN_00a19bf4(uVar14);
		//       iStack0000000000000034 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w28 + 1;
		//     uStack0000000000000058 = uVar14;
		//   }
		//   else if (bVar5 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar21 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,iVar24);
		//     }
		//     else {
		//       lVar21 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar21 != 0) {
		//         if (*(long *)(lVar21 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar26 = *(long *)(lVar21 + 0x28);
		//         iVar16 = *(int *)(*(long *)(lVar21 + 0x18) + 0x18);
		//         if (lVar26 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) goto LAB_00a1e7cc;
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar15 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar26 + 0x18) <= (int)uVar15) break;
		//             lVar26 = *(long *)(lVar21 + 0x28);
		//             if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar27 = (long)(int)uVar15;
		//             if (*(uint *)(lVar26 + 0x18) <= uVar15) {
		//               uVar19 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar19,0,0);
		//             }
		//             uVar15 = uVar15 + 1;
		//             *(undefined1 *)(lVar27 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar26 + lVar27 + 0x20);
		//             lVar26 = *(long *)(lVar21 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto FUN_00a1e268;
		//       }
		//       pbVar23 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar23 = bVar5;
		//       bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar23;
		//       pbVar23[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar4 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//         if (uVar15 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar4 = true;
		//         }
		//         else {
		//           uVar17 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar17) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar17 < 0x31) {
		//               bVar4 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar4 = !bVar4;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar5) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = 1;
		// FUN_00a1e268:
		//       bVar4 = false;
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar21 = FUN_00a1be8c(in_stack_00000090,unaff_x24,unaff_w28,*(undefined4 *)(unaff_x29 + -0x68)
		//                            );
		//     }
		//     else {
		//       lVar21 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar21 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//         pbStack0000000000000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//           bVar5 = FUN_00a1bc08(in_stack_00000090,uVar14,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar5;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar15 < 3) {
		// LAB_00a1e978:
		//           bVar3 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar5 = FUN_00a19bf4(uVar14);
		//           pbStack0000000000000068[3] = bVar5;
		//           if (uVar15 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//             bVar3 = true;
		//           }
		//           else {
		//             uVar17 = uVar14 >> 8 & 0xff;
		//             if (0x32 < uVar17) goto LAB_00a1e978;
		//             if ((uVar14 & 0xffff) < 0x309d) {
		//               bVar3 = 0x3098 < (uVar14 & 0xffff);
		//             }
		//             else {
		//               if (uVar17 < 0x31) {
		//                 bVar3 = (uVar14 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar3 = 0x2e < (uVar14 - 0x32d0 & 0xffff);
		//             }
		//             bVar3 = !bVar3;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           uStack0000000000000058 = uVar14;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar21 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar26 = *(long *)(lVar21 + 0x28);
		//       iVar22 = unaff_w28 + *(int *)(*(long *)(lVar21 + 0x18) + 0x18);
		//       if (lVar26 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar21 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar25 = *(long *)(lVar21 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = unaff_w28 + *(int *)(*(long *)(lVar21 + 0x18) + 0x18);
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w20 = FUN_00bd47c8(lVar25,0);
		//           in_w10 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           param_1 = unaff_x24;
		//           iVar16 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar26 + 0x18) <= (int)uVar15) break;
		//           lVar26 = *(long *)(lVar21 + 0x28);
		//           if (lVar26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar27 = (long)(int)uVar15;
		//           if (*(uint *)(lVar26 + 0x18) <= uVar15) {
		//             uVar19 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar19,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           in_stack_00000028[lVar27] = *(byte *)(lVar26 + lVar27 + 0x20);
		//           lVar26 = *(long *)(lVar21 + 0x28);
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       bVar3 = false;
		// LAB_00a1e2ac:
		//       iVar22 = unaff_w28 + 1;
		//     }
		//     unaff_w27 = iVar16 + unaff_w27;
		//     unaff_w28 = iVar22;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar16 = unaff_w27 - iVar24;
		//       while (iVar16 < 0 != SBORROW4(unaff_w27,iVar24)) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,unaff_w27,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,unaff_w27,0);
		//         cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//         unaff_w27 = unaff_w27 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar16 = unaff_w27 - iVar24;
		//       }
		//       if (iVar22 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar22,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           unaff_w28 = iVar22;
		//           if (cVar10 != '\x01') break;
		//           bVar5 = pbStack0000000000000068[2];
		//           if (bVar5 == 0) {
		//             bVar5 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar22,0);
		//           cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar5;
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           iVar22 = iVar22 + 1;
		//           unaff_w28 = iVar22;
		//         } while (iVar22 < iVar16);
		//       }
		//     }
		//     pbVar23 = *(byte **)(unaff_x29 + -0x78);
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar23 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar23 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar23[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar23[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     in_w10 = 1;
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     iVar16 = unaff_w28;
		//     if (uVar15 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar23[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       in_x9 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_w10 = 2;
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       param_1 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar23[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 3;
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//           param_1 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar4) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           in_w10 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         in_w10 = *(int *)(unaff_x29 + -0x84);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar17 = FUN_00a1a0c8(uVar14);
		//         puVar2 = PTR_DAT_01433cb0;
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar17) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar22 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar22 = 5;
		//           }
		//           iVar24 = 3;
		//           if (uVar15 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar24 = iVar22;
		//           }
		//           iVar22 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar22 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar15 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar1 = iVar22;
		//           }
		//           iVar22 = iVar24 - iVar1;
		//           if (iVar24 - iVar1 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar18 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar18);
		//               uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar18);
		//               in_x9 = *(long *)(unaff_x29 + -0x80);
		//               in_w10 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//               param_1 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar15 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//               iVar22 = 1;
		//               if ((uVar15 & 1) != 0) {
		//                 iVar22 = -1;
		//               }
		//             }
		//             else {
		//               iVar22 = -1;
		//               if (uVar15 < 0x54) {
		//                 iVar22 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar22 = 1;
		//           if ((uVar15 & 1) != 0) {
		//             iVar22 = -1;
		//           }
		//         }
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         in_w10 = 3;
		//         in_stack_00000020._4_4_ = iVar22;
		//       }
		//       else {
		//         param_1 = *(long *)(unaff_x29 + -0x60);
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar23[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     param_1 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     in_w10 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       in_w10 = 2;
		//     }
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar23[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   param_1 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		//   unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//   iVar16 = unaff_w28;
		//   if (in_w10 != 5) goto LAB_00a1eb94;
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar16 = 0;
		//   if (bVar4) {
		//     iVar16 = iStack0000000000000034;
		//   }
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   in_w10 = 4;
		//   iStack0000000000000034 = iVar16;
		//   if (!bVar4) {
		//     in_w10 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   iVar16 = unaff_w28;
		//   goto LAB_00a1eb94;
		// LAB_00a1e7cc:
		//   in_x9 = *(long *)(unaff_x29 + -0x58);
		//   if (*(long *)(lVar21 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   unaff_x25 = *(long *)(lVar21 + 0x20);
		//   uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//   in_stack_00000088 = iVar22 + *(int *)(*(long *)(lVar21 + 0x18) + 0x18);
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   unaff_w21 = FUN_00bd47c8(unaff_x25,0);
		//   param_1 = *(long *)(unaff_x29 + -0x60);
		//   unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//   iStack0000000000000084 = iStack000000000000008c;
		//   in_w10 = *(int *)(unaff_x29 + -0x84);
		//   unaff_w27 = 0;
		//   iStack0000000000000080 = iVar24;
		//   goto code_r0x00a1e830;
		// LAB_00a1efd8:
		//   lVar25 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; iVar22 < iVar24; iVar22 = iVar22 + 1) {
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar25,iVar22,0);
		//       lVar25 = *(long *)puVar2;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       uVar20 = FUN_00a19de8(uVar11);
		//       if ((uVar20 & 1) == 0) break;
		//       lVar25 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar1 <= unaff_w28) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//       lVar25 = *(long *)puVar2;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       uVar20 = FUN_00a19de8(uVar11);
		//       if ((uVar20 & 1) == 0) break;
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
		//         if (iVar22 == iVar24) {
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
		//   if (iVar22 == iVar24) {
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

	// RVA: 0xA1E894
	internal void <LeaveDuringTurn>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass23_0$$<LeaveDuringTurn>b__2 @ 0xA1E894
		// // internal void <LeaveDuringTurn>b__2(AndroidJavaObject e) { }
		//
		// int FUN_00a1e894(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined *puVar2;
		//   bool bVar3;
		//   bool bVar4;
		//   byte bVar5;
		//   byte bVar6;
		//   byte bVar7;
		//   undefined1 uVar8;
		//   char cVar9;
		//   char cVar10;
		//   undefined2 uVar11;
		//   short sVar12;
		//   short sVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   int iVar16;
		//   int iVar17;
		//   int iVar18;
		//   uint uVar19;
		//   undefined4 uVar20;
		//   undefined8 uVar21;
		//   ulong uVar22;
		//   long lVar23;
		//   long lVar24;
		//   int in_w10;
		//   int iVar25;
		//   byte *pbVar26;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   long lVar27;
		//   long unaff_x24;
		//   long unaff_x25;
		//   int iVar28;
		//   long lVar29;
		//   int unaff_w27;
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
		//   undefined8 in_stack_00000040;
		//   int iStack0000000000000048;
		//   int iStack000000000000004c;
		//   long in_stack_00000050;
		//   uint in_stack_00000058;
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
		// code_r0x00a1e894:
		//   uVar20 = *(undefined4 *)(unaff_x29 + -0x6c);
		//   *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//   lVar24 = *(long *)(unaff_x29 + -0x80);
		//   iStack000000000000005c = 0;
		//   iVar17 = 0;
		//   iVar18 = unaff_w21;
		// LAB_00a1eb94:
		//   unaff_w21 = iVar18;
		//   iVar28 = unaff_w27;
		//   lVar27 = unaff_x22;
		//   *(long *)(unaff_x29 + -0x60) = unaff_x24;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x25;
		//   puVar2 = PTR_DAT_01433cb0;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   iVar25 = iVar17;
		//   unaff_x22 = lVar27;
		//   iVar18 = unaff_w21;
		//   if (iVar28 < unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar28,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1ec34;
		//     unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//     unaff_w27 = iVar28 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar25 < unaff_w20; iVar25 = iVar25 + 1) {
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a1c938(uVar11,uVar15);
		//     if ((uVar22 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   iVar17 = iVar25;
		//   if (unaff_w21 <= iVar28) {
		//     unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar29 = 0;
		//     unaff_x25 = lVar24;
		//     iVar16 = unaff_w20;
		//     iVar18 = iStack0000000000000080;
		//     unaff_w27 = iStack0000000000000088;
		//     lVar23 = lVar24;
		// joined_r0x00a1ee3c:
		//     lVar24 = lVar29;
		//     if (lVar23 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = in_w10;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar16 <= iVar25) goto LAB_00a1efd8;
		//       lVar24 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w21 <= iVar28) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = unaff_w20;
		//   unaff_w27 = iVar28;
		//   if (!bVar4) {
		//     unaff_x22 = *(long *)(unaff_x29 + -0x60);
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     unaff_x24 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uVar20;
		//     lVar29 = lVar24;
		//     iVar17 = iStack000000000000004c;
		//     unaff_w20 = in_stack_00000040._4_4_;
		//     iStack000000000000005c = iStack0000000000000048;
		//     lVar23 = unaff_x22;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = lVar24;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar28) {
		//     unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar25 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar25 < unaff_w20) {
		//       while( true ) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(unaff_x25,unaff_w27,0);
		//         if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(lVar27,iVar17,0);
		//         if (sVar12 != sVar13) break;
		//         iVar17 = iVar17 + 1;
		//         unaff_w27 = unaff_w27 + 1;
		//         if ((unaff_w20 <= iVar17) || (unaff_w21 <= unaff_w27)) break;
		//       }
		//     }
		//     unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//     lVar24 = *(long *)(unaff_x29 + -0x80);
		//     if ((iVar17 != unaff_w20) && (unaff_x25 = *(long *)(unaff_x29 + -0x58), unaff_w27 != unaff_w21))
		//     {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       iVar16 = *(int *)(unaff_x29 + -0x70);
		//       iVar25 = iVar17 + -1;
		//       iVar28 = unaff_w27;
		//       do {
		//         iVar28 = iVar28 + -1;
		//         if (iVar28 <= iVar16) break;
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,iVar28,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       } while (cVar10 == '\x01');
		//       do {
		//         if (iVar25 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//         iVar25 = iVar25 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   goto LAB_00a1dda4;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if (unaff_w21 <= iVar28) break;
		// LAB_00a1ee84:
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar24,iVar28,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar28,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//     uVar14 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000070._4_4_);
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar14 & 0xff) - (uint)bVar5;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar24 = *(long *)(unaff_x29 + -0x58);
		//     iVar25 = iVar25 + 1;
		//     iVar28 = iVar28 + 1;
		//     if (iVar16 <= iVar25) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (iVar28 <= iVar16) goto LAB_00a1dd10;
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar28,0);
		//   uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar22 & 1) != 0) goto LAB_00a1dd10;
		//   iVar28 = iVar28 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar16 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar16 < iVar25; iVar25 = iVar25 + -1) {
		//     if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//     uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar22 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = iVar17;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   lVar24 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = in_w10;
		//   uVar11 = FUN_00bd4a18(unaff_x25,iVar28,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//   uVar14 = FUN_00a1c494(in_stack_00000090,uVar11,uVar15);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   iVar17 = iVar25;
		//   if (in_stack_00000070._4_4_ == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_
		//                         ,uVar15);
		//       goto LAB_00a1de48;
		//     }
		//     lVar23 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar23;
		//     if (lVar23 == 0) {
		//       unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//       in_w10 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w27 = iVar28 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar14);
		//   unaff_w27 = iVar28;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)in_stack_00000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//       in_w10 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       iVar25 = iVar25 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar14 = FUN_00a1c704(in_stack_00000090,in_stack_00000058,in_stack_00000060._4_4_,uVar15);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar15 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar28 - iStack000000000000008c;
		//       if (lVar24 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     unaff_w27 = iVar28 + 1;
		//   }
		//   in_w10 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((in_w10 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar25 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar17 = FUN_00a19bf4(uVar14);
		//       iStack0000000000000034 = (uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//     }
		//     iVar25 = iVar25 + 1;
		//     in_stack_00000058 = uVar14;
		//   }
		//   else if (bVar5 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar23 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,unaff_w21
		//                            );
		//     }
		//     else {
		//       lVar23 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar23 != 0) {
		//         if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar24 = *(long *)(lVar23 + 0x28);
		//         iVar16 = *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//         if (lVar24 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             lVar24 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x25 = *(long *)(lVar23 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = iVar28 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//             if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar18 = FUN_00bd47c8(unaff_x25,0);
		//             unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//             unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             in_w10 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             unaff_w27 = 0;
		//             iStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar15 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar24 + 0x18) <= (int)uVar15) break;
		//             lVar24 = *(long *)(lVar23 + 0x28);
		//             if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar29 = (long)(int)uVar15;
		//             if (*(uint *)(lVar24 + 0x18) <= uVar15) {
		//               uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar21,0,0);
		//             }
		//             uVar15 = uVar15 + 1;
		//             *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar24 + lVar29 + 0x20);
		//             lVar24 = *(long *)(lVar23 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto FUN_00a1e268;
		//       }
		//       pbVar26 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar26 = bVar5;
		//       bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar26;
		//       pbVar26[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar4 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//         if (uVar15 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar4 = true;
		//         }
		//         else {
		//           uVar19 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar19) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar19 < 0x31) {
		//               bVar4 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar4 = !bVar4;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar5) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = 1;
		// FUN_00a1e268:
		//       bVar4 = false;
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,lVar27,iVar25,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar24 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//         pbStack0000000000000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//           bVar5 = FUN_00a1bc08(in_stack_00000090,uVar14,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar5;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar15 < 3) {
		// LAB_00a1e978:
		//           bVar3 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar5 = FUN_00a19bf4(uVar14);
		//           pbStack0000000000000068[3] = bVar5;
		//           if (uVar15 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//             bVar3 = true;
		//           }
		//           else {
		//             uVar19 = uVar14 >> 8 & 0xff;
		//             if (0x32 < uVar19) goto LAB_00a1e978;
		//             if ((uVar14 & 0xffff) < 0x309d) {
		//               bVar3 = 0x3098 < (uVar14 & 0xffff);
		//             }
		//             else {
		//               if (uVar19 < 0x31) {
		//                 bVar3 = (uVar14 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar3 = 0x2e < (uVar14 - 0x32d0 & 0xffff);
		//             }
		//             bVar3 = !bVar3;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           in_stack_00000058 = uVar14;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar23 = *(long *)(lVar24 + 0x28);
		//       iVar17 = iVar25 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//       if (lVar23 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) goto LAB_00a1e840;
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar23 + 0x18) <= (int)uVar15) break;
		//           lVar23 = *(long *)(lVar24 + 0x28);
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar15;
		//           if (*(uint *)(lVar23 + 0x18) <= uVar15) {
		//             uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar21,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           in_stack_00000028[lVar29] = *(byte *)(lVar23 + lVar29 + 0x20);
		//           lVar23 = *(long *)(lVar24 + 0x28);
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         in_stack_00000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       bVar3 = false;
		// LAB_00a1e2ac:
		//       iVar17 = iVar25 + 1;
		//     }
		//     unaff_w27 = iVar16 + unaff_w27;
		//     iVar25 = iVar17;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar28 = unaff_w27 - unaff_w21;
		//       while (iVar28 < 0 != SBORROW4(unaff_w27,unaff_w21)) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,unaff_w27,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x25,unaff_w27,0);
		//         cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//         unaff_w27 = unaff_w27 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar28 = unaff_w27 - unaff_w21;
		//       }
		//       if (iVar17 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar27,iVar17,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           iVar25 = iVar17;
		//           if (cVar10 != '\x01') break;
		//           bVar5 = pbStack0000000000000068[2];
		//           if (bVar5 == 0) {
		//             bVar5 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar27,iVar17,0);
		//           cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//           iVar28 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar5;
		//           unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//           iVar17 = iVar17 + 1;
		//           iVar25 = iVar17;
		//         } while (iVar17 < iVar28);
		//       }
		//     }
		//     pbVar26 = *(byte **)(unaff_x29 + -0x78);
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar26 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar26 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar26[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar26[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//     lVar24 = *(long *)(unaff_x29 + -0x80);
		//     in_w10 = 1;
		//     iVar17 = iVar25;
		//     if (uVar15 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar26[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       lVar24 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//       in_w10 = 2;
		//       unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar26[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         lVar24 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 3;
		//         unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//           unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar4) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           lVar24 = *(long *)(unaff_x29 + -0x80);
		//           in_w10 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//         lVar24 = *(long *)(unaff_x29 + -0x80);
		//         in_w10 = *(int *)(unaff_x29 + -0x84);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar19 = FUN_00a1a0c8(uVar14);
		//         puVar2 = PTR_DAT_01433cb0;
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar19) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar25 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar25 = 5;
		//           }
		//           iVar28 = 3;
		//           if (uVar15 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar28 = iVar25;
		//           }
		//           iVar25 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar25 = 5;
		//           }
		//           iVar16 = 3;
		//           if (uVar15 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar16 = iVar25;
		//           }
		//           iVar25 = iVar28 - iVar16;
		//           if (iVar28 - iVar16 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar1 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar1);
		//               uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar1);
		//               lVar24 = *(long *)(unaff_x29 + -0x80);
		//               in_w10 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//               unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//               if (((uVar15 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//               iVar25 = 1;
		//               if ((uVar15 & 1) != 0) {
		//                 iVar25 = -1;
		//               }
		//             }
		//             else {
		//               iVar25 = -1;
		//               if (uVar15 < 0x54) {
		//                 iVar25 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar25 = 1;
		//           if ((uVar15 & 1) != 0) {
		//             iVar25 = -1;
		//           }
		//         }
		//         unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//         lVar24 = *(long *)(unaff_x29 + -0x80);
		//         in_w10 = 3;
		//         in_stack_00000020._4_4_ = iVar25;
		//       }
		//       else {
		//         unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//         lVar24 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar26[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//     unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     in_w10 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       in_w10 = 2;
		//     }
		//     lVar24 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar26[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   lVar24 = *(long *)(unaff_x29 + -0x80);
		//   unaff_w20 = *(int *)(unaff_x29 + -0x68);
		//   iVar17 = iVar25;
		//   if (in_w10 != 5) goto LAB_00a1eb94;
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar17 = 0;
		//   if (bVar4) {
		//     iVar17 = iStack0000000000000034;
		//   }
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   in_w10 = 4;
		//   iStack0000000000000034 = iVar17;
		//   if (!bVar4) {
		//     in_w10 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   iVar17 = iVar25;
		//   goto LAB_00a1eb94;
		// LAB_00a1e840:
		//   if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   unaff_x22 = *(long *)(lVar24 + 0x20);
		//   in_stack_00000040._4_4_ = *(int *)(unaff_x29 + -0x68);
		//   iStack000000000000004c = iVar25 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   unaff_w20 = FUN_00bd47c8(unaff_x22,0);
		//   in_w10 = *(int *)(unaff_x29 + -0x84);
		//   unaff_x25 = *(long *)(unaff_x29 + -0x58);
		//   iStack0000000000000048 = iStack000000000000005c;
		//   unaff_x24 = lVar27;
		//   goto code_r0x00a1e894;
		// LAB_00a1efd8:
		//   lVar24 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; iVar28 < unaff_w21; iVar28 = iVar28 + 1) {
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar24,iVar28,0);
		//       lVar24 = *(long *)puVar2;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       lVar24 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar16 <= iVar25) break;
		//       if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar27,iVar25,0);
		//       lVar24 = *(long *)puVar2;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       iVar25 = iVar25 + 1;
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
		//         if (iVar25 == iVar16) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (iVar28 == unaff_w21) {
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
		//   if (iVar28 == unaff_w21) {
		//     if (iVar25 != iVar16) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// }
	}
}
