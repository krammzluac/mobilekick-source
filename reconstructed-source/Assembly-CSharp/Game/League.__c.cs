// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3809 | Namespace: (global) | Type: League.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class League.<>c
{
	// Fields
	public static readonly League.<>c <>9; // 0x0
	public static Comparison<DataTeam> <>9__30_0; // 0x8

	// Methods

	// RVA: 0x6F4CA4
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c$$.cctor @ 0x6F4CA4
		// // private static void .cctor() { }
		//
		// undefined8 FUN_006f4ca4(undefined8 param_1,ulong *param_2)
		//
		// {
		//   int in_w8;
		//   ushort *in_x9;
		//   ulong uVar1;
		//   ulong in_x10;
		//   uint uVar2;
		//   ulong in_x11;
		//   long lVar3;
		//
		//   do {
		//     uVar1 = in_x10;
		//     if (in_x11 != 0) {
		//       uVar2 = (uint)in_x11;
		//       if (uVar2 < 0x30) {
		// LAB_006f4cb0:
		//         lVar3 = -0x57;
		//       }
		//       else if (uVar2 < 0x3a) {
		//         lVar3 = -0x30;
		//       }
		//       else {
		//         if (5 < (uVar2 - 0x41 & 0xffff)) goto LAB_006f4cb0;
		//         lVar3 = -0x37;
		//       }
		//       uVar1 = lVar3 + in_x10 + in_x11;
		//       in_x9 = in_x9 + 1;
		//       if (uVar1 < in_x10) {
		//         return 0;
		//       }
		//     }
		//     in_w8 = in_w8 + -1;
		//     if (in_w8 < 0) {
		//       *param_2 = uVar1;
		//       return 1;
		//     }
		//     if (uVar1 >> 0x3c != 0) {
		//       return 0;
		//     }
		//     in_x11 = (ulong)*in_x9;
		//     in_x10 = uVar1 << 4;
		//   } while( true );
		// }
	}

	// RVA: 0x6F4D08
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c$$.ctor @ 0x6F4D08
		// // public void .ctor() { }
		//
		// void FUN_006f4d08(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6F4D10
	internal int <CreateGroup>b__30_0(DataTeam x, DataTeam y) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] League.<>c$$<CreateGroup>b__30_0 @ 0x6F4D10
		// // internal int <CreateGroup>b__30_0(DataTeam x, DataTeam y) { }
		//
		// bool FUN_006f4d10(short param_1)
		//
		// {
		//   int in_w8;
		//
		//   if (in_w8 == 0x20) {
		//     return true;
		//   }
		//   return (ushort)(param_1 - 9U) < 5;
		// }
	}
}
