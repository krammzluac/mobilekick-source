// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3909 | Namespace: (global) | Type: JQEvent
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class JQEvent : MulticastDelegate
{
	// Methods

	// RVA: 0x6EDD20
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQEvent$$.ctor @ 0x6EDD20
		// // void JQEvent___ctor (JQEvent_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// void FUN_006edd20(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   long unaff_x21;
		//   long lVar2;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_0051e99c(param_1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     lVar2 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar2 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//         lVar2 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//     param_1 = FUN_0051f818(in_stack_00000008);
		//   } while( true );
		// }
	}

	// RVA: 0x6F0E6C
	public virtual void Invoke(BitControl sender) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQEvent$$Invoke @ 0x6F0E6C
		// // void JQEvent__Invoke (JQEvent_o* __this, BitControl_o* sender, const MethodInfo* method);
		//
		// undefined8 FUN_006f0e6c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   long unaff_x29;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//
		//   lVar1 = func_0x00a97308(0);
		//   lVar3 = *(long *)(unaff_x19 + 0x38);
		//   uVar4 = *(undefined4 *)(unaff_x19 + 0x40);
		//   uVar5 = *(undefined4 *)(unaff_x19 + 0x44);
		//   uVar6 = *(undefined4 *)(unaff_x19 + 0x48);
		//   uVar7 = *(undefined4 *)(unaff_x19 + 0x4c);
		//   uVar8 = *(undefined4 *)(unaff_x19 + 0x50);
		//   uVar9 = *(undefined4 *)(unaff_x19 + 0x54);
		//   uVar10 = *(undefined4 *)(unaff_x19 + 0x58);
		//   uVar11 = *(undefined4 *)(unaff_x19 + 0x5c);
		//   if (lVar3 == 0) {
		//     *(undefined4 *)(unaff_x29 + -0x14) = uVar4;
		//     FUN_0051ea2c(0);
		//     uVar4 = *(undefined4 *)(unaff_x29 + -0x14);
		//   }
		//   uVar2 = FUN_006e89a4(uVar4,uVar5,uVar6,uVar7,uVar8,uVar9,uVar10,uVar11,lVar3,0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = func_0x00a97534(lVar1,uVar2,0);
		//   *(undefined8 *)(unaff_x19 + 0x18) = uVar2;
		//   *(undefined4 *)(unaff_x19 + 0x10) = 3;
		//   return 1;
		// }
	}

	// RVA: 0x6F2F74
	public virtual IAsyncResult BeginInvoke(BitControl sender, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQEvent$$BeginInvoke @ 0x6F2F74
		// // System_IAsyncResult_o* JQEvent__BeginInvoke (JQEvent_o* __this, BitControl_o* sender, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// void FUN_006f2f74(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f2f74);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x6F2F98
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQEvent$$EndInvoke @ 0x6F2F98
		// // void JQEvent__EndInvoke (JQEvent_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// void FUN_006f2f98(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x6f2f98);
		//   (*pcVar1)();
		// }
	}
}
