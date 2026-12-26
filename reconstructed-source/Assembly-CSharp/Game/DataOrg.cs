// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3781 | Namespace: (global) | Type: DataOrg
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataOrg : DataBase
{
	// Fields
	public int id; // 0x30
	public TeamType takim_tur; // 0x34
	public Zone bolge; // 0x38
	public int num; // 0x3C
	public int takim_say; // 0x40
	public string ulke; // 0x48
	public string kod; // 0x50
	public string ad; // 0x58
	private Texture _icon; // 0x60

	// Properties
	public Texture icon { get; }

	// Methods

	// RVA: 0x724BC4
	public void .ctor(JSONNode node) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataOrg$$.ctor @ 0x724BC4
		// // void DataOrg___ctor (DataOrg_o* __this, SimpleJSON_JSONNode_o* node, const MethodInfo* method);
		//
		// long FUN_00724bc4(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 unaff_x19;
		//   undefined8 unaff_x20;
		//   long unaff_x21;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x168));
		//   *(undefined1 *)(unaff_x21 + 0x30) = 1;
		//   lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_014608d0);
		//   FUN_006f7784(lVar1,0);
		//   *(undefined8 *)(lVar1 + 0x10) = unaff_x19;
		//   *(undefined8 *)(lVar1 + 0x18) = unaff_x20;
		//   return lVar1;
		// }
	}

	// RVA: 0x727D8C
	public Texture get_icon() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataOrg$$get_icon @ 0x727D8C
		// // UnityEngine_Texture_o* DataOrg__get_icon (DataOrg_o* __this, const MethodInfo* method);
		//
		// float FUN_00727d8c(void)
		//
		// {
		//   char cVar1;
		//   undefined4 *unaff_x19;
		//   long lVar2;
		//   float fVar3;
		//   float fVar4;
		//   undefined4 in_stack_00000008;
		//   undefined4 uStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 in_stack_00000020;
		//   undefined4 uStack0000000000000024;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   cVar1 = *(char *)(unaff_x19 + 0xc);
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar2 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   _fStack0000000000000028 = 0;
		//   FUN_0070e2c4(lVar2,&stack0x00000028);
		//   uStack000000000000000c = unaff_x19[1];
		//   uStack0000000000000014 = unaff_x19[3];
		//   if (cVar1 == '\0') {
		//     fVar4 = fStack000000000000002c;
		//     in_stack_00000008 = *unaff_x19;
		//     in_stack_00000010 = unaff_x19[2];
		//     fVar3 = (float)func_0x00ba3290(&stack0x00000008,0);
		//   }
		//   else {
		//     fVar4 = fStack0000000000000028;
		//     in_stack_00000018 = *unaff_x19;
		//     uStack000000000000001c = uStack000000000000000c;
		//     in_stack_00000020 = unaff_x19[2];
		//     uStack0000000000000024 = uStack0000000000000014;
		//     fVar3 = (float)func_0x00ba3280(&stack0x00000018,0);
		//   }
		//   return fVar4 - fVar3;
		// }
	}
}
