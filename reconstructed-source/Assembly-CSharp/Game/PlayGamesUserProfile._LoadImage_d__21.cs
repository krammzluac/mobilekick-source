// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3993 | Namespace: (global) | Type: PlayGamesUserProfile.<LoadImage>d__21
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesUserProfile.<LoadImage>d__21 : IEnumerator<object>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlayGamesUserProfile <>4__this; // 0x20
	private UnityWebRequest <www>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0x6EBBB8
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile.<LoadImage>d__21$$.ctor @ 0x6EBBB8
		// // public void .ctor(int <>1__state) { }
		//
		// void FUN_006ebbb8(void)
		//
		// {
		//   undefined8 *unaff_x19;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//
		//   unaff_x19[2] = in_stack_00000030;
		//   unaff_x19[1] = in_stack_00000028;
		//   *unaff_x19 = in_stack_00000020;
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x6EBE00
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile.<LoadImage>d__21$$System.IDisposable.Dispose @ 0x6EBE00
		// // private void System.IDisposable.Dispose() { }
		//
		// void FUN_006ebe00(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EBE04
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile.<LoadImage>d__21$$MoveNext @ 0x6EBE04
		// // private bool MoveNext() { }
		//
		// bool FUN_006ebe04(char *param_1)
		//
		// {
		//   return *param_1 != '\0';
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x6EC024
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile.<LoadImage>d__21$$System.Collections.Generic.IEnumerator<System.Object>.get_Current @ 0x6EC024
		// // private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
		//
		// void FUN_006ec024(void)
		//
		// {
		//   bool bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x20;
		//   long lVar5;
		//   long unaff_x22;
		//   long *plVar6;
		//   undefined8 in_stack_00000008;
		//
		//   plVar6 = *(long **)(unaff_x22 + 0x7b0);
		//   lVar5 = *(long *)(unaff_x20 + 0x230);
		//   do {
		//     plVar2 = (long *)FUN_00783a9c(lVar5);
		//     if (plVar2 != (long *)0x0) {
		//       if (*plVar2 != *plVar6) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40));
		//                     /* try { // try from 006ec068 to 006ec06b has its CatchHandler @ 006ec0b8 */
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006ec06c to 006ec077 has its CatchHandler @ 006ec0b4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//     }
		//     lVar4 = FUN_0053dd1c(unaff_x20 + 0x230,plVar2,lVar5);
		//     bVar1 = lVar5 != lVar4;
		//     lVar5 = lVar4;
		//   } while (bVar1);
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x6EC02C
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile.<LoadImage>d__21$$System.Collections.IEnumerator.Reset @ 0x6EC02C
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// void FUN_006ec02c(void)
		//
		// {
		//   bool bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     plVar2 = (long *)FUN_00783a9c(unaff_x21);
		//     if (plVar2 != (long *)0x0) {
		//       if (*plVar2 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40));
		//                     /* try { // try from 006ec068 to 006ec06b has its CatchHandler @ 006ec0b8 */
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006ec06c to 006ec077 has its CatchHandler @ 006ec0b4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//     }
		//     lVar4 = FUN_0053dd1c(unaff_x20 + 0x230,plVar2,unaff_x21);
		//     bVar1 = unaff_x21 != lVar4;
		//     unaff_x21 = lVar4;
		//   } while (bVar1);
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x6EC094
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesUserProfile.<LoadImage>d__21$$System.Collections.IEnumerator.get_Current @ 0x6EC094
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// void FUN_006ec094(long param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     lVar3 = param_1;
		//     if (unaff_x21 == lVar3) {
		//       return;
		//     }
		//     plVar1 = (long *)FUN_00783a9c(lVar3);
		//     if (plVar1 != (long *)0x0) {
		//       if (*plVar1 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//     }
		//     param_1 = FUN_0053dd1c();
		//     unaff_x21 = lVar3;
		//   } while( true );
		// }
	}
}
