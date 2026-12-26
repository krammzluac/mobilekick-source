// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4127 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass29_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass29_0
{
	// Fields
	public Action<bool, TurnBasedMatch> callback; // 0x10
	public TurnBasedMatch match; // 0x18

	// Methods

	// RVA: 0xA1AB64
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass29_0$$.ctor @ 0xA1AB64
		// // public void .ctor() { }
		//
		// void FUN_00a1ab64(undefined8 *param_1,undefined8 param_2)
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
		//   uVar1 = thunk_FUN_00bd73c0(param_2,*param_1,0);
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

	// RVA: 0xA1F7E8
	internal void <FindEqualVersionMatch>b__0(bool success, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass29_0$$<FindEqualVersionMatch>b__0 @ 0xA1F7E8
		// // internal void <FindEqualVersionMatch>b__0(bool success, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1f7e8(void)
		//
		// {
		//   char in_NG;
		//   char in_OV;
		//   short sVar1;
		//   short sVar2;
		//   int iVar3;
		//   undefined1 *unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w25;
		//   int unaff_w26;
		//   int unaff_w27;
		//
		//   do {
		//     if (in_NG != in_OV) {
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       sVar1 = FUN_00bd4a18();
		//       unaff_w27 = unaff_w23;
		//       if (0x7e < (ushort)(sVar1 - 1U)) goto LAB_00a1f8c0;
		//     }
		//     if (unaff_w26 < unaff_w20 + unaff_w23) {
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       sVar1 = FUN_00bd4a18();
		//       unaff_w26 = unaff_w20 + unaff_w23;
		//       if (0x7e < (ushort)(sVar1 - 1U)) {
		// LAB_00a1f8c0:
		//         *unaff_x19 = 1;
		//         return -1;
		//       }
		//     }
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_00bd4a18();
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar2 = FUN_00bd4a18();
		//     unaff_w23 = unaff_w23 + 1;
		//     if (sVar1 != sVar2) {
		//       unaff_w20 = unaff_w20 + 1;
		//       if (unaff_w25 <= unaff_w20) {
		//         return -1;
		//       }
		//       unaff_w23 = 0;
		//     }
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_00bd47c8();
		//     if (iVar3 <= unaff_w23) {
		//       return unaff_w20;
		//     }
		//     in_OV = SBORROW4(unaff_w27,unaff_w23);
		//     in_NG = unaff_w27 - unaff_w23 < 0;
		//   } while( true );
		// }
	}
}
