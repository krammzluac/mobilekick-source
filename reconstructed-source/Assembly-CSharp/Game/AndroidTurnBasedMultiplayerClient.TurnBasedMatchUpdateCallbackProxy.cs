// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4105 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.TurnBasedMatchUpdateCallbackProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidTurnBasedMultiplayerClient.TurnBasedMatchUpdateCallbackProxy : AndroidJavaProxy
{
	// Fields
	private Action<TurnBasedMatch, bool> mMatchDelegate; // 0x20

	// Methods

	// RVA: 0xA19CE0
	public void .ctor(Action<TurnBasedMatch, bool> matchDelegate) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.TurnBasedMatchUpdateCallbackProxy$$.ctor @ 0xA19CE0
		// // public void .ctor(Action<TurnBasedMatch, bool> matchDelegate) { }
		//
		// bool FUN_00a19ce0(undefined4 *param_1)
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
		//   FUN_004f3238(*param_1);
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

	// RVA: 0xA214F4
	public void onTurnBasedMatchReceived(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.TurnBasedMatchUpdateCallbackProxy$$onTurnBasedMatchReceived @ 0xA214F4
		// // public void onTurnBasedMatchReceived(AndroidJavaObject turnBasedMatch) { }
		//
		// uint FUN_00a214f4(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint in_w8;
		//   uint unaff_w19;
		//   uint unaff_w20;
		//   uint unaff_w21;
		//   int unaff_w22;
		//   ulong unaff_x23;
		//   byte *unaff_x24;
		//   long unaff_x25;
		//
		//   puVar2 = PTR_DAT_01439928;
		//   if ((((in_w8 == *unaff_x24) && (*(byte *)(unaff_x25 + 1) == unaff_x24[1])) &&
		//       (((unaff_w20 >> 1 & 1) != 0 || (*(byte *)(unaff_x25 + 2) == unaff_x24[2])))) &&
		//      (*(byte *)(unaff_x25 + 3) == unaff_x24[3])) {
		//     if ((unaff_x23 & 1) != 0) {
		//       if (-1 < (int)unaff_w19) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if (0x3040 < (unaff_w19 & 0xffff)) {
		//           if ((unaff_w19 + 0x9a & 0xffff) < 0x38) {
		//             return 0;
		//           }
		//           uVar3 = unaff_w19 >> 8 & 0xff;
		//           if (uVar3 < 0x33) {
		//             if (0x309c < (unaff_w19 & 0xffff)) {
		//               if (0x30 < uVar3) {
		//                 if ((unaff_w19 - 0x32d0 & 0xffff) < 0x2f) {
		//                   return 0;
		//                 }
		//                 return 1;
		//               }
		//               if ((unaff_w19 & 0xffff) != 0x30fb) {
		//                 return 0;
		//               }
		//               return 1;
		//             }
		//             if ((unaff_w19 & 0xffff) < 0x3099) {
		//               return 0;
		//             }
		//           }
		//         }
		//       }
		//       return 1;
		//     }
		//     if ((unaff_w22 != 3) || ((unaff_w20 >> 1 & 1) != 0)) {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a1a0c8(unaff_w19);
		//       uVar4 = FUN_00a1a0c8(unaff_w21);
		//       puVar1 = PTR_DAT_01433cb0;
		//       if (((uVar3 ^ uVar4) & 1) == 0) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01433cb0 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01433cb0 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         if (((unaff_w20 >> 1 & 1) != 0) || (unaff_w22 == 0)) {
		//           if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           if (0x53 < (unaff_w19 - 0x3041 & 0xffff) != (unaff_w21 - 0x3041 & 0xffff) < 0x54) {
		//             if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar3 = FUN_00a1be04(unaff_w19 & 0xffff,unaff_w20);
		//             uVar4 = FUN_00a1be04(unaff_w21 & 0xffff,unaff_w20);
		//             return (uVar3 ^ uVar4 ^ 0xffffffff) & 1;
		//           }
		//         }
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA21578
	public void onTurnBasedMatchRemoved(string invitationId) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.TurnBasedMatchUpdateCallbackProxy$$onTurnBasedMatchRemoved @ 0xA21578
		// // public void onTurnBasedMatchRemoved(string invitationId) { }
		//
		// undefined8 FUN_00a21578(void)
		//
		// {
		//   uint uVar1;
		//   bool in_CY;
		//   uint unaff_w19;
		//
		//   if (!in_CY) {
		//     return 0;
		//   }
		//   uVar1 = unaff_w19 >> 8 & 0xff;
		//   if (uVar1 < 0x33) {
		//     if ((unaff_w19 & 0xffff) < 0x309d) {
		//       if ((unaff_w19 & 0xffff) < 0x3099) {
		//         return 0;
		//       }
		//     }
		//     else if (uVar1 < 0x31) {
		//       if ((unaff_w19 & 0xffff) != 0x30fb) {
		//         return 0;
		//       }
		//     }
		//     else if ((unaff_w19 - 0x32d0 & 0xffff) < 0x2f) {
		//       return 0;
		//     }
		//   }
		//   return 1;
		// }
	}
}
