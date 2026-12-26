// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3948 | Namespace: (global) | Type: Menu_Raundlar.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Menu_Raundlar.<>c
{
	// Fields
	public static readonly Menu_Raundlar.<>c <>9; // 0x0
	public static Predicate<DataTeam> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x54E4E0
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_Raundlar.<>c$$.cctor @ 0x54E4E0
		// // private static void .cctor() { }
		//
		// void FUN_0054e4e0(undefined8 *param_1)
		//
		// {
		//   ulong uVar1;
		//   ulong *puVar2;
		//   ulong in_x9;
		//   undefined8 unaff_x19;
		//
		//   *param_1 = unaff_x19;
		//   puVar2 = param_1 + 1;
		//   do {
		//     uVar1 = in_x9 & 0x3f;
		//     in_x9 = in_x9 - 1;
		//     *puVar2 = -1L << uVar1 | 1;
		//     puVar2 = puVar2 + 1;
		//   } while (in_x9 != 0x20);
		//   return;
		// }
	}

	// RVA: 0x54E544
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_Raundlar.<>c$$.ctor @ 0x54E544
		// // public void .ctor() { }
		//
		// ulong * FUN_0054e544(ulong *param_1,ulong *param_2,ulong *param_3,long param_4)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   ulong *puVar5;
		//   ulong uVar6;
		//   ulong *puVar7;
		//   ulong uVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   ulong *puStack0000000000000008;
		//
		//   lVar3 = DAT_014cb278;
		//   uVar2 = DAT_014cafa0;
		//   uVar1 = DAT_014629f0;
		//   uVar10 = *(ulong *)(DAT_014cb278 + param_4 * 0x10);
		//   puStack0000000000000008 = param_3;
		//   memset(&stack0x00000010,0,0x80);
		//   puVar5 = param_1;
		//   do {
		//     if (uVar10 == 0) {
		//       puVar5 = param_2;
		//       if (*(int *)(lVar3 + param_4 * 0x10 + 8) != 0) {
		//         puVar5 = param_2 + 2;
		//         if (puStack0000000000000008 <= puVar5) {
		//           DAT_014cb0d0 = 5;
		//           DAT_014cb0f0 = 1;
		//           if (DAT_014caa78 != 0) {
		//             FUN_00543d70("Mark stack overflow; current size = %lu entries\n",DAT_014cb0b0);
		//           }
		//           puVar5 = param_2 + -0x3fe;
		//         }
		//         *puVar5 = (ulong)(param_1 + 0x40);
		//         puVar5[1] = (param_4 * 0x40 + 0x40U | (long)DAT_014cb290) << 2 | 2;
		//       }
		//       return puVar5;
		//     }
		//     if ((((uVar10 & 1) != 0) && (uVar9 = *puVar5, uVar1 <= uVar9)) && (uVar9 <= uVar2)) {
		//       lVar3 = (uVar9 >> 0xc & 7) * 0x10;
		//       if (*(ulong *)(&stack0x00000010 + lVar3) == uVar9 >> 0xc) {
		//         lVar3 = *(long *)(&stack0x00000018 + lVar3);
		//       }
		//       else {
		//         lVar3 = FUN_00544e74(uVar9);
		//         if (lVar3 == 0) goto LAB_0054e7c0;
		//       }
		//       uVar4 = uVar9 >> 4 & 0xff;
		//       uVar6 = (ulong)*(ushort *)(*(long *)(lVar3 + 0x30) + uVar4 * 2);
		//       if ((uVar9 & 0xf) != 0 || uVar6 != 0) {
		//         if ((*(byte *)(lVar3 + 0x19) >> 5 & 1) == 0) {
		//           uVar8 = uVar9 & 0xf | uVar6 << 4;
		//           if ((&DAT_0150cd20)[uVar8] == '\0') {
		// LAB_0054e66c:
		//             if (DAT_01462780 == 0) {
		//               FUN_00543ea0(uVar9);
		//             }
		//             else {
		//               FUN_00543f54(uVar9);
		//             }
		//             goto LAB_0054e7c0;
		//           }
		//           uVar4 = uVar4 - uVar6;
		//           uVar9 = uVar9 - uVar8;
		//         }
		//         else {
		//           if ((uVar9 - *(ulong *)(lVar3 + 0x10) == (uVar9 & 0xfff)) &&
		//              ((&DAT_0150cd20)[uVar9 & 0xfff] == '\0')) goto LAB_0054e66c;
		//           uVar4 = 0;
		//           uVar9 = *(ulong *)(lVar3 + 0x10);
		//         }
		//       }
		//       puVar7 = (ulong *)(lVar3 + (uVar4 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//       uVar6 = *puVar7;
		//       uVar4 = 1L << (uVar4 & 0x3f);
		//       if ((uVar4 & uVar6) == 0) {
		//         *puVar7 = uVar4 | uVar6;
		//         uVar4 = *(ulong *)(lVar3 + 0x28);
		//         *(long *)(lVar3 + 0x38) = *(long *)(lVar3 + 0x38) + 1;
		//         if (uVar4 != 0) {
		//           puVar7 = param_2 + 2;
		//           if (puStack0000000000000008 <= puVar7) {
		//             DAT_014cb0d0 = 5;
		//             DAT_014cb0f0 = 1;
		//             if (DAT_014caa78 != 0) {
		//               FUN_00543d70("Mark stack overflow; current size = %lu entries\n",DAT_014cb0b0);
		//             }
		//             puVar7 = param_2 + -0x3fe;
		//           }
		//           *puVar7 = uVar9;
		//           puVar7[1] = uVar4;
		//           param_2 = puVar7;
		//         }
		//       }
		//     }
		// LAB_0054e7c0:
		//     uVar10 = uVar10 >> 1;
		//     puVar5 = puVar5 + 1;
		//     lVar3 = DAT_014cb278;
		//   } while( true );
		// }
	}

	// RVA: 0x54E54C
	internal bool <Org_Click>b__10_0(DataTeam x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_Raundlar.<>c$$<Org_Click>b__10_0 @ 0x54E54C
		// // internal bool <Org_Click>b__10_0(DataTeam x) { }
		//
		// ulong * FUN_0054e54c(ulong *param_1,ulong *param_2,ulong *param_3,long param_4)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   ulong *puVar5;
		//   ulong uVar6;
		//   ulong *puVar7;
		//   ulong uVar8;
		//   long unaff_x21;
		//   ulong uVar9;
		//   ulong uVar10;
		//   ulong *puStack0000000000000008;
		//
		//   uVar2 = DAT_014cafa0;
		//   uVar1 = DAT_014629f0;
		//   uVar10 = *(ulong *)(unaff_x21 + param_4 * 0x10);
		//   puStack0000000000000008 = param_3;
		//   memset(&stack0x00000010,0,0x80);
		//   puVar5 = param_1;
		//   do {
		//     if (uVar10 == 0) {
		//       puVar5 = param_2;
		//       if (*(int *)(unaff_x21 + param_4 * 0x10 + 8) != 0) {
		//         puVar5 = param_2 + 2;
		//         if (puStack0000000000000008 <= puVar5) {
		//           DAT_014cb0d0 = 5;
		//           DAT_014cb0f0 = 1;
		//           if (DAT_014caa78 != 0) {
		//             FUN_00543d70("Mark stack overflow; current size = %lu entries\n",DAT_014cb0b0);
		//           }
		//           puVar5 = param_2 + -0x3fe;
		//         }
		//         *puVar5 = (ulong)(param_1 + 0x40);
		//         puVar5[1] = (param_4 * 0x40 + 0x40U | (long)DAT_014cb290) << 2 | 2;
		//       }
		//       return puVar5;
		//     }
		//     if ((((uVar10 & 1) != 0) && (uVar9 = *puVar5, uVar1 <= uVar9)) && (uVar9 <= uVar2)) {
		//       lVar3 = (uVar9 >> 0xc & 7) * 0x10;
		//       if (*(ulong *)(&stack0x00000010 + lVar3) == uVar9 >> 0xc) {
		//         lVar3 = *(long *)(&stack0x00000018 + lVar3);
		//       }
		//       else {
		//         lVar3 = FUN_00544e74(uVar9);
		//         if (lVar3 == 0) goto LAB_0054e7c0;
		//       }
		//       uVar4 = uVar9 >> 4 & 0xff;
		//       uVar6 = (ulong)*(ushort *)(*(long *)(lVar3 + 0x30) + uVar4 * 2);
		//       if ((uVar9 & 0xf) != 0 || uVar6 != 0) {
		//         if ((*(byte *)(lVar3 + 0x19) >> 5 & 1) == 0) {
		//           uVar8 = uVar9 & 0xf | uVar6 << 4;
		//           if ((&DAT_0150cd20)[uVar8] == '\0') {
		// LAB_0054e66c:
		//             if (DAT_01462780 == 0) {
		//               FUN_00543ea0(uVar9);
		//             }
		//             else {
		//               FUN_00543f54(uVar9);
		//             }
		//             goto LAB_0054e7c0;
		//           }
		//           uVar4 = uVar4 - uVar6;
		//           uVar9 = uVar9 - uVar8;
		//         }
		//         else {
		//           if ((uVar9 - *(ulong *)(lVar3 + 0x10) == (uVar9 & 0xfff)) &&
		//              ((&DAT_0150cd20)[uVar9 & 0xfff] == '\0')) goto LAB_0054e66c;
		//           uVar4 = 0;
		//           uVar9 = *(ulong *)(lVar3 + 0x10);
		//         }
		//       }
		//       puVar7 = (ulong *)(lVar3 + (uVar4 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//       uVar6 = *puVar7;
		//       uVar4 = 1L << (uVar4 & 0x3f);
		//       if ((uVar4 & uVar6) == 0) {
		//         *puVar7 = uVar4 | uVar6;
		//         uVar4 = *(ulong *)(lVar3 + 0x28);
		//         *(long *)(lVar3 + 0x38) = *(long *)(lVar3 + 0x38) + 1;
		//         if (uVar4 != 0) {
		//           puVar7 = param_2 + 2;
		//           if (puStack0000000000000008 <= puVar7) {
		//             DAT_014cb0d0 = 5;
		//             DAT_014cb0f0 = 1;
		//             if (DAT_014caa78 != 0) {
		//               FUN_00543d70("Mark stack overflow; current size = %lu entries\n",DAT_014cb0b0);
		//             }
		//             puVar7 = param_2 + -0x3fe;
		//           }
		//           *puVar7 = uVar9;
		//           puVar7[1] = uVar4;
		//           param_2 = puVar7;
		//         }
		//       }
		//     }
		// LAB_0054e7c0:
		//     uVar10 = uVar10 >> 1;
		//     puVar5 = puVar5 + 1;
		//     unaff_x21 = DAT_014cb278;
		//   } while( true );
		// }
	}
}
