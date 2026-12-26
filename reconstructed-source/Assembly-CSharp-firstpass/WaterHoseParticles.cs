// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4250 | Namespace: UnityStandardAssets.Effects | Type: WaterHoseParticles
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
public class WaterHoseParticles : MonoBehaviour
{
	// Fields
	public static float lastSoundTime; // 0x0
	public float force; // 0x18
	private ParticleCollisionEvent[] m_CollisionEvents; // 0x20
	private ParticleSystem m_ParticleSystem; // 0x28

	// Methods

	// RVA: 0xDDFC9C
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] WaterHoseParticles$$Start @ 0xDDFC9C
		// // private void Start() { }
		//
		// undefined8 FUN_00ddfc9c(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x21;
		//   undefined8 uVar9;
		//   long unaff_x25;
		//   long lVar10;
		//   long lVar11;
		//   code *pcVar12;
		//
		//   lVar10 = *(long *)(unaff_x25 + 0x18);
		//   if (lVar10 == 0) {
		//     uVar9 = 0;
		//   }
		//   else {
		//     uVar9 = 0;
		//     lVar11 = 0;
		//     do {
		//       lVar7 = *(long *)(unaff_x25 + lVar11 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar7 + 0x20);
		//       lVar3 = *(long *)(lVar7 + 0x28);
		//       pcVar12 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar3 + 0x48) == -1) {
		//         FUN_005011d8(lVar3);
		//       }
		//       uVar5 = FUN_00536414(lVar3);
		//       if ((uVar5 & 1) == 0) {
		//         if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// LAB_00ddff40:
		//           uVar9 = (*pcVar12)();
		//           goto LAB_00ddff6c;
		//         }
		// LAB_00ddff54:
		//         uVar9 = (*pcVar12)(plVar1);
		//       }
		//       else {
		//         if ((*(short *)(lVar3 + 0x48) == -1) ||
		//            (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x21 + 0x18) == 0)))) goto LAB_00ddff54;
		//         if (plVar1 == (long *)0x0) goto LAB_00ddff40;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar5 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar6 = FUN_004e9ad8();
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar6 & 1) != 0) {
		//               lVar3 = FUN_0053647c(lVar3);
		//               lVar7 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == lVar3) {
		//                     puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto LAB_00ddfe50;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar4 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00ddfe50:
		//               uVar9 = (*(code *)*puVar4)(plVar1);
		//               goto LAB_00ddff6c;
		//             }
		//             pcVar12 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar6 & 1) == 0) {
		//               uVar9 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar7 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00ddfe14;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78(plVar1);
		// LAB_00ddfe14:
		//               uVar9 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puVar4 = (undefined8 *)FUN_00501104(uVar9,lVar3);
		//             pcVar12 = (code *)*puVar4;
		//           }
		//           uVar9 = (*pcVar12)(plVar1);
		//         }
		//       }
		// LAB_00ddff6c:
		//       lVar11 = lVar11 + 1;
		//     } while (lVar11 != lVar10);
		//   }
		//   return uVar9;
		// }
	}

	// RVA: 0xDDFCF4
	private void OnParticleCollision(GameObject other) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] WaterHoseParticles$$OnParticleCollision @ 0xDDFCF4
		// // private void OnParticleCollision(GameObject other) { }
		//
		// undefined8 FUN_00ddfcf4(ulong param_1)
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
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (((param_1 & 1) == 0) && (*(long *)(unaff_x21 + 0x18) != 0)) {
		//     if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x00ddffdc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//       return uVar4;
		//     }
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
		//               goto LAB_00de00dc;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// LAB_00de00dc:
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
		//               goto LAB_00de00a4;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// LAB_00de00a4:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00de0010. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//   return uVar4;
		// }
	}

	// RVA: 0xDDFFCC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] WaterHoseParticles$$.ctor @ 0xDDFFCC
		// // public void .ctor() { }
		//
		// void FUN_00ddffcc(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00ddffdc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
}
