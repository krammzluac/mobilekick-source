// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4104 | Namespace: GooglePlayGames.Android | Type: AndroidTurnBasedMultiplayerClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidTurnBasedMultiplayerClient : ITurnBasedMultiplayerClient
{
	// Fields
	private AndroidJavaObject mClient; // 0x10
	private AndroidClient mAndroidClient; // 0x18
	private Action<TurnBasedMatch, bool> mMatchDelegate; // 0x20

	// Properties
	public Action<TurnBasedMatch, bool> MatchDelegate { get; }

	// Methods

	// RVA: 0xA179DC
	public void .ctor(AndroidClient androidClient, AndroidJavaObject account) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$.ctor @ 0xA179DC
		// // public void .ctor(AndroidClient androidClient, AndroidJavaObject account) { }
		//
		// undefined4 FUN_00a179dc(undefined8 param_1)
		//
		// {
		//   undefined4 uVar1;
		//   code *pcVar2;
		//   void *__s;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long in_x10;
		//   long unaff_x19;
		//   size_t __size;
		//   long unaff_x27;
		//   undefined8 uStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   long lStack0000000000000010;
		//   undefined8 uStack0000000000000018;
		//   undefined8 uStack0000000000000020;
		//   undefined4 uStack0000000000000028;
		//   undefined1 uStack000000000000002c;
		//
		//   lStack0000000000000010 = in_x10 + 0x4b0;
		//   uStack0000000000000008 = 0xc;
		//   uStack0000000000000018 = 0xf;
		//   uStack0000000000000020 = 0x100000000;
		//   uStack0000000000000028 = 0x30;
		//   uStack000000000000002c = 0;
		//   uStack0000000000000000 = param_1;
		//   pcVar2 = (code *)FUN_00525598();
		//   *(code **)(unaff_x27 + 0xf88) = pcVar2;
		//   if (pcVar2 != (code *)0x0) {
		//     if (unaff_x19 == 0) {
		//       uVar1 = (*pcVar2)();
		//       __s = (void *)0x0;
		//     }
		//     else {
		//       __size = *(size_t *)(unaff_x19 + 0x18);
		//       __s = malloc(__size);
		//       memset(__s,0,__size);
		//       uVar1 = (**(code **)(unaff_x27 + 0xf88))();
		//       if ((__s != (void *)0x0) && (uVar5 = *(ulong *)(unaff_x19 + 0x18), 0 < (int)uVar5)) {
		//         uVar4 = 0;
		//         do {
		//           *(undefined1 *)(unaff_x19 + 0x20 + uVar4) = *(undefined1 *)((long)__s + uVar4);
		//           uVar4 = uVar4 + 1;
		//         } while ((uVar5 & 0xffffffff) != uVar4);
		//       }
		//     }
		//     FUN_005257ec(__s);
		//     return uVar1;
		//   }
		//   uVar3 = FUN_0051fe1c("Unable to find method for p/invoke: \'RegQueryValueEx\'");
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar3,0,0);
		// }
	}

	// RVA: 0xA17C2C
	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$CreateQuickMatch @ 0xA17C2C
		// // public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback) { }
		//
		// void FUN_00a17c2c(void)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long unaff_x25;
		//   char *pcStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   char *pcStack0000000000000010;
		//   undefined8 uStack0000000000000018;
		//   undefined8 uStack0000000000000020;
		//   undefined4 uStack0000000000000028;
		//   undefined1 uStack000000000000002c;
		//
		//   pcStack0000000000000000 = "advapi32.dll";
		//   uStack0000000000000008 = 0xc;
		//   pcStack0000000000000010 = "RegQueryValueEx";
		//   uStack0000000000000018 = 0xf;
		//   uStack0000000000000020 = 0x100000000;
		//   uStack0000000000000028 = 0x30;
		//   uStack000000000000002c = 0;
		//   pcVar1 = (code *)FUN_00525598();
		//   *(code **)(unaff_x25 + 0xf98) = pcVar1;
		//   if (pcVar1 != (code *)0x0) {
		//     (*pcVar1)();
		//     return;
		//   }
		//   uVar2 = FUN_0051fe1c("Unable to find method for p/invoke: \'RegQueryValueEx\'");
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA17C3C
	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$CreateQuickMatch @ 0xA17C3C
		// // public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, TurnBasedMatch> callback) { }
		//
		// void FUN_00a17c3c(undefined8 param_1)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long in_x10;
		//   long unaff_x25;
		//   undefined8 uStack0000000000000000;
		//   long lStack0000000000000010;
		//   undefined8 uStack0000000000000018;
		//   undefined8 uStack0000000000000020;
		//   undefined4 uStack0000000000000028;
		//   undefined1 uStack000000000000002c;
		//
		//   lStack0000000000000010 = in_x10 + 0x4b0;
		//   uStack0000000000000018 = 0xf;
		//   uStack0000000000000020 = 0x100000000;
		//   uStack0000000000000028 = 0x30;
		//   uStack000000000000002c = 0;
		//   uStack0000000000000000 = param_1;
		//   pcVar1 = (code *)FUN_00525598();
		//   *(code **)(unaff_x25 + 0xf98) = pcVar1;
		//   if (pcVar1 != (code *)0x0) {
		//     (*pcVar1)();
		//     return;
		//   }
		//   uVar2 = FUN_0051fe1c("Unable to find method for p/invoke: \'RegQueryValueEx\'");
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0xA18584
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$CreateWithInvitationScreen @ 0xA18584
		// // public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback) { }
		//
		// long FUN_00a18584(ulong param_1)
		//
		// {
		//   bool in_ZR;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   byte unaff_w19;
		//   long lVar3;
		//
		//   if (in_ZR) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = 0;
		//     if ((int)param_1 != 0x3fa) {
		//       FUN_00a18260(param_1,param_1 & 0xffffffff);
		//       uVar1 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145c8a0);
		//       uVar2 = FUN_00a1861c();
		//       lVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145c398);
		//       FUN_00932a3c(lVar3,0);
		//       *(undefined8 *)(lVar3 + 0x18) = uVar1;
		//       *(undefined8 *)(lVar3 + 0x30) = uVar2;
		//       *(byte *)(lVar3 + 0x39) = unaff_w19 & 1;
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0xA18660
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$CreateWithInvitationScreen @ 0xA18660
		// // public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, TurnBasedMatch> callback) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA187BC
	private AndroidJavaObject StringListToAndroidJavaObject(List<string> list) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$StringListToAndroidJavaObject @ 0xA187BC
		// // private AndroidJavaObject StringListToAndroidJavaObject(List<string> list) { }
		//
		// long * FUN_00a187bc(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long lVar5;
		//   long extraout_x1;
		//   long *unaff_x19;
		//   ulong uVar6;
		//   int unaff_w24;
		//   undefined4 uStack000000000000000c;
		//
		//   lVar1 = FUN_005331c4(*param_1,0x100);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   uVar6 = 0;
		//   do {
		//     uStack000000000000000c = (undefined4)*(undefined8 *)(lVar1 + 0x18);
		//     uVar3 = FUN_00a17780();
		//     if ((int)uVar3 != 0) {
		//       FUN_00a18260(uVar3,uVar3 & 0xffffffff);
		//       if (extraout_x1 != 0) {
		//         return *(long **)(extraout_x1 + 0x30);
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = thunk_FUN_00bd913c(0,lVar1 + 0x20,0);
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x19 + 3) <= uVar6) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x19[uVar6 + 4] = lVar4;
		//     uVar6 = uVar6 + 1;
		//   } while ((long)uVar6 < (long)unaff_w24);
		//   return unaff_x19;
		// }
	}

	// RVA: 0xA18960
	public void GetAllInvitations(Action<Invitation[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$GetAllInvitations @ 0xA18960
		// // public void GetAllInvitations(Action<Invitation[]> callback) { }
		//
		// void FUN_00a18960(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   uint uVar3;
		//   int iVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar7;
		//   undefined4 unaff_w22;
		//   undefined4 unaff_w23;
		//   uint uVar8;
		//   long lVar9;
		//   long lVar10;
		//   long unaff_x27;
		//   int iVar11;
		//
		//   FUN_006f7784();
		//   *(undefined4 *)(unaff_x19 + 0x1c) = unaff_w23;
		//   *(undefined4 *)(unaff_x19 + 0x20) = unaff_w22;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_01442900,*(undefined4 *)(unaff_x20 + 0x18));
		//   uVar8 = 0;
		//   *(long *)(unaff_x19 + 0x10) = lVar5;
		//   do {
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar5 + 0x18) <= (int)uVar8) {
		//       uVar8 = 0;
		//       while( true ) {
		//         if (*(long *)(unaff_x19 + 0x10) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(*(long *)(unaff_x19 + 0x10) + 0x18) <= (int)uVar8) {
		//           return;
		//         }
		//         lVar5 = *(long *)(unaff_x19 + 0x10);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar10 = (long)(int)uVar8;
		//         if (*(uint *)(lVar5 + 0x18) <= uVar8) break;
		//         uVar8 = uVar8 + 1;
		//         *(int *)(unaff_x19 + 0x18) =
		//              *(int *)(lVar5 + lVar10 * 0x14 + 0x28) + *(int *)(unaff_x19 + 0x18);
		//       }
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar5 = *(long *)(unaff_x19 + 0x10);
		//     lVar10 = (long)(int)uVar8;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar8) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     iVar1 = *(int *)(unaff_x20 + lVar10 * 4 + 0x20);
		//     if (unaff_x27 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x27 + 0x18) <= uVar8) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     iVar2 = *(int *)(unaff_x27 + lVar10 * 4 + 0x20);
		//     if (uVar8 == 0) {
		//       iVar11 = 0;
		//     }
		//     else {
		//       lVar9 = *(long *)(unaff_x19 + 0x10);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = uVar8 - 1;
		//       if (*(uint *)(lVar9 + 0x18) <= uVar3) {
		//         uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       lVar7 = *(long *)(unaff_x19 + 0x10);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar7 + 0x18) <= uVar3) {
		//         uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       iVar11 = *(int *)(lVar7 + (long)(int)uVar3 * 0x14 + 0x28) +
		//                *(int *)(lVar9 + (long)(int)uVar3 * 0x14 + 0x2c);
		//     }
		//     iVar4 = iVar2 - iVar1;
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar5 + 0x18) <= uVar8) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar5 = lVar5 + lVar10 * 0x14;
		//     *(int *)(lVar5 + 0x20) = iVar1;
		//     *(int *)(lVar5 + 0x24) = iVar2;
		//     *(int *)(lVar5 + 0x28) = iVar4;
		//     *(int *)(lVar5 + 0x2c) = iVar11;
		//     *(int *)(lVar5 + 0x30) = iVar11 + iVar4;
		//     lVar5 = *(long *)(unaff_x19 + 0x10);
		//     uVar8 = uVar8 + 1;
		//   } while( true );
		// }
	}

	// RVA: 0xA18C58
	public void GetAllMatches(Action<TurnBasedMatch[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$GetAllMatches @ 0xA18C58
		// // public void GetAllMatches(Action<TurnBasedMatch[]> callback) { }
		//
		// void thunk_FUN_00a18cd4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA18F64
	public void GetMatch(string matchId, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$GetMatch @ 0xA18F64
		// // public void GetMatch(string matchId, Action<bool, TurnBasedMatch> callback) { }
		//
		// undefined8 FUN_00a18f64(int param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   uint uVar4;
		//
		//   if ((DAT_014f0fb3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145d9c0);
		//     DAT_014f0fb3 = 1;
		//   }
		//   puVar1 = PTR_DAT_01439928;
		//   uVar4 = 0;
		//   while( true ) {
		//     lVar3 = *(long *)puVar1;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x80);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) <= (int)uVar4) {
		//       return 0;
		//     }
		//     lVar3 = *(long *)puVar1;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x80);
		//     if (lVar3 == 0) break;
		//     if (*(uint *)(lVar3 + 0x18) <= uVar4) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar3 = *(long *)(lVar3 + (long)(int)uVar4 * 8 + 0x20);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x10) == param_1) {
		//       lVar3 = *(long *)puVar1;
		//       if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar3 = *(long *)puVar1;
		//       }
		//       lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x80);
		//       if (lVar3 != 0) {
		//         if (uVar4 < *(uint *)(lVar3 + 0x18)) {
		//           return *(undefined8 *)(lVar3 + (long)(int)uVar4 * 8 + 0x20);
		//         }
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar4 + 1;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA19258
	private void GetMatchAndroidJavaObject(string matchId, Action<bool, AndroidJavaObject> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$GetMatchAndroidJavaObject @ 0xA19258
		// // private void GetMatchAndroidJavaObject(string matchId, Action<bool, AndroidJavaObject> callback) { }
		//
		// void FUN_00a19258(long param_1)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   undefined1 uVar3;
		//   undefined1 uVar4;
		//   short sVar5;
		//   undefined *puVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   undefined8 *puVar10;
		//   undefined8 *in_x9;
		//   int unaff_w19;
		//   int iVar11;
		//   ulong uVar12;
		//   long unaff_x22;
		//   int unaff_w23;
		//   long lVar13;
		//   long unaff_x24;
		//   undefined8 uVar14;
		//   long unaff_x25;
		//   int unaff_w26;
		//   int iVar15;
		//   int unaff_w27;
		//   long *in_stack_00000008;
		//   undefined8 *in_stack_00000010;
		//   undefined8 *in_stack_00000018;
		//   long in_stack_00000020;
		//   int in_stack_00000028;
		//   undefined4 uStack000000000000002c;
		//
		// code_r0x00a19258:
		//   FUN_00e3c17c(param_1,unaff_x25,*in_x9);
		//   unaff_w27 = unaff_w27 + 3;
		//   unaff_w26 = unaff_w26 + 3;
		//   if (unaff_w23 <= unaff_w27) {
		// LAB_00a194cc:
		//     if (((*(byte *)(*(long *)PTR_DAT_01426eb8 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01426eb8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00e3e048();
		//     puVar6 = PTR_DAT_01444bc0;
		//     lVar8 = *(long *)PTR_DAT_01444bc0;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar8 = *(long *)puVar6;
		//     }
		//     puVar10 = *(undefined8 **)(lVar8 + 0xb8);
		//     lVar13 = puVar10[1];
		//     if (lVar13 == 0) {
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         puVar10 = *(undefined8 **)(*(long *)puVar6 + 0xb8);
		//       }
		//       uVar14 = *puVar10;
		//       lVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01443458);
		//       FUN_00e69ba8(lVar13,uVar14,*(undefined8 *)PTR_DAT_0142cfb8,*(undefined8 *)PTR_DAT_0144d658);
		//       *(long *)(*(long *)(*(long *)puVar6 + 0xb8) + 8) = lVar13;
		//     }
		//     if (in_stack_00000020 != 0) {
		//       FUN_00e3e17c(in_stack_00000020,lVar13,*(undefined8 *)PTR_DAT_0142af70);
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar14 = FUN_00e3e1ec();
		//       *in_stack_00000018 = uVar14;
		//       if (in_stack_00000020 != 0) {
		//         uVar14 = FUN_00e3e1ec(in_stack_00000020,*(undefined8 *)PTR_DAT_014294c8);
		//         *in_stack_00000010 = uVar14;
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   do {
		//     sVar5 = *(short *)(unaff_x24 + (long)unaff_w27 * 2);
		//     uVar1 = unaff_w27 + 1;
		//     uVar12 = (ulong)uVar1;
		//     if (sVar5 == 1) {
		//       do {
		//         iVar15 = unaff_w26;
		//         iVar11 = (int)uVar12;
		//         uVar12 = (ulong)(iVar11 + 1);
		//         unaff_w26 = iVar15 + 1;
		//       } while (*(short *)(unaff_x24 + (long)iVar11 * 2) != 0);
		//       uVar14 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar11 - uVar1);
		//       uVar7 = FUN_0093f284(unaff_x24 + (long)(int)uVar1 * 2,0);
		//       lVar8 = *(long *)PTR_DAT_01427e90;
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       FUN_00891934(uVar7,uVar14,0,iVar11 - uVar1,0);
		//       lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//       uVar12 = 0;
		//       do {
		//         lVar13 = (long)iVar15;
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar8 + 0x18) <= uVar12) {
		//           uVar14 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar14,0,0);
		//         }
		//         lVar2 = lVar8 + uVar12;
		//         uVar12 = uVar12 + 1;
		//         iVar15 = iVar15 + 1;
		//         *(char *)(lVar2 + 0x20) = (char)*(undefined2 *)(unaff_x24 + lVar13 * 2);
		//       } while (uVar12 != 4);
		//       lVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01424f08);
		//       FUN_006f7784(lVar13,0);
		//       *(int *)(lVar13 + 0x10) = unaff_w19;
		//       *(undefined8 *)(lVar13 + 0x18) = uVar14;
		//       *(undefined8 *)(lVar13 + 0x20) = 0;
		//       *(long *)(lVar13 + 0x28) = lVar8;
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00e3c17c();
		//       unaff_w27 = iVar11 + 6;
		//     }
		//     else {
		//       if (sVar5 == 2) break;
		//       if (sVar5 != 3) {
		//         FUN_004e25e0(in_stack_00000008,0);
		//         uStack000000000000002c =
		//              (**(code **)(*in_stack_00000008 + 0x188))
		//                        (in_stack_00000008,*(undefined8 *)(*in_stack_00000008 + 400));
		//         puVar6 = PTR_DAT_01457af8;
		//         uVar14 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,&stack0x0000002c);
		//         FUN_004e25e0(in_stack_00000008,0);
		//         uVar7 = (**(code **)(*in_stack_00000008 + 0x198))
		//                           (in_stack_00000008,*(undefined8 *)(*in_stack_00000008 + 0x1a0));
		//         in_stack_00000028 = unaff_w27;
		//         uVar9 = FUN_0052c85c(*(undefined8 *)puVar6,&stack0x00000028);
		//         uVar14 = FUN_00bdbdb4(*(undefined8 *)PTR_DAT_01449448,uVar14,uVar7,uVar9,0);
		//         uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434920);
		//         FUN_00945520(uVar7,uVar14,0);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0144d578);
		//       }
		//       iVar15 = -1;
		//       do {
		//         iVar11 = unaff_w27 + iVar15;
		//         iVar15 = iVar15 + 1;
		//       } while (*(short *)(unaff_x24 + (long)(iVar11 + 2) * 2) != 0);
		//       uVar14 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar15);
		//       uVar7 = FUN_0093f284(unaff_x24 + (long)(unaff_w27 + 1) * 2,0);
		//       unaff_w27 = unaff_w27 + iVar15 + 2;
		//       if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00891934(uVar7,uVar14,0,iVar15,0);
		//       do {
		//         lVar8 = (long)unaff_w27;
		//         unaff_w27 = unaff_w27 + 1;
		//       } while (*(short *)(unaff_x24 + lVar8 * 2) != 0);
		//       uVar7 = thunk_FUN_00bd9304(0);
		//       lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01424f08);
		//       FUN_006f7784(lVar8,0);
		//       *(int *)(lVar8 + 0x10) = unaff_w19;
		//       *(undefined8 *)(lVar8 + 0x18) = uVar14;
		//       *(undefined8 *)(lVar8 + 0x20) = uVar7;
		//       *(undefined8 *)(lVar8 + 0x28) = 0;
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00e3c17c();
		//     }
		//     unaff_w19 = unaff_w19 + 1;
		//     if (unaff_w23 <= unaff_w27) goto LAB_00a194cc;
		//     unaff_w26 = unaff_w27 + 2;
		//   } while( true );
		//   uVar3 = *(undefined1 *)((-(ulong)(uVar1 >> 0x1f) & 0xfffffffe00000000 | uVar12 << 1) + unaff_x24);
		//   uVar4 = *(undefined1 *)
		//            ((-(ulong)(unaff_w27 + 2U >> 0x1f) & 0xfffffffe00000000 | (ulong)(unaff_w27 + 2U) << 1) +
		//            unaff_x24);
		//   unaff_x25 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01447d50);
		//   FUN_006f7784(unaff_x25,0);
		//   *(undefined1 *)(unaff_x25 + 0x10) = uVar3;
		//   *(undefined1 *)(unaff_x25 + 0x11) = uVar4;
		//   param_1 = in_stack_00000020;
		//   in_x9 = (undefined8 *)PTR_DAT_0142c4a8;
		//   if (in_stack_00000020 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   goto code_r0x00a19258;
		// }
	}

	// RVA: 0xA194FC
	public void AcceptFromInbox(Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$AcceptFromInbox @ 0xA194FC
		// // public void AcceptFromInbox(Action<bool, TurnBasedMatch> callback) { }
		//
		// void FUN_00a194fc(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 *unaff_x20;
		//   long unaff_x22;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *in_stack_00000018;
		//   long in_stack_00000020;
		//
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3e048();
		//   puVar1 = PTR_DAT_01444bc0;
		//   lVar2 = *(long *)PTR_DAT_01444bc0;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   puVar3 = *(undefined8 **)(lVar2 + 0xb8);
		//   lVar4 = puVar3[1];
		//   if (lVar4 == 0) {
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       puVar3 = *(undefined8 **)(*(long *)puVar1 + 0xb8);
		//     }
		//     uVar5 = *puVar3;
		//     lVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01443458);
		//     FUN_00e69ba8(lVar4,uVar5,*(undefined8 *)PTR_DAT_0142cfb8,*(undefined8 *)PTR_DAT_0144d658);
		//     *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = lVar4;
		//   }
		//   if (in_stack_00000020 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3e17c(in_stack_00000020,lVar4,*(undefined8 *)PTR_DAT_0142af70);
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_00e3e1ec();
		//   *in_stack_00000018 = uVar5;
		//   if (in_stack_00000020 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_00e3e1ec(in_stack_00000020,*(undefined8 *)PTR_DAT_014294c8);
		//   *unaff_x20 = uVar5;
		//   return;
		// }
	}

	// RVA: 0xA19620
	public void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$AcceptInvitation @ 0xA19620
		// // public void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback) { }
		//
		// void FUN_00a19620(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *unaff_x20;
		//
		//   uVar1 = FUN_00e3e1ec(param_2,*param_1);
		//   *unaff_x20 = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA19A28
	public void RegisterMatchDelegate(MatchDelegate del) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$RegisterMatchDelegate @ 0xA19A28
		// // public void RegisterMatchDelegate(MatchDelegate del) { }
		//
		// undefined1 FUN_00a19a28(long param_1)
		//
		// {
		//   int iVar1;
		//   uint in_w10;
		//   undefined4 unaff_w19;
		//   long *unaff_x20;
		//   long lVar2;
		//   long unaff_x21;
		//
		//   if (((in_w10 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//     param_1 = *unaff_x20;
		//   }
		//   lVar2 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = FUN_00a18b90(lVar2,unaff_w19);
		//   return *(undefined1 *)(unaff_x21 + iVar1);
		// }
	}

	// RVA: 0xA19D68
	public Action<TurnBasedMatch, bool> get_MatchDelegate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$get_MatchDelegate @ 0xA19D68
		// // public Action<TurnBasedMatch, bool> get_MatchDelegate() { }
		//
		// bool FUN_00a19d68(long *param_1)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long lVar4;
		//   byte unaff_w19;
		//   undefined4 unaff_w20;
		//
		//   if (*param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_00a18b90(*param_1,unaff_w20);
		//   puVar1 = PTR_DAT_01439928;
		//   if (iVar3 < 0) {
		//     bVar2 = false;
		//   }
		//   else {
		//     lVar4 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *(long *)puVar1;
		//     }
		//     bVar2 = (*(byte *)(*(long *)(*(long *)(lVar4 + 0xb8) + 8) + (long)iVar3) & unaff_w19) != 0;
		//   }
		//   return bVar2;
		// }
	}

	// RVA: 0xA19D8C
	public void TakeTurn(TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$TakeTurn @ 0xA19D8C
		// // public void TakeTurn(TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback) { }
		//
		// bool FUN_00a19d8c(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   byte unaff_w19;
		//   int unaff_w20;
		//
		//   puVar1 = PTR_DAT_01439928;
		//   lVar2 = *(long *)PTR_DAT_01439928;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return (*(byte *)(*(long *)(*(long *)(lVar2 + 0xb8) + 8) + (long)unaff_w20) & unaff_w19) != 0;
		// }
	}

	// RVA: 0xA1A038
	public int GetMaxMatchDataSize() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$GetMaxMatchDataSize @ 0xA1A038
		// // public int GetMaxMatchDataSize() { }
		//
		// bool FUN_00a1a038(uint param_1)
		//
		// {
		//   bool in_ZR;
		//   bool in_CY;
		//   bool bVar1;
		//   uint in_w8;
		//
		//   if (in_CY && !in_ZR) {
		//     return false;
		//   }
		//   if ((param_1 & 0xffff) < 0x309d) {
		//     bVar1 = 0x3098 < (param_1 & 0xffff);
		//   }
		//   else {
		//     if (in_w8 < 0x31) {
		//       return (param_1 & 0xffff) != 0x30fb;
		//     }
		//     if ((param_1 >> 4 & 0xfff) < 0x32d) {
		//       return false;
		//     }
		//     bVar1 = 0x32fe < (param_1 & 0xffff);
		//   }
		//   return !bVar1;
		// }
	}

	// RVA: 0xA1A040
	public void Finish(TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$Finish @ 0xA1A040
		// // public void Finish(TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback) { }
		//
		// void FUN_00a1a040(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA1A1E0
	public void AcknowledgeFinished(TurnBasedMatch match, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$AcknowledgeFinished @ 0xA1A1E0
		// // public void AcknowledgeFinished(TurnBasedMatch match, Action<bool> callback) { }
		//
		// undefined1 FUN_00a1a1e0(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0xfbc) = 1;
		//   puVar1 = PTR_DAT_01439928;
		//   lVar2 = *(long *)PTR_DAT_01439928;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined1 *)(*(long *)(lVar2 + 0xb8) + 0x90);
		// }
	}

	// RVA: 0xA1A40C
	public void Leave(TurnBasedMatch match, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$Leave @ 0xA1A40C
		// // public void Leave(TurnBasedMatch match, Action<bool> callback) { }
		//
		// void FUN_00a1a40c(int param_1)
		//
		// {
		//   ulong uVar1;
		//   char cVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   uint uVar8;
		//   undefined8 uVar9;
		//   long lVar10;
		//   long lVar11;
		//   long lVar12;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   uint uVar13;
		//   long unaff_x22;
		//   long *plVar14;
		//   long *unaff_x25;
		//
		//   *(ulong *)(*(long *)(unaff_x22 + 0xb8) + 0x10) = (ulong)(unaff_w21 + 9U) + unaff_x20;
		//   iVar3 = FUN_00a1a2b0();
		//   uVar8 = param_1 + unaff_w21 + 9U + 4;
		//   iVar3 = iVar3 + uVar8;
		//   *(ulong *)(*(long *)(unaff_x22 + 0xb8) + 0x18) = (ulong)uVar8 + unaff_x20;
		//   iVar4 = FUN_00a1a2b0();
		//   *(ulong *)(*(long *)(unaff_x22 + 0xb8) + 0x20) = (ulong)(iVar3 + 4) + unaff_x20;
		//   *(ulong *)(*(long *)(unaff_x22 + 0xb8) + 0x28) = (ulong)(iVar3 + iVar4 + 8) + unaff_x20;
		//   uVar1 = (ulong)*(uint *)(unaff_x19 + 1);
		//   uVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_014539e0,uVar1);
		//   *(undefined8 *)(*(long *)(*unaff_x25 + 0xb8) + 0x80) = uVar9;
		//   if (uVar1 == 0) {
		//     iVar3 = 5;
		//   }
		//   else {
		//     lVar12 = 0;
		//     uVar8 = 0x11;
		//     do {
		//       uVar13 = uVar8;
		//       uVar5 = FUN_00a1a2b0();
		//       uVar6 = FUN_00a1a2b0();
		//       uVar7 = FUN_00a1a2b0();
		//       cVar2 = *(char *)(unaff_x19 + (ulong)uVar13);
		//       lVar10 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142fed8);
		//       FUN_006f7784(lVar10,0);
		//       *(undefined4 *)(lVar10 + 0x10) = uVar5;
		//       *(undefined4 *)(lVar10 + 0x14) = uVar6;
		//       *(undefined4 *)(lVar10 + 0x18) = uVar7;
		//       *(bool *)(lVar10 + 0x1c) = cVar2 != '\0';
		//       plVar14 = *(long **)(*(long *)(*unaff_x25 + 0xb8) + 0x80);
		//       if (plVar14 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar10 != 0) &&
		//          (lVar11 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar14 + 0x40)), lVar11 == 0)) {
		//         uVar9 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       if (*(uint *)(plVar14 + 3) <= (uint)lVar12) {
		//         uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       iVar3 = (uint)lVar12 + 1;
		//       plVar14[lVar12 + 4] = lVar10;
		//       lVar12 = (long)iVar3;
		//       uVar8 = uVar13 + 0xd;
		//     } while ((long)iVar3 < (long)uVar1);
		//     iVar3 = uVar13 + 1;
		//   }
		//   uVar8 = FUN_00a1a2b0();
		//   uVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,(ulong)uVar8);
		//   lVar12 = *unaff_x25;
		//   *(undefined8 *)(*(long *)(lVar12 + 0xb8) + 0x78) = uVar9;
		//   lVar12 = *(long *)(lVar12 + 0xb8);
		//   if (uVar8 != 0) {
		//     lVar10 = 0;
		//     uVar13 = iVar3 + 6;
		//     do {
		//       lVar12 = *(long *)(lVar12 + 0x78);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= (uint)lVar10) {
		//         uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       *(ushort *)(lVar12 + lVar10 * 2 + 0x20) =
		//            CONCAT11(*(undefined1 *)(unaff_x19 + (int)(uVar13 + 1)),
		//                     *(undefined1 *)(unaff_x19 + (ulong)uVar13));
		//       lVar10 = (long)(int)((uint)lVar10 + 1);
		//       lVar12 = *(long *)(*unaff_x25 + 0xb8);
		//       uVar13 = uVar13 + 2;
		//     } while (lVar10 < (long)(ulong)uVar8);
		//   }
		//   *(undefined1 *)(lVar12 + 0x90) = 1;
		//   return;
		// }
	}

	// RVA: 0xA1A55C
	public void LeaveDuringTurn(TurnBasedMatch match, string pendingParticipantId, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$LeaveDuringTurn @ 0xA1A55C
		// // public void LeaveDuringTurn(TurnBasedMatch match, string pendingParticipantId, Action<bool> callback) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA1A6EC
	public void Cancel(TurnBasedMatch match, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$Cancel @ 0xA1A6EC
		// // public void Cancel(TurnBasedMatch match, Action<bool> callback) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a1a7c4) */
		//
		// void FUN_00a1a6ec(ulong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 extraout_x1;
		//   undefined8 extraout_x1_00;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   undefined8 uVar4;
		//   char cStack000000000000000c;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014273e8);
		//     *(undefined1 *)(unaff_x19 + 0xfbf) = 1;
		//   }
		//   puVar1 = PTR_DAT_01439928;
		//   cStack000000000000000c = 0;
		//   lVar2 = *(long *)PTR_DAT_01439928;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   uVar4 = *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x88);
		//   cStack000000000000000c = '\0';
		//                     /* try { // try from 00a1a750 to 00a1a75f has its CatchHandler @ 00a1a7f4 */
		//   FUN_00b88950(uVar4,&stack0x0000000c,0);
		//   lVar2 = *(long *)puVar1;
		//   uVar3 = extraout_x1;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a1a774 to 00a1a78b has its CatchHandler @ 00a1a7f8 */
		//     FUN_005013d0();
		//     uVar3 = extraout_x1_00;
		//   }
		//   FUN_00a1a814(param_2,uVar3,param_4,param_5);
		//                     /* try { // try from 00a1a78c to 00a1a7a7 has its CatchHandler @ 00a1a7f0 */
		//   FUN_00a19724(param_2,param_3,param_4,param_5,param_6);
		//   if (cStack000000000000000c != '\0') {
		//     thunk_FUN_005529fc(uVar4,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1A83C
	public void Dismiss(TurnBasedMatch match) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$Dismiss @ 0xA1A83C
		// // public void Dismiss(TurnBasedMatch match) { }
		//
		// void FUN_00a1a83c(ulong param_1,undefined8 param_2,undefined8 param_3,long *param_4)
		//
		// {
		//   uint uVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long *plVar8;
		//   undefined8 *unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x22;
		//   long lVar9;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144c970);
		//     *(undefined1 *)(unaff_x22 + 0xfc0) = 1;
		//   }
		//   puVar3 = PTR_DAT_01439928;
		//   if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00a1a1b8();
		//   puVar2 = PTR_DAT_01433398;
		//   if ((uVar4 & 1) == 0) {
		//     return;
		//   }
		//   uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01433398,0);
		//   if ((uVar4 & 1) == 0) {
		//     uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01455b00,0);
		//     if ((uVar4 & 1) == 0) {
		//       uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_0141f858,0);
		//       if ((uVar4 & 1) == 0) {
		//         uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01454d80,0);
		//         if ((uVar4 & 1) == 0) {
		//           return;
		//         }
		//         lVar5 = *(long *)puVar3;
		//         lVar9 = *(long *)PTR_DAT_01424da0;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x48);
		//         plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar5 = *(long *)puVar3;
		//         lVar9 = *(long *)PTR_DAT_0143b1e8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x40);
		//         plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar5 = *(long *)puVar3;
		//       lVar9 = *(long *)PTR_DAT_0144a7a8;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x38);
		//       plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     lVar9 = *(long *)PTR_DAT_01449ff0;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     *param_4 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x30);
		//     plVar8 = (long *)(*(long *)(*(long *)puVar3 + 0xb8) + 0x50);
		//   }
		//   lVar5 = *plVar8;
		//   *unaff_x20 = lVar5;
		//   if (lVar9 == 0) {
		//     return;
		//   }
		//   if (lVar5 != 0) {
		//     return;
		//   }
		//   uVar6 = FUN_00bd57d4(*(undefined8 *)PTR_DAT_0143ba30,lVar9,0);
		//   lVar5 = *(long *)puVar3;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar6 = FUN_00a1a220(uVar6);
		//   uVar4 = FUN_0093f260(uVar6,0,0);
		//   if ((uVar4 & 1) != 0) {
		//     return;
		//   }
		//   lVar5 = FUN_0093f290(uVar6,0);
		//   lVar7 = *(long *)puVar3;
		//   if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar7);
		//   }
		//   uVar1 = *(uint *)(lVar5 + 1);
		//   *param_4 = lVar5 + 5;
		//   *unaff_x20 = (ulong)uVar1 + lVar5 + 5;
		//   uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)puVar2,0);
		//   if ((uVar4 & 1) == 0) {
		//     uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01455b00,0);
		//     if ((uVar4 & 1) == 0) {
		//       uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_0141f858,0);
		//       if ((uVar4 & 1) == 0) {
		//         uVar4 = thunk_FUN_00bd73c0(param_2,*(undefined8 *)PTR_DAT_01454d80,0);
		//         if ((uVar4 & 1) == 0) goto LAB_00a1abfc;
		//         lVar5 = *(long *)puVar3;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *(long *)(*(long *)(lVar5 + 0xb8) + 0x48) = *param_4;
		//         plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar5 = *(long *)puVar3;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar5 = *(long *)puVar3;
		//         }
		//         *(long *)(*(long *)(lVar5 + 0xb8) + 0x40) = *param_4;
		//         plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x38) = *param_4;
		//       plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     *(long *)(*(long *)(lVar5 + 0xb8) + 0x30) = *param_4;
		//     plVar8 = (long *)(*(long *)(lVar5 + 0xb8) + 0x50);
		//   }
		//   *plVar8 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar4 = FUN_00bd76e8(lVar9,*(undefined8 *)PTR_DAT_01424da0,0);
		//   if ((uVar4 & 1) == 0) {
		//     if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar6 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar4 = FUN_0093f260(uVar6,0,0);
		//     if ((uVar4 & 1) == 0) {
		//       lVar5 = FUN_0093f290(uVar6,0);
		//       lVar9 = *(long *)puVar3;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//         lVar9 = *(long *)puVar3;
		//       }
		//       *(long *)(*(long *)(lVar9 + 0xb8) + 0x70) = lVar5 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar9 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1A924
	public void Rematch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$Rematch @ 0xA1A924
		// // public void Rematch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback) { }
		//
		// void FUN_00a1a924(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long *unaff_x25;
		//
		//   FUN_005013d0();
		//   *unaff_x21 = *(long *)(*(long *)(*unaff_x25 + 0xb8) + 0x38);
		//   lVar4 = *(long *)(*(long *)(*unaff_x25 + 0xb8) + 0x58);
		//   *unaff_x20 = lVar4;
		//   if (unaff_x22 == 0) {
		//     return;
		//   }
		//   if (lVar4 != 0) {
		//     return;
		//   }
		//   uVar2 = FUN_00bd57d4(*(undefined8 *)PTR_DAT_0143ba30);
		//   lVar4 = *unaff_x25;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar2 = FUN_00a1a220(uVar2);
		//   uVar3 = FUN_0093f260(uVar2,0,0);
		//   if ((uVar3 & 1) != 0) {
		//     return;
		//   }
		//   lVar4 = FUN_0093f290(uVar2,0);
		//   lVar5 = *unaff_x25;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar1 = *(uint *)(lVar4 + 1);
		//   *unaff_x21 = lVar4 + 5;
		//   *unaff_x20 = (ulong)uVar1 + lVar4 + 5;
		//   uVar3 = thunk_FUN_00bd73c0();
		//   if ((uVar3 & 1) == 0) {
		//     uVar3 = thunk_FUN_00bd73c0();
		//     if ((uVar3 & 1) == 0) {
		//       uVar3 = thunk_FUN_00bd73c0();
		//       if ((uVar3 & 1) == 0) {
		//         uVar3 = thunk_FUN_00bd73c0();
		//         if ((uVar3 & 1) == 0) goto LAB_00a1abfc;
		//         lVar4 = *unaff_x25;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar4 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar4 + 0xb8) + 0x48) = *unaff_x21;
		//         plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar4 = *unaff_x25;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar4 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar4 + 0xb8) + 0x40) = *unaff_x21;
		//         plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar4 = *unaff_x25;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar4 + 0xb8) + 0x38) = *unaff_x21;
		//       plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar4 = *unaff_x25;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *unaff_x25;
		//     }
		//     *(long *)(*(long *)(lVar4 + 0xb8) + 0x30) = *unaff_x21;
		//     plVar6 = (long *)(*(long *)(lVar4 + 0xb8) + 0x50);
		//   }
		//   *plVar6 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar3 = FUN_00bd76e8();
		//   if ((uVar3 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar3 = FUN_0093f260(uVar2,0,0);
		//     if ((uVar3 & 1) == 0) {
		//       lVar4 = FUN_0093f290(uVar2,0);
		//       lVar5 = *unaff_x25;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//         lVar5 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x70) = lVar4 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar5 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1AA74
	public void DeclineInvitation(string invitationId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$DeclineInvitation @ 0xA1AA74
		// // public void DeclineInvitation(string invitationId) { }
		//
		// void FUN_00a1aa74(long param_1)
		//
		// {
		//   uint uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x25;
		//
		//   lVar4 = *unaff_x25;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar1 = *(uint *)(param_1 + 1);
		//   *unaff_x21 = param_1 + 5;
		//   *unaff_x20 = (ulong)uVar1 + param_1 + 5;
		//   uVar2 = thunk_FUN_00bd73c0();
		//   if ((uVar2 & 1) == 0) {
		//     uVar2 = thunk_FUN_00bd73c0();
		//     if ((uVar2 & 1) == 0) {
		//       uVar2 = thunk_FUN_00bd73c0();
		//       if ((uVar2 & 1) == 0) {
		//         uVar2 = thunk_FUN_00bd73c0();
		//         if ((uVar2 & 1) == 0) goto LAB_00a1abfc;
		//         lVar4 = *unaff_x25;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar4 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar4 + 0xb8) + 0x48) = *unaff_x21;
		//         plVar5 = (long *)(*(long *)(lVar4 + 0xb8) + 0x68);
		//       }
		//       else {
		//         lVar4 = *unaff_x25;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar4 = *unaff_x25;
		//         }
		//         *(long *)(*(long *)(lVar4 + 0xb8) + 0x40) = *unaff_x21;
		//         plVar5 = (long *)(*(long *)(lVar4 + 0xb8) + 0x60);
		//       }
		//     }
		//     else {
		//       lVar4 = *unaff_x25;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar4 + 0xb8) + 0x38) = *unaff_x21;
		//       plVar5 = (long *)(*(long *)(lVar4 + 0xb8) + 0x58);
		//     }
		//   }
		//   else {
		//     lVar4 = *unaff_x25;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *unaff_x25;
		//     }
		//     *(long *)(*(long *)(lVar4 + 0xb8) + 0x30) = *unaff_x21;
		//     plVar5 = (long *)(*(long *)(lVar4 + 0xb8) + 0x50);
		//   }
		//   *plVar5 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar2 = FUN_00bd76e8();
		//   if ((uVar2 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar2 = FUN_0093f260(uVar3,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       lVar4 = FUN_0093f290(uVar3,0);
		//       lVar6 = *unaff_x25;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//         lVar6 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar6 + 0xb8) + 0x70) = lVar4 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar6 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA19770
	private void FindInvitationWithId(string invitationId, Action<Invitation> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$FindInvitationWithId @ 0xA19770
		// // private void FindInvitationWithId(string invitationId, Action<Invitation> callback) { }
		//
		// void FUN_00a19770(void)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   undefined8 *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x25;
		//
		//   *(undefined1 *)(unaff_x25 + 0xfb5) = 1;
		//   uVar2 = thunk_FUN_00bd73c0();
		//   puVar1 = PTR_DAT_01439928;
		//   if ((uVar2 & 1) != 0) {
		//     lVar3 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x30);
		//     *unaff_x20 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x50);
		//     puVar1 = PTR_DAT_01442668;
		//     lVar3 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     puVar5 = (undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x28);
		//     unaff_x22 = unaff_x19;
		//     goto LAB_00a198e8;
		//   }
		//   uVar2 = thunk_FUN_00bd73c0();
		//   puVar1 = PTR_DAT_01439928;
		//   if ((uVar2 & 1) == 0) {
		//     uVar2 = thunk_FUN_00bd73c0();
		//     puVar1 = PTR_DAT_01439928;
		//     if ((uVar2 & 1) != 0) {
		//       lVar3 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar3 = *(long *)puVar1;
		//       }
		//       *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x40);
		//       uVar4 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x60);
		//       goto LAB_00a198b8;
		//     }
		//     uVar2 = thunk_FUN_00bd73c0();
		//     puVar1 = PTR_DAT_01439928;
		//     if ((uVar2 & 1) == 0) {
		//       return;
		//     }
		//     lVar3 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x48);
		//     *unaff_x20 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x68);
		//     *unaff_x23 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x70);
		//     puVar1 = PTR_DAT_01442668;
		//     lVar3 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x19 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x30);
		//     lVar3 = *(long *)(*(long *)puVar1 + 0xb8);
		//   }
		//   else {
		//     lVar3 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x38);
		//     uVar4 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x58);
		// LAB_00a198b8:
		//     *unaff_x20 = uVar4;
		//     puVar1 = PTR_DAT_01442668;
		//     lVar3 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     lVar3 = *(long *)(lVar3 + 0xb8);
		//     unaff_x22 = unaff_x19;
		//   }
		//   puVar5 = (undefined8 *)(lVar3 + 0x30);
		// LAB_00a198e8:
		//   *unaff_x22 = *puVar5;
		//   return;
		// }
	}

	// RVA: 0xA1A314
	private void FindEqualVersionMatch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$FindEqualVersionMatch @ 0xA1A314
		// // private void FindEqualVersionMatch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback) { }
		//
		// void FUN_00a1a314(void)
		//
		// {
		//   char cVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   uint uVar8;
		//   undefined8 uVar9;
		//   ulong uVar10;
		//   char *pcVar11;
		//   char *pcVar12;
		//   long lVar13;
		//   long lVar14;
		//   long unaff_x19;
		//   uint uVar15;
		//   long lVar16;
		//   long *plVar17;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x19 + 0xfbe) = 1;
		//   puVar2 = PTR_DAT_01439928;
		//   **(undefined4 **)(*(long *)PTR_DAT_01439928 + 0xb8) = 3;
		//   uVar9 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01432388);
		//   FUN_006f7784(uVar9,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x88) = uVar9;
		//   uVar9 = FUN_00a1a220(*(undefined8 *)PTR_DAT_01460cc0);
		//   uVar10 = FUN_0093f260(uVar9,0,0);
		//   if ((uVar10 & 1) == 0) {
		//     pcVar11 = (char *)FUN_0093f290(uVar9,0);
		//     uVar9 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0145b8e0);
		//     uVar10 = FUN_0093f260(uVar9,0,0);
		//     if (((((uVar10 & 1) == 0) && (pcVar12 = (char *)FUN_0093f290(uVar9,0), pcVar11 != (char *)0x0))
		//         && (pcVar12 != (char *)0x0)) && ((*pcVar11 == '\x03' && (*pcVar12 == '\x03')))) {
		//       lVar16 = *(long *)puVar2;
		//       iVar4 = *(int *)(pcVar11 + 1);
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 8) = pcVar11 + 5;
		//       iVar3 = FUN_00a1a2b0(pcVar11,iVar4 + 5);
		//       uVar8 = iVar4 + 9;
		//       iVar3 = iVar3 + uVar8;
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x10) = pcVar11 + uVar8;
		//       iVar4 = FUN_00a1a2b0(pcVar11,iVar3);
		//       uVar8 = iVar3 + 4;
		//       iVar4 = iVar4 + uVar8;
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x18) = pcVar11 + uVar8;
		//       iVar3 = FUN_00a1a2b0(pcVar11,iVar4);
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x20) = pcVar11 + (iVar4 + 4);
		//       *(char **)(*(long *)(lVar16 + 0xb8) + 0x28) = pcVar11 + (iVar4 + iVar3 + 8);
		//       uVar10 = (ulong)*(uint *)(pcVar12 + 1);
		//       uVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_014539e0,uVar10);
		//       *(undefined8 *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x80) = uVar9;
		//       if (uVar10 == 0) {
		//         iVar3 = 5;
		//       }
		//       else {
		//         lVar16 = 0;
		//         uVar8 = 0x11;
		//         do {
		//           uVar15 = uVar8;
		//           uVar5 = FUN_00a1a2b0(pcVar12,uVar15 - 0xc);
		//           uVar6 = FUN_00a1a2b0(pcVar12,uVar15 - 8);
		//           uVar7 = FUN_00a1a2b0(pcVar12,uVar15 - 4);
		//           cVar1 = pcVar12[uVar15];
		//           lVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142fed8);
		//           FUN_006f7784(lVar13,0);
		//           *(undefined4 *)(lVar13 + 0x10) = uVar5;
		//           *(undefined4 *)(lVar13 + 0x14) = uVar6;
		//           *(undefined4 *)(lVar13 + 0x18) = uVar7;
		//           *(bool *)(lVar13 + 0x1c) = cVar1 != '\0';
		//           plVar17 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 0x80);
		//           if (plVar17 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar13 != 0) &&
		//              (lVar14 = FUN_0052cb94(lVar13,*(undefined8 *)(*plVar17 + 0x40)), lVar14 == 0)) {
		//             uVar9 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar9,0,0);
		//           }
		//           if (*(uint *)(plVar17 + 3) <= (uint)lVar16) {
		//             uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar9,0,0);
		//           }
		//           iVar3 = (uint)lVar16 + 1;
		//           plVar17[lVar16 + 4] = lVar13;
		//           lVar16 = (long)iVar3;
		//           uVar8 = uVar15 + 0xd;
		//         } while ((long)iVar3 < (long)uVar10);
		//         iVar3 = uVar15 + 1;
		//       }
		//       uVar8 = FUN_00a1a2b0(pcVar12,iVar3 + 2);
		//       uVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,(ulong)uVar8);
		//       lVar16 = *(long *)puVar2;
		//       *(undefined8 *)(*(long *)(lVar16 + 0xb8) + 0x78) = uVar9;
		//       lVar16 = *(long *)(lVar16 + 0xb8);
		//       if (uVar8 != 0) {
		//         lVar13 = 0;
		//         uVar15 = iVar3 + 6;
		//         do {
		//           lVar16 = *(long *)(lVar16 + 0x78);
		//           if (lVar16 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar16 + 0x18) <= (uint)lVar13) {
		//             uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar9,0,0);
		//           }
		//           *(ushort *)(lVar16 + lVar13 * 2 + 0x20) =
		//                CONCAT11(pcVar12[(int)(uVar15 + 1)],pcVar12[uVar15]);
		//           lVar13 = (long)(int)((uint)lVar13 + 1);
		//           lVar16 = *(long *)(*(long *)puVar2 + 0xb8);
		//           uVar15 = uVar15 + 2;
		//         } while (lVar13 < (long)(ulong)uVar8);
		//       }
		//       *(undefined1 *)(lVar16 + 0x90) = 1;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA19F0C
	private void FindEqualVersionMatchWithParticipant(TurnBasedMatch match, string participantId, Action<bool> onFailure, Action<Participant, TurnBasedMatch> onFoundParticipantAndMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$FindEqualVersionMatchWithParticipant @ 0xA19F0C
		// // private void FindEqualVersionMatchWithParticipant(TurnBasedMatch match, string participantId, Action<bool> onFailure, Action<Participant, TurnBasedMatch> onFoundParticipantAndMatch) { }
		//
		// int FUN_00a19f0c(int param_1)
		//
		// {
		//   if (param_1 == 0x25a0) {
		//     return 0xffed;
		//   }
		//   if (param_1 == 0x25cb) {
		//     param_1 = 0xffee;
		//   }
		//   return param_1;
		// }
	}

	// RVA: 0xA1AB74
	private Participant CreateAutomatchingSentinel() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$CreateAutomatchingSentinel @ 0xA1AB74
		// // private Participant CreateAutomatchingSentinel() { }
		//
		// void FUN_00a1ab74(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   undefined8 *unaff_x21;
		//   long *unaff_x25;
		//
		//   lVar1 = *unaff_x25;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar1 = *unaff_x25;
		//   }
		//   *(undefined8 *)(*(long *)(lVar1 + 0xb8) + 0x40) = *unaff_x21;
		//   *(undefined8 *)(*(long *)(lVar1 + 0xb8) + 0x60) = *unaff_x20;
		//   uVar2 = FUN_00bd76e8();
		//   if ((uVar2 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar2 = FUN_0093f260(uVar3,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       lVar1 = FUN_0093f290(uVar3,0);
		//       lVar4 = *unaff_x25;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar4 + 0xb8) + 0x70) = lVar1 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar4 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1ACD0
	private List<TurnBasedMatch> CreateTurnBasedMatchList(AndroidJavaObject turnBasedMatchBuffer) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient$$CreateTurnBasedMatchList @ 0xA1ACD0
		// // private List<TurnBasedMatch> CreateTurnBasedMatchList(AndroidJavaObject turnBasedMatchBuffer) { }
		//
		// void FUN_00a1acd0(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0xc30));
		//   *(undefined1 *)(unaff_x19 + 0xfc1) = 1;
		//   puVar1 = PTR_DAT_01444bc0;
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01444bc0);
		//   FUN_006f7784(uVar2,0);
		//   **(undefined8 **)(*(long *)puVar1 + 0xb8) = uVar2;
		//   return;
		// }
	}

	// RVA: -1
	private static Action<T> ToOnGameThread<T>(Action<T> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}
}
}
