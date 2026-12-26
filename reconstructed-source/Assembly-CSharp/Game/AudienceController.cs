// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3825 | Namespace: (global) | Type: AudienceController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class AudienceController : BaseObject
{
	// Methods

	// RVA: 0x7196EC
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AudienceController$$Awake @ 0x7196EC
		// // void AudienceController__Awake (AudienceController_o* __this, const MethodInfo* method);
		//
		// void FUN_007196ec(void)
		//
		// {
		//   long lVar1;
		//   undefined1 unaff_w20;
		//   long unaff_x23;
		//   long *unaff_x24;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x23 + 0xd62) = unaff_w20;
		//   lVar1 = **(long **)(*unaff_x24 + 0xb8);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar1);
		//   return;
		// }
	}

	// RVA: 0x7196F8
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AudienceController$$Start @ 0x7196F8
		// // void AudienceController__Start (AudienceController_o* __this, const MethodInfo* method);
		//
		// void FUN_007196f8(long param_1)
		//
		// {
		//   long lVar1;
		//
		//   lVar1 = **(long **)(param_1 + 0xb8);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0(lVar1);
		//   return;
		// }
	}

	// RVA: 0x7197D0
	private void PlayRandomAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AudienceController$$PlayRandomAnim @ 0x7197D0
		// // void AudienceController__PlayRandomAnim (AudienceController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_007197d0(void)
		//
		// {
		//   undefined4 uVar1;
		//   long lVar2;
		//   undefined4 unaff_w20;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   FUN_007122d0();
		//   lVar2 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   lVar2 = FUN_00711f98();
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00711f98();
		//   uStack_10 = in_stack_00000000;
		//   uStack_8 = in_stack_00000008;
		//   if ((bRam00000000014c8e1d & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014546b8);
		//     bRam00000000014c8e1d = 1;
		//   }
		//   uVar1 = *(undefined4 *)(*(long *)(*(long *)PTR_DAT_0144a740 + 0xb8) + 4);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8de8 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01460f40);
		//     bRam00000000014c8de8 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711bf8(unaff_w20,uVar1,&uStack_10);
		//   return 0;
		// }
	}

	// RVA: 0x7198FC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AudienceController$$.ctor @ 0x7198FC
		// // void AudienceController___ctor (AudienceController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_007198fc(undefined4 param_1,undefined4 param_2)
		//
		// {
		//   if ((bRam00000000014c8de8 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01460f40);
		//     bRam00000000014c8de8 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711bf8(param_1,param_2,&stack0x00000000);
		//   return 0;
		// }
	}
}
