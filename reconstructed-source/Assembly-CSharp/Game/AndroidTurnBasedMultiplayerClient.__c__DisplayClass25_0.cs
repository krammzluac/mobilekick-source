// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4123 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass25_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass25_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public TurnBasedMatch match; // 0x18

	// Methods

	// RVA: 0xA1A91C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass25_0$$.ctor @ 0xA1A91C
		// // public void .ctor() { }
		//
		// void FUN_00a1a91c(long param_1)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long *unaff_x25;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x25;
		//   }
		//   *unaff_x21 = *(long *)(*(long *)(param_1 + 0xb8) + 0x38);
		//   lVar4 = *(long *)(*(long *)(*unaff_x25 + 0xb8) + 0x58);
		//   *unaff_x20 = lVar4;
		//   if (unaff_x22 == 0) {
		//     return;
		//   }
		//   if (lVar4 != 0) {
		//     return;
		//   }
		//   uVar2 = FUN_00bd57d4(*(undefined8 *)PTR_DAT_0143ba30);
		//   lVar4 = *unaff_x25;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar2 = FUN_00a1a220(uVar2);
		//   uVar3 = FUN_0093f260(uVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     return;
		//   }
		//   lVar4 = FUN_0093f290(uVar2,0);
		//   lVar5 = *unaff_x25;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar1 = *(uint *)(lVar4 + 1);
		//   *unaff_x21 = lVar4 + 5;
		//   *unaff_x20 = (ulong)uVar1 + lVar4 + 5;
		//   uVar3 = thunk_FUN_00bd73c0();
		//   if ((uVar3 & 1) == 0) {
		//     uVar3 = thunk_FUN_00bd73c0();
		//     if ((uVar3 & 1) == 0) {
		//       uVar3 = thunk_FUN_00bd73c0();
		//       if ((uVar3 & 1) == 0) {
		//         uVar3 = thunk_FUN_00bd73c0();
		//         if ((uVar3 & 1) == 0) goto LAB_00a1abfc;
		//         lVar4 = *unaff_x25;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar4 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar4 + 0xb8) + 0x48) = *unaff_x21;
		//         plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar4 = *unaff_x25;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar4 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar4 + 0xb8) + 0x40) = *unaff_x21;
		//         plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar4 = *unaff_x25;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar4 + 0xb8) + 0x38) = *unaff_x21;
		//       plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar4 = *unaff_x25;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *unaff_x25;
		//     }
		//     *(long *)(*(long *)(lVar4 + 0xb8) + 0x30) = *unaff_x21;
		//     plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x50);
		//   }
		//   *plVar6 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar3 = FUN_00bd76e8();
		//   if ((uVar3 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar3 = FUN_0093f260(uVar2,0,0);
		//     if ((uVar3 & 1) == 0) {
		//       lVar4 = FUN_0093f290(uVar2,0);
		//       lVar5 = *unaff_x25;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//         lVar5 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x70) = lVar4 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar5 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1EC70
	internal void <Dismiss>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass25_0$$<Dismiss>b__0 @ 0xA1EC70
		// // internal void <Dismiss>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1ec70(long param_1)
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
		//   short sVar12;
		//   short sVar13;
		//   undefined2 uVar14;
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
		//   int iVar26;
		//   byte *pbVar27;
		//   undefined2 unaff_w19;
		//   long *unaff_x20;
		//   long lVar28;
		//   int unaff_w21;
		//   uint unaff_w22;
		//   int unaff_w23;
		//   long unaff_x24;
		//   int unaff_w25;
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
		// code_r0x00a1ec70:
		//   FUN_005013d0(param_1);
		// LAB_00a1ec78:
		//   uVar23 = FUN_00a1c938(unaff_w19,unaff_w22);
		//   if ((uVar23 & 1) != 0) {
		//     unaff_w28 = unaff_w28 + 1;
		//     goto LAB_00a1ec34;
		//   }
		//   bVar5 = true;
		//   lVar25 = unaff_x24;
		//   iVar26 = unaff_w28;
		// LAB_00a1ec94:
		//   unaff_x24 = lVar25;
		//   unaff_w28 = iVar26;
		//   if (unaff_w26 < unaff_w21) {
		//     *(int *)(unaff_x29 + -0x68) = unaff_w25;
		//     iVar17 = unaff_w26;
		//     iVar19 = unaff_w21;
		//     if (!bVar5) {
		//       lVar24 = 0;
		//       *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//       unaff_x24 = *(long *)(unaff_x29 + -0x60);
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       iVar18 = *(int *)(unaff_x29 + -0x68);
		//       lVar3 = unaff_x27;
		//       iStack000000000000005c = iStack0000000000000048;
		//       unaff_w25 = iStack0000000000000044;
		//       unaff_w28 = iStack000000000000004c;
		//       lVar29 = *(long *)(unaff_x29 + -0x60);
		//       goto joined_r0x00a1dd98;
		//     }
		//     *(long *)(unaff_x29 + -0x80) = unaff_x27;
		//     if (*(int *)(unaff_x29 + -0x70) < unaff_w26) {
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       if (iVar26 < unaff_w25) {
		//         while( true ) {
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar12 = FUN_00bd4a18(lVar28,iVar17,0);
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar13 = FUN_00bd4a18(lVar25,unaff_w28,0);
		//           if (sVar12 != sVar13) break;
		//           unaff_w28 = unaff_w28 + 1;
		//           iVar17 = iVar17 + 1;
		//           if ((unaff_w25 <= unaff_w28) || (unaff_w21 <= iVar17)) break;
		//         }
		//       }
		//       unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if ((unaff_w28 != unaff_w25) && (lVar28 = *(long *)(unaff_x29 + -0x58), iVar17 != unaff_w21))
		//       {
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         iVar18 = *(int *)(unaff_x29 + -0x70);
		//         iVar26 = unaff_w28 + -1;
		//         unaff_w26 = iVar17;
		//         do {
		//           unaff_w26 = unaff_w26 + -1;
		//           if (unaff_w26 <= iVar18) break;
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//           cVar11 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//         } while (cVar11 == '\x01');
		//         do {
		//           if (iVar26 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(lVar25,iVar26,0);
		//           cVar11 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//           if (cVar11 != '\x01') goto LAB_00a1dcdc;
		//           iVar26 = iVar26 + -1;
		//         } while( true );
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     goto LAB_00a1dda4;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//   lVar28 = unaff_x27;
		//   iVar18 = unaff_w25;
		//   lVar3 = 0;
		//   iVar17 = iStack0000000000000088;
		//   iVar19 = iStack0000000000000080;
		//   iStack000000000000008c = iStack0000000000000084;
		//   lVar29 = unaff_x27;
		// joined_r0x00a1dd98:
		//   unaff_x27 = lVar3;
		//   if (lVar29 != 0) goto LAB_00a1eb94;
		//   *(int *)(unaff_x29 + -0x84) = unaff_w23;
		//   puVar2 = PTR_DAT_01439928;
		//   if (iVar18 <= iVar26) goto LAB_00a1efd8;
		//   lVar24 = *(long *)(unaff_x29 + -0x58);
		//   if ((((unaff_w21 <= unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//       (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//      (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//   goto LAB_00a1ee84;
		// LAB_00a1dcdc:
		//   if (unaff_w26 <= iVar18) goto LAB_00a1dd10;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar14 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//   uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar14);
		//   if ((uVar23 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w26 = unaff_w26 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar18 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar18 < iVar26; iVar26 = iVar26 + -1) {
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar14 = FUN_00bd4a18(lVar25,iVar26,0);
		//     uVar23 = FUN_00a1c9cc(in_stack_00000090,uVar14);
		//     if ((uVar23 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = iVar17;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = unaff_w23;
		//   uVar14 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar14,unaff_w22);
		//   if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar14 = FUN_00bd4a18(lVar25,iVar26,0);
		//   uVar15 = FUN_00a1c494(in_stack_00000090,uVar14,unaff_w22);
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
		//                         ,unaff_w22);
		//       goto LAB_00a1de48;
		//     }
		//     lVar24 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar24;
		//     if (lVar24 == 0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       iVar17 = unaff_w26 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar15);
		//   iVar17 = unaff_w26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w28 = iVar26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar15 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,unaff_w22
		//                          );
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar6 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar7 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar6 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((unaff_w22 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (unaff_x27 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar16 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar17 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar16 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     iVar17 = unaff_w26 + 1;
		//   }
		//   unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar7 == 6) {
		//     if ((unaff_w23 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar26 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar16 = FUN_00a1bb50(in_stack_00000090,uVar15);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar18 = FUN_00a19bf4(uVar15);
		//       iStack0000000000000034 = (uVar16 & 0xff) << (ulong)(iVar18 + 8U & 0x1f);
		//     }
		//     unaff_w28 = iVar26 + 1;
		//     uStack0000000000000058 = uVar15;
		//   }
		//   else if (bVar6 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),iVar17,unaff_w21);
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
		//         iVar18 = *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//         if (lVar28 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar28 = *(long *)(lVar24 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = unaff_w26 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar19 = FUN_00bd47c8(lVar28,0);
		//             lVar24 = *(long *)(unaff_x29 + -0x60);
		//             unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             iVar17 = 0;
		//             iStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar16 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar28 + 0x18) <= (int)uVar16) break;
		//             lVar28 = *(long *)(lVar24 + 0x28);
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar29 = (long)(int)uVar16;
		//             if (*(uint *)(lVar28 + 0x18) <= uVar16) {
		//               uVar22 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar22,0,0);
		//             }
		//             uVar16 = uVar16 + 1;
		//             *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar28 + lVar29 + 0x20);
		//             lVar28 = *(long *)(lVar24 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto FUN_00a1e268;
		//       }
		//       pbVar27 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar27 = bVar6;
		//       bVar8 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar27;
		//       pbVar27[1] = bVar8;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar9 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar9;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar16 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar5 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar16 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar9;
		//         if (uVar16 < 4) goto LAB_00a1e744;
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
		//       iVar18 = 1;
		//     }
		//     else {
		//       iVar18 = 1;
		// FUN_00a1e268:
		//       bVar5 = false;
		//       uVar16 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,lVar25,iVar26,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar24 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar7;
		//         bVar6 = FUN_00a1bb50(in_stack_00000090,uVar15);
		//         pbStack0000000000000068[1] = bVar6;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar16)) {
		//           bVar6 = FUN_00a1bc08(in_stack_00000090,uVar15,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar6;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar16 < 3) {
		// LAB_00a1e978:
		//           bVar4 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar6 = FUN_00a19bf4(uVar15);
		//           pbStack0000000000000068[3] = bVar6;
		//           if (uVar16 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar15 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar15 + 0x9a & 0xffff) < 0x38) {
		//             bVar4 = true;
		//           }
		//           else {
		//             uVar20 = uVar15 >> 8 & 0xff;
		//             if (0x32 < uVar20) goto LAB_00a1e978;
		//             if ((uVar15 & 0xffff) < 0x309d) {
		//               bVar4 = 0x3098 < (uVar15 & 0xffff);
		//             }
		//             else {
		//               if (uVar20 < 0x31) {
		//                 bVar4 = (uVar15 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar4 = 0x2e < (uVar15 - 0x32d0 & 0xffff);
		//             }
		//             bVar4 = !bVar4;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar7) {
		//           uStack0000000000000058 = uVar15;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar28 = *(long *)(lVar24 + 0x28);
		//       unaff_w28 = iVar26 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//       if (lVar28 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_x24 = *(long *)(lVar24 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = iVar26 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w25 = FUN_00bd47c8(unaff_x24,0);
		//           unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar24 = lVar25;
		//           unaff_w28 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         uVar16 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar16 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar28 + 0x18) <= (int)uVar16) break;
		//           lVar28 = *(long *)(lVar24 + 0x28);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar16;
		//           if (*(uint *)(lVar28 + 0x18) <= uVar16) {
		//             uVar22 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar22,0,0);
		//           }
		//           uVar16 = uVar16 + 1;
		//           in_stack_00000028[lVar29] = *(byte *)(lVar28 + lVar29 + 0x20);
		//           lVar28 = *(long *)(lVar24 + 0x28);
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         uVar16 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       bVar4 = false;
		// LAB_00a1e2ac:
		//       unaff_w28 = iVar26 + 1;
		//     }
		//     iVar17 = iVar18 + iVar17;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar26 = iVar17 - unaff_w21;
		//       while (iVar26 < 0 != SBORROW4(iVar17,unaff_w21)) {
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar14 = FUN_00bd4a18(lVar28,iVar17,0);
		//         cVar11 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//         if (cVar11 != '\x01') break;
		//         cVar11 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar11 == '\0') {
		//           cVar11 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar14 = FUN_00bd4a18(lVar28,iVar17,0);
		//         cVar10 = FUN_00a1bc08(in_stack_00000090,uVar14,0);
		//         iVar17 = iVar17 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar10 + cVar11;
		//         iVar26 = iVar17 - unaff_w21;
		//       }
		//       if (unaff_w28 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(lVar25,unaff_w28,0);
		//           cVar11 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//           if (cVar11 != '\x01') break;
		//           bVar6 = pbStack0000000000000068[2];
		//           if (bVar6 == 0) {
		//             bVar6 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(lVar25,unaff_w28,0);
		//           cVar11 = FUN_00a1bc08(in_stack_00000090,uVar14,0);
		//           iVar26 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar11 + bVar6;
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           unaff_w28 = unaff_w28 + 1;
		//         } while (unaff_w28 < iVar26);
		//       }
		//     }
		//     pbVar27 = *(byte **)(unaff_x29 + -0x78);
		//     unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//     if ((uint)*pbVar27 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar27 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar27[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar27[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     unaff_w23 = 1;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar16 != 1) {
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) &&
		//          ((uint)pbVar27[2] - (uint)pbStack0000000000000068[2] != 0)) {
		//         unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if ((in_stack_00000018 & 0x100000000) != 0) {
		//           return -1;
		//         }
		//         unaff_w23 = 1;
		//         if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//           unaff_w23 = 2;
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         in_stack_00000020._4_4_ = (uint)pbVar27[2] - (uint)pbStack0000000000000068[2];
		//         goto LAB_00a1ec28;
		//       }
		//       unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w23 = 2;
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) != 2) {
		//         if ((uint)pbVar27[3] - (uint)pbStack0000000000000068[3] == 0) {
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           unaff_w23 = 3;
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//           if ((bool)(bVar5 ^ bVar4)) {
		//             unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//             lVar24 = *(long *)(unaff_x29 + -0x60);
		//             if ((in_stack_00000018 & 0x100000000) != 0) {
		//               return -1;
		//             }
		//             in_stack_00000020._4_4_ = -1;
		//             if (bVar5) {
		//               in_stack_00000020._4_4_ = 1;
		//             }
		//             unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//             unaff_w23 = 3;
		//             goto LAB_00a1ec28;
		//           }
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           if (!bVar5) goto LAB_00a1eb94;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar16 = FUN_00a1a0c8(uStack0000000000000078);
		//           uVar20 = FUN_00a1a0c8(uVar15);
		//           puVar2 = PTR_DAT_01433cb0;
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           if (((uVar16 ^ uVar20) & 1) == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar16 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//             iVar26 = 4;
		//             if (in_stack_00000070._4_4_ == 3) {
		//               iVar26 = 5;
		//             }
		//             iVar18 = 3;
		//             if (uVar16 == 0 && in_stack_00000070._4_4_ != 0) {
		//               iVar18 = iVar26;
		//             }
		//             iVar26 = 4;
		//             if (in_stack_00000060._4_4_ == 3) {
		//               iVar26 = 5;
		//             }
		//             iVar1 = 3;
		//             if (uVar16 == 0 && in_stack_00000060._4_4_ != 0) {
		//               iVar1 = iVar26;
		//             }
		//             iVar26 = iVar18 - iVar1;
		//             if (iVar18 - iVar1 == 0) {
		//               if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar16 = uStack0000000000000078 - 0x3041 & 0xffff;
		//               if (uVar16 < 0x54 == (uVar15 - 0x3041 & 0xffff) < 0x54) {
		//                 if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar21 = *(undefined4 *)(unaff_x29 + -100);
		//                 uVar16 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar21);
		//                 uVar15 = FUN_00a1be04(uVar15 & 0xffff,uVar21);
		//                 unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//                 unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//                 lVar28 = *(long *)(unaff_x29 + -0x58);
		//                 lVar24 = *(long *)(unaff_x29 + -0x60);
		//                 if (((uVar16 ^ uVar15) & 1) == 0) goto LAB_00a1eb94;
		//                 iVar26 = 1;
		//                 if ((uVar16 & 1) != 0) {
		//                   iVar26 = -1;
		//                 }
		//               }
		//               else {
		//                 iVar26 = -1;
		//                 if (uVar16 < 0x54) {
		//                   iVar26 = 1;
		//                 }
		//               }
		//             }
		//           }
		//           else {
		//             iVar26 = 1;
		//             if ((uVar16 & 1) != 0) {
		//               iVar26 = -1;
		//             }
		//           }
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w23 = 3;
		//           in_stack_00000020._4_4_ = iVar26;
		//         }
		//         else {
		//           lVar24 = *(long *)(unaff_x29 + -0x60);
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           unaff_w23 = 2;
		//           in_stack_00000020._4_4_ = (uint)pbVar27[3] - (uint)pbStack0000000000000068[3];
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         if ((in_stack_00000018 & 0x100000000) != 0) {
		//           return -1;
		//         }
		//       }
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//   unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//   if (unaff_w23 == 5) {
		//     bVar5 = iStack0000000000000030 != iStack0000000000000034;
		//     iVar26 = 0;
		//     if (bVar5) {
		//       iVar26 = iStack0000000000000034;
		//     }
		//     if (!bVar5) {
		//       iStack000000000000003c = -1;
		//       iStack0000000000000038 = -1;
		//       iStack0000000000000030 = 0;
		//     }
		//     unaff_w23 = 4;
		//     iStack0000000000000034 = iVar26;
		//     if (bVar5) goto LAB_00a1ec28;
		//     unaff_w23 = 5;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1eb94:
		//   while( true ) {
		//     unaff_w26 = iVar17;
		//     *(long *)(unaff_x29 + -0x60) = lVar24;
		//     *(long *)(unaff_x29 + -0x58) = lVar28;
		//     unaff_x20 = (long *)PTR_DAT_01433cb0;
		//     unaff_w22 = *(uint *)(unaff_x29 + -100);
		//     unaff_w21 = iVar19;
		//     if (iVar19 <= unaff_w26) break;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar14 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     lVar25 = *unaff_x20;
		//     if (((*(byte *)(lVar25 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar25 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar25);
		//     }
		//     uVar23 = FUN_00a1c938(uVar14,unaff_w22);
		//     if ((uVar23 & 1) == 0) break;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     iVar17 = unaff_w26 + 1;
		//     lVar25 = unaff_x24;
		// LAB_00a1ec28:
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     unaff_x24 = lVar25;
		//     iVar19 = unaff_w21;
		//   }
		// LAB_00a1ec34:
		//   if (unaff_w28 < unaff_w25) goto code_r0x00a1ec3c;
		//   bVar5 = false;
		//   lVar25 = unaff_x24;
		//   iVar26 = unaff_w28;
		//   goto LAB_00a1ec94;
		// code_r0x00a1ec3c:
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   unaff_w19 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//   param_1 = *unaff_x20;
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) == 0) || (*(int *)(param_1 + 0xd8) != 0))
		//   goto LAB_00a1ec78;
		//   goto code_r0x00a1ec70;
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
		//     uVar14 = FUN_00bd4a18(lVar24,unaff_w26,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar23 = FUN_00a19de8(uVar14);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar14 = FUN_00bd4a18(lVar25,iVar26,0);
		//     lVar24 = *(long *)puVar2;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar23 = FUN_00a19de8(uVar14);
		//     if ((uVar23 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar14 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     uVar21 = FUN_00a1c494(in_stack_00000090,uVar14,uVar15);
		//     uVar16 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000070._4_4_);
		//     if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar14 = FUN_00bd4a18(lVar25,iVar26,0);
		//     uVar21 = FUN_00a1c494(in_stack_00000090,uVar14,uVar15);
		//     bVar6 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar16 & 0xff) - (uint)bVar6;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar24 = *(long *)(unaff_x29 + -0x58);
		//     iVar26 = iVar26 + 1;
		//     unaff_w26 = unaff_w26 + 1;
		//     if (iVar18 <= iVar26) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1efd8:
		//   lVar24 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; unaff_w26 < unaff_w21; unaff_w26 = unaff_w26 + 1) {
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(lVar24,unaff_w26,0);
		//       lVar24 = *(long *)puVar2;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       uVar23 = FUN_00a19de8(uVar14);
		//       if ((uVar23 & 1) == 0) break;
		//       lVar24 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar18 <= iVar26) break;
		//       if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(lVar25,iVar26,0);
		//       lVar24 = *(long *)puVar2;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       uVar23 = FUN_00a19de8(uVar14);
		//       if ((uVar23 & 1) == 0) break;
		//       iVar26 = iVar26 + 1;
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
		//         if (iVar26 == iVar18) {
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
		//     if (iVar26 != iVar18) {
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
