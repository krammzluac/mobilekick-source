// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4217 | Namespace: GooglePlayGames.BasicApi.Events | Type: Event
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Events
{
internal class Event : IEvent
{
	// Fields
	private string mId; // 0x10
	private string mName; // 0x18
	private string mDescription; // 0x20
	private string mImageUrl; // 0x28
	private ulong mCurrentCount; // 0x30
	private EventVisibility mVisibility; // 0x38

	// Properties
	public string Id { get; }
	public string Name { get; }
	public string Description { get; }
	public string ImageUrl { get; }
	public ulong CurrentCount { get; }
	public EventVisibility Visibility { get; }

	// Methods

	// RVA: 0xA23D40
	internal void .ctor(string id, string name, string description, string imageUrl, ulong currentCount, EventVisibility visibility) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$.ctor @ 0xA23D40
		// // internal void .ctor(string id, string name, string description, string imageUrl, ulong currentCount, EventVisibility visibility) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23d40(void)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   int iVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   undefined *puVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long lVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   uint uVar15;
		//   ulong uVar16;
		//   int unaff_w19;
		//   long unaff_x20;
		//   ulong uVar17;
		//   int iVar18;
		//   long lVar19;
		//   long unaff_x22;
		//   long lVar20;
		//   int iVar21;
		//   uint *puVar22;
		//   long lVar23;
		//   int iVar24;
		//   ulong uVar25;
		//   uint uVar26;
		//   ulong uVar27;
		//   undefined1 auVar28 [16];
		//   int iStack000000000000000c;
		//
		//   puVar6 = PTR_DAT_0143a580;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar19 = *(long *)(unaff_x22 + 0x18);
		//   uVar26 = *(uint *)(unaff_x20 + 0x10);
		//   if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar19 + 0x18) <= unaff_w19 - 1U) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   uVar1 = *(uint *)(lVar19 + (long)(int)(unaff_w19 - 1U) * 4 + 0x20);
		//   iVar24 = *(int *)(unaff_x20 + 0x10);
		//   iVar2 = *(int *)(unaff_x22 + 0x10);
		//   iStack000000000000000c = 0;
		//   if (-1 < (int)uVar1) {
		//     uVar13 = 0x80000000;
		//     do {
		//       iStack000000000000000c = iStack000000000000000c + 1;
		//       if (uVar13 >> 1 == 0) break;
		//       uVar15 = (uint)uVar13;
		//       uVar13 = uVar13 >> 1;
		//     } while ((uVar1 & uVar15 >> 1) == 0);
		//   }
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = *(int *)(unaff_x22 + 0x10);
		//   auVar28 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar19 = auVar28._0_8_;
		//   FUN_00a22574(lVar19,auVar28._8_8_,(iVar24 + 1) - iVar3);
		//   if (((*(byte *)(*(long *)puVar6 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar6 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar8 = FUN_00a24a10();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar20 = *(long *)(lVar8 + 0x18);
		//   lVar9 = FUN_00a24a10();
		//   iVar3 = iStack000000000000000c;
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar21 = *(int *)(lVar9 + 0x10);
		//   plVar12 = (long *)(lVar9 + 0x18);
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = iVar21 - 1;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar1) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar23 + (long)(int)uVar1 * 4 + 0x20);
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = *(int *)(lVar9 + 0x10) - 2;
		//   iVar21 = (uVar26 + 1) - iVar21;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar1) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (iVar21 < 1) {
		//     if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar1 = *(uint *)(lVar23 + (long)(int)uVar1 * 4 + 0x20);
		//     iVar18 = uVar26 - unaff_w19;
		//     uVar15 = iVar24 - iVar2;
		//     do {
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//       if (uVar10 <= uVar26) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       uVar5 = uVar26 - 1;
		//       if (uVar10 <= uVar5) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       uVar17 = CONCAT44(*(undefined4 *)(lVar20 + (long)(int)uVar26 * 4 + 0x20),
		//                         *(undefined4 *)(lVar20 + 0x20 + (long)(int)uVar5 * 4));
		//       uVar25 = 0;
		//       if (uVar13 != 0) {
		//         uVar25 = uVar17 / uVar13;
		//       }
		//       uVar17 = uVar17 - uVar25 * uVar13;
		//       uVar27 = uVar17 << 0x20;
		//       do {
		//         if (uVar25 != 0x100000000) {
		//           if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar20 + 0x18) <= uVar26 - 2) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           uVar14 = uVar27 | *(uint *)(lVar20 + 0x20 + (long)(int)(uVar26 - 2) * 4);
		//           uVar16 = uVar25 * uVar1;
		//           if (uVar16 < uVar14 || uVar16 - uVar14 == 0) break;
		//         }
		//         uVar25 = uVar25 - 1;
		//         uVar17 = uVar17 + uVar13;
		//         uVar27 = uVar27 + (uVar13 << 0x20);
		//       } while (uVar17 >> 0x20 == 0);
		//       iVar24 = (int)uVar25;
		//       uVar17 = 0;
		//       uVar27 = 0;
		//       do {
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar23 = *plVar12;
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar26 = (uint)uVar27;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar26) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar10 = iVar18 + uVar26;
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar17 = uVar17 + (uVar25 & 0xffffffff) * (ulong)*(uint *)(lVar23 + uVar27 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//         if (uVar11 <= uVar10) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         puVar22 = (uint *)(lVar20 + (long)(int)uVar10 * 4 + 0x20);
		//         uVar4 = *puVar22;
		//         if (uVar11 <= uVar10) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar11 = uVar4 - (int)uVar17;
		//         *puVar22 = uVar11;
		//         uVar17 = uVar17 >> 0x20;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//           uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         uVar27 = (ulong)(uVar26 + 1);
		//         if (uVar4 < uVar11) {
		//           uVar17 = uVar17 + 1;
		//         }
		//       } while ((long)uVar27 < (long)(unaff_w19 + 1));
		//       if (uVar17 != 0) {
		//         uVar17 = 0;
		//         uVar25 = 0;
		//         do {
		//           uVar10 = (uint)uVar25;
		//           uVar26 = iVar18 + uVar10;
		//           if (*(uint *)(lVar20 + 0x18) <= uVar26) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           puVar22 = (uint *)(lVar20 + (long)(int)uVar26 * 4 + 0x20);
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar23 = *plVar12;
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           uVar17 = uVar17 + *puVar22 + (ulong)*(uint *)(lVar23 + uVar25 * 4 + 0x20);
		//           if (*(uint *)(lVar20 + 0x18) <= uVar26) {
		//             uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           *puVar22 = (uint)uVar17;
		//           uVar25 = (ulong)(uVar10 + 1);
		//           uVar17 = uVar17 >> 0x20;
		//         } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//         iVar24 = iVar24 + -1;
		//       }
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar23 = *(long *)(lVar19 + 0x18);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= uVar15) {
		//         uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       iVar21 = iVar21 + -1;
		//       *(int *)(lVar23 + (long)(int)uVar15 * 4 + 0x20) = iVar24;
		//       iVar18 = iVar18 + -1;
		//       uVar26 = uVar5;
		//       uVar15 = uVar15 - 1;
		//     } while (0 < iVar21);
		//   }
		//   FUN_00a22cdc(lVar19);
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar8);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar9 = FUN_0052cb94(lVar19,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar9 == 0) {
		//     uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   plVar12[4] = lVar19;
		//   if ((lVar8 != 0) && (lVar19 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar12 + 0x40)), lVar19 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   plVar12[5] = lVar8;
		//   if (iVar3 != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar7 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar19 = FUN_00a24cd4(lVar8,iVar3);
		//     plVar12[5] = lVar19;
		//   }
		//   return plVar12;
		// }
	}

	// RVA: 0xA23DA4
	public string get_Id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$get_Id @ 0xA23DA4
		// // public string get_Id() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23da4(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint in_w8;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   uint uVar15;
		//   ulong in_x9;
		//   ulong uVar16;
		//   int in_w12;
		//   int unaff_w19;
		//   uint uVar17;
		//   long unaff_x20;
		//   ulong uVar18;
		//   int unaff_w21;
		//   int iVar19;
		//   long unaff_x22;
		//   int unaff_w23;
		//   long lVar20;
		//   int iVar21;
		//   uint *puVar22;
		//   long lVar23;
		//   uint unaff_w27;
		//   int iVar24;
		//   ulong uVar25;
		//   ulong uVar26;
		//   undefined1 auVar27 [16];
		//   int iStack000000000000000c;
		//
		//   puVar5 = PTR_DAT_0143a580;
		//   do {
		//     in_w12 = in_w12 + 1;
		//     if ((in_x9 >> 1 & 0x7fffffff) == 0) break;
		//     uVar15 = (uint)in_x9;
		//     in_x9 = (ulong)((uint)(in_x9 >> 1) & 0x7fffffff);
		//   } while ((in_w8 & uVar15 >> 1) == 0);
		//   iStack000000000000000c = in_w12;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = *(int *)(unaff_x22 + 0x10);
		//   auVar27 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar9 = auVar27._0_8_;
		//   FUN_00a22574(lVar9,auVar27._8_8_,(unaff_w21 + 1) - iVar1);
		//   if (((*(byte *)(*(long *)puVar5 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar20 = *(long *)(lVar6 + 0x18);
		//   lVar7 = FUN_00a24a10();
		//   iVar1 = iStack000000000000000c;
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar21 = *(int *)(lVar7 + 0x10);
		//   plVar12 = (long *)(lVar7 + 0x18);
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar15 = iVar21 - 1;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar15) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar23 + (long)(int)uVar15 * 4 + 0x20);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar15 = *(int *)(lVar7 + 0x10) - 2;
		//   iVar21 = (unaff_w27 + 1) - iVar21;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar15) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar21 < 1) {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar15 = *(uint *)(lVar23 + (long)(int)uVar15 * 4 + 0x20);
		//     iVar19 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//       if (uVar10 <= unaff_w27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar10 <= uVar3) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar18 = CONCAT44(*(undefined4 *)(lVar20 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar20 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar25 = 0;
		//       if (uVar13 != 0) {
		//         uVar25 = uVar18 / uVar13;
		//       }
		//       uVar18 = uVar18 - uVar25 * uVar13;
		//       uVar26 = uVar18 << 0x20;
		//       do {
		//         if (uVar25 != 0x100000000) {
		//           if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar20 + 0x18) <= unaff_w27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar14 = uVar26 | *(uint *)(lVar20 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar16 = uVar25 * uVar15;
		//           if (uVar16 < uVar14 || uVar16 - uVar14 == 0) break;
		//         }
		//         uVar25 = uVar25 - 1;
		//         uVar18 = uVar18 + uVar13;
		//         uVar26 = uVar26 + (uVar13 << 0x20);
		//       } while (uVar18 >> 0x20 == 0);
		//       iVar24 = (int)uVar25;
		//       uVar18 = 0;
		//       uVar26 = 0;
		//       do {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar23 = *plVar12;
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = (uint)uVar26;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar17 = iVar19 + uVar10;
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar18 = uVar18 + (uVar25 & 0xffffffff) * (ulong)*(uint *)(lVar23 + uVar26 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//         if (uVar11 <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar22 = (uint *)(lVar20 + (long)(int)uVar17 * 4 + 0x20);
		//         uVar2 = *puVar22;
		//         if (uVar11 <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar11 = uVar2 - (int)uVar18;
		//         *puVar22 = uVar11;
		//         uVar18 = uVar18 >> 0x20;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar26 = (ulong)(uVar10 + 1);
		//         if (uVar2 < uVar11) {
		//           uVar18 = uVar18 + 1;
		//         }
		//       } while ((long)uVar26 < (long)(unaff_w19 + 1));
		//       if (uVar18 != 0) {
		//         uVar18 = 0;
		//         uVar25 = 0;
		//         do {
		//           uVar17 = (uint)uVar25;
		//           uVar10 = iVar19 + uVar17;
		//           if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar22 = (uint *)(lVar20 + (long)(int)uVar10 * 4 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar23 = *plVar12;
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar23 + 0x18) <= uVar17) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar18 = uVar18 + *puVar22 + (ulong)*(uint *)(lVar23 + uVar25 * 4 + 0x20);
		//           if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar22 = (uint)uVar18;
		//           uVar25 = (ulong)(uVar17 + 1);
		//           uVar18 = uVar18 >> 0x20;
		//         } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//         iVar24 = iVar24 + -1;
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar23 = *(long *)(lVar9 + 0x18);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= uVar4) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar21 = iVar21 + -1;
		//       *(int *)(lVar23 + (long)(int)uVar4 * 4 + 0x20) = iVar24;
		//       iVar19 = iVar19 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar21);
		//   }
		//   FUN_00a22cdc(lVar9);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar6);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar7 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[4] = lVar9;
		//   if ((lVar6 != 0) && (lVar9 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar12 + 0x40)), lVar9 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[5] = lVar6;
		//   if (iVar1 != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar9 = FUN_00a24cd4(lVar6,iVar1);
		//     plVar12[5] = lVar9;
		//   }
		//   return plVar12;
		// }
	}

	// RVA: 0xA23DAC
	public string get_Name() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$get_Name @ 0xA23DAC
		// // public string get_Name() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23dac(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint in_w8;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   uint uVar15;
		//   ulong in_x9;
		//   ulong uVar16;
		//   ulong in_x10;
		//   int in_w12;
		//   int unaff_w19;
		//   uint uVar17;
		//   long unaff_x20;
		//   ulong uVar18;
		//   int unaff_w21;
		//   int iVar19;
		//   long unaff_x22;
		//   int unaff_w23;
		//   long lVar20;
		//   int iVar21;
		//   uint *puVar22;
		//   long lVar23;
		//   uint unaff_w27;
		//   int iVar24;
		//   ulong uVar25;
		//   ulong uVar26;
		//   undefined1 auVar27 [16];
		//   int iStack000000000000000c;
		//
		//   puVar5 = PTR_DAT_0143a580;
		//   while (((int)in_x10 != 0 &&
		//          (uVar15 = (uint)in_x9, in_x9 = in_x10 & 0xffffffff, (in_w8 & uVar15 >> 1) == 0))) {
		//     in_x10 = in_x9 >> 1;
		//     in_w12 = in_w12 + 1;
		//   }
		//   iStack000000000000000c = in_w12;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = *(int *)(unaff_x22 + 0x10);
		//   auVar27 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar9 = auVar27._0_8_;
		//   FUN_00a22574(lVar9,auVar27._8_8_,(unaff_w21 + 1) - iVar1);
		//   if (((*(byte *)(*(long *)puVar5 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar20 = *(long *)(lVar6 + 0x18);
		//   lVar7 = FUN_00a24a10();
		//   iVar1 = iStack000000000000000c;
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar21 = *(int *)(lVar7 + 0x10);
		//   plVar12 = (long *)(lVar7 + 0x18);
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar15 = iVar21 - 1;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar15) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar23 + (long)(int)uVar15 * 4 + 0x20);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar15 = *(int *)(lVar7 + 0x10) - 2;
		//   iVar21 = (unaff_w27 + 1) - iVar21;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar15) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar21 < 1) {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar15 = *(uint *)(lVar23 + (long)(int)uVar15 * 4 + 0x20);
		//     iVar19 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//       if (uVar10 <= unaff_w27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar10 <= uVar3) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar18 = CONCAT44(*(undefined4 *)(lVar20 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar20 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar25 = 0;
		//       if (uVar13 != 0) {
		//         uVar25 = uVar18 / uVar13;
		//       }
		//       uVar18 = uVar18 - uVar25 * uVar13;
		//       uVar26 = uVar18 << 0x20;
		//       do {
		//         if (uVar25 != 0x100000000) {
		//           if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar20 + 0x18) <= unaff_w27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar14 = uVar26 | *(uint *)(lVar20 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar16 = uVar25 * uVar15;
		//           if (uVar16 < uVar14 || uVar16 - uVar14 == 0) break;
		//         }
		//         uVar25 = uVar25 - 1;
		//         uVar18 = uVar18 + uVar13;
		//         uVar26 = uVar26 + (uVar13 << 0x20);
		//       } while (uVar18 >> 0x20 == 0);
		//       iVar24 = (int)uVar25;
		//       uVar18 = 0;
		//       uVar26 = 0;
		//       do {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar23 = *plVar12;
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = (uint)uVar26;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar17 = iVar19 + uVar10;
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar18 = uVar18 + (uVar25 & 0xffffffff) * (ulong)*(uint *)(lVar23 + uVar26 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//         if (uVar11 <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar22 = (uint *)(lVar20 + (long)(int)uVar17 * 4 + 0x20);
		//         uVar2 = *puVar22;
		//         if (uVar11 <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar11 = uVar2 - (int)uVar18;
		//         *puVar22 = uVar11;
		//         uVar18 = uVar18 >> 0x20;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar26 = (ulong)(uVar10 + 1);
		//         if (uVar2 < uVar11) {
		//           uVar18 = uVar18 + 1;
		//         }
		//       } while ((long)uVar26 < (long)(unaff_w19 + 1));
		//       if (uVar18 != 0) {
		//         uVar18 = 0;
		//         uVar25 = 0;
		//         do {
		//           uVar17 = (uint)uVar25;
		//           uVar10 = iVar19 + uVar17;
		//           if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar22 = (uint *)(lVar20 + (long)(int)uVar10 * 4 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar23 = *plVar12;
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar23 + 0x18) <= uVar17) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar18 = uVar18 + *puVar22 + (ulong)*(uint *)(lVar23 + uVar25 * 4 + 0x20);
		//           if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar22 = (uint)uVar18;
		//           uVar25 = (ulong)(uVar17 + 1);
		//           uVar18 = uVar18 >> 0x20;
		//         } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//         iVar24 = iVar24 + -1;
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar23 = *(long *)(lVar9 + 0x18);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= uVar4) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar21 = iVar21 + -1;
		//       *(int *)(lVar23 + (long)(int)uVar4 * 4 + 0x20) = iVar24;
		//       iVar19 = iVar19 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar21);
		//   }
		//   FUN_00a22cdc(lVar9);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar6);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar7 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[4] = lVar9;
		//   if ((lVar6 != 0) && (lVar9 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar12 + 0x40)), lVar9 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[5] = lVar6;
		//   if (iVar1 != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar9 = FUN_00a24cd4(lVar6,iVar1);
		//     plVar12[5] = lVar9;
		//   }
		//   return plVar12;
		// }
	}

	// RVA: 0xA23DB4
	public string get_Description() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$get_Description @ 0xA23DB4
		// // public string get_Description() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23db4(void)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint in_w8;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   uint uVar16;
		//   ulong in_x10;
		//   uint in_w11;
		//   int in_w12;
		//   int unaff_w19;
		//   uint uVar17;
		//   long unaff_x20;
		//   ulong uVar18;
		//   int unaff_w21;
		//   int iVar19;
		//   long unaff_x22;
		//   int unaff_w23;
		//   long lVar20;
		//   int iVar21;
		//   uint *puVar22;
		//   long lVar23;
		//   uint unaff_w27;
		//   int iVar24;
		//   ulong uVar25;
		//   ulong uVar26;
		//   undefined1 auVar27 [16];
		//   int iStack000000000000000c;
		//
		//   puVar5 = PTR_DAT_0143a580;
		//   while( true ) {
		//     uVar16 = (uint)in_x10;
		//     if (in_w11 != 0) break;
		//     in_x10 = (in_x10 & 0xffffffff) >> 1;
		//     in_w12 = in_w12 + 1;
		//     if ((int)in_x10 == 0) break;
		//     in_w11 = in_w8 & uVar16 >> 1;
		//   }
		//   iStack000000000000000c = in_w12;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = *(int *)(unaff_x22 + 0x10);
		//   auVar27 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar9 = auVar27._0_8_;
		//   FUN_00a22574(lVar9,auVar27._8_8_,(unaff_w21 + 1) - iVar1);
		//   if (((*(byte *)(*(long *)puVar5 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar20 = *(long *)(lVar6 + 0x18);
		//   lVar7 = FUN_00a24a10();
		//   iVar1 = iStack000000000000000c;
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar21 = *(int *)(lVar7 + 0x10);
		//   plVar12 = (long *)(lVar7 + 0x18);
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar16 = iVar21 - 1;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar16) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar23 + (long)(int)uVar16 * 4 + 0x20);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar23 = *plVar12;
		//   if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar16 = *(int *)(lVar7 + 0x10) - 2;
		//   iVar21 = (unaff_w27 + 1) - iVar21;
		//   if (*(uint *)(lVar23 + 0x18) <= uVar16) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar21 < 1) {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar16 = *(uint *)(lVar23 + (long)(int)uVar16 * 4 + 0x20);
		//     iVar19 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//       if (uVar10 <= unaff_w27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar10 <= uVar3) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar18 = CONCAT44(*(undefined4 *)(lVar20 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar20 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar25 = 0;
		//       if (uVar13 != 0) {
		//         uVar25 = uVar18 / uVar13;
		//       }
		//       uVar18 = uVar18 - uVar25 * uVar13;
		//       uVar26 = uVar18 << 0x20;
		//       do {
		//         if (uVar25 != 0x100000000) {
		//           if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar20 + 0x18) <= unaff_w27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar14 = uVar26 | *(uint *)(lVar20 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar15 = uVar25 * uVar16;
		//           if (uVar15 < uVar14 || uVar15 - uVar14 == 0) break;
		//         }
		//         uVar25 = uVar25 - 1;
		//         uVar18 = uVar18 + uVar13;
		//         uVar26 = uVar26 + (uVar13 << 0x20);
		//       } while (uVar18 >> 0x20 == 0);
		//       iVar24 = (int)uVar25;
		//       uVar18 = 0;
		//       uVar26 = 0;
		//       do {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar23 = *plVar12;
		//         if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = (uint)uVar26;
		//         if (*(uint *)(lVar23 + 0x18) <= uVar10) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar17 = iVar19 + uVar10;
		//         if (lVar20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar18 = uVar18 + (uVar25 & 0xffffffff) * (ulong)*(uint *)(lVar23 + uVar26 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar20 + 0x18);
		//         if (uVar11 <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar22 = (uint *)(lVar20 + (long)(int)uVar17 * 4 + 0x20);
		//         uVar2 = *puVar22;
		//         if (uVar11 <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar11 = uVar2 - (int)uVar18;
		//         *puVar22 = uVar11;
		//         uVar18 = uVar18 >> 0x20;
		//         if (*(uint *)(lVar20 + 0x18) <= uVar17) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar26 = (ulong)(uVar10 + 1);
		//         if (uVar2 < uVar11) {
		//           uVar18 = uVar18 + 1;
		//         }
		//       } while ((long)uVar26 < (long)(unaff_w19 + 1));
		//       if (uVar18 != 0) {
		//         uVar18 = 0;
		//         uVar25 = 0;
		//         do {
		//           uVar17 = (uint)uVar25;
		//           uVar10 = iVar19 + uVar17;
		//           if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar22 = (uint *)(lVar20 + (long)(int)uVar10 * 4 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar23 = *plVar12;
		//           if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar23 + 0x18) <= uVar17) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar18 = uVar18 + *puVar22 + (ulong)*(uint *)(lVar23 + uVar25 * 4 + 0x20);
		//           if (*(uint *)(lVar20 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar22 = (uint)uVar18;
		//           uVar25 = (ulong)(uVar17 + 1);
		//           uVar18 = uVar18 >> 0x20;
		//         } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//         iVar24 = iVar24 + -1;
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar23 = *(long *)(lVar9 + 0x18);
		//       if (lVar23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar23 + 0x18) <= uVar4) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar21 = iVar21 + -1;
		//       *(int *)(lVar23 + (long)(int)uVar4 * 4 + 0x20) = iVar24;
		//       iVar19 = iVar19 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar21);
		//   }
		//   FUN_00a22cdc(lVar9);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar6);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar7 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[4] = lVar9;
		//   if ((lVar6 != 0) && (lVar9 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar12 + 0x40)), lVar9 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[5] = lVar6;
		//   if (iVar1 != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar9 = FUN_00a24cd4(lVar6,iVar1);
		//     plVar12[5] = lVar9;
		//   }
		//   return plVar12;
		// }
	}

	// RVA: 0xA23DBC
	public string get_ImageUrl() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$get_ImageUrl @ 0xA23DBC
		// // public string get_ImageUrl() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23dbc(void)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   int in_w12;
		//   int unaff_w19;
		//   uint uVar16;
		//   long unaff_x20;
		//   ulong uVar17;
		//   int unaff_w21;
		//   int iVar18;
		//   long unaff_x22;
		//   int unaff_w23;
		//   long lVar19;
		//   int iVar20;
		//   uint *puVar21;
		//   long lVar22;
		//   uint unaff_w27;
		//   int iVar23;
		//   ulong uVar24;
		//   ulong uVar25;
		//   undefined1 auVar26 [16];
		//   int iStack000000000000000c;
		//
		//   puVar5 = PTR_DAT_0143a580;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar20 = *(int *)(unaff_x22 + 0x10);
		//   iStack000000000000000c = in_w12;
		//   auVar26 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar9 = auVar26._0_8_;
		//   FUN_00a22574(lVar9,auVar26._8_8_,(unaff_w21 + 1) - iVar20);
		//   if (((*(byte *)(*(long *)puVar5 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar19 = *(long *)(lVar6 + 0x18);
		//   lVar7 = FUN_00a24a10();
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar20 = *(int *)(lVar7 + 0x10);
		//   plVar12 = (long *)(lVar7 + 0x18);
		//   lVar22 = *plVar12;
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar20 - 1;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar22 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar22 = *plVar12;
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar7 + 0x10) - 2;
		//   iVar20 = (unaff_w27 + 1) - iVar20;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar20 < 1) {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar22 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar18 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar19 + 0x18);
		//       if (uVar10 <= unaff_w27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar10 <= uVar3) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar17 = CONCAT44(*(undefined4 *)(lVar19 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar19 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar24 = 0;
		//       if (uVar13 != 0) {
		//         uVar24 = uVar17 / uVar13;
		//       }
		//       uVar17 = uVar17 - uVar24 * uVar13;
		//       uVar25 = uVar17 << 0x20;
		//       do {
		//         if (uVar24 != 0x100000000) {
		//           if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar19 + 0x18) <= unaff_w27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar14 = uVar25 | *(uint *)(lVar19 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar15 = uVar24 * uVar2;
		//           if (uVar15 < uVar14 || uVar15 - uVar14 == 0) break;
		//         }
		//         uVar24 = uVar24 - 1;
		//         uVar17 = uVar17 + uVar13;
		//         uVar25 = uVar25 + (uVar13 << 0x20);
		//       } while (uVar17 >> 0x20 == 0);
		//       iVar23 = (int)uVar24;
		//       uVar17 = 0;
		//       uVar25 = 0;
		//       do {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar22 = *plVar12;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = (uint)uVar25;
		//         if (*(uint *)(lVar22 + 0x18) <= uVar10) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar16 = iVar18 + uVar10;
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar17 = uVar17 + (uVar24 & 0xffffffff) * (ulong)*(uint *)(lVar22 + uVar25 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar19 + 0x18);
		//         if (uVar11 <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar21 = (uint *)(lVar19 + (long)(int)uVar16 * 4 + 0x20);
		//         uVar1 = *puVar21;
		//         if (uVar11 <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar11 = uVar1 - (int)uVar17;
		//         *puVar21 = uVar11;
		//         uVar17 = uVar17 >> 0x20;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar25 = (ulong)(uVar10 + 1);
		//         if (uVar1 < uVar11) {
		//           uVar17 = uVar17 + 1;
		//         }
		//       } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//       if (uVar17 != 0) {
		//         uVar17 = 0;
		//         uVar24 = 0;
		//         do {
		//           uVar16 = (uint)uVar24;
		//           uVar10 = iVar18 + uVar16;
		//           if (*(uint *)(lVar19 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar21 = (uint *)(lVar19 + (long)(int)uVar10 * 4 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar22 = *plVar12;
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar22 + 0x18) <= uVar16) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar17 = uVar17 + *puVar21 + (ulong)*(uint *)(lVar22 + uVar24 * 4 + 0x20);
		//           if (*(uint *)(lVar19 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar21 = (uint)uVar17;
		//           uVar24 = (ulong)(uVar16 + 1);
		//           uVar17 = uVar17 >> 0x20;
		//         } while ((long)uVar24 < (long)(unaff_w19 + 1));
		//         iVar23 = iVar23 + -1;
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar22 = *(long *)(lVar9 + 0x18);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= uVar4) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar20 = iVar20 + -1;
		//       *(int *)(lVar22 + (long)(int)uVar4 * 4 + 0x20) = iVar23;
		//       iVar18 = iVar18 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar20);
		//   }
		//   FUN_00a22cdc(lVar9);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar6);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar7 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[4] = lVar9;
		//   if ((lVar6 != 0) && (lVar9 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar12 + 0x40)), lVar9 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[5] = lVar6;
		//   if (iStack000000000000000c != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar9 = FUN_00a24cd4(lVar6,iStack000000000000000c);
		//     plVar12[5] = lVar9;
		//   }
		//   return plVar12;
		// }
	}

	// RVA: 0xA23DC4
	public ulong get_CurrentCount() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$get_CurrentCount @ 0xA23DC4
		// // public ulong get_CurrentCount() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23dc4(void)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   int unaff_w19;
		//   uint uVar16;
		//   long unaff_x20;
		//   ulong uVar17;
		//   int unaff_w21;
		//   int iVar18;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w24;
		//   long lVar19;
		//   int iVar20;
		//   uint *puVar21;
		//   long lVar22;
		//   uint unaff_w27;
		//   int iVar23;
		//   ulong uVar24;
		//   ulong uVar25;
		//   undefined1 auVar26 [16];
		//   undefined8 in_stack_00000008;
		//
		//   puVar5 = PTR_DAT_0143a580;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar20 = *(int *)(unaff_x22 + 0x10);
		//   auVar26 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar9 = auVar26._0_8_;
		//   FUN_00a22574(lVar9,auVar26._8_8_,(unaff_w24 + 1) - iVar20);
		//   if (((*(byte *)(*(long *)puVar5 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar19 = *(long *)(lVar6 + 0x18);
		//   lVar7 = FUN_00a24a10();
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar20 = *(int *)(lVar7 + 0x10);
		//   plVar12 = (long *)(lVar7 + 0x18);
		//   lVar22 = *plVar12;
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar20 - 1;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar22 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar22 = *plVar12;
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar7 + 0x10) - 2;
		//   iVar20 = (unaff_w27 + 1) - iVar20;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar20 < 1) {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar22 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar18 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar19 + 0x18);
		//       if (uVar10 <= unaff_w27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar10 <= uVar3) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar17 = CONCAT44(*(undefined4 *)(lVar19 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar19 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar24 = 0;
		//       if (uVar13 != 0) {
		//         uVar24 = uVar17 / uVar13;
		//       }
		//       uVar17 = uVar17 - uVar24 * uVar13;
		//       uVar25 = uVar17 << 0x20;
		//       do {
		//         if (uVar24 != 0x100000000) {
		//           if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar19 + 0x18) <= unaff_w27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar14 = uVar25 | *(uint *)(lVar19 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar15 = uVar24 * uVar2;
		//           if (uVar15 < uVar14 || uVar15 - uVar14 == 0) break;
		//         }
		//         uVar24 = uVar24 - 1;
		//         uVar17 = uVar17 + uVar13;
		//         uVar25 = uVar25 + (uVar13 << 0x20);
		//       } while (uVar17 >> 0x20 == 0);
		//       iVar23 = (int)uVar24;
		//       uVar17 = 0;
		//       uVar25 = 0;
		//       do {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar22 = *plVar12;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = (uint)uVar25;
		//         if (*(uint *)(lVar22 + 0x18) <= uVar10) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar16 = iVar18 + uVar10;
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar17 = uVar17 + (uVar24 & 0xffffffff) * (ulong)*(uint *)(lVar22 + uVar25 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar19 + 0x18);
		//         if (uVar11 <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar21 = (uint *)(lVar19 + (long)(int)uVar16 * 4 + 0x20);
		//         uVar1 = *puVar21;
		//         if (uVar11 <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar11 = uVar1 - (int)uVar17;
		//         *puVar21 = uVar11;
		//         uVar17 = uVar17 >> 0x20;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar25 = (ulong)(uVar10 + 1);
		//         if (uVar1 < uVar11) {
		//           uVar17 = uVar17 + 1;
		//         }
		//       } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//       if (uVar17 != 0) {
		//         uVar17 = 0;
		//         uVar24 = 0;
		//         do {
		//           uVar16 = (uint)uVar24;
		//           uVar10 = iVar18 + uVar16;
		//           if (*(uint *)(lVar19 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar21 = (uint *)(lVar19 + (long)(int)uVar10 * 4 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar22 = *plVar12;
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar22 + 0x18) <= uVar16) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar17 = uVar17 + *puVar21 + (ulong)*(uint *)(lVar22 + uVar24 * 4 + 0x20);
		//           if (*(uint *)(lVar19 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar21 = (uint)uVar17;
		//           uVar24 = (ulong)(uVar16 + 1);
		//           uVar17 = uVar17 >> 0x20;
		//         } while ((long)uVar24 < (long)(unaff_w19 + 1));
		//         iVar23 = iVar23 + -1;
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar22 = *(long *)(lVar9 + 0x18);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= uVar4) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar20 = iVar20 + -1;
		//       *(int *)(lVar22 + (long)(int)uVar4 * 4 + 0x20) = iVar23;
		//       iVar18 = iVar18 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar20);
		//   }
		//   FUN_00a22cdc(lVar9);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar6);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar7 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[4] = lVar9;
		//   if ((lVar6 != 0) && (lVar9 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar12 + 0x40)), lVar9 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[5] = lVar6;
		//   if (in_stack_00000008._4_4_ != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar9 = FUN_00a24cd4(lVar6,in_stack_00000008._4_4_);
		//     plVar12[5] = lVar9;
		//   }
		//   return plVar12;
		// }
	}

	// RVA: 0xA23DCC
	public EventVisibility get_Visibility() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Event$$get_Visibility @ 0xA23DCC
		// // public EventVisibility get_Visibility() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a242fc) */
		//
		// long * FUN_00a23dcc(void)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   undefined *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   int unaff_w19;
		//   uint uVar16;
		//   ulong uVar17;
		//   int unaff_w21;
		//   int iVar18;
		//   long unaff_x22;
		//   int unaff_w23;
		//   int unaff_w24;
		//   long lVar19;
		//   int iVar20;
		//   uint *puVar21;
		//   long lVar22;
		//   uint unaff_w27;
		//   int iVar23;
		//   ulong uVar24;
		//   ulong uVar25;
		//   undefined1 auVar26 [16];
		//   undefined8 in_stack_00000008;
		//
		//   puVar5 = PTR_DAT_0143a580;
		//   iVar20 = *(int *)(unaff_x22 + 0x10);
		//   auVar26 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//   lVar9 = auVar26._0_8_;
		//   FUN_00a22574(lVar9,auVar26._8_8_,(unaff_w24 + 1) - iVar20);
		//   if (((*(byte *)(*(long *)puVar5 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00a24a10();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar19 = *(long *)(lVar6 + 0x18);
		//   lVar7 = FUN_00a24a10();
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar20 = *(int *)(lVar7 + 0x10);
		//   plVar12 = (long *)(lVar7 + 0x18);
		//   lVar22 = *plVar12;
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = iVar20 - 1;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   uVar13 = (ulong)*(uint *)(lVar22 + (long)(int)uVar2 * 4 + 0x20);
		//   if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar22 = *plVar12;
		//   if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(int *)(lVar7 + 0x10) - 2;
		//   iVar20 = (unaff_w27 + 1) - iVar20;
		//   if (*(uint *)(lVar22 + 0x18) <= uVar2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (iVar20 < 1) {
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     uVar2 = *(uint *)(lVar22 + (long)(int)uVar2 * 4 + 0x20);
		//     iVar18 = unaff_w27 - unaff_w19;
		//     uVar4 = unaff_w21 - unaff_w23;
		//     do {
		//       if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (uint)*(undefined8 *)(lVar19 + 0x18);
		//       if (uVar10 <= unaff_w27) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar3 = unaff_w27 - 1;
		//       if (uVar10 <= uVar3) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       uVar17 = CONCAT44(*(undefined4 *)(lVar19 + (long)(int)unaff_w27 * 4 + 0x20),
		//                         *(undefined4 *)(lVar19 + 0x20 + (long)(int)uVar3 * 4));
		//       uVar24 = 0;
		//       if (uVar13 != 0) {
		//         uVar24 = uVar17 / uVar13;
		//       }
		//       uVar17 = uVar17 - uVar24 * uVar13;
		//       uVar25 = uVar17 << 0x20;
		//       do {
		//         if (uVar24 != 0x100000000) {
		//           if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar19 + 0x18) <= unaff_w27 - 2) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar14 = uVar25 | *(uint *)(lVar19 + 0x20 + (long)(int)(unaff_w27 - 2) * 4);
		//           uVar15 = uVar24 * uVar2;
		//           if (uVar15 < uVar14 || uVar15 - uVar14 == 0) break;
		//         }
		//         uVar24 = uVar24 - 1;
		//         uVar17 = uVar17 + uVar13;
		//         uVar25 = uVar25 + (uVar13 << 0x20);
		//       } while (uVar17 >> 0x20 == 0);
		//       iVar23 = (int)uVar24;
		//       uVar17 = 0;
		//       uVar25 = 0;
		//       do {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar22 = *plVar12;
		//         if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar10 = (uint)uVar25;
		//         if (*(uint *)(lVar22 + 0x18) <= uVar10) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar16 = iVar18 + uVar10;
		//         if (lVar19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar17 = uVar17 + (uVar24 & 0xffffffff) * (ulong)*(uint *)(lVar22 + uVar25 * 4 + 0x20);
		//         uVar11 = (uint)*(undefined8 *)(lVar19 + 0x18);
		//         if (uVar11 <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         puVar21 = (uint *)(lVar19 + (long)(int)uVar16 * 4 + 0x20);
		//         uVar1 = *puVar21;
		//         if (uVar11 <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar11 = uVar1 - (int)uVar17;
		//         *puVar21 = uVar11;
		//         uVar17 = uVar17 >> 0x20;
		//         if (*(uint *)(lVar19 + 0x18) <= uVar16) {
		//           uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         uVar25 = (ulong)(uVar10 + 1);
		//         if (uVar1 < uVar11) {
		//           uVar17 = uVar17 + 1;
		//         }
		//       } while ((long)uVar25 < (long)(unaff_w19 + 1));
		//       if (uVar17 != 0) {
		//         uVar17 = 0;
		//         uVar24 = 0;
		//         do {
		//           uVar16 = (uint)uVar24;
		//           uVar10 = iVar18 + uVar16;
		//           if (*(uint *)(lVar19 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           puVar21 = (uint *)(lVar19 + (long)(int)uVar10 * 4 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar22 = *plVar12;
		//           if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar22 + 0x18) <= uVar16) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           uVar17 = uVar17 + *puVar21 + (ulong)*(uint *)(lVar22 + uVar24 * 4 + 0x20);
		//           if (*(uint *)(lVar19 + 0x18) <= uVar10) {
		//             uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar8,0,0);
		//           }
		//           *puVar21 = (uint)uVar17;
		//           uVar24 = (ulong)(uVar16 + 1);
		//           uVar17 = uVar17 >> 0x20;
		//         } while ((long)uVar24 < (long)(unaff_w19 + 1));
		//         iVar23 = iVar23 + -1;
		//       }
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar22 = *(long *)(lVar9 + 0x18);
		//       if (lVar22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar22 + 0x18) <= uVar4) {
		//         uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       iVar20 = iVar20 + -1;
		//       *(int *)(lVar22 + (long)(int)uVar4 * 4 + 0x20) = iVar23;
		//       iVar18 = iVar18 + -1;
		//       unaff_w27 = uVar3;
		//       uVar4 = uVar4 - 1;
		//     } while (0 < iVar20);
		//   }
		//   FUN_00a22cdc(lVar9);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00a22cdc(lVar6);
		//   plVar12 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01431290,2);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar7 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar12 + 0x40));
		//   if (lVar7 == 0) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar12[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[4] = lVar9;
		//   if ((lVar6 != 0) && (lVar9 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar12 + 0x40)), lVar9 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar12 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar12[5] = lVar6;
		//   if (in_stack_00000008._4_4_ != 0) {
		//     if (*(uint *)(plVar12 + 3) < 2) {
		//       uVar8 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0143a580 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0143a580 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar9 = FUN_00a24cd4(lVar6,in_stack_00000008._4_4_);
		//     plVar12[5] = lVar9;
		//   }
		//   return plVar12;
		// }
	}
}
}
