// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4223 | Namespace: (global) | Type: JSONNode.<get_Childs>d__17
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class JSONNode.<get_Childs>d__17 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private JSONNode <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20

	// Properties
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0xA04C14
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$.ctor @ 0xA04C14
		// // public void .ctor(int <>1__state) { }
		//
		// undefined8 FUN_00a04c14(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   bool bVar5;
		//   uint unaff_w19;
		//   uint uVar6;
		//   int iVar7;
		//   long unaff_x21;
		//   int unaff_w22;
		//   int unaff_w24;
		//   uint unaff_w25;
		//   uint unaff_w26;
		//   uint unaff_w27;
		//   int unaff_w28;
		//   undefined1 *in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//
		//   do {
		//     bVar5 = true;
		//     do {
		//       while (((uVar1 = *(ushort *)(unaff_x21 + (long)unaff_w24 * 2), bVar5 &&
		//               (unaff_w24 + 3 < unaff_w22)) && (uVar2 = FUN_00a04fd0(), (uVar2 & 1) != 0))) {
		//         unaff_w24 = unaff_w24 + 4;
		//         bVar5 = false;
		//         unaff_w25 = 1;
		//         if (unaff_w22 <= unaff_w24) goto LAB_00a04cbc;
		//       }
		//       uVar6 = (uint)uVar1;
		//       if (unaff_w28 < (int)(uint)uVar1) {
		//         if ((uVar6 == unaff_w27) || (uVar6 == unaff_w26)) {
		// LAB_00a04ca8:
		//           iVar7 = 1;
		//           goto joined_r0x00a04cac;
		//         }
		//       }
		//       else if ((uVar6 == 0x2e) || (uVar6 == unaff_w19)) goto LAB_00a04ca8;
		//       unaff_w24 = unaff_w24 + 1;
		//       bVar5 = false;
		//     } while (unaff_w24 < unaff_w22);
		//     iVar7 = 0;
		// joined_r0x00a04cac:
		//     if ((unaff_w25 & 1) != 0) {
		// LAB_00a04cbc:
		//                     /* try { // try from 00a04cc8 to 00a04ccf has its CatchHandler @ 00a04d20 */
		//       lVar3 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143dad8);
		//                     /* try { // try from 00a04cd0 to 00a04cdb has its CatchHandler @ 00a04d1c */
		//       FUN_00b7aa5c(lVar3,0);
		//                     /* try { // try from 00a04ce0 to 00a04cf7 has its CatchHandler @ 00a04d18 */
		//       uVar4 = thunk_FUN_00bd9304(0);
		//       if (lVar3 == 0) {
		//                     /* try { // try from 00a04cfc to 00a04d13 has its CatchHandler @ 00a04d24 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00b7bc70(lVar3,uVar4,0);
		//       *in_stack_00000008 = 1;
		//       return in_stack_00000010;
		//     }
		//     while( true ) {
		//       unaff_w24 = unaff_w24 + iVar7;
		//       if (unaff_w22 <= unaff_w24) {
		//         return in_stack_00000010;
		//       }
		//       if (unaff_w24 < unaff_w22) break;
		//       iVar7 = 0;
		//     }
		//     unaff_w25 = 0;
		//   } while( true );
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA05F68
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$System.IDisposable.Dispose @ 0xA05F68
		// // private void System.IDisposable.Dispose() { }
		//
		// void FUN_00a05f68(undefined8 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(*param_1);
		//   FUN_006fcf48();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0144f340);
		// }
	}

	// RVA: 0xA05F6C
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$MoveNext @ 0xA05F6C
		// // private bool MoveNext() { }
		//
		// void FUN_00a05f6c(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = thunk_FUN_0052cc84(param_1);
		//   FUN_006fcf48();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_0144f340);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA05F84
	private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current @ 0xA05F84
		// // private JSONNode System.Collections.Generic.IEnumerator<SimpleJSON.JSONNode>.get_Current() { }
		//
		// void FUN_00a05f84(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA05F8C
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$System.Collections.IEnumerator.Reset @ 0xA05F8C
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// void FUN_00a05f8c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA05FF4
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$System.Collections.IEnumerator.get_Current @ 0xA05FF4
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// void FUN_00a05ff4(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   FUN_009e6b04(param_2,*param_1,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_2,0,*(undefined8 *)PTR_DAT_0144f340);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA05FFC
	private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator @ 0xA05FFC
		// // private IEnumerator<JSONNode> System.Collections.Generic.IEnumerable<SimpleJSON.JSONNode>.GetEnumerator() { }
		//
		// void FUN_00a05ffc(undefined8 param_1)
		//
		// {
		//   FUN_009e6b04();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(param_1,0,*(undefined8 *)PTR_DAT_0144f340);
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xA06094
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONNode.<get_Childs>d__17$$System.Collections.IEnumerable.GetEnumerator @ 0xA06094
		// // private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
		//
		// void FUN_00a06094(void)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_0143d510);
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
}
