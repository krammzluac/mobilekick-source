// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4116 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass15_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass15_0
{
	// Fields
	public MatchDelegate del; // 0x10

	// Methods

	// RVA: 0xA19CD8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass15_0$$.ctor @ 0xA19CD8
		// // public void .ctor() { }
		//
		// bool FUN_00a19cd8(void)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   int iVar3;
		//   long lVar4;
		//   byte unaff_w19;
		//   int unaff_w20;
		//   long unaff_x21;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_0144b608);
		//   *(undefined1 *)(unaff_x21 + 0xfba) = 1;
		//   if (unaff_w20 == 0) {
		//     bVar2 = true;
		//   }
		//   else {
		//     if ((unaff_w19 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       iVar3 = FUN_00a4a730(unaff_w20,0);
		//       if (iVar3 == 0x1d) {
		//         return true;
		//       }
		//       if (unaff_w20 - 0xd880U < 0x300) {
		//         return true;
		//       }
		//     }
		//     puVar1 = PTR_DAT_01442668;
		//     lVar4 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *(long *)puVar1;
		//     }
		//     if (**(long **)(lVar4 + 0xb8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_00a18b90(**(long **)(lVar4 + 0xb8),unaff_w20);
		//     puVar1 = PTR_DAT_01439928;
		//     if (iVar3 < 0) {
		//       bVar2 = false;
		//     }
		//     else {
		//       lVar4 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *(long *)puVar1;
		//       }
		//       bVar2 = (*(byte *)(*(long *)(*(long *)(lVar4 + 0xb8) + 8) + (long)iVar3) & unaff_w19) != 0;
		//     }
		//   }
		//   return bVar2;
		// }
	}

	// RVA: 0xA1BFE4
	internal void <RegisterMatchDelegate>b__0(TurnBasedMatch turnBasedMatch, bool autoAccept) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass15_0$$<RegisterMatchDelegate>b__0 @ 0xA1BFE4
		// // internal void <RegisterMatchDelegate>b__0(TurnBasedMatch turnBasedMatch, bool autoAccept) { }
		//
		// long FUN_00a1bfe4(void)
		//
		// {
		//   ushort uVar1;
		//   int iVar2;
		//   ushort uVar3;
		//   short sVar4;
		//   undefined8 uVar5;
		//   int in_w8;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   uint unaff_w24;
		//   int unaff_w25;
		//   long lVar6;
		//   uint uVar7;
		//
		//   while( true ) {
		//     if (in_w8 == 0) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     uVar1 = *(ushort *)(unaff_x23 + 0x20);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00bd4a18();
		//     iVar2 = (uint)uVar1 - (uint)uVar3;
		//     if (0 < iVar2) {
		//       return 0;
		//     }
		//     if (-1 < iVar2) {
		//       lVar6 = *(long *)(unaff_x22 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar6 + 0x18) <= unaff_w25) {
		//         if (*(int *)(lVar6 + 0x18) < 1) {
		//           return unaff_x22;
		//         }
		//         uVar7 = 0;
		//         while( true ) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar4 = FUN_00bd4a18();
		//           if (*(uint *)(lVar6 + 0x18) <= uVar7) {
		//             uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar5,0,0);
		//           }
		//           if (sVar4 != *(short *)(lVar6 + (long)(int)uVar7 * 2 + 0x20)) break;
		//           uVar7 = uVar7 + 1;
		//           if (*(int *)(lVar6 + 0x18) <= (int)uVar7) {
		//             return unaff_x22;
		//           }
		//         }
		//       }
		//     }
		//     unaff_w24 = unaff_w24 + 1;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(unaff_x19 + 0x18) <= (int)unaff_w24) break;
		//     if (*(uint *)(unaff_x19 + 0x18) <= unaff_w24) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     unaff_x22 = *(long *)(unaff_x19 + (long)(int)unaff_w24 * 8 + 0x20);
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     unaff_x23 = *(long *)(unaff_x22 + 0x18);
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     in_w8 = *(int *)(unaff_x23 + 0x18);
		//   }
		//   return 0;
		// }
	}
}
