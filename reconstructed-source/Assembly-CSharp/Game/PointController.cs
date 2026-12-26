// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3873 | Namespace: (global) | Type: PointController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class PointController : BaseObject
{
	// Fields
	public AudioClip clip; // 0x58
	public Sprite[] sprites; // 0x60
	private bool _start; // 0x68

	// Methods

	// RVA: 0x9FA734
	public void Setup(Vector3 startPosition, int point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PointController$$Setup @ 0x9FA734
		// // void PointController__Setup (PointController_o* __this, UnityEngine_Vector3_o startPosition, int32_t point, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x009fa95c) */
		//
		// bool FUN_009fa734(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   long lVar3;
		//   undefined4 *unaff_x19;
		//   long unaff_x23;
		//   long *unaff_x27;
		//   undefined8 in_stack_00000010;
		//
		//   FUN_0067c40c();
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x58);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00685d28(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x98);
		//   if (unaff_x23 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0093f278(*(undefined4 *)(unaff_x23 + 0x18),0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = FUN_00686980(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar3);
		//   uVar2 = func_0x009fa06c(iVar1);
		//   *unaff_x19 = uVar2;
		//   return iVar1 == 0 && in_stack_00000010._4_4_ == 0;
		// }
	}

	// RVA: 0x9FA92C
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PointController$$Update @ 0x9FA92C
		// // void PointController__Update (PointController_o* __this, const MethodInfo* method);
		//
		// bool FUN_009fa92c(long param_1)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 *unaff_x19;
		//   long unaff_x21;
		//   long lVar2;
		//   int unaff_w25;
		//   undefined8 in_stack_00000010;
		//
		//   if (param_1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(param_1 + 0x88);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar2);
		//   if (unaff_x21 != 0) {
		//     FUN_0051e99c();
		//   }
		//   uVar1 = func_0x009fa06c(unaff_w25);
		//   *unaff_x19 = uVar1;
		//   return unaff_w25 == 0 && in_stack_00000010._4_4_ == 0;
		// }
	}

	// RVA: 0x9FAC10
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PointController$$.ctor @ 0x9FAC10
		// // void PointController___ctor (PointController_o* __this, const MethodInfo* method);
		//
		// void FUN_009fac10(long param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined8 unaff_x20;
		//
		//   func_0x009ef610();
		//   *(undefined8 *)(param_1 + 0x10) = unaff_x20;
		//   *(undefined8 *)(param_1 + 0x18) = param_3;
		//   return;
		// }
	}
}
