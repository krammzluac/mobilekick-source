// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4259 | Namespace: (global) | Type: IAPListener.OnPurchaseCompletedEvent
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class IAPListener.OnPurchaseCompletedEvent : UnityEvent<Product>
{
	// Methods

	// RVA: 0xDDD900
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] IAPListener.OnPurchaseCompletedEvent$$.ctor @ 0xDDD900
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddd900(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   ulong in_x9;
		//   code *pcVar8;
		//   int *piVar9;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x00ddd900:
		//   uVar2 = *(undefined8 *)(param_1 + in_x9 * 0x10 + 0x130);
		// LAB_00ddd938:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//   pcVar8 = (code *)*puVar3;
		//   do {
		//     uVar2 = (*pcVar8)(unaff_x21,unaff_w19,puVar3);
		// LAB_00ddda7c:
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
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddda68;
		// LAB_00ddda58:
		//       uVar2 = (*pcVar8)(unaff_w19,unaff_x22);
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//        (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00ddda68:
		//       uVar2 = (*pcVar8)(unaff_x21,unaff_w19,unaff_x22);
		//       goto LAB_00ddda7c;
		//     }
		//     if (unaff_x21 == (long *)0x0) goto LAB_00ddda58;
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddda7c;
		//     uVar4 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) != 0) {
		//       if ((uVar5 & 1) == 0) {
		//         param_1 = *unaff_x21;
		//         in_x9 = (ulong)*(ushort *)(unaff_x22 + 0x48);
		//         goto code_r0x00ddd900;
		//       }
		//       lVar6 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) == 0) goto LAB_00ddda40;
		//       uVar4 = 0;
		//       piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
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
		//             goto LAB_00ddd96c;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// LAB_00ddd96c:
		//       uVar2 = (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3[1]);
		//       goto LAB_00ddda7c;
		//     }
		//     lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//     pcVar8 = *(code **)(lVar6 + 0x128);
		//     puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//   } while( true );
		//   while( true ) {
		//     uVar4 = uVar4 + 1;
		//     piVar9 = piVar9 + 4;
		//     if (*(ushort *)(lVar6 + 0x11e) <= uVar4) break;
		//     if (*(long *)(piVar9 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//       lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//       goto LAB_00ddd934;
		//     }
		//   }
		// LAB_00ddda40:
		//   lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddd934:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
		//   goto LAB_00ddd938;
		// }
	}
}
