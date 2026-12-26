// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3942 | Namespace: (global) | Type: Menu_Oyun2
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Oyun2 : BaseGUIMenu
{
	// Fields
	public static Menu_Oyun2 current; // 0x0
	public BitControl btn_stop; // 0x50
	public BitControl pnl_starting; // 0x58
	public BitControl pnl_header1; // 0x60
	public BitControl pnl_header2; // 0x68
	public BitControl pnl_footer; // 0x70
	public BitControl c_info; // 0x78
	public BitControl c_ball; // 0x80
	public BitControl c_target; // 0x88
	public BitControl c_score; // 0x90
	public BitControl txt_time; // 0x98
	public BitControl txt_level; // 0xA0
	private float _time; // 0xA8
	private bool _isLowTime; // 0xAC
	private Action _timeEndCallback; // 0xB0

	// Methods

	// RVA: 0x545888
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$OnAwake @ 0x545888
		// // void Menu_Oyun2__OnAwake (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// long FUN_00545888(void)
		//
		// {
		//   bool in_ZR;
		//   bool in_CY;
		//   int iVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   int iVar4;
		//   ulong unaff_x22;
		//
		//   if (in_CY && !in_ZR) {
		//     if (unaff_x22 < 0x100) {
		//       iVar4 = (int)unaff_x22 + -0x20;
		//       iVar1 = (int)unaff_x22 + -0x19;
		//       if (-1 < iVar4) {
		//         iVar1 = iVar4;
		//       }
		//       unaff_x22 = (ulong)((iVar1 >> 3) + 0x20);
		//     }
		//     else {
		//       unaff_x22 = 0x3c;
		//     }
		//   }
		//   lVar2 = FUN_00546820();
		//   if (lVar2 != 0) {
		//     return lVar2;
		//   }
		//   if (iRam00000000014caeb0 == 0 && iRam00000000014caad4 == 0) {
		//     iVar1 = 0x3c;
		//     if ((uRam0000000001507840 - lRam0000000001507860 < uRam0000000001507848) ||
		//        (iVar1 = 0x3c, iRam00000000014caaa0 != 0)) goto code_r0x005458f0;
		//     iVar1 = FUN_00546cc8();
		//     if (iVar1 != 0) {
		//       if (uRam0000000001507840 >> 4 < uRam00000000015078a0) {
		//         iVar1 = 0;
		//       }
		//       else {
		//         iVar1 = 0x3c;
		//         uVar3 = uRam0000000001507868;
		//         do {
		//           uVar3 = *(long *)((long)iVar1 * 8 + 0x14cacc0) + uVar3;
		//           if (uRam0000000001507870 <= uVar3) goto code_r0x005458f0;
		//           iVar1 = iVar1 + -1;
		//         } while (-1 < iVar1);
		//         iVar1 = 0;
		//       }
		//       goto code_r0x005458f0;
		//     }
		//   }
		//   iVar1 = 0x3c;
		// code_r0x005458f0:
		//   iVar4 = (int)unaff_x22;
		//   if (iVar4 < 0x20) {
		//     iVar4 = iVar4 + 1;
		//   }
		//   while( true ) {
		//     if (iVar1 < iVar4) {
		//       return 0;
		//     }
		//     lVar2 = FUN_00546820();
		//     if (lVar2 != 0) break;
		//     iVar4 = iVar4 + 1;
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0x5458E4
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$OnStart @ 0x5458E4
		// // void Menu_Oyun2__OnStart (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// long FUN_005458e4(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   int in_w8;
		//   ulong uVar3;
		//   int unaff_w22;
		//
		//   if (in_w8 == 0) {
		//     iVar1 = 0x3c;
		//     if ((uRam0000000001507840 - lRam0000000001507860 < uRam0000000001507848) ||
		//        (iVar1 = 0x3c, iRam00000000014caaa0 != 0)) goto code_r0x005458f0;
		//     iVar1 = FUN_00546cc8();
		//     if (iVar1 != 0) {
		//       if (uRam0000000001507840 >> 4 < uRam00000000015078a0) {
		//         iVar1 = 0;
		//       }
		//       else {
		//         iVar1 = 0x3c;
		//         uVar3 = uRam0000000001507868;
		//         do {
		//           uVar3 = *(long *)((long)iVar1 * 8 + 0x14cacc0) + uVar3;
		//           if (uRam0000000001507870 <= uVar3) goto code_r0x005458f0;
		//           iVar1 = iVar1 + -1;
		//         } while (-1 < iVar1);
		//         iVar1 = 0;
		//       }
		//       goto code_r0x005458f0;
		//     }
		//   }
		//   iVar1 = 0x3c;
		// code_r0x005458f0:
		//   if (unaff_w22 < 0x20) {
		//     unaff_w22 = unaff_w22 + 1;
		//   }
		//   while( true ) {
		//     if (iVar1 < unaff_w22) {
		//       return 0;
		//     }
		//     lVar2 = FUN_00546820();
		//     if (lVar2 != 0) break;
		//     unaff_w22 = unaff_w22 + 1;
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0x545AE4
	public void Starting(string title, NotifyEvent callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$Starting @ 0x545AE4
		// // void Menu_Oyun2__Starting (Menu_Oyun2_o* __this, System_String_o* title, NotifyEvent_o* callback, const MethodInfo* method);
		//
		// long FUN_00545ae4(long param_1,long param_2)
		//
		// {
		//   long in_x9;
		//   long in_x10;
		//   long in_x11;
		//   long in_x12;
		//   long in_x13;
		//   ulong in_x14;
		//   ulong *puVar1;
		//   ulong in_x15;
		//   long in_x16;
		//   long *plVar2;
		//
		//   do {
		//     plVar2 = (long *)(in_x16 + in_x13);
		//     if (*(ulong *)(in_x16 + 0x2010) != in_x15) goto code_r0x00545ad8;
		//     do {
		//       puVar1 = *(ulong **)(in_x16 + (in_x14 >> 0xc & 0x3ff) * 8);
		//       param_2 = puVar1[4] + param_2;
		//       in_x14 = *puVar1;
		//       while (in_x14 == 0) {
		//         param_1 = param_1 + 1;
		//         if (param_1 == 0x3d) {
		//           return param_2;
		//         }
		//         in_x14 = *(ulong *)(in_x11 + param_1 * 8);
		//       }
		//       in_x15 = in_x14 >> 0x16;
		//       plVar2 = (long *)(in_x9 + (in_x14 >> 0x16 & 0x7ff) * 8 + in_x12);
		// code_r0x00545ad8:
		//       in_x16 = *plVar2;
		//     } while (in_x16 == in_x10);
		//   } while( true );
		// }
	}

	// RVA: 0x545B8C
	private void Pause_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$Pause_Click @ 0x545B8C
		// // void Menu_Oyun2__Pause_Click (Menu_Oyun2_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00545b8c(char *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long *plVar3;
		//   ulong unaff_x19;
		//   ulong *puVar4;
		//   ulong unaff_x22;
		//   ulong uVar5;
		//   long unaff_x24;
		//   undefined *unaff_x25;
		//   undefined *unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   char cStack000000000000003c;
		//   undefined1 auStack_450 [8];
		//   long lStack_448;
		//   ulong uStack_440;
		//   undefined *puStack_438;
		//   undefined8 uStack_430;
		//   undefined8 uStack_428;
		//   undefined8 uStack_420;
		//   undefined8 uStack_418;
		//   undefined1 *puStack_410;
		//   undefined1 **ppuStack_408;
		//   undefined1 *puStack_400;
		//   undefined8 uStack_3f8;
		//   undefined1 *puStack_3e8;
		//   undefined1 **ppuStack_3e0;
		//   undefined1 *puStack_3d8;
		//   undefined4 uStack_3d0;
		//   undefined4 uStack_3cc;
		//   undefined1 auStack_3c4 [964];
		//
		//   do {
		//     FUN_00545c8c(param_1,unaff_x19 & 0xffffffff,param_3);
		//     do {
		//       plVar3 = (long *)(unaff_x24 + (unaff_x22 >> 0x16 & 0x7ff) * 8 + unaff_x27);
		//       do {
		//         lVar2 = *plVar3;
		//         if (lVar2 == *(long *)(unaff_x24 + 0xa8)) break;
		//         plVar3 = (long *)(lVar2 + unaff_x28);
		//       } while (*(ulong *)(lVar2 + 0x2010) != unaff_x22 >> 0x16);
		//       puVar4 = *(ulong **)(lVar2 + (unaff_x22 >> 0xc & 0x3ff) * 8);
		//       uVar5 = puVar4[4];
		//       lVar2 = FUN_00543ff8(unaff_x22,0x1000);
		//       puVar1 = unaff_x26;
		//       if (lVar2 == 0) {
		//         lVar2 = FUN_00543ff8(unaff_x22,uVar5);
		//         puVar1 = unaff_x25;
		//         if (lVar2 == 0) {
		//           puVar1 = &UNK_00f7b9ae;
		//         }
		//       }
		//       FUN_00545c8c();
		//       unaff_x22 = *puVar4;
		//     } while (unaff_x22 != 0);
		//     do {
		//       unaff_x19 = unaff_x19 + 1;
		//       if (unaff_x19 == 0x3d) {
		//         FUN_00545c8c("GC_large_free_bytes: %lu\n",*(undefined8 *)(unaff_x24 + 0x20));
		//         lStack_448 = FUN_00545a98();
		//         if (lStack_448 == *(long *)(unaff_x24 + 0x20)) {
		//           return;
		//         }
		//         puStack_410 = &stack0x00000060;
		//         uStack_3cc = 0xffffff80;
		//         uStack_3d0 = 0xffffffc8;
		//         puStack_400 = auStack_450;
		//         ppuStack_408 = &puStack_410;
		//         uStack_3f8 = 0xffffff80ffffffc8;
		//         cStack000000000000003c = '\x15';
		//         uStack_440 = uVar5;
		//         puStack_438 = puVar1;
		//         uStack_430 = param_5;
		//         uStack_428 = param_6;
		//         uStack_420 = param_7;
		//         uStack_418 = param_8;
		//         puStack_3e8 = puStack_410;
		//         ppuStack_3e0 = ppuStack_408;
		//         puStack_3d8 = puStack_400;
		//         vsnprintf(auStack_3c4,0x400,"GC_large_free_bytes INCONSISTENT!! Should be: %lu\n",
		//                   &puStack_410);
		//         if (cStack000000000000003c != '\x15') {
		//           (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//           abort();
		//         }
		//         FUN_0054f1e4(auStack_3c4);
		//         return;
		//       }
		//       unaff_x22 = *(ulong *)(unaff_x19 * 8 + 0x14caad8);
		//     } while (unaff_x22 == 0);
		//     param_3 = *(undefined8 *)(unaff_x19 * 8 + 0x14cacc0);
		//     param_1 = "Free list %u (total size %lu):\n";
		//   } while( true );
		// }
	}

	// RVA: 0x545C00
	private void StartGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$StartGame @ 0x545C00
		// // void Menu_Oyun2__StartGame (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// void FUN_00545c00(void)
		//
		// {
		//   undefined *in_x3;
		//   undefined8 in_x4;
		//   undefined8 in_x5;
		//   undefined8 in_x6;
		//   undefined8 in_x7;
		//   long lVar1;
		//   long *plVar2;
		//   ulong unaff_x19;
		//   ulong *unaff_x20;
		//   ulong uVar3;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   undefined *unaff_x25;
		//   undefined *unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   char cStack000000000000003c;
		//   undefined1 auStack_450 [8];
		//   long lStack_448;
		//   ulong uStack_440;
		//   undefined *puStack_438;
		//   undefined8 uStack_430;
		//   undefined8 uStack_428;
		//   undefined8 uStack_420;
		//   undefined8 uStack_418;
		//   undefined1 *puStack_410;
		//   undefined1 **ppuStack_408;
		//   undefined1 *puStack_400;
		//   undefined8 uStack_3f8;
		//   undefined1 *puStack_3e8;
		//   undefined1 **ppuStack_3e0;
		//   undefined1 *puStack_3d8;
		//   undefined4 uStack_3d0;
		//   undefined4 uStack_3cc;
		//   undefined1 auStack_3c4 [964];
		//
		//   do {
		//     FUN_00545c8c();
		//     uVar3 = *unaff_x20;
		//     if (uVar3 == 0) {
		//       do {
		//         unaff_x19 = unaff_x19 + 1;
		//         if (unaff_x19 == 0x3d) {
		//           FUN_00545c8c("GC_large_free_bytes: %lu\n",*(undefined8 *)(unaff_x24 + 0x20));
		//           lStack_448 = FUN_00545a98();
		//           if (lStack_448 == *(long *)(unaff_x24 + 0x20)) {
		//             return;
		//           }
		//           puStack_410 = &stack0x00000060;
		//           uStack_3cc = 0xffffff80;
		//           uStack_3d0 = 0xffffffc8;
		//           puStack_400 = auStack_450;
		//           ppuStack_408 = &puStack_410;
		//           uStack_3f8 = 0xffffff80ffffffc8;
		//           cStack000000000000003c = '\x15';
		//           uStack_440 = unaff_x23;
		//           puStack_438 = in_x3;
		//           uStack_430 = in_x4;
		//           uStack_428 = in_x5;
		//           uStack_420 = in_x6;
		//           uStack_418 = in_x7;
		//           puStack_3e8 = puStack_410;
		//           ppuStack_3e0 = ppuStack_408;
		//           puStack_3d8 = puStack_400;
		//           vsnprintf(auStack_3c4,0x400,"GC_large_free_bytes INCONSISTENT!! Should be: %lu\n",
		//                     &puStack_410);
		//           if (cStack000000000000003c != '\x15') {
		//             (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//             abort();
		//           }
		//           FUN_0054f1e4(auStack_3c4);
		//           return;
		//         }
		//         uVar3 = *(ulong *)(unaff_x19 * 8 + 0x14caad8);
		//       } while (uVar3 == 0);
		//       FUN_00545c8c("Free list %u (total size %lu):\n",unaff_x19 & 0xffffffff,
		//                    *(undefined8 *)(unaff_x19 * 8 + 0x14cacc0));
		//     }
		//     plVar2 = (long *)(unaff_x24 + (uVar3 >> 0x16 & 0x7ff) * 8 + unaff_x27);
		//     do {
		//       lVar1 = *plVar2;
		//       if (lVar1 == *(long *)(unaff_x24 + 0xa8)) break;
		//       plVar2 = (long *)(lVar1 + unaff_x28);
		//     } while (*(ulong *)(lVar1 + 0x2010) != uVar3 >> 0x16);
		//     unaff_x20 = *(ulong **)(lVar1 + (uVar3 >> 0xc & 0x3ff) * 8);
		//     unaff_x23 = unaff_x20[4];
		//     lVar1 = FUN_00543ff8(uVar3,0x1000);
		//     in_x3 = unaff_x26;
		//     if (lVar1 == 0) {
		//       lVar1 = FUN_00543ff8(uVar3,unaff_x23);
		//       in_x3 = unaff_x25;
		//       if (lVar1 == 0) {
		//         in_x3 = &UNK_00f7b9ae;
		//       }
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x545C74
	private void UpdataPanelLayout() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$UpdataPanelLayout @ 0x545C74
		// // void Menu_Oyun2__UpdataPanelLayout (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// void FUN_00545c74(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
		//                  undefined8 param_9,undefined8 param_10)
		//
		// {
		//   char cStack000000000000003c;
		//   undefined8 uStack0000000000000040;
		//   undefined1 auStack_450 [8];
		//   undefined8 uStack_448;
		//   undefined8 uStack_440;
		//   undefined8 uStack_438;
		//   undefined8 uStack_430;
		//   undefined8 uStack_428;
		//   undefined8 uStack_420;
		//   undefined8 uStack_418;
		//   undefined1 *puStack_410;
		//   undefined1 **ppuStack_408;
		//   undefined1 *puStack_400;
		//   undefined8 uStack_3f8;
		//   undefined1 *puStack_3e8;
		//   undefined1 **ppuStack_3e0;
		//   undefined1 *puStack_3d8;
		//   undefined4 uStack_3d0;
		//   undefined4 uStack_3cc;
		//   undefined1 auStack_3c4 [964];
		//
		//   uStack0000000000000040 = param_10;
		//   puStack_410 = &stack0x00000060;
		//   uStack_3cc = 0xffffff80;
		//   uStack_3d0 = 0xffffffc8;
		//   puStack_400 = auStack_450;
		//   ppuStack_408 = &puStack_410;
		//   uStack_3f8 = 0xffffff80ffffffc8;
		//   cStack000000000000003c = '\x15';
		//   uStack_448 = param_1;
		//   uStack_440 = param_4;
		//   uStack_438 = param_5;
		//   uStack_430 = param_6;
		//   uStack_428 = param_7;
		//   uStack_420 = param_8;
		//   uStack_418 = param_9;
		//   puStack_3e8 = puStack_410;
		//   ppuStack_3e0 = ppuStack_408;
		//   puStack_3d8 = puStack_400;
		//   vsnprintf(auStack_3c4,0x400,"GC_large_free_bytes INCONSISTENT!! Should be: %lu\n",&puStack_410);
		//   if (cStack000000000000003c == '\x15') {
		//     FUN_0054f1e4(auStack_3c4);
		//     return;
		//   }
		//   (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x545DA4
	public void UpdateLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$UpdateLevel @ 0x545DA4
		// // void Menu_Oyun2__UpdateLevel (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// void FUN_00545da4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x546000
	public void UpdateBallCount() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$UpdateBallCount @ 0x546000
		// // void Menu_Oyun2__UpdateBallCount (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// long FUN_00546000(long param_1,long param_2)
		//
		// {
		//   long unaff_x19;
		//
		//   if (param_2 + param_1 != unaff_x19) {
		//     param_2 = 0;
		//   }
		//   return param_2;
		// }
	}

	// RVA: 0x546248
	public void UpdateTargetCount() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$UpdateTargetCount @ 0x546248
		// // void Menu_Oyun2__UpdateTargetCount (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// void FUN_00546248(long param_1)
		//
		// {
		//   long unaff_x20;
		//
		//   *(long *)(param_1 + 0xa0) = *(long *)(param_1 + 0xa0) + unaff_x20;
		//   return;
		// }
	}

	// RVA: 0x5464B0
	public void UpdateScore() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$UpdateScore @ 0x5464B0
		// // void Menu_Oyun2__UpdateScore (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// void FUN_005464b0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x546624
	public void StartTime(Action endCallback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$StartTime @ 0x546624
		// // void Menu_Oyun2__StartTime (Menu_Oyun2_o* __this, System_Action_o* endCallback, const MethodInfo* method);
		//
		// void FUN_00546624(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   lVar1 = mmap(param_1,param_2,0,param_4,param_5,0);
		//   if (lVar1 == unaff_x19) {
		//     lRam00000000015078e0 = lRam00000000015078e0 + unaff_x20;
		//     return;
		//   }
		//   (*pcRam0000000001462778)("mmap(PROT_NONE) failed");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x546700
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$Update @ 0x546700
		// // void Menu_Oyun2__Update (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// void FUN_00546700(long param_1,ulong *param_2,long param_3,ulong *param_4,int param_5)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   ulong uVar6;
		//   long lVar7;
		//
		//   uVar6 = param_2[4];
		//   uVar1 = *param_2;
		//   uVar2 = param_2[1];
		//   uVar4 = param_3 - param_1;
		//   *param_4 = uVar1;
		//   param_4[1] = uVar2;
		//   param_4[4] = uVar6 - uVar4;
		//   *(undefined1 *)((long)param_4 + 0x19) = 0;
		//   if (uVar2 == 0) {
		//     plVar5 = (long *)((long)param_5 * 8 + 0x14caad8);
		//   }
		//   else {
		//     plVar5 = (long *)((uVar2 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//     do {
		//       lVar7 = *plVar5;
		//       if (lVar7 == lRam00000000015078e8) break;
		//       plVar5 = (long *)(lVar7 + 0x2018);
		//     } while (*(ulong *)(lVar7 + 0x2010) != uVar2 >> 0x16);
		//     plVar5 = *(long **)(lVar7 + (uVar2 >> 0xc & 0x3ff) * 8);
		//   }
		//   *plVar5 = param_3;
		//   if (uVar1 != 0) {
		//     plVar5 = (long *)((uVar1 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//     do {
		//       lVar7 = *plVar5;
		//       if (lVar7 == lRam00000000015078e8) break;
		//       plVar5 = (long *)(lVar7 + 0x2018);
		//     } while (*(ulong *)(lVar7 + 0x2010) != uVar1 >> 0x16);
		//     *(long *)(*(long *)(lVar7 + (uVar1 >> 0xc & 0x3ff) * 8) + 8) = param_3;
		//   }
		//   uVar3 = uRam00000000014caac8;
		//   *(ulong *)((long)param_5 * 8 + 0x14cacc0) = *(long *)((long)param_5 * 8 + 0x14cacc0) - uVar4;
		//   *(short *)((long)param_2 + 0x1a) = (short)uVar3;
		//   param_2[4] = uVar4;
		//   FUN_00546020();
		//   *(byte *)((long)param_4 + 0x19) = *(byte *)((long)param_4 + 0x19) | 4;
		//   return;
		// }
	}

	// RVA: 0x54685C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun2$$.ctor @ 0x54685C
		// // void Menu_Oyun2___ctor (Menu_Oyun2_o* __this, const MethodInfo* method);
		//
		// long FUN_0054685c(ulong param_1,undefined8 param_2,int param_3,uint param_4,undefined8 param_5,
		//                  int param_6)
		//
		// {
		//   ulong uVar1;
		//   bool in_CY;
		//   int iVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong *puVar6;
		//   ulong in_x9;
		//   long lVar7;
		//   long *plVar8;
		//   ulong uVar9;
		//   ulong unaff_x27;
		//   ulong *puVar10;
		//   long lStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   int iStack0000000000000010;
		//   uint uStack0000000000000014;
		//   undefined8 uStack0000000000000018;
		//   long lStack0000000000000020;
		//   int iStack0000000000000028;
		//   uint uStack000000000000002c;
		//
		//   if (in_CY) {
		//     param_1 = in_x9;
		//   }
		//   if (unaff_x27 == 0) {
		//     return 0;
		//   }
		//   lStack0000000000000000 = (long)(int)param_5;
		//   lStack0000000000000020 = -param_1;
		//   uVar1 = 0x1000;
		//   if ((param_4 & 1) == 0) {
		//     uVar1 = param_1;
		//   }
		//   uStack000000000000002c = (uint)(param_3 == 2 || (long)param_1 < 0x2001 && param_3 == 0);
		//   uStack0000000000000008 = param_2;
		//   iStack0000000000000010 = param_3;
		//   uStack0000000000000014 = param_4;
		//   uStack0000000000000018 = param_5;
		//   iStack0000000000000028 = param_6;
		// code_r0x005468c0:
		//   do {
		//     plVar8 = (long *)((unaff_x27 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//     do {
		//       lVar7 = *plVar8;
		//       if (*(ulong *)(lVar7 + 0x2010) == unaff_x27 >> 0x16) break;
		//       plVar8 = (long *)(lVar7 + 0x2018);
		//     } while (lVar7 != lRam00000000015078e8);
		//     puVar10 = *(ulong **)(lVar7 + (unaff_x27 >> 0xc & 0x3ff) * 8);
		//     uVar9 = puVar10[4];
		//     if ((long)param_1 <= (long)uVar9) {
		//       if (uVar9 != param_1) {
		//         if (iStack0000000000000028 == 0) goto code_r0x00546b00;
		//         uVar3 = *puVar10;
		//         if (uVar3 != 0) {
		//           plVar8 = (long *)((uVar3 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//           do {
		//             lVar7 = *plVar8;
		//             if (*(ulong *)(lVar7 + 0x2010) == uVar3 >> 0x16) break;
		//             plVar8 = (long *)(lVar7 + 0x2018);
		//           } while (lVar7 != lRam00000000015078e8);
		//           lVar7 = *(long *)(*(long *)(lVar7 + (uVar3 >> 0xc & 0x3ff) * 8) + 0x20);
		//           if (((lVar7 < (long)uVar9) && ((long)param_1 <= lVar7)) &&
		//              (lVar7 = FUN_00543ff8(uVar3,param_1), lVar7 == 0)) goto code_r0x00546b00;
		//         }
		//       }
		//       uVar3 = uVar9;
		//       if ((uStack000000000000002c & 1) == 0) {
		//         uVar3 = unaff_x27 + uVar9 + lStack0000000000000020;
		//         uVar5 = unaff_x27;
		//         do {
		//           uVar4 = uVar5;
		//           if (uVar3 < uVar4) break;
		//           uVar5 = FUN_00543ff8(uVar4,uVar1);
		//         } while (uVar5 != 0);
		//         uVar3 = (unaff_x27 - uVar4) + uVar9;
		//         if ((long)uVar3 < (long)param_1) {
		//           if ((lRam0000000001462768 < (long)param_1) &&
		//              (lRam0000000001462768 < (long)(uVar9 - param_1))) {
		//             lRam00000000014caeb8 = lRam00000000014caeb8 + 1;
		//             uVar3 = uVar9;
		//             if (lRam00000000014629a8 <= lRam00000000014caeb8) {
		//               (*pcRam0000000001462788)
		//                         ("GC Warning: Repeated allocation of very large block (appr. size %ld):\n\tMay lead to memory leak and poor performance\n"
		//                          ,param_1);
		//               lRam00000000014caeb8 = 0;
		//             }
		//           }
		//           else if ((((param_1 == 0x1000) && (uVar3 == 0)) &&
		//                    ((*(byte *)((long)puVar10 + 0x19) >> 1 & 1) == 0)) && (iRam00000000014caec0 == 0)
		//                   ) {
		//             uRam00000000014caec4 = uRam00000000014caec4 + 1;
		//             if ((uRam00000000014caec4 & 3) == 0) {
		//               uVar5 = puVar10[1];
		//               uVar3 = unaff_x27 + (uVar9 & 0xfffffffffffff000);
		//               lRam0000000001507860 = lRam0000000001507860 - uVar9;
		//               lRam0000000001507888 = lRam0000000001507888 + uVar9;
		//               FUN_00545dcc(puVar10,uStack0000000000000018);
		//               if (unaff_x27 < uVar3) {
		//                 lVar7 = 0;
		//                 do {
		//                   if (lVar7 != 0) {
		//                     puVar10 = (ulong *)FUN_00545014(unaff_x27 + lVar7);
		//                   }
		//                   if ((puVar10 != (ulong *)0x0) &&
		//                      (FUN_00546d84(puVar10,unaff_x27 + lVar7,0x1000,0,0), iRam00000000014caaa4 != 0)
		//                      ) {
		//                     memset(unaff_x27 + lVar7,0,0x1000);
		//                   }
		//                   lVar7 = lVar7 + 0x1000;
		//                 } while (unaff_x27 + lVar7 < uVar3);
		//               }
		//               if (uVar5 == 0) {
		//                 unaff_x27 = *(ulong *)(lStack0000000000000000 * 8 + 0x14caad8);
		//                 if (unaff_x27 == 0) {
		//                   return 0;
		//                 }
		//                 goto code_r0x005468c0;
		//               }
		//               plVar8 = (long *)((uVar5 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//               do {
		//                 lVar7 = *plVar8;
		//                 if (lVar7 == lRam00000000015078e8) break;
		//                 plVar8 = (long *)(lVar7 + 0x2018);
		//               } while (*(ulong *)(lVar7 + 0x2010) != uVar5 >> 0x16);
		//               puVar10 = *(ulong **)(lVar7 + (uVar5 >> 0xc & 0x3ff) * 8);
		//               uVar3 = 0;
		//               unaff_x27 = uVar5;
		//             }
		//             else {
		//               uVar3 = 0;
		//             }
		//           }
		//         }
		//         else if (uVar4 != unaff_x27) {
		//           if ((iStack0000000000000028 == 2) && ((*(byte *)((long)puVar10 + 0x19) >> 1 & 1) != 0))
		//           goto code_r0x00546b00;
		//           puVar6 = (ulong *)FUN_00545014(uVar4);
		//           if (puVar6 != (ulong *)0x0) {
		//             if ((*(byte *)((long)puVar10 + 0x19) >> 1 & 1) != 0) {
		//               FUN_005464bc(unaff_x27,puVar10[4]);
		//               *(byte *)((long)puVar10 + 0x19) = *(byte *)((long)puVar10 + 0x19) & 0xfd;
		//             }
		//             FUN_005466fc(unaff_x27,puVar10,uVar4,puVar6,uStack0000000000000018);
		//             puVar10 = puVar6;
		//             unaff_x27 = uVar4;
		//           }
		//         }
		//       }
		//       if ((long)param_1 <= (long)uVar3) {
		//         if ((*(byte *)((long)puVar10 + 0x19) >> 1 & 1) != 0) {
		//           FUN_005464bc(unaff_x27,puVar10[4]);
		//           *(byte *)((long)puVar10 + 0x19) = *(byte *)((long)puVar10 + 0x19) & 0xfd;
		//         }
		//         lVar7 = FUN_00546670(unaff_x27,puVar10,param_1,uStack0000000000000018);
		//         if (lVar7 == 0) {
		//           return 0;
		//         }
		//         iVar2 = FUN_005451c8(lVar7,param_1);
		//         if (iVar2 == 0) {
		//           return 0;
		//         }
		//         iVar2 = FUN_00546d84(puVar10,lVar7,uStack0000000000000008,iStack0000000000000010,
		//                              uStack0000000000000014);
		//         if (iVar2 == 0) {
		//           FUN_00545308(lVar7,param_1);
		//           return 0;
		//         }
		//         uRam00000000014caec8 = 0;
		//         lRam0000000001507860 = lRam0000000001507860 - param_1;
		//         return lVar7;
		//       }
		//     }
		// code_r0x00546b00:
		//     unaff_x27 = *puVar10;
		//     if (unaff_x27 == 0) {
		//       return 0;
		//     }
		//   } while( true );
		// }
	}
}
