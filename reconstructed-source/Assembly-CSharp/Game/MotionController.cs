// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3867 | Namespace: (global) | Type: MotionController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class MotionController : BaseObject
{
	// Fields
	[HideInInspector]
	public Transform pivotObj; // 0x58
	private float _fullVel; // 0x60
	private float _acceleration; // 0x64
	private float _deceleration; // 0x68
	private float _mbDistance; // 0x6C
	private Vector2 _mbPosition; // 0x70
	private Vector2 _mbLastDirection; // 0x78
	private bool _isMoving; // 0x80
	private Vector2 _goTarget; // 0x84
	private Vector2 _goDirection; // 0x8C
	private float _deltaVel; // 0x94
	private float _maxVelLimit; // 0x98
	private float _minVelLimit; // 0x9C
	private float _slowDistance; // 0xA0

	// Properties
	public bool isMoving { get; }
	public Vector2 goPoint { get; }
	public Vector2 goDirection { get; }
	public float speed { get; set; }
	public float maxSpeed { get; }
	public Vector2 pivotPosition2d { get; }

	// Methods

	// RVA: 0x9F4D6C
	public bool get_isMoving() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$get_isMoving @ 0x9F4D6C
		// // bool MotionController__get_isMoving (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4d6c(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   ulong unaff_x19;
		//   code *pcVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x28;
		//   undefined8 *puStack0000000000000010;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d6c:
		//   param_1 = param_1 + (unaff_x19 & 0xffffffff) * 0x10;
		//   puStack0000000000000010 = *(undefined8 **)(param_1 + 0x130);
		//   (**(code **)(param_1 + 0x128))(unaff_x28);
		// code_r0x009f4f18:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       unaff_x28 = *(long **)(lVar6 + 0x20);
		//       puVar2 = *(undefined8 **)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(puVar2 + 9) == -1) {
		//         FUN_005011d8(puVar2);
		//       }
		//       uVar4 = FUN_00536414(puVar2);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)((long)puVar2 + 0x4a) == '\t') {
		// code_r0x009f4ed4:
		//         puVar2 = puStack0000000000000010;
		//       }
		// code_r0x009f4f14:
		//       puStack0000000000000010 = puVar2;
		//       (*pcVar9)();
		//     }
		//     if ((*(short *)(puVar2 + 9) == -1) ||
		//        (((unaff_x28 != (long *)0x0 && ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000020 + 0x18) == 0)))) goto code_r0x009f4f14;
		//     if (unaff_x28 == (long *)0x0) goto code_r0x009f4ed4;
		//   } while ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0);
		//   uVar4 = FUN_00536400(puVar2);
		//   FUN_0053647c(puVar2);
		//   uVar5 = FUN_004e9ad8();
		//   if ((uVar4 & 1) == 0) {
		//     uVar1 = *(ushort *)(puVar2 + 9);
		//     unaff_x19 = (ulong)uVar1;
		//     if ((uVar5 & 1) == 0) goto code_r0x009f4d60;
		//     lVar6 = FUN_0053647c(puVar2);
		//     lVar7 = *unaff_x28;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == lVar6) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(unaff_x28,lVar6,unaff_x19);
		// code_r0x009f4dcc:
		//     pcVar9 = (code *)*puVar2;
		//     puStack0000000000000010 = (undefined8 *)puVar2[1];
		//   }
		//   else {
		//     if ((uVar5 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(puVar2 + 9) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *unaff_x28;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == puVar2[3]) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar2 + 9)) * 0x10 + 0x128;
		//             goto code_r0x009f4da4;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78(unaff_x28);
		// code_r0x009f4da4:
		//       uVar3 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puStack0000000000000010 = (undefined8 *)FUN_00501104(uVar3,puVar2);
		//     pcVar9 = (code *)*puStack0000000000000010;
		//   }
		//   (*pcVar9)(unaff_x28);
		//   goto code_r0x009f4f18;
		// code_r0x009f4d60:
		//   param_1 = *unaff_x28;
		//   goto code_r0x009f4d6c;
		// }
	}

	// RVA: 0x9F4D74
	public Vector2 get_goPoint() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$get_goPoint @ 0x9F4D74
		// // UnityEngine_Vector2_o MotionController__get_goPoint (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4d74(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   code *pcVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x28;
		//   undefined8 *puStack0000000000000010;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d74:
		//   puStack0000000000000010 = *(undefined8 **)(param_1 + 0x130);
		//   (**(code **)(param_1 + 0x128))(unaff_x28);
		// code_r0x009f4f18:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       unaff_x28 = *(long **)(lVar6 + 0x20);
		//       puVar2 = *(undefined8 **)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(puVar2 + 9) == -1) {
		//         FUN_005011d8(puVar2);
		//       }
		//       uVar4 = FUN_00536414(puVar2);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)((long)puVar2 + 0x4a) == '\t') {
		// code_r0x009f4ed4:
		//         puVar2 = puStack0000000000000010;
		//       }
		// code_r0x009f4f14:
		//       puStack0000000000000010 = puVar2;
		//       (*pcVar9)();
		//     }
		//     if ((*(short *)(puVar2 + 9) == -1) ||
		//        (((unaff_x28 != (long *)0x0 && ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000020 + 0x18) == 0)))) goto code_r0x009f4f14;
		//     if (unaff_x28 == (long *)0x0) goto code_r0x009f4ed4;
		//   } while ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0);
		//   uVar4 = FUN_00536400(puVar2);
		//   FUN_0053647c(puVar2);
		//   uVar5 = FUN_004e9ad8();
		//   if ((uVar4 & 1) == 0) {
		//     uVar1 = *(ushort *)(puVar2 + 9);
		//     if ((uVar5 & 1) == 0) goto code_r0x009f4d60;
		//     lVar6 = FUN_0053647c(puVar2);
		//     lVar7 = *unaff_x28;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == lVar6) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(unaff_x28,lVar6,(ulong)uVar1);
		// code_r0x009f4dcc:
		//     pcVar9 = (code *)*puVar2;
		//     puStack0000000000000010 = (undefined8 *)puVar2[1];
		//   }
		//   else {
		//     if ((uVar5 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(puVar2 + 9) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *unaff_x28;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == puVar2[3]) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar2 + 9)) * 0x10 + 0x128;
		//             goto code_r0x009f4da4;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78(unaff_x28);
		// code_r0x009f4da4:
		//       uVar3 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puStack0000000000000010 = (undefined8 *)FUN_00501104(uVar3,puVar2);
		//     pcVar9 = (code *)*puStack0000000000000010;
		//   }
		//   (*pcVar9)(unaff_x28);
		//   goto code_r0x009f4f18;
		// code_r0x009f4d60:
		//   param_1 = *unaff_x28 + (ulong)uVar1 * 0x10;
		//   goto code_r0x009f4d74;
		// }
	}

	// RVA: 0x9F4D7C
	public Vector2 get_goDirection() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$get_goDirection @ 0x9F4D7C
		// // UnityEngine_Vector2_o MotionController__get_goDirection (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4d7c(undefined8 *param_1,long *param_2)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *in_x9;
		//   int *piVar8;
		//   code *pcVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   undefined8 *puStack0000000000000010;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d7c:
		//   puStack0000000000000010 = param_1;
		//   (*in_x9)(param_2);
		// code_r0x009f4f18:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       param_2 = *(long **)(lVar6 + 0x20);
		//       puVar2 = *(undefined8 **)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(puVar2 + 9) == -1) {
		//         FUN_005011d8(puVar2);
		//       }
		//       uVar4 = FUN_00536414(puVar2);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)((long)puVar2 + 0x4a) == '\t') {
		// code_r0x009f4ed4:
		//         puVar2 = puStack0000000000000010;
		//       }
		// code_r0x009f4f14:
		//       puStack0000000000000010 = puVar2;
		//       (*pcVar9)();
		//     }
		//     if ((*(short *)(puVar2 + 9) == -1) ||
		//        (((param_2 != (long *)0x0 && ((*(byte *)(*param_2 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000020 + 0x18) == 0)))) goto code_r0x009f4f14;
		//     if (param_2 == (long *)0x0) goto code_r0x009f4ed4;
		//   } while ((*(byte *)(*param_2 + 0x109) & 1) != 0);
		//   uVar4 = FUN_00536400(puVar2);
		//   FUN_0053647c(puVar2);
		//   uVar5 = FUN_004e9ad8();
		//   if ((uVar4 & 1) == 0) {
		//     uVar1 = *(ushort *)(puVar2 + 9);
		//     if ((uVar5 & 1) == 0) goto code_r0x009f4d60;
		//     lVar6 = FUN_0053647c(puVar2);
		//     lVar7 = *param_2;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == lVar6) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(param_2,lVar6,(ulong)uVar1);
		// code_r0x009f4dcc:
		//     pcVar9 = (code *)*puVar2;
		//     puStack0000000000000010 = (undefined8 *)puVar2[1];
		//   }
		//   else {
		//     if ((uVar5 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(puVar2 + 9) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *param_2;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == puVar2[3]) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar2 + 9)) * 0x10 + 0x128;
		//             goto code_r0x009f4da4;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78(param_2);
		// code_r0x009f4da4:
		//       uVar3 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puStack0000000000000010 = (undefined8 *)FUN_00501104(uVar3,puVar2);
		//     pcVar9 = (code *)*puStack0000000000000010;
		//   }
		//   (*pcVar9)(param_2);
		//   goto code_r0x009f4f18;
		// code_r0x009f4d60:
		//   lVar6 = *param_2 + (ulong)uVar1 * 0x10;
		//   in_x9 = *(code **)(lVar6 + 0x128);
		//   param_1 = *(undefined8 **)(lVar6 + 0x130);
		//   goto code_r0x009f4d7c;
		// }
	}

	// RVA: 0x9F4D84
	public float get_speed() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$get_speed @ 0x9F4D84
		// // float MotionController__get_speed (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4d84(undefined8 *param_1,long *param_2)
		//
		// {
		//   ushort uVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *in_x9;
		//   int *piVar8;
		//   code *pcVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   undefined8 *puStack0000000000000010;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d84:
		//   puStack0000000000000010 = param_1;
		//   (*in_x9)(param_2);
		// code_r0x009f4f18:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       param_2 = *(long **)(lVar6 + 0x20);
		//       puVar2 = *(undefined8 **)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(puVar2 + 9) == -1) {
		//         FUN_005011d8(puVar2);
		//       }
		//       uVar4 = FUN_00536414(puVar2);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)((long)puVar2 + 0x4a) == '\t') {
		// code_r0x009f4ed4:
		//         puVar2 = puStack0000000000000010;
		//       }
		// code_r0x009f4f14:
		//       puStack0000000000000010 = puVar2;
		//       (*pcVar9)();
		//     }
		//     if ((*(short *)(puVar2 + 9) == -1) ||
		//        (((param_2 != (long *)0x0 && ((*(byte *)(*param_2 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000020 + 0x18) == 0)))) goto code_r0x009f4f14;
		//     if (param_2 == (long *)0x0) goto code_r0x009f4ed4;
		//   } while ((*(byte *)(*param_2 + 0x109) & 1) != 0);
		//   uVar4 = FUN_00536400(puVar2);
		//   FUN_0053647c(puVar2);
		//   uVar5 = FUN_004e9ad8();
		//   if ((uVar4 & 1) == 0) {
		//     uVar1 = *(ushort *)(puVar2 + 9);
		//     if ((uVar5 & 1) == 0) goto code_r0x009f4d60;
		//     lVar6 = FUN_0053647c(puVar2);
		//     lVar7 = *param_2;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == lVar6) {
		//           puVar2 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(param_2,lVar6,(ulong)uVar1);
		// code_r0x009f4dcc:
		//     pcVar9 = (code *)*puVar2;
		//     puStack0000000000000010 = (undefined8 *)puVar2[1];
		//   }
		//   else {
		//     if ((uVar5 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(puVar2 + 9) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *param_2;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar4 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == puVar2[3]) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar2 + 9)) * 0x10 + 0x128;
		//             goto code_r0x009f4da4;
		//           }
		//           uVar4 = uVar4 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78(param_2);
		// code_r0x009f4da4:
		//       uVar3 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puStack0000000000000010 = (undefined8 *)FUN_00501104(uVar3,puVar2);
		//     pcVar9 = (code *)*puStack0000000000000010;
		//   }
		//   (*pcVar9)(param_2);
		//   goto code_r0x009f4f18;
		// code_r0x009f4d60:
		//   lVar6 = *param_2 + (ulong)uVar1 * 0x10;
		//   in_x9 = *(code **)(lVar6 + 0x128);
		//   param_1 = *(undefined8 **)(lVar6 + 0x130);
		//   goto code_r0x009f4d84;
		// }
	}

	// RVA: 0x9F4D8C
	public void set_speed(float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$set_speed @ 0x9F4D8C
		// // void MotionController__set_speed (MotionController_o* __this, float value, const MethodInfo* method);
		//
		// void FUN_009f4d8c(long *param_1)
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
		//   code *pcVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d8c:
		//   (*in_x9)(param_1);
		// code_r0x009f4f18:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar7 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       param_1 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if (((((uVar5 & 1) != 0) && (*(short *)(lVar2 + 0x48) != -1)) &&
		//           ((param_1 == (long *)0x0 || ((*(byte *)(*param_1 + 0x109) & 1) == 0)))) &&
		//          ((*(long *)(in_stack_00000020 + 0x18) != 0 && (param_1 != (long *)0x0)))) break;
		//       (*pcVar9)();
		//     }
		//   } while ((*(byte *)(*param_1 + 0x109) & 1) != 0);
		//   uVar5 = FUN_00536400(lVar2);
		//   FUN_0053647c(lVar2);
		//   uVar6 = FUN_004e9ad8();
		//   if ((uVar5 & 1) == 0) {
		//     uVar1 = *(ushort *)(lVar2 + 0x48);
		//     if ((uVar6 & 1) == 0) goto code_r0x009f4d60;
		//     lVar2 = FUN_0053647c(lVar2);
		//     lVar7 = *param_1;
		//     if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar8 + -2) == lVar2) {
		//           puVar4 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar5 = uVar5 + 1;
		//         piVar8 = piVar8 + 4;
		//       } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//     }
		//     puVar4 = (undefined8 *)FUN_004ebb78(param_1,lVar2,(ulong)uVar1);
		// code_r0x009f4dcc:
		//     pcVar9 = (code *)*puVar4;
		//   }
		//   else {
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
		//             goto code_r0x009f4da4;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       lVar7 = FUN_004ebb78(param_1);
		// code_r0x009f4da4:
		//       uVar3 = *(undefined8 *)(lVar7 + 8);
		//     }
		//     puVar4 = (undefined8 *)FUN_00501104(uVar3,lVar2);
		//     pcVar9 = (code *)*puVar4;
		//   }
		//   (*pcVar9)(param_1);
		//   goto code_r0x009f4f18;
		// code_r0x009f4d60:
		//   in_x9 = *(code **)(*param_1 + (ulong)uVar1 * 0x10 + 0x128);
		//   goto code_r0x009f4d8c;
		// }
	}

	// RVA: 0x9F4D94
	public float get_maxSpeed() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$get_maxSpeed @ 0x9F4D94
		// // float MotionController__get_maxSpeed (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4d94(long param_1,undefined8 param_2,undefined8 param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   code *pcVar6;
		//   long lVar7;
		//   long lVar8;
		//   int *in_x11;
		//   int *piVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x27;
		//   long *unaff_x28;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d94:
		//   lVar7 = param_1 + (ulong)(*in_x11 + param_4) * 0x10 + 0x128;
		// code_r0x009f4da4:
		//   uVar2 = *(undefined8 *)(lVar7 + 8);
		// code_r0x009f4da8:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x27);
		//   pcVar6 = (code *)*puVar3;
		//   do {
		//     (*pcVar6)(unaff_x28);
		//     while( true ) {
		//       do {
		//         while( true ) {
		//           unaff_x23 = unaff_x23 + 1;
		//           if (unaff_x23 == unaff_x22) {
		//             return;
		//           }
		//           lVar7 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//           unaff_x28 = *(long **)(lVar7 + 0x20);
		//           unaff_x27 = *(long *)(lVar7 + 0x28);
		//           pcVar6 = *(code **)(lVar7 + 0x10);
		//           if (*(short *)(unaff_x27 + 0x48) == -1) {
		//             FUN_005011d8(unaff_x27);
		//           }
		//           uVar4 = FUN_00536414(unaff_x27);
		//           if (((((uVar4 & 1) != 0) && (*(short *)(unaff_x27 + 0x48) != -1)) &&
		//               ((unaff_x28 == (long *)0x0 || ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0)))) &&
		//              ((*(long *)(in_stack_00000020 + 0x18) != 0 && (unaff_x28 != (long *)0x0)))) break;
		//           (*pcVar6)();
		//         }
		//       } while ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0);
		//       uVar4 = FUN_00536400(unaff_x27);
		//       FUN_0053647c(unaff_x27);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) != 0) {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(unaff_x27 + 0x48) * 0x10 + 0x130);
		//           goto code_r0x009f4da8;
		//         }
		//         param_1 = *unaff_x28;
		//         param_4 = (uint)*(ushort *)(unaff_x27 + 0x48);
		//         if ((ulong)*(ushort *)(param_1 + 0x11e) == 0) goto code_r0x009f4ebc;
		//         uVar4 = 0;
		//         in_x11 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//         goto code_r0x009f4ea0;
		//       }
		//       uVar1 = *(ushort *)(unaff_x27 + 0x48);
		//       if ((uVar5 & 1) != 0) break;
		//       (**(code **)(*unaff_x28 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x28);
		//     }
		//     lVar7 = FUN_0053647c(unaff_x27);
		//     lVar8 = *unaff_x28;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar9 + -2) == lVar7) {
		//           puVar3 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar9 = piVar9 + 4;
		//       } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(unaff_x28,lVar7,(ulong)uVar1);
		// code_r0x009f4dcc:
		//     pcVar6 = (code *)*puVar3;
		//   } while( true );
		// code_r0x009f4ea0:
		//   do {
		//     if (*(long *)(in_x11 + -2) == *(long *)(unaff_x27 + 0x18)) goto code_r0x009f4d94;
		//     uVar4 = uVar4 + 1;
		//     in_x11 = in_x11 + 4;
		//   } while (uVar4 < *(ushort *)(param_1 + 0x11e));
		// code_r0x009f4ebc:
		//   lVar7 = FUN_004ebb78(unaff_x28);
		//   goto code_r0x009f4da4;
		// }
	}

	// RVA: 0x9F4D9C
	public Vector2 get_pivotPosition2d() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$get_pivotPosition2d @ 0x9F4D9C
		// // UnityEngine_Vector2_o MotionController__get_pivotPosition2d (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4d9c(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   code *pcVar6;
		//   long lVar7;
		//   uint in_w9;
		//   long lVar8;
		//   int *piVar9;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x27;
		//   long *unaff_x28;
		//   long in_stack_00000020;
		//
		// code_r0x009f4d9c:
		//   lVar7 = param_1 + (ulong)in_w9 * 0x10 + 0x128;
		// code_r0x009f4da4:
		//   uVar2 = *(undefined8 *)(lVar7 + 8);
		// code_r0x009f4da8:
		//   puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x27);
		//   pcVar6 = (code *)*puVar3;
		//   do {
		//     (*pcVar6)(unaff_x28);
		//     while( true ) {
		//       do {
		//         while( true ) {
		//           unaff_x23 = unaff_x23 + 1;
		//           if (unaff_x23 == unaff_x22) {
		//             return;
		//           }
		//           lVar7 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//           unaff_x28 = *(long **)(lVar7 + 0x20);
		//           unaff_x27 = *(long *)(lVar7 + 0x28);
		//           pcVar6 = *(code **)(lVar7 + 0x10);
		//           if (*(short *)(unaff_x27 + 0x48) == -1) {
		//             FUN_005011d8(unaff_x27);
		//           }
		//           uVar4 = FUN_00536414(unaff_x27);
		//           if (((((uVar4 & 1) != 0) && (*(short *)(unaff_x27 + 0x48) != -1)) &&
		//               ((unaff_x28 == (long *)0x0 || ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0)))) &&
		//              ((*(long *)(in_stack_00000020 + 0x18) != 0 && (unaff_x28 != (long *)0x0)))) break;
		//           (*pcVar6)();
		//         }
		//       } while ((*(byte *)(*unaff_x28 + 0x109) & 1) != 0);
		//       uVar4 = FUN_00536400(unaff_x27);
		//       FUN_0053647c(unaff_x27);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) != 0) {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(unaff_x27 + 0x48) * 0x10 + 0x130);
		//           goto code_r0x009f4da8;
		//         }
		//         param_1 = *unaff_x28;
		//         if ((ulong)*(ushort *)(param_1 + 0x11e) == 0) goto code_r0x009f4ebc;
		//         uVar4 = 0;
		//         piVar9 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		//         goto code_r0x009f4ea0;
		//       }
		//       uVar1 = *(ushort *)(unaff_x27 + 0x48);
		//       if ((uVar5 & 1) != 0) break;
		//       (**(code **)(*unaff_x28 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x28);
		//     }
		//     lVar7 = FUN_0053647c(unaff_x27);
		//     lVar8 = *unaff_x28;
		//     if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//       uVar4 = 0;
		//       piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar9 + -2) == lVar7) {
		//           puVar3 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//           goto code_r0x009f4dcc;
		//         }
		//         uVar4 = uVar4 + 1;
		//         piVar9 = piVar9 + 4;
		//       } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//     }
		//     puVar3 = (undefined8 *)FUN_004ebb78(unaff_x28,lVar7,(ulong)uVar1);
		// code_r0x009f4dcc:
		//     pcVar6 = (code *)*puVar3;
		//   } while( true );
		//   while( true ) {
		//     uVar4 = uVar4 + 1;
		//     piVar9 = piVar9 + 4;
		//     if (*(ushort *)(param_1 + 0x11e) <= uVar4) break;
		// code_r0x009f4ea0:
		//     if (*(long *)(piVar9 + -2) == *(long *)(unaff_x27 + 0x18)) {
		//       in_w9 = *piVar9 + (uint)*(ushort *)(unaff_x27 + 0x48);
		//       goto code_r0x009f4d9c;
		//     }
		//   }
		// code_r0x009f4ebc:
		//   lVar7 = FUN_004ebb78(unaff_x28);
		//   goto code_r0x009f4da4;
		// }
	}

	// RVA: 0x9F4E44
	public void SetupMotor(float fullVel, float acceleration, float deceleration) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$SetupMotor @ 0x9F4E44
		// // void MotionController__SetupMotor (MotionController_o* __this, float fullVel, float acceleration, float deceleration, const MethodInfo* method);
		//
		// void FUN_009f4e44(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   code *pcVar6;
		//   long lVar7;
		//   long lVar8;
		//   int *piVar9;
		//   code *unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x27;
		//   long *unaff_x28;
		//   long in_stack_00000020;
		//
		//   do {
		//     if (*(long *)(in_stack_00000020 + 0x18) == 0) goto code_r0x009f4f14;
		//     if (unaff_x28 == (long *)0x0) goto code_r0x009f4f14;
		//     if ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0) {
		//       uVar4 = FUN_00536400(unaff_x27);
		//       FUN_0053647c(unaff_x27);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x27 + 0x48);
		//         if ((uVar5 & 1) == 0) {
		//           (**(code **)(*unaff_x28 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x28);
		//           goto code_r0x009f4f18;
		//         }
		//         lVar7 = FUN_0053647c(unaff_x27);
		//         lVar8 = *unaff_x28;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar7) {
		//               puVar3 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x009f4dcc;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x28,lVar7,(ulong)uVar1);
		// code_r0x009f4dcc:
		//         pcVar6 = (code *)*puVar3;
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(unaff_x27 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x28;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(unaff_x27 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x27 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto code_r0x009f4da4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x28);
		// code_r0x009f4da4:
		//           uVar2 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x27);
		//         pcVar6 = (code *)*puVar3;
		//       }
		//       (*pcVar6)(unaff_x28);
		//     }
		// code_r0x009f4f18:
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar7 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       unaff_x28 = *(long **)(lVar7 + 0x20);
		//       unaff_x27 = *(long *)(lVar7 + 0x28);
		//       unaff_x19 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x27 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x27);
		//       }
		//       uVar4 = FUN_00536414(unaff_x27);
		//       if ((((uVar4 & 1) != 0) && (*(short *)(unaff_x27 + 0x48) != -1)) &&
		//          ((unaff_x28 == (long *)0x0 || ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0)))) break;
		// code_r0x009f4f14:
		//       (*unaff_x19)();
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x9F4E50
	public void Go(Vector2 target, float slowDistance, float minVelRatio, float maxVelRatio, float firstVelRatio = -1) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$Go @ 0x9F4E50
		// // void MotionController__Go (MotionController_o* __this, UnityEngine_Vector2_o target, float slowDistance, float minVelRatio, float maxVelRatio, float firstVelRatio, const MethodInfo* method);
		//
		// void FUN_009f4e50(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   code *pcVar6;
		//   long lVar7;
		//   long lVar8;
		//   int *piVar9;
		//   code *unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long unaff_x27;
		//   long *unaff_x28;
		//   long in_stack_00000020;
		//
		//   do {
		//     if (unaff_x28 == (long *)0x0) goto code_r0x009f4f14;
		//     if ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0) {
		//       uVar4 = FUN_00536400(unaff_x27);
		//       FUN_0053647c(unaff_x27);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x27 + 0x48);
		//         if ((uVar5 & 1) == 0) {
		//           (**(code **)(*unaff_x28 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x28);
		//           goto code_r0x009f4f18;
		//         }
		//         lVar7 = FUN_0053647c(unaff_x27);
		//         lVar8 = *unaff_x28;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar7) {
		//               puVar3 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x009f4dcc;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x28,lVar7,(ulong)uVar1);
		// code_r0x009f4dcc:
		//         pcVar6 = (code *)*puVar3;
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x28 + (ulong)*(ushort *)(unaff_x27 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *unaff_x28;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(unaff_x27 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x27 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto code_r0x009f4da4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(unaff_x28);
		// code_r0x009f4da4:
		//           uVar2 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x27);
		//         pcVar6 = (code *)*puVar3;
		//       }
		//       (*pcVar6)(unaff_x28);
		//     }
		// code_r0x009f4f18:
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x22) {
		//         return;
		//       }
		//       lVar7 = *(long *)(unaff_x21 + unaff_x23 * 8 + 0x20);
		//       unaff_x28 = *(long **)(lVar7 + 0x20);
		//       unaff_x27 = *(long *)(lVar7 + 0x28);
		//       unaff_x19 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x27 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x27);
		//       }
		//       uVar4 = FUN_00536414(unaff_x27);
		//       if (((((uVar4 & 1) != 0) && (*(short *)(unaff_x27 + 0x48) != -1)) &&
		//           ((unaff_x28 == (long *)0x0 || ((*(byte *)(*unaff_x28 + 0x109) & 1) == 0)))) &&
		//          (*(long *)(in_stack_00000020 + 0x18) != 0)) break;
		// code_r0x009f4f14:
		//       (*unaff_x19)();
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x9F4F64
	public void MotionLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$MotionLoop @ 0x9F4F64
		// // void MotionController__MotionLoop (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f4f64(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f4fb0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F53E8
	public void SetPositionAsPivot(float moveDistance) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$SetPositionAsPivot @ 0x9F53E8
		// // void MotionController__SetPositionAsPivot (MotionController_o* __this, float moveDistance, const MethodInfo* method);
		//
		// undefined8 FUN_009f53e8(code *param_1,long *param_2)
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
		//   code *pcVar9;
		//   long unaff_x23;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000000;
		//
		// code_r0x009f53e8:
		//   uVar4 = (*param_1)(param_2);
		// code_r0x009f5508:
		//   do {
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x28) {
		//         return uVar4;
		//       }
		//       lVar7 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//       param_2 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) != '\x04') goto code_r0x009f54e8;
		// code_r0x009f54cc:
		//       uVar4 = (*pcVar9)();
		//     }
		//     if ((*(short *)(lVar2 + 0x48) != -1) &&
		//        (((param_2 == (long *)0x0 || ((*(byte *)(*param_2 + 0x109) & 1) == 0)) &&
		//         (*(long *)(in_stack_00000000 + 0x18) != 0)))) {
		//       if (param_2 == (long *)0x0) goto code_r0x009f54cc;
		//       if ((*(byte *)(*param_2 + 0x109) & 1) != 0) goto code_r0x009f5508;
		//       uVar5 = FUN_00536400(lVar2);
		//       FUN_0053647c(lVar2);
		//       uVar6 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar1 = *(ushort *)(lVar2 + 0x48);
		//         if ((uVar6 & 1) != 0) break;
		//         pcVar9 = *(code **)(*param_2 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar6 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar7 = *param_2;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                 lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//                 goto code_r0x009f538c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           lVar7 = FUN_004ebb78(param_2);
		// code_r0x009f538c:
		//           uVar4 = *(undefined8 *)(lVar7 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar4 = (*pcVar9)(param_2);
		//       goto code_r0x009f5508;
		//     }
		// code_r0x009f54e8:
		//     uVar4 = (*pcVar9)(param_2);
		//   } while( true );
		//   lVar2 = FUN_0053647c(lVar2);
		//   lVar7 = *param_2;
		//   if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == lVar2) {
		//         puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//         goto code_r0x009f53d0;
		//       }
		//       uVar5 = uVar5 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(param_2,lVar2,(ulong)uVar1);
		// code_r0x009f53d0:
		//   param_1 = (code *)*puVar3;
		//   goto code_r0x009f53e8;
		// }
	}

	// RVA: 0x9F5560
	public void Stop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$Stop @ 0x9F5560
		// // void MotionController__Stop (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f5560(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f557c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F50F8
	private void move_acc() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$move_acc @ 0x9F50F8
		// // void MotionController__move_acc (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f50f8(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
		//                  undefined8 param_9,undefined8 param_10,undefined8 param_11,undefined8 param_12,
		//                  undefined8 param_13,undefined8 param_14,undefined8 param_15,undefined8 param_16,
		//                  undefined8 param_17,undefined8 param_18,undefined8 param_19,undefined8 param_20)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   byte bVar3;
		//   undefined *puVar4;
		//   long unaff_x19;
		//   long unaff_x29;
		//   undefined8 uStack0000000000000060;
		//
		//   uVar1 = *(undefined8 *)(unaff_x29 + 0x10);
		//   uVar2 = *(undefined8 *)(unaff_x29 + 0x18);
		//   bVar3 = *(byte *)(unaff_x19 + 0xde8);
		//   *(undefined8 *)(unaff_x29 + -0x58) = param_5;
		//   param_10 = param_8;
		//   uStack0000000000000060 = param_7;
		//   if ((bVar3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142c810);
		//     *(undefined1 *)(unaff_x19 + 0xde8) = 1;
		//   }
		//   puVar4 = PTR_DAT_0145c8a0;
		//   param_20 = 0;
		//   param_11 = param_2;
		//   param_12 = param_3;
		//   param_13 = param_4;
		//   param_14 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0145c8a0,unaff_x29 + -0x58);
		//   param_15 = param_6;
		//   param_16 = FUN_0052c85c(*(undefined8 *)puVar4,&stack0x00000060);
		//   param_17 = param_10;
		//   param_18 = uVar1;
		//   param_19 = uVar2;
		//   FUN_00540b54(param_1,&param_11);
		//   return;
		// }
	}

	// RVA: 0x9F5270
	private void move_dec() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$move_dec @ 0x9F5270
		// // void MotionController__move_dec (MotionController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f5270(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   if (unaff_x24 == (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x009f557c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     uVar4 = (*UNRECOVERED_JUMPTABLE)();
		//     return uVar4;
		//   }
		//   if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) {
		//     return 0;
		//   }
		//   uVar2 = FUN_00536400();
		//   FUN_0053647c();
		//   uVar3 = FUN_004e9ad8();
		//   if ((uVar2 & 1) == 0) {
		//     uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//     if ((uVar3 & 1) == 0) {
		//       UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       lVar6 = FUN_0053647c();
		//       lVar7 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == lVar6) {
		//             puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x009f5688;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x009f5688:
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//   else {
		//     if ((uVar3 & 1) == 0) {
		//       uVar4 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)(unaff_x25 + 0x18)) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x25 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x009f5648;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78();
		// code_r0x009f5648:
		//       uVar4 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//     UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x009f55b4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//   return uVar4;
		// }
	}

	// RVA: 0x9F556C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] MotionController$$.ctor @ 0x9F556C
		// // void MotionController___ctor (MotionController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f556c(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f557c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}
}
