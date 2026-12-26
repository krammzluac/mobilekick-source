// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3912 | Namespace: (global) | Type: JQ.<>c__DisplayClass25_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class JQ.<>c__DisplayClass25_0
{
	// Fields
	public BitControl control; // 0x10

	// Methods

	// RVA: 0x6F28CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JQ.<>c__DisplayClass25_0$$.ctor @ 0x6F28CC
		// // public void .ctor() { }
		//
		// void thunk_FUN_006f28e0(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,
		//                        undefined4 param_4,undefined8 *param_5)
		//
		// {
		//   undefined4 uVar1;
		//   long *plVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   int *piVar7;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   float fVar8;
		//   float fVar9;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   plVar2 = (long *)(*(code *)*param_5)();
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar2;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto LAB_006f2950;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,3);
		// LAB_006f2950:
		//   (*(code *)*puVar3)(plVar2,puVar3[1]);
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x20;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto LAB_006f29c4;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_006f29c4:
		//   uVar5 = (*(code *)*puVar3)();
		//   if ((uVar5 & 1) != 0) {
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto LAB_006f2a3c;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2a3c:
		//     plVar2 = (long *)(*(code *)*puVar3)();
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//           goto LAB_006f2aac;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,4);
		// LAB_006f2aac:
		//     plVar2 = (long *)(*(code *)*puVar3)(plVar2,puVar3[1]);
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uStack0000000000000010 = (**(code **)(*plVar2 + 0x3f8))(plVar2,*(undefined8 *)(*plVar2 + 0x400))
		//     ;
		//     uStack0000000000000014 = param_2;
		//     uStack0000000000000018 = param_3;
		//     uStack000000000000001c = param_4;
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto LAB_006f2b44;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2b44:
		//     plVar2 = (long *)(*(code *)*puVar3)();
		//     if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//           goto LAB_006f2bb4;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,3);
		// LAB_006f2bb4:
		//     (*(code *)*puVar3)(plVar2,puVar3[1]);
		//     fVar8 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     fVar9 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     in_stack_00000008 = 0;
		//     FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     uVar5 = in_stack_00000008 & 0xffffffff;
		//     uVar1 = in_stack_00000008._4_4_;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar6 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//           goto LAB_006f2c64;
		//         }
		//         uVar6 = uVar6 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2c64:
		//     (*(code *)*puVar3)(uVar5,uVar1);
		//   }
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto LAB_006f2ce0;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2ce0:
		//   plVar2 = (long *)(*(code *)*puVar3)();
		//   if (plVar2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar2;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//         goto LAB_006f2d50;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,6);
		// LAB_006f2d50:
		//   (*(code *)*puVar3)(plVar2);
		//   return;
		// }
	}

	// RVA: 0x6F29F4
	internal void <Popup>b__0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JQ.<>c__DisplayClass25_0$$<Popup>b__0 @ 0x6F29F4
		// // internal void <Popup>b__0(BitControl <p0>) { }
		//
		// void FUN_006f29f4(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6,long param_7)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 *puVar2;
		//   long *plVar3;
		//   long lVar4;
		//   ulong in_x9;
		//   ulong uVar5;
		//   ulong uVar6;
		//   int *piVar7;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   float fVar8;
		//   float fVar9;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar5 = 0;
		//   piVar7 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//   do {
		//     if (*(long *)(piVar7 + -2) == param_7) {
		//       puVar2 = (undefined8 *)(param_1 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//       goto LAB_006f2a3c;
		//     }
		//     uVar5 = uVar5 + 1;
		//     piVar7 = piVar7 + 4;
		//   } while (uVar5 < in_x9);
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2a3c:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//         goto LAB_006f2aac;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,4);
		// LAB_006f2aac:
		//   plVar3 = (long *)(*(code *)*puVar2)(plVar3,puVar2[1]);
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   in_stack_00000010 = (**(code **)(*plVar3 + 0x3f8))(plVar3,*(undefined8 *)(*plVar3 + 0x400));
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto LAB_006f2b44;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2b44:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto LAB_006f2bb4;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,3);
		// LAB_006f2bb4:
		//   (*(code *)*puVar2)(plVar3,puVar2[1]);
		//   fVar8 = (float)FUN_00ba3280(&stack0x00000010,0);
		//   fVar9 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   in_stack_00000008 = 0;
		//   FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x20;
		//   uVar5 = in_stack_00000008 & 0xffffffff;
		//   uVar1 = in_stack_00000008._4_4_;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar6 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//         goto LAB_006f2c64;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2c64:
		//   (*(code *)*puVar2)(uVar5,uVar1);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto LAB_006f2ce0;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2ce0:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//         goto LAB_006f2d50;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,6);
		// LAB_006f2d50:
		//   (*(code *)*puVar2)(plVar3);
		//   return;
		// }
	}

	// RVA: 0x6F2AC4
	internal void <Popup>b__1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JQ.<>c__DisplayClass25_0$$<Popup>b__1 @ 0x6F2AC4
		// // internal void <Popup>b__1(BitControl <p0>) { }
		//
		// void FUN_006f2ac4(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 *puVar2;
		//   long *plVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   int *piVar7;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   float fVar8;
		//   float fVar9;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000014 = param_2;
		//   in_stack_00000010 = (**(code **)(*unaff_x21 + 0x3f8))();
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto LAB_006f2b44;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2b44:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto LAB_006f2bb4;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,3);
		// LAB_006f2bb4:
		//   (*(code *)*puVar2)(plVar3,puVar2[1]);
		//   fVar8 = (float)FUN_00ba3280(&stack0x00000010,0);
		//   fVar9 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   in_stack_00000008 = 0;
		//   FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x20;
		//   uVar5 = in_stack_00000008 & 0xffffffff;
		//   uVar1 = in_stack_00000008._4_4_;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar6 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//         goto LAB_006f2c64;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2c64:
		//   (*(code *)*puVar2)(uVar5,uVar1);
		//   if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto LAB_006f2ce0;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_006f2ce0:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//         goto LAB_006f2d50;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,6);
		// LAB_006f2d50:
		//   (*(code *)*puVar2)(plVar3);
		//   return;
		// }
	}
}
