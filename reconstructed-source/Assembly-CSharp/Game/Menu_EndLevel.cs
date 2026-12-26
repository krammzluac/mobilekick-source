// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3925 | Namespace: (global) | Type: Menu_EndLevel
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_EndLevel : BaseGUIMenu
{
	// Fields
	public static Menu_EndLevel current; // 0x0
	public BitControl btn_next; // 0x50
	public BitControl btn_again; // 0x58
	public BitControl btn_exit; // 0x60

	// Methods

	// RVA: 0x5380D8
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$OnAwake @ 0x5380D8
		// // void Menu_EndLevel__OnAwake (Menu_EndLevel_o* __this, const MethodInfo* method);
		//
		// void FUN_005380d8(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//
		//   if (iRam0000000001462758 != 0) {
		//     do {
		//       if (iRam0000000001462758 == 1) {
		//         FUN_0055319c(0x1462758,0,1);
		//       }
		//       else {
		//         if (iRam0000000001462758 != 2) {
		//           do {
		//                     /* WARNING: Do nothing block with infinite loop */
		//           } while( true );
		//         }
		//         uVar2 = FUN_00500e58();
		//         if ((uVar2 & 1) != 0) {
		//           return;
		//         }
		//         iVar1 = FUN_0055319c(0x1462758,0,2);
		//         if (iVar1 == 2) {
		//           lVar3 = FUN_00514564(FUN_00538174,0,1,0x40000);
		//           if (lVar3 != 0) {
		//             return;
		//           }
		//           iRam0000000001462758 = 2;
		//           return;
		//         }
		//       }
		//     } while (iRam0000000001462758 != 0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x538134
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$OnStart @ 0x538134
		// // void Menu_EndLevel__OnStart (Menu_EndLevel_o* __this, const MethodInfo* method);
		//
		// void FUN_00538134(void)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long unaff_x20;
		//
		//   do {
		//     while( true ) {
		//       iVar1 = *(int *)(unaff_x20 + 0x758);
		//       if (iVar1 == 0) {
		//         return;
		//       }
		//       if (iVar1 != 1) break;
		//       FUN_0055319c();
		//     }
		//     if (iVar1 != 2) {
		//       do {
		//                     /* WARNING: Do nothing block with infinite loop */
		//       } while( true );
		//     }
		//     uVar2 = FUN_00500e58();
		//     if ((uVar2 & 1) != 0) {
		//       return;
		//     }
		//     iVar1 = FUN_0055319c();
		//   } while (iVar1 != 2);
		//   lVar3 = FUN_00514564(FUN_00538174,0,1,0x40000);
		//   if (lVar3 == 0) {
		//     *(undefined4 *)(unaff_x20 + 0x758) = 2;
		//   }
		//   return;
		// }
	}

	// RVA: 0x5382FC
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$OnShow @ 0x5382FC
		// // void Menu_EndLevel__OnShow (Menu_EndLevel_o* __this, const MethodInfo* method);
		//
		// void FUN_005382fc(ulong param_1)
		//
		// {
		//   short sVar1;
		//   int iVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   uint unaff_w20;
		//   int iVar11;
		//   ulong uVar12;
		//   long *unaff_x22;
		//   undefined4 unaff_w23;
		//   int unaff_w24;
		//   long unaff_x25;
		//   undefined8 unaff_x26;
		//   long unaff_x27;
		//
		// code_r0x005382fc:
		//   if ((param_1 & 1) == 0) goto code_r0x005382dc;
		// code_r0x005383cc:
		//   do {
		//     iVar4 = FUN_00553208();
		//     if (iVar4 == 1) {
		//       uVar8 = FUN_00500e58();
		//       if ((uVar8 & 1) == 0) {
		//         FUN_005558a8(*unaff_x22 + 0x20);
		//         lVar9 = *unaff_x22;
		//         lVar6 = *(long *)(lVar9 + 0x10) - *(long *)(lVar9 + 8);
		//         if (lVar6 != 0) {
		//           uVar8 = 0;
		//           uVar10 = 1;
		//           do {
		//             if (0 < *(int *)(*(long *)(*(long *)(lVar9 + 8) + uVar8 * 8) + 8)) {
		//               FUN_005558b0(lVar9 + 0x20);
		//               goto code_r0x00538248;
		//             }
		//             uVar7 = (ulong)uVar10;
		//             uVar8 = (ulong)uVar10;
		//             uVar10 = uVar10 + 1;
		//           } while (uVar7 < (ulong)(lVar6 >> 3));
		//         }
		//         FUN_005558b0(lVar9 + 0x20);
		//         if (*(long *)(unaff_x25 + 0x760) != -1) {
		//           lVar6 = FUN_005422d0();
		//           if (unaff_x27 < lVar6 - *(long *)(unaff_x25 + 0x760)) goto code_r0x005383e8;
		//           if (*(long *)(unaff_x25 + 0x760) != -1) goto code_r0x00538304;
		//         }
		// code_r0x00538248:
		//         uVar5 = FUN_005422d0();
		//         *(undefined8 *)(unaff_x25 + 0x760) = uVar5;
		//       }
		//       else {
		// code_r0x005383e8:
		//         *(undefined8 *)(unaff_x25 + 0x760) = unaff_x26;
		//         iVar4 = FUN_0055319c();
		//         if (iVar4 == 1) {
		//           return;
		//         }
		//       }
		//     }
		// code_r0x00538304:
		//     FUN_0052f22c(1);
		//     iVar11 = 500;
		//     iVar4 = -1;
		//     while (uVar8 = FUN_00500e58(), (uVar8 & 1) == 0) {
		//       iVar2 = FUN_0054226c();
		//       FUN_00514918(iVar11);
		//       iVar3 = FUN_0054226c();
		//       iVar11 = (iVar2 - iVar3) + iVar11;
		//       FUN_0052f22c(0);
		//       FUN_0052f22c(1);
		//       if ((iVar11 < 1) || (iVar4 = iVar4 + 1, 8 < iVar4)) break;
		//     }
		//     FUN_0052f22c(0);
		//     if ((*(char *)(*unaff_x22 + 0x16c) == '\0') && (uVar8 = FUN_00500e58(), (uVar8 & 1) == 0)) {
		//       FUN_005558a8(*unaff_x22 + 0x20);
		//       lVar9 = *unaff_x22;
		//       lVar6 = *(long *)(lVar9 + 0x10) - *(long *)(lVar9 + 8);
		//       if (lVar6 != 0) {
		//         uVar8 = 0;
		//         uVar10 = 1;
		//         do {
		//           if (0 < *(int *)(*(long *)(*(long *)(lVar9 + 8) + uVar8 * 8) + 8)) {
		//             FUN_005558b0(lVar9 + 0x20);
		//             *(undefined4 *)(*unaff_x22 + 0x168) = unaff_w23;
		//             sVar1 = FUN_00553260();
		//             uVar8 = FUN_0054226c();
		//             lVar6 = *unaff_x22;
		//             if ((long)(uVar8 & 0xffffffff) < *(long *)(lVar6 + 0x78) + (long)(sVar1 * unaff_w24))
		//             goto code_r0x005383cc;
		//             goto code_r0x00538294;
		//           }
		//           uVar7 = (ulong)uVar10;
		//           uVar8 = (ulong)uVar10;
		//           uVar10 = uVar10 + 1;
		//         } while (uVar7 < (ulong)(lVar6 >> 3));
		//       }
		//       FUN_005558b0(lVar9 + 0x20);
		//     }
		//   } while( true );
		// code_r0x00538294:
		//   uVar8 = FUN_00553260(lVar6);
		//   if (*(int *)(*unaff_x22 + 0x154) <= (int)(short)uVar8) goto code_r0x005383cc;
		//   uVar12 = (ulong)((int)uVar8 + 1);
		//   uVar7 = FUN_005531c0(*unaff_x22,uVar8 & 0xffffffffffff0000 | uVar12 & 0xffff,uVar8);
		//   if (uVar7 != uVar8) {
		//     lVar6 = *unaff_x22;
		//     goto code_r0x00538294;
		//   }
		//   FUN_00506dd0(uVar12,6);
		//   unaff_w20 = 1;
		// code_r0x005382dc:
		//   uVar8 = FUN_00500e58();
		//   if ((((uVar8 & 1) != 0) || (uVar8 = FUN_00506d60(), (uVar8 & 1) != 0)) ||
		//      (param_1 = FUN_005320f4(), 4 < unaff_w20)) goto code_r0x005383cc;
		//   unaff_w20 = unaff_w20 + 1;
		//   goto code_r0x005382fc;
		// }
	}

	// RVA: 0x538368
	private void Next_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$Next_Click @ 0x538368
		// // void Menu_EndLevel__Next_Click (Menu_EndLevel_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00538368(long param_1)
		//
		// {
		//   short sVar1;
		//   int iVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   int iVar11;
		//   ulong uVar12;
		//   long *unaff_x22;
		//   undefined4 unaff_w23;
		//   int unaff_w24;
		//   long unaff_x25;
		//   undefined8 unaff_x26;
		//   long unaff_x27;
		//
		// code_r0x00538368:
		//   if ((*(char *)(param_1 + 0x16c) == '\0') && (uVar8 = FUN_00500e58(), (uVar8 & 1) == 0)) {
		//     FUN_005558a8(*unaff_x22 + 0x20);
		//     lVar9 = *unaff_x22;
		//     lVar5 = *(long *)(lVar9 + 0x10) - *(long *)(lVar9 + 8);
		//     if (lVar5 != 0) {
		//       uVar8 = 0;
		//       uVar10 = 1;
		//       do {
		//         if (0 < *(int *)(*(long *)(*(long *)(lVar9 + 8) + uVar8 * 8) + 8)) {
		//           FUN_005558b0(lVar9 + 0x20);
		//           *(undefined4 *)(*unaff_x22 + 0x168) = unaff_w23;
		//           sVar1 = FUN_00553260();
		//           uVar8 = FUN_0054226c();
		//           lVar5 = *unaff_x22;
		//           if ((long)(uVar8 & 0xffffffff) < *(long *)(lVar5 + 0x78) + (long)(sVar1 * unaff_w24))
		//           goto code_r0x005383cc;
		//           goto code_r0x00538294;
		//         }
		//         uVar7 = (ulong)uVar10;
		//         uVar8 = (ulong)uVar10;
		//         uVar10 = uVar10 + 1;
		//       } while (uVar7 < (ulong)(lVar5 >> 3));
		//     }
		//     FUN_005558b0(lVar9 + 0x20);
		//   }
		//   goto code_r0x005383cc;
		// code_r0x00538294:
		//   uVar8 = FUN_00553260(lVar5);
		//   if (*(int *)(*unaff_x22 + 0x154) <= (int)(short)uVar8) goto code_r0x005383cc;
		//   uVar12 = (ulong)((int)uVar8 + 1);
		//   uVar7 = FUN_005531c0(*unaff_x22,uVar8 & 0xffffffffffff0000 | uVar12 & 0xffff,uVar8);
		//   if (uVar7 == uVar8) {
		//     FUN_00506dd0(uVar12,6);
		//     uVar10 = 1;
		//     goto code_r0x005382dc;
		//   }
		//   lVar5 = *unaff_x22;
		//   goto code_r0x00538294;
		//   while (uVar10 = uVar10 + 1, (uVar8 & 1) == 0) {
		// code_r0x005382dc:
		//     uVar8 = FUN_00500e58();
		//     if ((((uVar8 & 1) != 0) || (uVar8 = FUN_00506d60(), (uVar8 & 1) != 0)) ||
		//        (uVar8 = FUN_005320f4(), 4 < uVar10)) break;
		//   }
		// code_r0x005383cc:
		//   iVar4 = FUN_00553208();
		//   if (iVar4 != 1) goto code_r0x00538304;
		//   uVar8 = FUN_00500e58();
		//   if ((uVar8 & 1) == 0) {
		//     FUN_005558a8(*unaff_x22 + 0x20);
		//     lVar9 = *unaff_x22;
		//     lVar5 = *(long *)(lVar9 + 0x10) - *(long *)(lVar9 + 8);
		//     if (lVar5 != 0) {
		//       uVar8 = 0;
		//       uVar10 = 1;
		//       do {
		//         if (0 < *(int *)(*(long *)(*(long *)(lVar9 + 8) + uVar8 * 8) + 8)) {
		//           FUN_005558b0(lVar9 + 0x20);
		//           goto code_r0x00538248;
		//         }
		//         uVar7 = (ulong)uVar10;
		//         uVar8 = (ulong)uVar10;
		//         uVar10 = uVar10 + 1;
		//       } while (uVar7 < (ulong)(lVar5 >> 3));
		//     }
		//     FUN_005558b0(lVar9 + 0x20);
		//     if (*(long *)(unaff_x25 + 0x760) != -1) {
		//       lVar5 = FUN_005422d0();
		//       if (unaff_x27 < lVar5 - *(long *)(unaff_x25 + 0x760)) goto code_r0x005383e8;
		//       if (*(long *)(unaff_x25 + 0x760) != -1) goto code_r0x00538304;
		//     }
		// code_r0x00538248:
		//     uVar6 = FUN_005422d0();
		//     *(undefined8 *)(unaff_x25 + 0x760) = uVar6;
		//   }
		//   else {
		// code_r0x005383e8:
		//     *(undefined8 *)(unaff_x25 + 0x760) = unaff_x26;
		//     iVar4 = FUN_0055319c();
		//     if (iVar4 == 1) {
		//       return;
		//     }
		//   }
		// code_r0x00538304:
		//   FUN_0052f22c(1);
		//   iVar11 = 500;
		//   iVar4 = -1;
		//   while (uVar8 = FUN_00500e58(), (uVar8 & 1) == 0) {
		//     iVar2 = FUN_0054226c();
		//     FUN_00514918(iVar11);
		//     iVar3 = FUN_0054226c();
		//     iVar11 = (iVar2 - iVar3) + iVar11;
		//     FUN_0052f22c(0);
		//     FUN_0052f22c(1);
		//     if ((iVar11 < 1) || (iVar4 = iVar4 + 1, 8 < iVar4)) break;
		//   }
		//   FUN_0052f22c(0);
		//   param_1 = *unaff_x22;
		//   goto code_r0x00538368;
		// }
	}

	// RVA: 0x5383E0
	private void Again_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$Again_Click @ 0x5383E0
		// // void Menu_EndLevel__Again_Click (Menu_EndLevel_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005383e0(void)
		//
		// {
		//   short sVar1;
		//   int iVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   int iVar11;
		//   ulong uVar12;
		//   long *unaff_x22;
		//   undefined4 unaff_w23;
		//   int unaff_w24;
		//   long unaff_x25;
		//   undefined8 unaff_x26;
		//   long unaff_x27;
		//
		// code_r0x005383e0:
		//   uVar8 = FUN_00500e58();
		//   if ((uVar8 & 1) == 0) {
		//     FUN_005558a8(*unaff_x22 + 0x20);
		//     lVar9 = *unaff_x22;
		//     lVar6 = *(long *)(lVar9 + 0x10) - *(long *)(lVar9 + 8);
		//     if (lVar6 != 0) {
		//       uVar8 = 0;
		//       uVar10 = 1;
		//       do {
		//         if (0 < *(int *)(*(long *)(*(long *)(lVar9 + 8) + uVar8 * 8) + 8)) {
		//           FUN_005558b0(lVar9 + 0x20);
		//           goto code_r0x00538248;
		//         }
		//         uVar7 = (ulong)uVar10;
		//         uVar8 = (ulong)uVar10;
		//         uVar10 = uVar10 + 1;
		//       } while (uVar7 < (ulong)(lVar6 >> 3));
		//     }
		//     FUN_005558b0(lVar9 + 0x20);
		//     if (*(long *)(unaff_x25 + 0x760) != -1) {
		//       lVar6 = FUN_005422d0();
		//       if (unaff_x27 < lVar6 - *(long *)(unaff_x25 + 0x760)) goto code_r0x005383e8;
		//       if (*(long *)(unaff_x25 + 0x760) != -1) goto code_r0x00538304;
		//     }
		// code_r0x00538248:
		//     uVar5 = FUN_005422d0();
		//     *(undefined8 *)(unaff_x25 + 0x760) = uVar5;
		//   }
		//   else {
		// code_r0x005383e8:
		//     *(undefined8 *)(unaff_x25 + 0x760) = unaff_x26;
		//     iVar4 = FUN_0055319c();
		//     if (iVar4 == 1) {
		//       return;
		//     }
		//   }
		// code_r0x00538304:
		//   FUN_0052f22c(1);
		//   iVar11 = 500;
		//   iVar4 = -1;
		//   while (uVar8 = FUN_00500e58(), (uVar8 & 1) == 0) {
		//     iVar2 = FUN_0054226c();
		//     FUN_00514918(iVar11);
		//     iVar3 = FUN_0054226c();
		//     iVar11 = (iVar2 - iVar3) + iVar11;
		//     FUN_0052f22c(0);
		//     FUN_0052f22c(1);
		//     if ((iVar11 < 1) || (iVar4 = iVar4 + 1, 8 < iVar4)) break;
		//   }
		//   FUN_0052f22c(0);
		//   if ((*(char *)(*unaff_x22 + 0x16c) == '\0') && (uVar8 = FUN_00500e58(), (uVar8 & 1) == 0)) {
		//     FUN_005558a8(*unaff_x22 + 0x20);
		//     lVar9 = *unaff_x22;
		//     lVar6 = *(long *)(lVar9 + 0x10) - *(long *)(lVar9 + 8);
		//     if (lVar6 != 0) {
		//       uVar8 = 0;
		//       uVar10 = 1;
		//       do {
		//         if (0 < *(int *)(*(long *)(*(long *)(lVar9 + 8) + uVar8 * 8) + 8)) {
		//           FUN_005558b0(lVar9 + 0x20);
		//           *(undefined4 *)(*unaff_x22 + 0x168) = unaff_w23;
		//           sVar1 = FUN_00553260();
		//           uVar8 = FUN_0054226c();
		//           lVar6 = *unaff_x22;
		//           if ((long)(uVar8 & 0xffffffff) < *(long *)(lVar6 + 0x78) + (long)(sVar1 * unaff_w24))
		//           goto code_r0x005383cc;
		//           goto code_r0x00538294;
		//         }
		//         uVar7 = (ulong)uVar10;
		//         uVar8 = (ulong)uVar10;
		//         uVar10 = uVar10 + 1;
		//       } while (uVar7 < (ulong)(lVar6 >> 3));
		//     }
		//     FUN_005558b0(lVar9 + 0x20);
		//   }
		//   goto code_r0x005383cc;
		// code_r0x00538294:
		//   uVar8 = FUN_00553260(lVar6);
		//   if (*(int *)(*unaff_x22 + 0x154) <= (int)(short)uVar8) goto code_r0x005383cc;
		//   uVar12 = (ulong)((int)uVar8 + 1);
		//   uVar7 = FUN_005531c0(*unaff_x22,uVar8 & 0xffffffffffff0000 | uVar12 & 0xffff,uVar8);
		//   if (uVar7 == uVar8) {
		//     FUN_00506dd0(uVar12,6);
		//     uVar10 = 1;
		//     goto code_r0x005382dc;
		//   }
		//   lVar6 = *unaff_x22;
		//   goto code_r0x00538294;
		//   while (uVar10 = uVar10 + 1, (uVar8 & 1) == 0) {
		// code_r0x005382dc:
		//     uVar8 = FUN_00500e58();
		//     if ((((uVar8 & 1) != 0) || (uVar8 = FUN_00506d60(), (uVar8 & 1) != 0)) ||
		//        (uVar8 = FUN_005320f4(), 4 < uVar10)) break;
		//   }
		// code_r0x005383cc:
		//   iVar4 = FUN_00553208();
		//   if (iVar4 == 1) goto code_r0x005383e0;
		//   goto code_r0x00538304;
		// }
	}

	// RVA: 0x538460
	private void Exit_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$Exit_Click @ 0x538460
		// // void Menu_EndLevel__Exit_Click (Menu_EndLevel_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_00538460(undefined1 param_1 [16])
		//
		// {
		//   bool bVar1;
		//   long lVar2;
		//   int iVar3;
		//   bool bVar4;
		//   int iVar5;
		//   int iVar6;
		//   undefined8 *puVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   undefined4 in_w8;
		//   undefined4 in_w9;
		//   long lVar10;
		//   char *unaff_x19;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   int iVar11;
		//   long lVar12;
		//   long unaff_x29;
		//   undefined8 uVar13;
		//   long in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   long in_stack_00000098;
		//   undefined8 in_stack_000000a0;
		//   undefined8 in_stack_000000a8;
		//   undefined8 in_stack_000000b0;
		//   undefined8 in_stack_000000b8;
		//   undefined8 in_stack_000000c0;
		//   undefined8 in_stack_000000c8;
		//   undefined8 in_stack_000000d0;
		//
		//   uVar13 = param_1._8_8_;
		//   uVar8 = param_1._0_8_;
		//   *(undefined8 *)(unaff_x29 + -0x80) = uVar13;
		//   *(undefined8 *)(unaff_x29 + -0x88) = uVar8;
		//   *(undefined8 *)(unaff_x29 + -0x70) = uVar13;
		//   *(undefined8 *)(unaff_x29 + -0x78) = uVar8;
		//   *(undefined8 *)(unaff_x29 + -0x58) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x60) = uVar13;
		//   *(undefined8 *)(unaff_x29 + -0x68) = uVar8;
		//   *(undefined4 *)(unaff_x29 + -0x7c) = in_w8;
		//   *(undefined4 *)(unaff_x29 + -0x74) = in_w9;
		//   in_stack_00000098 = mktime();
		//   if ((unaff_w22 - 0x7b2U < 0x44) && (in_stack_00000098 != -1)) {
		//     iVar3 = *(int *)(unaff_x29 + -0x68);
		//     *unaff_x19 = iVar3 != 0;
		//     iVar5 = FUN_005387f0(unaff_x29 + -0x88,in_stack_00000098);
		//     bVar4 = false;
		//     lVar2 = in_stack_00000010 + 8;
		//     lVar12 = (long)iVar5;
		//     iVar11 = 0;
		//     do {
		//       in_stack_00000098 = in_stack_00000098 + 0x15180;
		//       puVar7 = (undefined8 *)localtime(&stack0x00000098);
		//       in_stack_000000a8 = puVar7[1];
		//       in_stack_000000a0 = *puVar7;
		//       in_stack_000000d0 = puVar7[6];
		//       in_stack_000000c8 = puVar7[5];
		//       in_stack_000000c0 = puVar7[4];
		//       in_stack_000000b8 = puVar7[3];
		//       in_stack_000000b0 = puVar7[2];
		//       iVar6 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       lVar9 = in_stack_00000098;
		//       if (lVar12 != iVar6) {
		//         do {
		//           in_stack_00000018 = lVar9 + -0xe10;
		//           puVar7 = (undefined8 *)localtime(&stack0x00000018);
		//           in_stack_00000028 = puVar7[1];
		//           in_stack_00000020 = *puVar7;
		//           in_stack_00000050 = puVar7[6];
		//           in_stack_00000048 = puVar7[5];
		//           in_stack_00000040 = puVar7[4];
		//           in_stack_00000038 = puVar7[3];
		//           in_stack_00000030 = puVar7[2];
		//           iVar6 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//           lVar9 = in_stack_00000018;
		//         } while (lVar12 != iVar6);
		//         do {
		//           in_stack_00000018 = in_stack_00000018 + 0x3c;
		//           puVar7 = (undefined8 *)localtime(&stack0x00000018);
		//           in_stack_00000028 = puVar7[1];
		//           in_stack_00000020 = *puVar7;
		//           in_stack_00000050 = puVar7[6];
		//           in_stack_00000048 = puVar7[5];
		//           in_stack_00000040 = puVar7[4];
		//           in_stack_00000038 = puVar7[3];
		//           in_stack_00000030 = puVar7[2];
		//           iVar6 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//         } while (lVar12 == iVar6);
		//         in_stack_00000018 = in_stack_00000018 + lVar12;
		//         strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//         uVar8 = strlen(&stack0x00000058);
		//         if (bVar4) {
		//           if (iVar3 != 0) {
		//             in_stack_00000010 = lVar2;
		//           }
		//           func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar8);
		//           unaff_x21[1] = in_stack_00000018 * 10000000 + 0x89f7ff5f7b58000;
		//           return 1;
		//         }
		//         lVar9 = lVar2;
		//         if (iVar3 != 0) {
		//           lVar9 = in_stack_00000010;
		//         }
		//         func_0x005fe4ac(lVar9,&stack0x00000058,uVar8);
		//         *unaff_x21 = in_stack_00000018 * 10000000 + 0x89f7ff5f7b58000;
		//         if (*unaff_x19 == '\0') {
		//           unaff_x21[2] = lVar12 * 10000000;
		//           iVar6 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//           lVar10 = (long)iVar6;
		//           lVar9 = lVar12;
		//         }
		//         else {
		//           iVar6 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//           unaff_x21[2] = ((iVar5 - lVar12) + (long)iVar6) * 10000000;
		//           iVar6 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//           lVar9 = (long)iVar6;
		//           lVar10 = lVar12;
		//         }
		//         unaff_x21[3] = (lVar10 - lVar9) * 10000000;
		//         iVar6 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar12 = (long)iVar6;
		//         bVar4 = true;
		//       }
		//       bVar1 = iVar11 < 0x16c;
		//       iVar11 = iVar11 + 1;
		//     } while (bVar1);
		//     if (bVar4) {
		//       return 1;
		//     }
		//     strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//     uVar8 = strlen(&stack0x00000058);
		//     func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar8);
		//     uVar8 = strlen(&stack0x00000058);
		//     func_0x005fe4ac(lVar2,&stack0x00000058,uVar8);
		//     *unaff_x21 = 0;
		//     unaff_x21[1] = 0;
		//     unaff_x21[2] = lVar12 * 10000000;
		//     unaff_x21[3] = 0;
		//   }
		//   else {
		//     in_stack_00000098 = time(0);
		//     puVar7 = (undefined8 *)localtime(&stack0x00000098);
		//     in_stack_000000d0 = puVar7[6];
		//     in_stack_000000c8 = puVar7[5];
		//     in_stack_000000c0 = puVar7[4];
		//     in_stack_000000b8 = puVar7[3];
		//     in_stack_000000b0 = puVar7[2];
		//     in_stack_000000a8 = puVar7[1];
		//     in_stack_000000a0 = *puVar7;
		//     strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//     uVar8 = strlen(&stack0x00000058);
		//     func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar8);
		//     uVar8 = strlen(&stack0x00000058);
		//     func_0x005fe4ac(in_stack_00000010 + 8,&stack0x00000058,uVar8);
		//   }
		//   *unaff_x19 = '\0';
		//   return 1;
		// }
	}

	// RVA: 0x5384F4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$.ctor @ 0x5384F4
		// // void Menu_EndLevel___ctor (Menu_EndLevel_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_005384f4(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   char *unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   int unaff_w26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   long in_stack_00000098;
		//   undefined8 in_stack_000000d0;
		//
		//   do {
		//     puVar2 = (undefined8 *)localtime(param_1);
		//     uVar3 = *puVar2;
		//     unaff_x24[1] = puVar2[1];
		//     *unaff_x24 = uVar3;
		//     in_stack_000000d0 = puVar2[6];
		//     uVar3 = puVar2[4];
		//     unaff_x24[5] = puVar2[5];
		//     unaff_x24[4] = uVar3;
		//     uVar3 = puVar2[2];
		//     unaff_x24[3] = puVar2[3];
		//     unaff_x24[2] = uVar3;
		//     iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//     lVar5 = in_stack_00000098;
		//     if (unaff_x28 != iVar1) {
		//       do {
		//         in_stack_00000018 = lVar5 + -0xe10;
		//         puVar2 = (undefined8 *)localtime(&stack0x00000018);
		//         in_stack_00000028 = puVar2[1];
		//         in_stack_00000020 = *puVar2;
		//         in_stack_00000050 = puVar2[6];
		//         in_stack_00000048 = puVar2[5];
		//         in_stack_00000040 = puVar2[4];
		//         in_stack_00000038 = puVar2[3];
		//         in_stack_00000030 = puVar2[2];
		//         iVar1 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//         lVar5 = in_stack_00000018;
		//       } while (unaff_x28 != iVar1);
		//       do {
		//         in_stack_00000018 = in_stack_00000018 + 0x3c;
		//         puVar2 = (undefined8 *)localtime(&stack0x00000018);
		//         in_stack_00000028 = puVar2[1];
		//         in_stack_00000020 = *puVar2;
		//         in_stack_00000050 = puVar2[6];
		//         in_stack_00000048 = puVar2[5];
		//         in_stack_00000040 = puVar2[4];
		//         in_stack_00000038 = puVar2[3];
		//         in_stack_00000030 = puVar2[2];
		//         iVar1 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//       } while (unaff_x28 == iVar1);
		//       in_stack_00000018 = in_stack_00000018 + unaff_x28;
		//       strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//       uVar3 = strlen(&stack0x00000058);
		//       if (unaff_w20 != 0) {
		//         if (unaff_w26 != 0) {
		//           in_stack_00000010 = in_stack_00000008;
		//         }
		//         func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar3);
		//         unaff_x21[1] = in_stack_00000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//         return 1;
		//       }
		//       uVar4 = in_stack_00000008;
		//       if (unaff_w26 != 0) {
		//         uVar4 = in_stack_00000010;
		//       }
		//       func_0x005fe4ac(uVar4,&stack0x00000058,uVar3);
		//       *unaff_x21 = in_stack_00000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//       if (*unaff_x19 == '\0') {
		//         unaff_x21[2] = unaff_x28 * unaff_x25;
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar6 = (long)iVar1;
		//         lVar5 = unaff_x28;
		//       }
		//       else {
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         unaff_x21[2] = ((unaff_x27 - unaff_x28) + (long)iVar1) * unaff_x25;
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar5 = (long)iVar1;
		//         lVar6 = unaff_x28;
		//       }
		//       unaff_x21[3] = (lVar6 - lVar5) * unaff_x25;
		//       iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       unaff_x28 = (long)iVar1;
		//       unaff_w20 = 1;
		//     }
		//     if (0x16b < unaff_w22) {
		//       if (unaff_w20 == 0) {
		//         strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//         uVar3 = strlen(&stack0x00000058);
		//         func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar3);
		//         uVar3 = strlen(&stack0x00000058);
		//         func_0x005fe4ac(in_stack_00000008,&stack0x00000058,uVar3);
		//         *unaff_x21 = 0;
		//         unaff_x21[1] = 0;
		//         unaff_x21[2] = unaff_x28 * unaff_x25;
		//         unaff_x21[3] = 0;
		//         *unaff_x19 = '\0';
		//       }
		//       return 1;
		//     }
		//     param_1 = &stack0x00000098;
		//     in_stack_00000098 = in_stack_00000098 + unaff_x23;
		//     unaff_w22 = unaff_w22 + 1;
		//   } while( true );
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x5384FC
	private void <Again_Click>b__8_0(ShowResult x) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_EndLevel$$<Again_Click>b__8_0 @ 0x5384FC
		// // void Menu_EndLevel___Again_Click_b__8_0 (Menu_EndLevel_o* __this, int32_t x, const MethodInfo* method);
		//
		// undefined8 FUN_005384fc(undefined1 param_1 [16],undefined8 *param_2)
		//
		// {
		//   int iVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long lVar5;
		//   char *unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   int unaff_w26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   undefined8 uVar6;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   long in_stack_00000098;
		//   undefined8 uStack00000000000000d0;
		//
		//   uVar6 = param_1._8_8_;
		//   uVar3 = param_1._0_8_;
		//   do {
		//     unaff_x24[1] = uVar6;
		//     *unaff_x24 = uVar3;
		//     uStack00000000000000d0 = param_2[6];
		//     uVar3 = param_2[4];
		//     unaff_x24[5] = param_2[5];
		//     unaff_x24[4] = uVar3;
		//     uVar3 = param_2[2];
		//     unaff_x24[3] = param_2[3];
		//     unaff_x24[2] = uVar3;
		//     iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//     lVar4 = in_stack_00000098;
		//     if (unaff_x28 != iVar1) {
		//       do {
		//         in_stack_00000018 = lVar4 + -0xe10;
		//         puVar2 = (undefined8 *)localtime(&stack0x00000018);
		//         in_stack_00000028 = puVar2[1];
		//         in_stack_00000020 = *puVar2;
		//         in_stack_00000050 = puVar2[6];
		//         in_stack_00000048 = puVar2[5];
		//         in_stack_00000040 = puVar2[4];
		//         in_stack_00000038 = puVar2[3];
		//         in_stack_00000030 = puVar2[2];
		//         iVar1 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//         lVar4 = in_stack_00000018;
		//       } while (unaff_x28 != iVar1);
		//       do {
		//         in_stack_00000018 = in_stack_00000018 + 0x3c;
		//         puVar2 = (undefined8 *)localtime(&stack0x00000018);
		//         in_stack_00000028 = puVar2[1];
		//         in_stack_00000020 = *puVar2;
		//         in_stack_00000050 = puVar2[6];
		//         in_stack_00000048 = puVar2[5];
		//         in_stack_00000040 = puVar2[4];
		//         in_stack_00000038 = puVar2[3];
		//         in_stack_00000030 = puVar2[2];
		//         iVar1 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//       } while (unaff_x28 == iVar1);
		//       in_stack_00000018 = in_stack_00000018 + unaff_x28;
		//       strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//       uVar3 = strlen(&stack0x00000058);
		//       if (unaff_w20 != 0) {
		//         if (unaff_w26 != 0) {
		//           in_stack_00000010 = in_stack_00000008;
		//         }
		//         func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar3);
		//         unaff_x21[1] = in_stack_00000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//         return 1;
		//       }
		//       uVar6 = in_stack_00000008;
		//       if (unaff_w26 != 0) {
		//         uVar6 = in_stack_00000010;
		//       }
		//       func_0x005fe4ac(uVar6,&stack0x00000058,uVar3);
		//       *unaff_x21 = in_stack_00000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//       if (*unaff_x19 == '\0') {
		//         unaff_x21[2] = unaff_x28 * unaff_x25;
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar5 = (long)iVar1;
		//         lVar4 = unaff_x28;
		//       }
		//       else {
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         unaff_x21[2] = ((unaff_x27 - unaff_x28) + (long)iVar1) * unaff_x25;
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar4 = (long)iVar1;
		//         lVar5 = unaff_x28;
		//       }
		//       unaff_x21[3] = (lVar5 - lVar4) * unaff_x25;
		//       iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       unaff_x28 = (long)iVar1;
		//       unaff_w20 = 1;
		//     }
		//     if (0x16b < unaff_w22) {
		//       if (unaff_w20 == 0) {
		//         strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//         uVar3 = strlen(&stack0x00000058);
		//         func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar3);
		//         uVar3 = strlen(&stack0x00000058);
		//         func_0x005fe4ac(in_stack_00000008,&stack0x00000058,uVar3);
		//         *unaff_x21 = 0;
		//         unaff_x21[1] = 0;
		//         unaff_x21[2] = unaff_x28 * unaff_x25;
		//         unaff_x21[3] = 0;
		//         *unaff_x19 = '\0';
		//       }
		//       return 1;
		//     }
		//     in_stack_00000098 = in_stack_00000098 + unaff_x23;
		//     param_2 = (undefined8 *)localtime(&stack0x00000098);
		//     uVar6 = param_2[1];
		//     uVar3 = *param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//   } while( true );
		// }
	}
}
