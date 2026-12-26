// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4112 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass11_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass11_0
{
	// Fields
	public string matchId; // 0x10
	public Action<bool, TurnBasedMatch> callback; // 0x18

	// Methods

	// RVA: 0xA19250
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass11_0$$.ctor @ 0xA19250
		// // public void .ctor() { }
		//
		// void FUN_00a19250(long param_1)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   undefined1 uVar3;
		//   undefined1 uVar4;
		//   short sVar5;
		//   undefined *puVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   undefined8 *puVar10;
		//   int unaff_w19;
		//   int iVar11;
		//   ulong uVar12;
		//   long unaff_x22;
		//   int unaff_w23;
		//   long lVar13;
		//   long unaff_x24;
		//   undefined8 uVar14;
		//   long unaff_x25;
		//   int unaff_w26;
		//   int iVar15;
		//   int unaff_w27;
		//   long *in_stack_00000008;
		//   undefined8 *in_stack_00000010;
		//   undefined8 *in_stack_00000018;
		//   long in_stack_00000020;
		//   int in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		// code_r0x00a19250:
		//   FUN_00e3c17c(param_1,unaff_x25,*(undefined8 *)PTR_DAT_0142c4a8);
		//   unaff_w27 = unaff_w27 + 3;
		//   unaff_w26 = unaff_w26 + 3;
		//   if (unaff_w23 <= unaff_w27) {
		// LAB_00a194cc:
		//     if (((*(byte *)(*(long *)PTR_DAT_01426eb8 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01426eb8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00e3e048();
		//     puVar6 = PTR_DAT_01444bc0;
		//     lVar8 = *(long *)PTR_DAT_01444bc0;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar8 = *(long *)puVar6;
		//     }
		//     puVar10 = *(undefined8 **)(lVar8 + 0xb8);
		//     lVar13 = puVar10[1];
		//     if (lVar13 == 0) {
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         puVar10 = *(undefined8 **)(*(long *)puVar6 + 0xb8);
		//       }
		//       uVar14 = *puVar10;
		//       lVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01443458);
		//       FUN_00e69ba8(lVar13,uVar14,*(undefined8 *)PTR_DAT_0142cfb8,*(undefined8 *)PTR_DAT_0144d658);
		//       *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8) = lVar13;
		//     }
		//     if (in_stack_00000020 != 0) {
		//       FUN_00e3e17c(in_stack_00000020,lVar13,*(undefined8 *)PTR_DAT_0142af70);
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00e3e1ec();
		//       *in_stack_00000018 = uVar14;
		//       if (in_stack_00000020 != 0) {
		//         uVar14 = FUN_00e3e1ec(in_stack_00000020,*(undefined8 *)PTR_DAT_014294c8);
		//         *in_stack_00000010 = uVar14;
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   do {
		//     sVar5 = *(short *)(unaff_x24 + (long)unaff_w27 * 2);
		//     uVar1 = unaff_w27 + 1;
		//     uVar12 = (ulong)uVar1;
		//     if (sVar5 == 1) {
		//       do {
		//         iVar15 = unaff_w26;
		//         iVar11 = (int)uVar12;
		//         uVar12 = (ulong)(iVar11 + 1);
		//         unaff_w26 = iVar15 + 1;
		//       } while (*(short *)(unaff_x24 + (long)iVar11 * 2) != 0);
		//       uVar14 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar11 - uVar1);
		//       uVar7 = FUN_0093f284(unaff_x24 + (long)(int)uVar1 * 2,0);
		//       lVar8 = *(long *)PTR_DAT_01427e90;
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       FUN_00891934(uVar7,uVar14,0,iVar11 - uVar1,0);
		//       lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//       uVar12 = 0;
		//       do {
		//         lVar13 = (long)iVar15;
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar8 + 0x18) <= uVar12) {
		//           uVar14 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar14,0,0);
		//         }
		//         lVar2 = lVar8 + uVar12;
		//         uVar12 = uVar12 + 1;
		//         iVar15 = iVar15 + 1;
		//         *(char *)(lVar2 + 0x20) = (char)*(undefined2 *)(unaff_x24 + lVar13 * 2);
		//       } while (uVar12 != 4);
		//       lVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01424f08);
		//       FUN_006f7784(lVar13,0);
		//       *(int *)(lVar13 + 0x10) = unaff_w19;
		//       *(undefined8 *)(lVar13 + 0x18) = uVar14;
		//       *(undefined8 *)(lVar13 + 0x20) = 0;
		//       *(long *)(lVar13 + 0x28) = lVar8;
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00e3c17c();
		//       unaff_w27 = iVar11 + 6;
		//     }
		//     else {
		//       if (sVar5 == 2) break;
		//       if (sVar5 != 3) {
		//         FUN_004e25e0(in_stack_00000008,0);
		//         uStack000000000000002c =
		//              (**(code **)(*in_stack_00000008 + 0x188))
		//                        (in_stack_00000008,*(undefined8 *)(*in_stack_00000008 + 400));
		//         puVar6 = PTR_DAT_01457af8;
		//         uVar14 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,&stack0x0000002c);
		//         FUN_004e25e0(in_stack_00000008,0);
		//         uVar7 = (**(code **)(*in_stack_00000008 + 0x198))
		//                           (in_stack_00000008,*(undefined8 *)(*in_stack_00000008 + 0x1a0));
		//         in_stack_00000028 = unaff_w27;
		//         uVar9 = FUN_0052c85c(*(undefined8 *)puVar6,&stack0x00000028);
		//         uVar14 = FUN_00bdbdb4(*(undefined8 *)PTR_DAT_01449448,uVar14,uVar7,uVar9,0);
		//         uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434920);
		//         FUN_00945520(uVar7,uVar14,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0144d578);
		//       }
		//       iVar15 = -1;
		//       do {
		//         iVar11 = unaff_w27 + iVar15;
		//         iVar15 = iVar15 + 1;
		//       } while (*(short *)(unaff_x24 + (long)(iVar11 + 2) * 2) != 0);
		//       uVar14 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar15);
		//       uVar7 = FUN_0093f284(unaff_x24 + (long)(unaff_w27 + 1) * 2,0);
		//       unaff_w27 = unaff_w27 + iVar15 + 2;
		//       if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00891934(uVar7,uVar14,0,iVar15,0);
		//       do {
		//         lVar8 = (long)unaff_w27;
		//         unaff_w27 = unaff_w27 + 1;
		//       } while (*(short *)(unaff_x24 + lVar8 * 2) != 0);
		//       uVar7 = thunk_FUN_00bd9304(0);
		//       lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01424f08);
		//       FUN_006f7784(lVar8,0);
		//       *(int *)(lVar8 + 0x10) = unaff_w19;
		//       *(undefined8 *)(lVar8 + 0x18) = uVar14;
		//       *(undefined8 *)(lVar8 + 0x20) = uVar7;
		//       *(undefined8 *)(lVar8 + 0x28) = 0;
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00e3c17c();
		//     }
		//     unaff_w19 = unaff_w19 + 1;
		//     if (unaff_w23 <= unaff_w27) goto LAB_00a194cc;
		//     unaff_w26 = unaff_w27 + 2;
		//   } while( true );
		//   uVar3 = *(undefined1 *)((-(ulong)(uVar1 >> 0x1f) & 0xfffffffe00000000 | uVar12 << 1) + unaff_x24);
		//   uVar4 = *(undefined1 *)
		//            ((-(ulong)(unaff_w27 + 2U >> 0x1f) & 0xfffffffe00000000 | (ulong)(unaff_w27 + 2U) << 1) +
		//            unaff_x24);
		//   unaff_x25 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01447d50);
		//   FUN_006f7784(unaff_x25,0);
		//   *(undefined1 *)(unaff_x25 + 0x10) = uVar3;
		//   *(undefined1 *)(unaff_x25 + 0x11) = uVar4;
		//   param_1 = in_stack_00000020;
		//   if (in_stack_00000020 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   goto code_r0x00a19250;
		// }
	}

	// RVA: 0xA1B55C
	internal void <GetMatch>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass11_0$$<GetMatch>b__0 @ 0xA1B55C
		// // internal void <GetMatch>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_00a1b55c(void)
		//
		// {
		//   ushort uVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   code *in_x9;
		//   long unaff_x19;
		//   uint uVar8;
		//   long *unaff_x20;
		//   long lVar9;
		//   uint uVar10;
		//   long lVar11;
		//
		//   uVar4 = (*in_x9)();
		//   *(undefined4 *)(unaff_x19 + 0x58) = uVar4;
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = (**(code **)(*unaff_x20 + 0x1c8))();
		//   *(undefined8 *)(unaff_x19 + 0x10) = uVar6;
		//   FUN_00a1b920();
		//   puVar3 = PTR_DAT_01439928;
		//   while( true ) {
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar5 = (**(code **)(*unaff_x20 + 0x188))(unaff_x20,*(undefined8 *)(*unaff_x20 + 400));
		//     if (iVar5 == 0x7f) break;
		//     uVar4 = (**(code **)(*unaff_x20 + 0x188))(unaff_x20,*(undefined8 *)(*unaff_x20 + 400));
		//     lVar7 = *(long *)puVar3;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     lVar7 = FUN_00a18f5c(uVar4);
		//     if (lVar7 != 0) goto LAB_00a1b650;
		//     unaff_x20 = (long *)(**(code **)(*unaff_x20 + 0x1b8))
		//                                   (unaff_x20,*(undefined8 *)(*unaff_x20 + 0x1c0));
		//   }
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar7 = FUN_00a18f5c(0x7f);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		// LAB_00a1b650:
		//   *(undefined1 *)(unaff_x19 + 0x5c) = *(undefined1 *)(lVar7 + 0x1c);
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a190c8();
		//   uVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,0x60);
		//   lVar7 = *(long *)(unaff_x19 + 0x20);
		//   uVar8 = 0;
		//   *(undefined8 *)(unaff_x19 + 0x30) = uVar6;
		//   while( true ) {
		//     puVar3 = PTR_DAT_01433cb0;
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(lVar7 + 0x18) <= (int)uVar8) break;
		//     if (*(uint *)(lVar7 + 0x18) <= uVar8) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar9 = *(long *)(lVar7 + (long)(int)uVar8 * 8 + 0x20);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(long *)(lVar9 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (1 < *(int *)(*(long *)(lVar9 + 0x18) + 0x18)) {
		//       lVar9 = *(long *)(lVar9 + 0x18);
		//       uVar10 = 0;
		//       while( true ) {
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((int)*(uint *)(lVar9 + 0x18) <= (int)uVar10) break;
		//         if (*(uint *)(lVar9 + 0x18) <= uVar10) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar11 = *(long *)(unaff_x19 + 0x30);
		//         uVar1 = *(ushort *)(lVar9 + (long)(int)uVar10 * 2 + 0x20);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uVar1 >> 3;
		//         if (*(uint *)(lVar11 + 0x18) <= (uint)uVar2) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar11 = lVar11 + (ulong)uVar2;
		//         uVar10 = uVar10 + 1;
		//         *(byte *)(lVar11 + 0x20) = (byte)(1 << ((ulong)uVar1 & 7)) | *(byte *)(lVar11 + 0x20);
		//       }
		//     }
		//     uVar8 = uVar8 + 1;
		//   }
		//   if (*(int *)(unaff_x19 + 0x58) != 0x7f) {
		//     lVar7 = *(long *)PTR_DAT_01433cb0;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar7 = *(long *)puVar3;
		//     }
		//     lVar7 = *(long *)(*(long *)(lVar7 + 0xb8) + 8);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = *(long *)(lVar7 + 0x20);
		//     uVar8 = 0;
		//     while( true ) {
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar7 + 0x18) <= (int)uVar8) break;
		//       if (*(uint *)(lVar7 + 0x18) <= uVar8) {
		//         uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       lVar9 = *(long *)(lVar7 + (long)(int)uVar8 * 8 + 0x20);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(long *)(lVar9 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (1 < *(int *)(*(long *)(lVar9 + 0x18) + 0x18)) {
		//         lVar9 = *(long *)(lVar9 + 0x18);
		//         uVar10 = 0;
		//         while( true ) {
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((int)*(uint *)(lVar9 + 0x18) <= (int)uVar10) break;
		//           if (*(uint *)(lVar9 + 0x18) <= uVar10) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar11 = *(long *)(unaff_x19 + 0x30);
		//           uVar1 = *(ushort *)(lVar9 + (long)(int)uVar10 * 2 + 0x20);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar2 = uVar1 >> 3;
		//           if (*(uint *)(lVar11 + 0x18) <= (uint)uVar2) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar11 = lVar11 + (ulong)uVar2;
		//           uVar10 = uVar10 + 1;
		//           *(byte *)(lVar11 + 0x20) = (byte)(1 << ((ulong)uVar1 & 7)) | *(byte *)(lVar11 + 0x20);
		//         }
		//       }
		//       uVar8 = uVar8 + 1;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1B764
	internal void <GetMatch>b__1(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass11_0$$<GetMatch>b__1 @ 0xA1B764
		// // internal void <GetMatch>b__1(AndroidJavaObject e) { }
		//
		// void FUN_00a1b764(long param_1)
		//
		// {
		//   ushort uVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long unaff_x19;
		//   uint unaff_w20;
		//   uint uVar6;
		//   long unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   long lVar7;
		//   uint unaff_w24;
		//   uint uVar8;
		//   ulong unaff_x25;
		//   long lVar9;
		//
		//   do {
		//     unaff_w24 = unaff_w24 + 1;
		//     *(byte *)(param_1 + 0x20) = (byte)(unaff_w22 << (unaff_x25 & 7)) | *(byte *)(param_1 + 0x20);
		//     puVar3 = PTR_DAT_01433cb0;
		//     while( true ) {
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)unaff_w24 < (int)*(uint *)(unaff_x23 + 0x18)) break;
		//       do {
		//         unaff_w20 = unaff_w20 + 1;
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((int)*(uint *)(unaff_x21 + 0x18) <= (int)unaff_w20) {
		//           if (*(int *)(unaff_x19 + 0x58) != 0x7f) {
		//             lVar4 = *(long *)PTR_DAT_01433cb0;
		//             if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//               lVar4 = *(long *)puVar3;
		//             }
		//             lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 8);
		//             if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar4 = *(long *)(lVar4 + 0x20);
		//             uVar6 = 0;
		//             while( true ) {
		//               if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((int)*(uint *)(lVar4 + 0x18) <= (int)uVar6) break;
		//               if (*(uint *)(lVar4 + 0x18) <= uVar6) {
		//                 uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar5,0,0);
		//               }
		//               lVar7 = *(long *)(lVar4 + (long)(int)uVar6 * 8 + 0x20);
		//               if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(long *)(lVar7 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if (1 < *(int *)(*(long *)(lVar7 + 0x18) + 0x18)) {
		//                 lVar7 = *(long *)(lVar7 + 0x18);
		//                 uVar8 = 0;
		//                 while( true ) {
		//                   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((int)*(uint *)(lVar7 + 0x18) <= (int)uVar8) break;
		//                   if (*(uint *)(lVar7 + 0x18) <= uVar8) {
		//                     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar5,0,0);
		//                   }
		//                   lVar9 = *(long *)(unaff_x19 + 0x30);
		//                   uVar1 = *(ushort *)(lVar7 + (long)(int)uVar8 * 2 + 0x20);
		//                   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar2 = uVar1 >> 3;
		//                   if (*(uint *)(lVar9 + 0x18) <= (uint)uVar2) {
		//                     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                     FUN_0051e99c(uVar5,0,0);
		//                   }
		//                   lVar9 = lVar9 + (ulong)uVar2;
		//                   uVar8 = uVar8 + 1;
		//                   *(byte *)(lVar9 + 0x20) =
		//                        (byte)(1 << ((ulong)uVar1 & 7)) | *(byte *)(lVar9 + 0x20);
		//                 }
		//               }
		//               uVar6 = uVar6 + 1;
		//             }
		//           }
		//           return;
		//         }
		//         if (*(uint *)(unaff_x21 + 0x18) <= unaff_w20) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         lVar4 = *(long *)(unaff_x21 + (long)(int)unaff_w20 * 8 + 0x20);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(long *)(lVar4 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//       } while (*(int *)(*(long *)(lVar4 + 0x18) + 0x18) < 2);
		//       unaff_x23 = *(long *)(lVar4 + 0x18);
		//       unaff_w24 = 0;
		//     }
		//     if (*(uint *)(unaff_x23 + 0x18) <= unaff_w24) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     param_1 = *(long *)(unaff_x19 + 0x30);
		//     uVar1 = *(ushort *)(unaff_x23 + (long)(int)unaff_w24 * 2 + 0x20);
		//     unaff_x25 = (ulong)uVar1;
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = uVar1 >> 3;
		//     if (*(uint *)(param_1 + 0x18) <= (uint)uVar1) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     param_1 = param_1 + (ulong)uVar1;
		//   } while( true );
		// }
	}
}
