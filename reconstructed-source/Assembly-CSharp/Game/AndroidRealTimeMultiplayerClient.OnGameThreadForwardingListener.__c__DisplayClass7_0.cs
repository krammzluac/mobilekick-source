// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4068 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass7_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass7_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener <>4__this; // 0x10
	public bool isReliable; // 0x18
	public string senderId; // 0x20
	public byte[] data; // 0x28

	// Methods

	// RVA: 0xA0E848
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass7_0$$.ctor @ 0xA0E848
		// // public void .ctor() { }
		//
		// uint FUN_00a0e848(long param_1)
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
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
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

	// RVA: 0xA0ED3C
	internal void <OnRealTimeMessageReceived>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass7_0$$<OnRealTimeMessageReceived>b__0 @ 0xA0ED3C
		// // internal void <OnRealTimeMessageReceived>b__0() { }
		//
		// undefined8 FUN_00a0ed3c(int param_1)
		//
		// {
		//   char cVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   int unaff_w21;
		//
		//   if (unaff_w21 == param_1) {
		//     iVar3 = FUN_00a0eb2c();
		//     iVar4 = FUN_00a0eb2c();
		//     if (iVar3 == iVar4) {
		//       FUN_00bd47c8();
		//       puVar2 = PTR_DAT_0142ebc0;
		//       do {
		//         if (unaff_w21 < 1) {
		//           return 1;
		//         }
		//         lVar6 = *(long *)puVar2;
		//         unaff_w21 = unaff_w21 + -1;
		//         if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar6 = *(long *)puVar2;
		//         }
		//         lVar6 = *(long *)(*(long *)(lVar6 + 0xb8) + 8);
		//         uVar5 = FUN_00bd4a18();
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar6 + 0x18) <= (uVar5 & 0xffff)) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         cVar1 = *(char *)(lVar6 + (ulong)(uVar5 & 0xffff) + 0x20);
		//         lVar6 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 8);
		//         uVar5 = FUN_00bd4a18();
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar6 + 0x18) <= (uVar5 & 0xffff)) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//       } while (cVar1 == *(char *)(lVar6 + (ulong)(uVar5 & 0xffff) + 0x20));
		//     }
		//   }
		//   return 0;
		// }
	}
}
