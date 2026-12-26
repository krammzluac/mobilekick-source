// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3863 | Namespace: (global) | Type: GkController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class GkController : BasePlayerController
{
	// Fields
	public static GkController current; // 0x0
	private Area2D _selArea; // 0x168
	private bool _turn; // 0x170
	private float _collisionTime; // 0x174
	private bool _ballControlOk; // 0x178
	private bool _savedTriggerOk; // 0x179
	private Transform _controlObj; // 0x180
	private bool _isReady; // 0x188
	private Vector3 _shotTarget; // 0x18C
	private Vector2 _shotTarget2d; // 0x198
	private bool _reverseJump; // 0x1A0
	private float _maxJumpDistance; // 0x1A4
	private float _reflexDuration; // 0x1A8
	private bool _lowPerformance; // 0x1AC
	private GkAction _action; // 0x1B0

	// Properties
	public bool isReady { get; }
	public GkAction action { get; }

	// Methods

	// RVA: 0x7401AC
	public static void SetCurrent(GkController controller) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$SetCurrent @ 0x7401AC
		// // void GkController__SetCurrent (GkController_o* controller, const MethodInfo* method);
		//
		// long FUN_007401ac(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8(**(undefined8 **)(param_1 + 0xf48));
		//   FUN_007c9ecc(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740318
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$Awake @ 0x740318
		// // void GkController__Awake (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00740318(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0145bf40;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//       lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       *(long *)(lVar7 + 0x20) = unaff_x21;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,lVar7,*(undefined8 *)(*plVar5 + 0x740));
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       lVar7 = *unaff_x24;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       lVar7 = FUN_007ca688();
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//       {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar5[4] = lVar7;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar5 != (long *)0x0) {
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar7);
		//         if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar7);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//       }
		//       plVar4 = (long *)0x0;
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//       FUN_007c24b0(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//     FUN_007cdc74(plVar4,0);
		//   }
		// code_r0x0073f48c:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar7);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740324
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$Start @ 0x740324
		// // void GkController__Start (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00740324(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0145bf40;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//       lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       *(long *)(lVar7 + 0x20) = unaff_x21;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,lVar7,*(undefined8 *)(*plVar5 + 0x740));
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       lVar7 = *unaff_x24;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       lVar7 = FUN_007ca688();
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//       {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar5[4] = lVar7;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar5 != (long *)0x0) {
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar7);
		//         if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar7);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//       }
		//       plVar4 = (long *)0x0;
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//       FUN_007c24b0(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//     FUN_007cdc74(plVar4,0);
		//   }
		// code_r0x0073f48c:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar7);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x74037C
	public void ResetState(Vector2 startPosition) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$ResetState @ 0x74037C
		// // void GkController__ResetState (GkController_o* __this, UnityEngine_Vector2_o startPosition, const MethodInfo* method);
		//
		// long FUN_0074037c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           while( true ) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) != 0) {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//               FUN_007cdd90(plVar4,0);
		//               goto code_r0x0073f48c;
		//             }
		//             uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) != 0) {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//               FUN_007c276c(plVar4,0);
		//               goto code_r0x0073f48c;
		//             }
		//             uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) != 0) {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//               FUN_007cae90(plVar4,0);
		//               goto code_r0x0073f48c;
		//             }
		//             uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) != 0) {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//               FUN_0078a310(plVar4,0);
		//               goto code_r0x0073f48c;
		//             }
		//             uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) != 0) {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//               func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//               goto code_r0x0073f48c;
		//             }
		//             uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             lVar8 = *unaff_x24;
		//             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar8);
		//             }
		//             uVar3 = FUN_007ca538();
		//             if ((uVar3 & 1) != 0) {
		//               if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               lVar8 = FUN_007ca264();
		//               lVar1 = *unaff_x23;
		//               uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar1);
		//               }
		//               plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//               if (lVar8 == 0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(int *)(lVar8 + 0x18) == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               lVar1 = *(long *)(lVar8 + 0x20);
		//               if (plVar5 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((lVar1 != 0) &&
		//                  (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if ((int)plVar5[3] == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar5[4] = lVar1;
		//               if (*(uint *)(lVar8 + 0x18) < 2) {
		//                 uVar2 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               lVar8 = *(long *)(lVar8 + 0x28);
		//               if ((lVar8 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if (*(uint *)(plVar5 + 3) < 2) {
		//                 uVar2 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar5[5] = lVar8;
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740))
		//               ;
		//               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_0051ea2c();
		//               }
		//               if ((unaff_x20 != 0) &&
		//                  (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//                 uVar7 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               if ((int)plVar4[3] == 0) {
		//                 uVar7 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               plVar4[4] = unaff_x20;
		//               plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar8);
		//               }
		//               if (plVar5 == (long *)0x0) goto code_r0x00740658;
		//               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//               if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//               uVar2 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar2,0,0);
		//               goto DAT_00740650;
		//             }
		//             uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             lVar8 = *unaff_x24;
		//             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar8);
		//             }
		//             uVar3 = FUN_007ca538();
		//             lVar8 = *unaff_x24;
		//             if ((uVar3 & 1) != 0) {
		//               if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar8);
		//               }
		//               lVar8 = FUN_007ca264();
		//               lVar1 = *unaff_x23;
		//               uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//                 FUN_005013d0(lVar1);
		//               }
		//               plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//               if (lVar8 == 0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if (*(int *)(lVar8 + 0x18) == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               lVar8 = *(long *)(lVar8 + 0x20);
		//               if (plVar5 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               if ((lVar8 != 0) &&
		//                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//                 uVar2 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               if ((int)plVar5[3] == 0) {
		//                 uVar2 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar2,0,0);
		//               }
		//               plVar5[4] = lVar8;
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740))
		//               ;
		//               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//               if (plVar4 == (long *)0x0) {
		//                 FUN_0051ea2c();
		//               }
		//               if ((unaff_x20 != 0) &&
		//                  (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//                 uVar7 = FUN_0051fe50();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               if ((int)plVar4[3] == 0) {
		//                 uVar7 = FUN_0051f84c();
		//                 FUN_0051e99c(uVar7,0,0);
		//               }
		//               plVar4[4] = unaff_x20;
		//               plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar8);
		//               }
		//               if (plVar5 == (long *)0x0) goto code_r0x00740658;
		//               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//               if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//               uVar2 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar2,0,0);
		//               goto DAT_00740650;
		//             }
		//             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar8);
		//             }
		//             lVar8 = FUN_007ca298();
		//             lVar1 = *unaff_x23;
		//             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             uVar3 = FUN_008f1d38(lVar8,0,0);
		//             if ((uVar3 & 1) != 0) break;
		//             uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             FUN_004e25e0();
		//             uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//             FUN_004e25e0(uVar2,0);
		//             FUN_004e26cc(uVar2,uVar7);
		//             FUN_004e2a50(uVar2,0,uVar7);
		//             unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//             unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//             func_0x009de5b8(unaff_x20,unaff_x19,0);
		//             FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01439c58);
		//             FUN_00557724();
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//           if (plVar5 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//             uVar2 = FUN_0051fe50();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           if ((int)plVar5[3] == 0) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           plVar5[4] = (long)unaff_x21;
		//           if ((lVar8 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//             uVar2 = FUN_0051fe50();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           if (*(uint *)(plVar5 + 3) < 2) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           plVar5[5] = lVar8;
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           lVar1 = *unaff_x24;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar8 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//             uVar7 = FUN_0051fe50();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           if ((int)plVar4[3] == 0) {
		//             uVar7 = FUN_0051f84c();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           plVar4[4] = lVar8;
		//           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar8);
		//           }
		//           if (plVar5 != (long *)0x0) {
		//             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//             if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//             uVar2 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar2,0,0);
		// DAT_00740650:
		//             func_0x005fd748(&stack0x00000008);
		//           }
		// code_r0x00740658:
		//           plVar4 = (long *)0x0;
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//           FUN_007c364c(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//         FUN_0078a5f8(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//       FUN_0078a464(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//     FUN_007ca044(plVar4,0);
		//   }
		// code_r0x0073f48c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740518
	public void SadnessAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$SadnessAnim @ 0x740518
		// // void GkController__SadnessAnim (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00740518(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051e99c();
		//   *(undefined8 *)(unaff_x23 + 0x20) = unaff_x21;
		//   if (unaff_x22 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x22 + 0x738))();
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar6 = *unaff_x24;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   lVar6 = FUN_007ca688();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar2[4] = lVar6;
		//   plVar2 = (long *)FUN_007ca114(uVar1,plVar2,0);
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar2,lVar6);
		//     if (plVar5 != (long *)0x0) goto code_r0x0073f48c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0073f48c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar5,lVar6);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7405D8
	public void EnjoyAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$EnjoyAnim @ 0x7405D8
		// // void GkController__EnjoyAnim (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_007405d8(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar5;
		//   long unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051e99c(param_1,param_2,0);
		//   *(undefined8 *)(unaff_x23 + 0x20) = unaff_x20;
		//   plVar2 = (long *)FUN_007ca114();
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     plVar3 = (long *)FUN_0052cb94(plVar2,lVar5);
		//     if (plVar3 != (long *)0x0) goto code_r0x0073f48c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar5);
		//     uVar4 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar3 = (long *)0x0;
		// code_r0x0073f48c:
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar5);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//     uVar4 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740644
	public void ReadyAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$ReadyAnim @ 0x740644
		// // void GkController__ReadyAnim (GkController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0073f4a8) */
		// /* WARNING: Removing unreachable block (ram,0x0073f4b8) */
		//
		// undefined8 FUN_00740644(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//
		//   FUN_0051e99c(param_1,0,0);
		//   func_0x005fd748(&stack0x00000008);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x74069C
	public void SelectArea(Area2D area) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$SelectArea @ 0x74069C
		// // void GkController__SelectArea (GkController_o* __this, Area2D_o* area, const MethodInfo* method);
		//
		// long FUN_0074069c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       while( true ) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//           FUN_007cdd90(plVar4,0);
		//           goto code_r0x0073f48c;
		//         }
		//         uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//           FUN_007c276c(plVar4,0);
		//           goto code_r0x0073f48c;
		//         }
		//         uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//           FUN_007cae90(plVar4,0);
		//           goto code_r0x0073f48c;
		//         }
		//         uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//           FUN_0078a310(plVar4,0);
		//           goto code_r0x0073f48c;
		//         }
		//         uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//           func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//           goto code_r0x0073f48c;
		//         }
		//         uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         lVar8 = *unaff_x24;
		//         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar8);
		//         }
		//         uVar3 = FUN_007ca538();
		//         if ((uVar3 & 1) != 0) {
		//           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           lVar8 = FUN_007ca264();
		//           lVar1 = *unaff_x23;
		//           uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar8 + 0x18) == 0) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           lVar1 = *(long *)(lVar8 + 0x20);
		//           if (plVar5 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar1 != 0) &&
		//              (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//             uVar2 = FUN_0051fe50();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           if ((int)plVar5[3] == 0) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           plVar5[4] = lVar1;
		//           if (*(uint *)(lVar8 + 0x18) < 2) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           lVar8 = *(long *)(lVar8 + 0x28);
		//           if ((lVar8 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//             uVar2 = FUN_0051fe50();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           if (*(uint *)(plVar5 + 3) < 2) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           plVar5[5] = lVar8;
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           if ((unaff_x20 != 0) &&
		//              (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//             uVar7 = FUN_0051fe50();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           if ((int)plVar4[3] == 0) {
		//             uVar7 = FUN_0051f84c();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           plVar4[4] = unaff_x20;
		//           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar8);
		//           }
		//           if (plVar5 == (long *)0x0) goto code_r0x00740658;
		//           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//           if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		//           goto DAT_00740650;
		//         }
		//         uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         lVar8 = *unaff_x24;
		//         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar8);
		//         }
		//         uVar3 = FUN_007ca538();
		//         lVar8 = *unaff_x24;
		//         if ((uVar3 & 1) != 0) {
		//           if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           lVar8 = FUN_007ca264();
		//           lVar1 = *unaff_x23;
		//           uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(lVar8 + 0x18) == 0) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           lVar8 = *(long *)(lVar8 + 0x20);
		//           if (plVar5 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           if ((lVar8 != 0) &&
		//              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//             uVar2 = FUN_0051fe50();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           if ((int)plVar5[3] == 0) {
		//             uVar2 = FUN_0051f84c();
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           plVar5[4] = lVar8;
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           if (plVar4 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           if ((unaff_x20 != 0) &&
		//              (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//             uVar7 = FUN_0051fe50();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           if ((int)plVar4[3] == 0) {
		//             uVar7 = FUN_0051f84c();
		//             FUN_0051e99c(uVar7,0,0);
		//           }
		//           plVar4[4] = unaff_x20;
		//           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar8);
		//           }
		//           if (plVar5 == (long *)0x0) goto code_r0x00740658;
		//           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//           if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		//           goto DAT_00740650;
		//         }
		//         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar8);
		//         }
		//         lVar8 = FUN_007ca298();
		//         lVar1 = *unaff_x23;
		//         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         uVar3 = FUN_008f1d38(lVar8,0,0);
		//         if ((uVar3 & 1) != 0) break;
		//         uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         FUN_004e25e0();
		//         uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//         FUN_004e25e0(uVar2,0);
		//         FUN_004e26cc(uVar2,uVar7);
		//         FUN_004e2a50(uVar2,0,uVar7);
		//         unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//         unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//         func_0x009de5b8(unaff_x20,unaff_x19,0);
		//         FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01439c58);
		//         FUN_00557724();
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar5[4] = (long)unaff_x21;
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(plVar5 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar5[5] = lVar8;
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar4[4] = lVar8;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 != (long *)0x0) {
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//         if (plVar4 != (long *)0x0) goto code_r0x0073f48c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		// DAT_00740650:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x00740658:
		//       plVar4 = (long *)0x0;
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//       FUN_007c364c(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//     FUN_0078a5f8(plVar4,0);
		//   }
		// code_r0x0073f48c:
		//   lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar8);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar8);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7406A4
	private void FixedUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$FixedUpdate @ 0x7406A4
		// // void GkController__FixedUpdate (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_007406a4(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//   FUN_0078a5f8(plVar3,0);
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar4);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar4);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740910
	private void LateUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$LateUpdate @ 0x740910
		// // void GkController__LateUpdate (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00740910(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 uVar8;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     lVar7 = *unaff_x24;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     uVar2 = FUN_007ca538();
		//     if ((uVar2 & 1) != 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar7 = FUN_007ca264();
		//       lVar1 = *unaff_x23;
		//       uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar1 = *(long *)(lVar7 + 0x20);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar1 != 0) && (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[4] = lVar1;
		//       if (*(uint *)(lVar7 + 0x18) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar7 = *(long *)(lVar7 + 0x28);
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[5] = lVar7;
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar7 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0)) {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar3[4] = unaff_x20;
		//       plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar4 != (long *)0x0) {
		//         plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//         if (plVar3 != (long *)0x0) goto code_r0x0073f48c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		// DAT_00740650:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x00740658:
		//       plVar3 = (long *)0x0;
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     lVar7 = *unaff_x24;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     uVar2 = FUN_007ca538();
		//     lVar7 = *unaff_x24;
		//     if ((uVar2 & 1) != 0) {
		//       if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       lVar7 = FUN_007ca264();
		//       lVar1 = *unaff_x23;
		//       uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar7 = *(long *)(lVar7 + 0x20);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[4] = lVar7;
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar7 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0)) {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar3[4] = unaff_x20;
		//       plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar4 == (long *)0x0) goto code_r0x00740658;
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		//         goto DAT_00740650;
		//       }
		//       goto code_r0x0073f48c;
		//     }
		//     if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     lVar7 = FUN_007ca298();
		//     lVar1 = *unaff_x23;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar1);
		//     }
		//     uVar2 = FUN_008f1d38(lVar7,0,0);
		//     if ((uVar2 & 1) != 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[4] = (long)unaff_x21;
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[5] = lVar7;
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       lVar7 = FUN_007ca688(lVar7,unaff_x20,0);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//       {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar3[4] = lVar7;
		//       plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar4 == (long *)0x0) goto code_r0x00740658;
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		//         goto DAT_00740650;
		//       }
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     FUN_004e25e0();
		//     uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(uVar8,0);
		//     FUN_004e26cc(uVar8,uVar6);
		//     FUN_004e2a50(uVar8,0,uVar6);
		//     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01439c58);
		//     FUN_00557724();
		//     uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//   } while ((uVar2 & 1) == 0);
		//   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//   FUN_0078a310(plVar3,0);
		// code_r0x0073f48c:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar7);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//     uVar8 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar8,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740788
	private void CollisionLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$CollisionLoop @ 0x740788
		// // void GkController__CollisionLoop (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00740788(undefined **param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 uVar8;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     uVar8 = *(undefined8 *)param_1[0x16e];
		//     if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//       FUN_0078a310(plVar3,0);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//       goto code_r0x0073f48c;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     lVar7 = *unaff_x24;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     uVar2 = FUN_007ca538();
		//     if ((uVar2 & 1) != 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar7 = FUN_007ca264();
		//       lVar1 = *unaff_x23;
		//       uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar1 = *(long *)(lVar7 + 0x20);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar1 != 0) && (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[4] = lVar1;
		//       if (*(uint *)(lVar7 + 0x18) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar7 = *(long *)(lVar7 + 0x28);
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[5] = lVar7;
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar7 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0)) {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar3[4] = unaff_x20;
		//       plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar4 == (long *)0x0) goto code_r0x00740658;
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//       if (plVar3 != (long *)0x0) goto code_r0x0073f48c;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar8,0,0);
		//       goto DAT_00740650;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     lVar7 = *unaff_x24;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     uVar2 = FUN_007ca538();
		//     lVar7 = *unaff_x24;
		//     if ((uVar2 & 1) != 0) {
		//       if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       lVar7 = FUN_007ca264();
		//       lVar1 = *unaff_x23;
		//       uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar7 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar7 = *(long *)(lVar7 + 0x20);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar4[4] = lVar7;
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar7 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0)) {
		//         uVar6 = FUN_0051fe50();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar6 = FUN_0051f84c();
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       plVar3[4] = unaff_x20;
		//       plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//       lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar4 == (long *)0x0) goto code_r0x00740658;
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//       if (plVar3 != (long *)0x0) goto code_r0x0073f48c;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar8,0,0);
		//       goto DAT_00740650;
		//     }
		//     if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     lVar7 = FUN_007ca298();
		//     lVar1 = *unaff_x23;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar1);
		//     }
		//     uVar2 = FUN_008f1d38(lVar7,0,0);
		//     if ((uVar2 & 1) != 0) break;
		//     uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     FUN_004e25e0();
		//     uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(uVar8,0);
		//     FUN_004e26cc(uVar8,uVar6);
		//     FUN_004e2a50(uVar8,0,uVar6);
		//     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01439c58);
		//     FUN_00557724();
		//     param_1 = &PTR_DAT_0145a000;
		//     param_2 = *unaff_x23;
		//   }
		//   uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if ((int)plVar4[3] == 0) {
		//     uVar8 = FUN_0051f84c();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar4[4] = (long)unaff_x21;
		//   if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//     uVar8 = FUN_0051fe50();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 2) {
		//     uVar8 = FUN_0051f84c();
		//     FUN_0051e99c(uVar8,0,0);
		//   }
		//   plVar4[5] = lVar7;
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar1 = *unaff_x24;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//   }
		//   lVar7 = FUN_007ca688(lVar7,unaff_x20,0);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if ((int)plVar3[3] == 0) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar3[4] = lVar7;
		//   plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//     if (plVar3 != (long *)0x0) goto code_r0x0073f48c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//     uVar8 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar8,0,0);
		// DAT_00740650:
		//     func_0x005fd748(&stack0x00000008);
		//   }
		// code_r0x00740658:
		//   plVar3 = (long *)0x0;
		// code_r0x0073f48c:
		//   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar7);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//     uVar8 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar8,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x741C14
	private void OnTouchBall(Transform obj) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$OnTouchBall @ 0x741C14
		// // void GkController__OnTouchBall (GkController_o* __this, UnityEngine_Transform_o* obj, const MethodInfo* method);
		//
		// long FUN_00741c14(long param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   undefined8 *puVar8;
		//   long lVar9;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar10;
		//   long *unaff_x21;
		//   undefined8 uVar11;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar11 = **(undefined8 **)(param_1 + 0xa50);
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar11,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar11 = *(undefined8 *)PTR_DAT_01429d88;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar11,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar11 = *(undefined8 *)PTR_DAT_01437fb8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar11,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//         FUN_004e25e0();
		//         plVar3 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//         FUN_004e25e0(uVar11,0);
		//         FUN_004e26cc(uVar11,plVar3);
		//         FUN_004e2a50(uVar11,0,plVar3);
		//         FUN_004e25e0();
		//         uVar7 = (**(code **)(*unaff_x20 + 0x198))();
		//         FUN_004e25e0(uVar11,0);
		//         FUN_004e26cc(uVar11,uVar7);
		//         FUN_004e2a50(uVar11,1,uVar7);
		//         unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar11,0);
		//         lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//         FUN_0093b0a4(lVar10,unaff_x19,0);
		//         while( true ) {
		//           FUN_0051e99c(lVar10,0,*(undefined8 *)PTR_DAT_01445e78);
		//           FUN_00557724();
		//           uVar11 = *(undefined8 *)PTR_DAT_0145ab70;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//           if ((uVar2 & 1) != 0) {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//             FUN_007cdd90(plVar3,0);
		//             goto code_r0x0074147c;
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_0144c6e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//           if ((uVar2 & 1) != 0) {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//             FUN_007c276c(plVar3,0);
		//             goto code_r0x0074147c;
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_0143f468;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//           if ((uVar2 & 1) != 0) {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//             FUN_007cae90(plVar3,0);
		//             goto code_r0x0074147c;
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_0144f9d0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//           if ((uVar2 & 1) != 0) {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//             FUN_0078a310(plVar3,0);
		//             goto code_r0x0074147c;
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_01457c58;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//           if ((uVar2 & 1) != 0) {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//             func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//             goto code_r0x0074147c;
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_0143ae30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           lVar1 = *unaff_x24;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//           if ((uVar2 & 1) != 0) {
		//             if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             lVar1 = FUN_007ca264(plVar3,0);
		//             lVar9 = *unaff_x23;
		//             uVar11 = *(undefined8 *)PTR_DAT_0143eba0;
		//             if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar9);
		//             }
		//             plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//             if (lVar1 == 0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar1 + 0x18) == 0) {
		//               uVar11 = FUN_0051f84c();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             lVar9 = *(long *)(lVar1 + 0x20);
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar9 != 0) &&
		//                (lVar5 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//               uVar11 = FUN_0051fe50();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar11 = FUN_0051f84c();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             plVar4[4] = lVar9;
		//             if (*(uint *)(lVar1 + 0x18) < 2) {
		//               uVar11 = FUN_0051f84c();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             lVar1 = *(long *)(lVar1 + 0x28);
		//             if ((lVar1 != 0) &&
		//                (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0)) {
		//               uVar11 = FUN_0051fe50();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             if (*(uint *)(plVar4 + 3) < 2) {
		//               uVar11 = FUN_0051f84c();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             plVar4[5] = lVar1;
		//             if (plVar3 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             uVar11 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//             plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             if ((lVar10 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//               uVar7 = FUN_0051fe50();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if ((int)plVar3[3] == 0) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             plVar3[4] = lVar10;
		//             plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//             lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar10);
		//             }
		//             if (plVar4 == (long *)0x0) goto code_r0x00742648;
		//             plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//             if (plVar3 != (long *)0x0) goto code_r0x0074147c;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//             uVar11 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar11,0,0);
		//             goto DAT_00742640;
		//           }
		//           uVar11 = *(undefined8 *)PTR_DAT_01454a30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           lVar1 = *unaff_x24;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//           lVar1 = *unaff_x24;
		//           if ((uVar2 & 1) != 0) {
		//             if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             lVar1 = FUN_007ca264(plVar3,0);
		//             lVar9 = *unaff_x23;
		//             uVar11 = *(undefined8 *)PTR_DAT_01460398;
		//             if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar9);
		//             }
		//             plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//             if (lVar1 == 0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar1 + 0x18) == 0) {
		//               uVar11 = FUN_0051f84c();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             lVar1 = *(long *)(lVar1 + 0x20);
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar1 != 0) &&
		//                (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0)) {
		//               uVar11 = FUN_0051fe50();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar11 = FUN_0051f84c();
		//               FUN_0051e99c(uVar11,0,0);
		//             }
		//             plVar4[4] = lVar1;
		//             if (plVar3 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             uVar11 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//             plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             if ((lVar10 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//               uVar7 = FUN_0051fe50();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if ((int)plVar3[3] == 0) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             plVar3[4] = lVar10;
		//             plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//             lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar10);
		//             }
		//             if (plVar4 == (long *)0x0) goto code_r0x00742648;
		//             plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//             if (plVar3 != (long *)0x0) goto code_r0x0074147c;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//             uVar11 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar11,0,0);
		//             goto DAT_00742640;
		//           }
		//           if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           lVar1 = FUN_007ca298(plVar3,0);
		//           lVar9 = *unaff_x23;
		//           if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar9);
		//           }
		//           uVar2 = FUN_008f1d38(lVar1,0,0);
		//           if ((uVar2 & 1) != 0) break;
		//           uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           FUN_004e25e0(plVar3,0);
		//           uVar7 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//           FUN_004e25e0(uVar11,0);
		//           FUN_004e26cc(uVar11,uVar7);
		//           FUN_004e2a50(uVar11,0,uVar7);
		//           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar11,0);
		//           lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//           func_0x009de5b8(lVar10,unaff_x19,0);
		//         }
		//         uVar11 = *(undefined8 *)PTR_DAT_01430df8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar11,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((plVar3 != (long *)0x0) &&
		//            (lVar9 = FUN_0052cb94(plVar3,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//           uVar11 = FUN_0051fe50();
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar11 = FUN_0051f84c();
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         plVar6[4] = (long)plVar3;
		//         if ((lVar1 != 0) &&
		//            (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//           uVar11 = FUN_0051fe50();
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         if (*(uint *)(plVar6 + 3) < 2) {
		//           uVar11 = FUN_0051f84c();
		//           FUN_0051e99c(uVar11,0,0);
		//         }
		//         plVar6[5] = lVar1;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar9 = *unaff_x24;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar9);
		//         }
		//         lVar10 = FUN_007ca688(lVar1,lVar10,0);
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar10 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar3[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar3[4] = lVar10;
		//         plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         if (plVar4 != (long *)0x0) {
		//           plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//           if (plVar3 != (long *)0x0) goto code_r0x0074147c;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//           uVar11 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar11,0,0);
		// DAT_00742640:
		//           func_0x005fd748(&stack0x00000008);
		//         }
		// code_r0x00742648:
		//         plVar3 = (long *)0x0;
		//         goto code_r0x0074147c;
		//       }
		//       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar10);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar10);
		//       puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//     }
		//     else {
		//       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar10);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar10);
		//       puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//     }
		//   }
		//   else {
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     plVar3 = (long *)FUN_0052c8f8(lVar10);
		//     puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//   }
		//   (*(code *)*puVar8)();
		// code_r0x0074147c:
		//   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar10);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar10);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar10);
		//     uVar11 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar11,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x741538
	private void AnimLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$AnimLoop @ 0x741538
		// // void GkController__AnimLoop (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00741538(long param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long in_x9;
		//   long lVar6;
		//   long unaff_x19;
		//   undefined8 uVar7;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar7 = **(undefined8 **)(in_x9 + 0x7a8);
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   uVar7 = FUN_008f1c98(uVar7,0);
		//   uVar2 = FUN_00908a54(param_2,uVar7,0);
		//   if ((uVar2 & 1) == 0) {
		//     uVar7 = *(undefined8 *)PTR_DAT_01443e50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar7 = FUN_008f1c98(uVar7,0);
		//     uVar2 = FUN_00908a54(param_2,uVar7,0);
		//     if ((uVar2 & 1) == 0) {
		//       uVar7 = *(undefined8 *)PTR_DAT_01443a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar7 = FUN_008f1c98(uVar7,0);
		//       uVar2 = FUN_00908a54(param_2,uVar7,0);
		//       if ((uVar2 & 1) == 0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_01451390;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar7 = FUN_008f1c98(uVar7,0);
		//         uVar2 = FUN_00908a54(param_2,uVar7,0);
		//         if ((uVar2 & 1) == 0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_01438a50;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar7 = FUN_008f1c98(uVar7,0);
		//           uVar2 = FUN_00908a54(param_2,uVar7,0);
		//           if ((uVar2 & 1) == 0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_0144ba00;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar7 = FUN_008f1c98(uVar7,0);
		//             uVar2 = FUN_00908a54(param_2,uVar7,0);
		//             if ((uVar2 & 1) == 0) {
		//               uVar7 = *(undefined8 *)PTR_DAT_014287e0;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar7 = FUN_008f1c98(uVar7,0);
		//               uVar2 = FUN_00908a54(param_2,uVar7,0);
		//               if ((uVar2 & 1) == 0) {
		//                 uVar7 = *(undefined8 *)PTR_DAT_01429d88;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar7 = FUN_008f1c98(uVar7,0);
		//                 uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar7 = *(undefined8 *)PTR_DAT_01437fb8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar7 = FUN_008f1c98(uVar7,0);
		//                   uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar7 = *(undefined8 *)PTR_DAT_0143ab30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar7 = FUN_008f1c98(uVar7,0);
		//                     uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar7 = *(undefined8 *)PTR_DAT_01461748;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar7 = FUN_008f1c98(uVar7,0);
		//                       uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar7 = *(undefined8 *)PTR_DAT_014416b0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar7 = FUN_008f1c98(uVar7,0);
		//                         uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar7 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar7 = FUN_008f1c98(uVar7,0);
		//                           uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                           if ((uVar2 & 1) == 0) {
		//                             uVar7 = *(undefined8 *)PTR_DAT_0145ab70;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             uVar7 = FUN_008f1c98(uVar7,0);
		//                             uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                             if ((uVar2 & 1) == 0) {
		//                               uVar7 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               uVar7 = FUN_008f1c98(uVar7,0);
		//                               uVar2 = FUN_00908a54(param_2,uVar7,0);
		//                               if ((uVar2 & 1) == 0) {
		//                                 uVar7 = *(undefined8 *)PTR_DAT_0145bf40;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 plVar4 = (long *)FUN_008f1c98(uVar7,0);
		//                                 plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                                 if (plVar3 == (long *)0x0) {
		//                                   FUN_0051ea2c();
		//                                 }
		//                                 if ((param_2 != 0) &&
		//                                    (lVar6 = FUN_0052cb94(param_2,*(undefined8 *)(*plVar3 + 0x40)),
		//                                    lVar6 == 0)) {
		//                                   uVar7 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                 }
		//                                 if ((int)plVar3[3] == 0) {
		//                                   uVar7 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                 }
		//                                 plVar3[4] = param_2;
		//                                 if (plVar4 == (long *)0x0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 uVar7 = (**(code **)(*plVar4 + 0x738))
		//                                                   (plVar4,plVar3,*(undefined8 *)(*plVar4 + 0x740));
		//                                 plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                 lVar6 = *unaff_x24;
		//                                 if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar6 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar6);
		//                                 }
		//                                 lVar6 = FUN_007ca688(param_2);
		//                                 if (plVar4 == (long *)0x0) {
		//                                   FUN_0051ea2c(0);
		//                                 }
		//                                 if ((lVar6 != 0) &&
		//                                    (lVar1 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)),
		//                                    lVar1 == 0)) {
		//                                   uVar5 = FUN_0051fe50();
		//                                   FUN_0051e99c(uVar5,0,0);
		//                                 }
		//                                 if ((int)plVar4[3] == 0) {
		//                                   uVar5 = FUN_0051f84c();
		//                                   FUN_0051e99c(uVar5,0,0);
		//                                 }
		//                                 plVar4[4] = lVar6;
		//                                 plVar4 = (long *)FUN_007ca114(uVar7,plVar4,0);
		//                                 lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                 if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//                                   FUN_004eafa0(lVar6);
		//                                 }
		//                                 if (plVar4 != (long *)0x0) {
		//                                   plVar3 = (long *)FUN_0052cb94(plVar4,lVar6);
		//                                   if (plVar3 != (long *)0x0) goto code_r0x0074147c;
		//                                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),
		//                                                lVar6);
		//                                   uVar7 = FUN_0051f818(in_stack_00000008);
		//                                   FUN_0051e99c(uVar7,0,0);
		//                                   func_0x005fd748(&stack0x00000008);
		//                                 }
		//                                 plVar3 = (long *)0x0;
		//                               }
		//                               else {
		//                                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//                                 FUN_007c24b0(plVar3,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//                               FUN_007cdc74(plVar3,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//                             FUN_007c34bc(plVar3,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//                           FUN_007c9ecc(plVar3,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//                         FUN_0078a720(plVar3,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//                       FUN_007895a8(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//                     FUN_007cda44(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//                   FUN_007c30e8(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//                 FUN_007cd81c(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//               FUN_007c2d54(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//             FUN_007cd5f4(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//           FUN_007c2998(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//         FUN_007c9b20(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//       FUN_00789358(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//     FUN_00789060(plVar3,0);
		//   }
		// code_r0x0074147c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar6);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//     uVar7 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar7,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x742510
	public bool get_isReady() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$get_isReady @ 0x742510
		// // bool GkController__get_isReady (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00742510(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long *unaff_x22;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x22 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x22 + 0x738))();
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar6 = *unaff_x24;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   lVar6 = FUN_007ca688();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar2[4] = lVar6;
		//   plVar2 = (long *)FUN_007ca114(uVar1,plVar2,0);
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar2,lVar6);
		//     if (plVar5 != (long *)0x0) goto code_r0x0074147c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0074147c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar5,lVar6);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x742518
	public void Run(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$Run @ 0x742518
		// // void GkController__Run (GkController_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// long FUN_00742518(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long *unaff_x22;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051ea2c();
		//   uVar1 = (**(code **)(*unaff_x22 + 0x738))();
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar6 = *unaff_x24;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   lVar6 = FUN_007ca688();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   plVar2[4] = lVar6;
		//   plVar2 = (long *)FUN_007ca114(uVar1,plVar2,0);
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar2,lVar6);
		//     if (plVar5 != (long *)0x0) goto code_r0x0074147c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0074147c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar5,lVar6);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x742934
	private void BuildReverseJump() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$BuildReverseJump @ 0x742934
		// // void GkController__BuildReverseJump (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00742934(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		// code_r0x0074147c:
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar4 != (long *)0x0) {
		//         lVar1 = FUN_0052cb94(plVar4,lVar8);
		//         if (lVar1 != 0) {
		//           return lVar1;
		//         }
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//       }
		//       return 0;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     lVar8 = *unaff_x24;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     uVar3 = FUN_007ca538();
		//     if ((uVar3 & 1) != 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_007ca264();
		//       lVar1 = *unaff_x23;
		//       uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar1 = *(long *)(lVar8 + 0x20);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar1 != 0) && (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar4[4] = lVar1;
		//       if (*(uint *)(lVar8 + 0x18) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x28);
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar4[5] = lVar8;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar5 + 0x40)), lVar8 == 0)) {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar5[4] = unaff_x20;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 != (long *)0x0) {
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//         if (plVar4 != (long *)0x0) goto code_r0x0074147c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		// DAT_00742640:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x00742648:
		//       plVar4 = (long *)0x0;
		//       goto code_r0x0074147c;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     lVar8 = *unaff_x24;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     uVar3 = FUN_007ca538();
		//     lVar8 = *unaff_x24;
		//     if ((uVar3 & 1) != 0) {
		//       if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       lVar8 = FUN_007ca264();
		//       lVar1 = *unaff_x23;
		//       uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x20);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar4[4] = lVar8;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar5 + 0x40)), lVar8 == 0)) {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar5[4] = unaff_x20;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 == (long *)0x0) goto code_r0x00742648;
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_00742640;
		//       }
		//       goto code_r0x0074147c;
		//     }
		//     if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     lVar8 = FUN_007ca298();
		//     lVar1 = *unaff_x23;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar1);
		//     }
		//     uVar3 = FUN_008f1d38(lVar8,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar4[4] = (long)unaff_x21;
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(plVar4 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar4[5] = lVar8;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar4,*(undefined8 *)(*plVar5 + 0x740));
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//       {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar5[4] = lVar8;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 == (long *)0x0) goto code_r0x00742648;
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_00742640;
		//       }
		//       goto code_r0x0074147c;
		//     }
		//     uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     FUN_004e25e0();
		//     uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(uVar2,0);
		//     FUN_004e26cc(uVar2,uVar7);
		//     FUN_004e2a50(uVar2,0,uVar7);
		//     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01445e78);
		//     FUN_00557724();
		//     uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar4,0);
		//       goto code_r0x0074147c;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar4,0);
		//       goto code_r0x0074147c;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar4,0);
		//       goto code_r0x0074147c;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//       FUN_0078a310(plVar4,0);
		//       goto code_r0x0074147c;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//   } while( true );
		// }
	}

	// RVA: 0x742A8C
	private void BuildPerformance() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$BuildPerformance @ 0x742A8C
		// // void GkController__BuildPerformance (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_00742a8c(long param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long *plVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_0052cb94(param_2,*(undefined8 *)(param_1 + 0x40));
		//   if (lVar1 == 0) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)unaff_x22[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[4] = unaff_x24;
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar1 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar1 != 0) && (lVar3 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar3 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x22[5] = lVar1;
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar1 + 0x20) = unaff_x20;
		//   plVar5 = (long *)FUN_007ca114(uVar2,lVar1,0);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     plVar6 = (long *)FUN_0052cb94(plVar5,lVar1);
		//     if (plVar6 != (long *)0x0) goto code_r0x0074147c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x0074147c:
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar6 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar6,lVar1);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar1);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x742D00
	private void StartJumpAction(Vector3 target) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$StartJumpAction @ 0x742D00
		// // void GkController__StartJumpAction (GkController_o* __this, UnityEngine_Vector3_o target, const MethodInfo* method);
		//
		// long FUN_00742d00(undefined8 *param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x23;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_005331c4(*param_1);
		//   if (unaff_x23 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x20);
		//   if (plVar1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if ((int)plVar1[3] == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar1[4] = lVar6;
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar6 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar6 + 0x20) = unaff_x20;
		//   plVar1 = (long *)FUN_007ca114(uVar2,lVar6,0);
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar1 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar1,lVar6);
		//     if (plVar5 != (long *)0x0) goto code_r0x0074147c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar6);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0074147c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar5,lVar6);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar6);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x743268
	private void StartReverseJumpAction(Vector3 target) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$StartReverseJumpAction @ 0x743268
		// // void GkController__StartReverseJumpAction (GkController_o* __this, UnityEngine_Vector3_o target, const MethodInfo* method);
		//
		// void FUN_00743268(void)
		//
		// {
		//   func_0x005fd748();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x742830
	private Vector3 GetClosestPointOnGoal(Vector3 shotPoint, Vector3 shotDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$GetClosestPointOnGoal @ 0x742830
		// // UnityEngine_Vector3_o GkController__GetClosestPointOnGoal (GkController_o* __this, UnityEngine_Vector3_o shotPoint, UnityEngine_Vector3_o shotDirection, const MethodInfo* method);
		//
		// long FUN_00742830(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_007c276c();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94();
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x20 + 0x40),lVar3);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7435E0
	public GkAction get_action() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$get_action @ 0x7435E0
		// // int32_t GkController__get_action (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_007435e0(long *param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   undefined8 *puVar8;
		//   long lVar9;
		//   long lVar10;
		//   long unaff_x19;
		//   long *unaff_x21;
		//   undefined8 uVar11;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   lVar9 = *unaff_x23;
		//   uVar11 = *(undefined8 *)PTR_DAT_0144ba00;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar9);
		//   }
		//   uVar11 = FUN_008f1c98(uVar11,0);
		//   uVar2 = FUN_00908a54(param_1,uVar11,0);
		//   if ((uVar2 & 1) == 0) {
		//     uVar11 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar11 = FUN_008f1c98(uVar11,0);
		//     uVar2 = FUN_00908a54(param_1,uVar11,0);
		//     if ((uVar2 & 1) == 0) {
		//       uVar11 = *(undefined8 *)PTR_DAT_01443e50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar11 = FUN_008f1c98(uVar11,0);
		//       uVar2 = FUN_00908a54(param_1,uVar11,0);
		//       if ((uVar2 & 1) == 0) {
		//         uVar11 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar11 = FUN_008f1c98(uVar11,0);
		//         uVar2 = FUN_00908a54(param_1,uVar11,0);
		//         if ((uVar2 & 1) == 0) {
		//           uVar11 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(param_1,uVar11,0);
		//           if ((uVar2 & 1) == 0) {
		//             uVar11 = *(undefined8 *)PTR_DAT_01438a50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(param_1,uVar11,0);
		//             if ((uVar2 & 1) == 0) {
		//               uVar11 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar11 = FUN_008f1c98(uVar11,0);
		//               uVar2 = FUN_00908a54(param_1,uVar11,0);
		//               if ((uVar2 & 1) == 0) {
		//                 uVar11 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar11 = FUN_008f1c98(uVar11,0);
		//                 uVar2 = FUN_00908a54(param_1,uVar11,0);
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                   FUN_004e25e0();
		//                   plVar3 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                   FUN_004e25e0(uVar11,0);
		//                   FUN_004e26cc(uVar11,plVar3);
		//                   FUN_004e2a50(uVar11,0,plVar3);
		//                   FUN_004e25e0(param_1,0);
		//                   uVar7 = (**(code **)(*param_1 + 0x198))(param_1,*(undefined8 *)(*param_1 + 0x1a0))
		//                   ;
		//                   FUN_004e25e0(uVar11,0);
		//                   FUN_004e26cc(uVar11,uVar7);
		//                   FUN_004e2a50(uVar11,1,uVar7);
		//                   unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar11,0);
		//                   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                   FUN_0093b0a4(lVar9,unaff_x19,0);
		//                   while( true ) {
		//                     FUN_0051e99c(lVar9,0,*(undefined8 *)PTR_DAT_014442a0);
		//                     FUN_00557724();
		//                     uVar11 = *(undefined8 *)PTR_DAT_0145ab70;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                       FUN_007cdd90(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                       FUN_007c276c(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0143f468;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                       FUN_007cae90(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                       FUN_0078a310(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_01457c58;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0143ae30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       lVar1 = FUN_007ca264(plVar3,0);
		//                       lVar10 = *unaff_x23;
		//                       uVar11 = *(undefined8 *)PTR_DAT_0143eba0;
		//                       if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar10 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar10);
		//                       }
		//                       plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar10 = *(long *)(lVar1 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar10 != 0) &&
		//                          (lVar5 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[4] = lVar10;
		//                       if (*(uint *)(lVar1 + 0x18) < 2) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x28);
		//                       if ((lVar1 != 0) &&
		//                          (lVar10 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar10 == 0)
		//                          ) {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if (*(uint *)(plVar4 + 3) < 2) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[5] = lVar1;
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                          (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar9 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar3[4] = lVar9;
		//                       plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                       lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar9);
		//                       }
		//                       if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//                       plVar3 = (long *)FUN_0052cb94(plVar4,lVar9);
		//                       if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar9);
		//                       uVar11 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar11,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_01454a30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if ((uVar2 & 1) != 0) {
		//                       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       lVar1 = FUN_007ca264(plVar3,0);
		//                       lVar10 = *unaff_x23;
		//                       uVar11 = *(undefined8 *)PTR_DAT_01460398;
		//                       if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar10 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar10);
		//                       }
		//                       plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar1 != 0) &&
		//                          (lVar10 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar10 == 0)
		//                          ) {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[4] = lVar1;
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                          (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar9 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar3[4] = lVar9;
		//                       plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                       lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar9);
		//                       }
		//                       if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//                       plVar3 = (long *)FUN_0052cb94(plVar4,lVar9);
		//                       if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar9);
		//                       uVar11 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar11,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                        (*(int *)(lVar1 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     lVar1 = FUN_007ca298(plVar3,0);
		//                     lVar10 = *unaff_x23;
		//                     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(lVar10 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar10);
		//                     }
		//                     uVar2 = FUN_008f1d38(lVar1,0,0);
		//                     if ((uVar2 & 1) != 0) break;
		//                     uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     FUN_004e25e0(plVar3,0);
		//                     uVar7 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//                     FUN_004e25e0(uVar11,0);
		//                     FUN_004e26cc(uVar11,uVar7);
		//                     FUN_004e2a50(uVar11,0,uVar7);
		//                     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar11,0);
		//                     lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                     func_0x009de5b8(lVar9,unaff_x19,0);
		//                   }
		//                   uVar11 = *(undefined8 *)PTR_DAT_01430df8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   plVar4 = (long *)FUN_008f1c98(uVar11,0);
		//                   plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                   if (plVar6 == (long *)0x0) {
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((plVar3 != (long *)0x0) &&
		//                      (lVar10 = FUN_0052cb94(plVar3,*(undefined8 *)(*plVar6 + 0x40)), lVar10 == 0)) {
		//                     uVar11 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   if ((int)plVar6[3] == 0) {
		//                     uVar11 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   plVar6[4] = (long)plVar3;
		//                   if ((lVar1 != 0) &&
		//                      (lVar10 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar10 == 0)) {
		//                     uVar11 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   if (*(uint *)(plVar6 + 3) < 2) {
		//                     uVar11 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   plVar6[5] = lVar1;
		//                   if (plVar4 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar11 = (**(code **)(*plVar4 + 0x738))
		//                                      (plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   lVar10 = *unaff_x24;
		//                   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0))
		//                   {
		//                     FUN_005013d0(lVar10);
		//                   }
		//                   lVar9 = FUN_007ca688(lVar1,lVar9,0);
		//                   if (plVar3 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar9 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                     uVar7 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar7,0,0);
		//                   }
		//                   if ((int)plVar3[3] == 0) {
		//                     uVar7 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar7,0,0);
		//                   }
		//                   plVar3[4] = lVar9;
		//                   plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                   lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar9);
		//                   }
		//                   if (plVar4 != (long *)0x0) {
		//                     plVar3 = (long *)FUN_0052cb94(plVar4,lVar9);
		//                     if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar9);
		//                     uVar11 = FUN_0051f818(in_stack_00000008);
		//                     FUN_0051e99c(uVar11,0,0);
		// DAT_00744630:
		//                     func_0x005fd748(&stack0x00000008);
		//                   }
		// code_r0x00744638:
		//                   plVar3 = (long *)0x0;
		//                   goto code_r0x0074346c;
		//                 }
		//                 lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                 if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar9);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar9);
		//                 puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//               }
		//               else {
		//                 lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                 if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar9);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar9);
		//                 puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//               }
		//             }
		//             else {
		//               lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//               if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar9);
		//               }
		//               plVar3 = (long *)FUN_0052c8f8(lVar9);
		//               puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//             }
		//           }
		//           else {
		//             lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//             if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar9);
		//             }
		//             plVar3 = (long *)FUN_0052c8f8(lVar9);
		//             puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//           }
		//         }
		//         else {
		//           lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//           if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar9);
		//           }
		//           plVar3 = (long *)FUN_0052c8f8(lVar9);
		//           puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//         }
		//       }
		//       else {
		//         lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//         if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar9);
		//         }
		//         plVar3 = (long *)FUN_0052c8f8(lVar9);
		//         puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//       }
		//     }
		//     else {
		//       lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//       if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar9);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar9);
		//       puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//     }
		//   }
		//   else {
		//     lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//     if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar9);
		//     }
		//     plVar3 = (long *)FUN_0052c8f8(lVar9);
		//     puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//   }
		//   (*(code *)*puVar8)();
		// code_r0x0074346c:
		//   lVar9 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar9 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar9);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar9);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar9);
		//     uVar11 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar11,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7435E8
	public void SetAction(GkAction value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$SetAction @ 0x7435E8
		// // void GkController__SetAction (GkController_o* __this, int32_t value, const MethodInfo* method);
		//
		// long FUN_007435e8(long param_1,long *param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   undefined8 *puVar8;
		//   long lVar9;
		//   long in_x9;
		//   long unaff_x19;
		//   long lVar10;
		//   long *unaff_x21;
		//   undefined8 uVar11;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar11 = **(undefined8 **)(in_x9 + 0xa00);
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   uVar11 = FUN_008f1c98(uVar11,0);
		//   uVar2 = FUN_00908a54(param_2,uVar11,0);
		//   if ((uVar2 & 1) == 0) {
		//     uVar11 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar11 = FUN_008f1c98(uVar11,0);
		//     uVar2 = FUN_00908a54(param_2,uVar11,0);
		//     if ((uVar2 & 1) == 0) {
		//       uVar11 = *(undefined8 *)PTR_DAT_01443e50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar11 = FUN_008f1c98(uVar11,0);
		//       uVar2 = FUN_00908a54(param_2,uVar11,0);
		//       if ((uVar2 & 1) == 0) {
		//         uVar11 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar11 = FUN_008f1c98(uVar11,0);
		//         uVar2 = FUN_00908a54(param_2,uVar11,0);
		//         if ((uVar2 & 1) == 0) {
		//           uVar11 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar11 = FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54(param_2,uVar11,0);
		//           if ((uVar2 & 1) == 0) {
		//             uVar11 = *(undefined8 *)PTR_DAT_01438a50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar11 = FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54(param_2,uVar11,0);
		//             if ((uVar2 & 1) == 0) {
		//               uVar11 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar11 = FUN_008f1c98(uVar11,0);
		//               uVar2 = FUN_00908a54(param_2,uVar11,0);
		//               if ((uVar2 & 1) == 0) {
		//                 uVar11 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar11 = FUN_008f1c98(uVar11,0);
		//                 uVar2 = FUN_00908a54(param_2,uVar11,0);
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                   FUN_004e25e0();
		//                   plVar3 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                   FUN_004e25e0(uVar11,0);
		//                   FUN_004e26cc(uVar11,plVar3);
		//                   FUN_004e2a50(uVar11,0,plVar3);
		//                   FUN_004e25e0(param_2,0);
		//                   uVar7 = (**(code **)(*param_2 + 0x198))(param_2,*(undefined8 *)(*param_2 + 0x1a0))
		//                   ;
		//                   FUN_004e25e0(uVar11,0);
		//                   FUN_004e26cc(uVar11,uVar7);
		//                   FUN_004e2a50(uVar11,1,uVar7);
		//                   unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar11,0);
		//                   lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                   FUN_0093b0a4(lVar10,unaff_x19,0);
		//                   while( true ) {
		//                     FUN_0051e99c(lVar10,0,*(undefined8 *)PTR_DAT_014442a0);
		//                     FUN_00557724();
		//                     uVar11 = *(undefined8 *)PTR_DAT_0145ab70;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                       FUN_007cdd90(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                       FUN_007c276c(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0143f468;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                       FUN_007cae90(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                       FUN_0078a310(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_01457c58;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0143ae30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       lVar1 = FUN_007ca264(plVar3,0);
		//                       lVar9 = *unaff_x23;
		//                       uVar11 = *(undefined8 *)PTR_DAT_0143eba0;
		//                       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar9 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar9);
		//                       }
		//                       plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar9 = *(long *)(lVar1 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar9 != 0) &&
		//                          (lVar5 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[4] = lVar9;
		//                       if (*(uint *)(lVar1 + 0x18) < 2) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x28);
		//                       if ((lVar1 != 0) &&
		//                          (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if (*(uint *)(plVar4 + 3) < 2) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[5] = lVar1;
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                          (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar10 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar3[4] = lVar10;
		//                       plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar10);
		//                       }
		//                       if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//                       plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//                       if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//                       uVar11 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar11,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_01454a30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if ((uVar2 & 1) != 0) {
		//                       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       lVar1 = FUN_007ca264(plVar3,0);
		//                       lVar9 = *unaff_x23;
		//                       uVar11 = *(undefined8 *)PTR_DAT_01460398;
		//                       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar9 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar9);
		//                       }
		//                       plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar1 != 0) &&
		//                          (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[4] = lVar1;
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                          (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar10 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar3[4] = lVar10;
		//                       plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar10);
		//                       }
		//                       if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//                       plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//                       if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//                       uVar11 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar11,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                        (*(int *)(lVar1 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     lVar1 = FUN_007ca298(plVar3,0);
		//                     lVar9 = *unaff_x23;
		//                     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar9);
		//                     }
		//                     uVar2 = FUN_008f1d38(lVar1,0,0);
		//                     if ((uVar2 & 1) != 0) break;
		//                     uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     FUN_004e25e0(plVar3,0);
		//                     uVar7 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//                     FUN_004e25e0(uVar11,0);
		//                     FUN_004e26cc(uVar11,uVar7);
		//                     FUN_004e2a50(uVar11,0,uVar7);
		//                     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar11,0);
		//                     lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                     func_0x009de5b8(lVar10,unaff_x19,0);
		//                   }
		//                   uVar11 = *(undefined8 *)PTR_DAT_01430df8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   plVar4 = (long *)FUN_008f1c98(uVar11,0);
		//                   plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                   if (plVar6 == (long *)0x0) {
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((plVar3 != (long *)0x0) &&
		//                      (lVar9 = FUN_0052cb94(plVar3,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//                     uVar11 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   if ((int)plVar6[3] == 0) {
		//                     uVar11 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   plVar6[4] = (long)plVar3;
		//                   if ((lVar1 != 0) &&
		//                      (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//                     uVar11 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   if (*(uint *)(plVar6 + 3) < 2) {
		//                     uVar11 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   plVar6[5] = lVar1;
		//                   if (plVar4 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar11 = (**(code **)(*plVar4 + 0x738))
		//                                      (plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   lVar9 = *unaff_x24;
		//                   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar9);
		//                   }
		//                   lVar10 = FUN_007ca688(lVar1,lVar10,0);
		//                   if (plVar3 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar10 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                     uVar7 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar7,0,0);
		//                   }
		//                   if ((int)plVar3[3] == 0) {
		//                     uVar7 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar7,0,0);
		//                   }
		//                   plVar3[4] = lVar10;
		//                   plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar10);
		//                   }
		//                   if (plVar4 != (long *)0x0) {
		//                     plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//                     if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//                     uVar11 = FUN_0051f818(in_stack_00000008);
		//                     FUN_0051e99c(uVar11,0,0);
		// DAT_00744630:
		//                     func_0x005fd748(&stack0x00000008);
		//                   }
		// code_r0x00744638:
		//                   plVar3 = (long *)0x0;
		//                   goto code_r0x0074346c;
		//                 }
		//                 lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                 if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar10);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar10);
		//                 puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//               }
		//               else {
		//                 lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                 if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar10);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar10);
		//                 puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//               }
		//             }
		//             else {
		//               lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//               if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar10);
		//               }
		//               plVar3 = (long *)FUN_0052c8f8(lVar10);
		//               puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//             }
		//           }
		//           else {
		//             lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//             if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar10);
		//             }
		//             plVar3 = (long *)FUN_0052c8f8(lVar10);
		//             puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//           }
		//         }
		//         else {
		//           lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//           if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar10);
		//           }
		//           plVar3 = (long *)FUN_0052c8f8(lVar10);
		//           puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//         }
		//       }
		//       else {
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         plVar3 = (long *)FUN_0052c8f8(lVar10);
		//         puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//       }
		//     }
		//     else {
		//       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar10);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar10);
		//       puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//     }
		//   }
		//   else {
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     plVar3 = (long *)FUN_0052c8f8(lVar10);
		//     puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//   }
		//   (*(code *)*puVar8)();
		// code_r0x0074346c:
		//   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar10);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar10);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar10);
		//     uVar11 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar11,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x740E88
	private void Loop1() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$Loop1 @ 0x740E88
		// // void GkController__Loop1 (GkController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0073f4a8) */
		// /* WARNING: Removing unreachable block (ram,0x0073f4b8) */
		//
		// undefined8 FUN_00740e88(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//
		//   FUN_0051e99c(param_1,0,0);
		//   func_0x005fd748(&stack0x00000008);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x74145C
	private void Loop2() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$Loop2 @ 0x74145C
		// // void GkController__Loop2 (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_0074145c(void)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long lVar4;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_0052c8f8();
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))();
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar1 != (long *)0x0) {
		//     lVar2 = FUN_0052cb94(plVar1,lVar4);
		//     if (lVar2 != 0) {
		//       return lVar2;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar4);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7435F0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$.ctor @ 0x7435F0
		// // void GkController___ctor (GkController_o* __this, const MethodInfo* method);
		//
		// long FUN_007435f0(long param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   undefined8 *puVar8;
		//   long lVar9;
		//   undefined8 *in_x9;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar10;
		//   long *unaff_x21;
		//   undefined8 uVar11;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar11 = *in_x9;
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   FUN_008f1c98(uVar11,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar11 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar11,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar11 = *(undefined8 *)PTR_DAT_01443e50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar11,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar11 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar11,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar11 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar11,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar11 = *(undefined8 *)PTR_DAT_01438a50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar11,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar11 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar11,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar11 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar11,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                   FUN_004e25e0();
		//                   plVar3 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                   FUN_004e25e0(uVar11,0);
		//                   FUN_004e26cc(uVar11,plVar3);
		//                   FUN_004e2a50(uVar11,0,plVar3);
		//                   FUN_004e25e0();
		//                   uVar7 = (**(code **)(*unaff_x20 + 0x198))();
		//                   FUN_004e25e0(uVar11,0);
		//                   FUN_004e26cc(uVar11,uVar7);
		//                   FUN_004e2a50(uVar11,1,uVar7);
		//                   unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar11,0);
		//                   lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                   FUN_0093b0a4(lVar10,unaff_x19,0);
		//                   while( true ) {
		//                     FUN_0051e99c(lVar10,0,*(undefined8 *)PTR_DAT_014442a0);
		//                     FUN_00557724();
		//                     uVar11 = *(undefined8 *)PTR_DAT_0145ab70;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                       FUN_007cdd90(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                       FUN_007c276c(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0143f468;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                       FUN_007cae90(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                       FUN_0078a310(plVar3,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_01457c58;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     uVar2 = FUN_00908a54(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_0143ae30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//                     if ((uVar2 & 1) != 0) {
		//                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       lVar1 = FUN_007ca264(plVar3,0);
		//                       lVar9 = *unaff_x23;
		//                       uVar11 = *(undefined8 *)PTR_DAT_0143eba0;
		//                       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar9 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar9);
		//                       }
		//                       plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar9 = *(long *)(lVar1 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar9 != 0) &&
		//                          (lVar5 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[4] = lVar9;
		//                       if (*(uint *)(lVar1 + 0x18) < 2) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x28);
		//                       if ((lVar1 != 0) &&
		//                          (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if (*(uint *)(plVar4 + 3) < 2) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[5] = lVar1;
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                          (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar10 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar3[4] = lVar10;
		//                       plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar10);
		//                       }
		//                       if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//                       plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//                       if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//                       uVar11 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar11,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     uVar11 = *(undefined8 *)PTR_DAT_01454a30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar11 = FUN_008f1c98(uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar2 = FUN_007ca538(plVar3,uVar11,0);
		//                     lVar1 = *unaff_x24;
		//                     if ((uVar2 & 1) != 0) {
		//                       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       lVar1 = FUN_007ca264(plVar3,0);
		//                       lVar9 = *unaff_x23;
		//                       uVar11 = *(undefined8 *)PTR_DAT_01460398;
		//                       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar9 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar9);
		//                       }
		//                       plVar3 = (long *)FUN_008f1c98(uVar11,0);
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x20);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar1 != 0) &&
		//                          (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar9 == 0))
		//                       {
		//                         uVar11 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar11 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar11,0,0);
		//                       }
		//                       plVar4[4] = lVar1;
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar11 = (**(code **)(*plVar3 + 0x738))
		//                                          (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar3 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar10 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar3[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar3[4] = lVar10;
		//                       plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar10);
		//                       }
		//                       if (plVar4 == (long *)0x0) goto code_r0x00744638;
		//                       plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//                       if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//                       uVar11 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar11,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                        (*(int *)(lVar1 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     lVar1 = FUN_007ca298(plVar3,0);
		//                     lVar9 = *unaff_x23;
		//                     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar9);
		//                     }
		//                     uVar2 = FUN_008f1d38(lVar1,0,0);
		//                     if ((uVar2 & 1) != 0) break;
		//                     uVar11 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     FUN_004e25e0(plVar3,0);
		//                     uVar7 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//                     FUN_004e25e0(uVar11,0);
		//                     FUN_004e26cc(uVar11,uVar7);
		//                     FUN_004e2a50(uVar11,0,uVar7);
		//                     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar11,0);
		//                     lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                     func_0x009de5b8(lVar10,unaff_x19,0);
		//                   }
		//                   uVar11 = *(undefined8 *)PTR_DAT_01430df8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   plVar4 = (long *)FUN_008f1c98(uVar11,0);
		//                   plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                   if (plVar6 == (long *)0x0) {
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((plVar3 != (long *)0x0) &&
		//                      (lVar9 = FUN_0052cb94(plVar3,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//                     uVar11 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   if ((int)plVar6[3] == 0) {
		//                     uVar11 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   plVar6[4] = (long)plVar3;
		//                   if ((lVar1 != 0) &&
		//                      (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar9 == 0)) {
		//                     uVar11 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   if (*(uint *)(plVar6 + 3) < 2) {
		//                     uVar11 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar11,0,0);
		//                   }
		//                   plVar6[5] = lVar1;
		//                   if (plVar4 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar11 = (**(code **)(*plVar4 + 0x738))
		//                                      (plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   lVar9 = *unaff_x24;
		//                   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//                     FUN_005013d0(lVar9);
		//                   }
		//                   lVar10 = FUN_007ca688(lVar1,lVar10,0);
		//                   if (plVar3 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar10 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0)) {
		//                     uVar7 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar7,0,0);
		//                   }
		//                   if ((int)plVar3[3] == 0) {
		//                     uVar7 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar7,0,0);
		//                   }
		//                   plVar3[4] = lVar10;
		//                   plVar4 = (long *)FUN_007ca114(uVar11,plVar3,0);
		//                   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar10);
		//                   }
		//                   if (plVar4 != (long *)0x0) {
		//                     plVar3 = (long *)FUN_0052cb94(plVar4,lVar10);
		//                     if (plVar3 != (long *)0x0) goto code_r0x0074346c;
		//                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//                     uVar11 = FUN_0051f818(in_stack_00000008);
		//                     FUN_0051e99c(uVar11,0,0);
		// DAT_00744630:
		//                     func_0x005fd748(&stack0x00000008);
		//                   }
		// code_r0x00744638:
		//                   plVar3 = (long *)0x0;
		//                   goto code_r0x0074346c;
		//                 }
		//                 lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                 if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar10);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar10);
		//                 puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//               }
		//               else {
		//                 lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                 if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar10);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar10);
		//                 puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//               }
		//             }
		//             else {
		//               lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//               if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar10);
		//               }
		//               plVar3 = (long *)FUN_0052c8f8(lVar10);
		//               puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//             }
		//           }
		//           else {
		//             lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//             if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar10);
		//             }
		//             plVar3 = (long *)FUN_0052c8f8(lVar10);
		//             puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//           }
		//         }
		//         else {
		//           lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//           if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar10);
		//           }
		//           plVar3 = (long *)FUN_0052c8f8(lVar10);
		//           puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//         }
		//       }
		//       else {
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         plVar3 = (long *)FUN_0052c8f8(lVar10);
		//         puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//       }
		//     }
		//     else {
		//       lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//       if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar10);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar10);
		//       puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//     }
		//   }
		//   else {
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     plVar3 = (long *)FUN_0052c8f8(lVar10);
		//     puVar8 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//   }
		//   (*(code *)*puVar8)();
		// code_r0x0074346c:
		//   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar10);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar3,lVar10);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar10);
		//     uVar11 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar11,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x7435F8
	private void <OnTouchBall>b__18_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GkController$$<OnTouchBall>b__18_0 @ 0x7435F8
		// // void GkController___OnTouchBall_b__18_0 (GkController_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// long FUN_007435f8(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   undefined8 *puVar9;
		//   long lVar10;
		//   uint in_w10;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar11;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (((in_w10 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0(param_1);
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01443e50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                   FUN_004e25e0();
		//                   plVar4 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                   FUN_004e25e0(uVar2,0);
		//                   FUN_004e26cc(uVar2,plVar4);
		//                   FUN_004e2a50(uVar2,0,plVar4);
		//                   FUN_004e25e0();
		//                   uVar8 = (**(code **)(*unaff_x20 + 0x198))();
		//                   FUN_004e25e0(uVar2,0);
		//                   FUN_004e26cc(uVar2,uVar8);
		//                   FUN_004e2a50(uVar2,1,uVar8);
		//                   unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar2,0);
		//                   lVar11 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                   FUN_0093b0a4(lVar11,unaff_x19,0);
		//                   while( true ) {
		//                     FUN_0051e99c(lVar11,0,*(undefined8 *)PTR_DAT_014442a0);
		//                     FUN_00557724();
		//                     uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//                     if ((uVar3 & 1) != 0) {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                       FUN_007cdd90(plVar4,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//                     if ((uVar3 & 1) != 0) {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                       FUN_007c276c(plVar4,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//                     if ((uVar3 & 1) != 0) {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                       FUN_007cae90(plVar4,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//                     if ((uVar3 & 1) != 0) {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                       FUN_0078a310(plVar4,0);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//                     if ((uVar3 & 1) != 0) {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                       func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                       goto code_r0x0074346c;
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar3 = FUN_007ca538(plVar4,uVar2,0);
		//                     if ((uVar3 & 1) != 0) {
		//                       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       lVar1 = FUN_007ca264(plVar4,0);
		//                       lVar10 = *unaff_x23;
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                       if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar10 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar10);
		//                       }
		//                       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       lVar10 = *(long *)(lVar1 + 0x20);
		//                       if (plVar5 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar10 != 0) &&
		//                          (lVar6 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0))
		//                       {
		//                         uVar2 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if ((int)plVar5[3] == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar5[4] = lVar10;
		//                       if (*(uint *)(lVar1 + 0x18) < 2) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x28);
		//                       if ((lVar1 != 0) &&
		//                          (lVar10 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar10 == 0)
		//                          ) {
		//                         uVar2 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if (*(uint *)(plVar5 + 3) < 2) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar5[5] = lVar1;
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                         (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar11 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar8 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar8 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       plVar4[4] = lVar11;
		//                       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                       lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar11);
		//                       }
		//                       if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar11);
		//                       if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar11);
		//                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar2,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar2 = FUN_008f1c98(uVar2,0);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     uVar3 = FUN_007ca538(plVar4,uVar2,0);
		//                     lVar1 = *unaff_x24;
		//                     if ((uVar3 & 1) != 0) {
		//                       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       lVar1 = FUN_007ca264(plVar4,0);
		//                       lVar10 = *unaff_x23;
		//                       uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                       if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar10 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar10);
		//                       }
		//                       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                       if (lVar1 == 0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if (*(int *)(lVar1 + 0x18) == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       lVar1 = *(long *)(lVar1 + 0x20);
		//                       if (plVar5 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar1 != 0) &&
		//                          (lVar10 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar10 == 0)
		//                          ) {
		//                         uVar2 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if ((int)plVar5[3] == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar5[4] = lVar1;
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                         (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((lVar11 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar8 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar8 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar8,0,0);
		//                       }
		//                       plVar4[4] = lVar11;
		//                       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                       lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar11);
		//                       }
		//                       if (plVar5 == (long *)0x0) goto code_r0x00744638;
		//                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar11);
		//                       if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar11);
		//                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar2,0,0);
		//                       goto DAT_00744630;
		//                     }
		//                     if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                        (*(int *)(lVar1 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     lVar1 = FUN_007ca298(plVar4,0);
		//                     lVar10 = *unaff_x23;
		//                     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(lVar10 + 0xd8) == 0)) {
		//                       FUN_005013d0(lVar10);
		//                     }
		//                     uVar3 = FUN_008f1d38(lVar1,0,0);
		//                     if ((uVar3 & 1) != 0) break;
		//                     uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     FUN_004e25e0(plVar4,0);
		//                     uVar8 = (**(code **)(*plVar4 + 0x198))(plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//                     FUN_004e25e0(uVar2,0);
		//                     FUN_004e26cc(uVar2,uVar8);
		//                     FUN_004e2a50(uVar2,0,uVar8);
		//                     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                     lVar11 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                     func_0x009de5b8(lVar11,unaff_x19,0);
		//                   }
		//                   uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                   plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                   if (plVar7 == (long *)0x0) {
		//                     FUN_0051ea2c();
		//                   }
		//                   if ((plVar4 != (long *)0x0) &&
		//                      (lVar10 = FUN_0052cb94(plVar4,*(undefined8 *)(*plVar7 + 0x40)), lVar10 == 0)) {
		//                     uVar2 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   if ((int)plVar7[3] == 0) {
		//                     uVar2 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   plVar7[4] = (long)plVar4;
		//                   if ((lVar1 != 0) &&
		//                      (lVar10 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar7 + 0x40)), lVar10 == 0)) {
		//                     uVar2 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   if (*(uint *)(plVar7 + 3) < 2) {
		//                     uVar2 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar2,0,0);
		//                   }
		//                   plVar7[5] = lVar1;
		//                   if (plVar5 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                     (plVar5,plVar7,*(undefined8 *)(*plVar5 + 0x740));
		//                   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                   lVar10 = *unaff_x24;
		//                   if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0))
		//                   {
		//                     FUN_005013d0(lVar10);
		//                   }
		//                   lVar11 = FUN_007ca688(lVar1,lVar11,0);
		//                   if (plVar4 == (long *)0x0) {
		//                     FUN_0051ea2c(0);
		//                   }
		//                   if ((lVar11 != 0) &&
		//                      (lVar1 = FUN_0052cb94(lVar11,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                     uVar8 = FUN_0051fe50();
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   if ((int)plVar4[3] == 0) {
		//                     uVar8 = FUN_0051f84c();
		//                     FUN_0051e99c(uVar8,0,0);
		//                   }
		//                   plVar4[4] = lVar11;
		//                   plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                   lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                   if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar11);
		//                   }
		//                   if (plVar5 != (long *)0x0) {
		//                     plVar4 = (long *)FUN_0052cb94(plVar5,lVar11);
		//                     if (plVar4 != (long *)0x0) goto code_r0x0074346c;
		//                     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar11);
		//                     uVar2 = FUN_0051f818(in_stack_00000008);
		//                     FUN_0051e99c(uVar2,0,0);
		// DAT_00744630:
		//                     func_0x005fd748(&stack0x00000008);
		//                   }
		// code_r0x00744638:
		//                   plVar4 = (long *)0x0;
		//                   goto code_r0x0074346c;
		//                 }
		//                 lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                 if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar11);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar11);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//               }
		//               else {
		//                 lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                 if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar11);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar11);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//               }
		//             }
		//             else {
		//               lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//               if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar11);
		//               }
		//               plVar4 = (long *)FUN_0052c8f8(lVar11);
		//               puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//             }
		//           }
		//           else {
		//             lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//             if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar11);
		//             }
		//             plVar4 = (long *)FUN_0052c8f8(lVar11);
		//             puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//           }
		//         }
		//         else {
		//           lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//           if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar11);
		//           }
		//           plVar4 = (long *)FUN_0052c8f8(lVar11);
		//           puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//         }
		//       }
		//       else {
		//         lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//         if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar11);
		//         }
		//         plVar4 = (long *)FUN_0052c8f8(lVar11);
		//         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//       }
		//     }
		//     else {
		//       lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//       if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar11);
		//       }
		//       plVar4 = (long *)FUN_0052c8f8(lVar11);
		//       puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//     }
		//   }
		//   else {
		//     lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//     if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar11);
		//     }
		//     plVar4 = (long *)FUN_0052c8f8(lVar11);
		//     puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//   }
		//   (*(code *)*puVar9)();
		// code_r0x0074346c:
		//   lVar11 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar11 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar11);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar11);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar11);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}
}
