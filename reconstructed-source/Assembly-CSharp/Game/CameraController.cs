// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3831 | Namespace: (global) | Type: CameraController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class CameraController : BaseObject
{
	// Fields
	public static CameraController current; // 0x0
	public Camera cam; // 0x58
	private GameObject _points; // 0x60
	private int _currentPointId; // 0x68
	private Vector3 _lookTarget; // 0x6C
	private bool _isMoving; // 0x78
	private float _speed; // 0x7C
	private float _targetDistance; // 0x80
	private Vector3 _targetPosition; // 0x84
	private float _distance; // 0x90
	private Vector2 _direction; // 0x94
	private Transform _targetObj; // 0xA0

	// Properties
	public bool isMoving { get; }

	// Methods

	// RVA: 0x7208EC
	public bool get_isMoving() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$get_isMoving @ 0x7208EC
		// // bool CameraController__get_isMoving (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_007208ec(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x007208f4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x7208F4
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$Awake @ 0x7208F4
		// // void CameraController__Awake (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_007208f4(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x007208f4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x72099C
	public override void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$Initialize @ 0x72099C
		// // void CameraController__Initialize (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_0072099c(void)
		//
		// {
		//   long *unaff_x20;
		//
		//                     /* WARNING: Could not recover jumptable at 0x007209bc. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x20 + 600))();
		//   return;
		// }
	}

	// RVA: 0x720AD4
	private void FixedUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$FixedUpdate @ 0x720AD4
		// // void CameraController__FixedUpdate (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_00720ad4(void)
		//
		// {
		//   code *pcVar1;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x21;
		//   undefined8 uVar5;
		//   long *unaff_x22;
		//   undefined8 *unaff_x23;
		//
		//   FUN_0051ea2c(0);
		//   *(undefined8 *)(unaff_x21 + 0x10) = unaff_x20;
		//   lVar2 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar3 = *(long **)(lVar2 + 0x18);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar3 + 0x1f8))(plVar3,*(undefined8 *)(*plVar3 + 0x200));
		//   lVar4 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 0x10);
		//   lVar2 = lVar4;
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//     lVar2 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 0x10);
		//     if (lVar2 == 0) goto code_r0x00720c24;
		//   }
		//   plVar3 = *(long **)(lVar4 + 0x18);
		//   uVar5 = *(undefined8 *)(lVar2 + 0x10);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar3 + 600))(plVar3,uVar5,*(undefined8 *)(*plVar3 + 0x260));
		//   lVar2 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 0x10);
		//   uVar5 = FUN_0052c8f8(*unaff_x23);
		//   FUN_0071d814();
		//   *(undefined8 *)(unaff_x19 + 0x20) = uVar5;
		//   if (lVar2 != 0) {
		//     *(undefined8 *)(lVar2 + 0x20) = uVar5;
		//     return;
		//   }
		// code_r0x00720c24:
		//   FUN_0051ea2c(0);
		//   pcVar1 = pcRam00000000014c9048;
		//   if ((pcRam00000000014c9048 == (code *)0x0) &&
		//      (pcVar1 = (code *)FUN_00554b40("UnityEngine.GUIUtility::get_pixelsPerPoint()"),
		//      pcVar1 == (code *)0x0)) {
		//     uVar5 = FUN_0051ff98("UnityEngine.GUIUtility::get_pixelsPerPoint()");
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   pcRam00000000014c9048 = pcVar1;
		//                     /* WARNING: Could not recover jumptable at 0x00720c80. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam00000000014c9048)();
		//   return;
		// }
	}

	// RVA: 0x720F9C
	public void SetPoint(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$SetPoint @ 0x720F9C
		// // void CameraController__SetPoint (CameraController_o* __this, int32_t id, const MethodInfo* method);
		//
		// void FUN_00720f9c(void)
		//
		// {
		//   long *unaff_x19;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   (**(code **)(*unaff_x19 + 0x1c8))();
		//   (**(code **)(*unaff_x19 + 0x1b8))();
		//   uVar1 = func_0x00ba3290();
		//   uVar2 = func_0x00ba33cc();
		//   uVar2 = func_0x00b98cd4(uVar2,(int)unaff_x19[3],*(undefined4 *)((long)unaff_x19 + 0x1c),0);
		//   (**(code **)(*unaff_x19 + 0x1d8))(uVar1,uVar2);
		//   FUN_00720808((int)unaff_x19[4],*(undefined4 *)((long)unaff_x19 + 0x24),(int)unaff_x19[5],
		//                *(undefined4 *)((long)unaff_x19 + 0x2c),*(undefined4 *)((long)unaff_x19 + 0x5c));
		//   return;
		// }
	}

	// RVA: 0x7210A8
	public void MoveNextPoint() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$MoveNextPoint @ 0x7210A8
		// // void CameraController__MoveNextPoint (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_007210a8(void)
		//
		// {
		//   long *unaff_x19;
		//   undefined4 *puVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//
		//   FUN_005013d0();
		//   func_0x00b98cd4(0);
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     (**(code **)(lRam0000000000000000 + 0x1c8))();
		//     FUN_0051ea2c(0);
		//     uVar4 = uRam0000000000000018;
		//     FUN_0051ea2c(0);
		//     uVar5 = uRam000000000000001c;
		//     puVar1 = (undefined4 *)0x1c;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     (**(code **)(*unaff_x19 + 0x1c8))();
		//     puVar1 = (undefined4 *)((long)unaff_x19 + 0x1c);
		//     uVar5 = *puVar1;
		//     uVar4 = (undefined4)unaff_x19[3];
		//   }
		//   (**(code **)(*unaff_x19 + 0x1b8))();
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     uVar2 = func_0x00ba3290();
		//     FUN_0051ea2c(0);
		//     uVar3 = func_0x00b98cd4(*puVar1,uVar4,uVar5,0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar2 = func_0x00ba3290();
		//     uVar3 = func_0x00b98cd4(*puVar1,uVar4,uVar5,0);
		//   }
		//   (**(code **)(*unaff_x19 + 0x1d8))(uVar2,uVar3);
		//   return;
		// }
	}

	// RVA: 0x721130
	public void SetLookTarget(Vector3 target) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$SetLookTarget @ 0x721130
		// // void CameraController__SetLookTarget (CameraController_o* __this, UnityEngine_Vector3_o target, const MethodInfo* method);
		//
		// void FUN_00721130(void)
		//
		// {
		//   long *unaff_x19;
		//   undefined4 *unaff_x21;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   FUN_0051ea2c(0);
		//   (**(code **)(*unaff_x19 + 0x1b8))();
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     uVar1 = func_0x00ba3290();
		//     FUN_0051ea2c(0);
		//     uVar2 = func_0x00b98cd4(*unaff_x21,0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar1 = func_0x00ba3290();
		//     uVar2 = func_0x00b98cd4(*unaff_x21,0);
		//   }
		//   (**(code **)(*unaff_x19 + 0x1d8))(uVar1,uVar2);
		//   return;
		// }
	}

	// RVA: 0x721204
	public void SetLookTarget(Vector2 target) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$SetLookTarget @ 0x721204
		// // void CameraController__SetLookTarget (CameraController_o* __this, UnityEngine_Vector2_o target, const MethodInfo* method);
		//
		// void FUN_00721204(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   undefined8 *puVar10;
		//   uint *puVar11;
		//   long *plVar12;
		//   long lVar13;
		//   float fVar14;
		//   undefined8 uStack_30;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   if ((bRam00000000014c8e9e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01429078);
		//     bRam00000000014c8e9e = 1;
		//   }
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar9 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar2;
		//   }
		//   lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(long *)(lVar9 + 0x10) != 0) {
		//     lVar9 = *(long *)puVar2;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar9 = *(long *)puVar2;
		//     }
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar12 = *(long **)(lVar9 + 0x10);
		//     if (plVar12 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar12 + 0x1a8))(plVar12,*(undefined8 *)(*plVar12 + 0x1b0));
		//     lVar9 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar12 = *(long **)(lVar9 + 0x10);
		//     iVar6 = func_0x00ba81b0(0);
		//     fVar14 = (float)FUN_00720c2c();
		//     if (plVar12 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar12 + 0x1c8))
		//               (0,(float)iVar6 / fVar14,plVar12,*(undefined8 *)(*plVar12 + 0x1d0));
		//     lVar9 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar12 = *(long **)(lVar9 + 0x10);
		//     if (plVar12 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar12 + 0x1b8))(plVar12,*(undefined8 *)(*plVar12 + 0x1c0));
		//     lVar9 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar12 = *(long **)(lVar9 + 0x10);
		//     iVar6 = func_0x00ba8208(0);
		//     fVar14 = (float)FUN_00720c2c();
		//     if (plVar12 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar12 + 0x1d8))
		//               (0,(float)iVar6 / fVar14,plVar12,*(undefined8 *)(*plVar12 + 0x1e0));
		//     lVar9 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = *(long *)(lVar9 + 0x20);
		//     if ((bRam00000000014c8e9f & 1) == 0) {
		//       FUN_004f3238(*(undefined4 *)PTR_DAT_0145bd80);
		//       bRam00000000014c8e9f = 1;
		//     }
		//     uStack_28 = 0;
		//     uStack_20 = 0;
		//     uStack_30 = 0;
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar13 = *(long *)(lVar9 + 0x48);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x00e3ce98(&uStack_30,lVar13,*(undefined8 *)PTR_DAT_0144e8c0);
		//     puVar5 = PTR_DAT_01452950;
		//     puVar4 = PTR_DAT_0143e520;
		//     puVar3 = PTR_DAT_01438828;
		//     puVar2 = PTR_DAT_0142fea0;
		//     while (uVar7 = func_0x00d03efc(&uStack_30,*(undefined8 *)puVar3), (uVar7 & 1) != 0) {
		//       plVar12 = (long *)func_0x00d04030(&uStack_30,*(undefined8 *)puVar5);
		//       if (plVar12 != (long *)0x0) {
		//         lVar13 = *plVar12;
		//         bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//         if ((*(byte *)(lVar13 + 0x120) < bVar1) ||
		//            (*(long *)(*(long *)(lVar13 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//           FUN_005555dc(&uStack_18,*(undefined8 *)(lVar13 + 0x40));
		//           uVar8 = FUN_0051f818(uStack_18);
		//           FUN_0051e99c(uVar8,0,0);
		//           func_0x005fd748(&uStack_18);
		//           plVar12 = (long *)0x0;
		//         }
		//       }
		//       if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00720e74(plVar12);
		//     }
		//     func_0x00d03ef8(&uStack_30,*(undefined8 *)PTR_DAT_014231e8);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined4 *)(lVar9 + 0x60) = 0;
		//     return;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = *(undefined8 *)PTR_DAT_014379b8;
		//   if ((bRam00000000014f2fc5 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01427700,0);
		//     bRam00000000014f2fc5 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar12 = (long *)func_0x00c2b720();
		//   if (plVar12 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar9 = *plVar12;
		//   if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//     uVar7 = 0;
		//     puVar11 = (uint *)(*(long *)(lVar9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar11 + -2) == *(long *)PTR_DAT_01429070) {
		//         puVar10 = (undefined8 *)(lVar9 + (ulong)*puVar11 * 0x10 + 0x128);
		//         goto code_r0x00c2bb60;
		//       }
		//       uVar7 = uVar7 + 1;
		//       puVar11 = puVar11 + 4;
		//     } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//   }
		//   puVar10 = (undefined8 *)FUN_004ebb78(plVar12,*(long *)PTR_DAT_01429070,0);
		// code_r0x00c2bb60:
		//                     /* WARNING: Could not recover jumptable at 0x00c2bb78. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar10)(plVar12,0,uVar8,puVar10[1]);
		//   return;
		// }
	}

	// RVA: 0x72128C
	public void SetFOV(float value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$SetFOV @ 0x72128C
		// // void CameraController__SetFOV (CameraController_o* __this, float value, const MethodInfo* method);
		//
		// void FUN_0072128c(void)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   long unaff_x19;
		//   long *plVar9;
		//   long lVar10;
		//   long lVar11;
		//   long *unaff_x21;
		//   float fVar12;
		//   undefined8 uStack_30;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar9 = *(long **)(unaff_x19 + 0x10);
		//   if (plVar9 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar9 + 0x1a8))(plVar9,*(undefined8 *)(*plVar9 + 0x1b0));
		//   lVar10 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar9 = *(long **)(lVar10 + 0x10);
		//   iVar6 = func_0x00ba81b0(0);
		//   fVar12 = (float)FUN_00720c2c();
		//   if (plVar9 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar9 + 0x1c8))(0,(float)iVar6 / fVar12,plVar9,*(undefined8 *)(*plVar9 + 0x1d0));
		//   lVar10 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar9 = *(long **)(lVar10 + 0x10);
		//   if (plVar9 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar9 + 0x1b8))(plVar9,*(undefined8 *)(*plVar9 + 0x1c0));
		//   lVar10 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar9 = *(long **)(lVar10 + 0x10);
		//   iVar6 = func_0x00ba8208(0);
		//   fVar12 = (float)FUN_00720c2c();
		//   if (plVar9 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar9 + 0x1d8))(0,(float)iVar6 / fVar12,plVar9,*(undefined8 *)(*plVar9 + 0x1e0));
		//   lVar10 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar10 = *(long *)(lVar10 + 0x20);
		//   if ((bRam00000000014c8e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145bd80);
		//     bRam00000000014c8e9f = 1;
		//   }
		//   uStack_28 = 0;
		//   uStack_20 = 0;
		//   uStack_30 = 0;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar11 = *(long *)(lVar10 + 0x48);
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&uStack_30,lVar11,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar5 = PTR_DAT_01452950;
		//   puVar4 = PTR_DAT_0143e520;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_0142fea0;
		//   while (uVar7 = func_0x00d03efc(&uStack_30,*(undefined8 *)puVar3), (uVar7 & 1) != 0) {
		//     plVar9 = (long *)func_0x00d04030(&uStack_30,*(undefined8 *)puVar5);
		//     if (plVar9 != (long *)0x0) {
		//       lVar11 = *plVar9;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar11 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar11 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&uStack_18,*(undefined8 *)(lVar11 + 0x40));
		//         uVar8 = FUN_0051f818(uStack_18);
		//         FUN_0051e99c(uVar8,0,0);
		//         func_0x005fd748(&uStack_18);
		//         plVar9 = (long *)0x0;
		//       }
		//     }
		//     if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00720e74(plVar9);
		//   }
		//   func_0x00d03ef8(&uStack_30,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar10 + 0x60) = 0;
		//   return;
		// }
	}

	// RVA: 0x720FC4
	public Vector3 GetPoint(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$GetPoint @ 0x720FC4
		// // UnityEngine_Vector3_o CameraController__GetPoint (CameraController_o* __this, int32_t id, const MethodInfo* method);
		//
		// void FUN_00720fc4(void)
		//
		// {
		//   long *unaff_x19;
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//
		//   uVar1 = func_0x00ba3290();
		//   uVar2 = func_0x00ba33cc();
		//   uVar2 = func_0x00b98cd4(uVar2,(int)unaff_x19[3],*(undefined4 *)((long)unaff_x19 + 0x1c),0);
		//   (**(code **)(*unaff_x19 + 0x1d8))(uVar1,uVar2);
		//   FUN_00720808((int)unaff_x19[4],*(undefined4 *)((long)unaff_x19 + 0x24),(int)unaff_x19[5],
		//                *(undefined4 *)((long)unaff_x19 + 0x2c),*(undefined4 *)((long)unaff_x19 + 0x5c));
		//   return;
		// }
	}

	// RVA: 0x721304
	public Vector3 GetNearPoint(Vector3 target, int id1, int id2) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$GetNearPoint @ 0x721304
		// // UnityEngine_Vector3_o CameraController__GetNearPoint (CameraController_o* __this, UnityEngine_Vector3_o target, int32_t id1, int32_t id2, const MethodInfo* method);
		//
		// void FUN_00721304(long param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   int iVar6;
		//   ulong uVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   long *plVar10;
		//   long lVar11;
		//   long *unaff_x21;
		//   float fVar12;
		//   undefined8 uStack_30;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   (**(code **)(param_1 + 0x1c8))();
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar10 = *(long **)(lVar9 + 0x10);
		//   if (plVar10 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar10 + 0x1b8))(plVar10,*(undefined8 *)(*plVar10 + 0x1c0));
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar10 = *(long **)(lVar9 + 0x10);
		//   iVar6 = func_0x00ba8208(0);
		//   fVar12 = (float)FUN_00720c2c();
		//   if (plVar10 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar10 + 0x1d8))(0,(float)iVar6 / fVar12,plVar10,*(undefined8 *)(*plVar10 + 0x1e0))
		//   ;
		//   lVar9 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 0x10);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar9 = *(long *)(lVar9 + 0x20);
		//   if ((bRam00000000014c8e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145bd80);
		//     bRam00000000014c8e9f = 1;
		//   }
		//   uStack_28 = 0;
		//   uStack_20 = 0;
		//   uStack_30 = 0;
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar11 = *(long *)(lVar9 + 0x48);
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00e3ce98(&uStack_30,lVar11,*(undefined8 *)PTR_DAT_0144e8c0);
		//   puVar5 = PTR_DAT_01452950;
		//   puVar4 = PTR_DAT_0143e520;
		//   puVar3 = PTR_DAT_01438828;
		//   puVar2 = PTR_DAT_0142fea0;
		//   while (uVar7 = func_0x00d03efc(&uStack_30,*(undefined8 *)puVar3), (uVar7 & 1) != 0) {
		//     plVar10 = (long *)func_0x00d04030(&uStack_30,*(undefined8 *)puVar5);
		//     if (plVar10 != (long *)0x0) {
		//       lVar11 = *plVar10;
		//       bVar1 = *(byte *)(*(long *)puVar2 + 0x120);
		//       if ((*(byte *)(lVar11 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar11 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)puVar2)) {
		//         FUN_005555dc(&uStack_18,*(undefined8 *)(lVar11 + 0x40));
		//         uVar8 = FUN_0051f818(uStack_18);
		//         FUN_0051e99c(uVar8,0,0);
		//         func_0x005fd748(&uStack_18);
		//         plVar10 = (long *)0x0;
		//       }
		//     }
		//     if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00720e74(plVar10);
		//   }
		//   func_0x00d03ef8(&uStack_30,*(undefined8 *)PTR_DAT_014231e8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar9 + 0x60) = 0;
		//   return;
		// }
	}

	// RVA: 0x721434
	public Vector3 GetFarPoint(Vector3 target, int id1, int id2) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$GetFarPoint @ 0x721434
		// // UnityEngine_Vector3_o CameraController__GetFarPoint (CameraController_o* __this, UnityEngine_Vector3_o target, int32_t id1, int32_t id2, const MethodInfo* method);
		//
		// long * FUN_00721434(void)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long unaff_x20;
		//   undefined8 uVar5;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01446d90);
		//   *(undefined1 *)(unaff_x20 + 0xea1) = 1;
		//   uVar5 = *(undefined8 *)PTR_DAT_0145bdf0;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar2 = (long *)FUN_008f1c98(uVar5,0);
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = (**(code **)(*plVar2 + 0x828))(plVar2);
		//   if ((uVar3 & 1) != 0) {
		//     plVar2 = (long *)func_0x009e2b78();
		//     if (plVar2 != (long *)0x0) {
		//       lVar4 = *plVar2;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//         uVar5 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar5,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar2 = (long *)0x0;
		//       }
		//     }
		//     return plVar2;
		//   }
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar5,*(undefined8 *)PTR_DAT_014551e0,0);
		//   FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_01425540);
		//   uVar5 = FUN_00557724();
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(uVar5);
		// }
	}

	// RVA: 0x721564
	public void StartMoving(Vector2 stopPosition, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$StartMoving @ 0x721564
		// // void CameraController__StartMoving (CameraController_o* __this, UnityEngine_Vector2_o stopPosition, float speed, const MethodInfo* method);
		//
		// void FUN_00721564(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined8 uVar1;
		//
		//   FUN_0051e99c(param_2,param_3,*param_1);
		//   uVar1 = FUN_00557724();
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(uVar1);
		// }
	}

	// RVA: 0x7210DC
	public void StartMoving(Vector3 stopPosition, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$StartMoving @ 0x7210DC
		// // void CameraController__StartMoving (CameraController_o* __this, UnityEngine_Vector3_o stopPosition, float speed, const MethodInfo* method);
		//
		// void FUN_007210dc(void)
		//
		// {
		//   long lVar1;
		//   code *in_x9;
		//   long *unaff_x19;
		//   undefined4 *puVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined4 uVar5;
		//
		//   (*in_x9)();
		//   puVar2 = (undefined4 *)((long)unaff_x19 + 0x1c);
		//   uVar5 = *puVar2;
		//   lVar1 = unaff_x19[3];
		//   (**(code **)(*unaff_x19 + 0x1b8))();
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//     uVar3 = func_0x00ba3290();
		//     FUN_0051ea2c(0);
		//     uVar4 = func_0x00b98cd4(*puVar2,(int)lVar1,uVar5,0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar3 = func_0x00ba3290();
		//     uVar4 = func_0x00b98cd4(*puVar2,(int)lVar1,uVar5,0);
		//   }
		//   (**(code **)(*unaff_x19 + 0x1d8))(uVar3,uVar4);
		//   return;
		// }
	}

	// RVA: 0x721644
	public void StartMoving(Vector3 startPosition, Vector3 stopPosition, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$StartMoving @ 0x721644
		// // void CameraController__StartMoving (CameraController_o* __this, UnityEngine_Vector3_o startPosition, UnityEngine_Vector3_o stopPosition, float speed, const MethodInfo* method);
		//
		// undefined4 FUN_00721644(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined4 *puVar7;
		//   uint uVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   ulong in_stack_00000010;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_0051ea2c();
		//   uVar4 = FUN_00721904();
		//   puVar1 = PTR_DAT_0143e520;
		//   if ((uVar4 & 1) == 0) {
		//     FUN_0074cc70(0,0,&stack0x00000008,0);
		//     puVar1 = PTR_DAT_0142edc8;
		//     if ((unaff_x19 != 0) && (uVar6 = *(undefined8 *)(unaff_x19 + 0x18), 0 < (int)uVar6)) {
		//       uVar8 = 0;
		//       do {
		//         if ((uint)uVar6 <= uVar8) {
		//           uVar6 = FUN_0051f84c();
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar5 = *(long *)(unaff_x19 + (long)(int)uVar8 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar5 + 0x10) == 3) {
		//           puVar7 = (undefined4 *)FUN_004e1608(*(undefined8 *)(lVar5 + 0x18),*(undefined8 *)puVar1);
		//           uStack0000000000000008 = *puVar7;
		//         }
		//         else if (*(int *)(lVar5 + 0x10) == 5) {
		//           puVar7 = (undefined4 *)FUN_004e1608(*(undefined8 *)(lVar5 + 0x18),*(undefined8 *)puVar1);
		//           uStack000000000000000c = *puVar7;
		//         }
		//         uVar6 = *(undefined8 *)(unaff_x19 + 0x18);
		//         uVar8 = uVar8 + 1;
		//       } while ((int)uVar8 < (int)uVar6);
		//     }
		//     uVar3 = uStack000000000000000c;
		//     uVar2 = uStack0000000000000008;
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uStack0000000000000018 = uVar2;
		//     uStack000000000000001c = uVar3;
		//     in_stack_00000010 = 0;
		//     FUN_00724830();
		//     puVar1 = PTR_DAT_0143e520;
		//     uVar4 = in_stack_00000010 & 0xffffffff;
		//     uVar2 = in_stack_00000010._4_4_;
		//     lVar5 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar1;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x10);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *(long *)(lVar5 + 0x10);
		//     uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143c2c8);
		//     FUN_0071c8d8(uVar4,uVar4,uVar2,uVar2);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else {
		//     lVar5 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *(long *)puVar1;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x10);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *(long *)(lVar5 + 0x10);
		//     uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b770);
		//     FUN_00721950();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   FUN_0071de10(lVar5,uVar6);
		//   puVar1 = PTR_DAT_0143e520;
		//   lVar5 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar5 = *(long *)puVar1;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x7216B0
	public void StartMoving(int stopPosition, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$StartMoving @ 0x7216B0
		// // void CameraController__StartMoving (CameraController_o* __this, int32_t stopPosition, float speed, const MethodInfo* method);
		//
		// undefined4 FUN_007216b0(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x22;
		//
		//   FUN_00721950();
		//   if (unaff_x22 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10();
		//   puVar1 = PTR_DAT_0143e520;
		//   lVar2 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar2 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x721720
	public void StartMoving(int startPosition, int stopPosition, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$StartMoving @ 0x721720
		// // void CameraController__StartMoving (CameraController_o* __this, int32_t startPosition, int32_t stopPosition, float speed, const MethodInfo* method);
		//
		// undefined4 FUN_00721720(void)
		//
		// {
		//   long unaff_x19;
		//
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   return *(undefined4 *)(unaff_x19 + 0x20);
		// }
	}

	// RVA: 0x721790
	public void Stop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$Stop @ 0x721790
		// // void CameraController__Stop (CameraController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00721790(void)
		//
		// {
		//   uint uVar1;
		//   undefined *puVar2;
		//   undefined4 *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   uint uVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack000000000000001c;
		//
		//   while( true ) {
		//     if (unaff_x24 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(unaff_x24 + 0x10) == 3) {
		//       FUN_004e1608(*(undefined8 *)(unaff_x24 + 0x18),*unaff_x22);
		//     }
		//     else if (*(int *)(unaff_x24 + 0x10) == 5) {
		//       puVar3 = (undefined4 *)FUN_004e1608(*(undefined8 *)(unaff_x24 + 0x18),*unaff_x22);
		//       in_stack_00000008._4_4_ = *puVar3;
		//     }
		//     uVar1 = (int)unaff_x23 + 1;
		//     uVar6 = (uint)*(undefined8 *)(unaff_x19 + 0x18);
		//     if ((int)uVar6 <= (int)uVar1) break;
		//     unaff_x23 = (long)(int)uVar1;
		//     if (uVar6 <= uVar1) {
		//       uVar5 = FUN_0051f84c();
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     unaff_x24 = *(long *)(unaff_x19 + unaff_x23 * 8 + 0x20);
		//   }
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack000000000000001c = in_stack_00000008._4_4_;
		//   FUN_00724830();
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar4 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar2;
		//   }
		//   lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 0x10);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *(long *)(lVar4 + 0x10);
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143c2c8);
		//   FUN_0071c8d8(0,0,0,0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar4,uVar5);
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar4 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar2;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar4 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x720BBC
	private void Loop1() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$Loop1 @ 0x720BBC
		// // void CameraController__Loop1 (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_00720bbc(void)
		//
		// {
		//   code *pcVar1;
		//   long lVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *unaff_x22;
		//
		//   FUN_0051ea2c(0);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x10);
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(unaff_x20 + 0x10) = uVar4;
		//   lVar2 = *unaff_x22;
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x18);
		//   lVar3 = *(long *)(*(long *)(lVar2 + 0xb8) + 0x10);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//     lVar2 = *unaff_x22;
		//   }
		//   *(undefined8 *)(lVar3 + 0x18) = uVar4;
		//   lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//     pcVar1 = pcRam00000000014c9048;
		//     if ((pcRam00000000014c9048 == (code *)0x0) &&
		//        (pcVar1 = (code *)FUN_00554b40("UnityEngine.GUIUtility::get_pixelsPerPoint()"),
		//        pcVar1 == (code *)0x0)) {
		//       uVar4 = FUN_0051ff98("UnityEngine.GUIUtility::get_pixelsPerPoint()");
		//       FUN_0051e99c(uVar4,0,0);
		//     }
		//     pcRam00000000014c9048 = pcVar1;
		//                     /* WARNING: Could not recover jumptable at 0x00720c80. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*pcRam00000000014c9048)();
		//     return;
		//   }
		//   *(undefined8 *)(lVar2 + 0x20) = *(undefined8 *)(unaff_x19 + 0x20);
		//   return;
		// }
	}

	// RVA: 0x72179C
	public void StartTraceMoving(Transform targetObj, float vel, Vector2 direction, float distance) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$StartTraceMoving @ 0x72179C
		// // void CameraController__StartTraceMoving (CameraController_o* __this, UnityEngine_Transform_o* targetObj, float vel, UnityEngine_Vector2_o direction, float distance, const MethodInfo* method);
		//
		// undefined4 FUN_0072179c(void)
		//
		// {
		//   uint uVar1;
		//   undefined *puVar2;
		//   undefined4 *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   uint uVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack000000000000001c;
		//
		//   while( true ) {
		//     if (*(int *)(unaff_x24 + 0x10) == 3) {
		//       FUN_004e1608(*(undefined8 *)(unaff_x24 + 0x18),*unaff_x22);
		//     }
		//     else if (*(int *)(unaff_x24 + 0x10) == 5) {
		//       puVar3 = (undefined4 *)FUN_004e1608(*(undefined8 *)(unaff_x24 + 0x18),*unaff_x22);
		//       in_stack_00000008._4_4_ = *puVar3;
		//     }
		//     uVar1 = (int)unaff_x23 + 1;
		//     uVar6 = (uint)*(undefined8 *)(unaff_x19 + 0x18);
		//     if ((int)uVar6 <= (int)uVar1) break;
		//     unaff_x23 = (long)(int)uVar1;
		//     if (uVar6 <= uVar1) {
		//       uVar5 = FUN_0051f84c();
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     unaff_x24 = *(long *)(unaff_x19 + unaff_x23 * 8 + 0x20);
		//     if (unaff_x24 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack000000000000001c = in_stack_00000008._4_4_;
		//   FUN_00724830();
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar4 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar2;
		//   }
		//   lVar4 = *(long *)(*(long *)(lVar4 + 0xb8) + 0x10);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = *(long *)(lVar4 + 0x10);
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143c2c8);
		//   FUN_0071c8d8(0,0,0,0);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar4,uVar5);
		//   puVar2 = PTR_DAT_0143e520;
		//   lVar4 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar4 = *(long *)puVar2;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar4 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x720D48
	private void Loop2() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$Loop2 @ 0x720D48
		// // void CameraController__Loop2 (CameraController_o* __this, const MethodInfo* method);
		//
		// void FUN_00720d48(long param_1)
		//
		// {
		//   byte bVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000018;
		//
		//   do {
		//     bVar1 = *(byte *)(*unaff_x23 + 0x120);
		//     if ((*(byte *)(param_1 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(param_1 + 200) + (ulong)bVar1 * 8 + -8) != *unaff_x23)) {
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(param_1 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000018);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000018);
		//       unaff_x20 = (long *)0x0;
		//     }
		//     do {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00720e74(unaff_x20);
		//       uVar2 = func_0x00d03efc();
		//       if ((uVar2 & 1) == 0) {
		//         func_0x00d03ef8();
		//         if (unaff_x19 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         *(undefined4 *)(unaff_x19 + 0x60) = 0;
		//         return;
		//       }
		//       unaff_x20 = (long *)func_0x00d04030();
		//     } while (unaff_x20 == (long *)0x0);
		//     param_1 = *unaff_x20;
		//   } while( true );
		// }
	}

	// RVA: 0x7217B8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] CameraController$$.ctor @ 0x7217B8
		// // void CameraController___ctor (CameraController_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_007217b8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   uint uVar1;
		//   undefined4 uVar2;
		//   undefined *puVar3;
		//   undefined4 *puVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   uint uVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x22;
		//   long unaff_x23;
		//   undefined4 uStack000000000000001c;
		//
		//   do {
		//     puVar4 = (undefined4 *)FUN_004e1608(param_1,param_2);
		//     uVar2 = *puVar4;
		//     do {
		//       while( true ) {
		//         uVar1 = (int)unaff_x23 + 1;
		//         uVar7 = (uint)*(undefined8 *)(unaff_x19 + 0x18);
		//         if ((int)uVar7 <= (int)uVar1) {
		//           if (unaff_x20 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uStack000000000000001c = uVar2;
		//           FUN_00724830();
		//           puVar3 = PTR_DAT_0143e520;
		//           lVar5 = *(long *)PTR_DAT_0143e520;
		//           if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//             lVar5 = *(long *)puVar3;
		//           }
		//           lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x10);
		//           if (lVar5 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar5 = *(long *)(lVar5 + 0x10);
		//           uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143c2c8);
		//           FUN_0071c8d8(0,0,0,0);
		//           if (lVar5 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_0071de10(lVar5,uVar6);
		//           puVar3 = PTR_DAT_0143e520;
		//           lVar5 = *(long *)PTR_DAT_0143e520;
		//           if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//             lVar5 = *(long *)puVar3;
		//           }
		//           return *(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x18);
		//         }
		//         unaff_x23 = (long)(int)uVar1;
		//         if (uVar7 <= uVar1) {
		//           uVar6 = FUN_0051f84c();
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar5 = *(long *)(unaff_x19 + unaff_x23 * 8 + 0x20);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar5 + 0x10) != 3) break;
		//         FUN_004e1608(*(undefined8 *)(lVar5 + 0x18),*unaff_x22);
		//       }
		//     } while (*(int *)(lVar5 + 0x10) != 5);
		//     param_1 = *(undefined8 *)(lVar5 + 0x18);
		//     param_2 = *unaff_x22;
		//   } while( true );
		// }
	}
}
