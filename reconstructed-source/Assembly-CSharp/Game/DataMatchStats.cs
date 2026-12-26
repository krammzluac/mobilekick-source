// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3786 | Namespace: (global) | Type: DataMatchStats
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataMatchStats
{
	// Fields
	public int takim_id; // 0x10
	public int num; // 0x14
	public int o; // 0x18
	public int g; // 0x1C
	public int b; // 0x20
	public int m; // 0x24
	public int a; // 0x28
	public int y; // 0x2C
	public int av; // 0x30
	public int p; // 0x34
	public PtsUp up; // 0x38
	public DataTeam team; // 0x40

	// Methods

	// RVA: 0x727AF4
	public void Load(List<DataMatch> matches) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataMatchStats$$Load @ 0x727AF4
		// // void DataMatchStats__Load (DataMatchStats_o* __this, System_Collections_Generic_List_DataMatch__o* matches, const MethodInfo* method);
		//
		// undefined4
		// FUN_00727af4(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//             undefined4 param_5)
		//
		// {
		//   float *pfVar1;
		//   char cVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar3;
		//   int unaff_w21;
		//   undefined4 uVar4;
		//   float fVar5;
		//   float fVar6;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//   undefined8 in_stack_00000028;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x828));
		//   *(undefined1 *)(unaff_x20 + 0xd62) = 1;
		//   lVar3 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000028 = 0;
		//   FUN_0070e2c4(lVar3,&stack0x00000028);
		//   pfVar1 = (float *)&stack0x00000028;
		//   if (unaff_w21 == 0) {
		//     pfVar1 = (float *)((ulong)&stack0x00000028 | 4);
		//   }
		//   fVar6 = *pfVar1;
		//   cVar2 = *(char *)(unaff_x19 + 0x30);
		//   uVar4 = FUN_00728038();
		//   if (cVar2 == '\0') {
		//     uStack0000000000000004 = param_3;
		//     uStack000000000000000c = param_5;
		//     fVar5 = (float)func_0x00ba3290();
		//   }
		//   else {
		//     in_stack_00000010 = uVar4;
		//     uStack0000000000000014 = param_3;
		//     in_stack_00000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     fVar5 = (float)func_0x00ba3280(&stack0x00000010,0);
		//   }
		//   uVar4 = 0xffffffff;
		//   if (fVar6 != fVar5 && fVar6 < fVar5 == (NAN(fVar6) || NAN(fVar5))) {
		//     uVar4 = 1;
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0x727CD0
	public int CompareTo(DataMatchStats x) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataMatchStats$$CompareTo @ 0x727CD0
		// // int32_t DataMatchStats__CompareTo (DataMatchStats_o* __this, DataMatchStats_o* x, const MethodInfo* method);
		//
		// undefined8 FUN_00727cd0(float param_1,undefined8 param_2)
		//
		// {
		//   float fVar1;
		//
		//   if ((bRam00000000014c90ce & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01426468);
		//     bRam00000000014c90ce = 1;
		//   }
		//   fVar1 = (float)FUN_00727f3c(param_2);
		//   FUN_00727fb4(param_2);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if (fVar1 <= param_1) {
		//     return 0;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x727D84
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataMatchStats$$.ctor @ 0x727D84
		// // void DataMatchStats___ctor (DataMatchStats_o* __this, const MethodInfo* method);
		//
		// float FUN_00727d84(void)
		//
		// {
		//   char cVar1;
		//   undefined8 *unaff_x19;
		//   long lVar2;
		//   float fVar3;
		//   float fVar4;
		//   undefined8 uStack0000000000000008;
		//   undefined8 uStack0000000000000010;
		//   undefined8 uStack0000000000000018;
		//   undefined8 uStack0000000000000020;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   uStack0000000000000018 = 0;
		//   uStack0000000000000020 = 0;
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000010 = 0;
		//   cVar1 = *(char *)(unaff_x19 + 6);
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
		//   if (cVar1 == '\0') {
		//     fVar4 = fStack000000000000002c;
		//     uStack0000000000000008 = *unaff_x19;
		//     uStack0000000000000010 = unaff_x19[1];
		//     fVar3 = (float)func_0x00ba3290(&stack0x00000008,0);
		//   }
		//   else {
		//     fVar4 = fStack0000000000000028;
		//     uStack0000000000000018 = *unaff_x19;
		//     uStack0000000000000020 = unaff_x19[1];
		//     fVar3 = (float)func_0x00ba3280(&stack0x00000018,0);
		//   }
		//   return fVar4 - fVar3;
		// }
	}
}
