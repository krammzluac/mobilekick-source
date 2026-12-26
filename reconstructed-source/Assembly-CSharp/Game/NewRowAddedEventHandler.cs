// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3902 | Namespace: (global) | Type: NewRowAddedEventHandler
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public sealed class NewRowAddedEventHandler : MulticastDelegate
{
	// Methods

	// RVA: 0x9F5F78
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NewRowAddedEventHandler$$.ctor @ 0x9F5F78
		// // void NewRowAddedEventHandler___ctor (NewRowAddedEventHandler_o* __this, Il2CppObject* object, intptr_t method, const MethodInfo* method);
		//
		// undefined8 FUN_009f5f78(void)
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
		//   code *unaff_x19;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   undefined8 unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000000;
		//
		//   do {
		//     uVar4 = FUN_00536414(unaff_x25);
		//     if ((uVar4 & 1) == 0) {
		//       if (*(char *)(unaff_x25 + 0x4a) == '\x04') {
		// code_r0x009f6030:
		//         unaff_x26 = (*unaff_x19)();
		//         goto code_r0x009f606c;
		//       }
		// code_r0x009f604c:
		//       unaff_x26 = (*unaff_x19)(unaff_x24);
		//     }
		//     else {
		//       if ((*(short *)(unaff_x25 + 0x48) == -1) ||
		//          (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//           (*(long *)(in_stack_00000000 + 0x18) == 0)))) goto code_r0x009f604c;
		//       if (unaff_x24 == (long *)0x0) goto code_r0x009f6030;
		//       if ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0) {
		//         uVar4 = FUN_00536400(unaff_x25);
		//         FUN_0053647c(unaff_x25);
		//         uVar5 = FUN_004e9ad8();
		//         if ((uVar4 & 1) == 0) {
		//           uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//           if ((uVar5 & 1) != 0) {
		//             lVar6 = FUN_0053647c(unaff_x25);
		//             lVar7 = *unaff_x24;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == lVar6) {
		//                   puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto code_r0x009f5f34;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x009f5f34:
		//             unaff_x26 = (*(code *)*puVar3)(unaff_x24);
		//             goto code_r0x009f606c;
		//           }
		//           pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//         }
		//         else {
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(undefined8 *)
		//                      (*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar6 = *unaff_x24;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == *(long *)(unaff_x25 + 0x18)) {
		//                   lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x25 + 0x48)) * 0x10 +
		//                           0x128;
		//                   goto code_r0x009f5ef0;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x009f5ef0:
		//             uVar2 = *(undefined8 *)(lVar6 + 8);
		//           }
		//           puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x25);
		//           pcVar8 = (code *)*puVar3;
		//         }
		//         unaff_x26 = (*pcVar8)(unaff_x24);
		//       }
		//     }
		// code_r0x009f606c:
		//     unaff_x23 = unaff_x23 + 1;
		//     if (unaff_x23 == unaff_x28) {
		//       return unaff_x26;
		//     }
		//     lVar6 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//     unaff_x24 = *(long **)(lVar6 + 0x20);
		//     unaff_x25 = *(long *)(lVar6 + 0x28);
		//     unaff_x19 = *(code **)(lVar6 + 0x10);
		//     if (*(short *)(unaff_x25 + 0x48) == -1) {
		//       FUN_005011d8(unaff_x25);
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x9F5F88
	public virtual void Invoke(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NewRowAddedEventHandler$$Invoke @ 0x9F5F88
		// // void NewRowAddedEventHandler__Invoke (NewRowAddedEventHandler_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// undefined8 FUN_009f5f88(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   int in_w8;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   code *unaff_x19;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   undefined8 unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000000;
		//
		//   do {
		//     if (in_w8 == -1) goto code_r0x009f604c;
		//     if ((unaff_x24 != (long *)0x0) && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0))
		//     goto code_r0x009f604c;
		//     if (*(long *)(in_stack_00000000 + 0x18) == 0) goto code_r0x009f604c;
		//     if (unaff_x24 == (long *)0x0) goto code_r0x009f6030;
		//     if ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0) {
		//       uVar4 = FUN_00536400(unaff_x25);
		//       FUN_0053647c(unaff_x25);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//         if ((uVar5 & 1) != 0) {
		//           lVar6 = FUN_0053647c(unaff_x25);
		//           lVar7 = *unaff_x24;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar6) {
		//                 puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                 goto code_r0x009f5f34;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x009f5f34:
		//           unaff_x26 = (*(code *)*puVar3)(unaff_x24);
		//           goto code_r0x009f606c;
		//         }
		//         pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x24;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(unaff_x25 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x25 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto code_r0x009f5ef0;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x009f5ef0:
		//           uVar2 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x25);
		//         pcVar8 = (code *)*puVar3;
		//       }
		//       unaff_x26 = (*pcVar8)(unaff_x24);
		//     }
		// code_r0x009f606c:
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x28) {
		//         return unaff_x26;
		//       }
		//       lVar6 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar6 + 0x20);
		//       unaff_x25 = *(long *)(lVar6 + 0x28);
		//       unaff_x19 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x25 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x25);
		//       }
		//       uVar4 = FUN_00536414(unaff_x25);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x25 + 0x4a) == '\x04') {
		// code_r0x009f6030:
		//         unaff_x26 = (*unaff_x19)();
		//       }
		//       else {
		// code_r0x009f604c:
		//         unaff_x26 = (*unaff_x19)(unaff_x24);
		//       }
		//     }
		//     in_w8 = (int)*(short *)(unaff_x25 + 0x48);
		//   } while( true );
		// }
	}

	// RVA: 0x9F6708
	public virtual IAsyncResult BeginInvoke(object sender, GridRow row, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NewRowAddedEventHandler$$BeginInvoke @ 0x9F6708
		// // System_IAsyncResult_o* NewRowAddedEventHandler__BeginInvoke (NewRowAddedEventHandler_o* __this, Il2CppObject* sender, GridRow_o* row, System_AsyncCallback_o* callback, Il2CppObject* object, const MethodInfo* method);
		//
		// void FUN_009f6708(long param_1)
		//
		// {
		//   long *plVar1;
		//   int *piVar2;
		//   undefined8 *puVar3;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *in_x12;
		//   int unaff_w22;
		//
		//   do {
		//     in_x11 = in_x11 + 1;
		//     piVar2 = in_x12 + 4;
		//     if (in_x10 <= in_x11) {
		//       puVar3 = (undefined8 *)FUN_004ebb78();
		//       goto code_r0x009f679c;
		//     }
		//     plVar1 = (long *)(in_x12 + 2);
		//     in_x12 = piVar2;
		//   } while (*plVar1 != param_1);
		//   puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar2 + unaff_w22) * 0x10 + 0x128);
		// code_r0x009f679c:
		//                     /* WARNING: Could not recover jumptable at 0x009f66cc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar3)();
		//   return;
		// }
	}

	// RVA: 0x9F6738
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NewRowAddedEventHandler$$EndInvoke @ 0x9F6738
		// // void NewRowAddedEventHandler__EndInvoke (NewRowAddedEventHandler_o* __this, System_IAsyncResult_o* result, const MethodInfo* method);
		//
		// void FUN_009f6738(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104(*(undefined8 *)(param_1 + 0x130));
		//                     /* WARNING: Could not recover jumptable at 0x009f66cc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}
}
