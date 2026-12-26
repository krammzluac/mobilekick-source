// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3987 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass81_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass81_0
{
	// Fields
	public PlayGamesPlatform <>4__this; // 0x10
	public PlayGamesLeaderboard board; // 0x18
	public Action<bool> callback; // 0x20

	// Methods

	// RVA: 0x6EA368
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass81_0$$.ctor @ 0x6EA368
		// // public void .ctor() { }
		//
		// void FUN_006ea368(undefined4 param_1,undefined4 param_2)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long *unaff_x19;
		//   uint unaff_w22;
		//   undefined8 *unaff_x24;
		//   long unaff_x29;
		//   undefined1 in_stack_00000008;
		//   undefined1 in_stack_00000010;
		//   undefined1 uStack0000000000000018;
		//   undefined8 uStack0000000000000019;
		//   undefined7 uStack0000000000000021;
		//   undefined1 uStack0000000000000028;
		//   undefined7 uStack0000000000000029;
		//   undefined1 uStack0000000000000030;
		//   undefined8 uStack0000000000000031;
		//   undefined7 uStack0000000000000039;
		//   undefined1 uStack0000000000000040;
		//   undefined7 uStack0000000000000041;
		//   undefined8 uStack0000000000000049;
		//   undefined7 uStack0000000000000051;
		//   undefined1 uStack0000000000000058;
		//   undefined7 uStack0000000000000059;
		//   undefined2 uStack0000000000000061;
		//   undefined1 uStack0000000000000063;
		//   undefined4 uStack0000000000000064;
		//   undefined4 uStack0000000000000068;
		//
		//   uStack0000000000000019 = unaff_x24[8];
		//   uStack0000000000000061 = *(undefined2 *)(unaff_x29 + -0xd4);
		//   uStack0000000000000029 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0x4f) >> 8);
		//   uStack0000000000000018 = in_stack_00000010;
		//   uStack0000000000000021 = (undefined7)unaff_x24[9];
		//   uStack0000000000000028 = (undefined1)((ulong)unaff_x24[9] >> 0x38);
		//   uStack0000000000000031 = unaff_x24[4];
		//   uStack0000000000000041 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0x2f) >> 8);
		//   uStack0000000000000063 = *(undefined1 *)(unaff_x29 + -0xd2);
		//   uStack0000000000000039 = (undefined7)unaff_x24[5];
		//   uStack0000000000000040 = (undefined1)((ulong)unaff_x24[5] >> 0x38);
		//   uStack0000000000000030 = in_stack_00000008;
		//   uStack0000000000000049 = *unaff_x24;
		//   uStack0000000000000059 = (undefined7)((ulong)*(undefined8 *)((long)unaff_x24 + 0xf) >> 8);
		//   uStack0000000000000051 = (undefined7)unaff_x24[1];
		//   uStack0000000000000058 = (undefined1)((ulong)unaff_x24[1] >> 0x38);
		//   uStack0000000000000064 = param_1;
		//   uStack0000000000000068 = param_2;
		//   FUN_006eb8d4();
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_0070e29c(lVar2,0);
		//   (**(code **)(*unaff_x19 + 0x2c8))();
		//   uVar3 = (**(code **)(*unaff_x19 + 0x338))();
		//   if ((uVar3 & 1) != 0) {
		//     FUN_006eba8c();
		//   }
		//   lVar2 = FUN_006e0904();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_006e7aa8(lVar2);
		//   if ((unaff_w22 & uVar1 & 1) != 0) {
		//     lVar2 = FUN_0070ed34(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_007110b0(lVar2,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EB72C
	internal void <HandleLoadingScores>b__0(LeaderboardScoreData nextScoreData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass81_0$$<HandleLoadingScores>b__0 @ 0x6EB72C
		// // internal void <HandleLoadingScores>b__0(LeaderboardScoreData nextScoreData) { }
		//
		// ulong FUN_006eb72c(undefined1 param_1 [16],float param_2,undefined1 param_3 [16],float param_4,
		//                   ulong param_5)
		//
		// {
		//   long unaff_x19;
		//   int unaff_w21;
		//   float fVar1;
		//   float unaff_s12;
		//   float unaff_s13;
		//
		//   fVar1 = unaff_s13 / (float)unaff_w21;
		//   if (((0.0 <= fVar1) && (fVar1 == unaff_s12 || fVar1 < unaff_s12 != (NAN(fVar1) || NAN(unaff_s12)))
		//       ) && (0.0 <= param_2)) {
		//     FUN_00bad080(fVar1,unaff_s12 - param_2);
		//     param_5 = (ulong)(*(float *)(unaff_x19 + 0x2cc) <= param_4);
		//   }
		//   return param_5;
		// }
	}
}
