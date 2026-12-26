// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4126 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass28_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass28_0
{
	// Fields
	public string invitationId; // 0x10
	public Action<Invitation> callback; // 0x18

	// Methods

	// RVA: 0xA1AB5C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass28_0$$.ctor @ 0xA1AB5C
		// // public void .ctor() { }
		//
		// void FUN_00a1ab5c(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   undefined8 *unaff_x21;
		//   long *unaff_x25;
		//
		//   uVar1 = thunk_FUN_00bd73c0();
		//   if ((uVar1 & 1) == 0) {
		//     uVar1 = thunk_FUN_00bd73c0();
		//     if ((uVar1 & 1) == 0) goto LAB_00a1abfc;
		//     lVar2 = *unaff_x25;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x25;
		//     }
		//     *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x48) = *unaff_x21;
		//     puVar4 = (undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x68);
		//   }
		//   else {
		//     lVar2 = *unaff_x25;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x25;
		//     }
		//     *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x40) = *unaff_x21;
		//     puVar4 = (undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x60);
		//   }
		//   *puVar4 = *unaff_x20;
		// LAB_00a1abfc:
		//   uVar1 = FUN_00bd76e8();
		//   if ((uVar1 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00a1a220(*(undefined8 *)PTR_DAT_0144d750);
		//     uVar1 = FUN_0093f260(uVar3,0,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar2 = FUN_0093f290(uVar3,0);
		//       lVar5 = *unaff_x25;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//         lVar5 = *unaff_x25;
		//       }
		//       *(long *)(*(long *)(lVar5 + 0xb8) + 0x70) = lVar2 + 5;
		//       *unaff_x19 = *(undefined8 *)(*(long *)(lVar5 + 0xb8) + 0x70);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA1F31C
	internal void <FindInvitationWithId>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass28_0$$<FindInvitationWithId>b__0 @ 0xA1F31C
		// // internal void <FindInvitationWithId>b__0(AndroidJavaObject annotatedData) { }
		//
		// undefined1 FUN_00a1f31c(undefined8 param_1)
		//
		// {
		//   long unaff_x20;
		//   long unaff_x29;
		//   undefined1 uStack0000000000000038;
		//
		//   *(undefined1 *)(unaff_x29 + -0x34) = 0;
		//   uStack0000000000000038 = 0;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00bd47c8();
		//   FUN_00a1dae4(param_1);
		//   return *(undefined1 *)(unaff_x29 + -0x34);
		// }
	}

	// RVA: 0xA1F784
	internal void <FindInvitationWithId>b__1(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass28_0$$<FindInvitationWithId>b__1 @ 0xA1F784
		// // internal void <FindInvitationWithId>b__1(AndroidJavaObject e) { }
		//
		// int FUN_00a1f784(void)
		//
		// {
		//   char in_NG;
		//   bool in_ZR;
		//   char in_OV;
		//   short sVar1;
		//   short sVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined1 *unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//
		//   if (in_ZR || in_NG != in_OV) {
		//     *unaff_x19 = 0;
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_00bd47c8();
		//     iVar3 = (unaff_w20 + unaff_w23 + 1) - iVar3;
		//     if (unaff_w20 < iVar3) {
		//       iVar6 = -1;
		//       iVar7 = -1;
		//       do {
		//         iVar5 = 0;
		//         do {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar4 = FUN_00bd47c8();
		//           if (iVar4 <= iVar5) {
		//             return unaff_w20;
		//           }
		//           if (iVar7 < iVar5) {
		//             if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             sVar1 = FUN_00bd4a18();
		//             iVar7 = iVar5;
		//             if (0x7e < (ushort)(sVar1 - 1U)) goto LAB_00a1f8c0;
		//           }
		//           if (iVar6 < unaff_w20 + iVar5) {
		//             if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             sVar1 = FUN_00bd4a18();
		//             iVar6 = unaff_w20 + iVar5;
		//             if (0x7e < (ushort)(sVar1 - 1U)) {
		// LAB_00a1f8c0:
		//               *unaff_x19 = 1;
		//               return -1;
		//             }
		//           }
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar1 = FUN_00bd4a18();
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar2 = FUN_00bd4a18();
		//           iVar5 = iVar5 + 1;
		//         } while (sVar1 == sVar2);
		//         unaff_w20 = unaff_w20 + 1;
		//         if (iVar3 <= unaff_w20) {
		//           return -1;
		//         }
		//       } while( true );
		//     }
		//   }
		//   return -1;
		// }
	}
}
