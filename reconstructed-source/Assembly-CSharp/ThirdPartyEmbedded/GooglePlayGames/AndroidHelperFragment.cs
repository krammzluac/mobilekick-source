// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4029 | Namespace: GooglePlayGames.Android | Type: AndroidHelperFragment
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidHelperFragment
{
	// Fields
	private const string HelperFragmentClass = "com.google.games.bridge.HelperFragment";

	// Methods

	// RVA: 0x74AB14
	public static AndroidJavaObject GetActivity() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$GetActivity @ 0x74AB14
		// // public static AndroidJavaObject GetActivity() { }
		//
		// void FUN_0074ab14(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x74ab14);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74BF30
	public static AndroidJavaObject GetDefaultPopupView() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$GetDefaultPopupView @ 0x74BF30
		// // public static AndroidJavaObject GetDefaultPopupView() { }
		//
		// void FUN_0074bf30(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   if ((DAT_014c911d & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145d110);
		//     DAT_014c911d = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014255d8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014255d8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007c154c(param_1,param_2,param_3,param_4,0);
		//   return;
		// }
	}

	// RVA: 0x747334
	public static void ShowAchievementsUI(Action<UIStatus> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowAchievementsUI @ 0x747334
		// // public static void ShowAchievementsUI(Action<UIStatus> cb) { }
		//
		// long FUN_00747334(void)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   undefined8 *puVar9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00e3c54c();
		//   if ((uVar2 & 1) != 0) {
		//     uVar4 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01453210,0);
		// LAB_007486fc:
		//     uVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//     FUN_0093b0a4(uVar8,uVar4,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,*(undefined8 *)PTR_DAT_01441930);
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00e3c17c();
		//   puVar1 = PTR_DAT_01440298;
		//   if (((*(byte *)(*(long *)PTR_DAT_01440298 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01440298 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_00cc8974();
		//   if (lVar3 == 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar3 = FUN_00cc8974();
		//     if (lVar3 == 0) {
		//       if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_0090a1d4();
		//       if ((uVar2 & 1) == 0) {
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar2 = FUN_007ca148();
		//         if ((uVar2 & 1) == 0) {
		//           uVar4 = *(undefined8 *)PTR_DAT_01454388;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar4,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar4 = *(undefined8 *)PTR_DAT_014517a8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar4,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar4 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar4,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar4,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar4 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar4,0);
		//                   uVar2 = FUN_00908a54();
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar4 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar4,0);
		//                     uVar2 = FUN_00908a54();
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar4 = *(undefined8 *)PTR_DAT_0144ba00;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar4,0);
		//                       uVar2 = FUN_00908a54();
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar4 = *(undefined8 *)PTR_DAT_014287e0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar4,0);
		//                         uVar2 = FUN_00908a54();
		//                         if ((uVar2 & 1) == 0) {
		//                           lVar3 = FUN_0074a5d8(&PTR_DAT_01429000,*unaff_x23);
		//                           return lVar3;
		//                         }
		//                         plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438238);
		//                         FUN_007cd930(plVar5,0);
		//                       }
		//                       else {
		//                         plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01445090);
		//                         FUN_007c2ecc(plVar5,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144bf00);
		//                       FUN_007cd708(plVar5,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014524c8);
		//                     FUN_007c2b10(plVar5,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144e2c0);
		//                   FUN_007c9c98(plVar5,0);
		//                 }
		//               }
		//               else {
		//                 plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143edb0);
		//                 FUN_00789480(plVar5,0);
		//               }
		//             }
		//             else {
		//               plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143bdd8);
		//               FUN_0078918c(plVar5,0);
		//             }
		//           }
		//           else {
		//             plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01428ef8);
		//             FUN_007cad74(plVar5,0);
		//           }
		//         }
		//         else {
		//           if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           plVar5 = (long *)FUN_007c6074();
		//           lVar3 = *unaff_x23;
		//           uVar4 = *(undefined8 *)PTR_DAT_0144ba00;
		//           if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar3);
		//           }
		//           uVar4 = FUN_008f1c98(uVar4,0);
		//           uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//           if ((uVar2 & 1) == 0) {
		//             uVar4 = *(undefined8 *)PTR_DAT_014287e0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar4 = FUN_008f1c98(uVar4,0);
		//             uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//             if ((uVar2 & 1) == 0) {
		//               uVar4 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar4 = FUN_008f1c98(uVar4,0);
		//               uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//               if ((uVar2 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar4 = FUN_008f1c98(uVar4,0);
		//                 uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar4 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar4 = FUN_008f1c98(uVar4,0);
		//                   uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar4 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar4 = FUN_008f1c98(uVar4,0);
		//                     uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar4 = *(undefined8 *)PTR_DAT_01429d88;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar4 = FUN_008f1c98(uVar4,0);
		//                       uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar4 = *(undefined8 *)PTR_DAT_01437fb8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar4 = FUN_008f1c98(uVar4,0);
		//                         uVar2 = FUN_00908a54(plVar5,uVar4,0);
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar4 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                           FUN_004e25e0();
		//                           uVar8 = (**(code **)(*unaff_x21 + 0x198))();
		//                           FUN_004e25e0(uVar4,0);
		//                           FUN_004e26cc(uVar4,uVar8);
		//                           FUN_004e2a50(uVar4,0,uVar8);
		//                           FUN_004e25e0(plVar5,0);
		//                           uVar8 = (**(code **)(*plVar5 + 0x198))
		//                                             (plVar5,*(undefined8 *)(*plVar5 + 0x1a0));
		//                           FUN_004e25e0(uVar4,0);
		//                           FUN_004e26cc(uVar4,uVar8);
		//                           FUN_004e2a50(uVar4,1,uVar8);
		//                           uVar4 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar4,0);
		//                           goto LAB_007486fc;
		//                         }
		//                         lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                         if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar3);
		//                         }
		//                         plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                       }
		//                       else {
		//                         lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                         if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar3);
		//                         }
		//                         plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                       }
		//                     }
		//                     else {
		//                       lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                       if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar3);
		//                       }
		//                       plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//                       puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//                     }
		//                   }
		//                   else {
		//                     lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//                     if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar3);
		//                     }
		//                     plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//                     puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//                   }
		//                 }
		//                 else {
		//                   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//                   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar3);
		//                   }
		//                   plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//                   puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//                 }
		//               }
		//               else {
		//                 lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//                 if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar3);
		//                 }
		//                 plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//               }
		//             }
		//             else {
		//               lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//               if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar3);
		//               }
		//               plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//               puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//             }
		//           }
		//           else {
		//             lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//             if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar3);
		//             }
		//             plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//             puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//           }
		//           (*(code *)*puVar9)();
		//         }
		//       }
		//       else {
		//         if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = (**(code **)(*unaff_x21 + 0x768))();
		//         lVar6 = *unaff_x23;
		//         uVar4 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar6);
		//         }
		//         uVar4 = FUN_008f1c98(uVar4,0);
		//         uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//         if ((uVar2 & 1) == 0) {
		//           uVar4 = *(undefined8 *)PTR_DAT_01443e50;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar4 = FUN_008f1c98(uVar4,0);
		//           uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//           if ((uVar2 & 1) == 0) {
		//             uVar4 = *(undefined8 *)PTR_DAT_01443a30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar4 = FUN_008f1c98(uVar4,0);
		//             uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//             if ((uVar2 & 1) == 0) {
		//               uVar4 = *(undefined8 *)PTR_DAT_01451390;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar4 = FUN_008f1c98(uVar4,0);
		//               uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//               if ((uVar2 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)PTR_DAT_01438a50;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar4 = FUN_008f1c98(uVar4,0);
		//                 uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar4 = *(undefined8 *)PTR_DAT_0144ba00;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar4 = FUN_008f1c98(uVar4,0);
		//                   uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar4 = *(undefined8 *)PTR_DAT_014287e0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar4 = FUN_008f1c98(uVar4,0);
		//                     uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar4 = *(undefined8 *)PTR_DAT_01429d88;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar4 = FUN_008f1c98(uVar4,0);
		//                       uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar4 = *(undefined8 *)PTR_DAT_01437fb8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar4 = FUN_008f1c98(uVar4,0);
		//                         uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar4 = *(undefined8 *)PTR_DAT_0143ab30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar4 = FUN_008f1c98(uVar4,0);
		//                           uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                           if ((uVar2 & 1) == 0) {
		//                             uVar4 = *(undefined8 *)PTR_DAT_01461748;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             uVar4 = FUN_008f1c98(uVar4,0);
		//                             uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                             if ((uVar2 & 1) == 0) {
		//                               uVar4 = *(undefined8 *)PTR_DAT_014416b0;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               uVar4 = FUN_008f1c98(uVar4,0);
		//                               uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                               if ((uVar2 & 1) == 0) {
		//                                 uVar4 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 uVar4 = FUN_008f1c98(uVar4,0);
		//                                 uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                                 if ((uVar2 & 1) == 0) {
		//                                   uVar4 = *(undefined8 *)PTR_DAT_0145ab70;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   uVar4 = FUN_008f1c98(uVar4,0);
		//                                   uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                                   if ((uVar2 & 1) == 0) {
		//                                     uVar4 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     uVar4 = FUN_008f1c98(uVar4,0);
		//                                     uVar2 = FUN_00908a54(lVar3,uVar4,0);
		//                                     if ((uVar2 & 1) == 0) {
		//                                       uVar4 = *(undefined8 *)PTR_DAT_0145bf40;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       plVar5 = (long *)FUN_008f1c98(uVar4,0);
		//                                       plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,
		//                                                                     1);
		//                                       if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c();
		//                                       }
		//                                       if ((lVar3 != 0) &&
		//                                          (lVar6 = FUN_0052cb94(lVar3,*(undefined8 *)(*plVar7 + 0x40)
		//                                                               ), lVar6 == 0)) {
		//                                         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar4,0,0);
		//                                       }
		//                                       if ((int)plVar7[3] == 0) {
		//                                         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar4,0,0);
		//                                       }
		//                                       plVar7[4] = lVar3;
		//                                       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       uVar4 = (**(code **)(*plVar5 + 0x738))
		//                                                         (plVar5,plVar7,
		//                                                          *(undefined8 *)(*plVar5 + 0x740));
		//                                       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,
		//                                                                     1);
		//                                       lVar6 = *(long *)puVar1;
		//                                       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(lVar6 + 0xd8) == 0)) {
		//                                         FUN_005013d0(lVar6);
		//                                       }
		//                                       lVar3 = FUN_007ca688(lVar3);
		//                                       if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if ((lVar3 != 0) &&
		//                                          (lVar6 = FUN_0052cb94(lVar3,*(undefined8 *)(*plVar5 + 0x40)
		//                                                               ), lVar6 == 0)) {
		//                                         uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar4,0,0);
		//                                       }
		//                                       if ((int)plVar5[3] == 0) {
		//                                         uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                         FUN_0051e99c(uVar4,0,0);
		//                                       }
		//                                       plVar5[4] = lVar3;
		//                                       plVar7 = (long *)FUN_007ca114(uVar4,plVar5,0);
		//                                       lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                       if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//                                         FUN_004eafa0(lVar3);
		//                                       }
		//                                       if (plVar7 == (long *)0x0) {
		//                                         plVar5 = (long *)0x0;
		//                                       }
		//                                       else {
		//                                         plVar5 = (long *)FUN_0052cb94(plVar7,lVar3);
		//                                         if (plVar5 == (long *)0x0) {
		//                                           FUN_005555dc(&stack0x00000008,
		//                                                        *(undefined8 *)(*plVar7 + 0x40),lVar3);
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//                                           uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//                                           FUN_0051e99c(uVar4,0,0);
		//                                         }
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                            PTR_DAT_01450c00);
		//                                       FUN_007c24b0(plVar5,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                          PTR_DAT_01448a50);
		//                                     FUN_007cdc74(plVar5,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)
		//                                                                        PTR_DAT_01445a70);
		//                                   FUN_007c34bc(plVar5,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420f48)
		//                                 ;
		//                                 FUN_007c9ecc(plVar5,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450ed0);
		//                               FUN_0078a720(plVar5,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014552b0);
		//                             FUN_007895a8(plVar5,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142dac8);
		//                           FUN_007cda44(plVar5,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142ac60);
		//                         FUN_007c30e8(plVar5,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014256a0);
		//                       FUN_007cd81c(plVar5,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420700);
		//                     FUN_007c2d54(plVar5,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457fb8);
		//                   FUN_007cd5f4(plVar5,0);
		//                 }
		//               }
		//               else {
		//                 plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01451c00);
		//                 FUN_007c2998(plVar5,0);
		//               }
		//             }
		//             else {
		//               plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143cf08);
		//               FUN_007c9b20(plVar5,0);
		//             }
		//           }
		//           else {
		//             plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01452ec8);
		//             FUN_00789358(plVar5,0);
		//           }
		//         }
		//         else {
		//           plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01431e18);
		//           FUN_00789060(plVar5,0);
		//         }
		//       }
		//       goto LAB_0074744c;
		//     }
		//   }
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a260);
		//   FUN_007ccdac();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   plVar5 = (long *)thunk_FUN_0052cc84(lVar3);
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar5,uVar4);
		// LAB_0074744c:
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar6 = 0;
		//   }
		//   else {
		//     lVar6 = FUN_0052cb94(plVar5,lVar3);
		//     if (lVar6 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar3);
		//                     /* try { // try from 00747490 to 00747493 has its CatchHandler @ 00749290 */
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00747494 to 0074749f has its CatchHandler @ 0074928c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   return lVar6;
		// }
	}

	// RVA: 0x7514F0
	public static void ShowCaptureOverlayUI() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowCaptureOverlayUI @ 0x7514F0
		// // public static void ShowCaptureOverlayUI() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007517d0) */
		//
		// undefined8 FUN_007514f0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   uint *puVar5;
		//   long *unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//                     /* try { // try from 007514f8 to 007514ff has its CatchHandler @ 00751854 */
		//   in_stack_00000008 = FUN_00ccb9a4();
		//                     /* try { // try from 00751510 to 0075151f has its CatchHandler @ 00751850 */
		//   uVar1 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145da50,&stack0x00000008);
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar3 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto LAB_007517c0;
		//         }
		//         uVar4 = uVar4 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_007517c0:
		//     (*(code *)*puVar2)();
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0x74777C
	public static void ShowAllLeaderboardsUI(Action<UIStatus> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowAllLeaderboardsUI @ 0x74777C
		// // public static void ShowAllLeaderboardsUI(Action<UIStatus> cb) { }
		//
		// long FUN_0074777c(undefined8 *param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x21;
		//   undefined8 uVar6;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar6 = *param_1;
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar6,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar6 = *(undefined8 *)PTR_DAT_01451390;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar6,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar6 = *(undefined8 *)PTR_DAT_01438a50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014287e0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_01429d88;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar6,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar6 = *(undefined8 *)PTR_DAT_01437fb8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar6,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar6 = *(undefined8 *)PTR_DAT_0143ab30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar6,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar6 = *(undefined8 *)PTR_DAT_01461748;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar6,0);
		//                   uVar2 = FUN_00908a54();
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar6 = *(undefined8 *)PTR_DAT_014416b0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar6,0);
		//                     uVar2 = FUN_00908a54();
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar6 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar6,0);
		//                       uVar2 = FUN_00908a54();
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar6 = *(undefined8 *)PTR_DAT_0145ab70;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar6,0);
		//                         uVar2 = FUN_00908a54();
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar6 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar6,0);
		//                           uVar2 = FUN_00908a54();
		//                           if ((uVar2 & 1) == 0) {
		//                             uVar6 = *(undefined8 *)PTR_DAT_0145bf40;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             plVar4 = (long *)FUN_008f1c98(uVar6,0);
		//                             lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                             if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                               uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar6,0,0);
		//                             }
		//                             if (*(int *)(lVar5 + 0x18) == 0) {
		//                               uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar6,0,0);
		//                             }
		//                             *(long *)(lVar5 + 0x20) = unaff_x21;
		//                             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar6 = (**(code **)(*plVar4 + 0x738))
		//                                               (plVar4,lVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             lVar5 = *unaff_x24;
		//                             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar5 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar5);
		//                             }
		//                             lVar5 = FUN_007ca688();
		//                             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar5 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar6,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar6,0,0);
		//                             }
		//                             plVar4[4] = lVar5;
		//                             plVar4 = (long *)FUN_007ca114(uVar6,plVar4,0);
		//                             lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar5);
		//                             }
		//                             if (plVar4 == (long *)0x0) {
		//                               plVar3 = (long *)0x0;
		//                             }
		//                             else {
		//                               plVar3 = (long *)FUN_0052cb94(plVar4,lVar5);
		//                               if (plVar3 == (long *)0x0) {
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5)
		//                                 ;
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//                                 uVar6 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar6,0,0);
		//                               }
		//                             }
		//                           }
		//                           else {
		//                             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450c00);
		//                             FUN_007c24b0(plVar3,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448a50);
		//                           FUN_007cdc74(plVar3,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01445a70);
		//                         FUN_007c34bc(plVar3,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420f48);
		//                       FUN_007c9ecc(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450ed0);
		//                     FUN_0078a720(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014552b0);
		//                   FUN_007895a8(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142dac8);
		//                 FUN_007cda44(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142ac60);
		//               FUN_007c30e8(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014256a0);
		//             FUN_007cd81c(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457fb8);
		//         FUN_007cd5f4(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01451c00);
		//       FUN_007c2998(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143cf08);
		//     FUN_007c9b20(plVar3,0);
		//   }
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar5);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//       uVar6 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x747AD8
	public static void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan timeSpan, Action<UIStatus> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowLeaderboardUI @ 0x747AD8
		// // public static void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan timeSpan, Action<UIStatus> cb) { }
		//
		// long FUN_00747ad8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   undefined8 *puVar6;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar7;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//           FUN_004e25e0();
		//           uVar5 = (**(code **)(*unaff_x21 + 0x198))();
		//           FUN_004e25e0(uVar2,0);
		//           FUN_004e26cc(uVar2,uVar5);
		//           FUN_004e2a50(uVar2,0,uVar5);
		//           FUN_004e25e0();
		//           uVar5 = (**(code **)(*unaff_x20 + 0x198))();
		//           FUN_004e25e0(uVar2,0);
		//           FUN_004e26cc(uVar2,uVar5);
		//           FUN_004e2a50(uVar2,1,uVar5);
		//           uVar5 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar2,0);
		//           uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//           FUN_0093b0a4(uVar2,uVar5,0);
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01441930);
		//         }
		//         lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//         if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar7);
		//         }
		//         plVar4 = (long *)thunk_FUN_0052cc84(lVar7);
		//         puVar6 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//       }
		//       else {
		//         lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//         if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar7);
		//         }
		//         plVar4 = (long *)thunk_FUN_0052cc84(lVar7);
		//         puVar6 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//       }
		//     }
		//     else {
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       plVar4 = (long *)thunk_FUN_0052cc84(lVar7);
		//       puVar6 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//     }
		//   }
		//   else {
		//     lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//     if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar7);
		//     }
		//     plVar4 = (long *)thunk_FUN_0052cc84(lVar7);
		//     puVar6 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//   }
		//   (*(code *)*puVar6)();
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar7);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x7516BC
	public static void ShowSelectSnapshotUI(bool showCreateSaveUI, bool showDeleteSaveUI, int maxDisplayedSavedGames, string uiTitle, Action<SelectUIStatus, ISavedGameMetadata> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowSelectSnapshotUI @ 0x7516BC
		// // public static void ShowSelectSnapshotUI(bool showCreateSaveUI, bool showDeleteSaveUI, int maxDisplayedSavedGames, string uiTitle, Action<SelectUIStatus, ISavedGameMetadata> cb) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007517d0) */
		//
		// undefined8 FUN_007516bc(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   uint *puVar5;
		//   long *unaff_x19;
		//   undefined8 unaff_x20;
		//   undefined8 *unaff_x22;
		//
		//                     /* try { // try from 007516c4 to 007516cf has its CatchHandler @ 00751810 */
		//   uVar1 = thunk_FUN_00bd73c0(**(undefined8 **)(param_1 + 0x5a0));
		//   if ((uVar1 & 1) == 0) {
		//                     /* try { // try from 00751710 to 0075171b has its CatchHandler @ 007517fc */
		//     FUN_005331c4(*unaff_x22,0);
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* try { // try from 00751720 to 0075174b has its CatchHandler @ 0075180c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = FUN_00ccb7c4();
		//     if ((uVar1 & 1) != 0) {
		//                     /* try { // try from 00751750 to 0075175b has its CatchHandler @ 007517f8 */
		//       unaff_x20 = FUN_00750cb4();
		//     }
		//   }
		//   else {
		//                     /* try { // try from 007516d4 to 007516e3 has its CatchHandler @ 00751808 */
		//     uVar2 = FUN_00c211ac();
		//                     /* try { // try from 007516f0 to 007516f7 has its CatchHandler @ 00751804 */
		//     unaff_x20 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01451ab0);
		//                     /* try { // try from 007516f8 to 00751707 has its CatchHandler @ 00751800 */
		//     FUN_00c20e4c(unaff_x20,uVar2,0);
		//   }
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar1 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto LAB_007517c0;
		//         }
		//         uVar1 = uVar1 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar1 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_007517c0:
		//     (*(code *)*puVar3)();
		//   }
		//   return unaff_x20;
		// }
	}

	// RVA: 0x751BBC
	public static void ShowRtmpSelectOpponentsUI(uint minOpponents, uint maxOpponents, Action<UIStatus, AndroidHelperFragment.InvitationResultHolder> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowRtmpSelectOpponentsUI @ 0x751BBC
		// // public static void ShowRtmpSelectOpponentsUI(uint minOpponents, uint maxOpponents, Action<UIStatus, AndroidHelperFragment.InvitationResultHolder> cb) { }
		//
		// undefined8 FUN_00751bbc(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *unaff_x20;
		//
		//   lVar1 = FUN_0052c85c();
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x20 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)unaff_x20[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[4] = lVar1;
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d0c8);
		//   FUN_00c21208(uVar3,*(undefined8 *)PTR_DAT_01422bb8);
		//   return uVar3;
		// }
	}

	// RVA: 0x75200C
	public static void ShowTbmpSelectOpponentsUI(uint minOpponents, uint maxOpponents, Action<UIStatus, AndroidHelperFragment.InvitationResultHolder> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowTbmpSelectOpponentsUI @ 0x75200C
		// // public static void ShowTbmpSelectOpponentsUI(uint minOpponents, uint maxOpponents, Action<UIStatus, AndroidHelperFragment.InvitationResultHolder> cb) { }
		//
		// undefined8 FUN_0075200c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   if ((unaff_x19 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(int *)(unaff_x20 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(long *)(unaff_x20 + 0x20) = unaff_x19;
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d0c8);
		//   FUN_00c21208(uVar2,*(undefined8 *)PTR_DAT_01433d20);
		//   return uVar2;
		// }
	}

	// RVA: 0x751BCC
	private static void ShowSelectOpponentsUI(uint minOpponents, uint maxOpponents, bool isRealTime, Action<UIStatus, AndroidHelperFragment.InvitationResultHolder> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowSelectOpponentsUI @ 0x751BCC
		// // private static void ShowSelectOpponentsUI(uint minOpponents, uint maxOpponents, bool isRealTime, Action<UIStatus, AndroidHelperFragment.InvitationResultHolder> cb) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x752024
	public static void ShowWaitingRoomUI(AndroidJavaObject room, int minParticipantsToStart, Action<AndroidHelperFragment.WaitingRoomUIStatus, AndroidJavaObject> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowWaitingRoomUI @ 0x752024
		// // public static void ShowWaitingRoomUI(AndroidJavaObject room, int minParticipantsToStart, Action<AndroidHelperFragment.WaitingRoomUIStatus, AndroidJavaObject> cb) { }
		//
		// void FUN_00752024(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x75243C
	public static void ShowInboxUI(Action<UIStatus, TurnBasedMatch> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowInboxUI @ 0x75243C
		// // public static void ShowInboxUI(Action<UIStatus, TurnBasedMatch> cb) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x75279C
	public static void ShowInvitationInboxUI(Action<UIStatus, Invitation> cb) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$ShowInvitationInboxUI @ 0x75279C
		// // public static void ShowInvitationInboxUI(Action<UIStatus, Invitation> cb) { }
		//
		// undefined8 FUN_0075279c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//                     /* try { // try from 007527a4 to 007527c3 has its CatchHandler @ 00752808 */
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00c236f8();
		//                     /* try { // try from 007527c4 to 007527d3 has its CatchHandler @ 007527fc */
		//   uVar2 = FUN_00c1ebe4(uVar1,0);
		//   FUN_00c1e87c(uVar1,0);
		//   return uVar2;
		// }
	}

	// RVA: 0x752AFC
	private static List<string> CreatePlayerIdsToInvite(AndroidJavaObject playerIdsObject) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$CreatePlayerIdsToInvite @ 0x752AFC
		// // private static List<string> CreatePlayerIdsToInvite(AndroidJavaObject playerIdsObject) { }
		//
		// undefined8 FUN_00752afc(void)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   ulong unaff_x23;
		//   undefined8 *puVar6;
		//   int unaff_w25;
		//
		//   if (unaff_w25 == 1) {
		//     puVar1 = (undefined8 *)__cxa_begin_catch();
		//     puVar6 = (undefined8 *)*puVar1;
		//                     /* try { // try from 00752b24 to 00752b27 has its CatchHandler @ 00752bd4 */
		//     uVar2 = FUN_004e94bc(*(undefined8 *)PTR_DAT_014255d8,*puVar6);
		//     if ((uVar2 & 1) == 0) {
		//       puVar6 = (undefined8 *)__cxa_allocate_exception(8);
		//       *puVar6 = *puVar1;
		//                     /* try { // try from 00752ba8 to 00752bb7 has its CatchHandler @ 00752bd4 */
		//                     /* WARNING: Subroutine does not return */
		//       __cxa_throw(puVar6,&PTR_PTR____class_type_info_0132a620,0);
		//     }
		//                     /* try { // try from 00752b2c to 00752b2f has its CatchHandler @ 00752bc8 */
		//     __cxa_end_catch();
		//     if ((unaff_x23 & 1) == 0) {
		//                     /* try { // try from 00752b50 to 00752b67 has its CatchHandler @ 00752bbc */
		//       uVar3 = FUN_00c1eb24();
		//     }
		//     else {
		//                     /* try { // try from 00752b34 to 00752b4b has its CatchHandler @ 00752bc0 */
		//       uVar3 = FUN_00c1eb84();
		//     }
		//                     /* try { // try from 00752b68 to 00752b77 has its CatchHandler @ 00752bc4 */
		//     uVar2 = FUN_0093f26c(uVar3,0,0);
		//     if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 00752b88 to 00752b97 has its CatchHandler @ 00752bb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(puVar6,0,*(undefined8 *)PTR_DAT_01449938);
		//     }
		//     FUN_00c1e87c();
		//   }
		//   else {
		//     if (unaff_w25 != 1) {
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume();
		//     }
		//     plVar4 = (long *)__cxa_begin_catch();
		//     lVar5 = *plVar4;
		//     __cxa_end_catch();
		//     FUN_00c1e87c();
		//     if (lVar5 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(lVar5,0,0);
		//     }
		//     uVar3 = 0;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x752CD4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment$$.ctor @ 0x752CD4
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x007533d8) */
		//
		// undefined8 FUN_00752cd4(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   undefined8 *puVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   uint *puVar9;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   undefined8 uVar10;
		//   long *unaff_x24;
		//   long *unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005013d0();
		//   uVar4 = FUN_00c2347c();
		//   if ((uVar4 & 1) == 0) {
		//     uVar10 = *(undefined8 *)PTR_DAT_01454388;
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//     puVar6 = (undefined8 *)PTR_DAT_01421b20;
		//     if ((uVar4 & 1) == 0) {
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0143b1c8 + 0x120);
		//       if ((bVar1 <= *(byte *)(*unaff_x20 + 0x120)) &&
		//          (*(long *)(*(long *)(*unaff_x20 + 200) + (ulong)bVar1 * 8 + -8) ==
		//           *(long *)PTR_DAT_0143b1c8)) {
		//         if (unaff_x20[2] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = FUN_00c2196c(unaff_x20[2],0);
		//         lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d0c8);
		//         FUN_00c21554(lVar8,uVar10,0);
		//         uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//         if (lVar8 != 0) {
		//           uVar10 = FUN_00ccb9f4(lVar8,*(undefined8 *)PTR_DAT_0145a5d8,uVar10,
		//                                 *(undefined8 *)PTR_DAT_01422648);
		//           uVar10 = FUN_00bd1804(*(undefined8 *)PTR_DAT_01458ce0,uVar10,
		//                                 *(undefined8 *)PTR_DAT_014430b8,0);
		//           return uVar10;
		//         }
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = *(undefined8 *)PTR_DAT_01426e68;
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar10,0);
		//       uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//       puVar6 = (undefined8 *)PTR_DAT_014350f0;
		//       if ((uVar4 & 1) == 0) {
		//         uVar10 = *(undefined8 *)PTR_DAT_0145bff8;
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar10,0);
		//         uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//         puVar6 = (undefined8 *)PTR_DAT_014293e0;
		//         if ((uVar4 & 1) == 0) {
		//           uVar10 = *(undefined8 *)PTR_DAT_014422b0;
		//           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar10,0);
		//           uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//           if ((uVar4 & 1) == 0) {
		//             uVar10 = *(undefined8 *)PTR_DAT_01430cb8;
		//             if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar10 = FUN_008f1c98(uVar10,0);
		//             lVar8 = *unaff_x25;
		//             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar8);
		//             }
		//             uVar4 = FUN_00c234a8(uVar10);
		//             if ((uVar4 & 1) == 0) {
		//               uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,6);
		//               FUN_004e25e0(uVar10,0);
		//               puVar2 = PTR_DAT_0142a658;
		//               FUN_004e26cc(uVar10,*(undefined8 *)PTR_DAT_0142a658);
		//               FUN_004e2a50(uVar10,0,*(undefined8 *)puVar2);
		//               FUN_004e25e0(uVar10,0);
		//               FUN_004e26cc(uVar10);
		//               FUN_004e2a50(uVar10,1);
		//               FUN_004e25e0(uVar10,0);
		//               puVar2 = PTR_DAT_0145c298;
		//               FUN_004e26cc(uVar10,*(undefined8 *)PTR_DAT_0145c298);
		//               FUN_004e2a50(uVar10,2,*(undefined8 *)puVar2);
		//               FUN_004e25e0(uVar10,0);
		//               FUN_004e26cc(uVar10);
		//               FUN_004e2a50(uVar10,3);
		//               FUN_004e25e0(uVar10,0);
		//               puVar2 = PTR_DAT_01438298;
		//               FUN_004e26cc(uVar10,*(undefined8 *)PTR_DAT_01438298);
		//               FUN_004e2a50(uVar10,4,*(undefined8 *)puVar2);
		//               puVar6 = (undefined8 *)PTR_DAT_0145f208;
		//               if (unaff_x19 != unaff_x20) {
		//                 puVar6 = (undefined8 *)PTR_DAT_014212d0;
		//               }
		//               uVar7 = *puVar6;
		//               FUN_004e25e0(uVar10,0);
		//               FUN_004e26cc(uVar10,uVar7);
		//               FUN_004e2a50(uVar10,5,uVar7);
		//               uVar10 = FUN_00bdc478(uVar10,0);
		//               uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//               FUN_007c13bc(uVar7,uVar10,0);
		//             }
		//             else {
		//               if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               iVar3 = (**(code **)(*unaff_x19 + 0x2e8))();
		//               if (iVar3 == 1) {
		//                 plVar5 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450040);
		//                 FUN_00c5814c(plVar5,0);
		//                 if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                   FUN_0051ea2c(0);
		//                 }
		//                 FUN_00c57bd0(plVar5,0x5b,0);
		//                 (**(code **)(*unaff_x19 + 0x768))();
		//                 uVar10 = FUN_00752c2c();
		//                 if (plVar5 != (long *)0x0) {
		//                   FUN_00c5667c(plVar5,uVar10,0);
		//                   uVar10 = (**(code **)(*plVar5 + 0x158))(plVar5,*(undefined8 *)(*plVar5 + 0x160));
		//                   return uVar10;
		//                 }
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//               FUN_007c13bc(uVar7,*(undefined8 *)PTR_DAT_01423cb8,0);
		//             }
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014292d0);
		//           }
		//           puVar6 = (undefined8 *)PTR_DAT_014586b0;
		//           if (unaff_x19 != unaff_x20) {
		//             lVar8 = *unaff_x20;
		//             bVar1 = *(byte *)(*(long *)PTR_DAT_0144d0c8 + 0x120);
		//             if ((*(byte *)(lVar8 + 0x120) < bVar1) ||
		//                (*(long *)(*(long *)(lVar8 + 200) + (ulong)bVar1 * 8 + -8) !=
		//                 *(long *)PTR_DAT_0144d0c8)) {
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar8 + 0x40));
		//                     /* try { // try from 00753044 to 00753047 has its CatchHandler @ 00753710 */
		//               uVar10 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00753048 to 00753053 has its CatchHandler @ 0075370c */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar10,0,0);
		//             }
		//             FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//             plVar5 = (long *)FUN_00ccb9f4();
		//                     /* try { // try from 007530b0 to 007530bf has its CatchHandler @ 0075372c */
		//             uVar10 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,0);
		//             if (plVar5 == (long *)0x0) {
		//                     /* try { // try from 007530c4 to 007530f3 has its CatchHandler @ 00753730 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar10 = FUN_00ccb9f4(plVar5,*(undefined8 *)PTR_DAT_0145a5d8,uVar10,
		//                                   *(undefined8 *)PTR_DAT_01422648);
		//                     /* try { // try from 0075310c to 00753117 has its CatchHandler @ 00753728 */
		//             uVar10 = FUN_00bd1804(*(undefined8 *)PTR_DAT_01458ce0,uVar10,
		//                                   *(undefined8 *)PTR_DAT_014430b8,0);
		//             if (plVar5 == (long *)0x0) {
		//               return uVar10;
		//             }
		//             lVar8 = *plVar5;
		//             if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               puVar9 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(puVar9 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//                   puVar6 = (undefined8 *)(lVar8 + (ulong)*puVar9 * 0x10 + 0x128);
		//                   goto LAB_007533c8;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 puVar9 = puVar9 + 4;
		//               } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar6 = (undefined8 *)FUN_004ebb78(plVar5,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_007533c8:
		//             (*(code *)*puVar6)(plVar5,puVar6[1]);
		//             return uVar10;
		//           }
		//         }
		//       }
		//     }
		//   }
		//   else {
		//     uVar10 = *(undefined8 *)PTR_DAT_0144ba00;
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//     puVar6 = (undefined8 *)PTR_DAT_01454ca0;
		//     if ((uVar4 & 1) == 0) {
		//       uVar10 = *(undefined8 *)PTR_DAT_014517a8;
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar10,0);
		//       uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//       puVar6 = (undefined8 *)PTR_DAT_01420a68;
		//       if ((uVar4 & 1) == 0) {
		//         uVar10 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar10,0);
		//         uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//         puVar6 = (undefined8 *)PTR_DAT_014293a0;
		//         if ((uVar4 & 1) == 0) {
		//           uVar10 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar10,0);
		//           uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//           puVar6 = (undefined8 *)PTR_DAT_01425f20;
		//           if ((uVar4 & 1) == 0) {
		//             uVar10 = *(undefined8 *)PTR_DAT_01429d88;
		//             if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar10,0);
		//             uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//             puVar6 = (undefined8 *)PTR_DAT_01426c50;
		//             if ((uVar4 & 1) == 0) {
		//               uVar10 = *(undefined8 *)PTR_DAT_014416b0;
		//               if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar10,0);
		//               uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//               puVar6 = (undefined8 *)PTR_DAT_01435168;
		//               if ((uVar4 & 1) == 0) {
		//                 uVar10 = *(undefined8 *)PTR_DAT_01461748;
		//                 if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar10,0);
		//                 uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//                 puVar6 = (undefined8 *)PTR_DAT_01457458;
		//                 if ((uVar4 & 1) == 0) {
		//                   uVar10 = *(undefined8 *)PTR_DAT_0143ab30;
		//                   if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar10,0);
		//                   uVar4 = (**(code **)(*unaff_x19 + 0x858))();
		//                   puVar6 = (undefined8 *)PTR_DAT_01449cd8;
		//                   if ((uVar4 & 1) != 0) {
		//                     puVar6 = (undefined8 *)PTR_DAT_0143fc30;
		//                   }
		//                 }
		//               }
		//             }
		//           }
		//         }
		//       }
		//     }
		//   }
		//   return *puVar6;
		// }
	}
}
}
