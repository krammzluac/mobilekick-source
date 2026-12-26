// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3826 | Namespace: (global) | Type: Ball
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Ball : BaseObject
{
	// Fields
	public static Ball current; // 0x0
	public static List<Ball> balls; // 0x8
	public const float radius = 0.13;
	public Transform skin; // 0x58
	public Transform shadow; // 0x60
	public AudioClip[] kickSounds; // 0x68
	public AudioClip clipWhistle; // 0x70
	public AudioClip clipPole; // 0x78
	[HideInInspector]
	public SphereCollider bodyCollider; // 0x80
	[HideInInspector]
	public SphereCollider skinCollider; // 0x88
	[HideInInspector]
	public bool shotAfterDestroy; // 0x90
	public Action<Ball> OnUpdate; // 0x98
	private bool _useUpRotation; // 0xA0
	private float _lastDirectionTime; // 0xA4
	private bool _shotStart; // 0xA8
	private bool _isDribbling; // 0xA9
	private bool _isTargetMode; // 0xAA
	private bool _yDirectionEnabled; // 0xAB
	private int _targetPointId; // 0xAC
	private List<Vector3> _targetPoints; // 0xB0
	[HideInInspector]
	public bool playerCollision; // 0xB8
	[HideInInspector]
	public bool targetCollision; // 0xB9
	[HideInInspector]
	public bool collisionOk; // 0xBA
	[HideInInspector]
	public Vector3 shotStartPosition; // 0xBC
	[HideInInspector]
	public float shotStartTime; // 0xC8
	private float _shotSoundTime; // 0xCC

	// Properties
	public float speed { get; }
	public Vector3 direction { get; }
	public Vector2 direction2d { get; }

	// Methods

	// RVA: 0x71990C
	public static Ball Create(int skinID, bool isCurrent) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Create @ 0x71990C
		// // Ball_o* Ball__Create (int32_t skinID, bool isCurrent, const MethodInfo* method);
		//
		// undefined4
		// FUN_0071990c(undefined1 param_1 [16],undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//             undefined4 param_5,undefined4 param_6,undefined8 param_7,undefined8 param_8)
		//
		// {
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//
		//   uStack0000000000000008 = param_3;
		//   uStack000000000000000c = param_4;
		//   if ((bRam00000000014c8de8 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01460f40);
		//     bRam00000000014c8de8 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711bf8(param_5,param_6,&stack0x00000000,param_7,param_8);
		//   return 0;
		// }
	}

	// RVA: 0x719D84
	public static void Destroy(Ball ball, bool remove = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Destroy @ 0x719D84
		// // void Ball__Destroy (Ball_o* ball, bool remove, const MethodInfo* method);
		//
		// long FUN_00719d84(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   undefined4 unaff_w19;
		//   undefined8 uVar2;
		//   long *unaff_x22;
		//   long in_stack_00000008;
		//
		//   func_0x00d90d18(param_1,unaff_w19);
		//   lVar1 = *unaff_x22;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar1 = *unaff_x22;
		//   }
		//   lVar1 = *(long *)(*(long *)(lVar1 + 0xb8) + 0x10);
		//   if (in_stack_00000008 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(undefined8 *)(in_stack_00000008 + 0x10);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar1 + 0x10) = uVar2;
		//   lVar1 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 0x10);
		//   if (in_stack_00000008 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(undefined8 *)(in_stack_00000008 + 0x18);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar1 + 0x18) = uVar2;
		//   lVar1 = *(long *)(*(long *)(*unaff_x22 + 0xb8) + 0x10);
		//   if (in_stack_00000008 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(undefined8 *)(in_stack_00000008 + 0x20);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar1 + 0x20) = uVar2;
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x719EF0
	public static void DestroyAll() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$DestroyAll @ 0x719EF0
		// // void Ball__DestroyAll (const MethodInfo* method);
		//
		// long FUN_00719ef0(undefined4 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   undefined4 uStack000000000000000c;
		//
		//   if ((bRam00000000014c8e89 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433ac8);
		//     bRam00000000014c8e89 = 1;
		//   }
		//   uStack000000000000000c = param_1;
		//   uVar1 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0142edc8,&stack0x0000000c);
		//   lVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01441cc0);
		//   FUN_006f7784(lVar2,0);
		//   *(undefined4 *)(lVar2 + 0x10) = 1;
		//   *(undefined8 *)(lVar2 + 0x18) = uVar1;
		//   return lVar2;
		// }
	}

	// RVA: 0x719BE4
	public static void SetCurrent(Ball ball) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$SetCurrent @ 0x719BE4
		// // void Ball__SetCurrent (Ball_o* ball, const MethodInfo* method);
		//
		// void FUN_00719be4(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   int *piVar10;
		//   undefined8 uVar11;
		//   long unaff_x19;
		//   long lVar12;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar13;
		//   long lVar14;
		//   long *unaff_x25;
		//   long lVar15;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   long unaff_x28;
		//
		//   FUN_0071a2d0();
		//   if ((*(byte *)(unaff_x28 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x28 + 0xd62) = 1;
		//   }
		//   lVar12 = **(long **)(*unaff_x26 + 0xb8);
		//   if (lVar12 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar12);
		//   if (iVar4 == 8) {
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0071a710();
		//   }
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8ded & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01448d20);
		//     bRam00000000014c8ded = 1;
		//   }
		//   FUN_00711e58();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8def & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01458d70);
		//     bRam00000000014c8def = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = func_0x00b9e528();
		//   if ((uVar5 & 1) == 0) {
		//     unaff_x19 = FUN_00712004();
		//   }
		//   puVar3 = PTR_DAT_0145a070;
		//   lVar12 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar12 = *(long *)puVar3;
		//   }
		//   *(long *)(*(long *)(lVar12 + 0xb8) + 0x38) = unaff_x19;
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((bRam00000000014c8ed0 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014404f0);
		//     bRam00000000014c8ed0 = 1;
		//   }
		//   puVar3 = PTR_DAT_01437c48;
		//   *(long *)(*(long *)(*(long *)PTR_DAT_01437c48 + 0xb8) + 0x10) = unaff_x19;
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x18);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00722338(uVar11);
		//   lVar12 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//   if (lVar12 == 0) {
		//     return;
		//   }
		//   lVar13 = *(long *)(lVar12 + 0x68);
		//   if (lVar13 == 0) {
		//     plVar1 = *(long **)(lVar12 + 0x20);
		//     puVar7 = *(undefined8 **)(lVar12 + 0x28);
		//     UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar12 + 0x10);
		//     if (*(short *)(puVar7 + 9) == -1) {
		//       FUN_005011d8(puVar7);
		//     }
		//     uVar5 = FUN_00536414(puVar7);
		//     if ((uVar5 & 1) == 0) {
		//       if (*(char *)((long)puVar7 + 0x4a) == '\0') {
		//                     /* WARNING: Could not recover jumptable at 0x00723688. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//         (*UNRECOVERED_JUMPTABLE_00)(puVar7);
		//         return;
		//       }
		//     }
		//     else if ((*(short *)(puVar7 + 9) != -1) &&
		//             (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//              (*(long *)(lVar12 + 0x18) != 0)))) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar5 = FUN_00536400(puVar7);
		//       FUN_0053647c(puVar7);
		//       uVar8 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(ushort *)(puVar7 + 9);
		//         if ((uVar8 & 1) == 0) {
		//           lVar12 = *plVar1 + (ulong)uVar2 * 0x10;
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar12 + 0x128);
		//           puVar7 = *(undefined8 **)(lVar12 + 0x130);
		//         }
		//         else {
		//           lVar12 = FUN_0053647c(puVar7);
		//           lVar13 = *plVar1;
		//           if ((ulong)*(ushort *)(lVar13 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar10 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar10 + -2) == lVar12) {
		//                 puVar7 = (undefined8 *)(lVar13 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x0072374c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar10 = piVar10 + 4;
		//             } while (uVar5 < *(ushort *)(lVar13 + 0x11e));
		//           }
		//           puVar7 = (undefined8 *)FUN_004ebb78(plVar1,lVar12,(ulong)uVar2);
		// code_r0x0072374c:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar7;
		//           puVar7 = (undefined8 *)puVar7[1];
		//         }
		//       }
		//       else {
		//         if ((uVar8 & 1) == 0) {
		//           uVar11 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar7 + 9) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar12 = *plVar1;
		//           if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar10 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar10 + -2) == puVar7[3]) {
		//                 lVar12 = lVar12 + (ulong)(*piVar10 + (uint)*(ushort *)(puVar7 + 9)) * 0x10 + 0x128;
		//                 goto code_r0x0072371c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar10 = piVar10 + 4;
		//             } while (uVar5 < *(ushort *)(lVar12 + 0x11e));
		//           }
		//           lVar12 = FUN_004ebb78(plVar1);
		// code_r0x0072371c:
		//           uVar11 = *(undefined8 *)(lVar12 + 8);
		//         }
		//         puVar7 = (undefined8 *)FUN_00501104(uVar11,puVar7);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar7;
		//       }
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x00723668. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*UNRECOVERED_JUMPTABLE_00)(plVar1,puVar7);
		//     return;
		//   }
		//   lVar14 = *(long *)(lVar13 + 0x18);
		//   if (lVar14 != 0) {
		//     lVar15 = 0;
		//     do {
		//       lVar9 = *(long *)(lVar13 + lVar15 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar9 + 0x20);
		//       lVar6 = *(long *)(lVar9 + 0x28);
		//       UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar9 + 0x10);
		//       if (*(short *)(lVar6 + 0x48) == -1) {
		//         FUN_005011d8(lVar6);
		//       }
		//       uVar5 = FUN_00536414(lVar6);
		//       if ((uVar5 & 1) == 0) {
		//         if (*(char *)(lVar6 + 0x4a) != '\0') goto code_r0x0072353c;
		//         (*UNRECOVERED_JUMPTABLE_00)(lVar6);
		//       }
		//       else if (((*(short *)(lVar6 + 0x48) == -1) ||
		//                ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//               (*(long *)(lVar12 + 0x18) == 0)) {
		// code_r0x0072353c:
		//         (*UNRECOVERED_JUMPTABLE_00)(plVar1,lVar6);
		//       }
		//       else if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//         uVar5 = FUN_00536400(lVar6);
		//         FUN_0053647c(lVar6);
		//         uVar8 = FUN_004e9ad8();
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(ushort *)(lVar6 + 0x48);
		//           if ((uVar8 & 1) == 0) {
		//             lVar6 = *plVar1 + (ulong)uVar2 * 0x10;
		//             (**(code **)(lVar6 + 0x128))(plVar1,*(undefined8 *)(lVar6 + 0x130));
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(lVar6);
		//             lVar9 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar10 + -2) == lVar6) {
		//                   puVar7 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00723458;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar10 = piVar10 + 4;
		//               } while (uVar5 < *(ushort *)(lVar9 + 0x11e));
		//             }
		//             puVar7 = (undefined8 *)FUN_004ebb78(plVar1,lVar6,(ulong)uVar2);
		// code_r0x00723458:
		//             (*(code *)*puVar7)(plVar1,puVar7[1]);
		//           }
		//         }
		//         else {
		//           if ((uVar8 & 1) == 0) {
		//             uVar11 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar9 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar10 + -2) == *(long *)(lVar6 + 0x18)) {
		//                   lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128
		//                   ;
		//                   goto code_r0x00723424;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar10 = piVar10 + 4;
		//               } while (uVar5 < *(ushort *)(lVar9 + 0x11e));
		//             }
		//             lVar9 = FUN_004ebb78(plVar1);
		// code_r0x00723424:
		//             uVar11 = *(undefined8 *)(lVar9 + 8);
		//           }
		//           puVar7 = (undefined8 *)FUN_00501104(uVar11,lVar6);
		//           (*(code *)*puVar7)(plVar1,puVar7);
		//         }
		//       }
		//       lVar15 = lVar15 + 1;
		//     } while (lVar15 != lVar14);
		//   }
		//   return;
		// }
	}

	// RVA: 0x71A030
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Awake @ 0x71A030
		// // void Ball__Awake (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a030(void)
		//
		// {
		//   ushort uVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 *puVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   long lVar10;
		//   int *piVar11;
		//   long unaff_x19;
		//   ulong uVar12;
		//   long unaff_x20;
		//   long lVar13;
		//   undefined4 unaff_w21;
		//   long unaff_x22;
		//   long *plVar14;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long *unaff_x24;
		//   long lVar15;
		//   long lVar16;
		//   undefined1 auVar17 [16];
		//
		//   FUN_0051ea2c();
		//   iVar3 = FUN_0070e7c0();
		//   lVar9 = *unaff_x24;
		//   if (iVar3 == 8) {
		//     if (((*(ushort *)(lVar9 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//       lVar9 = *unaff_x24;
		//     }
		//     puVar2 = PTR_DAT_0142fea0;
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142fea0);
		//     FUN_0071d814();
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(unaff_x19 + 0x10) = uVar4;
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(lVar9 + 0x10) = uVar4;
		//     lVar9 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar14 = *(long **)(lVar9 + 0x10);
		//     if (plVar14 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar14[8] = unaff_x22;
		//     (**(code **)(*plVar14 + 0x1e8))(plVar14);
		//     lVar9 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = *(long *)(lVar9 + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined4 *)(lVar9 + 0x5c) = unaff_w21;
		//     if (unaff_x20 != 0) {
		//       lVar9 = *unaff_x24;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar9 = *unaff_x24;
		//       }
		//       lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar14 = *(long **)(lVar9 + 0x10);
		//       if (plVar14 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar14 + 0x1f8))(plVar14);
		//     }
		//     lVar9 = *unaff_x24;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar9 = *unaff_x24;
		//     }
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar14 = *(long **)(lVar9 + 0x18);
		//     if (plVar14 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar14 + 0x1f8))(plVar14,*(undefined8 *)(*plVar14 + 0x200));
		//     lVar13 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     lVar9 = lVar13;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//       lVar9 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//       if (lVar9 == 0) goto code_r0x0071a2c8;
		//     }
		//     plVar14 = *(long **)(lVar13 + 0x18);
		//     uVar4 = *(undefined8 *)(lVar9 + 0x10);
		//     if (plVar14 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar14 + 600))(plVar14,uVar4,*(undefined8 *)(*plVar14 + 0x260));
		//     lVar9 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     uVar4 = FUN_0052c8f8(*(undefined8 *)puVar2);
		//     FUN_0071d814();
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar4;
		//     if (lVar9 != 0) {
		// code_r0x0071a2ac:
		//       *(undefined8 *)(lVar9 + 0x20) = uVar4;
		//       return;
		//     }
		//   }
		//   else {
		//     if (((*(ushort *)(lVar9 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//       lVar9 = *unaff_x24;
		//     }
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = *(undefined8 *)(unaff_x19 + 0x10);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(lVar9 + 0x10) = uVar4;
		//     lVar9 = *unaff_x24;
		//     uVar4 = *(undefined8 *)(unaff_x19 + 0x18);
		//     lVar13 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//       lVar9 = *unaff_x24;
		//     }
		//     *(undefined8 *)(lVar13 + 0x18) = uVar4;
		//     lVar9 = *(long *)(*(long *)(lVar9 + 0xb8) + 0x10);
		//     if (lVar9 != 0) {
		//       uVar4 = *(undefined8 *)(unaff_x19 + 0x20);
		//       goto code_r0x0071a2ac;
		//     }
		//   }
		// code_r0x0071a2c8:
		//   auVar17 = FUN_0051ea2c(0);
		//   lVar9 = auVar17._0_8_;
		//   lVar13 = *(long *)(lVar9 + 0x68);
		//   uVar12 = auVar17._8_8_ & 0xffffffff;
		//   if (lVar13 != 0) {
		//     lVar15 = *(long *)(lVar13 + 0x18);
		//     if (lVar15 != 0) {
		//       lVar16 = 0;
		//       do {
		//         lVar10 = *(long *)(lVar13 + lVar16 * 8 + 0x20);
		//         plVar14 = *(long **)(lVar10 + 0x20);
		//         lVar5 = *(long *)(lVar10 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x10);
		//         if (*(short *)(lVar5 + 0x48) == -1) {
		//           FUN_005011d8(lVar5);
		//         }
		//         uVar7 = FUN_00536414(lVar5);
		//         if ((uVar7 & 1) == 0) {
		//           if (*(char *)(lVar5 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(uVar12,lVar5);
		//         }
		//         else if ((*(short *)(lVar5 + 0x48) == -1) ||
		//                 (((plVar14 != (long *)0x0 && ((*(byte *)(*plVar14 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(lVar9 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar14,uVar12,lVar5);
		//         }
		//         else {
		//           if (plVar14 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar14 + 0x109) & 1) == 0) {
		//             uVar7 = FUN_00536400(lVar5);
		//             FUN_0053647c(lVar5);
		//             uVar8 = FUN_004e9ad8();
		//             if ((uVar7 & 1) == 0) {
		//               uVar1 = *(ushort *)(lVar5 + 0x48);
		//               if ((uVar8 & 1) == 0) {
		//                 lVar5 = *plVar14 + (ulong)uVar1 * 0x10;
		//                 (**(code **)(lVar5 + 0x128))(plVar14,uVar12,*(undefined8 *)(lVar5 + 0x130));
		//               }
		//               else {
		//                 lVar5 = FUN_0053647c(lVar5);
		//                 lVar10 = *plVar14;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar7 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == lVar5) {
		//                       puVar6 = (undefined8 *)
		//                                (lVar10 + (ulong)(*piVar11 + (uint)uVar1) * 0x10 + 0x128);
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar7 = uVar7 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar7 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 puVar6 = (undefined8 *)FUN_004ebb78(plVar14,lVar5,(ulong)uVar1);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar6)(plVar14,uVar12,puVar6[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar8 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*plVar14 + (ulong)*(ushort *)(lVar5 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar10 = *plVar14;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar7 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == *(long *)(lVar5 + 0x18)) {
		//                       lVar10 = lVar10 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar5 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar7 = uVar7 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar7 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 lVar10 = FUN_004ebb78(plVar14);
		// code_r0x0071a470:
		//                 uVar4 = *(undefined8 *)(lVar10 + 8);
		//               }
		//               puVar6 = (undefined8 *)FUN_00501104(uVar4,lVar5);
		//               (*(code *)*puVar6)(plVar14,uVar12,puVar6);
		//             }
		//           }
		//         }
		//         lVar16 = lVar16 + 1;
		//       } while (lVar16 != lVar15);
		//     }
		//     return;
		//   }
		//   plVar14 = *(long **)(lVar9 + 0x20);
		//   puVar6 = *(undefined8 **)(lVar9 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar9 + 0x10);
		//   if (*(short *)(puVar6 + 9) == -1) {
		//     FUN_005011d8(puVar6);
		//   }
		//   uVar7 = FUN_00536414(puVar6);
		//   if ((uVar7 & 1) == 0) {
		//     if (*(char *)((long)puVar6 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(uVar12,puVar6);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar6 + 9) != -1) &&
		//            ((plVar14 == (long *)0x0 || ((*(byte *)(*plVar14 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(lVar9 + 0x18) != 0)) {
		//     if (plVar14 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar14 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar7 = FUN_00536400(puVar6);
		//     FUN_0053647c(puVar6);
		//     uVar8 = FUN_004e9ad8();
		//     if ((uVar7 & 1) == 0) {
		//       uVar1 = *(ushort *)(puVar6 + 9);
		//       if ((uVar8 & 1) == 0) {
		//         lVar9 = *plVar14 + (ulong)uVar1 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar9 + 0x128);
		//         puVar6 = *(undefined8 **)(lVar9 + 0x130);
		//       }
		//       else {
		//         lVar9 = FUN_0053647c(puVar6);
		//         lVar13 = *plVar14;
		//         if ((ulong)*(ushort *)(lVar13 + 0x11e) != 0) {
		//           uVar7 = 0;
		//           piVar11 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar11 + -2) == lVar9) {
		//               puVar6 = (undefined8 *)(lVar13 + (ulong)(*piVar11 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar7 = uVar7 + 1;
		//             piVar11 = piVar11 + 4;
		//           } while (uVar7 < *(ushort *)(lVar13 + 0x11e));
		//         }
		//         puVar6 = (undefined8 *)FUN_004ebb78(plVar14,lVar9,(ulong)uVar1);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//         puVar6 = (undefined8 *)puVar6[1];
		//       }
		//     }
		//     else {
		//       if ((uVar8 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*plVar14 + (ulong)*(ushort *)(puVar6 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar9 = *plVar14;
		//         if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//           uVar7 = 0;
		//           piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar11 + -2) == puVar6[3]) {
		//               lVar9 = lVar9 + (ulong)(*piVar11 + (uint)*(ushort *)(puVar6 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar7 = uVar7 + 1;
		//             piVar11 = piVar11 + 4;
		//           } while (uVar7 < *(ushort *)(lVar9 + 0x11e));
		//         }
		//         lVar9 = FUN_004ebb78(plVar14);
		// code_r0x0071a6cc:
		//         uVar4 = *(undefined8 *)(lVar9 + 8);
		//       }
		//       puVar6 = (undefined8 *)FUN_00501104(uVar4,puVar6);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar6;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar14,uVar12,puVar6);
		//   return;
		// }
	}

	// RVA: 0x719B00
	public void SetSkinTexture(int skinId) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$SetSkinTexture @ 0x719B00
		// // void Ball__SetSkinTexture (Ball_o* __this, int32_t skinId, const MethodInfo* method);
		//
		// void FUN_00719b00(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 *puVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   int *piVar10;
		//   undefined8 uVar11;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar12;
		//   long unaff_x21;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar13;
		//   long unaff_x24;
		//   long lVar14;
		//   undefined8 unaff_x25;
		//   long lVar15;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   long unaff_x28;
		//
		//   FUN_0051e99c(param_1,param_2,0);
		//   *(undefined8 *)(unaff_x24 + 0x28) = unaff_x25;
		//   puVar3 = PTR_DAT_0143e520;
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00719f78(unaff_w20);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00711df0();
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071a2d0();
		//   if ((*(byte *)(unaff_x28 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x28 + 0xd62) = 1;
		//   }
		//   lVar12 = **(long **)(*unaff_x26 + 0xb8);
		//   if (lVar12 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar12);
		//   if (iVar4 == 8) {
		//     if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0071a710();
		//   }
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8ded & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01448d20);
		//     bRam00000000014c8ded = 1;
		//   }
		//   FUN_00711e58();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8def & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01458d70);
		//     bRam00000000014c8def = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = func_0x00b9e528();
		//   if ((uVar5 & 1) == 0) {
		//     unaff_x19 = FUN_00712004();
		//   }
		//   puVar3 = PTR_DAT_0145a070;
		//   lVar12 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar12 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar12 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar12 = *(long *)puVar3;
		//   }
		//   *(long *)(*(long *)(lVar12 + 0xb8) + 0x38) = unaff_x19;
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((bRam00000000014c8ed0 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014404f0);
		//     bRam00000000014c8ed0 = 1;
		//   }
		//   puVar3 = PTR_DAT_01437c48;
		//   *(long *)(*(long *)(*(long *)PTR_DAT_01437c48 + 0xb8) + 0x10) = unaff_x19;
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x18);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00722338(uVar11);
		//   lVar12 = *(long *)(*(long *)(*(long *)puVar3 + 0xb8) + 8);
		//   if (lVar12 == 0) {
		//     return;
		//   }
		//   lVar13 = *(long *)(lVar12 + 0x68);
		//   if (lVar13 == 0) {
		//     plVar1 = *(long **)(lVar12 + 0x20);
		//     puVar7 = *(undefined8 **)(lVar12 + 0x28);
		//     UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar12 + 0x10);
		//     if (*(short *)(puVar7 + 9) == -1) {
		//       FUN_005011d8(puVar7);
		//     }
		//     uVar5 = FUN_00536414(puVar7);
		//     if ((uVar5 & 1) == 0) {
		//       if (*(char *)((long)puVar7 + 0x4a) == '\0') {
		//                     /* WARNING: Could not recover jumptable at 0x00723688. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//         (*UNRECOVERED_JUMPTABLE_00)(puVar7);
		//         return;
		//       }
		//     }
		//     else if ((*(short *)(puVar7 + 9) != -1) &&
		//             (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//              (*(long *)(lVar12 + 0x18) != 0)))) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar5 = FUN_00536400(puVar7);
		//       FUN_0053647c(puVar7);
		//       uVar8 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(ushort *)(puVar7 + 9);
		//         if ((uVar8 & 1) == 0) {
		//           lVar12 = *plVar1 + (ulong)uVar2 * 0x10;
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar12 + 0x128);
		//           puVar7 = *(undefined8 **)(lVar12 + 0x130);
		//         }
		//         else {
		//           lVar12 = FUN_0053647c(puVar7);
		//           lVar13 = *plVar1;
		//           if ((ulong)*(ushort *)(lVar13 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar10 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar10 + -2) == lVar12) {
		//                 puVar7 = (undefined8 *)(lVar13 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x0072374c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar10 = piVar10 + 4;
		//             } while (uVar5 < *(ushort *)(lVar13 + 0x11e));
		//           }
		//           puVar7 = (undefined8 *)FUN_004ebb78(plVar1,lVar12,(ulong)uVar2);
		// code_r0x0072374c:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar7;
		//           puVar7 = (undefined8 *)puVar7[1];
		//         }
		//       }
		//       else {
		//         if ((uVar8 & 1) == 0) {
		//           uVar11 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar7 + 9) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar12 = *plVar1;
		//           if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar10 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar10 + -2) == puVar7[3]) {
		//                 lVar12 = lVar12 + (ulong)(*piVar10 + (uint)*(ushort *)(puVar7 + 9)) * 0x10 + 0x128;
		//                 goto code_r0x0072371c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar10 = piVar10 + 4;
		//             } while (uVar5 < *(ushort *)(lVar12 + 0x11e));
		//           }
		//           lVar12 = FUN_004ebb78(plVar1);
		// code_r0x0072371c:
		//           uVar11 = *(undefined8 *)(lVar12 + 8);
		//         }
		//         puVar7 = (undefined8 *)FUN_00501104(uVar11,puVar7);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar7;
		//       }
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x00723668. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*UNRECOVERED_JUMPTABLE_00)(plVar1,puVar7);
		//     return;
		//   }
		//   lVar14 = *(long *)(lVar13 + 0x18);
		//   if (lVar14 != 0) {
		//     lVar15 = 0;
		//     do {
		//       lVar9 = *(long *)(lVar13 + lVar15 * 8 + 0x20);
		//       plVar1 = *(long **)(lVar9 + 0x20);
		//       lVar6 = *(long *)(lVar9 + 0x28);
		//       UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar9 + 0x10);
		//       if (*(short *)(lVar6 + 0x48) == -1) {
		//         FUN_005011d8(lVar6);
		//       }
		//       uVar5 = FUN_00536414(lVar6);
		//       if ((uVar5 & 1) == 0) {
		//         if (*(char *)(lVar6 + 0x4a) != '\0') goto code_r0x0072353c;
		//         (*UNRECOVERED_JUMPTABLE_00)(lVar6);
		//       }
		//       else if (((*(short *)(lVar6 + 0x48) == -1) ||
		//                ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//               (*(long *)(lVar12 + 0x18) == 0)) {
		// code_r0x0072353c:
		//         (*UNRECOVERED_JUMPTABLE_00)(plVar1,lVar6);
		//       }
		//       else if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//         uVar5 = FUN_00536400(lVar6);
		//         FUN_0053647c(lVar6);
		//         uVar8 = FUN_004e9ad8();
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(ushort *)(lVar6 + 0x48);
		//           if ((uVar8 & 1) == 0) {
		//             lVar6 = *plVar1 + (ulong)uVar2 * 0x10;
		//             (**(code **)(lVar6 + 0x128))(plVar1,*(undefined8 *)(lVar6 + 0x130));
		//           }
		//           else {
		//             lVar6 = FUN_0053647c(lVar6);
		//             lVar9 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar10 + -2) == lVar6) {
		//                   puVar7 = (undefined8 *)(lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00723458;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar10 = piVar10 + 4;
		//               } while (uVar5 < *(ushort *)(lVar9 + 0x11e));
		//             }
		//             puVar7 = (undefined8 *)FUN_004ebb78(plVar1,lVar6,(ulong)uVar2);
		// code_r0x00723458:
		//             (*(code *)*puVar7)(plVar1,puVar7[1]);
		//           }
		//         }
		//         else {
		//           if ((uVar8 & 1) == 0) {
		//             uVar11 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar9 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar10 + -2) == *(long *)(lVar6 + 0x18)) {
		//                   lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128
		//                   ;
		//                   goto code_r0x00723424;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar10 = piVar10 + 4;
		//               } while (uVar5 < *(ushort *)(lVar9 + 0x11e));
		//             }
		//             lVar9 = FUN_004ebb78(plVar1);
		// code_r0x00723424:
		//             uVar11 = *(undefined8 *)(lVar9 + 8);
		//           }
		//           puVar7 = (undefined8 *)FUN_00501104(uVar11,lVar6);
		//           (*(code *)*puVar7)(plVar1,puVar7);
		//         }
		//       }
		//       lVar15 = lVar15 + 1;
		//     } while (lVar15 != lVar14);
		//   }
		//   return;
		// }
	}

	// RVA: 0x71A1A4
	public void ResetHeight() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$ResetHeight @ 0x71A1A4
		// // void Ball__ResetHeight (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a1a4(void)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long unaff_x19;
		//   ulong uVar9;
		//   long *unaff_x20;
		//   long lVar10;
		//   long *plVar11;
		//   undefined8 uVar12;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long *unaff_x24;
		//   undefined8 *unaff_x25;
		//   long lVar13;
		//   long lVar14;
		//   undefined1 auVar15 [16];
		//
		//   FUN_0051ea2c();
		//   (**(code **)(*unaff_x20 + 0x1f8))();
		//   lVar10 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//   lVar6 = lVar10;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//     lVar6 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     if (lVar6 != 0) goto code_r0x0071a1e4;
		//   }
		//   else {
		// code_r0x0071a1e4:
		//     plVar11 = *(long **)(lVar10 + 0x18);
		//     uVar12 = *(undefined8 *)(lVar6 + 0x10);
		//     if (plVar11 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar11 + 600))(plVar11,uVar12,*(undefined8 *)(*plVar11 + 0x260));
		//     lVar6 = *(long *)(*(long *)(*unaff_x24 + 0xb8) + 0x10);
		//     uVar12 = FUN_0052c8f8(*unaff_x25);
		//     FUN_0071d814();
		//     *(undefined8 *)(unaff_x19 + 0x20) = uVar12;
		//     if (lVar6 != 0) {
		//       *(undefined8 *)(lVar6 + 0x20) = uVar12;
		//       return;
		//     }
		//   }
		//   auVar15 = FUN_0051ea2c(0);
		//   lVar6 = auVar15._0_8_;
		//   lVar10 = *(long *)(lVar6 + 0x68);
		//   uVar9 = auVar15._8_8_ & 0xffffffff;
		//   if (lVar10 != 0) {
		//     lVar13 = *(long *)(lVar10 + 0x18);
		//     if (lVar13 != 0) {
		//       lVar14 = 0;
		//       do {
		//         lVar7 = *(long *)(lVar10 + lVar14 * 8 + 0x20);
		//         plVar11 = *(long **)(lVar7 + 0x20);
		//         lVar2 = *(long *)(lVar7 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar7 + 0x10);
		//         if (*(short *)(lVar2 + 0x48) == -1) {
		//           FUN_005011d8(lVar2);
		//         }
		//         uVar4 = FUN_00536414(lVar2);
		//         if ((uVar4 & 1) == 0) {
		//           if (*(char *)(lVar2 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(uVar9,lVar2);
		//         }
		//         else if ((*(short *)(lVar2 + 0x48) == -1) ||
		//                 (((plVar11 != (long *)0x0 && ((*(byte *)(*plVar11 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(lVar6 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar11,uVar9,lVar2);
		//         }
		//         else {
		//           if (plVar11 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar11 + 0x109) & 1) == 0) {
		//             uVar4 = FUN_00536400(lVar2);
		//             FUN_0053647c(lVar2);
		//             uVar5 = FUN_004e9ad8();
		//             if ((uVar4 & 1) == 0) {
		//               uVar1 = *(ushort *)(lVar2 + 0x48);
		//               if ((uVar5 & 1) == 0) {
		//                 lVar2 = *plVar11 + (ulong)uVar1 * 0x10;
		//                 (**(code **)(lVar2 + 0x128))(plVar11,uVar9,*(undefined8 *)(lVar2 + 0x130));
		//               }
		//               else {
		//                 lVar2 = FUN_0053647c(lVar2);
		//                 lVar7 = *plVar11;
		//                 if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar8 + -2) == lVar2) {
		//                       puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar8 = piVar8 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//                 }
		//                 puVar3 = (undefined8 *)FUN_004ebb78(plVar11,lVar2,(ulong)uVar1);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar3)(plVar11,uVar9,puVar3[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar5 & 1) == 0) {
		//                 uVar12 = *(undefined8 *)(*plVar11 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130)
		//                 ;
		//               }
		//               else {
		//                 lVar7 = *plVar11;
		//                 if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar8 + -2) == *(long *)(lVar2 + 0x18)) {
		//                       lVar7 = lVar7 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar8 = piVar8 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//                 }
		//                 lVar7 = FUN_004ebb78(plVar11);
		// code_r0x0071a470:
		//                 uVar12 = *(undefined8 *)(lVar7 + 8);
		//               }
		//               puVar3 = (undefined8 *)FUN_00501104(uVar12,lVar2);
		//               (*(code *)*puVar3)(plVar11,uVar9,puVar3);
		//             }
		//           }
		//         }
		//         lVar14 = lVar14 + 1;
		//       } while (lVar14 != lVar13);
		//     }
		//     return;
		//   }
		//   plVar11 = *(long **)(lVar6 + 0x20);
		//   puVar3 = *(undefined8 **)(lVar6 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x10);
		//   if (*(short *)(puVar3 + 9) == -1) {
		//     FUN_005011d8(puVar3);
		//   }
		//   uVar4 = FUN_00536414(puVar3);
		//   if ((uVar4 & 1) == 0) {
		//     if (*(char *)((long)puVar3 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(uVar9,puVar3);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar3 + 9) != -1) &&
		//            ((plVar11 == (long *)0x0 || ((*(byte *)(*plVar11 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(lVar6 + 0x18) != 0)) {
		//     if (plVar11 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar11 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar4 = FUN_00536400(puVar3);
		//     FUN_0053647c(puVar3);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(puVar3 + 9);
		//       if ((uVar5 & 1) == 0) {
		//         lVar6 = *plVar11 + (ulong)uVar1 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar6 + 0x128);
		//         puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(puVar3);
		//         lVar10 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar10 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(plVar11,lVar6,(ulong)uVar1);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar3;
		//         puVar3 = (undefined8 *)puVar3[1];
		//       }
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar12 = *(undefined8 *)(*plVar11 + (ulong)*(ushort *)(puVar3 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == puVar3[3]) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(puVar3 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(plVar11);
		// code_r0x0071a6cc:
		//         uVar12 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar12,puVar3);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar3;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar11,uVar9,puVar3);
		//   return;
		// }
	}

	// RVA: 0x71A234
	public float get_speed() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$get_speed @ 0x71A234
		// // float Ball__get_speed (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a234(void)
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
		//   long lVar9;
		//   int *piVar10;
		//   ulong uVar11;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   undefined1 auVar15 [16];
		//
		//   auVar15 = FUN_0051ea2c(0);
		//   lVar8 = auVar15._0_8_;
		//   lVar12 = *(long *)(lVar8 + 0x68);
		//   uVar11 = auVar15._8_8_ & 0xffffffff;
		//   if (lVar12 != 0) {
		//     lVar13 = *(long *)(lVar12 + 0x18);
		//     if (lVar13 != 0) {
		//       lVar14 = 0;
		//       do {
		//         lVar9 = *(long *)(lVar12 + lVar14 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar9 + 0x20);
		//         lVar3 = *(long *)(lVar9 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar9 + 0x10);
		//         if (*(short *)(lVar3 + 0x48) == -1) {
		//           FUN_005011d8(lVar3);
		//         }
		//         uVar6 = FUN_00536414(lVar3);
		//         if ((uVar6 & 1) == 0) {
		//           if (*(char *)(lVar3 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(uVar11,lVar3);
		//         }
		//         else if ((*(short *)(lVar3 + 0x48) == -1) ||
		//                 (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(lVar8 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar1,uVar11,lVar3);
		//         }
		//         else {
		//           if (plVar1 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))(plVar1,uVar11,*(undefined8 *)(lVar3 + 0x130));
		//               }
		//               else {
		//                 lVar3 = FUN_0053647c(lVar3);
		//                 lVar9 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar10 + -2) == lVar3) {
		//                       puVar5 = (undefined8 *)
		//                                (lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar10 = piVar10 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar5)(plVar1,uVar11,puVar5[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar7 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar9 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar10 + -2) == *(long *)(lVar3 + 0x18)) {
		//                       lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar10 = piVar10 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//                 }
		//                 lVar9 = FUN_004ebb78(plVar1);
		// code_r0x0071a470:
		//                 uVar4 = *(undefined8 *)(lVar9 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(plVar1,uVar11,puVar5);
		//             }
		//           }
		//         }
		//         lVar14 = lVar14 + 1;
		//       } while (lVar14 != lVar13);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(lVar8 + 0x20);
		//   puVar5 = *(undefined8 **)(lVar8 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar8 + 0x10);
		//   if (*(short *)(puVar5 + 9) == -1) {
		//     FUN_005011d8(puVar5);
		//   }
		//   uVar6 = FUN_00536414(puVar5);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)puVar5 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(uVar11,puVar5);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar5 + 9) != -1) &&
		//            ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(lVar8 + 0x18) != 0)) {
		//     if (plVar1 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar6 = FUN_00536400(puVar5);
		//     FUN_0053647c(puVar5);
		//     uVar7 = FUN_004e9ad8();
		//     if ((uVar6 & 1) == 0) {
		//       uVar2 = *(ushort *)(puVar5 + 9);
		//       if ((uVar7 & 1) == 0) {
		//         lVar8 = *plVar1 + (ulong)uVar2 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar8 + 0x128);
		//         puVar5 = *(undefined8 **)(lVar8 + 0x130);
		//       }
		//       else {
		//         lVar8 = FUN_0053647c(puVar5);
		//         lVar12 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar10 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar10 + -2) == lVar8) {
		//               puVar5 = (undefined8 *)(lVar12 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar10 = piVar10 + 4;
		//           } while (uVar6 < *(ushort *)(lVar12 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar8,(ulong)uVar2);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         puVar5 = (undefined8 *)puVar5[1];
		//       }
		//     }
		//     else {
		//       if ((uVar7 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar8 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar10 + -2) == puVar5[3]) {
		//               lVar8 = lVar8 + (ulong)(*piVar10 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar10 = piVar10 + 4;
		//           } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         lVar8 = FUN_004ebb78(plVar1);
		// code_r0x0071a6cc:
		//         uVar4 = *(undefined8 *)(lVar8 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar1,uVar11,puVar5);
		//   return;
		// }
	}

	// RVA: 0x71A28C
	public Vector3 get_direction() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$get_direction @ 0x71A28C
		// // UnityEngine_Vector3_o Ball__get_direction (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a28c(void)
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
		//   long lVar9;
		//   int *piVar10;
		//   long unaff_x19;
		//   ulong uVar11;
		//   long unaff_x20;
		//   undefined8 unaff_x21;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long *unaff_x24;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//   undefined1 auVar15 [16];
		//
		//   FUN_0051ea2c(0);
		//   lVar8 = *unaff_x24;
		//   *(undefined8 *)(unaff_x20 + 0x18) = unaff_x21;
		//   lVar8 = *(long *)(*(long *)(lVar8 + 0xb8) + 0x10);
		//   if (lVar8 != 0) {
		//     *(undefined8 *)(lVar8 + 0x20) = *(undefined8 *)(unaff_x19 + 0x20);
		//     return;
		//   }
		//   auVar15 = FUN_0051ea2c(0);
		//   lVar8 = auVar15._0_8_;
		//   lVar12 = *(long *)(lVar8 + 0x68);
		//   uVar11 = auVar15._8_8_ & 0xffffffff;
		//   if (lVar12 != 0) {
		//     lVar13 = *(long *)(lVar12 + 0x18);
		//     if (lVar13 != 0) {
		//       lVar14 = 0;
		//       do {
		//         lVar9 = *(long *)(lVar12 + lVar14 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar9 + 0x20);
		//         lVar3 = *(long *)(lVar9 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar9 + 0x10);
		//         if (*(short *)(lVar3 + 0x48) == -1) {
		//           FUN_005011d8(lVar3);
		//         }
		//         uVar6 = FUN_00536414(lVar3);
		//         if ((uVar6 & 1) == 0) {
		//           if (*(char *)(lVar3 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(uVar11,lVar3);
		//         }
		//         else if ((*(short *)(lVar3 + 0x48) == -1) ||
		//                 (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(lVar8 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar1,uVar11,lVar3);
		//         }
		//         else {
		//           if (plVar1 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))(plVar1,uVar11,*(undefined8 *)(lVar3 + 0x130));
		//               }
		//               else {
		//                 lVar3 = FUN_0053647c(lVar3);
		//                 lVar9 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar10 + -2) == lVar3) {
		//                       puVar5 = (undefined8 *)
		//                                (lVar9 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar10 = piVar10 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar5)(plVar1,uVar11,puVar5[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar7 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar9 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar9 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar10 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar10 + -2) == *(long *)(lVar3 + 0x18)) {
		//                       lVar9 = lVar9 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar10 = piVar10 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar9 + 0x11e));
		//                 }
		//                 lVar9 = FUN_004ebb78(plVar1);
		// code_r0x0071a470:
		//                 uVar4 = *(undefined8 *)(lVar9 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(plVar1,uVar11,puVar5);
		//             }
		//           }
		//         }
		//         lVar14 = lVar14 + 1;
		//       } while (lVar14 != lVar13);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(lVar8 + 0x20);
		//   puVar5 = *(undefined8 **)(lVar8 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar8 + 0x10);
		//   if (*(short *)(puVar5 + 9) == -1) {
		//     FUN_005011d8(puVar5);
		//   }
		//   uVar6 = FUN_00536414(puVar5);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)puVar5 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(uVar11,puVar5);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar5 + 9) != -1) &&
		//            ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(lVar8 + 0x18) != 0)) {
		//     if (plVar1 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar6 = FUN_00536400(puVar5);
		//     FUN_0053647c(puVar5);
		//     uVar7 = FUN_004e9ad8();
		//     if ((uVar6 & 1) == 0) {
		//       uVar2 = *(ushort *)(puVar5 + 9);
		//       if ((uVar7 & 1) == 0) {
		//         lVar8 = *plVar1 + (ulong)uVar2 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar8 + 0x128);
		//         puVar5 = *(undefined8 **)(lVar8 + 0x130);
		//       }
		//       else {
		//         lVar8 = FUN_0053647c(puVar5);
		//         lVar12 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar12 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar10 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar10 + -2) == lVar8) {
		//               puVar5 = (undefined8 *)(lVar12 + (ulong)(*piVar10 + (uint)uVar2) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar10 = piVar10 + 4;
		//           } while (uVar6 < *(ushort *)(lVar12 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar8,(ulong)uVar2);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         puVar5 = (undefined8 *)puVar5[1];
		//       }
		//     }
		//     else {
		//       if ((uVar7 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar8 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar10 + -2) == puVar5[3]) {
		//               lVar8 = lVar8 + (ulong)(*piVar10 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar10 = piVar10 + 4;
		//           } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//         }
		//         lVar8 = FUN_004ebb78(plVar1);
		// code_r0x0071a6cc:
		//         uVar4 = *(undefined8 *)(lVar8 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar1,uVar11,puVar5);
		//   return;
		// }
	}

	// RVA: 0x71A2E4
	public Vector2 get_direction2d() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$get_direction2d @ 0x71A2E4
		// // UnityEngine_Vector2_o Ball__get_direction2d (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a2e4(long param_1,undefined4 param_2)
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
		//           if (*(char *)(lVar3 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//           (*UNRECOVERED_JUMPTABLE_00)(param_2,lVar3);
		//         }
		//         else if ((*(short *)(lVar3 + 0x48) == -1) ||
		//                 (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//                  (*(long *)(param_1 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//           (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,lVar3);
		//         }
		//         else {
		//           if (plVar1 == (long *)0x0) goto code_r0x0071a594;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))(plVar1,param_2,*(undefined8 *)(lVar3 + 0x130));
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
		//                       goto code_r0x0071a4a8;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x0071a4a8:
		//                 (*(code *)*puVar5)(plVar1,param_2,puVar5[1]);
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
		//                       goto code_r0x0071a470;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 lVar8 = FUN_004ebb78(plVar1);
		// code_r0x0071a470:
		//                 uVar4 = *(undefined8 *)(lVar8 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(plVar1,param_2,puVar5);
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
		//     if (*(char *)((long)puVar5 + 0x4a) == '\x01') {
		// code_r0x0071a5e8:
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(param_2,puVar5);
		//       return;
		//     }
		//   }
		//   else if (((*(short *)(puVar5 + 9) != -1) &&
		//            ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(param_1 + 0x18) != 0)) {
		//     if (plVar1 == (long *)0x0) goto code_r0x0071a5e8;
		//     if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar6 = FUN_00536400(puVar5);
		//     FUN_0053647c(puVar5);
		//     uVar7 = FUN_004e9ad8();
		//     if ((uVar6 & 1) == 0) {
		//       uVar2 = *(ushort *)(puVar5 + 9);
		//       if ((uVar7 & 1) == 0) {
		//         lVar10 = *plVar1 + (ulong)uVar2 * 0x10;
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//         puVar5 = *(undefined8 **)(lVar10 + 0x130);
		//       }
		//       else {
		//         lVar10 = FUN_0053647c(puVar5);
		//         lVar11 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar9 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar10) {
		//               puVar5 = (undefined8 *)(lVar11 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar6 < *(ushort *)(lVar11 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar10,(ulong)uVar2);
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         puVar5 = (undefined8 *)puVar5[1];
		//       }
		//     }
		//     else {
		//       if ((uVar7 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar10 = *plVar1;
		//         if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           piVar9 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == puVar5[3]) {
		//               lVar10 = lVar10 + (ulong)(*piVar9 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar6 = uVar6 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar6 < *(ushort *)(lVar10 + 0x11e));
		//         }
		//         lVar10 = FUN_004ebb78(plVar1);
		// code_r0x0071a6cc:
		//         uVar4 = *(undefined8 *)(lVar10 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,puVar5);
		//   return;
		// }
	}

	// RVA: 0x71A354
	public void ResetState(Vector2 startPosition) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$ResetState @ 0x71A354
		// // void Ball__ResetState (Ball_o* __this, UnityEngine_Vector2_o startPosition, const MethodInfo* method);
		//
		// void FUN_0071a354(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (*(long *)(unaff_x20 + 0x18) != 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x0071a60c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(unaff_w19);
		//       return;
		//     }
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) {
		//       return;
		//     }
		//     uVar2 = FUN_00536400();
		//     FUN_0053647c();
		//     uVar3 = FUN_004e9ad8();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//       if ((uVar3 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c();
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x0071a700;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x0071a700:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//     else {
		//       if ((uVar3 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//               goto code_r0x0071a6cc;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// code_r0x0071a6cc:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)();
		//   return;
		// }
	}

	// RVA: 0x71A55C
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Update @ 0x71A55C
		// // void Ball__Update (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a55c(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   ulong in_x9;
		//   ulong in_x10;
		//   long in_x11;
		//   int *piVar8;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *pcVar9;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//
		// code_r0x0071a55c:
		//   piVar8 = (int *)(in_x11 + 8);
		//   do {
		//     if (*(long *)(piVar8 + -2) == param_3) {
		//       lVar6 = param_1 + (ulong)(*piVar8 + param_4) * 0x10 + 0x128;
		//       goto code_r0x0071a470;
		//     }
		//     in_x10 = in_x10 + 1;
		//     piVar8 = piVar8 + 4;
		//   } while (in_x10 < in_x9);
		// code_r0x0071a57c:
		//   lVar6 = FUN_004ebb78(unaff_x21);
		// code_r0x0071a470:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
		//   do {
		//     puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//     (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3);
		// code_r0x0071a5b4:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       unaff_x22 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x22 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x22);
		//       }
		//       uVar4 = FUN_00536414(unaff_x22);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x22 + 0x4a) != '\x01') goto code_r0x0071a5a4;
		// code_r0x0071a594:
		//       (*pcVar9)(unaff_w19,unaff_x22);
		//     }
		//     if ((*(short *)(unaff_x22 + 0x48) == -1) ||
		//        (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// code_r0x0071a5a4:
		//       (*pcVar9)(unaff_x21,unaff_w19,unaff_x22);
		//       goto code_r0x0071a5b4;
		//     }
		//     if (unaff_x21 == (long *)0x0) goto code_r0x0071a594;
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto code_r0x0071a5b4;
		//     uVar4 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//       if ((uVar5 & 1) == 0) {
		//         lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//         (**(code **)(lVar6 + 0x128))(unaff_x21,unaff_w19,*(undefined8 *)(lVar6 + 0x130));
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(unaff_x22);
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x0071a4a8;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// code_r0x0071a4a8:
		//         (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3[1]);
		//       }
		//       goto code_r0x0071a5b4;
		//     }
		//     if ((uVar5 & 1) != 0) break;
		//     uVar2 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//   } while( true );
		//   param_1 = *unaff_x21;
		//   param_3 = *(long *)(unaff_x22 + 0x18);
		//   param_4 = (uint)*(ushort *)(unaff_x22 + 0x48);
		//   in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//   if (in_x9 != 0) goto code_r0x0071a554;
		//   goto code_r0x0071a57c;
		// code_r0x0071a554:
		//   in_x11 = *(long *)(param_1 + 0xb0);
		//   in_x10 = 0;
		//   goto code_r0x0071a55c;
		// }
	}

	// RVA: 0x71ABF4
	private void DoDestroy() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$DoDestroy @ 0x71ABF4
		// // void Ball__DoDestroy (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071abf4(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long unaff_x21;
		//
		//   UNRECOVERED_JUMPTABLE = *(code **)(unaff_x21 + 0xe58);
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     UNRECOVERED_JUMPTABLE =
		//          (code *)FUN_00554b40(
		//                              "UnityEngine.GUIClip::Unclip_Vector2_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                              );
		//     if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//       uVar1 = FUN_0051ff98(
		//                           "UnityEngine.GUIClip::Unclip_Vector2_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                           );
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     *(code **)(unaff_x21 + 0xe58) = UNRECOVERED_JUMPTABLE;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071ac50. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(param_1,param_2);
		//   return;
		// }
	}

	// RVA: 0x71ABFC
	private void LateUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$LateUpdate @ 0x71ABFC
		// // void Ball__LateUpdate (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071abfc(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x21;
		//
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     UNRECOVERED_JUMPTABLE =
		//          (code *)FUN_00554b40(
		//                              "UnityEngine.GUIClip::Unclip_Vector2_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                              );
		//     if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//       uVar1 = FUN_0051ff98(
		//                           "UnityEngine.GUIClip::Unclip_Vector2_Injected(UnityEngine.Vector2&,UnityEngine.Vector2&)"
		//                           );
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     *(code **)(unaff_x21 + 0xe58) = UNRECOVERED_JUMPTABLE;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071ac50. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)(param_1);
		//   return;
		// }
	}

	// RVA: 0x71ACD4
	private void RotateSkin(float vel) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$RotateSkin @ 0x71ACD4
		// // void Ball__RotateSkin (Ball_o* __this, float vel, const MethodInfo* method);
		//
		// void FUN_0071acd4(void)
		//
		// {
		//   long unaff_x21;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   FUN_0051e99c();
		//   *(code **)(unaff_x21 + 0xe60) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x0071acf4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x71AEF8
	public void UpdateSkinDirection() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$UpdateSkinDirection @ 0x71AEF8
		// // void Ball__UpdateSkinDirection (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071aef8(long param_1,long param_2,undefined8 param_3,undefined8 param_4)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   undefined8 in_stack_00000000;
		//   undefined8 uStack0000000000000008;
		//
		//   uVar1 = **(undefined8 **)(param_1 + 0xb8);
		//   uStack0000000000000008 = in_stack_00000000;
		//   if ((bRam00000000014c8e7b & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144e320);
		//     bRam00000000014c8e7b = 1;
		//   }
		//   lVar2 = *(long *)PTR_DAT_01434ec0;
		//   *(undefined8 *)(param_2 + 0x10) = **(undefined8 **)(lVar2 + 0xb8);
		//   *(undefined8 *)(param_2 + 0x20) = **(undefined8 **)(lVar2 + 0xb8);
		//   FUN_006f7784(param_2,0);
		//   *(undefined8 *)(param_2 + 0x10) = param_3;
		//   *(undefined8 *)(param_2 + 0x18) = param_4;
		//   *(undefined8 *)(param_2 + 0x20) = uVar1;
		//   return;
		// }
	}

	// RVA: 0x71AF4C
	private void OnCollisionEnter(Collision collision) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$OnCollisionEnter @ 0x71AF4C
		// // void Ball__OnCollisionEnter (Ball_o* __this, UnityEngine_Collision_o* collision, const MethodInfo* method);
		//
		// void FUN_0071af4c(void)
		//
		// {
		//   undefined1 in_w8;
		//   long lVar1;
		//   undefined8 unaff_x19;
		//   undefined8 unaff_x20;
		//   undefined8 unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//
		//   *(undefined1 *)(unaff_x23 + 0xe7b) = in_w8;
		//   lVar1 = *(long *)PTR_DAT_01434ec0;
		//   *(undefined8 *)(unaff_x22 + 0x10) = **(undefined8 **)(lVar1 + 0xb8);
		//   *(undefined8 *)(unaff_x22 + 0x20) = **(undefined8 **)(lVar1 + 0xb8);
		//   FUN_006f7784();
		//   *(undefined8 *)(unaff_x22 + 0x10) = unaff_x21;
		//   *(undefined8 *)(unaff_x22 + 0x18) = unaff_x20;
		//   *(undefined8 *)(unaff_x22 + 0x20) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0x71B418
	public void PlayWhistleSound() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$PlayWhistleSound @ 0x71B418
		// // void Ball__PlayWhistleSound (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071b418(undefined4 param_1,undefined4 param_2,long param_3,long param_4)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//   undefined8 uStack_30;
		//   undefined8 uStack_28;
		//   undefined4 uStack_20;
		//   undefined4 uStack_1c;
		//   undefined4 uStack_18;
		//   undefined4 uStack_14;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   if ((bRam00000000014c8df1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145fc98);
		//     bRam00000000014c8df1 = 1;
		//   }
		//   FUN_00711e58();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack_20 = param_1;
		//   uStack_1c = param_2;
		//   uStack_18 = unaff_s10;
		//   uStack_14 = unaff_s11;
		//   if ((bRam00000000014c8e09 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142c798);
		//     bRam00000000014c8e09 = 1;
		//   }
		//   uStack_30 = 0;
		//   uStack_28 = 0;
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar6);
		//   if (iVar3 == 7) {
		//     if (param_4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uStack_10 = CONCAT44(param_2,param_1);
		//     FUN_007241d8(param_4,&uStack_10,param_3,0,0,0,0);
		//     if (param_3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = func_0x00bd798c(*(undefined8 *)(param_3 + 0x20),0);
		//     if ((uVar4 & 1) == 0) {
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_10 = 0;
		//       FUN_0070e2c4(lVar6,&uStack_10);
		//       uVar4 = func_0x00ba3464(uStack_10 & 0xffffffff,uStack_10._4_4_,&uStack_20,0);
		//       if ((uVar4 & 1) != 0) {
		//         uStack_10 = 0;
		//         uStack_8 = 0;
		//         FUN_0071aa7c(&uStack_10);
		//         uStack_28 = uStack_8;
		//         uStack_30 = uStack_10;
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uStack_10 = 0;
		//         FUN_0070e2c4(lVar6,&uStack_10);
		//         uVar4 = func_0x00ba3464(uStack_10 & 0xffffffff,uStack_10._4_4_,&uStack_30,0);
		//         uVar2 = uStack_1c;
		//         uVar1 = uStack_20;
		//         if ((uVar4 & 1) != 0) {
		//           uVar5 = *(undefined8 *)(param_3 + 0x20);
		//           if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_00716518(uVar1,uVar2,uStack_18,uStack_14,uVar5);
		//         }
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x71B4B4
	public void PlayKickSound() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$PlayKickSound @ 0x71B4B4
		// // void Ball__PlayKickSound (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071b4b4(undefined4 param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   undefined4 uVar8;
		//   undefined4 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined4 uStack_20;
		//   undefined4 uStack_1c;
		//   undefined4 uStack_18;
		//   undefined4 uStack_14;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   if ((bRam00000000014c8e82 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01438b88);
		//     bRam00000000014c8e82 = 1;
		//   }
		//   puVar1 = PTR_DAT_0142e930;
		//   lVar3 = *(long *)PTR_DAT_0142e930;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar1;
		//   }
		//   lVar5 = *(long *)PTR_DAT_01446000;
		//   uVar6 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x18);
		//   if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar5);
		//   }
		//   uVar4 = FUN_00717aec();
		//   uStack_10 = in_stack_00000000;
		//   uStack_8 = in_stack_00000008;
		//   uStack_20 = param_1;
		//   uStack_1c = param_2;
		//   uStack_18 = param_3;
		//   uStack_14 = param_4;
		//   if ((bRam00000000014c8e83 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01456ff8);
		//     bRam00000000014c8e83 = 1;
		//   }
		//   FUN_00711e58();
		//   uVar7 = *(undefined8 *)PTR_DAT_0145bdf0;
		//   if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar7 = FUN_008f1c98(uVar7,0);
		//   lVar3 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   lVar3 = FUN_0071b840(uVar4,uVar7);
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar5 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = FUN_0070e7c0(lVar5);
		//   if (iVar2 == 8) {
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       uVar8 = func_0x00ba33bc(&uStack_20,0);
		//       FUN_0051ea2c(0);
		//       uRam0000000000000014 = uVar8;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000010 = uVar8;
		//       uVar8 = func_0x00ba33cc(&uStack_20,0);
		//       FUN_0051ea2c(0);
		//       uRam000000000000001c = uVar8;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       *(undefined1 *)(lVar3 + 0x51) = 1;
		//       uVar8 = func_0x00ba33bc(&uStack_20,0);
		//       *(undefined4 *)(lVar3 + 0x10) = uVar8;
		//       *(undefined4 *)(lVar3 + 0x14) = uVar8;
		//       uVar8 = func_0x00ba33cc(&uStack_20,0);
		//       *(undefined4 *)(lVar3 + 0x1c) = uVar8;
		//     }
		//     *(undefined4 *)(lVar3 + 0x18) = uVar8;
		//     uVar7 = func_0x00ba3350(&uStack_20,0);
		//     uVar8 = func_0x00ba3358(&uStack_20,0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//       lVar5 = 0x20;
		//       uVar9 = func_0x00ba339c(0x20,0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       lVar5 = lVar3 + 0x20;
		//       uVar9 = func_0x00ba339c(lVar5,0);
		//     }
		//     uVar10 = func_0x00ba33ac(lVar5,0);
		//     uVar11 = func_0x00ba3274(uVar7,0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined4 *)(lVar3 + 0x20) = uVar11;
		//     *(undefined4 *)(lVar3 + 0x24) = uVar8;
		//     *(undefined4 *)(lVar3 + 0x28) = uVar9;
		//     *(undefined4 *)(lVar3 + 0x2c) = uVar10;
		//   }
		//   else if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = *(undefined4 *)(lVar3 + 0x20);
		//   uVar10 = *(undefined4 *)(lVar3 + 0x24);
		//   uVar9 = *(undefined4 *)(lVar3 + 0x28);
		//   uVar8 = *(undefined4 *)(lVar3 + 0x2c);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00717b8c(uVar11,uVar10,uVar9,uVar8,uVar6,uVar4);
		//   return;
		// }
	}

	// RVA: 0x71B37C
	public void PlayPoleSound() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$PlayPoleSound @ 0x71B37C
		// // void Ball__PlayPoleSound (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071b37c(ulong param_1,undefined1 param_2 [16],undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   undefined8 uVar6;
		//   long unaff_x19;
		//   long lVar7;
		//   long unaff_x20;
		//   long unaff_x22;
		//   undefined4 uVar8;
		//   undefined8 uStack_30;
		//   undefined8 uStack_28;
		//   undefined4 uStack_20;
		//   undefined4 uStack_1c;
		//   undefined4 uStack_18;
		//   undefined4 uStack_14;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144e6c8);
		//     *(undefined1 *)(unaff_x22 + 0xe81) = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0143e520 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0143e520 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = FUN_0071b428();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   if ((bRam00000000014c8df1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145fc98);
		//     bRam00000000014c8df1 = 1;
		//   }
		//   FUN_00711e58();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uStack_20 = uVar8;
		//   uStack_1c = param_3;
		//   uStack_18 = param_4;
		//   uStack_14 = param_5;
		//   if ((bRam00000000014c8e09 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142c798);
		//     bRam00000000014c8e09 = 1;
		//   }
		//   uStack_30 = 0;
		//   uStack_28 = 0;
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar7 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar7);
		//   if (iVar4 == 7) {
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uStack_10 = CONCAT44(param_3,uVar8);
		//     uStack_8 = CONCAT44(param_5,param_4);
		//     FUN_007241d8();
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x00bd798c(*(undefined8 *)(unaff_x20 + 0x20),0);
		//     if ((uVar5 & 1) == 0) {
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uStack_10 = 0;
		//       FUN_0070e2c4(lVar7,&uStack_10);
		//       uVar5 = func_0x00ba3464(uStack_10 & 0xffffffff,uStack_10._4_4_,&uStack_20,0);
		//       if ((uVar5 & 1) != 0) {
		//         uStack_10 = 0;
		//         uStack_8 = 0;
		//         FUN_0071aa7c(&uStack_10);
		//         uStack_28 = uStack_8;
		//         uStack_30 = uStack_10;
		//         if (lVar7 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uStack_10 = 0;
		//         FUN_0070e2c4(lVar7,&uStack_10);
		//         uVar5 = func_0x00ba3464(uStack_10 & 0xffffffff,uStack_10._4_4_,&uStack_30,0);
		//         uVar3 = uStack_14;
		//         uVar2 = uStack_18;
		//         uVar1 = uStack_1c;
		//         uVar8 = uStack_20;
		//         if ((uVar5 & 1) != 0) {
		//           uVar6 = *(undefined8 *)(unaff_x20 + 0x20);
		//           if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_00716518(uVar8,uVar1,uVar2,uVar3,uVar6);
		//         }
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x71B5D0
	public void Shot(Vector3 shotDirection, float shotSpeed, bool isDribbling, bool sound = True) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Shot @ 0x71B5D0
		// // void Ball__Shot (Ball_o* __this, UnityEngine_Vector3_o shotDirection, float shotSpeed, bool isDribbling, bool sound, const MethodInfo* method);
		//
		// void FUN_0071b5d0(long param_1,long param_2)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//
		//   uVar3 = **(undefined8 **)(param_1 + 0xdf0);
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar3,0);
		//   lVar2 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   lVar2 = FUN_0071b840();
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar4 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = FUN_0070e7c0(lVar4);
		//   if (iVar1 == 8) {
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//       uRam0000000000000051 = 1;
		//       uVar5 = func_0x00ba33bc();
		//       FUN_0051ea2c(0);
		//       uRam0000000000000014 = uVar5;
		//       FUN_0051ea2c(0);
		//       uRam0000000000000010 = uVar5;
		//       uVar5 = func_0x00ba33cc();
		//       FUN_0051ea2c(0);
		//       uRam000000000000001c = uVar5;
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       *(undefined1 *)(lVar2 + 0x51) = 1;
		//       uVar5 = func_0x00ba33bc();
		//       *(undefined4 *)(lVar2 + 0x10) = uVar5;
		//       *(undefined4 *)(lVar2 + 0x14) = uVar5;
		//       uVar5 = func_0x00ba33cc();
		//       *(undefined4 *)(lVar2 + 0x1c) = uVar5;
		//     }
		//     *(undefined4 *)(lVar2 + 0x18) = uVar5;
		//     uVar3 = func_0x00ba3350();
		//     uVar5 = func_0x00ba3358();
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//       lVar4 = 0x20;
		//       uVar6 = func_0x00ba339c(0x20,0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       lVar4 = lVar2 + 0x20;
		//       uVar6 = func_0x00ba339c(lVar4,0);
		//     }
		//     uVar7 = func_0x00ba33ac(lVar4,0);
		//     uVar8 = func_0x00ba3274(uVar3,0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined4 *)(lVar2 + 0x20) = uVar8;
		//     *(undefined4 *)(lVar2 + 0x24) = uVar5;
		//     *(undefined4 *)(lVar2 + 0x28) = uVar6;
		//     *(undefined4 *)(lVar2 + 0x2c) = uVar7;
		//   }
		//   else if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = *(undefined4 *)(lVar2 + 0x20);
		//   uVar7 = *(undefined4 *)(lVar2 + 0x24);
		//   uVar6 = *(undefined4 *)(lVar2 + 0x28);
		//   uVar5 = *(undefined4 *)(lVar2 + 0x2c);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00717b8c(uVar8,uVar7,uVar6,uVar5);
		//   return;
		// }
	}

	// RVA: 0x71B7B4
	public void Shot(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Shot @ 0x71B7B4
		// // void Ball__Shot (Ball_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// void FUN_0071b7b4(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   long unaff_x21;
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//
		//   uVar1 = func_0x00ba3274(0);
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(unaff_x21 + 0x20) = uVar1;
		//   *(undefined4 *)(unaff_x21 + 0x24) = param_2;
		//   *(undefined4 *)(unaff_x21 + 0x28) = param_3;
		//   *(undefined4 *)(unaff_x21 + 0x2c) = param_4;
		//   uVar4 = *(undefined4 *)(unaff_x21 + 0x20);
		//   uVar3 = *(undefined4 *)(unaff_x21 + 0x24);
		//   uVar2 = *(undefined4 *)(unaff_x21 + 0x28);
		//   uVar1 = *(undefined4 *)(unaff_x21 + 0x2c);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00717b8c(uVar4,uVar3,uVar2,uVar1);
		//   return;
		// }
	}

	// RVA: 0x71A3C0
	public void Stop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Stop @ 0x71A3C0
		// // void Ball__Stop (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071a3c0(long param_1,undefined8 param_2,long param_3,int param_4)
		//
		// {
		//   undefined1 in_CY;
		//   long lVar1;
		//   undefined8 *puVar2;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//
		//   do {
		//     if ((bool)in_CY) {
		//       lVar1 = FUN_004ebb78();
		// code_r0x0071a6cc:
		//       puVar2 = (undefined8 *)FUN_00501104(*(undefined8 *)(lVar1 + 8));
		//                     /* WARNING: Could not recover jumptable at 0x0071a638. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*(code *)*puVar2)();
		//       return;
		//     }
		//     if (*(long *)(in_x11 + 2) == param_3) {
		//       lVar1 = param_1 + (ulong)(uint)(in_x11[4] + param_4) * 0x10 + 0x128;
		//       goto code_r0x0071a6cc;
		//     }
		//     in_x10 = in_x10 + 1;
		//     in_CY = in_x9 <= in_x10;
		//     in_x11 = in_x11 + 4;
		//   } while( true );
		// }
	}

	// RVA: 0x71B928
	public bool Raycast(Vector3 screenPoint, float sphereRadius) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$Raycast @ 0x71B928
		// // bool Ball__Raycast (Ball_o* __this, UnityEngine_Vector3_o screenPoint, float sphereRadius, const MethodInfo* method);
		//
		// void FUN_0071b928(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 unaff_x19;
		//   long lVar2;
		//   long *plVar3;
		//
		//   lVar2 = *(long *)(param_1 + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *(long *)(lVar2 + 0x20);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0071de10(lVar2);
		//   puVar1 = PTR_DAT_0143e520;
		//   lVar2 = *(long *)PTR_DAT_0143e520;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   lVar2 = *(long *)(*(long *)(lVar2 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar3 = *(long **)(lVar2 + 0x18);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar3 + 600))(plVar3);
		//   lVar2 = *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x10);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar2 + 0x10) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0x71BA80
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ball$$.ctor @ 0x71BA80
		// // void Ball___ctor (Ball_o* __this, const MethodInfo* method);
		//
		// void FUN_0071ba80(undefined8 param_1)
		//
		// {
		//   byte bVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long *plVar8;
		//   undefined4 uStack000000000000000c;
		//   undefined8 uStack_28;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   FUN_004e25e0();
		//   uStack000000000000000c = FUN_0070e7c0(param_1);
		//   uVar4 = FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//   uVar4 = func_0x00bdc19c(*(undefined8 *)PTR_DAT_0145a9c8,uVar4,0);
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar5,uVar4,0);
		//   FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_01449240);
		//   FUN_00557724();
		//   uStack_20 = uVar5;
		//   uStack_18 = uVar4;
		//   if ((bRam00000000014c8e84 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014553f8);
		//     bRam00000000014c8e84 = 1;
		//   }
		//   FUN_00711e58();
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar7 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = FUN_0070e7c0(lVar7);
		//   puVar2 = PTR_DAT_0143e520;
		//   if (iVar3 != 0xc) {
		//     lVar7 = *(long *)PTR_DAT_0143e520;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar7 = *(long *)puVar2;
		//     }
		//     lVar7 = *(long *)(*(long *)(lVar7 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar8 + 0x248))(plVar8,*(undefined8 *)(*plVar8 + 0x250));
		//     lVar7 = *(long *)(*(long *)(*(long *)puVar2 + 0xb8) + 0x10);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = *(long **)(lVar7 + 0x18);
		//     if (plVar8 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar8 = (long *)(**(code **)(*plVar8 + 0x238))(plVar8,*(undefined8 *)(*plVar8 + 0x240));
		//     if (plVar8 != (long *)0x0) {
		//       lVar6 = *plVar8;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar6 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar6 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&uStack_28,*(undefined8 *)(lVar6 + 0x40));
		//         uVar4 = FUN_0051f818(uStack_28);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&uStack_28);
		//         plVar8 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar7 + 0x10) = plVar8;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00711e58();
		//     FUN_0071808c();
		//   }
		//   return;
		// }
	}
}
