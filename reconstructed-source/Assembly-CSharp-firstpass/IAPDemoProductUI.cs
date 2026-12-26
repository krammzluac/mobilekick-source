// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4239 | Namespace: (global) | Type: IAPDemoProductUI
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class IAPDemoProductUI : MonoBehaviour
{
	// Fields
	public Button purchaseButton; // 0x18
	public Button receiptButton; // 0x20
	public Text titleText; // 0x28
	public Text descriptionText; // 0x30
	public Text priceText; // 0x38
	public Text statusText; // 0x40
	private string m_ProductID; // 0x48
	private Action<string> m_PurchaseCallback; // 0x50
	private string m_Receipt; // 0x58

	// Methods

	// RVA: 0xDD9E2C
	public void SetProduct(Product p, Action<string> purchaseCallback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] IAPDemoProductUI$$SetProduct @ 0xDD9E2C
		// // void IAPDemoProductUI__SetProduct (IAPDemoProductUI_o* __this, UnityEngine_Purchasing_Product_o* p, System_Action_string__o* purchaseCallback, const MethodInfo* method);
		//
		// undefined4 FUN_00dd9e2c(void)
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
		//   long unaff_x20;
		//   undefined4 unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar10;
		//
		//   do {
		//     lVar8 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//     plVar1 = *(long **)(lVar8 + 0x20);
		//     lVar3 = *(long *)(lVar8 + 0x28);
		//     pcVar10 = *(code **)(lVar8 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// code_r0x00dd9f04:
		//         unaff_w23 = (*pcVar10)();
		//         goto code_r0x00dd9f28;
		//       }
		// code_r0x00dd9f14:
		//       unaff_w23 = (*pcVar10)(plVar1);
		//     }
		//     else {
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00dd9f14;
		//       if (plVar1 == (long *)0x0) goto code_r0x00dd9f04;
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
		//                   goto code_r0x00dd9e18;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x00dd9e18:
		//             unaff_w23 = (*(code *)*puVar5)(plVar1);
		//             goto code_r0x00dd9f28;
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
		//                   goto code_r0x00dd9de0;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             lVar8 = FUN_004ebb78(plVar1);
		// code_r0x00dd9de0:
		//             uVar4 = *(undefined8 *)(lVar8 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//           pcVar10 = (code *)*puVar5;
		//         }
		//         unaff_w23 = (*pcVar10)(plVar1);
		//       }
		//     }
		// code_r0x00dd9f28:
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x26 == unaff_x25) {
		//       return unaff_w23;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xDDA1C8
	public void SetPendingTime(int secondsRemaining) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] IAPDemoProductUI$$SetPendingTime @ 0xDDA1C8
		// // void IAPDemoProductUI__SetPendingTime (IAPDemoProductUI_o* __this, int32_t secondsRemaining, const MethodInfo* method);
		//
		// undefined8 FUN_00dda1c8(void)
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
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   FUN_005011d8();
		//   uVar2 = FUN_00536414();
		//   if ((uVar2 & 1) == 0) {
		//     if (*(char *)(unaff_x21 + 0x4a) != '\x01') goto code_r0x00dda608;
		//   }
		//   else {
		//     if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		//       if ((*(short *)(unaff_x21 + 0x48) != -1) &&
		//          (((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) &&
		//           (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//         if (unaff_x22 == (long *)0x0) goto code_r0x00dda6f8;
		//         if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) {
		//           return 0;
		//         }
		//         uVar2 = FUN_00536400();
		//         FUN_0053647c();
		//         uVar3 = FUN_004e9ad8();
		//         if ((uVar2 & 1) == 0) {
		//           uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//           if ((uVar3 & 1) == 0) {
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             lVar6 = FUN_0053647c();
		//             lVar7 = *unaff_x22;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar2 = 0;
		//               piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == lVar6) {
		//                   puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto code_r0x00dda8a8;
		//                 }
		//                 uVar2 = uVar2 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00dda8a8:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//           }
		//         }
		//         else {
		//           if ((uVar3 & 1) == 0) {
		//             uVar4 = *(undefined8 *)
		//                      (*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar6 = *unaff_x22;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar2 = 0;
		//               piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                   lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                           0x128;
		//                   goto code_r0x00dda874;
		//                 }
		//                 uVar2 = uVar2 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             lVar6 = FUN_004ebb78();
		// code_r0x00dda874:
		//             uVar4 = *(undefined8 *)(lVar6 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         }
		//       }
		// code_r0x00dda608:
		//                     /* WARNING: Could not recover jumptable at 0x00dda624. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//       return uVar4;
		//     }
		//     if (((*(short *)(unaff_x21 + 0x48) != -1) &&
		//         ((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)))) &&
		//        (*(long *)(unaff_x20 + 0x18) != 0)) {
		//       if ((unaff_x22 != (long *)0x0) && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) {
		//         return 0;
		//       }
		//       uVar2 = FUN_00536400();
		//       FUN_0053647c();
		//       uVar3 = FUN_004e9ad8();
		//       if ((uVar2 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//         if ((uVar3 & 1) == 0) {
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128);
		//         }
		//         else {
		//           lVar6 = FUN_0053647c();
		//           lVar7 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar2 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == lVar6) {
		//                 puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                 goto code_r0x00dda858;
		//               }
		//               uVar2 = uVar2 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00dda858:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         }
		//       }
		//       else {
		//         if ((uVar3 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar2 = 0;
		//             piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto code_r0x00dda828;
		//               }
		//               uVar2 = uVar2 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78();
		// code_r0x00dda828:
		//           uVar4 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//   }
		// code_r0x00dda6f8:
		//                     /* WARNING: Could not recover jumptable at 0x00dda714. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//   return uVar4;
		// }
	}

	// RVA: 0xDDA368
	public void PurchaseButtonClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] IAPDemoProductUI$$PurchaseButtonClick @ 0xDDA368
		// // void IAPDemoProductUI__PurchaseButtonClick (IAPDemoProductUI_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00dda368(void)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   code *pcVar9;
		//   int *piVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00dda368:
		//   uVar3 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		// code_r0x00dda3fc:
		//   puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x21);
		//   pcVar9 = (code *)*puVar4;
		//   do {
		//     uVar2 = (*pcVar9)(unaff_x22);
		// code_r0x00dda5e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar7 + 0x20);
		//       unaff_x21 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x21 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x21);
		//       }
		//       uVar5 = FUN_00536414(unaff_x21);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(unaff_x21 + 0x4a) == '\x01') goto code_r0x00dda5d0;
		// code_r0x00dda524:
		//       uVar2 = (*pcVar9)(unaff_x22);
		//     }
		//     if (*(char *)(unaff_x21 + 0x4a) != '\x01') {
		//       if (((*(ushort *)(unaff_x21 + 0x48) != unaff_w27) &&
		//           ((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)))) &&
		//          (*(long *)(unaff_x20 + 0x18) != 0)) {
		//         if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//           uVar5 = FUN_00536400(unaff_x21);
		//           FUN_0053647c(unaff_x21);
		//           uVar6 = FUN_004e9ad8();
		//           if ((uVar5 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//             if ((uVar6 & 1) != 0) {
		//               lVar7 = FUN_0053647c(unaff_x21);
		//               lVar8 = *unaff_x19;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar7) {
		//                     puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00dda3d8;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar4 = (undefined8 *)FUN_004ebb78();
		// code_r0x00dda3d8:
		//               uVar2 = (*(code *)*puVar4)();
		//               goto code_r0x00dda5e0;
		//             }
		//             pcVar9 = *(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)
		//                        (*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar7 = *unaff_x19;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                     lVar7 = lVar7 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00dda3a4;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78();
		// code_r0x00dda3a4:
		//               uVar3 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x21);
		//             pcVar9 = (code *)*puVar4;
		//           }
		//           uVar2 = (*pcVar9)();
		//         }
		//         goto code_r0x00dda5e0;
		//       }
		// code_r0x00dda5d0:
		//       uVar2 = (*pcVar9)();
		//       goto code_r0x00dda5e0;
		//     }
		//     if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//        (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00dda524;
		//     if (unaff_x22 == (long *)0x0) goto code_r0x00dda5d0;
		//     if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto code_r0x00dda5e0;
		//     uVar5 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) goto code_r0x00dda368;
		//       lVar7 = *unaff_x22;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto code_r0x00dda510;
		//       uVar5 = 0;
		//       piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar7 = FUN_0053647c(unaff_x21);
		//       lVar8 = *unaff_x22;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar7) {
		//             puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00dda430;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar7,(ulong)uVar1);
		// code_r0x00dda430:
		//       uVar2 = (*(code *)*puVar4)(unaff_x22);
		//       goto code_r0x00dda5e0;
		//     }
		//     pcVar9 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		//   while( true ) {
		//     uVar5 = uVar5 + 1;
		//     piVar10 = piVar10 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar5) break;
		//     if (*(long *)(piVar10 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//       lVar7 = lVar7 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//       goto code_r0x00dda3f8;
		//     }
		//   }
		// code_r0x00dda510:
		//   lVar7 = FUN_004ebb78(unaff_x22);
		// code_r0x00dda3f8:
		//   uVar3 = *(undefined8 *)(lVar7 + 8);
		//   goto code_r0x00dda3fc;
		// }
	}

	// RVA: 0xDDA3F4
	public void ReceiptButtonClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] IAPDemoProductUI$$ReceiptButtonClick @ 0xDDA3F4
		// // void IAPDemoProductUI__ReceiptButtonClick (IAPDemoProductUI_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00dda3f4(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   code *pcVar9;
		//   int *piVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00dda3f4:
		//   param_1 = param_1 + 0x128;
		// code_r0x00dda3f8:
		//   uVar3 = *(undefined8 *)(param_1 + 8);
		// code_r0x00dda3fc:
		//   puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x21);
		//   pcVar9 = (code *)*puVar4;
		//   do {
		//     uVar2 = (*pcVar9)(unaff_x22);
		// code_r0x00dda5e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar7 + 0x20);
		//       unaff_x21 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x21 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x21);
		//       }
		//       uVar5 = FUN_00536414(unaff_x21);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(unaff_x21 + 0x4a) == '\x01') goto code_r0x00dda5d0;
		// code_r0x00dda524:
		//       uVar2 = (*pcVar9)(unaff_x22);
		//     }
		//     if (*(char *)(unaff_x21 + 0x4a) != '\x01') {
		//       if (((*(ushort *)(unaff_x21 + 0x48) != unaff_w27) &&
		//           ((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)))) &&
		//          (*(long *)(unaff_x20 + 0x18) != 0)) {
		//         if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//           uVar5 = FUN_00536400(unaff_x21);
		//           FUN_0053647c(unaff_x21);
		//           uVar6 = FUN_004e9ad8();
		//           if ((uVar5 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//             if ((uVar6 & 1) != 0) {
		//               lVar7 = FUN_0053647c(unaff_x21);
		//               lVar8 = *unaff_x19;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar7) {
		//                     puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00dda3d8;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar4 = (undefined8 *)FUN_004ebb78();
		// code_r0x00dda3d8:
		//               uVar2 = (*(code *)*puVar4)();
		//               goto code_r0x00dda5e0;
		//             }
		//             pcVar9 = *(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)
		//                        (*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar7 = *unaff_x19;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                     lVar7 = lVar7 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00dda3a4;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78();
		// code_r0x00dda3a4:
		//               uVar3 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x21);
		//             pcVar9 = (code *)*puVar4;
		//           }
		//           uVar2 = (*pcVar9)();
		//         }
		//         goto code_r0x00dda5e0;
		//       }
		// code_r0x00dda5d0:
		//       uVar2 = (*pcVar9)();
		//       goto code_r0x00dda5e0;
		//     }
		//     if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//        (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00dda524;
		//     if (unaff_x22 == (long *)0x0) goto code_r0x00dda5d0;
		//     if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto code_r0x00dda5e0;
		//     uVar5 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar3 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//         goto code_r0x00dda3fc;
		//       }
		//       param_1 = *unaff_x22;
		//       if ((ulong)*(ushort *)(param_1 + 0x11e) == 0) goto code_r0x00dda510;
		//       uVar5 = 0;
		//       piVar10 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar7 = FUN_0053647c(unaff_x21);
		//       lVar8 = *unaff_x22;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar7) {
		//             puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00dda430;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar7,(ulong)uVar1);
		// code_r0x00dda430:
		//       uVar2 = (*(code *)*puVar4)(unaff_x22);
		//       goto code_r0x00dda5e0;
		//     }
		//     pcVar9 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		//   while( true ) {
		//     uVar5 = uVar5 + 1;
		//     piVar10 = piVar10 + 4;
		//     if (*(ushort *)(param_1 + 0x11e) <= uVar5) break;
		//     if (*(long *)(piVar10 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//       param_1 = param_1 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10;
		//       goto code_r0x00dda3f4;
		//     }
		//   }
		// code_r0x00dda510:
		//   param_1 = FUN_004ebb78(unaff_x22);
		//   goto code_r0x00dda3f8;
		// }
	}

	// RVA: 0xDDA4A8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] IAPDemoProductUI$$.ctor @ 0xDDA4A8
		// // void IAPDemoProductUI___ctor (IAPDemoProductUI_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00dda4a8(void)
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
		//   int *piVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined4 unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00dda4a8:
		//   if ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0) {
		//     uVar4 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//       if ((uVar5 & 1) != 0) {
		//         lVar6 = FUN_0053647c(unaff_x21);
		//         lVar7 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x00dda430;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar6,(ulong)uVar1);
		// code_r0x00dda430:
		//         unaff_w23 = (*(code *)*puVar3)(unaff_x22);
		//         goto code_r0x00dda5e0;
		//       }
		//       pcVar8 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//               goto code_r0x00dda3f8;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(unaff_x22);
		// code_r0x00dda3f8:
		//         uVar2 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//       pcVar8 = (code *)*puVar3;
		//     }
		//     unaff_w23 = (*pcVar8)(unaff_x22);
		//   }
		// code_r0x00dda5e0:
		//   while( true ) {
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x26 == unaff_x25) {
		//       return unaff_w23;
		//     }
		//     lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//     unaff_x22 = *(long **)(lVar6 + 0x20);
		//     unaff_x21 = *(long *)(lVar6 + 0x28);
		//     pcVar8 = *(code **)(lVar6 + 0x10);
		//     if (*(short *)(unaff_x21 + 0x48) == -1) {
		//       FUN_005011d8(unaff_x21);
		//     }
		//     uVar4 = FUN_00536414(unaff_x21);
		//     if ((uVar4 & 1) != 0) break;
		//     if (*(char *)(unaff_x21 + 0x4a) == '\x01') goto code_r0x00dda5d0;
		// code_r0x00dda524:
		//     unaff_w23 = (*pcVar8)(unaff_x22);
		//   }
		//   if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		//     if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//        (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00dda524;
		//     if (unaff_x22 != (long *)0x0) goto code_r0x00dda4a8;
		//   }
		//   else if (((*(ushort *)(unaff_x21 + 0x48) != unaff_w27) &&
		//            ((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(unaff_x20 + 0x18) != 0)) {
		//     if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//       uVar4 = FUN_00536400(unaff_x21);
		//       FUN_0053647c(unaff_x21);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//         if ((uVar5 & 1) != 0) {
		//           lVar6 = FUN_0053647c(unaff_x21);
		//           lVar7 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar6) {
		//                 puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                 goto code_r0x00dda3d8;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x00dda3d8:
		//           unaff_w23 = (*(code *)*puVar3)();
		//           goto code_r0x00dda5e0;
		//         }
		//         pcVar8 = *(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto code_r0x00dda3a4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78();
		// code_r0x00dda3a4:
		//           uVar2 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//         pcVar8 = (code *)*puVar3;
		//       }
		//       unaff_w23 = (*pcVar8)();
		//     }
		//     goto code_r0x00dda5e0;
		//   }
		// code_r0x00dda5d0:
		//   unaff_w23 = (*pcVar8)();
		//   goto code_r0x00dda5e0;
		// }
	}
}
