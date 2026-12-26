// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4146 | Namespace: GooglePlayGames.OurUtils | Type: Misc
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.OurUtils
{
public static class Misc
{
	// Methods

	// RVA: 0x6E0E44
	public static bool BuffersAreIdentical(byte[] a, byte[] b) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Misc$$BuffersAreIdentical @ 0x6E0E44
		// // public static bool BuffersAreIdentical(byte[] a, byte[] b) { }
		//
		// void FUN_006e0e44(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long unaff_x19;
		//
		//   FUN_007152f4();
		//   lVar2 = FUN_0070ed34(0);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = FUN_0070e520(lVar2,0);
		//   if (iVar1 == 3) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = FUN_00711f98(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar2 = FUN_0071523c(lVar2,0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar3 = FUN_00715308(lVar2,0);
		//     if ((uVar3 & 1) != 0) {
		//       FUN_00715310();
		//       FUN_007152f4();
		//       FUN_007152ec();
		//     }
		//   }
		//   if (unaff_x19 != 0) {
		//     FUN_007110b0();
		//     thunk_FUN_00725eb0(0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E0F08
	public static byte[] GetSubsetBytes(byte[] array, int offset, int length) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Misc$$GetSubsetBytes @ 0x6E0F08
		// // public static byte[] GetSubsetBytes(byte[] array, int offset, int length) { }
		//
		// void switchD_006e0d30::caseD_3(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   int unaff_w24;
		//
		//   iVar1 = thunk_FUN_00725e58(0);
		//   if (iVar1 == unaff_w24) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = FUN_0070ecbc();
		//     lVar3 = FUN_0070ed34(0);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar3,0);
		//     if ((uVar2 & 1) == 0) {
		//       FUN_007153e4();
		//     }
		//     else {
		//       FUN_007151b4();
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007110b0();
		//   }
		//   thunk_FUN_00725eb0(0);
		//   return;
		// }
	}

	// RVA: -1
	public static T CheckNotNull<T>(T value) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	public static T CheckNotNull<T>(T value, string paramName) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}
}
}
