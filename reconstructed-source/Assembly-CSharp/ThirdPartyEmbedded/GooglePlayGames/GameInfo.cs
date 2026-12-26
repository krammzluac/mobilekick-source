// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3969 | Namespace: GooglePlayGames | Type: GameInfo
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public static class GameInfo
{
	// Fields
	private const string UnescapedApplicationId = "APP_ID";
	private const string UnescapedIosClientId = "IOS_CLIENTID";
	private const string UnescapedWebClientId = "WEB_CLIENTID";
	private const string UnescapedNearbyServiceId = "NEARBY_SERVICE_ID";
	public const string ApplicationId = "789197847962";
	public const string IosClientId = "__IOS_CLIENTID__";
	public const string WebClientId = "";
	public const string NearbyConnectionServiceId = "";

	// Methods

	// RVA: 0x6DFDE0
	public static bool ApplicationIdInitialized() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GameInfo$$ApplicationIdInitialized @ 0x6DFDE0
		// // public static bool ApplicationIdInitialized() { }
		//
		// void FUN_006dfde0(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined4 *unaff_x19;
		//   long *unaff_x20;
		//   int *unaff_x21;
		//   undefined8 uVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//
		//   uVar3 = FUN_006dfef8();
		//   puVar2 = PTR_DAT_0145a070;
		//   iVar1 = *unaff_x21;
		//   while (iVar1 < (int)(float)uVar3) {
		//     uVar7 = *unaff_x19;
		//     uVar6 = unaff_x19[1];
		//     uVar5 = unaff_x19[2];
		//     uVar4 = unaff_x19[3];
		//     if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00712614(uVar7,uVar6,uVar5,uVar4);
		//     uVar5 = unaff_x19[1];
		//     uVar6 = unaff_x19[2];
		//     uVar7 = unaff_x19[3];
		//     uVar4 = (**(code **)(*unaff_x20 + 0x508))(*unaff_x19);
		//     *unaff_x19 = uVar4;
		//     unaff_x19[1] = uVar5;
		//     unaff_x19[2] = uVar6;
		//     unaff_x19[3] = uVar7;
		//     iVar1 = *unaff_x21 + 1;
		//     *unaff_x21 = iVar1;
		//   }
		//   if ((char)unaff_x20[0x73] != '\0') {
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x006dfef4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x20 + 0x518))(uVar3);
		//   return;
		// }
	}

	// RVA: 0x6DFED0
	public static bool IosClientIdInitialized() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GameInfo$$IosClientIdInitialized @ 0x6DFED0
		// // public static bool IosClientIdInitialized() { }
		//
		// void FUN_006dfed0(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x006dfef4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x6DFF6C
	public static bool WebClientIdInitialized() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GameInfo$$WebClientIdInitialized @ 0x6DFF6C
		// // public static bool WebClientIdInitialized() { }
		//
		// float FUN_006dff6c(long *param_1)
		//
		// {
		//   double dVar1;
		//   float fVar2;
		//   float unaff_s8;
		//   float fVar3;
		//   double in_stack_00000008;
		//
		//   if (((*(byte *)(*param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(*param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   dVar1 = modf((double)unaff_s8,&stack0x00000008);
		//   if (unaff_s8 < 0.0 == NAN(unaff_s8)) {
		//     if (dVar1 != 0.5) {
		//       return (float)(int)(unaff_s8 + 0.5);
		//     }
		//     fVar2 = 1.0;
		//   }
		//   else {
		//     if (dVar1 != -0.5) {
		//       return (float)(int)(unaff_s8 + -0.5);
		//     }
		//     fVar2 = -1.0;
		//   }
		//   fVar3 = (float)in_stack_00000008;
		//   if (((long)in_stack_00000008 & 1U) != 0) {
		//     fVar3 = (float)in_stack_00000008 + fVar2;
		//   }
		//   return fVar3;
		// }
	}

	// RVA: 0x6E0008
	public static bool NearbyConnectionsInitialized() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GameInfo$$NearbyConnectionsInitialized @ 0x6E0008
		// // public static bool NearbyConnectionsInitialized() { }
		//
		// void FUN_006e0008(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6DFE7C
	private static string ToEscapedToken(string token) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GameInfo$$ToEscapedToken @ 0x6DFE7C
		// // private static string ToEscapedToken(string token) { }
		//
		// void FUN_006dfe7c(void)
		//
		// {
		//   int iVar1;
		//   char in_NG;
		//   char in_OV;
		//   undefined4 *unaff_x19;
		//   long *unaff_x20;
		//   int *unaff_x21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//
		//   while (in_NG != in_OV) {
		//     uVar5 = *unaff_x19;
		//     uVar4 = unaff_x19[1];
		//     uVar3 = unaff_x19[2];
		//     uVar2 = unaff_x19[3];
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00712614(uVar5,uVar4,uVar3,uVar2);
		//     uVar3 = unaff_x19[1];
		//     uVar4 = unaff_x19[2];
		//     uVar5 = unaff_x19[3];
		//     uVar2 = (**(code **)(*unaff_x20 + 0x508))(*unaff_x19);
		//     *unaff_x19 = uVar2;
		//     unaff_x19[1] = uVar3;
		//     unaff_x19[2] = uVar4;
		//     unaff_x19[3] = uVar5;
		//     iVar1 = *unaff_x21 + 1;
		//     in_OV = SBORROW4(iVar1,unaff_w22);
		//     *unaff_x21 = iVar1;
		//     in_NG = iVar1 - unaff_w22 < 0;
		//   }
		//   if ((char)unaff_x20[0x73] != '\0') {
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x006dfef4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x20 + 0x518))();
		//   return;
		// }
	}
}
}
