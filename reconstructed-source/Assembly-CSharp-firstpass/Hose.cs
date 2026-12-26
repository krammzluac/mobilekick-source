// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4247 | Namespace: UnityStandardAssets.Effects | Type: Hose
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
public class Hose : MonoBehaviour
{
	// Fields
	public float maxPower; // 0x18
	public float minPower; // 0x1C
	public float changeSpeed; // 0x20
	public ParticleSystem[] hoseWaterSystems; // 0x28
	public Renderer systemRenderer; // 0x30
	private float m_Power; // 0x38

	// Methods

	// RVA: 0xDDF978
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Hose$$Update @ 0xDDF978
		// // private void Update() { }
		//
		// undefined8 FUN_00ddf978(void)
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
		// code_r0x00ddf978:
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
		//     else if ((*(short *)(unaff_x21 + 0x48) != -1) &&
		//             ((unaff_x20 == (long *)0x0 || ((*(byte *)(*unaff_x20 + 0x109) & 1) == 0))))
		//     goto code_r0x00ddf978;
		// LAB_00ddfa14:
		//     unaff_x22 = (*unaff_x26)(unaff_x20,unaff_x21);
		//   } while( true );
		// }
	}

	// RVA: 0xDDFB68
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Hose$$.ctor @ 0xDDFB68
		// // public void .ctor() { }
		//
		// void FUN_00ddfb68(undefined8 param_1,undefined8 param_2,undefined8 param_3,
		//                  code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00ddfab8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(param_2,param_1);
		//   return;
		// }
	}
}
}
