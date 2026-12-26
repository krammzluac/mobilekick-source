// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4114 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass13_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass13_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public Action<bool, TurnBasedMatch> callback; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0xA19618
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass13_0$$.ctor @ 0xA19618
		// // public void .ctor() { }
		//
		// void FUN_00a19618(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *unaff_x20;
		//
		//   uVar1 = FUN_00e3e1ec();
		//   *unaff_x20 = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA1BA28
	internal void <AcceptFromInbox>b__0(UIStatus status, TurnBasedMatch turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass13_0$$<AcceptFromInbox>b__0 @ 0xA1BA28
		// // internal void <AcceptFromInbox>b__0(UIStatus status, TurnBasedMatch turnBasedMatch) { }
		//
		// long * FUN_00a1ba28(long param_1,long *param_2)
		//
		// {
		//   int iVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//
		//   while( true ) {
		//     plVar2 = (long *)(**(code **)(param_1 + 0x1b8))(param_2,*(undefined8 *)(param_1 + 0x1c0));
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = (**(code **)(*plVar2 + 0x188))(plVar2,*(undefined8 *)(*plVar2 + 400));
		//     if (iVar1 == 0x7f) {
		//       return unaff_x19;
		//     }
		//     param_2 = (long *)(**(code **)(*unaff_x19 + 0x1b8))
		//                                 (unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1c0));
		//     if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = (**(code **)(*param_2 + 0x1b8))(param_2,*(undefined8 *)(*param_2 + 0x1c0));
		//     if (lVar3 == 0) break;
		//     param_1 = *param_2;
		//     unaff_x19 = param_2;
		//   }
		//   return param_2;
		// }
	}

	// RVA: 0xA1BBA4
	internal void <AcceptFromInbox>b__1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass13_0$$<AcceptFromInbox>b__1 @ 0xA1BBA4
		// // internal void <AcceptFromInbox>b__1() { }
		//
		// void FUN_00a1bba4(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
