// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4163 | Namespace: GooglePlayGames.BasicApi | Type: CommonTypesUtil
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class CommonTypesUtil
{
	// Methods

	// RVA: 0xA23244
	public static bool StatusIsSuccess(ResponseStatus status) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CommonTypesUtil$$StatusIsSuccess @ 0xA23244
		// // public static bool StatusIsSuccess(ResponseStatus status) { }
		//
		// void FUN_00a23244(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}

	// RVA: 0xA23250
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CommonTypesUtil$$.ctor @ 0xA23250
		// // public void .ctor() { }
		//
		// long FUN_00a23250(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   uint uVar3;
		//   undefined8 uVar4;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong uVar5;
		//   int unaff_w24;
		//   ulong unaff_x25;
		//   long in_stack_00000008;
		//
		//   while( true ) {
		//     uVar3 = (int)unaff_x19 + 1;
		//     uVar5 = (ulong)uVar3;
		//     *(int *)(unaff_x20 + unaff_x19 * 4 + 0x20) = unaff_w24;
		//     if (((uint)unaff_x25 <= uVar3) || (unaff_w24 != 0)) break;
		//     if (*(uint *)(unaff_x21 + 0x18) <= uVar3) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     unaff_w24 = *(int *)(unaff_x21 + uVar5 * 4 + 0x20) + 1;
		//     unaff_x19 = uVar5;
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar3) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   if (unaff_w24 == 0) {
		//     if (*(uint *)(unaff_x20 + 0x18) <= uVar3) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     *(undefined4 *)(unaff_x20 + uVar5 * 4 + 0x20) = 1;
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     *(int *)(in_stack_00000008 + 0x10) = (int)unaff_x19 + 2;
		//   }
		//   else {
		//     if (uVar3 < (uint)unaff_x25) {
		//       uVar5 = (ulong)uVar3;
		//       do {
		//         if (*(uint *)(unaff_x21 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar1 = uVar5 * 4;
		//         if (*(uint *)(unaff_x20 + 0x18) <= uVar5) {
		//           uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,0);
		//         }
		//         lVar2 = uVar5 * 4;
		//         uVar5 = uVar5 + 1;
		//         *(undefined4 *)(unaff_x20 + lVar2 + 0x20) = *(undefined4 *)(unaff_x21 + lVar1 + 0x20);
		//       } while (unaff_x25 != uVar5);
		//     }
		//     if (in_stack_00000008 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a22cdc(in_stack_00000008);
		//   }
		//   return in_stack_00000008;
		// }
	}
}
}
