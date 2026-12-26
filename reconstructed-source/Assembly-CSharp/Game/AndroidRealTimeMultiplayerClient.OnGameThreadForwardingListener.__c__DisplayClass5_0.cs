// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4066 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass5_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass5_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener <>4__this; // 0x10
	public string[] participantIds; // 0x18

	// Methods

	// RVA: 0xA0E754
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass5_0$$.ctor @ 0xA0E754
		// // public void .ctor() { }
		//
		// void FUN_00a0e754(void)
		//
		// {
		//   long unaff_x24;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01435cd0);
		//   *(undefined1 *)(unaff_x24 + 0xec7) = 1;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,&stack0x0000002c);
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0xA0EB9C
	internal void <OnPeersConnected>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass5_0$$<OnPeersConnected>b__0 @ 0xA0EB9C
		// // internal void <OnPeersConnected>b__0() { }
		//
		// uint FUN_00a0eb9c(long param_1)
		//
		// {
		//   byte bVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x22;
		//   long lVar4;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x22;
		//   }
		//   lVar4 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00bd4a18();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= ((uint)uVar2 & 0xff)) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   bVar1 = *(byte *)(lVar4 + (uVar2 & 0xff) + 0x20);
		//   lVar4 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 8);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00bd4a18();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar4 + 0x18) <= ((uint)uVar2 & 0xff)) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   return ((uint)bVar1 << 0x18 | (uint)*(byte *)(lVar4 + (uVar2 & 0xff) + 0x20) << 0x10) ^ unaff_w19;
		// }
	}
}
