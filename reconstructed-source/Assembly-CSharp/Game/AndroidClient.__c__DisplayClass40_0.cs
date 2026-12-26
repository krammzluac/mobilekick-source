// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4013 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass40_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass40_0
{
	// Fields
	public string[] userIds; // 0x10
	public Action<IUserProfile[]> callback; // 0x18

	// Methods

	// RVA: 0x7461D0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass40_0$$.ctor @ 0x7461D0
		// // public void .ctor() { }
		//
		// long FUN_007461d0(undefined8 param_1,undefined8 param_2)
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
		//     uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         lVar8 = *unaff_x24;
		//                         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         uVar3 = FUN_007ca538();
		//                         if ((uVar3 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           lVar8 = *unaff_x24;
		//                           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar8 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar8);
		//                           }
		//                           uVar3 = FUN_007ca538();
		//                           lVar8 = *unaff_x24;
		//                           if ((uVar3 & 1) == 0) {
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
		//                             if ((uVar3 & 1) == 0) {
		//                               uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               FUN_004e25e0();
		//                               uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                               FUN_004e25e0(uVar2,0);
		//                               FUN_004e26cc(uVar2,uVar7);
		//                               FUN_004e2a50(uVar2,0,uVar7);
		//                               uVar2 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                               uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                               FUN_009de5b8(uVar7,uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_0143af50);
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0))
		//                             {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar4[4] = (long)unaff_x21;
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if (*(uint *)(plVar4 + 3) < 2) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar4[5] = lVar8;
		//                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                               (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                             plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             lVar1 = *unaff_x24;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             lVar8 = FUN_007ca688(lVar8);
		//                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar5[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar5[4] = lVar8;
		//                             plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar8);
		//                             }
		//                             if (plVar5 != (long *)0x0) {
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8)
		//                                 ;
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               goto LAB_0074545c;
		//                             }
		//                           }
		//                           else {
		//                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             lVar8 = FUN_007ca264();
		//                             lVar1 = *unaff_x23;
		//                             uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if (*(int *)(lVar8 + 0x18) == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             lVar8 = *(long *)(lVar8 + 0x20);
		//                             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar8 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             plVar4[4] = lVar8;
		//                             if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                               (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                             lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if (*(int *)(lVar8 + 0x18) == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             *(long *)(lVar8 + 0x20) = unaff_x20;
		//                             plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar8);
		//                             }
		//                             if (plVar5 != (long *)0x0) {
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8)
		//                                 ;
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//                                 uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               goto LAB_0074545c;
		//                             }
		//                           }
		//                         }
		//                         else {
		//                           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           lVar8 = FUN_007ca264();
		//                           lVar1 = *unaff_x23;
		//                           uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar1);
		//                           }
		//                           plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar1 = *(long *)(lVar8 + 0x20);
		//                           if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if ((lVar1 != 0) &&
		//                              (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)),
		//                              lVar6 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if ((int)plVar4[3] == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar4[4] = lVar1;
		//                           if (*(uint *)(lVar8 + 0x18) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar8 = *(long *)(lVar8 + 0x28);
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if (*(uint *)(plVar4 + 3) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar4[5] = lVar8;
		//                           if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c(0);
		//                           }
		//                           uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                             (plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//                           lVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051ea2c();
		//                           }
		//                           if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           *(long *)(lVar8 + 0x20) = unaff_x20;
		//                           plVar5 = (long *)FUN_007ca114(uVar2,lVar8,0);
		//                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                             FUN_004eafa0(lVar8);
		//                           }
		//                           if (plVar5 != (long *)0x0) {
		//                             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
		//                     /* WARNING: Subroutine does not return */
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             goto LAB_0074545c;
		//                           }
		//                         }
		//                         plVar4 = (long *)0x0;
		//                       }
		//                       else {
		//                         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//                         FUN_00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//                       FUN_0078a310(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//                     FUN_007cae90(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//                   FUN_007c276c(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//                 FUN_007cdd90(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//               FUN_007c364c(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//             FUN_0078a5f8(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//           FUN_0078a464(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//         FUN_007ca044(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425768);
		//       FUN_0078a850(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e8c0);
		//     FUN_007896d0(plVar4,0);
		//   }
		// LAB_0074545c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}
}
