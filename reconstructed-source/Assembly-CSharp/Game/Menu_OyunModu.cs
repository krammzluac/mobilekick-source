// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3944 | Namespace: (global) | Type: Menu_OyunModu
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_OyunModu : BaseGUIMenu
{
	// Fields
	public static Menu_OyunModu current; // 0x0
	public BitControl btn_1; // 0x50
	public BitControl btn_2; // 0x58
	public BitControl btn_3; // 0x60

	// Methods

	// RVA: 0x54686C
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$OnAwake @ 0x54686C
		// // void Menu_OyunModu__OnAwake (Menu_OyunModu_o* __this, const MethodInfo* method);
		//
		// long FUN_0054686c(undefined8 param_1,int param_2,uint param_3,undefined8 param_4)
		//
		// {
		//   ulong uVar1;
		//   byte in_ZR;
		//   int iVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong *puVar6;
		//   long lVar7;
		//   long *plVar8;
		//   ulong unaff_x19;
		//   ulong uVar9;
		//   ulong unaff_x27;
		//   ulong *puVar10;
		//   long lStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   int iStack0000000000000010;
		//   uint uStack0000000000000014;
		//   undefined8 uStack0000000000000018;
		//   long lStack0000000000000020;
		//   int in_stack_00000028;
		//   uint uStack000000000000002c;
		//
		//   lStack0000000000000000 = (long)(int)param_4;
		//   lStack0000000000000020 = -unaff_x19;
		//   uVar1 = 0x1000;
		//   if ((param_3 & 1) == 0) {
		//     uVar1 = unaff_x19;
		//   }
		//   uStack000000000000002c = (uint)(in_ZR | ((long)unaff_x19 < 0x2001 && param_2 == 0));
		//   uStack0000000000000008 = param_1;
		//   iStack0000000000000010 = param_2;
		//   uStack0000000000000014 = param_3;
		//   uStack0000000000000018 = param_4;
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
		//     if ((long)unaff_x19 <= (long)uVar9) {
		//       if (uVar9 != unaff_x19) {
		//         if (in_stack_00000028 == 0) goto code_r0x00546b00;
		//         uVar3 = *puVar10;
		//         if (uVar3 != 0) {
		//           plVar8 = (long *)((uVar3 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//           do {
		//             lVar7 = *plVar8;
		//             if (*(ulong *)(lVar7 + 0x2010) == uVar3 >> 0x16) break;
		//             plVar8 = (long *)(lVar7 + 0x2018);
		//           } while (lVar7 != lRam00000000015078e8);
		//           lVar7 = *(long *)(*(long *)(lVar7 + (uVar3 >> 0xc & 0x3ff) * 8) + 0x20);
		//           if (((lVar7 < (long)uVar9) && ((long)unaff_x19 <= lVar7)) &&
		//              (lVar7 = FUN_00543ff8(), lVar7 == 0)) goto code_r0x00546b00;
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
		//         if ((long)uVar3 < (long)unaff_x19) {
		//           if ((lRam0000000001462768 < (long)unaff_x19) &&
		//              (lRam0000000001462768 < (long)(uVar9 - unaff_x19))) {
		//             lRam00000000014caeb8 = lRam00000000014caeb8 + 1;
		//             uVar3 = uVar9;
		//             if (lRam00000000014629a8 <= lRam00000000014caeb8) {
		//               (*pcRam0000000001462788)
		//                         (
		//                         "GC Warning: Repeated allocation of very large block (appr. size %ld):\n\tMay lead to memory leak and poor performance\n"
		//                         );
		//               lRam00000000014caeb8 = 0;
		//             }
		//           }
		//           else if ((((unaff_x19 == 0x1000) && (uVar3 == 0)) &&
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
		//           if ((in_stack_00000028 == 2) && ((*(byte *)((long)puVar10 + 0x19) >> 1 & 1) != 0))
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
		//       if ((long)unaff_x19 <= (long)uVar3) {
		//         if ((*(byte *)((long)puVar10 + 0x19) >> 1 & 1) != 0) {
		//           FUN_005464bc(unaff_x27,puVar10[4]);
		//           *(byte *)((long)puVar10 + 0x19) = *(byte *)((long)puVar10 + 0x19) & 0xfd;
		//         }
		//         lVar7 = FUN_00546670(unaff_x27,puVar10);
		//         if (lVar7 == 0) {
		//           return 0;
		//         }
		//         iVar2 = FUN_005451c8(lVar7);
		//         if (iVar2 == 0) {
		//           return 0;
		//         }
		//         iVar2 = FUN_00546d84(puVar10,lVar7,uStack0000000000000008,iStack0000000000000010,
		//                              uStack0000000000000014);
		//         if (iVar2 == 0) {
		//           FUN_00545308(lVar7);
		//           return 0;
		//         }
		//         uRam00000000014caec8 = 0;
		//         lRam0000000001507860 = lRam0000000001507860 - unaff_x19;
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

	// RVA: 0x5468C8
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$OnStart @ 0x5468C8
		// // void Menu_OyunModu__OnStart (Menu_OyunModu_o* __this, const MethodInfo* method);
		//
		// long FUN_005468c8(long param_1)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   ulong *puVar3;
		//   ulong in_x10;
		//   long lVar4;
		//   long *plVar5;
		//   long in_x12;
		//   ulong unaff_x19;
		//   ulong uVar6;
		//   long unaff_x21;
		//   long unaff_x22;
		//   ulong uVar7;
		//   ulong unaff_x27;
		//   ulong *puVar8;
		//   long in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   long in_stack_00000020;
		//   int iStack0000000000000028;
		//
		//   do {
		//     plVar5 = (long *)(unaff_x21 + in_x10 * 8 + in_x12);
		//     do {
		//       lVar4 = *plVar5;
		//       if (*(ulong *)(lVar4 + 0x2010) == unaff_x27 >> 0x16) break;
		//       plVar5 = (long *)(lVar4 + unaff_x22);
		//     } while (lVar4 != param_1);
		//     puVar8 = *(ulong **)(lVar4 + (unaff_x27 >> 0xc & 0x3ff) * 8);
		//     uVar6 = puVar8[4];
		//     if ((long)uVar6 < (long)unaff_x19) {
		// code_r0x00546b00:
		//       unaff_x27 = *puVar8;
		//       if (unaff_x27 == 0) {
		//         return 0;
		//       }
		//     }
		//     else {
		//       if (uVar6 != unaff_x19) {
		//         if (iStack0000000000000028 == 0) goto code_r0x00546b00;
		//         uVar2 = *puVar8;
		//         if (uVar2 != 0) {
		//           plVar5 = (long *)(unaff_x21 + (uVar2 >> 0x16 & 0x7ff) * 8 + in_x12);
		//           do {
		//             lVar4 = *plVar5;
		//             if (*(ulong *)(lVar4 + 0x2010) == uVar2 >> 0x16) break;
		//             plVar5 = (long *)(lVar4 + unaff_x22);
		//           } while (lVar4 != param_1);
		//           lVar4 = *(long *)(*(long *)(lVar4 + (uVar2 >> 0xc & 0x3ff) * 8) + 0x20);
		//           if ((lVar4 < (long)uVar6) && ((long)unaff_x19 <= lVar4)) {
		//             lVar4 = FUN_00543ff8();
		//             in_x12 = 0x20e4e0;
		//             if (lVar4 == 0) goto code_r0x00546b00;
		//           }
		//         }
		//       }
		//       uVar2 = uVar6;
		//       if ((_iStack0000000000000028 & 0x100000000) != 0) goto code_r0x00546af4;
		//       uVar2 = unaff_x27;
		//       do {
		//         uVar7 = uVar2;
		//         if (unaff_x27 + uVar6 + in_stack_00000020 < uVar7) break;
		//         uVar2 = FUN_00543ff8(uVar7);
		//       } while (uVar2 != 0);
		//       uVar2 = (unaff_x27 - uVar7) + uVar6;
		//       if ((long)unaff_x19 <= (long)uVar2) {
		//         if (uVar7 != unaff_x27) {
		//           if ((iStack0000000000000028 == 2) && ((*(byte *)((long)puVar8 + 0x19) >> 1 & 1) != 0)) {
		//             in_x12 = 0x20e4e0;
		//             goto code_r0x00546b00;
		//           }
		//           puVar3 = (ulong *)FUN_00545014(uVar7);
		//           if (puVar3 != (ulong *)0x0) {
		//             if ((*(byte *)((long)puVar8 + 0x19) >> 1 & 1) != 0) {
		//               FUN_005464bc(unaff_x27,puVar8[4]);
		//               *(byte *)((long)puVar8 + 0x19) = *(byte *)((long)puVar8 + 0x19) & 0xfd;
		//             }
		//             FUN_005466fc(unaff_x27,puVar8,uVar7,puVar3,in_stack_00000018);
		//             puVar8 = puVar3;
		//             unaff_x27 = uVar7;
		//           }
		//         }
		// code_r0x00546af0:
		//         in_x12 = 0x20e4e0;
		// code_r0x00546af4:
		//         if ((long)unaff_x19 <= (long)uVar2) {
		//           if ((*(byte *)((long)puVar8 + 0x19) >> 1 & 1) != 0) {
		//             FUN_005464bc(unaff_x27,puVar8[4]);
		//             *(byte *)((long)puVar8 + 0x19) = *(byte *)((long)puVar8 + 0x19) & 0xfd;
		//           }
		//           lVar4 = FUN_00546670(unaff_x27,puVar8);
		//           if (lVar4 != 0) {
		//             iVar1 = FUN_005451c8(lVar4);
		//             if (iVar1 != 0) {
		//               iVar1 = FUN_00546d84(puVar8,lVar4,in_stack_00000008,uStack0000000000000010,
		//                                    uStack0000000000000014);
		//               if (iVar1 != 0) {
		//                 uRam00000000014caec8 = 0;
		//                 *(ulong *)(unaff_x21 + 0x20) = *(long *)(unaff_x21 + 0x20) - unaff_x19;
		//                 return lVar4;
		//               }
		//               FUN_00545308(lVar4);
		//             }
		//             return 0;
		//           }
		//           return 0;
		//         }
		//         goto code_r0x00546b00;
		//       }
		//       if ((lRam0000000001462768 < (long)unaff_x19) &&
		//          (lRam0000000001462768 < (long)(uVar6 - unaff_x19))) {
		//         lRam00000000014caeb8 = lRam00000000014caeb8 + 1;
		//         uVar2 = uVar6;
		//         if (lRam00000000014629a8 <= lRam00000000014caeb8) {
		//           (*pcRam0000000001462788)
		//                     (
		//                     "GC Warning: Repeated allocation of very large block (appr. size %ld):\n\tMay lead to memory leak and poor performance\n"
		//                     );
		//           lRam00000000014caeb8 = 0;
		//         }
		//         goto code_r0x00546af0;
		//       }
		//       if ((unaff_x19 != 0x1000) || (uVar2 != 0)) goto code_r0x00546af0;
		//       in_x12 = 0x20e4e0;
		//       if (((*(byte *)((long)puVar8 + 0x19) >> 1 & 1) != 0) || (iRam00000000014caec0 != 0))
		//       goto code_r0x00546af4;
		//       uRam00000000014caec4 = uRam00000000014caec4 + 1;
		//       if ((uRam00000000014caec4 & 3) != 0) {
		//         uVar2 = 0;
		//         goto code_r0x00546af4;
		//       }
		//       uVar7 = puVar8[1];
		//       uVar2 = unaff_x27 + (uVar6 & 0xfffffffffffff000);
		//       *(ulong *)(unaff_x21 + 0x20) = *(long *)(unaff_x21 + 0x20) - uVar6;
		//       *(ulong *)(unaff_x21 + 0x48) = *(long *)(unaff_x21 + 0x48) + uVar6;
		//       FUN_00545dcc(puVar8,in_stack_00000018);
		//       if (unaff_x27 < uVar2) {
		//         lVar4 = 0;
		//         do {
		//           if (lVar4 != 0) {
		//             puVar8 = (ulong *)FUN_00545014(unaff_x27 + lVar4);
		//           }
		//           if ((puVar8 != (ulong *)0x0) &&
		//              (FUN_00546d84(puVar8,unaff_x27 + lVar4,0x1000,0,0), iRam00000000014caaa4 != 0)) {
		//             memset(unaff_x27 + lVar4,0,0x1000);
		//           }
		//           lVar4 = lVar4 + 0x1000;
		//         } while (unaff_x27 + lVar4 < uVar2);
		//       }
		//       in_x12 = 0x20e4e0;
		//       if (uVar7 != 0) {
		//         plVar5 = (long *)((long)&__DT_RELA[0xad4e].r_offset +
		//                          unaff_x21 + (uVar7 >> 0x16 & 0x7ff) * 8);
		//         do {
		//           lVar4 = *plVar5;
		//           if (lVar4 == *(long *)(unaff_x21 + 0xa8)) break;
		//           plVar5 = (long *)(lVar4 + unaff_x22);
		//         } while (*(ulong *)(lVar4 + 0x2010) != uVar7 >> 0x16);
		//         puVar8 = *(ulong **)(lVar4 + (uVar7 >> 0xc & 0x3ff) * 8);
		//         uVar2 = 0;
		//         unaff_x27 = uVar7;
		//         goto code_r0x00546af4;
		//       }
		//       unaff_x27 = *(ulong *)(in_stack_00000000 * 8 + 0x14caad8);
		//       if (unaff_x27 == 0) {
		//         return 0;
		//       }
		//     }
		//     param_1 = *(long *)(unaff_x21 + 0xa8);
		//     in_x10 = unaff_x27 >> 0x16 & 0x7ff;
		//   } while( true );
		// }
	}

	// RVA: 0x5469C8
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$OnShow @ 0x5469C8
		// // void Menu_OyunModu__OnShow (Menu_OyunModu_o* __this, const MethodInfo* method);
		//
		// long FUN_005469c8(void)
		//
		// {
		//   char in_NG;
		//   char in_OV;
		//   int iVar1;
		//   ulong uVar2;
		//   ulong *puVar3;
		//   long lVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   ulong unaff_x24;
		//   ulong unaff_x25;
		//   ulong uVar6;
		//   ulong unaff_x27;
		//   ulong *unaff_x28;
		//   long in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   long in_stack_00000020;
		//   int iStack0000000000000028;
		//
		// code_r0x005469c8:
		//   if (in_NG == in_OV) {
		//     if (unaff_x25 != unaff_x27) {
		//       if ((iStack0000000000000028 == 2) && ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) != 0))
		//       goto code_r0x00546b00;
		//       puVar3 = (ulong *)FUN_00545014(unaff_x25);
		//       if (puVar3 != (ulong *)0x0) {
		//         if ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) != 0) {
		//           FUN_005464bc(unaff_x27,unaff_x28[4]);
		//           *(byte *)((long)unaff_x28 + 0x19) = *(byte *)((long)unaff_x28 + 0x19) & 0xfd;
		//         }
		//         FUN_005466fc(unaff_x27,unaff_x28,unaff_x25,puVar3,in_stack_00000018);
		//         unaff_x28 = puVar3;
		//         unaff_x27 = unaff_x25;
		//       }
		//     }
		//   }
		//   else if ((lRam0000000001462768 < unaff_x19) && (lRam0000000001462768 < unaff_x23)) {
		//     lRam00000000014caeb8 = lRam00000000014caeb8 + 1;
		//     unaff_x24 = unaff_x20;
		//     if (lRam00000000014629a8 <= lRam00000000014caeb8) {
		//       (*pcRam0000000001462788)
		//                 (
		//                 "GC Warning: Repeated allocation of very large block (appr. size %ld):\n\tMay lead to memory leak and poor performance\n"
		//                 );
		//       lRam00000000014caeb8 = 0;
		//     }
		//   }
		//   else if ((unaff_x19 == 0x1000) &&
		//           (((unaff_x24 == 0 && ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) == 0)) &&
		//            (iRam00000000014caec0 == 0)))) {
		//     uRam00000000014caec4 = uRam00000000014caec4 + 1;
		//     if ((uRam00000000014caec4 & 3) == 0) {
		//       uVar6 = unaff_x28[1];
		//       uVar2 = unaff_x27 + (unaff_x20 & 0xfffffffffffff000);
		//       *(ulong *)(unaff_x21 + 0x20) = *(long *)(unaff_x21 + 0x20) - unaff_x20;
		//       *(ulong *)(unaff_x21 + 0x48) = *(long *)(unaff_x21 + 0x48) + unaff_x20;
		//       FUN_00545dcc(unaff_x28,in_stack_00000018);
		//       if (unaff_x27 < uVar2) {
		//         lVar4 = 0;
		//         do {
		//           if (lVar4 != 0) {
		//             unaff_x28 = (ulong *)FUN_00545014(unaff_x27 + lVar4);
		//           }
		//           if ((unaff_x28 != (ulong *)0x0) &&
		//              (FUN_00546d84(unaff_x28,unaff_x27 + lVar4,0x1000,0,0), iRam00000000014caaa4 != 0)) {
		//             memset(unaff_x27 + lVar4,0,0x1000);
		//           }
		//           lVar4 = lVar4 + 0x1000;
		//         } while (unaff_x27 + lVar4 < uVar2);
		//       }
		//       if (uVar6 == 0) {
		//         unaff_x27 = *(ulong *)(in_stack_00000000 * 8 + 0x14caad8);
		//         if (unaff_x27 != 0) goto code_r0x005468c0;
		//         return 0;
		//       }
		//       plVar5 = (long *)((long)&__DT_RELA[0xad4e].r_offset + unaff_x21 + (uVar6 >> 0x16 & 0x7ff) * 8)
		//       ;
		//       do {
		//         lVar4 = *plVar5;
		//         if (lVar4 == *(long *)(unaff_x21 + 0xa8)) break;
		//         plVar5 = (long *)(lVar4 + unaff_x22);
		//       } while (*(ulong *)(lVar4 + 0x2010) != uVar6 >> 0x16);
		//       unaff_x28 = *(ulong **)(lVar4 + (uVar6 >> 0xc & 0x3ff) * 8);
		//       unaff_x24 = 0;
		//       unaff_x27 = uVar6;
		//     }
		//     else {
		//       unaff_x24 = 0;
		//     }
		//   }
		// code_r0x00546af4:
		//   if (unaff_x19 <= (long)unaff_x24) {
		//     if ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) != 0) {
		//       FUN_005464bc(unaff_x27,unaff_x28[4]);
		//       *(byte *)((long)unaff_x28 + 0x19) = *(byte *)((long)unaff_x28 + 0x19) & 0xfd;
		//     }
		//     lVar4 = FUN_00546670(unaff_x27,unaff_x28);
		//     if (lVar4 != 0) {
		//       iVar1 = FUN_005451c8(lVar4);
		//       if (iVar1 != 0) {
		//         iVar1 = FUN_00546d84(unaff_x28,lVar4,in_stack_00000008,uStack0000000000000010,
		//                              uStack0000000000000014);
		//         if (iVar1 != 0) {
		//           uRam00000000014caec8 = 0;
		//           *(long *)(unaff_x21 + 0x20) = *(long *)(unaff_x21 + 0x20) - unaff_x19;
		//           return lVar4;
		//         }
		//         FUN_00545308(lVar4);
		//       }
		//       return 0;
		//     }
		//     return 0;
		//   }
		// code_r0x00546b00:
		//   do {
		//     do {
		//       do {
		//         unaff_x27 = *unaff_x28;
		//         if (unaff_x27 == 0) {
		//           return 0;
		//         }
		// code_r0x005468c0:
		//         plVar5 = (long *)((long)&__DT_RELA[0xad4e].r_offset +
		//                          unaff_x21 + (unaff_x27 >> 0x16 & 0x7ff) * 8);
		//         do {
		//           lVar4 = *plVar5;
		//           if (*(ulong *)(lVar4 + 0x2010) == unaff_x27 >> 0x16) break;
		//           plVar5 = (long *)(lVar4 + unaff_x22);
		//         } while (lVar4 != *(long *)(unaff_x21 + 0xa8));
		//         unaff_x28 = *(ulong **)(lVar4 + (unaff_x27 >> 0xc & 0x3ff) * 8);
		//         unaff_x20 = unaff_x28[4];
		//         unaff_x23 = unaff_x20 - unaff_x19;
		//       } while ((long)unaff_x20 < unaff_x19);
		//       if (unaff_x23 == 0) goto code_r0x00546908;
		//     } while (iStack0000000000000028 == 0);
		//     uVar2 = *unaff_x28;
		//     if (uVar2 == 0) break;
		//     plVar5 = (long *)((long)&__DT_RELA[0xad4e].r_offset + unaff_x21 + (uVar2 >> 0x16 & 0x7ff) * 8);
		//     do {
		//       lVar4 = *plVar5;
		//       if (*(ulong *)(lVar4 + 0x2010) == uVar2 >> 0x16) break;
		//       plVar5 = (long *)(lVar4 + unaff_x22);
		//     } while (lVar4 != *(long *)(unaff_x21 + 0xa8));
		//     lVar4 = *(long *)(*(long *)(lVar4 + (uVar2 >> 0xc & 0x3ff) * 8) + 0x20);
		//     if ((((long)unaff_x20 <= lVar4) || (lVar4 < unaff_x19)) || (lVar4 = FUN_00543ff8(), lVar4 != 0))
		//     break;
		//   } while( true );
		// code_r0x00546908:
		//   unaff_x24 = unaff_x20;
		//   if ((_iStack0000000000000028 & 0x100000000) == 0) goto code_r0x00546990;
		//   goto code_r0x00546af4;
		// code_r0x00546990:
		//   uVar2 = unaff_x27;
		//   do {
		//     unaff_x25 = uVar2;
		//     if (unaff_x27 + unaff_x20 + in_stack_00000020 < unaff_x25) break;
		//     uVar2 = FUN_00543ff8(unaff_x25);
		//   } while (uVar2 != 0);
		//   unaff_x24 = (unaff_x27 - unaff_x25) + unaff_x20;
		//   in_OV = SBORROW8(unaff_x24,unaff_x19);
		//   in_NG = (long)(unaff_x24 - unaff_x19) < 0;
		//   goto code_r0x005469c8;
		// }
	}

	// RVA: 0x546A64
	private void ShowXPValues(int id, GameMode mode) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$ShowXPValues @ 0x546A64
		// // void Menu_OyunModu__ShowXPValues (Menu_OyunModu_o* __this, int32_t id, int32_t mode, const MethodInfo* method);
		//
		// long FUN_00546a64(ulong param_1,ulong param_2)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   ulong unaff_x19;
		//   ulong uVar4;
		//   ulong *unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   ulong unaff_x24;
		//   ulong unaff_x25;
		//   ulong uVar5;
		//   long lVar6;
		//   ulong unaff_x27;
		//   ulong *unaff_x28;
		//   ulong *puVar7;
		//   long in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined8 in_stack_00000018;
		//   long in_stack_00000020;
		//   int iStack0000000000000028;
		//
		// code_r0x00546a64:
		//   FUN_005464bc(param_1,param_2);
		//   *(byte *)((long)unaff_x28 + 0x19) = *(byte *)((long)unaff_x28 + 0x19) & 0xfd;
		//   puVar7 = unaff_x28;
		// code_r0x00546a78:
		//   param_1 = unaff_x25;
		//   unaff_x28 = unaff_x20;
		//   FUN_005466fc(unaff_x27,puVar7,param_1,unaff_x28,in_stack_00000018);
		// code_r0x00546af4:
		//   if ((long)unaff_x19 <= (long)unaff_x24) {
		//     if ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) != 0) {
		//       FUN_005464bc(param_1,unaff_x28[4]);
		//       *(byte *)((long)unaff_x28 + 0x19) = *(byte *)((long)unaff_x28 + 0x19) & 0xfd;
		//     }
		//     lVar6 = FUN_00546670(param_1,unaff_x28);
		//     if (lVar6 != 0) {
		//       iVar1 = FUN_005451c8(lVar6);
		//       if (iVar1 != 0) {
		//         iVar1 = FUN_00546d84(unaff_x28,lVar6,in_stack_00000008,uStack0000000000000010,
		//                              uStack0000000000000014);
		//         if (iVar1 != 0) {
		//           uRam00000000014caec8 = 0;
		//           *(ulong *)(unaff_x21 + 0x20) = *(long *)(unaff_x21 + 0x20) - unaff_x19;
		//           return lVar6;
		//         }
		//         FUN_00545308(lVar6);
		//       }
		// code_r0x00546ca0:
		//       lVar6 = 0;
		//     }
		//     return lVar6;
		//   }
		// code_r0x00546b00:
		//   param_1 = *unaff_x28;
		//   if (param_1 != 0) {
		//     do {
		//       plVar3 = (long *)((long)&__DT_RELA[0xad4e].r_offset +
		//                        unaff_x21 + (param_1 >> 0x16 & 0x7ff) * 8);
		//       do {
		//         lVar6 = *plVar3;
		//         if (*(ulong *)(lVar6 + 0x2010) == param_1 >> 0x16) break;
		//         plVar3 = (long *)(lVar6 + unaff_x22);
		//       } while (lVar6 != *(long *)(unaff_x21 + 0xa8));
		//       unaff_x28 = *(ulong **)(lVar6 + (param_1 >> 0xc & 0x3ff) * 8);
		//       uVar4 = unaff_x28[4];
		//       if ((long)uVar4 < (long)unaff_x19) goto code_r0x00546b00;
		//       if (uVar4 != unaff_x19) {
		//         if (iStack0000000000000028 == 0) goto code_r0x00546b00;
		//         uVar2 = *unaff_x28;
		//         if (uVar2 != 0) {
		//           plVar3 = (long *)((long)&__DT_RELA[0xad4e].r_offset +
		//                            unaff_x21 + (uVar2 >> 0x16 & 0x7ff) * 8);
		//           do {
		//             lVar6 = *plVar3;
		//             if (*(ulong *)(lVar6 + 0x2010) == uVar2 >> 0x16) break;
		//             plVar3 = (long *)(lVar6 + unaff_x22);
		//           } while (lVar6 != *(long *)(unaff_x21 + 0xa8));
		//           lVar6 = *(long *)(*(long *)(lVar6 + (uVar2 >> 0xc & 0x3ff) * 8) + 0x20);
		//           if (((lVar6 < (long)uVar4) && ((long)unaff_x19 <= lVar6)) &&
		//              (lVar6 = FUN_00543ff8(), lVar6 == 0)) goto code_r0x00546b00;
		//         }
		//       }
		//       unaff_x24 = uVar4;
		//       if ((_iStack0000000000000028 & 0x100000000) != 0) goto code_r0x00546af4;
		//       uVar2 = param_1;
		//       do {
		//         unaff_x25 = uVar2;
		//         if (param_1 + uVar4 + in_stack_00000020 < unaff_x25) break;
		//         uVar2 = FUN_00543ff8(unaff_x25);
		//       } while (uVar2 != 0);
		//       unaff_x24 = (param_1 - unaff_x25) + uVar4;
		//       if ((long)unaff_x19 <= (long)unaff_x24) goto code_r0x00546a28;
		//       if ((lRam0000000001462768 < (long)unaff_x19) &&
		//          (lRam0000000001462768 < (long)(uVar4 - unaff_x19))) {
		//         lRam00000000014caeb8 = lRam00000000014caeb8 + 1;
		//         unaff_x24 = uVar4;
		//         if (lRam00000000014629a8 <= lRam00000000014caeb8) {
		//           (*pcRam0000000001462788)
		//                     (
		//                     "GC Warning: Repeated allocation of very large block (appr. size %ld):\n\tMay lead to memory leak and poor performance\n"
		//                     );
		//           lRam00000000014caeb8 = 0;
		//         }
		//         goto code_r0x00546af4;
		//       }
		//       if ((((unaff_x19 != 0x1000) || (unaff_x24 != 0)) ||
		//           ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) != 0)) || (iRam00000000014caec0 != 0))
		//       goto code_r0x00546af4;
		//       uRam00000000014caec4 = uRam00000000014caec4 + 1;
		//       if ((uRam00000000014caec4 & 3) != 0) {
		//         unaff_x24 = 0;
		//         goto code_r0x00546af4;
		//       }
		//       uVar5 = unaff_x28[1];
		//       uVar2 = param_1 + (uVar4 & 0xfffffffffffff000);
		//       *(ulong *)(unaff_x21 + 0x20) = *(long *)(unaff_x21 + 0x20) - uVar4;
		//       *(ulong *)(unaff_x21 + 0x48) = *(long *)(unaff_x21 + 0x48) + uVar4;
		//       FUN_00545dcc(unaff_x28,in_stack_00000018);
		//       if (param_1 < uVar2) {
		//         lVar6 = 0;
		//         do {
		//           if (lVar6 != 0) {
		//             unaff_x28 = (ulong *)FUN_00545014(param_1 + lVar6);
		//           }
		//           if ((unaff_x28 != (ulong *)0x0) &&
		//              (FUN_00546d84(unaff_x28,param_1 + lVar6,0x1000,0,0), iRam00000000014caaa4 != 0)) {
		//             memset(param_1 + lVar6,0,0x1000);
		//           }
		//           lVar6 = lVar6 + 0x1000;
		//         } while (param_1 + lVar6 < uVar2);
		//       }
		//       if (uVar5 != 0) {
		//         plVar3 = (long *)((long)&__DT_RELA[0xad4e].r_offset +
		//                          unaff_x21 + (uVar5 >> 0x16 & 0x7ff) * 8);
		//         goto code_r0x00546bd0;
		//       }
		//       param_1 = *(ulong *)(in_stack_00000000 * 8 + 0x14caad8);
		//       if (param_1 == 0) {
		//         return 0;
		//       }
		//     } while( true );
		//   }
		//   goto code_r0x00546ca0;
		// code_r0x00546a28:
		//   if (unaff_x25 == param_1) goto code_r0x00546af4;
		//   if ((iStack0000000000000028 != 2) || ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) == 0))
		//   goto code_r0x00546a44;
		//   goto code_r0x00546b00;
		// code_r0x00546a44:
		//   unaff_x20 = (ulong *)FUN_00545014(unaff_x25);
		//   if (unaff_x20 != (ulong *)0x0) goto code_r0x00546a54;
		//   goto code_r0x00546af4;
		// code_r0x00546a54:
		//   unaff_x27 = param_1;
		//   puVar7 = unaff_x28;
		//   if ((*(byte *)((long)unaff_x28 + 0x19) >> 1 & 1) != 0) goto code_r0x00546a5c;
		//   goto code_r0x00546a78;
		// code_r0x00546a5c:
		//   param_2 = unaff_x28[4];
		//   goto code_r0x00546a64;
		//   while (plVar3 = (long *)(lVar6 + unaff_x22), *(ulong *)(lVar6 + 0x2010) != uVar5 >> 0x16) {
		// code_r0x00546bd0:
		//     lVar6 = *plVar3;
		//     if (lVar6 == *(long *)(unaff_x21 + 0xa8)) break;
		//   }
		//   unaff_x28 = *(ulong **)(lVar6 + (uVar5 >> 0xc & 0x3ff) * 8);
		//   unaff_x24 = 0;
		//   param_1 = uVar5;
		//   goto code_r0x00546af4;
		// }
	}

	// RVA: 0x546C9C
	private void Btn1_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$Btn1_Click @ 0x546C9C
		// // void Menu_OyunModu__Btn1_Click (Menu_OyunModu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_00546c9c(void)
		//
		// {
		//   FUN_00545308();
		//   return 0;
		// }
	}

	// RVA: 0x546DB4
	private void Btn2_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$Btn2_Click @ 0x546DB4
		// // void Menu_OyunModu__Btn2_Click (Menu_OyunModu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined8 FUN_00546db4(undefined8 param_1,undefined8 param_2,ulong param_3)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   undefined1 in_w8;
		//   long in_x9;
		//   long in_x10;
		//   long unaff_x19;
		//
		//   *(undefined8 *)(unaff_x19 + 0x10) = param_2;
		//   lVar1 = in_x10 + in_x9 * 0x20;
		//   *(undefined1 *)(unaff_x19 + 0x19) = in_w8;
		//   uVar2 = 0;
		//   if (*(int *)(lVar1 + 0x18) != 0) {
		//     uVar2 = param_3;
		//   }
		//   *(ulong *)(unaff_x19 + 0x28) = uVar2 + *(long *)(lVar1 + 0x10);
		//   uVar5 = FUN_005459cc(param_3 >> 4);
		//   uVar4 = _UNK_00f7b638;
		//   uVar3 = _UNK_00f7b630;
		//   if ((int)uVar5 == 0) {
		//     *(undefined8 *)(unaff_x19 + 0x30) = 0;
		//     *(undefined8 *)(unaff_x19 + 0x28) = uVar4;
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar3;
		//     *(byte *)(unaff_x19 + 0x19) = *(byte *)(unaff_x19 + 0x19) | 0x20;
		//   }
		//   else {
		//     uVar2 = 0;
		//     if ((*(byte *)(unaff_x19 + 0x19) & 0x20) == 0) {
		//       uVar2 = param_3 >> 4;
		//     }
		//     *(undefined8 *)(unaff_x19 + 0x30) = *(undefined8 *)(uVar2 * 8 + 0x150c918);
		//     FUN_0054c5d0();
		//     uVar5 = 1;
		//     *(short *)(unaff_x19 + 0x1a) = (short)uRam00000000014caac8;
		//   }
		//   return uVar5;
		// }
	}

	// RVA: 0x546DBC
	private void Btn3_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$Btn3_Click @ 0x546DBC
		// // void Menu_OyunModu__Btn3_Click (Menu_OyunModu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined8 FUN_00546dbc(undefined8 param_1,undefined8 param_2,ulong param_3)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined1 in_w8;
		//   long in_x9;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0x19) = in_w8;
		//   uVar1 = 0;
		//   if (*(int *)(in_x9 + 0x18) != 0) {
		//     uVar1 = param_3;
		//   }
		//   *(ulong *)(unaff_x19 + 0x28) = uVar1 + *(long *)(in_x9 + 0x10);
		//   uVar4 = FUN_005459cc(param_3 >> 4);
		//   uVar3 = _UNK_00f7b638;
		//   uVar2 = _UNK_00f7b630;
		//   if ((int)uVar4 == 0) {
		//     *(undefined8 *)(unaff_x19 + 0x30) = 0;
		//     *(undefined8 *)(unaff_x19 + 0x28) = uVar3;
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar2;
		//     *(byte *)(unaff_x19 + 0x19) = *(byte *)(unaff_x19 + 0x19) | 0x20;
		//   }
		//   else {
		//     uVar1 = 0;
		//     if ((*(byte *)(unaff_x19 + 0x19) & 0x20) == 0) {
		//       uVar1 = param_3 >> 4;
		//     }
		//     *(undefined8 *)(unaff_x19 + 0x30) = *(undefined8 *)(uVar1 * 8 + 0x150c918);
		//     FUN_0054c5d0();
		//     uVar4 = 1;
		//     *(short *)(unaff_x19 + 0x1a) = (short)uRam00000000014caac8;
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0x546CA4
	private void SetGameModeAndStart(GameMode mode) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$SetGameModeAndStart @ 0x546CA4
		// // void Menu_OyunModu__SetGameModeAndStart (Menu_OyunModu_o* __this, int32_t mode, const MethodInfo* method);
		//
		// void FUN_00546ca4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x546DC4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_OyunModu$$.ctor @ 0x546DC4
		// // void Menu_OyunModu___ctor (Menu_OyunModu_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined8 FUN_00546dc4(undefined8 param_1,undefined8 param_2,ulong param_3)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   int in_w8;
		//   long in_x9;
		//   long unaff_x19;
		//
		//   uVar1 = 0;
		//   if (in_w8 != 0) {
		//     uVar1 = param_3;
		//   }
		//   *(ulong *)(unaff_x19 + 0x28) = uVar1 + *(long *)(in_x9 + 0x10);
		//   uVar4 = FUN_005459cc(param_3 >> 4);
		//   uVar3 = _UNK_00f7b638;
		//   uVar2 = _UNK_00f7b630;
		//   if ((int)uVar4 == 0) {
		//     *(undefined8 *)(unaff_x19 + 0x30) = 0;
		//     *(undefined8 *)(unaff_x19 + 0x28) = uVar3;
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar2;
		//     *(byte *)(unaff_x19 + 0x19) = *(byte *)(unaff_x19 + 0x19) | 0x20;
		//   }
		//   else {
		//     uVar1 = 0;
		//     if ((*(byte *)(unaff_x19 + 0x19) & 0x20) == 0) {
		//       uVar1 = param_3 >> 4;
		//     }
		//     *(undefined8 *)(unaff_x19 + 0x30) = *(undefined8 *)(uVar1 * 8 + 0x150c918);
		//     FUN_0054c5d0();
		//     uVar4 = 1;
		//     *(short *)(unaff_x19 + 0x1a) = (short)uRam00000000014caac8;
		//   }
		//   return uVar4;
		// }
	}
}
