// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4145 | Namespace: (global) | Type: Logger.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Logger.<>c
{
	// Fields
	public static readonly Logger.<>c <>9; // 0x0
	public static Action <>9__12_0; // 0x8

	// Methods

	// RVA: 0x6E0B44
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c$$.cctor @ 0x6E0B44
		// // private static void .cctor() { }
		//
		// void FUN_006e0b44(long param_1)
		//
		// {
		//   byte bVar1;
		//   short sVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long *plVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//   long lVar10;
		//   undefined8 uVar11;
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
		//   undefined8 in_stack_00000018;
		//
		//   uVar11 = *(undefined8 *)PTR_DAT_01428558;
		//   if (((*(byte *)(**(long **)(param_1 + 0xd78) + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(**(long **)(param_1 + 0xd78) + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_008f1c98(uVar11,0);
		//   plVar6 = (long *)FUN_00714350(uVar11,unaff_w24,0);
		//   if (plVar6 != (long *)0x0) {
		//     lVar9 = *plVar6;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0145f218 + 0x120);
		//     if ((*(byte *)(lVar9 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar9 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0145f218)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar9 + 0x40));
		//                     /* try { // try from 006e0bd0 to 006e0bd3 has its CatchHandler @ 006e134c */
		//       uVar11 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 006e0bd4 to 006e0bdf has its CatchHandler @ 006e1348 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar11,0,0);
		//     }
		//   }
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = FUN_007139d4();
		//   if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007143c4(plVar6,uVar11,0);
		//   FUN_00714458(plVar6,0);
		//   if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714494(uStack0000000000000008,uStack000000000000000c,uStack0000000000000010,
		//                uStack0000000000000014,plVar6,0);
		//   plVar6[4] = unaff_x23;
		//   *(byte *)(plVar6 + 5) = unaff_w25 & 1;
		//   *(int *)(plVar6 + 3) = unaff_w24;
		//   lVar9 = FUN_0070ed34(0);
		//   if (*unaff_x26 != '\0') {
		//     *unaff_x26 = '\0';
		//     FUN_0072aa7c(plVar6,0);
		//   }
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_0070e7c0(lVar9,0);
		//   switch(uVar3) {
		//   case 0:
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0070e29c(lVar9,0);
		//     uVar7 = FUN_00ba3464(&stack0x00000008,0);
		//     if ((uVar7 & 1) == 0) goto switchD_006e0d30_caseD_2;
		//     thunk_FUN_00725f08(unaff_w24,0);
		//     thunk_FUN_00725f74(unaff_w24,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar8,0);
		//     FUN_007151b4(plVar6,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e520(lVar8,0);
		//     if (iVar4 == 2) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_0071523c(lVar8,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00715244(lVar8,0);
		//       if ((uVar7 & 1) != 0) {
		//         FUN_0071524c(plVar6,0);
		//         FUN_007152ec(plVar6,0,0);
		//         FUN_007152f4(plVar6,1,0);
		//       }
		//     }
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e520(lVar8,0);
		//     if (iVar4 == 3) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_0071523c(lVar8,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00715308(lVar8,0);
		//       if ((uVar7 & 1) != 0) {
		//         FUN_00715310(plVar6,0);
		//         FUN_007152f4(plVar6,1,0);
		//         FUN_007152ec(plVar6,1,0);
		//       }
		//     }
		//     break;
		//   case 1:
		//     iVar4 = thunk_FUN_00725e58(0);
		//     if (iVar4 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     FUN_007152f4(plVar6,0,0);
		//     thunk_FUN_00725f08(0,0);
		//     break;
		//   default:
		//     goto switchD_006e0d30_caseD_2;
		//   case 3:
		//     iVar4 = thunk_FUN_00725e58(0);
		//     if (iVar4 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0070ecbc(lVar9,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar8,0);
		//     if ((uVar7 & 1) == 0) {
		//       FUN_007153e4(plVar6,0);
		//     }
		//     else {
		//       FUN_007151b4();
		//     }
		//     break;
		//   case 4:
		//     iVar4 = thunk_FUN_00725eb0(0);
		//     if (iVar4 != unaff_w24) {
		//       return;
		//     }
		//     uVar7 = FUN_007157c0(plVar6,lVar9,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uVar7 & 1) != 0) {
		//       FUN_007110b0(lVar9,0);
		//       FUN_00715928(plVar6,0);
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
		//       FUN_00715928(plVar6,0);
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
		//         lVar8 = FUN_007139d4();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar4 = FUN_00bd47c8(lVar8,0);
		//         if (unaff_w22 < iVar4) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_007139d4();
		//           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_00bd86c0(lVar8,0,unaff_w22,0);
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00714348();
		//         }
		//       }
		//       if (lVar9 != 0) {
		//         FUN_007110b0(lVar9,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = FUN_0070e66c(lVar9,0);
		//     if (iVar4 == 9) {
		//       return;
		//     }
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar2 = FUN_0070e58c(lVar9,0);
		//     if (sVar2 == 9) {
		//       return;
		//     }
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_0070e58c(lVar9,0);
		//     if (((uVar5 & 0xffff) == 10) && ((unaff_w25 & 1) == 0)) {
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_0070ecec(lVar9,0);
		//       if ((uVar7 & 1) == 0) {
		//         return;
		//       }
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00715954();
		//     lVar10 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     uVar7 = FUN_00b9c4f4(lVar8,0,0);
		//     if ((uVar7 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_007159c0(lVar8,0);
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0076bbfc(lVar8,uVar5,0);
		//     if (((uVar5 & 0xffff) == 10) || ((uVar7 & 1) != 0)) {
		//       FUN_007159c8(plVar6,uVar5,0);
		//       goto LAB_006e1004;
		//     }
		//     if ((uVar5 & 0xffff) != 0) goto switchD_006e0d30_caseD_2;
		//     break;
		//   case 7:
		//     iVar4 = thunk_FUN_00725eb0(0);
		//     if (iVar4 == unaff_w24) {
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_007139d4();
		//       FUN_00715ab4(plVar6,uVar11,0);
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
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar9,0);
		// switchD_006e0d30_caseD_2:
		//   thunk_FUN_00725eb0(0);
		//   return;
		// }
	}

	// RVA: 0x6E0BA8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c$$.ctor @ 0x6E0BA8
		// // public void .ctor() { }
		//
		// void FUN_006e0ba8(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   bool in_CY;
		//   short sVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//   long in_x9;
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
		//   undefined8 in_stack_00000018;
		//
		//   if ((!in_CY) || (*(long *)(*(long *)(param_1 + 200) + in_x9 * 8 + -8) != param_3)) {
		//     FUN_005555dc(&stack0x00000018,*(undefined8 *)(param_1 + 0x40));
		//                     /* try { // try from 006e0bd0 to 006e0bd3 has its CatchHandler @ 006e134c */
		//     uVar5 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 006e0bd4 to 006e0bdf has its CatchHandler @ 006e1348 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007139d4();
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007143c4();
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
		//   lVar6 = FUN_0070ed34(0);
		//   if (*unaff_x26 != '\0') {
		//     *unaff_x26 = '\0';
		//     FUN_0072aa7c();
		//   }
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0070e7c0(lVar6,0);
		//   switch(uVar2) {
		//   case 0:
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0070e29c(lVar6,0);
		//     uVar7 = FUN_00ba3464(&stack0x00000008,0);
		//     if ((uVar7 & 1) == 0) goto switchD_006e0d30_caseD_2;
		//     thunk_FUN_00725f08(unaff_w24,0);
		//     thunk_FUN_00725f74(unaff_w24,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar8,0);
		//     FUN_007151b4();
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar8,0);
		//     if (iVar3 == 2) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_0071523c(lVar8,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00715244(lVar8,0);
		//       if ((uVar7 & 1) != 0) {
		//         FUN_0071524c();
		//         FUN_007152ec();
		//         FUN_007152f4();
		//       }
		//     }
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar8,0);
		//     if (iVar3 == 3) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_0071523c(lVar8,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00715308(lVar8,0);
		//       if ((uVar7 & 1) != 0) {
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
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0070ecbc(lVar6,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar8,0);
		//     if ((uVar7 & 1) == 0) {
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
		//     uVar7 = FUN_007157c0();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uVar7 & 1) != 0) {
		//       FUN_007110b0(lVar6,0);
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
		//         lVar8 = FUN_007139d4();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar3 = FUN_00bd47c8(lVar8,0);
		//         if (unaff_w22 < iVar3) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_007139d4();
		//           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_00bd86c0(lVar8,0,unaff_w22,0);
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00714348();
		//         }
		//       }
		//       if (lVar6 != 0) {
		//         FUN_007110b0(lVar6,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_0070e66c(lVar6,0);
		//     if (iVar3 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_0070e58c(lVar6,0);
		//     if (sVar1 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_0070e58c(lVar6,0);
		//     if (((uVar4 & 0xffff) == 10) && ((unaff_w25 & 1) == 0)) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_0070ecec(lVar6,0);
		//       if ((uVar7 & 1) == 0) {
		//         return;
		//       }
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00715954();
		//     lVar9 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     uVar7 = FUN_00b9c4f4(lVar8,0,0);
		//     if ((uVar7 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_007159c0(lVar8,0);
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0076bbfc(lVar8,uVar4,0);
		//     if (((uVar4 & 0xffff) == 10) || ((uVar7 & 1) != 0)) {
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
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar6,0);
		// switchD_006e0d30_caseD_2:
		//   thunk_FUN_00725eb0(0);
		//   return;
		// }
	}

	// RVA: 0x6E0BB0
	internal void <ToLogMessage>b__12_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c$$<ToLogMessage>b__12_0 @ 0x6E0BB0
		// // internal void <ToLogMessage>b__12_0() { }
		//
		// void FUN_006e0bb0(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   short sVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   uint uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long lVar9;
		//   long in_x9;
		//   long in_x10;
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
		//   undefined8 in_stack_00000018;
		//
		//   if (*(long *)(in_x10 + in_x9 * 8 + -8) != param_3) {
		//     FUN_005555dc(&stack0x00000018,*(undefined8 *)(param_1 + 0x40));
		//                     /* try { // try from 006e0bd0 to 006e0bd3 has its CatchHandler @ 006e134c */
		//     uVar5 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 006e0bd4 to 006e0bdf has its CatchHandler @ 006e1348 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007139d4();
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007143c4();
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
		//   lVar6 = FUN_0070ed34(0);
		//   if (*unaff_x26 != '\0') {
		//     *unaff_x26 = '\0';
		//     FUN_0072aa7c();
		//   }
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0070e7c0(lVar6,0);
		//   switch(uVar2) {
		//   case 0:
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0070e29c(lVar6,0);
		//     uVar7 = FUN_00ba3464(&stack0x00000008,0);
		//     if ((uVar7 & 1) == 0) goto switchD_006e0d30_caseD_2;
		//     thunk_FUN_00725f08(unaff_w24,0);
		//     thunk_FUN_00725f74(unaff_w24,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar8,0);
		//     FUN_007151b4();
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar8,0);
		//     if (iVar3 == 2) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_0071523c(lVar8,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00715244(lVar8,0);
		//       if ((uVar7 & 1) != 0) {
		//         FUN_0071524c();
		//         FUN_007152ec();
		//         FUN_007152f4();
		//       }
		//     }
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar8,0);
		//     if (iVar3 == 3) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_0071523c(lVar8,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar7 = FUN_00715308(lVar8,0);
		//       if ((uVar7 & 1) != 0) {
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
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0070ecbc(lVar6,0);
		//     lVar8 = FUN_0070ed34(0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar8,0);
		//     if ((uVar7 & 1) == 0) {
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
		//     uVar7 = FUN_007157c0();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uVar7 & 1) != 0) {
		//       FUN_007110b0(lVar6,0);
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
		//         lVar8 = FUN_007139d4();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar3 = FUN_00bd47c8(lVar8,0);
		//         if (unaff_w22 < iVar3) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_007139d4();
		//           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_00bd86c0(lVar8,0,unaff_w22,0);
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00714348();
		//         }
		//       }
		//       if (lVar6 != 0) {
		//         FUN_007110b0(lVar6,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_0070e66c(lVar6,0);
		//     if (iVar3 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_0070e58c(lVar6,0);
		//     if (sVar1 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_0070e58c(lVar6,0);
		//     if (((uVar4 & 0xffff) == 10) && ((unaff_w25 & 1) == 0)) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_0070ecec(lVar6,0);
		//       if ((uVar7 & 1) == 0) {
		//         return;
		//       }
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00715954();
		//     lVar9 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     uVar7 = FUN_00b9c4f4(lVar8,0,0);
		//     if ((uVar7 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_00711f98(0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_007159c0(lVar8,0);
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0076bbfc(lVar8,uVar4,0);
		//     if (((uVar4 & 0xffff) == 10) || ((uVar7 & 1) != 0)) {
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
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar6,0);
		// switchD_006e0d30_caseD_2:
		//   thunk_FUN_00725eb0(0);
		//   return;
		// }
	}
}
