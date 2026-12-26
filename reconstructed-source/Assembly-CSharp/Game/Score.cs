// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3814 | Namespace: (global) | Type: Score
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class Score
{
	// Fields
	private static Dictionary<ScoreType, int> _table; // 0x0

	// Methods

	// RVA: 0x9FF608
	public static void Initialize(GameLevel level, GameMode mode) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Score$$Initialize @ 0x9FF608
		// // void Score__Initialize (int32_t level, int32_t mode, const MethodInfo* method);
		//
		// void FUN_009ff608(ulong param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x21;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433aa8);
		//     *(undefined1 *)(unaff_x21 + 0xe42) = 1;
		//   }
		//   plVar2 = (long *)func_0x009fdf1c(param_2,param_3);
		//   if ((plVar2 != (long *)0x0) && (plVar2 = (long *)plVar2[3], plVar2 != (long *)0x0)) {
		//     lVar4 = *plVar2;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_01430b50 + 0x120);
		//     if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_01430b50)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       plVar2 = (long *)0x0;
		//     }
		//   }
		//   func_0x009ff2a4(plVar2);
		//   return;
		// }
	}

	// RVA: 0x9FF7E4
	public static int GetScore(ScoreType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Score$$GetScore @ 0x9FF7E4
		// // int32_t Score__GetScore (int32_t type, const MethodInfo* method);
		//
		// void FUN_009ff7e4(long param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x009ff7ec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x248))();
		//   return;
		// }
	}

	// RVA: 0x9FF784
	public static int BuildScore(GameLevel level, GameMode mode, ScoreType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Score$$BuildScore @ 0x9FF784
		// // int32_t Score__BuildScore (int32_t level, int32_t mode, int32_t type, const MethodInfo* method);
		//
		// /* WARNING: Possible PIC construction at 0x009fe124: Changing call to branch */
		// /* WARNING: Possible PIC construction at 0x009fe214: Changing call to branch */
		// /* WARNING: Removing unreachable block (ram,0x009fe128) */
		// /* WARNING: Removing unreachable block (ram,0x009fe130) */
		// /* WARNING: Removing unreachable block (ram,0x009fe138) */
		// /* WARNING: Removing unreachable block (ram,0x009fe148) */
		// /* WARNING: Removing unreachable block (ram,0x009fe154) */
		// /* WARNING: Removing unreachable block (ram,0x009fe180) */
		// /* WARNING: Removing unreachable block (ram,0x009fe160) */
		// /* WARNING: Removing unreachable block (ram,0x009fe170) */
		// /* WARNING: Removing unreachable block (ram,0x009fe18c) */
		// /* WARNING: Removing unreachable block (ram,0x009fe1a4) */
		// /* WARNING: Removing unreachable block (ram,0x009fe1ac) */
		// /* WARNING: Removing unreachable block (ram,0x009fe1b4) */
		// /* WARNING: Removing unreachable block (ram,0x009fe1cc) */
		// /* WARNING: Removing unreachable block (ram,0x009fe1d4) */
		// /* WARNING: Removing unreachable block (ram,0x009fe218) */
		// /* WARNING: Removing unreachable block (ram,0x009fe21c) */
		// /* WARNING: Removing unreachable block (ram,0x009fe224) */
		// /* WARNING: Removing unreachable block (ram,0x009fe22c) */
		// /* WARNING: Removing unreachable block (ram,0x009fe244) */
		//
		// long FUN_009ff784(long param_1)
		//
		// {
		//   byte bVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long *plVar7;
		//   undefined *puVar8;
		//   undefined1 auVar9 [16];
		//   undefined1 auVar10 [16];
		//   undefined8 uStack_68;
		//   undefined8 uStack_60;
		//   undefined8 uStack_58;
		//   undefined1 *puStack_50;
		//   undefined *puStack_48;
		//
		//   uVar6 = **(undefined8 **)(param_1 + 0x5e8);
		//   uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar4,uVar6,0);
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_0144be88);
		//   auVar10 = FUN_00557724();
		//   lVar5 = auVar10._0_8_;
		//   *(undefined8 *)(lVar5 + 0x50) = 0;
		//   *(undefined8 *)(lVar5 + 0x58) = 0;
		//   if ((bRam00000000014f0e2f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01445c20);
		//     bRam00000000014f0e2f = 1;
		//   }
		//   if (*(char *)(lVar5 + 0x10) == '\0') {
		//     if (auVar10._8_8_ == 0) {
		//       FUN_00514a48();
		//       plVar7 = *(long **)(lVar5 + 0x18);
		//       *(undefined8 *)(lVar5 + 0x30) = 0;
		//       if (plVar7 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = (**(code **)(*plVar7 + 0x288))(plVar7,*(undefined8 *)(*plVar7 + 0x290));
		//       iVar2 = (int)lVar3 + -1;
		//       auVar10._8_4_ = iVar2;
		//       auVar10._0_8_ = lVar5;
		//       auVar10._12_4_ = 0;
		//       if (iVar2 < 0) goto code_r0x009fe24c;
		//       auVar9._8_4_ = iVar2;
		//       auVar9._0_8_ = lVar5;
		//       auVar9._12_4_ = 0;
		//       puVar8 = &UNK_009fe218;
		//     }
		//     else {
		//       plVar7 = *(long **)(lVar5 + 0x28);
		//       FUN_00514a48();
		//       if (plVar7 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar7 + 0x318))(plVar7,auVar10._8_8_,*(undefined8 *)(*plVar7 + 800));
		//       plVar7 = *(long **)(lVar5 + 0x18);
		//       if (plVar7 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = (**(code **)(*plVar7 + 0x288))(plVar7,*(undefined8 *)(*plVar7 + 0x290));
		//       iVar2 = (int)lVar3 + -1;
		//       if (iVar2 < 0) {
		// code_r0x009fe24c:
		//         *(int *)(lVar5 + 0x40) = *(int *)(lVar5 + 0x40) + 1;
		//         return lVar3;
		//       }
		//       auVar9._8_4_ = iVar2;
		//       auVar9._0_8_ = lVar5;
		//       auVar9._12_4_ = 0;
		//       puVar8 = &UNK_009fe128;
		//     }
		//   }
		//   else {
		//     uVar6 = *(undefined8 *)PTR_DAT_0144a5e8;
		//     uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//     auVar10._8_8_ = uVar4;
		//     auVar10._0_8_ = uVar6;
		//     FUN_0093b0a4(uVar4,uVar6,0);
		//     FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01422f78);
		//     puVar8 = &DAT_009fe2b4;
		//     auVar9 = FUN_00557724();
		//   }
		//   uStack_60 = auVar10._8_8_;
		//   uStack_58 = auVar10._0_8_;
		//   puStack_50 = &stack0xfffffffffffffff0;
		//   puStack_48 = puVar8;
		//   if ((bRam00000000014f0e32 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423510);
		//     auVar10._8_8_ = uStack_60;
		//     auVar10._0_8_ = uStack_58;
		//     bRam00000000014f0e32 = 1;
		//   }
		//   uStack_60 = auVar10._8_8_;
		//   uStack_58 = auVar10._0_8_;
		//   plVar7 = *(long **)(auVar9._0_8_ + 0x18);
		//   if (plVar7 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     auVar10._8_8_ = uStack_60;
		//     auVar10._0_8_ = uStack_58;
		//   }
		//   uStack_60 = auVar10._8_8_;
		//   uStack_58 = auVar10._0_8_;
		//   plVar7 = (long *)(**(code **)(*plVar7 + 0x2d8))
		//                              (plVar7,auVar9._8_8_ & 0xffffffff,*(undefined8 *)(*plVar7 + 0x2e0));
		//   puVar8 = PTR_DAT_0142f7a8;
		//   if (plVar7 != (long *)0x0) {
		//     lVar5 = *plVar7;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142f7a8 + 0x120);
		//     if ((bVar1 <= *(byte *)(lVar5 + 0x120)) &&
		//        (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)PTR_DAT_0142f7a8))
		//     goto code_r0x009fe384;
		//     FUN_005555dc(&uStack_68,*(undefined8 *)(lVar5 + 0x40));
		//     uVar4 = FUN_0051f818(uStack_68);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&uStack_68);
		//   }
		//   FUN_0051ea2c(0);
		// code_r0x009fe384:
		//   lVar5 = *plVar7;
		//   bVar1 = *(byte *)(*(long *)puVar8 + 0x120);
		//   if ((bVar1 <= *(byte *)(lVar5 + 0x120)) &&
		//      (*(long *)(*(long *)(lVar5 + 200) + (ulong)bVar1 * 8 + -8) == *(long *)puVar8)) {
		//     return plVar7[2];
		//   }
		//   FUN_005555dc(&uStack_68,*(undefined8 *)(lVar5 + 0x40));
		//   uVar4 = FUN_0051f818(uStack_68);
		//   FUN_0051e99c(uVar4,0,0);
		//   uVar4 = func_0x005fd748(&uStack_68);
		//   func_0x005fd748(&uStack_68);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(uVar4);
		// }
	}
}
