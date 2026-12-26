// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3852 | Namespace: (global) | Type: Game2.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Game2.<>c
{
	// Fields
	public static readonly Game2.<>c <>9; // 0x0
	public static Predicate<Player> <>9__12_0; // 0x8
	public static Action<ShowResult> <>9__14_0; // 0x10

	// Methods

	// RVA: 0x73A068
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game2.<>c$$.cctor @ 0x73A068
		// // private static void .cctor() { }
		//
		// long FUN_0073a068(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 uVar8;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar8 = *(undefined8 *)PTR_DAT_01429d88;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar8,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar8 = *(undefined8 *)PTR_DAT_01437fb8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_0143ab30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar8 = *(undefined8 *)PTR_DAT_01461748;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar8,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar8 = *(undefined8 *)PTR_DAT_014416b0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar8,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar8 = *(undefined8 *)PTR_DAT_01451ff0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar8,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar8 = *(undefined8 *)PTR_DAT_014578e8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar8,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar8 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar8,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar8,0);
		//                   uVar2 = FUN_00908a54();
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar8,0);
		//                     uVar2 = FUN_00908a54();
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar8,0);
		//                       uVar2 = FUN_00908a54();
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar8,0);
		//                         uVar2 = FUN_00908a54();
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar8,0);
		//                           uVar2 = FUN_00908a54();
		//                           if ((uVar2 & 1) == 0) {
		//                             uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar8,0);
		//                             lVar7 = *unaff_x24;
		//                             if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar7 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar7);
		//                             }
		//                             uVar2 = FUN_007ca538();
		//                             if ((uVar2 & 1) == 0) {
		//                               uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar8,0);
		//                               lVar7 = *unaff_x24;
		//                               if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar7);
		//                               }
		//                               uVar2 = FUN_007ca538();
		//                               lVar7 = *unaff_x24;
		//                               if ((uVar2 & 1) == 0) {
		//                                 if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) &&
		//                                    (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar7);
		//                                 }
		//                                 lVar7 = FUN_007ca298();
		//                                 lVar1 = *unaff_x23;
		//                                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar1);
		//                                 }
		//                                 uVar2 = FUN_008f1d38(lVar7,0,0);
		//                                 if ((uVar2 & 1) == 0) {
		//                                   uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                   FUN_004e25e0();
		//                                   uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//                                   FUN_004e25e0(uVar8,0);
		//                                   FUN_004e26cc(uVar8,uVar6);
		//                                   FUN_004e2a50(uVar8,0,uVar6);
		//                                   uVar8 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//                                   uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                                   FUN_009de5b8(uVar6,uVar8,0);
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_0143d9a8);
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                                 plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                                 if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c();
		//                                 }
		//                                 if ((unaff_x21 != (long *)0x0) &&
		//                                    (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 if ((int)plVar3[3] == 0) {
		//                                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 plVar3[4] = (long)unaff_x21;
		//                                 if ((lVar7 != 0) &&
		//                                    (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)),
		//                                    lVar1 == 0)) {
		//                                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 if (*(uint *)(plVar3 + 3) < 2) {
		//                                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 plVar3[5] = lVar7;
		//                                 if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                                   (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                                 plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                 lVar1 = *unaff_x24;
		//                                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar1);
		//                                 }
		//                                 lVar7 = FUN_007ca688(lVar7);
		//                                 if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if ((lVar7 != 0) &&
		//                                    (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)),
		//                                    lVar1 == 0)) {
		//                                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 if ((int)plVar4[3] == 0) {
		//                                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 plVar4[4] = lVar7;
		//                                 plVar4 = (long *)FUN_007ca114(uVar8,plVar4,0);
		//                                 lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                 if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                                   FUN_004eafa0(lVar7);
		//                                 }
		//                                 if (plVar4 != (long *)0x0) {
		//                                   plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                                   if (plVar3 == (long *)0x0) {
		//                                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),
		//                                                  lVar7);
		//                     /* try { // try from 0073b120 to 0073b123 has its CatchHandler @ 0073b2a0 */
		//                                     uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0073b124 to 0073b12f has its CatchHandler @ 0073b29c */
		//                     /* WARNING: Subroutine does not return */
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   goto LAB_007394bc;
		//                                 }
		//                               }
		//                               else {
		//                                 if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) &&
		//                                    (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar7);
		//                                 }
		//                                 lVar7 = FUN_007ca264();
		//                                 lVar1 = *unaff_x23;
		//                                 uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//                                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar1);
		//                                 }
		//                                 plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                                 plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                                 if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if (*(int *)(lVar7 + 0x18) == 0) {
		//                                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 lVar7 = *(long *)(lVar7 + 0x20);
		//                                 if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if ((lVar7 != 0) &&
		//                                    (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)),
		//                                    lVar1 == 0)) {
		//                                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 if ((int)plVar3[3] == 0) {
		//                                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 plVar3[4] = lVar7;
		//                                 if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                                   (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                                 lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                 if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051ea2c();
		//                                 }
		//                                 if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                   uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 if (*(int *)(lVar7 + 0x18) == 0) {
		//                                   uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 *(long *)(lVar7 + 0x20) = unaff_x20;
		//                                 plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//                                 lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                 if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                                   FUN_004eafa0(lVar7);
		//                                 }
		//                                 if (plVar4 != (long *)0x0) {
		//                                   plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                                   if (plVar3 == (long *)0x0) {
		//                                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),
		//                                                  lVar7);
		//                     /* try { // try from 0073aeb4 to 0073aeb7 has its CatchHandler @ 0073b2b8 */
		//                                     uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0073aeb8 to 0073aec3 has its CatchHandler @ 0073b2b4 */
		//                     /* WARNING: Subroutine does not return */
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   goto LAB_007394bc;
		//                                 }
		//                               }
		//                             }
		//                             else {
		//                               if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               lVar7 = FUN_007ca264();
		//                               lVar1 = *unaff_x23;
		//                               uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                               plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                               if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if (*(int *)(lVar7 + 0x18) == 0) {
		//                                 uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               lVar1 = *(long *)(lVar7 + 0x20);
		//                               if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if ((lVar1 != 0) &&
		//                                  (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)),
		//                                  lVar5 == 0)) {
		//                                 uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               if ((int)plVar3[3] == 0) {
		//                                 uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               plVar3[4] = lVar1;
		//                               if (*(uint *)(lVar7 + 0x18) < 2) {
		//                                 uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               lVar7 = *(long *)(lVar7 + 0x28);
		//                               if ((lVar7 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               if (*(uint *)(plVar3 + 3) < 2) {
		//                                 uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               plVar3[5] = lVar7;
		//                               if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                                 (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                               lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051ea2c();
		//                               }
		//                               if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                                 uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               if (*(int *)(lVar7 + 0x18) == 0) {
		//                                 uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               *(long *)(lVar7 + 0x20) = unaff_x20;
		//                               plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//                               lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                               if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                                 FUN_004eafa0(lVar7);
		//                               }
		//                               if (plVar4 != (long *)0x0) {
		//                                 plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                                 if (plVar3 == (long *)0x0) {
		//                                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),
		//                                                lVar7);
		//                     /* try { // try from 0073ac58 to 0073ac5b has its CatchHandler @ 0073b2d0 */
		//                                   uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0073ac5c to 0073ac67 has its CatchHandler @ 0073b2cc */
		//                     /* WARNING: Subroutine does not return */
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                 }
		//                                 goto LAB_007394bc;
		//                               }
		//                             }
		//                             plVar3 = (long *)0x0;
		//                           }
		//                           else {
		//                             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//                             FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                           }
		//                         }
		//                         else {
		//                           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//                           FUN_0078a310(plVar3,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//                         FUN_007cae90(plVar3,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//                       FUN_007c276c(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//                     FUN_007cdd90(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//                   FUN_007c364c(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//                 FUN_0078a5f8(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//               FUN_0078a464(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//             FUN_007ca044(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01425768);
		//           FUN_0078a850(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e8c0);
		//         FUN_007896d0(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01429ff0);
		//       FUN_007cdb58(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01459058);
		//     FUN_007c3260(plVar3,0);
		//   }
		// LAB_007394bc:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar7);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x73A0CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game2.<>c$$.ctor @ 0x73A0CC
		// // public void .ctor() { }
		//
		// long FUN_0073a0cc(void)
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
		//   uVar6 = *(undefined8 *)PTR_DAT_01461748;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar6,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar6 = *(undefined8 *)PTR_DAT_014416b0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar6,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar6 = *(undefined8 *)PTR_DAT_0145f5c8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_0144c6e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0145bf40;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             plVar4 = (long *)FUN_008f1c98(uVar6,0);
		//             lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//             if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c();
		//             }
		//             if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//               uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if (*(int *)(lVar5 + 0x18) == 0) {
		//               uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             *(long *)(lVar5 + 0x20) = unaff_x21;
		//             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar6 = (**(code **)(*plVar4 + 0x738))(plVar4,lVar5,*(undefined8 *)(*plVar4 + 0x740));
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             lVar5 = *unaff_x24;
		//             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar5);
		//             }
		//             lVar5 = FUN_007ca688();
		//             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar5 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//               uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             plVar4[4] = lVar5;
		//             plVar4 = (long *)FUN_007ca114(uVar6,plVar4,0);
		//             lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar5);
		//             }
		//             if (plVar4 == (long *)0x0) {
		//               plVar3 = (long *)0x0;
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052cb94(plVar4,lVar5);
		//               if (plVar3 == (long *)0x0) {
		//                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//                     /* try { // try from 0073a670 to 0073a673 has its CatchHandler @ 0073b2e8 */
		//                 uVar6 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0073a674 to 0073a67f has its CatchHandler @ 0073b2e4 */
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar6,0,0);
		//               }
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450c00);
		//             FUN_007c24b0(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01445a70);
		//         FUN_007c34bc(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420f48);
		//       FUN_007c9ecc(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450ed0);
		//     FUN_0078a720(plVar3,0);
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

	// RVA: 0x73A0D4
	internal bool <Initialize>b__12_0(Player x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game2.<>c$$<Initialize>b__12_0 @ 0x73A0D4
		// // internal bool <Initialize>b__12_0(Player x) { }
		//
		// long FUN_0073a0d4(long param_1,long param_2)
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
		//   uVar6 = **(undefined8 **)(param_1 + 0x748);
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar6,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar6 = *(undefined8 *)PTR_DAT_014416b0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar6,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar6 = *(undefined8 *)PTR_DAT_0145f5c8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_0144c6e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0145bf40;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             plVar4 = (long *)FUN_008f1c98(uVar6,0);
		//             lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//             if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c();
		//             }
		//             if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//               uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if (*(int *)(lVar5 + 0x18) == 0) {
		//               uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             *(long *)(lVar5 + 0x20) = unaff_x21;
		//             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             uVar6 = (**(code **)(*plVar4 + 0x738))(plVar4,lVar5,*(undefined8 *)(*plVar4 + 0x740));
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             lVar5 = *unaff_x24;
		//             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar5);
		//             }
		//             lVar5 = FUN_007ca688();
		//             if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar5 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//               uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             plVar4[4] = lVar5;
		//             plVar4 = (long *)FUN_007ca114(uVar6,plVar4,0);
		//             lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar5);
		//             }
		//             if (plVar4 == (long *)0x0) {
		//               plVar3 = (long *)0x0;
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052cb94(plVar4,lVar5);
		//               if (plVar3 == (long *)0x0) {
		//                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//                     /* try { // try from 0073a670 to 0073a673 has its CatchHandler @ 0073b2e8 */
		//                 uVar6 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0073a674 to 0073a67f has its CatchHandler @ 0073b2e4 */
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar6,0,0);
		//               }
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450c00);
		//             FUN_007c24b0(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01445a70);
		//         FUN_007c34bc(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01420f48);
		//       FUN_007c9ecc(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450ed0);
		//     FUN_0078a720(plVar3,0);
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

	// RVA: 0x73A118
	internal void <NextLevel>b__14_0(ShowResult x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Game2.<>c$$<NextLevel>b__14_0 @ 0x73A118
		// // internal void <NextLevel>b__14_0(ShowResult x) { }
		//
		// long FUN_0073a118(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)thunk_FUN_0052cc84(*param_1);
		//   FUN_0078a720(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}
}
