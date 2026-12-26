// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4063 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener
{
	// Fields
	private readonly RealTimeMultiplayerListener mListener; // 0x10

	// Methods

	// RVA: 0xA0E478
	internal void .ctor(RealTimeMultiplayerListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$.ctor @ 0xA0E478
		// // internal void .ctor(RealTimeMultiplayerListener listener) { }
		//
		// undefined8 FUN_00a0e478(ulong param_1)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   if (((param_1 & 1) == 0) && (*(long *)(unaff_x22 + 0x18) != 0)) {
		//     if ((unaff_x24 != (long *)0x0) && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) {
		//       return 0;
		//     }
		//     uVar2 = FUN_00536400();
		//     FUN_0053647c();
		//     uVar3 = FUN_004e9ad8();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//       if ((uVar3 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c();
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00a0e6a0;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0e6a0:
		//         UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//       }
		//     }
		//     else {
		//       if ((uVar3 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00a0e668;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// LAB_00a0e668:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00a0e554. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE)();
		//   return uVar4;
		// }
	}

	// RVA: 0xA0E4E8
	public void OnRoomSetupProgress(float percent) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnRoomSetupProgress @ 0xA0E4E8
		// // public void OnRoomSetupProgress(float percent) { }
		//
		// void FUN_00a0e4e8(long param_1,undefined8 param_2,long param_3,int param_4)
		//
		// {
		//   undefined1 in_CY;
		//   long lVar1;
		//   undefined8 *puVar2;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//
		//   do {
		//     if ((bool)in_CY) {
		//       lVar1 = FUN_004ebb78();
		// LAB_00a0e668:
		//       puVar2 = (undefined8 *)FUN_00501104(*(undefined8 *)(lVar1 + 8));
		//                     /* WARNING: Could not recover jumptable at 0x00a0e554. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar2)();
		//       return;
		//     }
		//     if (*(long *)(in_x11 + 2) == param_3) {
		//       lVar1 = param_1 + (ulong)(uint)(in_x11[4] + param_4) * 0x10 + 0x128;
		//       goto LAB_00a0e668;
		//     }
		//     in_x10 = in_x10 + 1;
		//     in_CY = in_x9 <= in_x10;
		//     in_x11 = in_x11 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xA0AEB0
	public void OnRoomConnected(bool success) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnRoomConnected @ 0xA0AEB0
		// // public void OnRoomConnected(bool success) { }
		//
		// void FUN_00a0aeb0(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long lVar5;
		//   undefined2 *unaff_x27;
		//   undefined2 in_stack_00000008;
		//   undefined2 uStack000000000000000c;
		//   undefined2 in_stack_00000010;
		//   undefined2 uStack0000000000000014;
		//   undefined2 in_stack_00000018;
		//   undefined2 uStack000000000000001c;
		//   undefined2 in_stack_00000020;
		//   undefined2 uStack0000000000000024;
		//
		//   uVar2 = FUN_00b62104();
		//   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,8);
		//   puVar1 = PTR_DAT_01454528;
		//   uStack0000000000000014 = *unaff_x27;
		//   lVar4 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01454528,&stack0x00000014);
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)plVar3[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[4] = lVar4;
		//   in_stack_00000010 = unaff_x27[1];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000010);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[5] = lVar4;
		//   uStack000000000000000c = unaff_x27[2];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x0000000c);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 3) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[6] = lVar4;
		//   in_stack_00000008 = unaff_x27[3];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000008);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 4) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[7] = lVar4;
		//   uStack0000000000000024 = unaff_x27[4];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000024);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 5) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[8] = lVar4;
		//   in_stack_00000020 = unaff_x27[5];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000020);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 6) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[9] = lVar4;
		//   uStack000000000000001c = unaff_x27[6];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x0000001c);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 7) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[10] = lVar4;
		//   in_stack_00000018 = unaff_x27[7];
		//   lVar4 = FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000018);
		//   if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 8) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar3[0xb] = lVar4;
		//   FUN_00bdbff8(uVar2,*(undefined8 *)PTR_DAT_0144caf8,plVar3,0);
		//   return;
		// }
	}

	// RVA: 0xA0E5DC
	public void OnLeftRoom() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnLeftRoom @ 0xA0E5DC
		// // public void OnLeftRoom() { }
		//
		// void FUN_00a0e5dc(ulong param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long lVar3;
		//   ulong uVar4;
		//   int *piVar5;
		//   uint unaff_w22;
		//   long *unaff_x24;
		//
		//   if ((param_1 & 1) == 0) {
		//     UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x24 + (ulong)unaff_w22 * 0x10 + 0x128);
		//   }
		//   else {
		//     lVar1 = FUN_0053647c();
		//     lVar3 = *unaff_x24;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar5 + -2) == lVar1) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + unaff_w22) * 0x10 + 0x128);
		//           goto LAB_00a0e700;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar5 = piVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0e700:
		//     UNRECOVERED_JUMPTABLE = (code *)*puVar2;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00a0e45c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xA0E670
	public void OnPeersConnected(string[] participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnPeersConnected @ 0xA0E670
		// // public void OnPeersConnected(string[] participantIds) { }
		//
		// void FUN_00a0e670(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104();
		//                     /* WARNING: Could not recover jumptable at 0x00a0e554. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA0E75C
	public void OnPeersDisconnected(string[] participantIds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnPeersDisconnected @ 0xA0E75C
		// // public void OnPeersDisconnected(string[] participantIds) { }
		//
		// void FUN_00a0e75c(undefined4 *param_1)
		//
		// {
		//   long unaff_x24;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x24 + 0xec7) = 1;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,&stack0x0000002c);
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0xA0E354
	public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnRealTimeMessageReceived @ 0xA0E354
		// // public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data) { }
		//
		// undefined8 FUN_00a0e354(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   int *piVar9;
		//   long *unaff_x21;
		//   code *pcVar10;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// LAB_00a0e410:
		//   while( true ) {
		//     unaff_x28 = unaff_x28 + 1;
		//     if (unaff_x28 == unaff_x27) {
		//       return param_1;
		//     }
		//     lVar8 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//     plVar1 = *(long **)(lVar8 + 0x20);
		//     lVar3 = *(long *)(lVar8 + 0x28);
		//     pcVar10 = *(code **)(lVar8 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) != 0) break;
		//     if (*(char *)(lVar3 + 0x4a) == '\x03') goto LAB_00a0e3f8;
		// LAB_00a0e33c:
		//     param_1 = (*pcVar10)(plVar1);
		//   }
		//   if (*(char *)(lVar3 + 0x4a) == '\x03') {
		//     if ((*(short *)(lVar3 + 0x48) == -1) ||
		//        (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto LAB_00a0e33c;
		//     if (plVar1 != (long *)0x0) {
		//       if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//         uVar6 = FUN_00536400(lVar3);
		//         FUN_0053647c(lVar3);
		//         uVar7 = FUN_004e9ad8();
		//         if ((uVar6 & 1) == 0) {
		//           uVar2 = *(ushort *)(lVar3 + 0x48);
		//           if ((uVar7 & 1) != 0) {
		//             lVar3 = FUN_0053647c(lVar3);
		//             lVar8 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == lVar3) {
		//                   puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto LAB_00a0e238;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00a0e238:
		//             param_1 = (*(code *)*puVar5)(plVar1);
		//             goto LAB_00a0e410;
		//           }
		//           pcVar10 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//         }
		//         else {
		//           if ((uVar7 & 1) == 0) {
		//             uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar8 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                   lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 + 0x128;
		//                   goto LAB_00a0e1f8;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             lVar8 = FUN_004ebb78(plVar1);
		// LAB_00a0e1f8:
		//             uVar4 = *(undefined8 *)(lVar8 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//           pcVar10 = (code *)*puVar5;
		//         }
		//         param_1 = (*pcVar10)(plVar1);
		//       }
		//       goto LAB_00a0e410;
		//     }
		//   }
		//   else if (((*(short *)(lVar3 + 0x48) != -1) &&
		//            ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(in_stack_00000008 + 0x18) != 0)) {
		//     if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//       uVar6 = FUN_00536400(lVar3);
		//       FUN_0053647c(lVar3);
		//       uVar7 = FUN_004e9ad8();
		//       if ((uVar6 & 1) == 0) {
		//         uVar2 = *(ushort *)(lVar3 + 0x48);
		//         if ((uVar7 & 1) != 0) {
		//           lVar3 = FUN_0053647c(lVar3);
		//           lVar8 = *unaff_x21;
		//           if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar3) {
		//                 puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto LAB_00a0e1d0;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0e1d0:
		//           param_1 = (*(code *)*puVar5)();
		//           goto LAB_00a0e410;
		//         }
		//         pcVar10 = *(code **)(*unaff_x21 + (ulong)uVar2 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar7 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar8 = *unaff_x21;
		//           if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                 lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00a0e194;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//           }
		//           lVar8 = FUN_004ebb78();
		// LAB_00a0e194:
		//           uVar4 = *(undefined8 *)(lVar8 + 8);
		//         }
		//         puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//         pcVar10 = (code *)*puVar5;
		//       }
		//       param_1 = (*pcVar10)();
		//     }
		//     goto LAB_00a0e410;
		//   }
		// LAB_00a0e3f8:
		//   param_1 = (*pcVar10)();
		//   goto LAB_00a0e410;
		// }
	}

	// RVA: 0xA0E850
	public void OnParticipantLeft(Participant participant) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$OnParticipantLeft @ 0xA0E850
		// // public void OnParticipantLeft(Participant participant) { }
		//
		// uint FUN_00a0e850(long param_1)
		//
		// {
		//   byte bVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x22;
		//   long lVar4;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   lVar4 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00bd4a18();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= ((uint)uVar2 & 0xff)) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   bVar1 = *(byte *)(lVar4 + (uVar2 & 0xff) + 0x20);
		//   lVar4 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 8);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00bd4a18();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= ((uint)uVar2 & 0xff)) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   return ((uint)bVar1 << 0x18 | (uint)*(byte *)(lVar4 + (uVar2 & 0xff) + 0x20) << 0x10) ^ unaff_w19;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0xA0E93C
	private void <OnLeftRoom>b__4_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener$$<OnLeftRoom>b__4_0 @ 0xA0E93C
		// // private void <OnLeftRoom>b__4_0() { }
		//
		// void FUN_00a0e93c(void)
		//
		// {
		//   return;
		// }
	}
}
