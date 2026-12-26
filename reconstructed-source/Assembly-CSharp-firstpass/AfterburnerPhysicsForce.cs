// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4240 | Namespace: UnityStandardAssets.Effects | Type: AfterburnerPhysicsForce
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
[RequireComponent]
public class AfterburnerPhysicsForce : MonoBehaviour
{
	// Fields
	public float effectAngle; // 0x18
	public float effectWidth; // 0x1C
	public float effectDistance; // 0x20
	public float force; // 0x24
	private Collider[] m_Cols; // 0x28
	private SphereCollider m_Sphere; // 0x30

	// Methods

	// RVA: 0xDDD9A0
	private void OnEnable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AfterburnerPhysicsForce$$OnEnable @ 0xDDD9A0
		// // private void OnEnable() { }
		//
		// undefined8 FUN_00ddd9a0(long param_1)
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
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *unaff_x27;
		//
		//   do {
		//     FUN_005011d8(param_1);
		//     param_1 = unaff_x22;
		//     do {
		//       uVar4 = FUN_00536414(param_1);
		//       if ((uVar4 & 1) == 0) {
		//         if (*(char *)(param_1 + 0x4a) == '\x01') {
		// LAB_00ddda58:
		//           unaff_x23 = (*unaff_x27)(unaff_w19,param_1);
		//           goto LAB_00ddda7c;
		//         }
		// LAB_00ddda68:
		//         unaff_x23 = (*unaff_x27)(unaff_x21,unaff_w19,param_1);
		//       }
		//       else {
		//         if ((*(short *)(param_1 + 0x48) == -1) ||
		//            (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00ddda68;
		//         if (unaff_x21 == (long *)0x0) goto LAB_00ddda58;
		//         if ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(param_1);
		//           FUN_0053647c(param_1);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(param_1 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(param_1);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto LAB_00ddd96c;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// LAB_00ddd96c:
		//               unaff_x23 = (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3[1]);
		//               goto LAB_00ddda7c;
		//             }
		//             lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//             pcVar8 = *(code **)(lVar6 + 0x128);
		//             puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(param_1 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(param_1 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(param_1 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00ddd934;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddd934:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,param_1);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           unaff_x23 = (*pcVar8)(unaff_x21,unaff_w19,puVar3);
		//         }
		//       }
		// LAB_00ddda7c:
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return unaff_x23;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       param_1 = *(long *)(lVar6 + 0x28);
		//       unaff_x27 = *(code **)(lVar6 + 0x10);
		//       unaff_x22 = param_1;
		//     } while (*(short *)(param_1 + 0x48) != -1);
		//   } while( true );
		// }
	}

	// RVA: 0xDDDA38
	private void FixedUpdate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AfterburnerPhysicsForce$$FixedUpdate @ 0xDDDA38
		// // private void FixedUpdate() { }
		//
		// undefined8 FUN_00ddda38(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined1 in_CY;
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
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x00ddda38:
		//   in_x11 = in_x11 + 4;
		//   if (!(bool)in_CY) goto LAB_00ddda24;
		// LAB_00ddda40:
		//   lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddd934:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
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
		//   if ((uVar5 & 1) == 0) {
		//     uVar2 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//     goto LAB_00ddd938;
		//   }
		//   param_1 = *unaff_x21;
		//   param_3 = *(long *)(unaff_x22 + 0x18);
		//   param_4 = (uint)*(ushort *)(unaff_x22 + 0x48);
		//   in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//   if (in_x9 == 0) goto LAB_00ddda40;
		//   in_x10 = 0;
		//   in_x11 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		// LAB_00ddda24:
		//   if (*(long *)(in_x11 + -2) != param_3) {
		//     in_x10 = in_x10 + 1;
		//     in_CY = in_x9 <= in_x10;
		//     goto code_r0x00ddda38;
		//   }
		//   lVar6 = param_1 + (ulong)(*in_x11 + param_4) * 0x10 + 0x128;
		//   goto LAB_00ddd934;
		// }
	}

	// RVA: 0xDDE054
	private void OnDrawGizmosSelected() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AfterburnerPhysicsForce$$OnDrawGizmosSelected @ 0xDDE054
		// // private void OnDrawGizmosSelected() { }
		//
		// void FUN_00dde054(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00dde064. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDDE6E4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AfterburnerPhysicsForce$$.ctor @ 0xDDE6E4
		// // public void .ctor() { }
		//
		// void FUN_00dde6e4(void)
		//
		// {
		//   return;
		// }
	}
}
}
