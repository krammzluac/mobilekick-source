// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4134 | Namespace: (global) | Type: AndroidVideoClient.OnCaptureOverlayStateListenerProxy
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidVideoClient.OnCaptureOverlayStateListenerProxy : AndroidJavaProxy
{
	// Fields
	private CaptureOverlayStateListener mListener; // 0x20

	// Methods

	// RVA: 0xA222D8
	public void .ctor(CaptureOverlayStateListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.OnCaptureOverlayStateListenerProxy$$.ctor @ 0xA222D8
		// // public void .ctor(CaptureOverlayStateListener listener) { }
		//
		// undefined8 FUN_00a222d8(void)
		//
		// {
		//   uint uVar1;
		//   undefined4 uVar2;
		//   undefined *puVar3;
		//   undefined8 uVar4;
		//   int iVar5;
		//   uint in_w8;
		//   uint in_w9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   undefined8 uVar6;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack000000000000003c;
		//
		//   if (in_w9 <= in_w8) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)in_w8 + 0x20) = 0xff;
		//   FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x40),0);
		//   uVar1 = *(int *)(unaff_x19 + 0x70) + unaff_w21;
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar1) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)uVar1 + 0x20) = 0xff;
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar1 + 1) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)(uVar1 + 1) + 0x20) = 1;
		//   iVar5 = *(int *)(unaff_x19 + 0x74);
		//   if (0 < iVar5) {
		//     FUN_009e7d28(*(undefined8 *)(unaff_x19 + 0x48),0);
		//     iVar5 = *(int *)(unaff_x19 + 0x74);
		//   }
		//   puVar3 = PTR_DAT_01421bc0;
		//   uVar1 = iVar5 + uVar1 + 2;
		//   if (*(uint *)(unaff_x20 + 0x18) <= uVar1) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(undefined1 *)(unaff_x20 + (int)uVar1 + 0x20) = 0;
		//   uStack0000000000000034 = *(undefined4 *)(unaff_x19 + 0x58);
		//   uVar6 = *(undefined8 *)(unaff_x19 + 0x50);
		//   uVar2 = *(undefined4 *)(unaff_x19 + 0x78);
		//   uStack000000000000003c = *(undefined4 *)(unaff_x19 + 0x60);
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)puVar3);
		//   FUN_009a1fd0(uVar4,uVar2,uVar6);
		//   return uVar4;
		// }
	}

	// RVA: 0xA229E0
	public void onCaptureOverlayStateChanged(int overlayState) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.OnCaptureOverlayStateListenerProxy$$onCaptureOverlayStateChanged @ 0xA229E0
		// // public void onCaptureOverlayStateChanged(int overlayState) { }
		//
		// void FUN_00a229e0(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA22ACC
	private static VideoCaptureOverlayState FromVideoCaptureOverlayState(int overlayState) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.OnCaptureOverlayStateListenerProxy$$FromVideoCaptureOverlayState @ 0xA22ACC
		// // private static VideoCaptureOverlayState FromVideoCaptureOverlayState(int overlayState) { }
		//
		// void FUN_00a22acc(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   int in_w8;
		//   long lVar3;
		//   int *unaff_x21;
		//   long unaff_x26;
		//   long unaff_x27;
		//   undefined8 in_stack_00000038;
		//
		//   if (in_w8 == 1) {
		//     lVar3 = *(long *)(unaff_x27 + 0x18);
		//     if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*unaff_x21 == 0) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = *(int *)(unaff_x27 + 0x10) - 1;
		//     if (*(uint *)(lVar3 + 0x18) <= uVar1) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     *(uint *)(lVar3 + (long)(int)uVar1 * 4 + 0x20) = (uint)*(byte *)(unaff_x26 + 0x20);
		//   }
		//   FUN_00a22cdc();
		//   return;
		// }
	}
}
