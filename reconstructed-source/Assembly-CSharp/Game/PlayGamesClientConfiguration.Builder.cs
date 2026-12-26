// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4170 | Namespace: (global) | Type: PlayGamesClientConfiguration.Builder
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class PlayGamesClientConfiguration.Builder
{
	// Fields
	private bool mEnableSaveGames; // 0x10
	private List<string> mScopes; // 0x18
	private bool mHidePopups; // 0x20
	private bool mRequestAuthCode; // 0x21
	private bool mForceRefresh; // 0x22
	private bool mRequestEmail; // 0x23
	private bool mRequestIdToken; // 0x24
	private string mAccountName; // 0x28
	private InvitationReceivedDelegate mInvitationDelegate; // 0x30
	private MatchDelegate mMatchDelegate; // 0x38

	// Methods

	// RVA: 0x6DDA58
	public PlayGamesClientConfiguration.Builder EnableSavedGames() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$EnableSavedGames @ 0x6DDA58
		// // public PlayGamesClientConfiguration.Builder EnableSavedGames() { }
		//
		// void FUN_006dda58(void)
		//
		// {
		//   FUN_00e3c17c();
		//   return;
		// }
	}

	// RVA: 0x6DDA64
	public PlayGamesClientConfiguration.Builder EnableHidePopups() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$EnableHidePopups @ 0x6DDA64
		// // public PlayGamesClientConfiguration.Builder EnableHidePopups() { }
		//
		// void FUN_006dda64(void)
		//
		// {
		//   FUN_00e3c17c();
		//   return;
		// }
	}

	// RVA: 0x6DDA70
	public PlayGamesClientConfiguration.Builder RequestServerAuthCode(bool forceRefresh) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$RequestServerAuthCode @ 0x6DDA70
		// // public PlayGamesClientConfiguration.Builder RequestServerAuthCode(bool forceRefresh) { }
		//
		// void FUN_006dda70(void)
		//
		// {
		//   FUN_00e3c17c();
		//   return;
		// }
	}

	// RVA: 0x6DDA84
	public PlayGamesClientConfiguration.Builder RequestEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$RequestEmail @ 0x6DDA84
		// // public PlayGamesClientConfiguration.Builder RequestEmail() { }
		//
		// void FUN_006dda84(long param_1)
		//
		// {
		//   if ((DAT_014c8aab & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01454980);
		//     DAT_014c8aab = 1;
		//   }
		//   if (*(long *)(param_1 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c504(*(long *)(param_1 + 0x3c8),*(undefined8 *)PTR_DAT_014488e0);
		//   FUN_006dcb24(param_1);
		//   FUN_006dcdd0(param_1);
		//   return;
		// }
	}

	// RVA: 0x6DDA90
	public PlayGamesClientConfiguration.Builder RequestIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$RequestIdToken @ 0x6DDA90
		// // public PlayGamesClientConfiguration.Builder RequestIdToken() { }
		//
		// void FUN_006dda90(ulong param_1,long param_2)
		//
		// {
		//   long unaff_x20;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01454980);
		//     *(undefined1 *)(unaff_x20 + 0xaab) = 1;
		//   }
		//   if (*(long *)(param_2 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c504(*(long *)(param_2 + 0x3c8),*(undefined8 *)PTR_DAT_014488e0);
		//   FUN_006dcb24(param_2);
		//   FUN_006dcdd0(param_2);
		//   return;
		// }
	}

	// RVA: 0x6DDA9C
	public PlayGamesClientConfiguration.Builder SetAccountName(string accountName) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$SetAccountName @ 0x6DDA9C
		// // public PlayGamesClientConfiguration.Builder SetAccountName(string accountName) { }
		//
		// void FUN_006dda9c(long param_1)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x980));
		//   *(undefined1 *)(unaff_x20 + 0xaab) = 1;
		//   if (*(long *)(unaff_x19 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c504(*(long *)(unaff_x19 + 0x3c8),*(undefined8 *)PTR_DAT_014488e0);
		//   FUN_006dcb24();
		//   FUN_006dcdd0();
		//   return;
		// }
	}

	// RVA: 0x6DDAA4
	public PlayGamesClientConfiguration.Builder AddOauthScope(string scope) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$AddOauthScope @ 0x6DDAA4
		// // public PlayGamesClientConfiguration.Builder AddOauthScope(string scope) { }
		//
		// void FUN_006ddaa4(void)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x20 + 0xaab) = 1;
		//   if (*(long *)(unaff_x19 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c504(*(long *)(unaff_x19 + 0x3c8),*(undefined8 *)PTR_DAT_014488e0);
		//   FUN_006dcb24();
		//   FUN_006dcdd0();
		//   return;
		// }
	}

	// RVA: 0x6DDB48
	public PlayGamesClientConfiguration.Builder WithInvitationDelegate(InvitationReceivedDelegate invitationDelegate) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$WithInvitationDelegate @ 0x6DDB48
		// // public PlayGamesClientConfiguration.Builder WithInvitationDelegate(InvitationReceivedDelegate invitationDelegate) { }
		//
		// void FUN_006ddb48(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//
		//   FUN_00e3b474(param_2,*param_1);
		//   *(undefined8 *)(unaff_x19 + 0x3c8) = unaff_x20;
		//   FUN_006db800();
		//   return;
		// }
	}

	// RVA: 0x6DDBB0
	public PlayGamesClientConfiguration.Builder WithMatchDelegate(MatchDelegate matchDelegate) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$WithMatchDelegate @ 0x6DDBB0
		// // public PlayGamesClientConfiguration.Builder WithMatchDelegate(MatchDelegate matchDelegate) { }
		//
		// void FUN_006ddbb0(void)
		//
		// {
		//   long lVar1;
		//
		//   FUN_005013d0();
		//   lVar1 = FUN_00711f98(0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_007223a4(lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6DDA3C
	public PlayGamesClientConfiguration Build() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$Build @ 0x6DDA3C
		// // public PlayGamesClientConfiguration Build() { }
		//
		// void FUN_006dda3c(void)
		//
		// {
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   *(undefined1 *)(unaff_x21 + 0xaa7) = 1;
		//   *(undefined8 *)(unaff_x20 + 0x3d8) = unaff_x19;
		//   if (*(long *)(unaff_x20 + 0x3c8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c17c(*(long *)(unaff_x20 + 0x3c8));
		//   return;
		// }
	}

	// RVA: 0x6DD29C
	internal bool HasEnableSaveGames() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$HasEnableSaveGames @ 0x6DD29C
		// // internal bool HasEnableSaveGames() { }
		//
		// void FUN_006dd29c(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000000 = 0;
		//   FUN_00a88190(0,param_1,0);
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6DD32C
	internal bool IsRequestingAuthCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$IsRequestingAuthCode @ 0x6DD32C
		// // internal bool IsRequestingAuthCode() { }
		//
		// void FUN_006dd32c(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//   float unaff_w21;
		//   float fVar1;
		//
		//   fVar1 = (float)FUN_00ba33cc(param_1,0);
		//   if (fVar1 != unaff_w21) {
		//     FUN_006efb90();
		//     FUN_006ef9c0();
		//     *(undefined1 *)(unaff_x19 + 0x150) = 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DD324
	internal bool IsHidingPopups() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$IsHidingPopups @ 0x6DD324
		// // internal bool IsHidingPopups() { }
		//
		// void FUN_006dd324(void)
		//
		// {
		//   bool in_ZR;
		//   long unaff_x19;
		//   float unaff_w21;
		//   float fVar1;
		//
		//   if ((!in_ZR) || (fVar1 = (float)FUN_00ba33cc(), fVar1 != unaff_w21)) {
		//     FUN_006efb90();
		//     FUN_006ef9c0();
		//     *(undefined1 *)(unaff_x19 + 0x150) = 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DD334
	internal bool IsForcingRefresh() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$IsForcingRefresh @ 0x6DD334
		// // internal bool IsForcingRefresh() { }
		//
		// void FUN_006dd334(void)
		//
		// {
		//   long unaff_x19;
		//   float fVar1;
		//   float unaff_s8;
		//
		//   fVar1 = (float)FUN_00ba33cc();
		//   if (fVar1 != unaff_s8) {
		//     FUN_006efb90();
		//     FUN_006ef9c0();
		//     *(undefined1 *)(unaff_x19 + 0x150) = 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DD33C
	internal bool IsRequestingEmail() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$IsRequestingEmail @ 0x6DD33C
		// // internal bool IsRequestingEmail() { }
		//
		// void FUN_006dd33c(void)
		//
		// {
		//   bool in_ZR;
		//   long unaff_x19;
		//
		//   if (!in_ZR) {
		//     FUN_006efb90();
		//     FUN_006ef9c0();
		//     *(undefined1 *)(unaff_x19 + 0x150) = 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DD344
	internal bool IsRequestingIdToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$IsRequestingIdToken @ 0x6DD344
		// // internal bool IsRequestingIdToken() { }
		//
		// void FUN_006dd344(void)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_006efb90();
		//   FUN_006ef9c0();
		//   *(undefined1 *)(unaff_x19 + 0x150) = 1;
		//   return;
		// }
	}

	// RVA: 0x6DD34C
	internal string GetAccountName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$GetAccountName @ 0x6DD34C
		// // internal string GetAccountName() { }
		//
		// void FUN_006dd34c(void)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_006efb90();
		//   FUN_006ef9c0();
		//   *(undefined1 *)(unaff_x19 + 0x150) = 1;
		//   return;
		// }
	}

	// RVA: 0x6DD2B4
	internal string[] getScopes() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$getScopes @ 0x6DD2B4
		// // internal string[] getScopes() { }
		//
		// void FUN_006dd2b4(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6DD2AC
	internal MatchDelegate GetMatchDelegate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$GetMatchDelegate @ 0x6DD2AC
		// // internal MatchDelegate GetMatchDelegate() { }
		//
		// void FUN_006dd2ac(void)
		//
		// {
		//   long unaff_x19;
		//
		//   FUN_00a88190();
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6DD2A4
	internal InvitationReceivedDelegate GetInvitationDelegate() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$GetInvitationDelegate @ 0x6DD2A4
		// // internal InvitationReceivedDelegate GetInvitationDelegate() { }
		//
		// void FUN_006dd2a4(void)
		//
		// {
		//   long unaff_x19;
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000000 = 0;
		//   FUN_00a88190();
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dd2e8();
		//   return;
		// }
	}

	// RVA: 0x6DD8C8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder$$.ctor @ 0x6DD8C8
		// // public void .ctor() { }
		//
		// void FUN_006dd8c8(long *param_1,long param_2)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   uint *puVar5;
		//   long unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long *plVar6;
		//   long unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 *unaff_x25;
		//
		// code_r0x006dd8c8:
		//   do {
		//     puVar1 = (undefined8 *)FUN_004ebb78(param_1,param_2,0);
		//     param_1 = unaff_x23;
		//     while( true ) {
		//       uVar2 = (*(code *)*puVar1)(param_1,unaff_w21,puVar1[1]);
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00e3c17c(unaff_x22,uVar2,*unaff_x25);
		//       unaff_w21 = unaff_w21 + 1;
		//       if (unaff_w20 <= unaff_w21) {
		//         plVar6 = *(long **)(unaff_x19 + 0x3a0);
		//         if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = *plVar6;
		//         if ((ulong)*(ushort *)(lVar3 + 0x11e) == 0) goto LAB_006dd96c;
		//         uVar4 = 0;
		//         puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//         goto LAB_006dd950;
		//       }
		//       param_1 = *(long **)(unaff_x19 + 0x3a0);
		//       unaff_x22 = *(long *)(unaff_x19 + 0x3c8);
		//       if (param_1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *param_1;
		//       param_2 = *unaff_x24;
		//       unaff_x23 = param_1;
		//       if ((ulong)*(ushort *)(lVar3 + 0x11e) == 0) break;
		//       uVar4 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       while (*(long *)(puVar5 + -2) != param_2) {
		//         uVar4 = uVar4 + 1;
		//         puVar5 = puVar5 + 4;
		//         if (*(ushort *)(lVar3 + 0x11e) <= uVar4) goto code_r0x006dd8c8;
		//       }
		//       puVar1 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//     }
		//   } while( true );
		//   while( true ) {
		//     uVar4 = uVar4 + 1;
		//     puVar5 = puVar5 + 4;
		//     if (*(ushort *)(lVar3 + 0x11e) <= uVar4) break;
		// LAB_006dd950:
		//     if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_01454a70) {
		//       puVar1 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//       goto LAB_006dd9d8;
		//     }
		//   }
		// LAB_006dd96c:
		//   puVar1 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_01454a70,0);
		// LAB_006dd9d8:
		//   (*(code *)*puVar1)(plVar6,unaff_w20,puVar1[1]);
		//   FUN_006dd66c();
		//   return;
		// }
	}
}
