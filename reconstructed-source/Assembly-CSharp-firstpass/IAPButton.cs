// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4253 | Namespace: UnityEngine.Purchasing | Type: IAPButton
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityEngine.Purchasing
{
[RequireComponent]
[AddComponentMenu]
[HelpURLAttribute]
public class IAPButton : MonoBehaviour
{
	// Fields
	[HideInInspector]
	public string productId; // 0x18
	[TooltipAttribute]
	public IAPButton.ButtonType buttonType; // 0x20
	[TooltipAttribute]
	public bool consumePurchase; // 0x24
	[TooltipAttribute]
	public IAPButton.OnPurchaseCompletedEvent onPurchaseComplete; // 0x28
	[TooltipAttribute]
	public IAPButton.OnPurchaseFailedEvent onPurchaseFailed; // 0x30
	[TooltipAttribute]
	public Text titleText; // 0x38
	[TooltipAttribute]
	public Text descriptionText; // 0x40
	[TooltipAttribute]
	public Text priceText; // 0x48

	// Methods

	// RVA: 0xDDCBD8
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$Start @ 0xDDCBD8
		// // private void Start() { }
		//
		// void FUN_00ddcbd8(long param_1)
		//
		// {
		//   undefined1 in_CY;
		//   undefined8 *puVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *in_x12;
		//   int unaff_w20;
		//
		//   do {
		//     if ((bool)in_CY) {
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00ddcc58:
		//                     /* WARNING: Could not recover jumptable at 0x00ddcb90. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar1)();
		//       return;
		//     }
		//     if (*(long *)(in_x12 + -2) == param_1) {
		//       puVar1 = (undefined8 *)(in_x9 + (ulong)(uint)(*in_x12 + unaff_w20) * 0x10 + 0x128);
		//       goto LAB_00ddcc58;
		//     }
		//     in_x11 = in_x11 + 1;
		//     in_CY = in_x10 <= in_x11;
		//     in_x12 = in_x12 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xDDCE50
	private void OnEnable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$OnEnable @ 0xDDCE50
		// // private void OnEnable() { }
		//
		// undefined8 FUN_00ddce50(void)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   int *piVar7;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar8;
		//
		// code_r0x00ddce50:
		//   lVar1 = FUN_0053647c(unaff_x22);
		//   lVar5 = *unaff_x21;
		//   if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//     uVar6 = 0;
		//     piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == lVar1) {
		//         puVar2 = (undefined8 *)(lVar5 + (ulong)(uint)(*piVar7 + (int)unaff_x23) * 0x10 + 0x128);
		//         goto LAB_00ddcf18;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar1,unaff_x23 & 0xffffffff);
		// LAB_00ddcf18:
		//   uVar3 = (*(code *)*puVar2)(unaff_x21,unaff_w19 & 1,puVar2[1]);
		// LAB_00ddd028:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar3;
		//       }
		//       lVar1 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar1 + 0x20);
		//       unaff_x22 = *(long *)(lVar1 + 0x28);
		//       pcVar8 = *(code **)(lVar1 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar6 = FUN_00536414(unaff_x22);
		//       if ((uVar6 & 1) != 0) break;
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddd014;
		// LAB_00ddd004:
		//       uVar3 = (*pcVar8)(unaff_w19 & 1,unaff_x22);
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) != -1) &&
		//        (((unaff_x21 == (long *)0x0 || ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//       if (unaff_x21 == (long *)0x0) goto LAB_00ddd004;
		//       if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddd028;
		//       uVar6 = FUN_00536400(unaff_x22);
		//       FUN_0053647c(unaff_x22);
		//       uVar4 = FUN_004e9ad8();
		//       if ((uVar6 & 1) == 0) {
		//         unaff_x23 = (ulong)*(ushort *)(unaff_x22 + 0x48);
		//         if ((uVar4 & 1) != 0) goto code_r0x00ddce50;
		//         lVar1 = *unaff_x21 + unaff_x23 * 0x10;
		//         pcVar8 = *(code **)(lVar1 + 0x128);
		//         puVar2 = *(undefined8 **)(lVar1 + 0x130);
		//       }
		//       else {
		//         if ((uVar4 & 1) == 0) {
		//           uVar3 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar1 = *unaff_x21;
		//           if ((ulong)*(ushort *)(lVar1 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar7 = (int *)(*(long *)(lVar1 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar7 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//                 lVar1 = lVar1 + (ulong)(*piVar7 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto LAB_00ddcee0;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar7 = piVar7 + 4;
		//             } while (uVar6 < *(ushort *)(lVar1 + 0x11e));
		//           }
		//           lVar1 = FUN_004ebb78(unaff_x21);
		// LAB_00ddcee0:
		//           uVar3 = *(undefined8 *)(lVar1 + 8);
		//         }
		//         puVar2 = (undefined8 *)FUN_00501104(uVar3,unaff_x22);
		//         pcVar8 = (code *)*puVar2;
		//       }
		//       uVar3 = (*pcVar8)(unaff_x21,unaff_w19 & 1,puVar2);
		//       goto LAB_00ddd028;
		//     }
		// LAB_00ddd014:
		//     uVar3 = (*pcVar8)(unaff_x21,unaff_w19 & 1,unaff_x22);
		//   } while( true );
		// }
	}

	// RVA: 0xDDCEDC
	private void OnDisable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$OnDisable @ 0xDDCEDC
		// // private void OnDisable() { }
		//
		// undefined8 FUN_00ddcedc(long param_1)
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
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x00ddcedc:
		//   param_1 = param_1 + 0x128;
		// LAB_00ddcee0:
		//   uVar2 = *(undefined8 *)(param_1 + 8);
		// LAB_00ddcee4:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//   pcVar8 = (code *)*puVar3;
		//   do {
		//     uVar2 = (*pcVar8)(unaff_x21,unaff_w19 & 1,puVar3);
		// LAB_00ddd028:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       unaff_x22 = *(long *)(lVar6 + 0x28);
		//       pcVar8 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar4 = FUN_00536414(unaff_x22);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddd014;
		// LAB_00ddd004:
		//       uVar2 = (*pcVar8)(unaff_w19 & 1,unaff_x22);
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//        (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00ddd014:
		//       uVar2 = (*pcVar8)(unaff_x21,unaff_w19 & 1,unaff_x22);
		//       goto LAB_00ddd028;
		//     }
		//     if (unaff_x21 == (long *)0x0) goto LAB_00ddd004;
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddd028;
		//     uVar4 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) != 0) {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//         goto LAB_00ddcee4;
		//       }
		//       param_1 = *unaff_x21;
		//       if ((ulong)*(ushort *)(param_1 + 0x11e) == 0) goto LAB_00ddcfec;
		//       uVar4 = 0;
		//       piVar9 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//     if ((uVar5 & 1) != 0) {
		//       lVar6 = FUN_0053647c(unaff_x22);
		//       lVar7 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar6) {
		//             puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddcf18;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// LAB_00ddcf18:
		//       uVar2 = (*(code *)*puVar3)(unaff_x21,unaff_w19 & 1,puVar3[1]);
		//       goto LAB_00ddd028;
		//     }
		//     lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//     pcVar8 = *(code **)(lVar6 + 0x128);
		//     puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//   } while( true );
		//   while( true ) {
		//     uVar4 = uVar4 + 1;
		//     piVar9 = piVar9 + 4;
		//     if (*(ushort *)(param_1 + 0x11e) <= uVar4) break;
		//     if (*(long *)(piVar9 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//       param_1 = param_1 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10;
		//       goto code_r0x00ddcedc;
		//     }
		//   }
		// LAB_00ddcfec:
		//   param_1 = FUN_004ebb78(unaff_x21);
		//   goto LAB_00ddcee0;
		// }
	}

	// RVA: 0xDDCF24
	private void PurchaseProduct() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$PurchaseProduct @ 0xDDCF24
		// // private void PurchaseProduct() { }
		//
		// undefined8 FUN_00ddcf24(code *param_1,long *param_2,ulong param_3,undefined8 param_4)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   int *piVar8;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar9;
		//
		// code_r0x00ddcf24:
		//   uVar4 = (*param_1)(param_2,param_3,param_4);
		// LAB_00ddd028:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar4;
		//       }
		//       lVar7 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       param_2 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) != '\x01') goto LAB_00ddd014;
		// LAB_00ddd004:
		//       uVar4 = (*pcVar9)(unaff_w19 & 1,lVar2);
		//     }
		//     if ((*(short *)(lVar2 + 0x48) != -1) &&
		//        (((param_2 == (long *)0x0 || ((*(byte *)(*param_2 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//       if (param_2 == (long *)0x0) goto LAB_00ddd004;
		//       if ((*(byte *)(*param_2 + 0x109) & 1) != 0) goto LAB_00ddd028;
		//       uVar5 = FUN_00536400(lVar2);
		//       FUN_0053647c(lVar2);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar1 = *(ushort *)(lVar2 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         lVar2 = *param_2 + (ulong)uVar1 * 0x10;
		//         pcVar9 = *(code **)(lVar2 + 0x128);
		//         puVar3 = *(undefined8 **)(lVar2 + 0x130);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *param_2;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00ddcee0;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(param_2);
		// LAB_00ddcee0:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar4 = (*pcVar9)(param_2,unaff_w19 & 1,puVar3);
		//       goto LAB_00ddd028;
		//     }
		// LAB_00ddd014:
		//     uVar4 = (*pcVar9)(param_2,unaff_w19 & 1,lVar2);
		//   } while( true );
		//   lVar2 = FUN_0053647c(lVar2);
		//   lVar7 = *param_2;
		//   if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == lVar2) {
		//         puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//         goto LAB_00ddcf18;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(param_2,lVar2,(ulong)uVar1);
		// LAB_00ddcf18:
		//   param_1 = (code *)*puVar3;
		//   param_4 = puVar3[1];
		//   param_3 = (ulong)(unaff_w19 & 1);
		//   goto code_r0x00ddcf24;
		// }
	}

	// RVA: 0xDDCFE0
	private void Restore() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$Restore @ 0xDDCFE0
		// // private void Restore() { }
		//
		// undefined8 FUN_00ddcfe0(long param_1,undefined8 param_2,long param_3,uint param_4)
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
		//   int *in_x11;
		//   int *piVar9;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x00ddcfe0:
		//   in_x11 = in_x11 + 4;
		//   if (in_x10 < in_x9) goto LAB_00ddcfd0;
		// LAB_00ddcfec:
		//   lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddcee0:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
		// LAB_00ddcee4:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//   pcVar8 = (code *)*puVar3;
		//   do {
		//     uVar2 = (*pcVar8)(unaff_x21,unaff_w19 & 1,puVar3);
		// LAB_00ddd028:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       unaff_x22 = *(long *)(lVar6 + 0x28);
		//       pcVar8 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar4 = FUN_00536414(unaff_x22);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddd014;
		// LAB_00ddd004:
		//       uVar2 = (*pcVar8)(unaff_w19 & 1,unaff_x22);
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//        (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00ddd014:
		//       uVar2 = (*pcVar8)(unaff_x21,unaff_w19 & 1,unaff_x22);
		//       goto LAB_00ddd028;
		//     }
		//     if (unaff_x21 == (long *)0x0) goto LAB_00ddd004;
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddd028;
		//     uVar4 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) != 0) break;
		//     uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//     if ((uVar5 & 1) != 0) {
		//       lVar6 = FUN_0053647c(unaff_x22);
		//       lVar7 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar6) {
		//             puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddcf18;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// LAB_00ddcf18:
		//       uVar2 = (*(code *)*puVar3)(unaff_x21,unaff_w19 & 1,puVar3[1]);
		//       goto LAB_00ddd028;
		//     }
		//     lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//     pcVar8 = *(code **)(lVar6 + 0x128);
		//     puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//   } while( true );
		//   if ((uVar5 & 1) == 0) {
		//     uVar2 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//     goto LAB_00ddcee4;
		//   }
		//   param_1 = *unaff_x21;
		//   param_3 = *(long *)(unaff_x22 + 0x18);
		//   param_4 = (uint)*(ushort *)(unaff_x22 + 0x48);
		//   in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//   if (in_x9 == 0) goto LAB_00ddcfec;
		//   in_x10 = 0;
		//   in_x11 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		// LAB_00ddcfd0:
		//   if (*(long *)(in_x11 + -2) != param_3) {
		//     in_x10 = in_x10 + 1;
		//     goto code_r0x00ddcfe0;
		//   }
		//   lVar6 = param_1 + (ulong)(*in_x11 + param_4) * 0x10 + 0x128;
		//   goto LAB_00ddcee0;
		// }
	}

	// RVA: 0xDDD6CC
	private void OnTransactionsRestored(bool success) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$OnTransactionsRestored @ 0xDDD6CC
		// // private void OnTransactionsRestored(bool success) { }
		//
		// void FUN_00ddd6cc(undefined8 param_1,undefined1 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined1 uStack000000000000001c;
		//
		//   uStack000000000000001c = param_2;
		//   if ((DAT_014f3a7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144e420);
		//     DAT_014f3a7e = 1;
		//   }
		//   in_stack_00000010 = 0;
		//   in_stack_00000008 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01421778,&stack0x0000001c);
		//   FUN_00540b54(param_1,&stack0x00000008,param_3,param_4);
		//   return;
		// }
	}

	// RVA: 0xDDC468
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$ProcessPurchase @ 0xDDC468
		// // public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) { }
		//
		// undefined4 FUN_00ddc468(void)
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
		//   long *unaff_x21;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar10;
		//
		// code_r0x00ddc468:
		//   pcVar10 = *(code **)(*unaff_x21 + (unaff_x23 & 0xffffffff) * 0x10 + 0x128);
		//   do {
		//     uVar2 = (*pcVar10)(unaff_x21);
		// LAB_00ddc5d8:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar8 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar8 + 0x20);
		//       lVar3 = *(long *)(lVar8 + 0x28);
		//       pcVar10 = *(code **)(lVar8 + 0x10);
		//       if (*(short *)(lVar3 + 0x48) == -1) {
		//         FUN_005011d8(lVar3);
		//       }
		//       uVar6 = FUN_00536414(lVar3);
		//       if ((uVar6 & 1) != 0) break;
		//       if (*(char *)(lVar3 + 0x4a) != '\x01') goto LAB_00ddc5c4;
		// LAB_00ddc5b4:
		//       uVar2 = (*pcVar10)();
		//     }
		//     if ((*(short *)(lVar3 + 0x48) == -1) ||
		//        (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00ddc5c4:
		//       uVar2 = (*pcVar10)(unaff_x21);
		//       goto LAB_00ddc5d8;
		//     }
		//     if (unaff_x21 == (long *)0x0) goto LAB_00ddc5b4;
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddc5d8;
		//     uVar6 = FUN_00536400(lVar3);
		//     FUN_0053647c(lVar3);
		//     uVar7 = FUN_004e9ad8();
		//     if ((uVar6 & 1) == 0) {
		//       uVar1 = *(ushort *)(lVar3 + 0x48);
		//       unaff_x23 = (ulong)uVar1;
		//       if ((uVar7 & 1) == 0) goto code_r0x00ddc468;
		//       lVar3 = FUN_0053647c(lVar3);
		//       lVar8 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar3) {
		//             puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddc4c8;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar3,unaff_x23);
		// LAB_00ddc4c8:
		//       uVar2 = (*(code *)*puVar5)(unaff_x21);
		//       goto LAB_00ddc5d8;
		//     }
		//     if ((uVar7 & 1) == 0) {
		//       uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar8 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//             lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 + 0x128;
		//             goto LAB_00ddc490;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       lVar8 = FUN_004ebb78(unaff_x21);
		// LAB_00ddc490:
		//       uVar4 = *(undefined8 *)(lVar8 + 8);
		//     }
		//     puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//     pcVar10 = (code *)*puVar5;
		//   } while( true );
		// }
	}

	// RVA: 0xDDBBC0
	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$OnPurchaseFailed @ 0xDDBBC0
		// // public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) { }
		//
		// void FUN_00ddbbc0(void)
		//
		// {
		//   int in_w8;
		//   undefined4 unaff_w19;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (in_w8 == 1) {
		//                     /* WARNING: Could not recover jumptable at 0x00ddbbec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*UNRECOVERED_JUMPTABLE_00)(unaff_w19);
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddbc18. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)();
		//   return;
		// }
	}

	// RVA: 0xDDBDF8
	internal void UpdateText() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$UpdateText @ 0xDDBDF8
		// // internal void UpdateText() { }
		//
		// undefined4 FUN_00ddbdf8(void)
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
		//   undefined4 unaff_w19;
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
		// LAB_00ddc08c:
		//           uVar3 = (*pcVar12)(unaff_w19,lVar4);
		//           goto LAB_00ddc0b0;
		//         }
		// LAB_00ddc09c:
		//         uVar3 = (*pcVar12)(plVar1,unaff_w19,lVar4);
		//       }
		//       else {
		//         if ((*(short *)(lVar4 + 0x48) == -1) ||
		//            (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00ddc09c;
		//         if (plVar1 == (long *)0x0) goto LAB_00ddc08c;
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
		//                     goto LAB_00ddbfa0;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               puVar6 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// LAB_00ddbfa0:
		//               uVar3 = (*(code *)*puVar6)(plVar1,unaff_w19,puVar6[1]);
		//               goto LAB_00ddc0b0;
		//             }
		//             lVar4 = *plVar1 + (ulong)uVar2 * 0x10;
		//             pcVar12 = *(code **)(lVar4 + 0x128);
		//             puVar6 = *(undefined8 **)(lVar4 + 0x130);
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
		//                     goto LAB_00ddbf68;
		//                   }
		//                   uVar7 = uVar7 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               lVar9 = FUN_004ebb78(plVar1);
		// LAB_00ddbf68:
		//               uVar5 = *(undefined8 *)(lVar9 + 8);
		//             }
		//             puVar6 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//             pcVar12 = (code *)*puVar6;
		//           }
		//           uVar3 = (*pcVar12)(plVar1,unaff_w19,puVar6);
		//         }
		//       }
		// LAB_00ddc0b0:
		//       lVar11 = lVar11 + 1;
		//     } while (lVar11 != unaff_x25);
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0xDDD76C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton$$.ctor @ 0xDDD76C
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddd76c(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_0052cdd0();
		//   return *puVar1;
		// }
	}
}
}
