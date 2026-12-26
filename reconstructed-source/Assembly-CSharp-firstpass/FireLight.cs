// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4246 | Namespace: UnityStandardAssets.Effects | Type: FireLight
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
public class FireLight : MonoBehaviour
{
	// Fields
	private float m_Rnd; // 0x18
	private bool m_Burning; // 0x1C
	private Light m_Light; // 0x20

	// Methods

	// RVA: 0xDDF638
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] FireLight$$Start @ 0xDDF638
		// // private void Start() { }
		//
		// void FUN_00ddf638(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00ddf584. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDDF6A8
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] FireLight$$Update @ 0xDDF6A8
		// // private void Update() { }
		//
		// void FUN_00ddf6a8(void)
		//
		// {
		//   long unaff_x22;
		//   undefined8 uStack0000000000000010;
		//
		//   *(undefined1 *)(unaff_x22 + 0xa84) = 1;
		//   uStack0000000000000010 = 0;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01430448,&stack0x00000018);
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0xDDF930
	public void Extinguish() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] FireLight$$Extinguish @ 0xDDF930
		// // public void Extinguish() { }
		//
		// undefined8 FUN_00ddf930(long param_1)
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
		//   long unaff_x19;
		//   undefined8 unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   code *pcVar10;
		//
		//   do {
		//     lVar8 = *(long *)(param_1 + 0x20);
		//     plVar1 = *(long **)(lVar8 + 0x20);
		//     lVar3 = *(long *)(lVar8 + 0x28);
		//     pcVar10 = *(code **)(lVar8 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// LAB_00ddfa04:
		//         unaff_x22 = (*pcVar10)(lVar3);
		//         goto LAB_00ddfa28;
		//       }
		// LAB_00ddfa14:
		//       unaff_x22 = (*pcVar10)(plVar1,lVar3);
		//     }
		//     else {
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x19 + 0x18) == 0)))) goto LAB_00ddfa14;
		//       if (plVar1 == (long *)0x0) goto LAB_00ddfa04;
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
		//                   goto LAB_00ddf918;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00ddf918:
		//             unaff_x22 = (*(code *)*puVar5)(plVar1,puVar5[1]);
		//             goto LAB_00ddfa28;
		//           }
		//           lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//           pcVar10 = *(code **)(lVar3 + 0x128);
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
		//                   goto LAB_00ddf8e0;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             lVar8 = FUN_004ebb78(plVar1);
		// LAB_00ddf8e0:
		//             uVar4 = *(undefined8 *)(lVar8 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//           pcVar10 = (code *)*puVar5;
		//         }
		//         unaff_x22 = (*pcVar10)(plVar1,puVar5);
		//       }
		//     }
		// LAB_00ddfa28:
		//     unaff_x25 = unaff_x25 + 1;
		//     if (unaff_x25 == unaff_x24) {
		//       return unaff_x22;
		//     }
		//     param_1 = unaff_x23 + unaff_x25 * 8;
		//   } while( true );
		// }
	}

	// RVA: 0xDDF968
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] FireLight$$.ctor @ 0xDDF968
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddf968(void)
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
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   undefined8 unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   code *unaff_x26;
		//
		// code_r0x00ddf968:
		//   if ((unaff_x20 != (long *)0x0) && ((*(byte *)(*unaff_x20 + 0x109) & 1) != 0)) goto LAB_00ddfa14;
		//   if (*(long *)(unaff_x19 + 0x18) == 0) goto LAB_00ddfa14;
		//   if (unaff_x20 == (long *)0x0) goto LAB_00ddfa04;
		//   if ((*(byte *)(*unaff_x20 + 0x109) & 1) == 0) {
		//     uVar4 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//       if ((uVar5 & 1) != 0) {
		//         lVar6 = FUN_0053647c(unaff_x21);
		//         lVar7 = *unaff_x20;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00ddf918;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x20,lVar6,(ulong)uVar1);
		// LAB_00ddf918:
		//         unaff_x22 = (*(code *)*puVar3)(unaff_x20,puVar3[1]);
		//         goto LAB_00ddfa28;
		//       }
		//       lVar6 = *unaff_x20 + (ulong)uVar1 * 0x10;
		//       pcVar8 = *(code **)(lVar6 + 0x128);
		//       puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x20 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x20;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00ddf8e0;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(unaff_x20);
		// LAB_00ddf8e0:
		//         uVar2 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//       pcVar8 = (code *)*puVar3;
		//     }
		//     unaff_x22 = (*pcVar8)(unaff_x20,puVar3);
		//   }
		// LAB_00ddfa28:
		//   do {
		//     unaff_x25 = unaff_x25 + 1;
		//     if (unaff_x25 == unaff_x24) {
		//       return unaff_x22;
		//     }
		//     lVar6 = *(long *)(unaff_x23 + unaff_x25 * 8 + 0x20);
		//     unaff_x20 = *(long **)(lVar6 + 0x20);
		//     unaff_x21 = *(long *)(lVar6 + 0x28);
		//     unaff_x26 = *(code **)(lVar6 + 0x10);
		//     if (*(short *)(unaff_x21 + 0x48) == -1) {
		//       FUN_005011d8(unaff_x21);
		//     }
		//     uVar4 = FUN_00536414(unaff_x21);
		//     if ((uVar4 & 1) == 0) {
		//       if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		// LAB_00ddfa04:
		//         unaff_x22 = (*unaff_x26)(unaff_x21);
		//         goto LAB_00ddfa28;
		//       }
		//     }
		//     else if (*(short *)(unaff_x21 + 0x48) != -1) goto code_r0x00ddf968;
		// LAB_00ddfa14:
		//     unaff_x22 = (*unaff_x26)(unaff_x20,unaff_x21);
		//   } while( true );
		// }
	}
}
}
