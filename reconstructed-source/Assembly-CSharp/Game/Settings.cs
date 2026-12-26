// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3818 | Namespace: (global) | Type: Settings
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class Settings
{
	// Fields
	public const string dataVersion = "1.0";
	public static Settings current; // 0x0
	public string version; // 0x10
	public GraphicLevel graphicLevel; // 0x18
	public GameLevel gameLevel; // 0x1C
	public bool show_dribblingTutorial; // 0x20
	public int bannerShowCount; // 0x24

	// Methods

	// RVA: 0x9FFCB8
	public static void Save() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Settings$$Save @ 0x9FFCB8
		// // void Settings__Save (const MethodInfo* method);
		//
		// void FUN_009ffcb8(ulong param_1,long param_2,undefined4 param_3,long *param_4)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014317b0);
		//     *(undefined1 *)(unaff_x22 + 0xe46) = 1;
		//   }
		//   if (param_4 != (long *)0x0) {
		//     if (*param_4 != *(long *)PTR_DAT_01434ec0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_4 + 0x40));
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar1,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       param_4 = (long *)0x0;
		//     }
		//   }
		//   plVar2 = *(long **)(param_2 + 0x10);
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar2 + 0x2e8))(plVar2,param_3,param_4,*(undefined8 *)(*plVar2 + 0x2f0));
		//   return;
		// }
	}

	// RVA: 0x9FFD48
	public static void Load() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Settings$$Load @ 0x9FFD48
		// // void Settings__Load (const MethodInfo* method);
		//
		// void FUN_009ffd48(long param_1)
		//
		// {
		//   (**(code **)(param_1 + 0x2e8))();
		//   return;
		// }
	}

	// RVA: 0x9FFEF0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Settings$$.ctor @ 0x9FFEF0
		// // void Settings___ctor (Settings_o* __this, const MethodInfo* method);
		//
		// uint FUN_009ffef0(void)
		//
		// {
		//   uint uVar1;
		//   long *unaff_x19;
		//
		//   uVar1 = (**(code **)(*unaff_x19 + 0x338))();
		//   return uVar1 & 1;
		// }
	}
}
