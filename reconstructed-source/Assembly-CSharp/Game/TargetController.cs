// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3879 | Namespace: (global) | Type: TargetController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class TargetController : BaseObject
{
	// Fields
	public static List<TargetController> objects; // 0x0
	public TargetType type; // 0x58
	public GameObject flare; // 0x60
	public Texture[] textures; // 0x68
	public Action<TargetController> onCollisionEnter; // 0x70

	// Properties
	public int point { get; }

	// Methods

	// RVA: 0xA07250
	public static TargetController Create(TargetType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$Create @ 0xA07250
		// // TargetController_o* TargetController__Create (int32_t type, const MethodInfo* method);
		//
		// undefined8 FUN_00a07250(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long *unaff_x24;
		//
		//   if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) {
		//     return 0;
		//   }
		//   uVar2 = FUN_00536400();
		//   FUN_0053647c();
		//   uVar3 = FUN_004e9ad8();
		//   if ((uVar2 & 1) == 0) {
		//     uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//     if ((uVar3 & 1) == 0) {
		//       UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       lVar6 = FUN_0053647c();
		//       lVar7 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == lVar6) {
		//             puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00a07468;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07468:
		//       UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//     }
		//   }
		//   else {
		//     if ((uVar3 & 1) == 0) {
		//       uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x00a07430;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78();
		// code_r0x00a07430:
		//       uVar4 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//     UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00a0731c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE)();
		//   return uVar4;
		// }
	}

	// RVA: 0xA073C0
	public static void Destroy(TargetController obj, bool remove = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$Destroy @ 0xA073C0
		// // void TargetController__Destroy (TargetController_o* obj, bool remove, const MethodInfo* method);
		//
		// void FUN_00a073c0(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar2;
		//   int *piVar3;
		//   int unaff_w22;
		//
		//   uVar2 = 0;
		//   piVar3 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//   do {
		//     if (*(long *)(piVar3 + -2) == param_1) {
		//       puVar1 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar3 + unaff_w22) * 0x10 + 0x128);
		//       goto code_r0x00a074c8;
		//     }
		//     uVar2 = uVar2 + 1;
		//     piVar3 = piVar3 + 4;
		//   } while (uVar2 < in_x10);
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a074c8:
		//                     /* WARNING: Could not recover jumptable at 0x00a07224. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA074E4
	public static void DestroyAll() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$DestroyAll @ 0xA074E4
		// // void TargetController__DestroyAll (const MethodInfo* method);
		//
		// void FUN_00a074e4(long param_1,long *param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   int *piVar9;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar10;
		//   long lVar11;
		//   long lVar12;
		//
		//   lVar10 = *(long *)(param_1 + 0x68);
		//   if (lVar10 != 0) {
		//     lVar11 = *(long *)(lVar10 + 0x18);
		//     if (lVar11 != 0) {
		//       lVar12 = 0;
		//       do {
		//         lVar8 = *(long *)(lVar10 + lVar12 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar8 + 0x20);
		//         lVar3 = *(long *)(lVar8 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar8 + 0x10);
		//         if (*(short *)(lVar3 + 0x48) == -1) {
		//           FUN_005011d8(lVar3);
		//         }
		//         uVar6 = FUN_00536414(lVar3);
		//         if ((uVar6 & 1) == 0) {
		//           if (*(char *)(lVar3 + 0x4a) == '\x03') {
		// code_r0x00a07990:
		//             (*UNRECOVERED_JUMPTABLE_00)(param_2,param_3,param_4,lVar3);
		//           }
		//           else {
		// code_r0x00a078d8:
		//             (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,param_4,lVar3);
		//           }
		//         }
		//         else if (*(char *)(lVar3 + 0x4a) == '\x03') {
		//           if (((*(short *)(lVar3 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(param_1 + 0x18) == 0)) goto code_r0x00a078d8;
		//           if (plVar1 == (long *)0x0) goto code_r0x00a07990;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))
		//                           (plVar1,param_2,param_3,param_4,*(undefined8 *)(lVar3 + 0x130));
		//               }
		//               else {
		//                 lVar3 = FUN_0053647c(lVar3);
		//                 lVar8 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == lVar3) {
		//                       puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x00a077d8;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x00a077d8:
		//                 (*(code *)*puVar5)(plVar1,param_2,param_3,param_4,puVar5[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar7 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar8 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                       lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x00a07798;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 lVar8 = FUN_004ebb78(plVar1);
		// code_r0x00a07798:
		//                 uVar4 = *(undefined8 *)(lVar8 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(plVar1,param_2,param_3,param_4,puVar5);
		//             }
		//           }
		//         }
		//         else {
		//           if ((*(short *)(lVar3 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(param_1 + 0x18) == 0)))) goto code_r0x00a07990;
		//           if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *param_2 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))(param_2,param_3,param_4,*(undefined8 *)(lVar3 + 0x130))
		//                 ;
		//               }
		//               else {
		//                 lVar3 = FUN_0053647c(lVar3);
		//                 lVar8 = *param_2;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == lVar3) {
		//                       puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x00a07770;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(param_2,lVar3,(ulong)uVar2);
		// code_r0x00a07770:
		//                 (*(code *)*puVar5)(param_2,param_3,param_4,puVar5[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar7 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar8 = *param_2;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                       lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x00a07734;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 lVar8 = FUN_004ebb78(param_2);
		// code_r0x00a07734:
		//                 uVar4 = *(undefined8 *)(lVar8 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(param_2,param_3,param_4,puVar5);
		//             }
		//           }
		//         }
		//         lVar12 = lVar12 + 1;
		//       } while (lVar12 != lVar11);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(param_1 + 0x20);
		//   puVar5 = *(undefined8 **)(param_1 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(param_1 + 0x10);
		//   if (*(short *)(puVar5 + 9) == -1) {
		//     FUN_005011d8(puVar5);
		//   }
		//   uVar6 = FUN_00536414(puVar5);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)puVar5 + 0x4a) != '\x03') goto code_r0x00a079f0;
		//   }
		//   else {
		//     if (*(char *)((long)puVar5 + 0x4a) == '\x03') {
		//       if ((*(short *)(puVar5 + 9) != -1) &&
		//          (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//           (*(long *)(param_1 + 0x18) != 0)))) {
		//         if (plVar1 == (long *)0x0) goto code_r0x00a07ac0;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//           return;
		//         }
		//         uVar6 = FUN_00536400(puVar5);
		//         FUN_0053647c(puVar5);
		//         uVar7 = FUN_004e9ad8();
		//         if ((uVar6 & 1) == 0) {
		//           uVar2 = *(ushort *)(puVar5 + 9);
		//           if ((uVar7 & 1) == 0) {
		//             lVar10 = *plVar1 + (ulong)uVar2 * 0x10;
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//             puVar5 = *(undefined8 **)(lVar10 + 0x130);
		//           }
		//           else {
		//             lVar10 = FUN_0053647c(puVar5);
		//             lVar11 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == lVar10) {
		//                   puVar5 = (undefined8 *)(lVar11 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a07c88;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar11 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar10,(ulong)uVar2);
		// code_r0x00a07c88:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//             puVar5 = (undefined8 *)puVar5[1];
		//           }
		//         }
		//         else {
		//           if ((uVar7 & 1) == 0) {
		//             uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar10 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == puVar5[3]) {
		//                   lVar10 = lVar10 + (ulong)(*piVar9 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//                   goto code_r0x00a07c4c;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             lVar10 = FUN_004ebb78(plVar1);
		// code_r0x00a07c4c:
		//             uVar4 = *(undefined8 *)(lVar10 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         }
		//       }
		// code_r0x00a079f0:
		//                     /* WARNING: Could not recover jumptable at 0x00a07a0c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,param_4,puVar5);
		//       return;
		//     }
		//     if (((*(short *)(puVar5 + 9) != -1) &&
		//         ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//        (*(long *)(param_1 + 0x18) != 0)) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar6 = FUN_00536400(puVar5);
		//       FUN_0053647c(puVar5);
		//       uVar7 = FUN_004e9ad8();
		//       if ((uVar6 & 1) == 0) {
		//         uVar2 = *(ushort *)(puVar5 + 9);
		//         if ((uVar7 & 1) == 0) {
		//           lVar10 = *param_2 + (ulong)uVar2 * 0x10;
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//           puVar5 = *(undefined8 **)(lVar10 + 0x130);
		//         }
		//         else {
		//           lVar10 = FUN_0053647c(puVar5);
		//           lVar11 = *param_2;
		//           if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar9 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar10) {
		//                 puVar5 = (undefined8 *)(lVar11 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x00a07c28;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar6 < *(ushort *)(lVar11 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(param_2,lVar10,(ulong)uVar2);
		// code_r0x00a07c28:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//           puVar5 = (undefined8 *)puVar5[1];
		//         }
		//       }
		//       else {
		//         if ((uVar7 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar10 = *param_2;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar9 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == puVar5[3]) {
		//                 lVar10 = lVar10 + (ulong)(*piVar9 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//                 goto code_r0x00a07bf0;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar6 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           lVar10 = FUN_004ebb78(param_2);
		// code_r0x00a07bf0:
		//           uVar4 = *(undefined8 *)(lVar10 + 8);
		//         }
		//         puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//   }
		// code_r0x00a07ac0:
		//                     /* WARNING: Could not recover jumptable at 0x00a07adc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(param_2,param_3,param_4,puVar5);
		//   return;
		// }
	}

	// RVA: 0xA07624
	public int get_point() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$get_point @ 0xA07624
		// // int32_t TargetController__get_point (TargetController_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07624(long param_1)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar8;
		//   int *piVar9;
		//   long in_x12;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   ulong unaff_x24;
		//   code *pcVar10;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//
		//   do {
		//     uVar8 = 0;
		//     piVar9 = (int *)(in_x12 + 8);
		//     do {
		//       if (*(long *)(piVar9 + -2) == param_1) {
		//         puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar9 + (int)unaff_x24) * 0x10 + 0x128);
		//         goto code_r0x00a07770;
		//       }
		//       uVar8 = uVar8 + 1;
		//       piVar9 = piVar9 + 4;
		//     } while (uVar8 < in_x10);
		//     do {
		//       puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07770:
		//       (*(code *)*puVar3)();
		// code_r0x00a079a4:
		//       do {
		//         while( true ) {
		//           unaff_x28 = unaff_x28 + 1;
		//           if (unaff_x28 == unaff_x27) {
		//             return;
		//           }
		//           lVar7 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//           plVar1 = *(long **)(lVar7 + 0x20);
		//           lVar4 = *(long *)(lVar7 + 0x28);
		//           pcVar10 = *(code **)(lVar7 + 0x10);
		//           if (*(short *)(lVar4 + 0x48) == -1) {
		//             FUN_005011d8(lVar4);
		//           }
		//           uVar8 = FUN_00536414(lVar4);
		//           if ((uVar8 & 1) != 0) break;
		//           if (*(char *)(lVar4 + 0x4a) == '\x03') {
		// code_r0x00a07990:
		//             (*pcVar10)();
		//           }
		//           else {
		// code_r0x00a078d8:
		//             (*pcVar10)(plVar1);
		//           }
		//         }
		//         if (*(char *)(lVar4 + 0x4a) == '\x03') {
		//           if (((*(short *)(lVar4 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(unaff_x22 + 0x18) == 0)) goto code_r0x00a078d8;
		//           if (plVar1 == (long *)0x0) goto code_r0x00a07990;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar8 = FUN_00536400(lVar4);
		//             FUN_0053647c(lVar4);
		//             uVar6 = FUN_004e9ad8();
		//             if ((uVar8 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar4 + 0x48);
		//               if ((uVar6 & 1) == 0) {
		//                 (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//               }
		//               else {
		//                 lVar4 = FUN_0053647c(lVar4);
		//                 lVar7 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                   uVar8 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == lVar4) {
		//                       puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x00a077d8;
		//                     }
		//                     uVar8 = uVar8 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//                 }
		//                 puVar3 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// code_r0x00a077d8:
		//                 (*(code *)*puVar3)(plVar1);
		//               }
		//             }
		//             else {
		//               if ((uVar6 & 1) == 0) {
		//                 uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar7 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                   uVar8 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == *(long *)(lVar4 + 0x18)) {
		//                       lVar7 = lVar7 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x00a07798;
		//                     }
		//                     uVar8 = uVar8 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//                 }
		//                 lVar7 = FUN_004ebb78(plVar1);
		// code_r0x00a07798:
		//                 uVar5 = *(undefined8 *)(lVar7 + 8);
		//               }
		//               puVar3 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//               (*(code *)*puVar3)(plVar1);
		//             }
		//           }
		//           goto code_r0x00a079a4;
		//         }
		//         if ((*(short *)(lVar4 + 0x48) == -1) ||
		//            (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x22 + 0x18) == 0)))) goto code_r0x00a07990;
		//       } while ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0));
		//       uVar8 = FUN_00536400(lVar4);
		//       FUN_0053647c(lVar4);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar8 & 1) != 0) {
		//         if ((uVar6 & 1) == 0) {
		//           uVar5 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x21;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar8 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(lVar4 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 + 0x128;
		//                 goto code_r0x00a07734;
		//               }
		//               uVar8 = uVar8 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78();
		// code_r0x00a07734:
		//           uVar5 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//         (*(code *)*puVar3)();
		//         goto code_r0x00a079a4;
		//       }
		//       unaff_x24 = (ulong)*(ushort *)(lVar4 + 0x48);
		//       if ((uVar6 & 1) == 0) {
		//         (**(code **)(*unaff_x21 + unaff_x24 * 0x10 + 0x128))();
		//         goto code_r0x00a079a4;
		//       }
		//       param_1 = FUN_0053647c(lVar4);
		//       in_x9 = *unaff_x21;
		//       in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//     } while (in_x10 == 0);
		//     in_x12 = *(long *)(in_x9 + 0xb0);
		//   } while( true );
		// }
	}

	// RVA: 0xA07630
	public override void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$Initialize @ 0xA07630
		// // void TargetController__Initialize (TargetController_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07630(long param_1)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong in_x11;
		//   int *piVar9;
		//   int *in_x12;
		//   long in_x13;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   ulong unaff_x24;
		//   code *pcVar10;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//
		//   do {
		//     if (in_x13 == param_1) {
		//       puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*in_x12 + (int)unaff_x24) * 0x10 + 0x128);
		//       goto code_r0x00a07770;
		//     }
		//     in_x11 = in_x11 + 1;
		//     in_x12 = in_x12 + 4;
		//     if (in_x10 <= in_x11) {
		//       do {
		//         puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07770:
		//         (*(code *)*puVar3)();
		// code_r0x00a079a4:
		//         do {
		//           while( true ) {
		//             unaff_x28 = unaff_x28 + 1;
		//             if (unaff_x28 == unaff_x27) {
		//               return;
		//             }
		//             lVar8 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//             plVar1 = *(long **)(lVar8 + 0x20);
		//             lVar4 = *(long *)(lVar8 + 0x28);
		//             pcVar10 = *(code **)(lVar8 + 0x10);
		//             if (*(short *)(lVar4 + 0x48) == -1) {
		//               FUN_005011d8(lVar4);
		//             }
		//             uVar6 = FUN_00536414(lVar4);
		//             if ((uVar6 & 1) != 0) break;
		//             if (*(char *)(lVar4 + 0x4a) == '\x03') {
		// code_r0x00a07990:
		//               (*pcVar10)();
		//             }
		//             else {
		// code_r0x00a078d8:
		//               (*pcVar10)(plVar1);
		//             }
		//           }
		//           if (*(char *)(lVar4 + 0x4a) == '\x03') {
		//             if (((*(short *)(lVar4 + 0x48) == -1) ||
		//                 ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//                (*(long *)(unaff_x22 + 0x18) == 0)) goto code_r0x00a078d8;
		//             if (plVar1 == (long *)0x0) goto code_r0x00a07990;
		//             if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//               uVar6 = FUN_00536400(lVar4);
		//               FUN_0053647c(lVar4);
		//               uVar7 = FUN_004e9ad8();
		//               if ((uVar6 & 1) == 0) {
		//                 uVar2 = *(ushort *)(lVar4 + 0x48);
		//                 if ((uVar7 & 1) == 0) {
		//                   (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//                 }
		//                 else {
		//                   lVar4 = FUN_0053647c(lVar4);
		//                   lVar8 = *plVar1;
		//                   if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                     uVar6 = 0;
		//                     piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                     do {
		//                       if (*(long *)(piVar9 + -2) == lVar4) {
		//                         puVar3 = (undefined8 *)
		//                                  (lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                         goto code_r0x00a077d8;
		//                       }
		//                       uVar6 = uVar6 + 1;
		//                       piVar9 = piVar9 + 4;
		//                     } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                   }
		//                   puVar3 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// code_r0x00a077d8:
		//                   (*(code *)*puVar3)(plVar1);
		//                 }
		//               }
		//               else {
		//                 if ((uVar7 & 1) == 0) {
		//                   uVar5 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130)
		//                   ;
		//                 }
		//                 else {
		//                   lVar8 = *plVar1;
		//                   if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                     uVar6 = 0;
		//                     piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                     do {
		//                       if (*(long *)(piVar9 + -2) == *(long *)(lVar4 + 0x18)) {
		//                         lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 +
		//                                 0x128;
		//                         goto code_r0x00a07798;
		//                       }
		//                       uVar6 = uVar6 + 1;
		//                       piVar9 = piVar9 + 4;
		//                     } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                   }
		//                   lVar8 = FUN_004ebb78(plVar1);
		// code_r0x00a07798:
		//                   uVar5 = *(undefined8 *)(lVar8 + 8);
		//                 }
		//                 puVar3 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//                 (*(code *)*puVar3)(plVar1);
		//               }
		//             }
		//             goto code_r0x00a079a4;
		//           }
		//           if ((*(short *)(lVar4 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(unaff_x22 + 0x18) == 0)))) goto code_r0x00a07990;
		//         } while ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0));
		//         uVar6 = FUN_00536400(lVar4);
		//         FUN_0053647c(lVar4);
		//         uVar7 = FUN_004e9ad8();
		//         if ((uVar6 & 1) != 0) {
		//           if ((uVar7 & 1) == 0) {
		//             uVar5 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar4 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar8 = *unaff_x21;
		//             if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == *(long *)(lVar4 + 0x18)) {
		//                   lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar4 + 0x48)) * 0x10 + 0x128;
		//                   goto code_r0x00a07734;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//             }
		//             lVar8 = FUN_004ebb78();
		// code_r0x00a07734:
		//             uVar5 = *(undefined8 *)(lVar8 + 8);
		//           }
		//           puVar3 = (undefined8 *)FUN_00501104(uVar5,lVar4);
		//           (*(code *)*puVar3)();
		//           goto code_r0x00a079a4;
		//         }
		//         unaff_x24 = (ulong)*(ushort *)(lVar4 + 0x48);
		//         if ((uVar7 & 1) == 0) {
		//           (**(code **)(*unaff_x21 + unaff_x24 * 0x10 + 0x128))();
		//           goto code_r0x00a079a4;
		//         }
		//         param_1 = FUN_0053647c(lVar4);
		//         in_x9 = *unaff_x21;
		//         in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//       } while (in_x10 == 0);
		//       in_x11 = 0;
		//       in_x12 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//     }
		//     in_x13 = *(long *)(in_x12 + -2);
		//   } while( true );
		// }
	}

	// RVA: 0xA077C0
	private void StartAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$StartAnim @ 0xA077C0
		// // void TargetController__StartAnim (TargetController_o* __this, const MethodInfo* method);
		//
		// void FUN_00a077c0(long *param_1)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   code *in_x9;
		//   int *piVar8;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *pcVar9;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//
		//   do {
		//     (*in_x9)(param_1);
		// code_r0x00a079a4:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return;
		//       }
		//       lVar7 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       param_1 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) == '\x03') {
		// code_r0x00a07990:
		//         (*pcVar9)();
		//       }
		//       else {
		// code_r0x00a078d8:
		//         (*pcVar9)(param_1);
		//       }
		//     }
		//     if (*(char *)(lVar2 + 0x4a) != '\x03') {
		//       if ((*(short *)(lVar2 + 0x48) == -1) ||
		//          (((param_1 != (long *)0x0 && ((*(byte *)(*param_1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x22 + 0x18) == 0)))) goto code_r0x00a07990;
		//       if ((param_1 == (long *)0x0) || ((*(byte *)(*param_1 + 0x109) & 1) == 0)) {
		//         uVar5 = FUN_00536400(lVar2);
		//         FUN_0053647c(lVar2);
		//         uVar6 = FUN_004e9ad8();
		//         if ((uVar5 & 1) == 0) {
		//           uVar1 = *(ushort *)(lVar2 + 0x48);
		//           if ((uVar6 & 1) == 0) {
		//             (**(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128))();
		//           }
		//           else {
		//             lVar2 = FUN_0053647c(lVar2);
		//             lVar7 = *unaff_x21;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == lVar2) {
		//                   puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto code_r0x00a07770;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar4 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07770:
		//             (*(code *)*puVar4)();
		//           }
		//         }
		//         else {
		//           if ((uVar6 & 1) == 0) {
		//             uVar3 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar7 = *unaff_x21;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                   lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//                   goto code_r0x00a07734;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             lVar7 = FUN_004ebb78();
		// code_r0x00a07734:
		//             uVar3 = *(undefined8 *)(lVar7 + 8);
		//           }
		//           puVar4 = (undefined8 *)FUN_00501104(uVar3,lVar2);
		//           (*(code *)*puVar4)();
		//         }
		//       }
		//       goto code_r0x00a079a4;
		//     }
		//     if (((*(short *)(lVar2 + 0x48) == -1) ||
		//         ((param_1 != (long *)0x0 && ((*(byte *)(*param_1 + 0x109) & 1) != 0)))) ||
		//        (*(long *)(unaff_x22 + 0x18) == 0)) goto code_r0x00a078d8;
		//     if (param_1 == (long *)0x0) goto code_r0x00a07990;
		//     if ((*(byte *)(*param_1 + 0x109) & 1) != 0) goto code_r0x00a079a4;
		//     uVar5 = FUN_00536400(lVar2);
		//     FUN_0053647c(lVar2);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) == 0) {
		//       uVar1 = *(ushort *)(lVar2 + 0x48);
		//       if ((uVar6 & 1) == 0) {
		//         (**(code **)(*param_1 + (ulong)uVar1 * 0x10 + 0x128))(param_1);
		//       }
		//       else {
		//         lVar2 = FUN_0053647c(lVar2);
		//         lVar7 = *param_1;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar2) {
		//               puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x00a077d8;
		//             }
		//             uVar5 = uVar5 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar4 = (undefined8 *)FUN_004ebb78(param_1,lVar2,(ulong)uVar1);
		// code_r0x00a077d8:
		//         (*(code *)*puVar4)(param_1);
		//       }
		//       goto code_r0x00a079a4;
		//     }
		//     if ((uVar6 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*param_1 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar7 = *param_1;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//             lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x00a07798;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       lVar7 = FUN_004ebb78(param_1);
		// code_r0x00a07798:
		//       uVar3 = *(undefined8 *)(lVar7 + 8);
		//     }
		//     puVar4 = (undefined8 *)FUN_00501104(uVar3,lVar2);
		//     in_x9 = (code *)*puVar4;
		//   } while( true );
		// }
	}

	// RVA: 0xA07848
	private void StopAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$StopAnim @ 0xA07848
		// // void TargetController__StopAnim (TargetController_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07848(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   code *unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//
		//   do {
		//     if ((*(byte *)(param_1 + 0x109) & 1) != 0) goto code_r0x00a078d8;
		//     do {
		//       if (*(long *)(unaff_x22 + 0x18) == 0) goto code_r0x00a078d8;
		//       if (unaff_x24 == (long *)0x0) goto code_r0x00a07990;
		//       if ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0) {
		//         uVar4 = FUN_00536400(unaff_x23);
		//         FUN_0053647c(unaff_x23);
		//         uVar5 = FUN_004e9ad8();
		//         if ((uVar4 & 1) == 0) {
		//           uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//           if ((uVar5 & 1) == 0) {
		//             (**(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x24);
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(unaff_x23);
		//             lVar7 = *unaff_x24;
		//             if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == lVar6) {
		//                   puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                   goto code_r0x00a077d8;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//             }
		//             puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x00a077d8:
		//             (*(code *)*puVar3)(unaff_x24);
		//           }
		//         }
		//         else {
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(undefined8 *)
		//                      (*unaff_x24 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar6 = *unaff_x24;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                   lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                           0x128;
		//                   goto code_r0x00a07798;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar8 = piVar8 + 4;
		//               } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x00a07798:
		//             uVar2 = *(undefined8 *)(lVar6 + 8);
		//           }
		//           puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//           (*(code *)*puVar3)(unaff_x24);
		//         }
		//       }
		// code_r0x00a079a4:
		//       while( true ) {
		//         unaff_x28 = unaff_x28 + 1;
		//         if (unaff_x28 == unaff_x27) {
		//           return;
		//         }
		//         lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//         unaff_x24 = *(long **)(lVar6 + 0x20);
		//         unaff_x23 = *(long *)(lVar6 + 0x28);
		//         unaff_x25 = *(code **)(lVar6 + 0x10);
		//         if (*(short *)(unaff_x23 + 0x48) == -1) {
		//           FUN_005011d8(unaff_x23);
		//         }
		//         uVar4 = FUN_00536414(unaff_x23);
		//         if ((uVar4 & 1) != 0) break;
		//         if (*(char *)(unaff_x23 + 0x4a) == '\x03') goto code_r0x00a07990;
		// code_r0x00a078d8:
		//         (*unaff_x25)(unaff_x24);
		//       }
		//       if (*(char *)(unaff_x23 + 0x4a) != '\x03') {
		//         if ((*(short *)(unaff_x23 + 0x48) == -1) ||
		//            (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x22 + 0x18) == 0)))) {
		// code_r0x00a07990:
		//           (*unaff_x25)();
		//         }
		//         else if ((unaff_x24 == (long *)0x0) || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) {
		//           uVar4 = FUN_00536400(unaff_x23);
		//           FUN_0053647c(unaff_x23);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//             if ((uVar5 & 1) == 0) {
		//               (**(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128))();
		//             }
		//             else {
		//               lVar6 = FUN_0053647c(unaff_x23);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00a07770;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07770:
		//               (*(code *)*puVar3)();
		//             }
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
		//                 piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a07734;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78();
		// code_r0x00a07734:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//             (*(code *)*puVar3)();
		//           }
		//         }
		//         goto code_r0x00a079a4;
		//       }
		//       if (*(short *)(unaff_x23 + 0x48) == -1) goto code_r0x00a078d8;
		//     } while (unaff_x24 == (long *)0x0);
		//     param_1 = *unaff_x24;
		//   } while( true );
		// }
	}

	// RVA: 0xA07758
	private void Show(bool visible) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$Show @ 0xA07758
		// // void TargetController__Show (TargetController_o* __this, bool visible, const MethodInfo* method);
		//
		// void FUN_00a07758(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   code *in_x9;
		//   int *piVar9;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *pcVar10;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//
		//   do {
		//     (*in_x9)();
		// code_r0x00a079a4:
		//     do {
		//       while( true ) {
		//         unaff_x28 = unaff_x28 + 1;
		//         if (unaff_x28 == unaff_x27) {
		//           return;
		//         }
		//         lVar8 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar8 + 0x20);
		//         lVar3 = *(long *)(lVar8 + 0x28);
		//         pcVar10 = *(code **)(lVar8 + 0x10);
		//         if (*(short *)(lVar3 + 0x48) == -1) {
		//           FUN_005011d8(lVar3);
		//         }
		//         uVar6 = FUN_00536414(lVar3);
		//         if ((uVar6 & 1) != 0) break;
		//         if (*(char *)(lVar3 + 0x4a) == '\x03') {
		// code_r0x00a07990:
		//           (*pcVar10)();
		//         }
		//         else {
		// code_r0x00a078d8:
		//           (*pcVar10)(plVar1);
		//         }
		//       }
		//       if (*(char *)(lVar3 + 0x4a) == '\x03') {
		//         if (((*(short *)(lVar3 + 0x48) == -1) ||
		//             ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//            (*(long *)(unaff_x22 + 0x18) == 0)) goto code_r0x00a078d8;
		//         if (plVar1 == (long *)0x0) goto code_r0x00a07990;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//           uVar6 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar7 = FUN_004e9ad8();
		//           if ((uVar6 & 1) == 0) {
		//             uVar2 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar7 & 1) == 0) {
		//               (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//             }
		//             else {
		//               lVar3 = FUN_0053647c(lVar3);
		//               lVar8 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar3) {
		//                     puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                     goto code_r0x00a077d8;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x00a077d8:
		//               (*(code *)*puVar5)(plVar1);
		//             }
		//           }
		//           else {
		//             if ((uVar7 & 1) == 0) {
		//               uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar8 = *plVar1;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a07798;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               lVar8 = FUN_004ebb78(plVar1);
		// code_r0x00a07798:
		//               uVar4 = *(undefined8 *)(lVar8 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//             (*(code *)*puVar5)(plVar1);
		//           }
		//         }
		//         goto code_r0x00a079a4;
		//       }
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x22 + 0x18) == 0)))) goto code_r0x00a07990;
		//     } while ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0));
		//     uVar6 = FUN_00536400(lVar3);
		//     FUN_0053647c(lVar3);
		//     uVar7 = FUN_004e9ad8();
		//     if ((uVar6 & 1) == 0) {
		//       uVar2 = *(ushort *)(lVar3 + 0x48);
		//       if ((uVar7 & 1) == 0) {
		//         (**(code **)(*unaff_x21 + (ulong)uVar2 * 0x10 + 0x128))();
		//       }
		//       else {
		//         lVar3 = FUN_0053647c(lVar3);
		//         lVar8 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar3) {
		//               puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//               goto code_r0x00a07770;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07770:
		//         (*(code *)*puVar5)();
		//       }
		//       goto code_r0x00a079a4;
		//     }
		//     if ((uVar7 & 1) == 0) {
		//       uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar8 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar6 = 0;
		//         piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//             lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x00a07734;
		//           }
		//           uVar6 = uVar6 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       lVar8 = FUN_004ebb78();
		// code_r0x00a07734:
		//       uVar4 = *(undefined8 *)(lVar8 + 8);
		//     }
		//     puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//     in_x9 = (code *)*puVar5;
		//   } while( true );
		// }
	}

	// RVA: 0xA07878
	private void OnTriggerEnter(Collider other) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$OnTriggerEnter @ 0xA07878
		// // void TargetController__OnTriggerEnter (TargetController_o* __this, UnityEngine_Collider_o* other, const MethodInfo* method);
		//
		// void FUN_00a07878(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   code *pcVar9;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//
		//   do {
		//     FUN_0053647c(param_1);
		//     uVar4 = FUN_004e9ad8();
		//     if ((unaff_x25 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x23 + 0x48);
		//       if ((uVar4 & 1) == 0) {
		//         (**(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x24);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(unaff_x23);
		//         lVar7 = *unaff_x24;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x00a077d8;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x00a077d8:
		//         (*(code *)*puVar3)(unaff_x24);
		//       }
		//     }
		//     else {
		//       if ((uVar4 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x23 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x24;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x23 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x23 + 0x48)) * 0x10 + 0x128;
		//               goto code_r0x00a07798;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x00a07798:
		//         uVar2 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x23);
		//       (*(code *)*puVar3)(unaff_x24);
		//     }
		// code_r0x00a079a4:
		//     do {
		//       while( true ) {
		//         unaff_x28 = unaff_x28 + 1;
		//         if (unaff_x28 == unaff_x27) {
		//           return;
		//         }
		//         lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//         unaff_x24 = *(long **)(lVar6 + 0x20);
		//         param_1 = *(long *)(lVar6 + 0x28);
		//         pcVar9 = *(code **)(lVar6 + 0x10);
		//         if (*(short *)(param_1 + 0x48) == -1) {
		//           FUN_005011d8(param_1);
		//         }
		//         uVar4 = FUN_00536414(param_1);
		//         if ((uVar4 & 1) != 0) break;
		//         if (*(char *)(param_1 + 0x4a) == '\x03') {
		// code_r0x00a07990:
		//           (*pcVar9)();
		//         }
		//         else {
		// code_r0x00a078d8:
		//           (*pcVar9)(unaff_x24);
		//         }
		//       }
		//       if (*(char *)(param_1 + 0x4a) != '\x03') {
		//         if ((*(short *)(param_1 + 0x48) == -1) ||
		//            (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//             (*(long *)(unaff_x22 + 0x18) == 0)))) goto code_r0x00a07990;
		//         if ((unaff_x24 == (long *)0x0) || ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0)) {
		//           uVar4 = FUN_00536400(param_1);
		//           FUN_0053647c(param_1);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(param_1 + 0x48);
		//             if ((uVar5 & 1) == 0) {
		//               (**(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128))();
		//             }
		//             else {
		//               lVar6 = FUN_0053647c(param_1);
		//               lVar7 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00a07770;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a07770:
		//               (*(code *)*puVar3)();
		//             }
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x21 + (ulong)*(ushort *)(param_1 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar8 + -2) == *(long *)(param_1 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(param_1 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a07734;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar8 = piVar8 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78();
		// code_r0x00a07734:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,param_1);
		//             (*(code *)*puVar3)();
		//           }
		//         }
		//         goto code_r0x00a079a4;
		//       }
		//       if (((*(short *)(param_1 + 0x48) == -1) ||
		//           ((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)))) ||
		//          (*(long *)(unaff_x22 + 0x18) == 0)) goto code_r0x00a078d8;
		//       if (unaff_x24 == (long *)0x0) goto code_r0x00a07990;
		//     } while ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0);
		//     uVar4 = FUN_00536400(param_1);
		//     unaff_x25 = uVar4 & 0xffffffff;
		//     unaff_x23 = param_1;
		//   } while( true );
		// }
	}

	// RVA: 0xA07B2C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] TargetController$$.ctor @ 0xA07B2C
		// // void TargetController___ctor (TargetController_o* __this, const MethodInfo* method);
		//
		// void FUN_00a07b2c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined4 unaff_w22;
		//
		//   puVar1 = (undefined8 *)FUN_004ebb78(param_2,param_1,unaff_w22);
		//                     /* WARNING: Could not recover jumptable at 0x00a07adc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}
}
