// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4033 | Namespace: (global) | Type: AndroidHelperFragment.<>c__DisplayClass5_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidHelperFragment.<>c__DisplayClass5_0
{
	// Fields
	public Action<UIStatus> cb; // 0x10

	// Methods

	// RVA: 0x7516AC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass5_0$$.ctor @ 0x7516AC
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007517d0) */
		//
		// undefined8 FUN_007516ac(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   uint *puVar5;
		//   long *unaff_x19;
		//
		//   uVar1 = FUN_00ccb9f4();
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar3 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto LAB_007517c0;
		//         }
		//         uVar4 = uVar4 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_007517c0:
		//     (*(code *)*puVar2)();
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x7537F0
	internal void <ShowAllLeaderboardsUI>b__0(int uiCode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass5_0$$<ShowAllLeaderboardsUI>b__0 @ 0x7537F0
		// // internal void <ShowAllLeaderboardsUI>b__0(int uiCode) { }
		//
		// void FUN_007537f0(void)
		//
		// {
		//   long *unaff_x19;
		//   float fVar1;
		//
		//   fVar1 = (float)thunk_FUN_0053ddf0();
		//   *(bool *)(*(long *)(*unaff_x19 + 0xb8) + 8) = fVar1 == 0.0;
		//   return;
		// }
	}

	// RVA: 0x7538CC
	internal void <ShowAllLeaderboardsUI>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass5_0$$<ShowAllLeaderboardsUI>b__1 @ 0x7538CC
		// // internal void <ShowAllLeaderboardsUI>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_007538cc(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined4 *puVar2;
		//   code *in_x9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined4 uStack000000000000000c;
		//
		//   uVar1 = (*in_x9)();
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   puVar2 = (undefined4 *)FUN_0052cdd0();
		//   uStack000000000000000c = *puVar2;
		//   FUN_009ef610();
		//   *(undefined8 *)(unaff_x19 + 0x10) = uVar1;
		//   return;
		// }
	}
}
