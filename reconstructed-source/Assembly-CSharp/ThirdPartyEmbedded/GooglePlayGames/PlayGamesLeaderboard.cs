// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3972 | Namespace: GooglePlayGames | Type: PlayGamesLeaderboard
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
public class PlayGamesLeaderboard : ILeaderboard
{
	// Fields
	private string mId; // 0x10
	private UserScope mUserScope; // 0x18
	private Range mRange; // 0x1C
	private TimeScope mTimeScope; // 0x24
	private string[] mFilteredUserIds; // 0x28
	private bool mLoading; // 0x30
	private IScore mLocalUserScore; // 0x38
	private uint mMaxRange; // 0x40
	private List<PlayGamesScore> mScoreList; // 0x48
	private string mTitle; // 0x50

	// Properties
	public bool loading { get; set; }
	public string id { get; set; }
	public UserScope userScope { get; set; }
	public Range range { get; set; }
	public TimeScope timeScope { get; set; }
	public IScore localUserScore { get; }
	public uint maxRange { get; }
	public IScore[] scores { get; }
	public string title { get; }
	public int ScoreCount { get; }

	// Methods

	// RVA: 0x6E3B78
	public void .ctor(string id) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$.ctor @ 0x6E3B78
		// // public void .ctor(string id) { }
		//
		// void FUN_006e3b78(undefined1 param_1 [16],ulong param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   bool in_ZR;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   int iVar8;
		//   long lVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   long *plVar12;
		//   int in_w8;
		//   long *unaff_x19;
		//   float fVar13;
		//   float fVar14;
		//   float fVar15;
		//   float fVar16;
		//   float fVar17;
		//   float fVar18;
		//   ulong uVar19;
		//   ulong uVar20;
		//   undefined8 uVar21;
		//   undefined8 uVar22;
		//   ulong uVar23;
		//   undefined4 uVar24;
		//   undefined4 uVar25;
		//   undefined4 uVar26;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (in_ZR) {
		//     lVar9 = FUN_006dad48();
		//     if (lVar9 == 0) {
		//       lVar9 = (**(code **)(*unaff_x19 + 0x188))();
		//     }
		//     lVar10 = FUN_00c2a1dc();
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00baf96c(lVar10,0);
		//     puVar3 = PTR_DAT_01461608;
		//     puVar4 = PTR_DAT_01459ec8;
		//     iVar6 = 0;
		//     uVar19 = (ulong)DAT_00f04a8c;
		//     fVar15 = DAT_00f049c8;
		//     while( true ) {
		//       lVar10 = FUN_00c2a1dc();
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (iVar5 <= iVar6) break;
		//       lVar10 = FUN_00bafc40(lVar10,iVar6,0);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar12 = (long *)FUN_00880360(lVar10,*(undefined8 *)puVar4);
		//       if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar20 = (**(code **)(*plVar12 + 0x1b8))(plVar12,*(undefined8 *)(*plVar12 + 0x1c0));
		//       uVar24 = (undefined4)param_2;
		//       uVar23 = uVar19;
		//       if ((uVar20 & 1) != 0) {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = (float)uVar24;
		//         uVar21 = FUN_00ba3280(&stack0x00000010,0);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         fVar14 = (float)FUN_00940f44(uVar21,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar15;
		//         fVar18 = (float)FUN_00ba3280(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar15;
		//         fVar15 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//         uVar23 = FUN_00940ef4(fVar18 + fVar15,0);
		//         param_2 = uVar19;
		//         fVar15 = fVar14;
		//       }
		//       iVar6 = iVar6 + 1;
		//       uVar19 = uVar23;
		//     }
		//     iVar6 = FUN_00baf96c(lVar10,0);
		//     puVar3 = PTR_DAT_01440690;
		//     uVar26 = (undefined4)param_4;
		//     uVar25 = (undefined4)param_3;
		//     uVar24 = (undefined4)param_2;
		//     if (0 < iVar6) {
		//       iVar5 = 0;
		//       do {
		//         uVar25 = (undefined4)param_4;
		//         uVar24 = (undefined4)param_3;
		//         fVar14 = (float)param_2;
		//         lVar10 = FUN_00c2a1dc();
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         lVar10 = FUN_00bafc40(lVar10,iVar5,0);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         plVar12 = (long *)FUN_00880360(lVar10,*(undefined8 *)puVar4);
		//         if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//           plVar1 = (long *)0x0;
		//         }
		//         else {
		//           bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//           if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//           plVar1 = unaff_x19;
		//           if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//             plVar1 = (long *)0x0;
		//           }
		//         }
		//         if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         fStack0000000000000014 = fVar14;
		//         uStack0000000000000018 = uVar24;
		//         uStack000000000000001c = uVar25;
		//         fVar18 = (float)FUN_00ba3280(&stack0x00000010,0);
		//         if (plVar1 == (long *)0x0) {
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = FUN_0071e644(lVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar7 = FUN_00ba3b7c(lVar10,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           fVar13 = (float)FUN_00ba3290(&stack0x00000010,0);
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = FUN_0071e644(lVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar8 = FUN_00ba3c54(lVar10,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar21 = FUN_00ba33bc(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar22 = FUN_00ba33cc(&stack0x00000010,0);
		//           fVar18 = (fVar18 - fVar15) + (float)iVar7;
		//           uVar23 = (ulong)(uint)(fVar13 + (float)iVar8);
		//         }
		//         else {
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar23 = FUN_00ba3290(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar21 = FUN_00ba33bc(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar22 = FUN_00ba33cc(&stack0x00000010,0);
		//           fVar18 = fVar18 - fVar15;
		//         }
		//         FUN_00ba323c(fVar18,uVar23,uVar21,uVar22);
		//         param_2 = 0;
		//         param_3 = 0;
		//         param_4 = 0;
		//         (**(code **)(*plVar12 + 1000))(0,plVar12,*(undefined8 *)(*plVar12 + 0x3f0));
		//         uVar26 = (undefined4)param_4;
		//         uVar25 = (undefined4)param_3;
		//         uVar24 = (undefined4)param_2;
		//         iVar5 = iVar5 + 1;
		//       } while (iVar6 != iVar5);
		//     }
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar22 = FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar21 = FUN_00ba3290(&stack0x00000010,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar9,0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_00ba3b7c(lVar10,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644(lVar9,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00ba3be8(lVar9,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar23 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar19 = (ulong)(uint)(((float)uVar19 - fVar15) + (float)iVar6 + (float)iVar5);
		//   }
		//   else if (in_w8 == 1) {
		//     lVar9 = FUN_006dad48();
		//     if (lVar9 == 0) {
		//       lVar9 = (**(code **)(*unaff_x19 + 0x188))();
		//     }
		//     lVar10 = FUN_00c2a1dc();
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00baf96c(lVar10,0);
		//     puVar3 = PTR_DAT_01461608;
		//     puVar4 = PTR_DAT_01459ec8;
		//     iVar6 = 0;
		//     uVar23 = (ulong)DAT_00f04a8c;
		//     fVar15 = DAT_00f049c8;
		//     while( true ) {
		//       lVar10 = FUN_00c2a1dc();
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (iVar5 <= iVar6) break;
		//       lVar10 = FUN_00bafc40(lVar10,iVar6,0);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar12 = (long *)FUN_00880360(lVar10,*(undefined8 *)puVar4);
		//       if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar20 = (**(code **)(*plVar12 + 0x1b8))(plVar12,*(undefined8 *)(*plVar12 + 0x1c0));
		//       uVar24 = (undefined4)param_2;
		//       uVar19 = uVar23;
		//       if ((uVar20 & 1) != 0) {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = (float)uVar24;
		//         uVar21 = FUN_00ba3290(&stack0x00000010,0);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         fVar14 = (float)FUN_00940f44(uVar21,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar15;
		//         fVar18 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar15;
		//         fVar15 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         uVar19 = FUN_00940ef4(fVar18 + fVar15,0);
		//         param_2 = uVar23;
		//         fVar15 = fVar14;
		//       }
		//       iVar6 = iVar6 + 1;
		//       uVar23 = uVar19;
		//     }
		//     iVar6 = FUN_00baf96c(lVar10,0);
		//     puVar3 = PTR_DAT_01440690;
		//     uVar26 = (undefined4)param_4;
		//     uVar25 = (undefined4)param_3;
		//     uVar24 = (undefined4)param_2;
		//     if (0 < iVar6) {
		//       iVar5 = 0;
		//       do {
		//         uVar25 = (undefined4)param_4;
		//         uVar24 = (undefined4)param_3;
		//         fVar14 = (float)param_2;
		//         lVar10 = FUN_00c2a1dc();
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         lVar10 = FUN_00bafc40(lVar10,iVar5,0);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         plVar12 = (long *)FUN_00880360(lVar10,*(undefined8 *)puVar4);
		//         if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//           plVar1 = (long *)0x0;
		//         }
		//         else {
		//           bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//           if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//           plVar1 = unaff_x19;
		//           if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//             plVar1 = (long *)0x0;
		//           }
		//         }
		//         if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         fStack0000000000000014 = fVar14;
		//         uStack0000000000000018 = uVar24;
		//         uStack000000000000001c = uVar25;
		//         uVar19 = FUN_00ba3280(&stack0x00000010,0);
		//         if (plVar1 == (long *)0x0) {
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = FUN_0071e644(lVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar7 = FUN_00ba3b7c(lVar10,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           fVar18 = (float)FUN_00ba3290(&stack0x00000010,0);
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = FUN_0071e644(lVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar8 = FUN_00ba3c54(lVar10,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar21 = FUN_00ba33bc(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar22 = FUN_00ba33cc(&stack0x00000010,0);
		//           uVar19 = (ulong)(uint)((float)uVar19 + (float)iVar7);
		//           fVar18 = (fVar18 - fVar15) + (float)iVar8;
		//         }
		//         else {
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           fVar18 = (float)FUN_00ba3290(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar21 = FUN_00ba33bc(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar14;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar22 = FUN_00ba33cc(&stack0x00000010,0);
		//           fVar18 = fVar18 - fVar15;
		//         }
		//         FUN_00ba323c(uVar19,fVar18,uVar21,uVar22);
		//         param_2 = 0;
		//         param_3 = 0;
		//         param_4 = 0;
		//         (**(code **)(*plVar12 + 1000))(0,plVar12,*(undefined8 *)(*plVar12 + 0x3f0));
		//         uVar26 = (undefined4)param_4;
		//         uVar25 = (undefined4)param_3;
		//         uVar24 = (undefined4)param_2;
		//         iVar5 = iVar5 + 1;
		//       } while (iVar6 != iVar5);
		//     }
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar22 = FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar21 = FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar19 = FUN_00ba33bc(&stack0x00000010,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar9,0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_00ba3c54(lVar10,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644(lVar9,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00ba3cc0(lVar9,0);
		//     uVar23 = (ulong)(uint)(((float)uVar23 - fVar15) + (float)iVar6 + (float)iVar5);
		//   }
		//   else {
		//     if (in_w8 != 0) {
		//       return;
		//     }
		//     lVar9 = FUN_006dad48();
		//     if (lVar9 == 0) {
		//       lVar9 = (**(code **)(*unaff_x19 + 0x188))();
		//     }
		//     lVar10 = FUN_00c2a1dc();
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00baf96c(lVar10,0);
		//     puVar3 = PTR_DAT_01461608;
		//     puVar4 = PTR_DAT_01459ec8;
		//     uVar19 = (ulong)DAT_00f04a8c;
		//     iVar6 = 0;
		//     uVar23 = uVar19;
		//     fVar15 = DAT_00f049c8;
		//     fVar14 = DAT_00f049c8;
		//     while( true ) {
		//       fVar18 = (float)uVar19;
		//       lVar10 = FUN_00c2a1dc();
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (iVar5 <= iVar6) break;
		//       lVar10 = FUN_00bafc40(lVar10,iVar6,0);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar12 = (long *)FUN_00880360(lVar10,*(undefined8 *)puVar4);
		//       if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar11 = (**(code **)(*plVar12 + 0x1b8))(plVar12,*(undefined8 *)(*plVar12 + 0x1c0));
		//       uVar24 = (undefined4)param_2;
		//       uVar20 = uVar23;
		//       if ((uVar11 & 1) != 0) {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = (float)uVar24;
		//         uVar21 = FUN_00ba3280(&stack0x00000010,0);
		//         if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         fVar13 = (float)FUN_00940f44(uVar21,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar14;
		//         FUN_00ba3290(&stack0x00000010,0);
		//         fVar16 = (float)FUN_00940f44(0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar15;
		//         fVar14 = (float)FUN_00ba3280(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar15;
		//         fVar15 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//         uVar19 = FUN_00940ef4(fVar14 + fVar15,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar18;
		//         fVar15 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         uStack0000000000000018 = (undefined4)param_3;
		//         uStack000000000000001c = (undefined4)param_4;
		//         fStack0000000000000014 = fVar18;
		//         fVar14 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//         uVar20 = FUN_00940ef4(fVar15 + fVar14,0);
		//         param_2 = uVar23;
		//         fVar14 = fVar13;
		//         fVar15 = fVar16;
		//       }
		//       iVar6 = iVar6 + 1;
		//       uVar23 = uVar20;
		//     }
		//     iVar6 = FUN_00baf96c(lVar10,0);
		//     puVar3 = PTR_DAT_01440690;
		//     uVar26 = (undefined4)param_4;
		//     uVar25 = (undefined4)param_3;
		//     uVar24 = (undefined4)param_2;
		//     if (0 < iVar6) {
		//       iVar5 = 0;
		//       do {
		//         uVar25 = (undefined4)param_4;
		//         uVar24 = (undefined4)param_3;
		//         fVar13 = (float)param_2;
		//         lVar10 = FUN_00c2a1dc();
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         lVar10 = FUN_00bafc40(lVar10,iVar5,0);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         plVar12 = (long *)FUN_00880360(lVar10,*(undefined8 *)puVar4);
		//         if (unaff_x19 == (long *)0x0) {
		// LAB_006e3e70:
		//           plVar1 = (long *)0x0;
		//         }
		//         else {
		//           bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//           if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e3e70;
		//           plVar1 = unaff_x19;
		//           if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//             plVar1 = (long *)0x0;
		//           }
		//         }
		//         if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//         fStack0000000000000014 = fVar13;
		//         uStack0000000000000018 = uVar24;
		//         uStack000000000000001c = uVar25;
		//         fVar16 = (float)FUN_00ba3280(&stack0x00000010,0);
		//         if (plVar1 == (long *)0x0) {
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = FUN_0071e644(lVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar7 = FUN_00ba3b7c(lVar10,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar13;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           fVar17 = (float)FUN_00ba3290(&stack0x00000010,0);
		//           if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = FUN_0071e644(lVar9,0);
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar8 = FUN_00ba3c54(lVar10,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar13;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar21 = FUN_00ba33bc(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar13;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar22 = FUN_00ba33cc(&stack0x00000010,0);
		//           fVar16 = (fVar16 - fVar14) + (float)iVar7;
		//           fVar17 = (fVar17 - fVar15) + (float)iVar8;
		//         }
		//         else {
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar13;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           fVar17 = (float)FUN_00ba3290(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar13;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar21 = FUN_00ba33bc(&stack0x00000010,0);
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar12 + 0x3d8))(plVar12,*(undefined8 *)(*plVar12 + 0x3e0));
		//           fStack0000000000000014 = fVar13;
		//           uStack0000000000000018 = uVar24;
		//           uStack000000000000001c = uVar25;
		//           uVar22 = FUN_00ba33cc(&stack0x00000010,0);
		//           fVar16 = fVar16 - fVar14;
		//           fVar17 = fVar17 - fVar15;
		//         }
		//         FUN_00ba323c(fVar16,fVar17,uVar21,uVar22);
		//         param_2 = 0;
		//         param_3 = 0;
		//         param_4 = 0;
		//         (**(code **)(*plVar12 + 1000))(0,plVar12,*(undefined8 *)(*plVar12 + 0x3f0));
		//         uVar26 = (undefined4)param_4;
		//         uVar25 = (undefined4)param_3;
		//         uVar24 = (undefined4)param_2;
		//         iVar5 = iVar5 + 1;
		//       } while (iVar6 != iVar5);
		//     }
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar22 = FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar24;
		//     uStack0000000000000018 = uVar25;
		//     uStack000000000000001c = uVar26;
		//     uVar21 = FUN_00ba3290(&stack0x00000010,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar9,0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_00ba3b7c(lVar10,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar9,0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00ba3be8(lVar10,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar9,0);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar7 = FUN_00ba3c54(lVar10,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644(lVar9,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar8 = FUN_00ba3cc0(lVar9,0);
		//     uVar19 = (ulong)(uint)((fVar18 - fVar14) + (float)iVar6 + (float)iVar5);
		//     uVar23 = (ulong)(uint)(((float)uVar23 - fVar15) + (float)iVar7 + (float)iVar8);
		//   }
		//   FUN_00ba323c(uVar22,uVar21,uVar19,uVar23);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6E3BFC
	public void SetUserFilter(string[] userIDs) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$SetUserFilter @ 0x6E3BFC
		// // public void SetUserFilter(string[] userIDs) { }
		//
		// void FUN_006e3bfc(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   long *plVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//   float fVar15;
		//   undefined8 uVar16;
		//   undefined8 uVar17;
		//   undefined4 uVar18;
		//   undefined4 uVar19;
		//   undefined4 uVar20;
		//   undefined8 unaff_d8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   fVar12 = unaff_s9;
		//   while( true ) {
		//     lVar9 = FUN_00c2a1dc();
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (unaff_w21 <= unaff_w22) break;
		//     lVar9 = FUN_00bafc40(lVar9,unaff_w22,0);
		//     if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     plVar10 = (long *)FUN_00880360(lVar9,*unaff_x26);
		//     if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar8 = (**(code **)(*plVar10 + 0x1b8))(plVar10,*(undefined8 *)(*plVar10 + 0x1c0));
		//     uVar18 = (undefined4)param_2;
		//     uVar16 = unaff_d8;
		//     if ((uVar8 & 1) != 0) {
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = (float)uVar18;
		//       uVar16 = FUN_00ba3280(&stack0x00000010,0);
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar11 = (float)FUN_00940f44(uVar16,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       FUN_00ba3290(&stack0x00000010,0);
		//       fVar14 = (float)FUN_00940f44(0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = fVar12;
		//       fVar15 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = fVar12;
		//       fVar12 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//       fVar15 = (float)FUN_00940ef4(fVar15 + fVar12,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s10;
		//       fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s10;
		//       fVar13 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       uVar16 = FUN_00940ef4(fVar12 + fVar13,0);
		//       param_2 = unaff_d8;
		//       unaff_s9 = fVar11;
		//       fVar12 = fVar14;
		//       unaff_s10 = fVar15;
		//     }
		//     unaff_w22 = unaff_w22 + 1;
		//     unaff_d8 = uVar16;
		//   }
		//   iVar4 = FUN_00baf96c(lVar9,0);
		//   puVar3 = PTR_DAT_01440690;
		//   uVar20 = (undefined4)param_4;
		//   uVar19 = (undefined4)param_3;
		//   uVar18 = (undefined4)param_2;
		//   if (0 < iVar4) {
		//     iVar5 = 0;
		//     do {
		//       uVar19 = (undefined4)param_4;
		//       uVar18 = (undefined4)param_3;
		//       fVar11 = (float)param_2;
		//       lVar9 = FUN_00c2a1dc();
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = FUN_00bafc40(lVar9,iVar5,0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar10 = (long *)FUN_00880360(lVar9,*unaff_x26);
		//       if (unaff_x19 == (long *)0x0) {
		// LAB_006e3e70:
		//         plVar1 = (long *)0x0;
		//       }
		//       else {
		//         bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//         if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e3e70;
		//         plVar1 = unaff_x19;
		//         if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//           plVar1 = (long *)0x0;
		//         }
		//       }
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//       fStack0000000000000014 = fVar11;
		//       uStack0000000000000018 = uVar18;
		//       uStack000000000000001c = uVar19;
		//       fVar14 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       if (plVar1 == (long *)0x0) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar9 = FUN_0071e644();
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar6 = FUN_00ba3b7c(lVar9,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar18;
		//         uStack000000000000001c = uVar19;
		//         fVar15 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar9 = FUN_0071e644();
		//         if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = FUN_00ba3c54(lVar9,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar18;
		//         uStack000000000000001c = uVar19;
		//         uVar16 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar18;
		//         uStack000000000000001c = uVar19;
		//         uVar17 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar14 = (fVar14 - unaff_s9) + (float)iVar6;
		//         fVar15 = (fVar15 - fVar12) + (float)iVar7;
		//       }
		//       else {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar18;
		//         uStack000000000000001c = uVar19;
		//         fVar15 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar18;
		//         uStack000000000000001c = uVar19;
		//         uVar16 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar10 + 0x3d8))(plVar10,*(undefined8 *)(*plVar10 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar18;
		//         uStack000000000000001c = uVar19;
		//         uVar17 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar14 = fVar14 - unaff_s9;
		//         fVar15 = fVar15 - fVar12;
		//       }
		//       FUN_00ba323c(fVar14,fVar15,uVar16,uVar17);
		//       param_2 = 0;
		//       param_3 = 0;
		//       param_4 = 0;
		//       (**(code **)(*plVar10 + 1000))(0,plVar10,*(undefined8 *)(*plVar10 + 0x3f0));
		//       uVar20 = (undefined4)param_4;
		//       uVar19 = (undefined4)param_3;
		//       uVar18 = (undefined4)param_2;
		//       iVar5 = iVar5 + 1;
		//     } while (iVar4 != iVar5);
		//   }
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar18;
		//   uStack0000000000000018 = uVar19;
		//   uStack000000000000001c = uVar20;
		//   uVar16 = FUN_00ba3280(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar18;
		//   uStack0000000000000018 = uVar19;
		//   uStack000000000000001c = uVar20;
		//   uVar17 = FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = FUN_0071e644();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3b7c(lVar9,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = FUN_0071e644();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = FUN_00ba3be8(lVar9,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = FUN_0071e644();
		//   if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar6 = FUN_00ba3c54(lVar9,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = FUN_0071e644();
		//   if (lVar9 != 0) {
		//     iVar7 = FUN_00ba3cc0(lVar9,0);
		//     FUN_00ba323c(uVar16,uVar17,(unaff_s10 - unaff_s9) + (float)iVar4 + (float)iVar5,
		//                  ((float)unaff_d8 - fVar12) + (float)iVar6 + (float)iVar7);
		//     (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E3C04
	public void LoadScores(Action<bool> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$LoadScores @ 0x6E3C04
		// // public void LoadScores(Action<bool> callback) { }
		//
		// void FUN_006e3c04(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long param_5)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   long lVar8;
		//   long *plVar9;
		//   ulong uVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//   float fVar15;
		//   undefined8 uVar16;
		//   undefined8 uVar17;
		//   undefined8 uVar18;
		//   undefined4 uVar19;
		//   undefined4 uVar20;
		//   undefined4 uVar21;
		//   undefined8 unaff_d8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   do {
		//     lVar8 = FUN_00bafc40(param_5,unaff_w22,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//     if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar10 = (**(code **)(*plVar9 + 0x1b8))(plVar9,*(undefined8 *)(*plVar9 + 0x1c0));
		//     uVar19 = (undefined4)param_2;
		//     uVar16 = unaff_d8;
		//     if ((uVar10 & 1) != 0) {
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = (float)uVar19;
		//       uVar16 = FUN_00ba3280(&stack0x00000010,0);
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar11 = (float)FUN_00940f44(uVar16,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s11;
		//       FUN_00ba3290(&stack0x00000010,0);
		//       fVar12 = (float)FUN_00940f44(0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar13 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar14 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//       fVar13 = (float)FUN_00940ef4(fVar13 + fVar14,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s10;
		//       fVar14 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s10;
		//       fVar15 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       uVar16 = FUN_00940ef4(fVar14 + fVar15,0);
		//       param_2 = unaff_d8;
		//       unaff_s11 = fVar11;
		//       unaff_s9 = fVar12;
		//       unaff_s10 = fVar13;
		//     }
		//     unaff_w22 = unaff_w22 + 1;
		//     param_5 = FUN_00c2a1dc();
		//     if (param_5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_d8 = uVar16;
		//   } while (unaff_w22 < unaff_w21);
		//   iVar4 = FUN_00baf96c(param_5,0);
		//   puVar3 = PTR_DAT_01440690;
		//   uVar21 = (undefined4)param_4;
		//   uVar20 = (undefined4)param_3;
		//   uVar19 = (undefined4)param_2;
		//   if (0 < iVar4) {
		//     iVar5 = 0;
		//     do {
		//       uVar20 = (undefined4)param_4;
		//       uVar19 = (undefined4)param_3;
		//       fVar11 = (float)param_2;
		//       lVar8 = FUN_00c2a1dc();
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_00bafc40(lVar8,iVar5,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//       if (unaff_x19 == (long *)0x0) {
		// LAB_006e3e70:
		//         plVar1 = (long *)0x0;
		//       }
		//       else {
		//         bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//         if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e3e70;
		//         plVar1 = unaff_x19;
		//         if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//           plVar1 = (long *)0x0;
		//         }
		//       }
		//       if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       fStack0000000000000014 = fVar11;
		//       uStack0000000000000018 = uVar19;
		//       uStack000000000000001c = uVar20;
		//       fVar12 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       if (plVar1 == (long *)0x0) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar6 = FUN_00ba3b7c(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar19;
		//         uStack000000000000001c = uVar20;
		//         fVar13 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = FUN_00ba3c54(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar19;
		//         uStack000000000000001c = uVar20;
		//         uVar17 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar19;
		//         uStack000000000000001c = uVar20;
		//         uVar18 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar12 = (fVar12 - unaff_s11) + (float)iVar6;
		//         fVar13 = (fVar13 - unaff_s9) + (float)iVar7;
		//       }
		//       else {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar19;
		//         uStack000000000000001c = uVar20;
		//         fVar13 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar19;
		//         uStack000000000000001c = uVar20;
		//         uVar17 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar11;
		//         uStack0000000000000018 = uVar19;
		//         uStack000000000000001c = uVar20;
		//         uVar18 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar12 = fVar12 - unaff_s11;
		//         fVar13 = fVar13 - unaff_s9;
		//       }
		//       FUN_00ba323c(fVar12,fVar13,uVar17,uVar18);
		//       param_2 = 0;
		//       param_3 = 0;
		//       param_4 = 0;
		//       (**(code **)(*plVar9 + 1000))(0,plVar9,*(undefined8 *)(*plVar9 + 0x3f0));
		//       uVar21 = (undefined4)param_4;
		//       uVar20 = (undefined4)param_3;
		//       uVar19 = (undefined4)param_2;
		//       iVar5 = iVar5 + 1;
		//     } while (iVar4 != iVar5);
		//   }
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar19;
		//   uStack0000000000000018 = uVar20;
		//   uStack000000000000001c = uVar21;
		//   uVar17 = FUN_00ba3280(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar19;
		//   uStack0000000000000018 = uVar20;
		//   uStack000000000000001c = uVar21;
		//   uVar18 = FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3b7c(lVar8,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = FUN_00ba3be8(lVar8,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar6 = FUN_00ba3c54(lVar8,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 != 0) {
		//     iVar7 = FUN_00ba3cc0(lVar8,0);
		//     FUN_00ba323c(uVar17,uVar18,(unaff_s10 - unaff_s11) + (float)iVar4 + (float)iVar5,
		//                  ((float)uVar16 - unaff_s9) + (float)iVar6 + (float)iVar7);
		//     (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E4498
	public bool get_loading() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_loading @ 0x6E4498
		// // public bool get_loading() { }
		//
		// void FUN_006e4498(long param_1,undefined1 param_2 [16],undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,long *param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e4498:
		//   uVar13 = (undefined4)param_5;
		//   uVar12 = (undefined4)param_4;
		//   uVar11 = (undefined4)param_3;
		//   uStack0000000000000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   param_6 = unaff_x23;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,uVar8,uVar9);
		//     param_3 = 0;
		//     param_4 = 0;
		//     param_5 = 0;
		//     (**(code **)(*param_6 + 1000))(0,param_6,*(undefined8 *)(*param_6 + 0x3f0));
		//     uVar13 = (undefined4)param_5;
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_6 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (param_6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_3;
		//     uStack0000000000000018 = (undefined4)param_4;
		//     uStack000000000000001c = (undefined4)param_5;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_5;
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_3;
		//   uStack0000000000000018 = (undefined4)param_4;
		//   uStack000000000000001c = (undefined4)param_5;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   param_1 = *param_6;
		//   unaff_x23 = param_6;
		//   goto code_r0x006e4498;
		// }
	}

	// RVA: 0x6E44A0
	internal void set_loading(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$set_loading @ 0x6E44A0
		// // internal void set_loading(bool value) { }
		//
		// void FUN_006e44a0(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44a0:
		//   uVar13 = (undefined4)param_4;
		//   uVar12 = (undefined4)param_3;
		//   uVar11 = (undefined4)param_2;
		//   uStack0000000000000010 = (*in_x9)(param_5,param_6);
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   param_5 = unaff_x23;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,uVar8,uVar9);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*param_5 + 1000))(0,param_5,*(undefined8 *)(*param_5 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_5 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (param_5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   in_x9 = *(code **)(*param_5 + 0x3d8);
		//   param_6 = *(undefined8 *)(*param_5 + 0x3e0);
		//   unaff_x23 = param_5;
		//   goto code_r0x006e44a0;
		// }
	}

	// RVA: 0x6E44AC
	public string get_id() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_id @ 0x6E44AC
		// // public string get_id() { }
		//
		// void FUN_006e44ac(undefined4 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined1 *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000010 = param_1;
		// code_r0x006e44ac:
		//   uVar11 = (undefined4)param_2;
		//   uVar12 = (undefined4)param_3;
		//   uVar13 = (undefined4)param_4;
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33bc(param_5,param_6);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,uVar8,uVar9);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined1 *)&stack0x00000010;
		//   param_6 = 0;
		//   goto code_r0x006e44ac;
		// }
	}

	// RVA: 0x6E44B4
	public void set_id(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$set_id @ 0x6E44B4
		// // public void set_id(string value) { }
		//
		// void FUN_006e44b4(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44b4:
		//   uVar13 = (undefined4)param_4;
		//   uVar12 = (undefined4)param_3;
		//   uVar11 = (undefined4)param_2;
		//   uVar8 = FUN_00ba33bc(param_5,param_6);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,uVar8,uVar9);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined8 *)&stack0x00000010;
		//   param_6 = 0;
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   goto code_r0x006e44b4;
		// }
	}

	// RVA: 0x6E44BC
	public UserScope get_userScope() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_userScope @ 0x6E44BC
		// // public UserScope get_userScope() { }
		//
		// void FUN_006e44bc(long param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44bc:
		//   uVar13 = (undefined4)param_5;
		//   uVar12 = (undefined4)param_4;
		//   uVar11 = (undefined4)param_3;
		//   uStack0000000000000010 =
		//        (**(code **)(param_1 + 0x3d8))(unaff_x23,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,param_2,uVar8);
		//     param_3 = 0;
		//     param_4 = 0;
		//     param_5 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_5;
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_3;
		//     uStack0000000000000018 = (undefined4)param_4;
		//     uStack000000000000001c = (undefined4)param_5;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_5;
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     param_2 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_3;
		//   uStack0000000000000018 = (undefined4)param_4;
		//   uStack000000000000001c = (undefined4)param_5;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_3;
		//   uStack0000000000000018 = (undefined4)param_4;
		//   uStack000000000000001c = (undefined4)param_5;
		//   param_2 = FUN_00ba33bc(&stack0x00000010,0);
		//   param_1 = *unaff_x23;
		//   goto code_r0x006e44bc;
		// }
	}

	// RVA: 0x6E44C4
	public void set_userScope(UserScope value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$set_userScope @ 0x6E44C4
		// // public void set_userScope(UserScope value) { }
		//
		// void FUN_006e44c4(long param_1,undefined1 param_2 [16],undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,long *param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44c4:
		//   uVar13 = (undefined4)param_5;
		//   uVar12 = (undefined4)param_4;
		//   uVar11 = (undefined4)param_3;
		//   uStack0000000000000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   param_6 = unaff_x23;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,unaff_d12,uVar8);
		//     param_3 = 0;
		//     param_4 = 0;
		//     param_5 = 0;
		//     (**(code **)(*param_6 + 1000))(0,param_6,*(undefined8 *)(*param_6 + 0x3f0));
		//     uVar13 = (undefined4)param_5;
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_6 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (param_6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_3;
		//     uStack0000000000000018 = (undefined4)param_4;
		//     uStack000000000000001c = (undefined4)param_5;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_5;
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_3;
		//   uStack0000000000000018 = (undefined4)param_4;
		//   uStack000000000000001c = (undefined4)param_5;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_3;
		//   uStack0000000000000018 = (undefined4)param_4;
		//   uStack000000000000001c = (undefined4)param_5;
		//   unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//   param_1 = *param_6;
		//   unaff_x23 = param_6;
		//   goto code_r0x006e44c4;
		// }
	}

	// RVA: 0x6E44CC
	public Range get_range() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_range @ 0x6E44CC
		// // public Range get_range() { }
		//
		// void FUN_006e44cc(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   code *in_x9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44cc:
		//   uVar13 = (undefined4)param_4;
		//   uVar12 = (undefined4)param_3;
		//   uVar11 = (undefined4)param_2;
		//   uStack0000000000000010 = (*in_x9)(param_5,param_6);
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   param_5 = unaff_x23;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,unaff_d12,uVar8);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*param_5 + 1000))(0,param_5,*(undefined8 *)(*param_5 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_5 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (param_5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//   in_x9 = *(code **)(*param_5 + 0x3d8);
		//   param_6 = *(undefined8 *)(*param_5 + 0x3e0);
		//   unaff_x23 = param_5;
		//   goto code_r0x006e44cc;
		// }
	}

	// RVA: 0x6E44D4
	public void set_range(Range value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$set_range @ 0x6E44D4
		// // public void set_range(Range value) { }
		//
		// void FUN_006e44d4(undefined4 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined1 *param_5)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000010 = param_1;
		// code_r0x006e44d4:
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   uVar8 = FUN_00ba33cc(param_5,0);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,unaff_d12,uVar8);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined1 *)&stack0x00000010;
		//   goto code_r0x006e44d4;
		// }
	}

	// RVA: 0x6E44DC
	public TimeScope get_timeScope() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_timeScope @ 0x6E44DC
		// // public TimeScope get_timeScope() { }
		//
		// void FUN_006e44dc(undefined1 param_1 [16],undefined1 param_2 [16],undefined8 param_3,
		//                  undefined8 param_4,undefined8 *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44dc:
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   uVar8 = FUN_00ba33cc(param_5,param_6);
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,unaff_d12,uVar8);
		//     uVar11 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     uStack0000000000000014 = uVar11;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   uStack0000000000000014 = uVar11;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   uStack0000000000000014 = uVar11;
		//   unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined8 *)&stack0x00000010;
		//   param_6 = 0;
		//   uStack0000000000000014 = uVar11;
		//   goto code_r0x006e44dc;
		// }
	}

	// RVA: 0x6E44E4
	public void set_timeScope(TimeScope value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$set_timeScope @ 0x6E44E4
		// // public void set_timeScope(TimeScope value) { }
		//
		// void FUN_006e44e4(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   ulong uStack0000000000000000;
		//   ulong uStack0000000000000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44e4:
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     uStack0000000000000008 = 0;
		//     uStack0000000000000000 = 0;
		//     FUN_00ba323c(fVar6,unaff_d11,unaff_d12,param_1);
		//     uVar11 = (undefined4)(uStack0000000000000000 >> 0x20);
		//     uVar12 = (undefined4)uStack0000000000000008;
		//     uVar13 = (undefined4)(uStack0000000000000008 >> 0x20);
		//     (**(code **)(*unaff_x23 + 1000))
		//               (uStack0000000000000000 & 0xffffffff,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         uStack0000000000000000 = 0;
		//         uStack0000000000000008 = 0;
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))
		//                   (uStack0000000000000000 & 0xffffffff,uStack0000000000000000._4_4_,
		//                    uStack0000000000000008 & 0xffffffff,uStack0000000000000008._4_4_);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     param_1 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   param_1 = FUN_00ba33cc(&stack0x00000010,0);
		//   goto code_r0x006e44e4;
		// }
	}

	// RVA: 0x6E44EC
	public IScore get_localUserScore() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_localUserScore @ 0x6E44EC
		// // public IScore get_localUserScore() { }
		//
		// void FUN_006e44ec(void)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   undefined8 in_d3;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   ulong in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44ec:
		//   fVar6 = unaff_s10 - unaff_s9;
		//   do {
		//     FUN_00ba323c(fVar6,unaff_d11,unaff_d12,in_d3);
		//     uVar11 = (undefined4)(in_stack_00000000 >> 0x20);
		//     uVar12 = (undefined4)in_stack_00000008;
		//     uVar13 = (undefined4)((ulong)in_stack_00000008 >> 0x20);
		//     (**(code **)(*unaff_x23 + 1000))
		//               (in_stack_00000000 & 0xffffffff,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     in_d3 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//     unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//     in_stack_00000000 = 0;
		//     in_stack_00000008 = 0;
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   in_d3 = FUN_00ba33cc(&stack0x00000010,0);
		//   in_stack_00000000 = 0;
		//   in_stack_00000008 = 0;
		//   goto code_r0x006e44ec;
		// }
	}

	// RVA: 0x6E44F4
	public uint get_maxRange() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_maxRange @ 0x6E44F4
		// // public uint get_maxRange() { }
		//
		// void FUN_006e44f4(ulong param_1,undefined1 param_2 [16],undefined1 param_3 [16],undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong unaff_d11;
		//   undefined8 unaff_d12;
		//   ulong in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   do {
		//     FUN_00ba323c(param_1,unaff_d11,unaff_d12,param_4);
		//     uVar11 = (undefined4)(in_stack_00000000 >> 0x20);
		//     uVar12 = (undefined4)in_stack_00000008;
		//     uVar13 = (undefined4)((ulong)in_stack_00000008 >> 0x20);
		//     (**(code **)(*unaff_x23 + 1000))
		//               (in_stack_00000000 & 0xffffffff,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     fVar6 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     if (plVar1 == (long *)0x0) {
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = FUN_00ba3c54(lVar5,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       param_4 = FUN_00ba33cc(&stack0x00000010,0);
		//       param_1 = (ulong)(uint)((fVar6 - unaff_s9) + (float)iVar3);
		//       unaff_d11 = (ulong)(uint)(fVar7 + (float)iVar4);
		//       in_stack_00000000 = 0;
		//       in_stack_00000008 = 0;
		//     }
		//     else {
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       unaff_d11 = FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       unaff_d12 = FUN_00ba33bc(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       param_4 = FUN_00ba33cc(&stack0x00000010,0);
		//       in_stack_00000000 = 0;
		//       in_stack_00000008 = 0;
		//       param_1 = (ulong)(uint)(fVar6 - unaff_s9);
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x6E44FC
	public IScore[] get_scores() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_scores @ 0x6E44FC
		// // public IScore[] get_scores() { }
		//
		// void FUN_006e44fc(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   ulong uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   undefined4 uVar14;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e44fc:
		//   uVar14 = (undefined4)param_4;
		//   uVar13 = (undefined4)param_3;
		//   uVar12 = (undefined4)param_2;
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00ba3b7c(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar12;
		//   uStack0000000000000018 = uVar13;
		//   uStack000000000000001c = uVar14;
		//   fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3c54(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar12;
		//   uStack0000000000000018 = uVar13;
		//   uStack000000000000001c = uVar14;
		//   uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar12;
		//   uStack0000000000000018 = uVar13;
		//   uStack000000000000001c = uVar14;
		//   uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar7 = (unaff_s10 - unaff_s9) + (float)iVar3;
		//   uVar8 = (ulong)(uint)(fVar6 + (float)iVar4);
		//   do {
		//     FUN_00ba323c(fVar7,uVar8,uVar9,uVar10);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar14 = (undefined4)param_4;
		//     uVar13 = (undefined4)param_3;
		//     uVar12 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar12;
		//       uStack0000000000000018 = uVar13;
		//       uStack000000000000001c = uVar14;
		//       uVar9 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar12;
		//       uStack0000000000000018 = uVar13;
		//       uStack000000000000001c = uVar14;
		//       uVar10 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar12;
		//         uStack0000000000000018 = uVar13;
		//         uStack000000000000001c = uVar14;
		//         uVar11 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar9,uVar10,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar11);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar14 = (undefined4)param_4;
		//     uVar13 = (undefined4)param_3;
		//     uVar12 = (undefined4)param_2;
		//     if (plVar1 == (long *)0x0) goto code_r0x006e44fc;
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar12;
		//     uStack0000000000000018 = uVar13;
		//     uStack000000000000001c = uVar14;
		//     uVar8 = FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar12;
		//     uStack0000000000000018 = uVar13;
		//     uStack000000000000001c = uVar14;
		//     uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar12;
		//     uStack0000000000000018 = uVar13;
		//     uStack000000000000001c = uVar14;
		//     uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar7 = unaff_s10 - unaff_s9;
		//   } while( true );
		// }
	}

	// RVA: 0x6E45A8
	public string get_title() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_title @ 0x6E45A8
		// // public string get_title() { }
		//
		// void FUN_006e45a8(undefined4 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined1 *param_5)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   int unaff_w24;
		//   int unaff_w25;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000010 = param_1;
		// code_r0x006e45a8:
		//   uVar11 = (undefined4)param_2;
		//   uVar12 = (undefined4)param_3;
		//   uVar13 = (undefined4)param_4;
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33bc(param_5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = (unaff_s10 - unaff_s9) + (float)unaff_w24;
		//   uVar7 = (ulong)(uint)(unaff_s11 + (float)unaff_w25);
		//   do {
		//     FUN_00ba323c(fVar6,uVar7,uVar8,uVar9);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 == (long *)0x0) break;
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar7 = FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = unaff_s10 - unaff_s9;
		//   } while( true );
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w24 = FUN_00ba3b7c(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_s11 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w25 = FUN_00ba3c54(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined1 *)&stack0x00000010;
		//   goto code_r0x006e45a8;
		// }
	}

	// RVA: 0x6E45B0
	internal bool SetFromData(LeaderboardScoreData data) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$SetFromData @ 0x6E45B0
		// // internal bool SetFromData(LeaderboardScoreData data) { }
		//
		// void FUN_006e45b0(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   int unaff_w24;
		//   int unaff_w25;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   undefined4 uVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e45b0:
		//   uVar11 = (undefined4)param_2;
		//   uVar12 = (undefined4)param_3;
		//   uVar13 = (undefined4)param_4;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar8 = FUN_00ba33bc(param_5,param_6);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar11;
		//   uStack0000000000000018 = uVar12;
		//   uStack000000000000001c = uVar13;
		//   uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = (unaff_s10 - unaff_s9) + (float)unaff_w24;
		//   uVar7 = (ulong)(uint)(unaff_s11 + (float)unaff_w25);
		//   do {
		//     FUN_00ba323c(fVar6,uVar7,uVar8,uVar9);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar8 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar11;
		//       uStack0000000000000018 = uVar12;
		//       uStack000000000000001c = uVar13;
		//       uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3b7c(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3be8(lVar5,0);
		//         uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//         uStack0000000000000014 = uVar11;
		//         uStack0000000000000018 = uVar12;
		//         uStack000000000000001c = uVar13;
		//         uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//         FUN_00ba323c(uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4,uVar10);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e4424:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e4424;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_s10 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     uVar13 = (undefined4)param_4;
		//     uVar12 = (undefined4)param_3;
		//     uVar11 = (undefined4)param_2;
		//     if (plVar1 == (long *)0x0) break;
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar7 = FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar11;
		//     uStack0000000000000018 = uVar12;
		//     uStack000000000000001c = uVar13;
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = unaff_s10 - unaff_s9;
		//   } while( true );
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w24 = FUN_00ba3b7c(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = (undefined4)param_2;
		//   uStack0000000000000018 = (undefined4)param_3;
		//   uStack000000000000001c = (undefined4)param_4;
		//   unaff_s11 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w25 = FUN_00ba3c54(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined8 *)&stack0x00000010;
		//   param_6 = 0;
		//   uStack0000000000000014 = (undefined4)param_2;
		//   goto code_r0x006e45b0;
		// }
	}

	// RVA: 0x6E48B8
	internal void SetMaxRange(ulong val) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$SetMaxRange @ 0x6E48B8
		// // internal void SetMaxRange(ulong val) { }
		//
		// void FUN_006e48b8(ulong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   long lVar8;
		//   long *plVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//   undefined8 uVar13;
		//   ulong uVar14;
		//   undefined8 uVar15;
		//   undefined8 uVar16;
		//   undefined8 uVar17;
		//   undefined4 uVar18;
		//   undefined4 uVar19;
		//   undefined4 uVar20;
		//   float unaff_s9;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   do {
		//     uVar13 = FUN_00940ef4(param_1,0);
		//     do {
		//       unaff_w22 = unaff_w22 + 1;
		//       lVar8 = FUN_00c2a1dc();
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       if (unaff_w21 <= unaff_w22) {
		//         iVar4 = FUN_00baf96c(lVar8,0);
		//         puVar3 = PTR_DAT_01440690;
		//         uVar20 = (undefined4)param_4;
		//         uVar19 = (undefined4)param_3;
		//         uVar18 = (undefined4)param_2;
		//         if (iVar4 < 1) goto LAB_006e4ba0;
		//         iVar7 = 0;
		//         goto LAB_006e492c;
		//       }
		//       lVar8 = FUN_00bafc40(lVar8,unaff_w22,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//       if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar14 = (**(code **)(*plVar9 + 0x1b8))(plVar9,*(undefined8 *)(*plVar9 + 0x1c0));
		//       uVar18 = (undefined4)param_2;
		//     } while ((uVar14 & 1) == 0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = (float)uVar18;
		//     uVar15 = FUN_00ba3290(&stack0x00000010,0);
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar10 = (float)FUN_00940f44(uVar15,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s9;
		//     fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     fStack0000000000000014 = unaff_s9;
		//     fVar11 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     param_1 = (ulong)(uint)(fVar12 + fVar11);
		//     param_2 = uVar13;
		//     unaff_s9 = fVar10;
		//   } while( true );
		// LAB_006e492c:
		//   uVar19 = (undefined4)param_4;
		//   uVar18 = (undefined4)param_3;
		//   fVar10 = (float)param_2;
		//   lVar8 = FUN_00c2a1dc();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar8 = FUN_00bafc40(lVar8,iVar7,0);
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//   if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//     plVar1 = (long *)0x0;
		//   }
		//   else {
		//     bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//     if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//     plVar1 = unaff_x19;
		//     if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//       plVar1 = (long *)0x0;
		//     }
		//   }
		//   if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//   fStack0000000000000014 = fVar10;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar14 = FUN_00ba3280(&stack0x00000010,0);
		//   if (plVar1 == (long *)0x0) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_0071e644();
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = FUN_00ba3b7c(lVar8,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = uVar18;
		//     uStack000000000000001c = uVar19;
		//     fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_0071e644();
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = FUN_00ba3c54(lVar8,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = uVar18;
		//     uStack000000000000001c = uVar19;
		//     uVar15 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = uVar18;
		//     uStack000000000000001c = uVar19;
		//     uVar16 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar14 = (ulong)(uint)((float)uVar14 + (float)iVar5);
		//     fVar12 = (fVar12 - unaff_s9) + (float)iVar6;
		//   }
		//   else {
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = uVar18;
		//     uStack000000000000001c = uVar19;
		//     fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = uVar18;
		//     uStack000000000000001c = uVar19;
		//     uVar15 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0))
		//     ;
		//     fStack0000000000000014 = fVar10;
		//     uStack0000000000000018 = uVar18;
		//     uStack000000000000001c = uVar19;
		//     uVar16 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar12 = fVar12 - unaff_s9;
		//   }
		//   FUN_00ba323c(uVar14,fVar12,uVar15,uVar16);
		//   param_2 = 0;
		//   param_3 = 0;
		//   param_4 = 0;
		//   (**(code **)(*plVar9 + 1000))(0,plVar9,*(undefined8 *)(*plVar9 + 0x3f0));
		//   uVar20 = (undefined4)param_4;
		//   uVar19 = (undefined4)param_3;
		//   uVar18 = (undefined4)param_2;
		//   iVar7 = iVar7 + 1;
		//   if (iVar4 == iVar7) {
		// LAB_006e4ba0:
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar18;
		//     uStack0000000000000018 = uVar19;
		//     uStack000000000000001c = uVar20;
		//     uVar15 = FUN_00ba3280(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar18;
		//     uStack0000000000000018 = uVar19;
		//     uStack000000000000001c = uVar20;
		//     uVar16 = FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)uVar18;
		//     uStack0000000000000018 = uVar19;
		//     uStack000000000000001c = uVar20;
		//     uVar17 = FUN_00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_0071e644();
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar8,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_0071e644();
		//     if (lVar8 != 0) {
		//       iVar7 = FUN_00ba3cc0(lVar8,0);
		//       FUN_00ba323c(uVar15,uVar16,uVar17,((float)uVar13 - unaff_s9) + (float)iVar4 + (float)iVar7);
		//       (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//       return;
		//     }
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   goto LAB_006e492c;
		// }
	}

	// RVA: 0x6E48C0
	internal void SetTitle(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$SetTitle @ 0x6E48C0
		// // internal void SetTitle(string value) { }
		//
		// void FUN_006e48c0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   long lVar8;
		//   long *plVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//   ulong uVar13;
		//   undefined8 uVar14;
		//   undefined8 uVar15;
		//   undefined8 uVar16;
		//   undefined4 uVar17;
		//   undefined4 uVar18;
		//   undefined4 uVar19;
		//   float unaff_s9;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   while( true ) {
		//     unaff_w22 = unaff_w22 + 1;
		//     lVar8 = FUN_00c2a1dc();
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (unaff_w21 <= unaff_w22) break;
		//     lVar8 = FUN_00bafc40(lVar8,unaff_w22,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//     if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar13 = (**(code **)(*plVar9 + 0x1b8))(plVar9,*(undefined8 *)(*plVar9 + 0x1c0));
		//     uVar17 = (undefined4)param_2;
		//     if ((uVar13 & 1) != 0) {
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = (float)uVar17;
		//       uVar14 = FUN_00ba3290(&stack0x00000010,0);
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar10 = (float)FUN_00940f44(uVar14,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar11 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       uVar14 = FUN_00940ef4(fVar12 + fVar11,0);
		//       param_2 = param_1;
		//       unaff_s9 = fVar10;
		//       param_1 = uVar14;
		//     }
		//   }
		//   iVar4 = FUN_00baf96c(lVar8,0);
		//   puVar3 = PTR_DAT_01440690;
		//   uVar19 = (undefined4)param_4;
		//   uVar18 = (undefined4)param_3;
		//   uVar17 = (undefined4)param_2;
		//   if (0 < iVar4) {
		//     iVar7 = 0;
		//     do {
		//       uVar18 = (undefined4)param_4;
		//       uVar17 = (undefined4)param_3;
		//       fVar10 = (float)param_2;
		//       lVar8 = FUN_00c2a1dc();
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_00bafc40(lVar8,iVar7,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//       if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//         plVar1 = (long *)0x0;
		//       }
		//       else {
		//         bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//         if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//         plVar1 = unaff_x19;
		//         if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//           plVar1 = (long *)0x0;
		//         }
		//       }
		//       if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       fStack0000000000000014 = fVar10;
		//       uStack0000000000000018 = uVar17;
		//       uStack000000000000001c = uVar18;
		//       uVar13 = FUN_00ba3280(&stack0x00000010,0);
		//       if (plVar1 == (long *)0x0) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar5 = FUN_00ba3b7c(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar6 = FUN_00ba3c54(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar14 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar15 = FUN_00ba33cc(&stack0x00000010,0);
		//         uVar13 = (ulong)(uint)((float)uVar13 + (float)iVar5);
		//         fVar12 = (fVar12 - unaff_s9) + (float)iVar6;
		//       }
		//       else {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar14 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar15 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar12 = fVar12 - unaff_s9;
		//       }
		//       FUN_00ba323c(uVar13,fVar12,uVar14,uVar15);
		//       param_2 = 0;
		//       param_3 = 0;
		//       param_4 = 0;
		//       (**(code **)(*plVar9 + 1000))(0,plVar9,*(undefined8 *)(*plVar9 + 0x3f0));
		//       uVar19 = (undefined4)param_4;
		//       uVar18 = (undefined4)param_3;
		//       uVar17 = (undefined4)param_2;
		//       iVar7 = iVar7 + 1;
		//     } while (iVar4 != iVar7);
		//   }
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar14 = FUN_00ba3280(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar15 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar16 = FUN_00ba33bc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3c54(lVar8,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 != 0) {
		//     iVar7 = FUN_00ba3cc0(lVar8,0);
		//     FUN_00ba323c(uVar14,uVar15,uVar16,((float)param_1 - unaff_s9) + (float)iVar4 + (float)iVar7);
		//     (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E48C8
	internal void SetLocalUserScore(PlayGamesScore score) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$SetLocalUserScore @ 0x6E48C8
		// // internal void SetLocalUserScore(PlayGamesScore score) { }
		//
		// void FUN_006e48c8(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   long lVar8;
		//   long *plVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//   ulong uVar13;
		//   undefined8 uVar14;
		//   undefined8 uVar15;
		//   undefined8 uVar16;
		//   undefined4 uVar17;
		//   undefined4 uVar18;
		//   undefined4 uVar19;
		//   undefined8 unaff_d8;
		//   float unaff_s9;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   while( true ) {
		//     lVar8 = FUN_00c2a1dc();
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (unaff_w21 <= unaff_w22) break;
		//     lVar8 = FUN_00bafc40(lVar8,unaff_w22,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//     if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar13 = (**(code **)(*plVar9 + 0x1b8))(plVar9,*(undefined8 *)(*plVar9 + 0x1c0));
		//     uVar17 = (undefined4)param_2;
		//     uVar14 = unaff_d8;
		//     if ((uVar13 & 1) != 0) {
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = (float)uVar17;
		//       uVar14 = FUN_00ba3290(&stack0x00000010,0);
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar10 = (float)FUN_00940f44(uVar14,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar11 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       uVar14 = FUN_00940ef4(fVar12 + fVar11,0);
		//       param_2 = unaff_d8;
		//       unaff_s9 = fVar10;
		//     }
		//     unaff_w22 = unaff_w22 + 1;
		//     unaff_d8 = uVar14;
		//   }
		//   iVar4 = FUN_00baf96c(lVar8,0);
		//   puVar3 = PTR_DAT_01440690;
		//   uVar19 = (undefined4)param_4;
		//   uVar18 = (undefined4)param_3;
		//   uVar17 = (undefined4)param_2;
		//   if (0 < iVar4) {
		//     iVar7 = 0;
		//     do {
		//       uVar18 = (undefined4)param_4;
		//       uVar17 = (undefined4)param_3;
		//       fVar10 = (float)param_2;
		//       lVar8 = FUN_00c2a1dc();
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_00bafc40(lVar8,iVar7,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//       if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//         plVar1 = (long *)0x0;
		//       }
		//       else {
		//         bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//         if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//         plVar1 = unaff_x19;
		//         if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//           plVar1 = (long *)0x0;
		//         }
		//       }
		//       if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       fStack0000000000000014 = fVar10;
		//       uStack0000000000000018 = uVar17;
		//       uStack000000000000001c = uVar18;
		//       uVar13 = FUN_00ba3280(&stack0x00000010,0);
		//       if (plVar1 == (long *)0x0) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar5 = FUN_00ba3b7c(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar6 = FUN_00ba3c54(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar14 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar15 = FUN_00ba33cc(&stack0x00000010,0);
		//         uVar13 = (ulong)(uint)((float)uVar13 + (float)iVar5);
		//         fVar12 = (fVar12 - unaff_s9) + (float)iVar6;
		//       }
		//       else {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar14 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar15 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar12 = fVar12 - unaff_s9;
		//       }
		//       FUN_00ba323c(uVar13,fVar12,uVar14,uVar15);
		//       param_2 = 0;
		//       param_3 = 0;
		//       param_4 = 0;
		//       (**(code **)(*plVar9 + 1000))(0,plVar9,*(undefined8 *)(*plVar9 + 0x3f0));
		//       uVar19 = (undefined4)param_4;
		//       uVar18 = (undefined4)param_3;
		//       uVar17 = (undefined4)param_2;
		//       iVar7 = iVar7 + 1;
		//     } while (iVar4 != iVar7);
		//   }
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar14 = FUN_00ba3280(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar15 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar16 = FUN_00ba33bc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3c54(lVar8,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 != 0) {
		//     iVar7 = FUN_00ba3cc0(lVar8,0);
		//     FUN_00ba323c(uVar14,uVar15,uVar16,((float)unaff_d8 - unaff_s9) + (float)iVar4 + (float)iVar7);
		//     (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E48D0
	internal int AddScore(PlayGamesScore score) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$AddScore @ 0x6E48D0
		// // internal int AddScore(PlayGamesScore score) { }
		//
		// void FUN_006e48d0(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   long lVar8;
		//   long *plVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x24;
		//   undefined8 *unaff_x26;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//   ulong uVar13;
		//   undefined8 uVar14;
		//   undefined8 uVar15;
		//   undefined8 uVar16;
		//   undefined4 uVar17;
		//   undefined4 uVar18;
		//   undefined4 uVar19;
		//   undefined8 unaff_d8;
		//   float unaff_s9;
		//   undefined4 uStack0000000000000010;
		//   float fStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   while( true ) {
		//     lVar8 = FUN_00c2a1dc();
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     if (unaff_w21 <= unaff_w22) break;
		//     lVar8 = FUN_00bafc40(lVar8,unaff_w22,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//     if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar13 = (**(code **)(*plVar9 + 0x1b8))(plVar9,*(undefined8 *)(*plVar9 + 0x1c0));
		//     uVar17 = (undefined4)param_2;
		//     uVar14 = unaff_d8;
		//     if ((uVar13 & 1) != 0) {
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = (float)uVar17;
		//       uVar14 = FUN_00ba3290(&stack0x00000010,0);
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       fVar10 = (float)FUN_00940f44(uVar14,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       uStack0000000000000018 = (undefined4)param_3;
		//       uStack000000000000001c = (undefined4)param_4;
		//       fStack0000000000000014 = unaff_s9;
		//       fVar11 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       uVar14 = FUN_00940ef4(fVar12 + fVar11,0);
		//       param_2 = unaff_d8;
		//       unaff_s9 = fVar10;
		//     }
		//     unaff_w22 = unaff_w22 + 1;
		//     unaff_d8 = uVar14;
		//   }
		//   iVar4 = FUN_00baf96c(lVar8,0);
		//   puVar3 = PTR_DAT_01440690;
		//   uVar19 = (undefined4)param_4;
		//   uVar18 = (undefined4)param_3;
		//   uVar17 = (undefined4)param_2;
		//   if (0 < iVar4) {
		//     iVar7 = 0;
		//     do {
		//       uVar18 = (undefined4)param_4;
		//       uVar17 = (undefined4)param_3;
		//       fVar10 = (float)param_2;
		//       lVar8 = FUN_00c2a1dc();
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       lVar8 = FUN_00bafc40(lVar8,iVar7,0);
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       plVar9 = (long *)FUN_00880360(lVar8,*unaff_x26);
		//       if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//         plVar1 = (long *)0x0;
		//       }
		//       else {
		//         bVar2 = *(byte *)(*(long *)puVar3 + 0x120);
		//         if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//         plVar1 = unaff_x19;
		//         if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)puVar3) {
		//           plVar1 = (long *)0x0;
		//         }
		//       }
		//       if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//       fStack0000000000000014 = fVar10;
		//       uStack0000000000000018 = uVar17;
		//       uStack000000000000001c = uVar18;
		//       uVar13 = FUN_00ba3280(&stack0x00000010,0);
		//       if (plVar1 == (long *)0x0) {
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar5 = FUN_00ba3b7c(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = FUN_0071e644();
		//         if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar6 = FUN_00ba3c54(lVar8,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar14 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar15 = FUN_00ba33cc(&stack0x00000010,0);
		//         uVar13 = (ulong)(uint)((float)uVar13 + (float)iVar5);
		//         fVar12 = (fVar12 - unaff_s9) + (float)iVar6;
		//       }
		//       else {
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         fVar12 = (float)FUN_00ba3290(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar14 = FUN_00ba33bc(&stack0x00000010,0);
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar9 + 0x3d8))(plVar9,*(undefined8 *)(*plVar9 + 0x3e0));
		//         fStack0000000000000014 = fVar10;
		//         uStack0000000000000018 = uVar17;
		//         uStack000000000000001c = uVar18;
		//         uVar15 = FUN_00ba33cc(&stack0x00000010,0);
		//         fVar12 = fVar12 - unaff_s9;
		//       }
		//       FUN_00ba323c(uVar13,fVar12,uVar14,uVar15);
		//       param_2 = 0;
		//       param_3 = 0;
		//       param_4 = 0;
		//       (**(code **)(*plVar9 + 1000))(0,plVar9,*(undefined8 *)(*plVar9 + 0x3f0));
		//       uVar19 = (undefined4)param_4;
		//       uVar18 = (undefined4)param_3;
		//       uVar17 = (undefined4)param_2;
		//       iVar7 = iVar7 + 1;
		//     } while (iVar4 != iVar7);
		//   }
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar14 = FUN_00ba3280(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar15 = FUN_00ba3290(&stack0x00000010,0);
		//   uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = (float)uVar17;
		//   uStack0000000000000018 = uVar18;
		//   uStack000000000000001c = uVar19;
		//   uVar16 = FUN_00ba33bc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3c54(lVar8,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar8 = FUN_0071e644();
		//   if (lVar8 != 0) {
		//     iVar7 = FUN_00ba3cc0(lVar8,0);
		//     FUN_00ba323c(uVar14,uVar15,uVar16,((float)unaff_d8 - unaff_s9) + (float)iVar4 + (float)iVar7);
		//     (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E4AA0
	public int get_ScoreCount() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$get_ScoreCount @ 0x6E4AA0
		// // public int get_ScoreCount() { }
		//
		// void FUN_006e4aa0(long param_1,undefined1 param_2 [16],undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,long *param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   int unaff_w24;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong unaff_d10;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e4aa0:
		//   uVar12 = (undefined4)param_5;
		//   uVar11 = (undefined4)param_4;
		//   uVar10 = (undefined4)param_3;
		//   uStack0000000000000010 = (**(code **)(param_1 + 0x3d8))(param_6,*(undefined8 *)(param_1 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00ba3c54(lVar5,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar7 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//   unaff_d10 = (ulong)(uint)((float)unaff_d10 + (float)unaff_w24);
		//   fVar6 = (fVar6 - unaff_s9) + (float)iVar3;
		//   param_6 = unaff_x23;
		//   do {
		//     FUN_00ba323c(unaff_d10,fVar6,uVar7,uVar8);
		//     param_3 = 0;
		//     param_4 = 0;
		//     param_5 = 0;
		//     (**(code **)(*param_6 + 1000))(0,param_6,*(undefined8 *)(*param_6 + 0x3f0));
		//     uVar12 = (undefined4)param_5;
		//     uVar11 = (undefined4)param_4;
		//     uVar10 = (undefined4)param_3;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar7 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3c54(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3cc0(lVar5,0);
		//         FUN_00ba323c(uVar7,uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     param_6 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (param_6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_3;
		//     uStack0000000000000018 = (undefined4)param_4;
		//     uStack000000000000001c = (undefined4)param_5;
		//     unaff_d10 = FUN_00ba3280(&stack0x00000010,0);
		//     uVar12 = (undefined4)param_5;
		//     uVar11 = (undefined4)param_4;
		//     uVar10 = (undefined4)param_3;
		//     if (plVar1 == (long *)0x0) break;
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar7 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*param_6 + 0x3d8))(param_6,*(undefined8 *)(*param_6 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     fVar6 = fVar6 - unaff_s9;
		//   } while( true );
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   unaff_w24 = FUN_00ba3b7c(lVar5,0);
		//   param_1 = *param_6;
		//   unaff_x23 = param_6;
		//   goto code_r0x006e4aa0;
		// }
	}

	// RVA: 0x6E49EC
	internal bool HasAllScores() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesLeaderboard$$HasAllScores @ 0x6E49EC
		// // internal bool HasAllScores() { }
		//
		// void FUN_006e49ec(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 *param_5,undefined8 param_6)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long *unaff_x23;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined4 uVar12;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong unaff_d10;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		// code_r0x006e49ec:
		//   uVar10 = (undefined4)param_2;
		//   uVar11 = (undefined4)param_3;
		//   uVar12 = (undefined4)param_4;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   fVar6 = (float)FUN_00ba3290(param_5,param_6);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar7 = FUN_00ba33bc(&stack0x00000010,0);
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   uStack0000000000000014 = uVar10;
		//   uStack0000000000000018 = uVar11;
		//   uStack000000000000001c = uVar12;
		//   uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//   fVar6 = fVar6 - unaff_s9;
		//   do {
		//     FUN_00ba323c(unaff_d10,fVar6,uVar7,uVar8);
		//     param_2 = 0;
		//     param_3 = 0;
		//     param_4 = 0;
		//     (**(code **)(*unaff_x23 + 1000))(0,unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3f0));
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     uVar10 = (undefined4)param_2;
		//     unaff_w22 = unaff_w22 + 1;
		//     if (unaff_w21 == unaff_w22) {
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar7 = FUN_00ba3280(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar8 = FUN_00ba3290(&stack0x00000010,0);
		//       uStack0000000000000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       uStack0000000000000014 = uVar10;
		//       uStack0000000000000018 = uVar11;
		//       uStack000000000000001c = uVar12;
		//       uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar3 = FUN_00ba3c54(lVar5,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_0071e644();
		//       if (lVar5 != 0) {
		//         iVar4 = FUN_00ba3cc0(lVar5,0);
		//         FUN_00ba323c(uVar7,uVar8,uVar9,(unaff_s8 - unaff_s9) + (float)iVar3 + (float)iVar4);
		//         (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//         return;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00c2a1dc();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00bafc40(lVar5,unaff_w22,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = (long *)FUN_00880360(lVar5,*unaff_x26);
		//     if (unaff_x19 == (long *)0x0) {
		// LAB_006e498c:
		//       plVar1 = (long *)0x0;
		//     }
		//     else {
		//       bVar2 = *(byte *)(*unaff_x27 + 0x120);
		//       if (*(byte *)(*unaff_x19 + 0x120) < bVar2) goto LAB_006e498c;
		//       plVar1 = unaff_x19;
		//       if (*(long *)(*(long *)(*unaff_x19 + 200) + (ulong)bVar2 * 8 + -8) != *unaff_x27) {
		//         plVar1 = (long *)0x0;
		//       }
		//     }
		//     if (unaff_x23 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = (undefined4)param_2;
		//     uStack0000000000000018 = (undefined4)param_3;
		//     uStack000000000000001c = (undefined4)param_4;
		//     unaff_d10 = FUN_00ba3280(&stack0x00000010,0);
		//     uVar12 = (undefined4)param_4;
		//     uVar11 = (undefined4)param_3;
		//     uVar10 = (undefined4)param_2;
		//     if (plVar1 != (long *)0x0) break;
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     fVar6 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_0071e644();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3c54(lVar5,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar7 = FUN_00ba33bc(&stack0x00000010,0);
		//     uStack0000000000000010 =
		//          (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//     uStack0000000000000014 = uVar10;
		//     uStack0000000000000018 = uVar11;
		//     uStack000000000000001c = uVar12;
		//     uVar8 = FUN_00ba33cc(&stack0x00000010,0);
		//     unaff_d10 = (ulong)(uint)((float)unaff_d10 + (float)iVar3);
		//     fVar6 = (fVar6 - unaff_s9) + (float)iVar4;
		//   } while( true );
		//   uStack0000000000000010 =
		//        (**(code **)(*unaff_x23 + 0x3d8))(unaff_x23,*(undefined8 *)(*unaff_x23 + 0x3e0));
		//   param_5 = (undefined8 *)&stack0x00000010;
		//   param_6 = 0;
		//   uStack0000000000000014 = (undefined4)param_2;
		//   goto code_r0x006e49ec;
		// }
	}
}
}
