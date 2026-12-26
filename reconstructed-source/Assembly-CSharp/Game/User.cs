// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3821 | Namespace: (global) | Type: User
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class User
{
	// Fields
	public static DataTeam team; // 0x0
	public static DataSquad squad; // 0x8
	public static List<Player> players; // 0x10

	// Methods

	// RVA: 0xA0922C
	public static void SetupTeam(DataTeam Team, DataSquad Squad) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] User$$SetupTeam @ 0xA0922C
		// // void User__SetupTeam (DataTeam_o* Team, DataSquad_o* Squad, const MethodInfo* method);
		//
		// void FUN_00a0922c(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   undefined1 auVar4 [16];
		//
		//   FUN_006fcf04(param_2,0,*param_1,0);
		//   puVar2 = *(undefined8 **)PTR_DAT_014497c0;
		//   FUN_0051e99c(param_2,0);
		//   auVar4 = FUN_00557724();
		//   lVar1 = auVar4._0_8_;
		//   uVar3 = *puVar2;
		//   *(long *)(lVar1 + 0x20) = auVar4._8_8_;
		//   *(undefined8 **)(lVar1 + 0x28) = puVar2;
		//   *(undefined8 *)(lVar1 + 0x10) = uVar3;
		//   return;
		// }
	}

	// RVA: 0xA0941C
	public static Player GetPlayer(int player_id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] User$$GetPlayer @ 0xA0941C
		// // Player_o* User__GetPlayer (int32_t player_id, const MethodInfo* method);
		//
		// void FUN_00a0941c(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   int *piVar8;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x22;
		//   ulong unaff_x23;
		//   code *pcVar9;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		//   do {
		//     lVar6 = *unaff_x22;
		//     if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//       uVar7 = 0;
		//       piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == param_1) {
		//           puVar2 = (undefined8 *)(lVar6 + (ulong)(uint)(*piVar8 + (int)unaff_x23) * 0x10 + 0x128);
		//           goto code_r0x00a09534;
		//         }
		//         uVar7 = uVar7 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar7 < *(ushort *)(lVar6 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(unaff_x22,param_1,unaff_x23 & 0xffffffff);
		// code_r0x00a09534:
		//     (*(code *)*puVar2)(unaff_x22);
		// code_r0x00a096e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return;
		//       }
		//       lVar5 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar5 + 0x20);
		//       lVar6 = *(long *)(lVar5 + 0x28);
		//       pcVar9 = *(code **)(lVar5 + 0x10);
		//       if (*(short *)(lVar6 + 0x48) == -1) {
		//         FUN_005011d8(lVar6);
		//       }
		//       uVar7 = FUN_00536414(lVar6);
		//       if ((uVar7 & 1) != 0) break;
		//       if (*(char *)(lVar6 + 0x4a) == '\x01') {
		// code_r0x00a096d4:
		//         (*pcVar9)();
		//       }
		//       else {
		// code_r0x00a09628:
		//         (*pcVar9)(unaff_x22);
		//       }
		//     }
		//     if (*(char *)(lVar6 + 0x4a) != '\x01') {
		//       if ((*(ushort *)(lVar6 + 0x48) == unaff_w27) ||
		//          (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00a096d4;
		//       if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//         uVar7 = FUN_00536400(lVar6);
		//         FUN_0053647c(lVar6);
		//         uVar4 = FUN_004e9ad8();
		//         if ((uVar7 & 1) == 0) {
		//           uVar1 = *(ushort *)(lVar6 + 0x48);
		//           if ((uVar4 & 1) == 0) {
		//             (**(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128))();
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(lVar6);
		//             lVar5 = *unaff_x19;
		//             if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//               uVar7 = 0;
		//               piVar8 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == lVar6) {
		//                   puVar2 = (undefined8 *)(lVar5 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto code_r0x00a094dc;
		//                 }
		//                 uVar7 = uVar7 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar7 < *(ushort *)(lVar5 + 0x11e));
		//             }
		//             puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a094dc:
		//             (*(code *)*puVar2)();
		//           }
		//         }
		//         else {
		//           if ((uVar4 & 1) == 0) {
		//             uVar3 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar5 = *unaff_x19;
		//             if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//               uVar7 = 0;
		//               piVar8 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)(lVar6 + 0x18)) {
		//                   lVar5 = lVar5 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128;
		//                   goto code_r0x00a094a8;
		//                 }
		//                 uVar7 = uVar7 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar7 < *(ushort *)(lVar5 + 0x11e));
		//             }
		//             lVar5 = FUN_004ebb78();
		// code_r0x00a094a8:
		//             uVar3 = *(undefined8 *)(lVar5 + 8);
		//           }
		//           puVar2 = (undefined8 *)FUN_00501104(uVar3,lVar6);
		//           (*(code *)*puVar2)();
		//         }
		//       }
		//       goto code_r0x00a096e0;
		//     }
		//     if (((*(ushort *)(lVar6 + 0x48) == unaff_w27) ||
		//         ((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(unaff_x20 + 0x18) == 0)) goto code_r0x00a09628;
		//     if (unaff_x22 == (long *)0x0) goto code_r0x00a096d4;
		//     if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto code_r0x00a096e0;
		//     uVar7 = FUN_00536400(lVar6);
		//     FUN_0053647c(lVar6);
		//     uVar4 = FUN_004e9ad8();
		//     if ((uVar7 & 1) != 0) {
		//       if ((uVar4 & 1) == 0) {
		//         uVar3 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar5 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//           uVar7 = 0;
		//           piVar8 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(lVar6 + 0x18)) {
		//               lVar5 = lVar5 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128;
		//               goto code_r0x00a094fc;
		//             }
		//             uVar7 = uVar7 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar7 < *(ushort *)(lVar5 + 0x11e));
		//         }
		//         lVar5 = FUN_004ebb78(unaff_x22);
		// code_r0x00a094fc:
		//         uVar3 = *(undefined8 *)(lVar5 + 8);
		//       }
		//       puVar2 = (undefined8 *)FUN_00501104(uVar3,lVar6);
		//       (*(code *)*puVar2)(unaff_x22);
		//       goto code_r0x00a096e0;
		//     }
		//     unaff_x23 = (ulong)*(ushort *)(lVar6 + 0x48);
		//     if ((uVar4 & 1) == 0) {
		//       (**(code **)(*unaff_x22 + unaff_x23 * 0x10 + 0x128))(unaff_x22);
		//       goto code_r0x00a096e0;
		//     }
		//     param_1 = FUN_0053647c(lVar6);
		//   } while( true );
		// }
	}

	// RVA: 0xA09500
	public static List<DataPlayerStats> GetPlayerStats() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] User$$GetPlayerStats @ 0xA09500
		// // System_Collections_Generic_List_DataPlayerStats__o* User__GetPlayerStats (const MethodInfo* method);
		//
		// void FUN_00a09500(undefined8 param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   code *pcVar9;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00a09500:
		//   do {
		//     puVar3 = (undefined8 *)FUN_00501104(param_1,unaff_x21);
		//     (*(code *)*puVar3)(unaff_x22);
		// code_r0x00a096e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar6 + 0x20);
		//       unaff_x21 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x21 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x21);
		//       }
		//       uVar4 = FUN_00536414(unaff_x21);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		// code_r0x00a096d4:
		//         (*pcVar9)();
		//       }
		//       else {
		// code_r0x00a09628:
		//         (*pcVar9)(unaff_x22);
		//       }
		//     }
		//     if (*(char *)(unaff_x21 + 0x4a) != '\x01') {
		//       if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//          (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00a096d4;
		//       if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//         uVar4 = FUN_00536400(unaff_x21);
		//         FUN_0053647c(unaff_x21);
		//         uVar5 = FUN_004e9ad8();
		//         if ((uVar4 & 1) == 0) {
		//           uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//           if ((uVar5 & 1) == 0) {
		//             (**(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128))();
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(unaff_x21);
		//             lVar7 = *unaff_x19;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == lVar6) {
		//                   puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto code_r0x00a094dc;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a094dc:
		//             (*(code *)*puVar3)();
		//           }
		//         }
		//         else {
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(undefined8 *)
		//                      (*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar6 = *unaff_x19;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                   lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                           0x128;
		//                   goto code_r0x00a094a8;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             lVar6 = FUN_004ebb78();
		// code_r0x00a094a8:
		//             uVar2 = *(undefined8 *)(lVar6 + 8);
		//           }
		//           puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//           (*(code *)*puVar3)();
		//         }
		//       }
		//       goto code_r0x00a096e0;
		//     }
		//     if (((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//         ((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(unaff_x20 + 0x18) == 0)) goto code_r0x00a09628;
		//     if (unaff_x22 == (long *)0x0) goto code_r0x00a096d4;
		//     if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto code_r0x00a096e0;
		//     uVar4 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//       if ((uVar5 & 1) == 0) {
		//         (**(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x22);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(unaff_x21);
		//         lVar7 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x00a09534;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar6,(ulong)uVar1);
		// code_r0x00a09534:
		//         (*(code *)*puVar3)(unaff_x22);
		//       }
		//       goto code_r0x00a096e0;
		//     }
		//     if ((uVar5 & 1) != 0) {
		//       lVar6 = *unaff_x22;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x00a094fc;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78(unaff_x22);
		// code_r0x00a094fc:
		//       param_1 = *(undefined8 *)(lVar6 + 8);
		//       goto code_r0x00a09500;
		//     }
		//     param_1 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//   } while( true );
		// }
	}

	// RVA: 0xA09684
	public static void LoadPlayerStats(List<DataPlayerStats> stats) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] User$$LoadPlayerStats @ 0xA09684
		// // void User__LoadPlayerStats (System_Collections_Generic_List_DataPlayerStats__o* stats, const MethodInfo* method);
		//
		// void FUN_00a09684(ulong param_1)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   int *piVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x22;
		//   code *pcVar10;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00a09684:
		//   if ((unaff_x22 & 1) == 0) {
		//     uVar2 = *(ushort *)(unaff_x21 + 0x48);
		//     if ((param_1 & 1) == 0) {
		//       (**(code **)(*unaff_x19 + (ulong)uVar2 * 0x10 + 0x128))();
		//     }
		//     else {
		//       lVar6 = FUN_0053647c(unaff_x21);
		//       lVar7 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar8 = 0;
		//         piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar6) {
		//             puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//             goto code_r0x00a094dc;
		//           }
		//           uVar8 = uVar8 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a094dc:
		//       (*(code *)*puVar4)();
		//     }
		//   }
		//   else {
		//     if ((param_1 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar8 = 0;
		//         piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//             lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x00a094a8;
		//           }
		//           uVar8 = uVar8 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar8 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78();
		// code_r0x00a094a8:
		//       uVar3 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x21);
		//     (*(code *)*puVar4)();
		//   }
		// code_r0x00a096e0:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar6 + 0x20);
		//       unaff_x21 = *(long *)(lVar6 + 0x28);
		//       pcVar10 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x21 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x21);
		//       }
		//       uVar8 = FUN_00536414(unaff_x21);
		//       if ((uVar8 & 1) != 0) break;
		//       if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		// code_r0x00a096d4:
		//         (*pcVar10)();
		//       }
		//       else {
		// code_r0x00a09628:
		//         (*pcVar10)(plVar1);
		//       }
		//     }
		//     if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		//       if (((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//           ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//          (*(long *)(unaff_x20 + 0x18) == 0)) goto code_r0x00a09628;
		//       if (plVar1 == (long *)0x0) goto code_r0x00a096d4;
		//       if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//         uVar8 = FUN_00536400(unaff_x21);
		//         FUN_0053647c(unaff_x21);
		//         uVar5 = FUN_004e9ad8();
		//         if ((uVar8 & 1) == 0) {
		//           uVar2 = *(ushort *)(unaff_x21 + 0x48);
		//           if ((uVar5 & 1) == 0) {
		//             (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(unaff_x21);
		//             lVar7 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar8 = 0;
		//               piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == lVar6) {
		//                   puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a09534;
		//                 }
		//                 uVar8 = uVar8 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar4 = (undefined8 *)FUN_004ebb78(plVar1,lVar6,(ulong)uVar2);
		// code_r0x00a09534:
		//             (*(code *)*puVar4)(plVar1);
		//           }
		//         }
		//         else {
		//           if ((uVar5 & 1) == 0) {
		//             uVar3 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar6 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar8 = 0;
		//               piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                   lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                           0x128;
		//                   goto code_r0x00a094fc;
		//                 }
		//                 uVar8 = uVar8 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar8 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             lVar6 = FUN_004ebb78(plVar1);
		// code_r0x00a094fc:
		//             uVar3 = *(undefined8 *)(lVar6 + 8);
		//           }
		//           puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x21);
		//           (*(code *)*puVar4)(plVar1);
		//         }
		//       }
		//       goto code_r0x00a096e0;
		//     }
		//     if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//        (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00a096d4;
		//     if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) break;
		//   } while( true );
		//   uVar8 = FUN_00536400(unaff_x21);
		//   unaff_x22 = uVar8 & 0xffffffff;
		//   FUN_0053647c(unaff_x21);
		//   param_1 = FUN_004e9ad8();
		//   goto code_r0x00a09684;
		// }
	}

	// RVA: 0xA097B0
	public static List<Player> GetAcePlayers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] User$$GetAcePlayers @ 0xA097B0
		// // System_Collections_Generic_List_Player__o* User__GetAcePlayers (const MethodInfo* method);
		//
		// void FUN_00a097b0(long param_1,undefined8 param_2,long param_3,int param_4)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//
		//   do {
		//     if (*(long *)(in_x11 + -2) == param_3) {
		//       lVar1 = param_1 + (ulong)(uint)(*in_x11 + param_4) * 0x10 + 0x128;
		//       goto code_r0x00a09910;
		//     }
		//     in_x10 = in_x10 + 1;
		//     in_x11 = in_x11 + 4;
		//   } while (in_x10 < in_x9);
		//   lVar1 = FUN_004ebb78();
		// code_r0x00a09910:
		//   puVar2 = (undefined8 *)FUN_00501104(*(undefined8 *)(lVar1 + 8));
		//                     /* WARNING: Could not recover jumptable at 0x00a097fc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar2)();
		//   return;
		// }
	}

	// RVA: 0xA098FC
	public static void ChangeSquadPlayers(Player oldP, Player newP) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] User$$ChangeSquadPlayers @ 0xA098FC
		// // void User__ChangeSquadPlayers (Player_o* oldP, Player_o* newP, const MethodInfo* method);
		//
		// void FUN_00a098fc(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00a09738. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
