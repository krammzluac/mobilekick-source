// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4242 | Namespace: (global) | Type: ExplosionFireAndDebris.<Start>d__4
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class ExplosionFireAndDebris.<Start>d__4 : IEnumerator<object>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ExplosionFireAndDebris <>4__this; // 0x20
	private float <multiplier>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0xDDE76C
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris.<Start>d__4$$.ctor @ 0xDDE76C
		// // public void .ctor(int <>1__state) { }
		//
		// undefined8 FUN_00dde76c(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x21;
		//   undefined8 uVar9;
		//   long unaff_x25;
		//   long lVar10;
		//   long lVar11;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (unaff_x25 != 0) {
		//     lVar10 = *(long *)(unaff_x25 + 0x18);
		//     if (lVar10 == 0) {
		//       return 0;
		//     }
		//     uVar9 = 0;
		//     lVar11 = 0;
		//     do {
		//       lVar7 = *(long *)(unaff_x25 + lVar11 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar7 + 0x20);
		//       lVar3 = *(long *)(lVar7 + 0x28);
		//       UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar3 + 0x48) == -1) {
		//         FUN_005011d8(lVar3);
		//       }
		//       uVar5 = FUN_00536414(lVar3);
		//       if ((uVar5 & 1) == 0) {
		//         if (*(char *)(lVar3 + 0x4a) == '\x01') {
		// LAB_00ddea1c:
		//           uVar9 = (*UNRECOVERED_JUMPTABLE_00)(param_2,param_3,lVar3);
		//           goto LAB_00ddea48;
		//         }
		// LAB_00ddea30:
		//         uVar9 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,lVar3);
		//       }
		//       else {
		//         if ((*(short *)(lVar3 + 0x48) == -1) ||
		//            (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x21 + 0x18) == 0)))) goto LAB_00ddea30;
		//         if (plVar1 == (long *)0x0) goto LAB_00ddea1c;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar5 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar6 = FUN_004e9ad8();
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar6 & 1) != 0) {
		//               lVar3 = FUN_0053647c(lVar3);
		//               lVar7 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == lVar3) {
		//                     puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto LAB_00dde92c;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar4 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00dde92c:
		//               uVar9 = (*(code *)*puVar4)(plVar1,param_2,param_3,puVar4[1]);
		//               goto LAB_00ddea48;
		//             }
		//             lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar3 + 0x128);
		//             puVar4 = *(undefined8 **)(lVar3 + 0x130);
		//           }
		//           else {
		//             if ((uVar6 & 1) == 0) {
		//               uVar9 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar7 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar5 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00dde8f0;
		//                   }
		//                   uVar5 = uVar5 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               lVar7 = FUN_004ebb78(plVar1);
		// LAB_00dde8f0:
		//               uVar9 = *(undefined8 *)(lVar7 + 8);
		//             }
		//             puVar4 = (undefined8 *)FUN_00501104(uVar9,lVar3);
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar4;
		//           }
		//           uVar9 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,puVar4);
		//         }
		//       }
		// LAB_00ddea48:
		//       lVar11 = lVar11 + 1;
		//       if (lVar11 == lVar10) {
		//         return uVar9;
		//       }
		//     } while( true );
		//   }
		//   plVar1 = *(long **)(unaff_x21 + 0x20);
		//   puVar4 = *(undefined8 **)(unaff_x21 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(unaff_x21 + 0x10);
		//   if (*(short *)(puVar4 + 9) == -1) {
		//     FUN_005011d8(puVar4);
		//   }
		//   uVar5 = FUN_00536414(puVar4);
		//   if ((uVar5 & 1) == 0) {
		//     if (*(char *)((long)puVar4 + 0x4a) == '\x01') {
		// LAB_00ddea8c:
		//                     /* WARNING: Could not recover jumptable at 0x00ddeab8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar9 = (*UNRECOVERED_JUMPTABLE_00)(param_2,param_3,puVar4);
		//       return uVar9;
		//     }
		//   }
		//   else if (((*(short *)(puVar4 + 9) != -1) &&
		//            ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(unaff_x21 + 0x18) != 0)) {
		//     if (plVar1 == (long *)0x0) goto LAB_00ddea8c;
		//     if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//       return 0;
		//     }
		//     uVar5 = FUN_00536400(puVar4);
		//     FUN_0053647c(puVar4);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) == 0) {
		//       uVar2 = *(ushort *)(puVar4 + 9);
		//       if ((uVar6 & 1) == 0) {
		//         lVar10 = *plVar1 + (ulong)uVar2 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//         puVar4 = *(undefined8 **)(lVar10 + 0x130);
		//       }
		//       else {
		//         lVar10 = FUN_0053647c(puVar4);
		//         lVar11 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar8 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar10) {
		//               puVar4 = (undefined8 *)(lVar11 + (ulong)(*piVar8 + (uint)uVar2) * 0x10 + 0x128);
		//               goto LAB_00ddebb8;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar5 < *(ushort *)(lVar11 + 0x11e));
		//         }
		//         puVar4 = (undefined8 *)FUN_004ebb78(plVar1,lVar10,(ulong)uVar2);
		// LAB_00ddebb8:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar4;
		//         puVar4 = (undefined8 *)puVar4[1];
		//       }
		//     }
		//     else {
		//       if ((uVar6 & 1) == 0) {
		//         uVar9 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar4 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar10 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == puVar4[3]) {
		//               lVar10 = lVar10 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar4 + 9)) * 0x10 + 0x128;
		//               goto LAB_00ddeb80;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar5 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         lVar10 = FUN_004ebb78(plVar1);
		// LAB_00ddeb80:
		//         uVar9 = *(undefined8 *)(lVar10 + 8);
		//       }
		//       puVar4 = (undefined8 *)FUN_00501104(uVar9,puVar4);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar4;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddeaec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar9 = (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,puVar4);
		//   return uVar9;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDE92C
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris.<Start>d__4$$System.IDisposable.Dispose @ 0xDDE92C
		// // private void System.IDisposable.Dispose() { }
		//
		// undefined8 FUN_00dde92c(undefined8 *param_1)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   code *pcVar9;
		//
		// code_r0x00dde92c:
		//   uVar4 = (*(code *)*param_1)(unaff_x22);
		// LAB_00ddea48:
		//   do {
		//     while( true ) {
		//       unaff_x27 = unaff_x27 + 1;
		//       if (unaff_x27 == unaff_x26) {
		//         return uVar4;
		//       }
		//       lVar7 = *(long *)(unaff_x25 + unaff_x27 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) != '\x01') goto LAB_00ddea30;
		// LAB_00ddea1c:
		//       uVar4 = (*pcVar9)();
		//     }
		//     if ((*(short *)(lVar2 + 0x48) != -1) &&
		//        (((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x21 + 0x18) != 0)))) {
		//       if (unaff_x22 == (long *)0x0) goto LAB_00ddea1c;
		//       if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto LAB_00ddea48;
		//       uVar5 = FUN_00536400(lVar2);
		//       FUN_0053647c(lVar2);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar1 = *(ushort *)(lVar2 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         pcVar9 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x22;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00dde8f0;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x22);
		// LAB_00dde8f0:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar4 = (*pcVar9)(unaff_x22);
		//       goto LAB_00ddea48;
		//     }
		// LAB_00ddea30:
		//     uVar4 = (*pcVar9)(unaff_x22);
		//   } while( true );
		//   lVar2 = FUN_0053647c(lVar2);
		//   lVar7 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == lVar2) {
		//         param_1 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//         goto code_r0x00dde92c;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//   }
		//   param_1 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar2,(ulong)uVar1);
		//   goto code_r0x00dde92c;
		// }
	}

	// RVA: 0xDDE930
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris.<Start>d__4$$MoveNext @ 0xDDE930
		// // private bool MoveNext() { }
		//
		// undefined8 FUN_00dde930(code *param_1)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   code *pcVar9;
		//
		// code_r0x00dde930:
		//   uVar4 = (*param_1)(unaff_x22);
		// LAB_00ddea48:
		//   do {
		//     while( true ) {
		//       unaff_x27 = unaff_x27 + 1;
		//       if (unaff_x27 == unaff_x26) {
		//         return uVar4;
		//       }
		//       lVar7 = *(long *)(unaff_x25 + unaff_x27 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) != '\x01') goto LAB_00ddea30;
		// LAB_00ddea1c:
		//       uVar4 = (*pcVar9)();
		//     }
		//     if ((*(short *)(lVar2 + 0x48) != -1) &&
		//        (((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x21 + 0x18) != 0)))) {
		//       if (unaff_x22 == (long *)0x0) goto LAB_00ddea1c;
		//       if ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0) goto LAB_00ddea48;
		//       uVar5 = FUN_00536400(lVar2);
		//       FUN_0053647c(lVar2);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar1 = *(ushort *)(lVar2 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         pcVar9 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x22;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00dde8f0;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x22);
		// LAB_00dde8f0:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar4 = (*pcVar9)(unaff_x22);
		//       goto LAB_00ddea48;
		//     }
		// LAB_00ddea30:
		//     uVar4 = (*pcVar9)(unaff_x22);
		//   } while( true );
		//   lVar2 = FUN_0053647c(lVar2);
		//   lVar7 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == lVar2) {
		//         puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//         goto FUN_00dde92c;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar2,(ulong)uVar1);
		// FUN_00dde92c:
		//   param_1 = (code *)*puVar3;
		//   goto code_r0x00dde930;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDEFD0
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris.<Start>d__4$$System.Collections.Generic.IEnumerator<System.Object>.get_Current @ 0xDDEFD0
		// // private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
		//
		// void FUN_00ddefd0(void)
		//
		// {
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDEFD8
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris.<Start>d__4$$System.Collections.IEnumerator.Reset @ 0xDDEFD8
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// void FUN_00ddefd8(void)
		//
		// {
		//   return;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0xDDF040
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] ExplosionFireAndDebris.<Start>d__4$$System.Collections.IEnumerator.get_Current @ 0xDDF040
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// void FUN_00ddf040(void)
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
}
