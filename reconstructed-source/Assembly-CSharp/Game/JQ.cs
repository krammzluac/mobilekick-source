// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3911 | Namespace: (global) | Type: JQ
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class JQ : MonoBehaviour
{
	// Fields
	private static List<JQObject> _objects; // 0x0
	private static List<JQObject> _removeList; // 0x8

	// Methods

	// RVA: 0x6F0A74
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Awake @ 0x6F0A74
		// // void JQ__Awake (JQ_o* __this, const MethodInfo* method);
		//
		// void FUN_006f0a74(void)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   uint unaff_w23;
		//   long *unaff_x24;
		//   undefined8 unaff_d8;
		//   undefined4 uVar3;
		//
		//   while( true ) {
		//     uVar2 = func_0x00b9efa4(unaff_x21);
		//     if ((uVar2 & 1) != 0) {
		//       if (unaff_x21 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = *(undefined4 *)(unaff_x21 + 0x304);
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       unaff_d8 = func_0x00b98834(uVar3,unaff_d8,0);
		//     }
		//     unaff_w23 = unaff_w23 + 1;
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(unaff_x20 + 0x18) <= (int)unaff_w23) break;
		//     if (*(uint *)(unaff_x20 + 0x18) <= unaff_w23) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     unaff_x21 = *(long *)(unaff_x20 + (long)(int)unaff_w23 * 8 + 0x20);
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   }
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x304);
		//   if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b98834((float)unaff_d8 + -1.0,uVar3,0);
		//   *(undefined4 *)(unaff_x19 + 0x304) = uVar3;
		//   return;
		// }
	}

	// RVA: 0x6F0B10
	private void OnGUI() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$OnGUI @ 0x6F0B10
		// // void JQ__OnGUI (JQ_o* __this, const MethodInfo* method);
		//
		// void FUN_006f0b10(undefined4 param_1)
		//
		// {
		//   long unaff_x19;
		//
		//   *(undefined4 *)(unaff_x19 + 0x304) = param_1;
		//   return;
		// }
	}

	// RVA: 0x6F15A0
	private static void CancelAction(BitControl control, string operation) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$CancelAction @ 0x6F15A0
		// // void JQ__CancelAction (BitControl_o* control, System_String_o* operation, const MethodInfo* method);
		//
		// void FUN_006f15a0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EDE30
	public static void Fade(BitControl control, float startOpacity, float endOpacity, float speed, JQEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Fade @ 0x6EDE30
		// // void JQ__Fade (BitControl_o* control, float startOpacity, float endOpacity, float speed, JQEvent_o* callBack, const MethodInfo* method);
		//
		// void FUN_006ede30(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long *plVar1;
		//   long unaff_x21;
		//   long lVar2;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_0051e99c(param_1,param_2,0);
		//     func_0x005fd748(&stack0x00000008);
		//     lVar2 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar2 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783780(unaff_x21);
		//         lVar2 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//     param_1 = FUN_0051f818(in_stack_00000008);
		//     param_2 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0x6F18DC
	public static void Fade(BitControl control, float endOpacity, float speed, JQEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Fade @ 0x6F18DC
		// // void JQ__Fade (BitControl_o* control, float endOpacity, float speed, JQEvent_o* callBack, const MethodInfo* method);
		//
		// undefined8 FUN_006f18dc(undefined8 *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   uVar1 = FUN_0052c8f8(*param_1);
		//   FUN_0074f328(uVar1,0);
		//   *(undefined8 *)(unaff_x19 + 0x18) = uVar1;
		//   *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//   return 1;
		// }
	}

	// RVA: 0x6EDE78
	public static void Move(BitControl control, Vector2 startPos, Vector2 endPos, float speed, JQEvent callBack, bool slowing = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Move @ 0x6EDE78
		// // void JQ__Move (BitControl_o* control, UnityEngine_Vector2_o startPos, UnityEngine_Vector2_o endPos, float speed, JQEvent_o* callBack, bool slowing, const MethodInfo* method);
		//
		// void FUN_006ede78(undefined8 param_1)
		//
		// {
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x6F1B3C
	public static void Move(BitControl control, Vector2 endPos, float speed, JQEvent callBack, bool slowing = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Move @ 0x6F1B3C
		// // void JQ__Move (BitControl_o* control, UnityEngine_Vector2_o endPos, float speed, JQEvent_o* callBack, bool slowing, const MethodInfo* method);
		//
		// uint FUN_006f1b3c(int *param_1,undefined8 *param_2)
		//
		// {
		//   uint uVar1;
		//   undefined8 uStack_30;
		//   undefined8 uStack_28;
		//   undefined4 uStack_20;
		//
		//   uStack_28 = param_2[1];
		//   uStack_30 = *param_2;
		//   uStack_20 = *(undefined4 *)(param_2 + 2);
		//   if ((int)uStack_30 == *param_1) {
		//     uVar1 = func_0x009a9b4c((ulong)&uStack_30 | 4,*(undefined8 *)(param_1 + 1),
		//                             *(undefined8 *)(param_1 + 3),0);
		//   }
		//   else {
		//     uVar1 = 0;
		//   }
		//   return uVar1 & 1;
		// }
	}

	// RVA: 0x6F1D64
	public static void Scale(BitControl control, float startScale, float endScale, float speed, JQEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Scale @ 0x6F1D64
		// // void JQ__Scale (BitControl_o* control, float startScale, float endScale, float speed, JQEvent_o* callBack, const MethodInfo* method);
		//
		// void FUN_006f1d64(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar2;
		//   undefined8 *unaff_x22;
		//
		//   func_0x00a92cc4(param_2,param_3,*param_1);
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dba90();
		//   lVar2 = *(long *)(unaff_x19 + 0x18);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_006e5658(lVar2);
		//   uVar1 = FUN_0052c8f8(*unaff_x22);
		//   func_0x00a92cc4();
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dba90(lVar2,uVar1);
		//   lVar2 = *(long *)(unaff_x19 + 0x18);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_006e5658(lVar2);
		//   uVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143aae0);
		//   func_0x00a91c84();
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ecbbc(lVar2,uVar1);
		//   *(int *)(*(long *)(*(long *)PTR_DAT_014618b0 + 0xb8) + 4) =
		//        *(int *)(*(long *)(*(long *)PTR_DAT_014618b0 + 0xb8) + 4) + 1;
		//   return;
		// }
	}

	// RVA: 0x6F1F88
	public static void Scale(BitControl control, float endScale, float speed, JQEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Scale @ 0x6F1F88
		// // void JQ__Scale (BitControl_o* control, float endScale, float speed, JQEvent_o* callBack, const MethodInfo* method);
		//
		// void FUN_006f1f88(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong in_x10;
		//   long in_x11;
		//   int *piVar2;
		//
		//   piVar2 = (int *)(in_x11 + 8);
		//   do {
		//     if (*(long *)(piVar2 + -2) == param_3) {
		//       puVar1 = (undefined8 *)(param_1 + (ulong)(*piVar2 + 6) * 0x10 + 0x128);
		//       goto code_r0x006f1fc8;
		//     }
		//     in_x10 = in_x10 + 1;
		//     piVar2 = piVar2 + 4;
		//   } while (in_x10 < in_x9);
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f1fc8:
		//                     /* WARNING: Could not recover jumptable at 0x006f1fe0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0x6F21AC
	public static void Rotate(BitControl control, int roundCount, float speed, JQEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Rotate @ 0x6F21AC
		// // void JQ__Rotate (BitControl_o* control, int32_t roundCount, float speed, JQEvent_o* callBack, const MethodInfo* method);
		//
		// void FUN_006f21ac(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   int *piVar5;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar6;
		//   undefined8 uVar7;
		//
		//   FUN_0051ea2c();
		//   lVar3 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_0143b4e0) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2210;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2210:
		//   (*(code *)*puVar2)();
		//   plVar6 = *(long **)(unaff_x20 + 0x10);
		//   if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01426e20;
		//   lVar3 = *plVar6;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_01426e20) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2290;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_01426e20,1);
		// code_r0x006f2290:
		//   (*(code *)*puVar2)(plVar6);
		//   lVar3 = *(long *)(unaff_x20 + 0x20);
		//   uVar7 = *(undefined8 *)(unaff_x20 + 0x30);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006a3068(lVar3,uVar7,0);
		//   plVar6 = *(long **)(unaff_x20 + 0x10);
		//   *(long **)(unaff_x20 + 0x28) = unaff_x19;
		//   if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *plVar6;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)puVar1) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 3) * 0x10 + 0x128);
		//         goto code_r0x006f2330;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar1,3);
		// code_r0x006f2330:
		//                     /* WARNING: Could not recover jumptable at 0x006f234c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar2)(plVar6,1,puVar2[1]);
		//   return;
		// }
	}

	// RVA: 0x6F238C
	private static void __setOpacity(BitControl control, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$__setOpacity @ 0x6F238C
		// // void JQ____setOpacity (BitControl_o* control, float value, const MethodInfo* method);
		//
		// void FUN_006f238c(ulong param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   undefined8 *puVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   int *piVar8;
		//   ulong uVar9;
		//   long unaff_x19;
		//   long lVar10;
		//   long unaff_x20;
		//   float unaff_w21;
		//   float fVar11;
		//   undefined8 unaff_x22;
		//   long *plVar12;
		//   undefined4 uVar13;
		//   float fVar14;
		//   float fVar15;
		//   ulong in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014469e8);
		//     *(undefined1 *)(unaff_x19 + 0xb71) = 1;
		//   }
		//   in_stack_00000020 = 0;
		//   in_stack_00000028 = 0;
		//   in_stack_00000010 = 0;
		//   in_stack_00000018 = 0;
		//   if ((int)unaff_x22 == 0) {
		//     lVar10 = *(long *)(unaff_x20 + 0x20);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar3 = (long *)FUN_006a2df4(lVar10,0);
		//     lVar10 = *(long *)(unaff_x20 + 0x20);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_006a2e04(lVar10,0);
		//     if ((uVar4 & 1) != 0) {
		//       plVar12 = *(long **)(unaff_x20 + 0x18);
		//       if (plVar12 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar13 = (**(code **)(*plVar12 + 0x3f8))(plVar12,*(undefined8 *)(*plVar12 + 0x400));
		//       fVar11 = (float)((ulong)unaff_x22 >> 0x20);
		//       in_stack_00000020 = CONCAT44(param_3,uVar13);
		//       in_stack_00000028 = CONCAT44(param_5,param_4);
		//       fVar14 = unaff_w21;
		//       uVar4 = func_0x00ba3464(fVar11,&stack0x00000020,0);
		//       if ((uVar4 & 1) == 0) {
		//         piVar8 = *(int **)(*(long *)PTR_DAT_014618b0 + 0xb8);
		//       }
		//       else {
		//         lVar10 = *(long *)(unaff_x20 + 0x18);
		//         if (lVar10 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_006e8f48(lVar10);
		//         piVar8 = *(int **)(*(long *)PTR_DAT_014618b0 + 0xb8);
		//         if ((uVar4 & 1) != 0) {
		//           *piVar8 = piVar8[1];
		//           plVar12 = *(long **)(unaff_x20 + 0x30);
		//           if (plVar3 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           puVar1 = PTR_DAT_01440e68;
		//           lVar10 = *plVar3;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_01440e68) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f2698;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)PTR_DAT_01440e68,1);
		// code_r0x006f2698:
		//           plVar6 = (long *)(*(code *)*puVar5)(plVar3,puVar5[1]);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           puVar2 = PTR_DAT_014511d8;
		//           lVar10 = *plVar6;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_014511d8) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f2710;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_014511d8,1);
		// code_r0x006f2710:
		//           lVar10 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//           if (lVar10 == 0) {
		//             return;
		//           }
		//           if (plVar3 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = *plVar3;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f2784;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar1,1);
		// code_r0x006f2784:
		//           plVar6 = (long *)(*(code *)*puVar5)(plVar3,puVar5[1]);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           lVar10 = *plVar6;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f27f4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,1);
		// code_r0x006f27f4:
		//           plVar6 = (long *)(*(code *)*puVar5)(plVar6,puVar5[1]);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           lVar10 = *plVar6;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_01426e20) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 2) * 0x10 + 0x128);
		//                 goto code_r0x006f286c;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_01426e20,2);
		// code_r0x006f286c:
		//           uVar4 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//           if ((uVar4 & 1) == 0) {
		//             return;
		//           }
		//           if (plVar3 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = *plVar3;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f28e0;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar1,1);
		// code_r0x006f28e0:
		//           plVar6 = (long *)(*(code *)*puVar5)(plVar3,puVar5[1]);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           lVar10 = *plVar6;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//                 goto code_r0x006f2950;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,3);
		// code_r0x006f2950:
		//           uVar7 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//           if (plVar12 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = *plVar12;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//                 goto code_r0x006f29c4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar12,*(long *)puVar1,3);
		// code_r0x006f29c4:
		//           uVar4 = (*(code *)*puVar5)(plVar12,uVar7,puVar5[1]);
		//           if ((uVar4 & 1) != 0) {
		//             if (plVar12 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             lVar10 = *plVar12;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                   puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                   goto code_r0x006f2a3c;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar12,*(long *)puVar1,1);
		// code_r0x006f2a3c:
		//             plVar6 = (long *)(*(code *)*puVar5)(plVar12,puVar5[1]);
		//             if (plVar6 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             lVar10 = *plVar6;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                   puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 4) * 0x10 + 0x128);
		//                   goto code_r0x006f2aac;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,4);
		// code_r0x006f2aac:
		//             plVar6 = (long *)(*(code *)*puVar5)(plVar6,puVar5[1]);
		//             if (plVar6 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             uVar13 = (**(code **)(*plVar6 + 0x3f8))(plVar6,*(undefined8 *)(*plVar6 + 0x400));
		//             in_stack_00000010 = CONCAT44(fVar14,uVar13);
		//             in_stack_00000018 = CONCAT44(param_5,param_4);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             lVar10 = *plVar3;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                   puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                   goto code_r0x006f2b44;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar1,1);
		// code_r0x006f2b44:
		//             plVar6 = (long *)(*(code *)*puVar5)(plVar3,puVar5[1]);
		//             if (plVar6 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             lVar10 = *plVar6;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                   puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//                   goto code_r0x006f2bb4;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,3);
		// code_r0x006f2bb4:
		//             uVar7 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//             fVar14 = (float)func_0x00ba3280(&stack0x00000010,0);
		//             fVar15 = (float)func_0x00ba3290(&stack0x00000010,0);
		//             in_stack_00000008 = 0;
		//             FUN_0074cc70(fVar11 - fVar14,unaff_w21 - fVar15,&stack0x00000008,0);
		//             if (plVar12 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             lVar10 = *plVar12;
		//             uVar4 = in_stack_00000008 & 0xffffffff;
		//             uVar13 = in_stack_00000008._4_4_;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar9 = 0;
		//               piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                   puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 4) * 0x10 + 0x128);
		//                   goto code_r0x006f2c64;
		//                 }
		//                 uVar9 = uVar9 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar9 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar12,*(long *)puVar1,4);
		// code_r0x006f2c64:
		//             (*(code *)*puVar5)(uVar4,uVar13,plVar12,uVar7,puVar5[1]);
		//           }
		//           if (plVar3 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar10 = *plVar3;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f2ce0;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar1,1);
		// code_r0x006f2ce0:
		//           plVar3 = (long *)(*(code *)*puVar5)(plVar3,puVar5[1]);
		//           if (plVar3 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           lVar10 = *plVar3;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                 puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 6) * 0x10 + 0x128);
		//                 goto code_r0x006f2d50;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar2,6);
		// code_r0x006f2d50:
		//           (*(code *)*puVar5)(plVar3,plVar12,puVar5[1]);
		//           return;
		//         }
		//       }
		//       *piVar8 = *piVar8 + -1;
		//       puVar1 = PTR_DAT_014618b0;
		//       if (**(int **)(*(long *)PTR_DAT_014618b0 + 0xb8) == 0) {
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         puVar2 = PTR_DAT_01440e68;
		//         lVar10 = *plVar3;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_01440e68) {
		//               puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//               goto code_r0x006f2578;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)PTR_DAT_01440e68,1);
		// code_r0x006f2578:
		//         plVar12 = (long *)(*(code *)*puVar5)(plVar3,puVar5[1]);
		//         if (plVar12 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         lVar10 = *plVar12;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_014511d8) {
		//               puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//               goto code_r0x006f25f0;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar12,*(long *)PTR_DAT_014511d8,3);
		// code_r0x006f25f0:
		//         uVar7 = (*(code *)*puVar5)(plVar12,puVar5[1]);
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar10 = *plVar3;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//               puVar5 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + 5) * 0x10 + 0x128);
		//               goto code_r0x006f2664;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar3,*(long *)puVar2,5);
		// code_r0x006f2664:
		//         (*(code *)*puVar5)(plVar3,uVar7,puVar5[1]);
		//         **(undefined4 **)(*(long *)puVar1 + 0xb8) = (*(undefined4 **)(*(long *)puVar1 + 0xb8))[1];
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F170C
	public static void SetOpacity(BitControl control, float value, bool applyChild = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetOpacity @ 0x6F170C
		// // void JQ__SetOpacity (BitControl_o* control, float value, bool applyChild, const MethodInfo* method);
		//
		// undefined8 FUN_006f170c(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar4;
		//   long *plVar5;
		//   float fVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   ulong uVar9;
		//
		//   lVar4 = *unaff_x20;
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(char *)(lVar4 + 0x118) != '\0') {
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448ee8);
		//     FUN_0074f328(uVar3,0);
		//     *(undefined8 *)(unaff_x19 + 0x18) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x10) = 1;
		//     return 1;
		//   }
		//   if (*(char *)(unaff_x19 + 0x44) != '\0') {
		//     lVar4 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined1 *)(lVar4 + 0x118) = 1;
		//   }
		//   fVar6 = *(float *)(unaff_x19 + 0x40);
		//   if (fVar6 < 0.0) {
		//     uVar2 = *(undefined4 *)(unaff_x19 + 0x20);
		//     uVar3 = *(undefined8 *)(unaff_x19 + 0x24);
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x2c);
		//     fVar6 = -fVar6;
		//     *(undefined8 *)(unaff_x19 + 0x5c) = 0;
		//     *(float *)(unaff_x19 + 0x40) = fVar6;
		//     *(undefined4 *)(unaff_x19 + 0x20) = *(undefined4 *)(unaff_x19 + 0x30);
		//     *(undefined8 *)(unaff_x19 + 0x24) = *(undefined8 *)(unaff_x19 + 0x34);
		//     *(undefined4 *)(unaff_x19 + 0x2c) = *(undefined4 *)(unaff_x19 + 0x3c);
		//     *(undefined4 *)(unaff_x19 + 0x30) = uVar2;
		//     *(undefined8 *)(unaff_x19 + 0x34) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x3c) = uVar1;
		//     *(undefined8 *)(unaff_x19 + 0x54) = 0;
		//   }
		//   *(undefined4 *)(unaff_x19 + 0x50) = 0;
		//   if (0.0 < fVar6) {
		//     lVar4 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(char *)(lVar4 + 0x119) == '\0') {
		//       uVar7 = (ulong)*(uint *)(unaff_x19 + 0x24);
		//       uVar8 = (ulong)*(uint *)(unaff_x19 + 0x28);
		//       uVar9 = (ulong)*(uint *)(unaff_x19 + 0x2c);
		//       plVar5 = *(long **)(unaff_x19 + 0x48);
		//       uVar3 = func_0x00c29cb4(*(undefined4 *)(unaff_x19 + 0x20),uVar7,uVar8,uVar9,
		//                               *(undefined4 *)(unaff_x19 + 0x30),*(undefined4 *)(unaff_x19 + 0x34),
		//                               *(undefined4 *)(unaff_x19 + 0x38),*(undefined4 *)(unaff_x19 + 0x3c),0)
		//       ;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar5 + 0x178))
		//                 (uVar3,uVar7,uVar8,uVar9,plVar5,*(undefined8 *)(*plVar5 + 0x180));
		//       uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448ee8);
		//       FUN_0074f328(uVar3,0);
		//       *(undefined8 *)(unaff_x19 + 0x18) = uVar3;
		//       *(undefined4 *)(unaff_x19 + 0x10) = 2;
		//       return 1;
		//     }
		//     if (*(char *)(unaff_x19 + 0x44) != '\0') {
		//       lVar4 = *(long *)(unaff_x19 + 0x48);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar4 + 0x119) = 0;
		//       lVar4 = *(long *)(unaff_x19 + 0x48);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       *(undefined1 *)(lVar4 + 0x118) = 0;
		//       return 0;
		//     }
		//   }
		//   else if (*(char *)(unaff_x19 + 0x44) != '\0') {
		//     lVar4 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined1 *)(lVar4 + 0x118) = 0;
		//     lVar4 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined1 *)(lVar4 + 0x119) = 0;
		//     return 0;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6F2454
	public static void SetRotate(BitControl control, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetRotate @ 0x6F2454
		// // void JQ__SetRotate (BitControl_o* control, float value, const MethodInfo* method);
		//
		// void FUN_006f2454(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   ulong uVar4;
		//   undefined8 *puVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   int *piVar8;
		//   long lVar9;
		//   ulong uVar10;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar11;
		//   float fVar12;
		//   float fVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar4 = FUN_006e8f48();
		//   piVar8 = *(int **)(*(long *)PTR_DAT_014618b0 + 0xb8);
		//   if ((uVar4 & 1) == 0) {
		//     *piVar8 = *piVar8 + -1;
		//     puVar1 = PTR_DAT_014618b0;
		//     if (**(int **)(*(long *)PTR_DAT_014618b0 + 0xb8) == 0) {
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       puVar2 = PTR_DAT_01440e68;
		//       lVar9 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_01440e68) {
		//             puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2578;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2578:
		//       plVar11 = (long *)(*(code *)*puVar5)();
		//       if (plVar11 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = *plVar11;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_014511d8) {
		//             puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//             goto code_r0x006f25f0;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78(plVar11,*(long *)PTR_DAT_014511d8,3);
		// code_r0x006f25f0:
		//       (*(code *)*puVar5)(plVar11,puVar5[1]);
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar9 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//             puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 5) * 0x10 + 0x128);
		//             goto code_r0x006f2664;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2664:
		//       (*(code *)*puVar5)();
		//       **(undefined4 **)(*(long *)puVar1 + 0xb8) = (*(undefined4 **)(*(long *)puVar1 + 0xb8))[1];
		//     }
		//   }
		//   else {
		//     *piVar8 = piVar8[1];
		//     plVar11 = *(long **)(unaff_x20 + 0x30);
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     puVar1 = PTR_DAT_01440e68;
		//     lVar9 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_01440e68) {
		//           puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2698;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//     }
		//     puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2698:
		//     plVar6 = (long *)(*(code *)*puVar5)();
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     puVar2 = PTR_DAT_014511d8;
		//     lVar9 = *plVar6;
		//     if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_014511d8) {
		//           puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2710;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//     }
		//     puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_014511d8,1);
		// code_r0x006f2710:
		//     lVar9 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//     if (lVar9 != 0) {
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar9 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//             puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2784;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2784:
		//       plVar6 = (long *)(*(code *)*puVar5)();
		//       if (plVar6 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = *plVar6;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//             puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f27f4;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,1);
		// code_r0x006f27f4:
		//       plVar6 = (long *)(*(code *)*puVar5)(plVar6,puVar5[1]);
		//       if (plVar6 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar9 = *plVar6;
		//       if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)PTR_DAT_01426e20) {
		//             puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 2) * 0x10 + 0x128);
		//             goto code_r0x006f286c;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_01426e20,2);
		// code_r0x006f286c:
		//       uVar4 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//       if ((uVar4 & 1) != 0) {
		//         if (unaff_x19 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar9 = *unaff_x19;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//               puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//               goto code_r0x006f28e0;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f28e0:
		//         plVar6 = (long *)(*(code *)*puVar5)();
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         lVar9 = *plVar6;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//               puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//               goto code_r0x006f2950;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,3);
		// code_r0x006f2950:
		//         uVar7 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//         if (plVar11 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar9 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//               puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//               goto code_r0x006f29c4;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar11,*(long *)puVar1,3);
		// code_r0x006f29c4:
		//         uVar4 = (*(code *)*puVar5)(plVar11,uVar7,puVar5[1]);
		//         if ((uVar4 & 1) != 0) {
		//           if (plVar11 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar9 = *plVar11;
		//           if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f2a3c;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar11,*(long *)puVar1,1);
		// code_r0x006f2a3c:
		//           plVar6 = (long *)(*(code *)*puVar5)(plVar11,puVar5[1]);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           lVar9 = *plVar6;
		//           if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                 puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 4) * 0x10 + 0x128);
		//                 goto code_r0x006f2aac;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,4);
		// code_r0x006f2aac:
		//           plVar6 = (long *)(*(code *)*puVar5)(plVar6,puVar5[1]);
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           uStack0000000000000010 =
		//                (**(code **)(*plVar6 + 0x3f8))(plVar6,*(undefined8 *)(*plVar6 + 0x400));
		//           uStack0000000000000014 = param_2;
		//           uStack0000000000000018 = param_3;
		//           uStack000000000000001c = param_4;
		//           if (unaff_x19 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar9 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//                 goto code_r0x006f2b44;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2b44:
		//           plVar6 = (long *)(*(code *)*puVar5)();
		//           if (plVar6 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           lVar9 = *plVar6;
		//           if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//                 puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 3) * 0x10 + 0x128);
		//                 goto code_r0x006f2bb4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,3);
		// code_r0x006f2bb4:
		//           uVar7 = (*(code *)*puVar5)(plVar6,puVar5[1]);
		//           fVar12 = (float)func_0x00ba3280(&stack0x00000010,0);
		//           fVar13 = (float)func_0x00ba3290(&stack0x00000010,0);
		//           in_stack_00000008 = 0;
		//           FUN_0074cc70(unaff_s8 - fVar12,unaff_s9 - fVar13,&stack0x00000008,0);
		//           if (plVar11 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar9 = *plVar11;
		//           uVar4 = in_stack_00000008 & 0xffffffff;
		//           uVar3 = in_stack_00000008._4_4_;
		//           if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//             uVar10 = 0;
		//             piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//                 puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 4) * 0x10 + 0x128);
		//                 goto code_r0x006f2c64;
		//               }
		//               uVar10 = uVar10 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar10 < *(ushort *)(lVar9 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(plVar11,*(long *)puVar1,4);
		// code_r0x006f2c64:
		//           (*(code *)*puVar5)(uVar4,uVar3,plVar11,uVar7,puVar5[1]);
		//         }
		//         if (unaff_x19 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar9 = *unaff_x19;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)puVar1) {
		//               puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 1) * 0x10 + 0x128);
		//               goto code_r0x006f2ce0;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//         plVar6 = (long *)(*(code *)*puVar5)();
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         lVar9 = *plVar6;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)puVar2) {
		//               puVar5 = (undefined8 *)(lVar9 + (ulong)(*piVar8 + 6) * 0x10 + 0x128);
		//               goto code_r0x006f2d50;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar2,6);
		// code_r0x006f2d50:
		//         (*(code *)*puVar5)(plVar6,plVar11,puVar5[1]);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F1DA8
	public static void SetScale(BitControl control, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetScale @ 0x6F1DA8
		// // void JQ__SetScale (BitControl_o* control, float value, const MethodInfo* method);
		//
		// void FUN_006f1da8(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar2;
		//
		//   FUN_0052c8f8(param_1);
		//   func_0x00a92cc4();
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006dba90();
		//   lVar2 = *(long *)(unaff_x19 + 0x18);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_006e5658(lVar2);
		//   uVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143aae0);
		//   func_0x00a91c84();
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006ecbbc(lVar2,uVar1);
		//   *(int *)(*(long *)(*(long *)PTR_DAT_014618b0 + 0xb8) + 4) =
		//        *(int *)(*(long *)(*(long *)PTR_DAT_014618b0 + 0xb8) + 4) + 1;
		//   return;
		// }
	}

	// RVA: 0x6F2180
	public static float GetScale(BitControl control) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$GetScale @ 0x6F2180
		// // float JQ__GetScale (BitControl_o* control, const MethodInfo* method);
		//
		// void FUN_006f2180(ulong param_1,long param_2,long *param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   int *piVar5;
		//   long unaff_x22;
		//   long *plVar6;
		//   undefined8 uVar7;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143d820);
		//     *(undefined1 *)(unaff_x22 + 0xb6f) = 1;
		//   }
		//   if (param_3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *param_3;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_0143b4e0) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2210;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(param_3,*(long *)PTR_DAT_0143b4e0,1);
		// code_r0x006f2210:
		//   (*(code *)*puVar2)(param_3,param_2,puVar2[1]);
		//   plVar6 = *(long **)(param_2 + 0x10);
		//   if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar1 = PTR_DAT_01426e20;
		//   lVar3 = *plVar6;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_01426e20) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2290;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)PTR_DAT_01426e20,1);
		// code_r0x006f2290:
		//   (*(code *)*puVar2)(plVar6);
		//   lVar3 = *(long *)(param_2 + 0x20);
		//   uVar7 = *(undefined8 *)(param_2 + 0x30);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006a3068(lVar3,uVar7,0);
		//   plVar6 = *(long **)(param_2 + 0x10);
		//   *(long **)(param_2 + 0x28) = param_3;
		//   if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *plVar6;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)puVar1) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 3) * 0x10 + 0x128);
		//         goto code_r0x006f2330;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar6,*(long *)puVar1,3);
		// code_r0x006f2330:
		//                     /* WARNING: Could not recover jumptable at 0x006f234c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar2)(plVar6,1,puVar2[1]);
		//   return;
		// }
	}

	// RVA: 0x6F256C
	public static void SetSize(BitControl control, float width, float height) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetSize @ 0x6F256C
		// // void JQ__SetSize (BitControl_o* control, float width, float height, const MethodInfo* method);
		//
		// void FUN_006f256c(long param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   int in_w9;
		//   ulong uVar4;
		//   int *piVar5;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//
		//   plVar1 = (long *)(**(code **)(param_1 + (ulong)(in_w9 + 1) * 0x10 + 0x128))();
		//   if (plVar1 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = *plVar1;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_014511d8) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 3) * 0x10 + 0x128);
		//         goto code_r0x006f25f0;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar1,*(long *)PTR_DAT_014511d8,3);
		// code_r0x006f25f0:
		//   (*(code *)*puVar2)(plVar1,puVar2[1]);
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar4 = 0;
		//     piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar5 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar5 + 5) * 0x10 + 0x128);
		//         goto code_r0x006f2664;
		//       }
		//       uVar4 = uVar4 + 1;
		//       piVar5 = piVar5 + 4;
		//     } while (uVar4 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2664:
		//   (*(code *)*puVar2)();
		//   **(undefined4 **)(*unaff_x21 + 0xb8) = (*(undefined4 **)(*unaff_x21 + 0xb8))[1];
		//   return;
		// }
	}

	// RVA: 0x6F25C4
	public static void SetHeight(BitControl control, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetHeight @ 0x6F25C4
		// // void JQ__SetHeight (BitControl_o* control, float value, const MethodInfo* method);
		//
		// void FUN_006f25c4(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   ulong in_x9;
		//   ulong in_x10;
		//   ulong uVar3;
		//   int *in_x11;
		//   int *piVar4;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//
		//   for (; in_x10 < in_x9; in_x10 = in_x10 + 1) {
		//     if (*(long *)(in_x11 + 2) == param_3) {
		//       puVar1 = (undefined8 *)(param_1 + (ulong)(in_x11[4] + 3) * 0x10 + 0x128);
		//       goto code_r0x006f25f0;
		//     }
		//     in_x11 = in_x11 + 4;
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f25f0:
		//   (*(code *)*puVar1)();
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar4 + -2) == *unaff_x22) {
		//         puVar1 = (undefined8 *)(lVar2 + (ulong)(*piVar4 + 5) * 0x10 + 0x128);
		//         goto code_r0x006f2664;
		//       }
		//       uVar3 = uVar3 + 1;
		//       piVar4 = piVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2664:
		//   (*(code *)*puVar1)();
		//   **(undefined4 **)(*unaff_x21 + 0xb8) = (*(undefined4 **)(*unaff_x21 + 0xb8))[1];
		//   return;
		// }
	}

	// RVA: 0x6F2648
	public static void SetWidth(BitControl control, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetWidth @ 0x6F2648
		// // void JQ__SetWidth (BitControl_o* control, float value, const MethodInfo* method);
		//
		// void FUN_006f2648(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long *unaff_x21;
		//
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		//   (*(code *)*puVar1)();
		//   **(undefined4 **)(*unaff_x21 + 0xb8) = (*(undefined4 **)(*unaff_x21 + 0xb8))[1];
		//   return;
		// }
	}

	// RVA: 0x6F1B04
	public static float GetOpacity(BitControl control) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$GetOpacity @ 0x6F1B04
		// // float JQ__GetOpacity (BitControl_o* control, const MethodInfo* method);
		//
		// void FUN_006f1b04(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x6F26C8
	public static void SetPosition(BitControl control, string field, float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$SetPosition @ 0x6F26C8
		// // void JQ__SetPosition (BitControl_o* control, System_String_o* field, float value, const MethodInfo* method);
		//
		// void FUN_006f26c8(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6,long param_7)
		//
		// {
		//   undefined4 uVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   long *plVar4;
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar5 = 0;
		//   piVar7 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//   do {
		//     if (*(long *)(piVar7 + -2) == param_7) {
		//       puVar2 = (undefined8 *)(param_1 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//       goto code_r0x006f2710;
		//     }
		//     uVar5 = uVar5 + 1;
		//     piVar7 = piVar7 + 4;
		//   } while (uVar5 < in_x9);
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2710:
		//   lVar3 = (*(code *)*puVar2)();
		//   if (lVar3 != 0) {
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2784;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2784:
		//     plVar4 = (long *)(*(code *)*puVar2)();
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = *plVar4;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f27f4;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x23,1);
		// code_r0x006f27f4:
		//     plVar4 = (long *)(*(code *)*puVar2)(plVar4,puVar2[1]);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = *plVar4;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *(long *)PTR_DAT_01426e20) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 2) * 0x10 + 0x128);
		//           goto code_r0x006f286c;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*(long *)PTR_DAT_01426e20,2);
		// code_r0x006f286c:
		//     uVar5 = (*(code *)*puVar2)(plVar4,puVar2[1]);
		//     if ((uVar5 & 1) != 0) {
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f28e0;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f28e0:
		//       plVar4 = (long *)(*(code *)*puVar2)();
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar3 = *plVar4;
		//       if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//             puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//             goto code_r0x006f2950;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x23,3);
		// code_r0x006f2950:
		//       (*(code *)*puVar2)(plVar4,puVar2[1]);
		//       if (unaff_x20 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *unaff_x20;
		//       if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//             goto code_r0x006f29c4;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f29c4:
		//       uVar5 = (*(code *)*puVar2)();
		//       if ((uVar5 & 1) != 0) {
		//         if (unaff_x20 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = *unaff_x20;
		//         if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//               puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//               goto code_r0x006f2a3c;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2a3c:
		//         plVar4 = (long *)(*(code *)*puVar2)();
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         lVar3 = *plVar4;
		//         if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//               puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//               goto code_r0x006f2aac;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x23,4);
		// code_r0x006f2aac:
		//         plVar4 = (long *)(*(code *)*puVar2)(plVar4,puVar2[1]);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         uStack0000000000000010 =
		//              (**(code **)(*plVar4 + 0x3f8))(plVar4,*(undefined8 *)(*plVar4 + 0x400));
		//         uStack0000000000000014 = param_3;
		//         uStack0000000000000018 = param_4;
		//         uStack000000000000001c = param_5;
		//         if (unaff_x19 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = *unaff_x19;
		//         if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//               puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//               goto code_r0x006f2b44;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2b44:
		//         plVar4 = (long *)(*(code *)*puVar2)();
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         lVar3 = *plVar4;
		//         if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//               puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//               goto code_r0x006f2bb4;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x23,3);
		// code_r0x006f2bb4:
		//         (*(code *)*puVar2)(plVar4,puVar2[1]);
		//         fVar8 = (float)func_0x00ba3280(&stack0x00000010,0);
		//         fVar9 = (float)func_0x00ba3290(&stack0x00000010,0);
		//         in_stack_00000008 = 0;
		//         FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//         if (unaff_x20 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = *unaff_x20;
		//         uVar5 = in_stack_00000008 & 0xffffffff;
		//         uVar1 = in_stack_00000008._4_4_;
		//         if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//               puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//               goto code_r0x006f2c64;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar7 = piVar7 + 4;
		//           } while (uVar6 < *(ushort *)(lVar3 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2c64:
		//         (*(code *)*puVar2)(uVar5,uVar1);
		//       }
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2ce0;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//       plVar4 = (long *)(*(code *)*puVar2)();
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar3 = *plVar4;
		//       if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//             puVar2 = (undefined8 *)(lVar3 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//             goto code_r0x006f2d50;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78(plVar4,*unaff_x23,6);
		// code_r0x006f2d50:
		//       (*(code *)*puVar2)(plVar4);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EDCEC
	public static void Hide(BitControl control) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Hide @ 0x6EDCEC
		// // void JQ__Hide (BitControl_o* control, const MethodInfo* method);
		//
		// void FUN_006edcec(long param_1)
		//
		// {
		//   bool bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     plVar2 = (long *)FUN_00783a9c(param_1);
		//     if ((plVar2 != (long *)0x0) && (*plVar2 != *unaff_x22)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//     }
		//     param_1 = FUN_0053dd1c();
		//     bVar1 = unaff_x21 != param_1;
		//     unaff_x21 = param_1;
		//   } while (bVar1);
		//   return;
		// }
	}

	// RVA: 0x6F27F0
	public static void Show(BitControl control) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Show @ 0x6F27F0
		// // void JQ__Show (BitControl_o* control, const MethodInfo* method);
		//
		// void FUN_006f27f0(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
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
		//   plVar2 = (long *)(**(code **)(param_1 + 0x128))();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar2;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *(long *)PTR_DAT_01426e20) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 2) * 0x10 + 0x128);
		//         goto code_r0x006f286c;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*(long *)PTR_DAT_01426e20,2);
		// code_r0x006f286c:
		//   uVar5 = (*(code *)*puVar3)(plVar2,puVar3[1]);
		//   if ((uVar5 & 1) != 0) {
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f28e0;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f28e0:
		//     plVar2 = (long *)(*(code *)*puVar3)();
		//     if (plVar2 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//           goto code_r0x006f2950;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,3);
		// code_r0x006f2950:
		//     (*(code *)*puVar3)(plVar2,puVar3[1]);
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//           goto code_r0x006f29c4;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f29c4:
		//     uVar5 = (*(code *)*puVar3)();
		//     if ((uVar5 & 1) != 0) {
		//       if (unaff_x20 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *unaff_x20;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2a3c;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2a3c:
		//       plVar2 = (long *)(*(code *)*puVar3)();
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = *plVar2;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//             puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//             goto code_r0x006f2aac;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,4);
		// code_r0x006f2aac:
		//       plVar2 = (long *)(*(code *)*puVar3)(plVar2,puVar3[1]);
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar2 + 0x3f8))(plVar2,*(undefined8 *)(*plVar2 + 0x400));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = param_4;
		//       uStack000000000000001c = param_5;
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2b44;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2b44:
		//       plVar2 = (long *)(*(code *)*puVar3)();
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = *plVar2;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//             puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//             goto code_r0x006f2bb4;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,3);
		// code_r0x006f2bb4:
		//       (*(code *)*puVar3)(plVar2,puVar3[1]);
		//       fVar8 = (float)func_0x00ba3280(&stack0x00000010,0);
		//       fVar9 = (float)func_0x00ba3290(&stack0x00000010,0);
		//       in_stack_00000008 = 0;
		//       FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//       if (unaff_x20 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *unaff_x20;
		//       uVar5 = in_stack_00000008 & 0xffffffff;
		//       uVar1 = in_stack_00000008._4_4_;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//             goto code_r0x006f2c64;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2c64:
		//       (*(code *)*puVar3)(uVar5,uVar1);
		//     }
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2ce0;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//     plVar2 = (long *)(*(code *)*puVar3)();
		//     if (plVar2 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//           goto code_r0x006f2d50;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,6);
		// code_r0x006f2d50:
		//     (*(code *)*puVar3)(plVar2);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EDD30
	public static void Trigger(float time, JQEvent callBack, BitControl control) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Trigger @ 0x6EDD30
		// // void JQ__Trigger (float time, JQEvent_o* callBack, BitControl_o* control, const MethodInfo* method);
		//
		// void FUN_006edd30(undefined8 *param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long unaff_x21;
		//   long lVar3;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     func_0x005fd748(param_1);
		//     lVar3 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar3 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//         lVar3 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     param_1 = &stack0x00000008;
		//   } while( true );
		// }
	}

	// RVA: 0x6F2824
	public static void Popup(BitControl control, float startTime = 0) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$Popup @ 0x6F2824
		// // void JQ__Popup (BitControl_o* control, float startTime, const MethodInfo* method);
		//
		// void FUN_006f2824(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar5 = 0;
		//   piVar7 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//   do {
		//     if (*(long *)(piVar7 + -2) == param_7) {
		//       puVar2 = (undefined8 *)(param_1 + (ulong)(*piVar7 + 2) * 0x10 + 0x128);
		//       goto code_r0x006f286c;
		//     }
		//     uVar5 = uVar5 + 1;
		//     piVar7 = piVar7 + 4;
		//   } while (uVar5 < in_x9);
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f286c:
		//   uVar5 = (*(code *)*puVar2)();
		//   if ((uVar5 & 1) != 0) {
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f28e0;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f28e0:
		//     plVar3 = (long *)(*(code *)*puVar2)();
		//     if (plVar3 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar3;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//           goto code_r0x006f2950;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,3);
		// code_r0x006f2950:
		//     (*(code *)*puVar2)(plVar3,puVar2[1]);
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//           goto code_r0x006f29c4;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f29c4:
		//     uVar5 = (*(code *)*puVar2)();
		//     if ((uVar5 & 1) != 0) {
		//       if (unaff_x20 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *unaff_x20;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2a3c;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2a3c:
		//       plVar3 = (long *)(*(code *)*puVar2)();
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = *plVar3;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//             puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//             goto code_r0x006f2aac;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,4);
		// code_r0x006f2aac:
		//       plVar3 = (long *)(*(code *)*puVar2)(plVar3,puVar2[1]);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       uStack0000000000000010 =
		//            (**(code **)(*plVar3 + 0x3f8))(plVar3,*(undefined8 *)(*plVar3 + 0x400));
		//       uStack0000000000000014 = param_3;
		//       uStack0000000000000018 = param_4;
		//       uStack000000000000001c = param_5;
		//       if (unaff_x19 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *unaff_x19;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//             goto code_r0x006f2b44;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2b44:
		//       plVar3 = (long *)(*(code *)*puVar2)();
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       lVar4 = *plVar3;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//             puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//             goto code_r0x006f2bb4;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,3);
		// code_r0x006f2bb4:
		//       (*(code *)*puVar2)(plVar3,puVar2[1]);
		//       fVar8 = (float)func_0x00ba3280(&stack0x00000010,0);
		//       fVar9 = (float)func_0x00ba3290(&stack0x00000010,0);
		//       in_stack_00000008 = 0;
		//       FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//       if (unaff_x20 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *unaff_x20;
		//       uVar5 = in_stack_00000008 & 0xffffffff;
		//       uVar1 = in_stack_00000008._4_4_;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//             puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//             goto code_r0x006f2c64;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//       puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2c64:
		//       (*(code *)*puVar2)(uVar5,uVar1);
		//     }
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2ce0;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//     plVar3 = (long *)(*(code *)*puVar2)();
		//     if (plVar3 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar3;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//           goto code_r0x006f2d50;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,6);
		// code_r0x006f2d50:
		//     (*(code *)*puVar2)(plVar3);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F28D4
	public static void FadeInOut(BitControl control, float duration, NotifyEvent callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$FadeInOut @ 0x6F28D4
		// // void JQ__FadeInOut (BitControl_o* control, float duration, NotifyEvent_o* callback, const MethodInfo* method);
		//
		// void FUN_006f28d4(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
		//
		// {
		//   undefined4 uVar1;
		//   long *plVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   int in_w9;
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
		//   plVar2 = (long *)(**(code **)(param_1 + (ulong)(in_w9 + 1) * 0x10 + 0x128))();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar2;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto code_r0x006f2950;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,3);
		// code_r0x006f2950:
		//   (*(code *)*puVar3)(plVar2,puVar3[1]);
		//   if (unaff_x20 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x20;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto code_r0x006f29c4;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f29c4:
		//   uVar5 = (*(code *)*puVar3)();
		//   if ((uVar5 & 1) != 0) {
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2a3c;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2a3c:
		//     plVar2 = (long *)(*(code *)*puVar3)();
		//     if (plVar2 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//           goto code_r0x006f2aac;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,4);
		// code_r0x006f2aac:
		//     plVar2 = (long *)(*(code *)*puVar3)(plVar2,puVar3[1]);
		//     if (plVar2 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     uStack0000000000000010 = (**(code **)(*plVar2 + 0x3f8))(plVar2,*(undefined8 *)(*plVar2 + 0x400))
		//     ;
		//     uStack0000000000000014 = param_3;
		//     uStack0000000000000018 = param_4;
		//     uStack000000000000001c = param_5;
		//     if (unaff_x19 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x19;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//           goto code_r0x006f2b44;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2b44:
		//     plVar2 = (long *)(*(code *)*puVar3)();
		//     if (plVar2 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = *plVar2;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//           puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//           goto code_r0x006f2bb4;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,3);
		// code_r0x006f2bb4:
		//     (*(code *)*puVar3)(plVar2,puVar3[1]);
		//     fVar8 = (float)func_0x00ba3280(&stack0x00000010,0);
		//     fVar9 = (float)func_0x00ba3290(&stack0x00000010,0);
		//     in_stack_00000008 = 0;
		//     FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//     if (unaff_x20 == (long *)0x0) {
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
		//           goto code_r0x006f2c64;
		//         }
		//         uVar6 = uVar6 + 1;
		//         piVar7 = piVar7 + 4;
		//       } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2c64:
		//     (*(code *)*puVar3)(uVar5,uVar1);
		//   }
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2ce0;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//   plVar2 = (long *)(*(code *)*puVar3)();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar2;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//         goto code_r0x006f2d50;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*unaff_x23,6);
		// code_r0x006f2d50:
		//   (*(code *)*puVar3)(plVar2);
		//   return;
		// }
	}

	// RVA: 0x6F29EC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] JQ$$.ctor @ 0x6F29EC
		// // void JQ___ctor (JQ_o* __this, const MethodInfo* method);
		//
		// void FUN_006f29ec(long param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,undefined8 param_6,long param_7)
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
		//   if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == param_7) {
		//         puVar2 = (undefined8 *)(param_1 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2a3c;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(param_1 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2a3c:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 4) * 0x10 + 0x128);
		//         goto code_r0x006f2aac;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,4);
		// code_r0x006f2aac:
		//   plVar3 = (long *)(*(code *)*puVar2)(plVar3,puVar2[1]);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   in_stack_00000010 = (**(code **)(*plVar3 + 0x3f8))(plVar3,*(undefined8 *)(*plVar3 + 0x400));
		//   uStack0000000000000014 = param_3;
		//   in_stack_00000018 = param_4;
		//   uStack000000000000001c = param_5;
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2b44;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2b44:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 3) * 0x10 + 0x128);
		//         goto code_r0x006f2bb4;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,3);
		// code_r0x006f2bb4:
		//   (*(code *)*puVar2)(plVar3,puVar2[1]);
		//   fVar8 = (float)func_0x00ba3280(&stack0x00000010,0);
		//   fVar9 = (float)func_0x00ba3290(&stack0x00000010,0);
		//   in_stack_00000008 = 0;
		//   FUN_0074cc70(unaff_s8 - fVar8,unaff_s9 - fVar9,&stack0x00000008,0);
		//   if (unaff_x20 == (long *)0x0) {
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
		//         goto code_r0x006f2c64;
		//       }
		//       uVar6 = uVar6 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar6 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2c64:
		//   (*(code *)*puVar2)(uVar5,uVar1);
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *unaff_x19;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x22) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 1) * 0x10 + 0x128);
		//         goto code_r0x006f2ce0;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x006f2ce0:
		//   plVar3 = (long *)(*(code *)*puVar2)();
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar3;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar7 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar7 + -2) == *unaff_x23) {
		//         puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar7 + 6) * 0x10 + 0x128);
		//         goto code_r0x006f2d50;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar7 = piVar7 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78(plVar3,*unaff_x23,6);
		// code_r0x006f2d50:
		//   (*(code *)*puVar2)(plVar3);
		//   return;
		// }
	}
}
