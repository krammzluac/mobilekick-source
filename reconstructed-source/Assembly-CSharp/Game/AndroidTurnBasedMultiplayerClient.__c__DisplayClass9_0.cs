// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4110 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass9_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass9_0
{
	// Fields
	public Action<Invitation[]> callback; // 0x10

	// Methods

	// RVA: 0xA18C50
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass9_0$$.ctor @ 0xA18C50
		// // public void .ctor() { }
		//
		// int FUN_00a18c50(void)
		//
		// {
		//   int iVar1;
		//   char in_NG;
		//   char in_OV;
		//   undefined8 uVar2;
		//   int unaff_w19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   long lVar3;
		//   long unaff_x23;
		//   long lVar4;
		//   long lVar5;
		//
		//   while (in_NG != in_OV) {
		//     lVar5 = *(long *)(unaff_x20 + 0x10);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = (long)(int)unaff_w21;
		//     if (*(uint *)(lVar5 + 0x18) <= unaff_w21) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (unaff_w19 < *(int *)(lVar5 + lVar3 * unaff_x23 + 0x20)) break;
		//     lVar5 = *(long *)(unaff_x20 + 0x10);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar5 + 0x18) <= unaff_w21) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (unaff_w19 < *(int *)(lVar5 + lVar3 * unaff_x23 + 0x24)) {
		//       lVar5 = *(long *)(unaff_x20 + 0x10);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= unaff_w21) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = *(long *)(unaff_x20 + 0x10);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (unaff_w21 < *(uint *)(lVar4 + 0x18)) {
		//         return (unaff_w19 - *(int *)(lVar5 + lVar3 * 0x14 + 0x20)) +
		//                *(int *)(lVar4 + lVar3 * 0x14 + 0x2c);
		//       }
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_w21 = unaff_w21 + 1;
		//     if (*(long *)(unaff_x20 + 0x10) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar1 = *(int *)(*(long *)(unaff_x20 + 0x10) + 0x18);
		//     in_OV = SBORROW4(unaff_w21,iVar1);
		//     in_NG = (int)(unaff_w21 - iVar1) < 0;
		//   }
		//   return *(int *)(unaff_x20 + 0x1c);
		// }
	}

	// RVA: 0xA20F44
	internal void <GetAllInvitations>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass9_0$$<GetAllInvitations>b__0 @ 0xA20F44
		// // internal void <GetAllInvitations>b__0(AndroidJavaObject annotatedData) { }
		//
		// undefined8 FUN_00a20f44(void)
		//
		// {
		//   byte bVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   uint uVar6;
		//   uint unaff_w19;
		//   long unaff_x20;
		//
		//   FUN_00bd4a18();
		//   iVar2 = FUN_00a1c5d0();
		//   uVar3 = FUN_00a216f4();
		//   if ((uVar3 & 1) == 0) {
		//     lVar5 = *(long *)(unaff_x20 + 8);
		//     if (lVar5 == 0) {
		//       return 0;
		//     }
		//     if (iVar2 != 0) {
		//       return 0;
		//     }
		//     if (0x7f < (unaff_w19 & 0xffff)) {
		//       return 0;
		//     }
		//     uVar6 = unaff_w19 >> 3 & 0x1fff;
		//     bVar1 = *(byte *)(lVar5 + (ulong)uVar6);
		//     uVar4 = 0;
		//   }
		//   else {
		//     lVar5 = *(long *)(unaff_x20 + 0x10);
		//     if (lVar5 == 0) {
		//       return 1;
		//     }
		//     if (iVar2 != 0) {
		//       return 1;
		//     }
		//     if (0x7f < (unaff_w19 & 0xffff)) {
		//       return 1;
		//     }
		//     uVar6 = unaff_w19 >> 3 & 0x1fff;
		//     bVar1 = *(byte *)(lVar5 + (ulong)uVar6);
		//     uVar4 = 1;
		//   }
		//   *(byte *)(lVar5 + (ulong)uVar6) = (byte)(1 << (ulong)(unaff_w19 & 7)) | bVar1;
		//   return uVar4;
		// }
	}

	// RVA: 0xA21490
	internal void <GetAllInvitations>b__1(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass9_0$$<GetAllInvitations>b__1 @ 0xA21490
		// // internal void <GetAllInvitations>b__1(AndroidJavaObject e) { }
		//
		// void FUN_00a21490(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
