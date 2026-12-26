// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4014 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass40_1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass40_1
{
	// Fields
	public IUserProfile[] users; // 0x10
	public int count; // 0x18
	public object countLock; // 0x20
	public int resultCount; // 0x28
	public AndroidClient.<>c__DisplayClass40_0 CS$<>8__locals1; // 0x30
	public Action<AndroidJavaObject> <>9__0; // 0x38

	// Methods

	// RVA: 0x746334
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass40_1$$.ctor @ 0x746334
		// // public void .ctor() { }
		//
		// long FUN_00746334(undefined8 *param_1,long param_2)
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
		//   uVar8 = *param_1;
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar8,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar8 = *(undefined8 *)PTR_DAT_01451ff0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_014578e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar8 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar8,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar8,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar8,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar8,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar8,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar8,0);
		//                   uVar2 = FUN_00908a54();
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar8,0);
		//                     lVar7 = *unaff_x24;
		//                     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar7);
		//                     }
		//                     uVar2 = FUN_007ca538();
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar8,0);
		//                       lVar7 = *unaff_x24;
		//                       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar7 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar7);
		//                       }
		//                       uVar2 = FUN_007ca538();
		//                       lVar7 = *unaff_x24;
		//                       if ((uVar2 & 1) == 0) {
		//                         if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar7 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar7);
		//                         }
		//                         lVar7 = FUN_007ca298();
		//                         lVar1 = *unaff_x23;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         uVar2 = FUN_008f1d38(lVar7,0,0);
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           FUN_004e25e0();
		//                           uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//                           FUN_004e25e0(uVar8,0);
		//                           FUN_004e26cc(uVar8,uVar6);
		//                           FUN_004e2a50(uVar8,0,uVar6);
		//                           uVar8 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//                           uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//                           FUN_009de5b8(uVar6,uVar8,0);
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_0143af50);
		//                         }
		//                         uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if ((int)plVar3[3] == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         plVar3[4] = (long)unaff_x21;
		//                         if ((lVar7 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if (*(uint *)(plVar3 + 3) < 2) {
		//                           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         plVar3[5] = lVar7;
		//                         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                           (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         lVar1 = *unaff_x24;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         lVar7 = FUN_007ca688(lVar7);
		//                         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar7 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         plVar4[4] = lVar7;
		//                         plVar4 = (long *)FUN_007ca114(uVar8,plVar4,0);
		//                         lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar7);
		//                         }
		//                         if (plVar4 != (long *)0x0) {
		//                           plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                           if (plVar3 == (long *)0x0) {
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 007470c0 to 007470c3 has its CatchHandler @ 00747240 */
		//                             uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 007470c4 to 007470cf has its CatchHandler @ 0074723c */
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar8,0,0);
		//                           }
		//                           goto LAB_0074545c;
		//                         }
		//                       }
		//                       else {
		//                         if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar7 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar7);
		//                         }
		//                         lVar7 = FUN_007ca264();
		//                         lVar1 = *unaff_x23;
		//                         uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if (*(int *)(lVar7 + 0x18) == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         lVar7 = *(long *)(lVar7 + 0x20);
		//                         if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar7 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if ((int)plVar3[3] == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         plVar3[4] = lVar7;
		//                         if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                           (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                         lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                           uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if (*(int *)(lVar7 + 0x18) == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         *(long *)(lVar7 + 0x20) = unaff_x20;
		//                         plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//                         lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar7);
		//                         }
		//                         if (plVar4 != (long *)0x0) {
		//                           plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                           if (plVar3 == (long *)0x0) {
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 00746e54 to 00746e57 has its CatchHandler @ 00747258 */
		//                             uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746e58 to 00746e63 has its CatchHandler @ 00747254 */
		//                     /* WARNING: Subroutine does not return */
		//                             FUN_0051e99c(uVar8,0,0);
		//                           }
		//                           goto LAB_0074545c;
		//                         }
		//                       }
		//                     }
		//                     else {
		//                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       lVar7 = FUN_007ca264();
		//                       lVar1 = *unaff_x23;
		//                       uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       plVar4 = (long *)FUN_008f1c98(uVar8,0);
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar7 + 0x18) == 0) {
		//                         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar7 + 0x20);
		//                       if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar1 != 0) &&
		//                          (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)), lVar5 == 0))
		//                       {
		//                         uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       plVar3[4] = lVar1;
		//                       if (*(uint *)(lVar7 + 0x18) < 2) {
		//                         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       lVar7 = *(long *)(lVar7 + 0x28);
		//                       if ((lVar7 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       if (*(uint *)(plVar3 + 3) < 2) {
		//                         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       plVar3[5] = lVar7;
		//                       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar8 = (**(code **)(*plVar4 + 0x738))
		//                                         (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                       lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((unaff_x20 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                         uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       if (*(int *)(lVar7 + 0x18) == 0) {
		//                         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       *(long *)(lVar7 + 0x20) = unaff_x20;
		//                       plVar4 = (long *)FUN_007ca114(uVar8,lVar7,0);
		//                       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar7);
		//                       }
		//                       if (plVar4 != (long *)0x0) {
		//                         plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                         if (plVar3 == (long *)0x0) {
		//                           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//                     /* try { // try from 00746bf8 to 00746bfb has its CatchHandler @ 00747270 */
		//                           uVar8 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00746bfc to 00746c07 has its CatchHandler @ 0074726c */
		//                     /* WARNING: Subroutine does not return */
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         goto LAB_0074545c;
		//                       }
		//                     }
		//                     plVar3 = (long *)0x0;
		//                   }
		//                   else {
		//                     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01455258);
		//                     FUN_00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014344c8);
		//                   FUN_0078a310(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01449690);
		//                 FUN_007cae90(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01434f00);
		//               FUN_007c276c(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014233a8);
		//             FUN_007cdd90(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144d128);
		//           FUN_007c364c(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144a238);
		//         FUN_0078a5f8(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143e180);
		//       FUN_0078a464(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143ec20);
		//     FUN_007ca044(plVar3,0);
		//   }
		// LAB_0074545c:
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

	// RVA: 0x74E280
	internal void <LoadUsers>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass40_1$$<LoadUsers>b__0 @ 0x74E280
		// // internal void <LoadUsers>b__0(AndroidJavaObject annotatedData) { }
		//
		// undefined4 FUN_0074e280(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0x151) = 1;
		//   puVar1 = PTR_DAT_0142a728;
		//   lVar2 = *(long *)PTR_DAT_0142a728;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar2 + 0xb8) + 0xc);
		// }
	}
}
