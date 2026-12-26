// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4062 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy : AndroidJavaProxy
{
	// Fields
	private AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener mListener; // 0x20
	private AndroidRealTimeMultiplayerClient mParent; // 0x28

	// Methods

	// RVA: 0xA0C43C
	public void .ctor(AndroidRealTimeMultiplayerClient parent, AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy$$.ctor @ 0xA0C43C
		// // public void .ctor(AndroidRealTimeMultiplayerClient parent, AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener listener) { }
		//
		// void FUN_00a0c43c(void)
		//
		// {
		//   ushort *puVar1;
		//   int iVar2;
		//   byte bVar3;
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
		//   int in_w8;
		//   int iVar14;
		//   long lVar15;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   ulong unaff_x23;
		//   uint uVar16;
		//   ulong unaff_x24;
		//   int unaff_w25;
		//   long unaff_x26;
		//   long unaff_x27;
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
		//     if (in_w8 == 0) {
		//       FUN_005013d0();
		//     }
		//     do {
		//       FUN_00d500c8(unaff_w19,unaff_x22,(long)&stack0x00000038 + 4,0);
		//       unaff_x23 = unaff_x23 + 1;
		//       iVar14 = unaff_w25;
		//       if (unaff_x24 == unaff_x23) {
		// LAB_00a0c930:
		//         do {
		//           unaff_w25 = iVar14 + 1;
		//           if (unaff_w20 <= unaff_w25) {
		//             uVar12 = FUN_00891298(&stack0x00000040,0);
		//             if ((uVar12 & 1) != 0) {
		//               FUN_008914d4(&stack0x00000040,0);
		//             }
		//             thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//             return;
		//           }
		//           cStack0000000000000038 = '\0';
		//           puVar1 = (ushort *)(unaff_x21 + (long)unaff_w25 * 2);
		//           uVar7 = *puVar1;
		//           if (uVar7 == 0x25) {
		//             iVar8 = iVar14 + 3;
		//             if (iVar8 < unaff_w20) {
		//               uVar4 = *(undefined2 *)(unaff_x21 + (long)(iVar14 + 2) * 2);
		//               uVar5 = *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//               if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar9 = FUN_00d4cb88(uVar4,uVar5,0);
		//               if ((((uVar9 & 0xffff) != 0x25) && ((uVar9 & 0xffff) != 0xffff)) &&
		//                  (uVar12 = FUN_00a0bfa0(uVar9,iStack0000000000000020), (uVar12 & 1) == 0)) {
		//                 if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar12 = FUN_00d5046c(uVar9,0);
		//                 if ((uVar12 & 1) == 0) {
		//                   if ((uVar9 & 0xffff) < 0x80) {
		//                     lVar15 = (long)iStack000000000000003c;
		//                     iStack000000000000003c = iStack000000000000003c + 1;
		//                     *(short *)(in_stack_00000030 + lVar15 * 2) = (short)uVar9;
		//                     iVar14 = iVar8;
		//                   }
		//                   else {
		//                     if ((in_stack_00000018 == 0) &&
		//                        (in_stack_00000018 =
		//                              FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - unaff_w25),
		//                        in_stack_00000018 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c();
		//                     }
		//                     if (*(int *)(in_stack_00000018 + 0x18) == 0) {
		//                       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051e99c(uVar10,0,0);
		//                     }
		//                     *(char *)(in_stack_00000018 + 0x20) = (char)uVar9;
		//                     if (iVar14 + 4 < unaff_w20) {
		//                       iVar8 = unaff_w25;
		//                       uVar16 = 1;
		//                       while ((uVar9 = uVar16, iVar14 = iVar8,
		//                              *(short *)(unaff_x21 + (long)(iVar8 + 3) * 2) == 0x25 &&
		//                              (iVar8 + 5 < unaff_w20))) {
		//                         uVar4 = *(undefined2 *)(unaff_x21 + (long)(iVar8 + 5) * 2);
		//                         uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar8 + 4) * 2);
		//                         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar7 = FUN_00d4cb88(uVar5,uVar4,0);
		//                         if ((uVar7 == 0xffff) || (uVar7 < 0x80)) break;
		//                         uVar9 = uVar16 + 1;
		//                         if (*(uint *)(in_stack_00000018 + 0x18) <= uVar16) {
		//                           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar10,0,0);
		//                         }
		//                         iVar14 = iVar8 + 3;
		//                         iVar2 = iVar8 + 6;
		//                         *(char *)(in_stack_00000018 + (int)uVar16 + 0x20) = (char)uVar7;
		//                         iVar8 = iVar14;
		//                         uVar16 = uVar9;
		//                         if (unaff_w20 <= iVar2) break;
		//                       }
		//                     }
		//                     else {
		//                       uVar9 = 1;
		//                       iVar14 = unaff_w25;
		//                     }
		//                     plVar11 = (long *)FUN_00c4f1f8(0);
		//                     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c();
		//                     }
		//                     plVar11 = (long *)(**(code **)(*plVar11 + 0x1a8))
		//                                                 (plVar11,*(undefined8 *)(*plVar11 + 0x1b0));
		//                     puVar6 = PTR_DAT_01449cd8;
		//                     if (plVar11 != (long *)0x0) {
		//                       lVar15 = *plVar11;
		//                       bVar3 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//                       if ((*(byte *)(lVar15 + 0x120) < bVar3) ||
		//                          (*(long *)(*(long *)(lVar15 + 200) + (ulong)bVar3 * 8 + -8) !=
		//                           *(long *)PTR_DAT_01430588)) {
		//                         FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar15 + 0x40));
		//                     /* try { // try from 00a0c508 to 00a0c50b has its CatchHandler @ 00a0c9b0 */
		//                         uVar10 = FUN_0051f818(in_stack_00000048);
		//                     /* try { // try from 00a0c50c to 00a0c517 has its CatchHandler @ 00a0c9ac */
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar10,0,0);
		//                       }
		//                     }
		//                     uVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//                     FUN_00c4d2a0(uVar10,*(undefined8 *)puVar6,0);
		//                     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     FUN_00c4fc10(plVar11,uVar10,0);
		//                     uVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//                     FUN_00be859c(uVar10,*(undefined8 *)puVar6,0);
		//                     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     iVar14 = iVar14 + 2;
		//                     FUN_00c4fd04(plVar11,uVar10,0);
		//                     uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,
		//                                           *(undefined4 *)(in_stack_00000018 + 0x18));
		//                     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                       FUN_0051ea2c(0);
		//                     }
		//                     iVar8 = (**(code **)(*plVar11 + 0x2a8))
		//                                       (plVar11,in_stack_00000018,0,uVar9,uVar10,0,
		//                                        *(undefined8 *)(*plVar11 + 0x2b0));
		//                     if (iVar8 == 0) {
		//                       for (; unaff_w25 <= iVar14; unaff_w25 = unaff_w25 + 1) {
		//                         lVar15 = (long)iStack000000000000003c;
		//                         iStack000000000000003c = iStack000000000000003c + 1;
		//                         *(undefined2 *)(in_stack_00000030 + lVar15 * 2) =
		//                              *(undefined2 *)(unaff_x21 + (long)unaff_w25 * 2);
		//                       }
		//                     }
		//                     else {
		//                       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_00d504f4(in_stack_00000030,unaff_x22,(long)&stack0x00000038 + 4,uVar10,
		//                                    iVar8,in_stack_00000018,uVar9,iStack0000000000000020 == 0x20);
		//                     }
		//                   }
		//                   goto LAB_00a0c930;
		//                 }
		//               }
		//               *(ushort *)(in_stack_00000030 + (long)iStack000000000000003c * 2) = *puVar1;
		//               iVar2 = iStack000000000000003c + 2;
		//               *(undefined2 *)(in_stack_00000030 + (long)(iStack000000000000003c + 1) * 2) =
		//                    *(undefined2 *)(unaff_x21 + (long)(iVar14 + 2) * 2);
		//               iStack000000000000003c = iStack000000000000003c + 3;
		//               *(undefined2 *)(in_stack_00000030 + (long)iVar2 * 2) =
		//                    *(undefined2 *)(unaff_x21 + (long)iVar8 * 2);
		//               iVar14 = iVar8;
		//             }
		//             else {
		// LAB_00a0c918:
		//               lVar15 = (long)iStack000000000000003c;
		//               iStack000000000000003c = iStack000000000000003c + 1;
		//               *(ushort *)(in_stack_00000030 + lVar15 * 2) = *puVar1;
		//               iVar14 = unaff_w25;
		//             }
		//             goto LAB_00a0c930;
		//           }
		//           if (uVar7 < 0x80) goto LAB_00a0c918;
		//           if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar9 = (uint)uVar7;
		//           uVar12 = FUN_00a4a974(uVar7,0);
		//           if (((uVar12 & 1) != 0) && (iVar14 = iVar14 + 2, iVar14 < unaff_w20)) {
		//             uVar12 = FUN_00a0bac8(uVar9,*(undefined2 *)(unaff_x21 + (long)iVar14 * 2),
		//                                   &stack0x00000038,iStack0000000000000020 == 0x20);
		//             if ((uVar12 & 1) == 0) goto LAB_00a0c884;
		//             iVar8 = iStack000000000000003c + 1;
		//             *(ushort *)(in_stack_00000030 + (long)iStack000000000000003c * 2) = *puVar1;
		//             iStack000000000000003c = iStack000000000000003c + 2;
		//             *(undefined2 *)(in_stack_00000030 + (long)iVar8 * 2) =
		//                  *(undefined2 *)(unaff_x21 + (long)iVar14 * 2);
		//             goto LAB_00a0c930;
		//           }
		//           uVar16 = (uint)uVar7;
		//           if (((uVar9 - 0xa0 >> 5 & 0x7ff) < 0x6bb) || ((uVar9 + 0x700 & 0xffff) < 0x4d0)) {
		// LAB_00a0c8e8:
		//             if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar12 = FUN_00d4d8f0(uVar16,0);
		//             iVar14 = unaff_w25;
		//             if ((uVar12 & 1) == 0) goto LAB_00a0c918;
		//             goto LAB_00a0c930;
		//           }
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
		//               uVar10 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar10,0,*(undefined8 *)PTR_DAT_01431920);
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
		//             uVar10 = FUN_00891380(&stack0x00000040,0);
		//             in_stack_00000030 = FUN_0093f290(uVar10,0);
		//           }
		//           unaff_x27 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//           if ((unaff_x27 == 0) || (*(int *)(unaff_x27 + 0x18) == 0)) {
		//             lVar15 = 0;
		//           }
		//           else {
		//             lVar15 = unaff_x27 + 0x20;
		//           }
		//           plVar11 = (long *)FUN_00c4f1f8(0);
		//           uVar13 = 1;
		//           if (cStack0000000000000038 != '\0') {
		//             uVar13 = 2;
		//           }
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           uVar9 = (**(code **)(*plVar11 + 600))
		//                             (plVar11,puVar1,uVar13,lVar15,4,*(undefined8 *)(*plVar11 + 0x260));
		//           iStack0000000000000024 = uVar9 * -3 + iStack0000000000000024;
		//           iVar14 = unaff_w25;
		//         } while ((int)uVar9 < 1);
		//         unaff_x23 = 0;
		//         unaff_x24 = (ulong)uVar9;
		//         unaff_x26 = unaff_x27 + 0x20;
		//       }
		//       if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(unaff_x27 + 0x18) <= unaff_x23) {
		//         uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       unaff_w19 = (uint)*(byte *)(unaff_x26 + unaff_x23);
		//     } while ((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) == 0);
		//     in_w8 = *(int *)(*(long *)PTR_DAT_01421248 + 0xd8);
		//   } while( true );
		// }
	}

	// RVA: 0xA0FAF4
	public void onRoomCreated(int statusCode, AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy$$onRoomCreated @ 0xA0FAF4
		// // public void onRoomCreated(int statusCode, AndroidJavaObject room) { }
		//
		// undefined8 FUN_00a0faf4(void)
		//
		// {
		//   return 0;
		// }
	}

	// RVA: 0xA0FB9C
	public void onJoinedRoom(int statusCode, AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy$$onJoinedRoom @ 0xA0FB9C
		// // public void onJoinedRoom(int statusCode, AndroidJavaObject room) { }
		//
		// void FUN_00a0fb9c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA0FFCC
	public void onLeftRoom(int statusCode, string roomId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy$$onLeftRoom @ 0xA0FFCC
		// // public void onLeftRoom(int statusCode, string roomId) { }
		//
		// void FUN_00a0ffcc(undefined4 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x19 + 0xee2) = 1;
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01440a20);
		//   FUN_006f7784(uVar1,0);
		//   FUN_00a2b83c();
		//   return;
		// }
	}

	// RVA: 0xA10018
	public void onRoomConnected(int statusCode, AndroidJavaObject room) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.RoomUpdateCallbackProxy$$onRoomConnected @ 0xA10018
		// // public void onRoomConnected(int statusCode, AndroidJavaObject room) { }
		//
		// void FUN_00a10018(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined8 unaff_x20;
		//   undefined8 *unaff_x21;
		//
		//   puVar1 = PTR_DAT_0143a960;
		//   **(undefined8 **)(*(long *)PTR_DAT_0143a960 + 0xb8) = unaff_x20;
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145e200);
		//   FUN_00a4dcf4(uVar2,0);
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144eb08);
		//   FUN_00a4d7d8(uVar3,0);
		//   uVar4 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a508d4(uVar4,uVar2,uVar3,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = uVar4;
		//   FUN_00a100a4();
		//   return;
		// }
	}
}
