// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3910 | Namespace: (global) | Type: NotifyEvent
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class NotifyEvent : MulticastDelegate
{
	// Methods

	// RVA: 0x9F5ADC
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NotifyEvent$$.ctor @ 0x9F5ADC
		// // void NotifyEvent___ctor (NotifyEvent_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// void FUN_009f5adc(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9F5668
	public virtual void Invoke() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NotifyEvent$$Invoke @ 0x9F5668
		// // void NotifyEvent__Invoke (NotifyEvent_o* __this, const MethodInfo* method);
		//
		// void FUN_009f5668(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f55b4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F6744
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NotifyEvent$$BeginInvoke @ 0x9F6744
		// // System_IAsyncResult_o* NotifyEvent__BeginInvoke (NotifyEvent_o* __this, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// void FUN_009f6744(long param_1)
		//
		// {
		//   ulong unaff_x22;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f66cc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + (unaff_x22 & 0xffffffff) * 0x10 + 0x128))();
		//   return;
		// }
	}

	// RVA: 0x9F6778
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NotifyEvent$$EndInvoke @ 0x9F6778
		// // void NotifyEvent__EndInvoke (NotifyEvent_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// void FUN_009f6778(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f66cc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
