// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4141 | Namespace: GooglePlayGames.OurUtils | Type: Logger
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.OurUtils
{
public class Logger
{
	// Fields
	private static bool debugLogEnabled; // 0x0
	private static bool warningLogEnabled; // 0x1

	// Properties
	public static bool DebugLogEnabled { get; set; }
	public static bool WarningLogEnabled { get; set; }

	// Methods

	// RVA: 0x6E0294
	public static bool get_DebugLogEnabled() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$get_DebugLogEnabled @ 0x6E0294
		// // public static bool get_DebugLogEnabled() { }
		//
		// void FUN_006e0294(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6E02FC
	public static void set_DebugLogEnabled(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$set_DebugLogEnabled @ 0x6E02FC
		// // public static void set_DebugLogEnabled(bool value) { }
		//
		// void FUN_006e02fc(void)
		//
		// {
		//   FUN_00714348();
		//   return;
		// }
	}

	// RVA: 0x6E036C
	public static bool get_WarningLogEnabled() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$get_WarningLogEnabled @ 0x6E036C
		// // public static bool get_WarningLogEnabled() { }
		//
		// void FUN_006e036c(undefined8 *param_1)
		//
		// {
		//   thunk_FUN_0052cc84(*param_1);
		//   FUN_00a9515c();
		//   FUN_00a951e8();
		//   return;
		// }
	}

	// RVA: 0x6E03D4
	public static void set_WarningLogEnabled(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$set_WarningLogEnabled @ 0x6E03D4
		// // public static void set_WarningLogEnabled(bool value) { }
		//
		// void FUN_006e03d4(long param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   long unaff_x21;
		//
		//   if ((*(byte *)(unaff_x21 + 0xac2) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01449fa0);
		//     *(undefined1 *)(unaff_x21 + 0xac2) = 1;
		//   }
		//   lVar1 = *(long *)PTR_DAT_01449cd8;
		//   if (param_2 != 0) {
		//     lVar1 = param_2;
		//   }
		//   if (*(long *)(param_1 + 0x1d8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714348(*(long *)(param_1 + 0x1d8),lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6E019C
	public static void d(string msg) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$d @ 0x6E019C
		// // public static void d(string msg) { }
		//
		// void FUN_006e019c(void)
		//
		// {
		//   long lVar1;
		//   undefined1 in_w8;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0xac1) = in_w8;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_00711f98(0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_007223c4(lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6DF3E0
	public static void w(string msg) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$w @ 0x6DF3E0
		// // public static void w(string msg) { }
		//
		// undefined8 FUN_006df3e0(float param_1,float param_2,float param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long *plVar2;
		//   undefined8 *unaff_x21;
		//
		//   param_3 = (param_1 * param_2) / param_3;
		//   *(float *)(unaff_x19 + 0x4c) = param_3;
		//   plVar2 = (long *)*unaff_x21;
		//   if (*(float *)(unaff_x19 + 0x24) <= *(float *)(unaff_x19 + 0x20)) {
		//     param_3 = *(float *)(unaff_x19 + 0x38) - param_3;
		//   }
		//   else {
		//     param_3 = param_3 + *(float *)(unaff_x19 + 0x3c);
		//   }
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar2 + 0x4e8))(param_3,plVar2,*(undefined8 *)(*plVar2 + 0x4f0));
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448ee8);
		//   FUN_0074f328(uVar1,0);
		//   *(undefined8 *)(unaff_x19 + 0x18) = uVar1;
		//   *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//   return 1;
		// }
	}

	// RVA: 0x6E0604
	public static void e(string msg) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$e @ 0x6E0604
		// // public static void e(string msg) { }
		//
		// void FUN_006e0604(long param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x006e0624. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x1e8))(param_2,param_3,*(undefined8 *)(param_1 + 0x1f0));
		//   return;
		// }
	}

	// RVA: 0x6E0704
	public static string describe(byte[] b) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$describe @ 0x6E0704
		// // public static string describe(byte[] b) { }
		//
		// void FUN_006e0704(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6E07A4
	private static string ToLogMessage(string prefix, string logType, string msg) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$ToLogMessage @ 0x6E07A4
		// // private static string ToLogMessage(string prefix, string logType, string msg) { }
		//
		// void FUN_006e07a4(void)
		//
		// {
		//   int unaff_w27;
		//
		//   FUN_006daec0();
		//   FUN_006daf28();
		//   if (unaff_w27 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00716498();
		//   FUN_00723de0();
		//   FUN_00723ec0();
		//   FUN_00723b60();
		//   return;
		// }
	}

	// RVA: 0x6E0ADC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$.ctor @ 0x6E0ADC
		// // public void .ctor() { }
		//
		// void FUN_006e0adc(void)
		//
		// {
		//   byte bVar1;
		//   short sVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   uint uVar5;
		//   long lVar6;
		//   long *plVar7;
		//   ulong uVar8;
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
		//   iVar3 = FUN_00bd47c8();
		//   if (unaff_w22 < iVar3) {
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = FUN_007139d4();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_00bd86c0(lVar6,0,unaff_w22,0);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00714348();
		//   }
		//   uVar11 = *(undefined8 *)PTR_DAT_01428558;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_008f1c98(uVar11,0);
		//   plVar7 = (long *)FUN_00714350(uVar11,unaff_w24,0);
		//   if (plVar7 != (long *)0x0) {
		//     lVar6 = *plVar7;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0145f218 + 0x120);
		//     if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0145f218)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar6 + 0x40));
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
		//   if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007143c4(plVar7,uVar11,0);
		//   FUN_00714458(plVar7,0);
		//   if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714494(uStack0000000000000008,uStack000000000000000c,uStack0000000000000010,
		//                uStack0000000000000014,plVar7,0);
		//   plVar7[4] = unaff_x23;
		//   *(byte *)(plVar7 + 5) = unaff_w25 & 1;
		//   *(int *)(plVar7 + 3) = unaff_w24;
		//   lVar6 = FUN_0070ed34(0);
		//   if (*unaff_x26 != '\0') {
		//     *unaff_x26 = '\0';
		//     FUN_0072aa7c(plVar7,0);
		//   }
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_0070e7c0(lVar6,0);
		//   switch(uVar4) {
		//   case 0:
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0070e29c(lVar6,0);
		//     uVar8 = FUN_00ba3464(&stack0x00000008,0);
		//     if ((uVar8 & 1) == 0) goto switchD_006e0d30_caseD_2;
		//     thunk_FUN_00725f08(unaff_w24,0);
		//     thunk_FUN_00725f74(unaff_w24,0);
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar9,0);
		//     FUN_007151b4(plVar7,0);
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar9,0);
		//     if (iVar3 == 2) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00711f98(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_0071523c(lVar9,0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar8 = FUN_00715244(lVar9,0);
		//       if ((uVar8 & 1) != 0) {
		//         FUN_0071524c(plVar7,0);
		//         FUN_007152ec(plVar7,0,0);
		//         FUN_007152f4(plVar7,1,0);
		//       }
		//     }
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_0070e520(lVar9,0);
		//     if (iVar3 == 3) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00711f98(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_0071523c(lVar9,0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar8 = FUN_00715308(lVar9,0);
		//       if ((uVar8 & 1) != 0) {
		//         FUN_00715310(plVar7,0);
		//         FUN_007152f4(plVar7,1,0);
		//         FUN_007152ec(plVar7,1,0);
		//       }
		//     }
		//     break;
		//   case 1:
		//     iVar3 = thunk_FUN_00725e58(0);
		//     if (iVar3 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     FUN_007152f4(plVar7,0,0);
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
		//     uVar8 = FUN_0070ecbc(lVar6,0);
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar9,0);
		//     if ((uVar8 & 1) == 0) {
		//       FUN_007153e4(plVar7,0);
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
		//     uVar8 = FUN_007157c0(plVar7,lVar6,0);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uVar8 & 1) != 0) {
		//       FUN_007110b0(lVar6,0);
		//       FUN_00715928(plVar7,0);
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
		//       FUN_00715928(plVar7,0);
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
		//         lVar9 = FUN_007139d4();
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar3 = FUN_00bd47c8(lVar9,0);
		//         if (unaff_w22 < iVar3) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar9 = FUN_007139d4();
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_00bd86c0(lVar9,0,unaff_w22,0);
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
		//     sVar2 = FUN_0070e58c(lVar6,0);
		//     if (sVar2 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_0070e58c(lVar6,0);
		//     if (((uVar5 & 0xffff) == 10) && ((unaff_w25 & 1) == 0)) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = FUN_0070ecec(lVar6,0);
		//       if ((uVar8 & 1) == 0) {
		//         return;
		//       }
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_00715954();
		//     lVar10 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     uVar8 = FUN_00b9c4f4(lVar9,0,0);
		//     if ((uVar8 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00711f98(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_007159c0(lVar9,0);
		//     }
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_0076bbfc(lVar9,uVar5,0);
		//     if (((uVar5 & 0xffff) == 10) || ((uVar8 & 1) != 0)) {
		//       FUN_007159c8(plVar7,uVar5,0);
		//       goto LAB_006e1004;
		//     }
		//     if ((uVar5 & 0xffff) != 0) goto switchD_006e0d30_caseD_2;
		//     break;
		//   case 7:
		//     iVar3 = thunk_FUN_00725eb0(0);
		//     if (iVar3 == unaff_w24) {
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_007139d4();
		//       FUN_00715ab4(plVar7,uVar11,0);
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

	// RVA: 0x6E0AE4
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger$$.cctor @ 0x6E0AE4
		// // private static void .cctor() { }
		//
		// void FUN_006e0ae4(void)
		//
		// {
		//   byte bVar1;
		//   char in_NG;
		//   bool in_ZR;
		//   char in_OV;
		//   short sVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   long *plVar7;
		//   ulong uVar8;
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
		//   if (!in_ZR && in_NG == in_OV) {
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = FUN_007139d4();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_00bd86c0(lVar6,0,unaff_w22,0);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00714348();
		//   }
		//   uVar11 = *(undefined8 *)PTR_DAT_01428558;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_008f1c98(uVar11,0);
		//   plVar7 = (long *)FUN_00714350(uVar11,unaff_w24,0);
		//   if (plVar7 != (long *)0x0) {
		//     lVar6 = *plVar7;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0145f218 + 0x120);
		//     if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0145f218)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(lVar6 + 0x40));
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
		//   if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007143c4(plVar7,uVar11,0);
		//   FUN_00714458(plVar7,0);
		//   if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714494(uStack0000000000000008,uStack000000000000000c,uStack0000000000000010,
		//                uStack0000000000000014,plVar7,0);
		//   plVar7[4] = unaff_x23;
		//   *(byte *)(plVar7 + 5) = unaff_w25 & 1;
		//   *(int *)(plVar7 + 3) = unaff_w24;
		//   lVar6 = FUN_0070ed34(0);
		//   if (*unaff_x26 != '\0') {
		//     *unaff_x26 = '\0';
		//     FUN_0072aa7c(plVar7,0);
		//   }
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_0070e7c0(lVar6,0);
		//   switch(uVar3) {
		//   case 0:
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0070e29c(lVar6,0);
		//     uVar8 = FUN_00ba3464(&stack0x00000008,0);
		//     if ((uVar8 & 1) == 0) goto switchD_006e0d30_caseD_2;
		//     thunk_FUN_00725f08(unaff_w24,0);
		//     thunk_FUN_00725f74(unaff_w24,0);
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar9,0);
		//     FUN_007151b4(plVar7,0);
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e520(lVar9,0);
		//     if (iVar4 == 2) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00711f98(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_0071523c(lVar9,0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar8 = FUN_00715244(lVar9,0);
		//       if ((uVar8 & 1) != 0) {
		//         FUN_0071524c(plVar7,0);
		//         FUN_007152ec(plVar7,0,0);
		//         FUN_007152f4(plVar7,1,0);
		//       }
		//     }
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e520(lVar9,0);
		//     if (iVar4 == 3) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00711f98(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_0071523c(lVar9,0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar8 = FUN_00715308(lVar9,0);
		//       if ((uVar8 & 1) != 0) {
		//         FUN_00715310(plVar7,0);
		//         FUN_007152f4(plVar7,1,0);
		//         FUN_007152ec(plVar7,1,0);
		//       }
		//     }
		//     break;
		//   case 1:
		//     iVar4 = thunk_FUN_00725e58(0);
		//     if (iVar4 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     FUN_007152f4(plVar7,0,0);
		//     thunk_FUN_00725f08(0,0);
		//     break;
		//   default:
		//     goto switchD_006e0d30_caseD_2;
		//   case 3:
		//     iVar4 = thunk_FUN_00725e58(0);
		//     if (iVar4 != unaff_w24) goto switchD_006e0d30_caseD_2;
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_0070ecbc(lVar6,0);
		//     lVar9 = FUN_0070ed34(0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e29c(lVar9,0);
		//     if ((uVar8 & 1) == 0) {
		//       FUN_007153e4(plVar7,0);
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
		//     uVar8 = FUN_007157c0(plVar7,lVar6,0);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((uVar8 & 1) != 0) {
		//       FUN_007110b0(lVar6,0);
		//       FUN_00715928(plVar7,0);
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
		//       FUN_00715928(plVar7,0);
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
		//         lVar9 = FUN_007139d4();
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar4 = FUN_00bd47c8(lVar9,0);
		//         if (unaff_w22 < iVar4) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar9 = FUN_007139d4();
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_00bd86c0(lVar9,0,unaff_w22,0);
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
		//     iVar4 = FUN_0070e66c(lVar6,0);
		//     if (iVar4 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar2 = FUN_0070e58c(lVar6,0);
		//     if (sVar2 == 9) {
		//       return;
		//     }
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_0070e58c(lVar6,0);
		//     if (((uVar5 & 0xffff) == 10) && ((unaff_w25 & 1) == 0)) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = FUN_0070ecec(lVar6,0);
		//       if ((uVar8 & 1) == 0) {
		//         return;
		//       }
		//     }
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_00715954();
		//     lVar10 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     uVar8 = FUN_00b9c4f4(lVar9,0,0);
		//     if ((uVar8 & 1) != 0) {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00711f98(0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_007159c0(lVar9,0);
		//     }
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_0076bbfc(lVar9,uVar5,0);
		//     if (((uVar5 & 0xffff) == 10) || ((uVar8 & 1) != 0)) {
		//       FUN_007159c8(plVar7,uVar5,0);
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
		//       FUN_00715ab4(plVar7,uVar11,0);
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
}
