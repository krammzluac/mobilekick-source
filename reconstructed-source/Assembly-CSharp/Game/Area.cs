// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3824 | Namespace: (global) | Type: Area
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Area : MonoBehaviour
{
	// Fields
	public RealTimeZone zoneGame; // 0x18
	public RealTimeZone zoneCam; // 0x20
	public RealTimeZone zoneGoal; // 0x28
	public RealTimeZone zoneGoalLeft; // 0x30
	public RealTimeZone zoneGoalRight; // 0x38
	public RealTimeZone zoneGoalMiddle; // 0x40
	public static Area2D game; // 0x0
	public static Area2D cam; // 0x8
	public static Area2D goal; // 0x10
	public static Area2D goalLeft; // 0x18
	public static Area2D goalRight; // 0x20
	public static Area2D goalMiddle; // 0x28

	// Methods

	// RVA: 0x719240
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Area$$Awake @ 0x719240
		// // void Area__Awake (Area_o* __this, const MethodInfo* method);
		//
		// void FUN_00719240(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4,undefined8 param_5)
		//
		// {
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   if ((bRam00000000014c8fa5 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014310b0);
		//     bRam00000000014c8fa5 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e930 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e930 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   FUN_007241d8(param_5);
		//   return;
		// }
	}

	// RVA: 0x719480
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Area$$.ctor @ 0x719480
		// // void Area___ctor (Area_o* __this, const MethodInfo* method);
		//
		// void FUN_00719480(void)
		//
		// {
		//   undefined *puVar1;
		//   float fVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//   long lVar5;
		//   long *unaff_x21;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//   float fVar9;
		//   float fStack0000000000000008;
		//   float fStack000000000000000c;
		//
		//   FUN_0051ea2c();
		//   (**(code **)(*unaff_x21 + 0x248))();
		//   if ((unaff_x20 & 1) != 0) {
		//     if ((bRam00000000014c8d62 & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//       bRam00000000014c8d62 = 1;
		//     }
		//     puVar1 = PTR_DAT_0142ee00;
		//     lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_0070e7c0(lVar5);
		//     if (iVar3 == 6) {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       _fStack0000000000000008 = 0;
		//       FUN_0070e2c4(lVar5,&stack0x00000008);
		//       uVar4 = func_0x00ba3464(_fStack0000000000000008 & 0xffffffff,fStack000000000000000c,
		//                               unaff_x19 + 0x10,0);
		//       if ((uVar4 & 1) != 0) {
		//         if (unaff_x19 == 0) {
		//           FUN_0051ea2c(0);
		//           FUN_0051ea2c(0);
		//         }
		//         fVar9 = *(float *)(unaff_x19 + 0x40);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         _fStack0000000000000008 = 0;
		//         FUN_0070e360(lVar5,&stack0x00000008);
		//         fVar2 = fStack0000000000000008;
		//         fVar6 = (float)func_0x00ba33bc(unaff_x19 + 0x30,0);
		//         fVar7 = (float)func_0x00ba33bc(unaff_x19 + 0x20,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar8 = func_0x00b98cd4(fVar9 + fVar2 * 20.0,0,fVar6 - fVar7,0);
		//         *(undefined4 *)(unaff_x19 + 0x40) = uVar8;
		//         fVar9 = *(float *)(unaff_x19 + 0x44);
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         _fStack0000000000000008 = 0;
		//         FUN_0070e360(lVar5,&stack0x00000008);
		//         fVar2 = fStack000000000000000c;
		//         fVar6 = (float)func_0x00ba33cc(unaff_x19 + 0x30,0);
		//         fVar7 = (float)func_0x00ba33cc(unaff_x19 + 0x20,0);
		//         fVar9 = (float)func_0x00b98cd4(fVar9 + fVar2 * 20.0,0,fVar6 - fVar7,0);
		//         *(float *)(unaff_x19 + 0x44) = fVar9;
		//         if (*(float *)(unaff_x19 + 0x40) < 0.0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = 0;
		//         }
		//         if (fVar9 < 0.0) {
		//           *(undefined4 *)(unaff_x19 + 0x44) = 0;
		//         }
		//         *(undefined1 *)(unaff_x19 + 0x48) = 1;
		//         if ((bRam00000000014c8d62 & 1) == 0) {
		//           FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//           bRam00000000014c8d62 = 1;
		//         }
		//         lVar5 = **(long **)(*(long *)puVar1 + 0xb8);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_007110b0(lVar5);
		//       }
		//     }
		//   }
		//   return;
		// }
	}
}
