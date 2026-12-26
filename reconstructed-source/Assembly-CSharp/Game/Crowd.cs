// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3833 | Namespace: (global) | Type: Crowd
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Crowd : MonoBehaviour
{
	// Fields
	private static List<GameObject> _objects; // 0x0
	public float scale; // 0x18
	public float lookAngle; // 0x1C
	public string meshObjName; // 0x20
	public CrowdDirection direction; // 0x28
	public int startDirection; // 0x2C
	public GameObject[] objects; // 0x30
	public Material[] mats; // 0x38

	// Methods

	// RVA: 0x7217C0
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Crowd$$Awake @ 0x7217C0
		// // void Crowd__Awake (Crowd_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_007217c0(void)
		//
		// {
		//   uint uVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   undefined4 *puVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined4 in_w8;
		//   uint uVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x22;
		//   long unaff_x23;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack000000000000000c = in_w8;
		//   while( true ) {
		//     uVar3 = uStack000000000000000c;
		//     uVar1 = (int)unaff_x23 + 1;
		//     uVar7 = (uint)*(undefined8 *)(unaff_x19 + 0x18);
		//     if ((int)uVar7 <= (int)uVar1) break;
		//     unaff_x23 = (long)(int)uVar1;
		//     if (uVar7 <= uVar1) {
		//       uVar6 = FUN_0051f84c();
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar5 = *(long *)(unaff_x19 + unaff_x23 * 8 + 0x20);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar5 + 0x10) == 3) {
		//       FUN_004e1608(*(undefined8 *)(lVar5 + 0x18),*unaff_x22);
		//     }
		//     else if (*(int *)(lVar5 + 0x10) == 5) {
		//       puVar4 = (undefined4 *)FUN_004e1608(*(undefined8 *)(lVar5 + 0x18),*unaff_x22);
		//       uStack000000000000000c = *puVar4;
		//     }
		//   }
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack000000000000001c = uVar3;
		//   FUN_00724830();
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar5 = *(long *)puVar2;
		//   }
		//   lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = *(long *)(lVar5 + 0x10);
		//   uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143c2c8);
		//   FUN_0071c8d8(0,0,0,0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar5,uVar6);
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar5 = *(long *)puVar2;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x721864
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Crowd$$Start @ 0x721864
		// // void Crowd__Start (Crowd_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00721864(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x21;
		//
		//   FUN_0052c8f8();
		//   FUN_0071c8d8();
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10();
		//   puVar1 = PTR_DAT_0143e520;
		//   lVar2 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar2 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x721FF8
	private float GetBoundsLength(Bounds bounds) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Crowd$$GetBoundsLength @ 0x721FF8
		// // float Crowd__GetBoundsLength (Crowd_o* __this, UnityEngine_Bounds_o bounds, const MethodInfo* method);
		//
		// void FUN_00721ff8(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x7218D0
	private void CreateAudiences() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Crowd$$CreateAudiences @ 0x7218D0
		// // void Crowd__CreateAudiences (Crowd_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_007218d0(undefined4 *param_1)
		//
		// {
		//   return *param_1;
		// }
	}

	// RVA: 0x7220A8
	public static void DestroyObjects() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Crowd$$DestroyObjects @ 0x7220A8
		// // void Crowd__DestroyObjects (const MethodInfo* method);
		//
		// void FUN_007220a8(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   UNRECOVERED_JUMPTABLE =
		//        (code *)FUN_00554b40("UnityEngine.GUISettings::Internal_GetCursorFlashSpeed()");
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98("UnityEngine.GUISettings::Internal_GetCursorFlashSpeed()");
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x19 + 0xec0) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x007220e4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x722364
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Crowd$$.ctor @ 0x722364
		// // void Crowd___ctor (Crowd_o* __this, const MethodInfo* method);
		//
		// void FUN_00722364(code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x20;
		//
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     uVar1 = FUN_0051ff98("UnityEngine.GUIStyle::SetDefaultFont(UnityEngine.Font)");
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(code **)(unaff_x20 + 0xf98) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x007223a0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
