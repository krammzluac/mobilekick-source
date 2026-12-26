// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4039 | Namespace: (global) | Type: AndroidHelperFragment.<>c__DisplayClass14_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidHelperFragment.<>c__DisplayClass14_0
{
	// Fields
	public Action<UIStatus, Invitation> cb; // 0x10

	// Methods

	// RVA: 0x752AF4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass14_0$$.ctor @ 0x752AF4
		// // public void .ctor() { }
		//
		// undefined8 FUN_00752af4(undefined8 param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   ulong unaff_x23;
		//   undefined8 *puVar6;
		//   int unaff_w25;
		//
		//   if (unaff_w25 == 1) {
		//     puVar1 = (undefined8 *)__cxa_begin_catch(param_1);
		//     puVar6 = (undefined8 *)*puVar1;
		//                     /* try { // try from 00752b24 to 00752b27 has its CatchHandler @ 00752bd4 */
		//     uVar2 = FUN_004e94bc(*(undefined8 *)PTR_DAT_014255d8,*puVar6);
		//     if ((uVar2 & 1) == 0) {
		//       puVar6 = (undefined8 *)__cxa_allocate_exception(8);
		//       *puVar6 = *puVar1;
		//                     /* try { // try from 00752ba8 to 00752bb7 has its CatchHandler @ 00752bd4 */
		//                     /* WARNING: Subroutine does not return */
		//       __cxa_throw(puVar6,&PTR_PTR____class_type_info_0132a620,0);
		//     }
		//                     /* try { // try from 00752b2c to 00752b2f has its CatchHandler @ 00752bc8 */
		//     __cxa_end_catch();
		//     if ((unaff_x23 & 1) == 0) {
		//                     /* try { // try from 00752b50 to 00752b67 has its CatchHandler @ 00752bbc */
		//       uVar3 = FUN_00c1eb24();
		//     }
		//     else {
		//                     /* try { // try from 00752b34 to 00752b4b has its CatchHandler @ 00752bc0 */
		//       uVar3 = FUN_00c1eb84();
		//     }
		//                     /* try { // try from 00752b68 to 00752b77 has its CatchHandler @ 00752bc4 */
		//     uVar2 = FUN_0093f26c(uVar3,0,0);
		//     if ((uVar2 & 1) == 0) {
		//                     /* try { // try from 00752b88 to 00752b97 has its CatchHandler @ 00752bb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(puVar6,0,*(undefined8 *)PTR_DAT_01449938);
		//     }
		//     FUN_00c1e87c(0,0);
		//   }
		//   else {
		//     if (unaff_w25 != 1) {
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(param_1);
		//     }
		//     plVar4 = (long *)__cxa_begin_catch();
		//     lVar5 = *plVar4;
		//     __cxa_end_catch();
		//     FUN_00c1e87c(0,0);
		//     if (lVar5 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(lVar5,0,0);
		//     }
		//     uVar3 = 0;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x75340C
	internal void <ShowInvitationInboxUI>b__0(AndroidJavaObject result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass14_0$$<ShowInvitationInboxUI>b__0 @ 0x75340C
		// // internal void <ShowInvitationInboxUI>b__0(AndroidJavaObject result) { }
		//
		// undefined8 FUN_0075340c(void)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   int in_w8;
		//   long lVar8;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x25;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_008f1c98();
		//   lVar8 = *unaff_x25;
		//   if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar8);
		//   }
		//   uVar5 = FUN_00c234a8(uVar4);
		//   if ((uVar5 & 1) == 0) {
		//     uVar4 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,6);
		//     FUN_004e25e0(uVar4,0);
		//     puVar2 = PTR_DAT_0142a658;
		//     FUN_004e26cc(uVar4,*(undefined8 *)PTR_DAT_0142a658);
		//     FUN_004e2a50(uVar4,0,*(undefined8 *)puVar2);
		//     FUN_004e25e0(uVar4,0);
		//     FUN_004e26cc(uVar4);
		//     FUN_004e2a50(uVar4,1);
		//     FUN_004e25e0(uVar4,0);
		//     puVar2 = PTR_DAT_0145c298;
		//     FUN_004e26cc(uVar4,*(undefined8 *)PTR_DAT_0145c298);
		//     FUN_004e2a50(uVar4,2,*(undefined8 *)puVar2);
		//     FUN_004e25e0(uVar4,0);
		//     FUN_004e26cc(uVar4);
		//     FUN_004e2a50(uVar4,3);
		//     FUN_004e25e0(uVar4,0);
		//     puVar2 = PTR_DAT_01438298;
		//     FUN_004e26cc(uVar4,*(undefined8 *)PTR_DAT_01438298);
		//     FUN_004e2a50(uVar4,4,*(undefined8 *)puVar2);
		//     puVar1 = (undefined8 *)PTR_DAT_0145f208;
		//     if (unaff_x19 != unaff_x20) {
		//       puVar1 = (undefined8 *)PTR_DAT_014212d0;
		//     }
		//     uVar7 = *puVar1;
		//     FUN_004e25e0(uVar4,0);
		//     FUN_004e26cc(uVar4,uVar7);
		//     FUN_004e2a50(uVar4,5,uVar7);
		//     uVar4 = FUN_00bdc478(uVar4,0);
		//     uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//     FUN_007c13bc(uVar7,uVar4,0);
		//   }
		//   else {
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = (**(code **)(*unaff_x19 + 0x2e8))();
		//     if (iVar3 == 1) {
		//       plVar6 = (long *)thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01450040);
		//       FUN_00c5814c(plVar6,0);
		//       if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00c57bd0(plVar6,0x5b,0);
		//       (**(code **)(*unaff_x19 + 0x768))();
		//       uVar4 = FUN_00752c2c();
		//       if (plVar6 != (long *)0x0) {
		//         FUN_00c5667c(plVar6,uVar4,0);
		//         uVar4 = (**(code **)(*plVar6 + 0x158))(plVar6,*(undefined8 *)(*plVar6 + 0x160));
		//         return uVar4;
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//     FUN_007c13bc(uVar7,*(undefined8 *)PTR_DAT_01423cb8,0);
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_014292d0);
		// }
	}

	// RVA: 0x7535E0
	internal void <ShowInvitationInboxUI>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidHelperFragment.<>c__DisplayClass14_0$$<ShowInvitationInboxUI>b__1 @ 0x7535E0
		// // internal void <ShowInvitationInboxUI>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_007535e0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   FUN_004e2a50();
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   uVar1 = FUN_00bdc478();
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014255d8);
		//   FUN_007c13bc(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_014292d0);
		// }
	}
}
