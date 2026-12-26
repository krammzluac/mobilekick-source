// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4091 | Namespace: GooglePlayGames.Android | Type: AndroidSnapshotMetadata
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidSnapshotMetadata : ISavedGameMetadata
{
	// Fields
	private AndroidJavaObject mJavaSnapshot; // 0x10
	private AndroidJavaObject mJavaMetadata; // 0x18
	private AndroidJavaObject mJavaContents; // 0x20

	// Properties
	public AndroidJavaObject JavaSnapshot { get; }
	public AndroidJavaObject JavaMetadata { get; }
	public AndroidJavaObject JavaContents { get; }
	public bool IsOpen { get; }
	public string Filename { get; }
	public string Description { get; }
	public string CoverImageURL { get; }
	public TimeSpan TotalTimePlayed { get; }
	public DateTime LastModifiedTimestamp { get; }

	// Methods

	// RVA: 0xA138B4
	public void .ctor(AndroidJavaObject javaSnapshot) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$.ctor @ 0xA138B4
		// // public void .ctor(AndroidJavaObject javaSnapshot) { }
		//
		// long * FUN_00a138b4(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   long *plVar10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *plVar11;
		//   undefined8 *unaff_x22;
		//   long *unaff_x23;
		//   uint uVar12;
		//   undefined1 auVar13 [16];
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = FUN_00a104f0();
		//   uVar6 = FUN_009b040c(uVar5,0);
		//   if ((uVar6 & 1) == 0) {
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     plVar10 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_014207d8,*(undefined4 *)(unaff_x20 + 0x18)
		//                                   );
		//     uVar5 = *(undefined8 *)(unaff_x20 + 0x18);
		//     if (0 < (int)uVar5) {
		//       uVar12 = 0;
		//       do {
		//         if ((uint)uVar5 <= uVar12) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         plVar11 = *(long **)(unaff_x20 + (long)(int)uVar12 * 8 + 0x20);
		//         if (plVar11 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar7 = (**(code **)(*plVar11 + 0x1a8))(plVar11,*(undefined8 *)(*plVar11 + 0x1b0));
		//         if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar7 != 0) &&
		//            (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar10 + 0x40)), lVar8 == 0)) {
		//           uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         if (*(uint *)(plVar10 + 3) <= uVar12) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         plVar10[(long)(int)uVar12 + 4] = lVar7;
		//         uVar5 = *(undefined8 *)(unaff_x20 + 0x18);
		//         uVar12 = uVar12 + 1;
		//       } while ((int)uVar12 < (int)uVar5);
		//     }
		//   }
		//   else {
		//     uVar5 = *(undefined8 *)(unaff_x19 + 0x10);
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar5 = FUN_00a104f0(uVar5);
		//     lVar7 = thunk_FUN_0052cc84(*unaff_x22);
		//     FUN_009b09b0(lVar7,uVar5,0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = FUN_009b1294(lVar7,0);
		//     lVar8 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142f4f0);
		//     FUN_00db19f8(lVar8,*(undefined8 *)PTR_DAT_014360e8);
		//     puVar1 = PTR_DAT_0142cf78;
		//     uVar12 = 0;
		//     while( true ) {
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(unaff_x20 + 0x18) <= (int)uVar12) break;
		//       if (*(uint *)(unaff_x20 + 0x18) <= uVar12) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar10 = *(long **)(unaff_x20 + (long)(int)uVar12 * 8 + 0x20);
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = (**(code **)(*plVar10 + 0x1a8))(plVar10,*(undefined8 *)(*plVar10 + 0x1b0));
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (**(code **)(*plVar10 + 0x1a8))(plVar10,*(undefined8 *)(*plVar10 + 0x1b0));
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00db25d4(lVar8,uVar5,uVar9,*(undefined8 *)puVar1);
		//       uVar12 = uVar12 + 1;
		//     }
		//     uVar12 = 0;
		//     while( true ) {
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar7 + 0x18) <= (int)uVar12) break;
		//       if (*(uint *)(lVar7 + 0x18) <= uVar12) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar10 = *(long **)(lVar7 + (long)(int)uVar12 * 8 + 0x20);
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = (**(code **)(*plVar10 + 0x1a8))(plVar10,*(undefined8 *)(*plVar10 + 0x1b0));
		//       if (plVar10 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar9 = (**(code **)(*plVar10 + 0x1a8))(plVar10,*(undefined8 *)(*plVar10 + 0x1b0));
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00db25d4(lVar8,uVar5,uVar9,*(undefined8 *)puVar1);
		//       uVar12 = uVar12 + 1;
		//     }
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00db22f0(lVar8,*(undefined8 *)PTR_DAT_0144f260);
		//     plVar10 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_014207d8,uVar4);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00db2ed4(&stack0x00000018,lVar8,*(undefined8 *)PTR_DAT_01457320);
		//     puVar3 = PTR_DAT_0144d888;
		//     puVar2 = PTR_DAT_01449610;
		//     puVar1 = PTR_DAT_01430e80;
		//     uVar12 = 0;
		//     while( true ) {
		//                     /* try { // try from 00a13bc0 to 00a13bc7 has its CatchHandler @ 00a13cf0 */
		//       uVar6 = FUN_00bf01f0(&stack0x00000018,*(undefined8 *)puVar1);
		//       if ((uVar6 & 1) == 0) break;
		//                     /* try { // try from 00a13b38 to 00a13b3f has its CatchHandler @ 00a13cf0 */
		//       auVar13 = FUN_00bf0438(&stack0x00000018,*(undefined8 *)puVar3);
		//                     /* try { // try from 00a13b48 to 00a13b57 has its CatchHandler @ 00a13cec */
		//       _in_stack_00000008 = auVar13;
		//       lVar7 = FUN_00d8d398(&stack0x00000008,*(undefined8 *)puVar2);
		//       if (plVar10 == (long *)0x0) {
		//                     /* try { // try from 00a13b5c to 00a13ba7 has its CatchHandler @ 00a13cf4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (lVar7 != 0) {
		//         lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar10 + 0x40));
		//         if (lVar8 == 0) {
		//           uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//       }
		//       if (*(uint *)(plVar10 + 3) <= uVar12) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       lVar8 = (long)(int)uVar12;
		//       uVar12 = uVar12 + 1;
		//       plVar10[lVar8 + 4] = lVar7;
		//     }
		//     FUN_00bf0444(&stack0x00000018,*(undefined8 *)PTR_DAT_0143b8a8);
		//   }
		//   return plVar10;
		// }
	}

	// RVA: 0xA12BD8
	public void .ctor(AndroidJavaObject javaMetadata, AndroidJavaObject javaContents) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$.ctor @ 0xA12BD8
		// // public void .ctor(AndroidJavaObject javaMetadata, AndroidJavaObject javaContents) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a12e2c) */
		//
		// long * FUN_00a12bd8(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   uint uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   long unaff_x20;
		//   long *plVar8;
		//   ulong unaff_x22;
		//   long *plVar9;
		//   undefined1 auVar10 [16];
		//   char cStack0000000000000004;
		//   undefined8 in_stack_00000008;
		//
		//   uVar4 = FUN_008f1c98();
		//   cStack0000000000000004 = '\0';
		//                     /* try { // try from 00a12be4 to 00a12c0f has its CatchHandler @ 00a13000 */
		//   FUN_00b88950(uVar4,&stack0x00000004,0);
		//   puVar2 = PTR_DAT_0143a960;
		//   lVar5 = *(long *)PTR_DAT_0143a960;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar5 = *(long *)puVar2;
		//   }
		//   plVar8 = (long *)**(undefined8 **)(lVar5 + 0xb8);
		//   if (plVar8 == (long *)0x0) {
		//                     /* try { // try from 00a12c20 to 00a12c43 has its CatchHandler @ 00a13004 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   plVar8 = (long *)(**(code **)(*plVar8 + 0x298))(plVar8);
		//   if (plVar8 == (long *)0x0) {
		//     if (unaff_x20 == 0) {
		//                     /* try { // try from 00a12ca0 to 00a12ca7 has its CatchHandler @ 00a12fb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)0x0;
		//     if ((*(long *)(unaff_x20 + 0x28) != 0) && ((unaff_x22 & 1) != 0)) {
		//                     /* try { // try from 00a12cbc to 00a12cc3 has its CatchHandler @ 00a12fc8 */
		//       uVar3 = FUN_00a13040();
		//       uVar3 = uVar3 ^ 0x80000000;
		//       if ((uVar3 - 2 < 5) || (uVar3 == 0)) {
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12cec to 00a12cf7 has its CatchHandler @ 00a12ff4 */
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_00a12818();
		//                     /* try { // try from 00a12d04 to 00a12d0f has its CatchHandler @ 00a12fc4 */
		//         plVar8 = (long *)FUN_0052c85c(*(undefined8 *)PTR_DAT_01426500);
		//         if (plVar8 == (long *)0x0) {
		//                     /* try { // try from 00a12d14 to 00a12d2f has its CatchHandler @ 00a12fec */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//                     /* try { // try from 00a12d30 to 00a12d73 has its CatchHandler @ 00a12ff8 */
		//         FUN_0052cdd0(plVar8);
		//         if (((*(byte *)(*(long *)PTR_DAT_0143da50 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143da50 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_0092c12c(uVar6,uVar7,0);
		//                     /* try { // try from 00a12d78 to 00a12d7f has its CatchHandler @ 00a12fc0 */
		//         auVar10 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//         plVar8 = auVar10._0_8_;
		//                     /* try { // try from 00a12d80 to 00a12d8f has its CatchHandler @ 00a12fbc */
		//         FUN_00a10318(plVar8,auVar10._8_8_,uVar6,0);
		//         plVar9 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 8);
		//         if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a12da0 to 00a12dc3 has its CatchHandler @ 00a12fe8 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar9 + 0x2a8))(plVar9,uVar6,plVar8,*(undefined8 *)(*plVar9 + 0x2b0));
		//       }
		//       else {
		//         if (uVar3 != 1) {
		//                     /* try { // try from 00a12f60 to 00a12f67 has its CatchHandler @ 00a12ff4 */
		//           uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//                     /* try { // try from 00a12f74 to 00a12f9b has its CatchHandler @ 00a12f9c */
		//           FUN_007c13bc(uVar4,*(undefined8 *)PTR_DAT_0145ddd0,0);
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01454148);
		//         }
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12e78 to 00a12e83 has its CatchHandler @ 00a12ff4 */
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_00a1270c();
		//                     /* try { // try from 00a12e90 to 00a12e9b has its CatchHandler @ 00a12fa8 */
		//         plVar8 = (long *)FUN_0052c85c(*(undefined8 *)PTR_DAT_01426500);
		//         if (plVar8 == (long *)0x0) {
		//                     /* try { // try from 00a12ea0 to 00a12ebb has its CatchHandler @ 00a12fb0 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar7 = (**(code **)(*plVar8 + 0x158))(plVar8,*(undefined8 *)(*plVar8 + 0x160));
		//                     /* try { // try from 00a12ebc to 00a12eff has its CatchHandler @ 00a12fb4 */
		//         FUN_0052cdd0(plVar8);
		//         if (((*(byte *)(*(long *)PTR_DAT_0143da50 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0143da50 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_0092c12c(uVar6,uVar7,0);
		//                     /* try { // try from 00a12f04 to 00a12f0b has its CatchHandler @ 00a12fa4 */
		//         auVar10 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//         plVar8 = auVar10._0_8_;
		//                     /* try { // try from 00a12f0c to 00a12f1b has its CatchHandler @ 00a12fa0 */
		//         FUN_00a10318(plVar8,auVar10._8_8_,uVar6,0);
		//         plVar9 = *(long **)(*(long *)(*(long *)puVar2 + 0xb8) + 8);
		//         if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a12f2c to 00a12f4f has its CatchHandler @ 00a12fac */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar9 + 0x2a8))(plVar9,uVar6,plVar8,*(undefined8 *)(*plVar9 + 0x2b0));
		//       }
		//       lVar5 = *(long *)puVar2;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12dd8 to 00a12ddb has its CatchHandler @ 00a12ff4 */
		//         FUN_005013d0();
		//         lVar5 = *(long *)puVar2;
		//       }
		//       plVar9 = (long *)**(undefined8 **)(lVar5 + 0xb8);
		//       if (plVar9 == (long *)0x0) {
		//                     /* try { // try from 00a12dec to 00a12e0f has its CatchHandler @ 00a12ff0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar9 + 0x2a8))(plVar9);
		//     }
		//   }
		//   else {
		//     lVar5 = *plVar8;
		//     bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//     if ((*(byte *)(lVar5 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//                     /* try { // try from 00a12c78 to 00a12c7f has its CatchHandler @ 00a12ffc */
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar5 + 0x40));
		//                     /* try { // try from 00a12c84 to 00a12c87 has its CatchHandler @ 00a12fd0 */
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00a12c88 to 00a12c93 has its CatchHandler @ 00a12fcc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   if (cStack0000000000000004 != '\0') {
		//     thunk_FUN_005529fc(uVar4,0);
		//   }
		//   return plVar8;
		// }
	}

	// RVA: 0xA1215C
	public AndroidJavaObject get_JavaSnapshot() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_JavaSnapshot @ 0xA1215C
		// // public AndroidJavaObject get_JavaSnapshot() { }
		//
		// void FUN_00a1215c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,param_2,0);
		// }
	}

	// RVA: 0xA12678
	public AndroidJavaObject get_JavaMetadata() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_JavaMetadata @ 0xA12678
		// // public AndroidJavaObject get_JavaMetadata() { }
		//
		// void FUN_00a12678(void)
		//
		// {
		//   bool in_ZR;
		//   undefined8 *puVar1;
		//   long *plVar2;
		//   undefined8 *puVar3;
		//   int in_w8;
		//   long lVar4;
		//   ulong uVar5;
		//   uint *puVar6;
		//   long *unaff_x19;
		//   long lVar7;
		//
		//   if (in_ZR) {
		//     plVar2 = (long *)__cxa_begin_catch();
		//     lVar7 = *plVar2;
		//                     /* try { // try from 00a12688 to 00a1268b has its CatchHandler @ 00a12694 */
		//     __cxa_end_catch();
		//     if (unaff_x19 != (long *)0x0) {
		//       lVar4 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//             puVar1 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//             goto LAB_00a12628;
		//           }
		//           uVar5 = uVar5 + 1;
		//           puVar6 = puVar6 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a12628:
		//       (*(code *)*puVar1)();
		//     }
		//     if (lVar7 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(lVar7,0,0);
		//     }
		//   }
		//   else {
		//     if (in_w8 != 1) {
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume();
		//     }
		//     puVar1 = (undefined8 *)__cxa_begin_catch();
		//                     /* try { // try from 00a126c8 to 00a126cb has its CatchHandler @ 00a126f8 */
		//     uVar5 = FUN_004e94bc(*(undefined8 *)PTR_DAT_014255d8,*(undefined8 *)*puVar1);
		//     if ((uVar5 & 1) == 0) {
		//       puVar3 = (undefined8 *)__cxa_allocate_exception(8);
		//       *puVar3 = *puVar1;
		//                     /* try { // try from 00a126e8 to 00a126f7 has its CatchHandler @ 00a126f8 */
		//                     /* WARNING: Subroutine does not return */
		//       __cxa_throw(puVar3,&PTR_PTR____class_type_info_0132a620,0);
		//     }
		//     __cxa_end_catch();
		//   }
		//   return;
		// }
	}

	// RVA: 0xA10F5C
	public AndroidJavaObject get_JavaContents() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_JavaContents @ 0xA10F5C
		// // public AndroidJavaObject get_JavaContents() { }
		//
		// void FUN_00a10f5c(undefined8 param_1)
		//
		// {
		//   long *unaff_x20;
		//
		//   FUN_00b40e88(param_1,0);
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a11094 to 00a110b7 has its CatchHandler @ 00a114d0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*unaff_x20 + 0x2a8))();
		//   return;
		// }
	}

	// RVA: 0xA10ED0
	public bool get_IsOpen() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_IsOpen @ 0xA10ED0
		// // public bool get_IsOpen() { }
		//
		// void FUN_00a10ed0(void)
		//
		// {
		//   long *unaff_x20;
		//
		//                     /* try { // try from 00a10ed0 to 00a10ee3 has its CatchHandler @ 00a11314 */
		//   FUN_005013d0();
		//   FUN_00a65784();
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* try { // try from 00a10ee8 to 00a10f0b has its CatchHandler @ 00a11318 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*unaff_x20 + 0x2a8))();
		//   return;
		// }
	}

	// RVA: 0xA14CE0
	public string get_Filename() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_Filename @ 0xA14CE0
		// // public string get_Filename() { }
		//
		// void FUN_00a14ce0(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//   int unaff_w23;
		//   undefined8 in_stack_00000008;
		//
		//   *(undefined8 *)(*(long *)(param_1 + 0xb8) + 8) = unaff_x19;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,0x80000001,0);
		//   FUN_00a14fd4(uVar1,0x80000001,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x10) = uVar1;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,unaff_w23 + 4,0);
		//   FUN_00a14fd4(uVar1,unaff_w23 + 4,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x18) = uVar1;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,0x80000002,0);
		//   FUN_00a14fd4(uVar1,0x80000002,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x20) = uVar1;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,unaff_w23 + 2,0);
		//   FUN_00a14fd4(uVar1,unaff_w23 + 2,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x28) = uVar1;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,0x80000003,0);
		//   FUN_00a14fd4(uVar1,0x80000003,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x30) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA14D64
	public string get_Description() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_Description @ 0xA14D64
		// // public string get_Description() { }
		//
		// void FUN_00a14d64(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//   int unaff_w23;
		//   undefined8 in_stack_00000008;
		//
		//   *(undefined8 *)(*(long *)(param_1 + 0xb8) + 0x18) = unaff_x19;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,0x80000002,0);
		//   FUN_00a14fd4(uVar1,0x80000002,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x20) = uVar1;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,unaff_w23 + 2,0);
		//   FUN_00a14fd4(uVar1,unaff_w23 + 2,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x28) = uVar1;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,0x80000003,0);
		//   FUN_00a14fd4(uVar1,0x80000003,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x30) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA14DE8
	public string get_CoverImageURL() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_CoverImageURL @ 0xA14DE8
		// // public string get_CoverImageURL() { }
		//
		// void FUN_00a14de8(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 unaff_x19;
		//   undefined8 *unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00a14fd4();
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x28) = unaff_x19;
		//   uVar1 = thunk_FUN_0052cc84(*unaff_x21);
		//   in_stack_00000008 = 0;
		//   FUN_0093f008(&stack0x00000008,0x80000003,0);
		//   FUN_00a14fd4(uVar1,0x80000003,in_stack_00000008,0);
		//   *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 0x30) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA14E6C
	public TimeSpan get_TotalTimePlayed() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_TotalTimePlayed @ 0xA14E6C
		// // public TimeSpan get_TotalTimePlayed() { }
		//
		// void FUN_00a14e6c(void)
		//
		// {
		//   undefined8 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   FUN_0093f008();
		//   FUN_00a14fd4();
		//   return;
		// }
	}

	// RVA: 0xA14F24
	public DateTime get_LastModifiedTimestamp() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSnapshotMetadata$$get_LastModifiedTimestamp @ 0xA14F24
		// // public DateTime get_LastModifiedTimestamp() { }
		//
		// void FUN_00a14f24(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84();
		//   FUN_006f7784(uVar1,0);
		//   **(undefined8 **)(*(long *)PTR_DAT_0145c398 + 0xb8) = uVar1;
		//   return;
		// }
	}
}
}
