// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4128 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass30_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass30_0
{
	// Fields
	public Action<bool> onFailure; // 0x10
	public string participantId; // 0x18
	public Action<Participant, TurnBasedMatch> onFoundParticipantAndMatch; // 0x20
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x28
	public TurnBasedMatch match; // 0x30

	// Methods

	// RVA: 0xA1AB6C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass30_0$$.ctor @ 0xA1AB6C
		// // public void .ctor() { }
		//
		// void FUN_00a1ab6c(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   undefined8 *unaff_x21;
		//   long *unaff_x25;
		//
		//   uVar1 = thunk_FUN_00bd73c0();
		//   if ((uVar1 & 1) == 0) {
		//     uVar1 = thunk_FUN_00bd73c0();
		//     if ((uVar1 & 1) == 0) goto LAB_00a1abfc;
		//     lVar2 = *unaff_x25;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x25;
		//     }
		//     *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x48) = *unaff_x21;
		//     puVar4 = (undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x68);
		//   }
		//   else {
		//     lVar2 = *unaff_x25;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x25;
		//     }
		//     *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x40) = *unaff_x21;
		//     puVar4 = (undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x60);
		//   }
		//   *puVar4 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar1 = FUN_00bd76e8();
		//   if ((uVar1 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar1 = FUN_0093f260(uVar3,0,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar2 = FUN_0093f290(uVar3,0);
		//       lVar5 = *unaff_x25;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//         lVar5 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x70) = lVar2 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar5 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1F9A0
	internal void <FindEqualVersionMatchWithParticipant>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass30_0$$<FindEqualVersionMatchWithParticipant>b__0 @ 0xA1F9A0
		// // internal void <FindEqualVersionMatchWithParticipant>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// void FUN_00a1f9a0(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}
}
