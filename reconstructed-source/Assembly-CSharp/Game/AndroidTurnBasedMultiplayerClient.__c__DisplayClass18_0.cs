// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4117 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass18_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass18_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public byte[] data; // 0x18
	public string pendingParticipantId; // 0x20
	public Action<bool> callback; // 0x28
	public Action<AndroidJavaObject> <>9__1; // 0x30
	public Action<AndroidJavaObject> <>9__2; // 0x38

	// Methods

	// RVA: 0xA19F04
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass18_0$$.ctor @ 0xA19F04
		// // public void .ctor() { }
		//
		// int FUN_00a19f04(int param_1)
		//
		// {
		//   int in_w8;
		//
		//   if (param_1 == in_w8) {
		//     return 0xffe8;
		//   }
		//   if (param_1 == 0x25a0) {
		//     return 0xffed;
		//   }
		//   if (param_1 == 0x25cb) {
		//     param_1 = 0xffee;
		//   }
		//   return param_1;
		// }
	}

	// RVA: 0xA1C7A8
	internal void <TakeTurn>b__0(Participant pendingParticipant, TurnBasedMatch foundMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass18_0$$<TakeTurn>b__0 @ 0xA1C7A8
		// // internal void <TakeTurn>b__0(Participant pendingParticipant, TurnBasedMatch foundMatch) { }
		//
		// int FUN_00a1c7a8(long param_1)
		//
		// {
		//   uint uVar1;
		//   bool bVar2;
		//   uint uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   int iVar6;
		//   int iVar7;
		//   int unaff_w19;
		//   undefined4 unaff_w21;
		//   undefined4 unaff_w22;
		//   long *unaff_x23;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_00a1be04(unaff_w22,unaff_w21);
		//   lVar5 = *unaff_x23;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar3 = FUN_00a1bb50();
		//   if (4 < (uVar3 & 7) - 2) {
		//     return unaff_w19;
		//   }
		//   uVar1 = unaff_w19 - 0x3041;
		//   switch(uVar3 & 7) {
		//   case 2:
		//     if ((uVar4 & 1) != 0) {
		//       return 0xff71;
		//     }
		//     if ((uVar1 & 0xffff) < 0x54) {
		//       return 0x3042;
		//     }
		//     return 0x30a2;
		//   case 3:
		//     iVar7 = 0x3044;
		//     if (0x53 < (uVar1 & 0xffff)) {
		//       iVar7 = 0x30a4;
		//     }
		//     bVar2 = (uVar4 & 1) == 0;
		//     iVar6 = 0xff72;
		//     break;
		//   case 4:
		//     iVar7 = 0x3046;
		//     if (0x53 < (uVar1 & 0xffff)) {
		//       iVar7 = 0x30a6;
		//     }
		//     bVar2 = (uVar4 & 1) == 0;
		//     iVar6 = 0xff73;
		//     break;
		//   case 5:
		//     iVar7 = 0x3048;
		//     if (0x53 < (uVar1 & 0xffff)) {
		//       iVar7 = 0x30a8;
		//     }
		//     bVar2 = (uVar4 & 1) == 0;
		//     iVar6 = 0xff74;
		//     break;
		//   case 6:
		//     iVar7 = 0x304a;
		//     if (0x53 < (uVar1 & 0xffff)) {
		//       iVar7 = 0x30aa;
		//     }
		//     if ((uVar4 & 1) != 0) {
		//       return 0xff75;
		//     }
		//     return iVar7;
		//   }
		//   if (bVar2) {
		//     iVar6 = iVar7;
		//   }
		//   return iVar6;
		// }
	}

	// RVA: 0xA1CAB4
	internal void <TakeTurn>b__1(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass18_0$$<TakeTurn>b__1 @ 0xA1CAB4
		// // internal void <TakeTurn>b__1(AndroidJavaObject turnBasedMatch) { }
		//
		// void FUN_00a1cab4(undefined8 param_1)
		//
		// {
		//   FUN_00bd47c8(param_1,0);
		//   FUN_00a1cae0();
		//   return;
		// }
	}

	// RVA: 0xA1CB18
	internal void <TakeTurn>b__2(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass18_0$$<TakeTurn>b__2 @ 0xA1CB18
		// // internal void <TakeTurn>b__2(AndroidJavaObject exception) { }
		//
		// void FUN_00a1cb18(void)
		//
		// {
		//   long lVar1;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long unaff_x24;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01433338);
		//   *(undefined1 *)(unaff_x20 + 0xfd2) = 1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014285b8);
		//   FUN_006f7784(lVar1,0);
		//   if (lVar1 != 0) {
		//     FUN_00a1cc14(lVar1,unaff_w19,*(undefined4 *)(unaff_x24 + 0x58));
		//     FUN_00a1cddc();
		//     FUN_00a21f04(lVar1);
		//     *(undefined1 *)(lVar1 + 0x82) = 0;
		//     *(undefined8 *)(lVar1 + 0x60) = 0;
		//     *(undefined8 *)(lVar1 + 0x58) = 0;
		//     *(undefined8 *)(lVar1 + 0x70) = 0;
		//     *(undefined8 *)(lVar1 + 0x68) = 0;
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
