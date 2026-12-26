// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4137 | Namespace: (global) | Type: AndroidVideoClient.<>c__DisplayClass6_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidVideoClient.<>c__DisplayClass6_0
{
	// Fields
	public Action<ResponseStatus, VideoCaptureState> callback; // 0x10

	// Methods

	// RVA: 0xA21CB4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass6_0$$.ctor @ 0xA21CB4
		// // public void .ctor() { }
		//
		// void FUN_00a21cb4(undefined8 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   byte bVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//
		//   uVar3 = FUN_007d4248(*param_1);
		//   bVar2 = thunk_FUN_00bd73c0(uVar3,*(undefined8 *)PTR_DAT_01439cd0,0);
		//   puVar1 = PTR_DAT_01433cb0;
		//   **(byte **)(*(long *)PTR_DAT_01433cb0 + 0xb8) = bVar2 & 1;
		//   if (((*(byte *)(*(long *)PTR_DAT_01450130 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01450130 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_00b62104(0);
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)puVar1);
		//   FUN_00a1b4f0(uVar4,uVar3);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = uVar4;
		//   return;
		// }
	}

	// RVA: 0xA2281C
	internal void <GetCaptureState>b__0(AndroidJavaObject captureState) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass6_0$$<GetCaptureState>b__0 @ 0xA2281C
		// // internal void <GetCaptureState>b__0(AndroidJavaObject captureState) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a22c64) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b98) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b3c) */
		// /* WARNING: Removing unreachable block (ram,0x00a229e0) */
		// /* WARNING: Removing unreachable block (ram,0x00a22998) */
		// /* WARNING: Removing unreachable block (ram,0x00a22a28) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b68) */
		// /* WARNING: Removing unreachable block (ram,0x00a22c38) */
		// /* WARNING: Removing unreachable block (ram,0x00a22ae4) */
		// /* WARNING: Removing unreachable block (ram,0x00a22954) */
		//
		// void FUN_00a2281c(long param_1,long param_2)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   ulong uVar7;
		//   uint uVar8;
		//   ulong *puVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   long lVar12;
		//   int iStack000000000000003c;
		//
		//   if ((DAT_014f0fe4 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01422880);
		//     DAT_014f0fe4 = 1;
		//   }
		//   *(undefined4 *)(param_1 + 0x10) = 1;
		//   FUN_006f7784(param_1,0);
		//   if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((*(long *)(param_2 + 0x18) == 0) &&
		//      (param_2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,1), param_2 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iStack000000000000003c = 0;
		//   puVar9 = (ulong *)(param_2 + 0x18);
		//   *(uint *)(param_1 + 0x10) = *(uint *)puVar9 >> 2;
		//   uVar7 = *puVar9;
		//   iVar1 = *(int *)(param_1 + 0x10);
		//   if ((uVar7 & 3) != 0) {
		//     iVar1 = iVar1 + 1;
		//     *(int *)(param_1 + 0x10) = iVar1;
		//   }
		//   uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_01441f20,iVar1);
		//   *(undefined8 *)(param_1 + 0x18) = uVar3;
		//   if (iStack000000000000003c != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = *(uint *)puVar9;
		//   iVar1 = uVar8 - 1;
		//   if (2 < iVar1) {
		//     lVar10 = 0;
		//     uVar11 = 0;
		//     do {
		//       lVar12 = *(long *)(param_1 + 0x18);
		//       iVar2 = (int)lVar10;
		//       uVar4 = (uVar8 - 4) + iVar2;
		//       if (*(uint *)puVar9 <= uVar4) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       uVar5 = (uVar8 - 3) + iVar2;
		//       if (*(uint *)puVar9 <= uVar5) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       uVar6 = (uVar8 - 2) + iVar2;
		//       if (*(uint *)puVar9 <= uVar6) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if ((ulong)*(uint *)puVar9 <= (ulong)(iVar1 + lVar10)) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar12 + 0x18) <= uVar11) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       *(uint *)(lVar12 + uVar11 * 4 + 0x20) =
		//            (uint)*(byte *)(param_2 + (int)uVar4 + 0x20) << 0x18 |
		//            (uint)*(byte *)(param_2 + (int)uVar5 + 0x20) << 0x10 |
		//            (uint)*(byte *)(param_2 + (int)uVar6 + 0x20) << 8 |
		//            (uint)*(byte *)(param_2 + iVar1 + 0x20 + lVar10);
		//       uVar11 = uVar11 + 1;
		//       lVar10 = lVar10 + -4;
		//     } while ((uVar8 - 4 >> 2) + 1 != uVar11);
		//   }
		//   uVar8 = (uint)uVar7 & 3;
		//   if (uVar8 == 3) {
		//     lVar10 = *(long *)(param_1 + 0x18);
		//     if (*(uint *)puVar9 == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)puVar9 < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)puVar9 < 3) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = *(int *)(param_1 + 0x10) - 1;
		//     lVar12 = (long)(int)uVar4;
		//     uVar8 = (uint)*(byte *)(param_2 + 0x20) << 0x10 | (uint)*(byte *)(param_2 + 0x21) << 8 |
		//             (uint)*(byte *)(param_2 + 0x22);
		//     if (*(uint *)(lVar10 + 0x18) <= uVar4) {
		// LAB_00a22bec:
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   else if (uVar8 == 2) {
		//     lVar10 = *(long *)(param_1 + 0x18);
		//     if (*(uint *)puVar9 == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)puVar9 < 2) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = *(int *)(param_1 + 0x10) - 1;
		//     lVar12 = (long)(int)uVar4;
		//     uVar8 = (uint)CONCAT11(*(undefined1 *)(param_2 + 0x20),*(undefined1 *)(param_2 + 0x21));
		//     if (*(uint *)(lVar10 + 0x18) <= uVar4) goto LAB_00a22bec;
		//   }
		//   else {
		//     if (uVar8 != 1) goto LAB_00a22c04;
		//     lVar10 = *(long *)(param_1 + 0x18);
		//     if (*(uint *)puVar9 == 0) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     uVar8 = (uint)*(byte *)(param_2 + 0x20);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = *(int *)(param_1 + 0x10) - 1;
		//     lVar12 = (long)(int)uVar4;
		//     if (*(uint *)(lVar10 + 0x18) <= uVar4) goto LAB_00a22bec;
		//   }
		//   *(uint *)(lVar10 + lVar12 * 4 + 0x20) = uVar8;
		// LAB_00a22c04:
		//   FUN_00a22cdc(param_1);
		//   return;
		// }
	}

	// RVA: 0xA2289C
	internal void <GetCaptureState>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidVideoClient.<>c__DisplayClass6_0$$<GetCaptureState>b__1 @ 0xA2289C
		// // internal void <GetCaptureState>b__1(AndroidJavaObject exception) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a22c64) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b98) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b3c) */
		// /* WARNING: Removing unreachable block (ram,0x00a229e0) */
		// /* WARNING: Removing unreachable block (ram,0x00a22998) */
		// /* WARNING: Removing unreachable block (ram,0x00a22a28) */
		// /* WARNING: Removing unreachable block (ram,0x00a22b68) */
		// /* WARNING: Removing unreachable block (ram,0x00a22c38) */
		// /* WARNING: Removing unreachable block (ram,0x00a22ae4) */
		// /* WARNING: Removing unreachable block (ram,0x00a22954) */
		//
		// void FUN_00a2289c(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   ulong uVar8;
		//   uint uVar9;
		//   ulong *puVar10;
		//   long lVar11;
		//   ulong uVar12;
		//   long unaff_x27;
		//   long lVar13;
		//   int iStack000000000000003c;
		//
		//   lVar3 = FUN_005331c4();
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iStack000000000000003c = 0;
		//   puVar10 = (ulong *)(lVar3 + 0x18);
		//   *(uint *)(unaff_x27 + 0x10) = *(uint *)puVar10 >> 2;
		//   uVar8 = *puVar10;
		//   iVar1 = *(int *)(unaff_x27 + 0x10);
		//   if ((uVar8 & 3) != 0) {
		//     iVar1 = iVar1 + 1;
		//     *(int *)(unaff_x27 + 0x10) = iVar1;
		//   }
		//   uVar4 = FUN_005331c4(*(undefined8 *)PTR_DAT_01441f20,iVar1);
		//   *(undefined8 *)(unaff_x27 + 0x18) = uVar4;
		//   if (iStack000000000000003c != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar9 = *(uint *)puVar10;
		//   iVar1 = uVar9 - 1;
		//   if (2 < iVar1) {
		//     lVar11 = 0;
		//     uVar12 = 0;
		//     do {
		//       lVar13 = *(long *)(unaff_x27 + 0x18);
		//       iVar2 = (int)lVar11;
		//       uVar5 = (uVar9 - 4) + iVar2;
		//       if (*(uint *)puVar10 <= uVar5) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       uVar6 = (uVar9 - 3) + iVar2;
		//       if (*(uint *)puVar10 <= uVar6) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       uVar7 = (uVar9 - 2) + iVar2;
		//       if (*(uint *)puVar10 <= uVar7) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if ((ulong)*(uint *)puVar10 <= (ulong)(iVar1 + lVar11)) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (lVar13 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar13 + 0x18) <= uVar12) {
		//         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       *(uint *)(lVar13 + uVar12 * 4 + 0x20) =
		//            (uint)*(byte *)(lVar3 + (int)uVar5 + 0x20) << 0x18 |
		//            (uint)*(byte *)(lVar3 + (int)uVar6 + 0x20) << 0x10 |
		//            (uint)*(byte *)(lVar3 + (int)uVar7 + 0x20) << 8 |
		//            (uint)*(byte *)(lVar3 + iVar1 + 0x20 + lVar11);
		//       uVar12 = uVar12 + 1;
		//       lVar11 = lVar11 + -4;
		//     } while ((uVar9 - 4 >> 2) + 1 != uVar12);
		//   }
		//   uVar9 = (uint)uVar8 & 3;
		//   if (uVar9 == 3) {
		//     lVar11 = *(long *)(unaff_x27 + 0x18);
		//     if (*(uint *)puVar10 == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)puVar10 < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)puVar10 < 3) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = *(int *)(unaff_x27 + 0x10) - 1;
		//     lVar13 = (long)(int)uVar5;
		//     uVar9 = (uint)*(byte *)(lVar3 + 0x20) << 0x10 | (uint)*(byte *)(lVar3 + 0x21) << 8 |
		//             (uint)*(byte *)(lVar3 + 0x22);
		//     if (*(uint *)(lVar11 + 0x18) <= uVar5) {
		// LAB_00a22bec:
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   else if (uVar9 == 2) {
		//     lVar11 = *(long *)(unaff_x27 + 0x18);
		//     if (*(uint *)puVar10 == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (*(uint *)puVar10 < 2) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = *(int *)(unaff_x27 + 0x10) - 1;
		//     lVar13 = (long)(int)uVar5;
		//     uVar9 = (uint)CONCAT11(*(undefined1 *)(lVar3 + 0x20),*(undefined1 *)(lVar3 + 0x21));
		//     if (*(uint *)(lVar11 + 0x18) <= uVar5) goto LAB_00a22bec;
		//   }
		//   else {
		//     if (uVar9 != 1) goto LAB_00a22c04;
		//     lVar11 = *(long *)(unaff_x27 + 0x18);
		//     if (*(uint *)puVar10 == 0) {
		//       uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     uVar9 = (uint)*(byte *)(lVar3 + 0x20);
		//     if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = *(int *)(unaff_x27 + 0x10) - 1;
		//     lVar13 = (long)(int)uVar5;
		//     if (*(uint *)(lVar11 + 0x18) <= uVar5) goto LAB_00a22bec;
		//   }
		//   *(uint *)(lVar11 + lVar13 * 4 + 0x20) = uVar9;
		// LAB_00a22c04:
		//   FUN_00a22cdc();
		//   return;
		// }
	}
}
