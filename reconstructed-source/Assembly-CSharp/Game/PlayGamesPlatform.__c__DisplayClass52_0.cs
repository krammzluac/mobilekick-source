// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3982 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass52_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass52_0
{
	// Fields
	public string achievementID; // 0x10
	public double progress; // 0x18
	public PlayGamesPlatform <>4__this; // 0x20
	public Action<bool> callback; // 0x28

	// Methods

	// RVA: 0x6E7B20
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass52_0$$.ctor @ 0x6E7B20
		// // public void .ctor() { }
		//
		// bool FUN_006e7b20(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//
		//   lVar1 = FUN_006e5bb8();
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar2 = FUN_006e7aa8(lVar1);
		//   if ((uVar2 & 1) == 0) {
		//     lVar1 = FUN_006e5bb8();
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (*(char *)(lVar1 + 0x154) == '\0') goto LAB_006e7b64;
		//   }
		//   if ((*(char *)(unaff_x19 + 0x151) == '\0') && (*(char *)(unaff_x19 + 0x152) != '\0')) {
		//     return true;
		//   }
		// LAB_006e7b64:
		//   return *(char *)(unaff_x19 + 0x154) != '\0';
		// }
	}

	// RVA: 0x6EAD38
	internal void <ReportProgress>b__0(Achievement[] ach) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass52_0$$<ReportProgress>b__0 @ 0x6EAD38
		// // internal void <ReportProgress>b__0(Achievement[] ach) { }
		//
		// void FUN_006ead38(void)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar2,0);
		//   (**(code **)(*unaff_x19 + 0x298))();
		//   lVar2 = FUN_006e0904();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_006e7aa8(lVar2);
		//   if (((uVar1 ^ 0xffffffff) & 1) == 0) {
		//     lVar2 = FUN_0070ed34(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar2,0);
		//     uVar3 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar3 & 1) != 0) {
		//       lVar2 = FUN_0070ed34(0);
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar2,0);
		//     }
		//   }
		//   return;
		// }
	}
}
