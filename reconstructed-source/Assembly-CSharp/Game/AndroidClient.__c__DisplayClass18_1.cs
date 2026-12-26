// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4002 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass18_1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass18_1
{
	// Fields
	public AndroidJavaObject taskGetPlayer; // 0x10
	public AndroidJavaObject taskIsCaptureSupported; // 0x18
	public AndroidJavaObject taskGetActivationHint; // 0x20
	public AndroidClient.<>c__DisplayClass18_0 CS$<>8__locals1; // 0x28

	// Methods

	// RVA: 0x74BEA0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass18_1$$.ctor @ 0x74BEA0
		// // public void .ctor() { }
		//
		// void FUN_0074bea0(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   if ((DAT_014c911c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014238b0);
		//     DAT_014c911c = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014255d8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014255d8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007c13bc(param_1,param_2,0);
		//   FUN_007d5664(param_1,0x80004003,0);
		//   return;
		// }
	}

	// RVA: 0x74C19C
	internal void <Authenticate>b__1(AndroidJavaObject completeTask) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass18_1$$<Authenticate>b__1 @ 0x74C19C
		// // internal void <Authenticate>b__1(AndroidJavaObject completeTask) { }
		//
		// void FUN_0074c19c(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01447878);
		//   *(undefined1 *)(unaff_x21 + 0x129) = 1;
		//   puVar2 = PTR_DAT_01441900;
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01441900);
		//   puVar1 = PTR_DAT_01438aa0;
		//   FUN_00e52c68(uVar3,0x14,*(undefined8 *)PTR_DAT_01438aa0);
		//   *(undefined8 *)(unaff_x20 + 0x18) = uVar3;
		//   *(undefined4 *)(unaff_x20 + 0x24) = 0;
		//   FUN_00b8dc64();
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00e52c68(uVar3,0x14,*(undefined8 *)puVar1);
		//   *(undefined8 *)(unaff_x20 + 0x10) = uVar3;
		//   *(undefined4 *)(unaff_x20 + 0x20) = unaff_w19;
		//   return;
		// }
	}
}
