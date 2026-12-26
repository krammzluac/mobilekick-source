// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4071 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c__DisplayClass13_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.<>c__DisplayClass13_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient <>4__this; // 0x10
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listenerOnGameThread; // 0x18
	public uint variant; // 0x20
	public Action <>9__1; // 0x28
	public Action<AndroidJavaObject> <>9__2; // 0x30

	// Methods

	// RVA: 0xA0AF98
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass13_0$$.ctor @ 0xA0AF98
		// // public void .ctor() { }
		//
		// void FUN_00a0af98(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA0AFA0
	internal void <CreateWithInvitationScreen>b__0(UIStatus status, AndroidHelperFragment.InvitationResultHolder result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass13_0$$<CreateWithInvitationScreen>b__0 @ 0xA0AFA0
		// // internal void <CreateWithInvitationScreen>b__0(UIStatus status, AndroidHelperFragment.InvitationResultHolder result) { }
		//
		// void FUN_00a0afa0(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x27;
		//   undefined2 in_stack_00000008;
		//   undefined2 uStack000000000000000c;
		//   undefined2 in_stack_00000018;
		//   undefined2 uStack000000000000001c;
		//   undefined2 in_stack_00000020;
		//   undefined2 uStack0000000000000024;
		//
		//   unaff_x21[5] = unaff_x22;
		//   uStack000000000000000c = *(undefined2 *)(unaff_x27 + 4);
		//   lVar1 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 3) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x21[6] = lVar1;
		//   in_stack_00000008 = *(undefined2 *)(unaff_x27 + 6);
		//   lVar1 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 4) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x21[7] = lVar1;
		//   uStack0000000000000024 = *(undefined2 *)(unaff_x27 + 8);
		//   lVar1 = FUN_0052c85c(*unaff_x23,&stack0x00000024);
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 5) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x21[8] = lVar1;
		//   in_stack_00000020 = *(undefined2 *)(unaff_x27 + 10);
		//   lVar1 = FUN_0052c85c(*unaff_x23,&stack0x00000020);
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 6) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x21[9] = lVar1;
		//   uStack000000000000001c = *(undefined2 *)(unaff_x27 + 0xc);
		//   lVar1 = FUN_0052c85c(*unaff_x23,&stack0x0000001c);
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 7) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x21[10] = lVar1;
		//   in_stack_00000018 = *(undefined2 *)(unaff_x27 + 0xe);
		//   lVar1 = FUN_0052c85c(*unaff_x23,&stack0x00000018);
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x21 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 8) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x21[0xb] = lVar1;
		//   FUN_00bdbff8();
		//   return;
		// }
	}

	// RVA: 0xA0C764
	internal void <CreateWithInvitationScreen>b__1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass13_0$$<CreateWithInvitationScreen>b__1 @ 0xA0C764
		// // internal void <CreateWithInvitationScreen>b__1() { }
		//
		// void FUN_00a0c764(long param_1)
		//
		// {
		//   ushort *puVar1;
		//   int iVar2;
		//   int iVar3;
		//   byte bVar4;
		//   undefined1 uVar5;
		//   undefined2 uVar6;
		//   undefined2 uVar7;
		//   undefined *puVar8;
		//   ushort uVar9;
		//   int iVar10;
		//   uint uVar11;
		//   undefined8 uVar12;
		//   long *plVar13;
		//   ulong uVar14;
		//   undefined4 uVar15;
		//   int iVar16;
		//   long lVar17;
		//   ushort in_w9;
		//   long in_x10;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x23;
		//   uint uVar18;
		//   int unaff_w24;
		//   int unaff_w28;
		//   long lVar19;
		//   int iStack0000000000000020;
		//   int iStack0000000000000024;
		//   long in_stack_00000028;
		//   char cStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		// code_r0x00a0c764:
		//   *(ushort *)(in_x10 + param_1 * 2) = in_w9;
		//   iVar16 = iStack000000000000003c + 1;
		//   *(undefined2 *)(in_x10 + (long)iStack000000000000003c * 2) =
		//        *(undefined2 *)(unaff_x21 + (long)unaff_w24 * 2);
		//   iStack000000000000003c = iStack000000000000003c + 2;
		//   *(undefined2 *)(in_x10 + (long)iVar16 * 2) = *(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2);
		//   iVar16 = unaff_w28;
		// LAB_00a0c930:
		//   do {
		//     while( true ) {
		//       iVar3 = iVar16 + 1;
		//       if (unaff_w20 <= iVar3) {
		//         uVar14 = FUN_00891298(&stack0x00000040,0);
		//         if ((uVar14 & 1) != 0) {
		//           FUN_008914d4(&stack0x00000040,0);
		//         }
		//         thunk_FUN_00bd8ef4(0,in_stack_00000028,0,iStack000000000000003c,0);
		//         return;
		//       }
		//       cStack0000000000000038 = '\0';
		//       puVar1 = (ushort *)(unaff_x21 + (long)iVar3 * 2);
		//       uVar9 = *puVar1;
		//       if (uVar9 == 0x25) break;
		//       if (uVar9 < 0x80) goto LAB_00a0c918;
		//       if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar11 = (uint)uVar9;
		//       uVar14 = FUN_00a4a974(uVar9,0);
		//       if (((uVar14 & 1) == 0) || (iVar16 = iVar16 + 2, unaff_w20 <= iVar16)) {
		//         uVar18 = (uint)uVar9;
		//         if (((uVar11 - 0xa0 >> 5 & 0x7ff) < 0x6bb) || ((uVar11 + 0x700 & 0xffff) < 0x4d0))
		//         goto LAB_00a0c8e8;
		//         if ((iStack0000000000000020 == 0x20) && (0x1ff < (uVar18 + 0x210 & 0xffff))) {
		//           if ((uVar18 + 0x2000 >> 8 & 0xff) < 0x19) goto LAB_00a0c8e8;
		//         }
		//         else if ((uVar18 + 0x210 & 0xffff) < 0x200) goto LAB_00a0c8e8;
		// LAB_00a0c884:
		//         if (iStack0000000000000024 < 0xc) {
		//           if (in_stack_00000028 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar16 = (int)*(undefined8 *)(in_stack_00000028 + 0x18);
		//           if (0x7fffffa5 < iVar16) {
		//             uVar12 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar12,0,*(undefined8 *)PTR_DAT_01431920);
		//           }
		//           in_stack_00000028 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar16 + 0x5a);
		//           lVar17 = in_stack_00000028;
		//           if (in_stack_00000028 != 0) {
		//             if (*(int *)(in_stack_00000028 + 0x18) == 0) {
		//               lVar17 = 0;
		//             }
		//             else {
		//               lVar17 = in_stack_00000028 + 0x20;
		//             }
		//           }
		//           iStack0000000000000024 = iStack0000000000000024 + 0x5a;
		//           FUN_009f2554(lVar17,in_x10,iStack000000000000003c << 1,0);
		//           uVar14 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar14 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           in_stack_00000040 = FUN_008914ac(in_stack_00000028,3,0);
		//           uVar12 = FUN_00891380(&stack0x00000040,0);
		//           in_x10 = FUN_0093f290(uVar12,0);
		//         }
		//         lVar17 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//         if ((lVar17 == 0) || (*(int *)(lVar17 + 0x18) == 0)) {
		//           lVar19 = 0;
		//         }
		//         else {
		//           lVar19 = lVar17 + 0x20;
		//         }
		//         plVar13 = (long *)FUN_00c4f1f8(0);
		//         uVar15 = 1;
		//         if (cStack0000000000000038 != '\0') {
		//           uVar15 = 2;
		//         }
		//         if (plVar13 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar11 = (**(code **)(*plVar13 + 600))
		//                            (plVar13,puVar1,uVar15,lVar19,4,*(undefined8 *)(*plVar13 + 0x260));
		//         iStack0000000000000024 = uVar11 * -3 + iStack0000000000000024;
		//         iVar16 = iVar3;
		//         if (0 < (int)uVar11) {
		//           uVar14 = 0;
		//           do {
		//             if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar17 + 0x18) <= uVar14) {
		//               uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar12,0,0);
		//             }
		//             uVar5 = *(undefined1 *)(lVar17 + 0x20 + uVar14);
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d500c8(uVar5,in_stack_00000028,(long)&stack0x00000038 + 4,0);
		//             uVar14 = uVar14 + 1;
		//           } while (uVar11 != uVar14);
		//         }
		//       }
		//       else {
		//         uVar14 = FUN_00a0bac8(uVar11,*(undefined2 *)(unaff_x21 + (long)iVar16 * 2),&stack0x00000038,
		//                               iStack0000000000000020 == 0x20);
		//         if ((uVar14 & 1) == 0) goto LAB_00a0c884;
		//         iVar3 = iStack000000000000003c + 1;
		//         *(ushort *)(in_x10 + (long)iStack000000000000003c * 2) = *puVar1;
		//         iStack000000000000003c = iStack000000000000003c + 2;
		//         *(undefined2 *)(in_x10 + (long)iVar3 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar16 * 2);
		//       }
		//     }
		//     unaff_w28 = iVar16 + 3;
		//     if (unaff_w20 <= unaff_w28) goto LAB_00a0c918;
		//     unaff_w24 = iVar16 + 2;
		//     uVar6 = *(undefined2 *)(unaff_x21 + (long)unaff_w24 * 2);
		//     uVar7 = *(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar11 = FUN_00d4cb88(uVar6,uVar7,0);
		//     if ((((uVar11 & 0xffff) == 0x25) || ((uVar11 & 0xffff) == 0xffff)) ||
		//        (uVar14 = FUN_00a0bfa0(uVar11,iStack0000000000000020), (uVar14 & 1) != 0)) goto LAB_00a0c750;
		//     if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar14 = FUN_00d5046c(uVar11,0);
		//     if ((uVar14 & 1) != 0) goto LAB_00a0c750;
		//     if ((uVar11 & 0xffff) < 0x80) {
		//       lVar17 = (long)iStack000000000000003c;
		//       iStack000000000000003c = iStack000000000000003c + 1;
		//       *(short *)(in_x10 + lVar17 * 2) = (short)uVar11;
		//       iVar16 = unaff_w28;
		//     }
		//     else {
		//       if ((unaff_x23 == 0) &&
		//          (unaff_x23 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - iVar3),
		//          unaff_x23 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (*(int *)(unaff_x23 + 0x18) == 0) {
		//         uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar12,0,0);
		//       }
		//       *(char *)(unaff_x23 + 0x20) = (char)uVar11;
		//       if (iVar16 + 4 < unaff_w20) {
		//         iVar10 = iVar3;
		//         uVar18 = 1;
		//         while ((uVar11 = uVar18, iVar16 = iVar10,
		//                *(short *)(unaff_x21 + (long)(iVar10 + 3) * 2) == 0x25 && (iVar10 + 5 < unaff_w20)))
		//         {
		//           uVar6 = *(undefined2 *)(unaff_x21 + (long)(iVar10 + 5) * 2);
		//           uVar7 = *(undefined2 *)(unaff_x21 + (long)(iVar10 + 4) * 2);
		//           if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar9 = FUN_00d4cb88(uVar7,uVar6,0);
		//           if ((uVar9 == 0xffff) || (uVar9 < 0x80)) break;
		//           uVar11 = uVar18 + 1;
		//           if (*(uint *)(unaff_x23 + 0x18) <= uVar18) {
		//             uVar12 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar12,0,0);
		//           }
		//           iVar16 = iVar10 + 3;
		//           iVar2 = iVar10 + 6;
		//           *(char *)(unaff_x23 + (int)uVar18 + 0x20) = (char)uVar9;
		//           iVar10 = iVar16;
		//           uVar18 = uVar11;
		//           if (unaff_w20 <= iVar2) break;
		//         }
		//       }
		//       else {
		//         uVar11 = 1;
		//         iVar16 = iVar3;
		//       }
		//       plVar13 = (long *)FUN_00c4f1f8(0);
		//       if (plVar13 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar13 = (long *)(**(code **)(*plVar13 + 0x1a8))(plVar13,*(undefined8 *)(*plVar13 + 0x1b0));
		//       puVar8 = PTR_DAT_01449cd8;
		//       if (plVar13 != (long *)0x0) {
		//         lVar17 = *plVar13;
		//         bVar4 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//         if ((*(byte *)(lVar17 + 0x120) < bVar4) ||
		//            (*(long *)(*(long *)(lVar17 + 200) + (ulong)bVar4 * 8 + -8) != *(long *)PTR_DAT_01430588)
		//            ) {
		//           FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar17 + 0x40));
		//           uVar12 = FUN_0051f818(in_stack_00000048);
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar12,0,0);
		//         }
		//       }
		//       uVar12 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//       FUN_00c4d2a0(uVar12,*(undefined8 *)puVar8,0);
		//       if (plVar13 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00c4fc10(plVar13,uVar12,0);
		//       uVar12 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//       FUN_00be859c(uVar12,*(undefined8 *)puVar8,0);
		//       if (plVar13 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar16 = iVar16 + 2;
		//       FUN_00c4fd04(plVar13,uVar12,0);
		//       uVar12 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,*(undefined4 *)(unaff_x23 + 0x18));
		//       if (plVar13 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar10 = (**(code **)(*plVar13 + 0x2a8))
		//                          (plVar13,unaff_x23,0,uVar11,uVar12,0,*(undefined8 *)(*plVar13 + 0x2b0));
		//       if (iVar10 == 0) {
		//         for (; iVar3 <= iVar16; iVar3 = iVar3 + 1) {
		//           lVar17 = (long)iStack000000000000003c;
		//           iStack000000000000003c = iStack000000000000003c + 1;
		//           *(undefined2 *)(in_x10 + lVar17 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar3 * 2);
		//         }
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_00d504f4(in_x10,in_stack_00000028,(long)&stack0x00000038 + 4,uVar12,iVar10,unaff_x23,
		//                      uVar11,iStack0000000000000020 == 0x20);
		//       }
		//     }
		//   } while( true );
		// LAB_00a0c8e8:
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar14 = FUN_00d4d8f0(uVar18,0);
		//   iVar16 = iVar3;
		//   if ((uVar14 & 1) == 0) {
		// LAB_00a0c918:
		//     lVar17 = (long)iStack000000000000003c;
		//     iStack000000000000003c = iStack000000000000003c + 1;
		//     *(ushort *)(in_x10 + lVar17 * 2) = *puVar1;
		//     iVar16 = iVar3;
		//   }
		//   goto LAB_00a0c930;
		// LAB_00a0c750:
		//   param_1 = (long)iStack000000000000003c;
		//   iStack000000000000003c = iStack000000000000003c + 1;
		//   in_w9 = *puVar1;
		//   goto code_r0x00a0c764;
		// }
	}

	// RVA: 0xA0C7B4
	internal void <CreateWithInvitationScreen>b__2(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass13_0$$<CreateWithInvitationScreen>b__2 @ 0xA0C7B4
		// // internal void <CreateWithInvitationScreen>b__2(AndroidJavaObject exception) { }
		//
		// void FUN_00a0c7b4(long *param_1)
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
		//   int iVar14;
		//   long lVar15;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   uint uVar16;
		//   long unaff_x24;
		//   int unaff_w25;
		//   ushort *unaff_x26;
		//   uint unaff_w27;
		//   int iVar17;
		//   long lVar18;
		//   int iStack0000000000000020;
		//   int iStack0000000000000024;
		//   char cStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		// code_r0x00a0c7b4:
		//   if (((*(byte *)(*param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(*param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar12 = FUN_00a4a974(unaff_w27,0);
		//   if (((uVar12 & 1) != 0) && (iVar14 = unaff_w25 + 1, iVar14 < unaff_w20)) {
		//     uVar12 = FUN_00a0bac8(unaff_w27,*(undefined2 *)(unaff_x21 + (long)iVar14 * 2),&stack0x00000038,
		//                           iStack0000000000000020 == 0x20);
		//     if ((uVar12 & 1) != 0) {
		//       iVar8 = iStack000000000000003c + 1;
		//       *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *unaff_x26;
		//       iStack000000000000003c = iStack000000000000003c + 2;
		//       *(undefined2 *)(unaff_x24 + (long)iVar8 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar14 * 2);
		//       unaff_w25 = iVar14;
		//       goto LAB_00a0c930;
		//     }
		//     goto LAB_00a0c884;
		//   }
		//   if ((0x6ba < (unaff_w27 - 0xa0 >> 5 & 0x7ff)) && (0x4cf < (unaff_w27 + 0x700 & 0xffff))) {
		//     if ((iStack0000000000000020 == 0x20) && (0x1ff < (unaff_w27 + 0x210 & 0xffff))) {
		//       if (0x18 < (unaff_w27 + 0x2000 >> 8 & 0xff)) {
		// LAB_00a0c884:
		//         if (iStack0000000000000024 < 0xc) {
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar14 = (int)*(undefined8 *)(unaff_x22 + 0x18);
		//           if (0x7fffffa5 < iVar14) {
		//             uVar10 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar10,0,*(undefined8 *)PTR_DAT_01431920);
		//           }
		//           unaff_x22 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar14 + 0x5a);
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
		//           uVar12 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar12 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           in_stack_00000040 = FUN_008914ac(unaff_x22,3,0);
		//           uVar10 = FUN_00891380(&stack0x00000040,0);
		//           unaff_x24 = FUN_0093f290(uVar10,0);
		//         }
		//         lVar15 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//         if ((lVar15 == 0) || (*(int *)(lVar15 + 0x18) == 0)) {
		//           lVar18 = 0;
		//         }
		//         else {
		//           lVar18 = lVar15 + 0x20;
		//         }
		//         plVar11 = (long *)FUN_00c4f1f8(0);
		//         uVar13 = 1;
		//         if (cStack0000000000000038 != '\0') {
		//           uVar13 = 2;
		//         }
		//         if (plVar11 != (long *)0x0) {
		//           uVar9 = (**(code **)(*plVar11 + 600))
		//                             (plVar11,unaff_x26,uVar13,lVar18,4,*(undefined8 *)(*plVar11 + 0x260));
		//           iStack0000000000000024 = uVar9 * -3 + iStack0000000000000024;
		//           if ((int)uVar9 < 1) goto LAB_00a0c930;
		//           uVar12 = 0;
		//           while( true ) {
		//             if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar15 + 0x18) <= uVar12) break;
		//             uVar3 = *(undefined1 *)(lVar15 + 0x20 + uVar12);
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d500c8(uVar3,unaff_x22,(long)&stack0x00000038 + 4,0);
		//             uVar12 = uVar12 + 1;
		//             if (uVar9 == uVar12) goto LAB_00a0c930;
		//           }
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//     }
		//     else if (0x1ff < (unaff_w27 + 0x210 & 0xffff)) goto LAB_00a0c884;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar12 = FUN_00d4d8f0(unaff_w27,0);
		//   iVar14 = unaff_w25;
		//   if ((uVar12 & 1) != 0) goto LAB_00a0c930;
		// LAB_00a0c918:
		//   do {
		//     unaff_w25 = iVar14;
		//     lVar15 = (long)iStack000000000000003c;
		//     iStack000000000000003c = iStack000000000000003c + 1;
		//     *(ushort *)(unaff_x24 + lVar15 * 2) = *unaff_x26;
		// LAB_00a0c930:
		//     while( true ) {
		//       iVar14 = unaff_w25 + 1;
		//       if (unaff_w20 <= iVar14) {
		//         uVar12 = FUN_00891298(&stack0x00000040,0);
		//         if ((uVar12 & 1) != 0) {
		//           FUN_008914d4(&stack0x00000040,0);
		//         }
		//         thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//         return;
		//       }
		//       cStack0000000000000038 = '\0';
		//       unaff_x26 = (ushort *)(unaff_x21 + (long)iVar14 * 2);
		//       uVar7 = *unaff_x26;
		//       unaff_w27 = (uint)uVar7;
		//       if (uVar7 != 0x25) break;
		//       iVar8 = unaff_w25 + 3;
		//       if (unaff_w20 <= iVar8) goto LAB_00a0c918;
		//       uVar4 = *(undefined2 *)(unaff_x21 + (long)(unaff_w25 + 2) * 2);
		//       uVar5 = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar9 = FUN_00d4cb88(uVar4,uVar5,0);
		//       if ((((uVar9 & 0xffff) == 0x25) || ((uVar9 & 0xffff) == 0xffff)) ||
		//          (uVar12 = FUN_00a0bfa0(uVar9,iStack0000000000000020), (uVar12 & 1) != 0)) {
		// LAB_00a0c750:
		//         *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *unaff_x26;
		//         iVar14 = iStack000000000000003c + 2;
		//         *(undefined2 *)(unaff_x24 + (long)(iStack000000000000003c + 1) * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)(unaff_w25 + 2) * 2);
		//         iStack000000000000003c = iStack000000000000003c + 3;
		//         *(undefined2 *)(unaff_x24 + (long)iVar14 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2)
		//         ;
		//         unaff_w25 = iVar8;
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar12 = FUN_00d5046c(uVar9,0);
		//         if ((uVar12 & 1) != 0) goto LAB_00a0c750;
		//         if ((uVar9 & 0xffff) < 0x80) {
		//           lVar15 = (long)iStack000000000000003c;
		//           iStack000000000000003c = iStack000000000000003c + 1;
		//           *(short *)(unaff_x24 + lVar15 * 2) = (short)uVar9;
		//           unaff_w25 = iVar8;
		//         }
		//         else {
		//           if ((unaff_x23 == 0) &&
		//              (unaff_x23 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - iVar14),
		//              unaff_x23 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           if (*(int *)(unaff_x23 + 0x18) == 0) {
		//             uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar10,0,0);
		//           }
		//           *(char *)(unaff_x23 + 0x20) = (char)uVar9;
		//           if (unaff_w25 + 4 < unaff_w20) {
		//             iVar17 = iVar14;
		//             uVar16 = 1;
		//             while ((uVar9 = uVar16, iVar8 = iVar17,
		//                    *(short *)(unaff_x21 + (long)(iVar17 + 3) * 2) == 0x25 &&
		//                    (iVar17 + 5 < unaff_w20))) {
		//               uVar4 = *(undefined2 *)(unaff_x21 + (long)(iVar17 + 5) * 2);
		//               uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar17 + 4) * 2);
		//               if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar7 = FUN_00d4cb88(uVar5,uVar4,0);
		//               if ((uVar7 == 0xffff) || (uVar7 < 0x80)) break;
		//               uVar9 = uVar16 + 1;
		//               if (*(uint *)(unaff_x23 + 0x18) <= uVar16) {
		//                 uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar10,0,0);
		//               }
		//               iVar8 = iVar17 + 3;
		//               iVar1 = iVar17 + 6;
		//               *(char *)(unaff_x23 + (int)uVar16 + 0x20) = (char)uVar7;
		//               iVar17 = iVar8;
		//               uVar16 = uVar9;
		//               if (unaff_w20 <= iVar1) break;
		//             }
		//           }
		//           else {
		//             uVar9 = 1;
		//             iVar8 = iVar14;
		//           }
		//           plVar11 = (long *)FUN_00c4f1f8(0);
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           plVar11 = (long *)(**(code **)(*plVar11 + 0x1a8))
		//                                       (plVar11,*(undefined8 *)(*plVar11 + 0x1b0));
		//           puVar6 = PTR_DAT_01449cd8;
		//           if (plVar11 != (long *)0x0) {
		//             lVar15 = *plVar11;
		//             bVar2 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//             if ((*(byte *)(lVar15 + 0x120) < bVar2) ||
		//                (*(long *)(*(long *)(lVar15 + 200) + (ulong)bVar2 * 8 + -8) !=
		//                 *(long *)PTR_DAT_01430588)) {
		//               FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar15 + 0x40));
		//               uVar10 = FUN_0051f818(in_stack_00000048);
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar10,0,0);
		//             }
		//           }
		//           uVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//           FUN_00c4d2a0(uVar10,*(undefined8 *)puVar6,0);
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00c4fc10(plVar11,uVar10,0);
		//           uVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//           FUN_00be859c(uVar10,*(undefined8 *)puVar6,0);
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           unaff_w25 = iVar8 + 2;
		//           FUN_00c4fd04(plVar11,uVar10,0);
		//           uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,*(undefined4 *)(unaff_x23 + 0x18));
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar8 = (**(code **)(*plVar11 + 0x2a8))
		//                             (plVar11,unaff_x23,0,uVar9,uVar10,0,*(undefined8 *)(*plVar11 + 0x2b0));
		//           if (iVar8 == 0) {
		//             for (; iVar14 <= unaff_w25; iVar14 = iVar14 + 1) {
		//               lVar15 = (long)iStack000000000000003c;
		//               iStack000000000000003c = iStack000000000000003c + 1;
		//               *(undefined2 *)(unaff_x24 + lVar15 * 2) =
		//                    *(undefined2 *)(unaff_x21 + (long)iVar14 * 2);
		//             }
		//           }
		//           else {
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d504f4(unaff_x24,unaff_x22,(long)&stack0x00000038 + 4,uVar10,iVar8,unaff_x23,uVar9
		//                          ,iStack0000000000000020 == 0x20);
		//           }
		//         }
		//       }
		//     }
		//     param_1 = (long *)PTR_DAT_0143e2b8;
		//     unaff_w25 = iVar14;
		//     if (0x7f < uVar7) goto code_r0x00a0c7b4;
		//   } while( true );
		// }
	}
}
