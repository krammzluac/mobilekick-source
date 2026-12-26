// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4017 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass49_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass49_0
{
	// Fields
	public AndroidClient <>4__this; // 0x10
	public Action<AndroidJavaObject> callback; // 0x18

	// Methods

	// RVA: 0x747F20
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass49_0$$.ctor @ 0x747F20
		// // public void .ctor() { }
		//
		// long FUN_00747f20(long *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_007cda44(param_1,0);
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (param_1 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(param_1,lVar3);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_1 + 0x40),lVar3);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x74F45C
	internal void <AddOnFailureListenerWithSignOut>b__0(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass49_0$$<AddOnFailureListenerWithSignOut>b__0 @ 0x74F45C
		// // internal void <AddOnFailureListenerWithSignOut>b__0(AndroidJavaObject exception) { }
		//
		// void FUN_0074f45c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(long *)(unaff_x20 + 0x10) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = FUN_00c2196c(*(long *)(unaff_x20 + 0x10),0);
		//   lVar2 = *(long *)PTR_DAT_014536e8;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   FUN_00c23b30(unaff_w19,uVar1,0);
		//   return;
		// }
	}
}
