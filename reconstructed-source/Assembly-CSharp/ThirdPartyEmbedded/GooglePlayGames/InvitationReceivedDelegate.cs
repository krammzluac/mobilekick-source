// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4166 | Namespace: GooglePlayGames.BasicApi | Type: InvitationReceivedDelegate
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public sealed class InvitationReceivedDelegate : MulticastDelegate
{
	// Methods

	// RVA: 0xA23DD4
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] InvitationReceivedDelegate$$.ctor @ 0xA23DD4
		// // public void .ctor(object object, IntPtr method) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23dd4(void)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   uint uVar9;
		//   uint uVar10;
		//   ulong uVar11;
		//   ulong uVar12;
		//   ulong uVar13;
		//   int unaff_w19;
		//   uint uVar14;
		//   ulong uVar15;
		//   int unaff_w21;
		//   int iVar16;
		//   int unaff_w23;
		//   int unaff_w24;
		//   long lVar17;
		//   int unaff_w25;
		//   int iVar18;
		//   uint *puVar19;
		//   long unaff_x26;
		//   long *plVar20;
		//   long lVar21;
		//   uint unaff_w27;
		//   int iVar22;
		//   ulong uVar23;
		//   ulong uVar24;
		//   undefined1 auVar25 [16];
		//   undefined8 in_stack_00000008;
		//
		//   plVar20 = *(long **)(unaff_x26 + 0x580);
		//   auVar25 = thunk_FUN_0052cc84(*plVar20);
		//   lVar8 = auVar25._0_8_;
		//   FUN_00a22574(lVar8,auVar25._8_8_,(unaff_w24 + 1) - unaff_w25);
		//   lVar5 = *plVar20;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00a24a10();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar17 = *(long *)(lVar5 + 0x18);
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar18 = *(int *)(lVar6 + 0x10);
		//   plVar20 = (long *)(lVar6 + 0x18);
		//   lVar21 = *plVar20;
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar18 - 1;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   uVar11 = (ulong)*(uint *)(lVar21 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar21 = *plVar20;
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar6 + 0x10) - 2;
		//   iVar18 = (unaff_w27 + 1) - iVar18;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (iVar18 < 1) {
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar21 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar16 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (uint)*(undefined8 *)(lVar17 + 0x18);
		//       if (uVar9 <= unaff_w27) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar9 <= uVar3) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       uVar15 = CONCAT44(*(undefined4 *)(lVar17 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar17 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar23 = 0;
		//       if (uVar11 != 0) {
		//         uVar23 = uVar15 / uVar11;
		//       }
		//       uVar15 = uVar15 - uVar23 * uVar11;
		//       uVar24 = uVar15 << 0x20;
		//       do {
		//         if (uVar23 != 0x100000000) {
		//           if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar17 + 0x18) <= unaff_w27 - 2) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           uVar12 = uVar24 | *(uint *)(lVar17 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar13 = uVar23 * uVar2;
		//           if (uVar13 < uVar12 || uVar13 - uVar12 == 0) break;
		//         }
		//         uVar23 = uVar23 - 1;
		//         uVar15 = uVar15 + uVar11;
		//         uVar24 = uVar24 + (uVar11 << 0x20);
		//       } while (uVar15 >> 0x20 == 0);
		//       iVar22 = (int)uVar23;
		//       uVar15 = 0;
		//       uVar24 = 0;
		//       do {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar21 = *plVar20;
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = (uint)uVar24;
		//         if (*(uint *)(lVar21 + 0x18) <= uVar9) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar14 = iVar16 + uVar9;
		//         if (lVar17 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar15 = uVar15 + (uVar23 & 0xffffffff) * (ulong)*(uint *)(lVar21 + uVar24 * 4 + 0x20);
		//         uVar10 = (uint)*(undefined8 *)(lVar17 + 0x18);
		//         if (uVar10 <= uVar14) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         puVar19 = (uint *)(lVar17 + (long)(int)uVar14 * 4 + 0x20);
		//         uVar1 = *puVar19;
		//         if (uVar10 <= uVar14) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar10 = uVar1 - (int)uVar15;
		//         *puVar19 = uVar10;
		//         uVar15 = uVar15 >> 0x20;
		//         if (*(uint *)(lVar17 + 0x18) <= uVar14) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar24 = (ulong)(uVar9 + 1);
		//         if (uVar1 < uVar10) {
		//           uVar15 = uVar15 + 1;
		//         }
		//       } while ((long)uVar24 < (long)(unaff_w19 + 1));
		//       if (uVar15 != 0) {
		//         uVar15 = 0;
		//         uVar23 = 0;
		//         do {
		//           uVar14 = (uint)uVar23;
		//           uVar9 = iVar16 + uVar14;
		//           if (*(uint *)(lVar17 + 0x18) <= uVar9) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           puVar19 = (uint *)(lVar17 + (long)(int)uVar9 * 4 + 0x20);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar21 = *plVar20;
		//           if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar21 + 0x18) <= uVar14) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           uVar15 = uVar15 + *puVar19 + (ulong)*(uint *)(lVar21 + uVar23 * 4 + 0x20);
		//           if (*(uint *)(lVar17 + 0x18) <= uVar9) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           *puVar19 = (uint)uVar15;
		//           uVar23 = (ulong)(uVar14 + 1);
		//           uVar15 = uVar15 >> 0x20;
		//         } while ((long)uVar23 < (long)(unaff_w19 + 1));
		//         iVar22 = iVar22 + -1;
		//       }
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar21 = *(long *)(lVar8 + 0x18);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= uVar4) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       iVar18 = iVar18 + -1;
		//       *(int *)(lVar21 + (long)(int)uVar4 * 4 + 0x20) = iVar22;
		//       iVar16 = iVar16 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar18);
		//   }
		//   FUN_00a22cdc(lVar8);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar5);
		//   plVar20 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar6 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar20 + 0x40));
		//   if (lVar6 == 0) {
		//     uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if ((int)plVar20[3] == 0) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   plVar20[4] = lVar8;
		//   if ((lVar5 != 0) && (lVar8 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar20 + 0x40)), lVar8 == 0)) {
		//     uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(plVar20 + 3) < 2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   plVar20[5] = lVar5;
		//   if (in_stack_00000008._4_4_ != 0) {
		//     if (*(uint *)(plVar20 + 3) < 2) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar8 = FUN_00a24cd4(lVar5,in_stack_00000008._4_4_);
		//     plVar20[5] = lVar8;
		//   }
		//   return plVar20;
		// }
	}

	// RVA: 0xA23DE4
	public virtual void Invoke(Invitation invitation, bool shouldAutoAccept) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] InvitationReceivedDelegate$$Invoke @ 0xA23DE4
		// // public virtual void Invoke(Invitation invitation, bool shouldAutoAccept) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23de4(long param_1,undefined8 param_2)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   int in_w8;
		//   uint uVar9;
		//   uint uVar10;
		//   long *plVar11;
		//   ulong uVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   int unaff_w19;
		//   uint uVar15;
		//   ulong uVar16;
		//   int unaff_w21;
		//   int iVar17;
		//   int unaff_w23;
		//   long lVar18;
		//   int unaff_w25;
		//   int iVar19;
		//   uint *puVar20;
		//   long *unaff_x26;
		//   long lVar21;
		//   uint unaff_w27;
		//   int iVar22;
		//   ulong uVar23;
		//   ulong uVar24;
		//   undefined8 in_stack_00000008;
		//   long lStack0000000000000010;
		//
		//   lStack0000000000000010 = param_1;
		//   FUN_00a22574(param_1,param_2,in_w8 - unaff_w25);
		//   if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00a24a10();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar18 = *(long *)(lVar5 + 0x18);
		//   lVar6 = FUN_00a24a10();
		//   lVar8 = lStack0000000000000010;
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar19 = *(int *)(lVar6 + 0x10);
		//   plVar11 = (long *)(lVar6 + 0x18);
		//   lVar21 = *plVar11;
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar19 - 1;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   uVar12 = (ulong)*(uint *)(lVar21 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar21 = *plVar11;
		//   if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar6 + 0x10) - 2;
		//   iVar19 = (unaff_w27 + 1) - iVar19;
		//   if (*(uint *)(lVar21 + 0x18) <= uVar2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (iVar19 < 1) {
		//     if (lStack0000000000000010 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar21 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar17 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (uint)*(undefined8 *)(lVar18 + 0x18);
		//       if (uVar9 <= unaff_w27) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar9 <= uVar3) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       uVar16 = CONCAT44(*(undefined4 *)(lVar18 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar18 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar23 = 0;
		//       if (uVar12 != 0) {
		//         uVar23 = uVar16 / uVar12;
		//       }
		//       uVar16 = uVar16 - uVar23 * uVar12;
		//       uVar24 = uVar16 << 0x20;
		//       do {
		//         if (uVar23 != 0x100000000) {
		//           if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar18 + 0x18) <= unaff_w27 - 2) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           uVar13 = uVar24 | *(uint *)(lVar18 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar14 = uVar23 * uVar2;
		//           if (uVar14 < uVar13 || uVar14 - uVar13 == 0) break;
		//         }
		//         uVar23 = uVar23 - 1;
		//         uVar16 = uVar16 + uVar12;
		//         uVar24 = uVar24 + (uVar12 << 0x20);
		//       } while (uVar16 >> 0x20 == 0);
		//       iVar22 = (int)uVar23;
		//       uVar16 = 0;
		//       uVar24 = 0;
		//       do {
		//         if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar21 = *plVar11;
		//         if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar9 = (uint)uVar24;
		//         if (*(uint *)(lVar21 + 0x18) <= uVar9) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar15 = iVar17 + uVar9;
		//         if (lVar18 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar16 = uVar16 + (uVar23 & 0xffffffff) * (ulong)*(uint *)(lVar21 + uVar24 * 4 + 0x20);
		//         uVar10 = (uint)*(undefined8 *)(lVar18 + 0x18);
		//         if (uVar10 <= uVar15) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         puVar20 = (uint *)(lVar18 + (long)(int)uVar15 * 4 + 0x20);
		//         uVar1 = *puVar20;
		//         if (uVar10 <= uVar15) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar10 = uVar1 - (int)uVar16;
		//         *puVar20 = uVar10;
		//         uVar16 = uVar16 >> 0x20;
		//         if (*(uint *)(lVar18 + 0x18) <= uVar15) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar24 = (ulong)(uVar9 + 1);
		//         if (uVar1 < uVar10) {
		//           uVar16 = uVar16 + 1;
		//         }
		//       } while ((long)uVar24 < (long)(unaff_w19 + 1));
		//       if (uVar16 != 0) {
		//         uVar16 = 0;
		//         uVar23 = 0;
		//         do {
		//           uVar15 = (uint)uVar23;
		//           uVar9 = iVar17 + uVar15;
		//           if (*(uint *)(lVar18 + 0x18) <= uVar9) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           puVar20 = (uint *)(lVar18 + (long)(int)uVar9 * 4 + 0x20);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar21 = *plVar11;
		//           if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar21 + 0x18) <= uVar15) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           uVar16 = uVar16 + *puVar20 + (ulong)*(uint *)(lVar21 + uVar23 * 4 + 0x20);
		//           if (*(uint *)(lVar18 + 0x18) <= uVar9) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           *puVar20 = (uint)uVar16;
		//           uVar23 = (ulong)(uVar15 + 1);
		//           uVar16 = uVar16 >> 0x20;
		//         } while ((long)uVar23 < (long)(unaff_w19 + 1));
		//         iVar22 = iVar22 + -1;
		//       }
		//       if (lStack0000000000000010 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar21 = *(long *)(lStack0000000000000010 + 0x18);
		//       if (lVar21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar21 + 0x18) <= uVar4) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       iVar19 = iVar19 + -1;
		//       *(int *)(lVar21 + (long)(int)uVar4 * 4 + 0x20) = iVar22;
		//       iVar17 = iVar17 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar19);
		//   }
		//   FUN_00a22cdc(lStack0000000000000010);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar5);
		//   plVar11 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar6 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar11 + 0x40));
		//   if (lVar6 == 0) {
		//     uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if ((int)plVar11[3] == 0) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   plVar11[4] = lVar8;
		//   if ((lVar5 != 0) && (lVar8 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar11 + 0x40)), lVar8 == 0)) {
		//     uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(plVar11 + 3) < 2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   plVar11[5] = lVar5;
		//   if (in_stack_00000008._4_4_ != 0) {
		//     if (*(uint *)(plVar11 + 3) < 2) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00a24cd4(lVar5,in_stack_00000008._4_4_);
		//     plVar11[5] = lVar5;
		//   }
		//   return plVar11;
		// }
	}

	// RVA: 0xA24564
	public virtual IAsyncResult BeginInvoke(Invitation invitation, bool shouldAutoAccept, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] InvitationReceivedDelegate$$BeginInvoke @ 0xA24564
		// // public virtual IAsyncResult BeginInvoke(Invitation invitation, bool shouldAutoAccept, AsyncCallback callback, object object) { }
		//
		// long FUN_00a24564(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   undefined1 auVar5 [16];
		//
		//   if (*(long *)(unaff_x19 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = *(uint *)(unaff_x19 + 0x10);
		//   if ((long)(ulong)uVar1 <= (long)*(int *)(*(long *)(unaff_x19 + 0x18) + 0x18)) {
		//     iVar2 = *(int *)(unaff_x20 + 0x10);
		//     auVar5 = thunk_FUN_0052cc84(*unaff_x21);
		//     lVar3 = auVar5._0_8_;
		//     FUN_00a22574(lVar3,auVar5._8_8_,uVar1 + iVar2);
		//     if (lVar3 != 0) {
		//       FUN_00a24694(*(undefined8 *)(unaff_x20 + 0x18),0,*(undefined4 *)(unaff_x20 + 0x10),
		//                    *(undefined8 *)(unaff_x19 + 0x18),0,*(undefined4 *)(unaff_x19 + 0x10),
		//                    *(undefined8 *)(lVar3 + 0x18),0);
		//       FUN_00a22cdc(lVar3);
		//       return lVar3;
		//     }
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014605e0);
		//   FUN_0093b0d8(uVar4,*(undefined8 *)PTR_DAT_0142e5f0,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01458148);
		// }
	}

	// RVA: 0xA24604
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] InvitationReceivedDelegate$$EndInvoke @ 0xA24604
		// // public virtual void EndInvoke(IAsyncResult result) { }
		//
		// void FUN_00a24604(void)
		//
		// {
		//   FUN_00a24694();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
}
