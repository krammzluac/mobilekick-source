// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4241 | Namespace: UnityStandardAssets.Effects | Type: ExplosionFireAndDebris
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
public class ExplosionFireAndDebris : MonoBehaviour
{
	// Fields
	public Transform[] debrisPrefabs; // 0x18
	public Transform firePrefab; // 0x20
	public int numDebrisPieces; // 0x28
	public int numFires; // 0x2C

	// Methods

	[IteratorStateMachineAttribute]
	// RVA: 0xDDE6F8
	private IEnumerator Start() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris$$Start @ 0xDDE6F8
		// // private IEnumerator Start() { }
		//
		// undefined8 FUN_00dde6f8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//
		//   lVar1 = FUN_00540c0c(param_2,0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   puVar2 = (undefined8 *)FUN_0052cdd0(lVar1);
		//   return *puVar2;
		// }
	}

	// RVA: 0xDDE798
	private void AddFire(Transform t, Vector3 pos, Vector3 normal) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris$$AddFire @ 0xDDE798
		// // private void AddFire(Transform t, Vector3 pos, Vector3 normal) { }
		//
		// undefined8 FUN_00dde798(code *param_1)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   int in_w8;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   UNRECOVERED_JUMPTABLE = param_1;
		//   if (in_w8 == -1) {
		//     FUN_005011d8();
		//   }
		//   uVar2 = FUN_00536414();
		//   UNRECOVERED_JUMPTABLE_00 = UNRECOVERED_JUMPTABLE;
		//   if ((uVar2 & 1) == 0) {
		//     if (*(char *)(unaff_x23 + 0x4a) == '\x01') {
		// LAB_00ddea8c:
		//                     /* WARNING: Could not recover jumptable at 0x00ddeab8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar4 = (*UNRECOVERED_JUMPTABLE)();
		//       return uVar4;
		//     }
		//   }
		//   else if ((*(short *)(unaff_x23 + 0x48) != -1) &&
		//           (((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) &&
		//            (*(long *)(unaff_x21 + 0x18) != 0)))) {
		//     if (unaff_x22 == (long *)0x0) goto LAB_00ddea8c;
		//     if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) {
		//       return 0;
		//     }
		//     uVar2 = FUN_00536400();
		//     FUN_0053647c();
		//     uVar3 = FUN_004e9ad8();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//       if ((uVar3 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c();
		//         lVar7 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00ddebb8;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// LAB_00ddebb8:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//     else {
		//       if ((uVar3 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00ddeb80;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// LAB_00ddeb80:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddeaec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//   return uVar4;
		// }
	}

	// RVA: 0xDDE924
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris$$.ctor @ 0xDDE924
		// // public void .ctor() { }
		//
		// undefined8 FUN_00dde924(void)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   uint in_w8;
		//   long lVar7;
		//   long in_x9;
		//   int *piVar8;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   code *pcVar9;
		//
		// code_r0x00dde924:
		//   puVar3 = (undefined8 *)(in_x9 + (ulong)in_w8 * 0x10 + 0x128);
		// LAB_00dde92c:
		//   uVar4 = (*(code *)*puVar3)(unaff_x22);
		// LAB_00ddea48:
		//   do {
		//     while( true ) {
		//       unaff_x27 = unaff_x27 + 1;
		//       if (unaff_x27 == unaff_x26) {
		//         return uVar4;
		//       }
		//       lVar7 = *(long *)(unaff_x25 + unaff_x27 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) != '\x01') goto LAB_00ddea30;
		// LAB_00ddea1c:
		//       uVar4 = (*pcVar9)();
		//     }
		//     if ((*(short *)(lVar2 + 0x48) != -1) &&
		//        (((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x21 + 0x18) != 0)))) {
		//       if (unaff_x22 == (long *)0x0) goto LAB_00ddea1c;
		//       if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto LAB_00ddea48;
		//       uVar5 = FUN_00536400(lVar2);
		//       FUN_0053647c(lVar2);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar1 = *(ushort *)(lVar2 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         pcVar9 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x22;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00dde8f0;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x22);
		// LAB_00dde8f0:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar4 = (*pcVar9)(unaff_x22);
		//       goto LAB_00ddea48;
		//     }
		// LAB_00ddea30:
		//     uVar4 = (*pcVar9)(unaff_x22);
		//   } while( true );
		//   lVar2 = FUN_0053647c(lVar2);
		//   in_x9 = *unaff_x22;
		//   if ((ulong)*(ushort *)(in_x9 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar8 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == lVar2) {
		//         in_w8 = *piVar8 + (uint)uVar1;
		//         goto code_r0x00dde924;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar5 < *(ushort *)(in_x9 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar2,(ulong)uVar1);
		//   goto LAB_00dde92c;
		// }
	}
}
}
