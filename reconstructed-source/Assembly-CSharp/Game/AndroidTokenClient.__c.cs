// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4098 | Namespace: (global) | Type: AndroidTokenClient.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class AndroidTokenClient.<>c
{
	// Fields
	public static readonly AndroidTokenClient.<>c <>9; // 0x0
	public static Action <>9__20_0; // 0x8

	// Methods

	// RVA: 0xA17128
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c$$.cctor @ 0xA17128
		// // private static void .cctor() { }
		//
		// void FUN_00a17128(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   code *pcVar6;
		//   long lVar7;
		//   long lVar8;
		//   int *piVar9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   code *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 *unaff_x28;
		//   undefined8 *puStack0000000000000000;
		//   long in_stack_00000010;
		//
		// code_r0x00a17128:
		//   puStack0000000000000000 = unaff_x28;
		//   (*unaff_x26)(unaff_x27);
		// LAB_00a1714c:
		//   do {
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x21 == unaff_x20) {
		//       return;
		//     }
		//     lVar7 = *(long *)(unaff_x19 + unaff_x21 * 8 + 0x20);
		//     unaff_x27 = *(long **)(lVar7 + 0x20);
		//     unaff_x28 = *(undefined8 **)(lVar7 + 0x28);
		//     unaff_x26 = *(code **)(lVar7 + 0x10);
		//     if (*(short *)(unaff_x28 + 9) == -1) {
		//       FUN_005011d8(unaff_x28);
		//     }
		//     uVar4 = FUN_00536414(unaff_x28);
		//     if ((uVar4 & 1) == 0) {
		//       if (*(char *)((long)unaff_x28 + 0x4a) != '\a') goto code_r0x00a17128;
		//     }
		//     else {
		//       if ((*(short *)(unaff_x28 + 9) == -1) ||
		//          (((unaff_x27 != (long *)0x0 && ((*(byte *)(*unaff_x27 + 0x109) & 1) != 0)) ||
		//           (*(long *)(in_stack_00000010 + 0x18) == 0)))) goto code_r0x00a17128;
		//       if (unaff_x27 != (long *)0x0) {
		//         if ((*(byte *)(*unaff_x27 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(unaff_x28);
		//           FUN_0053647c(unaff_x28);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x28 + 9);
		//             if ((uVar5 & 1) == 0) {
		//               lVar7 = *unaff_x27 + (ulong)uVar1 * 0x10;
		//               puStack0000000000000000 = *(undefined8 **)(lVar7 + 0x130);
		//               (**(code **)(lVar7 + 0x128))(unaff_x27);
		//               goto LAB_00a1714c;
		//             }
		//             lVar7 = FUN_0053647c(unaff_x28);
		//             lVar8 = *unaff_x27;
		//             if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == lVar7) {
		//                   puVar2 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto LAB_00a16ffc;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             puVar2 = (undefined8 *)FUN_004ebb78(unaff_x27,lVar7,(ulong)uVar1);
		// LAB_00a16ffc:
		//             pcVar6 = (code *)*puVar2;
		//             puStack0000000000000000 = (undefined8 *)puVar2[1];
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar3 = *(undefined8 *)(*unaff_x27 + (ulong)*(ushort *)(unaff_x28 + 9) * 0x10 + 0x130)
		//               ;
		//             }
		//             else {
		//               lVar7 = *unaff_x27;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == unaff_x28[3]) {
		//                     lVar7 = lVar7 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x28 + 9)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00a16fd4;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78(unaff_x27);
		// LAB_00a16fd4:
		//               uVar3 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puStack0000000000000000 = (undefined8 *)FUN_00501104(uVar3,unaff_x28);
		//             pcVar6 = (code *)*puStack0000000000000000;
		//           }
		//           (*pcVar6)(unaff_x27);
		//         }
		//         goto LAB_00a1714c;
		//       }
		//     }
		//     (*unaff_x26)();
		//   } while( true );
		// }
	}

	// RVA: 0xA1718C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c$$.ctor @ 0xA1718C
		// // public void .ctor() { }
		//
		// void FUN_00a1718c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined4 unaff_w23;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00a171c0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(param_1,param_2,unaff_w23);
		//   return;
		// }
	}

	// RVA: 0xA17194
	internal void <Signout>b__20_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c$$<Signout>b__20_0 @ 0xA17194
		// // internal void <Signout>b__20_0() { }
		//
		// void FUN_00a17194(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00a171c0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
