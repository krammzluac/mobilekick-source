// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4067 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass6_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass6_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener <>4__this; // 0x10
	public string[] participantIds; // 0x18

	// Methods

	// RVA: 0xA0E840
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass6_0$$.ctor @ 0xA0E840
		// // public void .ctor() { }
		//
		// uint FUN_00a0e840(void)
		//
		// {
		//   byte bVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long unaff_x22;
		//   long *plVar5;
		//
		//   plVar5 = *(long **)(unaff_x22 + 0xbc0);
		//   lVar2 = *plVar5;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *plVar5;
		//   }
		//   lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 8);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_00bd4a18();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar2 + 0x18) <= ((uint)uVar3 & 0xff)) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   bVar1 = *(byte *)(lVar2 + (uVar3 & 0xff) + 0x20);
		//   lVar2 = *(long *)(*(long *)(*plVar5 + 0xb8) + 8);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_00bd4a18();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar2 + 0x18) <= ((uint)uVar3 & 0xff)) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   return ((uint)bVar1 << 0x18 | (uint)*(byte *)(lVar2 + (uVar3 & 0xff) + 0x20) << 0x10) ^ unaff_w19;
		// }
	}

	// RVA: 0xA0EC6C
	internal void <OnPeersDisconnected>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass6_0$$<OnPeersDisconnected>b__0 @ 0xA0EC6C
		// // internal void <OnPeersDisconnected>b__0() { }
		//
		// uint FUN_00a0ec6c(long param_1)
		//
		// {
		//   uint unaff_w19;
		//   int unaff_w21;
		//
		//   return (unaff_w21 << 0x18 | (uint)*(byte *)(param_1 + 0x20) << 0x10) ^ unaff_w19;
		// }
	}
}
