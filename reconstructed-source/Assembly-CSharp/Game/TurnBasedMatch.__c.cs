// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4216 | Namespace: (global) | Type: TurnBasedMatch.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class TurnBasedMatch.<>c
{
	// Fields
	public static readonly TurnBasedMatch.<>c <>9; // 0x0
	public static Func<Participant, string> <>9__47_0; // 0x8

	// Methods

	// RVA: 0xA25D1C
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch.<>c$$.cctor @ 0xA25D1C
		// // private static void .cctor() { }
		//
		// undefined8 FUN_00a25d1c(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   int in_w8;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined8 uVar4;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a22ffc();
		//   if ((uVar1 & 1) == 0) {
		//     uVar4 = *(undefined8 *)PTR_DAT_01449cd8;
		//     uVar2 = thunk_FUN_0052cc84(*unaff_x24);
		//     FUN_00a225f0();
		//     while( true ) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar1 = FUN_00a25964(uVar2,0);
		//       if ((uVar1 & 1) == 0) break;
		//       FUN_00a25e6c(uVar2,unaff_w20);
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000008._4_2_ = FUN_00bd4a18();
		//       uVar3 = FUN_00a473ec((long)&stack0x00000008 + 4,0);
		//       uVar4 = FUN_00bdc26c(uVar3,uVar4,0);
		//     }
		//   }
		//   else {
		//     uVar4 = *(undefined8 *)PTR_DAT_01429498;
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0xA25D80
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch.<>c$$.ctor @ 0xA25D80
		// // public void .ctor() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA25D88
	internal string <ToString>b__47_0(Participant p) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] TurnBasedMatch.<>c$$<ToString>b__47_0 @ 0xA25D88
		// // internal string <ToString>b__47_0(Participant p) { }
		//
		// undefined8 FUN_00a25d88(void)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined8 unaff_x22;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     in_stack_00000008._4_2_ = FUN_00bd4a18();
		//     uVar1 = FUN_00a473ec((long)&stack0x00000008 + 4,0);
		//     unaff_x22 = FUN_00bdc26c(uVar1,unaff_x22,0);
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_00a25964();
		//     if ((uVar2 & 1) == 0) break;
		//     FUN_00a25e6c();
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   return unaff_x22;
		// }
	}
}
