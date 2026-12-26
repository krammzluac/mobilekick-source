// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4244 | Namespace: (global) | Type: ExplosionPhysicsForce.<Start>d__1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class ExplosionPhysicsForce.<Start>d__1 : IEnumerator<object>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ExplosionPhysicsForce <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0xDDF0BC
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionPhysicsForce.<Start>d__1$$.ctor @ 0xDDF0BC
		// // public void .ctor(int <>1__state) { }
		//
		// void thunk_FUN_00ddf0e4(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104();
		//                     /* WARNING: Could not recover jumptable at 0x00ddf04c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDF0F8
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionPhysicsForce.<Start>d__1$$System.IDisposable.Dispose @ 0xDDF0F8
		// // private void System.IDisposable.Dispose() { }
		//
		// void FUN_00ddf0f8(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00ddf04c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDDF0FC
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionPhysicsForce.<Start>d__1$$MoveNext @ 0xDDF0FC
		// // private bool MoveNext() { }
		//
		// void FUN_00ddf0fc(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x00ddf04c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDF4BC
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionPhysicsForce.<Start>d__1$$System.Collections.Generic.IEnumerator<System.Object>.get_Current @ 0xDDF4BC
		// // private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
		//
		// undefined8 FUN_00ddf4bc(long *param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   long unaff_x19;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x00ddf4bc:
		//   lVar6 = FUN_004ebb78(param_1);
		//   param_1 = unaff_x21;
		// LAB_00ddf3ac:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
		// LAB_00ddf3b0:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//   pcVar8 = (code *)*puVar3;
		//   do {
		//     uVar2 = (*pcVar8)(param_1);
		// LAB_00ddf4f4:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       param_1 = *(long **)(lVar6 + 0x20);
		//       unaff_x22 = *(long *)(lVar6 + 0x28);
		//       pcVar8 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar4 = FUN_00536414(unaff_x22);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddf4e0;
		// LAB_00ddf4d0:
		//       uVar2 = (*pcVar8)();
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//        (((param_1 != (long *)0x0 && ((*(byte *)(*param_1 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x19 + 0x18) == 0)))) {
		// LAB_00ddf4e0:
		//       uVar2 = (*pcVar8)(param_1);
		//       goto LAB_00ddf4f4;
		//     }
		//     if (param_1 == (long *)0x0) goto LAB_00ddf4d0;
		//     if ((*(byte *)(*param_1 + 0x109) & 1) != 0) goto LAB_00ddf4f4;
		//     uVar4 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) != 0) {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*param_1 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//         goto LAB_00ddf3b0;
		//       }
		//       lVar6 = *param_1;
		//       unaff_x21 = param_1;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) == 0) goto code_r0x00ddf4bc;
		//       uVar4 = 0;
		//       piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//     if ((uVar5 & 1) != 0) {
		//       lVar6 = FUN_0053647c(unaff_x22);
		//       lVar7 = *param_1;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar6) {
		//             puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddf3e4;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(param_1,lVar6,(ulong)uVar1);
		// LAB_00ddf3e4:
		//       uVar2 = (*(code *)*puVar3)(param_1);
		//       goto LAB_00ddf4f4;
		//     }
		//     pcVar8 = *(code **)(*param_1 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		// LAB_00ddf49c:
		//   if (*(long *)(piVar9 + -2) == *(long *)(unaff_x22 + 0x18)) goto LAB_00ddf39c;
		//   uVar4 = uVar4 + 1;
		//   piVar9 = piVar9 + 4;
		//   if (*(ushort *)(lVar6 + 0x11e) <= uVar4) goto code_r0x00ddf4bc;
		//   goto LAB_00ddf49c;
		// LAB_00ddf39c:
		//   lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//   goto LAB_00ddf3ac;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDF4C4
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionPhysicsForce.<Start>d__1$$System.Collections.IEnumerator.Reset @ 0xDDF4C4
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// undefined8 FUN_00ddf4c4(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   long unaff_x19;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *unaff_x27;
		//
		// code_r0x00ddf4c4:
		//   if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto LAB_00ddf4e0;
		//   do {
		//     uVar5 = (*unaff_x27)();
		// LAB_00ddf4f4:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar5;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       unaff_x22 = *(long *)(lVar6 + 0x28);
		//       unaff_x27 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar3 = FUN_00536414(unaff_x22);
		//       if ((uVar3 & 1) == 0) goto code_r0x00ddf4c4;
		//       if ((*(short *)(unaff_x22 + 0x48) != -1) &&
		//          (((unaff_x21 == (long *)0x0 || ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0)) &&
		//           (*(long *)(unaff_x19 + 0x18) != 0)))) break;
		// LAB_00ddf4e0:
		//       uVar5 = (*unaff_x27)(unaff_x21);
		//     }
		//   } while (unaff_x21 == (long *)0x0);
		//   if ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0) {
		//     uVar3 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar4 = FUN_004e9ad8();
		//     if ((uVar3 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//       if ((uVar4 & 1) != 0) {
		//         lVar6 = FUN_0053647c(unaff_x22);
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar3 = 0;
		//           piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar6) {
		//               puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00ddf3e4;
		//             }
		//             uVar3 = uVar3 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar3 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// LAB_00ddf3e4:
		//         uVar5 = (*(code *)*puVar2)(unaff_x21);
		//         goto LAB_00ddf4f4;
		//       }
		//       pcVar8 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       if ((uVar4 & 1) == 0) {
		//         uVar5 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar3 = 0;
		//           piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00ddf3ac;
		//             }
		//             uVar3 = uVar3 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar3 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddf3ac:
		//         uVar5 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar2 = (undefined8 *)FUN_00501104(uVar5,unaff_x22);
		//       pcVar8 = (code *)*puVar2;
		//     }
		//     uVar5 = (*pcVar8)(unaff_x21);
		//   }
		//   goto LAB_00ddf4f4;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDF52C
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionPhysicsForce.<Start>d__1$$System.Collections.IEnumerator.get_Current @ 0xDDF52C
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// void FUN_00ddf52c(void)
		//
		// {
		//   int in_w8;
		//   undefined1 unaff_w22;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (in_w8 == 1) {
		//                     /* WARNING: Could not recover jumptable at 0x00ddf558. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*UNRECOVERED_JUMPTABLE_00)(unaff_w22);
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddf584. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)();
		//   return;
		// }
	}
}
