// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3808 | Namespace: (global) | Type: League.<>c__DisplayClass20_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class League.<>c__DisplayClass20_0
{
	// Fields
	public Phase phase; // 0x10

	// Methods

	// RVA: 0x6F36B0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c__DisplayClass20_0$$.ctor @ 0x6F36B0
		// // public void .ctor() { }
		//
		// void FUN_006f36b0(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f36b0);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F4E64
	internal bool <GetGroups>b__0(GroupManager x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c__DisplayClass20_0$$<GetGroups>b__0 @ 0x6F4E64
		// // internal bool <GetGroups>b__0(GroupManager x) { }
		//
		// undefined8 FUN_006f4e64(long param_1,uint *param_2)
		//
		// {
		//   uint uVar1;
		//   int in_w8;
		//   uint in_w9;
		//   ushort *puVar2;
		//   uint uVar3;
		//
		//   if ((~in_w9 & 3) != 0) {
		//     return 0;
		//   }
		//   puVar2 = *(ushort **)(param_1 + 8);
		//   uVar3 = 0;
		//   while( true ) {
		//     in_w8 = in_w8 + -1;
		//     if (in_w8 < 0) {
		//       *param_2 = uVar3;
		//       return 1;
		//     }
		//     if (0x19999999 < uVar3) break;
		//     uVar1 = uVar3 * 10;
		//     uVar3 = uVar1;
		//     if (*puVar2 != 0) {
		//       uVar3 = (uVar1 + *puVar2) - 0x30;
		//       puVar2 = puVar2 + 1;
		//       if (uVar3 < uVar1) {
		//         return 0;
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}
}
