// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3783 | Namespace: (global) | Type: DataPlayer
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataPlayer : DataBase
{
	// Fields
	public int id; // 0x30
	public int takim_id; // 0x34
	public string ulke; // 0x38
	public int kafa; // 0x40
	public SkinColor ten; // 0x44
	public HairColor sac; // 0x48
	public string ad; // 0x50
	public int num; // 0x58
	public MainPos mevki; // 0x5C
	public TacticPos pozisyon; // 0x60
	public int teknik; // 0x64
	public int hiz; // 0x68
	public int guc; // 0x6C
	private int takim1_id; // 0x70
	private int takim2_id; // 0x74

	// Methods

	// RVA: 0x726408
	public void .ctor(JSONNode node) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataPlayer$$.ctor @ 0x726408
		// // void DataPlayer___ctor (DataPlayer_o* __this, SimpleJSON_JSONNode_o* node, const MethodInfo* method);
		//
		// void FUN_00726408(void)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//
		//   if ((bRam00000000014c90b2 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145f378);
		//     bRam00000000014c90b2 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711df0(0);
		//   if ((bRam00000000014c90aa & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01454408);
		//     bRam00000000014c90aa = 1;
		//   }
		//   *(undefined1 *)(*(long *)(*(long *)PTR_DAT_0144a740 + 0xb8) + 0x30) = 0;
		//   pcVar1 = pcRam00000000014c8d88;
		//   if ((pcRam00000000014c8d88 == (code *)0x0) &&
		//      (pcVar1 = (code *)FUN_00554b40("UnityEngine.GUI::set_changed(System.Boolean)"),
		//      pcVar1 == (code *)0x0)) {
		//     uVar2 = FUN_0051ff98("UnityEngine.GUI::set_changed(System.Boolean)");
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   pcRam00000000014c8d88 = pcVar1;
		//                     /* WARNING: Could not recover jumptable at 0x00711710. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam00000000014c8d88)(0);
		//   return;
		// }
	}
}
