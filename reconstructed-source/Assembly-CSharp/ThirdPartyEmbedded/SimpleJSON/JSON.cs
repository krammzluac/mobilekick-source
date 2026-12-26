// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4234 | Namespace: SimpleJSON | Type: JSON
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace SimpleJSON
{
public static class JSON
{
	// Methods

	// RVA: 0xA00004
	public static JSONNode Parse(string aJSON) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSON$$Parse @ 0xA00004
		// // public static JSONNode Parse(string aJSON) { }
		//
		// void FUN_00a00004(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0xA00764
	public static string ConvertJson(Dictionary<object, object> data) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSON$$ConvertJson @ 0xA00764
		// // public static string ConvertJson(Dictionary<object, object> data) { }
		//
		// void FUN_00a00764(void)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined1 unaff_w21;
		//
		//   *(undefined1 *)(unaff_x19 + 0x10) = unaff_w21;
		//   FUN_009ef610();
		//   *(undefined1 *)(unaff_x19 + 0x10) = 0;
		//   lVar1 = *unaff_x20;
		//   *(long *)(*(long *)(lVar1 + 0xb8) + 8) = unaff_x19;
		//   puVar2 = *(undefined8 **)(lVar1 + 0xb8);
		//   puVar2[2] = *puVar2;
		//   return;
		// }
	}
}
}
