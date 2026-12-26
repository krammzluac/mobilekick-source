// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4099 | Namespace: (global) | Type: AndroidTokenClient.<>c__DisplayClass24_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTokenClient.<>c__DisplayClass24_0
{
	// Fields
	public AndroidTokenClient <>4__this; // 0x10
	public bool silent; // 0x18
	public Action<int> callback; // 0x20

	// Methods

	// RVA: 0xA1547C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass24_0$$.ctor @ 0xA1547C
		// // public void .ctor() { }
		//
		// void FUN_00a1547c(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong in_x10;
		//   long in_x11;
		//   int *piVar2;
		//
		//   piVar2 = (int *)(in_x11 + 8);
		//   do {
		//     if (*(long *)(piVar2 + -2) == param_3) {
		//       puVar1 = (undefined8 *)(param_1 + (ulong)(*piVar2 + 1) * 0x10 + 0x128);
		//       goto LAB_00a154bc;
		//     }
		//     in_x10 = in_x10 + 1;
		//     piVar2 = piVar2 + 4;
		//   } while (in_x10 < in_x9);
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a154bc:
		//                     /* WARNING: Could not recover jumptable at 0x00a154d0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA172D4
	internal void <FetchTokens>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass24_0$$<FetchTokens>b__0 @ 0xA172D4
		// // internal void <FetchTokens>b__0() { }
		//
		// void FUN_00a172d4(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long unaff_x29;
		//
		//   puVar1 = (undefined8 *)FUN_00501104(*(undefined8 *)(param_1 + 8));
		//   UNRECOVERED_JUMPTABLE = (code *)*puVar1;
		//   *(undefined8 **)(unaff_x29 + 0x10) = puVar1;
		//                     /* WARNING: Could not recover jumptable at 0x00a17204. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
