// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4227 | Namespace: (global) | Type: JSONArray.<GetEnumerator>d__14
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class JSONArray.<GetEnumerator>d__14 : IEnumerator<object>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public JSONArray <>4__this; // 0x20
	private List.Enumerator<JSONNode> <>7__wrap1; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0xA0117C
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$.ctor @ 0xA0117C
		// // public void .ctor(int <>1__state) { }
		//
		// void FUN_00a0117c(void)
		//
		// {
		//   bool in_ZR;
		//   long *plVar1;
		//   long lVar2;
		//   undefined8 in_stack_00000008;
		//
		//   if (!in_ZR) {
		//                     /* WARNING: Subroutine does not return */
		//     _Unwind_Resume();
		//   }
		//   plVar1 = (long *)__cxa_begin_catch();
		//   lVar2 = *plVar1;
		//   __cxa_end_catch();
		//   if (in_stack_00000008._4_1_ != '\0') {
		//     thunk_FUN_005529fc();
		//   }
		//   if (lVar2 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(lVar2,0,0);
		//   }
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA01744
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$System.IDisposable.Dispose @ 0xA01744
		// // private void System.IDisposable.Dispose() { }
		//
		// void thunk_FUN_009efc80(void)
		//
		// {
		//   FUN_009efc80();
		//   return;
		// }
	}

	// RVA: 0xA017B8
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$MoveNext @ 0xA017B8
		// // private bool MoveNext() { }
		//
		// void FUN_00a017b8(long param_1,byte param_2)
		//
		// {
		//   undefined8 uVar1;
		//   byte bStack000000000000000c;
		//
		//   if ((DAT_014f0e60 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01423ee8);
		//     DAT_014f0e60 = 1;
		//   }
		//   FUN_009ef610(param_1,0);
		//   bStack000000000000000c = param_2 & 1;
		//   uVar1 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0144d788,&stack0x0000000c);
		//   *(undefined8 *)(param_1 + 0x10) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA01760
	private void <>m__Finally1() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$<>m__Finally1 @ 0xA01760
		// // private void <>m__Finally1() { }
		//
		// void FUN_00a01760(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01449238);
		//   *(undefined1 *)(unaff_x19 + 0xe5f) = 1;
		//   puVar1 = PTR_DAT_01456250;
		//   lVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456250);
		//   FUN_009ef610(lVar2,0);
		//   *(undefined8 *)(lVar2 + 0x10) = 0;
		//   **(long **)(*(long *)puVar1 + 0xb8) = lVar2;
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA0192C
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$System.Collections.Generic.IEnumerator<System.Object>.get_Current @ 0xA0192C
		// // private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
		//
		// void FUN_00a0192c(void)
		//
		// {
		//   long *unaff_x20;
		//
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00a01954. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x20 + 0x128))();
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA01934
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$System.Collections.IEnumerator.Reset @ 0xA01934
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA0199C
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray.<GetEnumerator>d__14$$System.Collections.IEnumerator.get_Current @ 0xA0199C
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// void FUN_00a0199c(long param_1)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar1;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x8f0));
		//   *(undefined1 *)(unaff_x20 + 0xe62) = 1;
		//   uVar1 = **(undefined8 **)(*(long *)PTR_DAT_01434ec0 + 0xb8);
		//   FUN_009ef610();
		//   *(undefined8 *)(unaff_x19 + 0x10) = uVar1;
		//   return;
		// }
	}
}
