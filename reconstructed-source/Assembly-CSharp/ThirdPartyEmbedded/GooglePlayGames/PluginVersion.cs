// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3997 | Namespace: GooglePlayGames | Type: PluginVersion
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public class PluginVersion
{
	// Fields
	public const int VersionInt = 4105;
	public const string VersionString = "0.10.09";
	public const string VersionKey = "01009";

	// Methods

	// RVA: 0x6EC09C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PluginVersion$$.ctor @ 0x6EC09C
		// // public void .ctor() { }
		//
		// void FUN_006ec09c(void)
		//
		// {
		//   undefined1 in_ZR;
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     if ((bool)in_ZR) {
		//       return;
		//     }
		//     plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//     if (plVar1 != (long *)0x0) {
		//       if (*plVar1 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//     }
		//     lVar3 = FUN_0053dd1c();
		//     in_ZR = unaff_x21 == lVar3;
		//     unaff_x21 = lVar3;
		//   } while( true );
		// }
	}
}
}
