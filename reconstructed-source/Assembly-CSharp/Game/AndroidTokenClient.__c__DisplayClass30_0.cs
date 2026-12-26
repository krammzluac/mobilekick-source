// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4103 | Namespace: (global) | Type: AndroidTokenClient.<>c__DisplayClass30_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTokenClient.<>c__DisplayClass30_0
{
	// Fields
	public Action<string> callback; // 0x10

	// Methods

	// RVA: 0xA17118
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass30_0$$.ctor @ 0xA17118
		// // public void .ctor() { }
		//
		// void FUN_00a17118(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   code *pcVar8;
		//   long lVar9;
		//   int *piVar10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   code *unaff_x26;
		//   long in_stack_00000010;
		//
		// code_r0x00a17118:
		//   (*unaff_x26)();
		// LAB_00a1714c:
		//   do {
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x21 == unaff_x20) {
		//       return;
		//     }
		//     lVar9 = *(long *)(unaff_x19 + unaff_x21 * 8 + 0x20);
		//     plVar1 = *(long **)(lVar9 + 0x20);
		//     lVar3 = *(long *)(lVar9 + 0x28);
		//     unaff_x26 = *(code **)(lVar9 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) == '\a') goto code_r0x00a17118;
		//     }
		//     else if ((*(short *)(lVar3 + 0x48) != -1) &&
		//             (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//              (*(long *)(in_stack_00000010 + 0x18) != 0)))) {
		//       if (plVar1 != (long *)0x0) {
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar6 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar7 = FUN_004e9ad8();
		//           if ((uVar6 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar7 & 1) == 0) {
		//               (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//               goto LAB_00a1714c;
		//             }
		//             lVar3 = FUN_0053647c(lVar3);
		//             lVar9 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar10 + -2) == lVar3) {
		//                   puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto LAB_00a16ffc;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar10 = piVar10 + 4;
		//               } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// LAB_00a16ffc:
		//             pcVar8 = (code *)*puVar5;
		//           }
		//           else {
		//             if ((uVar7 & 1) == 0) {
		//               uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar9 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00a16fd4;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//               }
		//               lVar9 = FUN_004ebb78(plVar1);
		// LAB_00a16fd4:
		//               uVar4 = *(undefined8 *)(lVar9 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//             pcVar8 = (code *)*puVar5;
		//           }
		//           (*pcVar8)(plVar1);
		//         }
		//         goto LAB_00a1714c;
		//       }
		//       goto code_r0x00a17118;
		//     }
		//     (*unaff_x26)(plVar1);
		//   } while( true );
		// }
	}

	// RVA: 0xA178B4
	internal void <DoGetAnotherServerAuthCode>b__0(AndroidJavaObject tokenResult) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTokenClient.<>c__DisplayClass30_0$$<DoGetAnotherServerAuthCode>b__0 @ 0xA178B4
		// // internal void <DoGetAnotherServerAuthCode>b__0(AndroidJavaObject tokenResult) { }
		//
		// void FUN_00a178b4(undefined8 param_1,long param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//
		//   if (DAT_014f0f80 == (code *)0x0) {
		//     DAT_014f0f80 = (code *)FUN_00525598();
		//     if (DAT_014f0f80 == (code *)0x0) {
		//       uVar2 = FUN_0051fe1c("Unable to find method for p/invoke: \'RegQueryValueEx\'");
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//   }
		//   lVar1 = 0;
		//   if (param_2 != 0) {
		//     lVar1 = param_2 + 0x14;
		//   }
		//   (*DAT_014f0f80)(param_1,lVar1,param_3,param_4,param_5,param_6);
		//   return;
		// }
	}
}
