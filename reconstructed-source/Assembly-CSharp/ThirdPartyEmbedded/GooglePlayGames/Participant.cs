// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4209 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: Participant
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class Participant : IComparable<Participant>
{
	// Fields
	private string mDisplayName; // 0x10
	private readonly string mParticipantId; // 0x18
	private Participant.ParticipantStatus mStatus; // 0x20
	private Player mPlayer; // 0x28
	private bool mIsConnectedToRoom; // 0x30

	// Properties
	public string DisplayName { get; }
	public string ParticipantId { get; }
	public Participant.ParticipantStatus Status { get; }
	public Player Player { get; }
	public bool IsConnectedToRoom { get; }
	public bool IsAutomatch { get; }

	// Methods

	// RVA: 0xA25158
	public string get_DisplayName() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$get_DisplayName @ 0xA25158
		// // public string get_DisplayName() { }
		//
		// void FUN_00a25158(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   uint in_w8;
		//   long unaff_x20;
		//   int unaff_w24;
		//
		//   if (in_w8 <= (uint)((long)unaff_w24 + -1)) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar1 = unaff_x20 + ((long)unaff_w24 + -1) * 4;
		//   *(uint *)(lVar1 + 0x20) = *(uint *)(lVar1 + 0x20) | 0x80000000;
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA0FAE4
	public string get_ParticipantId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$get_ParticipantId @ 0xA0FAE4
		// // public string get_ParticipantId() { }
		//
		// void thunk_FUN_0051e99c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA0F220
	public Participant.ParticipantStatus get_Status() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$get_Status @ 0xA0F220
		// // public Participant.ParticipantStatus get_Status() { }
		//
		// void FUN_00a0f220(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   if ((DAT_014f0ed0 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145f488);
		//     DAT_014f0ed0 = 1;
		//   }
		//   FUN_005365fc(&stack0x00000008,*(undefined8 *)PTR_DAT_0144fed8);
		//                     /* try { // try from 00a0f260 to 00a0f26f has its CatchHandler @ 00a0f288 */
		//   uVar1 = FUN_0051fe1c(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA25160
	public Player get_Player() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$get_Player @ 0xA25160
		// // public Player get_Player() { }
		//
		// void FUN_00a25160(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   uint in_w8;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   if (in_w8 <= (uint)unaff_x21) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar1 = unaff_x20 + unaff_x21 * 4;
		//   *(uint *)(lVar1 + 0x20) = *(uint *)(lVar1 + 0x20) | 0x80000000;
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA25168
	public bool get_IsConnectedToRoom() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$get_IsConnectedToRoom @ 0xA25168
		// // public bool get_IsConnectedToRoom() { }
		//
		// void FUN_00a25168(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA25170
	public bool get_IsAutomatch() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$get_IsAutomatch @ 0xA25170
		// // public bool get_IsAutomatch() { }
		//
		// void FUN_00a25170(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA1AC18
	internal void .ctor(string displayName, string participantId, Participant.ParticipantStatus status, Player player, bool connectedToRoom) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$.ctor @ 0xA1AC18
		// // internal void .ctor(string displayName, string participantId, Participant.ParticipantStatus status, Player player, bool connectedToRoom) { }
		//
		// void FUN_00a1ac18(void)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long lVar4;
		//   undefined8 *unaff_x19;
		//   long *unaff_x25;
		//
		//   if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//   uVar2 = FUN_0093f260(uVar1,0,0);
		//   if ((uVar2 & 1) == 0) {
		//     lVar3 = FUN_0093f290(uVar1,0);
		//     lVar4 = *unaff_x25;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//       lVar4 = *unaff_x25;
		//     }
		//     *(long *)(*(long *)(lVar4 + 0xb8) + 0x70) = lVar3 + 5;
		//     *unaff_x19 = *(undefined8 *)(*(long *)(lVar4 + 0xb8) + 0x70);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA25180
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$ToString @ 0xA25180
		// // public override string ToString() { }
		//
		// void FUN_00a25180(long param_1)
		//
		// {
		//   uint in_w9;
		//
		//   *(uint *)(param_1 + 0x20) = in_w9 | 0x80000000;
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA25420
	public int CompareTo(Participant other) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$CompareTo @ 0xA25420
		// // public int CompareTo(Participant other) { }
		//
		// int FUN_00a25420(long param_1)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   bool bVar3;
		//   undefined8 uVar4;
		//   int iVar5;
		//   uint uVar6;
		//   long lVar7;
		//
		//   FUN_00a22cdc();
		//   lVar7 = *(long *)(param_1 + 0x18);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(param_1 + 0x10) - 1;
		//   if (*(uint *)(lVar7 + 0x18) <= uVar2) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   uVar2 = *(uint *)(lVar7 + (long)(int)uVar2 * 4 + 0x20);
		//   if ((int)uVar2 < 0) {
		//     iVar5 = 0;
		//   }
		//   else {
		//     iVar5 = 0;
		//     uVar6 = 0x80000000;
		//     do {
		//       bVar3 = iVar5 == -0x1f;
		//       iVar5 = iVar5 + -1;
		//       if (bVar3) break;
		//       uVar1 = uVar6 >> 1;
		//       uVar6 = uVar6 >> 1;
		//     } while ((uVar2 & uVar1) == 0);
		//   }
		//   return iVar5 + *(int *)(param_1 + 0x10) * 0x20;
		// }
	}

	// RVA: 0xA2545C
	public override bool Equals(object obj) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$Equals @ 0xA2545C
		// // public override bool Equals(object obj) { }
		//
		// void FUN_00a2545c(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA255D4
	public override int GetHashCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Participant$$GetHashCode @ 0xA255D4
		// // public override int GetHashCode() { }
		//
		// bool FUN_00a255d4(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long lVar3;
		//   long lVar4;
		//
		//   if ((int)unaff_w19 < 0) {
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014605e0);
		//     FUN_0093b0d8(uVar2,*(undefined8 *)PTR_DAT_0141f5f8,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0145b390);
		//   }
		//   lVar3 = *(long *)(unaff_x20 + 0x18);
		//   uVar1 = unaff_w19 >> 5;
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar3 + 0x18) <= uVar1) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar4 = *(long *)(unaff_x20 + 0x18);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= uVar1) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   return (*(uint *)(lVar3 + (ulong)uVar1 * 4 + 0x20) | 1 << (ulong)(unaff_w19 & 0x1f)) ==
		//          *(uint *)(lVar4 + (ulong)uVar1 * 4 + 0x20);
		// }
	}
}
}
