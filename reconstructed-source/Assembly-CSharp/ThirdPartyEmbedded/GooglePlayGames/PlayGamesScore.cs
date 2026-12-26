// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3991 | Namespace: GooglePlayGames | Type: PlayGamesScore
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public class PlayGamesScore : IScore
{
	// Fields
	private string mLbId; // 0x10
	private long mValue; // 0x18
	private ulong mRank; // 0x20
	private string mPlayerId; // 0x28
	private string mMetadata; // 0x30
	private DateTime mDate; // 0x38

	// Properties
	public string leaderboardID { get; set; }
	public long value { get; set; }
	public DateTime date { get; }
	public string formattedValue { get; }
	public string userID { get; }
	public int rank { get; }
	public string metaData { get; }

	// Methods

	// RVA: 0x6EB774
	internal void .ctor(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$.ctor @ 0x6EB774
		// // internal void .ctor(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata) { }
		//
		// void FUN_006eb774(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EB854
	public void ReportScore(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$ReportScore @ 0x6EB854
		// // public void ReportScore(Action<bool> callback) { }
		//
		// void FUN_006eb854(void)
		//
		// {
		//   ulong uVar1;
		//   void *unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   long unaff_x29;
		//   undefined8 in_stack_00000050;
		//
		//   *(undefined4 *)(unaff_x29 + -0x48) = unaff_w20;
		//   *(undefined8 *)(unaff_x29 + -0x44) = unaff_x23;
		//   *(undefined8 *)(unaff_x29 + -0x3c) = unaff_x22;
		//   uVar1 = FUN_00c97ef0();
		//   if ((uVar1 & 1) != 0) {
		//     in_stack_00000050._4_1_ = 1;
		//   }
		//   memcpy(unaff_x19,&stack0x00000000,0x58);
		//   return;
		// }
	}

	// RVA: 0x6EB84C
	public string get_leaderboardID() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_leaderboardID @ 0x6EB84C
		// // public string get_leaderboardID() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6EB8F4
	public void set_leaderboardID(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$set_leaderboardID @ 0x6EB8F4
		// // public void set_leaderboardID(string value) { }
		//
		// void FUN_006eb8f4(long param_1,void *param_2)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   long unaff_x21;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   if ((*(byte *)(unaff_x21 + 0xb16) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01457188);
		//     *(undefined1 *)(unaff_x21 + 0xb16) = 1;
		//   }
		//   lVar5 = FUN_00aa57a0(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0(lVar5,0);
		//   uVar1 = *(undefined8 *)(param_1 + 0x78);
		//   uVar2 = *(undefined8 *)(param_1 + 0x80);
		//   memcpy(&stack0x000000b0,param_2,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar6 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)param_2 + 0x54) != '\0') {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar5,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,param_2,0x58);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar5,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EB8FC
	public long get_value() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_value @ 0x6EB8FC
		// // public long get_value() { }
		//
		// void FUN_006eb8fc(ulong param_1,long param_2)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x21;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01457188);
		//     *(undefined1 *)(unaff_x21 + 0xb16) = 1;
		//   }
		//   lVar5 = FUN_00aa57a0(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0(lVar5,0);
		//   uVar1 = *(undefined8 *)(param_2 + 0x78);
		//   uVar2 = *(undefined8 *)(param_2 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar6 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar5,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar5,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EB904
	public void set_value(long value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$set_value @ 0x6EB904
		// // public void set_value(long value) { }
		//
		// void FUN_006eb904(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long unaff_x19;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x21;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01457188);
		//   *(undefined1 *)(unaff_x21 + 0xb16) = 1;
		//   lVar5 = FUN_00aa57a0(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0(lVar5,0);
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x78);
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar6 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar5,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar5,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EB90C
	public DateTime get_date() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_date @ 0x6EB90C
		// // public DateTime get_date() { }
		//
		// void FUN_006eb90c(undefined4 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long unaff_x19;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x21;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x21 + 0xb16) = 1;
		//   lVar5 = FUN_00aa57a0(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0(lVar5,0);
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x78);
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar6 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar5,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar5,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EB914
	public string get_formattedValue() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_formattedValue @ 0x6EB914
		// // public string get_formattedValue() { }
		//
		// void FUN_006eb914(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long unaff_x19;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x21;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   *(undefined1 *)(unaff_x21 + 0xb16) = 1;
		//   lVar5 = FUN_00aa57a0(0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0(lVar5,0);
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x78);
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar6 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar5,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar5,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E4A98
	public string get_userID() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_userID @ 0x6E4A98
		// // public string get_userID() { }
		//
		// void FUN_006e4a98(long param_1,undefined1 param_2 [16],undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,int param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong unaff_d10;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e4a98:
		//   uVar12 = (undefined4)param_5;
		//   uVar11 = (undefined4)param_4;
		//   uVar10 = (undefined4)param_3;
		//   uStack0000000000000010 =
		//        (**(code **)(param_1 + 0x3d8))(unaff_x23,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00ba3c54(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar7 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//   unaff_d10 = (ulong)(uint)((float)unaff_d10 + (float)param_6);
		//   fVar6 = (fVar6 - unaff_s9) + (float)iVar3;
		//   do {
		//     FUN_00ba323c(unaff_d10,fVar6,uVar7,uVar8);
		//     param_3 = 0;
		//     param_4 = 0;
		//     param_5 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar12 = (undefined4)param_5;
		//     uVar11 = (undefined4)param_4;
		//     uVar10 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar7 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3c54(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3cc0(lVar5,0);
		//         FUN_00ba323c(uVar7,uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_3;
		//     uStack0000000000000018 = (undefined4)param_4;
		//     uStack000000000000001c = (undefined4)param_5;
		//     unaff_d10 = FUN_00ba3280(&stack0x00000010,0);
		//     uVar12 = (undefined4)param_5;
		//     uVar11 = (undefined4)param_4;
		//     uVar10 = (undefined4)param_3;
		//     if (plVar1 == (long *)0x0) break;
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar7 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = fVar6 - unaff_s9;
		//   } while( true );
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   param_6 = FUN_00ba3b7c(lVar5,0);
		//   param_1 = *unaff_x23;
		//   goto code_r0x006e4a98;
		// }
	}

	// RVA: 0x6EB920
	public int get_rank() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_rank @ 0x6EB920
		// // public int get_rank() { }
		//
		// void FUN_006eb920(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long unaff_x19;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   lVar5 = FUN_00aa57a0();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0(lVar5,0);
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x78);
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar6 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar5 = *(long *)puVar3;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar3;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar5,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)puVar3;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar3;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar5,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EB928
	public string get_metaData() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesScore$$get_metaData @ 0x6EB928
		// // public string get_metaData() { }
		//
		// void FUN_006eb928(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   void *unaff_x20;
		//   undefined8 uVar7;
		//   long unaff_x21;
		//   long unaff_x29;
		//   undefined4 in_stack_000000b0;
		//   undefined8 uStack00000000000000b4;
		//   undefined8 uStack00000000000000bc;
		//   undefined8 uStack000000000000010c;
		//   undefined8 uStack0000000000000114;
		//
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar4 = FUN_00aa5ad0();
		//   uVar1 = *(undefined8 *)(unaff_x19 + 0x78);
		//   uVar2 = *(undefined8 *)(unaff_x19 + 0x80);
		//   memcpy(&stack0x000000b0,unaff_x20,0x58);
		//   puVar3 = PTR_DAT_01438a40;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   memcpy(&stack0x00000058,&stack0x000000b0,0x58);
		//   uVar5 = FUN_006ebe14(&stack0x00000058);
		//   if ((uVar5 & 1) == 0) {
		//     if (*(char *)((long)unaff_x20 + 0x54) != '\0') {
		//       lVar6 = *(long *)puVar3;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar6 = *(long *)puVar3;
		//       }
		//       lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_000000b0 = uVar4;
		//       uStack00000000000000b4 = uVar1;
		//       uStack00000000000000bc = uVar2;
		//       FUN_00c97994(lVar6,&stack0x000000b0,*(undefined8 *)PTR_DAT_01436638);
		//     }
		//   }
		//   else {
		//     lVar6 = *(long *)puVar3;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *(long *)puVar3;
		//     }
		//     lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 0x18);
		//     memcpy(&stack0x00000000,unaff_x20,0x58);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = *(undefined8 *)PTR_DAT_01441048;
		//     *(undefined4 *)(unaff_x29 + -0x58) = uVar4;
		//     uStack000000000000010c = uVar1;
		//     uStack0000000000000114 = uVar2;
		//     memcpy(&stack0x000000b0,&stack0x00000000,0x58);
		//     FUN_00c955e4(lVar6,unaff_x29 + -0x58,&stack0x000000b0,uVar7);
		//   }
		//   return;
		// }
	}
}
}
