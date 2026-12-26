// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4164 | Namespace: GooglePlayGames.BasicApi | Type: DummyClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class DummyClient : IPlayGamesClient
{
	// Methods

	// RVA: 0xA23258
	public void Authenticate(bool silent, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$Authenticate @ 0xA23258
		// // public void Authenticate(bool silent, Action<SignInStatus> callback) { }
		//
		// long FUN_00a23258(long param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long unaff_x20;
		//   long unaff_x21;
		//   uint unaff_w23;
		//   int unaff_w24;
		//   ulong unaff_x25;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     *(int *)(param_1 + 0x20) = unaff_w24;
		//     if (((uint)unaff_x25 <= unaff_w23) || (unaff_w24 != 0)) break;
		//     uVar4 = (ulong)unaff_w23;
		//     if (*(uint *)(unaff_x21 + 0x18) <= unaff_w23) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_w24 = *(int *)(unaff_x21 + uVar4 * 4 + 0x20) + 1;
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_w23) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     unaff_w23 = unaff_w23 + 1;
		//     param_1 = unaff_x20 + uVar4 * 4;
		//   }
		//   if (unaff_w24 == 0) {
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_w23) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     *(undefined4 *)(unaff_x20 + (ulong)unaff_w23 * 4 + 0x20) = 1;
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(uint *)(in_stack_00000008 + 0x10) = unaff_w23 + 1;
		//   }
		//   else {
		//     if (unaff_w23 < (uint)unaff_x25) {
		//       uVar4 = (ulong)unaff_w23;
		//       do {
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar4) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar1 = uVar4 * 4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar4) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = uVar4 * 4;
		//         uVar4 = uVar4 + 1;
		//         *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//       } while (unaff_x25 != uVar4);
		//     }
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(in_stack_00000008);
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0xA2332C
	public bool IsAuthenticated() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$IsAuthenticated @ 0xA2332C
		// // public bool IsAuthenticated() { }
		//
		// void FUN_00a2332c(void)
		//
		// {
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA23344
	public void SignOut() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$SignOut @ 0xA23344
		// // public void SignOut() { }
		//
		// void FUN_00a23344(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA23348
	public string GetIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetIdToken @ 0xA23348
		// // public string GetIdToken() { }
		//
		// void FUN_00a23348(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA23360
	public string GetUserId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetUserId @ 0xA23360
		// // public string GetUserId() { }
		//
		// undefined8 FUN_00a23360(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//
		//   if ((DAT_014f0fe9 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433538);
		//     DAT_014f0fe9 = 1;
		//   }
		//   puVar1 = PTR_DAT_0143a580;
		//   if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_00a22ffc(param_2,0);
		//   lVar5 = *(long *)puVar1;
		//   if ((uVar3 & 1) != 0) {
		//     uVar4 = thunk_FUN_0052cc84(lVar5);
		//     FUN_00a225f0(uVar4,param_1);
		//     return uVar4;
		//   }
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar3 = FUN_00a22ffc(param_1,0);
		//   if ((uVar3 & 1) == 0) {
		//     iVar2 = FUN_00a234dc(param_1,param_2);
		//     if (iVar2 == 0) {
		//       lVar5 = *(long *)puVar1;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a22e68(0);
		//       return uVar4;
		//     }
		//     if (iVar2 == 1) {
		//       uVar4 = FUN_00a237a8(param_1,param_2);
		//       return uVar4;
		//     }
		//     if (iVar2 != -1) {
		//       uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//       FUN_007d566c(uVar4,0);
		//       goto LAB_00a234c0;
		//     }
		//   }
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//   FUN_009e6fa8(uVar4,*(undefined8 *)PTR_DAT_01441f28,0);
		// LAB_00a234c0:
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_0141ef98);
		// }
	}

	// RVA: 0xA233AC
	public string GetServerAuthCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetServerAuthCode @ 0xA233AC
		// // public string GetServerAuthCode() { }
		//
		// undefined8 FUN_00a233ac(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long *unaff_x21;
		//
		//   FUN_005013d0();
		//   uVar2 = FUN_00a22ffc();
		//   lVar4 = *unaff_x21;
		//   if ((uVar2 & 1) != 0) {
		//     uVar3 = thunk_FUN_0052cc84(lVar4);
		//     FUN_00a225f0();
		//     return uVar3;
		//   }
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar2 = FUN_00a22ffc();
		//   if ((uVar2 & 1) == 0) {
		//     iVar1 = FUN_00a234dc();
		//     if (iVar1 == 0) {
		//       if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a22e68(0);
		//       return uVar3;
		//     }
		//     if (iVar1 == 1) {
		//       uVar3 = FUN_00a237a8();
		//       return uVar3;
		//     }
		//     if (iVar1 != -1) {
		//       uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//       FUN_007d566c(uVar3,0);
		//       goto LAB_00a234c0;
		//     }
		//   }
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//   FUN_009e6fa8(uVar3,*(undefined8 *)PTR_DAT_01441f28,0);
		// LAB_00a234c0:
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_0141ef98);
		// }
	}

	// RVA: 0xA233C4
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetAnotherServerAuthCode @ 0xA233C4
		// // public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }
		//
		// undefined8 FUN_00a233c4(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(param_1);
		//   FUN_00a225f0();
		//   return uVar1;
		// }
	}

	// RVA: 0xA23428
	public string GetUserEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetUserEmail @ 0xA23428
		// // public string GetUserEmail() { }
		//
		// void FUN_00a23428(int param_1)
		//
		// {
		//   bool in_ZR;
		//   undefined8 uVar1;
		//
		//   if (in_ZR) {
		//     FUN_00a237a8();
		//     return;
		//   }
		//   if (param_1 == -1) {
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//     FUN_009e6fa8(uVar1,*(undefined8 *)PTR_DAT_01441f28,0);
		//   }
		//   else {
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//     FUN_007d566c(uVar1,0);
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0141ef98);
		// }
	}

	// RVA: 0xA23478
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetPlayerStats @ 0xA23478
		// // public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }
		//
		// void FUN_00a23478(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01421870);
		//   FUN_009e6fa8(uVar1,*(undefined8 *)PTR_DAT_01441f28,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0141ef98);
		// }
	}

	// RVA: 0xA234FC
	public string GetUserDisplayName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetUserDisplayName @ 0xA234FC
		// // public string GetUserDisplayName() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA23548
	public string GetUserImageUrl() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetUserImageUrl @ 0xA23548
		// // public string GetUserImageUrl() { }
		//
		// void FUN_00a23548(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}

	// RVA: 0xA23560
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LoadUsers @ 0xA23560
		// // public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }
		//
		// ulong FUN_00a23560(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   int in_w8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   int unaff_w22;
		//   uint uVar3;
		//   ulong uVar4;
		//   uint uVar5;
		//   uint unaff_w24;
		//   long lVar6;
		//   long lVar7;
		//
		//   while (in_w8 == 0) {
		//     unaff_w21 = unaff_w24 - 1;
		//     if (unaff_w21 == 0) {
		//       unaff_w21 = 0;
		//       break;
		//     }
		//     lVar6 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar6 + 0x18) <= unaff_w24 - 2) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     in_w8 = *(int *)(lVar6 + (long)(int)(unaff_w24 - 2) * 4 + 0x20);
		//     unaff_w24 = unaff_w21;
		//   }
		//   uVar5 = unaff_w22 + 1;
		//   do {
		//     uVar3 = uVar5 - 1;
		//     if (uVar3 == 0) {
		//       uVar3 = 0;
		//       break;
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = uVar5 - 2;
		//     if (*(uint *)(lVar6 + 0x18) <= uVar1) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     uVar5 = uVar3;
		//   } while (*(int *)(lVar6 + (long)(int)uVar1 * 4 + 0x20) == 0);
		//   if (uVar3 == 0 && unaff_w21 == 0) {
		//     return 0;
		//   }
		//   if (uVar3 <= unaff_w21) {
		//     if (uVar3 < unaff_w21) {
		//       return 1;
		//     }
		//     do {
		//       unaff_w21 = unaff_w21 - 1;
		//       if (unaff_w21 == 0) break;
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = *(long *)(unaff_x20 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar6 + 0x18) <= unaff_w21) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = *(long *)(unaff_x19 + 0x18);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar7 + 0x18) <= unaff_w21) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//     } while (*(int *)(lVar6 + (ulong)unaff_w21 * 4 + 0x20) ==
		//              *(int *)(lVar7 + (ulong)unaff_w21 * 4 + 0x20));
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = (ulong)unaff_w21;
		//     if (*(uint *)(lVar6 + 0x18) <= unaff_w21) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar7 + 0x18) <= unaff_w21) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(lVar7 + uVar4 * 4 + 0x20) <= *(uint *)(lVar6 + uVar4 * 4 + 0x20)) {
		//       lVar6 = *(long *)(unaff_x20 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar6 + 0x18) <= unaff_w21) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar7 = *(long *)(unaff_x19 + 0x18);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (unaff_w21 < *(uint *)(lVar7 + 0x18)) {
		//         return (ulong)(*(uint *)(lVar7 + uVar4 * 4 + 0x20) < *(uint *)(lVar6 + uVar4 * 4 + 0x20));
		//       }
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return 0xffffffff;
		// }
	}

	// RVA: 0xA235C8
	public void LoadAchievements(Action<Achievement[]> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LoadAchievements @ 0xA235C8
		// // public void LoadAchievements(Action<Achievement[]> callback) { }
		//
		// ulong thunk_FUN_00a235d0(void)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint unaff_w22;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//
		//   if (unaff_w22 == 0 && unaff_w21 == 0) {
		//     return 0;
		//   }
		//   if (unaff_w22 <= unaff_w21) {
		//     if (unaff_w22 < unaff_w21) {
		//       return 1;
		//     }
		//     uVar2 = unaff_w21 - 1;
		//     do {
		//       uVar1 = uVar2;
		//       if (uVar1 == 0) break;
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = *(long *)(unaff_x20 + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= uVar1) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = *(long *)(unaff_x19 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar6 + 0x18) <= uVar1) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       uVar2 = uVar1 - 1;
		//     } while (*(int *)(lVar5 + (ulong)uVar1 * 4 + 0x20) == *(int *)(lVar6 + (ulong)uVar1 * 4 + 0x20))
		//     ;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = (ulong)uVar1;
		//     if (*(uint *)(lVar5 + 0x18) <= uVar1) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar6 + 0x18) <= uVar1) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(lVar6 + uVar4 * 4 + 0x20) <= *(uint *)(lVar5 + uVar4 * 4 + 0x20)) {
		//       lVar5 = *(long *)(unaff_x20 + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= uVar1) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar6 = *(long *)(unaff_x19 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (uVar1 < *(uint *)(lVar6 + 0x18)) {
		//         return (ulong)(*(uint *)(lVar6 + uVar4 * 4 + 0x20) < *(uint *)(lVar5 + uVar4 * 4 + 0x20));
		//       }
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   return 0xffffffff;
		// }
	}

	// RVA: 0xA23630
	public void UnlockAchievement(string achId, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$UnlockAchievement @ 0xA23630
		// // public void UnlockAchievement(string achId, Action<bool> callback) { }
		//
		// void FUN_00a23630(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA23698
	public void RevealAchievement(string achId, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$RevealAchievement @ 0xA23698
		// // public void RevealAchievement(string achId, Action<bool> callback) { }
		//
		// ulong FUN_00a23698(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   ulong uVar2;
		//   long lVar3;
		//   long lVar4;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(unaff_x20 + 0x18);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (ulong)unaff_w21;
		//   if (*(uint *)(lVar3 + 0x18) <= unaff_w21) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *(long *)(unaff_x19 + 0x18);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= unaff_w21) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (*(uint *)(lVar3 + uVar2 * 4 + 0x20) < *(uint *)(lVar4 + uVar2 * 4 + 0x20)) {
		//     uVar2 = 0xffffffff;
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar3 + 0x18) <= unaff_w21) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     lVar4 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar4 + 0x18) <= unaff_w21) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     uVar2 = (ulong)(*(uint *)(lVar4 + uVar2 * 4 + 0x20) < *(uint *)(lVar3 + uVar2 * 4 + 0x20));
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0xA23700
	public void IncrementAchievement(string achId, int steps, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$IncrementAchievement @ 0xA23700
		// // public void IncrementAchievement(string achId, int steps, Action<bool> callback) { }
		//
		// ulong FUN_00a23700(void)
		//
		// {
		//   bool in_CY;
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar3;
		//   long lVar4;
		//   uint unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   long unaff_x24;
		//
		//   if (in_CY) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (unaff_w23 < *(uint *)(unaff_x24 + unaff_x22 * 4 + 0x20)) {
		//     uVar2 = 0xffffffff;
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar3 + 0x18) <= unaff_w21) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     lVar4 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar4 + 0x18) <= unaff_w21) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     uVar2 = (ulong)(*(uint *)(lVar4 + unaff_x22 * 4 + 0x20) <
		//                    *(uint *)(lVar3 + unaff_x22 * 4 + 0x20));
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0xA23768
	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$SetStepsAtLeast @ 0xA23768
		// // public void SetStepsAtLeast(string achId, int steps, Action<bool> callback) { }
		//
		// bool FUN_00a23768(void)
		//
		// {
		//   undefined8 uVar1;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   long unaff_x22;
		//
		//   if (*(uint *)(unaff_x20 + 0x18) <= unaff_w21) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   return *(uint *)(unaff_x20 + unaff_x22 * 4 + 0x20) < unaff_w19;
		// }
	}

	// RVA: 0xA237D0
	public void ShowAchievementsUI(Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$ShowAchievementsUI @ 0xA237D0
		// // public void ShowAchievementsUI(Action<UIStatus> callback) { }
		//
		// long FUN_00a237d0(ulong param_1,long param_2,long param_3)
		//
		// {
		//   undefined4 uVar1;
		//   uint uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x20;
		//   long lVar5;
		//   long lVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   int *piVar10;
		//   long lVar11;
		//   ulong uVar12;
		//   undefined1 auVar13 [16];
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142ed50);
		//     *(undefined1 *)(unaff_x20 + 0xffe) = 1;
		//   }
		//   if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = *(undefined4 *)(param_2 + 0x10);
		//   auVar13 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar3 = auVar13._0_8_;
		//   FUN_00a22574(lVar3,auVar13._8_8_,uVar1);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = *(long *)(lVar3 + 0x18);
		//   lVar6 = *(long *)(param_2 + 0x18);
		//   if (param_3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar11 = *(long *)(param_3 + 0x18);
		//   uVar9 = 0;
		//   uVar7 = 0;
		//   do {
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = (ulong)uVar7;
		//     if (*(uint *)(lVar11 + 0x18) <= uVar7) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = *(int *)(lVar11 + uVar12 * 4 + 0x20) + uVar9;
		//     if (*(uint *)(lVar6 + 0x18) <= uVar7) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     uVar2 = *(int *)(lVar6 + uVar12 * 4 + 0x20) - uVar8;
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(uint *)(lVar5 + uVar12 * 4 + 0x20) = uVar2;
		//     uVar7 = uVar7 + 1;
		//     uVar9 = (uint)(uVar8 < uVar9 || ~uVar8 < uVar2);
		//   } while (uVar7 < *(uint *)(param_3 + 0x10));
		//   if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(param_2 + 0x10) != uVar7) {
		//     uVar8 = uVar7;
		//     if (uVar9 != 0) {
		//       do {
		//         if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         piVar10 = (int *)(lVar6 + (ulong)uVar8 * 4 + 0x20);
		//         if (*(uint *)(lVar5 + 0x18) <= uVar8) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         *(int *)(lVar5 + (ulong)uVar8 * 4 + 0x20) = *piVar10 + -1;
		//         uVar7 = uVar8 + 1;
		//         if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//       } while ((*piVar10 == 0) && (uVar8 = uVar7, uVar7 < *(uint *)(param_2 + 0x10)));
		//       if (uVar7 == *(uint *)(param_2 + 0x10)) goto LAB_00a23a18;
		//     }
		//     do {
		//       if (*(uint *)(lVar6 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       *(undefined4 *)(lVar5 + (ulong)uVar7 * 4 + 0x20) =
		//            *(undefined4 *)(lVar6 + (ulong)uVar7 * 4 + 0x20);
		//       uVar7 = uVar7 + 1;
		//     } while (uVar7 < *(uint *)(param_2 + 0x10));
		//   }
		// LAB_00a23a18:
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar3);
		//   return lVar3;
		// }
	}

	// RVA: 0xA23838
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$ShowLeaderboardUI @ 0xA23838
		// // public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }
		//
		// long FUN_00a23838(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   int *piVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   long in_stack_00000008;
		//
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar7 = *(long *)(unaff_x21 + 0x18);
		//   uVar5 = 0;
		//   uVar3 = 0;
		//   do {
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = (ulong)uVar3;
		//     if (*(uint *)(lVar7 + 0x18) <= uVar3) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = *(int *)(lVar7 + uVar8 * 4 + 0x20) + uVar5;
		//     if (*(uint *)(unaff_x23 + 0x18) <= uVar3) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     uVar1 = *(int *)(unaff_x23 + uVar8 * 4 + 0x20) - uVar4;
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x22 + 0x18) <= uVar3) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     *(uint *)(unaff_x22 + uVar8 * 4 + 0x20) = uVar1;
		//     uVar3 = uVar3 + 1;
		//     uVar5 = (uint)(uVar4 < uVar5 || ~uVar4 < uVar1);
		//   } while (uVar3 < *(uint *)(unaff_x21 + 0x10));
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(unaff_x19 + 0x10) != uVar3) {
		//     uVar4 = uVar3;
		//     if (uVar5 != 0) {
		//       do {
		//         if (*(uint *)(unaff_x23 + 0x18) <= uVar4) {
		//           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         piVar6 = (int *)(unaff_x23 + (ulong)uVar4 * 4 + 0x20);
		//         if (*(uint *)(unaff_x22 + 0x18) <= uVar4) {
		//           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         *(int *)(unaff_x22 + (ulong)uVar4 * 4 + 0x20) = *piVar6 + -1;
		//         uVar3 = uVar4 + 1;
		//         if (*(uint *)(unaff_x23 + 0x18) <= uVar4) {
		//           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//       } while ((*piVar6 == 0) && (uVar4 = uVar3, uVar3 < *(uint *)(unaff_x19 + 0x10)));
		//       if (uVar3 == *(uint *)(unaff_x19 + 0x10)) goto LAB_00a23a18;
		//     }
		//     do {
		//       if (*(uint *)(unaff_x23 + 0x18) <= uVar3) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(unaff_x22 + 0x18) <= uVar3) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       *(undefined4 *)(unaff_x22 + (ulong)uVar3 * 4 + 0x20) =
		//            *(undefined4 *)(unaff_x23 + (ulong)uVar3 * 4 + 0x20);
		//       uVar3 = uVar3 + 1;
		//     } while (uVar3 < *(uint *)(unaff_x19 + 0x10));
		//   }
		// LAB_00a23a18:
		//   if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(in_stack_00000008);
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0xA238A0
	public int LeaderboardMaxResults() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LeaderboardMaxResults @ 0xA238A0
		// // public int LeaderboardMaxResults() { }
		//
		// void FUN_00a238a0(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA238A8
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LoadScores @ 0xA238A8
		// // public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }
		//
		// void FUN_00a238a8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA239CC
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LoadMoreScores @ 0xA239CC
		// // public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }
		//
		// void FUN_00a239cc(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA23A84
	public void SubmitScore(string leaderboardId, long score, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$SubmitScore @ 0xA23A84
		// // public void SubmitScore(string leaderboardId, long score, Action<bool> callback) { }
		//
		// ulong FUN_00a23a84(void)
		//
		// {
		//   uint *puVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   int in_w8;
		//   long unaff_x19;
		//   ulong uVar5;
		//   ulong unaff_x21;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//
		//   uVar7 = (ulong)(in_w8 - 1);
		//   uVar5 = 0;
		//   uVar6 = unaff_x21 & 0xffffffff;
		//   lVar8 = uVar7 * 4 + 0x20;
		//   while( true ) {
		//     lVar9 = *(long *)(unaff_x19 + 0x18);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar9 + 0x18) <= (uint)uVar7) break;
		//     puVar1 = (uint *)(lVar9 + lVar8);
		//     uVar2 = (uint)uVar7 - 1;
		//     uVar7 = (ulong)uVar2;
		//     lVar8 = lVar8 + -4;
		//     uVar5 = uVar5 << 0x20 | (ulong)*puVar1;
		//     uVar3 = 0;
		//     if (uVar6 != 0) {
		//       uVar3 = uVar5 / uVar6;
		//     }
		//     uVar5 = uVar5 - uVar3 * uVar6;
		//     if (uVar2 == 0xffffffff) {
		//       return uVar5 & 0xffffffff;
		//     }
		//   }
		//   uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,0);
		// }
	}

	// RVA: 0xA23AEC
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$SubmitScore @ 0xA23AEC
		// // public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback) { }
		//
		// undefined8 FUN_00a23aec(void)
		//
		// {
		//   return 0;
		// }
	}

	// RVA: 0xA23B54
	public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$RequestPermissions @ 0xA23B54
		// // public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23b54(long param_1,long param_2)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   int iVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   undefined *puVar6;
		//   int iVar7;
		//   undefined8 uVar8;
		//   long *plVar9;
		//   long lVar10;
		//   long lVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   uint uVar16;
		//   ulong uVar17;
		//   long lVar18;
		//   ulong uVar19;
		//   int iVar20;
		//   long lVar21;
		//   int iVar22;
		//   uint *puVar23;
		//   long lVar24;
		//   int iVar25;
		//   ulong uVar26;
		//   uint uVar27;
		//   ulong uVar28;
		//   undefined1 auVar29 [16];
		//   int iStack000000000000000c;
		//
		//   if ((DAT_014f1000 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145cc98);
		//     DAT_014f1000 = 1;
		//   }
		//   iVar7 = FUN_00a234dc(param_1,param_2);
		//   if (iVar7 == -1) {
		//     plVar9 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//     puVar6 = PTR_DAT_0143a580;
		//     lVar18 = *(long *)PTR_DAT_0143a580;
		//     if (((*(byte *)(lVar18 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar18 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar18);
		//     }
		//     lVar18 = FUN_00a22e68(0);
		//     if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar18 != 0) &&
		//        (lVar10 = FUN_0052cb94(lVar18,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) {
		//       uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if ((int)plVar9[3] == 0) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar9[4] = lVar18;
		//     lVar18 = thunk_FUN_0052cc84(*(undefined8 *)puVar6);
		//     FUN_00a225f0(lVar18,param_1);
		//     if ((lVar18 != 0) &&
		//        (lVar10 = FUN_0052cb94(lVar18,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) {
		//       uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (*(uint *)(plVar9 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar9[5] = lVar18;
		//   }
		//   else {
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(param_1);
		//     if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(param_2);
		//     puVar6 = PTR_DAT_0143a580;
		//     iVar7 = *(int *)(param_2 + 0x10);
		//     if (iVar7 == 1) {
		//       lVar18 = *(long *)(param_2 + 0x18);
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar18 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar9 = (long *)FUN_00a275ac(param_1,*(undefined4 *)(lVar18 + 0x20));
		//       return plVar9;
		//     }
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar18 = *(long *)(param_2 + 0x18);
		//     uVar27 = *(uint *)(param_1 + 0x10);
		//     if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar18 + 0x18) <= iVar7 - 1U) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     uVar1 = *(uint *)(lVar18 + (long)(int)(iVar7 - 1U) * 4 + 0x20);
		//     iVar25 = *(int *)(param_1 + 0x10);
		//     iVar2 = *(int *)(param_2 + 0x10);
		//     iStack000000000000000c = 0;
		//     if (-1 < (int)uVar1) {
		//       uVar14 = 0x80000000;
		//       do {
		//         iStack000000000000000c = iStack000000000000000c + 1;
		//         if (uVar14 >> 1 == 0) break;
		//         uVar16 = (uint)uVar14;
		//         uVar14 = uVar14 >> 1;
		//       } while ((uVar1 & uVar16 >> 1) == 0);
		//     }
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = *(int *)(param_2 + 0x10);
		//     auVar29 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     lVar18 = auVar29._0_8_;
		//     FUN_00a22574(lVar18,auVar29._8_8_,(iVar25 + 1) - iVar3);
		//     if (((*(byte *)(*(long *)puVar6 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     iVar3 = iStack000000000000000c;
		//     lVar10 = FUN_00a24a10(param_1,iStack000000000000000c);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar21 = *(long *)(lVar10 + 0x18);
		//     lVar11 = FUN_00a24a10(param_2,iVar3);
		//     iVar3 = iStack000000000000000c;
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar22 = *(int *)(lVar11 + 0x10);
		//     plVar9 = (long *)(lVar11 + 0x18);
		//     lVar24 = *plVar9;
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = iVar22 - 1;
		//     if (*(uint *)(lVar24 + 0x18) <= uVar1) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     uVar14 = (ulong)*(uint *)(lVar24 + (long)(int)uVar1 * 4 + 0x20);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar24 = *plVar9;
		//     if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = *(int *)(lVar11 + 0x10) - 2;
		//     iVar22 = (uVar27 + 1) - iVar22;
		//     if (*(uint *)(lVar24 + 0x18) <= uVar1) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (iVar22 < 1) {
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//     }
		//     else {
		//       uVar1 = *(uint *)(lVar24 + (long)(int)uVar1 * 4 + 0x20);
		//       iVar20 = uVar27 - iVar7;
		//       uVar16 = iVar25 - iVar2;
		//       do {
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar12 = (uint)*(undefined8 *)(lVar21 + 0x18);
		//         if (uVar12 <= uVar27) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar5 = uVar27 - 1;
		//         if (uVar12 <= uVar5) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar19 = CONCAT44(*(undefined4 *)(lVar21 + (long)(int)uVar27 * 4 + 0x20),
		//                           *(undefined4 *)(lVar21 + 0x20 + (long)(int)uVar5 * 4));
		//         uVar26 = 0;
		//         if (uVar14 != 0) {
		//           uVar26 = uVar19 / uVar14;
		//         }
		//         uVar19 = uVar19 - uVar26 * uVar14;
		//         uVar28 = uVar19 << 0x20;
		//         do {
		//           if (uVar26 != 0x100000000) {
		//             if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar21 + 0x18) <= uVar27 - 2) {
		//               uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar8,0,0);
		//             }
		//             uVar15 = uVar28 | *(uint *)(lVar21 + 0x20 + (long)(int)(uVar27 - 2) * 4);
		//             uVar17 = uVar26 * uVar1;
		//             if (uVar17 < uVar15 || uVar17 - uVar15 == 0) break;
		//           }
		//           uVar26 = uVar26 - 1;
		//           uVar19 = uVar19 + uVar14;
		//           uVar28 = uVar28 + (uVar14 << 0x20);
		//         } while (uVar19 >> 0x20 == 0);
		//         iVar25 = (int)uVar26;
		//         uVar19 = 0;
		//         uVar28 = 0;
		//         do {
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar24 = *plVar9;
		//           if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar27 = (uint)uVar28;
		//           if (*(uint *)(lVar24 + 0x18) <= uVar27) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar12 = iVar20 + uVar27;
		//           if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar19 = uVar19 + (uVar26 & 0xffffffff) * (ulong)*(uint *)(lVar24 + uVar28 * 4 + 0x20);
		//           uVar13 = (uint)*(undefined8 *)(lVar21 + 0x18);
		//           if (uVar13 <= uVar12) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar23 = (uint *)(lVar21 + (long)(int)uVar12 * 4 + 0x20);
		//           uVar4 = *puVar23;
		//           if (uVar13 <= uVar12) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar13 = uVar4 - (int)uVar19;
		//           *puVar23 = uVar13;
		//           uVar19 = uVar19 >> 0x20;
		//           if (*(uint *)(lVar21 + 0x18) <= uVar12) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar28 = (ulong)(uVar27 + 1);
		//           if (uVar4 < uVar13) {
		//             uVar19 = uVar19 + 1;
		//           }
		//         } while ((long)uVar28 < (long)(iVar7 + 1));
		//         if (uVar19 != 0) {
		//           uVar19 = 0;
		//           uVar26 = 0;
		//           do {
		//             uVar12 = (uint)uVar26;
		//             uVar27 = iVar20 + uVar12;
		//             if (*(uint *)(lVar21 + 0x18) <= uVar27) {
		//               uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar8,0,0);
		//             }
		//             puVar23 = (uint *)(lVar21 + (long)(int)uVar27 * 4 + 0x20);
		//             if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar24 = *plVar9;
		//             if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar24 + 0x18) <= uVar12) {
		//               uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar8,0,0);
		//             }
		//             uVar19 = uVar19 + *puVar23 + (ulong)*(uint *)(lVar24 + uVar26 * 4 + 0x20);
		//             if (*(uint *)(lVar21 + 0x18) <= uVar27) {
		//               uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar8,0,0);
		//             }
		//             *puVar23 = (uint)uVar19;
		//             uVar26 = (ulong)(uVar12 + 1);
		//             uVar19 = uVar19 >> 0x20;
		//           } while ((long)uVar26 < (long)(iVar7 + 1));
		//           iVar25 = iVar25 + -1;
		//         }
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar24 = *(long *)(lVar18 + 0x18);
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar24 + 0x18) <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         iVar22 = iVar22 + -1;
		//         *(int *)(lVar24 + (long)(int)uVar16 * 4 + 0x20) = iVar25;
		//         iVar20 = iVar20 + -1;
		//         uVar27 = uVar5;
		//         uVar16 = uVar16 - 1;
		//       } while (0 < iVar22);
		//     }
		//     FUN_00a22cdc(lVar18);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(lVar10);
		//     plVar9 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//     if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar11 = FUN_0052cb94(lVar18,*(undefined8 *)(*plVar9 + 0x40));
		//     if (lVar11 == 0) {
		//       uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if ((int)plVar9[3] == 0) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar9[4] = lVar18;
		//     if ((lVar10 != 0) &&
		//        (lVar18 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar18 == 0)) {
		//       uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (*(uint *)(plVar9 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar9[5] = lVar10;
		//     if (iVar3 != 0) {
		//       if (*(uint *)(plVar9 + 3) < 2) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar18 = FUN_00a24cd4(lVar10,iVar3);
		//       plVar9[5] = lVar18;
		//     }
		//   }
		//   return plVar9;
		// }
	}

	// RVA: 0xA23BBC
	public bool HasPermissions(string[] scopes) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$HasPermissions @ 0xA23BBC
		// // public bool HasPermissions(string[] scopes) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23bbc(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   int iVar3;
		//   int iVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   undefined *puVar7;
		//   undefined8 uVar8;
		//   long *plVar9;
		//   long lVar10;
		//   long lVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   uint uVar16;
		//   ulong uVar17;
		//   long unaff_x20;
		//   ulong uVar18;
		//   int iVar19;
		//   long lVar20;
		//   long unaff_x22;
		//   long lVar21;
		//   int iVar22;
		//   uint *puVar23;
		//   long lVar24;
		//   int iVar25;
		//   ulong uVar26;
		//   uint uVar27;
		//   ulong uVar28;
		//   undefined1 auVar29 [16];
		//   int iStack000000000000000c;
		//
		//   FUN_00a22cdc();
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc();
		//   puVar7 = PTR_DAT_0143a580;
		//   iVar1 = *(int *)(unaff_x22 + 0x10);
		//   if (iVar1 == 1) {
		//     if (*(long *)(unaff_x22 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(*(long *)(unaff_x22 + 0x18) + 0x18) == 0) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar9 = (long *)FUN_00a275ac();
		//     return plVar9;
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar20 = *(long *)(unaff_x22 + 0x18);
		//   uVar27 = *(uint *)(unaff_x20 + 0x10);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= iVar1 - 1U) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar2 = *(uint *)(lVar20 + (long)(int)(iVar1 - 1U) * 4 + 0x20);
		//   iVar25 = *(int *)(unaff_x20 + 0x10);
		//   iVar3 = *(int *)(unaff_x22 + 0x10);
		//   iStack000000000000000c = 0;
		//   if (-1 < (int)uVar2) {
		//     uVar14 = 0x80000000;
		//     do {
		//       iStack000000000000000c = iStack000000000000000c + 1;
		//       if (uVar14 >> 1 == 0) break;
		//       uVar16 = (uint)uVar14;
		//       uVar14 = uVar14 >> 1;
		//     } while ((uVar2 & uVar16 >> 1) == 0);
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = *(int *)(unaff_x22 + 0x10);
		//   auVar29 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar20 = auVar29._0_8_;
		//   FUN_00a22574(lVar20,auVar29._8_8_,(iVar25 + 1) - iVar4);
		//   if (((*(byte *)(*(long *)puVar7 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar7 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar10 = FUN_00a24a10();
		//   if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar21 = *(long *)(lVar10 + 0x18);
		//   lVar11 = FUN_00a24a10();
		//   iVar4 = iStack000000000000000c;
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar22 = *(int *)(lVar11 + 0x10);
		//   plVar9 = (long *)(lVar11 + 0x18);
		//   lVar24 = *plVar9;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar22 - 1;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar14 = (ulong)*(uint *)(lVar24 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar24 = *plVar9;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar11 + 0x10) - 2;
		//   iVar22 = (uVar27 + 1) - iVar22;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar22 < 1) {
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar24 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar19 = uVar27 - iVar1;
		//     uVar16 = iVar25 - iVar3;
		//     do {
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = (uint)*(undefined8 *)(lVar21 + 0x18);
		//       if (uVar12 <= uVar27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar6 = uVar27 - 1;
		//       if (uVar12 <= uVar6) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar18 = CONCAT44(*(undefined4 *)(lVar21 + (long)(int)uVar27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar21 + 0x20 + (long)(int)uVar6 * 4));
		//       uVar26 = 0;
		//       if (uVar14 != 0) {
		//         uVar26 = uVar18 / uVar14;
		//       }
		//       uVar18 = uVar18 - uVar26 * uVar14;
		//       uVar28 = uVar18 << 0x20;
		//       do {
		//         if (uVar26 != 0x100000000) {
		//           if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar21 + 0x18) <= uVar27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar15 = uVar28 | *(uint *)(lVar21 + 0x20 + (long)(int)(uVar27 - 2) * 4);
		//           uVar17 = uVar26 * uVar2;
		//           if (uVar17 < uVar15 || uVar17 - uVar15 == 0) break;
		//         }
		//         uVar26 = uVar26 - 1;
		//         uVar18 = uVar18 + uVar14;
		//         uVar28 = uVar28 + (uVar14 << 0x20);
		//       } while (uVar18 >> 0x20 == 0);
		//       iVar25 = (int)uVar26;
		//       uVar18 = 0;
		//       uVar28 = 0;
		//       do {
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar24 = *plVar9;
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar27 = (uint)uVar28;
		//         if (*(uint *)(lVar24 + 0x18) <= uVar27) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar12 = iVar19 + uVar27;
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar18 = uVar18 + (uVar26 & 0xffffffff) * (ulong)*(uint *)(lVar24 + uVar28 * 4 + 0x20);
		//         uVar13 = (uint)*(undefined8 *)(lVar21 + 0x18);
		//         if (uVar13 <= uVar12) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar23 = (uint *)(lVar21 + (long)(int)uVar12 * 4 + 0x20);
		//         uVar5 = *puVar23;
		//         if (uVar13 <= uVar12) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar13 = uVar5 - (int)uVar18;
		//         *puVar23 = uVar13;
		//         uVar18 = uVar18 >> 0x20;
		//         if (*(uint *)(lVar21 + 0x18) <= uVar12) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar28 = (ulong)(uVar27 + 1);
		//         if (uVar5 < uVar13) {
		//           uVar18 = uVar18 + 1;
		//         }
		//       } while ((long)uVar28 < (long)(iVar1 + 1));
		//       if (uVar18 != 0) {
		//         uVar18 = 0;
		//         uVar26 = 0;
		//         do {
		//           uVar12 = (uint)uVar26;
		//           uVar27 = iVar19 + uVar12;
		//           if (*(uint *)(lVar21 + 0x18) <= uVar27) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar23 = (uint *)(lVar21 + (long)(int)uVar27 * 4 + 0x20);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar24 = *plVar9;
		//           if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar24 + 0x18) <= uVar12) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar18 = uVar18 + *puVar23 + (ulong)*(uint *)(lVar24 + uVar26 * 4 + 0x20);
		//           if (*(uint *)(lVar21 + 0x18) <= uVar27) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar23 = (uint)uVar18;
		//           uVar26 = (ulong)(uVar12 + 1);
		//           uVar18 = uVar18 >> 0x20;
		//         } while ((long)uVar26 < (long)(iVar1 + 1));
		//         iVar25 = iVar25 + -1;
		//       }
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar24 = *(long *)(lVar20 + 0x18);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= uVar16) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar22 = iVar22 + -1;
		//       *(int *)(lVar24 + (long)(int)uVar16 * 4 + 0x20) = iVar25;
		//       iVar19 = iVar19 + -1;
		//       uVar27 = uVar6;
		//       uVar16 = uVar16 - 1;
		//     } while (0 < iVar22);
		//   }
		//   FUN_00a22cdc(lVar20);
		//   if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar10);
		//   plVar9 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar11 = FUN_0052cb94(lVar20,*(undefined8 *)(*plVar9 + 0x40));
		//   if (lVar11 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar9[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar9[4] = lVar20;
		//   if ((lVar10 != 0) && (lVar20 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar20 == 0))
		//   {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar9 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar9[5] = lVar10;
		//   if (iVar4 != 0) {
		//     if (*(uint *)(plVar9 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar20 = FUN_00a24cd4(lVar10,iVar4);
		//     plVar9[5] = lVar20;
		//   }
		//   return plVar9;
		// }
	}

	// RVA: 0xA23BD4
	public IRealTimeMultiplayerClient GetRtmpClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetRtmpClient @ 0xA23BD4
		// // public IRealTimeMultiplayerClient GetRtmpClient() { }
		//
		// long * FUN_00a23bd4(void)
		//
		// {
		//   undefined *puVar1;
		//   long *plVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   puVar1 = PTR_DAT_0143a580;
		//   lVar5 = *(long *)PTR_DAT_0143a580;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   lVar5 = FUN_00a22e68(0);
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar2[4] = lVar5;
		//   lVar5 = thunk_FUN_0052cc84(*(undefined8 *)puVar1);
		//   FUN_00a225f0();
		//   if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(plVar2 + 3) < 2) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar2[5] = lVar5;
		//   return plVar2;
		// }
	}

	// RVA: 0xA23BEC
	public ITurnBasedMultiplayerClient GetTbmpClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetTbmpClient @ 0xA23BEC
		// // public ITurnBasedMultiplayerClient GetTbmpClient() { }
		//
		// long * FUN_00a23bec(long *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x21;
		//   long *plVar4;
		//
		//   plVar4 = *(long **)(unaff_x21 + 0x580);
		//   lVar3 = *plVar4;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   lVar3 = FUN_00a22e68(0);
		//   if (param_1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar3 != 0) && (lVar1 = FUN_0052cb94(lVar3,*(undefined8 *)(*param_1 + 0x40)), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)param_1[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   param_1[4] = lVar3;
		//   lVar3 = thunk_FUN_0052cc84(*plVar4);
		//   FUN_00a225f0();
		//   if ((lVar3 != 0) && (lVar1 = FUN_0052cb94(lVar3,*(undefined8 *)(*param_1 + 0x40)), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   param_1[5] = lVar3;
		//   return param_1;
		// }
	}

	// RVA: 0xA23C04
	public ISavedGameClient GetSavedGameClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetSavedGameClient @ 0xA23C04
		// // public ISavedGameClient GetSavedGameClient() { }
		//
		// void FUN_00a23c04(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   int in_w9;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//
		//   if (in_w9 == 0) {
		//     FUN_005013d0(param_1);
		//   }
		//   lVar1 = FUN_00a22e68(0);
		//   if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x22[4] = lVar1;
		//   lVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a225f0();
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x22[5] = lVar1;
		//   return;
		// }
	}

	// RVA: 0xA23C1C
	public IEventsClient GetEventsClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetEventsClient @ 0xA23C1C
		// // public IEventsClient GetEventsClient() { }
		//
		// void FUN_00a23c1c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//
		//   if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((unaff_x19 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[4] = unaff_x19;
		//   lVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a225f0();
		//   if ((lVar1 != 0) && (lVar3 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[5] = lVar1;
		//   return;
		// }
	}

	// RVA: 0xA23C34
	public IVideoClient GetVideoClient() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetVideoClient @ 0xA23C34
		// // public IVideoClient GetVideoClient() { }
		//
		// void FUN_00a23c34(long param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//
		//   lVar1 = FUN_0052cb94(param_2,*(undefined8 *)(param_1 + 0x40));
		//   if (lVar1 == 0) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[4] = unaff_x19;
		//   lVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a225f0();
		//   if ((lVar1 != 0) && (lVar3 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[5] = lVar1;
		//   return;
		// }
	}

	// RVA: 0xA23C4C
	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$RegisterInvitationDelegate @ 0xA23C4C
		// // public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate) { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA23C50
	public Invitation GetInvitationFromNotification() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetInvitationFromNotification @ 0xA23C50
		// // public Invitation GetInvitationFromNotification() { }
		//
		// void FUN_00a23c50(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   unaff_x22[4] = unaff_x19;
		//   lVar2 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a225f0();
		//   if ((lVar2 != 0) && (lVar3 = FUN_0052cb94(lVar2,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0))
		//   {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   unaff_x22[5] = lVar2;
		//   return;
		// }
	}

	// RVA: 0xA23C68
	public bool HasInvitationFromNotification() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$HasInvitationFromNotification @ 0xA23C68
		// // public bool HasInvitationFromNotification() { }
		//
		// void FUN_00a23c68(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//
		//   unaff_x22[4] = unaff_x19;
		//   lVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a225f0();
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x22[5] = lVar1;
		//   return;
		// }
	}

	// RVA: 0xA23C80
	public void LoadFriends(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LoadFriends @ 0xA23C80
		// // public void LoadFriends(Action<bool> callback) { }
		//
		// void FUN_00a23c80(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x22;
		//
		//   if ((unaff_x19 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(unaff_x22 + 0x28) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0xA23CE4
	public IUserProfile[] GetFriends() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$GetFriends @ 0xA23CE4
		// // public IUserProfile[] GetFriends() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23ce4(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   int iVar3;
		//   int iVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   undefined *puVar7;
		//   undefined8 uVar8;
		//   long *plVar9;
		//   long lVar10;
		//   long lVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   uint uVar16;
		//   ulong uVar17;
		//   long unaff_x20;
		//   ulong uVar18;
		//   int iVar19;
		//   long lVar20;
		//   long unaff_x22;
		//   long lVar21;
		//   int iVar22;
		//   uint *puVar23;
		//   long lVar24;
		//   int iVar25;
		//   ulong uVar26;
		//   uint uVar27;
		//   ulong uVar28;
		//   undefined1 auVar29 [16];
		//   int iStack000000000000000c;
		//
		//   puVar7 = PTR_DAT_0143a580;
		//   iVar1 = *(int *)(unaff_x22 + 0x10);
		//   if (iVar1 == 1) {
		//     if (*(long *)(unaff_x22 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(*(long *)(unaff_x22 + 0x18) + 0x18) == 0) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar9 = (long *)FUN_00a275ac();
		//     return plVar9;
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar20 = *(long *)(unaff_x22 + 0x18);
		//   uVar27 = *(uint *)(unaff_x20 + 0x10);
		//   if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar20 + 0x18) <= iVar1 - 1U) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar2 = *(uint *)(lVar20 + (long)(int)(iVar1 - 1U) * 4 + 0x20);
		//   iVar25 = *(int *)(unaff_x20 + 0x10);
		//   iVar3 = *(int *)(unaff_x22 + 0x10);
		//   iStack000000000000000c = 0;
		//   if (-1 < (int)uVar2) {
		//     uVar14 = 0x80000000;
		//     do {
		//       iStack000000000000000c = iStack000000000000000c + 1;
		//       if (uVar14 >> 1 == 0) break;
		//       uVar16 = (uint)uVar14;
		//       uVar14 = uVar14 >> 1;
		//     } while ((uVar2 & uVar16 >> 1) == 0);
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = *(int *)(unaff_x22 + 0x10);
		//   auVar29 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar20 = auVar29._0_8_;
		//   FUN_00a22574(lVar20,auVar29._8_8_,(iVar25 + 1) - iVar4);
		//   if (((*(byte *)(*(long *)puVar7 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar7 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar10 = FUN_00a24a10();
		//   if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar21 = *(long *)(lVar10 + 0x18);
		//   lVar11 = FUN_00a24a10();
		//   iVar4 = iStack000000000000000c;
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar22 = *(int *)(lVar11 + 0x10);
		//   plVar9 = (long *)(lVar11 + 0x18);
		//   lVar24 = *plVar9;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar22 - 1;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar14 = (ulong)*(uint *)(lVar24 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar24 = *plVar9;
		//   if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar11 + 0x10) - 2;
		//   iVar22 = (uVar27 + 1) - iVar22;
		//   if (*(uint *)(lVar24 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar22 < 1) {
		//     if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar24 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar19 = uVar27 - iVar1;
		//     uVar16 = iVar25 - iVar3;
		//     do {
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar12 = (uint)*(undefined8 *)(lVar21 + 0x18);
		//       if (uVar12 <= uVar27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar6 = uVar27 - 1;
		//       if (uVar12 <= uVar6) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar18 = CONCAT44(*(undefined4 *)(lVar21 + (long)(int)uVar27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar21 + 0x20 + (long)(int)uVar6 * 4));
		//       uVar26 = 0;
		//       if (uVar14 != 0) {
		//         uVar26 = uVar18 / uVar14;
		//       }
		//       uVar18 = uVar18 - uVar26 * uVar14;
		//       uVar28 = uVar18 << 0x20;
		//       do {
		//         if (uVar26 != 0x100000000) {
		//           if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar21 + 0x18) <= uVar27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar15 = uVar28 | *(uint *)(lVar21 + 0x20 + (long)(int)(uVar27 - 2) * 4);
		//           uVar17 = uVar26 * uVar2;
		//           if (uVar17 < uVar15 || uVar17 - uVar15 == 0) break;
		//         }
		//         uVar26 = uVar26 - 1;
		//         uVar18 = uVar18 + uVar14;
		//         uVar28 = uVar28 + (uVar14 << 0x20);
		//       } while (uVar18 >> 0x20 == 0);
		//       iVar25 = (int)uVar26;
		//       uVar18 = 0;
		//       uVar28 = 0;
		//       do {
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar24 = *plVar9;
		//         if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar27 = (uint)uVar28;
		//         if (*(uint *)(lVar24 + 0x18) <= uVar27) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar12 = iVar19 + uVar27;
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar18 = uVar18 + (uVar26 & 0xffffffff) * (ulong)*(uint *)(lVar24 + uVar28 * 4 + 0x20);
		//         uVar13 = (uint)*(undefined8 *)(lVar21 + 0x18);
		//         if (uVar13 <= uVar12) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar23 = (uint *)(lVar21 + (long)(int)uVar12 * 4 + 0x20);
		//         uVar5 = *puVar23;
		//         if (uVar13 <= uVar12) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar13 = uVar5 - (int)uVar18;
		//         *puVar23 = uVar13;
		//         uVar18 = uVar18 >> 0x20;
		//         if (*(uint *)(lVar21 + 0x18) <= uVar12) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar28 = (ulong)(uVar27 + 1);
		//         if (uVar5 < uVar13) {
		//           uVar18 = uVar18 + 1;
		//         }
		//       } while ((long)uVar28 < (long)(iVar1 + 1));
		//       if (uVar18 != 0) {
		//         uVar18 = 0;
		//         uVar26 = 0;
		//         do {
		//           uVar12 = (uint)uVar26;
		//           uVar27 = iVar19 + uVar12;
		//           if (*(uint *)(lVar21 + 0x18) <= uVar27) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar23 = (uint *)(lVar21 + (long)(int)uVar27 * 4 + 0x20);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar24 = *plVar9;
		//           if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar24 + 0x18) <= uVar12) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar18 = uVar18 + *puVar23 + (ulong)*(uint *)(lVar24 + uVar26 * 4 + 0x20);
		//           if (*(uint *)(lVar21 + 0x18) <= uVar27) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar23 = (uint)uVar18;
		//           uVar26 = (ulong)(uVar12 + 1);
		//           uVar18 = uVar18 >> 0x20;
		//         } while ((long)uVar26 < (long)(iVar1 + 1));
		//         iVar25 = iVar25 + -1;
		//       }
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar24 = *(long *)(lVar20 + 0x18);
		//       if (lVar24 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar24 + 0x18) <= uVar16) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar22 = iVar22 + -1;
		//       *(int *)(lVar24 + (long)(int)uVar16 * 4 + 0x20) = iVar25;
		//       iVar19 = iVar19 + -1;
		//       uVar27 = uVar6;
		//       uVar16 = uVar16 - 1;
		//     } while (0 < iVar22);
		//   }
		//   FUN_00a22cdc(lVar20);
		//   if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar10);
		//   plVar9 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar11 = FUN_0052cb94(lVar20,*(undefined8 *)(*plVar9 + 0x40));
		//   if (lVar11 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar9[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar9[4] = lVar20;
		//   if ((lVar10 != 0) && (lVar20 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar20 == 0))
		//   {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar9 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar9[5] = lVar10;
		//   if (iVar4 != 0) {
		//     if (*(uint *)(plVar9 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar20 = FUN_00a24cd4(lVar10,iVar4);
		//     plVar9[5] = lVar20;
		//   }
		//   return plVar9;
		// }
	}

	// RVA: 0xA23D34
	public void SetGravityForPopups(Gravity gravity) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$SetGravityForPopups @ 0xA23D34
		// // public void SetGravityForPopups(Gravity gravity) { }
		//
		// void FUN_00a23d34(void)
		//
		// {
		//   FUN_00a275ac();
		//   return;
		// }
	}

	// RVA: 0xA232C0
	private static void LogUsage() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$LogUsage @ 0xA232C0
		// // private static void LogUsage() { }
		//
		// long FUN_00a232c0(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x23;
		//   ulong unaff_x25;
		//   long in_stack_00000008;
		//
		//   uVar4 = unaff_x23 & 0xffffffff;
		//   while( true ) {
		//     if (*(uint *)(unaff_x21 + 0x18) <= uVar4) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar1 = uVar4 * 4;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar4) break;
		//     lVar2 = uVar4 * 4;
		//     uVar4 = uVar4 + 1;
		//     *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//     if (unaff_x25 == uVar4) {
		//       if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00a22cdc(in_stack_00000008);
		//       return in_stack_00000008;
		//     }
		//   }
		//   uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar3,0,0);
		// }
	}

	// RVA: 0xA23D38
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] DummyClient$$.ctor @ 0xA23D38
		// // public void .ctor() { }
		//
		// void FUN_00a23d38(void)
		//
		// {
		//   FUN_00a275ac();
		//   return;
		// }
	}
}
}
