// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4135 | Namespace: (global) | Type: AndroidVideoClient.OnCaptureOverlayStateListenerProxy.<>c__DisplayClass2_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidVideoClient.OnCaptureOverlayStateListenerProxy.<>c__DisplayClass2_0
{
	// Fields
	public AndroidVideoClient.OnCaptureOverlayStateListenerProxy <>4__this; // 0x10
	public int overlayState; // 0x18

	// Methods

	// RVA: 0xA22AC4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.OnCaptureOverlayStateListenerProxy.<>c__DisplayClass2_0$$.ctor @ 0xA22AC4
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a22c64) */
		//
		// void FUN_00a22ac4(void)
		//
		// {
		//   undefined8 uVar1;
		//   int in_w8;
		//   uint uVar2;
		//   long lVar3;
		//   uint uVar4;
		//   uint *unaff_x21;
		//   long unaff_x26;
		//   long unaff_x27;
		//   undefined8 in_stack_00000038;
		//
		//   if (in_w8 == 2) {
		//     lVar3 = *(long *)(unaff_x27 + 0x18);
		//     if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*unaff_x21 == 0) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if (*unaff_x21 < 2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = *(int *)(unaff_x27 + 0x10) - 1;
		//     uVar4 = (uint)CONCAT11(*(undefined1 *)(unaff_x26 + 0x20),*(undefined1 *)(unaff_x26 + 0x21));
		//     if (*(uint *)(lVar3 + 0x18) <= uVar2) {
		// LAB_00a22bec:
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   else {
		//     if (in_w8 != 1) goto LAB_00a22c04;
		//     lVar3 = *(long *)(unaff_x27 + 0x18);
		//     if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*unaff_x21 == 0) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     uVar4 = (uint)*(byte *)(unaff_x26 + 0x20);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = *(int *)(unaff_x27 + 0x10) - 1;
		//     if (*(uint *)(lVar3 + 0x18) <= uVar2) goto LAB_00a22bec;
		//   }
		//   *(uint *)(lVar3 + (long)(int)uVar2 * 4 + 0x20) = uVar4;
		// LAB_00a22c04:
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA22ADC
	internal void <onCaptureOverlayStateChanged>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.OnCaptureOverlayStateListenerProxy.<>c__DisplayClass2_0$$<onCaptureOverlayStateChanged>b__0 @ 0xA22ADC
		// // internal void <onCaptureOverlayStateChanged>b__0() { }
		//
		// void FUN_00a22adc(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   int *unaff_x21;
		//   int unaff_w22;
		//   long unaff_x26;
		//   undefined8 in_stack_00000038;
		//
		//   if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*unaff_x21 == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_w22 - 1U < *(uint *)(unaff_x19 + 0x18)) {
		//     *(uint *)(unaff_x19 + (long)(int)(unaff_w22 - 1U) * 4 + 0x20) =
		//          (uint)*(byte *)(unaff_x26 + 0x20);
		//     FUN_00a22cdc();
		//     return;
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}
}
