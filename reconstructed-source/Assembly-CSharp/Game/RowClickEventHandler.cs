// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3905 | Namespace: (global) | Type: RowClickEventHandler
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class RowClickEventHandler : MulticastDelegate
{
	// Methods

	// RVA: 0x9FDC90
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowClickEventHandler$$.ctor @ 0x9FDC90
		// // void RowClickEventHandler___ctor (RowClickEventHandler_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// void FUN_009fdc90(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   ulong unaff_x21;
		//   ulong unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   undefined4 uStack0000000000000008;
		//   byte bStack000000000000000c;
		//   uint in_stack_00000010;
		//
		//   do {
		//     uVar1 = FUN_0051f84c();
		//     FUN_0051e99c(uVar1,0,0);
		//     do {
		//       func_0x009fddac();
		//       unaff_x21 = unaff_x21 + 1;
		//       if (unaff_x22 == unaff_x21) {
		//         *(byte *)(unaff_x19 + 0x10) = bStack000000000000000c & 1;
		//         if ((in_stack_00000010 & 1) != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//         }
		//         return;
		//       }
		//       if (*(uint *)(unaff_x24 + 0x18) <= unaff_x21) {
		//         uVar1 = FUN_0051f84c();
		//         FUN_0051e99c(uVar1,0,0);
		//       }
		//     } while (unaff_x21 < *(uint *)(unaff_x23 + 0x18));
		//   } while( true );
		// }
	}

	// RVA: 0x9FDCA0
	public virtual void Invoke(GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowClickEventHandler$$Invoke @ 0x9FDCA0
		// // void RowClickEventHandler__Invoke (RowClickEventHandler_o* __this, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_009fdca0(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   ulong unaff_x21;
		//   ulong unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   undefined4 uStack0000000000000008;
		//   byte bStack000000000000000c;
		//   uint in_stack_00000010;
		//
		//   while( true ) {
		//     func_0x009fddac();
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x22 == unaff_x21) break;
		//     if (*(uint *)(unaff_x24 + 0x18) <= unaff_x21) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     if (*(uint *)(unaff_x23 + 0x18) <= unaff_x21) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   *(byte *)(unaff_x19 + 0x10) = bStack000000000000000c & 1;
		//   if ((in_stack_00000010 & 1) != 0) {
		//     *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//   }
		//   return;
		// }
	}

	// RVA: 0x9FE3D4
	public virtual IAsyncResult BeginInvoke(GridRow row, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowClickEventHandler$$BeginInvoke @ 0x9FE3D4
		// // System_IAsyncResult_o* RowClickEventHandler__BeginInvoke (RowClickEventHandler_o* __this, GridRow_o* row, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// void FUN_009fe3d4(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f818();
		//   FUN_0051e99c(uVar1,0,0);
		//   uVar1 = func_0x005fd748(&stack0x00000008);
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(uVar1);
		// }
	}

	// RVA: 0x9FE3F8
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RowClickEventHandler$$EndInvoke @ 0x9FE3F8
		// // void RowClickEventHandler__EndInvoke (RowClickEventHandler_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// void FUN_009fe3f8(void)
		//
		// {
		//   func_0x005fd748();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}
}
