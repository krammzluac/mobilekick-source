// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4122 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass24_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass24_0
{
	// Fields
	public Action<bool> callback; // 0x10
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x18
	public TurnBasedMatch match; // 0x20
	public Action<string> <>9__1; // 0x28
	public Action<AndroidJavaObject> <>9__2; // 0x30

	// Methods

	// RVA: 0xA1A834
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass24_0$$.ctor @ 0xA1A834
		// // public void .ctor() { }
		//
		// void FUN_00a1a834(ulong param_1,undefined8 param_2,undefined8 param_3,long *param_4,long *param_5,
		//                  undefined8 param_6,undefined8 *param_7)
		//
		// {
		//   uint uVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long *plVar8;
		//   long unaff_x22;
		//   long lVar9;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144c970);
		//     *(undefined1 *)(unaff_x22 + 0xfc0) = 1;
		//   }
		//   puVar3 = PTR_DAT_01439928;
		//   if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00a1a1b8();
		//   puVar2 = PTR_DAT_01433398;
		//   if ((uVar4 & 1) == 0) {
		//     return;
		//   }
		//   uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01433398,0);
		//   if ((uVar4 & 1) == 0) {
		//     uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01455b00,0);
		//     if ((uVar4 & 1) == 0) {
		//       uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_0141f858,0);
		//       if ((uVar4 & 1) == 0) {
		//         uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01454d80,0);
		//         if ((uVar4 & 1) == 0) {
		//           return;
		//         }
		//         lVar5 = *(long *)puVar3;
		//         lVar9 = *(long *)PTR_DAT_01424da0;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x48);
		//         plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar5 = *(long *)puVar3;
		//         lVar9 = *(long *)PTR_DAT_0143b1e8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x40);
		//         plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar5 = *(long *)puVar3;
		//       lVar9 = *(long *)PTR_DAT_0144a7a8;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x38);
		//       plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     lVar9 = *(long *)PTR_DAT_01449ff0;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x30);
		//     plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x50);
		//   }
		//   lVar5 = *plVar8;
		//   *param_5 = lVar5;
		//   if (lVar9 == 0) {
		//     return;
		//   }
		//   if (lVar5 != 0) {
		//     return;
		//   }
		//   uVar6 = FUN_00bd57d4(*(undefined8 *)PTR_DAT_0143ba30,lVar9,0);
		//   lVar5 = *(long *)puVar3;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar6 = FUN_00a1a220(uVar6);
		//   uVar4 = FUN_0093f260(uVar6,0,0);
		//   if ((uVar4 & 1) != 0) {
		//     return;
		//   }
		//   lVar5 = FUN_0093f290(uVar6,0);
		//   lVar7 = *(long *)puVar3;
		//   if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar7);
		//   }
		//   uVar1 = *(uint *)(lVar5 + 1);
		//   *param_4 = lVar5 + 5;
		//   *param_5 = (ulong)uVar1 + lVar5 + 5;
		//   uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)puVar2,0);
		//   if ((uVar4 & 1) == 0) {
		//     uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01455b00,0);
		//     if ((uVar4 & 1) == 0) {
		//       uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_0141f858,0);
		//       if ((uVar4 & 1) == 0) {
		//         uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01454d80,0);
		//         if ((uVar4 & 1) == 0) goto LAB_00a1abfc;
		//         lVar5 = *(long *)puVar3;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *(long *)(*(long *)(lVar5 + 0xb8) + 0x48) = *param_4;
		//         plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar5 = *(long *)puVar3;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *(long *)(*(long *)(lVar5 + 0xb8) + 0x40) = *param_4;
		//         plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x38) = *param_4;
		//       plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     *(long *)(*(long *)(lVar5 + 0xb8) + 0x30) = *param_4;
		//     plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x50);
		//   }
		//   *plVar8 = *param_5;
		// LAB_00a1abfc:
		//   uVar4 = FUN_00bd76e8(lVar9,*(undefined8 *)PTR_DAT_01424da0,0);
		//   if ((uVar4 & 1) == 0) {
		//     if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar6 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar4 = FUN_0093f260(uVar6,0,0);
		//     if ((uVar4 & 1) == 0) {
		//       lVar5 = FUN_0093f290(uVar6,0);
		//       lVar9 = *(long *)puVar3;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//         lVar9 = *(long *)puVar3;
		//       }
		//       *(long *)(*(long *)(lVar9 + 0xb8) + 0x70) = lVar5 + 5;
		//       *param_7 = *(undefined8 *)(*(long *)(lVar9 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1E8F8
	internal void <Cancel>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass24_0$$<Cancel>b__0 @ 0xA1E8F8
		// // internal void <Cancel>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1e8f8(long param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   byte bVar7;
		//   byte bVar8;
		//   byte bVar9;
		//   undefined1 uVar10;
		//   char cVar11;
		//   char cVar12;
		//   undefined2 uVar13;
		//   short sVar14;
		//   short sVar15;
		//   int iVar16;
		//   int iVar17;
		//   uint uVar18;
		//   uint uVar19;
		//   undefined4 uVar20;
		//   undefined8 uVar21;
		//   ulong uVar22;
		//   int iVar23;
		//   uint in_w8;
		//   long lVar24;
		//   long lVar25;
		//   byte *pbVar26;
		//   int iVar27;
		//   long lVar28;
		//   int unaff_w23;
		//   long unaff_x24;
		//   long lVar29;
		//   int iVar30;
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
		// code_r0x00a1e8f8:
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar18 = FUN_00a1a0c8(uStack0000000000000078);
		//   uVar19 = FUN_00a1a0c8(uStack0000000000000060);
		//   puVar3 = PTR_DAT_01433cb0;
		//   iVar16 = *(int *)(unaff_x29 + -0x68);
		//   if (((uVar18 ^ uVar19) & 1) == 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar18 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//     iVar17 = 4;
		//     if (in_stack_00000070._4_4_ == 3) {
		//       iVar17 = 5;
		//     }
		//     iVar23 = 3;
		//     if (uVar18 == 0 && in_stack_00000070._4_4_ != 0) {
		//       iVar23 = iVar17;
		//     }
		//     iVar17 = 4;
		//     if (iStack0000000000000064 == 3) {
		//       iVar17 = 5;
		//     }
		//     iVar27 = 3;
		//     if (uVar18 == 0 && iStack0000000000000064 != 0) {
		//       iVar27 = iVar17;
		//     }
		//     iVar17 = iVar23 - iVar27;
		//     if (iVar23 - iVar27 == 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar18 = uStack0000000000000078 - 0x3041 & 0xffff;
		//       if (uVar18 < 0x54 == (uStack0000000000000060 - 0x3041 & 0xffff) < 0x54) {
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar20 = *(undefined4 *)(unaff_x29 + -100);
		//         uVar18 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar20);
		//         uVar19 = FUN_00a1be04(uStack0000000000000060 & 0xffff,uVar20);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         iVar23 = *(int *)(unaff_x29 + -0x84);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         lVar28 = unaff_x24;
		//         iVar17 = unaff_w23;
		//         if (((uVar18 ^ uVar19) & 1) == 0) goto LAB_00a1eb94;
		//         iVar17 = 1;
		//         if ((uVar18 & 1) != 0) {
		//           iVar17 = -1;
		//         }
		//       }
		//       else {
		//         iVar17 = -1;
		//         if (uVar18 < 0x54) {
		//           iVar17 = 1;
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     iVar17 = 1;
		//     if ((uVar18 & 1) != 0) {
		//       iVar17 = -1;
		//     }
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		//   iVar23 = 3;
		//   in_stack_00000020._4_4_ = iVar17;
		// LAB_00a1e5bc:
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   lVar28 = unaff_x24;
		//   iVar17 = unaff_w23;
		//   if ((in_stack_00000018 & 0x100000000) != 0) {
		//     return -1;
		//   }
		// LAB_00a1eb94:
		//   unaff_w23 = iVar17;
		//   iVar30 = unaff_w27;
		//   unaff_x24 = lVar28;
		//   *(long *)(unaff_x29 + -0x60) = lVar24;
		//   *(long *)(unaff_x29 + -0x58) = lVar29;
		//   puVar3 = PTR_DAT_01433cb0;
		//   uVar18 = *(uint *)(unaff_x29 + -100);
		//   iVar27 = unaff_w28;
		//   lVar28 = unaff_x24;
		//   iVar17 = unaff_w23;
		//   if (iVar30 < unaff_w23) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar30,0);
		//     lVar24 = *(long *)puVar3;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a1c938(uVar13,uVar18);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1ec34;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     unaff_w27 = iVar30 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar27 < iVar16; iVar27 = iVar27 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     lVar24 = *(long *)puVar3;
		//     if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar24);
		//     }
		//     uVar22 = FUN_00a1c938(uVar13,uVar18);
		//     if ((uVar22 & 1) == 0) {
		//       bVar6 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar6 = false;
		// LAB_00a1ec94:
		//   unaff_w28 = iVar27;
		//   if (unaff_w23 <= iVar30) {
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar4 = 0;
		//     lVar29 = lVar25;
		//     iVar1 = iVar16;
		//     iVar17 = iStack0000000000000080;
		//     unaff_w27 = iStack0000000000000088;
		//     lVar2 = lVar25;
		// joined_r0x00a1ee3c:
		//     lVar25 = lVar4;
		//     if (lVar2 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = iVar23;
		//       puVar3 = PTR_DAT_01439928;
		//       if (iVar1 <= iVar27) goto LAB_00a1efd8;
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w23 <= iVar30) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar18 = *(uint *)(unaff_x29 + -100), (uVar18 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = iVar16;
		//   unaff_w27 = iVar30;
		//   if (!bVar6) {
		//     lVar28 = *(long *)(unaff_x29 + -0x60);
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     iVar1 = *(int *)(unaff_x29 + -0x68);
		//     lVar24 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar4 = lVar25;
		//     unaff_w28 = iStack000000000000004c;
		//     iVar16 = iStack0000000000000044;
		//     iStack000000000000005c = iStack0000000000000048;
		//     lVar2 = lVar28;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = lVar25;
		//   if (*(int *)(unaff_x29 + -0x70) < iVar30) {
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar27 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     iVar16 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar27 < iVar16) {
		//       while( true ) {
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar14 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar15 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar14 != sVar15) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         unaff_w27 = unaff_w27 + 1;
		//         if ((iVar16 <= unaff_w28) || (unaff_w23 <= unaff_w27)) break;
		//       }
		//     }
		//     lVar25 = *(long *)(unaff_x29 + -0x80);
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w28 != iVar16) && (lVar29 = *(long *)(unaff_x29 + -0x58), unaff_w27 != unaff_w23)) {
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       iVar16 = *(int *)(unaff_x29 + -0x70);
		//       iVar27 = unaff_w28 + -1;
		//       iVar30 = unaff_w27;
		//       do {
		//         iVar30 = iVar30 + -1;
		//         if (iVar30 <= iVar16) break;
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar13 = FUN_00bd4a18(lVar29,iVar30,0);
		//         cVar12 = FUN_00a1ba98(in_stack_00000090,uVar13);
		//       } while (cVar12 == '\x01');
		//       do {
		//         if (iVar27 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//         cVar12 = FUN_00a1ba98(in_stack_00000090,uVar13);
		//         if (cVar12 != '\x01') goto LAB_00a1dcdc;
		//         iVar27 = iVar27 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   goto LAB_00a1dda4;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     iStack0000000000000064 = 0;
		//     if (unaff_w23 <= iVar30) break;
		// LAB_00a1ee84:
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(lVar28,iVar30,0);
		//     lVar28 = *(long *)puVar3;
		//     if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar28);
		//     }
		//     uVar22 = FUN_00a19de8(uVar13);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     lVar28 = *(long *)puVar3;
		//     if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar28);
		//     }
		//     uVar22 = FUN_00a19de8(uVar13);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),iVar30,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar13,uVar18);
		//     uVar19 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar13,uVar18);
		//     bVar7 = FUN_00a1bc08(in_stack_00000090,uVar20,iStack0000000000000064);
		//     in_stack_00000020._4_4_ = (uVar19 & 0xff) - (uint)bVar7;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     iVar27 = iVar27 + 1;
		//     iVar30 = iVar30 + 1;
		//     if (iVar1 <= iVar27) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (iVar30 <= iVar16) goto LAB_00a1dd10;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar13 = FUN_00bd4a18(lVar29,iVar30,0);
		//   uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar13);
		//   if ((uVar22 & 1) != 0) goto LAB_00a1dd10;
		//   iVar30 = iVar30 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar16 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar16 < iVar27; iVar27 = iVar27 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//     uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar13);
		//     if ((uVar22 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = unaff_w27;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   uVar18 = *(uint *)(unaff_x29 + -100);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = iVar23;
		//   uVar13 = FUN_00bd4a18(lVar29,iVar30,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar13,uVar18);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//   uStack0000000000000060 = FUN_00a1c494(in_stack_00000090,uVar13,uVar18);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w28 = iVar27;
		//   if (in_stack_00000070._4_4_ == 0) {
		// LAB_00a1de48:
		//     *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//   }
		//   else {
		//     if (-1 < *(int *)(in_stack_00000050 + 0x28)) {
		//       uStack0000000000000078 =
		//            FUN_00a1c704(in_stack_00000090,*(int *)(in_stack_00000050 + 0x28),in_stack_00000070._4_4_
		//                         ,uVar18);
		//       goto LAB_00a1de48;
		//     }
		//     lVar24 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar24;
		//     if (lVar24 == 0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       iVar23 = *(int *)(unaff_x29 + -0x84);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w27 = iVar30 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   iStack0000000000000064 = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000060);
		//   unaff_w27 = iVar30;
		//   if (iStack0000000000000064 == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       iVar23 = *(int *)(unaff_x29 + -0x84);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       iVar27 = iVar27 + 1;
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uStack0000000000000060 =
		//          FUN_00a1c704(in_stack_00000090,uStack0000000000000058,iStack0000000000000064,uVar18);
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar7 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar8 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar7 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((uVar18 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = iVar30 - iStack000000000000008c;
		//       if (lVar25 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar18 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar18 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     unaff_w27 = iVar30 + 1;
		//   }
		//   iVar23 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar8 == 6) {
		//     if ((iVar23 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar27 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar18 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000060);
		//       lVar24 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar24 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar24 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar24);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000060);
		//       iStack0000000000000034 = (uVar18 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     iVar27 = iVar27 + 1;
		//     uStack0000000000000058 = uStack0000000000000060;
		//   }
		//   else if (bVar7 != 6) {
		//     if (in_stack_00000070._4_4_ == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),unaff_w27,unaff_w23
		//                            );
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
		//             lVar25 = *(long *)(unaff_x29 + -0x58);
		//             if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar29 = *(long *)(lVar24 + 0x20);
		//             uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//             iStack0000000000000088 = iVar30 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar17 = FUN_00bd47c8(lVar29,0);
		//             lVar24 = *(long *)(unaff_x29 + -0x60);
		//             iVar16 = *(int *)(unaff_x29 + -0x68);
		//             iStack0000000000000084 = iStack000000000000008c;
		//             iVar23 = *(int *)(unaff_x29 + -0x84);
		//             *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//             iStack000000000000008c = 0;
		//             unaff_w27 = 0;
		//             iStack0000000000000080 = unaff_w23;
		//             goto LAB_00a1eb94;
		//           }
		//           *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//         }
		//         else {
		//           uVar18 = 0;
		//           *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//           while( true ) {
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar29 + 0x18) <= (int)uVar18) break;
		//             lVar29 = *(long *)(lVar24 + 0x28);
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar25 = (long)(int)uVar18;
		//             if (*(uint *)(lVar29 + 0x18) <= uVar18) {
		//               uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar21,0,0);
		//             }
		//             uVar18 = uVar18 + 1;
		//             *(undefined1 *)(lVar25 + *(long *)(unaff_x29 + -0x78)) =
		//                  *(undefined1 *)(lVar29 + lVar25 + 0x20);
		//             lVar29 = *(long *)(lVar24 + 0x28);
		//           }
		//           *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//           *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//         }
		//         goto FUN_00a1e268;
		//       }
		//       pbVar26 = *(byte **)(in_stack_00000050 + 0x18);
		//       *pbVar26 = bVar7;
		//       bVar9 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       *(byte **)(unaff_x29 + -0x78) = pbVar26;
		//       pbVar26[1] = bVar9;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//         uVar10 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar10;
		//       }
		//       if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//         uVar18 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//         bVar6 = false;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00a19bf4(uStack0000000000000078);
		//         uVar18 = *(uint *)(unaff_x29 + -0x84);
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar10;
		//         if (uVar18 < 4) goto LAB_00a1e744;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//           bVar6 = true;
		//         }
		//         else {
		//           uVar19 = uStack0000000000000078 >> 8 & 0xff;
		//           if (0x32 < uVar19) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//             bVar6 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//           }
		//           else {
		//             if (uVar19 < 0x31) {
		//               bVar6 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//               goto LAB_00a1e748;
		//             }
		//             bVar6 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//           }
		//           bVar6 = !bVar6;
		//         }
		//       }
		// LAB_00a1e748:
		//       if (1 < bVar7) {
		//         *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       }
		//       iVar16 = 1;
		//     }
		//     else {
		//       iVar16 = 1;
		// FUN_00a1e268:
		//       bVar6 = false;
		//       uVar18 = *(uint *)(unaff_x29 + -0x84);
		//     }
		//     if (iStack0000000000000064 == 0) {
		//       lVar24 = FUN_00a1be8c(in_stack_00000090,unaff_x24,iVar27,*(undefined4 *)(unaff_x29 + -0x68));
		//     }
		//     else {
		//       lVar24 = 0;
		//     }
		//     if (pbStack0000000000000068 == (byte *)0x0) {
		//       if (lVar24 == 0) {
		//         pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//         *pbStack0000000000000068 = bVar8;
		//         bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000060);
		//         pbStack0000000000000068[1] = bVar7;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar18)) {
		//           bVar7 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000060,iStack0000000000000064);
		//           pbStack0000000000000068[2] = bVar7;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         if (uVar18 < 3) {
		// LAB_00a1e978:
		//           bVar5 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           bVar7 = FUN_00a19bf4(uStack0000000000000060);
		//           pbStack0000000000000068[3] = bVar7;
		//           if (uVar18 < 4) goto LAB_00a1e978;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uStack0000000000000060 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//           if ((uStack0000000000000060 + 0x9a & 0xffff) < 0x38) {
		//             bVar5 = true;
		//           }
		//           else {
		//             uVar19 = uStack0000000000000060 >> 8 & 0xff;
		//             if (0x32 < uVar19) goto LAB_00a1e978;
		//             if ((uStack0000000000000060 & 0xffff) < 0x309d) {
		//               bVar5 = 0x3098 < (uStack0000000000000060 & 0xffff);
		//             }
		//             else {
		//               if (uVar19 < 0x31) {
		//                 bVar5 = (uStack0000000000000060 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e97c;
		//               }
		//               bVar5 = 0x2e < (uStack0000000000000060 - 0x32d0 & 0xffff);
		//             }
		//             bVar5 = !bVar5;
		//           }
		//         }
		// LAB_00a1e97c:
		//         if (1 < bVar8) {
		//           uStack0000000000000058 = uStack0000000000000060;
		//         }
		//         goto LAB_00a1e2ac;
		//       }
		//       if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar29 = *(long *)(lVar24 + 0x28);
		//       unaff_w28 = iVar27 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//       if (lVar29 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar24 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar28 = *(long *)(lVar24 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = iVar27 + *(int *)(*(long *)(lVar24 + 0x18) + 0x18);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar16 = FUN_00bd47c8(lVar28,0);
		//           iVar23 = *(int *)(unaff_x29 + -0x84);
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           lVar25 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar24 = unaff_x24;
		//           unaff_w28 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         uVar18 = *(uint *)(unaff_x29 + -0x84);
		//         bVar5 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar18 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar29 + 0x18) <= (int)uVar18) break;
		//           lVar29 = *(long *)(lVar24 + 0x28);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar25 = (long)(int)uVar18;
		//           if (*(uint *)(lVar29 + 0x18) <= uVar18) {
		//             uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar21,0,0);
		//           }
		//           uVar18 = uVar18 + 1;
		//           in_stack_00000028[lVar25] = *(byte *)(lVar29 + lVar25 + 0x20);
		//           lVar29 = *(long *)(lVar24 + 0x28);
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         uVar18 = *(uint *)(unaff_x29 + -0x84);
		//         bVar5 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//     }
		//     else {
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       bVar5 = false;
		// LAB_00a1e2ac:
		//       unaff_w28 = iVar27 + 1;
		//     }
		//     unaff_w27 = iVar16 + unaff_w27;
		//     if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//       iVar16 = unaff_w27 - unaff_w23;
		//       while (iVar16 < 0 != SBORROW4(unaff_w27,unaff_w23)) {
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar13 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//         cVar12 = FUN_00a1ba98(in_stack_00000090,uVar13);
		//         if (cVar12 != '\x01') break;
		//         cVar12 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//         if (cVar12 == '\0') {
		//           cVar12 = '\x02';
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar13 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//         cVar11 = FUN_00a1bc08(in_stack_00000090,uVar13,0);
		//         unaff_w27 = unaff_w27 + 1;
		//         *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar11 + cVar12;
		//         iVar16 = unaff_w27 - unaff_w23;
		//       }
		//       if (unaff_w28 < *(int *)(unaff_x29 + -0x68)) {
		//         do {
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           cVar12 = FUN_00a1ba98(in_stack_00000090,uVar13);
		//           if (cVar12 != '\x01') break;
		//           bVar7 = pbStack0000000000000068[2];
		//           if (bVar7 == 0) {
		//             bVar7 = 2;
		//             pbStack0000000000000068[2] = 2;
		//           }
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           cVar12 = FUN_00a1bc08(in_stack_00000090,uVar13,0);
		//           iVar16 = *(int *)(unaff_x29 + -0x68);
		//           pbStack0000000000000068[2] = cVar12 + bVar7;
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           unaff_w28 = unaff_w28 + 1;
		//         } while (unaff_w28 < iVar16);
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
		//     lVar25 = *(long *)(unaff_x29 + -0x80);
		//     iVar23 = 1;
		//     lVar24 = *(long *)(unaff_x29 + -0x60);
		//     if (uVar18 == 1) goto LAB_00a1eb94;
		//     iVar27 = unaff_w28;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) &&
		//        ((uint)pbVar26[2] - (uint)pbStack0000000000000068[2] != 0)) {
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//       iVar23 = 1;
		//       if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//         iVar23 = 2;
		//       }
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       in_stack_00000020._4_4_ = (uint)pbVar26[2] - (uint)pbStack0000000000000068[2];
		//     }
		//     else {
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       iVar23 = 2;
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar26[3] - (uint)pbStack0000000000000068[3] != 0) goto code_r0x00a1e5a4;
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       iVar23 = 3;
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//       if (!(bool)(bVar6 ^ bVar5)) {
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         lVar25 = *(long *)(unaff_x29 + -0x80);
		//         iVar23 = *(int *)(unaff_x29 + -0x84);
		//         iVar16 = *(int *)(unaff_x29 + -0x68);
		//         lVar24 = *(long *)(unaff_x29 + -0x60);
		//         if (bVar6) {
		//           param_1 = *(long *)PTR_DAT_01439928;
		//           in_w8 = (uint)*(byte *)(param_1 + 0x127);
		//           goto code_r0x00a1e8f8;
		//         }
		//         goto LAB_00a1eb94;
		//       }
		//       iVar16 = *(int *)(unaff_x29 + -0x68);
		//       lVar24 = *(long *)(unaff_x29 + -0x60);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//       in_stack_00000020._4_4_ = -1;
		//       if (bVar6) {
		//         in_stack_00000020._4_4_ = 1;
		//       }
		//       lVar25 = *(long *)(unaff_x29 + -0x80);
		//       iVar23 = 3;
		//     }
		//     goto LAB_00a1ec28;
		//   }
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		//   iVar16 = *(int *)(unaff_x29 + -0x68);
		//   unaff_w28 = iVar27;
		//   if (iVar23 != 5) goto LAB_00a1eb94;
		//   bVar6 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar30 = 0;
		//   if (bVar6) {
		//     iVar30 = iStack0000000000000034;
		//   }
		//   if (!bVar6) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   iVar23 = 4;
		//   iStack0000000000000034 = iVar30;
		//   if (!bVar6) {
		//     iVar23 = 5;
		//   }
		// LAB_00a1ec28:
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   unaff_w28 = iVar27;
		//   goto LAB_00a1eb94;
		// code_r0x00a1e5a4:
		//   lVar24 = *(long *)(unaff_x29 + -0x60);
		//   lVar25 = *(long *)(unaff_x29 + -0x80);
		//   iVar16 = *(int *)(unaff_x29 + -0x68);
		//   iVar23 = 2;
		//   in_stack_00000020._4_4_ = (uint)pbVar26[3] - (uint)pbStack0000000000000068[3];
		//   goto LAB_00a1e5bc;
		// LAB_00a1efd8:
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; iVar30 < unaff_w23; iVar30 = iVar30 + 1) {
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar13 = FUN_00bd4a18(lVar28,iVar30,0);
		//       lVar28 = *(long *)puVar3;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar22 = FUN_00a19de8(uVar13);
		//       if ((uVar22 & 1) == 0) break;
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar1 <= iVar27) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar13 = FUN_00bd4a18(unaff_x24,iVar27,0);
		//       lVar28 = *(long *)puVar3;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar22 = FUN_00a19de8(uVar13);
		//       if ((uVar22 & 1) == 0) break;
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
		//         if (iVar30 == unaff_w23) {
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
		//   if (iVar30 == unaff_w23) {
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

	// RVA: 0xA1EBA8
	internal void <Cancel>b__1(string v) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass24_0$$<Cancel>b__1 @ 0xA1EBA8
		// // internal void <Cancel>b__1(string v) { }
		//
		// int FUN_00a1eba8(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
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
		//   long in_x9;
		//   int in_w10;
		//   int iVar24;
		//   byte *pbVar25;
		//   int iVar26;
		//   undefined **unaff_x20;
		//   long *plVar27;
		//   int unaff_w21;
		//   uint unaff_w22;
		//   long lVar28;
		//   long unaff_x24;
		//   int unaff_w25;
		//   long lVar29;
		//   long lVar30;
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
		// code_r0x00a1eba8:
		//   plVar27 = (long *)unaff_x20[0x196];
		//   iVar24 = unaff_w28;
		//   lVar28 = unaff_x24;
		//   iVar18 = unaff_w21;
		//   if (unaff_w27 < unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w27,0);
		//     lVar23 = *plVar27;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1ec34;
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     iVar16 = unaff_w27 + 1;
		//     goto LAB_00a1ec28;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar24 < unaff_w25; iVar24 = iVar24 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     lVar23 = *plVar27;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar22 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   unaff_w28 = iVar24;
		//   if (unaff_w27 < unaff_w21) {
		//     *(int *)(unaff_x29 + -0x68) = unaff_w25;
		//     iVar16 = unaff_w27;
		//     if (!bVar4) {
		//       lVar23 = 0;
		//       *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//       lVar28 = *(long *)(unaff_x29 + -0x60);
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       iVar17 = *(int *)(unaff_x29 + -0x68);
		//       lVar2 = in_x9;
		//       iStack000000000000005c = iStack0000000000000048;
		//       unaff_w25 = iStack0000000000000044;
		//       unaff_w28 = iStack000000000000004c;
		//       lVar30 = *(long *)(unaff_x29 + -0x60);
		//       goto joined_r0x00a1dd98;
		//     }
		//     *(long *)(unaff_x29 + -0x80) = in_x9;
		//     if (*(int *)(unaff_x29 + -0x70) < unaff_w27) {
		//       lVar29 = *(long *)(unaff_x29 + -0x58);
		//       if (iVar24 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       if (iVar24 < unaff_w25) {
		//         while( true ) {
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar12 = FUN_00bd4a18(lVar29,iVar16,0);
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//           if (sVar12 != sVar13) break;
		//           unaff_w28 = unaff_w28 + 1;
		//           iVar16 = iVar16 + 1;
		//           if ((unaff_w25 <= unaff_w28) || (unaff_w21 <= iVar16)) break;
		//         }
		//       }
		//       in_x9 = *(long *)(unaff_x29 + -0x80);
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       if ((unaff_w28 != unaff_w25) && (lVar29 = *(long *)(unaff_x29 + -0x58), iVar16 != unaff_w21))
		//       {
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         iVar17 = *(int *)(unaff_x29 + -0x70);
		//         iVar24 = unaff_w28 + -1;
		//         unaff_w27 = iVar16;
		//         do {
		//           unaff_w27 = unaff_w27 + -1;
		//           if (unaff_w27 <= iVar17) break;
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         } while (cVar10 == '\x01');
		//         do {
		//           if (iVar24 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//           if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//           iVar24 = iVar24 + -1;
		//         } while( true );
		//       }
		//       goto LAB_00a1eb94;
		//     }
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     goto LAB_00a1dda4;
		//   }
		//   lVar23 = *(long *)(unaff_x29 + -0x60);
		//   *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//   lVar29 = in_x9;
		//   iVar17 = unaff_w25;
		//   lVar2 = 0;
		//   iVar16 = iStack0000000000000088;
		//   iVar18 = iStack0000000000000080;
		//   iStack000000000000008c = iStack0000000000000084;
		//   lVar30 = in_x9;
		// joined_r0x00a1dd98:
		//   in_x9 = lVar2;
		//   if (lVar30 != 0) goto LAB_00a1eb94;
		//   *(int *)(unaff_x29 + -0x84) = in_w10;
		//   puVar1 = PTR_DAT_01439928;
		//   if (iVar17 <= iVar24) goto LAB_00a1efd8;
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   if ((((unaff_w21 <= unaff_w27) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//       (uVar14 = *(uint *)(unaff_x29 + -100), (uVar14 >> 1 & 1) != 0)) ||
		//      (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//   goto LAB_00a1ee84;
		// LAB_00a1dcdc:
		//   if (unaff_w27 <= iVar17) goto LAB_00a1dd10;
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//   uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar22 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w27 = unaff_w27 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar17 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar17 < iVar24; iVar24 = iVar24 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar22 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = iVar16;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   in_x9 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = in_w10;
		//   uVar11 = FUN_00bd4a18(lVar29,unaff_w27,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,unaff_w22);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//   uVar14 = FUN_00a1c494(in_stack_00000090,uVar11,unaff_w22);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w28 = iVar24;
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
		//     lVar23 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar23;
		//     if (lVar23 == 0) {
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       in_w10 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       iVar16 = unaff_w27 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar14);
		//   iVar16 = unaff_w27;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		// FUN_00a1ded4:
		//     bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//     bVar6 = FUN_00a1ba98(in_stack_00000090);
		//     if (bVar5 == 6) {
		//       if ((*(int *)(unaff_x29 + -0x84) == 5) && ((unaff_w22 >> 0x1d & 1) == 0)) {
		//         iStack0000000000000038 = unaff_w27 - iStack000000000000008c;
		//         if (in_x9 != 0) {
		//           iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//         }
		//         uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//         lVar23 = *(long *)PTR_DAT_01439928;
		//         if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar23);
		//         }
		//         iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//         iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//       }
		//       *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//       iVar16 = unaff_w27 + 1;
		//     }
		//     in_w10 = *(int *)(unaff_x29 + -0x84);
		//     if (bVar6 == 6) {
		//       if ((in_w10 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//         iStack000000000000003c = iVar24 - iStack000000000000005c;
		//         if (*(long *)(unaff_x29 + -0x60) != 0) {
		//           iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//         }
		//         uVar15 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//         lVar23 = *(long *)PTR_DAT_01439928;
		//         if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar23);
		//         }
		//         iVar17 = FUN_00a19bf4(uVar14);
		//         iStack0000000000000034 = (uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//       }
		//       iVar24 = iVar24 + 1;
		//       uStack0000000000000058 = uVar14;
		//     }
		//     else if (bVar5 != 6) {
		//       if (in_stack_00000070._4_4_ == 0) {
		//         lVar23 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),iVar16,unaff_w21)
		//         ;
		//       }
		//       else {
		//         lVar23 = 0;
		//       }
		//       if (*(long *)(unaff_x29 + -0x78) == 0) {
		//         if (lVar23 != 0) {
		//           if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = *(long *)(lVar23 + 0x28);
		//           iVar17 = *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//           if (lVar29 == 0) {
		//             if (*(long *)(unaff_x29 + -0x80) == 0) {
		//               in_x9 = *(long *)(unaff_x29 + -0x58);
		//               if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               lVar29 = *(long *)(lVar23 + 0x20);
		//               uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//               iStack0000000000000088 = unaff_w27 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//               if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               iVar18 = FUN_00bd47c8(lVar29,0);
		//               lVar23 = *(long *)(unaff_x29 + -0x60);
		//               unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//               iStack0000000000000084 = iStack000000000000008c;
		//               in_w10 = *(int *)(unaff_x29 + -0x84);
		//               iVar16 = 0;
		//               *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//               iStack000000000000008c = 0;
		//               iStack0000000000000080 = unaff_w21;
		//               goto LAB_00a1eb94;
		//             }
		//             *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//           }
		//           else {
		//             uVar15 = 0;
		//             *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//             while( true ) {
		//               if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(int *)(lVar29 + 0x18) <= (int)uVar15) break;
		//               lVar29 = *(long *)(lVar23 + 0x28);
		//               if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               lVar30 = (long)(int)uVar15;
		//               if (*(uint *)(lVar29 + 0x18) <= uVar15) {
		//                 uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar21,0,0);
		//               }
		//               uVar15 = uVar15 + 1;
		//               *(undefined1 *)(lVar30 + *(long *)(unaff_x29 + -0x78)) =
		//                    *(undefined1 *)(lVar29 + lVar30 + 0x20);
		//               lVar29 = *(long *)(lVar23 + 0x28);
		//             }
		//             *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//             *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//           }
		//           goto FUN_00a1e268;
		//         }
		//         pbVar25 = *(byte **)(in_stack_00000050 + 0x18);
		//         *pbVar25 = bVar5;
		//         bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//         *(byte **)(unaff_x29 + -0x78) = pbVar25;
		//         pbVar25[1] = bVar7;
		//         if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//           uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//         }
		//         if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//           uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//           bVar4 = false;
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//           uVar15 = *(uint *)(unaff_x29 + -0x84);
		//           *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//           if (uVar15 < 4) goto LAB_00a1e744;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//           if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//             bVar4 = true;
		//           }
		//           else {
		//             uVar19 = uStack0000000000000078 >> 8 & 0xff;
		//             if (0x32 < uVar19) goto LAB_00a1e744;
		//             if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//               bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//             }
		//             else {
		//               if (uVar19 < 0x31) {
		//                 bVar4 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//                 goto LAB_00a1e748;
		//               }
		//               bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//             }
		//             bVar4 = !bVar4;
		//           }
		//         }
		// LAB_00a1e748:
		//         if (1 < bVar5) {
		//           *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//         }
		//         iVar17 = 1;
		//       }
		//       else {
		//         iVar17 = 1;
		// FUN_00a1e268:
		//         bVar4 = false;
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//       }
		//       if (in_stack_00000060._4_4_ == 0) {
		//         lVar23 = FUN_00a1be8c(in_stack_00000090,unaff_x24,iVar24,*(undefined4 *)(unaff_x29 + -0x68))
		//         ;
		//       }
		//       else {
		//         lVar23 = 0;
		//       }
		//       if (pbStack0000000000000068 == (byte *)0x0) {
		//         if (lVar23 == 0) {
		//           pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//           *pbStack0000000000000068 = bVar6;
		//           bVar5 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//           pbStack0000000000000068[1] = bVar5;
		//           if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//             bVar5 = FUN_00a1bc08(in_stack_00000090,uVar14,in_stack_00000060._4_4_);
		//             pbStack0000000000000068[2] = bVar5;
		//           }
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           if (uVar15 < 3) {
		// LAB_00a1e978:
		//             bVar3 = false;
		//           }
		//           else {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             bVar5 = FUN_00a19bf4(uVar14);
		//             pbStack0000000000000068[3] = bVar5;
		//             if (uVar15 < 4) goto LAB_00a1e978;
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//             if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//               bVar3 = true;
		//             }
		//             else {
		//               uVar19 = uVar14 >> 8 & 0xff;
		//               if (0x32 < uVar19) goto LAB_00a1e978;
		//               if ((uVar14 & 0xffff) < 0x309d) {
		//                 bVar3 = 0x3098 < (uVar14 & 0xffff);
		//               }
		//               else {
		//                 if (uVar19 < 0x31) {
		//                   bVar3 = (uVar14 & 0xffff) != 0x30fb;
		//                   goto LAB_00a1e97c;
		//                 }
		//                 bVar3 = 0x2e < (uVar14 - 0x32d0 & 0xffff);
		//               }
		//               bVar3 = !bVar3;
		//             }
		//           }
		// LAB_00a1e97c:
		//           if (1 < bVar6) {
		//             uStack0000000000000058 = uVar14;
		//           }
		//           goto LAB_00a1e2ac;
		//         }
		//         if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar29 = *(long *)(lVar23 + 0x28);
		//         iVar26 = iVar24 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//         if (lVar29 == 0) {
		//           if (*(long *)(unaff_x29 + -0x60) == 0) {
		//             if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar28 = *(long *)(lVar23 + 0x20);
		//             iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//             iStack000000000000004c = iVar24 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//             if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             unaff_w25 = FUN_00bd47c8(lVar28,0);
		//             in_w10 = *(int *)(unaff_x29 + -0x84);
		//             lVar29 = *(long *)(unaff_x29 + -0x58);
		//             iStack0000000000000048 = iStack000000000000005c;
		//             uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//             *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//             in_x9 = *(long *)(unaff_x29 + -0x80);
		//             iStack000000000000005c = 0;
		//             lVar23 = unaff_x24;
		//             unaff_w28 = 0;
		//             goto LAB_00a1eb94;
		//           }
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           uVar15 = *(uint *)(unaff_x29 + -0x84);
		//           bVar3 = false;
		//           pbStack0000000000000068 = (byte *)0x0;
		//         }
		//         else {
		//           uVar15 = 0;
		//           in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//           while( true ) {
		//             if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar29 + 0x18) <= (int)uVar15) break;
		//             lVar29 = *(long *)(lVar23 + 0x28);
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
		//             in_stack_00000028[lVar30] = *(byte *)(lVar29 + lVar30 + 0x20);
		//             lVar29 = *(long *)(lVar23 + 0x28);
		//           }
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           uVar15 = *(uint *)(unaff_x29 + -0x84);
		//           bVar3 = false;
		//           uStack0000000000000058 = 0xffffffff;
		//           pbStack0000000000000068 = in_stack_00000028;
		//         }
		//       }
		//       else {
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         bVar3 = false;
		// LAB_00a1e2ac:
		//         iVar26 = iVar24 + 1;
		//       }
		//       iVar16 = iVar17 + iVar16;
		//       iVar24 = iVar26;
		//       if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//         iVar17 = iVar16 - unaff_w21;
		//         while (iVar17 < 0 != SBORROW4(iVar16,unaff_w21)) {
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar29,iVar16,0);
		//           cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//           if (cVar10 != '\x01') break;
		//           cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//           if (cVar10 == '\0') {
		//             cVar10 = '\x02';
		//             *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//           }
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           if (lVar29 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = FUN_00bd4a18(lVar29,iVar16,0);
		//           cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//           iVar16 = iVar16 + 1;
		//           *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//           iVar17 = iVar16 - unaff_w21;
		//         }
		//         if (iVar26 < *(int *)(unaff_x29 + -0x68)) {
		//           do {
		//             if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//             cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//             iVar24 = iVar26;
		//             if (cVar10 != '\x01') break;
		//             bVar5 = pbStack0000000000000068[2];
		//             if (bVar5 == 0) {
		//               bVar5 = 2;
		//               pbStack0000000000000068[2] = 2;
		//             }
		//             if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//             cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//             iVar17 = *(int *)(unaff_x29 + -0x68);
		//             pbStack0000000000000068[2] = cVar10 + bVar5;
		//             lVar29 = *(long *)(unaff_x29 + -0x58);
		//             iVar26 = iVar26 + 1;
		//             iVar24 = iVar26;
		//           } while (iVar26 < iVar17);
		//         }
		//       }
		//       pbVar25 = *(byte **)(unaff_x29 + -0x78);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       if ((uint)*pbVar25 - (uint)*pbStack0000000000000068 != 0) {
		//         return (uint)*pbVar25 - (uint)*pbStack0000000000000068;
		//       }
		//       if ((uint)pbVar25[1] - (uint)pbStack0000000000000068[1] != 0) {
		//         return (uint)pbVar25[1] - (uint)pbStack0000000000000068[1];
		//       }
		//       in_x9 = *(long *)(unaff_x29 + -0x80);
		//       in_w10 = 1;
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w28 = iVar24;
		//       if (uVar15 == 1) goto LAB_00a1eb94;
		//       if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) != 0) ||
		//          ((uint)pbVar25[2] - (uint)pbStack0000000000000068[2] == 0)) {
		//         in_x9 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//         in_w10 = 2;
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         lVar23 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//         if ((uint)pbVar25[3] - (uint)pbStack0000000000000068[3] == 0) {
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           in_w10 = 3;
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           lVar23 = *(long *)(unaff_x29 + -0x60);
		//           if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//           if ((bool)(bVar4 ^ bVar3)) {
		//             unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//             lVar23 = *(long *)(unaff_x29 + -0x60);
		//             if ((in_stack_00000018 & 0x100000000) != 0) {
		//               return -1;
		//             }
		//             in_stack_00000020._4_4_ = -1;
		//             if (bVar4) {
		//               in_stack_00000020._4_4_ = 1;
		//             }
		//             in_x9 = *(long *)(unaff_x29 + -0x80);
		//             in_w10 = 3;
		//             goto LAB_00a1ec28;
		//           }
		//           lVar29 = *(long *)(unaff_x29 + -0x58);
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           in_w10 = *(int *)(unaff_x29 + -0x84);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           lVar23 = *(long *)(unaff_x29 + -0x60);
		//           if (!bVar4) goto LAB_00a1eb94;
		//           if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//           uVar19 = FUN_00a1a0c8(uVar14);
		//           puVar1 = PTR_DAT_01433cb0;
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           if (((uVar15 ^ uVar19) & 1) == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//             iVar24 = 4;
		//             if (in_stack_00000070._4_4_ == 3) {
		//               iVar24 = 5;
		//             }
		//             iVar17 = 3;
		//             if (uVar15 == 0 && in_stack_00000070._4_4_ != 0) {
		//               iVar17 = iVar24;
		//             }
		//             iVar24 = 4;
		//             if (in_stack_00000060._4_4_ == 3) {
		//               iVar24 = 5;
		//             }
		//             iVar26 = 3;
		//             if (uVar15 == 0 && in_stack_00000060._4_4_ != 0) {
		//               iVar26 = iVar24;
		//             }
		//             iVar24 = iVar17 - iVar26;
		//             if (iVar17 - iVar26 == 0) {
		//               if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//               if (uVar15 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//                 if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar20 = *(undefined4 *)(unaff_x29 + -100);
		//                 uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar20);
		//                 uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar20);
		//                 in_x9 = *(long *)(unaff_x29 + -0x80);
		//                 in_w10 = *(int *)(unaff_x29 + -0x84);
		//                 lVar29 = *(long *)(unaff_x29 + -0x58);
		//                 lVar23 = *(long *)(unaff_x29 + -0x60);
		//                 if (((uVar15 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//                 iVar24 = 1;
		//                 if ((uVar15 & 1) != 0) {
		//                   iVar24 = -1;
		//                 }
		//               }
		//               else {
		//                 iVar24 = -1;
		//                 if (uVar15 < 0x54) {
		//                   iVar24 = 1;
		//                 }
		//               }
		//             }
		//           }
		//           else {
		//             iVar24 = 1;
		//             if ((uVar15 & 1) != 0) {
		//               iVar24 = -1;
		//             }
		//           }
		//           lVar23 = *(long *)(unaff_x29 + -0x60);
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           in_w10 = 3;
		//           in_stack_00000020._4_4_ = iVar24;
		//         }
		//         else {
		//           lVar23 = *(long *)(unaff_x29 + -0x60);
		//           in_x9 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           in_w10 = 2;
		//           in_stack_00000020._4_4_ = (uint)pbVar25[3] - (uint)pbStack0000000000000068[3];
		//         }
		//         lVar29 = *(long *)(unaff_x29 + -0x58);
		//         if ((in_stack_00000018 & 0x100000000) != 0) {
		//           return -1;
		//         }
		//         goto LAB_00a1eb94;
		//       }
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       if ((in_stack_00000018 & 0x100000000) != 0) {
		//         return -1;
		//       }
		//       in_w10 = 1;
		//       if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//         in_w10 = 2;
		//       }
		//       in_x9 = *(long *)(unaff_x29 + -0x80);
		//       in_stack_00000020._4_4_ = (uint)pbVar25[2] - (uint)pbStack0000000000000068[2];
		//       goto LAB_00a1ec28;
		//     }
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     lVar29 = *(long *)(unaff_x29 + -0x58);
		//     in_x9 = *(long *)(unaff_x29 + -0x80);
		//     unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//     unaff_w28 = iVar24;
		//     if (in_w10 != 5) goto LAB_00a1eb94;
		//     bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//     iVar17 = 0;
		//     if (bVar4) {
		//       iVar17 = iStack0000000000000034;
		//     }
		//     if (!bVar4) {
		//       iStack000000000000003c = -1;
		//       iStack0000000000000038 = -1;
		//       iStack0000000000000030 = 0;
		//     }
		//     in_w10 = 4;
		//     iStack0000000000000034 = iVar17;
		//     if (!bVar4) {
		//       in_w10 = 5;
		//     }
		//   }
		//   else {
		//     if (-1 < (int)uStack0000000000000058) {
		//       uVar14 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,
		//                             unaff_w22);
		//       pbStack0000000000000068 = (byte *)0x0;
		//       goto FUN_00a1ded4;
		//     }
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 != (byte *)0x0) goto FUN_00a1ded4;
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     in_w10 = *(int *)(unaff_x29 + -0x84);
		//     unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//     in_stack_00000028 = (byte *)0x0;
		//     iVar24 = iVar24 + 1;
		//   }
		// LAB_00a1ec28:
		//   lVar29 = *(long *)(unaff_x29 + -0x58);
		//   unaff_w28 = iVar24;
		// LAB_00a1eb94:
		//   unaff_w21 = iVar18;
		//   *(long *)(unaff_x29 + -0x60) = lVar23;
		//   *(long *)(unaff_x29 + -0x58) = lVar29;
		//   unaff_x20 = &PTR_DAT_01433000;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x24 = lVar28;
		//   unaff_w27 = iVar16;
		//   goto code_r0x00a1eba8;
		//   while( true ) {
		//     in_stack_00000020._4_4_ = 0;
		//     in_stack_00000070._4_4_ = 0;
		//     in_stack_00000060._4_4_ = 0;
		//     if (unaff_w21 <= unaff_w27) break;
		// LAB_00a1ee84:
		//     if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(lVar28,unaff_w27,0);
		//     lVar28 = *(long *)puVar1;
		//     if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar28);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     lVar28 = *(long *)puVar1;
		//     if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar28);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w27,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     uVar15 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar15 & 0xff) - (uint)bVar5;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     iVar24 = iVar24 + 1;
		//     unaff_w27 = unaff_w27 + 1;
		//     if (iVar17 <= iVar24) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1efd8:
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		// LAB_00a1efdc:
		//   if ((*(int *)(unaff_x29 + -0x84) == 1) && (in_stack_00000020._4_4_ != 0)) {
		//     for (; unaff_w27 < unaff_w21; unaff_w27 = unaff_w27 + 1) {
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar28,unaff_w27,0);
		//       lVar28 = *(long *)puVar1;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar17 <= iVar24) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//       lVar28 = *(long *)puVar1;
		//       if (((*(byte *)(lVar28 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar28 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar28);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       iVar24 = iVar24 + 1;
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
		//         if (iVar24 == iVar17) {
		//           *in_stack_00000010 = 1;
		//         }
		//         if (unaff_w27 == unaff_w21) {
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
		//   if (unaff_w27 == unaff_w21) {
		//     if (iVar24 != iVar17) {
		//       in_stack_00000020._4_4_ = -1;
		//     }
		//   }
		//   else {
		//     in_stack_00000020._4_4_ = 1;
		//   }
		//   return in_stack_00000020._4_4_;
		// }
	}

	// RVA: 0xA1EC0C
	internal void <Cancel>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass24_0$$<Cancel>b__2 @ 0xA1EC0C
		// // internal void <Cancel>b__2(AndroidJavaObject e) { }
		//
		// int FUN_00a1ec0c(ulong param_1)
		//
		// {
		//   int unaff_10000446;
		//   undefined *puVar1;
		//   long lVar2;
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
		//   int iVar24;
		//   byte *pbVar25;
		//   int iVar26;
		//   long *unaff_x20;
		//   int unaff_w21;
		//   uint unaff_w22;
		//   long lVar27;
		//   int unaff_w23;
		//   long unaff_x24;
		//   int unaff_w25;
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
		// code_r0x00a1ec0c:
		//   iVar24 = unaff_w28;
		//   if ((param_1 & 1) == 0) goto LAB_00a1ec34;
		//   lVar23 = *(long *)(unaff_x29 + -0x60);
		//   iVar16 = unaff_w26 + 1;
		//   unaff_w23 = unaff_10000446;
		// LAB_00a1ec28:
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   lVar27 = unaff_x24;
		//   unaff_w28 = iVar24;
		//   iVar18 = unaff_w21;
		// LAB_00a1eb94:
		//   unaff_w21 = iVar18;
		//   unaff_w26 = iVar16;
		//   *(long *)(unaff_x29 + -0x60) = lVar23;
		//   *(long *)(unaff_x29 + -0x58) = lVar28;
		//   unaff_x20 = (long *)PTR_DAT_01433cb0;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x24 = lVar27;
		//   iVar24 = unaff_w28;
		//   if (unaff_w26 < unaff_w21) {
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     lVar23 = *unaff_x20;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     param_1 = FUN_00a1c938(uVar11,unaff_w22);
		//     unaff_10000446 = unaff_w23;
		//     goto code_r0x00a1ec0c;
		//   }
		// LAB_00a1ec34:
		//   for (; iVar24 < unaff_w25; iVar24 = iVar24 + 1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     lVar23 = *unaff_x20;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a1c938(uVar11,unaff_w22);
		//     if ((uVar22 & 1) == 0) {
		//       bVar4 = true;
		//       goto LAB_00a1ec94;
		//     }
		//   }
		//   bVar4 = false;
		// LAB_00a1ec94:
		//   lVar27 = unaff_x24;
		//   unaff_w28 = iVar24;
		//   if (unaff_w21 <= unaff_w26) {
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     *(undefined4 *)(unaff_x29 + -0x70) = uStack000000000000007c;
		//     iStack000000000000008c = iStack0000000000000084;
		//     lVar2 = 0;
		//     lVar28 = unaff_x27;
		//     iVar18 = iStack0000000000000080;
		//     iVar16 = iStack0000000000000088;
		//     iVar17 = unaff_w25;
		//     lVar29 = unaff_x27;
		// joined_r0x00a1ee3c:
		//     unaff_x27 = lVar2;
		//     if (lVar29 == 0) {
		//       *(int *)(unaff_x29 + -0x84) = unaff_w23;
		//       puVar1 = PTR_DAT_01439928;
		//       if (iVar17 <= iVar24) goto LAB_00a1efd8;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//       if ((((unaff_w21 <= unaff_w26) || (*(uint *)(unaff_x29 + -0x84) < 3)) ||
		//           (uVar14 = *(uint *)(unaff_x29 + -100), (uVar14 >> 1 & 1) != 0)) ||
		//          (in_stack_00000020._4_4_ == 0)) goto LAB_00a1efdc;
		//       goto LAB_00a1ee84;
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   *(int *)(unaff_x29 + -0x68) = unaff_w25;
		//   iVar16 = unaff_w26;
		//   iVar18 = unaff_w21;
		//   if (!bVar4) {
		//     lVar27 = *(long *)(unaff_x29 + -0x60);
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     iVar17 = *(int *)(unaff_x29 + -0x68);
		//     lVar23 = 0;
		//     *(undefined4 *)(unaff_x29 + -0x6c) = uStack0000000000000040;
		//     lVar2 = unaff_x27;
		//     unaff_w28 = iStack000000000000004c;
		//     iStack000000000000005c = iStack0000000000000048;
		//     unaff_w25 = iStack0000000000000044;
		//     lVar29 = lVar27;
		//     goto joined_r0x00a1ee3c;
		//   }
		//   *(long *)(unaff_x29 + -0x80) = unaff_x27;
		//   if (*(int *)(unaff_x29 + -0x70) < unaff_w26) {
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     if (iVar24 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dda4;
		//     unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//     if (iVar24 < unaff_w25) {
		//       while( true ) {
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar12 = FUN_00bd4a18(lVar28,iVar16,0);
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar13 = FUN_00bd4a18(unaff_x24,unaff_w28,0);
		//         if (sVar12 != sVar13) break;
		//         unaff_w28 = unaff_w28 + 1;
		//         iVar16 = iVar16 + 1;
		//         if ((unaff_w25 <= unaff_w28) || (unaff_w21 <= iVar16)) break;
		//       }
		//     }
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     if ((unaff_w28 != unaff_w25) && (lVar28 = *(long *)(unaff_x29 + -0x58), iVar16 != unaff_w21)) {
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       iVar17 = *(int *)(unaff_x29 + -0x70);
		//       iVar24 = unaff_w28 + -1;
		//       unaff_w26 = iVar16;
		//       do {
		//         unaff_w26 = unaff_w26 + -1;
		//         if (unaff_w26 <= iVar17) break;
		//         if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       } while (cVar10 == '\x01');
		//       do {
		//         if (iVar24 <= *(int *)(unaff_x29 + -0x6c)) goto LAB_00a1dcdc;
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         if (cVar10 != '\x01') goto LAB_00a1dcdc;
		//         iVar24 = iVar24 + -1;
		//       } while( true );
		//     }
		//     goto LAB_00a1eb94;
		//   }
		//   lVar28 = *(long *)(unaff_x29 + -0x58);
		//   goto LAB_00a1dda4;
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
		//     lVar23 = *(long *)puVar1;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     lVar23 = *(long *)puVar1;
		//     if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar23);
		//     }
		//     uVar22 = FUN_00a19de8(uVar11);
		//     if ((uVar22 & 1) == 0) goto LAB_00a1efd8;
		//     if (*(long *)(unaff_x29 + -0x58) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(*(long *)(unaff_x29 + -0x58),unaff_w26,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     uVar15 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000070._4_4_);
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     uVar20 = FUN_00a1c494(in_stack_00000090,uVar11,uVar14);
		//     bVar5 = FUN_00a1bc08(in_stack_00000090,uVar20,in_stack_00000060._4_4_);
		//     in_stack_00000020._4_4_ = (uVar15 & 0xff) - (uint)bVar5;
		//     if (in_stack_00000020._4_4_ != 0) goto LAB_00a1efd8;
		//     lVar23 = *(long *)(unaff_x29 + -0x58);
		//     iVar24 = iVar24 + 1;
		//     unaff_w26 = unaff_w26 + 1;
		//     if (iVar17 <= iVar24) break;
		//   }
		//   goto LAB_00a1f0a8;
		// LAB_00a1dcdc:
		//   if (unaff_w26 <= iVar17) goto LAB_00a1dd10;
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//   uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//   if ((uVar22 & 1) != 0) goto LAB_00a1dd10;
		//   unaff_w26 = unaff_w26 + -1;
		//   goto LAB_00a1dcdc;
		// LAB_00a1dd10:
		//   iVar17 = *(int *)(unaff_x29 + -0x6c);
		//   for (; iVar17 < iVar24; iVar24 = iVar24 + -1) {
		//     if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//     uVar22 = FUN_00a1c9cc(in_stack_00000090,uVar11);
		//     if ((uVar22 & 1) != 0) break;
		//   }
		//   *(int *)(unaff_x29 + -0x70) = iVar16;
		//   *(int *)(unaff_x29 + -0x6c) = unaff_w28;
		//   unaff_w22 = *(uint *)(unaff_x29 + -100);
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		// LAB_00a1dda4:
		//   if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(int *)(unaff_x29 + -0x84) = unaff_w23;
		//   uVar11 = FUN_00bd4a18(lVar28,unaff_w26,0);
		//   uStack0000000000000078 = FUN_00a1c494(in_stack_00000090,uVar11,unaff_w22);
		//   if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//   uVar14 = FUN_00a1c494(in_stack_00000090,uVar11,unaff_w22);
		//   in_stack_00000070._4_4_ = FUN_00a1c5d0(in_stack_00000090,uStack0000000000000078);
		//   unaff_w28 = iVar24;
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
		//     lVar23 = *(long *)(in_stack_00000050 + 0x30);
		//     *(long *)(unaff_x29 + -0x78) = lVar23;
		//     if (lVar23 == 0) {
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       iVar16 = unaff_w26 + 1;
		//       goto LAB_00a1eb94;
		//     }
		//   }
		//   in_stack_00000060._4_4_ = FUN_00a1c5d0(in_stack_00000090,uVar14);
		//   iVar16 = unaff_w26;
		//   if (in_stack_00000060._4_4_ == 0) {
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   else if ((int)uStack0000000000000058 < 0) {
		//     pbStack0000000000000068 = in_stack_00000028;
		//     if (in_stack_00000028 == (byte *)0x0) {
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       in_stack_00000028 = (byte *)0x0;
		//       iVar24 = iVar24 + 1;
		//       unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//       goto LAB_00a1ec28;
		//     }
		//   }
		//   else {
		//     uVar14 = FUN_00a1c704(in_stack_00000090,uStack0000000000000058,in_stack_00000060._4_4_,unaff_w22
		//                          );
		//     pbStack0000000000000068 = (byte *)0x0;
		//   }
		//   bVar5 = FUN_00a1ba98(in_stack_00000090,uStack0000000000000078);
		//   bVar6 = FUN_00a1ba98(in_stack_00000090);
		//   if (bVar5 == 6) {
		//     if ((*(int *)(unaff_x29 + -0x84) == 5) && ((unaff_w22 >> 0x1d & 1) == 0)) {
		//       iStack0000000000000038 = unaff_w26 - iStack000000000000008c;
		//       if (unaff_x27 != 0) {
		//         iStack0000000000000038 = iStack0000000000000088 - iStack0000000000000084;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//       lVar23 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       iVar16 = FUN_00a19bf4(uStack0000000000000078);
		//       iStack0000000000000030 = (uVar15 & 0xff) << (ulong)(iVar16 + 8U & 0x1f);
		//     }
		//     *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     iVar16 = unaff_w26 + 1;
		//   }
		//   unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//   if (bVar6 == 6) {
		//     if ((unaff_w23 == 5) && ((*(uint *)(unaff_x29 + -100) >> 0x1d & 1) == 0)) {
		//       iStack000000000000003c = iVar24 - iStack000000000000005c;
		//       if (*(long *)(unaff_x29 + -0x60) != 0) {
		//         iStack000000000000003c = iStack000000000000004c - iStack0000000000000048;
		//       }
		//       uVar15 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//       lVar23 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       iVar17 = FUN_00a19bf4(uVar14);
		//       iStack0000000000000034 = (uVar15 & 0xff) << (ulong)(iVar17 + 8U & 0x1f);
		//     }
		//     iVar24 = iVar24 + 1;
		//     uStack0000000000000058 = uVar14;
		// LAB_00a1e070:
		//     lVar23 = *(long *)(unaff_x29 + -0x60);
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//     unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//     unaff_w28 = iVar24;
		//     if (unaff_w23 == 5) goto code_r0x00a1e09c;
		//     goto LAB_00a1eb94;
		//   }
		//   if (bVar5 == 6) goto LAB_00a1e070;
		//   if (in_stack_00000070._4_4_ == 0) {
		//     lVar23 = FUN_00a1be8c(in_stack_00000090,*(undefined8 *)(unaff_x29 + -0x58),iVar16,unaff_w21);
		//   }
		//   else {
		//     lVar23 = 0;
		//   }
		//   if (*(long *)(unaff_x29 + -0x78) == 0) {
		//     if (lVar23 != 0) {
		//       if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar28 = *(long *)(lVar23 + 0x28);
		//       iVar17 = *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//       if (lVar28 == 0) {
		//         if (*(long *)(unaff_x29 + -0x80) == 0) {
		//           unaff_x27 = *(long *)(unaff_x29 + -0x58);
		//           if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar28 = *(long *)(lVar23 + 0x20);
		//           uStack000000000000007c = *(undefined4 *)(unaff_x29 + -0x70);
		//           iStack0000000000000088 = unaff_w26 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar18 = FUN_00bd47c8(lVar28,0);
		//           lVar23 = *(long *)(unaff_x29 + -0x60);
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           iStack0000000000000084 = iStack000000000000008c;
		//           unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//           *(undefined4 *)(unaff_x29 + -0x70) = 0;
		//           iStack000000000000008c = 0;
		//           iVar16 = 0;
		//           iStack0000000000000080 = unaff_w21;
		//           goto LAB_00a1eb94;
		//         }
		//         *(undefined8 *)(unaff_x29 + -0x78) = 0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(in_stack_00000050 + 0x18);
		//         while( true ) {
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar28 + 0x18) <= (int)uVar15) break;
		//           lVar28 = *(long *)(lVar23 + 0x28);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar15;
		//           if (*(uint *)(lVar28 + 0x18) <= uVar15) {
		//             uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar21,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           *(undefined1 *)(lVar29 + *(long *)(unaff_x29 + -0x78)) =
		//                *(undefined1 *)(lVar28 + lVar29 + 0x20);
		//           lVar28 = *(long *)(lVar23 + 0x28);
		//         }
		//         *(undefined4 *)(in_stack_00000050 + 0x28) = 0xffffffff;
		//         *(undefined8 *)(in_stack_00000050 + 0x30) = *(undefined8 *)(unaff_x29 + -0x78);
		//       }
		//       goto FUN_00a1e268;
		//     }
		//     pbVar25 = *(byte **)(in_stack_00000050 + 0x18);
		//     *pbVar25 = bVar5;
		//     bVar7 = FUN_00a1bb50(in_stack_00000090,uStack0000000000000078);
		//     *(byte **)(unaff_x29 + -0x78) = pbVar25;
		//     pbVar25[1] = bVar7;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < *(uint *)(unaff_x29 + -0x84))) {
		//       uVar8 = FUN_00a1bc08(in_stack_00000090,uStack0000000000000078,in_stack_00000070._4_4_);
		//       *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = uVar8;
		//     }
		//     if (*(uint *)(unaff_x29 + -0x84) < 3) {
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		// LAB_00a1e744:
		//       bVar4 = false;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar8 = FUN_00a19bf4(uStack0000000000000078);
		//       uVar15 = *(uint *)(unaff_x29 + -0x84);
		//       *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 3) = uVar8;
		//       if (uVar15 < 4) goto LAB_00a1e744;
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       if ((uStack0000000000000078 & 0xffff) < 0x3041) goto LAB_00a1e744;
		//       if ((uStack0000000000000078 + 0x9a & 0xffff) < 0x38) {
		//         bVar4 = true;
		//       }
		//       else {
		//         uVar19 = uStack0000000000000078 >> 8 & 0xff;
		//         if (0x32 < uVar19) goto LAB_00a1e744;
		//         if ((uStack0000000000000078 & 0xffff) < 0x309d) {
		//           bVar4 = 0x3098 < (uStack0000000000000078 & 0xffff);
		//         }
		//         else {
		//           if (uVar19 < 0x31) {
		//             bVar4 = (uStack0000000000000078 & 0xffff) != 0x30fb;
		//             goto LAB_00a1e748;
		//           }
		//           bVar4 = 0x2e < (uStack0000000000000078 - 0x32d0 & 0xffff);
		//         }
		//         bVar4 = !bVar4;
		//       }
		//     }
		// LAB_00a1e748:
		//     if (1 < bVar5) {
		//       *(uint *)(in_stack_00000050 + 0x28) = uStack0000000000000078;
		//     }
		//     iVar17 = 1;
		//   }
		//   else {
		//     iVar17 = 1;
		// FUN_00a1e268:
		//     bVar4 = false;
		//     uVar15 = *(uint *)(unaff_x29 + -0x84);
		//   }
		//   if (in_stack_00000060._4_4_ == 0) {
		//     lVar23 = FUN_00a1be8c(in_stack_00000090,unaff_x24,iVar24,*(undefined4 *)(unaff_x29 + -0x68));
		//   }
		//   else {
		//     lVar23 = 0;
		//   }
		//   if (pbStack0000000000000068 == (byte *)0x0) {
		//     if (lVar23 != 0) {
		//       if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar28 = *(long *)(lVar23 + 0x28);
		//       iVar26 = iVar24 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//       if (lVar28 == 0) {
		//         if (*(long *)(unaff_x29 + -0x60) == 0) {
		//           if (*(long *)(lVar23 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar27 = *(long *)(lVar23 + 0x20);
		//           iStack0000000000000044 = *(int *)(unaff_x29 + -0x68);
		//           iStack000000000000004c = iVar24 + *(int *)(*(long *)(lVar23 + 0x18) + 0x18);
		//           if (lVar27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w25 = FUN_00bd47c8(lVar27,0);
		//           unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//           lVar28 = *(long *)(unaff_x29 + -0x58);
		//           iStack0000000000000048 = iStack000000000000005c;
		//           uStack0000000000000040 = *(undefined4 *)(unaff_x29 + -0x6c);
		//           *(undefined4 *)(unaff_x29 + -0x6c) = 0;
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           iStack000000000000005c = 0;
		//           lVar23 = unaff_x24;
		//           unaff_w28 = 0;
		//           goto LAB_00a1eb94;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         pbStack0000000000000068 = (byte *)0x0;
		//       }
		//       else {
		//         uVar15 = 0;
		//         in_stack_00000028 = *(byte **)(in_stack_00000050 + 0x20);
		//         while( true ) {
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar28 + 0x18) <= (int)uVar15) break;
		//           lVar28 = *(long *)(lVar23 + 0x28);
		//           if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar29 = (long)(int)uVar15;
		//           if (*(uint *)(lVar28 + 0x18) <= uVar15) {
		//             uVar21 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar21,0,0);
		//           }
		//           uVar15 = uVar15 + 1;
		//           in_stack_00000028[lVar29] = *(byte *)(lVar28 + lVar29 + 0x20);
		//           lVar28 = *(long *)(lVar23 + 0x28);
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         uVar15 = *(uint *)(unaff_x29 + -0x84);
		//         bVar3 = false;
		//         uStack0000000000000058 = 0xffffffff;
		//         pbStack0000000000000068 = in_stack_00000028;
		//       }
		//       goto LAB_00a1e2b0;
		//     }
		//     pbStack0000000000000068 = *(byte **)(in_stack_00000050 + 0x20);
		//     *pbStack0000000000000068 = bVar6;
		//     bVar5 = FUN_00a1bb50(in_stack_00000090,uVar14);
		//     pbStack0000000000000068[1] = bVar5;
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) && (1 < uVar15)) {
		//       bVar5 = FUN_00a1bc08(in_stack_00000090,uVar14,in_stack_00000060._4_4_);
		//       pbStack0000000000000068[2] = bVar5;
		//     }
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     if (uVar15 < 3) {
		// LAB_00a1e978:
		//       bVar3 = false;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       bVar5 = FUN_00a19bf4(uVar14);
		//       pbStack0000000000000068[3] = bVar5;
		//       if (uVar15 < 4) goto LAB_00a1e978;
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       if ((uVar14 & 0xffff) < 0x3041) goto LAB_00a1e978;
		//       if ((uVar14 + 0x9a & 0xffff) < 0x38) {
		//         bVar3 = true;
		//       }
		//       else {
		//         uVar19 = uVar14 >> 8 & 0xff;
		//         if (0x32 < uVar19) goto LAB_00a1e978;
		//         if ((uVar14 & 0xffff) < 0x309d) {
		//           bVar3 = 0x3098 < (uVar14 & 0xffff);
		//         }
		//         else {
		//           if (uVar19 < 0x31) {
		//             bVar3 = (uVar14 & 0xffff) != 0x30fb;
		//             goto LAB_00a1e97c;
		//           }
		//           bVar3 = 0x2e < (uVar14 - 0x32d0 & 0xffff);
		//         }
		//         bVar3 = !bVar3;
		//       }
		//     }
		// LAB_00a1e97c:
		//     if (1 < bVar6) {
		//       uStack0000000000000058 = uVar14;
		//     }
		//   }
		//   else {
		//     lVar28 = *(long *)(unaff_x29 + -0x58);
		//     bVar3 = false;
		//   }
		//   iVar26 = iVar24 + 1;
		// LAB_00a1e2b0:
		//   iVar16 = iVar17 + iVar16;
		//   iVar24 = iVar26;
		//   if ((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) {
		//     iVar17 = iVar16 - unaff_w21;
		//     while (iVar17 < 0 != SBORROW4(iVar16,unaff_w21)) {
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar28,iVar16,0);
		//       cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//       if (cVar10 != '\x01') break;
		//       cVar10 = *(char *)(*(long *)(unaff_x29 + -0x78) + 2);
		//       if (cVar10 == '\0') {
		//         cVar10 = '\x02';
		//         *(undefined1 *)(*(long *)(unaff_x29 + -0x78) + 2) = 2;
		//       }
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       if (lVar28 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(lVar28,iVar16,0);
		//       cVar9 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//       iVar16 = iVar16 + 1;
		//       *(char *)(*(long *)(unaff_x29 + -0x78) + 2) = cVar9 + cVar10;
		//       iVar17 = iVar16 - unaff_w21;
		//     }
		//     if (iVar26 < *(int *)(unaff_x29 + -0x68)) {
		//       do {
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//         cVar10 = FUN_00a1ba98(in_stack_00000090,uVar11);
		//         iVar24 = iVar26;
		//         if (cVar10 != '\x01') break;
		//         bVar5 = pbStack0000000000000068[2];
		//         if (bVar5 == 0) {
		//           bVar5 = 2;
		//           pbStack0000000000000068[2] = 2;
		//         }
		//         if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = FUN_00bd4a18(unaff_x24,iVar26,0);
		//         cVar10 = FUN_00a1bc08(in_stack_00000090,uVar11,0);
		//         iVar17 = *(int *)(unaff_x29 + -0x68);
		//         pbStack0000000000000068[2] = cVar10 + bVar5;
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         iVar26 = iVar26 + 1;
		//         iVar24 = iVar26;
		//       } while (iVar26 < iVar17);
		//     }
		//   }
		//   pbVar25 = *(byte **)(unaff_x29 + -0x78);
		//   unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//   if ((uint)*pbVar25 - (uint)*pbStack0000000000000068 != 0) {
		//     return (uint)*pbVar25 - (uint)*pbStack0000000000000068;
		//   }
		//   if ((uint)pbVar25[1] - (uint)pbStack0000000000000068[1] != 0) {
		//     return (uint)pbVar25[1] - (uint)pbStack0000000000000068[1];
		//   }
		//   unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//   unaff_w23 = 1;
		//   lVar23 = *(long *)(unaff_x29 + -0x60);
		//   unaff_w28 = iVar24;
		//   if (uVar15 != 1) {
		//     if (((*(uint *)(unaff_x29 + -100) >> 1 & 1) == 0) &&
		//        ((uint)pbVar25[2] - (uint)pbStack0000000000000068[2] != 0)) {
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       if ((in_stack_00000018 & 0x100000000) == 0) {
		//         unaff_w23 = 1;
		//         if (*(char *)(in_stack_00000090 + 0x5c) != '\0') {
		//           unaff_w23 = 2;
		//         }
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         in_stack_00000020._4_4_ = (uint)pbVar25[2] - (uint)pbStack0000000000000068[2];
		//         goto LAB_00a1ec28;
		//       }
		//     }
		//     else {
		//       unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//       unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//       unaff_w23 = 2;
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       lVar23 = *(long *)(unaff_x29 + -0x60);
		//       if (*(int *)(unaff_x29 + -0x84) == 2) goto LAB_00a1eb94;
		//       if ((uint)pbVar25[3] - (uint)pbStack0000000000000068[3] == 0) {
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//         unaff_w23 = 3;
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         lVar23 = *(long *)(unaff_x29 + -0x60);
		//         if (*(int *)(unaff_x29 + -0x84) == 3) goto LAB_00a1eb94;
		//         if ((bool)(bVar4 ^ bVar3)) {
		//           unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//           lVar23 = *(long *)(unaff_x29 + -0x60);
		//           if ((in_stack_00000018 & 0x100000000) != 0) {
		//             return -1;
		//           }
		//           in_stack_00000020._4_4_ = -1;
		//           if (bVar4) {
		//             in_stack_00000020._4_4_ = 1;
		//           }
		//           unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//           unaff_w23 = 3;
		//           goto LAB_00a1ec28;
		//         }
		//         lVar28 = *(long *)(unaff_x29 + -0x58);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//         unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//         lVar23 = *(long *)(unaff_x29 + -0x60);
		//         if (!bVar4) goto LAB_00a1eb94;
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = FUN_00a1a0c8(uStack0000000000000078);
		//         uVar19 = FUN_00a1a0c8(uVar14);
		//         puVar1 = PTR_DAT_01433cb0;
		//         unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//         if (((uVar15 ^ uVar19) & 1) == 0) {
		//           if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = *(uint *)(unaff_x29 + -100) >> 1 & 1;
		//           iVar24 = 4;
		//           if (in_stack_00000070._4_4_ == 3) {
		//             iVar24 = 5;
		//           }
		//           iVar17 = 3;
		//           if (uVar15 == 0 && in_stack_00000070._4_4_ != 0) {
		//             iVar17 = iVar24;
		//           }
		//           iVar24 = 4;
		//           if (in_stack_00000060._4_4_ == 3) {
		//             iVar24 = 5;
		//           }
		//           iVar26 = 3;
		//           if (uVar15 == 0 && in_stack_00000060._4_4_ != 0) {
		//             iVar26 = iVar24;
		//           }
		//           iVar24 = iVar17 - iVar26;
		//           if (iVar17 - iVar26 == 0) {
		//             if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar15 = uStack0000000000000078 - 0x3041 & 0xffff;
		//             if (uVar15 < 0x54 == (uVar14 - 0x3041 & 0xffff) < 0x54) {
		//               if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar20 = *(undefined4 *)(unaff_x29 + -100);
		//               uVar15 = FUN_00a1be04(uStack0000000000000078 & 0xffff,uVar20);
		//               uVar14 = FUN_00a1be04(uVar14 & 0xffff,uVar20);
		//               unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//               unaff_w23 = *(int *)(unaff_x29 + -0x84);
		//               lVar28 = *(long *)(unaff_x29 + -0x58);
		//               lVar23 = *(long *)(unaff_x29 + -0x60);
		//               if (((uVar15 ^ uVar14) & 1) == 0) goto LAB_00a1eb94;
		//               iVar24 = 1;
		//               if ((uVar15 & 1) != 0) {
		//                 iVar24 = -1;
		//               }
		//             }
		//             else {
		//               iVar24 = -1;
		//               if (uVar15 < 0x54) {
		//                 iVar24 = 1;
		//               }
		//             }
		//           }
		//         }
		//         else {
		//           iVar24 = 1;
		//           if ((uVar15 & 1) != 0) {
		//             iVar24 = -1;
		//           }
		//         }
		//         lVar23 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w23 = 3;
		//         in_stack_00000020._4_4_ = iVar24;
		//       }
		//       else {
		//         lVar23 = *(long *)(unaff_x29 + -0x60);
		//         unaff_x27 = *(long *)(unaff_x29 + -0x80);
		//         unaff_w25 = *(int *)(unaff_x29 + -0x68);
		//         unaff_w23 = 2;
		//         in_stack_00000020._4_4_ = (uint)pbVar25[3] - (uint)pbStack0000000000000068[3];
		//       }
		//       lVar28 = *(long *)(unaff_x29 + -0x58);
		//       if ((in_stack_00000018 & 0x100000000) == 0) goto LAB_00a1eb94;
		//     }
		//     return -1;
		//   }
		//   goto LAB_00a1eb94;
		// code_r0x00a1e09c:
		//   bVar4 = iStack0000000000000030 != iStack0000000000000034;
		//   iVar18 = 0;
		//   if (bVar4) {
		//     iVar18 = iStack0000000000000034;
		//   }
		//   if (!bVar4) {
		//     iStack000000000000003c = -1;
		//     iStack0000000000000038 = -1;
		//     iStack0000000000000030 = 0;
		//   }
		//   unaff_w23 = 4;
		//   iStack0000000000000034 = iVar18;
		//   if (!bVar4) {
		//     unaff_w23 = 5;
		//   }
		//   goto LAB_00a1ec28;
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
		//       lVar23 = *(long *)puVar1;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       lVar23 = *(long *)(unaff_x29 + -0x58);
		//     }
		//     do {
		//       if (iVar17 <= iVar24) break;
		//       if (unaff_x24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00bd4a18(unaff_x24,iVar24,0);
		//       lVar23 = *(long *)puVar1;
		//       if (((*(byte *)(lVar23 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar23 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar23);
		//       }
		//       uVar22 = FUN_00a19de8(uVar11);
		//       if ((uVar22 & 1) == 0) break;
		//       iVar24 = iVar24 + 1;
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
		//         if (iVar24 == iVar17) {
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
		//     if (iVar24 != iVar17) {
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
