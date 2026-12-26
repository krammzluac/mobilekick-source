// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4252 | Namespace: UnityEngine.Purchasing | Type: DemoInventory
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityEngine.Purchasing
{
[AddComponentMenu]
public class DemoInventory : MonoBehaviour
{
	// Methods

	// RVA: 0xDDCAFC
	public void Fulfill(string productId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DemoInventory$$Fulfill @ 0xDDCAFC
		// // public void Fulfill(string productId) { }
		//
		// undefined4 FUN_00ddcafc(undefined4 param_1)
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
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar10;
		//
		// LAB_00ddcb00:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return param_1;
		//       }
		//       lVar8 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar8 + 0x20);
		//       lVar3 = *(long *)(lVar8 + 0x28);
		//       pcVar10 = *(code **)(lVar8 + 0x10);
		//       if (*(short *)(lVar3 + 0x48) == -1) {
		//         FUN_005011d8(lVar3);
		//       }
		//       uVar6 = FUN_00536414(lVar3);
		//       if ((uVar6 & 1) != 0) break;
		//       if (*(char *)(lVar3 + 0x4a) != '\x01') goto LAB_00ddcaec;
		// LAB_00ddcadc:
		//       param_1 = (*pcVar10)();
		//     }
		//     if ((*(short *)(lVar3 + 0x48) != -1) &&
		//        (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x20 + 0x18) != 0)))) {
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
		//             param_1 = (*(code *)*puVar5)(plVar1);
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
		//         param_1 = (*pcVar10)(plVar1);
		//       }
		//       goto LAB_00ddcb00;
		//     }
		// LAB_00ddcaec:
		//     param_1 = (*pcVar10)(plVar1);
		//   } while( true );
		// }
	}

	// RVA: 0xDDCBD0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DemoInventory$$.ctor @ 0xDDCBD0
		// // public void .ctor() { }
		//
		// void FUN_00ddcbd0(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *in_x12;
		//   int unaff_w20;
		//
		//   do {
		//     if (in_x10 <= in_x11) {
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00ddcc58:
		//                     /* WARNING: Could not recover jumptable at 0x00ddcb90. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar1)();
		//       return;
		//     }
		//     if (*(long *)(in_x12 + 2) == param_1) {
		//       puVar1 = (undefined8 *)(in_x9 + (ulong)(uint)(in_x12[4] + unaff_w20) * 0x10 + 0x128);
		//       goto LAB_00ddcc58;
		//     }
		//     in_x11 = in_x11 + 1;
		//     in_x12 = in_x12 + 4;
		//   } while( true );
		// }
	}
}
}
