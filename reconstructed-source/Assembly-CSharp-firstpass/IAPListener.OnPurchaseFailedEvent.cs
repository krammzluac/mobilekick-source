// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4260 | Namespace: (global) | Type: IAPListener.OnPurchaseFailedEvent
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class IAPListener.OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
{
	// Methods

	// RVA: 0xDDD950
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener.OnPurchaseFailedEvent$$.ctor @ 0xDDD950
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddd950(undefined8 *param_1,long *param_2,ulong param_3)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   code *in_x9;
		//   int *piVar8;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar9;
		//
		// LAB_00ddd954:
		//   do {
		//     uVar4 = (*in_x9)(param_2,param_3,param_1);
		// LAB_00ddda7c:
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
		//       if (*(char *)(lVar2 + 0x4a) != '\x01') goto LAB_00ddda68;
		// LAB_00ddda58:
		//       uVar4 = (*pcVar9)(unaff_w19,lVar2);
		//     }
		//     if ((*(short *)(lVar2 + 0x48) == -1) ||
		//        (((param_2 != (long *)0x0 && ((*(byte *)(*param_2 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00ddda68:
		//       uVar4 = (*pcVar9)(param_2,unaff_w19,lVar2);
		//       goto LAB_00ddda7c;
		//     }
		//     if (param_2 == (long *)0x0) goto LAB_00ddda58;
		//     if ((*(byte *)(*param_2 + 0x109) & 1) != 0) goto LAB_00ddda7c;
		//     uVar5 = FUN_00536400(lVar2);
		//     FUN_0053647c(lVar2);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         goto LAB_00ddd938;
		//       }
		//       lVar7 = *param_2;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto LAB_00ddda40;
		//       uVar5 = 0;
		//       piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(lVar2 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar2 = FUN_0053647c(lVar2);
		//       lVar7 = *param_2;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == lVar2) {
		//             puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddd96c;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(param_2,lVar2,(ulong)uVar1);
		// LAB_00ddd96c:
		//       uVar4 = (*(code *)*puVar3)(param_2,unaff_w19,puVar3[1]);
		//       goto LAB_00ddda7c;
		//     }
		//     param_3 = (ulong)unaff_w19;
		//     lVar2 = *param_2 + (ulong)uVar1 * 0x10;
		//     in_x9 = *(code **)(lVar2 + 0x128);
		//     param_1 = *(undefined8 **)(lVar2 + 0x130);
		//   } while( true );
		//   while( true ) {
		//     uVar5 = uVar5 + 1;
		//     piVar8 = piVar8 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar5) break;
		//     if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//       lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//       goto LAB_00ddd934;
		//     }
		//   }
		// LAB_00ddda40:
		//   lVar7 = FUN_004ebb78(param_2);
		// LAB_00ddd934:
		//   uVar4 = *(undefined8 *)(lVar7 + 8);
		// LAB_00ddd938:
		//   param_1 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//   in_x9 = (code *)*param_1;
		//   param_3 = (ulong)unaff_w19;
		//   goto LAB_00ddd954;
		// }
	}
}
