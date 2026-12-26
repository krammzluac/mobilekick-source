// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3975 | Namespace: GooglePlayGames | Type: PlayGamesPlatform
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public class PlayGamesPlatform : ISocialPlatform
{
	// Fields
	private static PlayGamesPlatform sInstance; // 0x0
	private static bool sNearbyInitializePending; // 0x8
	private static INearbyConnectionClient sNearbyConnectionClient; // 0x10
	private readonly PlayGamesClientConfiguration mConfiguration; // 0x10
	private PlayGamesLocalUser mLocalUser; // 0x40
	private IPlayGamesClient mClient; // 0x48
	private string mDefaultLbUi; // 0x50
	private Dictionary<string, string> mIdMap; // 0x58

	// Properties
	public static bool DebugLogEnabled { get; set; }
	public static PlayGamesPlatform Instance { get; }
	public static INearbyConnectionClient Nearby { get; }
	public IRealTimeMultiplayerClient RealTime { get; }
	public ITurnBasedMultiplayerClient TurnBased { get; }
	public ISavedGameClient SavedGame { get; }
	public IEventsClient Events { get; }
	public IVideoClient Video { get; }
	public ILocalUser localUser { get; }

	// Methods

	// RVA: 0x6E5E74
	internal void .ctor(IPlayGamesClient client) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$.ctor @ 0x6E5E74
		// // internal void .ctor(IPlayGamesClient client) { }
		//
		// void FUN_006e5e74(long param_1)
		//
		// {
		//   long unaff_x19;
		//   undefined8 uVar1;
		//
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x1e8);
		//   if (((*(byte *)(**(long **)(param_1 + 0x218) + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(**(long **)(param_1 + 0x218) + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00b9efa4(uVar1,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E5F64
	private void .ctor(PlayGamesClientConfiguration configuration) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$.ctor @ 0x6E5F64
		// // private void .ctor(PlayGamesClientConfiguration configuration) { }
		//
		// void FUN_006e5f64(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar1;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		//   FUN_00ba33bc(param_5,0);
		//   in_stack_00000020 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000024 = param_2;
		//   in_stack_00000028 = param_3;
		//   uStack000000000000002c = param_4;
		//   uVar1 = FUN_00ba33bc(&stack0x00000020,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   thunk_FUN_007248bc(uVar1);
		//   FUN_006de400();
		//   FUN_006f2e78(PTR_DAT_0142e218);
		//   return;
		// }
	}

	// RVA: 0x6E6044
	public static bool get_DebugLogEnabled() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_DebugLogEnabled @ 0x6E6044
		// // public static bool get_DebugLogEnabled() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E60A0
	public static void set_DebugLogEnabled(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$set_DebugLogEnabled @ 0x6E60A0
		// // public static void set_DebugLogEnabled(bool value) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E2B8C
	public static PlayGamesPlatform get_Instance() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_Instance @ 0x6E2B8C
		// // public static PlayGamesPlatform get_Instance() { }
		//
		// void FUN_006e2b8c(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long param_5)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   int iVar6;
		//
		//   if ((DAT_014c8adb & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01428ed0);
		//     DAT_014c8adb = 1;
		//   }
		//   if (*(char *)(param_5 + 0x368) != '\0') {
		//     iVar2 = FUN_006e2cb0(param_5);
		//     puVar1 = PTR_DAT_0142e218;
		//     if (0 < iVar2) {
		//       iVar6 = 0;
		//       do {
		//         plVar3 = (long *)FUN_006e2ce4(param_5,iVar6);
		//         lVar5 = *(long *)puVar1;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar4 = FUN_00b9efa4(plVar3,0,0);
		//         if ((uVar4 & 1) != 0) {
		//           if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           (**(code **)(*plVar3 + 0x178))
		//                     (param_1,param_2,param_3,param_4,plVar3,*(undefined8 *)(*plVar3 + 0x180));
		//         }
		//         iVar6 = iVar6 + 1;
		//       } while (iVar2 != iVar6);
		//     }
		//   }
		//   *(int *)(param_5 + 0x11c) = (int)param_1;
		//   *(int *)(param_5 + 0x120) = (int)param_2;
		//   *(int *)(param_5 + 0x124) = (int)param_3;
		//   *(int *)(param_5 + 0x128) = (int)param_4;
		//   return;
		// }
	}

	// RVA: 0x6E62C8
	public static INearbyConnectionClient get_Nearby() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_Nearby @ 0x6E62C8
		// // public static INearbyConnectionClient get_Nearby() { }
		//
		// undefined8
		// FUN_006e62c8(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//             undefined4 param_5)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long lVar6;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   float fVar7;
		//   float fVar8;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar5 = (**(code **)(param_1 + 0x188))();
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   uVar1 = FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000010 = (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar7 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_0071e644();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00ba3d2c(lVar6,0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_007191a0(lVar5,0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3d2c(lVar5,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   fVar8 = (float)FUN_00723c40();
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   uVar2 = FUN_00ba33cc(&stack0x00000010,0);
		//   FUN_00ba323c(0,uVar1,fVar7 - (fVar8 + (float)(iVar4 + iVar3)),uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return 0;
		// }
	}

	// RVA: 0x6E6598
	public IRealTimeMultiplayerClient get_RealTime() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_RealTime @ 0x6E6598
		// // public IRealTimeMultiplayerClient get_RealTime() { }
		//
		// void FUN_006e6598(void)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar6;
		//   long unaff_x21;
		//   long lVar7;
		//   long *unaff_x24;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//   undefined8 uVar13;
		//   undefined8 uVar14;
		//   float unaff_s9;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_006e5a4c();
		//   if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006daec0();
		//   FUN_006daf28();
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00716498();
		//   puVar1 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_006dae58();
		//   if ((uVar3 & 1) != 0) {
		//     if (unaff_x19[0x6b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(long **)(unaff_x19[0x6b] + 0x430) = unaff_x19;
		//   }
		//   uVar3 = FUN_006e5e3c();
		//   if ((uVar3 & 1) != 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_006dc8c4();
		//     if ((uVar3 & 1) == 0) {
		//       if (unaff_x20 != 0) {
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//         fVar9 = (float)FUN_00717924();
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar4 = FUN_0071e644();
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar2 = FUN_00ba3be8(lVar4,0);
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         fVar10 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         in_stack_00000018 = unaff_s10;
		//         fVar11 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         fVar12 = (float)FUN_00717990();
		//         uVar13 = FUN_00717924();
		//         uVar14 = FUN_00717990();
		//         FUN_00ba323c((fVar8 - fVar9) - (float)iVar2,fVar10 + (fVar11 - fVar12) * 0.5,uVar13,uVar14);
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_006dae58();
		//         FUN_006daec0();
		//         FUN_006daf28();
		//         unaff_s9 = 0.0;
		//         unaff_s10 = 0;
		//         unaff_s11 = 0;
		//         FUN_00719230(0);
		//       }
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_006dae58();
		//       if ((uVar3 & 1) != 0) {
		//         plVar6 = (long *)unaff_x19[0x3d];
		//         if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar6 + 0x1b8))(plVar6,*(undefined8 *)(*plVar6 + 0x1c0));
		//         if ((uVar3 & 1) == 0) {
		//           in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//           fStack0000000000000014 = unaff_s9;
		//           in_stack_00000018 = unaff_s10;
		//           uStack000000000000001c = unaff_s11;
		//           fVar9 = (float)FUN_00ba3280(&stack0x00000010,0);
		//           in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//           fStack0000000000000014 = unaff_s9;
		//           in_stack_00000018 = unaff_s10;
		//           uStack000000000000001c = unaff_s11;
		//           fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//           in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//           fStack0000000000000014 = unaff_s9;
		//           in_stack_00000018 = unaff_s10;
		//           uStack000000000000001c = unaff_s11;
		//           uVar3 = FUN_00ba3290(&stack0x00000010,0);
		//           lVar4 = FUN_006de400();
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           if (*(char *)(lVar4 + 0x3f9) == '\0') {
		//             fVar9 = fVar9 + fVar8;
		//           }
		//           else {
		//             in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//             fStack0000000000000014 = unaff_s9;
		//             in_stack_00000018 = unaff_s10;
		//             uStack000000000000001c = unaff_s11;
		//             fVar9 = (float)FUN_00ba3280(&stack0x00000010,0);
		//             plVar6 = (long *)unaff_x19[0x3d];
		//             if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             in_stack_00000010 =
		//                  (**(code **)(*plVar6 + 0x3d8))(plVar6,*(undefined8 *)(*plVar6 + 0x3e0));
		//             fStack0000000000000014 = unaff_s9;
		//             in_stack_00000018 = unaff_s10;
		//             uStack000000000000001c = unaff_s11;
		//             fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//             fVar9 = fVar9 - fVar8;
		//           }
		//           plVar6 = (long *)unaff_x19[0x3d];
		//           if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           in_stack_00000010 =
		//                (**(code **)(*plVar6 + 0x3d8))(plVar6,*(undefined8 *)(*plVar6 + 0x3e0));
		//           fStack0000000000000014 = unaff_s9;
		//           in_stack_00000018 = unaff_s10;
		//           uStack000000000000001c = unaff_s11;
		//           fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//           iVar2 = FUN_00ba8208(0);
		//           fVar8 = (float)uVar3 + fVar8;
		//           fVar10 = (float)iVar2;
		//           if (fVar8 != fVar10 && fVar8 < fVar10 == (NAN(fVar8) || NAN(fVar10))) {
		//             in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//             fStack0000000000000014 = fVar10;
		//             in_stack_00000018 = unaff_s10;
		//             uStack000000000000001c = unaff_s11;
		//             fVar8 = (float)FUN_00ba3290(&stack0x00000010,0);
		//             plVar6 = (long *)unaff_x19[0x3d];
		//             if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             in_stack_00000010 =
		//                  (**(code **)(*plVar6 + 0x3d8))(plVar6,*(undefined8 *)(*plVar6 + 0x3e0));
		//             fStack0000000000000014 = fVar10;
		//             in_stack_00000018 = unaff_s10;
		//             uStack000000000000001c = unaff_s11;
		//             fVar11 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//             in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//             fStack0000000000000014 = fVar10;
		//             in_stack_00000018 = unaff_s10;
		//             uStack000000000000001c = unaff_s11;
		//             fVar10 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//             uVar3 = (ulong)(uint)((fVar8 - fVar11) + fVar10);
		//           }
		//           lVar4 = unaff_x19[0x3d];
		//           if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar5 = FUN_00b9efa4(lVar4,0,0);
		//           if ((uVar5 & 1) != 0) {
		//             lVar7 = unaff_x19[0x3d];
		//             lVar4 = FUN_006de400();
		//             if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c();
		//             }
		//             if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             *(undefined1 *)(lVar7 + 0x3f9) = *(undefined1 *)(lVar4 + 0x3f9);
		//             lVar4 = unaff_x19[0x3d];
		//             FUN_00a935e4(fVar9,uVar3);
		//             if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_006de348(lVar4,0,0);
		//           }
		//         }
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E6650
	public ITurnBasedMultiplayerClient get_TurnBased() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_TurnBased @ 0x6E6650
		// // public ITurnBasedMultiplayerClient get_TurnBased() { }
		//
		// void FUN_006e6650(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E6708
	public ISavedGameClient get_SavedGame() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_SavedGame @ 0x6E6708
		// // public ISavedGameClient get_SavedGame() { }
		//
		// void FUN_006e6708(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long *plVar5;
		//   int unaff_w21;
		//   long lVar6;
		//   long *unaff_x23;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   undefined4 uVar13;
		//   undefined4 uVar14;
		//   float unaff_s8;
		//   float unaff_s9;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   in_stack_00000010 = (*in_x9)(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   fStack0000000000000014 = (float)param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//   fVar9 = (float)FUN_00717990();
		//   uVar11 = FUN_00717924();
		//   uVar12 = FUN_00717990();
		//   FUN_00ba323c((unaff_s8 - unaff_s9) - (float)unaff_w21,fVar7 + (fVar8 - fVar9) * 0.5,uVar11,uVar12)
		//   ;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dae58();
		//   FUN_006daec0();
		//   FUN_006daf28();
		//   fVar7 = 0.0;
		//   uVar13 = 0;
		//   uVar14 = 0;
		//   FUN_00719230(0);
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006dae58();
		//   if ((uVar2 & 1) != 0) {
		//     plVar5 = (long *)unaff_x19[0x3d];
		//     if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*plVar5 + 0x1b8))(plVar5,*(undefined8 *)(*plVar5 + 0x1c0));
		//     if ((uVar2 & 1) == 0) {
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//       fStack0000000000000014 = fVar7;
		//       in_stack_00000018 = uVar13;
		//       uStack000000000000001c = uVar14;
		//       fVar9 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar7;
		//       in_stack_00000018 = uVar13;
		//       uStack000000000000001c = uVar14;
		//       fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//       fStack0000000000000014 = fVar7;
		//       in_stack_00000018 = uVar13;
		//       uStack000000000000001c = uVar14;
		//       uVar2 = FUN_00ba3290(&stack0x00000010,0);
		//       lVar3 = FUN_006de400();
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (*(char *)(lVar3 + 0x3f9) == '\0') {
		//         fVar9 = fVar9 + fVar8;
		//       }
		//       else {
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//         fStack0000000000000014 = fVar7;
		//         in_stack_00000018 = uVar13;
		//         uStack000000000000001c = uVar14;
		//         fVar9 = (float)FUN_00ba3280(&stack0x00000010,0);
		//         plVar5 = (long *)unaff_x19[0x3d];
		//         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         in_stack_00000010 = (**(code **)(*plVar5 + 0x3d8))(plVar5,*(undefined8 *)(*plVar5 + 0x3e0));
		//         fStack0000000000000014 = fVar7;
		//         in_stack_00000018 = uVar13;
		//         uStack000000000000001c = uVar14;
		//         fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//         fVar9 = fVar9 - fVar8;
		//       }
		//       plVar5 = (long *)unaff_x19[0x3d];
		//       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000010 = (**(code **)(*plVar5 + 0x3d8))(plVar5,*(undefined8 *)(*plVar5 + 0x3e0));
		//       fStack0000000000000014 = fVar7;
		//       in_stack_00000018 = uVar13;
		//       uStack000000000000001c = uVar14;
		//       fVar7 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       iVar1 = FUN_00ba8208(0);
		//       fVar7 = (float)uVar2 + fVar7;
		//       fVar8 = (float)iVar1;
		//       if (fVar7 != fVar8 && fVar7 < fVar8 == (NAN(fVar7) || NAN(fVar8))) {
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//         fStack0000000000000014 = fVar8;
		//         in_stack_00000018 = uVar13;
		//         uStack000000000000001c = uVar14;
		//         fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         plVar5 = (long *)unaff_x19[0x3d];
		//         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         in_stack_00000010 = (**(code **)(*plVar5 + 0x3d8))(plVar5,*(undefined8 *)(*plVar5 + 0x3e0));
		//         fStack0000000000000014 = fVar8;
		//         in_stack_00000018 = uVar13;
		//         uStack000000000000001c = uVar14;
		//         fVar10 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         fStack0000000000000014 = fVar8;
		//         in_stack_00000018 = uVar13;
		//         uStack000000000000001c = uVar14;
		//         fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         uVar2 = (ulong)(uint)((fVar7 - fVar10) + fVar8);
		//       }
		//       lVar3 = unaff_x19[0x3d];
		//       if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00b9efa4(lVar3,0,0);
		//       if ((uVar4 & 1) != 0) {
		//         lVar6 = unaff_x19[0x3d];
		//         lVar3 = FUN_006de400();
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar6 + 0x3f9) = *(undefined1 *)(lVar3 + 0x3f9);
		//         lVar3 = unaff_x19[0x3d];
		//         FUN_00a935e4(fVar9,uVar2);
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_006de348(lVar3,0,0);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E67C0
	public IEventsClient get_Events() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_Events @ 0x6E67C0
		// // public IEventsClient get_Events() { }
		//
		// void FUN_006e67c0(long param_1)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   long *plVar5;
		//   long lVar6;
		//   long *unaff_x23;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//   ulong in_stack_00000000;
		//   undefined4 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dae58();
		//   FUN_006daec0();
		//   FUN_006daf28();
		//   fVar9 = (float)(in_stack_00000000 >> 0x20);
		//   FUN_00719230(in_stack_00000000 & 0xffffffff);
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006dae58();
		//   if ((uVar2 & 1) != 0) {
		//     plVar5 = (long *)unaff_x19[0x3d];
		//     if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*plVar5 + 0x1b8))(plVar5,*(undefined8 *)(*plVar5 + 0x1c0));
		//     if ((uVar2 & 1) == 0) {
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//       fStack0000000000000014 = fVar9;
		//       in_stack_00000018 = in_stack_00000008;
		//       fVar7 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar9;
		//       in_stack_00000018 = in_stack_00000008;
		//       fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//       fStack0000000000000014 = fVar9;
		//       in_stack_00000018 = in_stack_00000008;
		//       uVar2 = FUN_00ba3290(&stack0x00000010,0);
		//       lVar3 = FUN_006de400();
		//       if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (*(char *)(lVar3 + 0x3f9) == '\0') {
		//         fVar7 = fVar7 + fVar8;
		//       }
		//       else {
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//         fStack0000000000000014 = fVar9;
		//         in_stack_00000018 = in_stack_00000008;
		//         fVar7 = (float)FUN_00ba3280(&stack0x00000010,0);
		//         plVar5 = (long *)unaff_x19[0x3d];
		//         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         in_stack_00000010 = (**(code **)(*plVar5 + 0x3d8))(plVar5,*(undefined8 *)(*plVar5 + 0x3e0));
		//         fStack0000000000000014 = fVar9;
		//         in_stack_00000018 = in_stack_00000008;
		//         fVar8 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//         fVar7 = fVar7 - fVar8;
		//       }
		//       plVar5 = (long *)unaff_x19[0x3d];
		//       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000010 = (**(code **)(*plVar5 + 0x3d8))(plVar5,*(undefined8 *)(*plVar5 + 0x3e0));
		//       fStack0000000000000014 = fVar9;
		//       in_stack_00000018 = in_stack_00000008;
		//       fVar9 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       iVar1 = FUN_00ba8208(0);
		//       fVar9 = (float)uVar2 + fVar9;
		//       fVar8 = (float)iVar1;
		//       if (fVar9 != fVar8 && fVar9 < fVar8 == (NAN(fVar9) || NAN(fVar8))) {
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//         fStack0000000000000014 = fVar8;
		//         in_stack_00000018 = in_stack_00000008;
		//         fVar9 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         plVar5 = (long *)unaff_x19[0x3d];
		//         if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         in_stack_00000010 = (**(code **)(*plVar5 + 0x3d8))(plVar5,*(undefined8 *)(*plVar5 + 0x3e0));
		//         fStack0000000000000014 = fVar8;
		//         in_stack_00000018 = in_stack_00000008;
		//         fVar10 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         fStack0000000000000014 = fVar8;
		//         in_stack_00000018 = in_stack_00000008;
		//         fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         uVar2 = (ulong)(uint)((fVar9 - fVar10) + fVar8);
		//       }
		//       lVar3 = unaff_x19[0x3d];
		//       if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00b9efa4(lVar3,0,0);
		//       if ((uVar4 & 1) != 0) {
		//         lVar6 = unaff_x19[0x3d];
		//         lVar3 = FUN_006de400();
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined1 *)(lVar6 + 0x3f9) = *(undefined1 *)(lVar3 + 0x3f9);
		//         lVar3 = unaff_x19[0x3d];
		//         FUN_00a935e4(fVar7,uVar2);
		//         if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_006de348(lVar3,0,0);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E6878
	public IVideoClient get_Video() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_Video @ 0x6E6878
		// // public IVideoClient get_Video() { }
		//
		// void FUN_006e6878(undefined1 param_1 [16],float param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   long *plVar4;
		//   long lVar5;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   ulong uVar9;
		//   float fVar10;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   fVar6 = (float)FUN_00ba3280();
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = param_2;
		//   uStack0000000000000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   fVar7 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//   fStack0000000000000014 = param_2;
		//   uStack0000000000000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//   lVar2 = FUN_006de400();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar2 + 0x3f9) == '\0') {
		//     fVar6 = fVar6 + fVar7;
		//   }
		//   else {
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//     fStack0000000000000014 = param_2;
		//     uStack0000000000000018 = param_3;
		//     uStack000000000000001c = param_4;
		//     fVar6 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     plVar4 = (long *)unaff_x19[0x3d];
		//     if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_stack_00000010 = (**(code **)(*plVar4 + 0x3d8))(plVar4,*(undefined8 *)(*plVar4 + 0x3e0));
		//     fStack0000000000000014 = param_2;
		//     uStack0000000000000018 = param_3;
		//     uStack000000000000001c = param_4;
		//     fVar7 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//     fVar6 = fVar6 - fVar7;
		//   }
		//   plVar4 = (long *)unaff_x19[0x3d];
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000010 = (**(code **)(*plVar4 + 0x3d8))(plVar4,*(undefined8 *)(*plVar4 + 0x3e0));
		//   fStack0000000000000014 = param_2;
		//   uStack0000000000000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   fVar7 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//   iVar1 = FUN_00ba8208(0);
		//   fVar7 = (float)uVar9 + fVar7;
		//   fVar10 = (float)iVar1;
		//   if (fVar7 != fVar10 && fVar7 < fVar10 == (NAN(fVar7) || NAN(fVar10))) {
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = param_3;
		//     uStack000000000000001c = param_4;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     plVar4 = (long *)unaff_x19[0x3d];
		//     if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_stack_00000010 = (**(code **)(*plVar4 + 0x3d8))(plVar4,*(undefined8 *)(*plVar4 + 0x3e0));
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = param_3;
		//     uStack000000000000001c = param_4;
		//     fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = param_3;
		//     uStack000000000000001c = param_4;
		//     fVar10 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     uVar9 = (ulong)(uint)((fVar7 - fVar8) + fVar10);
		//   }
		//   lVar2 = unaff_x19[0x3d];
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_00b9efa4(lVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     lVar5 = unaff_x19[0x3d];
		//     lVar2 = FUN_006de400();
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined1 *)(lVar5 + 0x3f9) = *(undefined1 *)(lVar2 + 0x3f9);
		//     lVar2 = unaff_x19[0x3d];
		//     FUN_00a935e4(fVar6,uVar9);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_006de348(lVar2,0,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E6930
	public ILocalUser get_localUser() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$get_localUser @ 0x6E6930
		// // public ILocalUser get_localUser() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E6104
	public static void InitializeInstance(PlayGamesClientConfiguration configuration) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$InitializeInstance @ 0x6E6104
		// // public static void InitializeInstance(PlayGamesClientConfiguration configuration) { }
		//
		// void FUN_006e6104(void)
		//
		// {
		//   uint uVar1;
		//   long unaff_x19;
		//   float fVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   float unaff_s8;
		//   float fVar6;
		//   float unaff_s11;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//
		//   fVar6 = unaff_s8 + unaff_s11;
		//   uVar3 = FUN_00b9884c();
		//   fVar2 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//   if ((fVar2 != (float)uVar3) || (fVar2 = (float)FUN_00ba33bc(&stack0x00000030,0), fVar2 != fVar6))
		//   {
		//     uVar1 = *(uint *)(unaff_x19 + 0x324);
		//     uVar4 = FUN_00ba3280(&stack0x00000030,0);
		//     if ((uVar1 >> 3 & 1) != 0) {
		//       fVar2 = (float)FUN_00ba33bc(&stack0x00000030,0);
		//       uVar4 = (ulong)(uint)((float)uVar4 - (fVar6 - fVar2));
		//     }
		//     uVar1 = *(uint *)(unaff_x19 + 0x324);
		//     uVar5 = FUN_00ba3290(&stack0x00000030,0);
		//     if ((uVar1 >> 2 & 1) != 0) {
		//       fVar2 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       uVar5 = (ulong)(uint)((float)uVar5 - ((float)uVar3 - fVar2));
		//     }
		//     in_stack_00000018 = 0;
		//     in_stack_00000010 = 0;
		//     FUN_00a935e4(uVar4,uVar5,&stack0x00000010,0);
		//     FUN_006ddfd0();
		//     FUN_00a88190(fVar6,uVar3);
		//     FUN_006dd2e8();
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E63C4
	public static void InitializeNearby(Action<INearbyConnectionClient> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$InitializeNearby @ 0x6E63C4
		// // public static void InitializeNearby(Action<INearbyConnectionClient> callback) { }
		//
		// undefined8
		// FUN_006e63c4(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//             undefined4 param_5,undefined8 param_6)
		//
		// {
		//   long *unaff_x19;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000014 = param_3;
		//   uStack000000000000001c = param_5;
		//   in_stack_00000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   in_stack_00000018 = param_4;
		//   FUN_00ba33cc(&stack0x00000010,0);
		//   FUN_00ba323c(0);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return 0;
		// }
	}

	// RVA: 0x6E6940
	public static PlayGamesPlatform Activate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Activate @ 0x6E6940
		// // public static PlayGamesPlatform Activate() { }
		//
		// void FUN_006e6940(long param_1,undefined1 param_2 [16],float param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long *plVar3;
		//   long lVar4;
		//   long lVar5;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//   float unaff_s8;
		//   ulong unaff_d9;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   in_stack_00000010 = (*in_x9)(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   fStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar6 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//   plVar3 = (long *)unaff_x19[0x3d];
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000010 = (**(code **)(*plVar3 + 0x3d8))(plVar3,*(undefined8 *)(*plVar3 + 0x3e0));
		//   fStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar7 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//   iVar1 = FUN_00ba8208(0);
		//   fVar7 = (float)unaff_d9 + fVar7;
		//   fVar9 = (float)iVar1;
		//   if (fVar7 != fVar9 && fVar7 < fVar9 == (NAN(fVar7) || NAN(fVar9))) {
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3f8))();
		//     fStack0000000000000014 = fVar9;
		//     in_stack_00000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     plVar3 = (long *)unaff_x19[0x3d];
		//     if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_stack_00000010 = (**(code **)(*plVar3 + 0x3d8))(plVar3,*(undefined8 *)(*plVar3 + 0x3e0));
		//     fStack0000000000000014 = fVar9;
		//     in_stack_00000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = fVar9;
		//     in_stack_00000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     fVar9 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     unaff_d9 = (ulong)(uint)((fVar7 - fVar8) + fVar9);
		//   }
		//   lVar4 = unaff_x19[0x3d];
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00b9efa4(lVar4,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     lVar5 = unaff_x19[0x3d];
		//     lVar4 = FUN_006de400();
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined1 *)(lVar5 + 0x3f9) = *(undefined1 *)(lVar4 + 0x3f9);
		//     lVar4 = unaff_x19[0x3d];
		//     FUN_00a935e4(unaff_s8 - fVar6,unaff_d9);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_006de348(lVar4,0,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E6A00
	public void SetGravityForPopups(Gravity gravity) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$SetGravityForPopups @ 0x6E6A00
		// // public void SetGravityForPopups(Gravity gravity) { }
		//
		// void FUN_006e6a00(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   ulong uVar1;
		//   long *unaff_x19;
		//   long *plVar2;
		//   long lVar3;
		//   long lVar4;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   plVar2 = (long *)unaff_x19[0x3d];
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000010 = (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//   uStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_00ba33cc(&stack0x00000010,0);
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_00ba33cc(&stack0x00000010,0);
		//   lVar3 = unaff_x19[0x3d];
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00b9efa4(lVar3,0,0);
		//   if ((uVar1 & 1) != 0) {
		//     lVar4 = unaff_x19[0x3d];
		//     lVar3 = FUN_006de400();
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined1 *)(lVar4 + 0x3f9) = *(undefined1 *)(lVar3 + 0x3f9);
		//     lVar3 = unaff_x19[0x3d];
		//     FUN_00a935e4();
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_006de348(lVar3,0,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E6AC8
	public void AddIdMapping(string fromId, string toId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$AddIdMapping @ 0x6E6AC8
		// // public void AddIdMapping(string fromId, string toId) { }
		//
		// void FUN_006e6ac8(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E4C08
	public void Authenticate(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E4C08
		// // public void Authenticate(Action<bool> callback) { }
		//
		// void FUN_006e4c08(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   undefined4 uVar1;
		//   long lVar2;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000014 = param_2;
		//   uVar1 = param_3;
		//   in_stack_00000010 = (*in_x9)();
		//   in_stack_00000018 = uVar1;
		//   uStack000000000000001c = param_4;
		//   FUN_00ba33bc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_0071e644();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00ba3c54(lVar2,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_0071e644();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00ba3cc0(lVar2,0);
		//   FUN_00ba323c();
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E4C48
	public void Authenticate(Action<bool, string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E4C48
		// // public void Authenticate(Action<bool, string> callback) { }
		//
		// void FUN_006e4c48(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_00ba3c54();
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar1 = FUN_0071e644();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00ba3cc0(lVar1,0);
		//   FUN_00ba323c();
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E4C94
	public void Authenticate(Action<bool> callback, bool silent) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E4C94
		// // public void Authenticate(Action<bool> callback, bool silent) { }
		//
		// void FUN_006e4c94(void)
		//
		// {
		//   long *unaff_x19;
		//   ulong uStack0000000000000000;
		//   ulong uStack0000000000000008;
		//
		//   uStack0000000000000000 = 0;
		//   uStack0000000000000008 = 0;
		//   FUN_00ba323c();
		//   (**(code **)(*unaff_x19 + 1000))
		//             (uStack0000000000000000 & 0xffffffff,uStack0000000000000000._4_4_,
		//              uStack0000000000000008 & 0xffffffff,uStack0000000000000008._4_4_);
		//   return;
		// }
	}

	// RVA: 0x6E4D94
	public void Authenticate(Action<bool, string> callback, bool silent) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E4D94
		// // public void Authenticate(Action<bool, string> callback, bool silent) { }
		//
		// undefined8 FUN_006e4d94(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar1 = FUN_00b9efa4(param_1,0,0);
		//   if ((uVar1 & 1) != 0) {
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_00723254(param_1,*(undefined8 *)(unaff_x19 + 0x408),0);
		//     return uVar2;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6E6B50
	public void Authenticate(SignInInteractivity signInInteractivity, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E6B50
		// // public void Authenticate(SignInInteractivity signInInteractivity, Action<SignInStatus> callback) { }
		//
		// void FUN_006e6b50(void)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_006da71c();
		//   *(undefined1 *)(unaff_x19 + 0x341) = 1;
		//   *(undefined1 *)(unaff_x19 + 0x340) = 1;
		//   *(undefined1 *)(unaff_x19 + 0x1f0) = 0;
		//   return;
		// }
	}

	// RVA: 0x6E6F5C
	public void Authenticate(ILocalUser unused, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E6F5C
		// // public void Authenticate(ILocalUser unused, Action<bool> callback) { }
		//
		// void FUN_006e6f5c(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//                     /* try { // try from 006e6f5c to 006e6f5f has its CatchHandler @ 006e6ff0 */
		//   uVar1 = FUN_0051f818();
		//                     /* try { // try from 006e6f60 to 006e6f6b has its CatchHandler @ 006e6fec */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x6E6F68
	public void Authenticate(ILocalUser unused, Action<bool, string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$Authenticate @ 0x6E6F68
		// // public void Authenticate(ILocalUser unused, Action<bool, string> callback) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0x6E5258
	public bool IsAuthenticated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$IsAuthenticated @ 0x6E5258
		// // public bool IsAuthenticated() { }
		//
		// long * FUN_006e5258(undefined1 param_1 [16],undefined1 param_2 [16],undefined4 param_3,
		//                    undefined4 param_4)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   undefined4 uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   undefined4 uVar6;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined8 uStack0000000000000020;
		//   undefined8 uStack0000000000000028;
		//
		//   uStack0000000000000020 = 0;
		//   uStack0000000000000028 = 0;
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00c219c4(*(undefined8 *)PTR_DAT_014314d8,0);
		//   plVar1 = (long *)FUN_006e4f2c();
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   plVar1 = (long *)(**(code **)(*plVar1 + 0x388))(plVar1);
		//   uVar6 = 0;
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_00a935e4(0,&stack0x00000010,0);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ddfd0(plVar1,in_stack_00000010,in_stack_00000018);
		//   plVar2 = (long *)FUN_006e4f2c();
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//   uStack0000000000000020 = CONCAT44(uVar6,uVar3);
		//   uStack0000000000000028 = CONCAT44(param_4,param_3);
		//   uVar4 = FUN_00ba33bc(&stack0x00000020,0);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (**(code **)(*plVar1 + 0x3d8))(plVar1,*(undefined8 *)(*plVar1 + 0x3e0));
		//   uStack0000000000000020 = CONCAT44(uVar6,uVar3);
		//   uStack0000000000000028 = CONCAT44(param_4,param_3);
		//   uVar5 = FUN_00ba33cc(&stack0x00000020,0);
		//   FUN_00a88190(uVar4,uVar5);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8(plVar1,0,0);
		//   return plVar1;
		// }
	}

	// RVA: 0x6E6F74
	public void SignOut() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$SignOut @ 0x6E6F74
		// // public void SignOut() { }
		//
		// void FUN_006e6f74(void)
		//
		// {
		//   FUN_006e6bec();
		//   FUN_006db32c();
		//   return;
		// }
	}

	// RVA: 0x6E7048
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadUsers @ 0x6E7048
		// // public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }
		//
		// long * FUN_006e7048(void)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   ulong uVar3;
		//   undefined1 in_w8;
		//   long lVar4;
		//   long unaff_x21;
		//   long unaff_x22;
		//   undefined8 uVar5;
		//   undefined8 in_stack_00000008;
		//
		//   *(undefined1 *)(unaff_x22 + 0xaf1) = in_w8;
		//   if (unaff_x21 == 0) {
		//     plVar2 = (long *)0x0;
		//   }
		//   else {
		//     uVar5 = *(undefined8 *)PTR_DAT_01430100;
		//     if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar2 = (long *)FUN_008f1c98(uVar5,0);
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar3 = (**(code **)(*plVar2 + 0x828))(plVar2);
		//     if ((uVar3 & 1) == 0) {
		//       uVar5 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//       FUN_009de5b8(uVar5,*(undefined8 *)PTR_DAT_01454dd0,0);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_0144c4b0);
		//     }
		//     plVar2 = (long *)FUN_006db600();
		//     if (plVar2 != (long *)0x0) {
		//       lVar4 = *plVar2;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0143f058 + 0x120);
		//       if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0143f058)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//                     /* try { // try from 006e710c to 006e710f has its CatchHandler @ 006e71a0 */
		//         uVar5 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006e7110 to 006e711b has its CatchHandler @ 006e719c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//     }
		//     FUN_006e6bec();
		//   }
		//   return plVar2;
		// }
	}

	// RVA: 0x6E5530
	public string GetUserId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetUserId @ 0x6E5530
		// // public string GetUserId() { }
		//
		// void FUN_006e5530(void)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *unaff_x19;
		//   long lVar5;
		//
		//   puVar1 = PTR_DAT_0142e218;
		//   lVar5 = unaff_x19[0x80];
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00b9efa4(lVar5,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     if (unaff_x19[0x80] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_006e5a4c(unaff_x19[0x80]);
		//     if ((uVar2 & 1) == 0) {
		// LAB_006e561c:
		//       uVar2 = (**(code **)(*unaff_x19 + 0x1b8))();
		//       if ((uVar2 & 1) != 0) {
		//         (**(code **)(*unaff_x19 + 0x1c8))();
		//         unaff_x19[0x86] = 0;
		//       }
		//       return;
		//     }
		//     if (unaff_x19[0x80] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_006de400(unaff_x19[0x80]);
		//     lVar5 = *(long *)puVar1;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     uVar2 = FUN_00b9efa4(uVar3,0,0);
		//     if ((uVar2 & 1) != 0) {
		//       if (unaff_x19[0x80] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       plVar4 = (long *)FUN_006de400(unaff_x19[0x80]);
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar2 = (**(code **)(*plVar4 + 0x1b8))(plVar4,*(undefined8 *)(*plVar4 + 0x1c0));
		//       if ((uVar2 & 1) == 0) goto LAB_006e561c;
		//     }
		//   }
		//   FUN_006de0d4();
		//   return;
		// }
	}

	// RVA: 0x6E513C
	public string GetIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetIdToken @ 0x6E513C
		// // public string GetIdToken() { }
		//
		// void FUN_006e513c(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
		//
		// {
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		//   in_stack_00000020 = (**(code **)(param_1 + 0x3d8))();
		//   uStack0000000000000024 = param_3;
		//   in_stack_00000028 = param_4;
		//   uStack000000000000002c = param_5;
		//   uVar2 = FUN_00ba33bc(&stack0x00000020,0);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000020 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000024 = param_3;
		//   in_stack_00000028 = param_4;
		//   uStack000000000000002c = param_5;
		//   uVar3 = FUN_00ba33cc(&stack0x00000020,0);
		//   FUN_00a88190(uVar2,uVar3);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8();
		//   plVar1 = *(long **)(unaff_x20 + 0x428);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar1 + 0x3b8))(plVar1);
		//   return;
		// }
	}

	// RVA: 0x6E719C
	public string GetServerAuthCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetServerAuthCode @ 0x6E719C
		// // public string GetServerAuthCode() { }
		//
		// void thunk_FUN_006e71a0(undefined8 param_1)
		//
		// {
		//                     /* catch() { ... } // from try @ 006e7110 with catch @ 006e719c */
		//   FUN_005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x6E72E0
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetAnotherServerAuthCode @ 0x6E72E0
		// // public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }
		//
		// undefined8 FUN_006e72e0(long param_1)
		//
		// {
		//   long unaff_x20;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0xf58));
		//   *(undefined1 *)(unaff_x20 + 0xaf2) = 1;
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014497b0);
		//   FUN_00a92cc4();
		//   FUN_006dba90();
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01459260);
		//   FUN_00a8f0ec();
		//   FUN_006e748c();
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014393f8);
		//   FUN_00a8de48();
		//   FUN_006e757c();
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420fc8);
		//   FUN_00a9027c();
		//   FUN_006e766c();
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145cbb8);
		//   FUN_00a90af0();
		//   FUN_006e775c();
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dae0);
		//   FUN_00a9468c();
		//   FUN_006e784c();
		//   thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01454358);
		//   FUN_00a8d67c();
		//   FUN_006e793c();
		//   return 1;
		// }
	}

	// RVA: 0x6E5A4C
	public string GetUserEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetUserEmail @ 0x6E5A4C
		// // public string GetUserEmail() { }
		//
		// undefined8 FUN_006e5a4c(long *param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//
		//   uVar1 = FUN_006e5e3c();
		//   if ((uVar1 & 1) == 0) {
		//     return 0;
		//   }
		//   if (param_1[0x6b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x006e5a8c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar2 = (**(code **)(*param_1 + 0x128))
		//                     (param_1,*(undefined8 *)(param_1[0x6b] + 0x430),
		//                      *(undefined8 *)(*param_1 + 0x130));
		//   return uVar2;
		// }
	}

	// RVA: 0x6E5C2C
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetPlayerStats @ 0x6E5C2C
		// // public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }
		//
		// undefined8 FUN_006e5c2c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   int in_w8;
		//   long unaff_x19;
		//   long *unaff_x21;
		//
		//   if (in_w8 != 1) {
		//                     /* try { // try from 006e5c34 to 006e5c43 has its CatchHandler @ 006e5d44 */
		//     lVar1 = FUN_00c2a1dc();
		//     if (lVar1 == 0) {
		//                     /* try { // try from 006e5c48 to 006e5c5f has its CatchHandler @ 006e5d40 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = thunk_FUN_00baf1b4(lVar1,0);
		//     if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//                     /* try { // try from 006e5c74 to 006e5c87 has its CatchHandler @ 006e5d3c */
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00b9efa4(uVar2,0,0);
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = 0;
		//     }
		//     else {
		//                     /* try { // try from 006e5c8c to 006e5c9b has its CatchHandler @ 006e5d44 */
		//       lVar1 = FUN_00c2a1dc();
		//       if (lVar1 == 0) {
		//                     /* try { // try from 006e5ca0 to 006e5cb7 has its CatchHandler @ 006e5d34 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar1 = thunk_FUN_00baf1b4(lVar1,0);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 006e5cbc to 006e5cdb has its CatchHandler @ 006e5d30 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00880360(lVar1,*(undefined8 *)PTR_DAT_01459ec8);
		//     }
		//     *(undefined8 *)(unaff_x19 + 0x158) = uVar2;
		//     if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//                     /* try { // try from 006e5cfc to 006e5d0f has its CatchHandler @ 006e5d38 */
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00b9c4f4(uVar2,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       *(undefined1 *)(unaff_x19 + 0x160) = 1;
		//     }
		//   }
		//   return *(undefined8 *)(unaff_x19 + 0x158);
		// }
	}

	// RVA: 0x6E5414
	public string GetUserDisplayName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetUserDisplayName @ 0x6E5414
		// // public string GetUserDisplayName() { }
		//
		// void FUN_006e5414(long param_1,byte param_2)
		//
		// {
		//   undefined4 uVar1;
		//
		//   uVar1 = FUN_00bad820(0);
		//   *(undefined4 *)(param_1 + 0x438) = uVar1;
		//   FUN_00a87dec(param_1,param_2 & 1,0);
		//   *(byte *)(param_1 + 0x3fa) = param_2 & 1;
		//   *(byte *)(param_1 + 0x3fb) = ~param_2 & 1;
		//   return;
		// }
	}

	// RVA: 0x6E563C
	public string GetUserImageUrl() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetUserImageUrl @ 0x6E563C
		// // public string GetUserImageUrl() { }
		//
		// void FUN_006e563c(long param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   long unaff_x19;
		//
		//   (**(code **)(param_1 + 0x1c8))(param_2,param_3,*(undefined8 *)(param_1 + 0x1d0));
		//   *(undefined8 *)(unaff_x19 + 0x430) = 0;
		//   return;
		// }
	}

	// RVA: 0x6E75A0
	public void ReportProgress(string achievementID, double progress, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ReportProgress @ 0x6E75A0
		// // public void ReportProgress(string achievementID, double progress, Action<bool> callback) { }
		//
		// void FUN_006e75a0(ulong param_1)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014230f8);
		//     *(undefined1 *)(unaff_x21 + 0xb1b) = 1;
		//   }
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(unaff_x20 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783780(lVar6);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//                     /* try { // try from 006e7604 to 006e7607 has its CatchHandler @ 006e7654 */
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006e7608 to 006e7613 has its CatchHandler @ 006e7650 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(unaff_x20 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6E7C34
	public void RevealAchievement(string achievementID, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$RevealAchievement @ 0x6E7C34
		// // public void RevealAchievement(string achievementID, Action<bool> callback) { }
		//
		// void FUN_006e7c34(ulong param_1)
		//
		// {
		//   long lVar1;
		//
		//   if ((param_1 & 1) == 0) {
		//     return;
		//   }
		//   lVar1 = FUN_006e5658();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_006b3d60(lVar1);
		//   return;
		// }
	}

	// RVA: 0x6E7DD0
	public void UnlockAchievement(string achievementID, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$UnlockAchievement @ 0x6E7DD0
		// // public void UnlockAchievement(string achievementID, Action<bool> callback) { }
		//
		// void FUN_006e7dd0(void)
		//
		// {
		//   FUN_006b3d60();
		//   return;
		// }
	}

	// RVA: 0x6E7F6C
	public void IncrementAchievement(string achievementID, int steps, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$IncrementAchievement @ 0x6E7F6C
		// // public void IncrementAchievement(string achievementID, int steps, Action<bool> callback) { }
		//
		// void FUN_006e7f6c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E8280
	public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$SetStepsAtLeast @ 0x6E8280
		// // public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback) { }
		//
		// undefined1  [16] FUN_006e8280(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   *(undefined8 *)(unaff_x19 + 0x88) = param_1;
		//   return *(undefined1 (*) [16])(unaff_x19 + 0x78);
		// }
	}

	// RVA: 0x6E8594
	public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadAchievementDescriptions @ 0x6E8594
		// // public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }
		//
		// void FUN_006e8594(void)
		//
		// {
		//   uint uVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   uint uVar8;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   undefined8 uVar9;
		//   long lVar10;
		//   long lVar11;
		//
		//   *(undefined1 *)(unaff_x21 + 0xaf6) = 1;
		//   puVar2 = PTR_DAT_0142e218;
		//   uVar9 = *(undefined8 *)(unaff_x20 + 0x350);
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00b9efa4(uVar9,0,0);
		//   if ((uVar4 & 1) != 0) {
		//     if (*(long *)(unaff_x20 + 0x350) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00765978(*(long *)(unaff_x20 + 0x350),0);
		//     if ((uVar4 & 1) != 0) {
		//       return;
		//     }
		//   }
		//   lVar11 = *(long *)(unaff_x20 + 0x110);
		//   if (((lVar11 != 0) && (*(int *)(lVar11 + 0x18) != 0)) &&
		//      (uVar1 = *(uint *)(lVar11 + 0x18), 0 < (int)uVar1)) {
		//     uVar8 = 0;
		//     do {
		//       if (uVar1 <= uVar8) {
		//         uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       lVar10 = *(long *)(lVar11 + (long)(int)uVar8 * 8 + 0x20);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar3 = FUN_00a8b690(lVar10,0);
		//       if (iVar3 == unaff_w19) {
		//         lVar5 = *(long *)puVar2;
		//         uVar9 = *(undefined8 *)(unaff_x20 + 0x350);
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = FUN_00b9c4f4(uVar9,0,0);
		//         if ((uVar4 & 1) != 0) {
		//           lVar5 = FUN_00c2a248();
		//           lVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438428);
		//           FUN_00765900(lVar6,0);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar9 = thunk_FUN_005574d0(lVar6,0);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           thunk_FUN_00c31da8(lVar5,uVar9,0);
		//         }
		//         lVar5 = *(long *)(unaff_x20 + 0x350);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = FUN_00a8b6a0(lVar10,0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = FUN_00765e9c(lVar5,uVar9,0);
		//         lVar5 = *(long *)puVar2;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar4 = FUN_00b9c4f4(uVar9,0,0);
		//         if ((uVar4 & 1) != 0) {
		//           lVar5 = *(long *)(unaff_x20 + 0x350);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar6 = FUN_00a8b6b0(lVar10,0);
		//           uVar9 = FUN_00a8b6a0(lVar10,0);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar9 = FUN_00765e9c(lVar6,uVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar7 = FUN_00a8b6a0(lVar10,0);
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00765bf4(lVar5,uVar9,uVar7,0);
		//         }
		//         lVar5 = *(long *)(unaff_x20 + 0x350);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = FUN_00a8b6a0(lVar10,0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00765b54(lVar5,uVar9,0);
		//         *(undefined1 *)(unaff_x20 + 0xd1) = 1;
		//       }
		//       uVar1 = *(uint *)(lVar11 + 0x18);
		//       uVar8 = uVar8 + 1;
		//     } while ((int)uVar8 < (int)uVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E8738
	public void LoadAchievements(Action<IAchievement[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadAchievements @ 0x6E8738
		// // public void LoadAchievements(Action<IAchievement[]> callback) { }
		//
		// void FUN_006e8738(long param_1)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   undefined8 unaff_x22;
		//   long lVar7;
		//   long *unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   undefined1 unaff_w28;
		//
		//   while( true ) {
		//     if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//       FUN_005013d0(param_1);
		//     }
		//     uVar3 = FUN_00b9c4f4(unaff_x22,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       lVar7 = *(long *)(unaff_x20 + 0x350);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = FUN_00a8b6b0(unaff_x21,0);
		//       uVar5 = FUN_00a8b6a0(unaff_x21,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00765e9c(lVar4,uVar5,0);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = FUN_00a8b6a0(unaff_x21,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00765bf4(lVar7,uVar5,uVar6,0);
		//     }
		//     lVar7 = *(long *)(unaff_x20 + 0x350);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_00a8b6a0(unaff_x21,0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00765b54(lVar7,uVar5,0);
		//     *(undefined1 *)(unaff_x20 + 0xd1) = unaff_w28;
		//     do {
		//       uVar1 = (int)unaff_x27 + 1;
		//       if ((int)*(uint *)(unaff_x26 + 0x18) <= (int)uVar1) {
		//         return;
		//       }
		//       unaff_x27 = (long)(int)uVar1;
		//       if (*(uint *)(unaff_x26 + 0x18) <= uVar1) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       unaff_x21 = *(long *)(unaff_x26 + unaff_x27 * 8 + 0x20);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar2 = FUN_00a8b690(unaff_x21,0);
		//     } while (iVar2 != unaff_w19);
		//     uVar5 = *(undefined8 *)(unaff_x20 + 0x350);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00b9c4f4(uVar5,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       lVar7 = FUN_00c2a248();
		//       lVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438428);
		//       FUN_00765900(lVar4,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = thunk_FUN_005574d0(lVar4,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       thunk_FUN_00c31da8(lVar7,uVar5,0);
		//     }
		//     lVar7 = *(long *)(unaff_x20 + 0x350);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_00a8b6a0(unaff_x21,0);
		//     if (lVar7 == 0) break;
		//     unaff_x22 = FUN_00765e9c(lVar7,uVar5,0);
		//     param_1 = *unaff_x25;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E88D8
	public IAchievement CreateAchievement() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$CreateAchievement @ 0x6E88D8
		// // public IAchievement CreateAchievement() { }
		//
		// long FUN_006e88d8(void)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long unaff_x29;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//   undefined4 unaff_s12;
		//   undefined4 uVar2;
		//   undefined4 unaff_s13;
		//   undefined4 unaff_s14;
		//   undefined4 unaff_s15;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x19 + 0xaf7) = 1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ce58);
		//   FUN_006f7784(lVar1,0);
		//   *(undefined4 *)(lVar1 + 0x10) = 0;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar1 + 0x48) = unaff_x20;
		//   *(undefined4 *)(lVar1 + 0x20) = unaff_s15;
		//   *(undefined4 *)(lVar1 + 0x24) = unaff_s14;
		//   *(undefined4 *)(lVar1 + 0x28) = unaff_s13;
		//   *(undefined4 *)(lVar1 + 0x2c) = unaff_s12;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(undefined4 *)(unaff_x29 + 0x10);
		//   *(undefined4 *)(lVar1 + 0x30) = unaff_s11;
		//   *(undefined4 *)(lVar1 + 0x34) = unaff_s10;
		//   *(undefined4 *)(lVar1 + 0x38) = unaff_s9;
		//   *(undefined4 *)(lVar1 + 0x3c) = unaff_s8;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar1 + 0x40) = uVar2;
		//   return lVar1;
		// }
	}

	// RVA: 0x6E8930
	public void ReportScore(long score, string board, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ReportScore @ 0x6E8930
		// // public void ReportScore(long score, string board, Action<bool> callback) { }
		//
		// void FUN_006e8930(void)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x29;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//   undefined4 uVar1;
		//
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = *(undefined4 *)(unaff_x29 + 0x10);
		//   *(undefined4 *)(unaff_x19 + 0x30) = unaff_s11;
		//   *(undefined4 *)(unaff_x19 + 0x34) = unaff_s10;
		//   *(undefined4 *)(unaff_x19 + 0x38) = unaff_s9;
		//   *(undefined4 *)(unaff_x19 + 0x3c) = unaff_s8;
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x40) = uVar1;
		//   return;
		// }
	}

	// RVA: 0x6E8C44
	public void ReportScore(long score, string board, string metadata, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ReportScore @ 0x6E8C44
		// // public void ReportScore(long score, string board, string metadata, Action<bool> callback) { }
		//
		// undefined8 FUN_006e8c44(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0xee0));
		//   *(undefined1 *)(unaff_x19 + 0xafa) = 1;
		//   puVar1 = PTR_DAT_01438a40;
		//   lVar2 = *(long *)PTR_DAT_01438a40;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   if (*(long *)(*(long *)(lVar2 + 0xb8) + 8) == 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00717aec(0);
		//     lVar2 = *(long *)puVar1;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar2);
		//       lVar2 = *(long *)puVar1;
		//     }
		//     *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 8) = uVar3;
		//     lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 8);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007225f4(lVar2,*(undefined8 *)PTR_DAT_014249c0,0);
		//     lVar2 = *(long *)puVar1;
		//   }
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 8);
		// }
	}

	// RVA: 0x6E8FFC
	public void LoadScores(string leaderboardId, Action<IScore[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadScores @ 0x6E8FFC
		// // public void LoadScores(string leaderboardId, Action<IScore[]> callback) { }
		//
		// uint FUN_006e8ffc(uint param_1)
		//
		// {
		//   uint in_w8;
		//
		//   return param_1 & in_w8;
		// }
	}

	// RVA: 0x6E915C
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadScores @ 0x6E915C
		// // public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }
		//
		// void FUN_006e915c(long param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x006e9174. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x1c8))();
		//   return;
		// }
	}

	// RVA: 0x6E92F4
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadMoreScores @ 0x6E92F4
		// // public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }
		//
		// void FUN_006e92f4(long param_1,undefined1 param_2 [16],float param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6)
		//
		// {
		//   int iVar1;
		//   long *unaff_x19;
		//   float fVar2;
		//   float fVar3;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   in_stack_00000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   fStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar2 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//   fVar4 = *(float *)((long)unaff_x19 + 0x214);
		//   iVar1 = FUN_00ba8208(0);
		//   fVar6 = (float)iVar1;
		//   fVar2 = fVar2 + fVar4;
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   fVar4 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//   fVar7 = *(float *)(unaff_x19 + 0x42);
		//   iVar1 = FUN_00ba81b0(0);
		//   fVar5 = *(float *)(unaff_x19 + 0x42);
		//   fVar3 = *(float *)((long)unaff_x19 + 0x214);
		//   fVar4 = fVar4 + fVar7;
		//   fVar7 = (float)iVar1;
		//   if ((fVar2 == fVar6 || fVar2 < fVar6 != (NAN(fVar2) || NAN(fVar6))) ||
		//      (fVar4 == fVar7 || fVar4 < fVar7 != (NAN(fVar4) || NAN(fVar7)))) {
		//     if (fVar2 == fVar6 || fVar2 < fVar6 != (NAN(fVar2) || NAN(fVar6))) {
		//       if (fVar4 != fVar7 && fVar4 < fVar7 == (NAN(fVar4) || NAN(fVar7))) {
		//         iVar1 = FUN_00ba81b0(0);
		//         in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         fStack0000000000000014 = fVar7;
		//         in_stack_00000018 = param_4;
		//         uStack000000000000001c = param_5;
		//         fVar5 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//         fVar5 = (float)iVar1 - fVar5;
		//       }
		//     }
		//     else {
		//       iVar1 = FUN_00ba8208(0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar7;
		//       in_stack_00000018 = param_4;
		//       uStack000000000000001c = param_5;
		//       fVar3 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       fVar3 = (float)iVar1 - fVar3;
		//     }
		//   }
		//   else {
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = fVar7;
		//     in_stack_00000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     fVar2 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//     fVar5 = (fVar5 - fVar2) + -2.0;
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = fVar7;
		//     in_stack_00000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     fVar2 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     fVar3 = (fVar3 - fVar2) + -2.0;
		//   }
		//   FUN_00a935e4(fVar5,fVar3);
		//   FUN_006ddfd0();
		//   *(undefined1 *)(unaff_x19 + 0x43) = 0;
		//   return;
		// }
	}

	// RVA: 0x6E9478
	public ILeaderboard CreateLeaderboard() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$CreateLeaderboard @ 0x6E9478
		// // public ILeaderboard CreateLeaderboard() { }
		//
		// void FUN_006e9478(void)
		//
		// {
		//   long unaff_x19;
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000000 = 0;
		//   FUN_00a935e4();
		//   FUN_006ddfd0();
		//   *(undefined1 *)(unaff_x19 + 0x218) = 0;
		//   return;
		// }
	}

	// RVA: 0x6E94DC
	public void ShowAchievementsUI() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ShowAchievementsUI @ 0x6E94DC
		// // public void ShowAchievementsUI() { }
		//
		// byte FUN_006e94dc(long *param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   byte bVar3;
		//   int iVar4;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   int iVar11;
		//   byte bVar12;
		//
		//   if ((DAT_014c8b59 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01449d28);
		//     DAT_014c8b59 = 1;
		//   }
		//   puVar2 = PTR_DAT_0145a070;
		//   if (*(char *)((long)param_1 + 0x205) == '\0') {
		//     bVar12 = 0;
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar6 = FUN_00711f98(0);
		//     uVar7 = FUN_006dc15c(param_1);
		//     FUN_00711df0(uVar7,0);
		//     iVar4 = FUN_006e2cb0(param_1);
		//     puVar1 = PTR_DAT_0142e218;
		//     if (iVar4 < 1) {
		//       bVar12 = 0;
		//     }
		//     else {
		//       bVar12 = 0;
		//       iVar11 = 0;
		//       do {
		//         lVar8 = FUN_006e2ce4(param_1,iVar11);
		//         lVar10 = *(long *)puVar1;
		//         if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar10);
		//         }
		//         uVar9 = FUN_00b9efa4(lVar8,0,0);
		//         if ((uVar9 & 1) == 0) {
		//           uVar5 = 0;
		//         }
		//         else {
		//           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar5 = FUN_006e94c4(lVar8);
		//           uVar5 = uVar5 & 1;
		//         }
		//         iVar11 = iVar11 + 1;
		//         bVar12 = bVar12 | uVar5 != 0;
		//       } while (iVar4 != iVar11);
		//     }
		//     bVar3 = (**(code **)(*param_1 + 0x448))(param_1,*(undefined8 *)(*param_1 + 0x450));
		//     lVar8 = *(long *)puVar2;
		//     bVar12 = bVar12 | bVar3;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     FUN_00711df0(uVar6,0);
		//   }
		//   return bVar12 & 1;
		// }
	}

	// RVA: 0x6E94E4
	public void ShowAchievementsUI(Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ShowAchievementsUI @ 0x6E94E4
		// // public void ShowAchievementsUI(Action<UIStatus> callback) { }
		//
		// byte FUN_006e94e4(ulong param_1,long *param_2)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   byte bVar3;
		//   int iVar4;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   long unaff_x20;
		//   int iVar11;
		//   byte bVar12;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01449d28);
		//     *(undefined1 *)(unaff_x20 + 0xb59) = 1;
		//   }
		//   puVar2 = PTR_DAT_0145a070;
		//   if (*(char *)((long)param_2 + 0x205) == '\0') {
		//     bVar12 = 0;
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar6 = FUN_00711f98(0);
		//     uVar7 = FUN_006dc15c(param_2);
		//     FUN_00711df0(uVar7,0);
		//     iVar4 = FUN_006e2cb0(param_2);
		//     puVar1 = PTR_DAT_0142e218;
		//     if (iVar4 < 1) {
		//       bVar12 = 0;
		//     }
		//     else {
		//       bVar12 = 0;
		//       iVar11 = 0;
		//       do {
		//         lVar8 = FUN_006e2ce4(param_2,iVar11);
		//         lVar10 = *(long *)puVar1;
		//         if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar10);
		//         }
		//         uVar9 = FUN_00b9efa4(lVar8,0,0);
		//         if ((uVar9 & 1) == 0) {
		//           uVar5 = 0;
		//         }
		//         else {
		//           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar5 = FUN_006e94c4(lVar8);
		//           uVar5 = uVar5 & 1;
		//         }
		//         iVar11 = iVar11 + 1;
		//         bVar12 = bVar12 | uVar5 != 0;
		//       } while (iVar4 != iVar11);
		//     }
		//     bVar3 = (**(code **)(*param_2 + 0x448))(param_2,*(undefined8 *)(*param_2 + 0x450));
		//     lVar8 = *(long *)puVar2;
		//     bVar12 = bVar12 | bVar3;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     FUN_00711df0(uVar6,0);
		//   }
		//   return bVar12 & 1;
		// }
	}

	// RVA: 0x6E963C
	public void ShowLeaderboardUI() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ShowLeaderboardUI @ 0x6E963C
		// // public void ShowLeaderboardUI() { }
		//
		// void FUN_006e963c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6E96D8
	public void ShowLeaderboardUI(string leaderboardId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ShowLeaderboardUI @ 0x6E96D8
		// // public void ShowLeaderboardUI(string leaderboardId) { }
		//
		// undefined4
		// FUN_006e96d8(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//             undefined8 param_5)
		//
		// {
		//   long unaff_x29;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong in_stack_00000010;
		//   ulong in_stack_00000018;
		//   undefined8 uStack0000000000000060;
		//   undefined8 uStack0000000000000070;
		//   undefined8 uStack0000000000000080;
		//   undefined8 uStack0000000000000090;
		//
		//   uStack0000000000000060 = param_4;
		//   uStack0000000000000070 = param_3;
		//   uStack0000000000000080 = param_2;
		//   uStack0000000000000090 = param_1;
		//   uVar1 = FUN_00ba3280(param_5,0);
		//   uVar2 = FUN_00ba3290(unaff_x29 + -0x30,0);
		//   in_stack_00000018 = 0;
		//   FUN_0074cc70(uVar1,uVar2,&stack0x00000018,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = in_stack_00000018 >> 0x20;
		//   FUN_0074d488(in_stack_00000018 & 0xffffffff,uVar4,0);
		//   uVar1 = FUN_00b99b1c(&stack0x00000060,0);
		//   uVar2 = FUN_00ba33bc(unaff_x29 + -0x30,0);
		//   uVar3 = FUN_00ba33cc(unaff_x29 + -0x30,0);
		//   in_stack_00000010 = 0;
		//   FUN_0074cc70(uVar2,uVar3,&stack0x00000010,0);
		//   uVar5 = in_stack_00000010 >> 0x20;
		//   FUN_0074d488(in_stack_00000010 & 0xffffffff,uVar5,0);
		//   uVar2 = FUN_00b99b1c(&stack0x00000060,0);
		//   FUN_00ba323c(uVar1,uVar4,uVar2,uVar5);
		//   return 0;
		// }
	}

	// RVA: 0x6E96C8
	public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ShowLeaderboardUI @ 0x6E96C8
		// // public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback) { }
		//
		// undefined4 FUN_006e96c8(void)
		//
		// {
		//   long unaff_x29;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong in_stack_00000010;
		//   ulong in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 in_stack_00000058;
		//   undefined8 in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000078;
		//   undefined8 in_stack_00000080;
		//   undefined8 in_stack_00000088;
		//   undefined8 in_stack_00000090;
		//   undefined8 in_stack_00000098;
		//
		//   FUN_00712110();
		//   in_stack_00000088 = in_stack_00000048;
		//   in_stack_00000080 = in_stack_00000040;
		//   in_stack_00000098 = in_stack_00000058;
		//   in_stack_00000090 = in_stack_00000050;
		//   in_stack_00000068 = in_stack_00000028;
		//   in_stack_00000060 = in_stack_00000020;
		//   in_stack_00000078 = in_stack_00000038;
		//   in_stack_00000070 = in_stack_00000030;
		//   uVar1 = FUN_00ba3280(unaff_x29 + -0x30,0);
		//   uVar2 = FUN_00ba3290(unaff_x29 + -0x30,0);
		//   in_stack_00000018 = 0;
		//   FUN_0074cc70(uVar1,uVar2,&stack0x00000018,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = in_stack_00000018 >> 0x20;
		//   FUN_0074d488(in_stack_00000018 & 0xffffffff,uVar4,0);
		//   uVar1 = FUN_00b99b1c(&stack0x00000060,0);
		//   uVar2 = FUN_00ba33bc(unaff_x29 + -0x30,0);
		//   uVar3 = FUN_00ba33cc(unaff_x29 + -0x30,0);
		//   in_stack_00000010 = 0;
		//   FUN_0074cc70(uVar2,uVar3,&stack0x00000010,0);
		//   uVar5 = in_stack_00000010 >> 0x20;
		//   FUN_0074d488(in_stack_00000010 & 0xffffffff,uVar5,0);
		//   uVar2 = FUN_00b99b1c(&stack0x00000060,0);
		//   FUN_00ba323c(uVar1,uVar4,uVar2,uVar5);
		//   return 0;
		// }
	}

	// RVA: 0x6E97BC
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$ShowLeaderboardUI @ 0x6E97BC
		// // public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }
		//
		// undefined4 FUN_006e97bc(void)
		//
		// {
		//   undefined4 in_stack_00000000;
		//
		//   return in_stack_00000000;
		// }
	}

	// RVA: 0x6E9AA8
	public void SetDefaultLeaderboardForUI(string lbid) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$SetDefaultLeaderboardForUI @ 0x6E9AA8
		// // public void SetDefaultLeaderboardForUI(string lbid) { }
		//
		// void FUN_006e9aa8(long param_1,undefined1 param_2 [16],float param_3,undefined1 param_4 [16],
		//                  undefined4 param_5)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   int iVar3;
		//   long in_x9;
		//   long in_x10;
		//   long *unaff_x19;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   float unaff_s9;
		//   float fStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   if (*(long *)(in_x9 + in_x10 * 8 + -8) == param_1) {
		//     iVar3 = FUN_00ba81b0(0);
		//     (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)FUN_00ba33bc();
		//     if (iVar3 < 0) {
		//       iVar3 = iVar3 + 1;
		//     }
		//     iVar3 = iVar3 >> 1;
		//   }
		//   else {
		//     plVar2 = (long *)FUN_006e5bb8();
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//     fStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar4 = (float)FUN_00ba33bc();
		//     (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)FUN_00ba33bc();
		//     iVar3 = (int)(fVar4 * 0.5);
		//   }
		//   fVar4 = (float)iVar3;
		//   fVar5 = fVar4 + fVar5 * -0.5;
		//   if ((*(char *)((long)unaff_x19 + 0x349) != '\0') &&
		//      ((*(byte *)((long)unaff_x19 + 0x324) & 5) == 0)) {
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_01440690 + 0x120);
		//     if ((*(byte *)(*unaff_x19 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_01440690)
		//        ) {
		//       plVar2 = (long *)FUN_006e5bb8();
		//       if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//       fStack0000000000000004 = fVar4;
		//       uStack000000000000000c = param_5;
		//       fVar6 = (float)FUN_00ba33cc();
		//       (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000004 = fVar4;
		//       uStack000000000000000c = param_5;
		//       fVar4 = (float)FUN_00ba33cc();
		//       iVar3 = (int)(fVar6 * 0.5);
		//     }
		//     else {
		//       iVar3 = FUN_00ba8208(0);
		//       (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000004 = fVar4;
		//       uStack000000000000000c = param_5;
		//       fVar4 = (float)FUN_00ba33cc();
		//       if (iVar3 < 0) {
		//         iVar3 = iVar3 + 1;
		//       }
		//       iVar3 = iVar3 >> 1;
		//     }
		//     unaff_s9 = (float)iVar3 + fVar4 * -0.5;
		//   }
		//   FUN_00ba3288((float)(int)fVar5,(long)unaff_x19 + 0x2f4,0);
		//   FUN_00ba3298((float)(int)unaff_s9,(long)unaff_x19 + 0x2f4,0);
		//   return;
		// }
	}

	// RVA: 0x6E4E98
	public void LoadFriends(ILocalUser user, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadFriends @ 0x6E4E98
		// // public void LoadFriends(ILocalUser user, Action<bool> callback) { }
		//
		// undefined8 FUN_006e4e98(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar1 = FUN_00b9efa4(param_1,0,0);
		//   if ((uVar1 & 1) != 0) {
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_00723254(param_1,*(undefined8 *)(unaff_x19 + 0x418),0);
		//     return uVar2;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6E3C8C
	public void LoadScores(ILeaderboard board, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$LoadScores @ 0x6E3C8C
		// // public void LoadScores(ILeaderboard board, Action<bool> callback) { }
		//
		// void FUN_006e3c8c(undefined1 param_1 [16],undefined1 param_2 [16],undefined8 param_3,
		//                  undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   long *plVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//   float fVar15;
		//   float fVar16;
		//   undefined8 uVar17;
		//   undefined8 uVar18;
		//   undefined8 uVar19;
		//   undefined4 uVar20;
		//   undefined4 uVar21;
		//   undefined4 uVar22;
		//   undefined8 unaff_d8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   undefined8 unaff_d12;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   do {
		//     fVar11 = (float)FUN_00940f44(unaff_d12,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s11;
		//     FUN_00ba3290(&stack0x00000010,0);
		//     fVar12 = (float)FUN_00940f44(0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s9;
		//     fVar13 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s9;
		//     fVar14 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//     fVar13 = (float)FUN_00940ef4(fVar13 + fVar14,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s10;
		//     fVar14 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s10;
		//     fVar15 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     uVar17 = FUN_00940ef4(fVar14 + fVar15,0);
		//     do {
		//       unaff_w22 = unaff_w22 + 1;
		//       lVar9 = FUN_00c2a1dc();
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (unaff_w21 <= unaff_w22) {
		//         iVar4 = FUN_00baf96c(lVar9,0);
		//         puVar3 = PTR_DAT_01440690;
		//         uVar22 = (undefined4)param_4;
		//         uVar21 = (undefined4)param_3;
		//         uVar20 = (undefined4)unaff_d8;
		//         if (iVar4 < 1) goto LAB_006e4084;
		//         iVar5 = 0;
		//         goto LAB_006e3e10;
		//       }
		//       lVar9 = FUN_00bafc40(lVar9,unaff_w22,0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       unaff_x23 = (long *)FUN_00880360(lVar9,*unaff_x26);
		//       if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar8 = (**(code **)(*unaff_x23 + 0x1b8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x1c0));
		//       uVar20 = (undefined4)unaff_d8;
		//     } while ((uVar8 & 1) == 0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = (float)uVar20;
		//     unaff_d12 = FUN_00ba3280(&stack0x00000010,0);
		//     unaff_d8 = uVar17;
		//     unaff_s11 = fVar11;
		//     unaff_s9 = fVar12;
		//     unaff_s10 = fVar13;
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   } while( true );
		// LAB_006e3e10:
		//   uVar21 = (undefined4)param_4;
		//   uVar20 = (undefined4)param_3;
		//   fVar14 = (float)unaff_d8;
		//   lVar9 = FUN_00c2a1dc();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar9 = FUN_00bafc40(lVar9,iVar5,0);
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   plVar10 = (long *)FUN_00880360(lVar9,*unaff_x26);
		//   if (unaff_x19 == (long *)0x0) {
		// LAB_006e3e70:
		//     plVar1 = (long *)0x0;
		//   }
		//   else {
		//     bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//     if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e3e70;
		//     plVar1 = unaff_x19;
		//     if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//       plVar1 = (long *)0x0;
		//     }
		//   }
		//   if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000010 =
		//        (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//   fStack0000000000000014 = fVar14;
		//   uStack0000000000000018 = uVar20;
		//   uStack000000000000001c = uVar21;
		//   fVar15 = (float)FUN_00ba3280(&stack0x00000010,0);
		//   if (plVar1 == (long *)0x0) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_00ba3b7c(lVar9,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//     fStack0000000000000014 = fVar14;
		//     uStack0000000000000018 = uVar20;
		//     uStack000000000000001c = uVar21;
		//     fVar16 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar7 = FUN_00ba3c54(lVar9,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//     fStack0000000000000014 = fVar14;
		//     uStack0000000000000018 = uVar20;
		//     uStack000000000000001c = uVar21;
		//     uVar18 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//     fStack0000000000000014 = fVar14;
		//     uStack0000000000000018 = uVar20;
		//     uStack000000000000001c = uVar21;
		//     uVar19 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar15 = (fVar15 - fVar11) + (float)iVar6;
		//     fVar16 = (fVar16 - fVar12) + (float)iVar7;
		//   }
		//   else {
		//     uStack0000000000000010 =
		//          (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//     fStack0000000000000014 = fVar14;
		//     uStack0000000000000018 = uVar20;
		//     uStack000000000000001c = uVar21;
		//     fVar16 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//     fStack0000000000000014 = fVar14;
		//     uStack0000000000000018 = uVar20;
		//     uStack000000000000001c = uVar21;
		//     uVar18 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//     fStack0000000000000014 = fVar14;
		//     uStack0000000000000018 = uVar20;
		//     uStack000000000000001c = uVar21;
		//     uVar19 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar15 = fVar15 - fVar11;
		//     fVar16 = fVar16 - fVar12;
		//   }
		//   FUN_00ba323c(fVar15,fVar16,uVar18,uVar19);
		//   unaff_d8 = 0;
		//   param_3 = 0;
		//   param_4 = 0;
		//   (**(code **)(*plVar10 + 1000))(0,plVar10,*(undefined8 *)(*plVar10 + 0x3f0));
		//   uVar22 = (undefined4)param_4;
		//   uVar21 = (undefined4)param_3;
		//   uVar20 = (undefined4)unaff_d8;
		//   iVar5 = iVar5 + 1;
		//   if (iVar4 == iVar5) {
		// LAB_006e4084:
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar20;
		//     uStack0000000000000018 = uVar21;
		//     uStack000000000000001c = uVar22;
		//     uVar18 = FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar20;
		//     uStack0000000000000018 = uVar21;
		//     uStack000000000000001c = uVar22;
		//     uVar19 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3b7c(lVar9,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00ba3be8(lVar9,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_00ba3c54(lVar9,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644();
		//     if (lVar9 != 0) {
		//       iVar7 = FUN_00ba3cc0(lVar9,0);
		//       FUN_00ba323c(uVar18,uVar19,(fVar13 - fVar11) + (float)iVar4 + (float)iVar5,
		//                    ((float)uVar17 - fVar12) + (float)iVar6 + (float)iVar7);
		//       (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//       return;
		//     }
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   goto LAB_006e3e10;
		// }
	}

	// RVA: 0x6E9B60
	public void RequestPermission(string scope, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$RequestPermission @ 0x6E9B60
		// // public void RequestPermission(string scope, Action<SignInStatus> callback) { }
		//
		// void FUN_006e9b60(long *param_1,undefined1 param_2 [16],undefined4 param_3,undefined1 param_4 [16],
		//                  undefined4 param_5)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   int iVar3;
		//   long in_x9;
		//   long *unaff_x19;
		//   float fVar4;
		//   float fVar5;
		//   float unaff_s8;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   bVar1 = *(byte *)(*param_1 + 0x120);
		//   if ((*(byte *)(in_x9 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(in_x9 + 200) + (ulong)bVar1 * 8 + -8) != *param_1)) {
		//     plVar2 = (long *)FUN_006e5bb8();
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar4 = (float)FUN_00ba33cc();
		//     (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)FUN_00ba33cc();
		//     iVar3 = (int)(fVar4 * 0.5);
		//   }
		//   else {
		//     iVar3 = FUN_00ba8208(0);
		//     (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)FUN_00ba33cc();
		//     if (iVar3 < 0) {
		//       iVar3 = iVar3 + 1;
		//     }
		//     iVar3 = iVar3 >> 1;
		//   }
		//   FUN_00ba3288((float)(int)unaff_s8,(long)unaff_x19 + 0x2f4,0);
		//   FUN_00ba3298((float)(int)((float)iVar3 + fVar5 * -0.5),(long)unaff_x19 + 0x2f4,0);
		//   return;
		// }
	}

	// RVA: 0x6E9C28
	public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$RequestPermissions @ 0x6E9C28
		// // public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) { }
		//
		// void FUN_006e9c28(void)
		//
		// {
		//   int unaff_w20;
		//
		//   FUN_00ba3298((float)unaff_w20);
		//   return;
		// }
	}

	// RVA: 0x6E9D64
	public bool HasPermission(string scope) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$HasPermission @ 0x6E9D64
		// // public bool HasPermission(string scope) { }
		//
		// void FUN_006e9d64(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   char cVar3;
		//   char cVar4;
		//   char cVar5;
		//   char cVar6;
		//   undefined4 uVar7;
		//   byte bVar8;
		//   bool bVar9;
		//   byte bVar10;
		//   uint uVar11;
		//   int iVar12;
		//   uint uVar13;
		//   ulong uVar14;
		//   long lVar15;
		//   undefined8 uVar16;
		//   undefined8 uVar17;
		//   code *pcVar18;
		//   long *unaff_x19;
		//   undefined8 *unaff_x24;
		//   long unaff_x29;
		//   float fVar19;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000014;
		//   char cStack0000000000000120;
		//   undefined8 uStack0000000000000121;
		//   undefined7 uStack0000000000000129;
		//   undefined1 uStack0000000000000130;
		//   undefined7 uStack0000000000000131;
		//   char cStack0000000000000138;
		//   undefined8 uStack0000000000000139;
		//   undefined7 uStack0000000000000141;
		//   undefined1 uStack0000000000000148;
		//   undefined7 uStack0000000000000149;
		//   char cStack0000000000000150;
		//   undefined8 uStack0000000000000151;
		//   undefined7 uStack0000000000000159;
		//   undefined1 uStack0000000000000160;
		//   undefined7 uStack0000000000000161;
		//   char cStack0000000000000168;
		//   undefined2 uStack0000000000000169;
		//   undefined1 uStack000000000000016b;
		//   undefined4 uStack000000000000016c;
		//   undefined4 uStack0000000000000170;
		//   undefined4 uStack0000000000000174;
		//
		//   uVar14 = FUN_006e7aa8();
		//   if ((uVar14 & 1) == 0) {
		//     return;
		//   }
		//   uVar11 = (**(code **)(*unaff_x19 + 0x378))();
		//   lVar15 = FUN_006e5658();
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(char *)(lVar15 + 0x378) == '\0') {
		//     lVar15 = FUN_0070ed34(0);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar15,0);
		//     bVar8 = FUN_006eb218();
		//   }
		//   else {
		//     iVar12 = FUN_00c334d4(0);
		//     if (iVar12 < 1) {
		//       uVar13 = 0;
		//     }
		//     else {
		//       lVar15 = FUN_0070ed34(0);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar15,0);
		//       uVar13 = FUN_006eb218();
		//       uVar13 = uVar13 & 1;
		//     }
		//     bVar8 = uVar13 != 0;
		//   }
		//   bVar8 = bVar8 & 1;
		//   *(byte *)(unaff_x19 + 0x34) = bVar8;
		//   puVar2 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dc578(bVar8);
		//   *(byte *)(unaff_x19 + 0x40) = bVar8;
		//   if (bVar8 != 0) {
		//     lVar15 = FUN_0070ed34(0);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar12 = FUN_0070e7c0(lVar15,0);
		//     if (iVar12 == 8) {
		//       lVar15 = FUN_006e5658();
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar16 = FUN_006af49c(lVar15,0);
		//       lVar15 = *(long *)PTR_DAT_0142e218;
		//       if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar15);
		//       }
		//       uVar14 = FUN_00b9c4f4(uVar16,0,0);
		//       if ((uVar14 & 1) != 0) {
		//         lVar15 = FUN_006e5658();
		//         uVar16 = FUN_006e0904();
		//         if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_006b086c(lVar15,uVar16,0);
		//       }
		//     }
		//   }
		//   lVar15 = FUN_0070ed34(0);
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar12 = FUN_0070e7c0(lVar15,0);
		//   if (iVar12 != 7) {
		//     return;
		//   }
		//   lVar15 = FUN_006e5658();
		//   if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uStack0000000000000014 = uVar11;
		//   uVar16 = FUN_006af49c(lVar15,0);
		//   uVar17 = FUN_006e0904();
		//   lVar15 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar15);
		//   }
		//   bVar10 = FUN_00b9efa4(uVar16,uVar17,0);
		//   bVar1 = bVar8 & (bVar10 ^ 1);
		//   FUN_006eb798(&stack0x00000120);
		//   uVar7 = uStack0000000000000170;
		//   cVar6 = cStack0000000000000168;
		//   cVar5 = cStack0000000000000150;
		//   cVar4 = cStack0000000000000138;
		//   cVar3 = cStack0000000000000120;
		//   *(ulong *)((long)unaff_x24 + 0x4f) = CONCAT71(uStack0000000000000131,uStack0000000000000130);
		//   unaff_x24[9] = CONCAT17(uStack0000000000000130,uStack0000000000000129);
		//   unaff_x24[8] = uStack0000000000000121;
		//   *(ulong *)((long)unaff_x24 + 0x2f) = CONCAT71(uStack0000000000000149,uStack0000000000000148);
		//   unaff_x24[1] = CONCAT17(uStack0000000000000160,uStack0000000000000159);
		//   *unaff_x24 = uStack0000000000000151;
		//   *(ulong *)((long)unaff_x24 + 0xf) = CONCAT71(uStack0000000000000161,uStack0000000000000160);
		//   unaff_x24[5] = CONCAT17(uStack0000000000000148,uStack0000000000000141);
		//   unaff_x24[4] = uStack0000000000000139;
		//   *(undefined1 *)(unaff_x29 + -0xd2) = uStack000000000000016b;
		//   *(undefined2 *)(unaff_x29 + -0xd4) = uStack0000000000000169;
		//   uStack000000000000000c = uStack0000000000000174;
		//   if (bVar1 == 1) {
		//     lVar15 = *(long *)puVar2;
		//     if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     bVar9 = (cVar4 != '\0' || cVar3 != '\0') || cVar5 != '\0';
		//     uVar16 = uStack0000000000000139;
		//   }
		//   else {
		//     bVar9 = false;
		//     uVar16 = uStack0000000000000139;
		//   }
		//   lVar15 = *(long *)puVar2;
		//   if (((*(byte *)(lVar15 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar15 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dc508(bVar9);
		//   uVar11 = uStack0000000000000014;
		//   if ((bVar1 & cVar6 == '\0') == 1) {
		//     lVar15 = FUN_0070ed34(0);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar15,0);
		//     FUN_006eb8d4();
		//     lVar15 = FUN_0070ed34(0);
		//     uVar11 = uStack0000000000000014;
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar15,0);
		//     (**(code **)(*unaff_x19 + 0x2d8))();
		// LAB_006ea164:
		//     lVar15 = FUN_0070ed34(0);
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar15,0);
		//     pcVar18 = *(code **)(*unaff_x19 + 0x2c8);
		//   }
		//   else {
		//     if ((((bVar10 | bVar8 ^ 0xff) & 1) == 0) || (cVar6 == '\0')) {
		//       if (cVar6 == '\0') goto LAB_006ea248;
		//       lVar15 = FUN_0070ed34(0);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar17 = FUN_0070e29c(lVar15,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar19 = (float)FUN_0074d260(uStack000000000000016c,uVar7,uVar17,uVar16,0);
		//       if (fVar19 == 2.0 || fVar19 < 2.0 != NAN(fVar19)) goto LAB_006ea248;
		//       lVar15 = FUN_0070ed34(0);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar15,0);
		//       FUN_006eb8d4();
		//       goto LAB_006ea164;
		//     }
		//     FUN_006eb8d4();
		//     lVar15 = FUN_0070ed34(0);
		//     uVar11 = uStack0000000000000014;
		//     if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar15,0);
		//     pcVar18 = *(code **)(*unaff_x19 + 0x2e8);
		//   }
		//   (*pcVar18)();
		// LAB_006ea248:
		//   uVar14 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar14 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar15 = FUN_006e0904();
		//   if (lVar15 != 0) {
		//     uVar13 = FUN_006e7aa8(lVar15);
		//     if ((uVar11 & uVar13 & 1) != 0) {
		//       lVar15 = FUN_0070ed34(0);
		//       if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar15,0);
		//     }
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E9E24
	public bool HasPermissions(string[] scopes) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$HasPermissions @ 0x6E9E24
		// // public bool HasPermissions(string[] scopes) { }
		//
		// void FUN_006e9e24(void)
		//
		// {
		//   undefined *puVar1;
		//   char cVar2;
		//   char cVar3;
		//   char cVar4;
		//   char cVar5;
		//   undefined4 uVar6;
		//   bool bVar7;
		//   int iVar8;
		//   uint uVar9;
		//   long lVar10;
		//   undefined8 uVar11;
		//   ulong uVar12;
		//   undefined8 uVar13;
		//   code *pcVar14;
		//   long *unaff_x19;
		//   uint unaff_w20;
		//   uint unaff_w21;
		//   uint uVar15;
		//   undefined8 *unaff_x24;
		//   long unaff_x29;
		//   float fVar16;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000014;
		//   char cStack0000000000000120;
		//   undefined8 uStack0000000000000121;
		//   undefined7 uStack0000000000000129;
		//   undefined1 uStack0000000000000130;
		//   undefined7 uStack0000000000000131;
		//   char cStack0000000000000138;
		//   undefined8 uStack0000000000000139;
		//   undefined7 uStack0000000000000141;
		//   undefined1 uStack0000000000000148;
		//   undefined7 uStack0000000000000149;
		//   char cStack0000000000000150;
		//   undefined8 uStack0000000000000151;
		//   undefined7 uStack0000000000000159;
		//   undefined1 uStack0000000000000160;
		//   undefined7 uStack0000000000000161;
		//   char cStack0000000000000168;
		//   undefined2 uStack0000000000000169;
		//   undefined1 uStack000000000000016b;
		//   undefined4 uStack000000000000016c;
		//   undefined4 uStack0000000000000170;
		//   undefined4 uStack0000000000000174;
		//
		//   puVar1 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dc578(unaff_w21);
		//   *(char *)(unaff_x19 + 0x40) = (char)unaff_w21;
		//   if (unaff_w21 != 0) {
		//     lVar10 = FUN_0070ed34(0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar8 = FUN_0070e7c0(lVar10,0);
		//     if (iVar8 == 8) {
		//       lVar10 = FUN_006e5658();
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar11 = FUN_006af49c(lVar10,0);
		//       lVar10 = *(long *)PTR_DAT_0142e218;
		//       if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar10);
		//       }
		//       uVar12 = FUN_00b9c4f4(uVar11,0,0);
		//       if ((uVar12 & 1) != 0) {
		//         lVar10 = FUN_006e5658();
		//         uVar11 = FUN_006e0904();
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_006b086c(lVar10,uVar11,0);
		//       }
		//     }
		//   }
		//   lVar10 = FUN_0070ed34(0);
		//   if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar8 = FUN_0070e7c0(lVar10,0);
		//   if (iVar8 != 7) {
		//     return;
		//   }
		//   lVar10 = FUN_006e5658();
		//   if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uStack0000000000000014 = unaff_w20;
		//   uVar11 = FUN_006af49c(lVar10,0);
		//   uVar13 = FUN_006e0904();
		//   lVar10 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar10);
		//   }
		//   uVar9 = FUN_00b9efa4(uVar11,uVar13,0);
		//   uVar15 = unaff_w21 & (uVar9 ^ 1);
		//   FUN_006eb798(&stack0x00000120);
		//   uVar6 = uStack0000000000000170;
		//   cVar5 = cStack0000000000000168;
		//   cVar4 = cStack0000000000000150;
		//   cVar3 = cStack0000000000000138;
		//   cVar2 = cStack0000000000000120;
		//   *(ulong *)((long)unaff_x24 + 0x4f) = CONCAT71(uStack0000000000000131,uStack0000000000000130);
		//   unaff_x24[9] = CONCAT17(uStack0000000000000130,uStack0000000000000129);
		//   unaff_x24[8] = uStack0000000000000121;
		//   *(ulong *)((long)unaff_x24 + 0x2f) = CONCAT71(uStack0000000000000149,uStack0000000000000148);
		//   unaff_x24[1] = CONCAT17(uStack0000000000000160,uStack0000000000000159);
		//   *unaff_x24 = uStack0000000000000151;
		//   *(ulong *)((long)unaff_x24 + 0xf) = CONCAT71(uStack0000000000000161,uStack0000000000000160);
		//   unaff_x24[5] = CONCAT17(uStack0000000000000148,uStack0000000000000141);
		//   unaff_x24[4] = uStack0000000000000139;
		//   *(undefined1 *)(unaff_x29 + -0xd2) = uStack000000000000016b;
		//   *(undefined2 *)(unaff_x29 + -0xd4) = uStack0000000000000169;
		//   uStack000000000000000c = uStack0000000000000174;
		//   if (uVar15 == 1) {
		//     lVar10 = *(long *)puVar1;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     bVar7 = (cVar3 != '\0' || cVar2 != '\0') || cVar4 != '\0';
		//     uVar11 = uStack0000000000000139;
		//   }
		//   else {
		//     bVar7 = false;
		//     uVar11 = uStack0000000000000139;
		//   }
		//   lVar10 = *(long *)puVar1;
		//   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dc508(bVar7);
		//   if ((uVar15 & cVar5 == '\0') == 1) {
		//     lVar10 = FUN_0070ed34(0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar10,0);
		//     FUN_006eb8d4();
		//     lVar10 = FUN_0070ed34(0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar10,0);
		//     (**(code **)(*unaff_x19 + 0x2d8))();
		//     uVar15 = uStack0000000000000014;
		// LAB_006ea164:
		//     lVar10 = FUN_0070ed34(0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar10,0);
		//     pcVar14 = *(code **)(*unaff_x19 + 0x2c8);
		//     uStack0000000000000014 = uVar15;
		//   }
		//   else {
		//     if ((((uVar9 | unaff_w21 ^ 0xffffffff) & 1) == 0) || (cVar5 == '\0')) {
		//       uVar15 = uStack0000000000000014;
		//       if (cVar5 == '\0') goto LAB_006ea248;
		//       lVar10 = FUN_0070ed34(0);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar13 = FUN_0070e29c(lVar10,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar16 = (float)FUN_0074d260(uStack000000000000016c,uVar6,uVar13,uVar11,0);
		//       if (fVar16 == 2.0 || fVar16 < 2.0 != NAN(fVar16)) goto LAB_006ea248;
		//       lVar10 = FUN_0070ed34(0);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar10,0);
		//       FUN_006eb8d4();
		//       goto LAB_006ea164;
		//     }
		//     FUN_006eb8d4();
		//     lVar10 = FUN_0070ed34(0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar10,0);
		//     pcVar14 = *(code **)(*unaff_x19 + 0x2e8);
		//   }
		//   (*pcVar14)();
		//   uVar15 = uStack0000000000000014;
		// LAB_006ea248:
		//   uVar12 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar12 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar10 = FUN_006e0904();
		//   if (lVar10 != 0) {
		//     uVar9 = FUN_006e7aa8(lVar10);
		//     if ((uVar15 & uVar9 & 1) != 0) {
		//       lVar10 = FUN_0070ed34(0);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar10,0);
		//     }
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E9F3C
	public bool GetLoading(ILeaderboard board) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetLoading @ 0x6E9F3C
		// // public bool GetLoading(ILeaderboard board) { }
		//
		// void FUN_006e9f3c(long param_1)
		//
		// {
		//   char cVar1;
		//   char cVar2;
		//   char cVar3;
		//   char cVar4;
		//   undefined4 uVar5;
		//   bool bVar6;
		//   uint uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   ulong uVar10;
		//   long lVar11;
		//   code *pcVar12;
		//   long *unaff_x19;
		//   uint unaff_w20;
		//   uint unaff_w21;
		//   uint uVar13;
		//   undefined8 *unaff_x24;
		//   long *unaff_x28;
		//   long unaff_x29;
		//   float fVar14;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000014;
		//   char cStack0000000000000120;
		//   undefined8 uStack0000000000000121;
		//   undefined7 uStack0000000000000129;
		//   undefined1 uStack0000000000000130;
		//   undefined7 uStack0000000000000131;
		//   char cStack0000000000000138;
		//   undefined8 uStack0000000000000139;
		//   undefined7 uStack0000000000000141;
		//   undefined1 uStack0000000000000148;
		//   undefined7 uStack0000000000000149;
		//   char cStack0000000000000150;
		//   undefined8 uStack0000000000000151;
		//   undefined7 uStack0000000000000159;
		//   undefined1 uStack0000000000000160;
		//   undefined7 uStack0000000000000161;
		//   char cStack0000000000000168;
		//   undefined2 uStack0000000000000169;
		//   undefined1 uStack000000000000016b;
		//   undefined4 uStack000000000000016c;
		//   undefined4 uStack0000000000000170;
		//   undefined4 uStack0000000000000174;
		//
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uStack0000000000000014 = unaff_w20;
		//   uVar8 = FUN_006af49c(param_1,0);
		//   uVar9 = FUN_006e0904();
		//   lVar11 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar11);
		//   }
		//   uVar7 = FUN_00b9efa4(uVar8,uVar9,0);
		//   uVar13 = unaff_w21 & (uVar7 ^ 1);
		//   FUN_006eb798(&stack0x00000120);
		//   uVar5 = uStack0000000000000170;
		//   cVar4 = cStack0000000000000168;
		//   cVar3 = cStack0000000000000150;
		//   cVar2 = cStack0000000000000138;
		//   cVar1 = cStack0000000000000120;
		//   *(ulong *)((long)unaff_x24 + 0x4f) = CONCAT71(uStack0000000000000131,uStack0000000000000130);
		//   unaff_x24[9] = CONCAT17(uStack0000000000000130,uStack0000000000000129);
		//   unaff_x24[8] = uStack0000000000000121;
		//   *(ulong *)((long)unaff_x24 + 0x2f) = CONCAT71(uStack0000000000000149,uStack0000000000000148);
		//   unaff_x24[1] = CONCAT17(uStack0000000000000160,uStack0000000000000159);
		//   *unaff_x24 = uStack0000000000000151;
		//   *(ulong *)((long)unaff_x24 + 0xf) = CONCAT71(uStack0000000000000161,uStack0000000000000160);
		//   unaff_x24[5] = CONCAT17(uStack0000000000000148,uStack0000000000000141);
		//   unaff_x24[4] = uStack0000000000000139;
		//   *(undefined1 *)(unaff_x29 + -0xd2) = uStack000000000000016b;
		//   *(undefined2 *)(unaff_x29 + -0xd4) = uStack0000000000000169;
		//   uStack000000000000000c = uStack0000000000000174;
		//   if (uVar13 == 1) {
		//     if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     bVar6 = (cVar2 != '\0' || cVar1 != '\0') || cVar3 != '\0';
		//     uVar8 = uStack0000000000000139;
		//   }
		//   else {
		//     bVar6 = false;
		//     uVar8 = uStack0000000000000139;
		//   }
		//   if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dc508(bVar6);
		//   if ((uVar13 & cVar4 == '\0') == 1) {
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar11,0);
		//     FUN_006eb8d4();
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar11,0);
		//     (**(code **)(*unaff_x19 + 0x2d8))();
		//     uVar13 = uStack0000000000000014;
		// LAB_006ea164:
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar11,0);
		//     pcVar12 = *(code **)(*unaff_x19 + 0x2c8);
		//     uStack0000000000000014 = uVar13;
		//   }
		//   else {
		//     if ((((uVar7 | unaff_w21 ^ 0xffffffff) & 1) == 0) || (cVar4 == '\0')) {
		//       uVar13 = uStack0000000000000014;
		//       if (cVar4 == '\0') goto LAB_006ea248;
		//       lVar11 = FUN_0070ed34(0);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar9 = FUN_0070e29c(lVar11,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar14 = (float)FUN_0074d260(uStack000000000000016c,uVar5,uVar9,uVar8,0);
		//       if (fVar14 == 2.0 || fVar14 < 2.0 != NAN(fVar14)) goto LAB_006ea248;
		//       lVar11 = FUN_0070ed34(0);
		//       if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar11,0);
		//       FUN_006eb8d4();
		//       goto LAB_006ea164;
		//     }
		//     FUN_006eb8d4();
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar11,0);
		//     pcVar12 = *(code **)(*unaff_x19 + 0x2e8);
		//   }
		//   (*pcVar12)();
		//   uVar13 = uStack0000000000000014;
		// LAB_006ea248:
		//   uVar10 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar10 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar11 = FUN_006e0904();
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar7 = FUN_006e7aa8(lVar11);
		//   if ((uVar13 & uVar7 & 1) != 0) {
		//     lVar11 = FUN_0070ed34(0);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar11,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E9FF4
	public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$RegisterInvitationDelegate @ 0x6E9FF4
		// // public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg) { }
		//
		// void FUN_006e9ff4(undefined8 param_1,undefined1 param_2 [16],undefined1 param_3 [16])
		//
		// {
		//   undefined2 uVar1;
		//   bool bVar2;
		//   uint uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   undefined2 in_w9;
		//   code *pcVar6;
		//   undefined1 in_w10;
		//   int in_w11;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   uint unaff_w21;
		//   uint unaff_w22;
		//   int unaff_w23;
		//   undefined8 *unaff_x24;
		//   uint unaff_w25;
		//   long unaff_x26;
		//   int unaff_w27;
		//   long *unaff_x28;
		//   long unaff_x29;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000168;
		//   undefined4 in_stack_00000170;
		//
		//   uVar8 = param_3._0_8_;
		//   unaff_x24[1] = param_2._8_8_;
		//   *unaff_x24 = param_2._0_8_;
		//   *(undefined8 *)((long)unaff_x24 + 0xf) = param_1;
		//   unaff_x24[5] = param_3._8_8_;
		//   unaff_x24[4] = uVar8;
		//   *(undefined1 *)(unaff_x29 + -0xd2) = in_w10;
		//   *(undefined2 *)(unaff_x29 + -0xd4) = in_w9;
		//   if (unaff_w25 == 1) {
		//     if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     bVar2 = (unaff_w20 != 0 || in_w11 != 0) || unaff_w23 != 0;
		//   }
		//   else {
		//     bVar2 = false;
		//   }
		//   if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dc508(bVar2);
		//   if ((unaff_w25 & unaff_w27 == 0) == 1) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar4,0);
		//     uVar8 = unaff_x24[8];
		//     uVar1 = *(undefined2 *)(unaff_x29 + -0xd4);
		//     *(undefined8 *)(unaff_x26 + 0x61) = unaff_x24[9];
		//     *(undefined8 *)(unaff_x26 + 0x59) = uVar8;
		//     uVar8 = unaff_x24[4];
		//     *(undefined8 *)(unaff_x26 + 0x79) = unaff_x24[5];
		//     *(undefined8 *)(unaff_x26 + 0x71) = uVar8;
		//     uVar8 = *unaff_x24;
		//     *(undefined8 *)(unaff_x26 + 0x91) = unaff_x24[1];
		//     *(undefined8 *)(unaff_x26 + 0x89) = uVar8;
		//     *(undefined2 *)(unaff_x26 + 0xa1) = uVar1;
		//     FUN_006eb8d4();
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar4,0);
		//     (**(code **)(*unaff_x19 + 0x2d8))();
		// LAB_006ea164:
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar4,0);
		//     pcVar6 = *(code **)(*unaff_x19 + 0x2c8);
		//   }
		//   else {
		//     if ((((unaff_w22 | unaff_w21 ^ 0xffffffff) & 1) == 0) || (unaff_w27 == 0)) {
		//       if (unaff_w27 == 0) goto LAB_006ea248;
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar9 = FUN_0070e29c(lVar4,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar7 = (float)FUN_0074d260(in_stack_00000168._4_4_,in_stack_00000170,uVar9,uVar8,0);
		//       if (fVar7 == 2.0 || fVar7 < 2.0 != NAN(fVar7)) goto LAB_006ea248;
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar4,0);
		//       FUN_006eb8d4();
		//       goto LAB_006ea164;
		//     }
		//     uVar1 = *(undefined2 *)(unaff_x29 + -0xd4);
		//     uVar8 = *unaff_x24;
		//     *(undefined8 *)(unaff_x26 + 0x39) = unaff_x24[1];
		//     *(undefined8 *)(unaff_x26 + 0x31) = uVar8;
		//     *(undefined2 *)(unaff_x26 + 0x49) = uVar1;
		//     FUN_006eb8d4();
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar4,0);
		//     pcVar6 = *(code **)(*unaff_x19 + 0x2e8);
		//   }
		//   (*pcVar6)();
		// LAB_006ea248:
		//   uVar5 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar5 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar4 = FUN_006e0904();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = FUN_006e7aa8(lVar4);
		//   if ((in_stack_00000010._4_4_ & uVar3 & 1) != 0) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar4,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EA0BC
	internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$HandleLoadingScores @ 0x6EA0BC
		// // internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback) { }
		//
		// void FUN_006ea0bc(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined1 param_4 [16])
		//
		// {
		//   undefined2 uVar1;
		//   uint uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   undefined8 *unaff_x24;
		//   long unaff_x26;
		//   long unaff_x29;
		//   undefined8 uVar5;
		//   undefined1 in_stack_00000008;
		//   undefined1 uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   undefined1 uStack00000000000000c8;
		//   undefined8 uStack00000000000000d8;
		//   undefined1 uStack00000000000000e0;
		//   undefined8 uStack00000000000000f0;
		//   undefined8 uStack0000000000000108;
		//   undefined1 uStack0000000000000110;
		//   undefined1 uStack0000000000000113;
		//   undefined4 uStack0000000000000114;
		//   undefined4 uStack0000000000000118;
		//
		//   uVar1 = *(undefined2 *)(unaff_x29 + -0xd4);
		//   uStack00000000000000f0 = *(undefined8 *)((long)unaff_x24 + 0x2f);
		//   uStack00000000000000c8 = uStack0000000000000010;
		//   *(long *)(unaff_x26 + 0x61) = param_4._8_8_;
		//   *(long *)(unaff_x26 + 0x59) = param_4._0_8_;
		//   uVar5 = unaff_x24[4];
		//   uStack0000000000000113 = *(undefined1 *)(unaff_x29 + -0xd2);
		//   uStack00000000000000e0 = in_stack_00000008;
		//   uStack0000000000000108 = *(undefined8 *)((long)unaff_x24 + 0xf);
		//   *(undefined8 *)(unaff_x26 + 0x79) = unaff_x24[5];
		//   *(undefined8 *)(unaff_x26 + 0x71) = uVar5;
		//   uVar5 = *unaff_x24;
		//   *(undefined8 *)(unaff_x26 + 0x91) = unaff_x24[1];
		//   *(undefined8 *)(unaff_x26 + 0x89) = uVar5;
		//   uStack0000000000000110 = 1;
		//   *(undefined2 *)(unaff_x26 + 0xa1) = uVar1;
		//   uStack00000000000000d8 = param_1;
		//   uStack0000000000000114 = param_2;
		//   uStack0000000000000118 = param_3;
		//   FUN_006eb8d4();
		//   lVar3 = FUN_0070ed34(0);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar3,0);
		//   (**(code **)(*unaff_x19 + 0x2d8))();
		//   lVar3 = FUN_0070ed34(0);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar3,0);
		//   (**(code **)(*unaff_x19 + 0x2c8))();
		//   uVar4 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar4 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar3 = FUN_006e0904();
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar2 = FUN_006e7aa8(lVar3);
		//   if ((uStack0000000000000014 & uVar2 & 1) != 0) {
		//     lVar3 = FUN_0070ed34(0);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar3,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E5000
	internal IUserProfile[] GetFriends() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$GetFriends @ 0x6E5000
		// // internal IUserProfile[] GetFriends() { }
		//
		// undefined8 FUN_006e5000(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   long *plVar1;
		//   long unaff_x19;
		//
		//   plVar1 = (long *)FUN_00870fe4(param_2,param_3,*param_1);
		//   *(long **)(unaff_x19 + 0x428) = plVar1;
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   (**(code **)(*plVar1 + 0x468))(plVar1,*(undefined8 *)(*plVar1 + 0x470));
		//   return *(undefined8 *)(unaff_x19 + 0x428);
		// }
	}

	// RVA: 0x6E7B28
	private string MapId(string id) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$MapId @ 0x6E7B28
		// // private string MapId(string id) { }
		//
		// bool FUN_006e7b28(long param_1)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_006e7aa8(param_1);
		//   if ((uVar1 & 1) == 0) {
		//     lVar2 = FUN_006e5bb8();
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (*(char *)(lVar2 + 0x154) == '\0') goto LAB_006e7b64;
		//   }
		//   if ((*(char *)(unaff_x19 + 0x151) == '\0') && (*(char *)(unaff_x19 + 0x152) != '\0')) {
		//     return true;
		//   }
		// LAB_006e7b64:
		//   return *(char *)(unaff_x19 + 0x154) != '\0';
		// }
	}

	// RVA: -1
	private static Action<T> ToOnGameThread<T>(Action<T> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x6EA370
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform$$.cctor @ 0x6EA370
		// // private static void .cctor() { }
		//
		// void FUN_006ea370(undefined8 param_1,undefined4 param_2,undefined4 param_3,undefined1 param_4 [16])
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   uint unaff_w22;
		//   undefined8 *unaff_x24;
		//   long unaff_x29;
		//   undefined1 in_stack_00000008;
		//   undefined1 in_stack_00000010;
		//   undefined1 uStack0000000000000018;
		//   undefined8 uStack0000000000000019;
		//   undefined7 uStack0000000000000021;
		//   undefined1 uStack0000000000000028;
		//   undefined7 uStack0000000000000029;
		//   undefined1 uStack0000000000000030;
		//   undefined8 uStack0000000000000031;
		//   undefined7 uStack0000000000000039;
		//   undefined1 uStack0000000000000040;
		//   undefined7 uStack0000000000000041;
		//   undefined8 uStack0000000000000049;
		//   undefined7 uStack0000000000000051;
		//   undefined1 uStack0000000000000058;
		//   undefined7 uStack0000000000000059;
		//   undefined2 uStack0000000000000061;
		//   undefined1 uStack0000000000000063;
		//   undefined4 uStack0000000000000064;
		//   undefined4 uStack0000000000000068;
		//
		//   uStack0000000000000019 = param_4._0_8_;
		//   uStack0000000000000061 = *(undefined2 *)(unaff_x29 + -0xd4);
		//   uStack0000000000000029 = (undefined7)((ulong)param_1 >> 8);
		//   uStack0000000000000018 = in_stack_00000010;
		//   uStack0000000000000021 = param_4._8_7_;
		//   uStack0000000000000028 = param_4[0xf];
		//   uStack0000000000000031 = unaff_x24[4];
		//   uStack0000000000000041 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0x2f) >> 8);
		//   uStack0000000000000063 = *(undefined1 *)(unaff_x29 + -0xd2);
		//   uStack0000000000000039 = (undefined7)unaff_x24[5];
		//   uStack0000000000000040 = (undefined1)((ulong)unaff_x24[5] >> 0x38);
		//   uStack0000000000000030 = in_stack_00000008;
		//   uStack0000000000000049 = *unaff_x24;
		//   uStack0000000000000059 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0xf) >> 8);
		//   uStack0000000000000051 = (undefined7)unaff_x24[1];
		//   uStack0000000000000058 = (undefined1)((ulong)unaff_x24[1] >> 0x38);
		//   uStack0000000000000064 = param_2;
		//   uStack0000000000000068 = param_3;
		//   FUN_006eb8d4();
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar2,0);
		//   (**(code **)(*unaff_x19 + 0x2c8))();
		//   uVar3 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar3 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar2 = FUN_006e0904();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_006e7aa8(lVar2);
		//   if ((unaff_w22 & uVar1 & 1) != 0) {
		//     lVar2 = FUN_0070ed34(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar2,0);
		//   }
		//   return;
		// }
	}
}
}
