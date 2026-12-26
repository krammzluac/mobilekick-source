// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4083 | Namespace: (global) | Type: AndroidSavedGameClient.<>c__DisplayClass6_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidSavedGameClient.<>c__DisplayClass6_0
{
	// Fields
	public AndroidSavedGameClient <>4__this; // 0x10
	public Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback; // 0x18
	public string filename; // 0x20
	public DataSource source; // 0x28
	public ConflictResolutionStrategy resolutionStrategy; // 0x2C
	public bool prefetchDataOnConflict; // 0x30
	public ConflictCallback conflictCallback; // 0x38
	public Action <>9__2; // 0x40

	// Methods

	// RVA: 0xA10C0C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass6_0$$.ctor @ 0xA10C0C
		// // public void .ctor() { }
		//
		// void FUN_00a10c0c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *unaff_x19;
		//
		//   (**(code **)(*unaff_x19 + 0x248))();
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144da48);
		//   FUN_00bd19b4(uVar1,*(undefined8 *)PTR_DAT_01449f00,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01429388);
		// }
	}

	// RVA: 0xA13428
	internal void <InternalOpen>b__0(AndroidJavaObject dataOrConflict) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass6_0$$<InternalOpen>b__0 @ 0xA13428
		// // internal void <InternalOpen>b__0(AndroidJavaObject dataOrConflict) { }
		//
		// void thunk_FUN_00a1342c(undefined8 param_1,int param_2)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long unaff_x29;
		//
		//                     /* catch() { ... } // from try @ 00a13210 with catch @ 00a13428 */
		//   FUN_005fd748(unaff_x29 + -0x48);
		//   if (param_2 != 1) {
		//                     /* WARNING: Subroutine does not return */
		//     _Unwind_Resume(param_1);
		//   }
		//   plVar1 = (long *)__cxa_begin_catch();
		//   lVar2 = *plVar1;
		//   __cxa_end_catch();
		//   if (*(char *)(unaff_x29 + -0x54) != '\0') {
		//     thunk_FUN_005529fc();
		//   }
		//   if (lVar2 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(lVar2,0,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA13AA4
	internal void <InternalOpen>b__2() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass6_0$$<InternalOpen>b__2 @ 0xA13AA4
		// // internal void <InternalOpen>b__2() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA13B14
	internal void <InternalOpen>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass6_0$$<InternalOpen>b__1 @ 0xA13B14
		// // internal void <InternalOpen>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a13b14(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   long *unaff_x19;
		//   uint uVar8;
		//   undefined1 auVar9 [16];
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		//   puVar3 = PTR_DAT_0144d888;
		//   puVar2 = PTR_DAT_01449610;
		//   puVar1 = PTR_DAT_01430e80;
		//   uVar8 = 0;
		//   while( true ) {
		//                     /* try { // try from 00a13bc0 to 00a13bc7 has its CatchHandler @ 00a13cf0 */
		//     uVar7 = FUN_00bf01f0(&stack0x00000018,*(undefined8 *)puVar1);
		//     if ((uVar7 & 1) == 0) {
		//       FUN_00bf0444(&stack0x00000018,*(undefined8 *)PTR_DAT_0143b8a8);
		//       return;
		//     }
		//                     /* try { // try from 00a13b38 to 00a13b3f has its CatchHandler @ 00a13cf0 */
		//     auVar9 = FUN_00bf0438(&stack0x00000018,*(undefined8 *)puVar3);
		//                     /* try { // try from 00a13b48 to 00a13b57 has its CatchHandler @ 00a13cec */
		//     _in_stack_00000008 = auVar9;
		//     lVar4 = FUN_00d8d398(&stack0x00000008,*(undefined8 *)puVar2);
		//     if (unaff_x19 == (long *)0x0) break;
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar6 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     if (*(uint *)(unaff_x19 + 3) <= uVar8) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar5 = (long)(int)uVar8;
		//     uVar8 = uVar8 + 1;
		//     unaff_x19[lVar5 + 4] = lVar4;
		//   }
		//                     /* try { // try from 00a13b5c to 00a13ba7 has its CatchHandler @ 00a13cf4 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
