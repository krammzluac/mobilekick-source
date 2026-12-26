// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3811 | Namespace: (global) | Type: Rival.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Rival.<>c
{
	// Fields
	public static readonly Rival.<>c <>9; // 0x0
	public static Comparison<Player> <>9__3_0; // 0x8

	// Methods

	// RVA: 0x9FD504
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Rival.<>c$$.cctor @ 0x9FD504
		// // private static void .cctor() { }
		//
		// void FUN_009fd504(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long lVar6;
		//   long unaff_x20;
		//   long *plVar7;
		//   ulong uVar8;
		//   undefined8 uVar9;
		//   long *plVar10;
		//   undefined8 unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   uVar9 = *(undefined8 *)PTR_DAT_014611b8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar9,0);
		//   FUN_00a2d060();
		//   FUN_008f1c98(*(undefined8 *)PTR_DAT_014343b0,0);
		//   FUN_00a2d060();
		//   plVar7 = *(long **)(unaff_x20 + 0x18);
		//   if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = (**(code **)(*plVar7 + 0x288))(plVar7,*(undefined8 *)(*plVar7 + 0x290));
		//   FUN_00a30c88();
		//   plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_014207d8,iVar3);
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,iVar3);
		//   puVar2 = PTR_DAT_0142f7a8;
		//   if (0 < iVar3) {
		//     uVar8 = 0;
		//     do {
		//       plVar10 = *(long **)(unaff_x20 + 0x18);
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       plVar10 = (long *)(**(code **)(*plVar10 + 0x2d8))
		//                                   (plVar10,uVar8 & 0xffffffff,*(undefined8 *)(*plVar10 + 0x2e0));
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = *plVar10;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar6 + 0x40));
		//         uVar9 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       lVar6 = plVar10[2];
		//       if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar6 != 0) && (lVar5 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar7 + 0x40)), lVar5 == 0))
		//       {
		//         uVar9 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       if (*(uint *)(plVar7 + 3) <= uVar8) {
		//         uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       plVar7[uVar8 + 4] = lVar6;
		//       lVar6 = plVar10[3];
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar6 != 0) && (lVar5 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//       {
		//         uVar9 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) <= uVar8) {
		//         uVar9 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar9,0,0);
		//       }
		//       plVar4[uVar8 + 4] = lVar6;
		//       uVar8 = uVar8 + 1;
		//     } while ((long)uVar8 < (long)iVar3);
		//   }
		//   uVar9 = *(undefined8 *)PTR_DAT_014523f0;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_008f1c98(uVar9,0);
		//   FUN_00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_014243f8,plVar7,uVar9,0);
		//   uVar9 = FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//   FUN_00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_0145ea10,plVar4,uVar9,0);
		//   FUN_00a30c88(unaff_x25,*(undefined8 *)PTR_DAT_0145f028,*(undefined4 *)(unaff_x20 + 0x40),0);
		//   return;
		// }
	}

	// RVA: 0x9FD568
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Rival.<>c$$.ctor @ 0x9FD568
		// // public void .ctor() { }
		//
		// void FUN_009fd568(long param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long unaff_x20;
		//   long *plVar8;
		//   ulong uVar9;
		//   long *plVar10;
		//   undefined8 unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_008f1c98(**(undefined8 **)(param_1 + 0x3b0),0);
		//   FUN_00a2d060();
		//   plVar8 = *(long **)(unaff_x20 + 0x18);
		//   if (plVar8 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = (**(code **)(*plVar8 + 0x288))(plVar8,*(undefined8 *)(*plVar8 + 0x290));
		//   FUN_00a30c88();
		//   plVar8 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_014207d8,iVar3);
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,iVar3);
		//   puVar2 = PTR_DAT_0142f7a8;
		//   if (0 < iVar3) {
		//     uVar9 = 0;
		//     do {
		//       plVar10 = *(long **)(unaff_x20 + 0x18);
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       plVar10 = (long *)(**(code **)(*plVar10 + 0x2d8))
		//                                   (plVar10,uVar9 & 0xffffffff,*(undefined8 *)(*plVar10 + 0x2e0));
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = *plVar10;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar7 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar7 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar7 + 0x40));
		//         uVar5 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       lVar7 = plVar10[2];
		//       if (plVar8 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar6 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar8 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar8 + 3) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar8[uVar9 + 4] = lVar7;
		//       lVar7 = plVar10[3];
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar6 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar4[uVar9 + 4] = lVar7;
		//       uVar9 = uVar9 + 1;
		//     } while ((long)uVar9 < (long)iVar3);
		//   }
		//   uVar5 = *(undefined8 *)PTR_DAT_014523f0;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_008f1c98(uVar5,0);
		//   FUN_00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_014243f8,plVar8,uVar5,0);
		//   uVar5 = FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//   FUN_00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_0145ea10,plVar4,uVar5,0);
		//   FUN_00a30c88(unaff_x25,*(undefined8 *)PTR_DAT_0145f028,*(undefined4 *)(unaff_x20 + 0x40),0);
		//   return;
		// }
	}

	// RVA: 0x9FD570
	internal int <SetupTeam>b__3_0(Player x, Player y) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Rival.<>c$$<SetupTeam>b__3_0 @ 0x9FD570
		// // internal int <SetupTeam>b__3_0(Player x, Player y) { }
		//
		// void FUN_009fd570(undefined8 param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long unaff_x20;
		//   long *plVar8;
		//   ulong uVar9;
		//   long *plVar10;
		//   undefined8 unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_008f1c98(param_1,0);
		//   FUN_00a2d060();
		//   plVar8 = *(long **)(unaff_x20 + 0x18);
		//   if (plVar8 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = (**(code **)(*plVar8 + 0x288))(plVar8,*(undefined8 *)(*plVar8 + 0x290));
		//   FUN_00a30c88();
		//   plVar8 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_014207d8,iVar3);
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,iVar3);
		//   puVar2 = PTR_DAT_0142f7a8;
		//   if (0 < iVar3) {
		//     uVar9 = 0;
		//     do {
		//       plVar10 = *(long **)(unaff_x20 + 0x18);
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       plVar10 = (long *)(**(code **)(*plVar10 + 0x2d8))
		//                                   (plVar10,uVar9 & 0xffffffff,*(undefined8 *)(*plVar10 + 0x2e0));
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar7 = *plVar10;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar7 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar7 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar7 + 0x40));
		//         uVar5 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       lVar7 = plVar10[2];
		//       if (plVar8 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar6 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar8 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar8 + 3) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar8[uVar9 + 4] = lVar7;
		//       lVar7 = plVar10[3];
		//       if (plVar4 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar6 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) <= uVar9) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar4[uVar9 + 4] = lVar7;
		//       uVar9 = uVar9 + 1;
		//     } while ((long)uVar9 < (long)iVar3);
		//   }
		//   uVar5 = *(undefined8 *)PTR_DAT_014523f0;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_008f1c98(uVar5,0);
		//   FUN_00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_014243f8,plVar8,uVar5,0);
		//   uVar5 = FUN_008f1c98(*(undefined8 *)PTR_DAT_0143ca98,0);
		//   FUN_00a2d060(unaff_x25,*(undefined8 *)PTR_DAT_0145ea10,plVar4,uVar5,0);
		//   FUN_00a30c88(unaff_x25,*(undefined8 *)PTR_DAT_0145f028,*(undefined4 *)(unaff_x20 + 0x40),0);
		//   return;
		// }
	}
}
