// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3805 | Namespace: (global) | Type: League.<>c__DisplayClass17_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class League.<>c__DisplayClass17_0
{
	// Fields
	public int group_id; // 0x10

	// Methods

	// RVA: 0x6F33CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c__DisplayClass17_0$$.ctor @ 0x6F33CC
		// // public void .ctor() { }
		//
		// void FUN_006f33cc(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f33cc);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F4D68
	internal bool <GetGroup>b__0(GroupManager x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c__DisplayClass17_0$$<GetGroup>b__0 @ 0x6F4D68
		// // internal bool <GetGroup>b__0(GroupManager x) { }
		//
		// undefined8 FUN_006f4d68(long param_1,uint *param_2)
		//
		// {
		//   bool bVar1;
		//   ushort uVar2;
		//   uint in_w8;
		//   int in_w9;
		//   ushort *in_x10;
		//   uint in_w11;
		//
		//   while( true ) {
		//     uVar2 = *in_x10;
		//     in_w8 = in_w8 * 10;
		//     if (uVar2 != 0) {
		//       in_x10 = in_x10 + 1;
		//       in_w8 = (in_w8 + uVar2) - 0x30;
		//     }
		//     in_w9 = in_w9 + -1;
		//     if (in_w9 < 0) break;
		//     if (in_w11 < in_w8) {
		//       return 0;
		//     }
		//   }
		//   if (*(char *)(param_1 + 0x18) == '\0') {
		//     if ((int)in_w8 < 0) {
		//       return 0;
		//     }
		//   }
		//   else {
		//     bVar1 = (int)in_w8 < 0;
		//     in_w8 = -in_w8;
		//     if (bVar1) {
		//       return 0;
		//     }
		//   }
		//   *param_2 = in_w8;
		//   return 1;
		// }
	}
}
