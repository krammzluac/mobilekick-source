// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3994 | Namespace: GooglePlayGames | Type: NearbyConnectionClientFactory
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public static class NearbyConnectionClientFactory
{
	// Methods

	// RVA: 0x6E00A4
	public static void Create(Action<INearbyConnectionClient> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyConnectionClientFactory$$Create @ 0x6E00A4
		// // public static void Create(Action<INearbyConnectionClient> callback) { }
		//
		// void FUN_006e00a4(long param_1,undefined8 param_2)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   undefined8 *unaff_x21;
		//
		//   FUN_00a94e00(param_2,**(undefined8 **)(param_1 + 0x3b8),0,0);
		//   *(undefined8 *)(unaff_x19 + 0x3a8) = param_2;
		//   plVar1 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01461498,1);
		//   lVar2 = thunk_FUN_0052cc84(*unaff_x21);
		//   FUN_00a94e00(lVar2,*(undefined8 *)PTR_DAT_01445ad0,0,0);
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar2 != 0) && (lVar3 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar1[3] != 0) {
		//     plVar1[4] = lVar2;
		//     *(long **)(unaff_x19 + 0x3b0) = plVar1;
		//     FUN_006ded84();
		//     return;
		//   }
		//   uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,0);
		// }
	}
}
}
