// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4095 | Namespace: (global) | Type: AndroidTaskUtils.TaskOnFailedProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidTaskUtils.TaskOnFailedProxy : AndroidJavaProxy
{
	// Fields
	private Action<AndroidJavaObject> mCallback; // 0x20

	// Methods

	// RVA: 0xA14FB8
	public void .ctor(Action<AndroidJavaObject> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTaskUtils.TaskOnFailedProxy$$.ctor @ 0xA14FB8
		// // public void .ctor(Action<AndroidJavaObject> callback) { }
		//
		// void FUN_00a14fb8(long param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   *(undefined4 *)(unaff_x19 + 0x10) = *(undefined4 *)(param_1 + 4);
		//   FUN_006f7784();
		//   return;
		// }
	}

	// RVA: 0xA15040
	public void onFailure(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTaskUtils.TaskOnFailedProxy$$onFailure @ 0xA15040
		// // public void onFailure(AndroidJavaObject exception) { }
		//
		// void FUN_00a15040(void)
		//
		// {
		//   undefined8 uVar1;
		//   byte unaff_w19;
		//   long unaff_x20;
		//   undefined4 unaff_w21;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = FUN_0052c85c();
		//   *(undefined8 *)(unaff_x20 + 0x28) = uVar1;
		//   uVar1 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145c8a0,&stack0x00000008);
		//   *(undefined8 *)(unaff_x20 + 0x18) = uVar1;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c398 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c398 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a150b8(unaff_w21);
		//   *(undefined8 *)(unaff_x20 + 0x30) = uVar1;
		//   *(byte *)(unaff_x20 + 0x38) = unaff_w19 & 1;
		//   *(undefined1 *)(unaff_x20 + 0x39) = 1;
		//   return;
		// }
	}
}
