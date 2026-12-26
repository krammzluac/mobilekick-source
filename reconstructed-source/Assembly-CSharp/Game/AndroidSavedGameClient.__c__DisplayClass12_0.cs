// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4086 | Namespace: (global) | Type: AndroidSavedGameClient.<>c__DisplayClass12_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidSavedGameClient.<>c__DisplayClass12_0
{
	// Fields
	public AndroidSavedGameClient <>4__this; // 0x10
	public Action<AndroidJavaObject> callback; // 0x18

	// Methods

	// RVA: 0xA12680
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass12_0$$.ctor @ 0xA12680
		// // public void .ctor() { }
		//
		// void FUN_00a12680(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long *plVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   uint *puVar5;
		//   long *unaff_x19;
		//   long lVar6;
		//
		//   plVar2 = (long *)__cxa_begin_catch();
		//   lVar6 = *plVar2;
		//                     /* try { // try from 00a12688 to 00a1268b has its CatchHandler @ 00a12694 */
		//   __cxa_end_catch();
		//   if (unaff_x19 != (long *)0x0) {
		//     lVar3 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_0142f7e0) {
		//           puVar1 = (undefined8 *)(lVar3 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto LAB_00a12628;
		//         }
		//         uVar4 = uVar4 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a12628:
		//     (*(code *)*puVar1)();
		//   }
		//   if (lVar6 == 0) {
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(lVar6,0,0);
		// }
	}

	// RVA: 0xA12D80
	internal void <AddOnFailureListenerWithSignOut>b__0(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidSavedGameClient.<>c__DisplayClass12_0$$<AddOnFailureListenerWithSignOut>b__0 @ 0xA12D80
		// // internal void <AddOnFailureListenerWithSignOut>b__0(AndroidJavaObject exception) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a12e2c) */
		//
		// void FUN_00a12d80(void)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000000;
		//
		//                     /* try { // try from 00a12d80 to 00a12d8f has its CatchHandler @ 00a12fbc */
		//   FUN_00a10318();
		//   plVar2 = *(long **)(*(long *)(*unaff_x24 + 0xb8) + 8);
		//   if (plVar2 == (long *)0x0) {
		//                     /* try { // try from 00a12da0 to 00a12dc3 has its CatchHandler @ 00a12fe8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar2 + 0x2a8))(plVar2);
		//   lVar1 = *unaff_x24;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                     /* try { // try from 00a12dd8 to 00a12ddb has its CatchHandler @ 00a12ff4 */
		//     FUN_005013d0();
		//     lVar1 = *unaff_x24;
		//   }
		//   plVar2 = (long *)**(undefined8 **)(lVar1 + 0xb8);
		//   if (plVar2 != (long *)0x0) {
		//     (**(code **)(*plVar2 + 0x2a8))(plVar2);
		//     if (in_stack_00000000._4_1_ != '\0') {
		//       thunk_FUN_005529fc();
		//     }
		//     return;
		//   }
		//                     /* try { // try from 00a12dec to 00a12e0f has its CatchHandler @ 00a12ff0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
