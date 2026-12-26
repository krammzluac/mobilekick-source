// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3903 | Namespace: (global) | Type: RowIndexChangedEventHandler
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class RowIndexChangedEventHandler : MulticastDelegate
{
	// Methods

	// RVA: 0x9FEC58
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowIndexChangedEventHandler$$.ctor @ 0x9FEC58
		// // void RowIndexChangedEventHandler___ctor (RowIndexChangedEventHandler_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// undefined4 FUN_009fec58(void)
		//
		// {
		//   undefined4 in_w8;
		//
		//   return in_w8;
		// }
	}

	// RVA: 0x9FEC68
	public virtual void Invoke(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowIndexChangedEventHandler$$Invoke @ 0x9FEC68
		// // void RowIndexChangedEventHandler__Invoke (RowIndexChangedEventHandler_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_009fec68(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9FF3E8
	public virtual IAsyncResult BeginInvoke(object sender, GridRow row, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowIndexChangedEventHandler$$BeginInvoke @ 0x9FF3E8
		// // System_IAsyncResult_o* RowIndexChangedEventHandler__BeginInvoke (RowIndexChangedEventHandler_o* __this, Il2CppObject* sender, GridRow_o* row, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// void FUN_009ff3e8(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long in_x9;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_x9 == param_3) {
		//     if (unaff_x19 != 0) {
		//                     /* WARNING: Could not recover jumptable at 0x009ff4a4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (**(code **)(param_1 + 0x2f8))();
		//       return;
		//     }
		//   }
		//   else {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(param_1 + 0x40));
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     plVar2 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01430b50);
		//     func_0x00a4b0a8(plVar2,1,0);
		//     if (unaff_x19 != 0) {
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar2 + 0x2f8))(plVar2);
		//     }
		//     func_0x009fddac();
		//   }
		//   return;
		// }
	}

	// RVA: 0x9FF418
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowIndexChangedEventHandler$$EndInvoke @ 0x9FF418
		// // void RowIndexChangedEventHandler__EndInvoke (RowIndexChangedEventHandler_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// void FUN_009ff418(void)
		//
		// {
		//   long *plVar1;
		//   long unaff_x19;
		//
		//   plVar1 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01430b50);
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
}
