// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4258 | Namespace: UnityEngine.Purchasing | Type: IAPListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityEngine.Purchasing
{
[AddComponentMenu]
[HelpURLAttribute]
public class IAPListener : MonoBehaviour
{
	// Fields
	[TooltipAttribute]
	public bool consumePurchase; // 0x18
	[TooltipAttribute]
	public bool dontDestroyOnLoad; // 0x19
	[TooltipAttribute]
	public IAPListener.OnPurchaseCompletedEvent onPurchaseComplete; // 0x20
	[TooltipAttribute]
	public IAPListener.OnPurchaseFailedEvent onPurchaseFailed; // 0x28

	// Methods

	// RVA: 0xDDD81C
	private void OnEnable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener$$OnEnable @ 0xDDD81C
		// // private void OnEnable() { }
		//
		// undefined8 FUN_00ddd81c(void)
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
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (*(long *)(unaff_x20 + 0x18) != 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x00dddae0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar4 = (*UNRECOVERED_JUMPTABLE_00)(unaff_w19);
		//       return uVar4;
		//     }
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) {
		//       return 0;
		//     }
		//     uVar2 = FUN_00536400();
		//     FUN_0053647c();
		//     uVar3 = FUN_004e9ad8();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//       if ((uVar3 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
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
		//               goto LAB_00dddbd4;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// LAB_00dddbd4:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//     else {
		//       if ((uVar3 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00dddba0;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// LAB_00dddba0:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00dddb0c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//   return uVar4;
		// }
	}

	// RVA: 0xDDD8BC
	private void OnDisable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener$$OnDisable @ 0xDDD8BC
		// // private void OnDisable() { }
		//
		// undefined8 FUN_00ddd8bc(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar6;
		//   int *piVar7;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar8;
		//
		// code_r0x00ddd8bc:
		//   uVar6 = 0;
		//   piVar7 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//   do {
		//     if (*(long *)(piVar7 + -2) == param_1) {
		//       puVar2 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar7 + (int)unaff_x23) * 0x10 + 0x128);
		//       goto LAB_00ddd96c;
		//     }
		//     uVar6 = uVar6 + 1;
		//     piVar7 = piVar7 + 4;
		//   } while (uVar6 < in_x10);
		// LAB_00ddd8e4:
		//   puVar2 = (undefined8 *)FUN_004ebb78(unaff_x21,param_1,unaff_x23 & 0xffffffff);
		// LAB_00ddd96c:
		//   uVar3 = (*(code *)*puVar2)(unaff_x21,unaff_w19,puVar2[1]);
		// LAB_00ddda7c:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar3;
		//       }
		//       lVar5 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar5 + 0x20);
		//       lVar1 = *(long *)(lVar5 + 0x28);
		//       pcVar8 = *(code **)(lVar5 + 0x10);
		//       if (*(short *)(lVar1 + 0x48) == -1) {
		//         FUN_005011d8(lVar1);
		//       }
		//       uVar6 = FUN_00536414(lVar1);
		//       if ((uVar6 & 1) != 0) break;
		//       if (*(char *)(lVar1 + 0x4a) != '\x01') goto LAB_00ddda68;
		// LAB_00ddda58:
		//       uVar3 = (*pcVar8)(unaff_w19,lVar1);
		//     }
		//     if ((*(short *)(lVar1 + 0x48) != -1) &&
		//        (((unaff_x21 == (long *)0x0 || ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//       if (unaff_x21 == (long *)0x0) goto LAB_00ddda58;
		//       if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddda7c;
		//       uVar6 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar4 = FUN_004e9ad8();
		//       if ((uVar6 & 1) == 0) {
		//         unaff_x23 = (ulong)*(ushort *)(lVar1 + 0x48);
		//         if ((uVar4 & 1) != 0) break;
		//         lVar1 = *unaff_x21 + unaff_x23 * 0x10;
		//         pcVar8 = *(code **)(lVar1 + 0x128);
		//         puVar2 = *(undefined8 **)(lVar1 + 0x130);
		//       }
		//       else {
		//         if ((uVar4 & 1) == 0) {
		//           uVar3 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar5 = *unaff_x21;
		//           if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar7 + -2) == *(long *)(lVar1 + 0x18)) {
		//                 lVar5 = lVar5 + (ulong)(*piVar7 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00ddd934;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar7 = piVar7 + 4;
		//             } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//           }
		//           lVar5 = FUN_004ebb78(unaff_x21);
		// LAB_00ddd934:
		//           uVar3 = *(undefined8 *)(lVar5 + 8);
		//         }
		//         puVar2 = (undefined8 *)FUN_00501104(uVar3,lVar1);
		//         pcVar8 = (code *)*puVar2;
		//       }
		//       uVar3 = (*pcVar8)(unaff_x21,unaff_w19,puVar2);
		//       goto LAB_00ddda7c;
		//     }
		// LAB_00ddda68:
		//     uVar3 = (*pcVar8)(unaff_x21,unaff_w19,lVar1);
		//   } while( true );
		//   param_1 = FUN_0053647c(lVar1);
		//   in_x9 = *unaff_x21;
		//   in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//   if (in_x10 != 0) goto code_r0x00ddd8bc;
		//   goto LAB_00ddd8e4;
		// }
	}

	// RVA: 0xDDC5A0
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener$$ProcessPurchase @ 0xDDC5A0
		// // public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) { }
		//
		// undefined4 FUN_00ddc5a0(long *param_1)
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
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x00ddc5a0:
		//   lVar7 = FUN_004ebb78(param_1);
		//   param_1 = unaff_x21;
		// LAB_00ddc490:
		//   uVar3 = *(undefined8 *)(lVar7 + 8);
		// LAB_00ddc494:
		//   puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x22);
		//   pcVar9 = (code *)*puVar4;
		//   do {
		//     uVar2 = (*pcVar9)(param_1);
		// LAB_00ddc5d8:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       param_1 = *(long **)(lVar7 + 0x20);
		//       unaff_x22 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar5 = FUN_00536414(unaff_x22);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddc5c4;
		// LAB_00ddc5b4:
		//       uVar2 = (*pcVar9)();
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//        (((param_1 != (long *)0x0 && ((*(byte *)(*param_1 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00ddc5c4:
		//       uVar2 = (*pcVar9)(param_1);
		//       goto LAB_00ddc5d8;
		//     }
		//     if (param_1 == (long *)0x0) goto LAB_00ddc5b4;
		//     if ((*(byte *)(*param_1 + 0x109) & 1) != 0) goto LAB_00ddc5d8;
		//     uVar5 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar3 = *(undefined8 *)(*param_1 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//         goto LAB_00ddc494;
		//       }
		//       lVar7 = *param_1;
		//       unaff_x21 = param_1;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto code_r0x00ddc5a0;
		//       uVar5 = 0;
		//       piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar7 = FUN_0053647c(unaff_x22);
		//       lVar8 = *param_1;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar7) {
		//             puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddc4c8;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(param_1,lVar7,(ulong)uVar1);
		// LAB_00ddc4c8:
		//       uVar2 = (*(code *)*puVar4)(param_1);
		//       goto LAB_00ddc5d8;
		//     }
		//     pcVar9 = *(code **)(*param_1 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		// LAB_00ddc580:
		//   if (*(long *)(piVar10 + -2) == *(long *)(unaff_x22 + 0x18)) goto LAB_00ddc480;
		//   uVar5 = uVar5 + 1;
		//   piVar10 = piVar10 + 4;
		//   if (*(ushort *)(lVar7 + 0x11e) <= uVar5) goto code_r0x00ddc5a0;
		//   goto LAB_00ddc580;
		// LAB_00ddc480:
		//   lVar7 = lVar7 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//   goto LAB_00ddc490;
		// }
	}

	// RVA: 0xDDCA0C
	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener$$OnPurchaseFailed @ 0xDDCA0C
		// // public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) { }
		//
		// undefined4 FUN_00ddca0c(long param_1)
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
		//     plVar1 = *(long **)(param_1 + 0x20);
		//     lVar3 = *(long *)(param_1 + 0x28);
		//     pcVar10 = *(code **)(param_1 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// LAB_00ddcadc:
		//         unaff_w23 = (*pcVar10)();
		//         goto LAB_00ddcb00;
		//       }
		// LAB_00ddcaec:
		//       unaff_w23 = (*pcVar10)(plVar1);
		//     }
		//     else {
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00ddcaec;
		//       if (plVar1 == (long *)0x0) goto LAB_00ddcadc;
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
		//                   goto LAB_00ddc9f0;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00ddc9f0:
		//             unaff_w23 = (*(code *)*puVar5)(plVar1);
		//             goto LAB_00ddcb00;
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
		//                   goto LAB_00ddc9b8;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             lVar8 = FUN_004ebb78(plVar1);
		// LAB_00ddc9b8:
		//             uVar4 = *(undefined8 *)(lVar8 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//           pcVar10 = (code *)*puVar5;
		//         }
		//         unaff_w23 = (*pcVar10)(plVar1);
		//       }
		//     }
		// LAB_00ddcb00:
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x26 == unaff_x25) {
		//       return unaff_w23;
		//     }
		//     param_1 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//   } while( true );
		// }
	}

	// RVA: 0xDDD8F0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener$$.ctor @ 0xDDD8F0
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddd8f0(long *param_1,long param_2,ulong param_3)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar9;
		//
		// code_r0x00ddd8f0:
		//   puVar2 = (undefined8 *)FUN_004ebb78(param_1,param_2,param_3);
		//   param_1 = unaff_x21;
		// LAB_00ddd96c:
		//   uVar3 = (*(code *)*puVar2)(param_1,unaff_w19,puVar2[1]);
		// LAB_00ddda7c:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar3;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       param_1 = *(long **)(lVar6 + 0x20);
		//       lVar7 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(lVar7 + 0x48) == -1) {
		//         FUN_005011d8(lVar7);
		//       }
		//       uVar4 = FUN_00536414(lVar7);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(lVar7 + 0x4a) != '\x01') goto LAB_00ddda68;
		// LAB_00ddda58:
		//       uVar3 = (*pcVar9)(unaff_w19,lVar7);
		//     }
		//     if ((*(short *)(lVar7 + 0x48) != -1) &&
		//        (((param_1 == (long *)0x0 || ((*(byte *)(*param_1 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//       if (param_1 == (long *)0x0) goto LAB_00ddda58;
		//       if ((*(byte *)(*param_1 + 0x109) & 1) != 0) goto LAB_00ddda7c;
		//       uVar4 = FUN_00536400(lVar7);
		//       FUN_0053647c(lVar7);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(lVar7 + 0x48);
		//         param_3 = (ulong)uVar1;
		//         if ((uVar5 & 1) != 0) break;
		//         lVar7 = *param_1 + param_3 * 0x10;
		//         pcVar9 = *(code **)(lVar7 + 0x128);
		//         puVar2 = *(undefined8 **)(lVar7 + 0x130);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar3 = *(undefined8 *)(*param_1 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *param_1;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar7 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00ddd934;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78(param_1);
		// LAB_00ddd934:
		//           uVar3 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar2 = (undefined8 *)FUN_00501104(uVar3,lVar7);
		//         pcVar9 = (code *)*puVar2;
		//       }
		//       uVar3 = (*pcVar9)(param_1,unaff_w19,puVar2);
		//       goto LAB_00ddda7c;
		//     }
		// LAB_00ddda68:
		//     uVar3 = (*pcVar9)(param_1,unaff_w19,lVar7);
		//   } while( true );
		//   param_2 = FUN_0053647c(lVar7);
		//   lVar7 = *param_1;
		//   unaff_x21 = param_1;
		//   if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto code_r0x00ddd8f0;
		//   uVar4 = 0;
		//   piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//   while (*(long *)(piVar8 + -2) != param_2) {
		//     uVar4 = uVar4 + 1;
		//     piVar8 = piVar8 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar4) goto code_r0x00ddd8f0;
		//   }
		//   puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//   goto LAB_00ddd96c;
		// }
	}
}
}
