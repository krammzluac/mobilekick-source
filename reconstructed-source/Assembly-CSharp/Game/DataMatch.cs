// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3785 | Namespace: (global) | Type: DataMatch
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataMatch
{
	// Fields
	public int id; // 0x10
	public int grp_id; // 0x14
	public Phase phase; // 0x18
	public int durum; // 0x1C
	public int hafta; // 0x20
	public int t1_id; // 0x24
	public int t2_id; // 0x28
	public int skor1; // 0x2C
	public int skor2; // 0x30
	public DataTeam team1; // 0x38
	public DataTeam team2; // 0x40

	// Methods

	// RVA: 0x727930
	public string Score(string s = "-") {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataMatch$$Score @ 0x727930
		// // System_String_o* DataMatch__Score (DataMatch_o* __this, System_String_o* s, const MethodInfo* method);
		//
		// void FUN_00727930(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x7279DC
	public string Name() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataMatch$$Name @ 0x7279DC
		// // System_String_o* DataMatch__Name (DataMatch_o* __this, const MethodInfo* method);
		//
		// long * FUN_007279dc(undefined4 *param_1)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar4;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x20 + 0xcf) = 1;
		//   uVar4 = *(undefined8 *)PTR_DAT_01431c08;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_008f1c98(uVar4,0);
		//   plVar2 = (long *)FUN_00714350(uVar4,*(undefined4 *)(unaff_x19 + 0x34));
		//   if (plVar2 != (long *)0x0) {
		//     lVar3 = *plVar2;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_01459600 + 0x120);
		//     if ((*(byte *)(lVar3 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar3 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_01459600)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar3 + 0x40));
		//       uVar4 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar4,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       plVar2 = (long *)0x0;
		//     }
		//   }
		//   return plVar2;
		// }
	}

	// RVA: 0x727920
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataMatch$$.ctor @ 0x727920
		// // void DataMatch___ctor (DataMatch_o* __this, const MethodInfo* method);
		//
		// void FUN_00727920(void)
		//
		// {
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0x18) = 1;
		//   return;
		// }
	}
}
