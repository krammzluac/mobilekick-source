// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3823 | Namespace: (global) | Type: User.<>c__DisplayClass4_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class User.<>c__DisplayClass4_0
{
	// Fields
	public int player_id; // 0x10

	// Methods

	// RVA: 0xA094F8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] User.<>c__DisplayClass4_0$$.ctor @ 0xA094F8
		// // public void .ctor() { }
		//
		// void FUN_00a094f8(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   code *pcVar9;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00a094f8:
		//   param_1 = param_1 + 0x128;
		// LAB_00a094fc:
		//   uVar2 = *(undefined8 *)(param_1 + 8);
		//   do {
		//     puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//     (*(code *)*puVar3)(unaff_x22);
		// LAB_00a096e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar6 + 0x20);
		//       unaff_x21 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x21 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x21);
		//       }
		//       uVar4 = FUN_00536414(unaff_x21);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		// LAB_00a096d4:
		//         (*pcVar9)();
		//       }
		//       else {
		// LAB_00a09628:
		//         (*pcVar9)(unaff_x22);
		//       }
		//     }
		//     if (*(char *)(unaff_x21 + 0x4a) != '\x01') {
		//       if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//          (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00a096d4;
		//       if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//         uVar4 = FUN_00536400(unaff_x21);
		//         FUN_0053647c(unaff_x21);
		//         uVar5 = FUN_004e9ad8();
		//         if ((uVar4 & 1) == 0) {
		//           uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//           if ((uVar5 & 1) == 0) {
		//             (**(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128))();
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(unaff_x21);
		//             lVar7 = *unaff_x19;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == lVar6) {
		//                   puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto LAB_00a094dc;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_00a094dc:
		//             (*(code *)*puVar3)();
		//           }
		//         }
		//         else {
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(undefined8 *)
		//                      (*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar6 = *unaff_x19;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                   lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                           0x128;
		//                   goto LAB_00a094a8;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             lVar6 = FUN_004ebb78();
		// LAB_00a094a8:
		//             uVar2 = *(undefined8 *)(lVar6 + 8);
		//           }
		//           puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//           (*(code *)*puVar3)();
		//         }
		//       }
		//       goto LAB_00a096e0;
		//     }
		//     if (((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//         ((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(unaff_x20 + 0x18) == 0)) goto LAB_00a09628;
		//     if (unaff_x22 == (long *)0x0) goto LAB_00a096d4;
		//     if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto LAB_00a096e0;
		//     uVar4 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//       if ((uVar5 & 1) == 0) {
		//         (**(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x22);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(unaff_x21);
		//         lVar7 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00a09534;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar6,(ulong)uVar1);
		// LAB_00a09534:
		//         (*(code *)*puVar3)(unaff_x22);
		//       }
		//       goto LAB_00a096e0;
		//     }
		//     if ((uVar5 & 1) != 0) break;
		//     uVar2 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//   } while( true );
		//   param_1 = *unaff_x22;
		//   if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar8 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//         param_1 = param_1 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10;
		//         goto code_r0x00a094f8;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar4 < *(ushort *)(param_1 + 0x11e));
		//   }
		//   param_1 = FUN_004ebb78(unaff_x22);
		//   goto LAB_00a094fc;
		// }
	}

	// RVA: 0xA09C7C
	internal bool <GetPlayer>b__0(Player x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] User.<>c__DisplayClass4_0$$<GetPlayer>b__0 @ 0xA09C7C
		// // internal bool <GetPlayer>b__0(Player x) { }
		//
		// void FUN_00a09c7c(undefined8 param_1,undefined4 param_2,undefined4 param_3,byte *param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   byte bVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   undefined4 auStack_20 [4];
		//   undefined1 auStack_10 [4];
		//   undefined1 auStack_c [4];
		//   undefined1 auStack_8 [4];
		//   undefined1 auStack_4 [4];
		//
		//   if ((DAT_014f0eb2 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144b820);
		//     DAT_014f0eb2 = 1;
		//   }
		//   auStack_20[0] = 0;
		//   bVar3 = FUN_00a09fb8(param_1,auStack_20,param_2,param_3);
		//   *param_4 = bVar3 & 1;
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,7);
		//   puVar1 = PTR_DAT_01421778;
		//   auStack_4[0] = (undefined1)auStack_20[0];
		//   lVar5 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01421778,auStack_4);
		//   if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if ((int)plVar4[3] == 0) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[4] = lVar5;
		//   puVar2 = PTR_DAT_0145f960;
		//   if ((*(long *)PTR_DAT_0145f960 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0145f960,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 2) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[5] = *(long *)puVar2;
		//   auStack_8[0] = *(undefined1 *)((ulong)auStack_20 | 1);
		//   lVar5 = FUN_0052c85c(*(undefined8 *)puVar1,auStack_8);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 3) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[6] = lVar5;
		//   if ((*(long *)puVar2 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 4) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[7] = *(long *)puVar2;
		//   auStack_c[0] = *(undefined1 *)((ulong)auStack_20 | 2);
		//   lVar5 = FUN_0052c85c(*(undefined8 *)puVar1,auStack_c);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 5) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[8] = lVar5;
		//   if ((*(long *)puVar2 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 6) {
		//     uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[9] = *(long *)puVar2;
		//   auStack_10[0] = *(undefined1 *)((ulong)auStack_20 | 3);
		//   lVar5 = FUN_0052c85c(*(undefined8 *)puVar1,auStack_10);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (6 < *(uint *)(plVar4 + 3)) {
		//     plVar4[10] = lVar5;
		//     FUN_00bdc478(plVar4,0);
		//     return;
		//   }
		//   uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar6,0,0);
		// }
	}
}
