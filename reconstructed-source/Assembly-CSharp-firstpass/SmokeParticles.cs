// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4249 | Namespace: UnityStandardAssets.Effects | Type: SmokeParticles
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
public class SmokeParticles : MonoBehaviour
{
	// Fields
	public AudioClip[] extinguishSounds; // 0x18

	// Methods

	// RVA: 0xDDFB98
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SmokeParticles$$Start @ 0xDDFB98
		// // private void Start() { }
		//
		// void FUN_00ddfb98(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 uStack0000000000000018;
		//
		//   uStack0000000000000018 = param_1;
		//   if ((DAT_014f3a85 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01430648);
		//     DAT_014f3a85 = 1;
		//   }
		//   in_stack_00000010 = 0;
		//   in_stack_00000008 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01460400,&stack0x00000018);
		//   FUN_00540b54(param_2,&stack0x00000008,param_3,param_4);
		//   return;
		// }
	}

	// RVA: 0xDDFC94
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] SmokeParticles$$.ctor @ 0xDDFC94
		// // public void .ctor() { }
		//
		// undefined8 FUN_00ddfc94(undefined8 param_1,undefined8 param_2)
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
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (unaff_x25 != 0) {
		//     lVar10 = *(long *)(unaff_x25 + 0x18);
		//     if (lVar10 == 0) {
		//       return 0;
		//     }
		//     uVar9 = 0;
		//     lVar11 = 0;
		//     do {
		//       lVar7 = *(long *)(unaff_x25 + lVar11 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar7 + 0x20);
		//       lVar3 = *(long *)(lVar7 + 0x28);
		//       UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar3 + 0x48) == -1) {
		//         FUN_005011d8(lVar3);
		//       }
		//       uVar5 = FUN_00536414(lVar3);
		//       if ((uVar5 & 1) == 0) {
		//         if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// LAB_00ddff40:
		//           uVar9 = (*UNRECOVERED_JUMPTABLE_00)(param_2);
		//           goto LAB_00ddff6c;
		//         }
		// LAB_00ddff54:
		//         uVar9 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2);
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
		//               uVar9 = (*(code *)*puVar4)(plVar1,param_2);
		//               goto LAB_00ddff6c;
		//             }
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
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
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar4;
		//           }
		//           uVar9 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2);
		//         }
		//       }
		// LAB_00ddff6c:
		//       lVar11 = lVar11 + 1;
		//       if (lVar11 == lVar10) {
		//         return uVar9;
		//       }
		//     } while( true );
		//   }
		//   plVar1 = *(long **)(unaff_x21 + 0x20);
		//   lVar10 = *(long *)(unaff_x21 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(unaff_x21 + 0x10);
		//   if (*(short *)(lVar10 + 0x48) == -1) {
		//     FUN_005011d8(lVar10);
		//   }
		//   uVar5 = FUN_00536414(lVar10);
		//   if ((uVar5 & 1) == 0) {
		//     if (*(char *)(lVar10 + 0x4a) == '\x01') {
		// LAB_00ddffb0:
		//                     /* WARNING: Could not recover jumptable at 0x00ddffdc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar9 = (*UNRECOVERED_JUMPTABLE_00)(param_2);
		//       return uVar9;
		//     }
		//   }
		//   else if (((*(short *)(lVar10 + 0x48) != -1) &&
		//            ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(unaff_x21 + 0x18) != 0)) {
		//     if (plVar1 == (long *)0x0) goto LAB_00ddffb0;
		//     if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//       return 0;
		//     }
		//     uVar5 = FUN_00536400(lVar10);
		//     FUN_0053647c(lVar10);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) == 0) {
		//       uVar2 = *(ushort *)(lVar10 + 0x48);
		//       if ((uVar6 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//       }
		//       else {
		//         lVar10 = FUN_0053647c(lVar10);
		//         lVar11 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar8 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar10) {
		//               puVar4 = (undefined8 *)(lVar11 + (ulong)(*piVar8 + (uint)uVar2) * 0x10 + 0x128);
		//               goto LAB_00de00dc;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar5 < *(ushort *)(lVar11 + 0x11e));
		//         }
		//         puVar4 = (undefined8 *)FUN_004ebb78(plVar1,lVar10,(ulong)uVar2);
		// LAB_00de00dc:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar4;
		//       }
		//     }
		//     else {
		//       if ((uVar6 & 1) == 0) {
		//         uVar9 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar10 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar11 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar8 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(lVar10 + 0x18)) {
		//               lVar11 = lVar11 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar10 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00de00a4;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar5 < *(ushort *)(lVar11 + 0x11e));
		//         }
		//         lVar11 = FUN_004ebb78(plVar1);
		// LAB_00de00a4:
		//         uVar9 = *(undefined8 *)(lVar11 + 8);
		//       }
		//       puVar4 = (undefined8 *)FUN_00501104(uVar9,lVar10);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar4;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00de0010. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar9 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2);
		//   return uVar9;
		// }
	}
}
}
