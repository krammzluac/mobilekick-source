// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4101 | Namespace: (global) | Type: AndroidTokenClient.<>c__DisplayClass27_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTokenClient.<>c__DisplayClass27_0
{
	// Fields
	public AndroidTokenClient <>4__this; // 0x10
	public Action<int> callback; // 0x18

	// Methods

	// RVA: 0xA165D8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass27_0$$.ctor @ 0xA165D8
		// // public void .ctor() { }
		//
		// void FUN_00a165d8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined4 unaff_w19;
		//
		//   FUN_00a135d4(param_1,param_2,unaff_w19);
		//   return;
		// }
	}

	// RVA: 0xA1766C
	internal void <DoFetchToken>b__0(AndroidJavaObject tokenResult) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass27_0$$<DoFetchToken>b__0 @ 0xA1766C
		// // internal void <DoFetchToken>b__0(AndroidJavaObject tokenResult) { }
		//
		// void FUN_00a1766c(void)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//   long unaff_x20;
		//
		//   pcVar1 = (code *)FUN_00525598();
		//   *(code **)(unaff_x20 + 0xf68) = pcVar1;
		//   if (pcVar1 != (code *)0x0) {
		//     (*pcVar1)();
		//     return;
		//   }
		//   uVar2 = FUN_0051fe1c("Unable to find method for p/invoke: \'RegFlushKey\'");
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}
}
