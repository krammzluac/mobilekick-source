// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3918 | Namespace: (global) | Type: Loading.<>c__DisplayClass8_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Loading.<>c__DisplayClass8_0
{
	// Fields
	public float time; // 0x10
	public NotifyEvent callback; // 0x18
	public bool afterClose; // 0x20

	// Methods

	// RVA: 0x6F6C78
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Loading.<>c__DisplayClass8_0$$.ctor @ 0x6F6C78
		// // public void .ctor() { }
		//
		// void FUN_006f6c78(long param_1)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x710));
		//   *(undefined1 *)(unaff_x19 + 0xb89) = 1;
		//   lVar1 = *(long *)(*(long *)PTR_DAT_0143fe00 + 0xb8);
		//   FUN_0055672c(lVar1,lVar1 + 8,lVar1 + 0x10,lVar1 + 0x18,lVar1 + 0x20,lVar1 + 0x28);
		//   return;
		// }
	}

	// RVA: 0x6F6E50
	internal void <Show>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Loading.<>c__DisplayClass8_0$$<Show>b__0 @ 0x6F6E50
		// // internal void <Show>b__0(BitControl <p0>) { }
		//
		// uint FUN_006f6e50(long param_1)
		//
		// {
		//   uint in_w8;
		//   long lVar1;
		//   int unaff_w19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x21;
		//   }
		//   lVar1 = *(long *)(*(long *)(param_1 + 0xb8) + 0x28);
		//   return *(uint *)(lVar1 + (long)(unaff_w19 + unaff_w20 * -100) * 4) |
		//          *(int *)(lVar1 + (long)unaff_w20 * 4) << 8;
		// }
	}

	// RVA: 0x6F6EFC
	internal void <Show>b__1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Loading.<>c__DisplayClass8_0$$<Show>b__1 @ 0x6F6EFC
		// // internal void <Show>b__1(BitControl <p0>) { }
		//
		// uint FUN_006f6efc(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   int in_w8;
		//   uint unaff_w19;
		//   uint uVar3;
		//
		//   if ((int)unaff_w19 < in_w8) {
		//     uVar3 = 0;
		//   }
		//   else {
		//     uVar3 = unaff_w19 / 10000;
		//     unaff_w19 = unaff_w19 % 10000;
		//     if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     iVar1 = FUN_006f6df4(uVar3);
		//     uVar3 = iVar1 << 0x10;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143fe00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143fe00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_006f6df4(unaff_w19);
		//   return uVar2 | uVar3;
		// }
	}
}
