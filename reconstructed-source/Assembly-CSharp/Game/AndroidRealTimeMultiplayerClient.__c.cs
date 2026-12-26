// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4076 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class AndroidRealTimeMultiplayerClient.<>c
{
	// Fields
	public static readonly AndroidRealTimeMultiplayerClient.<>c <>9; // 0x0
	public static Action<bool> <>9__31_0; // 0x8

	// Methods

	// RVA: 0xA0ADE8
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c$$.cctor @ 0xA0ADE8
		// // private static void .cctor() { }
		//
		// void FUN_00a0ade8(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA0AE4C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c$$.ctor @ 0xA0AE4C
		// // public void .ctor() { }
		//
		// void FUN_00a0ae4c(undefined4 *param_1)
		//
		// {
		//   bool bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   undefined *puVar6;
		//   byte bVar7;
		//   int iVar8;
		//   ulong uVar9;
		//   undefined8 uVar10;
		//   long *plVar11;
		//   long lVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   undefined8 uVar15;
		//   long *plVar16;
		//   long unaff_x19;
		//   undefined2 *unaff_x27;
		//   undefined2 *puVar17;
		//   uint uStack0000000000000008;
		//   uint uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   undefined2 in_stack_00000018;
		//   undefined2 uStack000000000000001c;
		//   undefined2 in_stack_00000020;
		//   undefined2 uStack0000000000000024;
		//   undefined8 in_stack_00000028;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x19 + 0xeb5) = 1;
		//   in_stack_00000028 = 0;
		//   if (((*(byte *)(*(long *)PTR_DAT_014311d0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014311d0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_00d4b954(0);
		//   if ((uVar9 & 1) == 0) {
		//     in_stack_00000028 = FUN_00a0b618();
		//     bVar7 = FUN_00a0b6f8();
		//     plVar11 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450040);
		//     FUN_00c5814c(plVar11,0);
		//     puVar6 = PTR_DAT_0145d1c0;
		//     puVar5 = PTR_DAT_0145cf98;
		//     puVar4 = PTR_DAT_0145a6a0;
		//     puVar3 = PTR_DAT_01450130;
		//     puVar2 = PTR_DAT_01421d00;
		//     uVar9 = 0;
		//     puVar17 = unaff_x27;
		//     do {
		//       if ((bVar7 & uVar9 == 6) == 1) {
		//         lVar12 = *(long *)puVar3;
		//         if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00b62104(0);
		//         plVar16 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,4);
		//         puVar2 = PTR_DAT_01457af8;
		//         uStack0000000000000014 = (uint)((ushort)unaff_x27[6] >> 8);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,(long)&stack0x00000010 + 4);
		//         if (plVar16 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if ((int)plVar16[3] == 0) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[4] = lVar12;
		//         uStack0000000000000010 = (uint)*(byte *)(unaff_x27 + 6);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000010);
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if (*(uint *)(plVar16 + 3) < 2) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[5] = lVar12;
		//         uStack000000000000000c = (uint)((ushort)unaff_x27[7] >> 8);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,(long)&stack0x00000008 + 4);
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if (*(uint *)(plVar16 + 3) < 3) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[6] = lVar12;
		//         uStack0000000000000008 = (uint)*(byte *)(unaff_x27 + 7);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000008);
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if (*(uint *)(plVar16 + 3) < 4) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[7] = lVar12;
		//         uVar10 = FUN_00bdbff8(uVar10,*(undefined8 *)PTR_DAT_014464c8,plVar16,0);
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		// LAB_00a0b600:
		//         FUN_00c5667c(plVar11,uVar10,0);
		//         break;
		//       }
		//       uVar14 = FUN_00d8cb18(&stack0x00000028,*(undefined8 *)puVar6);
		//       if (uVar9 == (uVar14 & 0xffffffff)) {
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00c5667c(plVar11,*(undefined8 *)puVar2,0);
		//       }
		//       iVar8 = FUN_00d8cb18(&stack0x00000028,*(undefined8 *)puVar6);
		//       if (((long)iVar8 <= (long)uVar9) &&
		//          (iVar8 = FUN_00d8cb20(&stack0x00000028,*(undefined8 *)puVar5), iVar8 == 7)) {
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = *(undefined8 *)puVar2;
		//         goto LAB_00a0b600;
		//       }
		//       iVar8 = FUN_00d8cb18(&stack0x00000028,*(undefined8 *)puVar6);
		//       if (((long)uVar9 < (long)iVar8) ||
		//          (iVar8 = FUN_00d8cb20(&stack0x00000028,*(undefined8 *)puVar5), (long)iVar8 < (long)uVar9))
		//       {
		//         if (uVar9 != 0) {
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00c5667c(plVar11,*(undefined8 *)puVar2,0);
		//         }
		//         lVar12 = *(long *)puVar3;
		//         if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00b62104(0);
		//         uStack0000000000000014 = CONCAT22(uStack0000000000000014._2_2_,*puVar17);
		//         uVar15 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01454528,(long)&stack0x00000010 + 4);
		//         uVar10 = FUN_00bdbee4(uVar10,*(undefined8 *)puVar4,uVar15,0);
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00c5667c(plVar11,uVar10,0);
		//       }
		//       puVar17 = puVar17 + 1;
		//       bVar1 = (long)uVar9 < 7;
		//       uVar9 = uVar9 + 1;
		//     } while (bVar1);
		//     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar11 + 0x158))(plVar11,*(undefined8 *)(*plVar11 + 0x160));
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01450130 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01450130 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar10 = FUN_00b62104(0);
		//     plVar11 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,8);
		//     puVar2 = PTR_DAT_01454528;
		//     uStack0000000000000014 = CONCAT22(uStack0000000000000014._2_2_,*unaff_x27);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01454528,(long)&stack0x00000010 + 4);
		//     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if ((int)plVar11[3] == 0) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[4] = lVar12;
		//     uStack0000000000000010 = CONCAT22(uStack0000000000000010._2_2_,unaff_x27[1]);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000010);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 2) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[5] = lVar12;
		//     uStack000000000000000c = CONCAT22(uStack000000000000000c._2_2_,unaff_x27[2]);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,(long)&stack0x00000008 + 4);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 3) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[6] = lVar12;
		//     uStack0000000000000008 = CONCAT22(uStack0000000000000008._2_2_,unaff_x27[3]);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000008);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 4) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[7] = lVar12;
		//     uStack0000000000000024 = unaff_x27[4];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000024);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[8] = lVar12;
		//     in_stack_00000020 = unaff_x27[5];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000020);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[9] = lVar12;
		//     uStack000000000000001c = unaff_x27[6];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x0000001c);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[10] = lVar12;
		//     in_stack_00000018 = unaff_x27[7];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000018);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 8) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[0xb] = lVar12;
		//     FUN_00bdbff8(uVar10,*(undefined8 *)PTR_DAT_0144caf8,plVar11,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA0AE54
	internal void <DeclineInvitation>b__31_0(bool fail) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c$$<DeclineInvitation>b__31_0 @ 0xA0AE54
		// // internal void <DeclineInvitation>b__31_0(bool fail) { }
		//
		// void FUN_00a0ae54(void)
		//
		// {
		//   bool bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   undefined *puVar6;
		//   byte bVar7;
		//   int iVar8;
		//   ulong uVar9;
		//   undefined8 uVar10;
		//   long *plVar11;
		//   long lVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   undefined8 uVar15;
		//   long *plVar16;
		//   long unaff_x19;
		//   undefined2 *unaff_x27;
		//   undefined2 *puVar17;
		//   uint uStack0000000000000008;
		//   uint uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   undefined2 in_stack_00000018;
		//   undefined2 uStack000000000000001c;
		//   undefined2 in_stack_00000020;
		//   undefined2 uStack0000000000000024;
		//   undefined8 uStack0000000000000028;
		//
		//   *(undefined1 *)(unaff_x19 + 0xeb5) = 1;
		//   uStack0000000000000028 = 0;
		//   if (((*(byte *)(*(long *)PTR_DAT_014311d0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014311d0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_00d4b954(0);
		//   if ((uVar9 & 1) == 0) {
		//     uStack0000000000000028 = FUN_00a0b618();
		//     bVar7 = FUN_00a0b6f8();
		//     plVar11 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450040);
		//     FUN_00c5814c(plVar11,0);
		//     puVar6 = PTR_DAT_0145d1c0;
		//     puVar5 = PTR_DAT_0145cf98;
		//     puVar4 = PTR_DAT_0145a6a0;
		//     puVar3 = PTR_DAT_01450130;
		//     puVar2 = PTR_DAT_01421d00;
		//     uVar9 = 0;
		//     puVar17 = unaff_x27;
		//     do {
		//       if ((bVar7 & uVar9 == 6) == 1) {
		//         lVar12 = *(long *)puVar3;
		//         if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00b62104(0);
		//         plVar16 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,4);
		//         puVar2 = PTR_DAT_01457af8;
		//         uStack0000000000000014 = (uint)((ushort)unaff_x27[6] >> 8);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,(long)&stack0x00000010 + 4);
		//         if (plVar16 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if ((int)plVar16[3] == 0) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[4] = lVar12;
		//         uStack0000000000000010 = (uint)*(byte *)(unaff_x27 + 6);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000010);
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if (*(uint *)(plVar16 + 3) < 2) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[5] = lVar12;
		//         uStack000000000000000c = (uint)((ushort)unaff_x27[7] >> 8);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,(long)&stack0x00000008 + 4);
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if (*(uint *)(plVar16 + 3) < 3) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[6] = lVar12;
		//         uStack0000000000000008 = (uint)*(byte *)(unaff_x27 + 7);
		//         lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000008);
		//         if ((lVar12 != 0) &&
		//            (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar16 + 0x40)), lVar13 == 0)) {
		//           uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         if (*(uint *)(plVar16 + 3) < 4) {
		//           uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar10,0,0);
		//         }
		//         plVar16[7] = lVar12;
		//         uVar10 = FUN_00bdbff8(uVar10,*(undefined8 *)PTR_DAT_014464c8,plVar16,0);
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		// LAB_00a0b600:
		//         FUN_00c5667c(plVar11,uVar10,0);
		//         break;
		//       }
		//       uVar14 = FUN_00d8cb18(&stack0x00000028,*(undefined8 *)puVar6);
		//       if (uVar9 == (uVar14 & 0xffffffff)) {
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00c5667c(plVar11,*(undefined8 *)puVar2,0);
		//       }
		//       iVar8 = FUN_00d8cb18(&stack0x00000028,*(undefined8 *)puVar6);
		//       if (((long)iVar8 <= (long)uVar9) &&
		//          (iVar8 = FUN_00d8cb20(&stack0x00000028,*(undefined8 *)puVar5), iVar8 == 7)) {
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = *(undefined8 *)puVar2;
		//         goto LAB_00a0b600;
		//       }
		//       iVar8 = FUN_00d8cb18(&stack0x00000028,*(undefined8 *)puVar6);
		//       if (((long)uVar9 < (long)iVar8) ||
		//          (iVar8 = FUN_00d8cb20(&stack0x00000028,*(undefined8 *)puVar5), (long)iVar8 < (long)uVar9))
		//       {
		//         if (uVar9 != 0) {
		//           if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00c5667c(plVar11,*(undefined8 *)puVar2,0);
		//         }
		//         lVar12 = *(long *)puVar3;
		//         if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar10 = FUN_00b62104(0);
		//         uStack0000000000000014 = CONCAT22(uStack0000000000000014._2_2_,*puVar17);
		//         uVar15 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01454528,(long)&stack0x00000010 + 4);
		//         uVar10 = FUN_00bdbee4(uVar10,*(undefined8 *)puVar4,uVar15,0);
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00c5667c(plVar11,uVar10,0);
		//       }
		//       puVar17 = puVar17 + 1;
		//       bVar1 = (long)uVar9 < 7;
		//       uVar9 = uVar9 + 1;
		//     } while (bVar1);
		//     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar11 + 0x158))(plVar11,*(undefined8 *)(*plVar11 + 0x160));
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01450130 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01450130 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar10 = FUN_00b62104(0);
		//     plVar11 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,8);
		//     puVar2 = PTR_DAT_01454528;
		//     uStack0000000000000014 = CONCAT22(uStack0000000000000014._2_2_,*unaff_x27);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)PTR_DAT_01454528,(long)&stack0x00000010 + 4);
		//     if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if ((int)plVar11[3] == 0) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[4] = lVar12;
		//     uStack0000000000000010 = CONCAT22(uStack0000000000000010._2_2_,unaff_x27[1]);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000010);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 2) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[5] = lVar12;
		//     uStack000000000000000c = CONCAT22(uStack000000000000000c._2_2_,unaff_x27[2]);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,(long)&stack0x00000008 + 4);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 3) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[6] = lVar12;
		//     uStack0000000000000008 = CONCAT22(uStack0000000000000008._2_2_,unaff_x27[3]);
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000008);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 4) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[7] = lVar12;
		//     uStack0000000000000024 = unaff_x27[4];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000024);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 5) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[8] = lVar12;
		//     in_stack_00000020 = unaff_x27[5];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000020);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 6) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[9] = lVar12;
		//     uStack000000000000001c = unaff_x27[6];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x0000001c);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 7) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[10] = lVar12;
		//     in_stack_00000018 = unaff_x27[7];
		//     lVar12 = FUN_0052c85c(*(undefined8 *)puVar2,&stack0x00000018);
		//     if ((lVar12 != 0) &&
		//        (lVar13 = FUN_0052cb94(lVar12,*(undefined8 *)(*plVar11 + 0x40)), lVar13 == 0)) {
		//       uVar10 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     if (*(uint *)(plVar11 + 3) < 8) {
		//       uVar10 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar10,0,0);
		//     }
		//     plVar11[0xb] = lVar12;
		//     FUN_00bdbff8(uVar10,*(undefined8 *)PTR_DAT_0144caf8,plVar11,0);
		//   }
		//   return;
		// }
	}
}
