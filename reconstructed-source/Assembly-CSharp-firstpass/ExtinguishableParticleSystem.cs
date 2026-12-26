// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4245 | Namespace: UnityStandardAssets.Effects | Type: ExtinguishableParticleSystem
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityStandardAssets.Effects
{
public class ExtinguishableParticleSystem : MonoBehaviour
{
	// Fields
	public float multiplier; // 0x18
	private ParticleSystem[] m_Systems; // 0x20

	// Methods

	// RVA: 0xDDF534
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExtinguishableParticleSystem$$Start @ 0xDDF534
		// // private void Start() { }
		//
		// void FUN_00ddf534(void)
		//
		// {
		//   undefined1 unaff_w22;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00ddf558. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(unaff_w22);
		//   return;
		// }
	}

	// RVA: 0xDDF58C
	public void Extinguish() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExtinguishableParticleSystem$$Extinguish @ 0xDDF58C
		// // public void Extinguish() { }
		//
		// void FUN_00ddf58c(ulong param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long lVar3;
		//   ulong uVar4;
		//   int *piVar5;
		//   long *unaff_x20;
		//   uint unaff_w23;
		//
		//   if ((param_1 & 1) == 0) {
		//     UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x20 + (ulong)unaff_w23 * 0x10 + 0x128);
		//   }
		//   else {
		//     lVar1 = FUN_0053647c();
		//     lVar3 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar5 + -2) == lVar1) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + unaff_w23) * 0x10 + 0x128);
		//           goto LAB_00ddf658;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar5 = piVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00ddf658:
		//     UNRECOVERED_JUMPTABLE = (code *)*puVar2;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddf584. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDDF628
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExtinguishableParticleSystem$$.ctor @ 0xDDF628
		// // public void .ctor() { }
		//
		// void FUN_00ddf628(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104();
		//                     /* WARNING: Could not recover jumptable at 0x00ddf584. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}
}
}
