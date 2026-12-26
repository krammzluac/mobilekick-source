// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4092 | Namespace: GooglePlayGames.Android | Type: AndroidTaskUtils
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidTaskUtils
{
	// Methods

	// RVA: 0xA14FB0
	private void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTaskUtils$$.ctor @ 0xA14FB0
		// // private void .ctor() { }
		//
		// void FUN_00a14fb0(long param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   *(undefined4 *)(unaff_x19 + 0x10) = *(undefined4 *)(param_1 + 4);
		//   FUN_006f7784();
		//   return;
		// }
	}

	// RVA: -1
	public static void AddOnSuccessListener<T>(AndroidJavaObject task, Action<T> callback) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	public static void AddOnSuccessListener<T>(AndroidJavaObject task, bool disposeResult, Action<T> callback) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0xA0C5DC
	public static void AddOnFailureListener(AndroidJavaObject task, Action<AndroidJavaObject> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTaskUtils$$AddOnFailureListener @ 0xA0C5DC
		// // public static void AddOnFailureListener(AndroidJavaObject task, Action<AndroidJavaObject> callback) { }
		//
		// void FUN_00a0c5dc(long param_1,long *param_2,long param_3,undefined8 param_4)
		//
		// {
		//   ushort *puVar1;
		//   int iVar2;
		//   byte bVar3;
		//   undefined1 uVar4;
		//   undefined2 uVar5;
		//   undefined2 uVar6;
		//   undefined *puVar7;
		//   ushort uVar8;
		//   int iVar9;
		//   uint uVar10;
		//   undefined8 uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   undefined4 uVar14;
		//   long lVar15;
		//   undefined8 unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   int unaff_w25;
		//   uint unaff_w26;
		//   uint uVar16;
		//   int iVar17;
		//   int unaff_w28;
		//   long lVar18;
		//   int iStack0000000000000020;
		//   int iStack0000000000000024;
		//   char cStack0000000000000038;
		//   int iStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		//   do {
		//     iVar9 = (**(code **)(param_1 + 0x2a8))
		//                       (param_2,param_3,param_4,unaff_w26,unaff_x19,0,
		//                        *(undefined8 *)(param_1 + 0x2b0));
		//     if (iVar9 == 0) {
		//       for (; unaff_w25 <= unaff_w28; unaff_w25 = unaff_w25 + 1) {
		//         lVar15 = (long)iStack000000000000003c;
		//         iStack000000000000003c = iStack000000000000003c + 1;
		//         *(undefined2 *)(unaff_x24 + lVar15 * 2) = *(undefined2 *)(unaff_x21 + (long)unaff_w25 * 2);
		//       }
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00d504f4(unaff_x24,unaff_x22,(long)&stack0x00000038 + 4,unaff_x19,iVar9,unaff_x23,
		//                    unaff_w26,iStack0000000000000020 == 0x20);
		//     }
		// LAB_00a0c930:
		//     while( true ) {
		//       unaff_w25 = unaff_w28 + 1;
		//       if (unaff_w20 <= unaff_w25) {
		//         uVar13 = FUN_00891298(&stack0x00000040,0);
		//         if ((uVar13 & 1) != 0) {
		//           FUN_008914d4(&stack0x00000040,0);
		//         }
		//         thunk_FUN_00bd8ef4(0,unaff_x22,0,iStack000000000000003c,0);
		//         return;
		//       }
		//       cStack0000000000000038 = '\0';
		//       puVar1 = (ushort *)(unaff_x21 + (long)unaff_w25 * 2);
		//       uVar8 = *puVar1;
		//       if (uVar8 == 0x25) break;
		//       if (uVar8 < 0x80) goto LAB_00a0c918;
		//       if (((*(byte *)(*(long *)PTR_DAT_0143e2b8 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0143e2b8 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar10 = (uint)uVar8;
		//       uVar13 = FUN_00a4a974(uVar8,0);
		//       if (((uVar13 & 1) == 0) || (unaff_w28 = unaff_w28 + 2, unaff_w20 <= unaff_w28)) {
		//         uVar16 = (uint)uVar8;
		//         if (((uVar10 - 0xa0 >> 5 & 0x7ff) < 0x6bb) || ((uVar10 + 0x700 & 0xffff) < 0x4d0))
		//         goto LAB_00a0c8e8;
		//         if ((iStack0000000000000020 == 0x20) && (0x1ff < (uVar16 + 0x210 & 0xffff))) {
		//           if ((uVar16 + 0x2000 >> 8 & 0xff) < 0x19) goto LAB_00a0c8e8;
		//         }
		//         else if ((uVar16 + 0x210 & 0xffff) < 0x200) goto LAB_00a0c8e8;
		// LAB_00a0c884:
		//         if (iStack0000000000000024 < 0xc) {
		//           if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           iVar9 = (int)*(undefined8 *)(unaff_x22 + 0x18);
		//           if (0x7fffffa5 < iVar9) {
		//             uVar11 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar11,0,*(undefined8 *)PTR_DAT_01431920);
		//           }
		//           unaff_x22 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,iVar9 + 0x5a);
		//           lVar15 = unaff_x22;
		//           if (unaff_x22 != 0) {
		//             if (*(int *)(unaff_x22 + 0x18) == 0) {
		//               lVar15 = 0;
		//             }
		//             else {
		//               lVar15 = unaff_x22 + 0x20;
		//             }
		//           }
		//           iStack0000000000000024 = iStack0000000000000024 + 0x5a;
		//           FUN_009f2554(lVar15,unaff_x24,iStack000000000000003c << 1,0);
		//           uVar13 = FUN_00891298(&stack0x00000040,0);
		//           if ((uVar13 & 1) != 0) {
		//             FUN_008914d4(&stack0x00000040,0);
		//           }
		//           in_stack_00000040 = FUN_008914ac(unaff_x22,3,0);
		//           uVar11 = FUN_00891380(&stack0x00000040,0);
		//           unaff_x24 = FUN_0093f290(uVar11,0);
		//         }
		//         lVar15 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,4);
		//         if ((lVar15 == 0) || (*(int *)(lVar15 + 0x18) == 0)) {
		//           lVar18 = 0;
		//         }
		//         else {
		//           lVar18 = lVar15 + 0x20;
		//         }
		//         plVar12 = (long *)FUN_00c4f1f8(0);
		//         uVar14 = 1;
		//         if (cStack0000000000000038 != '\0') {
		//           uVar14 = 2;
		//         }
		//         if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         uVar10 = (**(code **)(*plVar12 + 600))
		//                            (plVar12,puVar1,uVar14,lVar18,4,*(undefined8 *)(*plVar12 + 0x260));
		//         iStack0000000000000024 = uVar10 * -3 + iStack0000000000000024;
		//         unaff_w28 = unaff_w25;
		//         if (0 < (int)uVar10) {
		//           uVar13 = 0;
		//           do {
		//             if (lVar15 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(uint *)(lVar15 + 0x18) <= uVar13) {
		//               uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             uVar4 = *(undefined1 *)(lVar15 + 0x20 + uVar13);
		//             if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_00d500c8(uVar4,unaff_x22,(long)&stack0x00000038 + 4,0);
		//             uVar13 = uVar13 + 1;
		//           } while (uVar10 != uVar13);
		//         }
		//       }
		//       else {
		//         uVar13 = FUN_00a0bac8(uVar10,*(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2),
		//                               &stack0x00000038,iStack0000000000000020 == 0x20);
		//         if ((uVar13 & 1) == 0) goto LAB_00a0c884;
		//         iVar9 = iStack000000000000003c + 1;
		//         *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *puVar1;
		//         iStack000000000000003c = iStack000000000000003c + 2;
		//         *(undefined2 *)(unaff_x24 + (long)iVar9 * 2) =
		//              *(undefined2 *)(unaff_x21 + (long)unaff_w28 * 2);
		//       }
		//     }
		//     iVar9 = unaff_w28 + 3;
		//     if (unaff_w20 <= iVar9) goto LAB_00a0c918;
		//     uVar5 = *(undefined2 *)(unaff_x21 + (long)(unaff_w28 + 2) * 2);
		//     uVar6 = *(undefined2 *)(unaff_x21 + (long)iVar9 * 2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar10 = FUN_00d4cb88(uVar5,uVar6,0);
		//     if ((((uVar10 & 0xffff) == 0x25) || ((uVar10 & 0xffff) == 0xffff)) ||
		//        (uVar13 = FUN_00a0bfa0(uVar10,iStack0000000000000020), (uVar13 & 1) != 0)) {
		// LAB_00a0c750:
		//       *(ushort *)(unaff_x24 + (long)iStack000000000000003c * 2) = *puVar1;
		//       iVar17 = iStack000000000000003c + 2;
		//       *(undefined2 *)(unaff_x24 + (long)(iStack000000000000003c + 1) * 2) =
		//            *(undefined2 *)(unaff_x21 + (long)(unaff_w28 + 2) * 2);
		//       iStack000000000000003c = iStack000000000000003c + 3;
		//       *(undefined2 *)(unaff_x24 + (long)iVar17 * 2) = *(undefined2 *)(unaff_x21 + (long)iVar9 * 2);
		//       unaff_w28 = iVar9;
		//       goto LAB_00a0c930;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar13 = FUN_00d5046c(uVar10,0);
		//     if ((uVar13 & 1) != 0) goto LAB_00a0c750;
		//     if ((uVar10 & 0xffff) < 0x80) {
		//       lVar15 = (long)iStack000000000000003c;
		//       iStack000000000000003c = iStack000000000000003c + 1;
		//       *(short *)(unaff_x24 + lVar15 * 2) = (short)uVar10;
		//       unaff_w28 = iVar9;
		//       goto LAB_00a0c930;
		//     }
		//     param_3 = unaff_x23;
		//     if ((unaff_x23 == 0) &&
		//        (param_3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,unaff_w20 - unaff_w25), param_3 == 0)
		//        ) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (*(int *)(param_3 + 0x18) == 0) {
		//       uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//     *(char *)(param_3 + 0x20) = (char)uVar10;
		//     if (unaff_w28 + 4 < unaff_w20) {
		//       iVar17 = unaff_w25;
		//       uVar10 = 1;
		//       while ((unaff_w26 = uVar10, iVar9 = iVar17,
		//              *(short *)(unaff_x21 + (long)(iVar17 + 3) * 2) == 0x25 && (iVar17 + 5 < unaff_w20))) {
		//         uVar5 = *(undefined2 *)(unaff_x21 + (long)(iVar17 + 5) * 2);
		//         uVar6 = *(undefined2 *)(unaff_x21 + (long)(iVar17 + 4) * 2);
		//         if (((*(byte *)(*(long *)PTR_DAT_01421248 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01421248 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = FUN_00d4cb88(uVar6,uVar5,0);
		//         if ((uVar8 == 0xffff) || (uVar8 < 0x80)) break;
		//         unaff_w26 = uVar10 + 1;
		//         if (*(uint *)(param_3 + 0x18) <= uVar10) {
		//           uVar11 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         iVar9 = iVar17 + 3;
		//         iVar2 = iVar17 + 6;
		//         *(char *)(param_3 + (int)uVar10 + 0x20) = (char)uVar8;
		//         iVar17 = iVar9;
		//         uVar10 = unaff_w26;
		//         if (unaff_w20 <= iVar2) break;
		//       }
		//     }
		//     else {
		//       unaff_w26 = 1;
		//       iVar9 = unaff_w25;
		//     }
		//     plVar12 = (long *)FUN_00c4f1f8(0);
		//     if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_2 = (long *)(**(code **)(*plVar12 + 0x1a8))(plVar12,*(undefined8 *)(*plVar12 + 0x1b0));
		//     puVar7 = PTR_DAT_01449cd8;
		//     if (param_2 != (long *)0x0) {
		//       lVar15 = *param_2;
		//       bVar3 = *(byte *)(*(long *)PTR_DAT_01430588 + 0x120);
		//       if ((*(byte *)(lVar15 + 0x120) < bVar3) ||
		//          (*(long *)(*(long *)(lVar15 + 200) + (ulong)bVar3 * 8 + -8) != *(long *)PTR_DAT_01430588))
		//       {
		//         FUN_005555dc(&stack0x00000048,*(undefined8 *)(lVar15 + 0x40));
		//         uVar11 = FUN_0051f818(in_stack_00000048);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar11,0,0);
		//       }
		//     }
		//     uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425148);
		//     FUN_00c4d2a0(uVar11,*(undefined8 *)puVar7,0);
		//     if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00c4fc10(param_2,uVar11,0);
		//     uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448950);
		//     FUN_00be859c(uVar11,*(undefined8 *)puVar7,0);
		//     if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     unaff_w28 = iVar9 + 2;
		//     FUN_00c4fd04(param_2,uVar11,0);
		//     unaff_x19 = FUN_005331c4(*(undefined8 *)PTR_DAT_0143bf90,*(undefined4 *)(param_3 + 0x18));
		//     if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *param_2;
		//     param_4 = 0;
		//     unaff_x23 = param_3;
		//   } while( true );
		// LAB_00a0c8e8:
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f420 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f420 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar13 = FUN_00d4d8f0(uVar16,0);
		//   unaff_w28 = unaff_w25;
		//   if ((uVar13 & 1) == 0) {
		// LAB_00a0c918:
		//     lVar15 = (long)iStack000000000000003c;
		//     iStack000000000000003c = iStack000000000000003c + 1;
		//     *(ushort *)(unaff_x24 + lVar15 * 2) = *puVar1;
		//     unaff_w28 = unaff_w25;
		//   }
		//   goto LAB_00a0c930;
		// }
	}

	// RVA: -1
	public static void AddOnCompleteListener<T>(AndroidJavaObject task, Action<T> callback) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}
}
}
