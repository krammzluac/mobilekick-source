// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4173 | Namespace: GooglePlayGames.BasicApi | Type: ScorePageToken
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class ScorePageToken
{
	// Fields
	private string mId; // 0x10
	private object mInternalObject; // 0x18
	private LeaderboardCollection mCollection; // 0x20
	private LeaderboardTimeSpan mTimespan; // 0x24
	private ScorePageDirection mDirection; // 0x28

	// Properties
	public LeaderboardCollection Collection { get; }
	public LeaderboardTimeSpan TimeSpan { get; }
	public ScorePageDirection Direction { get; }
	public string LeaderboardId { get; }
	internal object InternalObject { get; }

	// Methods

	// RVA: 0x6DED8C
	internal void .ctor(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ScorePageDirection direction) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScorePageToken$$.ctor @ 0x6DED8C
		// // internal void .ctor(object internalObject, string id, LeaderboardCollection collection, LeaderboardTimeSpan timespan, ScorePageDirection direction) { }
		//
		// void FUN_006ded8c(long param_1)
		//
		// {
		//   if ((DAT_014c8ab8 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143c6a8);
		//     DAT_014c8ab8 = 1;
		//   }
		//   *(undefined1 *)(param_1 + 0x38e) = 0;
		//   *(undefined1 *)(param_1 + 0x378) = 1;
		//   *(undefined4 *)(param_1 + 0x388) = 0x42c80000;
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dedfc(param_1);
		//   return;
		// }
	}

	// RVA: 0x6DEDE0
	public LeaderboardCollection get_Collection() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScorePageToken$$get_Collection @ 0x6DEDE0
		// // public LeaderboardCollection get_Collection() { }
		//
		// void FUN_006dede0(long param_1)
		//
		// {
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dedfc();
		//   return;
		// }
	}

	// RVA: 0x6DEDE8
	public LeaderboardTimeSpan get_TimeSpan() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScorePageToken$$get_TimeSpan @ 0x6DEDE8
		// // public LeaderboardTimeSpan get_TimeSpan() { }
		//
		// void FUN_006dede8(void)
		//
		// {
		//   FUN_005013d0();
		//   FUN_006dedfc();
		//   return;
		// }
	}

	// RVA: 0x6DEDF0
	public ScorePageDirection get_Direction() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScorePageToken$$get_Direction @ 0x6DEDF0
		// // public ScorePageDirection get_Direction() { }
		//
		// void FUN_006dedf0(void)
		//
		// {
		//   FUN_006dedfc();
		//   return;
		// }
	}

	// RVA: 0x6DEDF8
	public string get_LeaderboardId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScorePageToken$$get_LeaderboardId @ 0x6DEDF8
		// // public string get_LeaderboardId() { }
		//
		// void thunk_FUN_006dedfc(void)
		//
		// {
		//   FUN_006dedfc();
		//   return;
		// }
	}

	// RVA: 0x6DEE00
	internal object get_InternalObject() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScorePageToken$$get_InternalObject @ 0x6DEE00
		// // internal object get_InternalObject() { }
		//
		// void FUN_006dee00(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  long param_5)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined4 uVar5;
		//   uint uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   if ((DAT_014c8b64 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144c168);
		//     DAT_014c8b64 = 1;
		//   }
		//   puVar2 = PTR_DAT_01447398;
		//   in_stack_00000010 = 0;
		//   in_stack_00000018 = 0;
		//   lVar3 = *(long *)PTR_DAT_01447398;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar2;
		//   }
		//   in_stack_00000010 = **(undefined8 **)(lVar3 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(lVar3 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x18) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x20) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x28) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x30) = uVar4;
		//   in_stack_00000010 = **(undefined8 **)(*(long *)puVar2 + 0xb8);
		//   in_stack_00000018 = (*(undefined8 **)(*(long *)puVar2 + 0xb8))[1];
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x38) = uVar4;
		//   *(undefined1 *)(param_5 + 0x40) = 0;
		//   *(undefined8 *)(param_5 + 0x44) = 10;
		//   *(undefined4 *)(param_5 + 0x4c) = 3;
		//   *(undefined1 *)(param_5 + 0x61) = 1;
		//   *(undefined1 *)(param_5 + 0x62) = 1;
		//   puVar2 = PTR_DAT_01438a40;
		//   lVar3 = *(long *)PTR_DAT_01438a40;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar2;
		//   }
		//   iVar1 = **(int **)(lVar3 + 0xb8);
		//   **(int **)(lVar3 + 0xb8) = iVar1 + 1;
		//   *(int *)(param_5 + 0x6c) = iVar1;
		//   _in_stack_00000010 = FUN_009aa158(0);
		//   uVar4 = FUN_009a9440(&stack0x00000010,0);
		//   *(undefined8 *)(param_5 + 0x88) = uVar4;
		//   uVar4 = FUN_005331c4(*(undefined8 *)PTR_DAT_0145a260,0);
		//   *(undefined8 *)(param_5 + 0x110) = uVar4;
		//   uVar5 = FUN_00c29dd0(0);
		//   *(undefined4 *)(param_5 + 0x11c) = uVar5;
		//   *(undefined4 *)(param_5 + 0x120) = param_2;
		//   *(undefined4 *)(param_5 + 0x124) = param_3;
		//   *(undefined4 *)(param_5 + 0x128) = param_4;
		//   *(undefined1 *)(param_5 + 0x155) = 1;
		//   *(undefined2 *)(param_5 + 0x152) = 0x101;
		//   *(undefined1 *)(param_5 + 0x180) = 1;
		//   uVar5 = FUN_00c29e50(0);
		//   *(undefined4 *)(param_5 + 0x1a4) = uVar5;
		//   *(undefined4 *)(param_5 + 0x1a8) = param_2;
		//   *(undefined4 *)(param_5 + 0x1ac) = param_3;
		//   *(undefined4 *)(param_5 + 0x1b0) = param_4;
		//   uVar5 = FUN_00c29e50(0);
		//   *(undefined4 *)(param_5 + 0x1b4) = uVar5;
		//   *(undefined4 *)(param_5 + 0x1b8) = param_2;
		//   *(undefined4 *)(param_5 + 0x1bc) = param_3;
		//   *(undefined4 *)(param_5 + 0x1c0) = param_4;
		//   *(undefined8 *)(param_5 + 0x1c8) = 0;
		//   *(undefined8 *)(param_5 + 0x1d0) = 0;
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142e930);
		//   FUN_0071ae30(uVar4,0);
		//   uVar5 = DAT_00f049c8;
		//   *(undefined8 *)(param_5 + 0x1d8) = uVar4;
		//   *(undefined4 *)(param_5 + 0x1e0) = 0;
		//   *(undefined1 *)(param_5 + 0x1f0) = 1;
		//   *(undefined1 *)(param_5 + 0x202) = 1;
		//   *(undefined1 *)(param_5 + 0x203) = 1;
		//   *(undefined1 *)(param_5 + 0x204) = 1;
		//   *(undefined4 *)(param_5 + 0x208) = 0;
		//   uStack0000000000000004 = 0;
		//   uStack000000000000000c = 0;
		//   FUN_00ba323c(0,0,uVar5,uVar5);
		//   *(undefined4 *)(param_5 + 0x324) = 0;
		//   *(undefined1 *)(param_5 + 0x338) = 0;
		//   *(undefined1 *)(param_5 + 0x340) = 1;
		//   *(undefined1 *)(param_5 + 0x341) = 1;
		//   *(undefined4 *)(param_5 + 0x33c) = 0xffffffff;
		//   *(undefined4 *)(param_5 + 0x2d4) = 0;
		//   *(ulong *)(param_5 + 0x2d8) = (ulong)uStack0000000000000004;
		//   *(undefined4 *)(param_5 + 0x2e0) = uStack000000000000000c;
		//   *(undefined4 *)(param_5 + 0x344) = 4;
		//   FUN_00b9b730(param_5,0);
		//   return;
		// }
	}
}
}
