// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4113 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass12_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass12_0
{
	// Fields
	public string matchId; // 0x10
	public Action<bool, AndroidJavaObject> callback; // 0x18

	// Methods

	// RVA: 0xA194F4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass12_0$$.ctor @ 0xA194F4
		// // public void .ctor() { }
		//
		// void FUN_00a194f4(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   long unaff_x22;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 *in_stack_00000010;
		//   undefined8 *in_stack_00000018;
		//   long in_stack_00000020;
		//
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3e048();
		//   puVar1 = PTR_DAT_01444bc0;
		//   lVar2 = *(long *)PTR_DAT_01444bc0;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   puVar3 = *(undefined8 **)(lVar2 + 0xb8);
		//   lVar4 = puVar3[1];
		//   if (lVar4 == 0) {
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       puVar3 = *(undefined8 **)(*(long *)puVar1 + 0xb8);
		//     }
		//     uVar5 = *puVar3;
		//     lVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01443458);
		//     FUN_00e69ba8(lVar4,uVar5,*(undefined8 *)PTR_DAT_0142cfb8,*(undefined8 *)PTR_DAT_0144d658);
		//     *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = lVar4;
		//   }
		//   if (in_stack_00000020 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3e17c(in_stack_00000020,lVar4,*(undefined8 *)PTR_DAT_0142af70);
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_00e3e1ec();
		//   *in_stack_00000018 = uVar5;
		//   if (in_stack_00000020 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_00e3e1ec(in_stack_00000020,*(undefined8 *)PTR_DAT_014294c8);
		//   *in_stack_00000010 = uVar5;
		//   return;
		// }
	}

	// RVA: 0xA1B7CC
	internal void <GetMatchAndroidJavaObject>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass12_0$$<GetMatchAndroidJavaObject>b__0 @ 0xA1B7CC
		// // internal void <GetMatchAndroidJavaObject>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_00a1b7cc(long param_1)
		//
		// {
		//   ushort uVar1;
		//   ushort uVar2;
		//   undefined8 uVar3;
		//   uint in_w8;
		//   long unaff_x19;
		//   uint uVar4;
		//   long *unaff_x20;
		//   long lVar5;
		//   long lVar6;
		//   uint uVar7;
		//   long lVar8;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x20;
		//   }
		//   lVar5 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = *(long *)(lVar5 + 0x20);
		//   uVar4 = 0;
		//   while( true ) {
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(lVar5 + 0x18) <= (int)uVar4) {
		//       return;
		//     }
		//     if (*(uint *)(lVar5 + 0x18) <= uVar4) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar6 = *(long *)(lVar5 + (long)(int)uVar4 * 8 + 0x20);
		//     if (lVar6 == 0) break;
		//     if (*(long *)(lVar6 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (1 < *(int *)(*(long *)(lVar6 + 0x18) + 0x18)) {
		//       lVar6 = *(long *)(lVar6 + 0x18);
		//       uVar7 = 0;
		//       while( true ) {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((int)*(uint *)(lVar6 + 0x18) <= (int)uVar7) break;
		//         if (*(uint *)(lVar6 + 0x18) <= uVar7) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar8 = *(long *)(unaff_x19 + 0x30);
		//         uVar1 = *(ushort *)(lVar6 + (long)(int)uVar7 * 2 + 0x20);
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uVar1 >> 3;
		//         if (*(uint *)(lVar8 + 0x18) <= (uint)uVar2) {
		//           uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar8 = lVar8 + (ulong)uVar2;
		//         uVar7 = uVar7 + 1;
		//         *(byte *)(lVar8 + 0x20) = (byte)(1 << ((ulong)uVar1 & 7)) | *(byte *)(lVar8 + 0x20);
		//       }
		//     }
		//     uVar4 = uVar4 + 1;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA1B9C0
	internal void <GetMatchAndroidJavaObject>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass12_0$$<GetMatchAndroidJavaObject>b__1 @ 0xA1B9C0
		// // internal void <GetMatchAndroidJavaObject>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a1b9c0(long *param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//
		//   lVar1 = *param_1;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//   }
		//   FUN_00a1a6c4(param_2);
		//   return;
		// }
	}
}
