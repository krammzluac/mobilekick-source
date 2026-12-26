// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3807 | Namespace: (global) | Type: League.<>c__DisplayClass19_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class League.<>c__DisplayClass19_0
{
	// Fields
	public Phase phase; // 0x10
	public int team_id; // 0x14

	// Methods

	// RVA: 0x6F35CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c__DisplayClass19_0$$.ctor @ 0x6F35CC
		// // public void .ctor() { }
		//
		// void FUN_006f35cc(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f35cc);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F4E0C
	internal bool <GetGroup>b__0(GroupManager x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c__DisplayClass19_0$$<GetGroup>b__0 @ 0x6F4E0C
		// // internal bool <GetGroup>b__0(GroupManager x) { }
		//
		// undefined8 FUN_006f4e0c(long param_1,long param_2,ulong *param_3)
		//
		// {
		//   ulong uVar1;
		//   int in_w9;
		//   ushort *in_x10;
		//   ulong in_x11;
		//
		//   do {
		//     uVar1 = param_1 - 0x30;
		//     do {
		//       in_w9 = in_w9 + -1;
		//       if (in_w9 < 0) {
		//         if (*(char *)(param_2 + 0x18) == '\0') {
		//           if (-1 < (long)uVar1) goto LAB_006f4e38;
		//         }
		//         else {
		//           uVar1 = -uVar1;
		//           if ((long)uVar1 < 1) {
		// LAB_006f4e38:
		//             *param_3 = uVar1;
		//             return 1;
		//           }
		//         }
		//         return 0;
		//       }
		//       if (in_x11 < uVar1) {
		//         return 0;
		//       }
		//       uVar1 = uVar1 * 10;
		//     } while ((ulong)*in_x10 == 0);
		//     param_1 = uVar1 + *in_x10;
		//     in_x10 = in_x10 + 1;
		//   } while( true );
		// }
	}
}
