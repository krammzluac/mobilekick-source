// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3904 | Namespace: (global) | Type: RowCompareEvent
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class RowCompareEvent : MulticastDelegate
{
	// Methods

	// RVA: 0x9FE404
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowCompareEvent$$.ctor @ 0x9FE404
		// // void RowCompareEvent___ctor (RowCompareEvent_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// void FUN_009fe404(undefined8 param_1)
		//
		// {
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x9FE414
	public virtual int Invoke(string key, GridRow rowA, GridRow rowB) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowCompareEvent$$Invoke @ 0x9FE414
		// // int32_t RowCompareEvent__Invoke (RowCompareEvent_o* __this, System_String_o* key, GridRow_o* rowA, GridRow_o* rowB, const MethodInfo* method);
		//
		// void FUN_009fe414(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x9FEBEC
	public virtual IAsyncResult BeginInvoke(string key, GridRow rowA, GridRow rowB, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowCompareEvent$$BeginInvoke @ 0x9FEBEC
		// // System_IAsyncResult_o* RowCompareEvent__BeginInvoke (RowCompareEvent_o* __this, System_String_o* key, GridRow_o* rowA, GridRow_o* rowB, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// undefined4 FUN_009febec(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined4 uVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *plVar4;
		//
		//   iVar2 = *(int *)(unaff_x19 + 0x10);
		//   if (unaff_x20 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = (**(code **)(*unaff_x20 + 0x208))();
		//   if (iVar2 < iVar1 + -1) {
		//     iVar2 = *(int *)(unaff_x19 + 0x10) + 1;
		//     uVar3 = 1;
		//   }
		//   else {
		//     plVar4 = *(long **)(unaff_x19 + 0x18);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = (**(code **)(*plVar4 + 0x208))(plVar4,*(undefined8 *)(*plVar4 + 0x210));
		//     uVar3 = 0;
		//   }
		//   *(int *)(unaff_x19 + 0x10) = iVar2;
		//   return uVar3;
		// }
	}

	// RVA: 0x9FEC1C
	public virtual int EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowCompareEvent$$EndInvoke @ 0x9FEC1C
		// // int32_t RowCompareEvent__EndInvoke (RowCompareEvent_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// undefined8 FUN_009fec1c(void)
		//
		// {
		//   long unaff_x19;
		//
		//   *(int *)(unaff_x19 + 0x10) = *(int *)(unaff_x19 + 0x10) + 1;
		//   return 1;
		// }
	}
}
