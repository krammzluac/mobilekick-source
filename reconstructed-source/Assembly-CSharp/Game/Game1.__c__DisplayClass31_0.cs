// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3850 | Namespace: (global) | Type: Game1.<>c__DisplayClass31_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Game1.<>c__DisplayClass31_0
{
	// Fields
	public PlayerController p; // 0x10

	// Methods

	// RVA: 0x734C78
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game1.<>c__DisplayClass31_0$$.ctor @ 0x734C78
		// // public void .ctor() { }
		//
		// void FUN_00734c78(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//                     /* try { // try from 00734c88 to 00734c8b has its CatchHandler @ 00735300 */
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00734c8c to 00734c97 has its CatchHandler @ 007352fc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x735EC8
	internal void <JumpWallPlayers>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game1.<>c__DisplayClass31_0$$<JumpWallPlayers>b__0 @ 0x735EC8
		// // internal void <JumpWallPlayers>b__0(BitControl <p0>) { }
		//
		// long FUN_00735ec8(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)thunk_FUN_0052cc84(*param_1);
		//   FUN_007c2ecc(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}
}
