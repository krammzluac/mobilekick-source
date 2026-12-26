// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4232 | Namespace: SimpleJSON | Type: JSONData
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace SimpleJSON
{
public class JSONData : JSONNode
{
	// Fields
	private string m_Data; // 0x10

	// Properties
	public override string Value { get; set; }

	// Methods

	// RVA: 0xA03BF8
	public override string get_Value() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$get_Value @ 0xA03BF8
		// // public override string get_Value() { }
		//
		// void FUN_00a03bf8(void)
		//
		// {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03C00
	public override void set_Value(string value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$set_Value @ 0xA03C00
		// // public override void set_Value(string value) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03c00(void)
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
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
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
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03C08
	public void .ctor(string aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$.ctor @ 0xA03C08
		// // public void .ctor(string aData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03c08(void)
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
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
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
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03C34
	public void .ctor(float aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$.ctor @ 0xA03C34
		// // public void .ctor(float aData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03c34(void)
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
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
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
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03C78
	public void .ctor(double aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$.ctor @ 0xA03C78
		// // public void .ctor(double aData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03c78(void)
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
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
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
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03CBC
	public void .ctor(bool aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$.ctor @ 0xA03CBC
		// // public void .ctor(bool aData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03cbc(long param_1)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = *(long *)(*(long *)(param_1 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//     **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//     if (in_stack_00000008._4_1_ != '\0') {
		//       thunk_FUN_005529fc();
		//     }
		//     return;
		//   }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03CF8
	public void .ctor(int aData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$.ctor @ 0xA03CF8
		// // public void .ctor(int aData) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03cf8(void)
		//
		// {
		//   long unaff_x20;
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x20 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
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
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03D34
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$ToString @ 0xA03D34
		// // public override string ToString() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xA03D98
	public override string ToString(string aPrefix) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$ToString @ 0xA03D98
		// // public override string ToString(string aPrefix) { }
		//
		// void FUN_00a03d98(void)
		//
		// {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA03DFC
	public override void Serialize(BinaryWriter aWriter) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONData$$Serialize @ 0xA03DFC
		// // public override void Serialize(BinaryWriter aWriter) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a03dfc(void)
		//
		// {
		//   long unaff_x20;
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x20 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//     **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//     if (in_stack_00000008._4_1_ != '\0') {
		//       thunk_FUN_005529fc();
		//     }
		//     return;
		//   }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
}
