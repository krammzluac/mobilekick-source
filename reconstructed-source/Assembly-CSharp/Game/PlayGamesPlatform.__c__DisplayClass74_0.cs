// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3986 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass74_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass74_0
{
	// Fields
	public PlayGamesPlatform <>4__this; // 0x10
	public ILeaderboard board; // 0x18
	public Action<bool> callback; // 0x20

	// Methods

	// RVA: 0x6E9B58
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass74_0$$.ctor @ 0x6E9B58
		// // public void .ctor() { }
		//
		// void FUN_006e9b58(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined1 param_4 [16],
		//                  undefined4 param_5)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   int iVar3;
		//   long *unaff_x19;
		//   float fVar4;
		//   float fVar5;
		//   float unaff_s8;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   bVar1 = *(byte *)(**(long **)(param_1 + 0x690) + 0x120);
		//   if ((*(byte *)(*unaff_x19 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar1 * 8 + -8) != **(long **)(param_1 + 0x690)
		//      )) {
		//     plVar2 = (long *)FUN_006e5bb8();
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     (**(code **)(*plVar2 + 0x3d8))(plVar2,*(undefined8 *)(*plVar2 + 0x3e0));
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar4 = (float)FUN_00ba33cc();
		//     (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)FUN_00ba33cc();
		//     iVar3 = (int)(fVar4 * 0.5);
		//   }
		//   else {
		//     iVar3 = FUN_00ba8208(0);
		//     (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)FUN_00ba33cc();
		//     if (iVar3 < 0) {
		//       iVar3 = iVar3 + 1;
		//     }
		//     iVar3 = iVar3 >> 1;
		//   }
		//   FUN_00ba3288((float)(int)unaff_s8,(long)unaff_x19 + 0x2f4,0);
		//   FUN_00ba3298((float)(int)((float)iVar3 + fVar5 * -0.5),(long)unaff_x19 + 0x2f4,0);
		//   return;
		// }
	}

	// RVA: 0x6EB628
	internal void <LoadScores>b__0(LeaderboardScoreData scoreData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass74_0$$<LoadScores>b__0 @ 0x6EB628
		// // internal void <LoadScores>b__0(LeaderboardScoreData scoreData) { }
		//
		// bool FUN_006eb628(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,float param_4)
		//
		// {
		//   bool bVar1;
		//   int iVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   float fVar5;
		//   float fVar6;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s12;
		//   float unaff_s13;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   float fStack000000000000001c;
		//   ulong in_stack_00000028;
		//
		//   if ((char)unaff_x19[0x57] != '\0') {
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000014 = param_2;
		//     uStack0000000000000018 = param_3;
		//     fStack000000000000001c = param_4;
		//     fVar5 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     uStack0000000000000014 = param_2;
		//     uStack0000000000000018 = param_3;
		//     fStack000000000000001c = param_4;
		//     fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     in_stack_00000028 = 0;
		//     FUN_0074cc70(unaff_s9 - fVar5,unaff_s8 - fVar6,&stack0x00000028,0);
		//     uVar4 = FUN_00ba3464(in_stack_00000028 & 0xffffffff,in_stack_00000028._4_4_,
		//                          (long)unaff_x19 + 700,0);
		//     if ((uVar4 & 1) == 0) {
		//       return false;
		//     }
		//     if (*(float *)((long)unaff_x19 + 0x2cc) <= 0.0) {
		//       return true;
		//     }
		//   }
		//   iVar2 = (**(code **)(*unaff_x20 + 0x168))();
		//   iVar3 = (**(code **)(*unaff_x20 + 0x188))();
		//   fVar5 = -1.0 / (float)iVar3;
		//   bVar1 = false;
		//   if ((((fVar5 == unaff_s12 || fVar5 < unaff_s12 != (NAN(fVar5) || NAN(unaff_s12))) &&
		//        (fVar6 = unaff_s13 / (float)iVar2, 0.0 <= fVar6)) &&
		//       (fVar6 == unaff_s12 || fVar6 < unaff_s12 != (NAN(fVar6) || NAN(unaff_s12)))) && (0.0 <= fVar5)
		//      ) {
		//     FUN_00bad080(fVar6,unaff_s12 - fVar5);
		//     bVar1 = *(float *)((long)unaff_x19 + 0x2cc) <= param_4;
		//   }
		//   return bVar1;
		// }
	}
}
