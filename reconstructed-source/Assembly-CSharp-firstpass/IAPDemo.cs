// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4238 | Namespace: (global) | Type: IAPDemo
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[AddComponentMenu]
public class IAPDemo : MonoBehaviour, IStoreListener
{
	// Fields
	private IStoreController m_Controller; // 0x18
	private IAppleExtensions m_AppleExtensions; // 0x20
	private ISamsungAppsExtensions m_SamsungExtensions; // 0x28
	private IMicrosoftExtensions m_MicrosoftExtensions; // 0x30
	private ITransactionHistoryExtensions m_TransactionHistoryExtensions; // 0x38
	private IGooglePlayStoreExtensions m_GooglePlayStoreExtensions; // 0x40
	private bool m_IsGooglePlayStoreSelected; // 0x48
	private bool m_IsSamsungAppsStoreSelected; // 0x49
	private bool m_PurchaseInProgress; // 0x4A
	private Dictionary<string, IAPDemoProductUI> m_ProductUIs; // 0x50
	public GameObject productUITemplate; // 0x58
	public RectTransform contentRect; // 0x60
	public Button restoreButton; // 0x68
	public Text versionText; // 0x70

	// Methods

	// RVA: 0xDD6D4C
	public void OnInitialized(IStoreController controller, IExtensionProvider extensions) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$OnInitialized @ 0xDD6D4C
		// // public void OnInitialized(IStoreController controller, IExtensionProvider extensions) { }
		//
		// undefined4 FUN_00dd6d4c(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined4 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *puVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   int *piVar10;
		//   long unaff_x20;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long lVar11;
		//   code *pcVar12;
		//
		//   if (unaff_x25 == 0) {
		//     uVar3 = 0;
		//   }
		//   else {
		//     uVar3 = 0;
		//     lVar11 = 0;
		//     do {
		//       lVar9 = *(long *)(unaff_x24 + lVar11 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar9 + 0x20);
		//       lVar4 = *(long *)(lVar9 + 0x28);
		//       pcVar12 = *(code **)(lVar9 + 0x10);
		//       if (*(short *)(lVar4 + 0x48) == -1) {
		//         FUN_005011d8(lVar4);
		//       }
		//       uVar7 = FUN_00536414(lVar4);
		//       if ((uVar7 & 1) == 0) {
		//         if (*(char *)(lVar4 + 0x4a) == '\x01') {
		// LAB_00dd6fe0:
		//           uVar3 = (*pcVar12)();
		//           goto LAB_00dd7004;
		//         }
		// LAB_00dd6ff0:
		//         uVar3 = (*pcVar12)(plVar1);
		//       }
		//       else {
		//         if ((*(short *)(lVar4 + 0x48) == -1) ||
		//            (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00dd6ff0;
		//         if (plVar1 == (long *)0x0) goto LAB_00dd6fe0;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar7 = FUN_00536400(lVar4);
		//           FUN_0053647c(lVar4);
		//           uVar8 = FUN_004e9ad8();
		//           if ((uVar7 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar4 + 0x48);
		//             if ((uVar8 & 1) != 0) {
		//               lVar4 = FUN_0053647c(lVar4);
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar7 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar4) {
		//                     puVar6 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto LAB_00dd6ef4;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               puVar6 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// LAB_00dd6ef4:
		//               uVar3 = (*(code *)*puVar6)(plVar1);
		//               goto LAB_00dd7004;
		//             }
		//             pcVar12 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar8 & 1) == 0) {
		//               uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar7 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar4 + 0x18)) {
		//                     lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00dd6ebc;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               lVar9 = FUN_004ebb78(plVar1);
		// LAB_00dd6ebc:
		//               uVar5 = *(undefined8 *)(lVar9 + 8);
		//             }
		//             puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//             pcVar12 = (code *)*puVar6;
		//           }
		//           uVar3 = (*pcVar12)(plVar1);
		//         }
		//       }
		// LAB_00dd7004:
		//       lVar11 = lVar11 + 1;
		//     } while (lVar11 != unaff_x25);
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0xDD80BC
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$ProcessPurchase @ 0xDD80BC
		// // public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) { }
		//
		// void FUN_00dd80bc(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *in_x12;
		//   long in_x13;
		//   int unaff_w23;
		//
		//   do {
		//     if (in_x13 == param_1) {
		//       puVar1 = (undefined8 *)(in_x9 + (ulong)(uint)(*in_x12 + unaff_w23) * 0x10 + 0x128);
		// LAB_00dd8158:
		//                     /* WARNING: Could not recover jumptable at 0x00dd8084. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar1)();
		//       return;
		//     }
		//     in_x11 = in_x11 + 1;
		//     if (in_x10 <= in_x11) {
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		//       goto LAB_00dd8158;
		//     }
		//     in_x13 = *(long *)(in_x12 + 2);
		//     in_x12 = in_x12 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xDD838C
	public void OnPurchaseFailed(Product item, PurchaseFailureReason r) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$OnPurchaseFailed @ 0xDD838C
		// // public void OnPurchaseFailed(Product item, PurchaseFailureReason r) { }
		//
		// undefined4 FUN_00dd838c(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined1 in_CY;
		//   undefined4 uVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *piVar8;
		//   int *in_x12;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   ulong unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   code *pcVar9;
		//
		// code_r0x00dd838c:
		//   if (!(bool)in_CY) goto LAB_00dd8374;
		// LAB_00dd8390:
		//   puVar3 = (undefined8 *)FUN_004ebb78(unaff_x20,param_1,unaff_x22 & 0xffffffff);
		// LAB_00dd8418:
		//   uVar2 = (*(code *)*puVar3)(unaff_x20,puVar3[1]);
		// LAB_00dd8528:
		//   do {
		//     while( true ) {
		//       unaff_x25 = unaff_x25 + 1;
		//       if (unaff_x25 == unaff_x24) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x23 + unaff_x25 * 8 + 0x20);
		//       unaff_x20 = *(long **)(lVar7 + 0x20);
		//       lVar1 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar1 + 0x48) == -1) {
		//         FUN_005011d8(lVar1);
		//       }
		//       uVar5 = FUN_00536414(lVar1);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar1 + 0x4a) != '\x01') goto LAB_00dd8514;
		// LAB_00dd8504:
		//       uVar2 = (*pcVar9)(lVar1);
		//     }
		//     if ((*(short *)(lVar1 + 0x48) != -1) &&
		//        (((unaff_x20 == (long *)0x0 || ((*(byte *)(*unaff_x20 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x19 + 0x18) != 0)))) {
		//       if (unaff_x20 == (long *)0x0) goto LAB_00dd8504;
		//       if ((*(byte *)(*unaff_x20 + 0x109) & 1) != 0) goto LAB_00dd8528;
		//       uVar5 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         unaff_x22 = (ulong)*(ushort *)(lVar1 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         lVar1 = *unaff_x20 + unaff_x22 * 0x10;
		//         pcVar9 = *(code **)(lVar1 + 0x128);
		//         puVar3 = *(undefined8 **)(lVar1 + 0x130);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x20 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x20;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar1 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00dd83e0;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x20);
		// LAB_00dd83e0:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar1);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar2 = (*pcVar9)(unaff_x20,puVar3);
		//       goto LAB_00dd8528;
		//     }
		// LAB_00dd8514:
		//     uVar2 = (*pcVar9)(unaff_x20,lVar1);
		//   } while( true );
		//   param_1 = FUN_0053647c(lVar1);
		//   in_x9 = *unaff_x20;
		//   in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//   if (in_x10 == 0) goto LAB_00dd8390;
		//   in_x11 = 0;
		//   in_x12 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		// LAB_00dd8374:
		//   if (*(long *)(in_x12 + -2) != param_1) {
		//     in_x11 = in_x11 + 1;
		//     in_CY = in_x10 <= in_x11;
		//     in_x12 = in_x12 + 4;
		//     goto code_r0x00dd838c;
		//   }
		//   puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*in_x12 + (int)unaff_x22) * 0x10 + 0x128);
		//   goto LAB_00dd8418;
		// }
	}

	// RVA: 0xDD8688
	public void OnInitializeFailed(InitializationFailureReason error) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$OnInitializeFailed @ 0xDD8688
		// // public void OnInitializeFailed(InitializationFailureReason error) { }
		//
		// void FUN_00dd8688(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00dd85b8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDD879C
	public void Awake() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$Awake @ 0xDD879C
		// // public void Awake() { }
		//
		// undefined4 FUN_00dd879c(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined4 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *puVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   int *piVar10;
		//   long unaff_x21;
		//   long unaff_x25;
		//   long lVar11;
		//   long lVar12;
		//   code *pcVar13;
		//
		//   lVar11 = *(long *)(unaff_x25 + 0x18);
		//   if (lVar11 == 0) {
		//     uVar3 = 0;
		//   }
		//   else {
		//     uVar3 = 0;
		//     lVar12 = 0;
		//     do {
		//       lVar9 = *(long *)(unaff_x25 + lVar12 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar9 + 0x20);
		//       lVar4 = *(long *)(lVar9 + 0x28);
		//       pcVar13 = *(code **)(lVar9 + 0x10);
		//       if (*(short *)(lVar4 + 0x48) == -1) {
		//         FUN_005011d8(lVar4);
		//       }
		//       uVar7 = FUN_00536414(lVar4);
		//       if ((uVar7 & 1) == 0) {
		//         if (*(char *)(lVar4 + 0x4a) == '\x01') {
		// LAB_00dd8a40:
		//           uVar3 = (*pcVar13)();
		//           goto LAB_00dd8a6c;
		//         }
		// LAB_00dd8a54:
		//         uVar3 = (*pcVar13)(plVar1);
		//       }
		//       else {
		//         if ((*(short *)(lVar4 + 0x48) == -1) ||
		//            (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x21 + 0x18) == 0)))) goto LAB_00dd8a54;
		//         if (plVar1 == (long *)0x0) goto LAB_00dd8a40;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar7 = FUN_00536400(lVar4);
		//           FUN_0053647c(lVar4);
		//           uVar8 = FUN_004e9ad8();
		//           if ((uVar7 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar4 + 0x48);
		//             if ((uVar8 & 1) != 0) {
		//               lVar4 = FUN_0053647c(lVar4);
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar7 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar4) {
		//                     puVar6 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto LAB_00dd8950;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               puVar6 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// LAB_00dd8950:
		//               uVar3 = (*(code *)*puVar6)(plVar1);
		//               goto LAB_00dd8a6c;
		//             }
		//             pcVar13 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar8 & 1) == 0) {
		//               uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar7 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar4 + 0x18)) {
		//                     lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00dd8914;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               lVar9 = FUN_004ebb78(plVar1);
		// LAB_00dd8914:
		//               uVar5 = *(undefined8 *)(lVar9 + 8);
		//             }
		//             puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//             pcVar13 = (code *)*puVar6;
		//           }
		//           uVar3 = (*pcVar13)(plVar1);
		//         }
		//       }
		// LAB_00dd8a6c:
		//       lVar12 = lVar12 + 1;
		//     } while (lVar12 != lVar11);
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0xDD9590
	private void OnTransactionsRestored(bool success) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$OnTransactionsRestored @ 0xDD9590
		// // private void OnTransactionsRestored(bool success) { }
		//
		// void FUN_00dd9590(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar2;
		//   long in_x12;
		//   int *piVar3;
		//   int unaff_w20;
		//
		//   uVar2 = 0;
		//   piVar3 = (int *)(in_x12 + 8);
		//   do {
		//     if (*(long *)(piVar3 + -2) == param_1) {
		//       puVar1 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar3 + unaff_w20) * 0x10 + 0x128);
		//       goto LAB_00dd9630;
		//     }
		//     uVar2 = uVar2 + 1;
		//     piVar3 = piVar3 + 4;
		//   } while (uVar2 < in_x10);
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00dd9630:
		//                     /* WARNING: Could not recover jumptable at 0x00dd9568. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xDD9630
	private void OnDeferred(Product item) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$OnDeferred @ 0xDD9630
		// // private void OnDeferred(Product item) { }
		//
		// void FUN_00dd9630(undefined8 *param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00dd9568. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*param_1)();
		//   return;
		// }
	}

	// RVA: 0xDD775C
	private void InitUI(IEnumerable<Product> items) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$InitUI @ 0xDD775C
		// // private void InitUI(IEnumerable<Product> items) { }
		//
		// undefined4 FUN_00dd775c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined4 *puVar2;
		//
		//   lVar1 = FUN_00540c0c(param_2,0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   puVar2 = (undefined4 *)FUN_0052cdd0(lVar1);
		//   return *puVar2;
		// }
	}

	// RVA: 0xDD98A0
	public void PurchaseButtonClick(string productID) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$PurchaseButtonClick @ 0xDD98A0
		// // public void PurchaseButtonClick(string productID) { }
		//
		// undefined4 FUN_00dd98a0(long param_1,long *param_2)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   int *piVar9;
		//   long unaff_x20;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar10;
		//
		// code_r0x00dd98a0:
		//   pcVar10 = *(code **)(param_1 + 0x128);
		//   do {
		//     uVar2 = (*pcVar10)(param_2);
		// LAB_00dd9a00:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar8 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       param_2 = *(long **)(lVar8 + 0x20);
		//       lVar3 = *(long *)(lVar8 + 0x28);
		//       pcVar10 = *(code **)(lVar8 + 0x10);
		//       if (*(short *)(lVar3 + 0x48) == -1) {
		//         FUN_005011d8(lVar3);
		//       }
		//       uVar6 = FUN_00536414(lVar3);
		//       if ((uVar6 & 1) != 0) break;
		//       if (*(char *)(lVar3 + 0x4a) != '\x01') goto LAB_00dd99ec;
		// LAB_00dd99dc:
		//       uVar2 = (*pcVar10)();
		//     }
		//     if ((*(short *)(lVar3 + 0x48) == -1) ||
		//        (((param_2 != (long *)0x0 && ((*(byte *)(*param_2 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00dd99ec:
		//       uVar2 = (*pcVar10)(param_2);
		//       goto LAB_00dd9a00;
		//     }
		//     if (param_2 == (long *)0x0) goto LAB_00dd99dc;
		//     if ((*(byte *)(*param_2 + 0x109) & 1) != 0) goto LAB_00dd9a00;
		//     uVar6 = FUN_00536400(lVar3);
		//     FUN_0053647c(lVar3);
		//     uVar7 = FUN_004e9ad8();
		//     if ((uVar6 & 1) == 0) {
		//       uVar1 = *(ushort *)(lVar3 + 0x48);
		//       if ((uVar7 & 1) == 0) {
		//         param_1 = *param_2 + (ulong)uVar1 * 0x10;
		//         goto code_r0x00dd98a0;
		//       }
		//       lVar3 = FUN_0053647c(lVar3);
		//       lVar8 = *param_2;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar3) {
		//             puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00dd98f0;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78(param_2,lVar3,(ulong)uVar1);
		// LAB_00dd98f0:
		//       uVar2 = (*(code *)*puVar5)(param_2);
		//       goto LAB_00dd9a00;
		//     }
		//     if ((uVar7 & 1) == 0) {
		//       uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar8 = *param_2;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//             lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 + 0x128;
		//             goto LAB_00dd98b8;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       lVar8 = FUN_004ebb78(param_2);
		// LAB_00dd98b8:
		//       uVar4 = *(undefined8 *)(lVar8 + 8);
		//     }
		//     puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//     pcVar10 = (code *)*puVar5;
		//   } while( true );
		// }
	}

	// RVA: 0xDD9B64
	public void RestoreButtonClick() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$RestoreButtonClick @ 0xDD9B64
		// // public void RestoreButtonClick() { }
		//
		// void FUN_00dd9b64(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00dd9a90. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDD96EC
	private void ClearProductUIs() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$ClearProductUIs @ 0xDD96EC
		// // private void ClearProductUIs() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xDD78A8
	private void AddProductUIs(Product[] products) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$AddProductUIs @ 0xDD78A8
		// // private void AddProductUIs(Product[] products) { }
		//
		// void FUN_00dd78a8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//
		//   lVar1 = FUN_004ebb78();
		//   puVar2 = (undefined8 *)FUN_00501104(*(undefined8 *)(lVar1 + 8));
		//                     /* WARNING: Could not recover jumptable at 0x00dd7b4c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar2)();
		//   return;
		// }
	}

	// RVA: 0xDD8220
	private void UpdateProductUI(Product p) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$UpdateProductUI @ 0xDD8220
		// // private void UpdateProductUI(Product p) { }
		//
		// undefined4 FUN_00dd8220(undefined4 *param_1)
		//
		// {
		//   return *param_1;
		// }
	}

	// RVA: 0xDDA08C
	private void UpdateProductPendingUI(Product p, int secondsRemaining) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$UpdateProductPendingUI @ 0xDDA08C
		// // private void UpdateProductPendingUI(Product p, int secondsRemaining) { }
		//
		// void FUN_00dda08c(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00dd9fb8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDDA268
	private bool NeedRestoreButton() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$NeedRestoreButton @ 0xDDA268
		// // private bool NeedRestoreButton() { }
		//
		// void FUN_00dda268(long param_1,undefined8 param_2,long param_3,int param_4)
		//
		// {
		//   undefined1 in_ZR;
		//   long lVar1;
		//   undefined8 *puVar2;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//
		//   do {
		//     if ((bool)in_ZR) {
		//       lVar1 = param_1 + (ulong)(uint)(*in_x11 + param_4) * 0x10 + 0x128;
		// LAB_00dda874:
		//       puVar2 = (undefined8 *)FUN_00501104(*(undefined8 *)(lVar1 + 8));
		//                     /* WARNING: Could not recover jumptable at 0x00dda624. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar2)();
		//       return;
		//     }
		//     in_x10 = in_x10 + 1;
		//     if (in_x9 <= in_x10) {
		//       lVar1 = FUN_004ebb78();
		//       goto LAB_00dda874;
		//     }
		//     in_ZR = *(long *)(in_x11 + 2) == param_3;
		//     in_x11 = in_x11 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xDD7CA0
	private void LogProductDefinitions() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$LogProductDefinitions @ 0xDD7CA0
		// // private void LogProductDefinitions() { }
		//
		// void FUN_00dd7ca0(void)
		//
		// {
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0xDDA2F8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPDemo$$.ctor @ 0xDDA2F8
		// // public void .ctor() { }
		//
		// undefined4 FUN_00dda2f8(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined4 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *puVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   int *piVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   ulong unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   code *pcVar11;
		//
		// code_r0x00dda2f8:
		//   pcVar11 = *(code **)(*unaff_x19 + (unaff_x22 & 0xffffffff) * 0x10 + 0x128);
		//   do {
		//     uVar3 = (*pcVar11)();
		// LAB_00dda5e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar3;
		//       }
		//       lVar9 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar9 + 0x20);
		//       lVar4 = *(long *)(lVar9 + 0x28);
		//       pcVar11 = *(code **)(lVar9 + 0x10);
		//       if (*(short *)(lVar4 + 0x48) == -1) {
		//         FUN_005011d8(lVar4);
		//       }
		//       uVar7 = FUN_00536414(lVar4);
		//       if ((uVar7 & 1) != 0) break;
		//       if (*(char *)(lVar4 + 0x4a) == '\x01') goto LAB_00dda5d0;
		// LAB_00dda524:
		//       uVar3 = (*pcVar11)(plVar1);
		//     }
		//     if (*(char *)(lVar4 + 0x4a) == '\x01') {
		//       if ((*(ushort *)(lVar4 + 0x48) == unaff_w27) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00dda524;
		//       if (plVar1 != (long *)0x0) {
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar7 = FUN_00536400(lVar4);
		//           FUN_0053647c(lVar4);
		//           uVar8 = FUN_004e9ad8();
		//           if ((uVar7 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar4 + 0x48);
		//             if ((uVar8 & 1) != 0) {
		//               lVar4 = FUN_0053647c(lVar4);
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar7 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar4) {
		//                     puVar6 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto LAB_00dda430;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               puVar6 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// LAB_00dda430:
		//               uVar3 = (*(code *)*puVar6)(plVar1);
		//               goto LAB_00dda5e0;
		//             }
		//             pcVar11 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar8 & 1) == 0) {
		//               uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar7 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar4 + 0x18)) {
		//                     lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00dda3f8;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               lVar9 = FUN_004ebb78(plVar1);
		// LAB_00dda3f8:
		//               uVar5 = *(undefined8 *)(lVar9 + 8);
		//             }
		//             puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//             pcVar11 = (code *)*puVar6;
		//           }
		//           uVar3 = (*pcVar11)(plVar1);
		//         }
		//         goto LAB_00dda5e0;
		//       }
		// LAB_00dda5d0:
		//       uVar3 = (*pcVar11)();
		//       goto LAB_00dda5e0;
		//     }
		//     if (((*(ushort *)(lVar4 + 0x48) == unaff_w27) ||
		//         ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(unaff_x20 + 0x18) == 0)) goto LAB_00dda5d0;
		//     if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) goto LAB_00dda5e0;
		//     uVar7 = FUN_00536400(lVar4);
		//     FUN_0053647c(lVar4);
		//     uVar8 = FUN_004e9ad8();
		//     if ((uVar7 & 1) == 0) {
		//       uVar2 = *(ushort *)(lVar4 + 0x48);
		//       unaff_x22 = (ulong)uVar2;
		//       if ((uVar8 & 1) == 0) goto code_r0x00dda2f8;
		//       lVar4 = FUN_0053647c(lVar4);
		//       lVar9 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar7 = 0;
		//         piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar4) {
		//             puVar6 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//             goto LAB_00dda3d8;
		//           }
		//           uVar7 = uVar7 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar6 = (undefined8 *)FUN_004ebb78();
		// LAB_00dda3d8:
		//       uVar3 = (*(code *)*puVar6)();
		//       goto LAB_00dda5e0;
		//     }
		//     if ((uVar8 & 1) == 0) {
		//       uVar5 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar9 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar7 = 0;
		//         piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == *(long *)(lVar4 + 0x18)) {
		//             lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 + 0x128;
		//             goto LAB_00dda3a4;
		//           }
		//           uVar7 = uVar7 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       lVar9 = FUN_004ebb78();
		// LAB_00dda3a4:
		//       uVar5 = *(undefined8 *)(lVar9 + 8);
		//     }
		//     puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//     pcVar11 = (code *)*puVar6;
		//   } while( true );
		// }
	}
}
