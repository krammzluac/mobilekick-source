// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4213 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: TurnBasedMatch
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class TurnBasedMatch
{
	// Fields
	private string mMatchId; // 0x10
	private byte[] mData; // 0x18
	private bool mCanRematch; // 0x20
	private uint mAvailableAutomatchSlots; // 0x24
	private string mSelfParticipantId; // 0x28
	private List<Participant> mParticipants; // 0x30
	private string mPendingParticipantId; // 0x38
	private TurnBasedMatch.MatchTurnStatus mTurnStatus; // 0x40
	private TurnBasedMatch.MatchStatus mMatchStatus; // 0x44
	private uint mVariant; // 0x48
	private uint mVersion; // 0x4C
	private DateTime mCreationTime; // 0x50
	private DateTime mLastUpdateTime; // 0x58

	// Properties
	public DateTime CreationTime { get; }
	public DateTime LastUpdateTime { get; }
	public string MatchId { get; }
	public byte[] Data { get; }
	public bool CanRematch { get; }
	public string SelfParticipantId { get; }
	public Participant Self { get; }
	public List<Participant> Participants { get; }
	public string PendingParticipantId { get; }
	public Participant PendingParticipant { get; }
	public TurnBasedMatch.MatchTurnStatus TurnStatus { get; }
	public TurnBasedMatch.MatchStatus Status { get; }
	public uint Variant { get; }
	public uint Version { get; }
	public uint AvailableAutomatchSlots { get; }

	// Methods

	// RVA: 0xA255EC
	internal void .ctor(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, TurnBasedMatch.MatchTurnStatus turnStatus, TurnBasedMatch.MatchStatus matchStatus, uint variant, uint version, DateTime creationTime, DateTime lastUpdateTime) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$.ctor @ 0xA255EC
		// // internal void .ctor(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, TurnBasedMatch.MatchTurnStatus turnStatus, TurnBasedMatch.MatchStatus matchStatus, uint variant, uint version, DateTime creationTime, DateTime lastUpdateTime) { }
		//
		// bool FUN_00a255ec(void)
		//
		// {
		//   undefined8 uVar1;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long lVar2;
		//
		//   if (*(uint *)(unaff_x23 + 0x18) <= unaff_w22) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   lVar2 = *(long *)(unaff_x20 + 0x18);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar2 + 0x18) <= unaff_w22) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   return (*(uint *)(unaff_x23 + (ulong)unaff_w22 * 4 + 0x20) | 1 << (ulong)(unaff_w19 & 0x1f)) ==
		//          *(uint *)(lVar2 + (ulong)unaff_w22 * 4 + 0x20);
		// }
	}

	// RVA: 0xA256F4
	public DateTime get_CreationTime() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_CreationTime @ 0xA256F4
		// // public DateTime get_CreationTime() { }
		//
		// void FUN_00a256f4(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint unaff_w22;
		//   int unaff_w23;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = unaff_w23 << (ulong)(unaff_w22 & 0x1f);
		//   if (*(uint *)(unaff_x20 + 0x18) <= unaff_w21) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   lVar1 = unaff_x20 + (ulong)unaff_w21 * 4;
		//   uVar3 = *(uint *)(lVar1 + 0x20);
		//   uVar2 = uVar3 | uVar4;
		//   if ((unaff_x19 & 1) == 0) {
		//     uVar2 = uVar3 & (uVar4 ^ 0xffffffff);
		//   }
		//   *(uint *)(lVar1 + 0x20) = uVar2;
		//   return;
		// }
	}

	// RVA: 0xA256FC
	public DateTime get_LastUpdateTime() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_LastUpdateTime @ 0xA256FC
		// // public DateTime get_LastUpdateTime() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA1A1D8
	public string get_MatchId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_MatchId @ 0xA1A1D8
		// // public string get_MatchId() { }
		//
		// undefined1 FUN_00a1a1d8(undefined4 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*param_1);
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

	// RVA: 0xA25704
	public byte[] get_Data() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_Data @ 0xA25704
		// // public byte[] get_Data() { }
		//
		// void FUN_00a25704(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   uint in_w8;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint unaff_w22;
		//   int unaff_w23;
		//
		//   uVar4 = unaff_w23 << (ulong)(unaff_w22 & 0x1f);
		//   if (in_w8 <= unaff_w21) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   lVar1 = unaff_x20 + (ulong)unaff_w21 * 4;
		//   uVar3 = *(uint *)(lVar1 + 0x20);
		//   uVar2 = uVar3 | uVar4;
		//   if ((unaff_x19 & 1) == 0) {
		//     uVar2 = uVar3 & (uVar4 ^ 0xffffffff);
		//   }
		//   *(uint *)(lVar1 + 0x20) = uVar2;
		//   return;
		// }
	}

	// RVA: 0xA2570C
	public bool get_CanRematch() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_CanRematch @ 0xA2570C
		// // public bool get_CanRematch() { }
		//
		// void FUN_00a2570c(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   bool in_CY;
		//   undefined8 uVar4;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   ulong unaff_x21;
		//   uint unaff_w22;
		//
		//   if (in_CY) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   lVar1 = unaff_x20 + (unaff_x21 & 0xffffffff) * 4;
		//   uVar3 = *(uint *)(lVar1 + 0x20);
		//   uVar2 = uVar3 | unaff_w22;
		//   if ((unaff_x19 & 1) == 0) {
		//     uVar2 = uVar3 & (unaff_w22 ^ 0xffffffff);
		//   }
		//   *(uint *)(lVar1 + 0x20) = uVar2;
		//   return;
		// }
	}

	// RVA: 0xA25714
	public string get_SelfParticipantId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_SelfParticipantId @ 0xA25714
		// // public string get_SelfParticipantId() { }
		//
		// void FUN_00a25714(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA2571C
	public Participant get_Self() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_Self @ 0xA2571C
		// // public Participant get_Self() { }
		//
		// void FUN_00a2571c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA1FB20
	public Participant GetParticipant(string participantId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$GetParticipant @ 0xA1FB20
		// // public Participant GetParticipant(string participantId) { }
		//
		// ulong FUN_00a1fb20(ulong param_1)
		//
		// {
		//   uint unaff_10000198;
		//   undefined *puVar1;
		//   bool bVar2;
		//   undefined1 uVar3;
		//   char cVar4;
		//   char cVar5;
		//   undefined2 uVar6;
		//   int iVar7;
		//   int iVar8;
		//   undefined4 uVar9;
		//   uint uVar10;
		//   ulong uVar11;
		//   long lVar12;
		//   undefined8 uVar13;
		//   int iVar14;
		//   long unaff_x19;
		//   long unaff_x21;
		//   undefined1 *puVar15;
		//   uint *unaff_x24;
		//   long lVar16;
		//   uint unaff_w25;
		//   long lVar17;
		//   undefined8 in_stack_00000018;
		//   undefined1 *in_stack_00000028;
		//   uint uStack0000000000000034;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01420800);
		//     *(undefined1 *)(unaff_x21 + 0xfd7) = 1;
		//   }
		//   puVar1 = PTR_DAT_01433cb0;
		//   uVar10 = *unaff_x24;
		//   iVar8 = 0;
		//   while( true ) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar7 = FUN_00bd47c8();
		//     if (iVar7 <= iVar8) break;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_00bd4a18();
		//     lVar12 = *(long *)puVar1;
		//     if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar12);
		//     }
		//     uVar11 = FUN_00a1c938(uVar6,uVar10);
		//     if ((uVar11 & 1) == 0) break;
		//     iVar8 = iVar8 + 1;
		//   }
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar7 = FUN_00bd47c8();
		//   FUN_00bd47c8();
		//   if (iVar7 == iVar8) {
		//     iVar8 = FUN_00a201dc();
		//     if (-1 < iVar8) {
		//       uVar11 = FUN_00a200ac();
		//       return uVar11;
		//     }
		//     goto LAB_00a20080;
		//   }
		//   lVar12 = FUN_00a1be8c();
		//   if (lVar12 == 0) {
		//     if (in_stack_00000028 != (undefined1 *)0x0) {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00bd4a18();
		//       FUN_00bd4a18();
		//       uVar9 = FUN_00a1c494();
		//       uVar3 = FUN_00a1ba98();
		//       *in_stack_00000028 = uVar3;
		//       uVar3 = FUN_00a1bb50();
		//       in_stack_00000028[1] = uVar3;
		//       if ((uVar10 >> 1 & 1) == 0) {
		//         uVar3 = FUN_00a1bc08();
		//         in_stack_00000028[2] = uVar3;
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a19bf4(uVar9);
		//       in_stack_00000028[3] = uVar3;
		//       uStack0000000000000034 = 0;
		//       puVar15 = in_stack_00000028;
		//       goto LAB_00a1ff04;
		//     }
		//     uStack0000000000000034 = 0;
		//   }
		//   else {
		//     bVar2 = *(long *)(lVar12 + 0x20) != 0;
		//     puVar15 = (undefined1 *)0x0;
		//     if (!bVar2) {
		//       puVar15 = in_stack_00000028;
		//     }
		//     uStack0000000000000034 = (uint)bVar2;
		//     if (puVar15 != (undefined1 *)0x0) {
		//       uVar10 = 0;
		//       while( true ) {
		//         if (*(long *)(lVar12 + 0x28) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(*(long *)(lVar12 + 0x28) + 0x18) <= (int)uVar10) break;
		//         lVar17 = *(long *)(lVar12 + 0x28);
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar16 = (long)(int)uVar10;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar10) {
		//           uVar13 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar13,0,0);
		//         }
		//         uVar10 = uVar10 + 1;
		//         puVar15[lVar16] = *(undefined1 *)(lVar17 + lVar16 + 0x20);
		//       }
		// LAB_00a1ff04:
		//       while( true ) {
		//         iVar8 = iVar8 + 1;
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         iVar7 = FUN_00bd47c8();
		//         if (iVar7 <= iVar8) break;
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00bd4a18();
		//         cVar5 = FUN_00a1ba98();
		//         if (cVar5 != '\x01') break;
		//         cVar5 = puVar15[2];
		//         if (cVar5 == '\0') {
		//           cVar5 = '\x02';
		//           puVar15[2] = 2;
		//         }
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00bd4a18();
		//         cVar4 = FUN_00a1bc08();
		//         puVar15[2] = cVar4 + cVar5;
		//       }
		//     }
		//   }
		//   do {
		//     if (uStack0000000000000034 == 0) {
		//       do {
		//         uVar10 = unaff_10000198;
		//         if ((int)(unaff_w25 + in_stack_00000018._4_4_) <= (int)unaff_w25) {
		//           uVar10 = 0xffffffff;
		//           break;
		//         }
		//         uVar11 = FUN_00a202f0();
		//         unaff_10000198 = unaff_w25;
		//       } while ((uVar11 & 1) == 0);
		//     }
		//     else {
		//       uVar10 = FUN_00a1fadc();
		//     }
		//     if ((int)uVar10 < 0) break;
		//     iVar8 = unaff_w25 - uVar10;
		//     uVar11 = FUN_00a1f2e8();
		//     unaff_w25 = uVar10;
		//     if ((uVar11 & 1) != 0) goto LAB_00a20080;
		//     lVar12 = FUN_00a1be8c();
		//     if (lVar12 == 0) {
		//       iVar14 = 1;
		//       iVar7 = 1;
		//     }
		//     else {
		//       lVar12 = *(long *)(lVar12 + 0x18);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar7 = *(int *)(lVar12 + 0x18);
		//       iVar14 = *(int *)(lVar12 + 0x18);
		//     }
		//     in_stack_00000018._4_4_ = (iVar8 + in_stack_00000018._4_4_) - iVar14;
		//     unaff_w25 = iVar7 + uVar10;
		//     unaff_10000198 = unaff_w25;
		//   } while (0 < in_stack_00000018._4_4_);
		//   unaff_w25 = 0xffffffff;
		// LAB_00a20080:
		//   return (ulong)unaff_w25;
		// }
	}

	// RVA: 0xA25724
	public List<Participant> get_Participants() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_Participants @ 0xA25724
		// // public List<Participant> get_Participants() { }
		//
		// void FUN_00a25724(void)
		//
		// {
		//   long lVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   uint unaff_w22;
		//
		//   lVar1 = unaff_x20 + unaff_x21 * 4;
		//   uVar3 = *(uint *)(lVar1 + 0x20);
		//   uVar2 = uVar3 | unaff_w22;
		//   if ((unaff_x19 & 1) == 0) {
		//     uVar2 = uVar3 & (unaff_w22 ^ 0xffffffff);
		//   }
		//   *(uint *)(lVar1 + 0x20) = uVar2;
		//   return;
		// }
	}

	// RVA: 0xA2572C
	public string get_PendingParticipantId() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_PendingParticipantId @ 0xA2572C
		// // public string get_PendingParticipantId() { }
		//
		// void FUN_00a2572c(long param_1)
		//
		// {
		//   uint uVar1;
		//   uint in_w9;
		//   ulong unaff_x19;
		//   uint unaff_w22;
		//
		//   uVar1 = in_w9 | unaff_w22;
		//   if ((unaff_x19 & 1) == 0) {
		//     uVar1 = in_w9 & (unaff_w22 ^ 0xffffffff);
		//   }
		//   *(uint *)(param_1 + 0x20) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA25734
	public Participant get_PendingParticipant() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_PendingParticipant @ 0xA25734
		// // public Participant get_PendingParticipant() { }
		//
		// void FUN_00a25734(long param_1)
		//
		// {
		//   uint uVar1;
		//   bool in_ZR;
		//   uint in_w9;
		//   uint in_w10;
		//   uint unaff_w22;
		//
		//   uVar1 = in_w9 | unaff_w22;
		//   if (in_ZR) {
		//     uVar1 = in_w10;
		//   }
		//   *(uint *)(param_1 + 0x20) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA25748
	public TurnBasedMatch.MatchTurnStatus get_TurnStatus() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_TurnStatus @ 0xA25748
		// // public TurnBasedMatch.MatchTurnStatus get_TurnStatus() { }
		//
		// void FUN_00a25748(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA25750
	public TurnBasedMatch.MatchStatus get_Status() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_Status @ 0xA25750
		// // public TurnBasedMatch.MatchStatus get_Status() { }
		//
		// void FUN_00a25750(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA25758
	public uint get_Variant() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_Variant @ 0xA25758
		// // public uint get_Variant() { }
		//
		// int FUN_00a25758(undefined8 param_1)
		//
		// {
		//   ulong uVar1;
		//   int iVar2;
		//
		//   if ((DAT_014f0ff2 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01450e68);
		//     DAT_014f0ff2 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a22ffc(param_1,0);
		//   iVar2 = -1;
		//   while ((uVar1 & 1) == 0) {
		//     iVar2 = iVar2 + 1;
		//     uVar1 = FUN_00a25594(param_1,iVar2);
		//   }
		//   return iVar2;
		// }
	}

	// RVA: 0xA1F998
	public uint get_Version() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_Version @ 0xA1F998
		// // public uint get_Version() { }
		//
		// void FUN_00a1f998(void)
		//
		// {
		//   FUN_0093b0a4();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA25760
	public uint get_AvailableAutomatchSlots() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$get_AvailableAutomatchSlots @ 0xA25760
		// // public uint get_AvailableAutomatchSlots() { }
		//
		// int FUN_00a25760(undefined8 param_1)
		//
		// {
		//   ulong uVar1;
		//   int iVar2;
		//
		//   if ((DAT_014f0ff2 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01450e68);
		//     DAT_014f0ff2 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a22ffc(param_1,0);
		//   iVar2 = -1;
		//   while ((uVar1 & 1) == 0) {
		//     iVar2 = iVar2 + 1;
		//     uVar1 = FUN_00a25594(param_1,iVar2);
		//   }
		//   return iVar2;
		// }
	}

	// RVA: 0xA25768
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch$$ToString @ 0xA25768
		// // public override string ToString() { }
		//
		// int FUN_00a25768(ulong param_1,undefined8 param_2)
		//
		// {
		//   ulong uVar1;
		//   int iVar2;
		//   long unaff_x20;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01450e68);
		//     *(undefined1 *)(unaff_x20 + 0xff2) = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a22ffc(param_2,0);
		//   iVar2 = -1;
		//   while ((uVar1 & 1) == 0) {
		//     iVar2 = iVar2 + 1;
		//     uVar1 = FUN_00a25594(param_2,iVar2);
		//   }
		//   return iVar2;
		// }
	}
}
}
