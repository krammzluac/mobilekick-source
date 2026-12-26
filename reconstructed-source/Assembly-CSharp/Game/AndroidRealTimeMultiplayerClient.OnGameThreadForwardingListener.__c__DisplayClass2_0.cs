// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4064 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass2_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass2_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener <>4__this; // 0x10
	public float percent; // 0x18

	// Methods

	// RVA: 0xA0E5CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass2_0$$.ctor @ 0xA0E5CC
		// // public void .ctor() { }
		//
		// void FUN_00a0e5cc(long param_1)
		//
		// {
		//   ulong unaff_x22;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00a0e554. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + (unaff_x22 & 0xffffffff) * 0x10 + 0x128))();
		//   return;
		// }
	}

	// RVA: 0xA0E9F4
	internal void <OnRoomSetupProgress>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.OnGameThreadForwardingListener.<>c__DisplayClass2_0$$<OnRoomSetupProgress>b__0 @ 0xA0E9F4
		// // internal void <OnRoomSetupProgress>b__0() { }
		//
		// int FUN_00a0e9f4(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   uint uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined8 unaff_x19;
		//   undefined8 unaff_x20;
		//   int unaff_w21;
		//   int iVar7;
		//   int iVar8;
		//
		//   if (unaff_w21 < 1) {
		//     unaff_x20 = unaff_x19;
		//   }
		//   iVar3 = FUN_00bd47c8(unaff_x20,0);
		//   puVar2 = PTR_DAT_0142ebc0;
		//   iVar7 = unaff_w21;
		//   if (0 < iVar3) {
		//     iVar8 = 0;
		//     do {
		//       lVar5 = *(long *)puVar2;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar2;
		//       }
		//       lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 8);
		//       uVar4 = FUN_00bd4a18();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= (uVar4 & 0xffff)) {
		//         uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       bVar1 = *(byte *)(lVar5 + (ulong)(uVar4 & 0xffff) + 0x20);
		//       lVar5 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 8);
		//       uVar4 = FUN_00bd4a18();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= (uVar4 & 0xffff)) {
		//         uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       iVar7 = (uint)bVar1 - (uint)*(byte *)(lVar5 + (ulong)(uVar4 & 0xffff) + 0x20);
		//     } while ((iVar7 == 0) && (iVar8 = iVar8 + 1, iVar7 = unaff_w21, iVar8 < iVar3));
		//   }
		//   return iVar7;
		// }
	}
}
