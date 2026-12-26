// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4060 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy : AndroidJavaProxy
{
	// Fields
	private AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener mListener; // 0x20
	private AndroidRealTimeMultiplayerClient mParent; // 0x28

	// Methods

	// RVA: 0xA0C550
	public void .ctor(AndroidRealTimeMultiplayerClient parent, AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$.ctor @ 0xA0C550
		// // public void .ctor(AndroidRealTimeMultiplayerClient parent, AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listener) { }
		//
		// void FUN_00a0c550(void)
		//
		// {
		//   ushort *puVar1;
		//   int iVar2;
		//   byte bVar3;
		//   undefined1 uVar4;
		//   undefined2 uVar5;
		//   undefined2 uVar6;
		//   ushort uVar7;
		//   int iVar8;
		//   uint uVar9;
		//   long *plVar10;
		//   undefined8 uVar11;
		//   ulong uVar12;
		//   undefined4 uVar13;
		//   int iVar14;
		//   long lVar15;
		//   undefined8 unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   int unaff_w23;
		//   undefined8 *unaff_x24;
		//   int unaff_w25;
		//   uint unaff_w26;
		//   uint uVar16;
		//   long *unaff_x27;
		//   long lVar17;
		//   long in_stack_00000018;
		//   int iStack0000000000000020;
		//   int iStack0000000000000024;
		//   long in_stack_00000030;
		//   char cStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		//   do {
		//     FUN_00c4fc10(unaff_x27,unaff_x19,0);
		//     uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//     FUN_00be859c(uVar11,*unaff_x24,0);
		//     if (unaff_x27 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar14 = unaff_w23 + 2;
		//     FUN_00c4fd04(unaff_x27,uVar11,0);
		//     uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,*(undefined4 *)(in_stack_00000018 + 0x18))
		//     ;
		//     if (unaff_x27 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar8 = (**(code **)(*unaff_x27 + 0x2a8))
		//                       (unaff_x27,in_stack_00000018,0,unaff_w26,uVar11,0,
		//                        *(undefined8 *)(*unaff_x27 + 0x2b0));
		//     if (iVar8 == 0) {
		//       for (; unaff_w25 <= iVar14; unaff_w25 = unaff_w25 + 1) {
		//         lVar15 = (long)iStack000000000000003c;
		//         iStack000000000000003c = iStack000000000000003c + 1;
		//         *(undefined2 *)(in_stack_00000030 + lVar15 * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)unaff_w25 * 2);
		//       }
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00d504f4(in_stack_00000030,unaff_x22,(long)&stack0x00000038 + 4,uVar11,iVar8,
		//                    in_stack_00000018,unaff_w26,iStack0000000000000020 == 0x20);
		//     }
		// LAB_00a0c930:
		//     while( true ) {
		//       unaff_w25 = iVar14 + 1;
		//       if (unaff_w20 <= unaff_w25) {
		//         uVar12 = FUN_00891298(&stack0x00000040,0);
		//         if ((uVar12 & 1) != 0) {
		//           FUN_008914d4(&stack0x00000040,0);
		//         }
		//         thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//         return;
		//       }
		//       cStack0000000000000038 = '\0';
		//       puVar1 = (ushort *)(unaff_x21 + (long)unaff_w25 * 2);
		//       uVar7 = *puVar1;
		//       if (uVar7 == 0x25) break;
		//       if (uVar7 < 0x80) goto LAB_00a0c918;
		//       if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar9 = (uint)uVar7;
		//       uVar12 = FUN_00a4a974(uVar7,0);
		//       if (((uVar12 & 1) == 0) || (iVar14 = iVar14 + 2, unaff_w20 <= iVar14)) {
		//         uVar16 = (uint)uVar7;
		//         if (((uVar9 - 0xa0 >> 5 & 0x7ff) < 0x6bb) || ((uVar9 + 0x700 & 0xffff) < 0x4d0))
		//         goto LAB_00a0c8e8;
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
		//           iVar14 = (int)*(undefined8 *)(unaff_x22 + 0x18);
		//           if (0x7fffffa5 < iVar14) {
		//             uVar11 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar11,0,*(undefined8 *)PTR_DAT_01431920);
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
		//           FUN_009f2554(lVar15,in_stack_00000030,iStack000000000000003c << 1,0);
		//           uVar12 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar12 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           in_stack_00000040 = FUN_008914ac(unaff_x22,3,0);
		//           uVar11 = FUN_00891380(&stack0x00000040,0);
		//           in_stack_00000030 = FUN_0093f290(uVar11,0);
		//         }
		//         lVar15 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//         if ((lVar15 == 0) || (*(int *)(lVar15 + 0x18) == 0)) {
		//           lVar17 = 0;
		//         }
		//         else {
		//           lVar17 = lVar15 + 0x20;
		//         }
		//         plVar10 = (long *)FUN_00c4f1f8(0);
		//         uVar13 = 1;
		//         if (cStack0000000000000038 != '\0') {
		//           uVar13 = 2;
		//         }
		//         if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar9 = (**(code **)(*plVar10 + 600))
		//                           (plVar10,puVar1,uVar13,lVar17,4,*(undefined8 *)(*plVar10 + 0x260));
		//         iStack0000000000000024 = uVar9 * -3 + iStack0000000000000024;
		//         iVar14 = unaff_w25;
		//         if (0 < (int)uVar9) {
		//           uVar12 = 0;
		//           do {
		//             if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar15 + 0x18) <= uVar12) {
		//               uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             uVar4 = *(undefined1 *)(lVar15 + 0x20 + uVar12);
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d500c8(uVar4,unaff_x22,(long)&stack0x00000038 + 4,0);
		//             uVar12 = uVar12 + 1;
		//           } while (uVar9 != uVar12);
		//         }
		//       }
		//       else {
		//         uVar12 = FUN_00a0bac8(uVar9,*(undefined2 *)(unaff_x21 + (long)iVar14 * 2),&stack0x00000038,
		//                               iStack0000000000000020 == 0x20);
		//         if ((uVar12 & 1) == 0) goto LAB_00a0c884;
		//         iVar8 = iStack000000000000003c + 1;
		//         *(ushort *)(in_stack_00000030 + (long)iStack000000000000003c * 2) = *puVar1;
		//         iStack000000000000003c = iStack000000000000003c + 2;
		//         *(undefined2 *)(in_stack_00000030 + (long)iVar8 * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)iVar14 * 2);
		//       }
		//     }
		//     iVar8 = iVar14 + 3;
		//     if (unaff_w20 <= iVar8) goto LAB_00a0c918;
		//     uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 2) * 2);
		//     uVar6 = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar9 = FUN_00d4cb88(uVar5,uVar6,0);
		//     if ((((uVar9 & 0xffff) == 0x25) || ((uVar9 & 0xffff) == 0xffff)) ||
		//        (uVar12 = FUN_00a0bfa0(uVar9,iStack0000000000000020), (uVar12 & 1) != 0)) {
		// LAB_00a0c750:
		//       *(ushort *)(in_stack_00000030 + (long)iStack000000000000003c * 2) = *puVar1;
		//       iVar2 = iStack000000000000003c + 2;
		//       *(undefined2 *)(in_stack_00000030 + (long)(iStack000000000000003c + 1) * 2) =
		//            *(undefined2 *)(unaff_x21 + (long)(iVar14 + 2) * 2);
		//       iStack000000000000003c = iStack000000000000003c + 3;
		//       *(undefined2 *)(in_stack_00000030 + (long)iVar2 * 2) =
		//            *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//       iVar14 = iVar8;
		//       goto LAB_00a0c930;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar12 = FUN_00d5046c(uVar9,0);
		//     if ((uVar12 & 1) != 0) goto LAB_00a0c750;
		//     if ((uVar9 & 0xffff) < 0x80) {
		//       lVar15 = (long)iStack000000000000003c;
		//       iStack000000000000003c = iStack000000000000003c + 1;
		//       *(short *)(in_stack_00000030 + lVar15 * 2) = (short)uVar9;
		//       iVar14 = iVar8;
		//       goto LAB_00a0c930;
		//     }
		//     if ((in_stack_00000018 == 0) &&
		//        (in_stack_00000018 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - unaff_w25),
		//        in_stack_00000018 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (*(int *)(in_stack_00000018 + 0x18) == 0) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(char *)(in_stack_00000018 + 0x20) = (char)uVar9;
		//     if (iVar14 + 4 < unaff_w20) {
		//       iVar14 = unaff_w25;
		//       uVar9 = 1;
		//       while ((unaff_w26 = uVar9, unaff_w23 = iVar14,
		//              *(short *)(unaff_x21 + (long)(iVar14 + 3) * 2) == 0x25 && (iVar14 + 5 < unaff_w20))) {
		//         uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 5) * 2);
		//         uVar6 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 4) * 2);
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar7 = FUN_00d4cb88(uVar6,uVar5,0);
		//         if ((uVar7 == 0xffff) || (uVar7 < 0x80)) break;
		//         unaff_w26 = uVar9 + 1;
		//         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar9) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         unaff_w23 = iVar14 + 3;
		//         iVar8 = iVar14 + 6;
		//         *(char *)(in_stack_00000018 + (int)uVar9 + 0x20) = (char)uVar7;
		//         iVar14 = unaff_w23;
		//         uVar9 = unaff_w26;
		//         if (unaff_w20 <= iVar8) break;
		//       }
		//     }
		//     else {
		//       unaff_w26 = 1;
		//       unaff_w23 = unaff_w25;
		//     }
		//     plVar10 = (long *)FUN_00c4f1f8(0);
		//     if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x27 = (long *)(**(code **)(*plVar10 + 0x1a8))(plVar10,*(undefined8 *)(*plVar10 + 0x1b0));
		//     unaff_x24 = (undefined8 *)PTR_DAT_01449cd8;
		//     if (unaff_x27 != (long *)0x0) {
		//       lVar15 = *unaff_x27;
		//       bVar3 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//       if ((*(byte *)(lVar15 + 0x120) < bVar3) ||
		//          (*(long *)(*(long *)(lVar15 + 200) + (ulong)bVar3 * 8 + -8) != *(long *)PTR_DAT_01430588))
		//       {
		//         FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar15 + 0x40));
		//         uVar11 = FUN_0051f818(in_stack_00000048);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//     }
		//     unaff_x19 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//     FUN_00c4d2a0(unaff_x19,*unaff_x24,0);
		//     if (unaff_x27 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   } while( true );
		// LAB_00a0c8e8:
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar12 = FUN_00d4d8f0(uVar16,0);
		//   iVar14 = unaff_w25;
		//   if ((uVar12 & 1) == 0) {
		// LAB_00a0c918:
		//     lVar15 = (long)iStack000000000000003c;
		//     iStack000000000000003c = iStack000000000000003c + 1;
		//     *(ushort *)(in_stack_00000030 + lVar15 * 2) = *puVar1;
		//     iVar14 = unaff_w25;
		//   }
		//   goto LAB_00a0c930;
		// }
	}

	// RVA: 0xA0EEF8
	public void onRoomConnecting(AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onRoomConnecting @ 0xA0EEF8
		// // public void onRoomConnecting(AndroidJavaObject room) { }
		//
		// void FUN_00a0eef8(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   long *unaff_x20;
		//
		//   FUN_0088faec(param_2,*param_1);
		//   *(undefined8 *)(*(long *)(*unaff_x20 + 0xb8) + 8) = param_2;
		//   return;
		// }
	}

	// RVA: 0xA0EF28
	public void onRoomAutoMatching(AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onRoomAutoMatching @ 0xA0EF28
		// // public void onRoomAutoMatching(AndroidJavaObject room) { }
		//
		// void FUN_00a0ef28(undefined8 param_1,long *param_2,long *param_3)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined8 in_stack_00000008;
		//
		//   if ((DAT_014f0ecd & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142ae90);
		//     DAT_014f0ecd = 1;
		//   }
		//   if ((param_2 != (long *)0x0) && (*param_2 != *(long *)PTR_DAT_01434a18)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_2 + 0x40));
		//                     /* try { // try from 00a0ef84 to 00a0ef87 has its CatchHandler @ 00a0f0ec */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a0ef88 to 00a0ef93 has its CatchHandler @ 00a0f0e8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((param_3 != (long *)0x0) && (*param_3 != *(long *)PTR_DAT_01434a18)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_3 + 0x40));
		//                     /* try { // try from 00a0efc4 to 00a0efc7 has its CatchHandler @ 00a0f0d4 */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a0efc8 to 00a0efd3 has its CatchHandler @ 00a0f0d0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_008b1e24(param_2,0);
		//   if (param_3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_008b1e24(param_3,0);
		//   iVar1 = FUN_00bd39d4(uVar2,uVar3,5,0);
		//   if (iVar1 == 0) {
		//     if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_008b1bb8(param_2,0);
		//     if (param_3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_008b1bb8(param_3,0);
		//     iVar1 = FUN_00bd39d4(uVar2,uVar3,5,0);
		//     if (iVar1 == 0) {
		//       if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_008b1f44(param_2,0);
		//       if (param_3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_008b1f44(param_3,0);
		//       FUN_00bd39d4(uVar2,uVar3,4,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA0EF58
	public void onPeerInvitedToRoom(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onPeerInvitedToRoom @ 0xA0EF58
		// // public void onPeerInvitedToRoom(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void FUN_00a0ef58(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   if ((unaff_x20 != (long *)0x0) && (*unaff_x20 != *(long *)PTR_DAT_01434a18)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40));
		//                     /* try { // try from 00a0ef84 to 00a0ef87 has its CatchHandler @ 00a0f0ec */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a0ef88 to 00a0ef93 has its CatchHandler @ 00a0f0e8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((unaff_x19 != (long *)0x0) && (*unaff_x19 != *(long *)PTR_DAT_01434a18)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40));
		//                     /* try { // try from 00a0efc4 to 00a0efc7 has its CatchHandler @ 00a0f0d4 */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a0efc8 to 00a0efd3 has its CatchHandler @ 00a0f0d0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_008b1e24();
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_008b1e24();
		//   iVar1 = FUN_00bd39d4(uVar2,uVar3,5,0);
		//   if (iVar1 == 0) {
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_008b1bb8();
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_008b1bb8();
		//     iVar1 = FUN_00bd39d4(uVar2,uVar3,5,0);
		//     if (iVar1 == 0) {
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_008b1f44();
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_008b1f44();
		//       FUN_00bd39d4(uVar2,uVar3,4,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA0F214
	public void onPeerDeclined(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onPeerDeclined @ 0xA0F214
		// // public void onPeerDeclined(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void thunk_FUN_004e15fc(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//                     /* catch(type#1 @ 00000000) { ... } // from try @ 00a0f204 with catch @ 00a0f214
		//                         */
		//   FUN_004e15fc();
		// }
	}

	// RVA: 0xA0F218
	public void onPeerJoined(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onPeerJoined @ 0xA0F218
		// // public void onPeerJoined(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void FUN_00a0f218(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 local_18;
		//
		//   if ((DAT_014f0ed0 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145f488);
		//     DAT_014f0ed0 = 1;
		//   }
		//   FUN_005365fc(&local_18,*(undefined8 *)PTR_DAT_0144fed8);
		//                     /* try { // try from 00a0f260 to 00a0f26f has its CatchHandler @ 00a0f288 */
		//   uVar1 = FUN_0051fe1c(local_18);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA0F21C
	public void onPeerLeft(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onPeerLeft @ 0xA0F21C
		// // public void onPeerLeft(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void FUN_00a0f21c(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   if ((DAT_014f0ed0 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145f488);
		//     DAT_014f0ed0 = 1;
		//   }
		//   FUN_005365fc(&stack0x00000008,*(undefined8 *)PTR_DAT_0144fed8);
		//                     /* try { // try from 00a0f260 to 00a0f26f has its CatchHandler @ 00a0f288 */
		//   uVar1 = FUN_0051fe1c(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA0EF5C
	private void handleParticipantStatusChanged(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$handleParticipantStatusChanged @ 0xA0EF5C
		// // private void handleParticipantStatusChanged(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void FUN_00a0ef5c(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   undefined8 in_stack_00000008;
		//
		//   if ((unaff_x20 != (long *)0x0) && (*unaff_x20 != **(long **)(unaff_x21 + 0xa18))) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40));
		//                     /* try { // try from 00a0ef84 to 00a0ef87 has its CatchHandler @ 00a0f0ec */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a0ef88 to 00a0ef93 has its CatchHandler @ 00a0f0e8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((unaff_x19 != (long *)0x0) && (*unaff_x19 != **(long **)(unaff_x21 + 0xa18))) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x19 + 0x40));
		//                     /* try { // try from 00a0efc4 to 00a0efc7 has its CatchHandler @ 00a0f0d4 */
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a0efc8 to 00a0efd3 has its CatchHandler @ 00a0f0d0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_008b1e24();
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_008b1e24();
		//   iVar1 = FUN_00bd39d4(uVar2,uVar3,5,0);
		//   if (iVar1 == 0) {
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_008b1bb8();
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_008b1bb8();
		//     iVar1 = FUN_00bd39d4(uVar2,uVar3,5,0);
		//     if (iVar1 == 0) {
		//       if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_008b1f44();
		//       if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_008b1f44();
		//       FUN_00bd39d4(uVar2,uVar3,4,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA0F228
	public void onConnectedToRoom(AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onConnectedToRoom @ 0xA0F228
		// // public void onConnectedToRoom(AndroidJavaObject room) { }
		//
		// void FUN_00a0f228(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   if ((*(byte *)(unaff_x19 + 0xed0) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145f488);
		//     *(undefined1 *)(unaff_x19 + 0xed0) = 1;
		//   }
		//   FUN_005365fc(&stack0x00000008,*(undefined8 *)PTR_DAT_0144fed8);
		//                     /* try { // try from 00a0f260 to 00a0f26f has its CatchHandler @ 00a0f288 */
		//   uVar1 = FUN_0051fe1c(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA0F860
	public void onDisconnectedFromRoom(AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onDisconnectedFromRoom @ 0xA0F860
		// // public void onDisconnectedFromRoom(AndroidJavaObject room) { }
		//
		// void FUN_00a0f860(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA0F8F4
	public void onPeersConnected(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onPeersConnected @ 0xA0F8F4
		// // public void onPeersConnected(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void FUN_00a0f8f4(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0xA0F9EC
	public void onPeersDisconnected(AndroidJavaObject room, AndroidJavaObject participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onPeersDisconnected @ 0xA0F9EC
		// // public void onPeersDisconnected(AndroidJavaObject room, AndroidJavaObject participantIds) { }
		//
		// void FUN_00a0f9ec(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA0F2A0
	private void handleConnectedSetChanged(AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$handleConnectedSetChanged @ 0xA0F2A0
		// // private void handleConnectedSetChanged(AndroidJavaObject room) { }
		//
		// void FUN_00a0f2a0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 local_18;
		//
		//   if ((DAT_014f0ed1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01431e48);
		//     DAT_014f0ed1 = 1;
		//   }
		//   FUN_005365fc(&local_18,*(undefined8 *)PTR_DAT_01442310);
		//                     /* try { // try from 00a0f2e8 to 00a0f2f7 has its CatchHandler @ 00a0f30c */
		//   uVar1 = FUN_0051fe1c(local_18);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA0FAEC
	public void onP2PConnected(string participantId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onP2PConnected @ 0xA0FAEC
		// // public void onP2PConnected(string participantId) { }
		//
		// undefined8 FUN_00a0faec(void)
		//
		// {
		//   FUN_005fd748();
		//   return 0;
		// }
	}

	// RVA: 0xA0FAF0
	public void onP2PDisconnected(string participantId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomStatusUpdateCallbackProxy$$onP2PDisconnected @ 0xA0FAF0
		// // public void onP2PDisconnected(string participantId) { }
		//
		// undefined8 FUN_00a0faf0(void)
		//
		// {
		//   return 0;
		// }
	}
}
