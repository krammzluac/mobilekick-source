// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4022 | Namespace: (global) | Type: AndroidClient.<>c__DisplayClass56_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidClient.<>c__DisplayClass56_0
{
	// Fields
	public AndroidClient <>4__this; // 0x10
	public Action<SignInStatus> callback; // 0x18

	// Methods

	// RVA: 0x749F38
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass56_0$$.ctor @ 0x749F38
		// // public void .ctor() { }
		//
		// void FUN_00749f38(long param_1,undefined8 param_2)
		//
		// {
		//   FUN_009e6b60(param_2,**(undefined8 **)(param_1 + 0xaf0),*(undefined8 *)PTR_DAT_01442af0,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_2,0,*(undefined8 *)PTR_DAT_0142d3f0);
		// }
	}

	// RVA: 0x74FEFC
	internal void <RequestPermissions>b__0(SignInStatus code) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidClient.<>c__DisplayClass56_0$$<RequestPermissions>b__0 @ 0x74FEFC
		// // internal void <RequestPermissions>b__0(SignInStatus code) { }
		//
		// void FUN_0074fefc(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   uint in_w10;
		//   long unaff_x20;
		//   uint unaff_w23;
		//   long unaff_x27;
		//   undefined8 in_stack_00000008;
		//
		//   if ((in_w10 < *(byte *)(param_3 + 0x120)) ||
		//      (*(long *)(*(long *)(param_1 + 200) + (ulong)*(byte *)(param_3 + 0x120) * 8 + -8) != param_3))
		//   {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//                     /* try { // try from 0074ff2c to 0074ff2f has its CatchHandler @ 00750118 */
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 0074ff30 to 0074ff3b has its CatchHandler @ 00750114 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   lVar2 = FUN_00c22cd0();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar1 = FUN_00c211ac(lVar2,0);
		//   if (*(uint *)(unaff_x20 + 0x18) <= unaff_w23) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(undefined8 *)(unaff_x20 + unaff_x27 * 8 + 0x20) = uVar1;
		//   FUN_00750054();
		//   return;
		// }
	}
}
