// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4167 | Namespace: GooglePlayGames.BasicApi | Type: LeaderboardScoreData
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class LeaderboardScoreData
{
	// Fields
	private string mId; // 0x10
	private ResponseStatus mStatus; // 0x18
	private ulong mApproxCount; // 0x20
	private string mTitle; // 0x28
	private IScore mPlayerScore; // 0x30
	private ScorePageToken mPrevPage; // 0x38
	private ScorePageToken mNextPage; // 0x40
	private List<PlayGamesScore> mScores; // 0x48

	// Properties
	public bool Valid { get; }
	public ResponseStatus Status { get; set; }
	public ulong ApproximateCount { get; set; }
	public string Title { get; set; }
	public string Id { get; set; }
	public IScore PlayerScore { get; set; }
	public IScore[] Scores { get; }
	public ScorePageToken PrevPageToken { get; set; }
	public ScorePageToken NextPageToken { get; set; }

	// Methods

	// RVA: 0xA24610
	internal void .ctor(string leaderboardId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$.ctor @ 0xA24610
		// // internal void .ctor(string leaderboardId) { }
		//
		// void FUN_00a24610(void)
		//
		// {
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA23940
	internal void .ctor(string leaderboardId, ResponseStatus status) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$.ctor @ 0xA23940
		// // internal void .ctor(string leaderboardId, ResponseStatus status) { }
		//
		// void FUN_00a23940(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA24694
	public bool get_Valid() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_Valid @ 0xA24694
		// // public bool get_Valid() { }
		//
		// void FUN_00a24694(long param_1,ulong param_2,ulong param_3,long param_4,uint param_5,uint param_6,
		//                  long param_7,uint param_8)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   uint *puVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//
		//   if ((param_1 == 0) || (*(int *)(param_1 + 0x18) == 0)) {
		//     param_1 = 0;
		//   }
		//   else {
		//     param_1 = param_1 + 0x20;
		//   }
		//   if ((param_4 == 0) || (*(int *)(param_4 + 0x18) == 0)) {
		//     param_4 = 0;
		//   }
		//   else {
		//     param_4 = param_4 + 0x20;
		//   }
		//   if ((param_7 == 0) || (*(int *)(param_7 + 0x18) == 0)) {
		//     param_7 = 0;
		//   }
		//   else {
		//     param_7 = param_7 + 0x20;
		//   }
		//   puVar5 = (uint *)(param_1 + (param_2 & 0xffffffff) * 4);
		//   puVar1 = puVar5 + (param_3 & 0xffffffff);
		//   if (puVar5 < puVar1) {
		//     puVar2 = (uint *)(param_4 + (ulong)param_5 * 4);
		//     puVar6 = (uint *)(param_7 + (ulong)param_8 * 4);
		//     puVar3 = puVar2 + param_6;
		//     param_4 = param_4 + (ulong)param_5 * 4;
		//     do {
		//       if ((*puVar5 != 0) && (puVar2 < puVar3)) {
		//         uVar8 = (ulong)*puVar6 + (ulong)*puVar2 * (ulong)*puVar5;
		//         puVar7 = puVar6 + 1;
		//         *puVar6 = (uint)uVar8;
		//         uVar8 = uVar8 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar9 = 4;
		//           do {
		//             lVar4 = lVar9 + 4;
		//             uVar8 = uVar8 + *puVar7 + (ulong)*(uint *)(param_4 + lVar9) * (ulong)*puVar5;
		//             *puVar7 = (uint)uVar8;
		//             uVar8 = uVar8 >> 0x20;
		//             puVar7 = (uint *)((long)puVar6 + lVar9 + 4);
		//             lVar9 = lVar4;
		//           } while ((uint *)(param_4 + lVar4) < puVar3);
		//         }
		//         if (uVar8 != 0) {
		//           *puVar7 = (uint)uVar8;
		//         }
		//       }
		//       puVar5 = puVar5 + 1;
		//       puVar6 = puVar6 + 1;
		//     } while (puVar5 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246A8
	public ResponseStatus get_Status() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_Status @ 0xA246A8
		// // public ResponseStatus get_Status() { }
		//
		// void thunk_FUN_00a246c8(long param_1,undefined8 param_2,ulong param_3,ulong param_4,
		//                        undefined8 param_5,uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   uint *puVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//
		//   if ((param_8 == 0) || (*(int *)(param_8 + 0x18) == 0)) {
		//     param_8 = 0;
		//   }
		//   else {
		//     param_8 = param_8 + 0x20;
		//   }
		//   puVar5 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar2 = puVar5 + (param_4 & 0xffffffff);
		//   if (puVar5 < puVar2) {
		//     puVar1 = (uint *)((ulong)param_6 * 4);
		//     puVar6 = (uint *)(param_8 + (ulong)param_9 * 4);
		//     puVar3 = puVar1 + param_7;
		//     do {
		//       if ((*puVar5 != 0) && (puVar1 < puVar3)) {
		//         uVar8 = (ulong)*puVar6 + (ulong)*puVar1 * (ulong)*puVar5;
		//         puVar7 = puVar6 + 1;
		//         *puVar6 = (uint)uVar8;
		//         uVar8 = uVar8 >> 0x20;
		//         if (puVar1 + 1 < puVar3) {
		//           lVar9 = 4;
		//           do {
		//             lVar4 = lVar9 + 4;
		//             uVar8 = uVar8 + *puVar7 + (ulong)*(uint *)((ulong)param_6 * 4 + lVar9) * (ulong)*puVar5;
		//             *puVar7 = (uint)uVar8;
		//             uVar8 = uVar8 >> 0x20;
		//             puVar7 = (uint *)((long)puVar6 + lVar9 + 4);
		//             lVar9 = lVar4;
		//           } while ((uint *)((ulong)param_6 * 4 + lVar4) < puVar3);
		//         }
		//         if (uVar8 != 0) {
		//           *puVar7 = (uint)uVar8;
		//         }
		//       }
		//       puVar5 = puVar5 + 1;
		//       puVar6 = puVar6 + 1;
		//     } while (puVar5 < puVar2);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246B0
	internal void set_Status(ResponseStatus value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_Status @ 0xA246B0
		// // internal void set_Status(ResponseStatus value) { }
		//
		// void FUN_00a246b0(long param_1,undefined8 param_2,ulong param_3,ulong param_4,long param_5,
		//                  uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   uint *puVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//
		//   if ((param_5 == 0) || (*(int *)(param_5 + 0x18) == 0)) {
		//     param_5 = 0;
		//   }
		//   else {
		//     param_5 = param_5 + 0x20;
		//   }
		//   if ((param_8 == 0) || (*(int *)(param_8 + 0x18) == 0)) {
		//     param_8 = 0;
		//   }
		//   else {
		//     param_8 = param_8 + 0x20;
		//   }
		//   puVar5 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar1 = puVar5 + (param_4 & 0xffffffff);
		//   if (puVar5 < puVar1) {
		//     puVar2 = (uint *)(param_5 + (ulong)param_6 * 4);
		//     puVar6 = (uint *)(param_8 + (ulong)param_9 * 4);
		//     puVar3 = puVar2 + param_7;
		//     param_5 = param_5 + (ulong)param_6 * 4;
		//     do {
		//       if ((*puVar5 != 0) && (puVar2 < puVar3)) {
		//         uVar8 = (ulong)*puVar6 + (ulong)*puVar2 * (ulong)*puVar5;
		//         puVar7 = puVar6 + 1;
		//         *puVar6 = (uint)uVar8;
		//         uVar8 = uVar8 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar9 = 4;
		//           do {
		//             lVar4 = lVar9 + 4;
		//             uVar8 = uVar8 + *puVar7 + (ulong)*(uint *)(param_5 + lVar9) * (ulong)*puVar5;
		//             *puVar7 = (uint)uVar8;
		//             uVar8 = uVar8 >> 0x20;
		//             puVar7 = (uint *)((long)puVar6 + lVar9 + 4);
		//             lVar9 = lVar4;
		//           } while ((uint *)(param_5 + lVar4) < puVar3);
		//         }
		//         if (uVar8 != 0) {
		//           *puVar7 = (uint)uVar8;
		//         }
		//       }
		//       puVar5 = puVar5 + 1;
		//       puVar6 = puVar6 + 1;
		//     } while (puVar5 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246B8
	public ulong get_ApproximateCount() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_ApproximateCount @ 0xA246B8
		// // public ulong get_ApproximateCount() { }
		//
		// void FUN_00a246b8(long param_1,undefined8 param_2,ulong param_3,ulong param_4,long param_5,
		//                  uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   uint *puVar5;
		//   int in_w9;
		//   uint *puVar6;
		//   uint *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//
		//   if (in_w9 == 0) {
		//     param_5 = 0;
		//   }
		//   else {
		//     param_5 = param_5 + 0x20;
		//   }
		//   if ((param_8 == 0) || (*(int *)(param_8 + 0x18) == 0)) {
		//     param_8 = 0;
		//   }
		//   else {
		//     param_8 = param_8 + 0x20;
		//   }
		//   puVar5 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar1 = puVar5 + (param_4 & 0xffffffff);
		//   if (puVar5 < puVar1) {
		//     puVar2 = (uint *)(param_5 + (ulong)param_6 * 4);
		//     puVar6 = (uint *)(param_8 + (ulong)param_9 * 4);
		//     puVar3 = puVar2 + param_7;
		//     param_5 = param_5 + (ulong)param_6 * 4;
		//     do {
		//       if ((*puVar5 != 0) && (puVar2 < puVar3)) {
		//         uVar8 = (ulong)*puVar6 + (ulong)*puVar2 * (ulong)*puVar5;
		//         puVar7 = puVar6 + 1;
		//         *puVar6 = (uint)uVar8;
		//         uVar8 = uVar8 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar9 = 4;
		//           do {
		//             lVar4 = lVar9 + 4;
		//             uVar8 = uVar8 + *puVar7 + (ulong)*(uint *)(param_5 + lVar9) * (ulong)*puVar5;
		//             *puVar7 = (uint)uVar8;
		//             uVar8 = uVar8 >> 0x20;
		//             puVar7 = (uint *)((long)puVar6 + lVar9 + 4);
		//             lVar9 = lVar4;
		//           } while ((uint *)(param_5 + lVar4) < puVar3);
		//         }
		//         if (uVar8 != 0) {
		//           *puVar7 = (uint)uVar8;
		//         }
		//       }
		//       puVar5 = puVar5 + 1;
		//       puVar6 = puVar6 + 1;
		//     } while (puVar5 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246C0
	internal void set_ApproximateCount(ulong value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_ApproximateCount @ 0xA246C0
		// // internal void set_ApproximateCount(ulong value) { }
		//
		// void FUN_00a246c0(long param_1,undefined8 param_2,ulong param_3,ulong param_4,undefined8 param_5,
		//                  uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   long lVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   long in_x14;
		//   uint *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//
		//   if ((param_8 == 0) || (*(int *)(param_8 + 0x18) == 0)) {
		//     param_8 = 0;
		//   }
		//   else {
		//     param_8 = param_8 + 0x20;
		//   }
		//   puVar6 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar1 = puVar6 + (param_4 & 0xffffffff);
		//   if (puVar6 < puVar1) {
		//     puVar2 = (uint *)(in_x14 + (ulong)param_6 * 4);
		//     puVar7 = (uint *)(param_8 + (ulong)param_9 * 4);
		//     puVar3 = puVar2 + param_7;
		//     lVar5 = in_x14 + (ulong)param_6 * 4;
		//     do {
		//       if ((*puVar6 != 0) && (puVar2 < puVar3)) {
		//         uVar9 = (ulong)*puVar7 + (ulong)*puVar2 * (ulong)*puVar6;
		//         puVar8 = puVar7 + 1;
		//         *puVar7 = (uint)uVar9;
		//         uVar9 = uVar9 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar10 = 4;
		//           do {
		//             lVar4 = lVar10 + 4;
		//             uVar9 = uVar9 + *puVar8 + (ulong)*(uint *)(lVar5 + lVar10) * (ulong)*puVar6;
		//             *puVar8 = (uint)uVar9;
		//             uVar9 = uVar9 >> 0x20;
		//             puVar8 = (uint *)((long)puVar7 + lVar10 + 4);
		//             lVar10 = lVar4;
		//           } while ((uint *)(lVar5 + lVar4) < puVar3);
		//         }
		//         if (uVar9 != 0) {
		//           *puVar8 = (uint)uVar9;
		//         }
		//       }
		//       puVar6 = puVar6 + 1;
		//       puVar7 = puVar7 + 1;
		//     } while (puVar6 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246C8
	public string get_Title() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_Title @ 0xA246C8
		// // public string get_Title() { }
		//
		// void FUN_00a246c8(long param_1,undefined8 param_2,ulong param_3,ulong param_4,undefined8 param_5,
		//                  uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   uint *puVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//
		//   if ((param_8 == 0) || (*(int *)(param_8 + 0x18) == 0)) {
		//     param_8 = 0;
		//   }
		//   else {
		//     param_8 = param_8 + 0x20;
		//   }
		//   puVar5 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar2 = puVar5 + (param_4 & 0xffffffff);
		//   if (puVar5 < puVar2) {
		//     puVar1 = (uint *)((ulong)param_6 * 4);
		//     puVar6 = (uint *)(param_8 + (ulong)param_9 * 4);
		//     puVar3 = puVar1 + param_7;
		//     do {
		//       if ((*puVar5 != 0) && (puVar1 < puVar3)) {
		//         uVar8 = (ulong)*puVar6 + (ulong)*puVar1 * (ulong)*puVar5;
		//         puVar7 = puVar6 + 1;
		//         *puVar6 = (uint)uVar8;
		//         uVar8 = uVar8 >> 0x20;
		//         if (puVar1 + 1 < puVar3) {
		//           lVar9 = 4;
		//           do {
		//             lVar4 = lVar9 + 4;
		//             uVar8 = uVar8 + *puVar7 + (ulong)*(uint *)((ulong)param_6 * 4 + lVar9) * (ulong)*puVar5;
		//             *puVar7 = (uint)uVar8;
		//             uVar8 = uVar8 >> 0x20;
		//             puVar7 = (uint *)((long)puVar6 + lVar9 + 4);
		//             lVar9 = lVar4;
		//           } while ((uint *)((ulong)param_6 * 4 + lVar4) < puVar3);
		//         }
		//         if (uVar8 != 0) {
		//           *puVar7 = (uint)uVar8;
		//         }
		//       }
		//       puVar5 = puVar5 + 1;
		//       puVar6 = puVar6 + 1;
		//     } while (puVar5 < puVar2);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246D0
	internal void set_Title(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_Title @ 0xA246D0
		// // internal void set_Title(string value) { }
		//
		// void FUN_00a246d0(long param_1,undefined8 param_2,ulong param_3,ulong param_4,undefined8 param_5,
		//                  uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   long lVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   long in_x14;
		//   uint *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//
		//   if (*(int *)(param_8 + 0x18) == 0) {
		//     param_8 = 0;
		//   }
		//   else {
		//     param_8 = param_8 + 0x20;
		//   }
		//   puVar6 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar1 = puVar6 + (param_4 & 0xffffffff);
		//   if (puVar6 < puVar1) {
		//     puVar2 = (uint *)(in_x14 + (ulong)param_6 * 4);
		//     puVar7 = (uint *)(param_8 + (ulong)param_9 * 4);
		//     puVar3 = puVar2 + param_7;
		//     lVar5 = in_x14 + (ulong)param_6 * 4;
		//     do {
		//       if ((*puVar6 != 0) && (puVar2 < puVar3)) {
		//         uVar9 = (ulong)*puVar7 + (ulong)*puVar2 * (ulong)*puVar6;
		//         puVar8 = puVar7 + 1;
		//         *puVar7 = (uint)uVar9;
		//         uVar9 = uVar9 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar10 = 4;
		//           do {
		//             lVar4 = lVar10 + 4;
		//             uVar9 = uVar9 + *puVar8 + (ulong)*(uint *)(lVar5 + lVar10) * (ulong)*puVar6;
		//             *puVar8 = (uint)uVar9;
		//             uVar9 = uVar9 >> 0x20;
		//             puVar8 = (uint *)((long)puVar7 + lVar10 + 4);
		//             lVar10 = lVar4;
		//           } while ((uint *)(lVar5 + lVar4) < puVar3);
		//         }
		//         if (uVar9 != 0) {
		//           *puVar8 = (uint)uVar9;
		//         }
		//       }
		//       puVar6 = puVar6 + 1;
		//       puVar7 = puVar7 + 1;
		//     } while (puVar6 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246D8
	public string get_Id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_Id @ 0xA246D8
		// // public string get_Id() { }
		//
		// void FUN_00a246d8(long param_1,undefined8 param_2,ulong param_3,ulong param_4,undefined8 param_5,
		//                  uint param_6,uint param_7,long param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   long lVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   long in_x14;
		//   uint *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//
		//   puVar6 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar1 = puVar6 + (param_4 & 0xffffffff);
		//   if (puVar6 < puVar1) {
		//     puVar2 = (uint *)(in_x14 + (ulong)param_6 * 4);
		//     puVar7 = (uint *)(param_8 + 0x20 + (ulong)param_9 * 4);
		//     puVar3 = puVar2 + param_7;
		//     lVar5 = in_x14 + (ulong)param_6 * 4;
		//     do {
		//       if ((*puVar6 != 0) && (puVar2 < puVar3)) {
		//         uVar9 = (ulong)*puVar7 + (ulong)*puVar2 * (ulong)*puVar6;
		//         puVar8 = puVar7 + 1;
		//         *puVar7 = (uint)uVar9;
		//         uVar9 = uVar9 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar10 = 4;
		//           do {
		//             lVar4 = lVar10 + 4;
		//             uVar9 = uVar9 + *puVar8 + (ulong)*(uint *)(lVar5 + lVar10) * (ulong)*puVar6;
		//             *puVar8 = (uint)uVar9;
		//             uVar9 = uVar9 >> 0x20;
		//             puVar8 = (uint *)((long)puVar7 + lVar10 + 4);
		//             lVar10 = lVar4;
		//           } while ((uint *)(lVar5 + lVar4) < puVar3);
		//         }
		//         if (uVar9 != 0) {
		//           *puVar8 = (uint)uVar9;
		//         }
		//       }
		//       puVar6 = puVar6 + 1;
		//       puVar7 = puVar7 + 1;
		//     } while (puVar6 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246E0
	internal void set_Id(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_Id @ 0xA246E0
		// // internal void set_Id(string value) { }
		//
		// void FUN_00a246e0(long param_1,undefined8 param_2,ulong param_3,ulong param_4,undefined8 param_5,
		//                  uint param_6,uint param_7,undefined8 param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   long lVar5;
		//   uint *puVar6;
		//   uint *puVar7;
		//   long in_x14;
		//   uint *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//
		//   puVar6 = (uint *)(param_1 + (param_3 & 0xffffffff) * 4);
		//   puVar1 = puVar6 + (param_4 & 0xffffffff);
		//   if (puVar6 < puVar1) {
		//     puVar2 = (uint *)(in_x14 + (ulong)param_6 * 4);
		//     puVar7 = (uint *)((ulong)param_9 << 2);
		//     puVar3 = puVar2 + param_7;
		//     lVar5 = in_x14 + (ulong)param_6 * 4;
		//     do {
		//       if ((*puVar6 != 0) && (puVar2 < puVar3)) {
		//         uVar9 = (ulong)*puVar7 + (ulong)*puVar2 * (ulong)*puVar6;
		//         puVar8 = puVar7 + 1;
		//         *puVar7 = (uint)uVar9;
		//         uVar9 = uVar9 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar10 = 4;
		//           do {
		//             lVar4 = lVar10 + 4;
		//             uVar9 = uVar9 + *puVar8 + (ulong)*(uint *)(lVar5 + lVar10) * (ulong)*puVar6;
		//             *puVar8 = (uint)uVar9;
		//             uVar9 = uVar9 >> 0x20;
		//             puVar8 = (uint *)((long)puVar7 + lVar10 + 4);
		//             lVar10 = lVar4;
		//           } while ((uint *)(lVar5 + lVar4) < puVar3);
		//         }
		//         if (uVar9 != 0) {
		//           *puVar8 = (uint)uVar9;
		//         }
		//       }
		//       puVar6 = puVar6 + 1;
		//       puVar7 = puVar7 + 1;
		//     } while (puVar6 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246E8
	public IScore get_PlayerScore() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_PlayerScore @ 0xA246E8
		// // public IScore get_PlayerScore() { }
		//
		// void FUN_00a246e8(uint *param_1,undefined8 param_2,undefined8 param_3,ulong param_4,
		//                  undefined8 param_5,uint param_6,uint param_7,undefined8 param_8,uint param_9)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   uint *puVar3;
		//   long lVar4;
		//   long lVar5;
		//   long in_x11;
		//   uint *puVar6;
		//   long in_x14;
		//   uint *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//
		//   puVar1 = param_1 + (param_4 & 0xffffffff);
		//   if (param_1 < puVar1) {
		//     puVar2 = (uint *)(in_x14 + (ulong)param_6 * 4);
		//     puVar6 = (uint *)(in_x11 + (ulong)param_9 * 4);
		//     puVar3 = puVar2 + param_7;
		//     lVar5 = in_x14 + (ulong)param_6 * 4;
		//     do {
		//       if ((*param_1 != 0) && (puVar2 < puVar3)) {
		//         uVar8 = (ulong)*puVar6 + (ulong)*puVar2 * (ulong)*param_1;
		//         puVar7 = puVar6 + 1;
		//         *puVar6 = (uint)uVar8;
		//         uVar8 = uVar8 >> 0x20;
		//         if (puVar2 + 1 < puVar3) {
		//           lVar9 = 4;
		//           do {
		//             lVar4 = lVar9 + 4;
		//             uVar8 = uVar8 + *puVar7 + (ulong)*(uint *)(lVar5 + lVar9) * (ulong)*param_1;
		//             *puVar7 = (uint)uVar8;
		//             uVar8 = uVar8 >> 0x20;
		//             puVar7 = (uint *)((long)puVar6 + lVar9 + 4);
		//             lVar9 = lVar4;
		//           } while ((uint *)(lVar5 + lVar4) < puVar3);
		//         }
		//         if (uVar8 != 0) {
		//           *puVar7 = (uint)uVar8;
		//         }
		//       }
		//       param_1 = param_1 + 1;
		//       puVar6 = puVar6 + 1;
		//     } while (param_1 < puVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246F0
	internal void set_PlayerScore(IScore value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_PlayerScore @ 0xA246F0
		// // internal void set_PlayerScore(IScore value) { }
		//
		// void FUN_00a246f0(uint *param_1)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   long lVar3;
		//   long lVar4;
		//   bool in_CY;
		//   uint in_w4;
		//   uint in_w5;
		//   uint in_w7;
		//   uint *in_x9;
		//   long in_x11;
		//   uint *puVar5;
		//   long in_x14;
		//   uint *puVar6;
		//   ulong uVar7;
		//   long lVar8;
		//
		//   if (!in_CY) {
		//     puVar1 = (uint *)(in_x14 + (ulong)in_w4 * 4);
		//     puVar5 = (uint *)(in_x11 + (ulong)in_w7 * 4);
		//     puVar2 = puVar1 + in_w5;
		//     lVar4 = in_x14 + (ulong)in_w4 * 4;
		//     do {
		//       if ((*param_1 != 0) && (puVar1 < puVar2)) {
		//         uVar7 = (ulong)*puVar5 + (ulong)*puVar1 * (ulong)*param_1;
		//         puVar6 = puVar5 + 1;
		//         *puVar5 = (uint)uVar7;
		//         uVar7 = uVar7 >> 0x20;
		//         if (puVar1 + 1 < puVar2) {
		//           lVar8 = 4;
		//           do {
		//             lVar3 = lVar8 + 4;
		//             uVar7 = uVar7 + *puVar6 + (ulong)*(uint *)(lVar4 + lVar8) * (ulong)*param_1;
		//             *puVar6 = (uint)uVar7;
		//             uVar7 = uVar7 >> 0x20;
		//             puVar6 = (uint *)((long)puVar5 + lVar8 + 4);
		//             lVar8 = lVar3;
		//           } while ((uint *)(lVar4 + lVar3) < puVar2);
		//         }
		//         if (uVar7 != 0) {
		//           *puVar6 = (uint)uVar7;
		//         }
		//       }
		//       param_1 = param_1 + 1;
		//       puVar5 = puVar5 + 1;
		//     } while (param_1 < in_x9);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA246F8
	public IScore[] get_Scores() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_Scores @ 0xA246F8
		// // public IScore[] get_Scores() { }
		//
		// void FUN_00a246f8(uint *param_1)
		//
		// {
		//   uint *puVar1;
		//   uint *puVar2;
		//   long lVar3;
		//   long lVar4;
		//   uint in_w4;
		//   uint in_w5;
		//   uint in_w7;
		//   uint *in_x9;
		//   long in_x11;
		//   uint *puVar5;
		//   long in_x12;
		//   long in_x14;
		//   uint *puVar6;
		//   ulong uVar7;
		//   long lVar8;
		//
		//   puVar1 = (uint *)(in_x14 + (ulong)in_w4 * 4);
		//   puVar5 = (uint *)(in_x11 + (ulong)in_w7 * 4);
		//   puVar2 = puVar1 + in_w5;
		//   lVar4 = in_x14 + in_x12 * 4;
		//   do {
		//     if ((*param_1 != 0) && (puVar1 < puVar2)) {
		//       uVar7 = (ulong)*puVar5 + (ulong)*puVar1 * (ulong)*param_1;
		//       puVar6 = puVar5 + 1;
		//       *puVar5 = (uint)uVar7;
		//       uVar7 = uVar7 >> 0x20;
		//       if (puVar1 + 1 < puVar2) {
		//         lVar8 = 4;
		//         do {
		//           lVar3 = lVar8 + 4;
		//           uVar7 = uVar7 + *puVar6 + (ulong)*(uint *)(lVar4 + lVar8) * (ulong)*param_1;
		//           *puVar6 = (uint)uVar7;
		//           uVar7 = uVar7 >> 0x20;
		//           puVar6 = (uint *)((long)puVar5 + lVar8 + 4);
		//           lVar8 = lVar3;
		//         } while ((uint *)(lVar4 + lVar3) < puVar2);
		//       }
		//       if (uVar7 != 0) {
		//         *puVar6 = (uint)uVar7;
		//       }
		//     }
		//     param_1 = param_1 + 1;
		//     puVar5 = puVar5 + 1;
		//   } while (param_1 < in_x9);
		//   return;
		// }
	}

	// RVA: 0xA24758
	internal int AddScore(PlayGamesScore score) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$AddScore @ 0xA24758
		// // internal int AddScore(PlayGamesScore score) { }
		//
		// void FUN_00a24758(uint *param_1,ulong param_2,ulong param_3,long param_4)
		//
		// {
		//   uint *in_x9;
		//   uint *in_x10;
		//   uint *in_x11;
		//   uint *puVar1;
		//   uint *in_x12;
		//   uint *in_x13;
		//   long in_x14;
		//   uint *in_x15;
		//   ulong in_x16;
		//   ulong uVar2;
		//   long in_x17;
		//   ulong in_x18;
		//
		//   do {
		//     uVar2 = in_x16 + param_3 + param_2 * in_x18;
		//     *in_x15 = (uint)uVar2;
		//     in_x16 = uVar2 >> 0x20;
		//     in_x15 = (uint *)(param_4 + 4);
		//     if (in_x12 <= (uint *)(in_x14 + in_x17)) {
		//       do {
		//         if (in_x16 != 0) {
		//           *in_x15 = (uint)in_x16;
		//         }
		//         do {
		//           puVar1 = in_x11;
		//           param_1 = param_1 + 1;
		//           in_x11 = puVar1 + 1;
		//           if (in_x9 <= param_1) {
		//             return;
		//           }
		//         } while ((*param_1 == 0) || (in_x12 <= in_x10));
		//         uVar2 = (ulong)*in_x11 + (ulong)*in_x10 * (ulong)*param_1;
		//         in_x15 = puVar1 + 2;
		//         *in_x11 = (uint)uVar2;
		//         in_x16 = uVar2 >> 0x20;
		//       } while (in_x12 <= in_x13);
		//       in_x17 = 4;
		//     }
		//     param_3 = (ulong)*in_x15;
		//     in_x18 = (ulong)*param_1;
		//     param_2 = (ulong)*(uint *)(in_x14 + in_x17);
		//     param_4 = (long)in_x11 + in_x17;
		//     in_x17 = in_x17 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0xA247EC
	public ScorePageToken get_PrevPageToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_PrevPageToken @ 0xA247EC
		// // public ScorePageToken get_PrevPageToken() { }
		//
		// void FUN_00a247ec(long param_1)
		//
		// {
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a22e68(0);
		//   return;
		// }
	}

	// RVA: 0xA247F4
	internal void set_PrevPageToken(ScorePageToken value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_PrevPageToken @ 0xA247F4
		// // internal void set_PrevPageToken(ScorePageToken value) { }
		//
		// void FUN_00a247f4(long param_1)
		//
		// {
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a22e68(0);
		//   return;
		// }
	}

	// RVA: 0xA247FC
	public ScorePageToken get_NextPageToken() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$get_NextPageToken @ 0xA247FC
		// // public ScorePageToken get_NextPageToken() { }
		//
		// void FUN_00a247fc(void)
		//
		// {
		//   FUN_005013d0();
		//   FUN_00a22e68(0);
		//   return;
		// }
	}

	// RVA: 0xA24804
	internal void set_NextPageToken(ScorePageToken value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$set_NextPageToken @ 0xA24804
		// // internal void set_NextPageToken(ScorePageToken value) { }
		//
		// void FUN_00a24804(void)
		//
		// {
		//   FUN_00a22e68(0);
		//   return;
		// }
	}

	// RVA: 0xA2480C
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] LeaderboardScoreData$$ToString @ 0xA2480C
		// // public override string ToString() { }
		//
		// void FUN_00a2480c(void)
		//
		// {
		//   FUN_00a22e68();
		//   return;
		// }
	}
}
}
