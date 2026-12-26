// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3962 | Namespace: (global) | Type: Menu_YeniOrg.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Menu_YeniOrg.<>c
{
	// Fields
	public static readonly Menu_YeniOrg.<>c <>9; // 0x0
	public static Comparison<DataTeam> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x9F4CA8
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_YeniOrg.<>c$$.cctor @ 0x9F4CA8
		// // private static void .cctor() { }
		//
		// void FUN_009f4ca8(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   code *UNRECOVERED_JUMPTABLE;
		//   ulong uVar3;
		//   int *piVar4;
		//   undefined8 unaff_x20;
		//   undefined8 unaff_x25;
		//   long unaff_x27;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		//   lVar2 = *unaff_x28;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar4 + -2) == *(long *)(unaff_x27 + 0x18)) {
		//         lVar2 = lVar2 + (ulong)(*piVar4 + (uint)*(ushort *)(unaff_x27 + 0x48)) * 0x10 + 0x128;
		//         goto LAB_009f5048;
		//       }
		//       uVar3 = uVar3 + 1;
		//       piVar4 = piVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   lVar2 = FUN_004ebb78();
		// LAB_009f5048:
		//   puVar1 = (undefined8 *)FUN_00501104(*(undefined8 *)(lVar2 + 8));
		//   UNRECOVERED_JUMPTABLE = (code *)*puVar1;
		//   *(undefined8 **)(unaff_x29 + 0x20) = puVar1;
		//   *(undefined8 *)(unaff_x29 + 0x10) = unaff_x25;
		//   *(undefined8 *)(unaff_x29 + 0x18) = unaff_x20;
		//                     /* WARNING: Could not recover jumptable at 0x009f4fb0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F4D0C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_YeniOrg.<>c$$.ctor @ 0x9F4D0C
		// // public void .ctor() { }
		//
		// void FUN_009f4d0c(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar6;
		//   int *piVar7;
		//   ulong unaff_x19;
		//   code *pcVar8;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x28;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d0c:
		//   if (in_x10 != 0) {
		//     uVar6 = 0;
		//     piVar7 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == param_1) {
		//         puVar2 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar7 + (int)unaff_x19) * 0x10 + 0x128);
		//         goto LAB_009f4dcc;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < in_x10);
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(unaff_x28,param_1,unaff_x19 & 0xffffffff);
		// LAB_009f4dcc:
		//   pcVar8 = (code *)*puVar2;
		//   do {
		//     (*pcVar8)(unaff_x28);
		//     while( true ) {
		//       do {
		//         while( true ) {
		//           unaff_x23 = unaff_x23 + 1;
		//           if (unaff_x23 == unaff_x22) {
		//             return;
		//           }
		//           lVar5 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//           unaff_x28 = *(long **)(lVar5 + 0x20);
		//           lVar1 = *(long *)(lVar5 + 0x28);
		//           pcVar8 = *(code **)(lVar5 + 0x10);
		//           if (*(short *)(lVar1 + 0x48) == -1) {
		//             FUN_005011d8(lVar1);
		//           }
		//           uVar6 = FUN_00536414(lVar1);
		//           if (((((uVar6 & 1) != 0) && (*(short *)(lVar1 + 0x48) != -1)) &&
		//               ((unaff_x28 == (long *)0x0 || ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0)))) &&
		//              ((*(long *)(in_stack_00000020 + 0x18) != 0 && (unaff_x28 != (long *)0x0)))) break;
		//           (*pcVar8)();
		//         }
		//       } while ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0);
		//       uVar6 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar4 = FUN_004e9ad8();
		//       if ((uVar6 & 1) != 0) break;
		//       unaff_x19 = (ulong)*(ushort *)(lVar1 + 0x48);
		//       if ((uVar4 & 1) != 0) {
		//         param_1 = FUN_0053647c(lVar1);
		//         in_x9 = *unaff_x28;
		//         in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//         goto code_r0x009f4d0c;
		//       }
		//       (**(code **)(*unaff_x28 + unaff_x19 * 0x10 + 0x128))(unaff_x28);
		//     }
		//     if ((uVar4 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar5 = *unaff_x28;
		//       if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *(long *)(lVar1 + 0x18)) {
		//             lVar5 = lVar5 + (ulong)(*piVar7 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//             goto LAB_009f4da4;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//       }
		//       lVar5 = FUN_004ebb78(unaff_x28);
		// LAB_009f4da4:
		//       uVar3 = *(undefined8 *)(lVar5 + 8);
		//     }
		//     puVar2 = (undefined8 *)FUN_00501104(uVar3,lVar1);
		//     pcVar8 = (code *)*puVar2;
		//   } while( true );
		// }
	}

	// RVA: 0x9F4D14
	internal int <StartNewOrg>b__13_0(DataTeam x, DataTeam y) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_YeniOrg.<>c$$<StartNewOrg>b__13_0 @ 0x9F4D14
		// // internal int <StartNewOrg>b__13_0(DataTeam x, DataTeam y) { }
		//
		// void FUN_009f4d14(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar6;
		//   int *piVar7;
		//   long in_x12;
		//   ulong unaff_x19;
		//   code *pcVar8;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x28;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d14:
		//   uVar6 = 0;
		//   piVar7 = (int *)(in_x12 + 8);
		//   do {
		//     if (*(long *)(piVar7 + -2) == param_1) {
		//       puVar2 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar7 + (int)unaff_x19) * 0x10 + 0x128);
		//       goto LAB_009f4dcc;
		//     }
		//     uVar6 = uVar6 + 1;
		//     piVar7 = piVar7 + 4;
		//   } while (uVar6 < in_x10);
		// LAB_009f4d38:
		//   puVar2 = (undefined8 *)FUN_004ebb78(unaff_x28,param_1,unaff_x19 & 0xffffffff);
		// LAB_009f4dcc:
		//   pcVar8 = (code *)*puVar2;
		//   do {
		//     (*pcVar8)(unaff_x28);
		//     while( true ) {
		//       do {
		//         while( true ) {
		//           unaff_x23 = unaff_x23 + 1;
		//           if (unaff_x23 == unaff_x22) {
		//             return;
		//           }
		//           lVar5 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//           unaff_x28 = *(long **)(lVar5 + 0x20);
		//           lVar1 = *(long *)(lVar5 + 0x28);
		//           pcVar8 = *(code **)(lVar5 + 0x10);
		//           if (*(short *)(lVar1 + 0x48) == -1) {
		//             FUN_005011d8(lVar1);
		//           }
		//           uVar6 = FUN_00536414(lVar1);
		//           if (((((uVar6 & 1) != 0) && (*(short *)(lVar1 + 0x48) != -1)) &&
		//               ((unaff_x28 == (long *)0x0 || ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0)))) &&
		//              ((*(long *)(in_stack_00000020 + 0x18) != 0 && (unaff_x28 != (long *)0x0)))) break;
		//           (*pcVar8)();
		//         }
		//       } while ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0);
		//       uVar6 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar4 = FUN_004e9ad8();
		//       if ((uVar6 & 1) != 0) break;
		//       unaff_x19 = (ulong)*(ushort *)(lVar1 + 0x48);
		//       if ((uVar4 & 1) != 0) {
		//         param_1 = FUN_0053647c(lVar1);
		//         in_x9 = *unaff_x28;
		//         in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//         if (in_x10 == 0) goto LAB_009f4d38;
		//         in_x12 = *(long *)(in_x9 + 0xb0);
		//         goto code_r0x009f4d14;
		//       }
		//       (**(code **)(*unaff_x28 + unaff_x19 * 0x10 + 0x128))(unaff_x28);
		//     }
		//     if ((uVar4 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar5 = *unaff_x28;
		//       if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *(long *)(lVar1 + 0x18)) {
		//             lVar5 = lVar5 + (ulong)(*piVar7 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//             goto LAB_009f4da4;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//       }
		//       lVar5 = FUN_004ebb78(unaff_x28);
		// LAB_009f4da4:
		//       uVar3 = *(undefined8 *)(lVar5 + 8);
		//     }
		//     puVar2 = (undefined8 *)FUN_00501104(uVar3,lVar1);
		//     pcVar8 = (code *)*puVar2;
		//   } while( true );
		// }
	}
}
