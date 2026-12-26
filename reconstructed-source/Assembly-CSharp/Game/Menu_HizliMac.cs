// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3929 | Namespace: (global) | Type: Menu_HizliMac
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_HizliMac : BaseGUIMenu
{
	// Fields
	public static Menu_HizliMac current; // 0x0
	public GridController grid1; // 0x50
	public GridController grid2; // 0x58
	public BitControl btn_n1; // 0x60
	public BitControl btn_b1; // 0x68
	public BitControl btn_n2; // 0x70
	public BitControl btn_b2; // 0x78
	private List<DataTeam> _teams1; // 0x80
	private List<DataTeam> _teams2; // 0x88
	private List<DataTeam> _teams; // 0x90
	private int _limit; // 0x98
	private int _start1; // 0x9C
	private int _start2; // 0xA0
	private GridRow _selRow1; // 0xA8
	private GridRow _selRow2; // 0xB0

	// Methods

	// RVA: 0x53C314
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$OnAwake @ 0x53C314
		// // void Menu_HizliMac__OnAwake (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053c314(long param_1,long param_2)
		//
		// {
		//   undefined8 in_x9;
		//   undefined8 *in_x10;
		//   long *plVar1;
		//   int unaff_w19;
		//   long *unaff_x20;
		//
		//   while( true ) {
		//     param_1 = param_1 + 0x10;
		//     *in_x10 = in_x9;
		//     in_x10[1] = 0;
		//     if (param_1 == 0x400) break;
		//     in_x10 = (undefined8 *)(param_2 + param_1);
		//   }
		//   plVar1 = (long *)*unaff_x20;
		//   plRam00000000014ca948 = unaff_x20;
		//   unaff_x20[1] = unaff_x20[2];
		//   *plVar1 = (long)unaff_w19;
		//   plVar1[1] = 1;
		//   return 1;
		// }
	}

	// RVA: 0x53C370
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$OnStart @ 0x53C370
		// // void Menu_HizliMac__OnStart (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// void FUN_0053c370(int param_1,ulong param_2)
		//
		// {
		//   long *plVar1;
		//   uint uVar2;
		//
		//   if (uRam00000000014ca940 == 0) {
		//     uRam00000000014ca940 = 1;
		//   }
		//   else {
		//     uVar2 = 0;
		//     do {
		//       plVar1 = (long *)(*plRam00000000014ca948 + (ulong)uVar2 * 0x10);
		//       if (*plVar1 == (long)param_1) {
		//         *plVar1 = (long)param_1;
		//         goto code_r0x0053c450;
		//       }
		//       uVar2 = uVar2 + 1;
		//     } while (uVar2 < uRam00000000014ca940);
		//     uVar2 = 0;
		//     plVar1 = (long *)*plRam00000000014ca948;
		//     do {
		//       if (*plVar1 == -1) goto code_r0x0053c440;
		//       uVar2 = uVar2 + 1;
		//       plVar1 = plVar1 + 2;
		//     } while (uVar2 < uRam00000000014ca940);
		//     uRam00000000014ca940 = uRam00000000014ca940 + 1;
		//   }
		//   if (uRam00000000014ca944 < uRam00000000014ca940) {
		//     uRam00000000014ca944 = uRam00000000014ca944 << 1;
		//     FUN_0053c464(plRam00000000014ca948,uRam00000000014ca944,0xffffffffffffffff,0);
		//   }
		//   plVar1 = (long *)(*plRam00000000014ca948 + (ulong)(uRam00000000014ca940 - 1) * 0x10);
		// code_r0x0053c440:
		//   *plVar1 = (long)param_1;
		// code_r0x0053c450:
		//   *(uint *)(plVar1 + 1) = (uint)param_2 & 1 | ((uint)(param_2 >> 1) & 1) << 2;
		//   *(undefined4 *)((long)plVar1 + 0xc) = 0;
		//   return;
		// }
	}

	// RVA: 0x53C5C0
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$OnShow @ 0x53C5C0
		// // void Menu_HizliMac__OnShow (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053c5c0(void)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   uint uVar3;
		//   bool in_ZR;
		//   byte bVar4;
		//   int iVar5;
		//   long lVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   code *unaff_x20;
		//   ulong uVar9;
		//   long unaff_x22;
		//   long unaff_x23;
		//   int unaff_w24;
		//   long *plVar10;
		//   int iStack0000000000000000;
		//   int iStack0000000000000004;
		//   int iStack0000000000000008;
		//   int iStack000000000000000c;
		//
		//   if ((in_ZR) || (unaff_w24 == -1)) {
		//     if (iStack0000000000000000 == 9) {
		//       uVar9 = (ulong)*(uint *)(unaff_x22 + 0x940);
		//       plVar10 = *(long **)(unaff_x23 + 0x948);
		//       iStack0000000000000008 = 0;
		//       if ((int)*(uint *)(unaff_x22 + 0x940) < 1) {
		//         unaff_w24 = 0;
		//         iStack0000000000000004 = unaff_w24;
		//       }
		//       else {
		//         lVar6 = 0;
		//         unaff_w24 = 0;
		//         do {
		//           plVar1 = (long *)(*plVar10 + lVar6);
		//           if (*plVar1 != -1) {
		//             iVar5 = FUN_005309f0(plVar1,0,(long)&stack0x00000008 + 4,&stack0x00000008);
		//             if (iVar5 == -3) {
		//               if (iStack0000000000000008 == 9) {
		//                 unaff_w24 = unaff_w24 + 1;
		//                 lVar2 = *plVar10 + lVar6;
		//                 *(uint *)(lVar2 + 0xc) = *(uint *)(lVar2 + 0xc) | 0x20;
		//               }
		//             }
		//             else if (0 < iStack000000000000000c) {
		//               unaff_w24 = unaff_w24 + 1;
		//             }
		//           }
		//           uVar9 = uVar9 - 1;
		//           lVar6 = lVar6 + 0x10;
		//           iStack0000000000000004 = unaff_w24;
		//         } while (uVar9 != 0);
		//       }
		//     }
		//     else if (iStack0000000000000000 == 4) {
		//       FUN_005142e8();
		//       return 0;
		//     }
		//   }
		//   if (unaff_w24 != -1) {
		//     if ((unaff_w24 != 0) && (uVar7 = *(uint *)(unaff_x22 + 0x940), uVar7 != 0)) {
		//       uVar8 = 0;
		//       do {
		//         lVar6 = *(long *)(**(long **)(unaff_x23 + 0x948) + (ulong)uVar8 * 0x10);
		//         if ((lVar6 != -1) &&
		//            (uVar3 = *(uint *)(**(long **)(unaff_x23 + 0x948) + (ulong)uVar8 * 0x10 + 0xc),
		//            uVar3 != 0)) {
		//           bVar4 = (uVar3 & 0x39) != 0;
		//           if ((uVar3 & 0x3c) != 0) {
		//             bVar4 = bVar4 | 2;
		//           }
		//           if ((uVar3 & 0x38) != 0) {
		//             bVar4 = bVar4 | 4;
		//           }
		//           (*unaff_x20)(lVar6,bVar4);
		//           iStack0000000000000004 = iStack0000000000000004 + -1;
		//           if (iStack0000000000000004 == 0) {
		//             return 0;
		//           }
		//           uVar7 = *(uint *)(unaff_x22 + 0x940);
		//         }
		//         uVar8 = uVar8 + 1;
		//       } while (uVar8 < uVar7);
		//     }
		//     return 0;
		//   }
		//   return 0xffffffff;
		// }
	}

	// RVA: 0x53C644
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$OnBackClick @ 0x53C644
		// // void Menu_HizliMac__OnBackClick (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053c644(long param_1)
		//
		// {
		//   uint uVar1;
		//   byte bVar2;
		//   int iVar3;
		//   long lVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   code *unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   int unaff_w24;
		//   long *unaff_x25;
		//   long unaff_x26;
		//   int iStack0000000000000004;
		//   int iStack0000000000000008;
		//   int iStack000000000000000c;
		//
		//   do {
		//     unaff_w24 = unaff_w24 + 1;
		//     *(uint *)(param_1 + unaff_x26 + 0xc) = *(uint *)(param_1 + unaff_x26 + 0xc) | 0x20;
		//     do {
		//       while( true ) {
		//         do {
		//           unaff_x21 = unaff_x21 + -1;
		//           unaff_x26 = unaff_x26 + 0x10;
		//           if (unaff_x21 == 0) {
		//             if (unaff_w24 == -1) {
		//               return 0xffffffff;
		//             }
		//             if (unaff_w24 != 0) {
		//               uVar5 = *(uint *)(unaff_x22 + 0x940);
		//               if (uVar5 == 0) {
		//                 return 0;
		//               }
		//               uVar6 = 0;
		//               iStack0000000000000004 = unaff_w24;
		//               do {
		//                 lVar4 = *(long *)(**(long **)(unaff_x23 + 0x948) + (ulong)uVar6 * 0x10);
		//                 if ((lVar4 != -1) &&
		//                    (uVar1 = *(uint *)(**(long **)(unaff_x23 + 0x948) + (ulong)uVar6 * 0x10 + 0xc),
		//                    uVar1 != 0)) {
		//                   bVar2 = (uVar1 & 0x39) != 0;
		//                   if ((uVar1 & 0x3c) != 0) {
		//                     bVar2 = bVar2 | 2;
		//                   }
		//                   if ((uVar1 & 0x38) != 0) {
		//                     bVar2 = bVar2 | 4;
		//                   }
		//                   (*unaff_x20)(lVar4,bVar2);
		//                   iStack0000000000000004 = iStack0000000000000004 + -1;
		//                   if (iStack0000000000000004 == 0) {
		//                     return 0;
		//                   }
		//                   uVar5 = *(uint *)(unaff_x22 + 0x940);
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 if (uVar5 <= uVar6) {
		//                   return 0;
		//                 }
		//               } while( true );
		//             }
		//             return 0;
		//           }
		//         } while (*(long *)(*unaff_x25 + unaff_x26) == -1);
		//         iVar3 = FUN_005309f0((long *)(*unaff_x25 + unaff_x26),0,(long)&stack0x00000008 + 4,
		//                              &stack0x00000008);
		//         if (iVar3 == -3) break;
		//         if (0 < iStack000000000000000c) {
		//           unaff_w24 = unaff_w24 + 1;
		//         }
		//       }
		//     } while (iStack0000000000000008 != 9);
		//     param_1 = *unaff_x25;
		//   } while( true );
		// }
	}

	// RVA: 0x53C6C0
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$OnNextClick @ 0x53C6C0
		// // void Menu_HizliMac__OnNextClick (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053c6c0(long param_1)
		//
		// {
		//   uint uVar1;
		//   byte bVar2;
		//   uint in_w8;
		//   uint in_w9;
		//   code *unaff_x20;
		//   uint unaff_w21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   ulong unaff_x24;
		//   undefined8 in_stack_00000000;
		//
		//   do {
		//     if (in_w9 != 0) {
		//       bVar2 = (in_w9 & unaff_w21) != 0;
		//       if ((in_w9 & 0x3c) != 0) {
		//         bVar2 = bVar2 | 2;
		//       }
		//       if ((in_w9 & 0x38) != 0) {
		//         bVar2 = bVar2 | 4;
		//       }
		//       (*unaff_x20)(param_1,bVar2);
		//       in_stack_00000000._4_4_ = in_stack_00000000._4_4_ + -1;
		//       if (in_stack_00000000._4_4_ == 0) {
		//         return 0;
		//       }
		//       in_w8 = *(uint *)(unaff_x22 + 0x940);
		//     }
		//     do {
		//       uVar1 = (int)unaff_x24 + 1;
		//       unaff_x24 = (ulong)uVar1;
		//       if (in_w8 <= uVar1) {
		//         return 0;
		//       }
		//       param_1 = *(long *)(**(long **)(unaff_x23 + 0x948) + unaff_x24 * 0x10);
		//     } while (param_1 == -1);
		//     in_w9 = *(uint *)(**(long **)(unaff_x23 + 0x948) + unaff_x24 * 0x10 + 0xc);
		//   } while( true );
		// }
	}

	// RVA: 0x53C750
	public override bool OnMenuClick(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$OnMenuClick @ 0x53C750
		// // bool Menu_HizliMac__OnMenuClick (Menu_HizliMac_o* __this, int32_t id, const MethodInfo* method);
		//
		// void FUN_0053c750(long *param_1,undefined8 *param_2,ulong param_3,undefined8 *param_4)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   undefined8 *puVar6;
		//   undefined8 *puVar7;
		//   undefined8 *puVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//
		//   if (param_3 != 0) {
		//     puVar4 = (undefined8 *)param_1[1];
		//     if ((ulong)(param_1[2] - (long)puVar4 >> 4) < param_3) {
		//       lVar1 = FUN_004efd64(param_1,param_3,"vector::_M_fill_insert");
		//       lVar3 = *param_1;
		//       puVar2 = (undefined8 *)FUN_004efdbc(param_1,lVar1);
		//       puVar4 = (undefined8 *)((long)puVar2 + ((long)param_2 - lVar3));
		//       uVar5 = param_3;
		//       do {
		//         uVar9 = *param_4;
		//         uVar5 = uVar5 - 1;
		//         puVar4[1] = param_4[1];
		//         *puVar4 = uVar9;
		//         puVar4 = puVar4 + 2;
		//       } while (uVar5 != 0);
		//       puVar4 = puVar2;
		//       for (puVar6 = (undefined8 *)*param_1; puVar6 != param_2; puVar6 = puVar6 + 2) {
		//         uVar9 = *puVar6;
		//         puVar4[1] = puVar6[1];
		//         *puVar4 = uVar9;
		//         puVar4 = puVar4 + 2;
		//       }
		//       puVar7 = (undefined8 *)param_1[1];
		//       puVar4 = puVar4 + param_3 * 2;
		//       puVar6 = puVar4;
		//       if (puVar7 != param_2) {
		//         do {
		//           puVar8 = param_2 + 2;
		//           uVar9 = *param_2;
		//           puVar4 = puVar6 + 2;
		//           puVar6[1] = param_2[1];
		//           *puVar6 = uVar9;
		//           param_2 = puVar8;
		//           puVar6 = puVar4;
		//         } while (puVar7 != puVar8);
		//       }
		//       if (*param_1 != 0) {
		//         _ZdlPv();
		//       }
		//       *param_1 = (long)puVar2;
		//       param_1[1] = (long)puVar4;
		//       param_1[2] = (long)(puVar2 + lVar1 * 2);
		//     }
		//     else {
		//       uVar11 = param_4[1];
		//       uVar9 = *param_4;
		//       uVar5 = (long)puVar4 - (long)param_2 >> 4;
		//       lVar1 = uVar5 - param_3;
		//       if (uVar5 < param_3 || lVar1 == 0) {
		//         puVar2 = puVar4;
		//         if (param_3 - uVar5 != 0) {
		//           do {
		//             lVar1 = lVar1 + 1;
		//             puVar2[1] = uVar11;
		//             *puVar2 = uVar9;
		//             puVar2 = puVar2 + 2;
		//           } while (lVar1 != 0);
		//           puVar2 = (undefined8 *)param_1[1];
		//         }
		//         puVar6 = puVar2 + (param_3 - uVar5) * 2;
		//         param_1[1] = (long)puVar6;
		//         puVar7 = param_2;
		//         if (param_2 == puVar4) {
		//           param_1[1] = (long)(puVar2 + param_3 * 2);
		//         }
		//         else {
		//           do {
		//             puVar2 = puVar7 + 2;
		//             uVar10 = *puVar7;
		//             puVar6[1] = puVar7[1];
		//             *puVar6 = uVar10;
		//             puVar6 = puVar6 + 2;
		//             puVar7 = puVar2;
		//           } while (puVar4 != puVar2);
		//           param_1[1] = param_1[1] + uVar5 * 0x10;
		//           do {
		//             puVar2 = param_2 + 2;
		//             param_2[1] = uVar11;
		//             *param_2 = uVar9;
		//             param_2 = puVar2;
		//           } while (puVar4 != puVar2);
		//         }
		//       }
		//       else {
		//         puVar2 = puVar4;
		//         if (param_3 * -0x10 != 0) {
		//           lVar1 = 0;
		//           do {
		//             puVar2 = (undefined8 *)((long)puVar4 + lVar1 + param_3 * -0x10);
		//             uVar10 = *puVar2;
		//             ((undefined8 *)((long)puVar4 + lVar1))[1] = puVar2[1];
		//             *(undefined8 *)((long)puVar4 + lVar1) = uVar10;
		//             lVar1 = lVar1 + 0x10;
		//           } while (param_3 * -0x10 + lVar1 != 0);
		//           puVar2 = (undefined8 *)param_1[1];
		//         }
		//         uVar5 = (long)puVar4 + (param_3 * -0x10 - (long)param_2);
		//         param_1[1] = (long)(puVar2 + param_3 * 2);
		//         if (0 < (long)uVar5) {
		//           lVar1 = (uVar5 >> 4) + 1;
		//           do {
		//             puVar2 = puVar4 + -2;
		//             uVar10 = puVar2[param_3 * -2];
		//             lVar1 = lVar1 + -1;
		//             puVar4[-1] = (puVar2 + param_3 * -2)[1];
		//             *puVar2 = uVar10;
		//             puVar4 = puVar2;
		//           } while (1 < lVar1);
		//         }
		//         for (lVar1 = param_3 << 4; lVar1 != 0; lVar1 = lVar1 + -0x10) {
		//           param_2[1] = uVar11;
		//           *param_2 = uVar9;
		//           param_2 = param_2 + 2;
		//         }
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x53CDAC
	private void Btn_n1_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$Btn_n1_MouseClick @ 0x53CDAC
		// // void Menu_HizliMac__Btn_n1_MouseClick (Menu_HizliMac_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053cdac(undefined8 param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   code *in_x11;
		//   long *unaff_x20;
		//   undefined8 *unaff_x21;
		//
		//   do {
		//     (*in_x11)(param_1);
		//     do {
		//       unaff_x21 = unaff_x21 + 1;
		//       if (unaff_x21 == (undefined8 *)(*unaff_x20 + unaff_x20[1] * 8)) {
		//         return;
		//       }
		//       puVar1 = (undefined8 *)*unaff_x21;
		//     } while (((*(byte *)((long)puVar1 + 9) >> 1 & 1) == 0) ||
		//             (in_x11 = (code *)puVar1[10], in_x11 == (code *)0x0));
		//     param_1 = *puVar1;
		//   } while( true );
		// }
	}

	// RVA: 0x53CE44
	private void Btn_b1_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$Btn_b1_MouseClick @ 0x53CE44
		// // void Menu_HizliMac__Btn_b1_MouseClick (Menu_HizliMac_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// long FUN_0053ce44(void)
		//
		// {
		//   ulong uVar1;
		//   long *unaff_x19;
		//
		//   uVar1 = unaff_x19[1] + 1;
		//   unaff_x19[1] = uVar1;
		//   if ((unaff_x19[2] & 0x7fffffffffffffffU) < uVar1) {
		//     FUN_0053ce8c();
		//     uVar1 = unaff_x19[1];
		//   }
		//   return *unaff_x19 + uVar1 * 8 + -8;
		// }
	}

	// RVA: 0x53CF58
	private void Btn_n2_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$Btn_n2_MouseClick @ 0x53CF58
		// // void Menu_HizliMac__Btn_n2_MouseClick (Menu_HizliMac_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// long * FUN_0053cf58(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   long unaff_x19;
		//   undefined1 unaff_w20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long *plVar3;
		//
		//   iVar1 = FUN_004e5eec();
		//   if (iVar1 == 0) {
		//     *(code **)(unaff_x22 + 0x40) = FUN_0053d000;
		//     *(code **)(unaff_x22 + 0x48) = FUN_0053d00c;
		//     plVar3 = (long *)calloc(1,0x28);
		//     *plVar3 = unaff_x22;
		//     plVar3[2] = unaff_x21;
		//     plVar3[3] = unaff_x19;
		//     *(undefined1 *)(plVar3 + 4) = unaff_w20;
		//     lVar2 = malloc(0x1000);
		//     plVar3[1] = lVar2;
		//   }
		//   else {
		//     free();
		//     plVar3 = (long *)0x0;
		//   }
		//   return plVar3;
		// }
	}

	// RVA: 0x53CFF4
	private void Btn_b2_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$Btn_b2_MouseClick @ 0x53CFF4
		// // void Menu_HizliMac__Btn_b2_MouseClick (Menu_HizliMac_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053cff4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53CB14
	private void LoadTeams(GridController grid, int start) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$LoadTeams @ 0x53CB14
		// // void Menu_HizliMac__LoadTeams (Menu_HizliMac_o* __this, GridController_o* grid, int32_t start, const MethodInfo* method);
		//
		// void FUN_0053cb14(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   ulong uVar1;
		//   undefined8 *puVar2;
		//   undefined8 *puVar3;
		//   undefined8 *puVar4;
		//
		//   uVar1 = uRam00000000014ca958;
		//   puVar2 = puRam00000000014ca950;
		//   puVar4 = puRam00000000014ca950;
		//   if ((uRam00000000014ca958 & 0x1fffffffffffffff) != 0) {
		//     do {
		//       puVar3 = (undefined8 *)*puVar4;
		//       if ((*(char *)(puVar3 + 1) < '\0') && ((code *)puVar3[5] != (code *)0x0)) {
		//         (*(code *)puVar3[5])(*puVar3,param_1,param_2);
		//         uVar1 = uRam00000000014ca958;
		//         puVar2 = puRam00000000014ca950;
		//       }
		//       puVar4 = puVar4 + 1;
		//     } while (puVar4 != puVar2 + uVar1);
		//   }
		//   return;
		// }
	}

	// RVA: 0x53D10C
	private void NewRowAdded1(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$NewRowAdded1 @ 0x53D10C
		// // void Menu_HizliMac__NewRowAdded1 (Menu_HizliMac_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0053d10c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53D294
	private void NewRowAdded2(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$NewRowAdded2 @ 0x53D294
		// // void Menu_HizliMac__NewRowAdded2 (Menu_HizliMac_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// undefined8 FUN_0053d294(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   long *unaff_x19;
		//   long lVar3;
		//
		//   lVar3 = *unaff_x19;
		//   if (*(int *)(lVar3 + 0x20) != 0x1000) {
		//     iVar1 = (*(code *)unaff_x19[2])(unaff_x19[1],0x1000 - *(int *)(lVar3 + 0x20),unaff_x19[3]);
		//     lVar2 = unaff_x19[1];
		//     *(undefined4 *)(lVar3 + 0x20) = 0x1000;
		//     *(long *)(lVar3 + 0x18) = lVar2;
		//     if (iVar1 < 0) {
		//       return 0xfffffff5;
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x53D41C
	private void Row_MouseClick1(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$Row_MouseClick1 @ 0x53D41C
		// // void Menu_HizliMac__Row_MouseClick1 (Menu_HizliMac_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053d41c(void)
		//
		// {
		//   long unaff_x20;
		//   long unaff_x29;
		//
		//   func_0x005fe354();
		//   if (*(char *)(*(long *)(unaff_x29 + -0x18) + unaff_x20 + -1) == '\0') {
		//     func_0x005fdf84(&stack0x000000b8,unaff_x29 + -0x18,0,
		//                     *(long *)(*(long *)(unaff_x29 + -0x18) + -0x18) + -1);
		//     func_0x005feae8(unaff_x29 + -0x18,&stack0x000000b8);
		//     func_0x005fd748(&stack0x000000b8);
		//   }
		//   func_0x005fea58();
		//   func_0x005fd748(unaff_x29 + -0x18);
		//   return;
		// }
	}

	// RVA: 0x53D564
	private void Row_MouseClick2(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$Row_MouseClick2 @ 0x53D564
		// // void Menu_HizliMac__Row_MouseClick2 (Menu_HizliMac_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053d564(void)
		//
		// {
		//   FUN_0053d590();
		//   return;
		// }
	}

	// RVA: 0x53D6AC
	private void StartMatch() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$StartMatch @ 0x53D6AC
		// // void Menu_HizliMac__StartMatch (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// void FUN_0053d6ac(long param_1)
		//
		// {
		//   long unaff_x21;
		//
		//   if (param_1 == unaff_x21) {
		//     _ZNSbItSt11char_traitsItESaItEE7reserveEm();
		//     FUN_0053d700();
		//   }
		//   return;
		// }
	}

	// RVA: 0x53D828
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_HizliMac$$.ctor @ 0x53D828
		// // void Menu_HizliMac___ctor (Menu_HizliMac_o* __this, const MethodInfo* method);
		//
		// void FUN_0053d828(void)
		//
		// {
		//   memcpy();
		//   return;
		// }
	}
}
