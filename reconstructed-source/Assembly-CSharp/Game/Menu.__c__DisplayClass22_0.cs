// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3920 | Namespace: (global) | Type: Menu.<>c__DisplayClass22_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Menu.<>c__DisplayClass22_0
{
	// Fields
	public BaseGUIMenu menu; // 0x10
	public int showMenuId; // 0x18

	// Methods

	// RVA: 0x6F79B0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu.<>c__DisplayClass22_0$$.ctor @ 0x6F79B0
		// // public void .ctor() { }
		//
		// void FUN_006f79b0(ulong param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined4 uVar2;
		//   bool in_ZR;
		//   undefined4 uVar3;
		//   long unaff_x19;
		//
		//   uVar1 = param_1 & 0xffffffff;
		//   if (!in_ZR) {
		//     uVar1 = param_1;
		//   }
		//   *(int *)(unaff_x19 + 0x3c) = (int)uVar1;
		//   *(int *)(unaff_x19 + 0x40) = (int)(uVar1 >> 0x20);
		//   uVar3 = FUN_006f7384();
		//   uVar2 = uVar3;
		//   if (uVar1 == 0) {
		//     uVar2 = 1;
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x30) = uVar3;
		//   *(undefined4 *)(unaff_x19 + 0x38) = uVar2;
		//   return;
		// }
	}

	// RVA: 0x6F8458
	internal void <Show>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu.<>c__DisplayClass22_0$$<Show>b__0 @ 0x6F8458
		// // internal void <Show>b__0(BitControl <p0>) { }
		//
		// void FUN_006f8458(int param_1)
		//
		// {
		//   uint uVar1;
		//   undefined2 uVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int iVar4;
		//   long unaff_x23;
		//   long lVar5;
		//
		//   if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) < *(int *)(unaff_x20 + 0x4c) + param_1) {
		//     FUN_006f8260();
		//   }
		//   if (0 < param_1) {
		//     iVar4 = 0;
		//     do {
		//       uVar1 = *(uint *)(unaff_x20 + 0x4c);
		//       lVar5 = *(long *)(unaff_x20 + 0x18);
		//       *(uint *)(unaff_x20 + 0x4c) = uVar1 + 1;
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00bd4a18();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= uVar1) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       iVar4 = iVar4 + 1;
		//       *(undefined2 *)(lVar5 + (long)(int)uVar1 * 2 + 0x20) = uVar2;
		//     } while (param_1 != iVar4);
		//   }
		//   return;
		// }
	}
}
