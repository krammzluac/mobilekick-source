// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3815 | Namespace: (global) | Type: Serializer
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Serializer
{
	// Methods

	// RVA: -1
	public static T Load<T>(string filename) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: -1
	public static void Save<T>(string filename, T data) {
		// [STUB] RVA -1 di dump.cs (generic/abstract/interface) - tidak ada body native tunggal.
	}

	// RVA: 0x9FFCB0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Serializer$$.ctor @ 0x9FFCB0
		// // void Serializer___ctor (Serializer_o* __this, const MethodInfo* method);
		//
		// void FUN_009ffcb0(long param_1,undefined4 param_2,long *param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   undefined8 in_stack_00000008;
		//
		//   if ((bRam00000000014f0e46 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014317b0);
		//     bRam00000000014f0e46 = 1;
		//   }
		//   if (param_3 != (long *)0x0) {
		//     if (*param_3 != *(long *)PTR_DAT_01434ec0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_3 + 0x40));
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar1,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       param_3 = (long *)0x0;
		//     }
		//   }
		//   plVar2 = *(long **)(param_1 + 0x10);
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar2 + 0x2e8))(plVar2,param_2,param_3,*(undefined8 *)(*plVar2 + 0x2f0));
		//   return;
		// }
	}
}
