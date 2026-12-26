// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3812 | Namespace: (global) | Type: Rival.<>c__DisplayClass4_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Rival.<>c__DisplayClass4_0
{
	// Fields
	public int player_id; // 0x10

	// Methods

	// RVA: 0x9FD3B0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Rival.<>c__DisplayClass4_0$$.ctor @ 0x9FD3B0
		// // public void .ctor() { }
		//
		// void FUN_009fd3b0(ulong param_1)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   ulong unaff_x23;
		//   long *plVar4;
		//   long *unaff_x24;
		//   long lVar5;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     if (param_1 <= unaff_x23) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     *(long *)(unaff_x28 + unaff_x23 * 8) = unaff_x25;
		//     lVar5 = unaff_x24[3];
		//     if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar5 != 0) && (lVar3 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x21 + 0x40)), lVar3 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x21 + 3) <= unaff_x23) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     *(long *)(unaff_x27 + unaff_x23 * 8) = lVar5;
		//     unaff_x23 = unaff_x23 + 1;
		//     if (unaff_x26 <= (long)unaff_x23) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014523f0;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       FUN_00a2d060(in_stack_00000000,*(undefined8 *)PTR_DAT_014243f8);
		//       FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//       FUN_00a2d060(in_stack_00000000,*(undefined8 *)PTR_DAT_0145ea10);
		//       FUN_00a30c88(in_stack_00000000,*(undefined8 *)PTR_DAT_0145f028,
		//                    *(undefined4 *)(unaff_x20 + 0x40),0);
		//       return;
		//     }
		//     plVar4 = *(long **)(unaff_x20 + 0x18);
		//     if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     unaff_x24 = (long *)(**(code **)(*plVar4 + 0x2d8))
		//                                   (plVar4,unaff_x23 & 0xffffffff,*(undefined8 *)(*plVar4 + 0x2e0));
		//     if (unaff_x24 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *unaff_x24;
		//     bVar1 = *(byte *)(*unaff_x19 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x19)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar5 + 0x40));
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x25 = unaff_x24[2];
		//     if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((unaff_x25 != 0) &&
		//        (lVar5 = FUN_0052cb94(unaff_x25,*(undefined8 *)(*unaff_x22 + 0x40)), lVar5 == 0)) break;
		//     param_1 = (ulong)*(uint *)(unaff_x22 + 3);
		//   }
		//   uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0x9FD680
	internal bool <GetPlayer>b__0(Player x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Rival.<>c__DisplayClass4_0$$<GetPlayer>b__0 @ 0x9FD680
		// // internal bool <GetPlayer>b__0(Player x) { }
		//
		// void FUN_009fd680(void)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   while( true ) {
		//     uVar2 = FUN_00a31e88();
		//     uVar1 = FUN_0066e110(uVar2,0);
		//     if (unaff_w27 < uVar1) {
		//       if (unaff_w22 < uVar1) {
		//         if (uVar1 == 0x8d4d225b) {
		//           uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_0145ea10,0);
		//           if ((uVar3 & 1) != 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0143ca98;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             plVar4 = (long *)FUN_00a2ccc4();
		//             if (plVar4 == (long *)0x0) {
		//               unaff_x23 = 0;
		//             }
		//             else {
		//               uVar2 = *(undefined8 *)PTR_DAT_0144ca88;
		//               unaff_x23 = FUN_0052cb94(plVar4,uVar2);
		//               if (unaff_x23 == 0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar2);
		//                     /* try { // try from 009fdbc4 to 009fdbc7 has its CatchHandler @ 009fdd3c */
		//                 uVar2 = FUN_0051f818(in_stack_00000028);
		//                     /* try { // try from 009fdbc8 to 009fdbd3 has its CatchHandler @ 009fdd30 */
		//                     /* WARNING: Subroutine does not return */
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//             }
		//           }
		//         }
		//         else if ((uVar1 == 0xe1e7b894) &&
		//                 (uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_01422550,0),
		//                 (uVar3 & 1) != 0)) {
		//           uStack0000000000000014 = FUN_00a315dc();
		//         }
		//       }
		//       else if (uVar1 == 0x602b32ed) {
		//         uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_014243f8,0);
		//         if ((uVar3 & 1) != 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_014523f0;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           plVar4 = (long *)FUN_00a2ccc4();
		//           if (plVar4 == (long *)0x0) {
		//             unaff_x24 = 0;
		//           }
		//           else {
		//             uVar2 = *(undefined8 *)PTR_DAT_014207d8;
		//             unaff_x24 = FUN_0052cb94(plVar4,uVar2);
		//             if (unaff_x24 == 0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar2);
		//                     /* try { // try from 009fda24 to 009fda27 has its CatchHandler @ 009fdd64 */
		//               uVar2 = FUN_0051f818(in_stack_00000028);
		//                     /* try { // try from 009fda28 to 009fda33 has its CatchHandler @ 009fdd38 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//           }
		//         }
		//       }
		//       else if ((uVar1 == unaff_w22) &&
		//               (uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_0143a090,0), (uVar3 & 1) != 0
		//               )) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014611b8;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         plVar4 = (long *)FUN_00a2ccc4();
		//         in_stack_00000018 = 0;
		//         if (plVar4 != (long *)0x0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01423360;
		//           in_stack_00000018 = FUN_0052cb94(plVar4,uVar2);
		//           if (in_stack_00000018 == 0) {
		//             FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar2);
		//                     /* try { // try from 009fd7c8 to 009fd7cb has its CatchHandler @ 009fdd94 */
		//             uVar2 = FUN_0051f818(in_stack_00000028);
		//                     /* try { // try from 009fd7cc to 009fd7d7 has its CatchHandler @ 009fdd7c */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//         }
		//       }
		//     }
		//     else if (unaff_w28 < uVar1) {
		//       if (uVar1 == 0x4939908b) {
		//         uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_014512a0,0);
		//         if ((uVar3 & 1) != 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01436088;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           plVar5 = (long *)FUN_00a2ccc4();
		//           plVar4 = plVar5;
		//           if (plVar5 != (long *)0x0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0143a3c0;
		//             plVar4 = (long *)FUN_0052cb94(plVar5,uVar2);
		//             if (plVar4 == (long *)0x0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar5 + 0x40),uVar2);
		//                     /* try { // try from 009fdaf0 to 009fdaf3 has its CatchHandler @ 009fdd50 */
		//               uVar2 = FUN_0051f818(in_stack_00000028);
		//                     /* try { // try from 009fdaf4 to 009fdaff has its CatchHandler @ 009fdd34 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//           }
		//           *(long **)(unaff_x19 + 0x20) = plVar4;
		//         }
		//       }
		//       else if ((uVar1 == unaff_w27) &&
		//               (uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_0145f028,0), (uVar3 & 1) != 0
		//               )) {
		//         uStack0000000000000008 = FUN_00a315dc();
		//         uStack0000000000000010 = 1;
		//       }
		//     }
		//     else if (uVar1 == 0x351df9d2) {
		//       uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_014389f0,0);
		//       if ((uVar3 & 1) != 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014343b0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         plVar4 = (long *)FUN_00a2ccc4();
		//         in_stack_00000020 = 0;
		//         if (plVar4 != (long *)0x0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0144bfe0;
		//           in_stack_00000020 = FUN_0052cb94(plVar4,uVar2);
		//           if (in_stack_00000020 == 0) {
		//             FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar2);
		//                     /* try { // try from 009fd954 to 009fd957 has its CatchHandler @ 009fdd80 */
		//             uVar2 = FUN_0051f818(in_stack_00000028);
		//                     /* try { // try from 009fd958 to 009fd963 has its CatchHandler @ 009fdd78 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//         }
		//       }
		//     }
		//     else if ((uVar1 == unaff_w28) &&
		//             (uVar3 = thunk_FUN_00bd73c0(uVar2,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar3 & 1) != 0))
		//     {
		//       uStack000000000000000c = FUN_00a31480();
		//     }
		//     if (unaff_x26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00a31b74();
		//     if ((uVar3 & 1) == 0) break;
		//     if (unaff_x26 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   if (*(long *)(unaff_x19 + 0x20) == 0) {
		//     if ((in_stack_00000020 == 0) || (in_stack_00000018 == 0)) goto LAB_009fdcf8;
		//     lVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450e80);
		//     FUN_006f7784(lVar6,0);
		//     *(long *)(lVar6 + 0x10) = in_stack_00000020;
		//     *(long *)(lVar6 + 0x18) = in_stack_00000018;
		//     *(long *)(unaff_x19 + 0x20) = lVar6;
		//   }
		//   if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//     FUN_009fcf04();
		//     if (0 < (int)uStack0000000000000014) {
		//       uVar3 = 0;
		//       do {
		//         if (*(uint *)(unaff_x24 + 0x18) <= uVar3) {
		//           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if (*(uint *)(unaff_x23 + 0x18) <= uVar3) {
		//           uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         FUN_009fddac();
		//         uVar3 = uVar3 + 1;
		//       } while (uStack0000000000000014 != uVar3);
		//     }
		//     *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//     if ((uStack0000000000000010 & 1) != 0) {
		//       *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//     }
		//     return;
		//   }
		// LAB_009fdcf8:
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143b2a8);
		//   FUN_00a2f8cc(uVar2,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01443f00);
		// }
	}
}
