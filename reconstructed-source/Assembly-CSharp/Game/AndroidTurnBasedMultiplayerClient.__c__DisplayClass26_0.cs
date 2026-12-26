// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4124 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass26_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass26_0
{
	// Fields
	public Action<bool, TurnBasedMatch> callback; // 0x10
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x18
	public TurnBasedMatch match; // 0x20
	public Action<AndroidJavaObject> <>9__1; // 0x28
	public Action<AndroidJavaObject> <>9__2; // 0x30

	// Methods

	// RVA: 0xA1AA6C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass26_0$$.ctor @ 0xA1AA6C
		// // public void .ctor() { }
		//
		// void FUN_00a1aa6c(undefined8 param_1)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x25;
		//
		//   lVar2 = FUN_0093f290(param_1,0);
		//   lVar5 = *unaff_x25;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar1 = *(uint *)(lVar2 + 1);
		//   *unaff_x21 = lVar2 + 5;
		//   *unaff_x20 = (ulong)uVar1 + lVar2 + 5;
		//   uVar3 = thunk_FUN_00bd73c0();
		//   if ((uVar3 & 1) == 0) {
		//     uVar3 = thunk_FUN_00bd73c0();
		//     if ((uVar3 & 1) == 0) {
		//       uVar3 = thunk_FUN_00bd73c0();
		//       if ((uVar3 & 1) == 0) {
		//         uVar3 = thunk_FUN_00bd73c0();
		//         if ((uVar3 & 1) == 0) goto LAB_00a1abfc;
		//         lVar2 = *unaff_x25;
		//         if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar2 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar2 + 0xb8) + 0x48) = *unaff_x21;
		//         plVar6 = (long *)(*(long *)(lVar2 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar2 = *unaff_x25;
		//         if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar2 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar2 + 0xb8) + 0x40) = *unaff_x21;
		//         plVar6 = (long *)(*(long *)(lVar2 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar2 = *unaff_x25;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar2 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar2 + 0xb8) + 0x38) = *unaff_x21;
		//       plVar6 = (long *)(*(long *)(lVar2 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar2 = *unaff_x25;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x25;
		//     }
		//     *(long *)(*(long *)(lVar2 + 0xb8) + 0x30) = *unaff_x21;
		//     plVar6 = (long *)(*(long *)(lVar2 + 0xb8) + 0x50);
		//   }
		//   *plVar6 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar3 = FUN_00bd76e8();
		//   if ((uVar3 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar3 = FUN_0093f260(uVar4,0,0);
		//     if ((uVar3 & 1) == 0) {
		//       lVar2 = FUN_0093f290(uVar4,0);
		//       lVar5 = *unaff_x25;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//         lVar5 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x70) = lVar2 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar5 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1EE00
	internal void <Rematch>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass26_0$$<Rematch>b__0 @ 0xA1EE00
		// // internal void <Rematch>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1ee00(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined *puVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   byte bVar6;
		//   byte bVar7;
		//   undefined1 uVar8;
		//   char cVar9;
		//   char cVar10;
		//   byte bVar11;
		//   short sVar12;
		//   short sVar13;
		//   undefined2 uVar14;
		//   uint uVar15;
		//   int iVar16;
		//   int iVar17;
		//   int iVar18;
		//   int iVar19;
		//   uint uVar20;
		//   undefined4 uVar21;
		//   uint uVar22;
		//   undefined8 uVar23;
		//   ulong uVar24;
		//   long lVar25;
		//   int iVar26;
		//   int in_w12;
		//   byte *pbVar27;
		//   int unaff_w19;
		//   long lVar28;
		//   int unaff_w21;
		//   long lVar29;
		//   long unaff_x24;
		//   int unaff_w25;
		//   int unaff_w26;
		//   long lVar30;
		//   long unaff_x27;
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
		// code_r0x00a1ee00:
		//   iStack000000000000008c = iStack0000000000000084;
		//   lVar25 = 0;
		//   *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//   lVar28 = *(long *)(unaff_x29 + -0x60);
		//   lVar29 = unaff_x24;
		//   iVar16 = in_stack_00000088;
		//   iVar17 = unaff_w19;
		//   iVar19 = unaff_w25;
		//   iVar18 = iStack0000000000000080;
		//   if (unaff_x27 != 0) {
		// LAB_00a1eb94:
		//     unaff_w21 = iVar18;
		//     unaff_w26 = iVar16;
		//     unaff_x24 = lVar29;
		//     *(long *)(unaff_x29 + -0x60) = lVar28;
		//     *(long *)(unaff_x29 + -0x58) = unaff_x27;
		//     puVar3 = PTR_DAT_01433cb0;
		//     uVar15 = *(uint *)(unaff_x29 + -100);
		//     unaff_w19 = iVar17;
		//     lVar29 = unaff_x24;
		//     iVar18 = unaff_w21;
		//     if (unaff_w26 < unaff_w21) {
		//       if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//       lVar28 = *(long *)puVar3;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar24 = FUN_00a1c938(uVar14,uVar15);
		//       if ((uVar24 & 1) == 0) goto LAB_00a1ec34;
		//       lVar28 = *(long *)(unaff_x29 + -0x60);
		//       iVar16 = unaff_w26 + 1;
		//       goto LAB_00a1ec28;
		//     }
		// LAB_00a1ec34:
		//     for (; unaff_w19 < iVar19; unaff_w19 = unaff_w19 + 1) {
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//       lVar28 = *(long *)puVar3;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar24 = FUN_00a1c938(uVar14,uVar15);
		//       if ((uVar24 & 1) == 0) {
		//         bVar5 = true;
		//         goto LAB_00a1ec94;
		//       }
		//     }
		//     bVar5 = false;
		// LAB_00a1ec94:
		//     unaff_x27 = lVar25;
		//     unaff_w25 = iVar19;
		//     if (unaff_w21 <= unaff_w26) goto code_r0x00a1ee00;
		//     *(int *)(unaff_x29 + -0x68) = iVar19;
		//     iVar16 = unaff_w26;
		//     if (!bVar5) goto LAB_00a1dd60;
		//     *(long *)(unaff_x29 + -0x80) = lVar25;
		//     if (*(int *)(unaff_x29 + -0x70) < unaff_w26) {
		//       unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//       if (unaff_w19 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       iVar17 = unaff_w19;
		//       if (unaff_w19 < iVar19) {
		//         while( true ) {
		//           if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar12 = FUN_00bd4a18(unaff_x27,iVar16,0);
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar13 = FUN_00bd4a18(unaff_x24,iVar17,0);
		//           if (sVar12 != sVar13) break;
		//           iVar17 = iVar17 + 1;
		//           iVar16 = iVar16 + 1;
		//           if ((iVar19 <= iVar17) || (unaff_w21 <= iVar16)) break;
		//         }
		//       }
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       lVar28 = *(long *)(unaff_x29 + -0x60);
		//       if ((iVar17 != iVar19) && (unaff_x27 = *(long *)(unaff_x29 + -0x58), iVar16 != unaff_w21)) {
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         iVar19 = *(int *)(unaff_x29 + -0x70);
		//         unaff_w19 = iVar17 + -1;
		//         unaff_w26 = iVar16;
		//         do {
		//           unaff_w26 = unaff_w26 + -1;
		//           if (unaff_w26 <= iVar19) break;
		//           if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(unaff_x27,unaff_w26,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//         } while (cVar10 == '\x01');
		//         do {
		//           if (unaff_w19 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//           if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//           unaff_w19 = unaff_w19 + -1;
		//         } while( true );
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//     goto LAB_00a1dda4;
		//   }
		// LAB_00a1ee40:
		//   *(int *)(unaff_x29 + -0x84) = in_w12;
		//   puVar3 = PTR_DAT_01439928;
		//   if (unaff_w19 < unaff_w25) {
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     if ((((unaff_w21 <= unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//         (uVar15 = *(uint *)(unaff_x29 + -100), (uVar15 >> 1 & 1) != 0)) ||
		//        (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//     do {
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//       lVar28 = *(long *)puVar3;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar24 = FUN_00a19de8(uVar14);
		//       if ((uVar24 & 1) == 0) goto LAB_00a1efd8;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//       lVar28 = *(long *)puVar3;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar24 = FUN_00a19de8(uVar14);
		//       if ((uVar24 & 1) == 0) goto LAB_00a1efd8;
		//       if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//       uVar21 = FUN_00a1c494(in_stack_00000090,uVar14,uVar15);
		//       uVar22 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000070._4_4_);
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//       uVar21 = FUN_00a1c494(in_stack_00000090,uVar14,uVar15);
		//       bVar11 = FUN_00a1bc08(in_stack_00000090,uVar21,in_stack_00000060._4_4_);
		//       in_stack_00000020._4_4_ = (uVar22 & 0xff) - (uint)bVar11;
		//       if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       unaff_w19 = unaff_w19 + 1;
		//       unaff_w26 = unaff_w26 + 1;
		//       if (unaff_w25 <= unaff_w19) break;
		//       in_stack_00000020._4_4_ = 0;
		//       in_stack_00000070._4_4_ = 0;
		//       in_stack_00000060._4_4_ = 0;
		//     } while (unaff_w26 < unaff_w21);
		//   }
		//   else {
		// LAB_00a1efd8:
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//     if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//       for (; unaff_w26 < unaff_w21; unaff_w26 = unaff_w26 + 1) {
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar14 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//         lVar28 = *(long *)puVar3;
		//         if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar28);
		//         }
		//         uVar24 = FUN_00a19de8(uVar14);
		//         if ((uVar24 & 1) == 0) break;
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//       }
		//       do {
		//         if (unaff_w25 <= unaff_w19) break;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//         lVar28 = *(long *)puVar3;
		//         if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar28);
		//         }
		//         uVar24 = FUN_00a19de8(uVar14);
		//         if ((uVar24 & 1) == 0) break;
		//         unaff_w19 = unaff_w19 + 1;
		//       } while( true );
		//     }
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1f11c;
		//   }
		//   if ((iStack000000000000003c < 0) || (-1 < iStack0000000000000038)) {
		//     if ((iStack000000000000003c < 0) && (-1 < iStack0000000000000038)) {
		//       in_stack_00000020._4_4_ = 1;
		//     }
		//     else {
		//       in_stack_00000020._4_4_ = iStack0000000000000038 - iStack000000000000003c;
		//       if ((in_stack_00000020._4_4_ == 0) &&
		//          (in_stack_00000020._4_4_ = iStack0000000000000030 - iStack0000000000000034,
		//          in_stack_00000020._4_4_ == 0)) {
		//         if (unaff_w19 == unaff_w25) {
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
		//     if (unaff_w19 != unaff_w25) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// LAB_00a1dd60:
		//   unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//   iStack000000000000005c = iStack0000000000000048;
		//   unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//   lVar28 = 0;
		//   *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//   lVar29 = *(long *)(unaff_x29 + -0x60);
		//   iVar17 = iStack000000000000004c;
		//   iVar19 = iStack0000000000000044;
		//   if (*(long *)(unaff_x29 + -0x60) == 0) goto LAB_00a1ee40;
		//   goto LAB_00a1eb94;
		// LAB_00a1dcdc:
		//   if (unaff_w26 <= iVar19) goto LAB_00a1dd10;
		//   if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar14 = FUN_00bd4a18(unaff_x27,unaff_w26,0);
		//   uVar24 = FUN_00a1c9cc(in_stack_00000090,uVar14);
		//   if ((uVar24 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w26 = unaff_w26 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar19 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar19 < unaff_w19; unaff_w19 = unaff_w19 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//     uVar24 = FUN_00a1c9cc(in_stack_00000090,uVar14);
		//     if ((uVar24 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = iVar16;
		//   *(int *)(unaff_x29 + -0x6c) = iVar17;
		//   uVar15 = *(uint *)(unaff_x29 + -100);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = in_w12;
		//   uVar14 = FUN_00bd4a18(unaff_x27,unaff_w26,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar14,uVar15);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar14 = FUN_00bd4a18(unaff_x24,unaff_w19,0);
		//   uVar22 = FUN_00a1c494(in_stack_00000090,uVar14,uVar15);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   iVar17 = unaff_w19;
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
		//     lVar28 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar28;
		//     if (lVar28 == 0) {
		//       lVar28 = *(long *)(unaff_x29 + -0x60);
		//       in_w12 = *(int *)(unaff_x29 + -0x84);
		//       iVar16 = unaff_w26 + 1;
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar22);
		//   iVar16 = unaff_w26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar28 = *(long *)(unaff_x29 + -0x60);
		//       in_w12 = *(int *)(unaff_x29 + -0x84);
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       unaff_w19 = unaff_w19 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar22 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,uVar15);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar11 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar11 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar15 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (lVar25 != 0) {
		//         iStack0000000000000038 = in_stack_00000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar28 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     iVar16 = unaff_w26 + 1;
		//   }
		//   in_w12 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((in_w12 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = unaff_w19 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uVar22);
		//       lVar28 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       iVar17 = FUN_00a19bf4(uVar22);
		//       iStack0000000000000034 = (uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//     }
		//     unaff_w19 = unaff_w19 + 1;
		//     uStack0000000000000058 = uVar22;
		//   }
		//   else if (bVar11 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar28 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),iVar16,unaff_w21);
		//     }
		//     else {
		//       lVar28 = 0;
		//     }
		//     if (*(long *)(unaff_x29 + -0x78) == 0) {
		//       if (lVar28 != 0) {
		//         if (*(long *)(lVar28 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar25 = *(long *)(lVar28 + 0x28);
		//         iVar19 = *(int *)(*(long *)(lVar28 + 0x18) + 0x18);
		//         if (lVar25 == 0) {
		//           if (*(long *)(unaff_x29 + -0x80) == 0) {
		//             lVar25 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar28 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_x27 = *(long *)(lVar28 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             in_stack_00000088 = unaff_w26 + *(int *)(*(long *)(lVar28 + 0x18) + 0x18);
		//             if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar18 = FUN_00bd47c8(unaff_x27,0);
		//             lVar28 = *(long *)(unaff_x29 + -0x60);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             in_w12 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             iVar16 = 0;
		//             iVar19 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000080 = unaff_w21;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar15 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar25 + 0x18) <= (int)uVar15) break;
		//             lVar25 = *(long *)(lVar28 + 0x28);
		//             if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar30 = (long)(int)uVar15;
		//             if (*(uint *)(lVar25 + 0x18) <= uVar15) {
		//               uVar23 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar23,0,0);
		//             }
		//             uVar15 = uVar15 + 1;
		//             *(undefined1 *)(lVar30 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar25 + lVar30 + 0x20);
		//             lVar25 = *(long *)(lVar28 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto FUN_00a1e268;
		//       }
		//       pbVar27 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar27 = bVar11;
		//       bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar27;
		//       pbVar27[1] = bVar7;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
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
		//       if (1 < bVar11) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar19 = 1;
		//     }
		//     else {
		//       iVar19 = 1;
		// FUN_00a1e268:
		//       bVar5 = false;
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (in_stack_00000060._4_4_ == 0) {
		//       lVar28 = FUN_00a1be8c(in_stack_00000090,unaff_x24,unaff_w19,*(undefined4 *)(unaff_x29 + -0x68)
		//                            );
		//     }
		//     else {
		//       lVar28 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar28 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar6;
		//         bVar11 = FUN_00a1bb50(in_stack_00000090,uVar22);
		//         pbStack0000000000000068[1] = bVar11;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//           bVar11 = FUN_00a1bc08(in_stack_00000090,uVar22,in_stack_00000060._4_4_);
		//           pbStack0000000000000068[2] = bVar11;
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar15 < 3) {
		// LAB_00a1e978:
		//           bVar4 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar11 = FUN_00a19bf4(uVar22);
		//           pbStack0000000000000068[3] = bVar11;
		//           if (uVar15 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uVar22 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uVar22 + 0x9a & 0xffff) < 0x38) {
		//             bVar4 = true;
		//           }
		//           else {
		//             uVar20 = uVar22 >> 8 & 0xff;
		//             if (0x32 < uVar20) goto LAB_00a1e978;
		//             if ((uVar22 & 0xffff) < 0x309d) {
		//               bVar4 = 0x3098 < (uVar22 & 0xffff);
		//             }
		//             else {
		//               if (uVar20 < 0x31) {
		//                 bVar4 = (uVar22 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar4 = 0x2e < (uVar22 - 0x32d0 & 0xffff);
		//             }
		//             bVar4 = !bVar4;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar6) {
		//           uStack0000000000000058 = uVar22;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar28 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar25 = *(long *)(lVar28 + 0x28);
		//       iVar17 = unaff_w19 + *(int *)(*(long *)(lVar28 + 0x18) + 0x18);
		//       if (lVar25 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar28 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = *(long *)(lVar28 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = unaff_w19 + *(int *)(*(long *)(lVar28 + 0x18) + 0x18);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar19 = FUN_00bd47c8(lVar29,0);
		//           in_w12 = *(int *)(unaff_x29 + -0x84);
		//           unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           lVar25 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar28 = unaff_x24;
		//           iVar17 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar25 + 0x18) <= (int)uVar15) break;
		//           lVar25 = *(long *)(lVar28 + 0x28);
		//           if (lVar25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar30 = (long)(int)uVar15;
		//           if (*(uint *)(lVar25 + 0x18) <= uVar15) {
		//             uVar23 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar23,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           in_stack_00000028[lVar30] = *(byte *)(lVar25 + lVar30 + 0x20);
		//           lVar25 = *(long *)(lVar28 + 0x28);
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar4 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//       bVar4 = false;
		// LAB_00a1e2ac:
		//       iVar17 = unaff_w19 + 1;
		//     }
		//     iVar16 = iVar19 + iVar16;
		//     unaff_w19 = iVar17;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar19 = iVar16 - unaff_w21;
		//       while (iVar19 < 0 != SBORROW4(iVar16,unaff_w21)) {
		//         if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar14 = FUN_00bd4a18(unaff_x27,iVar16,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//         if (cVar10 != '\x01') break;
		//         cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar10 == '\0') {
		//           cVar10 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar14 = FUN_00bd4a18(unaff_x27,iVar16,0);
		//         cVar9 = FUN_00a1bc08(in_stack_00000090,uVar14,0);
		//         iVar16 = iVar16 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//         iVar19 = iVar16 - unaff_w21;
		//       }
		//       if (iVar17 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(unaff_x24,iVar17,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar14);
		//           unaff_w19 = iVar17;
		//           if (cVar10 != '\x01') break;
		//           bVar11 = pbStack0000000000000068[2];
		//           if (bVar11 == 0) {
		//             bVar11 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar14 = FUN_00bd4a18(unaff_x24,iVar17,0);
		//           cVar10 = FUN_00a1bc08(in_stack_00000090,uVar14,0);
		//           iVar19 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar10 + bVar11;
		//           unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//           iVar17 = iVar17 + 1;
		//           unaff_w19 = iVar17;
		//         } while (iVar17 < iVar19);
		//       }
		//     }
		//     pbVar27 = *(byte **)(unaff_x29 + -0x78);
		//     if ((uint)*pbVar27 - (uint)*pbStack0000000000000068 != 0) {
		//       return (uint)*pbVar27 - (uint)*pbStack0000000000000068;
		//     }
		//     if ((uint)pbVar27[1] - (uint)pbStack0000000000000068[1] != 0) {
		//       return (uint)pbVar27[1] - (uint)pbStack0000000000000068[1];
		//     }
		//     lVar25 = *(long *)(unaff_x29 + -0x80);
		//     in_w12 = 1;
		//     lVar28 = *(long *)(unaff_x29 + -0x60);
		//     iVar17 = unaff_w19;
		//     iVar19 = *(int *)(unaff_x29 + -0x68);
		//     if (uVar15 == 1) goto LAB_00a1eb94;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//        ((uint)pbVar27[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       in_w12 = 2;
		//       unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//       lVar28 = *(long *)(unaff_x29 + -0x60);
		//       iVar19 = *(int *)(unaff_x29 + -0x68);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar27[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         in_w12 = 3;
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         lVar28 = *(long *)(unaff_x29 + -0x60);
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar5 ^ bVar4)) {
		//           iVar19 = *(int *)(unaff_x29 + -0x68);
		//           lVar28 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar5) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           lVar25 = *(long *)(unaff_x29 + -0x80);
		//           in_w12 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         in_w12 = *(int *)(unaff_x29 + -0x84);
		//         lVar28 = *(long *)(unaff_x29 + -0x60);
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         if (!bVar5) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar20 = FUN_00a1a0c8(uVar22);
		//         puVar3 = PTR_DAT_01433cb0;
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar20) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar26 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar26 = 5;
		//           }
		//           iVar1 = 3;
		//           if (uVar15 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar1 = iVar26;
		//           }
		//           iVar26 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar26 = 5;
		//           }
		//           iVar2 = 3;
		//           if (uVar15 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar2 = iVar26;
		//           }
		//           iVar26 = iVar1 - iVar2;
		//           if (iVar1 - iVar2 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (uVar22 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar21 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar21);
		//               uVar22 = FUN_00a1be04(uVar22 & 0xffff,uVar21);
		//               lVar25 = *(long *)(unaff_x29 + -0x80);
		//               in_w12 = *(int *)(unaff_x29 + -0x84);
		//               unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//               lVar28 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar15 ^ uVar22) & 1) == 0) goto LAB_00a1eb94;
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
		//         lVar28 = *(long *)(unaff_x29 + -0x60);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         in_w12 = 3;
		//         in_stack_00000020._4_4_ = iVar26;
		//       }
		//       else {
		//         lVar28 = *(long *)(unaff_x29 + -0x60);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         iVar19 = *(int *)(unaff_x29 + -0x68);
		//         in_w12 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar27[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     iVar19 = *(int *)(unaff_x29 + -0x68);
		//     lVar28 = *(long *)(unaff_x29 + -0x60);
		//     if ((in_stack_00000018 & 0x100000000) != 0) {
		//       return -1;
		//     }
		//     in_w12 = 1;
		//     if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//       in_w12 = 2;
		//     }
		//     lVar25 = *(long *)(unaff_x29 + -0x80);
		//     in_stack_00000020._4_4_ = (uint)pbVar27[2] - (uint)pbStack0000000000000068[2];
		//     goto LAB_00a1ec28;
		//   }
		//   lVar28 = *(long *)(unaff_x29 + -0x60);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		//   iVar19 = *(int *)(unaff_x29 + -0x68);
		//   iVar17 = unaff_w19;
		//   if (in_w12 != 5) goto LAB_00a1eb94;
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
		//   in_w12 = 4;
		//   iStack0000000000000034 = iVar17;
		//   if (!bVar5) {
		//     in_w12 = 5;
		//   }
		// LAB_00a1ec28:
		//   unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//   iVar17 = unaff_w19;
		//   goto LAB_00a1eb94;
		// }
	}

	// RVA: 0xA1F0B4
	internal void <Rematch>b__1(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass26_0$$<Rematch>b__1 @ 0xA1F0B4
		// // internal void <Rematch>b__1(AndroidJavaObject turnBasedMatch) { }
		//
		// undefined8 FUN_00a1f0b4(void)
		//
		// {
		//   undefined8 uVar1;
		//   int unaff_w23;
		//   int unaff_w26;
		//
		//   if (unaff_w26 == unaff_w23) {
		//     uVar1 = 0xffffffff;
		//   }
		//   else {
		//     uVar1 = 1;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0xA1F138
	internal void <Rematch>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass26_0$$<Rematch>b__2 @ 0xA1F138
		// // internal void <Rematch>b__2(AndroidJavaObject e) { }
		//
		// void FUN_00a1f138(void)
		//
		// {
		//   return;
		// }
	}
}
