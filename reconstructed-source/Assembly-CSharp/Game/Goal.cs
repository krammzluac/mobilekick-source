// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3864 | Namespace: (global) | Type: Goal
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Goal : BaseObject
{
	// Fields
	public static Goal current; // 0x0
	public Cloth netCloth; // 0x58
	public Renderer netRenderer; // 0x60
	public Vector2 center; // 0x68
	public Vector2 left; // 0x70
	public Vector2 right; // 0x78
	public Vector2 direction; // 0x80
	public Vector2 gkPoint; // 0x88
	public Vector2 penaltyPoint; // 0x90

	// Methods

	// RVA: 0x7436D8
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Goal$$Awake @ 0x7436D8
		// // void Goal__Awake (Goal_o* __this, const MethodInfo* method);
		//
		// long FUN_007436d8(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   int in_w8;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_014517a8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01443e50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           uVar3 = FUN_00908a54();
		//                           if ((uVar3 & 1) == 0) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) == 0) {
		//                               uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) == 0) {
		//                                 uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar2,0);
		//                                 uVar3 = FUN_00908a54();
		//                                 if ((uVar3 & 1) == 0) {
		//                                   while( true ) {
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar3 = FUN_00908a54();
		//                                     if ((uVar3 & 1) != 0) {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8)
		//                                       ;
		//                                       FUN_007cdd90(plVar4,0);
		//                                       goto code_r0x0074346c;
		//                                     }
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar3 = FUN_00908a54();
		//                                     if ((uVar3 & 1) != 0) {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00)
		//                                       ;
		//                                       FUN_007c276c(plVar4,0);
		//                                       goto code_r0x0074346c;
		//                                     }
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar3 = FUN_00908a54();
		//                                     if ((uVar3 & 1) != 0) {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690)
		//                                       ;
		//                                       FUN_007cae90(plVar4,0);
		//                                       goto code_r0x0074346c;
		//                                     }
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar3 = FUN_00908a54();
		//                                     if ((uVar3 & 1) != 0) {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8)
		//                                       ;
		//                                       FUN_0078a310(plVar4,0);
		//                                       goto code_r0x0074346c;
		//                                     }
		//                                     uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar3 = FUN_00908a54();
		//                                     if ((uVar3 & 1) != 0) {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258)
		//                                       ;
		//                                       func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                                       goto code_r0x0074346c;
		//                                     }
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     lVar8 = *unaff_x24;
		//                                     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                       FUN_005013d0(lVar8);
		//                                     }
		//                                     uVar3 = FUN_007ca538();
		//                                     if ((uVar3 & 1) != 0) {
		//                                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       lVar8 = FUN_007ca264();
		//                                       lVar1 = *unaff_x23;
		//                                       uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                         FUN_005013d0(lVar1);
		//                                       }
		//                                       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                                       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,
		//                                                                     2);
		//                                       if (lVar8 == 0) {
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if (*(int *)(lVar8 + 0x18) == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       lVar1 = *(long *)(lVar8 + 0x20);
		//                                       if (plVar5 == (long *)0x0) {
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if ((lVar1 != 0) &&
		//                                          (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)
		//                                                               ), lVar6 == 0)) {
		//                                         uVar2 = FUN_0051fe50();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       if ((int)plVar5[3] == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       plVar5[4] = lVar1;
		//                                       if (*(uint *)(lVar8 + 0x18) < 2) {
		//                                         uVar2 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       lVar8 = *(long *)(lVar8 + 0x28);
		//                                       if ((lVar8 != 0) &&
		//                                          (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)
		//                                                               ), lVar1 == 0)) {
		//                                         uVar2 = FUN_0051fe50();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       if (*(uint *)(plVar5 + 3) < 2) {
		//                                         uVar2 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       plVar5[5] = lVar8;
		//                                       if (plVar4 == (long *)0x0) {
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                         (plVar4,plVar5,
		//                                                          *(undefined8 *)(*plVar4 + 0x740));
		//                                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,
		//                                                                     1);
		//                                       if (plVar4 == (long *)0x0) {
		//                                         FUN_0051ea2c();
		//                                       }
		//                                       if ((unaff_x20 != 0) &&
		//                                          (lVar8 = FUN_0052cb94(unaff_x20,
		//                                                                *(undefined8 *)(*plVar4 + 0x40)),
		//                                          lVar8 == 0)) {
		//                                         uVar7 = FUN_0051fe50();
		//                                         FUN_0051e99c(uVar7,0,0);
		//                                       }
		//                                       if ((int)plVar4[3] == 0) {
		//                                         uVar7 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar7,0,0);
		//                                       }
		//                                       plVar4[4] = unaff_x20;
		//                                       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                                       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                         FUN_004eafa0(lVar8);
		//                                       }
		//                                       if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                       if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),
		//                                                    lVar8);
		//                                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                                       FUN_0051e99c(uVar2,0,0);
		//                                       goto DAT_00744630;
		//                                     }
		//                                     uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     lVar8 = *unaff_x24;
		//                                     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                       FUN_005013d0(lVar8);
		//                                     }
		//                                     uVar3 = FUN_007ca538();
		//                                     lVar8 = *unaff_x24;
		//                                     if ((uVar3 & 1) != 0) {
		//                                       if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                          (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                         FUN_005013d0(lVar8);
		//                                       }
		//                                       lVar8 = FUN_007ca264();
		//                                       lVar1 = *unaff_x23;
		//                                       uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                         FUN_005013d0(lVar1);
		//                                       }
		//                                       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                                       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,
		//                                                                     1);
		//                                       if (lVar8 == 0) {
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if (*(int *)(lVar8 + 0x18) == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       lVar8 = *(long *)(lVar8 + 0x20);
		//                                       if (plVar5 == (long *)0x0) {
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       if ((lVar8 != 0) &&
		//                                          (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)
		//                                                               ), lVar1 == 0)) {
		//                                         uVar2 = FUN_0051fe50();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       if ((int)plVar5[3] == 0) {
		//                                         uVar2 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar2,0,0);
		//                                       }
		//                                       plVar5[4] = lVar8;
		//                                       if (plVar4 == (long *)0x0) {
		//                                         FUN_0051ea2c(0);
		//                                       }
		//                                       uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                         (plVar4,plVar5,
		//                                                          *(undefined8 *)(*plVar4 + 0x740));
		//                                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,
		//                                                                     1);
		//                                       if (plVar4 == (long *)0x0) {
		//                                         FUN_0051ea2c();
		//                                       }
		//                                       if ((unaff_x20 != 0) &&
		//                                          (lVar8 = FUN_0052cb94(unaff_x20,
		//                                                                *(undefined8 *)(*plVar4 + 0x40)),
		//                                          lVar8 == 0)) {
		//                                         uVar7 = FUN_0051fe50();
		//                                         FUN_0051e99c(uVar7,0,0);
		//                                       }
		//                                       if ((int)plVar4[3] == 0) {
		//                                         uVar7 = FUN_0051f84c();
		//                                         FUN_0051e99c(uVar7,0,0);
		//                                       }
		//                                       plVar4[4] = unaff_x20;
		//                                       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                                       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                         FUN_004eafa0(lVar8);
		//                                       }
		//                                       if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                       if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),
		//                                                    lVar8);
		//                                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                                       FUN_0051e99c(uVar2,0,0);
		//                                       goto DAT_00744630;
		//                                     }
		//                                     if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                        (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                       FUN_005013d0(lVar8);
		//                                     }
		//                                     lVar8 = FUN_007ca298();
		//                                     lVar1 = *unaff_x23;
		//                                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                       FUN_005013d0(lVar1);
		//                                     }
		//                                     uVar3 = FUN_008f1d38(lVar8,0,0);
		//                                     if ((uVar3 & 1) != 0) break;
		//                                     uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                     FUN_004e25e0();
		//                                     uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                                     FUN_004e25e0(uVar2,0);
		//                                     FUN_004e26cc(uVar2,uVar7);
		//                                     FUN_004e2a50(uVar2,0,uVar7);
		//                                     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0
		//                                                             );
		//                                     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                                     func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                                     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014442a0);
		//                                     FUN_00557724();
		//                                   }
		//                                   uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                                   plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                                   if (plVar5 == (long *)0x0) {
		//                                     FUN_0051ea2c();
		//                                   }
		//                                   if ((unaff_x21 != (long *)0x0) &&
		//                                      (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                     uVar2 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar2,0,0);
		//                                   }
		//                                   if ((int)plVar5[3] == 0) {
		//                                     uVar2 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar2,0,0);
		//                                   }
		//                                   plVar5[4] = (long)unaff_x21;
		//                                   if ((lVar8 != 0) &&
		//                                      (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                      lVar1 == 0)) {
		//                                     uVar2 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar2,0,0);
		//                                   }
		//                                   if (*(uint *)(plVar5 + 3) < 2) {
		//                                     uVar2 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar2,0,0);
		//                                   }
		//                                   plVar5[5] = lVar8;
		//                                   if (plVar4 == (long *)0x0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                     (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740))
		//                                   ;
		//                                   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                   lVar1 = *unaff_x24;
		//                                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                     FUN_005013d0(lVar1);
		//                                   }
		//                                   lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//                                   if (plVar4 == (long *)0x0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   if ((lVar8 != 0) &&
		//                                      (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                                      lVar1 == 0)) {
		//                                     uVar7 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar7,0,0);
		//                                   }
		//                                   if ((int)plVar4[3] == 0) {
		//                                     uVar7 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar7,0,0);
		//                                   }
		//                                   plVar4[4] = lVar8;
		//                                   plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                                   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                     FUN_004eafa0(lVar8);
		//                                   }
		//                                   if (plVar5 != (long *)0x0) {
		//                                     plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                     if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),
		//                                                  lVar8);
		//                                     uVar2 = FUN_0051f818(in_stack_00000008);
		//                                     FUN_0051e99c(uVar2,0,0);
		// DAT_00744630:
		//                                     func_0x005fd748(&stack0x00000008);
		//                                   }
		// code_r0x00744638:
		//                                   plVar4 = (long *)0x0;
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                                   FUN_007c364c(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                                 FUN_0078a5f8(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                               FUN_0078a464(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                             FUN_007ca044(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                           FUN_0078a850(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                         FUN_007896d0(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                       FUN_007cdb58(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                     FUN_007c3260(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                   FUN_007cd930(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                 FUN_007c2ecc(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//               FUN_007cd708(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//             FUN_007c2b10(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//           FUN_007c9c98(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//         FUN_00789480(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//       FUN_0078918c(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//     FUN_007cad74(plVar4,0);
		//   }
		// code_r0x0074346c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x743854
	public void ResetCloth() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Goal$$ResetCloth @ 0x743854
		// // void Goal__ResetCloth (Goal_o* __this, const MethodInfo* method);
		//
		// long FUN_00743854(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94();
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40),lVar3);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x743910
	public void SetTexture(int skinId) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Goal$$SetTexture @ 0x743910
		// // void Goal__SetTexture (Goal_o* __this, int32_t skinId, const MethodInfo* method);
		//
		// long FUN_00743910(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8(**(undefined8 **)(param_1 + 0xc00));
		//   FUN_007c2998(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x743AA0
	public void SetCollisionMode(bool continuous) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Goal$$SetCollisionMode @ 0x743AA0
		// // void Goal__SetCollisionMode (Goal_o* __this, bool continuous, const MethodInfo* method);
		//
		// long FUN_00743aa0(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           uVar3 = FUN_00908a54();
		//                           if ((uVar3 & 1) == 0) {
		//                             while( true ) {
		//                               uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) != 0) {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                                 FUN_007cdd90(plVar4,0);
		//                                 goto code_r0x0074346c;
		//                               }
		//                               uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) != 0) {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                                 FUN_007c276c(plVar4,0);
		//                                 goto code_r0x0074346c;
		//                               }
		//                               uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) != 0) {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                                 FUN_007cae90(plVar4,0);
		//                                 goto code_r0x0074346c;
		//                               }
		//                               uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) != 0) {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                                 FUN_0078a310(plVar4,0);
		//                                 goto code_r0x0074346c;
		//                               }
		//                               uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar3 = FUN_00908a54();
		//                               if ((uVar3 & 1) != 0) {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                                 func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                                 goto code_r0x0074346c;
		//                               }
		//                               uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               lVar8 = *unaff_x24;
		//                               if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar8);
		//                               }
		//                               uVar3 = FUN_007ca538();
		//                               if ((uVar3 & 1) != 0) {
		//                                 if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 lVar8 = FUN_007ca264();
		//                                 lVar1 = *unaff_x23;
		//                                 uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar1);
		//                                 }
		//                                 plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                                 plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                                 if (lVar8 == 0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if (*(int *)(lVar8 + 0x18) == 0) {
		//                                   uVar2 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 lVar1 = *(long *)(lVar8 + 0x20);
		//                                 if (plVar5 == (long *)0x0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if ((lVar1 != 0) &&
		//                                    (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)),
		//                                    lVar6 == 0)) {
		//                                   uVar2 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 if ((int)plVar5[3] == 0) {
		//                                   uVar2 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 plVar5[4] = lVar1;
		//                                 if (*(uint *)(lVar8 + 0x18) < 2) {
		//                                   uVar2 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 lVar8 = *(long *)(lVar8 + 0x28);
		//                                 if ((lVar8 != 0) &&
		//                                    (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                    lVar1 == 0)) {
		//                                   uVar2 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 if (*(uint *)(plVar5 + 3) < 2) {
		//                                   uVar2 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 plVar5[5] = lVar8;
		//                                 if (plVar4 == (long *)0x0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                   (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                                 plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                 if (plVar4 == (long *)0x0) {
		//                                   FUN_0051ea2c();
		//                                 }
		//                                 if ((unaff_x20 != 0) &&
		//                                    (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                    lVar8 == 0)) {
		//                                   uVar7 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                 }
		//                                 if ((int)plVar4[3] == 0) {
		//                                   uVar7 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                 }
		//                                 plVar4[4] = unaff_x20;
		//                                 plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                                 lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                 if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                   FUN_004eafa0(lVar8);
		//                                 }
		//                                 if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                                 plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                 if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8)
		//                                 ;
		//                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                                 FUN_0051e99c(uVar2,0,0);
		//                                 goto DAT_00744630;
		//                               }
		//                               uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               lVar8 = *unaff_x24;
		//                               if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar8);
		//                               }
		//                               uVar3 = FUN_007ca538();
		//                               lVar8 = *unaff_x24;
		//                               if ((uVar3 & 1) != 0) {
		//                                 if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                    (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar8);
		//                                 }
		//                                 lVar8 = FUN_007ca264();
		//                                 lVar1 = *unaff_x23;
		//                                 uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar1);
		//                                 }
		//                                 plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                                 plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                                 if (lVar8 == 0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if (*(int *)(lVar8 + 0x18) == 0) {
		//                                   uVar2 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 lVar8 = *(long *)(lVar8 + 0x20);
		//                                 if (plVar5 == (long *)0x0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if ((lVar8 != 0) &&
		//                                    (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                    lVar1 == 0)) {
		//                                   uVar2 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 if ((int)plVar5[3] == 0) {
		//                                   uVar2 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar2,0,0);
		//                                 }
		//                                 plVar5[4] = lVar8;
		//                                 if (plVar4 == (long *)0x0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                   (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                                 plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                 if (plVar4 == (long *)0x0) {
		//                                   FUN_0051ea2c();
		//                                 }
		//                                 if ((unaff_x20 != 0) &&
		//                                    (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                    lVar8 == 0)) {
		//                                   uVar7 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                 }
		//                                 if ((int)plVar4[3] == 0) {
		//                                   uVar7 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                 }
		//                                 plVar4[4] = unaff_x20;
		//                                 plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                                 lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                 if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                   FUN_004eafa0(lVar8);
		//                                 }
		//                                 if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                                 plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                                 if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8)
		//                                 ;
		//                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                                 FUN_0051e99c(uVar2,0,0);
		//                                 goto DAT_00744630;
		//                               }
		//                               if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                  (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar8);
		//                               }
		//                               lVar8 = FUN_007ca298();
		//                               lVar1 = *unaff_x23;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               uVar3 = FUN_008f1d38(lVar8,0,0);
		//                               if ((uVar3 & 1) != 0) break;
		//                               uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               FUN_004e25e0();
		//                               uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                               FUN_004e25e0(uVar2,0);
		//                               FUN_004e26cc(uVar2,uVar7);
		//                               FUN_004e2a50(uVar2,0,uVar7);
		//                               unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                               unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                               func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                               FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014442a0);
		//                               FUN_00557724();
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                             plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                             if (plVar5 == (long *)0x0) {
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0))
		//                             {
		//                               uVar2 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar5[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar5[4] = (long)unaff_x21;
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if (*(uint *)(plVar5 + 3) < 2) {
		//                               uVar2 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar5[5] = lVar8;
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                               (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             lVar1 = *unaff_x24;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar7 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar7,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar7 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar7,0,0);
		//                             }
		//                             plVar4[4] = lVar8;
		//                             plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar8);
		//                             }
		//                             if (plVar5 != (long *)0x0) {
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                               FUN_0051e99c(uVar2,0,0);
		// DAT_00744630:
		//                               func_0x005fd748(&stack0x00000008);
		//                             }
		// code_r0x00744638:
		//                             plVar4 = (long *)0x0;
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                             FUN_007c364c(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                           FUN_0078a5f8(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                         FUN_0078a464(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                       FUN_007ca044(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                     FUN_0078a850(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                   FUN_007896d0(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                 FUN_007cdb58(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//               FUN_007c3260(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//             FUN_007cd930(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//           FUN_007c2ecc(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//         FUN_007cd708(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//       FUN_007c2b10(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//     FUN_007c9c98(plVar4,0);
		//   }
		// code_r0x0074346c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x743AD8
	public void DefineBall(Ball ball) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Goal$$DefineBall @ 0x743AD8
		// // void Goal__DefineBall (Goal_o* __this, Ball_o* ball, const MethodInfo* method);
		//
		// long FUN_00743ad8(undefined8 *param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   undefined8 *puVar8;
		//   long lVar9;
		//   uint in_w9;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar10;
		//   long *unaff_x21;
		//   undefined8 uVar11;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar11 = *param_1;
		//   if (((in_w9 >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar11,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar11 = *(undefined8 *)PTR_DAT_01438a50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar11,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar11 = *(undefined8 *)PTR_DAT_01429d88;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar11,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar11 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar11,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//           FUN_004e25e0();
		//           plVar3 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//           FUN_004e25e0(uVar11,0);
		//           FUN_004e26cc(uVar11,plVar3);
		//           FUN_004e2a50(uVar11,0,plVar3);
		//           FUN_004e25e0();
		//           uVar7 = (**(code **)(*unaff_x20 + 0x198))();
		//           FUN_004e25e0(uVar11,0);
		//           FUN_004e26cc(uVar11,uVar7);
		//           FUN_004e2a50(uVar11,1,uVar7);
		//           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar11,0);
		//           lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//           FUN_0093b0a4(lVar10,unaff_x19,0);
		//           while( true ) {
		//             FUN_0051e99c(lVar10,0,*(undefined8 *)PTR_DAT_014442a0);
		//             FUN_00557724();
		//             uVar11 = *(undefined8 *)PTR_DAT_0145ab70;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//             if ((uVar2 & 1) != 0) {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//               FUN_007cdd90(plVar3,0);
		//               goto code_r0x0074346c;
		//             }
		//             uVar11 = *(undefined8 *)PTR_DAT_0144c6e8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//             if ((uVar2 & 1) != 0) {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//               FUN_007c276c(plVar3,0);
		//               goto code_r0x0074346c;
		//             }
		//             uVar11 = *(undefined8 *)PTR_DAT_0143f468;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//             if ((uVar2 & 1) != 0) {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//               FUN_007cae90(plVar3,0);
		//               goto code_r0x0074346c;
		//             }
		//             uVar11 = *(undefined8 *)PTR_DAT_0144f9d0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//             if ((uVar2 & 1) != 0) {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//               FUN_0078a310(plVar3,0);
		//               goto code_r0x0074346c;
		//             }
		//             uVar11 = *(undefined8 *)PTR_DAT_01457c58;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//             if ((uVar2 & 1) != 0) {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//               func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//               goto code_r0x0074346c;
		//             }
		//             uVar11 = *(undefined8 *)PTR_DAT_0143ae30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             lVar1 = *unaff_x24;
		//             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//             if ((uVar2 & 1) != 0) {
		//               if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               lVar1 = FUN_007ca264(plVar3,0);
		//               lVar9 = *unaff_x23;
		//               uVar11 = *(undefined8 *)PTR_DAT_0143eba0;
		//               if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar9);
		//               }
		//               plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//               if (lVar1 == 0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(int *)(lVar1 + 0x18) == 0) {
		//                 uVar11 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               lVar9 = *(long *)(lVar1 + 0x20);
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((lVar9 != 0) &&
		//                  (lVar5 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//                 uVar11 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               if ((int)plVar4[3] == 0) {
		//                 uVar11 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               plVar4[4] = lVar9;
		//               if (*(uint *)(lVar1 + 0x18) < 2) {
		//                 uVar11 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               lVar1 = *(long *)(lVar1 + 0x28);
		//               if ((lVar1 != 0) &&
		//                  (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0)) {
		//                 uVar11 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               if (*(uint *)(plVar4 + 3) < 2) {
		//                 uVar11 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               plVar4[5] = lVar1;
		//               if (plVar3 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                  (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//               plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//               if (plVar3 == (long *)0x0) {
		//                 FUN_0051ea2c();
		//               }
		//               if ((lVar10 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                 uVar7 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               if ((int)plVar3[3] == 0) {
		//                 uVar7 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               plVar3[4] = lVar10;
		//               plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//               lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//               if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar10);
		//               }
		//               if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//               plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//               if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//               uVar11 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar11,0,0);
		//               goto DAT_00744630;
		//             }
		//             uVar11 = *(undefined8 *)PTR_DAT_01454a30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             lVar1 = *unaff_x24;
		//             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//             lVar1 = *unaff_x24;
		//             if ((uVar2 & 1) != 0) {
		//               if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar1);
		//               }
		//               lVar1 = FUN_007ca264(plVar3,0);
		//               lVar9 = *unaff_x23;
		//               uVar11 = *(undefined8 *)PTR_DAT_01460398;
		//               if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar9);
		//               }
		//               plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//               if (lVar1 == 0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(int *)(lVar1 + 0x18) == 0) {
		//                 uVar11 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               lVar1 = *(long *)(lVar1 + 0x20);
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((lVar1 != 0) &&
		//                  (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0)) {
		//                 uVar11 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               if ((int)plVar4[3] == 0) {
		//                 uVar11 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar11,0,0);
		//               }
		//               plVar4[4] = lVar1;
		//               if (plVar3 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                  (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//               plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//               if (plVar3 == (long *)0x0) {
		//                 FUN_0051ea2c();
		//               }
		//               if ((lVar10 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                 uVar7 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               if ((int)plVar3[3] == 0) {
		//                 uVar7 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               plVar3[4] = lVar10;
		//               plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//               lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//               if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar10);
		//               }
		//               if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//               plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//               if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//               uVar11 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar11,0,0);
		//               goto DAT_00744630;
		//             }
		//             if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             lVar1 = FUN_007ca298(plVar3,0);
		//             lVar9 = *unaff_x23;
		//             if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar9);
		//             }
		//             uVar2 = FUN_008f1d38(lVar1,0,0);
		//             if ((uVar2 & 1) != 0) break;
		//             uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             FUN_004e25e0(plVar3,0);
		//             uVar7 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//             FUN_004e25e0(uVar11,0);
		//             FUN_004e26cc(uVar11,uVar7);
		//             FUN_004e2a50(uVar11,0,uVar7);
		//             unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar11,0);
		//             lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//             func_0x009de5b8(lVar10,unaff_x19,0);
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_01430df8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           plVar4 = (long *)FUN_008f1c98(uVar11,0);
		//           plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           if ((plVar3 != (long *)0x0) &&
		//              (lVar9 = FUN_0052cb94(plVar3,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//             uVar11 = FUN_0051fe50();
		//             FUN_0051e99c(uVar11,0,0);
		//           }
		//           if ((int)plVar6[3] == 0) {
		//             uVar11 = FUN_0051f84c();
		//             FUN_0051e99c(uVar11,0,0);
		//           }
		//           plVar6[4] = (long)plVar3;
		//           if ((lVar1 != 0) &&
		//              (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//             uVar11 = FUN_0051fe50();
		//             FUN_0051e99c(uVar11,0,0);
		//           }
		//           if (*(uint *)(plVar6 + 3) < 2) {
		//             uVar11 = FUN_0051f84c();
		//             FUN_0051e99c(uVar11,0,0);
		//           }
		//           plVar6[5] = lVar1;
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//           plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           lVar9 = *unaff_x24;
		//           if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar9);
		//           }
		//           lVar10 = FUN_007ca688(lVar1,lVar10,0);
		//           if (plVar3 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar10 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//             uVar7 = FUN_0051fe50();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           if ((int)plVar3[3] == 0) {
		//             uVar7 = FUN_0051f84c();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           plVar3[4] = lVar10;
		//           plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//           lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//           if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar10);
		//           }
		//           if (plVar4 != (long *)0x0) {
		//             plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//             if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//             uVar11 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar11,0,0);
		// DAT_00744630:
		//             func_0x005fd748(&stack0x00000008);
		//           }
		// code_r0x00744638:
		//           plVar3 = (long *)0x0;
		//           goto code_r0x0074346c;
		//         }
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         plVar3 = (long *)FUN_0052c8f8(lVar10);
		//         puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//       }
		//       else {
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         plVar3 = (long *)FUN_0052c8f8(lVar10);
		//         puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//       }
		//     }
		//     else {
		//       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar10);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar10);
		//       puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//     }
		//   }
		//   else {
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     plVar3 = (long *)FUN_0052c8f8(lVar10);
		//     puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//   }
		//   (*(code *)*puVar8)();
		// code_r0x0074346c:
		//   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar10);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar10);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar10);
		//     uVar11 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar11,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x743BD4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Goal$$.ctor @ 0x743BD4
		// // void Goal___ctor (Goal_o* __this, const MethodInfo* method);
		//
		// long FUN_00743bd4(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54(param_1,param_2,0);
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) == 0) {
		//                           while( true ) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                               FUN_007cdd90(plVar4,0);
		//                               goto code_r0x0074346c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                               FUN_007c276c(plVar4,0);
		//                               goto code_r0x0074346c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                               FUN_007cae90(plVar4,0);
		//                               goto code_r0x0074346c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                               FUN_0078a310(plVar4,0);
		//                               goto code_r0x0074346c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                               func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                               goto code_r0x0074346c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             lVar8 = *unaff_x24;
		//                             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             uVar3 = FUN_007ca538();
		//                             if ((uVar3 & 1) != 0) {
		//                               if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               lVar8 = FUN_007ca264();
		//                               lVar1 = *unaff_x23;
		//                               uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                               if (lVar8 == 0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if (*(int *)(lVar8 + 0x18) == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               lVar1 = *(long *)(lVar8 + 0x20);
		//                               if (plVar5 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if ((lVar1 != 0) &&
		//                                  (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)),
		//                                  lVar6 == 0)) {
		//                                 uVar2 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               if ((int)plVar5[3] == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               plVar5[4] = lVar1;
		//                               if (*(uint *)(lVar8 + 0x18) < 2) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               lVar8 = *(long *)(lVar8 + 0x28);
		//                               if ((lVar8 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar2 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               if (*(uint *)(plVar5 + 3) < 2) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               plVar5[5] = lVar8;
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                 (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c();
		//                               }
		//                               if ((unaff_x20 != 0) &&
		//                                  (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                  lVar8 == 0)) {
		//                                 uVar7 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               if ((int)plVar4[3] == 0) {
		//                                 uVar7 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               plVar4[4] = unaff_x20;
		//                               plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                 FUN_004eafa0(lVar8);
		//                               }
		//                               if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                               FUN_0051e99c(uVar2,0,0);
		//                               goto DAT_00744630;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             lVar8 = *unaff_x24;
		//                             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             uVar3 = FUN_007ca538();
		//                             lVar8 = *unaff_x24;
		//                             if ((uVar3 & 1) != 0) {
		//                               if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                  (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar8);
		//                               }
		//                               lVar8 = FUN_007ca264();
		//                               lVar1 = *unaff_x23;
		//                               uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                               if (lVar8 == 0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if (*(int *)(lVar8 + 0x18) == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               lVar8 = *(long *)(lVar8 + 0x20);
		//                               if (plVar5 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if ((lVar8 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar2 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               if ((int)plVar5[3] == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               plVar5[4] = lVar8;
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                 (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c();
		//                               }
		//                               if ((unaff_x20 != 0) &&
		//                                  (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                  lVar8 == 0)) {
		//                                 uVar7 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               if ((int)plVar4[3] == 0) {
		//                                 uVar7 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               plVar4[4] = unaff_x20;
		//                               plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                 FUN_004eafa0(lVar8);
		//                               }
		//                               if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                               FUN_0051e99c(uVar2,0,0);
		//                               goto DAT_00744630;
		//                             }
		//                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             lVar8 = FUN_007ca298();
		//                             lVar1 = *unaff_x23;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             uVar3 = FUN_008f1d38(lVar8,0,0);
		//                             if ((uVar3 & 1) != 0) break;
		//                             uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             FUN_004e25e0();
		//                             uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                             FUN_004e25e0(uVar2,0);
		//                             FUN_004e26cc(uVar2,uVar7);
		//                             FUN_004e2a50(uVar2,0,uVar7);
		//                             unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                             unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                             func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                             FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014442a0);
		//                             FUN_00557724();
		//                           }
		//                           uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                           if (plVar5 == (long *)0x0) {
		//                             FUN_0051ea2c();
		//                           }
		//                           if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if ((int)plVar5[3] == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar5[4] = (long)unaff_x21;
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if (*(uint *)(plVar5 + 3) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar5[5] = lVar8;
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                             (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           lVar1 = *unaff_x24;
		//                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar1);
		//                           }
		//                           lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar7 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           if ((int)plVar4[3] == 0) {
		//                             uVar7 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           plVar4[4] = lVar8;
		//                           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                             FUN_004eafa0(lVar8);
		//                           }
		//                           if (plVar5 != (long *)0x0) {
		//                             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                             if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                             uVar2 = FUN_0051f818(in_stack_00000008);
		//                             FUN_0051e99c(uVar2,0,0);
		// DAT_00744630:
		//                             func_0x005fd748(&stack0x00000008);
		//                           }
		// code_r0x00744638:
		//                           plVar4 = (long *)0x0;
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                           FUN_007c364c(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                         FUN_0078a5f8(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                       FUN_0078a464(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                     FUN_007ca044(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                   FUN_0078a850(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                 FUN_007896d0(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//               FUN_007cdb58(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//             FUN_007c3260(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//           FUN_007cd930(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//         FUN_007c2ecc(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//       FUN_007cd708(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//     FUN_007c2b10(plVar4,0);
		//   }
		// code_r0x0074346c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}
}
