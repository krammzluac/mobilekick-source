// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3967 | Namespace: (global) | Type: ScenePass
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class ScenePass : BaseGUIMenu
{
	// Fields
	public static ScenePass current; // 0x0

	// Methods

	// RVA: 0x9FF424
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ScenePass$$OnAwake @ 0x9FF424
		// // void ScenePass__OnAwake (ScenePass_o* __this, const MethodInfo* method);
		//
		// void FUN_009ff424(void)
		//
		// {
		//   long *plVar1;
		//   long unaff_x19;
		//
		//   plVar1 = (long *)FUN_0052c8f8();
		//   func_0x00a4b0a8(plVar1,1,0);
		//   if (unaff_x19 != 0) {
		//     if (plVar1 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar1 + 0x2f8))(plVar1);
		//   }
		//   func_0x009fddac();
		//   return;
		// }
	}

	// RVA: 0x9FF478
	public static void Show(NotifyEvent callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ScenePass$$Show @ 0x9FF478
		// // void ScenePass__Show (NotifyEvent_o* callback, const MethodInfo* method);
		//
		// void FUN_009ff478(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9FF56C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ScenePass$$.ctor @ 0x9FF56C
		// // void ScenePass___ctor (ScenePass_o* __this, const MethodInfo* method);
		//
		// void FUN_009ff56c(long param_1,undefined8 param_2)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long *in_x9;
		//   undefined8 in_stack_00000008;
		//
		//   bVar1 = *(byte *)(*in_x9 + 0x120);
		//   if ((*(byte *)(param_1 + 0x120) < bVar1) ||
		//      (*(long *)(*(long *)(param_1 + 200) + (ulong)bVar1 * 8 + -8) != *in_x9)) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     param_2 = 0;
		//   }
		//   func_0x009ff020(param_2);
		//   return;
		// }
	}
}
