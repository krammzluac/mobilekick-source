// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4224 | Namespace: (global) | Type: JSONNode.<get_DeepChilds>d__19
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class JSONNode.<get_DeepChilds>d__19 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private JSONNode <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public JSONNode <>4__this; // 0x28
	private IEnumerator<JSONNode> <>7__wrap1; // 0x30
	private IEnumerator<JSONNode> <>7__wrap2; // 0x38

	// Properties
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0xA04CD0
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$.ctor @ 0xA04CD0
		// // public void .ctor(int <>1__state) { }
		//
		// undefined8 FUN_00a04cd0(void)
		//
		// {
		//   long unaff_x25;
		//   undefined1 *in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//   FUN_00b7aa5c();
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//   thunk_FUN_00bd9304(0);
		//   if (unaff_x25 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00b7bc70();
		//   *in_stack_00000008 = 1;
		//   return in_stack_00000010;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA06098
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$System.IDisposable.Dispose @ 0xA06098
		// // private void System.IDisposable.Dispose() { }
		//
		// void FUN_00a06098(long param_1)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x510));
		//   *(undefined1 *)(unaff_x20 + 0xe8d) = 1;
		//   if (*(char *)((long)unaff_x19 + 0x35) != '\0') {
		//     plVar2 = (long *)thunk_FUN_005574d0();
		//     FUN_004e25e0(plVar2,0);
		//     uVar3 = (**(code **)(*plVar2 + 0x2b8))(plVar2,*(undefined8 *)(*plVar2 + 0x2c0));
		//     uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457628);
		//     FUN_006fcf48(uVar4,uVar3,0);
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01445ee0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x19 + 0x1b8))();
		//   if ((uVar1 & 1) != 0) {
		//     if (unaff_x19[7] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00a06164(unaff_x19[7]);
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0xA062B4
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$MoveNext @ 0xA062B4
		// // private bool MoveNext() { }
		//
		// void FUN_00a062b4(long *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   FUN_004e25e0(param_1,0);
		//   uVar1 = (**(code **)(*param_1 + 0x2b8))(param_1,*(undefined8 *)(*param_1 + 0x2c0));
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457628);
		//   FUN_006fcf48(uVar2,uVar1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0145f390);
		// }
	}

	// RVA: 0xA061F4
	private void <>m__Finally1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$<>m__Finally1 @ 0xA061F4
		// // private void <>m__Finally1() { }
		//
		// void FUN_00a061f4(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   undefined8 uVar6;
		//   int unaff_w21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_0143a808);
		//   *(undefined1 *)(unaff_x25 + 0xe8e) = 1;
		//   if (*(char *)((long)unaff_x24 + 0x35) == '\0') {
		//     uVar1 = (**(code **)(*unaff_x24 + 0x198))();
		//     if ((uVar1 & 1) == 0) {
		//       uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143d580);
		//       FUN_0093b0a4(uVar4,*(undefined8 *)PTR_DAT_01430380,0);
		//     }
		//     else if (unaff_x23 == 0) {
		//       uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//       FUN_009dcac8(uVar4,*(undefined8 *)PTR_DAT_014457a0,0);
		//     }
		//     else {
		//       if (unaff_w21 < 0) {
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ba08);
		//         puVar5 = (undefined8 *)PTR_DAT_0143d9d8;
		//       }
		//       else {
		//         if (-1 < unaff_w22) {
		//           if (unaff_w21 + unaff_w22 <= *(int *)(unaff_x23 + 0x18)) {
		//             lVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_014308e0);
		//             puVar5 = *(undefined8 **)PTR_DAT_01437008;
		//             uVar6 = *puVar5;
		//             *(long **)(lVar2 + 0x20) = unaff_x24;
		//             *(undefined8 **)(lVar2 + 0x28) = puVar5;
		//             *(undefined8 *)(lVar2 + 0x10) = uVar6;
		//             if (lVar2 != 0) {
		//               FUN_00a0640c(lVar2);
		//               return;
		//             }
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//           FUN_009de5b8(uVar4,*(undefined8 *)PTR_DAT_0143b188,0);
		//           goto LAB_00a063ec;
		//         }
		//         uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ba08);
		//         puVar5 = (undefined8 *)PTR_DAT_01427cd8;
		//       }
		//       FUN_009e6b60(uVar4,*puVar5,*(undefined8 *)PTR_DAT_0144a068,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)thunk_FUN_005574d0();
		//     FUN_004e25e0(plVar3,0);
		//     uVar6 = (**(code **)(*plVar3 + 0x2b8))(plVar3,*(undefined8 *)(*plVar3 + 0x2c0));
		//     uVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01457628);
		//     FUN_006fcf48(uVar4,uVar6,0);
		//   }
		// LAB_00a063ec:
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_0145f390);
		// }
	}

	// RVA: 0xA06134
	private void <>m__Finally2() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$<>m__Finally2 @ 0xA06134
		// // private void <>m__Finally2() { }
		//
		// void FUN_00a06134(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84();
		//   FUN_006fcf48();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01445ee0);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA066F0
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current @ 0xA066F0
		// // private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() { }
		//
		// void FUN_00a066f0(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA066F8
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$System.Collections.IEnumerator.Reset @ 0xA066F8
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// void FUN_00a066f8(undefined8 param_1)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA06760
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$System.Collections.IEnumerator.get_Current @ 0xA06760
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// void FUN_00a06760(void)
		//
		// {
		//   undefined *puVar1;
		//   long unaff_x23;
		//   long unaff_x29;
		//   undefined8 uStack0000000000000018;
		//
		//   *(undefined1 *)(unaff_x23 + 0xe98) = 1;
		//   puVar1 = PTR_DAT_01457af8;
		//   uStack0000000000000018 = 0;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,unaff_x29 + -0x24);
		//   FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000028);
		//   FUN_00540b54();
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA06768
	private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator @ 0xA06768
		// // private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() { }
		//
		// void FUN_00a06768(void)
		//
		// {
		//   undefined *puVar1;
		//   long unaff_x29;
		//   undefined8 uStack0000000000000018;
		//
		//   puVar1 = PTR_DAT_01457af8;
		//   uStack0000000000000018 = 0;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_01457af8,unaff_x29 + -0x24);
		//   FUN_0052c85c(*(undefined8 *)puVar1,&stack0x00000028);
		//   FUN_00540b54();
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA06818
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_DeepChilds>d__19$$System.Collections.IEnumerable.GetEnumerator @ 0xA06818
		// // private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
		//
		// void FUN_00a06818(long param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long in_x9;
		//   long in_x10;
		//   uint in_w11;
		//
		//   if (((((uint)in_x10 <= in_w11) && (*(long *)(*(long *)(param_1 + 200) + in_x10 * 8 + -8) == in_x9)
		//        ) && (plVar1 = (long *)(**(code **)(param_1 + 0x228))(), plVar1 != (long *)0x0)) &&
		//      (*plVar1 == *(long *)PTR_DAT_014308e0)) {
		//     FUN_00a068ec();
		//     return;
		//   }
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0142c3a8);
		//   FUN_009e2b00(uVar2,*(undefined8 *)PTR_DAT_014214a0,*(undefined8 *)PTR_DAT_01432a80,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_0142b120);
		// }
	}
}
