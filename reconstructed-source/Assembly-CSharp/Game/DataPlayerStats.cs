// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3784 | Namespace: (global) | Type: DataPlayerStats
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataPlayerStats
{
	// Fields
	public int id; // 0x10
	public int mac; // 0x14
	public int sut; // 0x18
	public int gol; // 0x1C
	public int kurtaris; // 0x20

	// Methods

	// RVA: 0x726DCC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataPlayerStats$$.ctor @ 0x726DCC
		// // void DataPlayerStats___ctor (DataPlayerStats_o* __this, const MethodInfo* method);
		//
		// void FUN_00726dcc(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   float fVar3;
		//   float fVar4;
		//   float fStack0000000000000018;
		//   float fStack000000000000001c;
		//
		//   if ((bRam00000000014c90c9 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145c198);
		//     bRam00000000014c90c9 = 1;
		//   }
		//   if ((*(float *)(param_1 + 0x10) == 0.0) || (*(float *)(param_1 + 0x14) == 0.0)) {
		//     lVar1 = *(long *)(param_1 + 0x40);
		//     uVar2 = *(undefined8 *)(param_1 + 0x48);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     _fStack0000000000000018 = 0;
		//     FUN_00724970(lVar1,uVar2,&stack0x00000018);
		//     fVar3 = fStack0000000000000018;
		//     fVar4 = fStack000000000000001c;
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     if (*(float *)(param_1 + 0x10) == 0.0) {
		//       *(int *)(param_1 + 0x10) = (int)fVar3;
		//     }
		//     if (*(float *)(param_1 + 0x14) == 0.0) {
		//       *(int *)(param_1 + 0x14) = (int)fVar4;
		//     }
		//   }
		//   return;
		// }
	}
}
