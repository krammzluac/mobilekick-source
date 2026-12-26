// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3950 | Namespace: (global) | Type: Menu_SezonSonu.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Menu_SezonSonu.<>c
{
	// Fields
	public static readonly Menu_SezonSonu.<>c <>9; // 0x0
	public static Action <>9__6_0; // 0x8

	// Methods

	// RVA: 0x54FA5C
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_SezonSonu.<>c$$.cctor @ 0x54FA5C
		// // private static void .cctor() { }
		//
		// void FUN_0054fa5c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x54FAC0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_SezonSonu.<>c$$.ctor @ 0x54FAC0
		// // public void .ctor() { }
		//
		// void * FUN_0054fac0(void *param_1)
		//
		// {
		//   int __prot;
		//   void *pvVar1;
		//   int in_w8;
		//   int in_w9;
		//   size_t unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   __prot = 7;
		//   if (in_w8 == 0) {
		//     __prot = in_w9;
		//   }
		//   pvVar1 = mmap(param_1,unaff_x19,__prot,0x22,-1,0);
		//   if (pvVar1 == (void *)0xffffffffffffffff) {
		//     pvVar1 = (void *)0x0;
		//   }
		//   else {
		//     *(size_t *)(unaff_x21 + 0x2e8) =
		//          (long)pvVar1 + *(long *)(unaff_x20 + 0xac0) + unaff_x19 + -1 &
		//          -*(long *)(unaff_x20 + 0xac0);
		//     if (((ulong)pvVar1 & 0xfff) != 0) {
		//       (*(code *)PTR_FUN_01462778)
		//                 ("GC_unix_get_mem: Memory returned by mmap is not aligned to HBLKSIZE.");
		//                     /* WARNING: Subroutine does not return */
		//       abort();
		//     }
		//   }
		//   return pvVar1;
		// }
	}

	// RVA: 0x54FAC8
	internal void <OnShow>b__6_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_SezonSonu.<>c$$<OnShow>b__6_0 @ 0x54FAC8
		// // internal void <OnShow>b__6_0() { }
		//
		// void * FUN_0054fac8(void *param_1)
		//
		// {
		//   bool in_ZR;
		//   void *pvVar1;
		//   int in_w8;
		//   int in_w9;
		//   size_t unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   if (in_ZR) {
		//     in_w8 = in_w9;
		//   }
		//   pvVar1 = mmap(param_1,unaff_x19,in_w8,0x22,-1,0);
		//   if (pvVar1 == (void *)0xffffffffffffffff) {
		//     pvVar1 = (void *)0x0;
		//   }
		//   else {
		//     *(size_t *)(unaff_x21 + 0x2e8) =
		//          (long)pvVar1 + *(long *)(unaff_x20 + 0xac0) + unaff_x19 + -1 &
		//          -*(long *)(unaff_x20 + 0xac0);
		//     if (((ulong)pvVar1 & 0xfff) != 0) {
		//       (*(code *)PTR_FUN_01462778)
		//                 ("GC_unix_get_mem: Memory returned by mmap is not aligned to HBLKSIZE.");
		//                     /* WARNING: Subroutine does not return */
		//       abort();
		//     }
		//   }
		//   return pvVar1;
		// }
	}
}
