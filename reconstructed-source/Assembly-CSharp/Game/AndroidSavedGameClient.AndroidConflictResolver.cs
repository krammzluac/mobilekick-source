// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4081 | Namespace: (global) | Type: AndroidSavedGameClient.AndroidConflictResolver
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

private class AndroidSavedGameClient.AndroidConflictResolver : IConflictResolver
{
	// Fields
	private readonly AndroidJavaObject mSnapshotsClient; // 0x10
	private readonly AndroidJavaObject mConflict; // 0x18
	private readonly AndroidSnapshotMetadata mOriginal; // 0x20
	private readonly AndroidSnapshotMetadata mUnmerged; // 0x28
	private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback; // 0x30
	private readonly Action mRetryFileOpen; // 0x38
	private readonly AndroidSavedGameClient mAndroidSavedGameClient; // 0x40

	// Methods

	// RVA: 0xA13998
	internal void .ctor(AndroidSavedGameClient androidSavedGameClient, AndroidJavaObject snapshotClient, AndroidJavaObject conflict, AndroidSnapshotMetadata original, AndroidSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$.ctor @ 0xA13998
		// // internal void .ctor(AndroidSavedGameClient androidSavedGameClient, AndroidJavaObject snapshotClient, AndroidJavaObject conflict, AndroidSnapshotMetadata original, AndroidSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA13E68
	public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$ResolveConflict @ 0xA13E68
		// // public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a14a28) */
		// /* WARNING: Removing unreachable block (ram,0x00a1491c) */
		// /* WARNING: Removing unreachable block (ram,0x00a148d4) */
		// /* WARNING: Removing unreachable block (ram,0x00a14878) */
		//
		// void FUN_00a13e68(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   undefined8 *puVar9;
		//   undefined8 uVar10;
		//   long *plVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   uint *puVar15;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint uVar16;
		//   long *plVar17;
		//   int *piVar18;
		//   undefined8 uVar19;
		//   long unaff_x29;
		//   int aiStack_10 [4];
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01423da8);
		//   *(undefined1 *)(unaff_x19 + 0xef7) = 1;
		//   piVar18 = aiStack_10;
		//   *(undefined1 *)(unaff_x29 + -0x74) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x90) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x88) = 0;
		//   uVar7 = FUN_00a13760();
		//   puVar2 = PTR_DAT_01442380;
		//   if ((uVar7 & 1) != 0) {
		//     return;
		//   }
		//   plVar8 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01442380);
		//   FUN_00b405a4(plVar8,*(undefined8 *)PTR_DAT_014254e0,0);
		//   uVar19 = *(undefined8 *)(unaff_x20 + 0x28);
		//   *(undefined1 *)(unaff_x29 + -0x74) = 0;
		//                     /* try { // try from 00a13ecc to 00a13edb has its CatchHandler @ 00a1469c */
		//   FUN_00b88950(uVar19,unaff_x29 + -0x74,0);
		//                     /* try { // try from 00a13ee0 to 00a13ee7 has its CatchHandler @ 00a14698 */
		//   uVar7 = FUN_009af0e8(*(undefined8 *)(unaff_x20 + 0x30),0);
		//   if ((uVar7 & 1) == 0) {
		//     plVar17 = *(long **)(unaff_x20 + 0x28);
		//     if (plVar17 == (long *)0x0) {
		//                     /* try { // try from 00a13ef4 to 00a13f0f has its CatchHandler @ 00a14694 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar6 = (**(code **)(*plVar17 + 0x338))(plVar17,*(undefined8 *)(*plVar17 + 0x340));
		//     if (iVar6 == 0) {
		//       aiStack_10[0] = 0x247;
		//       goto LAB_00a148bc;
		//     }
		//   }
		//   *(long *)(unaff_x29 + -0xa8) = unaff_x20;
		//   *(int **)(unaff_x29 + -0xa0) = piVar18;
		//   plVar17 = *(long **)(unaff_x20 + 0x28);
		//   if (plVar17 == (long *)0x0) {
		//                     /* try { // try from 00a13f20 to 00a13f3f has its CatchHandler @ 00a146a4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   plVar17 = (long *)(**(code **)(*plVar17 + 0x2b8))(plVar17,*(undefined8 *)(*plVar17 + 0x2c0));
		//   puVar5 = PTR_DAT_0144fe68;
		//   puVar4 = PTR_DAT_0143c848;
		//   puVar3 = PTR_DAT_014329a8;
		//   *(long **)(unaff_x29 + -0x98) = plVar8;
		//   do {
		//     if (plVar17 == (long *)0x0) {
		//                     /* try { // try from 00a13f60 to 00a13fc7 has its CatchHandler @ 00a147d0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar14 = *plVar17;
		//     lVar13 = *(long *)puVar5;
		//     if ((ulong)*(ushort *)(lVar14 + 0x11e) != 0) {
		//       uVar7 = 0;
		//       puVar15 = (uint *)(*(long *)(lVar14 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar15 + -2) == lVar13) {
		//           puVar9 = (undefined8 *)(lVar14 + (ulong)*puVar15 * 0x10 + 0x128);
		//           goto LAB_00a13fbc;
		//         }
		//         uVar7 = uVar7 + 1;
		//         puVar15 = puVar15 + 4;
		//       } while (uVar7 < *(ushort *)(lVar14 + 0x11e));
		//     }
		//     puVar9 = (undefined8 *)FUN_004ebb78(plVar17,lVar13,0);
		// LAB_00a13fbc:
		//     uVar7 = (*(code *)*puVar9)(plVar17,puVar9[1]);
		//     if ((uVar7 & 1) == 0) {
		//       unaff_x20 = *(long *)(unaff_x29 + -0xa8);
		//       **(undefined4 **)(unaff_x29 + -0xa0) = 0x214;
		//       puVar2 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a14804 to 00a1480f has its CatchHandler @ 00a14a58 */
		//       plVar17 = (long *)FUN_0052cb94(plVar17,*(undefined8 *)PTR_DAT_0142f7e0);
		//       if (plVar17 == (long *)0x0) goto LAB_00a14874;
		//       lVar13 = *plVar17;
		//       if ((ulong)*(ushort *)(lVar13 + 0x11e) == 0) goto LAB_00a1484c;
		//       uVar7 = 0;
		//       puVar15 = (uint *)(*(long *)(lVar13 + 0xb0) + 8);
		//       break;
		//     }
		//     if (plVar17 == (long *)0x0) {
		//                     /* try { // try from 00a13fd0 to 00a1403b has its CatchHandler @ 00a147cc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar14 = *plVar17;
		//     lVar13 = *(long *)puVar5;
		//     if ((ulong)*(ushort *)(lVar14 + 0x11e) != 0) {
		//       uVar7 = 0;
		//       piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar18 + -2) == lVar13) {
		//           puVar9 = (undefined8 *)(lVar14 + (ulong)(*piVar18 + 1) * 0x10 + 0x128);
		//           goto LAB_00a14030;
		//         }
		//         uVar7 = uVar7 + 1;
		//         piVar18 = piVar18 + 4;
		//       } while (uVar7 < *(ushort *)(lVar14 + 0x11e));
		//     }
		//     puVar9 = (undefined8 *)FUN_004ebb78(plVar17,lVar13,1);
		// LAB_00a14030:
		//     uVar10 = (*(code *)*puVar9)(plVar17,puVar9[1]);
		//                     /* try { // try from 00a14040 to 00a1405b has its CatchHandler @ 00a147c8 */
		//     puVar9 = (undefined8 *)FUN_004e1608(uVar10,*(undefined8 *)puVar4);
		//     uVar10 = *puVar9;
		//     *(undefined8 *)(unaff_x29 + -0x88) = puVar9[1];
		//     *(undefined8 *)(unaff_x29 + -0x90) = uVar10;
		//     plVar8 = (long *)FUN_00a4f768(unaff_x29 + -0x90,0);
		//                     /* try { // try from 00a14060 to 00a14067 has its CatchHandler @ 00a147bc */
		//     lVar13 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//                     /* try { // try from 00a1406c to 00a14077 has its CatchHandler @ 00a147b8 */
		//     FUN_00b405a4(lVar13,*(undefined8 *)puVar3,0);
		//                     /* try { // try from 00a14078 to 00a14087 has its CatchHandler @ 00a147b4 */
		//     plVar11 = (long *)FUN_00a4f760(unaff_x29 + -0x90,0);
		//     if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a1409c to 00a140c7 has its CatchHandler @ 00a147c4 */
		//       FUN_005013d0();
		//     }
		//     if ((plVar11 != (long *)0x0) && (*plVar11 != *(long *)PTR_DAT_01434ec0)) {
		//       FUN_005555dc(unaff_x29 + -0x70,*(undefined8 *)(*plVar11 + 0x40));
		//                     /* try { // try from 00a140cc to 00a140cf has its CatchHandler @ 00a1476c */
		//       uVar19 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x70));
		//                     /* try { // try from 00a140d0 to 00a140db has its CatchHandler @ 00a14764 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar19,0,0);
		//     }
		//     uVar10 = FUN_00b4145c(plVar11,0);
		//     if (lVar13 == 0) {
		//                     /* try { // try from 00a140fc to 00a1411f has its CatchHandler @ 00a147c0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01424ef0,uVar10,0);
		//     if (plVar8 == (long *)0x0) {
		// LAB_00a14164:
		//                     /* try { // try from 00a14170 to 00a14177 has its CatchHandler @ 00a1479c */
		//       lVar14 = FUN_0052cb94(plVar8,*(undefined8 *)PTR_DAT_0144fe78);
		//       if (lVar14 == 0) {
		//         if (plVar8 != (long *)0x0) {
		//           bVar1 = *(byte *)(*(long *)PTR_DAT_01442168 + 0x120);
		//           if ((bVar1 <= *(byte *)(*plVar8 + 0x120)) &&
		//              (*(long *)(*(long *)(*plVar8 + 200) + (ulong)bVar1 * 8 + -8) ==
		//               *(long *)PTR_DAT_01442168)) {
		//             if (lVar13 == 0) {
		//                     /* try { // try from 00a145d4 to 00a145ff has its CatchHandler @ 00a146dc */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_0142ad80,0);
		//                     /* try { // try from 00a14608 to 00a14613 has its CatchHandler @ 00a146b0 */
		//             uVar10 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//             if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a14628 to 00a1463b has its CatchHandler @ 00a146d4 */
		//               FUN_005013d0();
		//             }
		//             uVar10 = FUN_00b4145c(uVar10,0);
		//             if (lVar13 == 0) {
		//                     /* try { // try from 00a14648 to 00a1465f has its CatchHandler @ 00a146d8 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_00b409e8(lVar13,uVar10,0);
		//             goto LAB_00a145a4;
		//           }
		//         }
		//                     /* try { // try from 00a1435c to 00a14363 has its CatchHandler @ 00a14740 */
		//         lVar14 = FUN_0052cb94(plVar8,*(undefined8 *)PTR_DAT_014207d8);
		//         if (lVar14 != 0) {
		//           if (lVar13 == 0) {
		//                     /* try { // try from 00a14374 to 00a1439f has its CatchHandler @ 00a14734 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_014517a0,0);
		//           *(undefined8 *)(unaff_x29 + -0xb0) = uVar19;
		//           if (plVar8 == (long *)0x0) {
		//             lVar14 = 0;
		//           }
		//           else {
		//             uVar19 = *(undefined8 *)PTR_DAT_014207d8;
		//                     /* try { // try from 00a143b4 to 00a143db has its CatchHandler @ 00a14708 */
		//             lVar14 = FUN_0052cb94(plVar8,uVar19);
		//             if (lVar14 == 0) {
		//               FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar8 + 0x40),uVar19);
		//                     /* try { // try from 00a143e0 to 00a143e3 has its CatchHandler @ 00a146b4 */
		//               uVar19 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* try { // try from 00a143e4 to 00a143ef has its CatchHandler @ 00a146ac */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar19,0,0);
		//             }
		//           }
		//           uVar16 = 0;
		//           while( true ) {
		//             uVar19 = *(undefined8 *)(unaff_x29 + -0xb0);
		//             if (lVar14 == 0) {
		//                     /* try { // try from 00a144b8 to 00a144bf has its CatchHandler @ 00a1473c */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             if ((int)*(uint *)(lVar14 + 0x18) <= (int)uVar16) break;
		//             if (*(uint *)(lVar14 + 0x18) <= uVar16) {
		//                     /* try { // try from 00a1440c to 00a1441b has its CatchHandler @ 00a1475c */
		//               uVar19 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051e99c(uVar19,0,0);
		//             }
		//             uVar19 = *(undefined8 *)(lVar14 + (long)(int)uVar16 * 8 + 0x20);
		//                     /* try { // try from 00a1442c to 00a14433 has its CatchHandler @ 00a14758 */
		//             lVar12 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//                     /* try { // try from 00a14440 to 00a1444b has its CatchHandler @ 00a14754 */
		//             FUN_00b405a4(lVar12,*(undefined8 *)PTR_DAT_01441b70,0);
		//             if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a14460 to 00a14473 has its CatchHandler @ 00a14768 */
		//               FUN_005013d0();
		//             }
		//             uVar19 = FUN_00b4145c(uVar19,0);
		//             if (lVar12 == 0) {
		//                     /* try { // try from 00a14478 to 00a1448f has its CatchHandler @ 00a14790 */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_00b409e8(lVar12,uVar19,0);
		//             if (lVar13 == 0) {
		//                     /* try { // try from 00a14494 to 00a144ab has its CatchHandler @ 00a1478c */
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_00b40740(lVar13,lVar12,0);
		//             uVar16 = uVar16 + 1;
		//           }
		//         }
		//       }
		//       else {
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a14180 to 00a141ab has its CatchHandler @ 00a14788 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01453840,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01420190 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420190 + 0xd8) == 0)) {
		//                     /* try { // try from 00a141d0 to 00a14207 has its CatchHandler @ 00a147a0 */
		//           FUN_005013d0();
		//         }
		//         if (plVar8 == (long *)0x0) {
		//           lVar14 = 0;
		//         }
		//         else {
		//           uVar10 = *(undefined8 *)PTR_DAT_0144fe78;
		//           lVar14 = FUN_0052cb94(plVar8,uVar10);
		//           if (lVar14 == 0) {
		//             FUN_005555dc(unaff_x29 + -0x60,*(undefined8 *)(*plVar8 + 0x40),uVar10);
		//                     /* try { // try from 00a1420c to 00a1420f has its CatchHandler @ 00a146e4 */
		//             uVar19 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x60));
		//                     /* try { // try from 00a14210 to 00a1421b has its CatchHandler @ 00a146e0 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar19,0,0);
		//           }
		//         }
		//         uVar10 = FUN_00a64ce0(lVar14,0);
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a14238 to 00a1424f has its CatchHandler @ 00a14760 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b409e8(lVar13,uVar10,0);
		//       }
		//     }
		//     else {
		//       lVar14 = *plVar8;
		//       if (lVar14 == *(long *)PTR_DAT_01434ec0) {
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a14258 to 00a14283 has its CatchHandler @ 00a14750 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01441b70,0);
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a14298 to 00a142bf has its CatchHandler @ 00a14798 */
		//           FUN_005013d0();
		//         }
		//         if (*plVar8 != *(long *)PTR_DAT_01434ec0) {
		//           FUN_005555dc(unaff_x29 + -0x68,*(undefined8 *)(*plVar8 + 0x40));
		//                     /* try { // try from 00a142c4 to 00a142c7 has its CatchHandler @ 00a14718 */
		//           uVar19 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x68));
		//                     /* try { // try from 00a142c8 to 00a142d3 has its CatchHandler @ 00a14714 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar19,0,0);
		//         }
		//         uVar10 = FUN_00b4145c(plVar8,0);
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a142fc to 00a14313 has its CatchHandler @ 00a1474c */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b409e8(lVar13,uVar10,0);
		//       }
		//       else if (lVar14 == *(long *)PTR_DAT_01457af8) {
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a144d4 to 00a144ff has its CatchHandler @ 00a14748 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01440840,0);
		//                     /* try { // try from 00a14508 to 00a14513 has its CatchHandler @ 00a14738 */
		//         uVar10 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a14520 to 00a14537 has its CatchHandler @ 00a14744 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b409e8(lVar13,uVar10,0);
		//       }
		//       else {
		//         if (lVar14 != *(long *)PTR_DAT_0145da50) goto LAB_00a14164;
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a14540 to 00a1456b has its CatchHandler @ 00a14710 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b405ac(lVar13,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01459f68,0);
		//                     /* try { // try from 00a14574 to 00a1457f has its CatchHandler @ 00a14704 */
		//         uVar10 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//         if (lVar13 == 0) {
		//                     /* try { // try from 00a1458c to 00a145a3 has its CatchHandler @ 00a1470c */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00b409e8(lVar13,uVar10,0);
		//       }
		//     }
		// LAB_00a145a4:
		//     plVar8 = *(long **)(unaff_x29 + -0x98);
		//     if (plVar8 == (long *)0x0) {
		//                     /* try { // try from 00a145b4 to 00a145cb has its CatchHandler @ 00a147b0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b40740(plVar8,lVar13,0);
		//   } while( true );
		//   while( true ) {
		//     uVar7 = uVar7 + 1;
		//     puVar15 = puVar15 + 4;
		//     if (*(ushort *)(lVar13 + 0x11e) <= uVar7) break;
		//     if (*(long *)(puVar15 + -2) == *(long *)puVar2) {
		//       puVar9 = (undefined8 *)(lVar13 + (ulong)*puVar15 * 0x10 + 0x128);
		//       goto LAB_00a14868;
		//     }
		//   }
		// LAB_00a1484c:
		//                     /* try { // try from 00a1484c to 00a14873 has its CatchHandler @ 00a14a5c */
		//   puVar9 = (undefined8 *)FUN_004ebb78(plVar17,*(long *)puVar2,0);
		// LAB_00a14868:
		//   (*(code *)*puVar9)(plVar17,puVar9[1]);
		// LAB_00a14874:
		//   piVar18 = *(int **)(unaff_x29 + -0xa0);
		// LAB_00a148bc:
		//   if (*(char *)(unaff_x29 + -0x74) != '\0') {
		//     thunk_FUN_005529fc(uVar19,0);
		//   }
		//   iVar6 = *piVar18;
		//   if (iVar6 != 0x247) {
		//     plVar17 = (long *)FUN_009b16c8(*(undefined8 *)(unaff_x20 + 0x30),0);
		//                     /* try { // try from 00a1493c to 00a14947 has its CatchHandler @ 00a14a6c */
		//     plVar11 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01431738);
		//                     /* try { // try from 00a14948 to 00a14957 has its CatchHandler @ 00a14a68 */
		//     FUN_00935e34(plVar11,plVar17,0);
		//     if (plVar8 == (long *)0x0) {
		//                     /* try { // try from 00a1495c to 00a14977 has its CatchHandler @ 00a14a70 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar19 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//     if (plVar11 == (long *)0x0) {
		//                     /* try { // try from 00a1497c to 00a149ab has its CatchHandler @ 00a14a74 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar11 + 0x208))(plVar11,uVar19,*(undefined8 *)(*plVar11 + 0x210));
		//     (**(code **)(*plVar11 + 0x1c8))(plVar11,*(undefined8 *)(*plVar11 + 0x1d0));
		//     piVar18[(int)(uint)(iVar6 != 0x214)] = 0x247;
		//     if (plVar17 != (long *)0x0) {
		//       lVar13 = *plVar17;
		//       if ((ulong)*(ushort *)(lVar13 + 0x11e) != 0) {
		//         uVar7 = 0;
		//         puVar15 = (uint *)(*(long *)(lVar13 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(puVar15 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//             puVar9 = (undefined8 *)(lVar13 + (ulong)*puVar15 * 0x10 + 0x128);
		//             goto LAB_00a14a18;
		//           }
		//           uVar7 = uVar7 + 1;
		//           puVar15 = puVar15 + 4;
		//         } while (uVar7 < *(ushort *)(lVar13 + 0x11e));
		//       }
		//       puVar9 = (undefined8 *)FUN_004ebb78(plVar17,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_00a14a18:
		//       (*(code *)*puVar9)(plVar17,puVar9[1]);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA14638
	public void ChooseMetadata(ISavedGameMetadata chosenMetadata) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$ChooseMetadata @ 0xA14638
		// // public void ChooseMetadata(ISavedGameMetadata chosenMetadata) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a14a28) */
		// /* WARNING: Removing unreachable block (ram,0x00a1491c) */
		// /* WARNING: Removing unreachable block (ram,0x00a148d4) */
		// /* WARNING: Removing unreachable block (ram,0x00a14878) */
		//
		// void FUN_00a14638(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   undefined8 *puVar4;
		//   undefined8 uVar5;
		//   long *plVar6;
		//   long lVar7;
		//   long *plVar8;
		//   long lVar9;
		//   ulong uVar10;
		//   uint *puVar11;
		//   long *plVar12;
		//   undefined8 *unaff_x20;
		//   uint uVar13;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   int *piVar14;
		//   undefined8 unaff_x26;
		//   undefined8 *unaff_x27;
		//   long *unaff_x28;
		//   long unaff_x29;
		//
		// code_r0x00a14638:
		//   if (unaff_x23 == 0) {
		//                     /* try { // try from 00a14648 to 00a1465f has its CatchHandler @ 00a146d8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b409e8(unaff_x23,param_1,0);
		// LAB_00a145a4:
		//   plVar12 = *(long **)(unaff_x29 + -0x98);
		//   if (plVar12 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b40740(plVar12,unaff_x23,0);
		//   if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//     uVar10 = 0;
		//     puVar11 = (uint *)(*(long *)(lVar9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar11 + -2) == *unaff_x21) {
		//         puVar4 = (undefined8 *)(lVar9 + (ulong)*puVar11 * 0x10 + 0x128);
		//         goto LAB_00a13fbc;
		//       }
		//       uVar10 = uVar10 + 1;
		//       puVar11 = puVar11 + 4;
		//     } while (uVar10 < *(ushort *)(lVar9 + 0x11e));
		//   }
		//   puVar4 = (undefined8 *)FUN_004ebb78();
		// LAB_00a13fbc:
		//   uVar10 = (*(code *)*puVar4)();
		//   if ((uVar10 & 1) == 0) {
		//     lVar9 = *(long *)(unaff_x29 + -0xa8);
		//     **(undefined4 **)(unaff_x29 + -0xa0) = 0x214;
		//     puVar3 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a14804 to 00a1480f has its CatchHandler @ 00a14a58 */
		//     plVar6 = (long *)FUN_0052cb94();
		//     if (plVar6 == (long *)0x0) goto LAB_00a14874;
		//     lVar7 = *plVar6;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto LAB_00a1484c;
		//     uVar10 = 0;
		//     puVar11 = (uint *)(*(long *)(lVar7 + 0xb0) + 8);
		//     goto LAB_00a14830;
		//   }
		//   if (unaff_x22 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//     uVar10 = 0;
		//     piVar14 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar14 + -2) == *unaff_x21) {
		//         puVar4 = (undefined8 *)(lVar9 + (ulong)(*piVar14 + 1) * 0x10 + 0x128);
		//         goto LAB_00a14030;
		//       }
		//       uVar10 = uVar10 + 1;
		//       piVar14 = piVar14 + 4;
		//     } while (uVar10 < *(ushort *)(lVar9 + 0x11e));
		//   }
		//   puVar4 = (undefined8 *)FUN_004ebb78();
		// LAB_00a14030:
		//   uVar5 = (*(code *)*puVar4)();
		//   puVar4 = (undefined8 *)FUN_004e1608(uVar5,*unaff_x27);
		//   uVar5 = *puVar4;
		//   *(undefined8 *)(unaff_x29 + -0x88) = puVar4[1];
		//   *(undefined8 *)(unaff_x29 + -0x90) = uVar5;
		//   plVar12 = (long *)FUN_00a4f768(unaff_x29 + -0x90,0);
		//   unaff_x23 = thunk_FUN_0052cc84(*unaff_x28);
		//   FUN_00b405a4(unaff_x23,*unaff_x20,0);
		//   plVar6 = (long *)FUN_00a4f760(unaff_x29 + -0x90,0);
		//   if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((plVar6 != (long *)0x0) && (*plVar6 != *(long *)PTR_DAT_01434ec0)) {
		//     FUN_005555dc(unaff_x29 + -0x70,*(undefined8 *)(*plVar6 + 0x40));
		//     uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x70));
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   uVar5 = FUN_00b4145c(plVar6,0);
		//   if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01424ef0,uVar5,0);
		//   if (plVar12 != (long *)0x0) {
		//     lVar9 = *plVar12;
		//     if (lVar9 == *(long *)PTR_DAT_01434ec0) {
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01441b70,0);
		//       if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       if (*plVar12 != *(long *)PTR_DAT_01434ec0) {
		//         FUN_005555dc(unaff_x29 + -0x68,*(undefined8 *)(*plVar12 + 0x40));
		//         uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x68));
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       uVar5 = FUN_00b4145c(plVar12,0);
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b409e8(unaff_x23,uVar5,0);
		//     }
		//     else if (lVar9 == *(long *)PTR_DAT_01457af8) {
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01440840,0);
		//       uVar5 = (**(code **)(*plVar12 + 0x158))(plVar12,*(undefined8 *)(*plVar12 + 0x160));
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b409e8(unaff_x23,uVar5,0);
		//     }
		//     else {
		//       if (lVar9 != *(long *)PTR_DAT_0145da50) goto LAB_00a14164;
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01459f68,0);
		//       uVar5 = (**(code **)(*plVar12 + 0x158))(plVar12,*(undefined8 *)(*plVar12 + 0x160));
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b409e8(unaff_x23,uVar5,0);
		//     }
		//     goto LAB_00a145a4;
		//   }
		// LAB_00a14164:
		//   lVar9 = FUN_0052cb94(plVar12,*(undefined8 *)PTR_DAT_0144fe78);
		//   if (lVar9 != 0) {
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_01453840,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01420190 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01420190 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if (plVar12 == (long *)0x0) {
		//       lVar9 = 0;
		//     }
		//     else {
		//       uVar5 = *(undefined8 *)PTR_DAT_0144fe78;
		//       lVar9 = FUN_0052cb94(plVar12,uVar5);
		//       if (lVar9 == 0) {
		//         FUN_005555dc(unaff_x29 + -0x60,*(undefined8 *)(*plVar12 + 0x40),uVar5);
		//         uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x60));
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//     }
		//     uVar5 = FUN_00a64ce0(lVar9,0);
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b409e8(unaff_x23,uVar5,0);
		//     goto LAB_00a145a4;
		//   }
		//   if (plVar12 != (long *)0x0) {
		//     bVar2 = *(byte *)(*(long *)PTR_DAT_01442168 + 0x120);
		//     if ((bVar2 <= *(byte *)(*plVar12 + 0x120)) &&
		//        (*(long *)(*(long *)(*plVar12 + 200) + (ulong)bVar2 * 8 + -8) == *(long *)PTR_DAT_01442168))
		//     goto LAB_00a145d0;
		//   }
		//   lVar9 = FUN_0052cb94(plVar12,*(undefined8 *)PTR_DAT_014207d8);
		//   if (lVar9 != 0) {
		//     if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_014517a0,0);
		//     *(undefined8 *)(unaff_x29 + -0xb0) = unaff_x26;
		//     if (plVar12 == (long *)0x0) {
		//       lVar9 = 0;
		//     }
		//     else {
		//       uVar5 = *(undefined8 *)PTR_DAT_014207d8;
		//       lVar9 = FUN_0052cb94(plVar12,uVar5);
		//       if (lVar9 == 0) {
		//         FUN_005555dc(unaff_x29 + -0x58,*(undefined8 *)(*plVar12 + 0x40),uVar5);
		//         uVar5 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x58));
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//     }
		//     uVar13 = 0;
		//     while( true ) {
		//       unaff_x26 = *(undefined8 *)(unaff_x29 + -0xb0);
		//       if (lVar9 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar9 + 0x18) <= (int)uVar13) break;
		//       if (*(uint *)(lVar9 + 0x18) <= uVar13) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       uVar5 = *(undefined8 *)(lVar9 + (long)(int)uVar13 * 8 + 0x20);
		//       lVar7 = thunk_FUN_0052cc84(*unaff_x28);
		//       FUN_00b405a4(lVar7,*(undefined8 *)PTR_DAT_01441b70,0);
		//       if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar5 = FUN_00b4145c(uVar5,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b409e8(lVar7,uVar5,0);
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b40740(unaff_x23,lVar7,0);
		//       uVar13 = uVar13 + 1;
		//     }
		//   }
		//   goto LAB_00a145a4;
		// LAB_00a145d0:
		//   if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b405ac(unaff_x23,*(undefined8 *)PTR_DAT_01434c18,*(undefined8 *)PTR_DAT_0142ad80,0);
		//   uVar5 = (**(code **)(*plVar12 + 0x158))(plVar12,*(undefined8 *)(*plVar12 + 0x160));
		//   if (((*(byte *)(*unaff_x28 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x28 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   param_1 = FUN_00b4145c(uVar5,0);
		//   goto code_r0x00a14638;
		//   while( true ) {
		//     uVar10 = uVar10 + 1;
		//     puVar11 = puVar11 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar10) break;
		// LAB_00a14830:
		//     if (*(long *)(puVar11 + -2) == *(long *)puVar3) {
		//       puVar4 = (undefined8 *)(lVar7 + (ulong)*puVar11 * 0x10 + 0x128);
		//       goto LAB_00a14868;
		//     }
		//   }
		// LAB_00a1484c:
		//                     /* try { // try from 00a1484c to 00a14873 has its CatchHandler @ 00a14a5c */
		//   puVar4 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar3,0);
		// LAB_00a14868:
		//   (*(code *)*puVar4)(plVar6,puVar4[1]);
		// LAB_00a14874:
		//   piVar14 = *(int **)(unaff_x29 + -0xa0);
		//   if (*(char *)(unaff_x29 + -0x74) != '\0') {
		//     thunk_FUN_005529fc(unaff_x26,0);
		//   }
		//   iVar1 = *piVar14;
		//   if (iVar1 != 0x247) {
		//     plVar6 = (long *)FUN_009b16c8(*(undefined8 *)(lVar9 + 0x30),0);
		//                     /* try { // try from 00a1493c to 00a14947 has its CatchHandler @ 00a14a6c */
		//     plVar8 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01431738);
		//                     /* try { // try from 00a14948 to 00a14957 has its CatchHandler @ 00a14a68 */
		//     FUN_00935e34(plVar8,plVar6,0);
		//     if (plVar12 == (long *)0x0) {
		//                     /* try { // try from 00a1495c to 00a14977 has its CatchHandler @ 00a14a70 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = (**(code **)(*plVar12 + 0x158))(plVar12,*(undefined8 *)(*plVar12 + 0x160));
		//     if (plVar8 == (long *)0x0) {
		//                     /* try { // try from 00a1497c to 00a149ab has its CatchHandler @ 00a14a74 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x208))(plVar8,uVar5,*(undefined8 *)(*plVar8 + 0x210));
		//     (**(code **)(*plVar8 + 0x1c8))(plVar8,*(undefined8 *)(*plVar8 + 0x1d0));
		//     piVar14[(int)(uint)(iVar1 != 0x214)] = 0x247;
		//     if (plVar6 != (long *)0x0) {
		//       lVar9 = *plVar6;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar10 = 0;
		//         puVar11 = (uint *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(puVar11 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//             puVar4 = (undefined8 *)(lVar9 + (ulong)*puVar11 * 0x10 + 0x128);
		//             goto LAB_00a14a18;
		//           }
		//           uVar10 = uVar10 + 1;
		//           puVar11 = puVar11 + 4;
		//         } while (uVar10 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_00a14a18:
		//       (*(code *)*puVar4)(plVar6,puVar4[1]);
		//     }
		//   }
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0xA149F8
	private void <ResolveConflict>b__8_0(AndroidJavaObject dataOrConflict) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$<ResolveConflict>b__8_0 @ 0xA149F8
		// // private void <ResolveConflict>b__8_0(AndroidJavaObject dataOrConflict) { }
		//
		// void FUN_00a149f8(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined1 in_CY;
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong in_x10;
		//   uint *in_x11;
		//   long unaff_x19;
		//
		//   do {
		//     if ((bool)in_CY) {
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a14a18:
		//       (*(code *)*puVar1)();
		//       if (unaff_x19 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c();
		//       }
		//       return;
		//     }
		//     if (*(long *)(in_x11 + -2) == param_3) {
		//       puVar1 = (undefined8 *)(param_1 + (ulong)*in_x11 * 0x10 + 0x128);
		//       goto LAB_00a14a18;
		//     }
		//     in_x10 = in_x10 + 1;
		//     in_CY = in_x9 <= in_x10;
		//     in_x11 = in_x11 + 4;
		//   } while( true );
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0xA14A28
	private void <ResolveConflict>b__8_1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$<ResolveConflict>b__8_1 @ 0xA14A28
		// // private void <ResolveConflict>b__8_1(AndroidJavaObject exception) { }
		//
		// void FUN_00a14a28(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0xA14B6C
	private void <ChooseMetadata>b__9_0(AndroidJavaObject dataOrConflict) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$<ChooseMetadata>b__9_0 @ 0xA14B6C
		// // private void <ChooseMetadata>b__9_0(AndroidJavaObject dataOrConflict) { }
		//
		// void FUN_00a14b6c(void)
		//
		// {
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0xA14B9C
	private void <ChooseMetadata>b__9_1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.AndroidConflictResolver$$<ChooseMetadata>b__9_1 @ 0xA14B9C
		// // private void <ChooseMetadata>b__9_1(AndroidJavaObject exception) { }
		//
		// void _Unwind_Resume(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}
}
