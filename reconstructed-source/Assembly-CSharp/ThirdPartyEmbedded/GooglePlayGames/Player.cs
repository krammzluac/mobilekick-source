// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4211 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: Player
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class Player : PlayGamesUserProfile
{
	// Methods

	// RVA: 0xA1AC10
	internal void .ctor(string displayName, string playerId, string avatarUrl) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Player$$.ctor @ 0xA1AC10
		// // internal void .ctor(string displayName, string playerId, string avatarUrl) { }
		//
		// void FUN_00a1ac10(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long lVar4;
		//   undefined8 *unaff_x19;
		//   long *unaff_x25;
		//
		//   uVar1 = FUN_00bd76e8();
		//   if ((uVar1 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar1 = FUN_0093f260(uVar2,0,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar3 = FUN_0093f290(uVar2,0);
		//       lVar4 = *unaff_x25;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar4 + 0xb8) + 0x70) = lVar3 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar4 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}
}
}
