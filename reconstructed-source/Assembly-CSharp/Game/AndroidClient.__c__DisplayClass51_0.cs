// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4020 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass51_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass51_0
{
	// Fields
	public Action<LeaderboardScoreData> callback; // 0x10
	public AndroidClient <>4__this; // 0x18
	public string leaderboardId; // 0x20
	public LeaderboardCollection collection; // 0x28
	public LeaderboardTimeSpan timeSpan; // 0x2C

	// Methods

	// RVA: 0x748460
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass51_0$$.ctor @ 0x748460
		// // public void .ctor() { }
		//
		// long FUN_00748460(void)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   int in_w8;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   plVar1 = (long *)FUN_008f1c98();
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x21;
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = (**(code **)(*plVar1 + 0x738))(plVar1,lVar2,*(undefined8 *)(*plVar1 + 0x740));
		//   plVar1 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar2 = *unaff_x24;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   lVar2 = FUN_007ca688();
		//   if (plVar1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar2 != 0) && (lVar3 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar1[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar1[4] = lVar2;
		//   plVar1 = (long *)FUN_007ca114(uVar4,plVar1,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar1 == (long *)0x0) {
		//     plVar5 = (long *)0x0;
		//   }
		//   else {
		//     plVar5 = (long *)FUN_0052cb94(plVar1,lVar2);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar2);
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 == (long *)0x0) {
		//     lVar3 = 0;
		//   }
		//   else {
		//     lVar3 = FUN_0052cb94(plVar5,lVar2);
		//     if (lVar3 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//   }
		//   return lVar3;
		// }
	}

	// RVA: 0x74F724
	internal void <LoadScores>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass51_0$$<LoadScores>b__0 @ 0x74F724
		// // internal void <LoadScores>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_0074f724(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 *puVar1;
		//   long unaff_x21;
		//
		//   puVar1 = (undefined8 *)FUN_004ebb78(param_1,param_2,0);
		//   (*(code *)*puVar1)();
		//   if (unaff_x21 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c();
		//   }
		//   return;
		// }
	}

	// RVA: 0x74F990
	internal void <LoadScores>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass51_0$$<LoadScores>b__1 @ 0x74F990
		// // internal void <LoadScores>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_0074f990(void)
		//
		// {
		//   bool in_CY;
		//   undefined8 uVar1;
		//   long unaff_x20;
		//   long unaff_x27;
		//
		//   if (in_CY) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(undefined8 *)(unaff_x20 + unaff_x27 * 8 + 0x20) = 0;
		//   FUN_00750054();
		//   return;
		// }
	}
}
