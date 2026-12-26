// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4149 | Namespace: GooglePlayGames.OurUtils | Type: PlayGamesHelperObject
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.OurUtils
{
public class PlayGamesHelperObject : MonoBehaviour
{
	// Fields
	private static PlayGamesHelperObject instance; // 0x0
	private static bool sIsDummy; // 0x8
	private static List<Action> sQueue; // 0x10
	private List<Action> localQueue; // 0x18
	private static bool sQueueEmpty; // 0x18
	private static List<Action<bool>> sPauseCallbackList; // 0x20
	private static List<Action<bool>> sFocusCallbackList; // 0x28

	// Methods

	// RVA: 0x6E1A10
	public static void CreateObject() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$CreateObject @ 0x6E1A10
		// // public static void CreateObject() { }
		//
		// void FUN_006e1a10(long param_1)
		//
		// {
		//   undefined1 in_ZR;
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     if ((bool)in_ZR) {
		//       return;
		//     }
		//     plVar1 = (long *)FUN_00783a9c(param_1);
		//     if (plVar1 != (long *)0x0) {
		//       if (*plVar1 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//     }
		//     lVar3 = FUN_0053dd1c();
		//     in_ZR = param_1 == lVar3;
		//     param_1 = lVar3;
		//   } while( true );
		// }
	}

	// RVA: 0x6E1C14
	public void Awake() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$Awake @ 0x6E1C14
		// // public void Awake() { }
		//
		// long FUN_006e1c14(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x8f8));
		//   *(undefined1 *)(unaff_x20 + 0xacb) = 1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01431b60);
		//   FUN_006f7784(lVar1,0);
		//   *(undefined4 *)(lVar1 + 0x10) = 0;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar1 + 0x20) = unaff_x19;
		//   return lVar1;
		// }
	}

	// RVA: 0x6E1C90
	public void OnDisable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$OnDisable @ 0x6E1C90
		// // public void OnDisable() { }
		//
		// void FUN_006e1c90(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6E1D60
	public static void RunCoroutine(IEnumerator action) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$RunCoroutine @ 0x6E1D60
		// // public static void RunCoroutine(IEnumerator action) { }
		//
		// void FUN_006e1d60(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   FUN_006e1ca0(param_2,param_3,param_1);
		//   return;
		// }
	}

	// RVA: 0x6E044C
	public static void RunOnGameThread(Action action) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$RunOnGameThread @ 0x6E044C
		// // public static void RunOnGameThread(Action action) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x006e07c4) */
		// /* WARNING: Removing unreachable block (ram,0x006e06bc) */
		//
		// void FUN_006e044c(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long *param_5)
		//
		// {
		//   char cVar1;
		//   byte bVar2;
		//   uint uVar3;
		//   int iVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   uint uVar8;
		//   undefined8 uVar9;
		//   ulong uVar10;
		//   long lVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//
		//   if ((DAT_014c8ac3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01444e80);
		//     DAT_014c8ac3 = 1;
		//   }
		//   lVar12 = param_5[0x6c];
		//   uVar9 = (**(code **)(*param_5 + 0x1d8))(param_5,*(undefined8 *)(*param_5 + 0x1e0));
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714348(lVar12,uVar9,0);
		//   lVar12 = FUN_006e0904(param_5);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar10 = FUN_00a88040(lVar12,0);
		//   if ((uVar10 & 1) == 0) {
		//     lVar12 = FUN_0070ed34(0);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e7c0(lVar12,0);
		//     if (iVar4 == 7) {
		//       lVar12 = FUN_006dad48(param_5);
		//       if ((lVar12 == 0) &&
		//          (lVar12 = (**(code **)(*param_5 + 0x188))(param_5,*(undefined8 *)(*param_5 + 400)),
		//          lVar12 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar5 = FUN_00723d74(lVar12,0);
		//       uVar6 = FUN_00723e54(lVar12,0);
		//       uVar7 = FUN_00723af4(lVar12,0);
		//       if ((char)param_5[8] != '\0') {
		//         FUN_00723de0(lVar12,*(undefined4 *)((long)param_5 + 0x44),0);
		//         FUN_00723ec0(lVar12,(int)param_5[9],0);
		//         FUN_00723b60(lVar12,*(undefined4 *)((long)param_5 + 0x4c),0);
		//       }
		//       uVar9 = (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//       lVar14 = param_5[0x6c];
		//       if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_006dae58();
		//       uVar8 = FUN_006daec0();
		//       bVar2 = FUN_006daf28();
		//       FUN_00716498(uVar9,param_2,param_3,param_4,lVar12,lVar14,uVar3 & 1,uVar8 & 1,
		//                    bVar2 & 1 | *(char *)((long)param_5 + 0x201) != '\0',0,0);
		//       FUN_00723de0(lVar12,uVar5,0);
		//       FUN_00723ec0(lVar12,uVar6,0);
		//       FUN_00723b60(lVar12,uVar7,0);
		//       return;
		//     }
		//     return;
		//   }
		//   uVar9 = (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//   lVar12 = param_5[0x12];
		//   lVar13 = param_5[0x6c];
		//   uVar3 = (**(code **)(*param_5 + 0x4b8))(param_5,*(undefined8 *)(*param_5 + 0x4c0));
		//   lVar14 = param_5[0x6b];
		//   lVar11 = FUN_006dad48(param_5);
		//   if (lVar11 == 0) {
		//     lVar11 = (**(code **)(*param_5 + 0x188))(param_5,*(undefined8 *)(*param_5 + 400));
		//   }
		//   FUN_006e0a44(uVar9,param_2,param_3,param_4,(int)lVar12,lVar13,uVar3 & 1,(int)lVar14,lVar11,
		//                (long)param_5 + 0x35d);
		//   cVar1 = *(char *)((long)param_5 + 0x35c);
		//   if (param_5[0x6c] != 0) {
		//     uVar9 = FUN_007139d4(param_5[0x6c],0);
		//     if (cVar1 != '\0') {
		//       if (((*(byte *)(*(long *)PTR_DAT_01448518 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01448518 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar12 = FUN_00bba8f0(uVar9,*(undefined8 *)PTR_DAT_01459718,0);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar9 = FUN_00bb5cb0(lVar12,0);
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x006e0624. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (**(code **)(*param_5 + 0x1e8))(param_5,uVar9,*(undefined8 *)(*param_5 + 0x1f0));
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E1E98
	public void Update() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$Update @ 0x6E1E98
		// // public void Update() { }
		//
		// undefined8 FUN_006e1e98(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   float fVar4;
		//   float fVar5;
		//
		//   if ((DAT_014c8ace & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01444c78);
		//     DAT_014c8ace = 1;
		//   }
		//   if (*(int *)(param_1 + 0x10) == 1) {
		//     fVar5 = *(float *)(param_1 + 0x40);
		//     *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
		//     fVar4 = (float)FUN_00bad878(0);
		//     fVar5 = fVar5 + fVar4;
		//     *(float *)(param_1 + 0x40) = fVar5;
		//   }
		//   else {
		//     if (*(int *)(param_1 + 0x10) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
		//     if (*(long *)(param_1 + 0x30) != 0) {
		//       FUN_00b4c4d8(*(undefined4 *)(param_1 + 0x28),*(long *)(param_1 + 0x30),
		//                    *(undefined8 *)PTR_DAT_0145e6f8);
		//     }
		//     *(undefined4 *)(param_1 + 0x40) = 0;
		//     if (*(long *)(param_1 + 0x20) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b4c4d8(0,*(long *)(param_1 + 0x20),*(undefined8 *)PTR_DAT_0145e6f8);
		//     fVar5 = *(float *)(param_1 + 0x40);
		//   }
		//   puVar1 = PTR_DAT_0145e6f8;
		//   lVar3 = *(long *)(param_1 + 0x20);
		//   if (fVar5 < *(float *)(param_1 + 0x28) + DAT_00f04c1c) {
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b4c4d8(fVar5 / *(float *)(param_1 + 0x28),lVar3,*(undefined8 *)PTR_DAT_0145e6f8);
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//     FUN_0074f328(uVar2,0);
		//     *(undefined8 *)(param_1 + 0x18) = uVar2;
		//     *(undefined4 *)(param_1 + 0x10) = 1;
		//     return 1;
		//   }
		//   if (lVar3 != 0) {
		//     FUN_00b4c4d8(0x3f800000,lVar3,*(undefined8 *)PTR_DAT_0145e6f8);
		//     if (*(long *)(param_1 + 0x38) != 0) {
		//       FUN_00b4c4d8(*(undefined4 *)(param_1 + 0x28),*(long *)(param_1 + 0x38),*(undefined8 *)puVar1);
		//       return 0;
		//     }
		//     return 0;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E2104
	public void OnApplicationFocus(bool focused) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$OnApplicationFocus @ 0x6E2104
		// // public void OnApplicationFocus(bool focused) { }
		//
		// void FUN_006e2104(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0x6E23B4
	public void OnApplicationPause(bool paused) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$OnApplicationPause @ 0x6E23B4
		// // public void OnApplicationPause(bool paused) { }
		//
		// void FUN_006e23b4(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined1 in_w8;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0xad3) = in_w8;
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_00940b60(uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01439f28);
		// }
	}

	// RVA: 0x6E2664
	public static void AddFocusCallback(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$AddFocusCallback @ 0x6E2664
		// // public static void AddFocusCallback(Action<bool> callback) { }
		//
		// void FUN_006e2664(undefined4 *param_1)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x19 + 0xad7) = 1;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_00711f98(0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00713250(lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6E2754
	public static bool RemoveFocusCallback(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$RemoveFocusCallback @ 0x6E2754
		// // public static bool RemoveFocusCallback(Action<bool> callback) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x006e28b0) */
		// /* WARNING: Removing unreachable block (ram,0x006e27a4) */
		//
		// void FUN_006e2754(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   byte bVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   long lVar7;
		//   code *in_x9;
		//   long *unaff_x20;
		//   long lVar8;
		//   undefined8 uVar9;
		//
		//   lVar7 = (*in_x9)();
		//   if (lVar7 != 0) {
		//     uVar2 = FUN_00723d74(lVar7,0);
		//     uVar3 = FUN_00723e54(lVar7,0);
		//     uVar4 = FUN_00723af4(lVar7,0);
		//     if ((char)unaff_x20[8] != '\0') {
		//       FUN_00723de0(lVar7,*(undefined4 *)((long)unaff_x20 + 0x44),0);
		//       FUN_00723ec0(lVar7,(int)unaff_x20[9],0);
		//       FUN_00723b60(lVar7,*(undefined4 *)((long)unaff_x20 + 0x4c),0);
		//     }
		//     uVar9 = (**(code **)(*unaff_x20 + 0x3d8))();
		//     lVar8 = unaff_x20[0x3b];
		//     if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar5 = FUN_006dae58();
		//     uVar6 = FUN_006daec0();
		//     bVar1 = FUN_006daf28();
		//     FUN_00716498(uVar9,param_2,param_3,param_4,lVar7,lVar8,uVar5 & 1,uVar6 & 1,
		//                  bVar1 & 1 | *(char *)((long)unaff_x20 + 0x201) != '\0',
		//                  (char)unaff_x20[0x5a] != '\0',0);
		//     FUN_00723de0(lVar7,uVar2,0);
		//     FUN_00723ec0(lVar7,uVar3,0);
		//     FUN_00723b60(lVar7,uVar4,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E27E0
	public static void AddPauseCallback(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$AddPauseCallback @ 0x6E27E0
		// // public static void AddPauseCallback(Action<bool> callback) { }
		//
		// void FUN_006e27e0(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E28D0
	public static bool RemovePauseCallback(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$RemovePauseCallback @ 0x6E28D0
		// // public static bool RemovePauseCallback(Action<bool> callback) { }
		//
		// void FUN_006e28d0(void)
		//
		// {
		//   FUN_00716498(0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E1BA4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$.ctor @ 0x6E1BA4
		// // public void .ctor() { }
		//
		// void FUN_006e1ba4(void)
		//
		// {
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//
		//   *(undefined4 *)(unaff_x20 + 0x10) = 0;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(unaff_x20 + 0x20) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0x6E295C
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject$$.cctor @ 0x6E295C
		// // private static void .cctor() { }
		//
		// void FUN_006e295c(void)
		//
		// {
		//   FUN_00716498();
		//   FUN_00723de0();
		//   FUN_00723ec0();
		//   FUN_00723b60();
		//   return;
		// }
	}
}
}
