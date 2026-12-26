// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3968 | Namespace: (global) | Type: ScenePass.<>c__DisplayClass2_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class ScenePass.<>c__DisplayClass2_0
{
	// Fields
	public NotifyEvent callback; // 0x10

	// Methods

	// RVA: 0x9FF564
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScenePass.<>c__DisplayClass2_0$$.ctor @ 0x9FF564
		// // public void .ctor() { }
		//
		// void FUN_009ff564(long *param_1)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long in_x9;
		//   undefined8 in_stack_00000008;
		//
		//   lVar3 = *param_1;
		//   bVar1 = *(byte *)(**(long **)(in_x9 + 0xb50) + 0x120);
		//   if ((bVar1 <= *(byte *)(lVar3 + 0x120)) &&
		//      (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) == **(long **)(in_x9 + 0xb50))) {
		//     FUN_009ff020();
		//     return;
		//   }
		//   FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar3 + 0x40));
		//                     /* try { // try from 009ff5a4 to 009ff5a7 has its CatchHandler @ 009ff5d8 */
		//   uVar2 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 009ff5a8 to 009ff5b3 has its CatchHandler @ 009ff5d4 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,0);
		// }
	}

	// RVA: 0x9FF574
	internal void <Show>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ScenePass.<>c__DisplayClass2_0$$<Show>b__0 @ 0x9FF574
		// // internal void <Show>b__0(BitControl <p0>) { }
		//
		// void FUN_009ff574(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   uint in_w10;
		//   undefined8 in_stack_00000008;
		//
		//   if ((*(byte *)(param_3 + 0x120) <= in_w10) &&
		//      (*(long *)(*(long *)(param_1 + 200) + (ulong)*(byte *)(param_3 + 0x120) * 8 + -8) == param_3))
		//   {
		//     FUN_009ff020();
		//     return;
		//   }
		//   FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//                     /* try { // try from 009ff5a4 to 009ff5a7 has its CatchHandler @ 009ff5d8 */
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 009ff5a8 to 009ff5b3 has its CatchHandler @ 009ff5d4 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}
}
