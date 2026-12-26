// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4080 | Namespace: GooglePlayGames.Android | Type: AndroidSavedGameClient
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidSavedGameClient : ISavedGameClient
{
	// Fields
	private static readonly Regex ValidFilenameRegex; // 0x0
	private AndroidJavaObject mSnapshotsClient; // 0x10
	private AndroidClient mAndroidClient; // 0x18

	// Methods

	// RVA: 0xA1008C
	public void .ctor(AndroidClient androidClient, AndroidJavaObject account) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$.ctor @ 0xA1008C
		// // public void .ctor(AndroidClient androidClient, AndroidJavaObject account) { }
		//
		// void FUN_00a1008c(void)
		//
		// {
		//   FUN_00a100a4();
		//   return;
		// }
	}

	// RVA: 0xA102DC
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$OpenWithAutomaticConflictResolution @ 0xA102DC
		// // public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }
		//
		// void FUN_00a102dc(undefined8 param_1)
		//
		// {
		//   uint uVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   uint uVar4;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 *unaff_x25;
		//   undefined8 *unaff_x26;
		//   long unaff_x27;
		//
		//   do {
		//     FUN_00a12520(param_1);
		//     do {
		//       uVar1 = (int)unaff_x27 + 1;
		//       uVar4 = (uint)*(undefined8 *)(unaff_x20 + 0x18);
		//       if ((int)uVar4 <= (int)uVar1) {
		//         return;
		//       }
		//       unaff_x27 = (long)(int)uVar1;
		//       if (uVar4 <= uVar1) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       uVar2 = *(undefined8 *)(unaff_x20 + unaff_x27 * 8 + 0x20);
		//       uVar3 = FUN_009b040c(uVar2,0);
		//     } while ((uVar3 & 1) == 0);
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     param_1 = FUN_0092c12c(uVar2,*unaff_x25,0);
		//     uVar2 = FUN_0092c12c(uVar2,*unaff_x26,0);
		//     uVar3 = FUN_009b040c(uVar2,0);
		//     if ((uVar3 & 1) != 0) {
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a122a4(param_1);
		//       if ((uVar3 != unaff_x19) || ((long)(uVar3 | unaff_x19) < 0)) {
		//         FUN_009b0374(uVar2,1,0);
		//       }
		//     }
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA10A6C
	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$OpenWithManualConflictResolution @ 0xA10A6C
		// // public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }
		//
		// void FUN_00a10a6c(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   long in_x10;
		//   ulong uVar3;
		//   uint *puVar4;
		//   long *unaff_x20;
		//   long unaff_x21;
		//
		//   lVar2 = *unaff_x20;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     puVar4 = (uint *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar4 + -2) == **(long **)(in_x10 + 0x7e0)) {
		//         puVar1 = (undefined8 *)(lVar2 + (ulong)*puVar4 * 0x10 + 0x128);
		//         goto LAB_00a10ac4;
		//       }
		//       uVar3 = uVar3 + 1;
		//       puVar4 = puVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//                     /* try { // try from 00a10aa8 to 00a10acf has its CatchHandler @ 00a10b18 */
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a10ac4:
		//   (*(code *)*puVar1)();
		//   if (unaff_x21 != 0) {
		//                     /* try { // try from 00a10ad4 to 00a10ae3 has its CatchHandler @ 00a10b14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c();
		//   }
		//   return;
		// }
	}

	// RVA: 0xA10660
	private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$InternalOpen @ 0xA10660
		// // private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a10ad4) */
		// /* WARNING: Removing unreachable block (ram,0x00a10a18) */
		//
		// void FUN_00a10660(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long *plVar9;
		//   undefined8 *puVar10;
		//   long *plVar11;
		//   int *piVar12;
		//   uint *puVar13;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   int *unaff_x24;
		//   long unaff_x29;
		//
		//                     /* try { // try from 00a10660 to 00a1068f has its CatchHandler @ 00a1091c */
		//   FUN_00933dc8();
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = (**(code **)(*unaff_x21 + 0x1e8))();
		//   if (lVar5 == 0) {
		//                     /* try { // try from 00a10694 to 00a106a7 has its CatchHandler @ 00a10918 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_00bd47c8(lVar5,0);
		//   puVar1 = PTR_DAT_01442380;
		//   if (iVar4 == 0) {
		//     *unaff_x24 = 0xff;
		//     goto joined_r0x00a10a64;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01442380 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01442380 + 0xd8) == 0)) {
		//                     /* try { // try from 00a106c8 to 00a106db has its CatchHandler @ 00a10908 */
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00b41678(lVar5,0);
		//   if (lVar5 == 0) {
		//                     /* try { // try from 00a106e0 to 00a106f3 has its CatchHandler @ 00a1090c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = FUN_00b40e80(lVar5,0);
		//                     /* try { // try from 00a10700 to 00a10707 has its CatchHandler @ 00a10904 */
		//   uVar7 = thunk_FUN_00bd73c0(uVar6,*(undefined8 *)PTR_DAT_014254e0,0);
		//   if ((uVar7 & 1) != 0) {
		//     if (lVar5 == 0) {
		//                     /* try { // try from 00a10710 to 00a10723 has its CatchHandler @ 00a10900 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00b40e78(lVar5,0);
		//     if (lVar8 != 0) {
		//       if (lVar5 == 0) {
		//                     /* try { // try from 00a1072c to 00a10743 has its CatchHandler @ 00a108fc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       plVar9 = (long *)FUN_00b40e78(lVar5,0);
		//       if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a10748 to 00a10767 has its CatchHandler @ 00a108f8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       plVar9 = (long *)(**(code **)(*plVar9 + 0x378))(plVar9,*(undefined8 *)(*plVar9 + 0x380));
		//       puVar3 = PTR_DAT_0144fe68;
		//       puVar2 = PTR_DAT_014329a8;
		//       do {
		//         if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a1077c to 00a107e3 has its CatchHandler @ 00a10958 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = *plVar9;
		//         lVar5 = *(long *)puVar3;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar7 = 0;
		//           puVar13 = (uint *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar13 + -2) == lVar5) {
		//               puVar10 = (undefined8 *)(lVar8 + (ulong)*puVar13 * 0x10 + 0x128);
		//               goto LAB_00a107d8;
		//             }
		//             uVar7 = uVar7 + 1;
		//             puVar13 = puVar13 + 4;
		//           } while (uVar7 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         puVar10 = (undefined8 *)FUN_004ebb78(plVar9,lVar5,0);
		// LAB_00a107d8:
		//         uVar7 = (*(code *)*puVar10)(plVar9,puVar10[1]);
		//         if ((uVar7 & 1) == 0) {
		//           *unaff_x24 = 0xb4;
		//           puVar1 = PTR_DAT_0142f7e0;
		//                     /* try { // try from 00a10988 to 00a10993 has its CatchHandler @ 00a10b0c */
		//           plVar9 = (long *)FUN_0052cb94(plVar9,*(undefined8 *)PTR_DAT_0142f7e0);
		//           if (plVar9 == (long *)0x0) goto LAB_00a10a14;
		//           lVar5 = *plVar9;
		//           if ((ulong)*(ushort *)(lVar5 + 0x11e) == 0) goto LAB_00a109d0;
		//           uVar7 = 0;
		//           puVar13 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//           goto LAB_00a109b4;
		//         }
		//         if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a107ec to 00a1085b has its CatchHandler @ 00a10954 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar8 = *plVar9;
		//         lVar5 = *(long *)puVar3;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar7 = 0;
		//           piVar12 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar12 + -2) == lVar5) {
		//               puVar10 = (undefined8 *)(lVar8 + (ulong)(*piVar12 + 1) * 0x10 + 0x128);
		//               goto LAB_00a1084c;
		//             }
		//             uVar7 = uVar7 + 1;
		//             piVar12 = piVar12 + 4;
		//           } while (uVar7 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         puVar10 = (undefined8 *)FUN_004ebb78(plVar9,lVar5,1);
		// LAB_00a1084c:
		//         plVar11 = (long *)(*(code *)*puVar10)(plVar9,puVar10[1]);
		//         if (plVar11 == (long *)0x0) {
		//                     /* try { // try from 00a10898 to 00a108af has its CatchHandler @ 00a10950 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*plVar11 != *(long *)puVar1) {
		//                     /* try { // try from 00a10874 to 00a1087b has its CatchHandler @ 00a10948 */
		//           FUN_005555dc(unaff_x29 + -0x48,*(undefined8 *)(*plVar11 + 0x40));
		//                     /* try { // try from 00a10880 to 00a10883 has its CatchHandler @ 00a1092c */
		//           uVar6 = FUN_0051f818(*(undefined8 *)(unaff_x29 + -0x48));
		//                     /* try { // try from 00a10884 to 00a1088f has its CatchHandler @ 00a10928 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         uVar6 = FUN_00b40e80(plVar11,0);
		//                     /* try { // try from 00a108b4 to 00a108bb has its CatchHandler @ 00a1094c */
		//         uVar7 = thunk_FUN_00bd73c0(uVar6,*(undefined8 *)puVar2,0);
		//         if ((uVar7 & 1) != 0) {
		//                     /* try { // try from 00a108c0 to 00a108cb has its CatchHandler @ 00a10944 */
		//           FUN_00a10c98();
		//         }
		//       } while( true );
		//     }
		//   }
		//   iVar4 = -1;
		//   goto LAB_00a10a54;
		//   while( true ) {
		//     uVar7 = uVar7 + 1;
		//     puVar13 = puVar13 + 4;
		//     if (*(ushort *)(lVar5 + 0x11e) <= uVar7) break;
		// LAB_00a109b4:
		//     if (*(long *)(puVar13 + -2) == *(long *)puVar1) {
		//       puVar10 = (undefined8 *)(lVar5 + (ulong)*puVar13 * 0x10 + 0x128);
		//       goto LAB_00a10a08;
		//     }
		//   }
		// LAB_00a109d0:
		//                     /* try { // try from 00a109d0 to 00a109db has its CatchHandler @ 00a10b10 */
		//   puVar10 = (undefined8 *)FUN_004ebb78(plVar9,*(long *)puVar1,0);
		// LAB_00a10a08:
		//                     /* try { // try from 00a10a0c to 00a10a13 has its CatchHandler @ 00a10b10 */
		//   (*(code *)*puVar10)(plVar9,puVar10[1]);
		// LAB_00a10a14:
		//   iVar4 = -(uint)(*unaff_x24 == 0xb4);
		// LAB_00a10a54:
		//   unaff_x24[(long)iVar4 + 1] = 0xc0;
		// joined_r0x00a10a64:
		//   if (unaff_x20 != (long *)0x0) {
		//     lVar5 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//       uVar7 = 0;
		//       puVar13 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar13 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar10 = (undefined8 *)(lVar5 + (ulong)*puVar13 * 0x10 + 0x128);
		//           goto LAB_00a10ac4;
		//         }
		//         uVar7 = uVar7 + 1;
		//         puVar13 = puVar13 + 4;
		//       } while (uVar7 < *(ushort *)(lVar5 + 0x11e));
		//     }
		//                     /* try { // try from 00a10aa8 to 00a10acf has its CatchHandler @ 00a10b18 */
		//     puVar10 = (undefined8 *)FUN_004ebb78();
		// LAB_00a10ac4:
		//     (*(code *)*puVar10)();
		//   }
		//   return;
		// }
	}

	// RVA: 0xA10CE4
	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$ReadBinaryData @ 0xA10CE4
		// // public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback) { }
		//
		// void FUN_00a10ce4(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA10F64
	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$ShowSelectSavedGameUI @ 0xA10F64
		// // public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback) { }
		//
		// void FUN_00a10f64(void)
		//
		// {
		//   long *unaff_x20;
		//
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a11094 to 00a110b7 has its CatchHandler @ 00a114d0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*unaff_x20 + 0x2a8))();
		//   return;
		// }
	}

	// RVA: 0xA110AC
	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$CommitUpdate @ 0xA110AC
		// // public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback) { }
		//
		// void FUN_00a110ac(void)
		//
		// {
		//   code *in_x9;
		//
		//   (*in_x9)();
		//   return;
		// }
	}

	// RVA: 0xA12164
	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$FetchAllSavedGames @ 0xA12164
		// // public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback) { }
		//
		// undefined8 FUN_00a12164(void)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x19 == 0) {
		//     in_stack_00000008 = 0xffffffffffffffff;
		//   }
		//   else {
		//     FUN_00bda05c();
		//     FUN_00bd47c8();
		//     uVar1 = FUN_00bd86c0();
		//     uVar2 = FUN_0093e8a4(uVar1,&stack0x00000008,0);
		//     if ((uVar2 & 1) == 0) {
		//       in_stack_00000008 = 0xffffffffffffffff;
		//     }
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0xA124A4
	public void Delete(ISavedGameMetadata metadata) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$Delete @ 0xA124A4
		// // public void Delete(ISavedGameMetadata metadata) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA10C14
	private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$AddOnFailureListenerWithSignOut @ 0xA10C14
		// // private void AddOnFailureListenerWithSignOut(AndroidJavaObject task, Action<AndroidJavaObject> callback) { }
		//
		// void FUN_00a10c14(long param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//
		//   (**(code **)(param_1 + 0x248))(param_2,*(undefined8 *)(param_1 + 0x250));
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144da48);
		//   FUN_00bd19b4(uVar1,*(undefined8 *)PTR_DAT_01449f00,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01429388);
		// }
	}

	// RVA: 0xA1052C
	private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$ToOnGameThread @ 0xA1052C
		// // private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback) { }
		//
		// void FUN_00a1052c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   if (((*(byte *)(**(long **)(param_1 + 0x960) + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(**(long **)(param_1 + 0x960) + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00a129ec();
		//   lVar2 = *(long *)PTR_DAT_0143da50;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   FUN_0092c12c(uVar1,*(undefined8 *)PTR_DAT_0144f508,0);
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00bdb97c();
		//   return;
		// }
	}

	// RVA: 0xA105C8
	internal static bool IsValidFilename(string filename) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$IsValidFilename @ 0xA105C8
		// // internal static bool IsValidFilename(string filename) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a10ad4) */
		// /* WARNING: Removing unreachable block (ram,0x00a10a18) */
		//
		// void FUN_00a105c8(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   int iVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   long *plVar9;
		//   long lVar10;
		//   long lVar11;
		//   undefined8 *puVar12;
		//   long *plVar13;
		//   int *piVar14;
		//   uint *puVar15;
		//   undefined8 uStack_8;
		//
		//   if ((DAT_014f0ee4 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01435d10);
		//     DAT_014f0ee4 = 1;
		//   }
		//   uVar6 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142b660);
		//   FUN_00a50538(uVar6,0);
		//   *(undefined8 *)(param_1 + 0x28) = uVar6;
		//   uVar7 = FUN_009af0e8(*(undefined8 *)(param_1 + 0x30),0);
		//   if ((uVar7 & 1) == 0) {
		//     return;
		//   }
		//                     /* try { // try from 00a10640 to 00a1064b has its CatchHandler @ 00a10914 */
		//   plVar8 = (long *)FUN_009b18d0(*(undefined8 *)(param_1 + 0x30),0);
		//                     /* try { // try from 00a10658 to 00a1065f has its CatchHandler @ 00a10910 */
		//   plVar9 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01453bd0);
		//                     /* try { // try from 00a10660 to 00a1068f has its CatchHandler @ 00a1091c */
		//   FUN_00933dc8(plVar9,plVar8,0);
		//   if (plVar9 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar10 = (**(code **)(*plVar9 + 0x1e8))(plVar9,*(undefined8 *)(*plVar9 + 0x1f0));
		//   if (lVar10 == 0) {
		//                     /* try { // try from 00a10694 to 00a106a7 has its CatchHandler @ 00a10918 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar5 = FUN_00bd47c8(lVar10,0);
		//   puVar3 = PTR_DAT_01442380;
		//   if (iVar5 != 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01442380 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01442380 + 0xd8) == 0)) {
		//                     /* try { // try from 00a106c8 to 00a106db has its CatchHandler @ 00a10908 */
		//       FUN_005013d0();
		//     }
		//     lVar10 = FUN_00b41678(lVar10,0);
		//     if (lVar10 == 0) {
		//                     /* try { // try from 00a106e0 to 00a106f3 has its CatchHandler @ 00a1090c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_00b40e80(lVar10,0);
		//                     /* try { // try from 00a10700 to 00a10707 has its CatchHandler @ 00a10904 */
		//     uVar7 = thunk_FUN_00bd73c0(uVar6,*(undefined8 *)PTR_DAT_014254e0,0);
		//     if ((uVar7 & 1) != 0) {
		//       if (lVar10 == 0) {
		//                     /* try { // try from 00a10710 to 00a10723 has its CatchHandler @ 00a10900 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar11 = FUN_00b40e78(lVar10,0);
		//       if (lVar11 != 0) {
		//         if (lVar10 == 0) {
		//                     /* try { // try from 00a1072c to 00a10743 has its CatchHandler @ 00a108fc */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         plVar9 = (long *)FUN_00b40e78(lVar10,0);
		//         if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a10748 to 00a10767 has its CatchHandler @ 00a108f8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         plVar9 = (long *)(**(code **)(*plVar9 + 0x378))(plVar9,*(undefined8 *)(*plVar9 + 0x380));
		//         puVar4 = PTR_DAT_0144fe68;
		//         puVar2 = PTR_DAT_014329a8;
		//         do {
		//           if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a1077c to 00a107e3 has its CatchHandler @ 00a10958 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = *plVar9;
		//           lVar10 = *(long *)puVar4;
		//           if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//             uVar7 = 0;
		//             puVar15 = (uint *)(*(long *)(lVar11 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(puVar15 + -2) == lVar10) {
		//                 puVar12 = (undefined8 *)(lVar11 + (ulong)*puVar15 * 0x10 + 0x128);
		//                 goto LAB_00a107d8;
		//               }
		//               uVar7 = uVar7 + 1;
		//               puVar15 = puVar15 + 4;
		//             } while (uVar7 < *(ushort *)(lVar11 + 0x11e));
		//           }
		//           puVar12 = (undefined8 *)FUN_004ebb78(plVar9,lVar10,0);
		// LAB_00a107d8:
		//           uVar7 = (*(code *)*puVar12)(plVar9,puVar12[1]);
		//           puVar1 = PTR_DAT_0142f7e0;
		//           if ((uVar7 & 1) == 0) {
		//                     /* try { // try from 00a10988 to 00a10993 has its CatchHandler @ 00a10b0c */
		//             plVar9 = (long *)FUN_0052cb94(plVar9,*(undefined8 *)PTR_DAT_0142f7e0);
		//             if (plVar9 == (long *)0x0) break;
		//             lVar10 = *plVar9;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) == 0) goto LAB_00a109d0;
		//             uVar7 = 0;
		//             puVar15 = (uint *)(*(long *)(lVar10 + 0xb0) + 8);
		//             goto LAB_00a109b4;
		//           }
		//           if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a107ec to 00a1085b has its CatchHandler @ 00a10954 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = *plVar9;
		//           lVar10 = *(long *)puVar4;
		//           if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//             uVar7 = 0;
		//             piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar14 + -2) == lVar10) {
		//                 puVar12 = (undefined8 *)(lVar11 + (ulong)(*piVar14 + 1) * 0x10 + 0x128);
		//                 goto LAB_00a1084c;
		//               }
		//               uVar7 = uVar7 + 1;
		//               piVar14 = piVar14 + 4;
		//             } while (uVar7 < *(ushort *)(lVar11 + 0x11e));
		//           }
		//           puVar12 = (undefined8 *)FUN_004ebb78(plVar9,lVar10,1);
		// LAB_00a1084c:
		//           plVar13 = (long *)(*(code *)*puVar12)(plVar9,puVar12[1]);
		//           if (plVar13 == (long *)0x0) {
		//                     /* try { // try from 00a10898 to 00a108af has its CatchHandler @ 00a10950 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*plVar13 != *(long *)puVar3) {
		//                     /* try { // try from 00a10874 to 00a1087b has its CatchHandler @ 00a10948 */
		//             FUN_005555dc(&uStack_8,*(undefined8 *)(*plVar13 + 0x40));
		//                     /* try { // try from 00a10880 to 00a10883 has its CatchHandler @ 00a1092c */
		//             uVar6 = FUN_0051f818(uStack_8);
		//                     /* try { // try from 00a10884 to 00a1088f has its CatchHandler @ 00a10928 */
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           uVar6 = FUN_00b40e80(plVar13,0);
		//                     /* try { // try from 00a108b4 to 00a108bb has its CatchHandler @ 00a1094c */
		//           uVar7 = thunk_FUN_00bd73c0(uVar6,*(undefined8 *)puVar2,0);
		//           if ((uVar7 & 1) != 0) {
		//                     /* try { // try from 00a108c0 to 00a108cb has its CatchHandler @ 00a10944 */
		//             FUN_00a10c98(param_1,plVar13);
		//           }
		//         } while( true );
		//       }
		//     }
		//   }
		//   goto joined_r0x00a10a64;
		//   while( true ) {
		//     uVar7 = uVar7 + 1;
		//     puVar15 = puVar15 + 4;
		//     if (*(ushort *)(lVar10 + 0x11e) <= uVar7) break;
		// LAB_00a109b4:
		//     if (*(long *)(puVar15 + -2) == *(long *)puVar1) {
		//       puVar12 = (undefined8 *)(lVar10 + (ulong)*puVar15 * 0x10 + 0x128);
		//       goto LAB_00a10a08;
		//     }
		//   }
		// LAB_00a109d0:
		//                     /* try { // try from 00a109d0 to 00a109db has its CatchHandler @ 00a10b10 */
		//   puVar12 = (undefined8 *)FUN_004ebb78(plVar9,*(long *)puVar1,0);
		// LAB_00a10a08:
		//                     /* try { // try from 00a10a0c to 00a10a13 has its CatchHandler @ 00a10b10 */
		//   (*(code *)*puVar12)(plVar9,puVar12[1]);
		// joined_r0x00a10a64:
		//   if (plVar8 != (long *)0x0) {
		//     lVar10 = *plVar8;
		//     if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//       uVar7 = 0;
		//       puVar15 = (uint *)(*(long *)(lVar10 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar15 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar12 = (undefined8 *)(lVar10 + (ulong)*puVar15 * 0x10 + 0x128);
		//           goto LAB_00a10ac4;
		//         }
		//         uVar7 = uVar7 + 1;
		//         puVar15 = puVar15 + 4;
		//       } while (uVar7 < *(ushort *)(lVar10 + 0x11e));
		//     }
		//                     /* try { // try from 00a10aa8 to 00a10acf has its CatchHandler @ 00a10b18 */
		//     puVar12 = (undefined8 *)FUN_004ebb78(plVar8,*(long *)PTR_DAT_0142f7e0,0);
		// LAB_00a10ac4:
		//     (*(code *)*puVar12)(plVar8,puVar12[1]);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA11760
	private static AndroidJavaObject AsMetadataChange(SavedGameMetadataUpdate update) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$AsMetadataChange @ 0xA11760
		// // private static AndroidJavaObject AsMetadataChange(SavedGameMetadataUpdate update) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a117cc) */
		//
		// void FUN_00a11760(void)
		//
		// {
		//   long *unaff_x20;
		//   long *plVar1;
		//   long *unaff_x26;
		//   undefined8 in_stack_00000000;
		//
		//   (**(code **)(*unaff_x20 + 0x2a8))();
		//   plVar1 = *(long **)(*(long *)(*unaff_x26 + 0xb8) + 8);
		//   if (plVar1 != (long *)0x0) {
		//     (**(code **)(*plVar1 + 0x2a8))(plVar1);
		//     if (in_stack_00000000._4_1_ != '\0') {
		//       thunk_FUN_005529fc();
		//     }
		//     return;
		//   }
		//                     /* try { // try from 00a1178c to 00a117af has its CatchHandler @ 00a1183c */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: -1
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0xA12690
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient$$.cctor @ 0xA12690
		// // private static void .cctor() { }
		//
		// void FUN_00a12690(void)
		//
		// {
		//   long unaff_x20;
		//
		//   if (unaff_x20 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c();
		//   }
		//   return;
		// }
	}
}
}
