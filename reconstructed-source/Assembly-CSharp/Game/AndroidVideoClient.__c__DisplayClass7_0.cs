// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4138 | Namespace: (global) | Type: AndroidVideoClient.<>c__DisplayClass7_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidVideoClient.<>c__DisplayClass7_0
{
	// Fields
	public Action<ResponseStatus, bool> callback; // 0x10

	// Methods

	// RVA: 0xA21FB0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass7_0$$.ctor @ 0xA21FB0
		// // public void .ctor() { }
		//
		// void FUN_00a21fb0(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}

	// RVA: 0xA22904
	internal void <IsCaptureAvailable>b__0(bool isCaptureAvailable) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass7_0$$<IsCaptureAvailable>b__0 @ 0xA22904
		// // internal void <IsCaptureAvailable>b__0(bool isCaptureAvailable) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a22b98) */
		// /* WARNING: Removing unreachable block (ram,0x00a22a28) */
		// /* WARNING: Removing unreachable block (ram,0x00a229e0) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b68) */
		// /* WARNING: Removing unreachable block (ram,0x00a22c64) */
		// /* WARNING: Removing unreachable block (ram,0x00a22998) */
		//
		// void FUN_00a22904(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   int in_w8;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint *unaff_x21;
		//   long lVar7;
		//   ulong uVar8;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long lVar9;
		//   uint in_stack_00000000;
		//   undefined8 in_stack_00000038;
		//
		//   iVar1 = in_w8 + -1;
		//   if (2 < iVar1) {
		//     lVar7 = 0;
		//     uVar8 = 0;
		//     do {
		//       lVar9 = *(long *)(unaff_x27 + 0x18);
		//       if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar2 = (int)lVar7;
		//       uVar4 = (in_w8 - 4U) + iVar2;
		//       if (*unaff_x21 <= uVar4) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       uVar5 = in_w8 + -3 + iVar2;
		//       if (*unaff_x21 <= uVar5) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       uVar6 = in_w8 + -2 + iVar2;
		//       if (*unaff_x21 <= uVar6) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if ((ulong)*unaff_x21 <= (ulong)(iVar1 + lVar7)) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar9 + 0x18) <= uVar8) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       *(uint *)(lVar9 + uVar8 * 4 + 0x20) =
		//            (uint)*(byte *)(unaff_x26 + (int)uVar4 + 0x20) << 0x18 |
		//            (uint)*(byte *)(unaff_x26 + (int)uVar5 + 0x20) << 0x10 |
		//            (uint)*(byte *)(unaff_x26 + (int)uVar6 + 0x20) << 8 |
		//            (uint)*(byte *)(unaff_x26 + iVar1 + 0x20 + lVar7);
		//       uVar8 = uVar8 + 1;
		//       lVar7 = lVar7 + -4;
		//     } while ((in_w8 - 4U >> 2) + 1 != uVar8);
		//   }
		//   in_stack_00000000 = in_stack_00000000 & 3;
		//   if (in_stack_00000000 == 3) {
		//     lVar7 = *(long *)(unaff_x27 + 0x18);
		//     if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*unaff_x21 == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*unaff_x21 < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*unaff_x21 < 3) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = *(int *)(unaff_x27 + 0x10) - 1;
		//     lVar9 = (long)(int)uVar5;
		//     uVar4 = (uint)*(byte *)(unaff_x26 + 0x20) << 0x10 | (uint)*(byte *)(unaff_x26 + 0x21) << 8 |
		//             (uint)*(byte *)(unaff_x26 + 0x22);
		//     if (*(uint *)(lVar7 + 0x18) <= uVar5) {
		// LAB_00a22bec:
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   else if (in_stack_00000000 == 2) {
		//     lVar7 = *(long *)(unaff_x27 + 0x18);
		//     if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*unaff_x21 == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*unaff_x21 < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = *(int *)(unaff_x27 + 0x10) - 1;
		//     lVar9 = (long)(int)uVar5;
		//     uVar4 = (uint)CONCAT11(*(undefined1 *)(unaff_x26 + 0x20),*(undefined1 *)(unaff_x26 + 0x21));
		//     if (*(uint *)(lVar7 + 0x18) <= uVar5) goto LAB_00a22bec;
		//   }
		//   else {
		//     if (in_stack_00000000 != 1) goto LAB_00a22c04;
		//     lVar7 = *(long *)(unaff_x27 + 0x18);
		//     if (in_stack_00000038._4_4_ != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*unaff_x21 == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     uVar4 = (uint)*(byte *)(unaff_x26 + 0x20);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = *(int *)(unaff_x27 + 0x10) - 1;
		//     lVar9 = (long)(int)uVar5;
		//     if (*(uint *)(lVar7 + 0x18) <= uVar5) goto LAB_00a22bec;
		//   }
		//   *(uint *)(lVar7 + lVar9 * 4 + 0x20) = uVar4;
		// LAB_00a22c04:
		//   FUN_00a22cdc();
		//   return;
		// }
	}

	// RVA: 0xA22978
	internal void <IsCaptureAvailable>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass7_0$$<IsCaptureAvailable>b__1 @ 0xA22978
		// // internal void <IsCaptureAvailable>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a22978(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,0);
		// }
	}
}
