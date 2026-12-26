// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4077 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c__DisplayClass32_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.<>c__DisplayClass32_0
{
	// Fields
	public string invitationId; // 0x10
	public Action<Invitation> callback; // 0x18
	public Action<bool> fail; // 0x20

	// Methods

	// RVA: 0xA0DDE0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass32_0$$.ctor @ 0xA0DDE0
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a0dde0(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//
		//   *(undefined8 *)(unaff_x20 + 0x40) = unaff_x19;
		//   FUN_00bdc938();
		//   uVar1 = FUN_00a0ddf4();
		//   lVar3 = *(long *)PTR_DAT_01420190;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar1 = FUN_00a64ce0(uVar1,0);
		//   uVar1 = FUN_00bdc26c(*(undefined8 *)PTR_DAT_0145a988,uVar1,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01426d00);
		//   FUN_00a0d7d8(uVar2,uVar1);
		//   return uVar2;
		// }
	}

	// RVA: 0xA0DDE8
	internal void <FindInvitation>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass32_0$$<FindInvitation>b__0 @ 0xA0DDE8
		// // internal void <FindInvitation>b__0(AndroidJavaObject annotatedData) { }
		//
		// undefined8 FUN_00a0dde8(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//
		//   *(undefined8 *)(unaff_x20 + 0x40) = unaff_x19;
		//   FUN_00bdc938();
		//   uVar1 = FUN_00a0ddf4();
		//   lVar3 = *(long *)PTR_DAT_01420190;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar1 = FUN_00a64ce0(uVar1,0);
		//   uVar1 = FUN_00bdc26c(*(undefined8 *)PTR_DAT_0145a988,uVar1,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01426d00);
		//   FUN_00a0d7d8(uVar2,uVar1);
		//   return uVar2;
		// }
	}

	// RVA: 0xA0E270
	internal void <FindInvitation>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass32_0$$<FindInvitation>b__1 @ 0xA0E270
		// // internal void <FindInvitation>b__1(AndroidJavaObject exception) { }
		//
		// undefined8 FUN_00a0e270(void)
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
		//   long *unaff_x21;
		//   code *unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   undefined8 unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		//   do {
		//     FUN_005011d8(unaff_x23);
		//     do {
		//       uVar4 = FUN_00536414(unaff_x23);
		//       if ((uVar4 & 1) == 0) {
		//         if (*(char *)(unaff_x23 + 0x4a) != '\x03') {
		// LAB_00a0e33c:
		//           unaff_x25 = (*unaff_x22)(unaff_x24);
		//           goto LAB_00a0e410;
		//         }
		// LAB_00a0e3f8:
		//         unaff_x25 = (*unaff_x22)();
		//       }
		//       else if (*(char *)(unaff_x23 + 0x4a) == '\x03') {
		//         if (((*(short *)(unaff_x23 + 0x48) == -1) ||
		//             ((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)))) ||
		//            (*(long *)(in_stack_00000008 + 0x18) == 0)) goto LAB_00a0e33c;
		//         if (unaff_x24 == (long *)0x0) goto LAB_00a0e3f8;
		//         if ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(unaff_x23);
		//               lVar7 = *unaff_x24;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto LAB_00a0e238;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// LAB_00a0e238:
		//               unaff_x25 = (*(code *)*puVar3)(unaff_x24);
		//               goto LAB_00a0e410;
		//             }
		//             pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x24 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x24;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00a0e1f8;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78(unaff_x24);
		// LAB_00a0e1f8:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           unaff_x25 = (*pcVar8)(unaff_x24);
		//         }
		//       }
		//       else {
		//         if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//            (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//             (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto LAB_00a0e3f8;
		//         if ((unaff_x24 == (long *)0x0) || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) {
		//           uVar4 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(unaff_x23);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto LAB_00a0e1d0;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0e1d0:
		//               unaff_x25 = (*(code *)*puVar3)();
		//               goto LAB_00a0e410;
		//             }
		//             pcVar8 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00a0e194;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78();
		// LAB_00a0e194:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           unaff_x25 = (*pcVar8)();
		//         }
		//       }
		// LAB_00a0e410:
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return unaff_x25;
		//       }
		//       lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar6 + 0x20);
		//       unaff_x23 = *(long *)(lVar6 + 0x28);
		//       unaff_x22 = *(code **)(lVar6 + 0x10);
		//     } while (*(short *)(unaff_x23 + 0x48) != -1);
		//   } while( true );
		// }
	}
}
