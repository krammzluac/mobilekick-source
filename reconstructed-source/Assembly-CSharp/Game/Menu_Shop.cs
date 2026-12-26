// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3951 | Namespace: (global) | Type: Menu_Shop
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Shop : BaseGUIMenu
{
	// Fields
	public static Menu_Shop current; // 0x0
	public BitControl btn_buyNoAds; // 0x50
	public BitControl text_noAdsPrice; // 0x58

	// Methods

	// RVA: 0x54FB54
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$OnAwake @ 0x54FB54
		// // void Menu_Shop__OnAwake (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_0054fb54(void)
		//
		// {
		//   bool bVar1;
		//   ulong *puVar2;
		//   bool bVar3;
		//   undefined8 extraout_x1;
		//   undefined8 uVar4;
		//   undefined8 extraout_x1_00;
		//   undefined8 *puVar5;
		//   undefined1 *puVar6;
		//   int iVar7;
		//   undefined1 *puVar8;
		//   undefined1 *puVar9;
		//   undefined1 *puVar10;
		//   long lVar11;
		//   long *plVar12;
		//   undefined1 auVar13 [16];
		//
		//   auVar13 = pthread_self();
		//   uVar4 = auVar13._8_8_;
		//   if (iRam00000000014cb310 == 0) {
		//     FUN_0054f064();
		//     uVar4 = extraout_x1_00;
		//   }
		//   puVar10 = (undefined1 *)0x0;
		//   bVar3 = false;
		//   iVar7 = 0;
		//   lVar11 = 0;
		//   do {
		//     for (plVar12 = *(long **)(lVar11 * 8 + 0x14cb318); plVar12 != (long *)0x0;
		//         plVar12 = (long *)*plVar12) {
		//       if ((*(byte *)(plVar12 + 4) & 1) == 0) {
		//         puVar5 = (undefined8 *)plVar12[10];
		//         if (plVar12[1] == auVar13._0_8_) {
		//           bVar3 = true;
		//           puVar8 = &stack0xfffffffffffffff0;
		//         }
		//         else {
		//           puVar8 = (undefined1 *)plVar12[3];
		//           if ((puVar5 != (undefined8 *)0x0) && ((undefined1 *)*puVar5 == puVar8)) {
		//             puVar5 = (undefined8 *)puVar5[1];
		//           }
		//         }
		//         puVar2 = (ulong *)(plVar12 + 5);
		//         if ((*(byte *)(plVar12 + 4) & 4) != 0) {
		//           puVar2 = (ulong *)0x14cb2a8;
		//         }
		//         if (puVar8 == (undefined1 *)0x0) {
		//           (*pcRam0000000001462778)("GC_push_all_stacks: sp not set!",uVar4,puVar5);
		//                     /* WARNING: Subroutine does not return */
		//           abort();
		//         }
		//         puVar6 = (undefined1 *)plVar12[6];
		//         puVar9 = (undefined1 *)*puVar2;
		//         iVar7 = iVar7 + 1;
		//         if (((puVar6 != (undefined1 *)0x0) && (puVar6 <= puVar8)) && (puVar8 <= puVar6 + plVar12[7])
		//            ) {
		//           puVar9 = puVar6 + plVar12[7];
		//         }
		//         FUN_0054db34(puVar8,puVar9);
		//         puVar10 = puVar9 + ((long)puVar10 - (long)puVar8);
		//         uVar4 = extraout_x1;
		//       }
		//     }
		//     bVar1 = lVar11 < 0xff;
		//     lVar11 = lVar11 + 1;
		//   } while (bVar1);
		//   if (iRam00000000014caa78 == 2) {
		//     FUN_00543d70("Pushed %d thread stacks\n",iVar7);
		//   }
		//   if (iRam00000000014cbb18 != 0 || bVar3) {
		//     puRam00000000014caf10 = puVar10;
		//     return;
		//   }
		//   (*pcRam0000000001462778)("Collecting from unknown thread");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x54FBB0
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$OnStart @ 0x54FBB0
		// // void Menu_Shop__OnStart (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_0054fbb0(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   ulong *puVar1;
		//   undefined8 extraout_x1;
		//   ulong *puVar2;
		//   ulong uVar3;
		//   int unaff_w19;
		//   long unaff_x20;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long unaff_x23;
		//   int unaff_w24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   ulong *unaff_x27;
		//   long *unaff_x28;
		//   ulong unaff_x29;
		//
		//   do {
		//     if ((*(byte *)(unaff_x28 + 4) & 1) == 0) {
		//       puVar2 = (ulong *)unaff_x28[10];
		//       if (unaff_x28[1] == unaff_x20) {
		//         unaff_w24 = 1;
		//         uVar4 = unaff_x29;
		//       }
		//       else {
		//         uVar4 = unaff_x28[3];
		//         if ((puVar2 != (ulong *)0x0) && (*puVar2 == uVar4)) {
		//           puVar2 = (ulong *)puVar2[1];
		//         }
		//       }
		//       puVar1 = (ulong *)(unaff_x28 + 5);
		//       if ((*(byte *)(unaff_x28 + 4) & 4) != 0) {
		//         puVar1 = unaff_x27;
		//       }
		//       if (uVar4 == 0) {
		//         (*pcRam0000000001462778)("GC_push_all_stacks: sp not set!",param_2,puVar2);
		//                     /* WARNING: Subroutine does not return */
		//         abort();
		//       }
		//       uVar3 = unaff_x28[6];
		//       uVar5 = *puVar1;
		//       unaff_w19 = unaff_w19 + 1;
		//       if (((uVar3 != 0) && (uVar3 <= uVar4)) && (uVar4 <= unaff_x28[7] + uVar3)) {
		//         uVar5 = unaff_x28[7] + uVar3;
		//       }
		//       FUN_0054db34(uVar4,uVar5);
		//       unaff_x23 = (unaff_x23 - uVar4) + uVar5;
		//       param_2 = extraout_x1;
		//     }
		//     unaff_x28 = (long *)*unaff_x28;
		//     while (unaff_x28 == (long *)0x0) {
		//       if (0xfe < unaff_x25) {
		//         if (iRam00000000014caa78 == 2) {
		//           FUN_00543d70("Pushed %d thread stacks\n",unaff_w19);
		//         }
		//         if (iRam00000000014cbb18 != 0 || unaff_w24 != 0) {
		//           lRam00000000014caf10 = unaff_x23;
		//           return;
		//         }
		//         (*pcRam0000000001462778)("Collecting from unknown thread");
		//                     /* WARNING: Subroutine does not return */
		//         abort();
		//       }
		//       unaff_x28 = *(long **)(unaff_x26 + (unaff_x25 + 1) * 8);
		//       unaff_x25 = unaff_x25 + 1;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x54FC40
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$OnShow @ 0x54FC40
		// // void Menu_Shop__OnShow (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_0054fc40(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   ulong *puVar1;
		//   undefined8 extraout_x1;
		//   ulong *puVar2;
		//   ulong uVar3;
		//   int unaff_w19;
		//   long unaff_x20;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long unaff_x23;
		//   int unaff_w24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   ulong *unaff_x27;
		//   long *unaff_x28;
		//   ulong unaff_x29;
		//
		//   while( true ) {
		//     for (; unaff_x28 != (long *)0x0; unaff_x28 = (long *)*unaff_x28) {
		//       if ((*(byte *)(unaff_x28 + 4) & 1) == 0) {
		//         puVar2 = (ulong *)unaff_x28[10];
		//         if (unaff_x28[1] == unaff_x20) {
		//           unaff_w24 = 1;
		//           uVar4 = unaff_x29;
		//         }
		//         else {
		//           uVar4 = unaff_x28[3];
		//           if ((puVar2 != (ulong *)0x0) && (*puVar2 == uVar4)) {
		//             puVar2 = (ulong *)puVar2[1];
		//           }
		//         }
		//         puVar1 = (ulong *)(unaff_x28 + 5);
		//         if ((*(byte *)(unaff_x28 + 4) & 4) != 0) {
		//           puVar1 = unaff_x27;
		//         }
		//         if (uVar4 == 0) {
		//           (*pcRam0000000001462778)("GC_push_all_stacks: sp not set!",param_2,puVar2);
		//                     /* WARNING: Subroutine does not return */
		//           abort();
		//         }
		//         uVar3 = unaff_x28[6];
		//         uVar5 = *puVar1;
		//         unaff_w19 = unaff_w19 + 1;
		//         if (((uVar3 != 0) && (uVar3 <= uVar4)) && (uVar4 <= unaff_x28[7] + uVar3)) {
		//           uVar5 = unaff_x28[7] + uVar3;
		//         }
		//         FUN_0054db34(uVar4,uVar5);
		//         unaff_x23 = (unaff_x23 - uVar4) + uVar5;
		//         param_2 = extraout_x1;
		//       }
		//     }
		//     if (0xfe < unaff_x25) break;
		//     unaff_x28 = *(long **)(unaff_x26 + (unaff_x25 + 1) * 8);
		//     unaff_x25 = unaff_x25 + 1;
		//   }
		//   if (iRam00000000014caa78 == 2) {
		//     FUN_00543d70("Pushed %d thread stacks\n",unaff_w19);
		//   }
		//   if (iRam00000000014cbb18 != 0 || unaff_w24 != 0) {
		//     lRam00000000014caf10 = unaff_x23;
		//     return;
		//   }
		//   (*pcRam0000000001462778)("Collecting from unknown thread");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x54FF38
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$OnNextClick @ 0x54FF38
		// // void Menu_Shop__OnNextClick (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_0054ff38(void)
		//
		// {
		//   int iVar1;
		//
		//   iVar1 = sigdelset();
		//   if ((iVar1 == 0) && (iVar1 = sigdelset(), iVar1 == 0)) {
		//     return;
		//   }
		//   (*pcRam0000000001462778)("sigdelset failed");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x550000
	private void BuyNoAds_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$BuyNoAds_Click @ 0x550000
		// // void Menu_Shop__BuyNoAds_Click (Menu_Shop_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00550000(undefined4 *param_1)
		//
		// {
		//   undefined4 uVar1;
		//   bool in_ZR;
		//
		//   if (in_ZR) {
		//     uVar1 = *param_1;
		//     FUN_00550038();
		//     *param_1 = uVar1;
		//     return;
		//   }
		//   (*pcRam0000000001462778)("Bad signal in suspend_handler");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x54FCBC
	public void UpdateButtons() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$UpdateButtons @ 0x54FCBC
		// // void Menu_Shop__UpdateButtons (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_0054fcbc(code *param_1)
		//
		// {
		//   (*param_1)("GC_push_all_stacks: sp not set!");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x54FD40
	public void UpdatePrices() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$UpdatePrices @ 0x54FD40
		// // void Menu_Shop__UpdatePrices (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_0054fd40(ulong param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   uint uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long *plVar7;
		//   long lVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   ulong uVar11;
		//   long unaff_x24;
		//   uint unaff_w25;
		//   ulong uVar12;
		//   ulong uVar13;
		//   uint unaff_w27;
		//   long unaff_x28;
		//   undefined8 in_stack_00000000;
		//   code *in_stack_00000008;
		//
		//   uVar13 = 0;
		//   uVar4 = 0;
		//   lVar1 = unaff_x24 + 0x840;
		//   uVar12 = (ulong)(unaff_w25 & 0xffff | 0x80000);
		//   do {
		//     uVar2 = *(ulong *)(lVar1 + uVar13 * 0x10 + uVar12);
		//     uVar9 = uVar2;
		//     do {
		//       uVar4 = uVar4 + 1;
		//       lVar3 = uVar13 * 0x10;
		//       uVar13 = (ulong)uVar4;
		//       uVar9 = uVar9 + *(long *)(lVar1 + lVar3 + (ulong)(unaff_w27 & 0xffff | 0x80000));
		//       if (param_1 <= uVar4) break;
		//     } while (*(ulong *)(lVar1 + uVar13 * 0x10 + uVar12) == uVar9);
		//     if (uVar2 < uVar9) {
		//       lVar3 = *(long *)(unaff_x24 + 0x8e8);
		//       do {
		//         lVar5 = 0;
		//         uVar10 = 0;
		//         do {
		//           for (uVar6 = *(ulong *)(unaff_x28 + 0xad8 + lVar5 * 8); uVar6 != 0;
		//               uVar6 = **(ulong **)(lVar8 + (uVar6 >> 0xc & 0x3ff) * 8)) {
		//             uVar11 = uVar10;
		//             if ((uVar2 <= uVar6) && (uVar11 = uVar6, uVar10 <= uVar6 && uVar10 != 0)) {
		//               uVar11 = uVar10;
		//             }
		//             plVar7 = (long *)((long)&__DT_RELA[0xada6].r_offset +
		//                              (uVar6 >> 0x16 & 0x7ff) * 8 + unaff_x24);
		//             do {
		//               lVar8 = *plVar7;
		//               if (lVar8 == lVar3) break;
		//               plVar7 = (long *)(lVar8 + 0x2018);
		//             } while (*(ulong *)(lVar8 + 0x2010) != uVar6 >> 0x16);
		//             uVar10 = uVar11;
		//           }
		//           lVar5 = lVar5 + 1;
		//         } while (lVar5 != 0x3d);
		//         if ((uVar10 == 0) || (uVar9 < uVar10)) {
		//           (*in_stack_00000008)(in_stack_00000000,uVar2,uVar9);
		//           break;
		//         }
		//         if (uVar10 != uVar2) {
		//           (*in_stack_00000008)(in_stack_00000000,uVar2,uVar10);
		//           lVar3 = *(long *)(unaff_x24 + 0x8e8);
		//         }
		//         plVar7 = (long *)((long)&__DT_RELA[0xada6].r_offset +
		//                          (uVar10 >> 0x16 & 0x7ff) * 8 + unaff_x24);
		//         do {
		//           lVar5 = *plVar7;
		//           if (lVar5 == lVar3) break;
		//           plVar7 = (long *)(lVar5 + 0x2018);
		//         } while (*(ulong *)(lVar5 + 0x2010) != uVar10 >> 0x16);
		//         uVar2 = uVar10 + *(long *)(*(long *)(lVar5 + (uVar10 >> 0xc & 0x3ff) * 8) + 0x20);
		//       } while (uVar2 < uVar9);
		//     }
		//     param_1 = uRam00000000014caea8;
		//     if (uRam00000000014caea8 <= uVar13) {
		//       return;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x5500B0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Shop$$.ctor @ 0x5500B0
		// // void Menu_Shop___ctor (Menu_Shop_o* __this, const MethodInfo* method);
		//
		// void FUN_005500b0(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x005500d4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam0000000001462788)("GC Warning: Duplicate suspend signal in thread %p\n",param_1);
		//   return;
		// }
	}
}
