// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4231 | Namespace: (global) | Type: JSONClass.<GetEnumerator>d__16
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class JSONClass.<GetEnumerator>d__16 : IEnumerator<object>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public JSONClass <>4__this; // 0x20
	private Dictionary.Enumerator<string, JSONNode> <>7__wrap1; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0xA02888
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$.ctor @ 0xA02888
		// // public void .ctor(int <>1__state) { }
		//
		// void FUN_00a02888(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//
		//   puVar1 = PTR_DAT_0141f628;
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0141f628);
		//   FUN_00a026d4();
		//   **(undefined8 **)(*(long *)puVar1 + 0xb8) = uVar2;
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA03628
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$System.IDisposable.Dispose @ 0xA03628
		// // private void System.IDisposable.Dispose() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03628(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03648 to 00a0366b has its CatchHandler @ 00a03f4c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2741,*(undefined8 *)PTR_DAT_01445928,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0367c to 00a0369f has its CatchHandler @ 00a03f48 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2742,*(undefined8 *)PTR_DAT_0142aed0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2744,*(undefined8 *)PTR_DAT_0142a210,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2745,*(undefined8 *)PTR_DAT_01429a80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2746,*(undefined8 *)PTR_DAT_0145d600,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2749,*(undefined8 *)PTR_DAT_0145df10,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274a,*(undefined8 *)PTR_DAT_0144d350,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//       **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//       if (in_stack_00000008._4_1_ != '\0') {
		//         thunk_FUN_005529fc();
		//       }
		//       return;
		//     }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA0369C
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$MoveNext @ 0xA0369C
		// // private bool MoveNext() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a0369c(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2744,*(undefined8 *)PTR_DAT_0142a210,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2745,*(undefined8 *)PTR_DAT_01429a80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2746,*(undefined8 *)PTR_DAT_0145d600,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2749,*(undefined8 *)PTR_DAT_0145df10,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274a,*(undefined8 *)PTR_DAT_0144d350,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 != 0) {
		//         FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//         **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//         if (in_stack_00000008._4_1_ != '\0') {
		//           thunk_FUN_005529fc();
		//         }
		//         return;
		//       }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03644
	private void <>m__Finally1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$<>m__Finally1 @ 0xA03644
		// // private void <>m__Finally1() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03644(void)
		//
		// {
		//   long unaff_x20;
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x20 == 0) {
		//                     /* try { // try from 00a03648 to 00a0366b has its CatchHandler @ 00a03f4c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0367c to 00a0369f has its CatchHandler @ 00a03f48 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2742,*(undefined8 *)PTR_DAT_0142aed0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2744,*(undefined8 *)PTR_DAT_0142a210,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2745,*(undefined8 *)PTR_DAT_01429a80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2746,*(undefined8 *)PTR_DAT_0145d600,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2749,*(undefined8 *)PTR_DAT_0145df10,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274a,*(undefined8 *)PTR_DAT_0144d350,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//       **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//       if (in_stack_00000008._4_1_ != '\0') {
		//         thunk_FUN_005529fc();
		//       }
		//       return;
		//     }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA0383C
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$System.Collections.Generic.IEnumerator<System.Object>.get_Current @ 0xA0383C
		// // private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a0383c(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 != 0) {
		//         FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 != 0) {
		//           FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//           **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//           if (in_stack_00000008._4_1_ != '\0') {
		//             thunk_FUN_005529fc();
		//           }
		//           return;
		//         }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA03844
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$System.Collections.IEnumerator.Reset @ 0xA03844
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03844(long param_1)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 != 0) {
		//         FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 != 0) {
		//           FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//           **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//           if (in_stack_00000008._4_1_ != '\0') {
		//             thunk_FUN_005529fc();
		//           }
		//           return;
		//         }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA038AC
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass.<GetEnumerator>d__16$$System.Collections.IEnumerator.get_Current @ 0xA038AC
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a038ac(long param_1)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 != 0) {
		//         FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//         **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//         if (in_stack_00000008._4_1_ != '\0') {
		//           thunk_FUN_005529fc();
		//         }
		//         return;
		//       }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
