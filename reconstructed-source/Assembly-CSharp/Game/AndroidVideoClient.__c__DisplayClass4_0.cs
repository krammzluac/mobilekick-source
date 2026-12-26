// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4136 | Namespace: (global) | Type: AndroidVideoClient.<>c__DisplayClass4_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidVideoClient.<>c__DisplayClass4_0
{
	// Fields
	public Action<ResponseStatus, VideoCapabilities> callback; // 0x10

	// Methods

	// RVA: 0xA21A38
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass4_0$$.ctor @ 0xA21A38
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a21a38(void)
		//
		// {
		//   char cVar1;
		//   undefined8 uVar2;
		//   int in_w8;
		//   int in_w9;
		//   undefined4 unaff_w19;
		//   ulong unaff_x20;
		//   long unaff_x25;
		//   uint unaff_w26;
		//   char *unaff_x27;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000028;
		//
		//   if (in_w8 == in_w9) {
		//     cVar1 = FUN_00a1bc08();
		//     unaff_x27[2] = cVar1;
		//     if ((unaff_x20 & 1) == 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_00a19bf4(unaff_w19);
		//       unaff_x27[3] = (char)uVar2;
		//       if (*unaff_x27 != '\x01') {
		//         *(undefined4 *)(in_stack_00000018 + 0x28) = unaff_w19;
		//       }
		//       while (in_stack_00000010._4_4_ = in_stack_00000010._4_4_ + 1,
		//             in_stack_00000010._4_4_ < in_stack_00000028._4_4_) {
		//         if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00bd4a18();
		//         uVar2 = FUN_00a1ba98();
		//         if (((uint)uVar2 & 0xff) != 1) break;
		//         if ((unaff_w26 >> 1 & 1) == 0) {
		//           cVar1 = unaff_x27[2];
		//           if (cVar1 == '\0') {
		//             cVar1 = '\x02';
		//             unaff_x27[2] = '\x02';
		//           }
		//           if (unaff_x25 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00bd4a18();
		//           uVar2 = FUN_00a1bc08();
		//           unaff_x27[2] = (char)uVar2 + cVar1;
		//         }
		//       }
		//       uVar2 = FUN_00a21498(uVar2,unaff_w26);
		//       return uVar2;
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA22734
	internal void <GetCaptureCapabilities>b__0(AndroidJavaObject videoCapabilities) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass4_0$$<GetCaptureCapabilities>b__0 @ 0xA22734
		// // internal void <GetCaptureCapabilities>b__0(AndroidJavaObject videoCapabilities) { }
		//
		// void FUN_00a22734(undefined4 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined4 unaff_w21;
		//   uint uVar2;
		//   long unaff_x22;
		//   long lVar3;
		//   ulong uVar4;
		//   long lVar5;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x22 + 0xfe3) = 1;
		//   *(undefined4 *)(unaff_x20 + 0x10) = 1;
		//   FUN_006f7784();
		//   uVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_01441f20,unaff_w21);
		//   uVar2 = 0;
		//   *(undefined8 *)(unaff_x20 + 0x18) = uVar1;
		//   while( true ) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x19 + 0x10) <= uVar2) {
		//       *(uint *)(unaff_x20 + 0x10) = *(uint *)(unaff_x19 + 0x10);
		//       return;
		//     }
		//     lVar5 = *(long *)(unaff_x19 + 0x18);
		//     lVar3 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = (ulong)uVar2;
		//     if (*(uint *)(lVar5 + 0x18) <= uVar2) break;
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar3 + 0x18) <= uVar2) {
		//       uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     uVar2 = uVar2 + 1;
		//     *(undefined4 *)(lVar3 + uVar4 * 4 + 0x20) = *(undefined4 *)(lVar5 + uVar4 * 4 + 0x20);
		//   }
		//   uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA227B4
	internal void <GetCaptureCapabilities>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass4_0$$<GetCaptureCapabilities>b__1 @ 0xA227B4
		// // internal void <GetCaptureCapabilities>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a227b4(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   ulong unaff_x21;
		//   long unaff_x22;
		//   ulong unaff_x23;
		//   undefined4 unaff_w24;
		//   long lVar3;
		//
		//   while( true ) {
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x22 + 0x18) <= (uint)unaff_x21) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     uVar1 = (uint)unaff_x21 + 1;
		//     unaff_x21 = (ulong)uVar1;
		//     *(undefined4 *)(unaff_x22 + unaff_x23 * 4 + 0x20) = unaff_w24;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(unaff_x19 + 0x10) <= uVar1) break;
		//     lVar3 = *(long *)(unaff_x19 + 0x18);
		//     unaff_x22 = *(long *)(unaff_x20 + 0x18);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(uint *)(lVar3 + 0x18) <= uVar1) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_w24 = *(undefined4 *)(lVar3 + unaff_x21 * 4 + 0x20);
		//     unaff_x23 = unaff_x21;
		//   }
		//   *(uint *)(unaff_x20 + 0x10) = *(uint *)(unaff_x19 + 0x10);
		//   return;
		// }
	}
}
