// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4109 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_1
{
	// Fields
	public UIStatus status; // 0x10
	public AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0xA20DD4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_1$$.ctor @ 0xA20DD4
		// // public void .ctor() { }
		//
		// int FUN_00a20dd4(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   int unaff_w19;
		//   int unaff_w25;
		//   undefined8 uVar3;
		//   long unaff_x29;
		//   undefined8 uStack0000000000000000;
		//   int iStack000000000000001c;
		//
		//   if (unaff_w25 < unaff_w19) {
		//     uVar3 = *(undefined8 *)(unaff_x29 + 0x10);
		//     iStack000000000000001c = unaff_w19;
		//     do {
		//       iVar1 = iStack000000000000001c;
		//       uStack0000000000000000 = uVar3;
		//       uVar2 = FUN_00a20e48();
		//       if ((uVar2 & 1) != 0) {
		//         return iVar1;
		//       }
		//     } while (unaff_w25 < iStack000000000000001c);
		//   }
		//   return -1;
		// }
	}

	// RVA: 0xA20EC8
	internal void <CreateWithInvitationScreen>b__1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_1$$<CreateWithInvitationScreen>b__1 @ 0xA20EC8
		// // internal void <CreateWithInvitationScreen>b__1() { }
		//
		// undefined8 FUN_00a20ec8(void)
		//
		// {
		//   byte bVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   uint in_w8;
		//   long lVar5;
		//   uint uVar6;
		//   long in_x9;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   int *unaff_x23;
		//   long unaff_x26;
		//
		//   uVar3 = 1;
		//   if ((1 << (ulong)(unaff_w19 & 7) & (uint)*(byte *)(in_x9 + (ulong)(unaff_w19 >> 3 & 0x1fff))) == 0
		//      ) {
		//     if (((in_w8 < 0x80) && (*(long *)(unaff_x20 + 8) != 0)) &&
		//        ((1 << (ulong)(unaff_w19 & 7) &
		//         (uint)*(byte *)(*(long *)(unaff_x20 + 8) + (ulong)(unaff_w19 >> 3 & 0x1fff))) != 0)) {
		//       uVar3 = 0;
		//       *unaff_x23 = *unaff_x23 + -1;
		//     }
		//     else {
		//       if (unaff_x26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00bd4a18();
		//       iVar2 = FUN_00a1c5d0();
		//       uVar4 = FUN_00a216f4();
		//       if ((uVar4 & 1) == 0) {
		//         lVar5 = *(long *)(unaff_x20 + 8);
		//         if (lVar5 == 0) {
		//           return 0;
		//         }
		//         if (iVar2 != 0) {
		//           return 0;
		//         }
		//         if (0x7f < (unaff_w19 & 0xffff)) {
		//           return 0;
		//         }
		//         uVar6 = unaff_w19 >> 3 & 0x1fff;
		//         bVar1 = *(byte *)(lVar5 + (ulong)uVar6);
		//         uVar3 = 0;
		//       }
		//       else {
		//         lVar5 = *(long *)(unaff_x20 + 0x10);
		//         if (lVar5 == 0) {
		//           return 1;
		//         }
		//         if (iVar2 != 0) {
		//           return 1;
		//         }
		//         if (0x7f < (unaff_w19 & 0xffff)) {
		//           return 1;
		//         }
		//         uVar6 = unaff_w19 >> 3 & 0x1fff;
		//         bVar1 = *(byte *)(lVar5 + (ulong)uVar6);
		//         uVar3 = 1;
		//       }
		//       *(byte *)(lVar5 + (ulong)uVar6) = (byte)(1 << (ulong)(unaff_w19 & 7)) | bVar1;
		//     }
		//   }
		//   return uVar3;
		// }
	}
}
