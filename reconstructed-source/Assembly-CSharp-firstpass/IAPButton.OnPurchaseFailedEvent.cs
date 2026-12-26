// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4256 | Namespace: (global) | Type: IAPButton.OnPurchaseFailedEvent
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class IAPButton.OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
{
	// Methods

	// RVA: 0xDDD7CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPButton.OnPurchaseFailedEvent$$.ctor @ 0xDDD7CC
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddd7cc(void)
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
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   undefined8 unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long lVar10;
		//   code *pcVar11;
		//
		//   lVar10 = 0;
		//   do {
		//     lVar8 = *(long *)(unaff_x24 + lVar10 * 8 + 0x20);
		//     plVar1 = *(long **)(lVar8 + 0x20);
		//     lVar3 = *(long *)(lVar8 + 0x28);
		//     pcVar11 = *(code **)(lVar8 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// LAB_00ddda58:
		//         unaff_x23 = (*pcVar11)(unaff_w19,lVar3);
		//         goto LAB_00ddda7c;
		//       }
		// LAB_00ddda68:
		//       unaff_x23 = (*pcVar11)(plVar1,unaff_w19,lVar3);
		//     }
		//     else {
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00ddda68;
		//       if (plVar1 == (long *)0x0) goto LAB_00ddda58;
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
		//                   goto LAB_00ddd96c;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00ddd96c:
		//             unaff_x23 = (*(code *)*puVar5)(plVar1,unaff_w19,puVar5[1]);
		//             goto LAB_00ddda7c;
		//           }
		//           lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//           pcVar11 = *(code **)(lVar3 + 0x128);
		//           puVar5 = *(undefined8 **)(lVar3 + 0x130);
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
		//                   goto LAB_00ddd934;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             lVar8 = FUN_004ebb78(plVar1);
		// LAB_00ddd934:
		//             uVar4 = *(undefined8 *)(lVar8 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//           pcVar11 = (code *)*puVar5;
		//         }
		//         unaff_x23 = (*pcVar11)(plVar1,unaff_w19,puVar5);
		//       }
		//     }
		// LAB_00ddda7c:
		//     lVar10 = lVar10 + 1;
		//     if (lVar10 == unaff_x25) {
		//       return unaff_x23;
		//     }
		//   } while( true );
		// }
	}
}
