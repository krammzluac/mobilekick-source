// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4118 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass20_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass20_0
{
	// Fields
	public Action<bool> callback; // 0x10
	public MatchOutcome outcome; // 0x18
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x20
	public TurnBasedMatch match; // 0x28
	public byte[] data; // 0x30
	public Action<AndroidJavaObject> <>9__1; // 0x38
	public Action<AndroidJavaObject> <>9__2; // 0x40

	// Methods

	// RVA: 0xA1A1D0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass20_0$$.ctor @ 0xA1A1D0
		// // public void .ctor() { }
		//
		// undefined1 FUN_00a1a1d0(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_014245b8);
		//   *(undefined1 *)(unaff_x19 + 0xfbc) = 1;
		//   puVar1 = PTR_DAT_01439928;
		//   lVar2 = *(long *)PTR_DAT_01439928;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined1 *)(*(long *)(lVar2 + 0xb8) + 0x90);
		// }
	}

	// RVA: 0xA1CBB0
	internal void <Finish>b__0(bool status, AndroidJavaObject foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass20_0$$<Finish>b__0 @ 0xA1CBB0
		// // internal void <Finish>b__0(bool status, AndroidJavaObject foundMatch) { }
		//
		// void FUN_00a1cbb0(void)
		//
		// {
		//   FUN_00a1cc14();
		//   FUN_00a1cddc();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA1DDC4
	internal void <Finish>b__1(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass20_0$$<Finish>b__1 @ 0xA1DDC4
		// // internal void <Finish>b__1(AndroidJavaObject turnBasedMatch) { }
		//
		// /* WARNING: Type propagation algorithm not settling */
		//
		// int FUN_00a1ddc4(long param_1,ulong param_2,undefined8 param_3)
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
		//   int iVar18;
		//   uint uVar19;
		//   uint uVar20;
		//   undefined4 uVar21;
		//   undefined8 uVar22;
		//   ulong uVar23;
		//   long lVar24;
		//   long lVar25;
		//   int iVar26;
		//   byte *pbVar27;
		//   int iVar28;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint unaff_w22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long lVar29;
		//   uint unaff_w26;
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
		//   byte *pbStack0000000000000068;
		//   int iStack0000000000000074;
		//   uint uStack0000000000000078;
		//   undefined4 uStack000000000000007c;
		//   uint uStack0000000000000080;
		//   int iStack0000000000000084;
		//   uint uStack0000000000000088;
		//   int iStack000000000000008c;
		//   long in_stack_00000090;
		//
		// code_r0x00a1ddc4:
		//   uVar11 = FUN_00bd4a18(param_1,param_2,param_3);
		//   uStack0000000000000078 = FUN_00a1c494(unaff_x25,uVar11,unaff_w22);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//   uVar14 = FUN_00a1c494(unaff_x25,uVar11,unaff_w22);
		//   iStack0000000000000074 = FUN_00a1c5d0(unaff_x25,uStack0000000000000078);
		//   lVar25 = unaff_x24;
		//   uVar19 = unaff_w21;
		//   if (iStack0000000000000074 == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(unaff_x25,*(int *)(in_stack_00000050 + 0x28),iStack0000000000000074,
		//                         unaff_w22);
		//       goto LAB_00a1de48;
		//     }
		//     lVar24 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar24;
		//     if (lVar24 == 0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = *(int *)(unaff_x29 + -0x84);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       uVar15 = unaff_w26 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(unaff_x25,uVar14);
		//   uVar15 = unaff_w26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = *(int *)(unaff_x29 + -0x84);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = unaff_w28 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar14 = FUN_00a1c704(unaff_x25,uStack0000000000000058,in_stack_00000060._4_4_,unaff_w22);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(unaff_x25,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(unaff_x25);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((unaff_w22 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (unaff_x27 != 0) {
		//         iStack0000000000000038 = uStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     uVar15 = unaff_w26 + 1;
		//   }
		//   iVar16 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((iVar16 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w28 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar17 = FUN_00a1bb50(unaff_x25,uVar14);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar18 = FUN_00a19bf4(uVar14);
		//       iStack0000000000000034 = (uVar17 & 0xff) << (ulong)(iVar18 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w28 + 1;
		//     uStack0000000000000058 = uVar14;
		//   }
		//   else if (bVar5 != 6) {
		//     if (iStack0000000000000074 == 0) {
		//       lVar24 = FUN_00a1be8c(unaff_x25,*(undefined8 *)(unaff_x29 + -0x58),uVar15,unaff_w21);
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar24 != 0) {
		//         if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar29 = *(long *)(lVar24 + 0x28);
		//         iVar16 = *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//         if (lVar29 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x20 = *(long *)(lVar24 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             uStack0000000000000088 = unaff_w26 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//             if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar19 = FUN_00bd47c8(unaff_x20,0);
		//             lVar24 = *(long *)(unaff_x29 + -0x60);
		//             iVar18 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             iVar16 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             uVar15 = 0;
		//             uStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         else {
		//           uVar17 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar29 + 0x18) <= (int)uVar17) break;
		//             lVar29 = *(long *)(lVar24 + 0x28);
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar30 = (long)(int)uVar17;
		//             if (*(uint *)(lVar29 + 0x18) <= uVar17) {
		//               uVar22 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar22,0,0);
		//             }
		//             uVar17 = uVar17 + 1;
		//             *(undefined1 *)(lVar30 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar29 + lVar30 + 0x20);
		//             lVar29 = *(long *)(lVar24 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         goto LAB_00a1e268;
		//       }
		//       pbVar27 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar27 = bVar5;
		//       bVar7 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar27;
		//       pbVar27[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(unaff_x25,uStack0000000000000078,iStack0000000000000074);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar4 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//         if (uVar17 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar4 = true;
		//         }
		//         else {
		//           uVar20 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar20) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar20 < 0x31) {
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
		// LAB_00a1e268:
		//       bVar4 = false;
		//       uVar17 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(unaff_x25,unaff_x24,unaff_w28,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar24 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(unaff_x25,uVar14);
		//         pbStack0000000000000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar17)) {
		//           bVar5 = FUN_00a1bc08(unaff_x25,uVar14,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar5;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar17 < 3) {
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
		//           if (uVar17 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//             bVar3 = true;
		//           }
		//           else {
		//             uVar20 = uVar14 >> 8 & 0xff;
		//             if (0x32 < uVar20) goto LAB_00a1e978;
		//             if ((uVar14 & 0xffff) < 0x309d) {
		//               bVar3 = 0x3098 < (uVar14 & 0xffff);
		//             }
		//             else {
		//               if (uVar20 < 0x31) {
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
		//       if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar29 = *(long *)(lVar24 + 0x28);
		//       iVar18 = unaff_w28 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//       if (lVar29 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar25 = *(long *)(lVar24 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = unaff_w28 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar18 = FUN_00bd47c8(lVar25,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           unaff_w28 = 0;
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar24 = unaff_x24;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//         unaff_x25 = in_stack_00000090;
		//       }
		//       else {
		//         uVar17 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar29 + 0x18) <= (int)uVar17) break;
		//           lVar29 = *(long *)(lVar24 + 0x28);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar30 = (long)(int)uVar17;
		//           if (*(uint *)(lVar29 + 0x18) <= uVar17) {
		//             uVar22 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar22,0,0);
		//           }
		//           uVar17 = uVar17 + 1;
		//           in_stack_00000028[lVar30] = *(byte *)(lVar29 + lVar30 + 0x20);
		//           lVar29 = *(long *)(lVar24 + 0x28);
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         uVar17 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         unaff_x25 = in_stack_00000090;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       bVar3 = false;
		// LAB_00a1e2ac:
		//       iVar18 = unaff_w28 + 1;
		//     }
		//     uVar15 = iVar16 + uVar15;
		//     unaff_w28 = iVar18;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar16 = uVar15 - unaff_w21;
		//       while (iVar16 < 0 != SBORROW4(uVar15,unaff_w21)) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x20,uVar15,0);
		//         cVar10 = FUN_00a1ba98(unaff_x25,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x20,uVar15,0);
		//         cVar9 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//         uVar15 = uVar15 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar16 = uVar15 - unaff_w21;
		//       }
		//       if (iVar18 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar18,0);
		//           cVar10 = FUN_00a1ba98(unaff_x25,uVar11);
		//           unaff_w28 = iVar18;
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
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar18,0);
		//           cVar10 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar5;
		//           unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//           iVar18 = iVar18 + 1;
		//           unaff_w28 = iVar18;
		//         } while (iVar18 < iVar16);
		//       }
		//     }
		//     pbVar27 = *(byte **)(unaff_x29 + -0x78);
		//     iVar18 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar27 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar27 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar27[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar27[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     iVar16 = 1;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar17 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar27[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       iVar16 = 2;
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar27[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         iVar16 = 3;
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           iVar18 = *(int *)(unaff_x29 + -0x68);
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar4) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iVar16 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = *(int *)(unaff_x29 + -0x84);
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar17 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar20 = FUN_00a1a0c8(uVar14);
		//         puVar2 = PTR_DAT_01433cb0;
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar17 ^ uVar20) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar17 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar16 = 4;
		//           if (iStack0000000000000074 == 3) {
		//             iVar16 = 5;
		//           }
		//           iVar28 = 3;
		//           if (uVar17 == 0 && iStack0000000000000074 != 0) {
		//             iVar28 = iVar16;
		//           }
		//           iVar16 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar16 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar17 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar1 = iVar16;
		//           }
		//           iVar26 = iVar28 - iVar1;
		//           if (iVar28 - iVar1 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar17 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar17 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar21 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar17 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar21);
		//               uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar21);
		//               unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//               iVar16 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//               lVar24 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar17 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//               iVar26 = 1;
		//               if ((uVar17 & 1) != 0) {
		//                 iVar26 = -1;
		//               }
		//             }
		//             else {
		//               iVar26 = -1;
		//               if (uVar17 < 0x54) {
		//                 iVar26 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar26 = 1;
		//           if ((uVar17 & 1) != 0) {
		//             iVar26 = -1;
		//           }
		//         }
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = 3;
		//         in_stack_00000020._4_4_ = iVar26;
		//       }
		//       else {
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar18 = *(int *)(unaff_x29 + -0x68);
		//         iVar16 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar27[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//       return -1;
		//     }
		//     iVar18 = *(int *)(unaff_x29 + -0x68);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     iVar16 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       iVar16 = 2;
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar27[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//   iVar18 = *(int *)(unaff_x29 + -0x68);
		//   unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//   if (iVar16 != 5) goto LAB_00a1eb94;
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar28 = 0;
		//   if (bVar4) {
		//     iVar28 = iStack0000000000000034;
		//   }
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   iVar16 = 4;
		//   iStack0000000000000034 = iVar28;
		//   if (!bVar4) {
		//     iVar16 = 5;
		//   }
		// LAB_00a1ec28:
		//   lVar25 = unaff_x24;
		//   unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//   uVar19 = unaff_w21;
		// LAB_00a1eb94:
		//   unaff_w21 = uVar19;
		//   unaff_w26 = uVar15;
		//   unaff_x24 = lVar25;
		//   *(long *)(unaff_x29 + -0x60) = lVar24;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x20;
		//   puVar2 = PTR_DAT_01433cb0;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   iVar28 = unaff_w28;
		//   if ((int)unaff_w26 < (int)unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar23 & 1) != 0) goto code_r0x00a1ec10;
		//   }
		//   for (; iVar28 < iVar18; iVar28 = iVar28 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar23 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   lVar25 = unaff_x24;
		//   unaff_w28 = iVar28;
		//   if ((int)unaff_w26 < (int)unaff_w21) {
		//     *(int *)(unaff_x29 + -0x68) = iVar18;
		//     uVar15 = unaff_w26;
		//     uVar19 = unaff_w21;
		//     if (!bVar4) {
		//       lVar25 = *(long *)(unaff_x29 + -0x60);
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       iVar1 = *(int *)(unaff_x29 + -0x68);
		//       lVar24 = 0;
		//       *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//       lVar30 = unaff_x27;
		//       unaff_w28 = iStack000000000000004c;
		//       iVar18 = iStack0000000000000044;
		//       iStack000000000000005c = iStack0000000000000048;
		//       lVar29 = lVar25;
		//       goto joined_r0x00a1ee3c;
		//     }
		//     *(long *)(unaff_x29 + -0x80) = unaff_x27;
		//     if ((int)unaff_w26 <= *(int *)(unaff_x29 + -0x70)) {
		//       param_1 = *(long *)(unaff_x29 + -0x58);
		//       goto LAB_00a1dda4;
		//     }
		//     param_1 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar28 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     iVar18 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar28 < iVar18) {
		//       while( true ) {
		//         if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(param_1,uVar15,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar12 != sVar13) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         uVar15 = uVar15 + 1;
		//         if ((iVar18 <= unaff_w28) || ((int)unaff_w21 <= (int)uVar15)) break;
		//       }
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     unaff_x20 = param_1;
		//     if ((unaff_w28 != iVar18) && (unaff_x20 = *(long *)(unaff_x29 + -0x58), uVar15 != unaff_w21)) {
		//       param_1 = *(long *)(unaff_x29 + -0x58);
		//       iVar18 = *(int *)(unaff_x29 + -0x70);
		//       iVar28 = unaff_w28 + -1;
		//       unaff_w26 = uVar15;
		//       goto LAB_00a1edb4;
		//     }
		//   }
		//   else {
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar30 = 0;
		//     unaff_x20 = unaff_x27;
		//     iVar1 = iVar18;
		//     uVar19 = uStack0000000000000080;
		//     uVar15 = uStack0000000000000088;
		//     lVar29 = unaff_x27;
		// joined_r0x00a1ee3c:
		//     unaff_x27 = lVar30;
		//     if (lVar29 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = iVar16;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar1 <= iVar28) goto LAB_00a1efd8;
		//       lVar25 = *(long *)(unaff_x29 + -0x58);
		//       if (((((int)unaff_w21 <= (int)unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar19 = *(uint *)(unaff_x29 + -100), (uVar19 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//   }
		//   goto LAB_00a1eb94;
		// code_r0x00a1ec10:
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   uVar15 = unaff_w26 + 1;
		//   goto LAB_00a1ec28;
		//   while( true ) {
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(param_1,unaff_w26,0);
		//     cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//     if (cVar10 != '\x01') break;
		// LAB_00a1edb4:
		//     unaff_w26 = unaff_w26 - 1;
		//     if ((int)unaff_w26 <= iVar18) break;
		//   }
		//   do {
		//     if (iVar28 <= *(int *)(unaff_x29 + -0x6c)) break;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//     if (cVar10 != '\x01') break;
		//     iVar28 = iVar28 + -1;
		//   } while( true );
		// LAB_00a1dcdc:
		//   if ((int)unaff_w26 <= iVar18) goto LAB_00a1dd10;
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(param_1,unaff_w26,0);
		//   uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar23 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w26 = unaff_w26 - 1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar18 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar18 < iVar28; iVar28 = iVar28 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar23 & 1) != 0) break;
		//   }
		//   *(uint *)(unaff_x29 + -0x70) = uVar15;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   param_2 = (ulong)unaff_w26;
		//   param_3 = 0;
		//   *(int *)(unaff_x29 + -0x84) = iVar16;
		//   unaff_x20 = param_1;
		//   unaff_x25 = in_stack_00000090;
		//   unaff_w28 = iVar28;
		//   goto code_r0x00a1ddc4;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     iStack0000000000000074 = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if ((int)unaff_w21 <= (int)unaff_w26) break;
		// LAB_00a1ee84:
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar25,unaff_w26,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a19de8(uVar11);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     lVar25 = *(long *)puVar2;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a19de8(uVar11);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     uVar21 = FUN_00a1c494(in_stack_00000090,uVar11,uVar19);
		//     uVar14 = FUN_00a1bc08(in_stack_00000090,uVar21,iStack0000000000000074);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//     uVar21 = FUN_00a1c494(in_stack_00000090,uVar11,uVar19);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar14 & 0xff) - (uint)bVar5;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar25 = *(long *)(unaff_x29 + -0x58);
		//     iVar28 = iVar28 + 1;
		//     unaff_w26 = unaff_w26 + 1;
		//     if (iVar1 <= iVar28) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1efd8:
		//   lVar25 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; (int)unaff_w26 < (int)unaff_w21; unaff_w26 = unaff_w26 + 1) {
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar25,unaff_w26,0);
		//       lVar25 = *(long *)puVar2;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       uVar23 = FUN_00a19de8(uVar11);
		//       if ((uVar23 & 1) == 0) break;
		//       lVar25 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar1 <= iVar28) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,iVar28,0);
		//       lVar25 = *(long *)puVar2;
		//       if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar25);
		//       }
		//       uVar23 = FUN_00a19de8(uVar11);
		//       if ((uVar23 & 1) == 0) break;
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

	// RVA: 0xA1DE28
	internal void <Finish>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass20_0$$<Finish>b__2 @ 0xA1DE28
		// // internal void <Finish>b__2(AndroidJavaObject e) { }
		//
		// /* WARNING: Type propagation algorithm not settling */
		//
		// int FUN_00a1de28(void)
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
		//   int iVar15;
		//   int iVar16;
		//   int iVar17;
		//   undefined4 uVar18;
		//   uint uVar19;
		//   undefined8 uVar20;
		//   ulong uVar21;
		//   int iVar22;
		//   long lVar23;
		//   long lVar24;
		//   int iVar25;
		//   byte *pbVar26;
		//   int iVar27;
		//   int unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   uint unaff_w22;
		//   uint unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long lVar28;
		//   int unaff_w26;
		//   long lVar29;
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
		// code_r0x00a1de28:
		//   if (*(int *)(in_stack_00000050 + 0x28) < 0) {
		//     lVar23 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar23;
		//     if (lVar23 != 0) goto LAB_00a1de4c;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     iVar22 = *(int *)(unaff_x29 + -0x84);
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     lVar23 = unaff_x24;
		//     iVar15 = unaff_w26 + 1;
		//     iVar17 = unaff_w21;
		//     goto LAB_00a1eb94;
		//   }
		//   uStack0000000000000078 =
		//        FUN_00a1c704(unaff_x25,*(int *)(in_stack_00000050 + 0x28),unaff_w19,unaff_w22);
		//   iVar27 = unaff_w28;
		// LAB_00a1de48:
		//   *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   unaff_w28 = iVar27;
		// LAB_00a1de4c:
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(unaff_x25,unaff_w23);
		//   iVar15 = unaff_w26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       iVar22 = *(int *)(unaff_x29 + -0x84);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = unaff_w28 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     unaff_w23 = FUN_00a1c704(unaff_x25,uStack0000000000000058,in_stack_00000060._4_4_,unaff_w22);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(unaff_x25,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(unaff_x25);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((unaff_w22 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (unaff_x27 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar14 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       lVar23 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       iVar15 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar14 & 0xff) << (ulong)(iVar15 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     iVar15 = unaff_w26 + 1;
		//   }
		//   iVar22 = *(int *)(unaff_x29 + -0x84);
		//   lVar23 = unaff_x24;
		//   iVar17 = unaff_w21;
		//   if (bVar6 == 6) {
		//     if ((iVar22 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w28 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar14 = FUN_00a1bb50(unaff_x25,unaff_w23);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar16 = FUN_00a19bf4(unaff_w23);
		//       iStack0000000000000034 = (uVar14 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     unaff_w28 = unaff_w28 + 1;
		//     uStack0000000000000058 = unaff_w23;
		//   }
		//   else if (bVar5 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(unaff_x25,*(undefined8 *)(unaff_x29 + -0x58),iVar15,unaff_w21);
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar24 != 0) {
		//         if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar28 = *(long *)(lVar24 + 0x28);
		//         iVar22 = *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//         if (lVar28 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x20 = *(long *)(lVar24 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = unaff_w26 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//             if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar17 = FUN_00bd47c8(unaff_x20,0);
		//             lVar24 = *(long *)(unaff_x29 + -0x60);
		//             iVar16 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             iVar22 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             iVar15 = 0;
		//             iStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//           unaff_x25 = in_stack_00000090;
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
		//             lVar28 = *(long *)(lVar24 + 0x28);
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar29 = (long)(int)uVar14;
		//             if (*(uint *)(lVar28 + 0x18) <= uVar14) {
		//               uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar20,0,0);
		//             }
		//             uVar14 = uVar14 + 1;
		//             *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar28 + lVar29 + 0x20);
		//             lVar28 = *(long *)(lVar24 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//           unaff_x25 = in_stack_00000090;
		//         }
		//         goto LAB_00a1e268;
		//       }
		//       pbVar26 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar26 = bVar5;
		//       bVar7 = FUN_00a1bb50(unaff_x25,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar26;
		//       pbVar26[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(unaff_x25,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar4 = false;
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
		//       iVar22 = 1;
		//     }
		//     else {
		//       iVar22 = 1;
		// LAB_00a1e268:
		//       bVar4 = false;
		//       uVar14 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(unaff_x25,unaff_x24,unaff_w28,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar24 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar5 = FUN_00a1bb50(unaff_x25,unaff_w23);
		//         pbStack0000000000000068[1] = bVar5;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar14)) {
		//           bVar5 = FUN_00a1bc08(unaff_x25,unaff_w23,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar5;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar14 < 3) {
		// LAB_00a1e978:
		//           bVar3 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar5 = FUN_00a19bf4(unaff_w23);
		//           pbStack0000000000000068[3] = bVar5;
		//           if (uVar14 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((unaff_w23 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((unaff_w23 + 0x9a & 0xffff) < 0x38) {
		//             bVar3 = true;
		//           }
		//           else {
		//             uVar19 = unaff_w23 >> 8 & 0xff;
		//             if (0x32 < uVar19) goto LAB_00a1e978;
		//             if ((unaff_w23 & 0xffff) < 0x309d) {
		//               bVar3 = 0x3098 < (unaff_w23 & 0xffff);
		//             }
		//             else {
		//               if (uVar19 < 0x31) {
		//                 bVar3 = (unaff_w23 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar3 = 0x2e < (unaff_w23 - 0x32d0 & 0xffff);
		//             }
		//             bVar3 = !bVar3;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           uStack0000000000000058 = unaff_w23;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar28 = *(long *)(lVar24 + 0x28);
		//       iVar16 = unaff_w28 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//       if (lVar28 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar23 = *(long *)(lVar24 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = unaff_w28 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar16 = FUN_00bd47c8(lVar23,0);
		//           iVar22 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           unaff_w28 = 0;
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar24 = unaff_x24;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//         unaff_x25 = in_stack_00000090;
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
		//           lVar28 = *(long *)(lVar24 + 0x28);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar14;
		//           if (*(uint *)(lVar28 + 0x18) <= uVar14) {
		//             uVar20 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar20,0,0);
		//           }
		//           uVar14 = uVar14 + 1;
		//           in_stack_00000028[lVar29] = *(byte *)(lVar28 + lVar29 + 0x20);
		//           lVar28 = *(long *)(lVar24 + 0x28);
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         uVar14 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         unaff_x25 = in_stack_00000090;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       bVar3 = false;
		// LAB_00a1e2ac:
		//       iVar16 = unaff_w28 + 1;
		//     }
		//     iVar15 = iVar22 + iVar15;
		//     unaff_w28 = iVar16;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar22 = iVar15 - unaff_w21;
		//       while (iVar22 < 0 != SBORROW4(iVar15,unaff_w21)) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x20,iVar15,0);
		//         cVar10 = FUN_00a1ba98(unaff_x25,uVar11);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x20,iVar15,0);
		//         cVar9 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//         iVar15 = iVar15 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar22 = iVar15 - unaff_w21;
		//       }
		//       if (iVar16 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//           cVar10 = FUN_00a1ba98(unaff_x25,uVar11);
		//           unaff_w28 = iVar16;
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
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar16,0);
		//           cVar10 = FUN_00a1bc08(unaff_x25,uVar11,0);
		//           iVar22 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar5;
		//           unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//           iVar16 = iVar16 + 1;
		//           unaff_w28 = iVar16;
		//         } while (iVar16 < iVar22);
		//       }
		//     }
		//     pbVar26 = *(byte **)(unaff_x29 + -0x78);
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar26 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar26 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar26[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar26[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     iVar22 = 1;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar14 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar26[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       iVar22 = 2;
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar26[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = *(int *)(unaff_x29 + -0x68);
		//         iVar22 = 3;
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar4) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iVar22 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar22 = *(int *)(unaff_x29 + -0x84);
		//         iVar16 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar14 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar19 = FUN_00a1a0c8(unaff_w23);
		//         puVar2 = PTR_DAT_01433cb0;
		//         iVar16 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar14 ^ uVar19) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar14 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar22 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar22 = 5;
		//           }
		//           iVar27 = 3;
		//           if (uVar14 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar27 = iVar22;
		//           }
		//           iVar22 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar22 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar14 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar1 = iVar22;
		//           }
		//           iVar25 = iVar27 - iVar1;
		//           if (iVar27 - iVar1 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar14 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar14 < 0x54 == (unaff_w23 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar18 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar14 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar18);
		//               uVar19 = FUN_00a1be04(unaff_w23 & 0xffff,uVar18);
		//               unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//               iVar22 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//               lVar24 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar14 ^ uVar19) & 1) == 0) goto LAB_00a1eb94;
		//               iVar25 = 1;
		//               if ((uVar14 & 1) != 0) {
		//                 iVar25 = -1;
		//               }
		//             }
		//             else {
		//               iVar25 = -1;
		//               if (uVar14 < 0x54) {
		//                 iVar25 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar25 = 1;
		//           if ((uVar14 & 1) != 0) {
		//             iVar25 = -1;
		//           }
		//         }
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar22 = 3;
		//         in_stack_00000020._4_4_ = iVar25;
		//       }
		//       else {
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         iVar16 = *(int *)(unaff_x29 + -0x68);
		//         iVar22 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar26[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//       return -1;
		//     }
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     iVar22 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       iVar22 = 2;
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar26[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//   iVar16 = *(int *)(unaff_x29 + -0x68);
		//   if (iVar22 != 5) goto LAB_00a1eb94;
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
		//   iVar22 = 4;
		//   iStack0000000000000034 = iVar17;
		//   if (!bVar4) {
		//     iVar22 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//   lVar23 = unaff_x24;
		//   iVar17 = unaff_w21;
		// LAB_00a1eb94:
		//   unaff_w21 = iVar17;
		//   unaff_w26 = iVar15;
		//   unaff_x24 = lVar23;
		//   *(long *)(unaff_x29 + -0x60) = lVar24;
		//   *(long *)(unaff_x29 + -0x58) = unaff_x20;
		//   puVar2 = PTR_DAT_01433cb0;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   iVar27 = unaff_w28;
		//   if (unaff_w26 < unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar21 & 1) != 0) goto code_r0x00a1ec10;
		//   }
		//   for (; iVar27 < iVar16; iVar27 = iVar27 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     lVar23 = *(long *)puVar2;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar21 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar21 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   lVar23 = unaff_x24;
		//   unaff_w28 = iVar27;
		//   if (unaff_w26 < unaff_w21) {
		//     *(int *)(unaff_x29 + -0x68) = iVar16;
		//     iVar15 = unaff_w26;
		//     iVar17 = unaff_w21;
		//     if (!bVar4) {
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       iVar1 = *(int *)(unaff_x29 + -0x68);
		//       lVar24 = 0;
		//       *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//       lVar29 = unaff_x27;
		//       unaff_w28 = iStack000000000000004c;
		//       iVar16 = iStack0000000000000044;
		//       iStack000000000000005c = iStack0000000000000048;
		//       lVar28 = lVar23;
		//       goto joined_r0x00a1ee3c;
		//     }
		//     *(long *)(unaff_x29 + -0x80) = unaff_x27;
		//     if (unaff_w26 <= *(int *)(unaff_x29 + -0x70)) {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       goto LAB_00a1dda4;
		//     }
		//     unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar27 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar27 < iVar16) {
		//       while( true ) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(unaff_x20,iVar15,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar12 != sVar13) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         iVar15 = iVar15 + 1;
		//         if ((iVar16 <= unaff_w28) || (unaff_w21 <= iVar15)) break;
		//       }
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w28 != iVar16) && (unaff_x20 = *(long *)(unaff_x29 + -0x58), iVar15 != unaff_w21)) {
		//       unaff_x20 = *(long *)(unaff_x29 + -0x58);
		//       iVar16 = *(int *)(unaff_x29 + -0x70);
		//       iVar27 = unaff_w28 + -1;
		//       unaff_w26 = iVar15;
		//       goto LAB_00a1edb4;
		//     }
		//   }
		//   else {
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar29 = 0;
		//     unaff_x20 = unaff_x27;
		//     iVar1 = iVar16;
		//     iVar17 = iStack0000000000000080;
		//     iVar15 = iStack0000000000000088;
		//     lVar28 = unaff_x27;
		// joined_r0x00a1ee3c:
		//     unaff_x27 = lVar29;
		//     if (lVar28 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = iVar22;
		//       puVar2 = PTR_DAT_01439928;
		//       if (iVar1 <= iVar27) goto LAB_00a1efd8;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w21 <= unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar14 = *(uint *)(unaff_x29 + -100), (uVar14 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//   }
		//   goto LAB_00a1eb94;
		// code_r0x00a1ec10:
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   iVar15 = unaff_w26 + 1;
		//   goto LAB_00a1ec28;
		//   while( true ) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x20,unaff_w26,0);
		//     cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//     if (cVar10 != '\x01') break;
		// LAB_00a1edb4:
		//     unaff_w26 = unaff_w26 + -1;
		//     if (unaff_w26 <= iVar16) break;
		//   }
		//   do {
		//     if (iVar27 <= *(int *)(unaff_x29 + -0x6c)) break;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//     if (cVar10 != '\x01') break;
		//     iVar27 = iVar27 + -1;
		//   } while( true );
		// LAB_00a1dcdc:
		//   if (unaff_w26 <= iVar16) goto LAB_00a1dd10;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x20,unaff_w26,0);
		//   uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar21 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w26 = unaff_w26 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar16 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar16 < iVar27; iVar27 = iVar27 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     uVar21 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar21 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = iVar15;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar22;
		//   uVar11 = FUN_00bd4a18(unaff_x20,unaff_w26,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,unaff_w22);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//   unaff_w23 = FUN_00a1c494(in_stack_00000090,uVar11,unaff_w22);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_x25 = in_stack_00000090;
		//   unaff_w28 = iVar27;
		//   unaff_w19 = in_stack_00000070._4_4_;
		//   if (in_stack_00000070._4_4_ != 0) goto code_r0x00a1de28;
		//   goto LAB_00a1de48;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if (unaff_w21 <= unaff_w26) break;
		// LAB_00a1ee84:
		//     if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar23,unaff_w26,0);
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
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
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
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     uVar18 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     uVar19 = FUN_00a1bc08(in_stack_00000090,uVar18,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     uVar18 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar18,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar19 & 0xff) - (uint)bVar5;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		//     iVar27 = iVar27 + 1;
		//     unaff_w26 = unaff_w26 + 1;
		//     if (iVar1 <= iVar27) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1efd8:
		//   lVar23 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; unaff_w26 < unaff_w21; unaff_w26 = unaff_w26 + 1) {
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar23,unaff_w26,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) break;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar1 <= iVar27) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//       lVar23 = *(long *)puVar2;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar21 = FUN_00a19de8(uVar11);
		//       if ((uVar21 & 1) == 0) break;
		//       iVar27 = iVar27 + 1;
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
		//         if (iVar27 == iVar1) {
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
		//     if (iVar27 != iVar1) {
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
