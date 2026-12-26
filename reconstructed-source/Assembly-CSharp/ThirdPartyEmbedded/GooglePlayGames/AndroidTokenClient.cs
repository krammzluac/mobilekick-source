// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4096 | Namespace: GooglePlayGames.Android | Type: AndroidTokenClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidTokenClient : TokenClient
{
	// Fields
	private const string HelperFragmentClass = "com.google.games.bridge.HelperFragment";
	private bool requestEmail; // 0x10
	private bool requestAuthCode; // 0x11
	private bool requestIdToken; // 0x12
	private List<string> oauthScopes; // 0x18
	private string webClientId; // 0x20
	private bool forceRefresh; // 0x28
	private bool hidePopups; // 0x29
	private string accountName; // 0x30
	private AndroidJavaObject account; // 0x38
	private string email; // 0x40
	private string authCode; // 0x48
	private string idToken; // 0x50

	// Methods

	// RVA: 0xA15164
	public void SetRequestAuthCode(bool flag, bool forceRefresh) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$SetRequestAuthCode @ 0xA15164
		// // public void SetRequestAuthCode(bool flag, bool forceRefresh) { }
		//
		// void FUN_00a15164(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long in_x9;
		//
		//   uVar1 = FUN_00bd57d4(**(undefined8 **)(in_x9 + 0xdc0));
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434920);
		//   FUN_00945520(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_014397f8);
		// }
	}

	// RVA: 0xA15178
	public void SetRequestEmail(bool flag) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$SetRequestEmail @ 0xA15178
		// // public void SetRequestEmail(bool flag) { }
		//
		// void FUN_00a15178(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   uVar1 = FUN_00bd57d4();
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434920);
		//   FUN_00945520(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_014397f8);
		// }
	}

	// RVA: 0xA15184
	public void SetRequestIdToken(bool flag) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$SetRequestIdToken @ 0xA15184
		// // public void SetRequestIdToken(bool flag) { }
		//
		// void FUN_00a15184(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(*param_1);
		//   FUN_00945520(uVar1,param_2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_014397f8);
		// }
	}

	// RVA: 0xA15190
	public void SetWebClientId(string webClientId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$SetWebClientId @ 0xA15190
		// // public void SetWebClientId(string webClientId) { }
		//
		// void FUN_00a15190(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84();
		//   FUN_00945520();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_014397f8);
		// }
	}

	// RVA: 0xA15198
	public void SetHidePopups(bool flag) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$SetHidePopups @ 0xA15198
		// // public void SetHidePopups(bool flag) { }
		//
		// void FUN_00a15198(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   FUN_00945520(param_1,param_2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,*(undefined8 *)PTR_DAT_014397f8);
		// }
	}

	// RVA: 0xA151A4
	public void SetAccountName(string accountName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$SetAccountName @ 0xA151A4
		// // public void SetAccountName(string accountName) { }
		//
		// void FUN_00a151a4(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA151AC
	public void AddOauthScopes(string[] scopes) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$AddOauthScopes @ 0xA151AC
		// // public void AddOauthScopes(string[] scopes) { }
		//
		// void FUN_00a151ac(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA1525C
	public void Signout() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$Signout @ 0xA1525C
		// // public void Signout() { }
		//
		// bool FUN_00a1525c(void)
		//
		// {
		//   int in_w8;
		//   int in_w9;
		//
		//   return (in_w8 != 0) == (in_w9 != 0);
		// }
	}

	// RVA: 0xA15360
	public string GetEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$GetEmail @ 0xA15360
		// // public string GetEmail() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA15368
	public string GetAuthCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$GetAuthCode @ 0xA15368
		// // public string GetAuthCode() { }
		//
		// void FUN_00a15368(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   long in_x10;
		//   ulong uVar3;
		//   int *piVar4;
		//   long unaff_x19;
		//   long *unaff_x20;
		//
		//   lVar2 = *unaff_x20;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar4 + -2) == **(long **)(in_x10 + 0xd18)) {
		//         puVar1 = (undefined8 *)(lVar2 + (ulong)(*piVar4 + 2) * 0x10 + 0x128);
		//         goto LAB_00a153d0;
		//       }
		//       uVar3 = uVar3 + 1;
		//       piVar4 = piVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a153d0:
		//   (*(code *)*puVar1)();
		//   *(undefined8 *)(unaff_x19 + 0x18) = 0;
		//   *(undefined8 *)(unaff_x19 + 0x20) = 0;
		//   return;
		// }
	}

	// RVA: 0xA15370
	public string GetIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$GetIdToken @ 0xA15370
		// // public string GetIdToken() { }
		//
		// void FUN_00a15370(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long *in_x10;
		//   ulong uVar2;
		//   int *piVar3;
		//   long unaff_x19;
		//
		//   if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//     uVar2 = 0;
		//     piVar3 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar3 + -2) == *in_x10) {
		//         puVar1 = (undefined8 *)(param_1 + (ulong)(*piVar3 + 2) * 0x10 + 0x128);
		//         goto LAB_00a153d0;
		//       }
		//       uVar2 = uVar2 + 1;
		//       piVar3 = piVar3 + 4;
		//     } while (uVar2 < *(ushort *)(param_1 + 0x11e));
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a153d0:
		//   (*(code *)*puVar1)();
		//   *(undefined8 *)(unaff_x19 + 0x18) = 0;
		//   *(undefined8 *)(unaff_x19 + 0x20) = 0;
		//   return;
		// }
	}

	// RVA: 0xA15378
	public void FetchTokens(bool silent, Action<int> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$FetchTokens @ 0xA15378
		// // public void FetchTokens(bool silent, Action<int> callback) { }
		//
		// void FUN_00a15378(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong uVar2;
		//   int *piVar3;
		//   long unaff_x19;
		//
		//   if (in_x9 != 0) {
		//     uVar2 = 0;
		//     piVar3 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar3 + -2) == param_3) {
		//         puVar1 = (undefined8 *)(param_1 + (ulong)(*piVar3 + 2) * 0x10 + 0x128);
		//         goto LAB_00a153d0;
		//       }
		//       uVar2 = uVar2 + 1;
		//       piVar3 = piVar3 + 4;
		//     } while (uVar2 < in_x9);
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a153d0:
		//   (*(code *)*puVar1)();
		//   *(undefined8 *)(unaff_x19 + 0x18) = 0;
		//   *(undefined8 *)(unaff_x19 + 0x20) = 0;
		//   return;
		// }
	}

	// RVA: 0xA15484
	public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$RequestPermissions @ 0xA15484
		// // public void RequestPermissions(string[] scopes, Action<SignInStatus> callback) { }
		//
		// void FUN_00a15484(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//   long in_x12;
		//
		//   do {
		//     if (in_x12 == param_3) {
		//       puVar1 = (undefined8 *)(param_1 + (ulong)(*in_x11 + 1) * 0x10 + 0x128);
		// LAB_00a154bc:
		//                     /* WARNING: Could not recover jumptable at 0x00a154d0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar1)();
		//       return;
		//     }
		//     in_x10 = in_x10 + 1;
		//     if (in_x9 <= in_x10) {
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		//       goto LAB_00a154bc;
		//     }
		//     in_x12 = *(long *)(in_x11 + 2);
		//     in_x11 = in_x11 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xA15950
	public bool HasPermissions(string[] scopes) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$HasPermissions @ 0xA15950
		// // public bool HasPermissions(string[] scopes) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA15C20
	private void DoFetchToken(bool silent, Action<int> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$DoFetchToken @ 0xA15C20
		// // private void DoFetchToken(bool silent, Action<int> callback) { }
		//
		// void FUN_00a15c20(void)
		//
		// {
		//   int iVar1;
		//   long unaff_x19;
		//
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = FUN_00bda05c();
		//   if (iVar1 != -1) {
		//     FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,1);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd8b84();
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0xA16668
	public AndroidJavaObject GetAccount() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$GetAccount @ 0xA16668
		// // public AndroidJavaObject GetAccount() { }
		//
		// void FUN_00a16668(long param_1)
		//
		// {
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_00a137fc(param_1);
		//   return;
		// }
	}

	// RVA: 0xA16670
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$GetAnotherServerAuthCode @ 0xA16670
		// // public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA1677C
	private void DoGetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$DoGetAnotherServerAuthCode @ 0xA1677C
		// // private void DoGetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }
		//
		// void FUN_00a1677c(void)
		//
		// {
		//   FUN_00a11540();
		//   return;
		// }
	}

	// RVA: 0xA17120
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient$$.ctor @ 0xA17120
		// // public void .ctor() { }
		//
		// void FUN_00a17120(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   code *pcVar8;
		//   long lVar9;
		//   int *piVar10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   code *unaff_x26;
		//   long in_stack_00000010;
		//
		// code_r0x00a17120:
		//   (*unaff_x26)();
		// LAB_00a1714c:
		//   do {
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x21 == unaff_x20) {
		//       return;
		//     }
		//     lVar9 = *(long *)(unaff_x19 + unaff_x21 * 8 + 0x20);
		//     plVar1 = *(long **)(lVar9 + 0x20);
		//     lVar3 = *(long *)(lVar9 + 0x28);
		//     unaff_x26 = *(code **)(lVar9 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) == '\a') goto code_r0x00a17120;
		//     }
		//     else if ((*(short *)(lVar3 + 0x48) != -1) &&
		//             (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//              (*(long *)(in_stack_00000010 + 0x18) != 0)))) {
		//       if (plVar1 != (long *)0x0) {
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar6 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar7 = FUN_004e9ad8();
		//           if ((uVar6 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar7 & 1) == 0) {
		//               (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//               goto LAB_00a1714c;
		//             }
		//             lVar3 = FUN_0053647c(lVar3);
		//             lVar9 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar10 + -2) == lVar3) {
		//                   puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto LAB_00a16ffc;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar10 = piVar10 + 4;
		//               } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00a16ffc:
		//             pcVar8 = (code *)*puVar5;
		//           }
		//           else {
		//             if ((uVar7 & 1) == 0) {
		//               uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00a16fd4;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               lVar9 = FUN_004ebb78(plVar1);
		// LAB_00a16fd4:
		//               uVar4 = *(undefined8 *)(lVar9 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//             pcVar8 = (code *)*puVar5;
		//           }
		//           (*pcVar8)(plVar1);
		//         }
		//         goto LAB_00a1714c;
		//       }
		//       goto code_r0x00a17120;
		//     }
		//     (*unaff_x26)(plVar1);
		//   } while( true );
		// }
	}
}
}
