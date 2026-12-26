// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4107 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass6_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass6_0
{
	// Fields
	public Action<bool, TurnBasedMatch> callback; // 0x10

	// Methods

	// RVA: 0xA18658
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass6_0$$.ctor @ 0xA18658
		// // public void .ctor() { }
		//
		// void FUN_00a18658(void)
		//
		// {
		//   long unaff_x20;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00bd1804(*(undefined8 *)(unaff_x20 + 0x30),*(undefined8 *)PTR_DAT_01458240);
		//   return;
		// }
	}

	// RVA: 0xA1FDC4
	internal void <CreateWithInvitationScreen>b__0(UIStatus status, TurnBasedMatch match) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass6_0$$<CreateWithInvitationScreen>b__0 @ 0xA1FDC4
		// // internal void <CreateWithInvitationScreen>b__0(UIStatus status, TurnBasedMatch match) { }
		//
		// int FUN_00a1fdc4(undefined1 param_1)
		//
		// {
		//   undefined1 uVar1;
		//   char cVar2;
		//   char cVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   int iVar7;
		//   int iVar8;
		//   long unaff_x19;
		//   long unaff_x21;
		//   uint unaff_w22;
		//   int unaff_w25;
		//   int unaff_w26;
		//   int unaff_w27;
		//   undefined4 unaff_w28;
		//   long in_stack_00000028;
		//   int iStack0000000000000034;
		//
		//   *(undefined1 *)(unaff_x21 + 1) = param_1;
		//   if ((unaff_w22 >> 1 & 1) == 0) {
		//     uVar1 = FUN_00a1bc08();
		//     *(undefined1 *)(in_stack_00000028 + 2) = uVar1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a19bf4(unaff_w28);
		//   *(undefined1 *)(in_stack_00000028 + 3) = uVar1;
		//   iStack0000000000000034 = 0;
		//   while( true ) {
		//     unaff_w27 = unaff_w27 + 1;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = FUN_00bd47c8();
		//     if (iVar4 <= unaff_w27) break;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     cVar3 = FUN_00a1ba98();
		//     if (cVar3 != '\x01') break;
		//     cVar3 = *(char *)(in_stack_00000028 + 2);
		//     if (cVar3 == '\0') {
		//       cVar3 = '\x02';
		//       *(undefined1 *)(in_stack_00000028 + 2) = 2;
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     cVar2 = FUN_00a1bc08();
		//     *(char *)(in_stack_00000028 + 2) = cVar2 + cVar3;
		//   }
		//   do {
		//     if (iStack0000000000000034 == 0) {
		//       do {
		//         if (unaff_w25 + unaff_w26 <= unaff_w25) {
		//           iVar4 = -1;
		//           break;
		//         }
		//         uVar5 = FUN_00a202f0();
		//         iVar4 = unaff_w25;
		//       } while ((uVar5 & 1) == 0);
		//     }
		//     else {
		//       iVar4 = FUN_00a1fadc();
		//     }
		//     if (iVar4 < 0) {
		//       return -1;
		//     }
		//     uVar5 = FUN_00a1f2e8();
		//     if ((uVar5 & 1) != 0) {
		//       return iVar4;
		//     }
		//     lVar6 = FUN_00a1be8c();
		//     if (lVar6 == 0) {
		//       iVar8 = 1;
		//       iVar7 = 1;
		//     }
		//     else {
		//       lVar6 = *(long *)(lVar6 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar7 = *(int *)(lVar6 + 0x18);
		//       iVar8 = *(int *)(lVar6 + 0x18);
		//     }
		//     unaff_w26 = ((unaff_w25 - iVar4) + unaff_w26) - iVar8;
		//     unaff_w25 = iVar7 + iVar4;
		//     if (unaff_w26 < 1) {
		//       return -1;
		//     }
		//   } while( true );
		// }
	}
}
