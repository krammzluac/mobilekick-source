// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3916 | Namespace: (global) | Type: Trigger
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Trigger : JQObject
{
	// Fields
	public float time; // 0x28
	private float _time; // 0x2C

	// Methods

	// RVA: 0xA09208
	public override void Loop(float deltaTime) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trigger$$Loop @ 0xA09208
		// // void Trigger__Loop (Trigger_o* __this, float deltaTime, const MethodInfo* method);
		//
		// void FUN_00a09208(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   long unaff_x19;
		//   undefined1 auVar4 [16];
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x19 + 0xeb0) = 1;
		//   uVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457628);
		//   FUN_006fcf04(uVar1,0,*(undefined8 *)PTR_DAT_0145b290,0);
		//   puVar3 = *(undefined8 **)PTR_DAT_014497c0;
		//   FUN_0051e99c(uVar1,0);
		//   auVar4 = FUN_00557724();
		//   lVar2 = auVar4._0_8_;
		//   uVar1 = *puVar3;
		//   *(long *)(lVar2 + 0x20) = auVar4._8_8_;
		//   *(undefined8 **)(lVar2 + 0x28) = puVar3;
		//   *(undefined8 *)(lVar2 + 0x10) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA09224
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trigger$$.ctor @ 0xA09224
		// // void Trigger___ctor (Trigger_o* __this, const MethodInfo* method);
		//
		// void FUN_00a09224(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   undefined1 auVar4 [16];
		//
		//   FUN_006fcf04(param_1,0,*(undefined8 *)PTR_DAT_0145b290,0);
		//   puVar2 = *(undefined8 **)PTR_DAT_014497c0;
		//   FUN_0051e99c(param_1,0);
		//   auVar4 = FUN_00557724();
		//   lVar1 = auVar4._0_8_;
		//   uVar3 = *puVar2;
		//   *(long *)(lVar1 + 0x20) = auVar4._8_8_;
		//   *(undefined8 **)(lVar1 + 0x28) = puVar2;
		//   *(undefined8 *)(lVar1 + 0x10) = uVar3;
		//   return;
		// }
	}
}
