// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3995 | Namespace: GooglePlayGames | Type: PlayGamesClientFactory
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames
{
internal class PlayGamesClientFactory
{
	// Methods

	// RVA: 0x6E3A68
	internal static IPlayGamesClient GetPlatformPlayGamesClient(PlayGamesClientConfiguration config) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientFactory$$GetPlatformPlayGamesClient @ 0x6E3A68
		// // internal static IPlayGamesClient GetPlatformPlayGamesClient(PlayGamesClientConfiguration config) { }
		//
		// void FUN_006e3a68(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x24;
		//   undefined1 unaff_w25;
		//
		//   while( true ) {
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = FUN_00880360(unaff_x22,*unaff_x23);
		//     lVar3 = *unaff_x24;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     uVar2 = FUN_00b9c4f4(lVar1,0,0);
		//     if ((uVar2 & 1) == 0) {
		//       if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar1 + 0x155) = unaff_w25;
		//       *(undefined1 *)(lVar1 + 0x150) = unaff_w25;
		//     }
		//     unaff_w21 = unaff_w21 + 1;
		//     if (unaff_w20 == unaff_w21) break;
		//     lVar1 = FUN_00c2a1dc();
		//     if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x22 = FUN_00bafc40(lVar1,unaff_w21,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E3B70
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientFactory$$.ctor @ 0x6E3B70
		// // public void .ctor() { }
		//
		// void FUN_006e3b70(undefined1 param_1 [16],ulong param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   int iVar8;
		//   long lVar9;
		//   long lVar10;
		//   ulong uVar11;
		//   long *plVar12;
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
		//   iVar6 = (int)unaff_x19[0x41];
		//   if (iVar6 == 2) {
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
		//   else if (iVar6 == 1) {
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
		//     if (iVar6 != 0) {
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
}
}
