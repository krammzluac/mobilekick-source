// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3945 | Namespace: (global) | Type: Menu_Paused
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Paused : BaseGUIMenu
{
	// Fields
	public static Menu_Paused current; // 0x0
	public BitControl btn_continue; // 0x50
	public BitControl btn_exit; // 0x58

	// Methods

	// RVA: 0x548B28
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Paused$$OnAwake @ 0x548B28
		// // void Menu_Paused__OnAwake (Menu_Paused_o* __this, const MethodInfo* method);
		//
		// void FUN_00548b28(void)
		//
		// {
		//   ulong *puVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   ulong *puVar4;
		//   int iVar5;
		//   long lVar6;
		//   ulong *puVar7;
		//   code *pcVar8;
		//   undefined8 *puVar9;
		//   ulong uVar10;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong *puVar11;
		//   ulong *unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong unaff_x25;
		//   ulong *unaff_x26;
		//   ulong *puVar12;
		//   ulong *unaff_x27;
		//   ulong *unaff_x28;
		//   ulong in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   ulong in_stack_00000018;
		//
		// code_r0x00548b28:
		//   lVar6 = unaff_x24 + ((ulong)unaff_x28 >> 0x12 & 0x7fff) * 8;
		//   *(ulong *)(lVar6 + 0x464e0) = *(ulong *)(lVar6 + 0x464e0) | 1L << ((ulong)unaff_x28 >> 0xc & 0x3f)
		//   ;
		// code_r0x00548b50:
		//   *(ulong **)(unaff_x23 + 8) = unaff_x28;
		//   *unaff_x28 = ~*unaff_x28;
		//   *(ulong *)(unaff_x24 + 0x50) = unaff_x28[4] + *(long *)(unaff_x24 + 0x50) + 0x30;
		//   unaff_x28 = unaff_x27;
		//   if (unaff_x27 != (ulong *)0x0) goto code_r0x00548a94;
		//   while (unaff_x25 = unaff_x25 + 1, unaff_x25 < in_stack_00000008) {
		//     puVar7 = *(ulong **)(uRam00000000014cb080 + unaff_x25 * 8);
		//     if (puVar7 != (ulong *)0x0) {
		//       unaff_x28 = (ulong *)0x0;
		//       do {
		//         in_stack_00000018 = 1L << ((ulong)unaff_x28 >> 0xc & 0x3f);
		//         unaff_x22 = (ulong *)(unaff_x24 + ((ulong)unaff_x28 >> 0x12 & 0x7fff) * 8 + 0x464e0);
		//         unaff_x26 = unaff_x28;
		//         unaff_x28 = puVar7;
		// code_r0x00548a94:
		//         uVar10 = ~*unaff_x28;
		//         iVar5 = FUN_00549c14(uVar10);
		//         if (iVar5 == 0) {
		//           if (iRam0000000001462a30 == 0) {
		//             FUN_0054a140(uVar10);
		//           }
		//           unaff_x27 = (ulong *)unaff_x28[1];
		//           if (unaff_x26 == (ulong *)0x0) {
		//             *(ulong **)(uRam00000000014cb080 + unaff_x25 * 8) = unaff_x27;
		//             in_stack_00000010._4_4_ = 1;
		//           }
		//           else {
		//             unaff_x26[1] = (ulong)unaff_x27;
		//             if (*(int *)(unaff_x20 + 0xaa0) != 0) {
		//               *unaff_x22 = *unaff_x22 | in_stack_00000018;
		//             }
		//           }
		//           pcVar8 = pcRam00000000014cb0a8;
		//           *(long *)(unaff_x21 + 0xfb8) = *(long *)(unaff_x21 + 0xfb8) + -1;
		//           if (pcVar8 != (code *)0x0) {
		//             (*pcVar8)(uVar10);
		//           }
		//           unaff_x28[1] = *(ulong *)(unaff_x23 + 8);
		//           if (*(int *)(unaff_x20 + 0xaa0) == 0) goto code_r0x00548b50;
		//           goto code_r0x00548b28;
		//         }
		//         puVar7 = (ulong *)unaff_x28[1];
		//       } while (puVar7 != (ulong *)0x0);
		//     }
		//   }
		//   puVar7 = puRam00000000014cb088;
		//   puVar12 = puRam00000000014cb088;
		//   if (iRam0000000001462a30 != 0) {
		//     for (; puRam00000000014cb088 = puVar12, puVar7 != (ulong *)0x0; puVar7 = (ulong *)puVar7[1]) {
		//       uVar10 = *puVar7;
		//       iVar5 = FUN_00549c14(uVar10);
		//       if (iVar5 == 0) {
		//         pcVar8 = (code *)puVar7[5];
		//         if (pcVar8 == FUN_0054acf4) {
		//           FUN_0054a9e0(uVar10);
		//           if (uRam00000000015078b8 <= uRam00000000015078c8) {
		//             do {
		//               uRam00000000015078c8 =
		//                    FUN_0054b364(uRam00000000015078c8,uRam00000000015078b8,
		//                                 uRam00000000015078b8 + lRam00000000014cb0b0 * 0x10);
		//             } while (uRam00000000015078b8 <= uRam00000000015078c8);
		//           }
		//           if (iRam00000000014cb0d0 != 0) {
		//             FUN_0054a140(uVar10);
		//             do {
		//               iVar5 = FUN_00547f70(0);
		//             } while (iVar5 == 0);
		//           }
		//           pcVar8 = (code *)puVar7[5];
		//         }
		//         if (pcVar8 != FUN_0054acf8) {
		//           FUN_0054a140(uVar10);
		//         }
		//       }
		//       puVar12 = puRam00000000014cb088;
		//     }
		//     if ((cRam00000000014cb0b8 == '\x01') && (puVar12 != (ulong *)0x0)) {
		//       puVar7 = (ulong *)0x0;
		//       do {
		//         puVar1 = (ulong *)(((ulong)puVar7 >> 0x12 & 0x7fff) * 8 + 0x154dd20);
		//         puVar11 = puVar12;
		//         while (puVar12 = (ulong *)puVar11[1], (code *)puVar11[5] == FUN_0054acf8) {
		//           uVar10 = *puVar11;
		//           iVar5 = FUN_00549c14(uVar10);
		//           if (iVar5 == 0) {
		//             FUN_0054a140(uVar10);
		//             break;
		//           }
		//           iVar5 = iRam00000000014caaa0;
		//           puVar4 = puVar12;
		//           if ((puVar7 != (ulong *)0x0) &&
		//              (puVar7[1] = (ulong)puVar12, iVar5 = iRam00000000014caaa0,
		//              puVar4 = puRam00000000014cb088, iRam00000000014caaa0 != 0)) {
		//             *puVar1 = *puVar1 | 1L << ((ulong)puVar7 >> 0xc & 0x3f);
		//             puVar4 = puRam00000000014cb088;
		//           }
		//           puRam00000000014cb088 = puVar4;
		//           *puVar11 = ~*puVar11;
		//           uVar3 = uRam00000000014cb080;
		//           lRam0000000001507890 = (-0x30 - puVar11[4]) + lRam0000000001507890;
		//           uVar10 = (uVar10 >> (uRam0000000001462a28 + 3 & 0x3f) ^ uVar10 >> 3) &
		//                    (1L << (uRam0000000001462a28 & 0x3f)) - 1U;
		//           puVar11[1] = *(ulong *)(uRam00000000014cb080 + uVar10 * 8);
		//           if (iVar5 != 0) {
		//             lVar6 = ((ulong)puVar11 >> 0x12 & 0x7fff) * 8;
		//             *(ulong *)(lVar6 + 0x154dd20) =
		//                  *(ulong *)(lVar6 + 0x154dd20) | 1L << ((ulong)puVar11 >> 0xc & 0x3f);
		//           }
		//           lRam00000000014cafb8 = lRam00000000014cafb8 + 1;
		//           *(ulong **)(uVar3 + uVar10 * 8) = puVar11;
		//           in_stack_00000010._4_4_ = 1;
		//           puVar11 = puVar12;
		//           if (puVar12 == (ulong *)0x0) goto code_r0x00548dd8;
		//         }
		//         puVar7 = puVar11;
		//       } while (puVar12 != (ulong *)0x0);
		//     }
		//   }
		// code_r0x00548dd8:
		//   if ((in_stack_00000010._4_4_ != 0) && (iRam00000000014caaa0 != 0)) {
		//     lVar6 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar6 + 0x154dd20) =
		//          1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar6 + 0x154dd20);
		//   }
		//   FUN_0054ba2c(0x14629f8);
		//   FUN_0054a980();
		//   FUN_0054b204(0x1462a10);
		//   FUN_0054ba2c(0x1462a10);
		//   if (iRam00000000014caec8 == 0) {
		//     return;
		//   }
		//   lVar6 = pthread_self();
		//   uVar2 = (uint)((ulong)lVar6 >> 8) ^ (uint)lVar6;
		//   for (puVar9 = *(undefined8 **)(((ulong)(uVar2 ^ uVar2 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//       puVar9[1] != lVar6; puVar9 = (undefined8 *)*puVar9) {
		//   }
		//   *(undefined1 *)((long)puVar9 + 0x24) = 0;
		//   return;
		// }
	}

	// RVA: 0x548B84
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Paused$$OnStart @ 0x548B84
		// // void Menu_Paused__OnStart (Menu_Paused_o* __this, const MethodInfo* method);
		//
		// void FUN_00548b84(ulong *param_1)
		//
		// {
		//   uint uVar1;
		//   ulong uVar2;
		//   ulong *puVar3;
		//   int iVar4;
		//   long lVar5;
		//   code *pcVar6;
		//   undefined8 *puVar7;
		//   ulong uVar8;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong *puVar9;
		//   ulong *puVar10;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong unaff_x25;
		//   ulong *puVar11;
		//   ulong *puVar12;
		//   ulong *unaff_x28;
		//   ulong in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		// code_r0x00548b84:
		//   if (param_1 != (ulong *)0x0) goto code_r0x00548a6c;
		//   while (unaff_x25 = unaff_x25 + 1, unaff_x25 < in_stack_00000008) {
		//     param_1 = *(ulong **)(uRam00000000014cb080 + unaff_x25 * 8);
		//     if (param_1 != (ulong *)0x0) {
		//       unaff_x28 = (ulong *)0x0;
		// code_r0x00548a6c:
		//       puVar9 = (ulong *)(unaff_x24 + ((ulong)unaff_x28 >> 0x12 & 0x7fff) * 8 + 0x464e0);
		//       puVar11 = param_1;
		//       do {
		//         uVar8 = ~*puVar11;
		//         iVar4 = FUN_00549c14(uVar8);
		//         if (iVar4 != 0) {
		//           param_1 = (ulong *)puVar11[1];
		//           unaff_x28 = puVar11;
		//           goto code_r0x00548b84;
		//         }
		//         if (iRam0000000001462a30 == 0) {
		//           FUN_0054a140(uVar8);
		//         }
		//         puVar12 = (ulong *)puVar11[1];
		//         if (unaff_x28 == (ulong *)0x0) {
		//           *(ulong **)(uRam00000000014cb080 + unaff_x25 * 8) = puVar12;
		//           in_stack_00000010._4_4_ = 1;
		//         }
		//         else {
		//           unaff_x28[1] = (ulong)puVar12;
		//           if (*(int *)(unaff_x20 + 0xaa0) != 0) {
		//             *puVar9 = *puVar9 | 1L << ((ulong)unaff_x28 >> 0xc & 0x3f);
		//           }
		//         }
		//         pcVar6 = pcRam00000000014cb0a8;
		//         *(long *)(unaff_x21 + 0xfb8) = *(long *)(unaff_x21 + 0xfb8) + -1;
		//         if (pcVar6 != (code *)0x0) {
		//           (*pcVar6)(uVar8);
		//         }
		//         puVar11[1] = *(ulong *)(unaff_x23 + 8);
		//         if (*(int *)(unaff_x20 + 0xaa0) != 0) {
		//           lVar5 = unaff_x24 + ((ulong)puVar11 >> 0x12 & 0x7fff) * 8;
		//           *(ulong *)(lVar5 + 0x464e0) =
		//                *(ulong *)(lVar5 + 0x464e0) | 1L << ((ulong)puVar11 >> 0xc & 0x3f);
		//         }
		//         *(ulong **)(unaff_x23 + 8) = puVar11;
		//         *puVar11 = ~*puVar11;
		//         *(ulong *)(unaff_x24 + 0x50) = puVar11[4] + *(long *)(unaff_x24 + 0x50) + 0x30;
		//         puVar11 = puVar12;
		//       } while (puVar12 != (ulong *)0x0);
		//     }
		//   }
		//   puVar9 = puRam00000000014cb088;
		//   puVar11 = puRam00000000014cb088;
		//   if (iRam0000000001462a30 != 0) {
		//     for (; puRam00000000014cb088 = puVar11, puVar9 != (ulong *)0x0; puVar9 = (ulong *)puVar9[1]) {
		//       uVar8 = *puVar9;
		//       iVar4 = FUN_00549c14(uVar8);
		//       if (iVar4 == 0) {
		//         pcVar6 = (code *)puVar9[5];
		//         if (pcVar6 == FUN_0054acf4) {
		//           FUN_0054a9e0(uVar8);
		//           if (uRam00000000015078b8 <= uRam00000000015078c8) {
		//             do {
		//               uRam00000000015078c8 =
		//                    FUN_0054b364(uRam00000000015078c8,uRam00000000015078b8,
		//                                 uRam00000000015078b8 + lRam00000000014cb0b0 * 0x10);
		//             } while (uRam00000000015078b8 <= uRam00000000015078c8);
		//           }
		//           if (iRam00000000014cb0d0 != 0) {
		//             FUN_0054a140(uVar8);
		//             do {
		//               iVar4 = FUN_00547f70(0);
		//             } while (iVar4 == 0);
		//           }
		//           pcVar6 = (code *)puVar9[5];
		//         }
		//         if (pcVar6 != FUN_0054acf8) {
		//           FUN_0054a140(uVar8);
		//         }
		//       }
		//       puVar11 = puRam00000000014cb088;
		//     }
		//     if ((cRam00000000014cb0b8 == '\x01') && (puVar11 != (ulong *)0x0)) {
		//       puVar9 = (ulong *)0x0;
		//       do {
		//         puVar12 = (ulong *)(((ulong)puVar9 >> 0x12 & 0x7fff) * 8 + 0x154dd20);
		//         puVar10 = puVar11;
		//         while (puVar11 = (ulong *)puVar10[1], (code *)puVar10[5] == FUN_0054acf8) {
		//           uVar8 = *puVar10;
		//           iVar4 = FUN_00549c14(uVar8);
		//           if (iVar4 == 0) {
		//             FUN_0054a140(uVar8);
		//             break;
		//           }
		//           iVar4 = iRam00000000014caaa0;
		//           puVar3 = puVar11;
		//           if ((puVar9 != (ulong *)0x0) &&
		//              (puVar9[1] = (ulong)puVar11, iVar4 = iRam00000000014caaa0,
		//              puVar3 = puRam00000000014cb088, iRam00000000014caaa0 != 0)) {
		//             *puVar12 = *puVar12 | 1L << ((ulong)puVar9 >> 0xc & 0x3f);
		//             puVar3 = puRam00000000014cb088;
		//           }
		//           puRam00000000014cb088 = puVar3;
		//           *puVar10 = ~*puVar10;
		//           uVar2 = uRam00000000014cb080;
		//           lRam0000000001507890 = (-0x30 - puVar10[4]) + lRam0000000001507890;
		//           uVar8 = (uVar8 >> (uRam0000000001462a28 + 3 & 0x3f) ^ uVar8 >> 3) &
		//                   (1L << (uRam0000000001462a28 & 0x3f)) - 1U;
		//           puVar10[1] = *(ulong *)(uRam00000000014cb080 + uVar8 * 8);
		//           if (iVar4 != 0) {
		//             lVar5 = ((ulong)puVar10 >> 0x12 & 0x7fff) * 8;
		//             *(ulong *)(lVar5 + 0x154dd20) =
		//                  *(ulong *)(lVar5 + 0x154dd20) | 1L << ((ulong)puVar10 >> 0xc & 0x3f);
		//           }
		//           lRam00000000014cafb8 = lRam00000000014cafb8 + 1;
		//           *(ulong **)(uVar2 + uVar8 * 8) = puVar10;
		//           in_stack_00000010._4_4_ = 1;
		//           puVar10 = puVar11;
		//           if (puVar11 == (ulong *)0x0) goto code_r0x00548dd8;
		//         }
		//         puVar9 = puVar10;
		//       } while (puVar11 != (ulong *)0x0);
		//     }
		//   }
		// code_r0x00548dd8:
		//   if ((in_stack_00000010._4_4_ != 0) && (iRam00000000014caaa0 != 0)) {
		//     lVar5 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar5 + 0x154dd20) =
		//          1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar5 + 0x154dd20);
		//   }
		//   FUN_0054ba2c(0x14629f8);
		//   FUN_0054a980();
		//   FUN_0054b204(0x1462a10);
		//   FUN_0054ba2c(0x1462a10);
		//   if (iRam00000000014caec8 == 0) {
		//     return;
		//   }
		//   lVar5 = pthread_self();
		//   uVar1 = (uint)((ulong)lVar5 >> 8) ^ (uint)lVar5;
		//   for (puVar7 = *(undefined8 **)(((ulong)(uVar1 ^ uVar1 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//       puVar7[1] != lVar5; puVar7 = (undefined8 *)*puVar7) {
		//   }
		//   *(undefined1 *)((long)puVar7 + 0x24) = 0;
		//   return;
		// }
	}

	// RVA: 0x548C48
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Paused$$OnShow @ 0x548C48
		// // void Menu_Paused__OnShow (Menu_Paused_o* __this, const MethodInfo* method);
		//
		// void FUN_00548c48(void)
		//
		// {
		//   ulong *puVar1;
		//   uint uVar2;
		//   ulong *puVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   int in_w8;
		//   long lVar6;
		//   undefined8 *puVar7;
		//   undefined8 unaff_x19;
		//   ulong uVar8;
		//   undefined8 *unaff_x20;
		//   long unaff_x21;
		//   ulong *puVar9;
		//   ulong *puVar10;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   ulong *puVar11;
		//   undefined8 in_stack_00000010;
		//
		//   do {
		//     if (in_w8 != 0) {
		//       FUN_0054a140(unaff_x19);
		//       do {
		//         iVar4 = FUN_00547f70(0);
		//       } while (iVar4 == 0);
		//     }
		//     lVar6 = unaff_x20[5];
		//     do {
		//       if (lVar6 != unaff_x25) {
		//         FUN_0054a140(unaff_x19);
		//       }
		//       do {
		//         unaff_x20 = (undefined8 *)unaff_x20[1];
		//         if (unaff_x20 == (undefined8 *)0x0) {
		//           if ((cRam00000000014cb0b8 != '\x01') || (puRam00000000014cb088 == (ulong *)0x0))
		//           goto code_r0x00548dd8;
		//           puVar9 = (ulong *)0x0;
		//           puVar11 = puRam00000000014cb088;
		//           goto code_r0x00548cb8;
		//         }
		//         unaff_x19 = *unaff_x20;
		//         iVar4 = FUN_00549c14(unaff_x19);
		//       } while (iVar4 != 0);
		//       lVar6 = unaff_x20[5];
		//     } while (lVar6 != unaff_x21);
		//     FUN_0054a9e0(unaff_x19);
		//     uVar8 = *(ulong *)(unaff_x22 + 0x88);
		//     uVar5 = *(ulong *)(unaff_x22 + 0x78);
		//     if (uVar5 <= uVar8) {
		//       do {
		//         uVar8 = FUN_0054b364(uVar8,uVar5,uVar5 + *(long *)(unaff_x24 + 0xb0) * 0x10);
		//         uVar5 = *(ulong *)(unaff_x22 + 0x78);
		//         *(ulong *)(unaff_x22 + 0x88) = uVar8;
		//       } while (uVar5 <= uVar8);
		//     }
		//     in_w8 = *(int *)(unaff_x23 + 0xd0);
		//   } while( true );
		// code_r0x00548cb8:
		//   puVar1 = (ulong *)(((ulong)puVar9 >> 0x12 & 0x7fff) * 8 + 0x154dd20);
		//   puVar10 = puVar11;
		//   while (puVar11 = (ulong *)puVar10[1], (code *)puVar10[5] == FUN_0054acf8) {
		//     uVar8 = *puVar10;
		//     iVar4 = FUN_00549c14(uVar8);
		//     if (iVar4 == 0) {
		//       FUN_0054a140(uVar8);
		//       break;
		//     }
		//     iVar4 = iRam00000000014caaa0;
		//     puVar3 = puVar11;
		//     if ((puVar9 != (ulong *)0x0) &&
		//        (puVar9[1] = (ulong)puVar11, iVar4 = iRam00000000014caaa0, puVar3 = puRam00000000014cb088,
		//        iRam00000000014caaa0 != 0)) {
		//       *puVar1 = *puVar1 | 1L << ((ulong)puVar9 >> 0xc & 0x3f);
		//       puVar3 = puRam00000000014cb088;
		//     }
		//     puRam00000000014cb088 = puVar3;
		//     *puVar10 = ~*puVar10;
		//     uVar5 = uRam00000000014cb080;
		//     lRam0000000001507890 = (-0x30 - puVar10[4]) + lRam0000000001507890;
		//     uVar8 = (uVar8 >> (uRam0000000001462a28 + 3 & 0x3f) ^ uVar8 >> 3) &
		//             (1L << (uRam0000000001462a28 & 0x3f)) - 1U;
		//     puVar10[1] = *(ulong *)(uRam00000000014cb080 + uVar8 * 8);
		//     if (iVar4 != 0) {
		//       lVar6 = ((ulong)puVar10 >> 0x12 & 0x7fff) * 8;
		//       *(ulong *)(lVar6 + 0x154dd20) =
		//            *(ulong *)(lVar6 + 0x154dd20) | 1L << ((ulong)puVar10 >> 0xc & 0x3f);
		//     }
		//     lRam00000000014cafb8 = lRam00000000014cafb8 + 1;
		//     *(ulong **)(uVar5 + uVar8 * 8) = puVar10;
		//     in_stack_00000010._4_4_ = 1;
		//     puVar10 = puVar11;
		//     if (puVar11 == (ulong *)0x0) goto code_r0x00548dd8;
		//   }
		//   puVar9 = puVar10;
		//   if (puVar11 == (ulong *)0x0) {
		// code_r0x00548dd8:
		//     if ((in_stack_00000010._4_4_ != 0) && (iRam00000000014caaa0 != 0)) {
		//       lVar6 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//       *(ulong *)(lVar6 + 0x154dd20) =
		//            1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar6 + 0x154dd20);
		//     }
		//     FUN_0054ba2c(0x14629f8);
		//     FUN_0054a980();
		//     FUN_0054b204(0x1462a10);
		//     FUN_0054ba2c(0x1462a10);
		//     if (iRam00000000014caec8 == 0) {
		//       return;
		//     }
		//     lVar6 = pthread_self();
		//     uVar2 = (uint)((ulong)lVar6 >> 8) ^ (uint)lVar6;
		//     for (puVar7 = *(undefined8 **)(((ulong)(uVar2 ^ uVar2 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//         puVar7[1] != lVar6; puVar7 = (undefined8 *)*puVar7) {
		//     }
		//     *(undefined1 *)((long)puVar7 + 0x24) = 0;
		//     return;
		//   }
		//   goto code_r0x00548cb8;
		// }
	}

	// RVA: 0x548CBC
	private void Exit_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Paused$$Exit_Click @ 0x548CBC
		// // void Menu_Paused__Exit_Click (Menu_Paused_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00548cbc(void)
		//
		// {
		//   ulong *puVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong *puVar5;
		//   int iVar6;
		//   long lVar7;
		//   undefined8 *puVar8;
		//   ulong uVar9;
		//   long unaff_x20;
		//   ulong *puVar10;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong *unaff_x26;
		//   ulong *unaff_x27;
		//   undefined8 in_stack_00000010;
		//
		//   do {
		//     puVar1 = (ulong *)(unaff_x23 + ((ulong)unaff_x27 >> 0x12 & 0x7fff) * 8 + unaff_x24);
		//     puVar10 = unaff_x26;
		//     while (unaff_x26 = (ulong *)puVar10[1], (code *)puVar10[5] == FUN_0054acf8) {
		//       uVar9 = *puVar10;
		//       iVar6 = FUN_00549c14(uVar9);
		//       if (iVar6 == 0) {
		//         FUN_0054a140(uVar9);
		//         break;
		//       }
		//       iVar6 = iRam00000000014caaa0;
		//       puVar5 = unaff_x26;
		//       if ((unaff_x27 != (ulong *)0x0) &&
		//          (unaff_x27[1] = (ulong)unaff_x26, iVar6 = iRam00000000014caaa0,
		//          puVar5 = puRam00000000014cb088, iRam00000000014caaa0 != 0)) {
		//         *puVar1 = *puVar1 | unaff_x20 << ((ulong)unaff_x27 >> 0xc & 0x3f);
		//         puVar5 = puRam00000000014cb088;
		//       }
		//       puRam00000000014cb088 = puVar5;
		//       *puVar10 = ~*puVar10;
		//       uVar3 = uRam0000000001462a28;
		//       *(ulong *)(unaff_x23 + 0x50) = (-0x30 - puVar10[4]) + *(long *)(unaff_x23 + 0x50);
		//       uVar4 = uRam00000000014cb080;
		//       uVar9 = (uVar9 >> (uVar3 + 3 & 0x3f) ^ uVar9 >> 3) & (unaff_x20 << (uVar3 & 0x3f)) - 1U;
		//       puVar10[1] = *(ulong *)(uRam00000000014cb080 + uVar9 * 8);
		//       if (iVar6 != 0) {
		//         lVar7 = unaff_x23 + ((ulong)puVar10 >> 0x12 & 0x7fff) * 8;
		//         *(ulong *)(lVar7 + unaff_x24) =
		//              *(ulong *)(lVar7 + unaff_x24) | unaff_x20 << ((ulong)puVar10 >> 0xc & 0x3f);
		//       }
		//       *(long *)(unaff_x22 + 0xfb8) = *(long *)(unaff_x22 + 0xfb8) + 1;
		//       *(ulong **)(uVar4 + uVar9 * 8) = puVar10;
		//       in_stack_00000010._4_4_ = 1;
		//       puVar10 = unaff_x26;
		//       if (unaff_x26 == (ulong *)0x0) goto code_r0x00548dd8;
		//     }
		//     unaff_x27 = puVar10;
		//     if (unaff_x26 == (ulong *)0x0) {
		// code_r0x00548dd8:
		//       if ((in_stack_00000010._4_4_ != 0) && (iRam00000000014caaa0 != 0)) {
		//         lVar7 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//         *(ulong *)(lVar7 + 0x154dd20) =
		//              1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar7 + 0x154dd20);
		//       }
		//       FUN_0054ba2c(0x14629f8);
		//       FUN_0054a980();
		//       FUN_0054b204(0x1462a10);
		//       FUN_0054ba2c(0x1462a10);
		//       if (iRam00000000014caec8 == 0) {
		//         return;
		//       }
		//       lVar7 = pthread_self();
		//       uVar2 = (uint)((ulong)lVar7 >> 8) ^ (uint)lVar7;
		//       for (puVar8 = *(undefined8 **)(((ulong)(uVar2 ^ uVar2 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//           puVar8[1] != lVar7; puVar8 = (undefined8 *)*puVar8) {
		//       }
		//       *(undefined1 *)((long)puVar8 + 0x24) = 0;
		//       return;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x548D6C
	private void Continue_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Paused$$Continue_Click @ 0x548D6C
		// // void Menu_Paused__Continue_Click (Menu_Paused_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00548d6c(void)
		//
		// {
		//   uint uVar1;
		//   ulong *puVar2;
		//   int iVar3;
		//   long lVar4;
		//   int in_w8;
		//   undefined8 *puVar5;
		//   ulong in_x10;
		//   ulong uVar6;
		//   ulong in_x11;
		//   ulong uVar7;
		//   long unaff_x20;
		//   ulong *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong *unaff_x25;
		//   ulong *unaff_x26;
		//   ulong *unaff_x27;
		//   ulong unaff_x28;
		//   int iStack0000000000000014;
		//
		// code_r0x00548d6c:
		//   uVar7 = uRam00000000014cb080;
		//   uVar6 = in_x10 & (unaff_x20 << (in_x11 & 0x3f)) - 1U;
		//   unaff_x21[1] = *(ulong *)(uRam00000000014cb080 + uVar6 * 8);
		//   if (in_w8 != 0) {
		//     lVar4 = unaff_x23 + ((ulong)unaff_x21 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar4 + unaff_x24) =
		//          *(ulong *)(lVar4 + unaff_x24) | unaff_x20 << ((ulong)unaff_x21 >> 0xc & 0x3f);
		//   }
		//   *(long *)(unaff_x22 + 0xfb8) = *(long *)(unaff_x22 + 0xfb8) + 1;
		//   *(ulong **)(uVar7 + uVar6 * 8) = unaff_x21;
		//   iStack0000000000000014 = 1;
		//   if (unaff_x26 == (ulong *)0x0) {
		// code_r0x00548dd8:
		//     if ((iStack0000000000000014 != 0) && (iRam00000000014caaa0 != 0)) {
		//       lVar4 = (uRam00000000014cb080 >> 0x12 & 0x7fff) * 8;
		//       *(ulong *)(lVar4 + 0x154dd20) =
		//            1L << (uRam00000000014cb080 >> 0xc & 0x3f) | *(ulong *)(lVar4 + 0x154dd20);
		//     }
		//     FUN_0054ba2c(0x14629f8);
		//     FUN_0054a980();
		//     FUN_0054b204(0x1462a10);
		//     FUN_0054ba2c(0x1462a10);
		//     if (iRam00000000014caec8 == 0) {
		//       return;
		//     }
		//     lVar4 = pthread_self();
		//     uVar1 = (uint)((ulong)lVar4 >> 8) ^ (uint)lVar4;
		//     for (puVar5 = *(undefined8 **)(((ulong)(uVar1 ^ uVar1 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//         puVar5[1] != lVar4; puVar5 = (undefined8 *)*puVar5) {
		//     }
		//     *(undefined1 *)((long)puVar5 + 0x24) = 0;
		//     return;
		//   }
		//   do {
		//     unaff_x21 = unaff_x26;
		//     unaff_x26 = (ulong *)unaff_x21[1];
		//     if ((code *)unaff_x21[5] == FUN_0054acf8) {
		//       uVar7 = *unaff_x21;
		//       iVar3 = FUN_00549c14(uVar7);
		//       if (iVar3 != 0) break;
		//       FUN_0054a140(uVar7);
		//     }
		//     if (unaff_x26 == (ulong *)0x0) goto code_r0x00548dd8;
		//     unaff_x28 = unaff_x20 << ((ulong)unaff_x21 >> 0xc & 0x3f);
		//     unaff_x25 = (ulong *)(unaff_x23 + ((ulong)unaff_x21 >> 0x12 & 0x7fff) * 8 + unaff_x24);
		//     unaff_x27 = unaff_x21;
		//   } while( true );
		//   in_w8 = iRam00000000014caaa0;
		//   puVar2 = unaff_x26;
		//   if ((unaff_x27 != (ulong *)0x0) &&
		//      (unaff_x27[1] = (ulong)unaff_x26, in_w8 = iRam00000000014caaa0, puVar2 = puRam00000000014cb088,
		//      iRam00000000014caaa0 != 0)) {
		//     *unaff_x25 = *unaff_x25 | unaff_x28;
		//     puVar2 = puRam00000000014cb088;
		//   }
		//   puRam00000000014cb088 = puVar2;
		//   *unaff_x21 = ~*unaff_x21;
		//   in_x11 = uRam0000000001462a28;
		//   *(ulong *)(unaff_x23 + 0x50) = (-0x30 - unaff_x21[4]) + *(long *)(unaff_x23 + 0x50);
		//   in_x10 = uVar7 >> (in_x11 + 3 & 0x3f) ^ uVar7 >> 3;
		//   goto code_r0x00548d6c;
		// }
	}

	// RVA: 0x548E10
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Paused$$.ctor @ 0x548E10
		// // void Menu_Paused___ctor (Menu_Paused_o* __this, const MethodInfo* method);
		//
		// void FUN_00548e10(ulong param_1)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   long in_x9;
		//   long in_x10;
		//   long in_x12;
		//
		//   *(ulong *)(in_x9 + in_x10) = in_x12 << (param_1 >> 0xc & 0x3f) | *(ulong *)(in_x9 + in_x10);
		//   FUN_0054ba2c(0x14629f8);
		//   FUN_0054a980();
		//   FUN_0054b204(0x1462a10);
		//   FUN_0054ba2c(0x1462a10);
		//   if (iRam00000000014caec8 != 0) {
		//     lVar2 = pthread_self();
		//     uVar1 = (uint)((ulong)lVar2 >> 8) ^ (uint)lVar2;
		//     for (puVar3 = *(undefined8 **)(((ulong)(uVar1 ^ uVar1 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//         puVar3[1] != lVar2; puVar3 = (undefined8 *)*puVar3) {
		//     }
		//     *(undefined1 *)((long)puVar3 + 0x24) = 0;
		//     return;
		//   }
		//   return;
		// }
	}
}
