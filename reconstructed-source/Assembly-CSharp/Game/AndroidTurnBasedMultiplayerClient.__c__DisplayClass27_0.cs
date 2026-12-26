// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4125 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass27_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass27_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public string invitationId; // 0x18

	// Methods

	// RVA: 0xA1AB54
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass27_0$$.ctor @ 0xA1AB54
		// // public void .ctor() { }
		//
		// void thunk_FUN_00a1abf4(undefined8 *param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long lVar4;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   long *unaff_x25;
		//
		//   *param_1 = *unaff_x20;
		//   uVar1 = FUN_00bd76e8();
		//   if ((uVar1 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar1 = FUN_0093f260(uVar2,0,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar3 = FUN_0093f290(uVar2,0);
		//       lVar4 = *unaff_x25;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar4 + 0xb8) + 0x70) = lVar3 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar4 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1F1A0
	internal void <DeclineInvitation>b__0(Invitation invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass27_0$$<DeclineInvitation>b__0 @ 0xA1F1A0
		// // internal void <DeclineInvitation>b__0(Invitation invitation) { }
		//
		// void FUN_00a1f1a0(undefined8 param_1)
		//
		// {
		//   long unaff_x21;
		//
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00bd47c8();
		//   FUN_00a1f1e4(param_1);
		//   return;
		// }
	}
}
