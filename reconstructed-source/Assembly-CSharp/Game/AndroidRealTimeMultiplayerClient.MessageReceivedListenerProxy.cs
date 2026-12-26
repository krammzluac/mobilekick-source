// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4061 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.MessageReceivedListenerProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidRealTimeMultiplayerClient.MessageReceivedListenerProxy : AndroidJavaProxy
{
	// Fields
	private AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener mListener; // 0x20

	// Methods

	// RVA: 0xA0C4C8
	public void .ctor(AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.MessageReceivedListenerProxy$$.ctor @ 0xA0C4C8
		// // public void .ctor(AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listener) { }
		//
		// void FUN_00a0c4c8(void)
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
		//   undefined **in_x9;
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
		//     lVar15 = *unaff_x27;
		//     bVar3 = *(byte *)(*(long *)in_x9[0xb1] + 0x120);
		//     if ((*(byte *)(lVar15 + 0x120) < bVar3) ||
		//        (*(long *)(*(long *)(lVar15 + 200) + (ulong)bVar3 * 8 + -8) != *(long *)in_x9[0xb1])) {
		//       FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar15 + 0x40));
		//                     /* try { // try from 00a0c508 to 00a0c50b has its CatchHandler @ 00a0c9b0 */
		//       uVar11 = FUN_0051f818(in_stack_00000048);
		//                     /* try { // try from 00a0c50c to 00a0c517 has its CatchHandler @ 00a0c9ac */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     do {
		//       uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//       FUN_00c4d2a0(uVar11,*unaff_x24,0);
		//       if (unaff_x27 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00c4fc10(unaff_x27,uVar11,0);
		//       uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//       FUN_00be859c(uVar11,*unaff_x24,0);
		//       if (unaff_x27 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar14 = unaff_w23 + 2;
		//       FUN_00c4fd04(unaff_x27,uVar11,0);
		//       uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,
		//                             *(undefined4 *)(in_stack_00000018 + 0x18));
		//       if (unaff_x27 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar8 = (**(code **)(*unaff_x27 + 0x2a8))
		//                         (unaff_x27,in_stack_00000018,0,unaff_w26,uVar11,0,
		//                          *(undefined8 *)(*unaff_x27 + 0x2b0));
		//       if (iVar8 == 0) {
		//         for (; unaff_w25 <= iVar14; unaff_w25 = unaff_w25 + 1) {
		//           lVar15 = (long)iStack000000000000003c;
		//           iStack000000000000003c = iStack000000000000003c + 1;
		//           *(undefined2 *)(in_stack_00000030 + lVar15 * 2) =
		//                *(undefined2 *)(unaff_x21 + (long)unaff_w25 * 2);
		//         }
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_00d504f4(in_stack_00000030,unaff_x22,(long)&stack0x00000038 + 4,uVar11,iVar8,
		//                      in_stack_00000018,unaff_w26,iStack0000000000000020 == 0x20);
		//       }
		// LAB_00a0c930:
		//       while( true ) {
		//         unaff_w25 = iVar14 + 1;
		//         if (unaff_w20 <= unaff_w25) {
		//           uVar12 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar12 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//           return;
		//         }
		//         cStack0000000000000038 = '\0';
		//         puVar1 = (ushort *)(unaff_x21 + (long)unaff_w25 * 2);
		//         uVar7 = *puVar1;
		//         if (uVar7 == 0x25) break;
		//         if (uVar7 < 0x80) goto LAB_00a0c918;
		//         if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = (uint)uVar7;
		//         uVar12 = FUN_00a4a974(uVar7,0);
		//         if (((uVar12 & 1) == 0) || (iVar14 = iVar14 + 2, unaff_w20 <= iVar14)) {
		//           uVar16 = (uint)uVar7;
		//           if (((uVar9 - 0xa0 >> 5 & 0x7ff) < 0x6bb) || ((uVar9 + 0x700 & 0xffff) < 0x4d0))
		//           goto LAB_00a0c8e8;
		//           if ((iStack0000000000000020 == 0x20) && (0x1ff < (uVar16 + 0x210 & 0xffff))) {
		//             if ((uVar16 + 0x2000 >> 8 & 0xff) < 0x19) goto LAB_00a0c8e8;
		//           }
		//           else if ((uVar16 + 0x210 & 0xffff) < 0x200) goto LAB_00a0c8e8;
		// LAB_00a0c884:
		//           if (iStack0000000000000024 < 0xc) {
		//             if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             iVar14 = (int)*(undefined8 *)(unaff_x22 + 0x18);
		//             if (0x7fffffa5 < iVar14) {
		//               uVar11 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar11,0,*(undefined8 *)PTR_DAT_01431920);
		//             }
		//             unaff_x22 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar14 + 0x5a);
		//             lVar15 = unaff_x22;
		//             if (unaff_x22 != 0) {
		//               if (*(int *)(unaff_x22 + 0x18) == 0) {
		//                 lVar15 = 0;
		//               }
		//               else {
		//                 lVar15 = unaff_x22 + 0x20;
		//               }
		//             }
		//             iStack0000000000000024 = iStack0000000000000024 + 0x5a;
		//             FUN_009f2554(lVar15,in_stack_00000030,iStack000000000000003c << 1,0);
		//             uVar12 = FUN_00891298(&stack0x00000040,0);
		//             if ((uVar12 & 1) != 0) {
		//               FUN_008914d4(&stack0x00000040,0);
		//             }
		//             in_stack_00000040 = FUN_008914ac(unaff_x22,3,0);
		//             uVar11 = FUN_00891380(&stack0x00000040,0);
		//             in_stack_00000030 = FUN_0093f290(uVar11,0);
		//           }
		//           lVar15 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//           if ((lVar15 == 0) || (*(int *)(lVar15 + 0x18) == 0)) {
		//             lVar17 = 0;
		//           }
		//           else {
		//             lVar17 = lVar15 + 0x20;
		//           }
		//           plVar10 = (long *)FUN_00c4f1f8(0);
		//           uVar13 = 1;
		//           if (cStack0000000000000038 != '\0') {
		//             uVar13 = 2;
		//           }
		//           if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           uVar9 = (**(code **)(*plVar10 + 600))
		//                             (plVar10,puVar1,uVar13,lVar17,4,*(undefined8 *)(*plVar10 + 0x260));
		//           iStack0000000000000024 = uVar9 * -3 + iStack0000000000000024;
		//           iVar14 = unaff_w25;
		//           if (0 < (int)uVar9) {
		//             uVar12 = 0;
		//             do {
		//               if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(uint *)(lVar15 + 0x18) <= uVar12) {
		//                 uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               uVar4 = *(undefined1 *)(lVar15 + 0x20 + uVar12);
		//               if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_00d500c8(uVar4,unaff_x22,(long)&stack0x00000038 + 4,0);
		//               uVar12 = uVar12 + 1;
		//             } while (uVar9 != uVar12);
		//           }
		//         }
		//         else {
		//           uVar12 = FUN_00a0bac8(uVar9,*(undefined2 *)(unaff_x21 + (long)iVar14 * 2),&stack0x00000038
		//                                 ,iStack0000000000000020 == 0x20);
		//           if ((uVar12 & 1) == 0) goto LAB_00a0c884;
		//           iVar8 = iStack000000000000003c + 1;
		//           *(ushort *)(in_stack_00000030 + (long)iStack000000000000003c * 2) = *puVar1;
		//           iStack000000000000003c = iStack000000000000003c + 2;
		//           *(undefined2 *)(in_stack_00000030 + (long)iVar8 * 2) =
		//                *(undefined2 *)(unaff_x21 + (long)iVar14 * 2);
		//         }
		//       }
		//       iVar8 = iVar14 + 3;
		//       if (unaff_w20 <= iVar8) goto LAB_00a0c918;
		//       uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 2) * 2);
		//       uVar6 = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar9 = FUN_00d4cb88(uVar5,uVar6,0);
		//       if ((((uVar9 & 0xffff) == 0x25) || ((uVar9 & 0xffff) == 0xffff)) ||
		//          (uVar12 = FUN_00a0bfa0(uVar9,iStack0000000000000020), (uVar12 & 1) != 0)) {
		// LAB_00a0c750:
		//         *(ushort *)(in_stack_00000030 + (long)iStack000000000000003c * 2) = *puVar1;
		//         iVar2 = iStack000000000000003c + 2;
		//         *(undefined2 *)(in_stack_00000030 + (long)(iStack000000000000003c + 1) * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)(iVar14 + 2) * 2);
		//         iStack000000000000003c = iStack000000000000003c + 3;
		//         *(undefined2 *)(in_stack_00000030 + (long)iVar2 * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//         iVar14 = iVar8;
		//         goto LAB_00a0c930;
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar12 = FUN_00d5046c(uVar9,0);
		//       if ((uVar12 & 1) != 0) goto LAB_00a0c750;
		//       if ((uVar9 & 0xffff) < 0x80) {
		//         lVar15 = (long)iStack000000000000003c;
		//         iStack000000000000003c = iStack000000000000003c + 1;
		//         *(short *)(in_stack_00000030 + lVar15 * 2) = (short)uVar9;
		//         iVar14 = iVar8;
		//         goto LAB_00a0c930;
		//       }
		//       if ((in_stack_00000018 == 0) &&
		//          (in_stack_00000018 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - unaff_w25),
		//          in_stack_00000018 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (*(int *)(in_stack_00000018 + 0x18) == 0) {
		//         uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//       *(char *)(in_stack_00000018 + 0x20) = (char)uVar9;
		//       if (iVar14 + 4 < unaff_w20) {
		//         iVar14 = unaff_w25;
		//         uVar9 = 1;
		//         while ((unaff_w26 = uVar9, unaff_w23 = iVar14,
		//                *(short *)(unaff_x21 + (long)(iVar14 + 3) * 2) == 0x25 && (iVar14 + 5 < unaff_w20)))
		//         {
		//           uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 5) * 2);
		//           uVar6 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 4) * 2);
		//           if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar7 = FUN_00d4cb88(uVar6,uVar5,0);
		//           if ((uVar7 == 0xffff) || (uVar7 < 0x80)) break;
		//           unaff_w26 = uVar9 + 1;
		//           if (*(uint *)(in_stack_00000018 + 0x18) <= uVar9) {
		//             uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar11,0,0);
		//           }
		//           unaff_w23 = iVar14 + 3;
		//           iVar8 = iVar14 + 6;
		//           *(char *)(in_stack_00000018 + (int)uVar9 + 0x20) = (char)uVar7;
		//           iVar14 = unaff_w23;
		//           uVar9 = unaff_w26;
		//           if (unaff_w20 <= iVar8) break;
		//         }
		//       }
		//       else {
		//         unaff_w26 = 1;
		//         unaff_w23 = unaff_w25;
		//       }
		//       plVar10 = (long *)FUN_00c4f1f8(0);
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       unaff_x27 = (long *)(**(code **)(*plVar10 + 0x1a8))(plVar10,*(undefined8 *)(*plVar10 + 0x1b0))
		//       ;
		//       unaff_x24 = (undefined8 *)PTR_DAT_01449cd8;
		//     } while (unaff_x27 == (long *)0x0);
		//     in_x9 = &PTR_DAT_01430000;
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

	// RVA: 0xA0E308
	public void onRealTimeMessageReceived(bool isReliable, string senderId, byte[] data) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.MessageReceivedListenerProxy$$onRealTimeMessageReceived @ 0xA0E308
		// // public void onRealTimeMessageReceived(bool isReliable, string senderId, byte[] data) { }
		//
		// undefined8 FUN_00a0e308(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   ulong in_x9;
		//   ulong in_x10;
		//   long in_x11;
		//   int *piVar9;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a0e308:
		//   piVar9 = (int *)(in_x11 + 8);
		//   do {
		//     if (*(long *)(piVar9 + -2) == param_3) {
		//       lVar6 = param_1 + (ulong)(*piVar9 + param_4) * 0x10 + 0x128;
		//       goto LAB_00a0e1f8;
		//     }
		//     in_x10 = in_x10 + 1;
		//     piVar9 = piVar9 + 4;
		//   } while (in_x10 < in_x9);
		// LAB_00a0e328:
		//   lVar6 = FUN_004ebb78(unaff_x24);
		// LAB_00a0e1f8:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
		// LAB_00a0e1fc:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//   pcVar8 = (code *)*puVar3;
		//   do {
		//     uVar2 = (*pcVar8)(unaff_x24);
		// LAB_00a0e410:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar6 + 0x20);
		//       unaff_x23 = *(long *)(lVar6 + 0x28);
		//       pcVar8 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x23 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x23);
		//       }
		//       uVar4 = FUN_00536414(unaff_x23);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x23 + 0x4a) == '\x03') goto LAB_00a0e3f8;
		// LAB_00a0e33c:
		//       uVar2 = (*pcVar8)(unaff_x24);
		//     }
		//     if (*(char *)(unaff_x23 + 0x4a) != '\x03') {
		//       if (((*(short *)(unaff_x23 + 0x48) != -1) &&
		//           ((unaff_x24 == (long *)0x0 || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)))) &&
		//          (*(long *)(in_stack_00000008 + 0x18) != 0)) {
		//         if ((unaff_x24 == (long *)0x0) || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) {
		//           uVar4 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(unaff_x23);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto LAB_00a0e1d0;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0e1d0:
		//               uVar2 = (*(code *)*puVar3)();
		//               goto LAB_00a0e410;
		//             }
		//             pcVar8 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00a0e194;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78();
		// LAB_00a0e194:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           uVar2 = (*pcVar8)();
		//         }
		//         goto LAB_00a0e410;
		//       }
		// LAB_00a0e3f8:
		//       uVar2 = (*pcVar8)();
		//       goto LAB_00a0e410;
		//     }
		//     if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//        (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto LAB_00a0e33c;
		//     if (unaff_x24 == (long *)0x0) goto LAB_00a0e3f8;
		//     if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto LAB_00a0e410;
		//     uVar4 = FUN_00536400(unaff_x23);
		//     FUN_0053647c(unaff_x23);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) != 0) {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//         goto LAB_00a0e1fc;
		//       }
		//       param_1 = *unaff_x24;
		//       param_3 = *(long *)(unaff_x23 + 0x18);
		//       param_4 = (uint)*(ushort *)(unaff_x23 + 0x48);
		//       in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//       if (in_x9 == 0) goto LAB_00a0e328;
		//       in_x11 = *(long *)(param_1 + 0xb0);
		//       in_x10 = 0;
		//       goto code_r0x00a0e308;
		//     }
		//     uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//     if ((uVar5 & 1) != 0) {
		//       lVar6 = FUN_0053647c(unaff_x23);
		//       lVar7 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar6) {
		//             puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00a0e238;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// LAB_00a0e238:
		//       uVar2 = (*(code *)*puVar3)(unaff_x24);
		//       goto LAB_00a0e410;
		//     }
		//     pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		// }
	}
}
