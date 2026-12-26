// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4144 | Namespace: (global) | Type: Logger.<>c__DisplayClass10_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Logger.<>c__DisplayClass10_0
{
	// Fields
	public string msg; // 0x10

	// Methods

	// RVA: 0x6E06FC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c__DisplayClass10_0$$.ctor @ 0x6E06FC
		// // public void .ctor() { }
		//
		// void FUN_006e06fc(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *unaff_x19;
		//   int unaff_w27;
		//   undefined8 uVar1;
		//
		//   FUN_00723b60();
		//   uVar1 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006dae58();
		//   FUN_006daec0();
		//   FUN_006daf28();
		//   if (unaff_w27 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00716498(uVar1,param_2,param_3,param_4);
		//   FUN_00723de0();
		//   FUN_00723ec0();
		//   FUN_00723b60();
		//   return;
		// }
	}

	// RVA: 0x6E0C1C
	internal void <e>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c__DisplayClass10_0$$<e>b__0 @ 0x6E0C1C
		// // internal void <e>b__0() { }
		//
		// void thunk_FUN_006e0c40(void)
		//
		// {
		//   short sVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   uint uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   long unaff_x20;
		//   long unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   int unaff_w24;
		//   byte unaff_w25;
		//   char *unaff_x26;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//
		//   FUN_00714458();
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714494(uStack0000000000000008,uStack000000000000000c,uStack0000000000000010,
		//                uStack0000000000000014);
		//   *(long *)(unaff_x20 + 0x20) = unaff_x23;
		//   *(byte *)(unaff_x20 + 0x28) = unaff_w25 & 1;
		//   *(int *)(unaff_x20 + 0x18) = unaff_w24;
		//   lVar5 = FUN_0070ed34(0);
		//   if (*unaff_x26 != '\0') {
		//     *unaff_x26 = '\0';
		//     FUN_0072aa7c();
		//   }
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0070e7c0(lVar5,0);
		//   switch(uVar2) {
		//   case 0:
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0070e29c(lVar5,0);
		//     uVar6 = FUN_00ba3464(&stack0x00000008,0);
		//     if ((uVar6 & 1) == 0) goto switchD_006e0d30_caseD_2;
		//     thunk_FUN_00725f08(unaff_w24,0);
		//     thunk_FUN_00725f74(unaff_w24,0);
		//     lVar7 = FUN_0070ed34(0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar7,0);
		//     FUN_007151b4();
		//     lVar7 = FUN_0070ed34(0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar7,0);
		//     if (iVar3 == 2) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar7 = FUN_00711f98(0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar7 = FUN_0071523c(lVar7,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar6 = FUN_00715244(lVar7,0);
		//       if ((uVar6 & 1) != 0) {
		//         FUN_0071524c();
		//         FUN_007152ec();
		//         FUN_007152f4();
		//       }
		//     }
		//     lVar7 = FUN_0070ed34(0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar7,0);
		//     if (iVar3 == 3) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar7 = FUN_00711f98(0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar7 = FUN_0071523c(lVar7,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar6 = FUN_00715308(lVar7,0);
		//       if ((uVar6 & 1) != 0) {
		//         FUN_00715310();
		//         FUN_007152f4();
		//         FUN_007152ec();
		//       }
		//     }
		//     break;
		//   case 1:
		//     iVar3 = thunk_FUN_00725e58(0);
		//     if (iVar3 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     FUN_007152f4();
		//     thunk_FUN_00725f08(0,0);
		//     break;
		//   default:
		//     goto switchD_006e0d30_caseD_2;
		//   case 3:
		//     iVar3 = thunk_FUN_00725e58(0);
		//     if (iVar3 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0070ecbc(lVar5,0);
		//     lVar7 = FUN_0070ed34(0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar7,0);
		//     if ((uVar6 & 1) == 0) {
		//       FUN_007153e4();
		//     }
		//     else {
		//       FUN_007151b4();
		//     }
		//     break;
		//   case 4:
		//     iVar3 = thunk_FUN_00725eb0(0);
		//     if (iVar3 != unaff_w24) {
		//       return;
		//     }
		//     uVar6 = FUN_007157c0();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uVar6 & 1) != 0) {
		//       FUN_007110b0(lVar5,0);
		//       FUN_00715928();
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00714348();
		// LAB_006e1004:
		//       thunk_FUN_00725eb0(0);
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007116a8(1,0);
		//       FUN_00715928();
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00714348();
		//       if (-1 < unaff_w22) {
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar7 = FUN_007139d4();
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar3 = FUN_00bd47c8(lVar7,0);
		//         if (unaff_w22 < iVar3) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar7 = FUN_007139d4();
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_00bd86c0(lVar7,0,unaff_w22,0);
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00714348();
		//         }
		//       }
		//       if (lVar5 != 0) {
		//         FUN_007110b0(lVar5,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_0070e66c(lVar5,0);
		//     if (iVar3 == 9) {
		//       return;
		//     }
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_0070e58c(lVar5,0);
		//     if (sVar1 == 9) {
		//       return;
		//     }
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_0070e58c(lVar5,0);
		//     if (((uVar4 & 0xffff) == 10) && ((unaff_w25 & 1) == 0)) {
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = FUN_0070ecec(lVar5,0);
		//       if ((uVar6 & 1) == 0) {
		//         return;
		//       }
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = FUN_00715954();
		//     lVar8 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     uVar6 = FUN_00b9c4f4(lVar7,0,0);
		//     if ((uVar6 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar7 = FUN_00711f98(0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar7 = FUN_007159c0(lVar7,0);
		//     }
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0076bbfc(lVar7,uVar4,0);
		//     if (((uVar4 & 0xffff) == 10) || ((uVar6 & 1) != 0)) {
		//       FUN_007159c8();
		//       goto LAB_006e1004;
		//     }
		//     if ((uVar4 & 0xffff) != 0) goto switchD_006e0d30_caseD_2;
		//     break;
		//   case 7:
		//     iVar3 = thunk_FUN_00725eb0(0);
		//     if (iVar3 == unaff_w24) {
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007139d4();
		//       FUN_00715ab4();
		//     }
		//     else {
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007151a0(uStack0000000000000008,uStack000000000000000c,uStack0000000000000010,
		//                    uStack0000000000000014);
		//     }
		//     goto switchD_006e0d30_caseD_2;
		//   }
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar5,0);
		// switchD_006e0d30_caseD_2:
		//   thunk_FUN_00725eb0(0);
		//   return;
		// }
	}
}
