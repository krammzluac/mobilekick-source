// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4150 | Namespace: (global) | Type: PlayGamesHelperObject.<>c__DisplayClass10_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesHelperObject.<>c__DisplayClass10_0
{
	// Fields
	public IEnumerator action; // 0x10

	// Methods

	// RVA: 0x6E1E90
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject.<>c__DisplayClass10_0$$.ctor @ 0x6E1E90
		// // public void .ctor() { }
		//
		// undefined8 FUN_006e1e90(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   float fVar4;
		//   float fVar5;
		//
		//   if ((DAT_014c8ace & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01444c78);
		//     DAT_014c8ace = 1;
		//   }
		//   if (*(int *)(param_1 + 0x10) == 1) {
		//     fVar5 = *(float *)(param_1 + 0x40);
		//     *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
		//     fVar4 = (float)FUN_00bad878(0);
		//     fVar5 = fVar5 + fVar4;
		//     *(float *)(param_1 + 0x40) = fVar5;
		//   }
		//   else {
		//     if (*(int *)(param_1 + 0x10) != 0) {
		//       return 0;
		//     }
		//     *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
		//     if (*(long *)(param_1 + 0x30) != 0) {
		//       FUN_00b4c4d8(*(undefined4 *)(param_1 + 0x28),*(long *)(param_1 + 0x30),
		//                    *(undefined8 *)PTR_DAT_0145e6f8);
		//     }
		//     *(undefined4 *)(param_1 + 0x40) = 0;
		//     if (*(long *)(param_1 + 0x20) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b4c4d8(0,*(long *)(param_1 + 0x20),*(undefined8 *)PTR_DAT_0145e6f8);
		//     fVar5 = *(float *)(param_1 + 0x40);
		//   }
		//   puVar1 = PTR_DAT_0145e6f8;
		//   lVar3 = *(long *)(param_1 + 0x20);
		//   if (fVar5 < *(float *)(param_1 + 0x28) + DAT_00f04c1c) {
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b4c4d8(fVar5 / *(float *)(param_1 + 0x28),lVar3,*(undefined8 *)PTR_DAT_0145e6f8);
		//     uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//     FUN_0074f328(uVar2,0);
		//     *(undefined8 *)(param_1 + 0x18) = uVar2;
		//     *(undefined4 *)(param_1 + 0x10) = 1;
		//     return 1;
		//   }
		//   if (lVar3 != 0) {
		//     FUN_00b4c4d8(0x3f800000,lVar3,*(undefined8 *)PTR_DAT_0145e6f8);
		//     if (*(long *)(param_1 + 0x38) != 0) {
		//       FUN_00b4c4d8(*(undefined4 *)(param_1 + 0x28),*(long *)(param_1 + 0x38),*(undefined8 *)puVar1);
		//       return 0;
		//     }
		//     return 0;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E2A54
	internal void <RunCoroutine>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesHelperObject.<>c__DisplayClass10_0$$<RunCoroutine>b__0 @ 0x6E2A54
		// // internal void <RunCoroutine>b__0() { }
		//
		// void FUN_006e2a54(undefined8 param_1)
		//
		// {
		//   if ((DAT_014c8ad9 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143d300);
		//     DAT_014c8ad9 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dedfc(param_1);
		//   return;
		// }
	}
}
