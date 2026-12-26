// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3787 | Namespace: (global) | Type: DataSquad
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataSquad
{
	// Fields
	public int gk; // 0x10
	public int[] shooters; // 0x18

	// Methods

	// RVA: 0x7260F4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataSquad$$.ctor @ 0x7260F4
		// // void DataSquad___ctor (DataSquad_o* __this, const MethodInfo* method);
		//
		// void FUN_007260f4(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x21;
		//
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     UNRECOVERED_JUMPTABLE =
		//          (code *)FUN_00554b40(
		//                              "UnityEngine.GUIUtility::InternalWindowToScreenPoint_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                              );
		//     if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//       uVar1 = FUN_0051ff98(
		//                           "UnityEngine.GUIUtility::InternalWindowToScreenPoint_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                           );
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     *(code **)(unaff_x21 + 0xc0) = UNRECOVERED_JUMPTABLE;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00726144. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
