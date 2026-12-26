// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3876 | Namespace: (global) | Type: RobotCam
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class RobotCam : BaseObject
{
	// Fields
	public static RobotCam current; // 0x0
	public Transform eye; // 0x58
	public Transform eyeTarget; // 0x60
	public string lastAnim; // 0x68
	private Vector3 _lastBallPos; // 0x70

	// Methods

	// RVA: 0x9FD6CC
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$Awake @ 0x9FD6CC
		// // void RobotCam__Awake (RobotCam_o* __this, const MethodInfo* method);
		//
		// void FUN_009fd6cc(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   uint uVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long unaff_x19;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   do {
		//     uVar2 = func_0x00bd1c68(param_1,param_2,param_3);
		//     if ((uVar2 & 1) != 0) {
		//       uStack000000000000000c = func_0x00a31480();
		//     }
		// code_r0x009fdbe0:
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = func_0x00a31b74();
		//     if ((uVar2 & 1) == 0) {
		//       if (*(long *)(unaff_x19 + 0x20) == 0) {
		//         if ((in_stack_00000020 == 0) || (in_stack_00000018 == 0)) goto code_r0x009fdcf8;
		//         lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//         FUN_006f7784(lVar5,0);
		//         *(long *)(lVar5 + 0x10) = in_stack_00000020;
		//         *(long *)(lVar5 + 0x18) = in_stack_00000018;
		//         *(long *)(unaff_x19 + 0x20) = lVar5;
		//       }
		//       if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//         func_0x009fcf04();
		//         if (0 < (int)uStack0000000000000014) {
		//           uVar2 = 0;
		//           do {
		//             if (*(uint *)(unaff_x24 + 0x18) <= uVar2) {
		//               uVar6 = FUN_0051f84c();
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if (*(uint *)(unaff_x23 + 0x18) <= uVar2) {
		//               uVar6 = FUN_0051f84c();
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             func_0x009fddac();
		//             uVar2 = uVar2 + 1;
		//           } while (uStack0000000000000014 != uVar2);
		//         }
		//         *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//         if ((uStack0000000000000010 & 1) != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//         }
		//         return;
		//       }
		// code_r0x009fdcf8:
		//       uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//       func_0x00a2f8cc(uVar6,0);
		//       FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_01443f00);
		//       uVar6 = FUN_00557724();
		//       func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(uVar6);
		//     }
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(param_1,0);
		//     if (unaff_w27 < uVar1) {
		//       if (uVar1 <= unaff_w22) {
		//         if (uVar1 != 0x602b32ed) {
		//           if ((uVar1 == unaff_w22) &&
		//              (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0143a090,0), (uVar2 & 1) != 0))
		//           {
		//             uVar6 = *(undefined8 *)PTR_DAT_014611b8;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar6,0);
		//             plVar3 = (long *)func_0x00a2ccc4();
		//             in_stack_00000018 = 0;
		//             if (plVar3 != (long *)0x0) {
		//               uVar6 = *(undefined8 *)PTR_DAT_01423360;
		//               in_stack_00000018 = FUN_0052cb94(plVar3,uVar6);
		//               if (in_stack_00000018 == 0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//                 uVar6 = FUN_0051f818(in_stack_00000028);
		//                 FUN_0051e99c(uVar6,0,0);
		//                 func_0x005fd748(&stack0x00000028);
		//                 in_stack_00000018 = 0;
		//               }
		//             }
		//           }
		//           goto code_r0x009fdbe0;
		//         }
		//         uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_014243f8,0);
		//         if ((uVar2 & 1) == 0) goto code_r0x009fdbe0;
		//         uVar6 = *(undefined8 *)PTR_DAT_014523f0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         plVar3 = (long *)func_0x00a2ccc4();
		//         if (plVar3 != (long *)0x0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014207d8;
		//           unaff_x24 = FUN_0052cb94(plVar3,uVar6);
		//           if (unaff_x24 != 0) goto code_r0x009fdbe0;
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//           uVar6 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar6,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//         }
		//         unaff_x24 = 0;
		//         goto code_r0x009fdbe0;
		//       }
		//       if (uVar1 != 0x8d4d225b) {
		//         if ((uVar1 == 0xe1e7b894) &&
		//            (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_01422550,0), (uVar2 & 1) != 0)) {
		//           uStack0000000000000014 = func_0x00a315dc();
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0145ea10,0);
		//       if ((uVar2 & 1) == 0) goto code_r0x009fdbe0;
		//       uVar6 = *(undefined8 *)PTR_DAT_0143ca98;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       plVar3 = (long *)func_0x00a2ccc4();
		//       if (plVar3 != (long *)0x0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0144ca88;
		//         unaff_x23 = FUN_0052cb94(plVar3,uVar6);
		//         if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//         uVar6 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar6,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//       }
		//       unaff_x23 = 0;
		//       goto code_r0x009fdbe0;
		//     }
		//     if (unaff_w28 < uVar1) {
		//       if (uVar1 == 0x4939908b) {
		//         uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_014512a0,0);
		//         if ((uVar2 & 1) != 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_01436088;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           plVar4 = (long *)func_0x00a2ccc4();
		//           plVar3 = plVar4;
		//           if (plVar4 != (long *)0x0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0143a3c0;
		//             plVar3 = (long *)FUN_0052cb94(plVar4,uVar6);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar6);
		//               uVar6 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar6,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               plVar3 = (long *)0x0;
		//             }
		//           }
		//           *(long **)(unaff_x19 + 0x20) = plVar3;
		//         }
		//       }
		//       else if ((uVar1 == unaff_w27) &&
		//               (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0145f028,0), (uVar2 & 1) != 0)
		//               ) {
		//         uStack0000000000000008 = func_0x00a315dc();
		//         uStack0000000000000010 = 1;
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 == 0x351df9d2) {
		//       uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_014389f0,0);
		//       if ((uVar2 & 1) != 0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_014343b0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         plVar3 = (long *)func_0x00a2ccc4();
		//         in_stack_00000020 = 0;
		//         if (plVar3 != (long *)0x0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_0144bfe0;
		//           in_stack_00000020 = FUN_0052cb94(plVar3,uVar6);
		//           if (in_stack_00000020 == 0) {
		//             FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//             uVar6 = FUN_0051f818(in_stack_00000028);
		//             FUN_0051e99c(uVar6,0,0);
		//             func_0x005fd748(&stack0x00000028);
		//             in_stack_00000020 = 0;
		//           }
		//         }
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 != unaff_w28) goto code_r0x009fdbe0;
		//     param_3 = 0;
		//     param_2 = *(undefined8 *)PTR_DAT_0145dca0;
		//   } while( true );
		// }
	}

	// RVA: 0x9FD730
	public void ResetState(string anim) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$ResetState @ 0x9FD730
		// // void RobotCam__ResetState (RobotCam_o* __this, System_String_o* anim, const MethodInfo* method);
		//
		// void FUN_009fd730(void)
		//
		// {
		//   uint uVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   undefined8 uVar6;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long lStack0000000000000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   do {
		//     uVar6 = *(undefined8 *)PTR_DAT_014611b8;
		//     if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar6,0);
		//     plVar2 = (long *)func_0x00a2ccc4();
		//     lStack0000000000000018 = 0;
		//     if (plVar2 != (long *)0x0) {
		//       uVar6 = *(undefined8 *)PTR_DAT_01423360;
		//       lStack0000000000000018 = FUN_0052cb94(plVar2,uVar6);
		//       if (lStack0000000000000018 == 0) {
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//         uVar6 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar6,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//         lStack0000000000000018 = 0;
		//       }
		//     }
		// code_r0x009fdbe0:
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = func_0x00a31b74();
		//     if ((uVar4 & 1) == 0) {
		//       if (*(long *)(unaff_x19 + 0x20) == 0) {
		//         if ((in_stack_00000020 == 0) || (lStack0000000000000018 == 0)) goto code_r0x009fdcf8;
		//         lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//         FUN_006f7784(lVar5,0);
		//         *(long *)(lVar5 + 0x10) = in_stack_00000020;
		//         *(long *)(lVar5 + 0x18) = lStack0000000000000018;
		//         *(long *)(unaff_x19 + 0x20) = lVar5;
		//       }
		//       if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//         func_0x009fcf04();
		//         if (0 < (int)uStack0000000000000014) {
		//           uVar4 = 0;
		//           do {
		//             if (*(uint *)(unaff_x24 + 0x18) <= uVar4) {
		//               uVar6 = FUN_0051f84c();
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if (*(uint *)(unaff_x23 + 0x18) <= uVar4) {
		//               uVar6 = FUN_0051f84c();
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             func_0x009fddac();
		//             uVar4 = uVar4 + 1;
		//           } while (uStack0000000000000014 != uVar4);
		//         }
		//         *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//         if ((uStack0000000000000010 & 1) != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//         }
		//         return;
		//       }
		// code_r0x009fdcf8:
		//       uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//       func_0x00a2f8cc(uVar6,0);
		//       FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_01443f00);
		//       uVar6 = FUN_00557724();
		//       func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(uVar6);
		//     }
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(uVar6,0);
		//     if (uVar1 <= unaff_w27) {
		//       if (unaff_w28 < uVar1) {
		//         if (uVar1 == 0x4939908b) {
		//           uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_014512a0,0);
		//           if ((uVar4 & 1) != 0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_01436088;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar6,0);
		//             plVar3 = (long *)func_0x00a2ccc4();
		//             plVar2 = plVar3;
		//             if (plVar3 != (long *)0x0) {
		//               uVar6 = *(undefined8 *)PTR_DAT_0143a3c0;
		//               plVar2 = (long *)FUN_0052cb94(plVar3,uVar6);
		//               if (plVar2 == (long *)0x0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//                 uVar6 = FUN_0051f818(in_stack_00000028);
		//                 FUN_0051e99c(uVar6,0,0);
		//                 func_0x005fd748(&stack0x00000028);
		//                 plVar2 = (long *)0x0;
		//               }
		//             }
		//             *(long **)(unaff_x19 + 0x20) = plVar2;
		//           }
		//         }
		//         else if ((uVar1 == unaff_w27) &&
		//                 (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0145f028,0), (uVar4 & 1) != 0)
		//                 ) {
		//           uStack0000000000000008 = func_0x00a315dc();
		//           uStack0000000000000010 = 1;
		//         }
		//       }
		//       else if (uVar1 == 0x351df9d2) {
		//         uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_014389f0,0);
		//         if ((uVar4 & 1) != 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014343b0;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           plVar2 = (long *)func_0x00a2ccc4();
		//           in_stack_00000020 = 0;
		//           if (plVar2 != (long *)0x0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0144bfe0;
		//             in_stack_00000020 = FUN_0052cb94(plVar2,uVar6);
		//             if (in_stack_00000020 == 0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//               uVar6 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar6,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               in_stack_00000020 = 0;
		//             }
		//           }
		//         }
		//       }
		//       else if ((uVar1 == unaff_w28) &&
		//               (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar4 & 1) != 0))
		//       {
		//         uStack000000000000000c = func_0x00a31480();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (unaff_w22 < uVar1) {
		//       if (uVar1 != 0x8d4d225b) {
		//         if ((uVar1 == 0xe1e7b894) &&
		//            (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_01422550,0), (uVar4 & 1) != 0)) {
		//           uStack0000000000000014 = func_0x00a315dc();
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0145ea10,0);
		//       if ((uVar4 & 1) == 0) goto code_r0x009fdbe0;
		//       uVar6 = *(undefined8 *)PTR_DAT_0143ca98;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       plVar2 = (long *)func_0x00a2ccc4();
		//       if (plVar2 != (long *)0x0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0144ca88;
		//         unaff_x23 = FUN_0052cb94(plVar2,uVar6);
		//         if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//         uVar6 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar6,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//       }
		//       unaff_x23 = 0;
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 == 0x602b32ed) {
		//       uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_014243f8,0);
		//       if ((uVar4 & 1) != 0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_014523f0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         plVar2 = (long *)func_0x00a2ccc4();
		//         if (plVar2 != (long *)0x0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014207d8;
		//           unaff_x24 = FUN_0052cb94(plVar2,uVar6);
		//           if (unaff_x24 != 0) goto code_r0x009fdbe0;
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//           uVar6 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar6,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//         }
		//         unaff_x24 = 0;
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if ((uVar1 != unaff_w22) ||
		//        (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0143a090,0), (uVar4 & 1) == 0))
		//     goto code_r0x009fdbe0;
		//   } while( true );
		// }
	}

	// RVA: 0x9FD824
	public void Play(string anim, float speed = 1) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$Play @ 0x9FD824
		// // void RobotCam__Play (RobotCam_o* __this, System_String_o* anim, float speed, const MethodInfo* method);
		//
		// void FUN_009fd824(void)
		//
		// {
		//   uint uVar1;
		//   undefined4 uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   do {
		//     uVar2 = func_0x00a315dc();
		// code_r0x009fdbe0:
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x00a31b74();
		//     if ((uVar5 & 1) == 0) {
		//       if (*(long *)(unaff_x19 + 0x20) == 0) {
		//         if ((in_stack_00000020 == 0) || (in_stack_00000018 == 0)) goto code_r0x009fdcf8;
		//         lVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//         FUN_006f7784(lVar6,0);
		//         *(long *)(lVar6 + 0x10) = in_stack_00000020;
		//         *(long *)(lVar6 + 0x18) = in_stack_00000018;
		//         *(long *)(unaff_x19 + 0x20) = lVar6;
		//       }
		//       if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//         func_0x009fcf04();
		//         if (0 < (int)in_stack_00000010._4_4_) {
		//           uVar5 = 0;
		//           do {
		//             if (*(uint *)(unaff_x24 + 0x18) <= uVar5) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if (*(uint *)(unaff_x23 + 0x18) <= uVar5) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             func_0x009fddac();
		//             uVar5 = uVar5 + 1;
		//           } while (in_stack_00000010._4_4_ != uVar5);
		//         }
		//         *(byte *)(unaff_x19 + 0x10) = (byte)in_stack_00000008._4_4_ & 1;
		//         *(undefined4 *)(unaff_x19 + 0x40) = uVar2;
		//         return;
		//       }
		// code_r0x009fdcf8:
		//       uVar7 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//       func_0x00a2f8cc(uVar7,0);
		//       FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_01443f00);
		//       uVar7 = FUN_00557724();
		//       func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(uVar7);
		//     }
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(uVar7,0);
		//     if (unaff_w27 < uVar1) {
		//       if (uVar1 <= unaff_w22) {
		//         if (uVar1 == 0x602b32ed) {
		//           uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_014243f8,0);
		//           if ((uVar5 & 1) != 0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_014523f0;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar7,0);
		//             plVar3 = (long *)func_0x00a2ccc4();
		//             if (plVar3 != (long *)0x0) {
		//               uVar7 = *(undefined8 *)PTR_DAT_014207d8;
		//               unaff_x24 = FUN_0052cb94(plVar3,uVar7);
		//               if (unaff_x24 != 0) goto code_r0x009fdbe0;
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar7);
		//               uVar7 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar7,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//             }
		//             unaff_x24 = 0;
		//           }
		//         }
		//         else if ((uVar1 == unaff_w22) &&
		//                 (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0143a090,0), (uVar5 & 1) != 0)
		//                 ) {
		//           uVar7 = *(undefined8 *)PTR_DAT_014611b8;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar7,0);
		//           plVar3 = (long *)func_0x00a2ccc4();
		//           in_stack_00000018 = 0;
		//           if (plVar3 != (long *)0x0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_01423360;
		//             in_stack_00000018 = FUN_0052cb94(plVar3,uVar7);
		//             if (in_stack_00000018 == 0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar7);
		//               uVar7 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar7,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               in_stack_00000018 = 0;
		//             }
		//           }
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       if (uVar1 != 0x8d4d225b) {
		//         if ((uVar1 == 0xe1e7b894) &&
		//            (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_01422550,0), (uVar5 & 1) != 0)) {
		//           in_stack_00000010._4_4_ = func_0x00a315dc();
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0145ea10,0);
		//       if ((uVar5 & 1) == 0) goto code_r0x009fdbe0;
		//       uVar7 = *(undefined8 *)PTR_DAT_0143ca98;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar7,0);
		//       plVar3 = (long *)func_0x00a2ccc4();
		//       if (plVar3 != (long *)0x0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_0144ca88;
		//         unaff_x23 = FUN_0052cb94(plVar3,uVar7);
		//         if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar7);
		//         uVar7 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar7,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//       }
		//       unaff_x23 = 0;
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 <= unaff_w28) {
		//       if (uVar1 == 0x351df9d2) {
		//         uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_014389f0,0);
		//         if ((uVar5 & 1) != 0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_014343b0;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar7,0);
		//           plVar3 = (long *)func_0x00a2ccc4();
		//           in_stack_00000020 = 0;
		//           if (plVar3 != (long *)0x0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_0144bfe0;
		//             in_stack_00000020 = FUN_0052cb94(plVar3,uVar7);
		//             if (in_stack_00000020 == 0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar7);
		//               uVar7 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar7,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               in_stack_00000020 = 0;
		//             }
		//           }
		//         }
		//       }
		//       else if ((uVar1 == unaff_w28) &&
		//               (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar5 & 1) != 0))
		//       {
		//         in_stack_00000008._4_4_ = func_0x00a31480();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 == 0x4939908b) {
		//       uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_014512a0,0);
		//       if ((uVar5 & 1) != 0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_01436088;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar7,0);
		//         plVar4 = (long *)func_0x00a2ccc4();
		//         plVar3 = plVar4;
		//         if (plVar4 != (long *)0x0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_0143a3c0;
		//           plVar3 = (long *)FUN_0052cb94(plVar4,uVar7);
		//           if (plVar3 == (long *)0x0) {
		//             FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar7);
		//             uVar7 = FUN_0051f818(in_stack_00000028);
		//             FUN_0051e99c(uVar7,0,0);
		//             func_0x005fd748(&stack0x00000028);
		//             plVar3 = (long *)0x0;
		//           }
		//         }
		//         *(long **)(unaff_x19 + 0x20) = plVar3;
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if ((uVar1 != unaff_w27) ||
		//        (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0145f028,0), (uVar5 & 1) == 0))
		//     goto code_r0x009fdbe0;
		//   } while( true );
		// }
	}

	// RVA: 0x9FD8B4
	public void PlayQueued(string anim, float speed = 1) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$PlayQueued @ 0x9FD8B4
		// // void RobotCam__PlayQueued (RobotCam_o* __this, System_String_o* anim, float speed, const MethodInfo* method);
		//
		// void FUN_009fd8b4(undefined8 param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   uint uVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   undefined8 uVar6;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   do {
		//     uVar2 = func_0x00bd1c68(param_1,param_2,param_3);
		//     if ((uVar2 & 1) != 0) {
		//       uVar6 = *(undefined8 *)PTR_DAT_014343b0;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       plVar3 = (long *)func_0x00a2ccc4();
		//       in_stack_00000020 = 0;
		//       if (plVar3 != (long *)0x0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0144bfe0;
		//         in_stack_00000020 = FUN_0052cb94(plVar3,uVar6);
		//         if (in_stack_00000020 == 0) {
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//           uVar6 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar6,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//           in_stack_00000020 = 0;
		//         }
		//       }
		//     }
		// code_r0x009fdbe0:
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = func_0x00a31b74();
		//     if ((uVar2 & 1) == 0) {
		//       if (*(long *)(unaff_x19 + 0x20) == 0) {
		//         if ((in_stack_00000020 == 0) || (in_stack_00000018 == 0)) goto code_r0x009fdcf8;
		//         lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//         FUN_006f7784(lVar5,0);
		//         *(long *)(lVar5 + 0x10) = in_stack_00000020;
		//         *(long *)(lVar5 + 0x18) = in_stack_00000018;
		//         *(long *)(unaff_x19 + 0x20) = lVar5;
		//       }
		//       if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//         func_0x009fcf04();
		//         if (0 < (int)uStack0000000000000014) {
		//           uVar2 = 0;
		//           do {
		//             if (*(uint *)(unaff_x24 + 0x18) <= uVar2) {
		//               uVar6 = FUN_0051f84c();
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             if (*(uint *)(unaff_x23 + 0x18) <= uVar2) {
		//               uVar6 = FUN_0051f84c();
		//               FUN_0051e99c(uVar6,0,0);
		//             }
		//             func_0x009fddac();
		//             uVar2 = uVar2 + 1;
		//           } while (uStack0000000000000014 != uVar2);
		//         }
		//         *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//         if ((uStack0000000000000010 & 1) != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//         }
		//         return;
		//       }
		// code_r0x009fdcf8:
		//       uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//       func_0x00a2f8cc(uVar6,0);
		//       FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_01443f00);
		//       uVar6 = FUN_00557724();
		//       func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(uVar6);
		//     }
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(param_1,0);
		//     if (unaff_w27 < uVar1) {
		//       if (uVar1 <= unaff_w22) {
		//         if (uVar1 != 0x602b32ed) {
		//           if ((uVar1 == unaff_w22) &&
		//              (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0143a090,0), (uVar2 & 1) != 0))
		//           {
		//             uVar6 = *(undefined8 *)PTR_DAT_014611b8;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar6,0);
		//             plVar3 = (long *)func_0x00a2ccc4();
		//             in_stack_00000018 = 0;
		//             if (plVar3 != (long *)0x0) {
		//               uVar6 = *(undefined8 *)PTR_DAT_01423360;
		//               in_stack_00000018 = FUN_0052cb94(plVar3,uVar6);
		//               if (in_stack_00000018 == 0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//                 uVar6 = FUN_0051f818(in_stack_00000028);
		//                 FUN_0051e99c(uVar6,0,0);
		//                 func_0x005fd748(&stack0x00000028);
		//                 in_stack_00000018 = 0;
		//               }
		//             }
		//           }
		//           goto code_r0x009fdbe0;
		//         }
		//         uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_014243f8,0);
		//         if ((uVar2 & 1) == 0) goto code_r0x009fdbe0;
		//         uVar6 = *(undefined8 *)PTR_DAT_014523f0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         plVar3 = (long *)func_0x00a2ccc4();
		//         if (plVar3 != (long *)0x0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014207d8;
		//           unaff_x24 = FUN_0052cb94(plVar3,uVar6);
		//           if (unaff_x24 != 0) goto code_r0x009fdbe0;
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//           uVar6 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar6,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//         }
		//         unaff_x24 = 0;
		//         goto code_r0x009fdbe0;
		//       }
		//       if (uVar1 != 0x8d4d225b) {
		//         if ((uVar1 == 0xe1e7b894) &&
		//            (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_01422550,0), (uVar2 & 1) != 0)) {
		//           uStack0000000000000014 = func_0x00a315dc();
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0145ea10,0);
		//       if ((uVar2 & 1) == 0) goto code_r0x009fdbe0;
		//       uVar6 = *(undefined8 *)PTR_DAT_0143ca98;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       plVar3 = (long *)func_0x00a2ccc4();
		//       if (plVar3 != (long *)0x0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_0144ca88;
		//         unaff_x23 = FUN_0052cb94(plVar3,uVar6);
		//         if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//         uVar6 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar6,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//       }
		//       unaff_x23 = 0;
		//       goto code_r0x009fdbe0;
		//     }
		//     if (unaff_w28 < uVar1) {
		//       if (uVar1 == 0x4939908b) {
		//         uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_014512a0,0);
		//         if ((uVar2 & 1) != 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_01436088;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           plVar4 = (long *)func_0x00a2ccc4();
		//           plVar3 = plVar4;
		//           if (plVar4 != (long *)0x0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0143a3c0;
		//             plVar3 = (long *)FUN_0052cb94(plVar4,uVar6);
		//             if (plVar3 == (long *)0x0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar6);
		//               uVar6 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar6,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               plVar3 = (long *)0x0;
		//             }
		//           }
		//           *(long **)(unaff_x19 + 0x20) = plVar3;
		//         }
		//       }
		//       else if ((uVar1 == unaff_w27) &&
		//               (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0145f028,0), (uVar2 & 1) != 0)
		//               ) {
		//         uStack0000000000000008 = func_0x00a315dc();
		//         uStack0000000000000010 = 1;
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 != 0x351df9d2) {
		//       if ((uVar1 == unaff_w28) &&
		//          (uVar2 = func_0x00bd1c68(param_1,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar2 & 1) != 0)) {
		//         uStack000000000000000c = func_0x00a31480();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     param_3 = 0;
		//     param_2 = *(undefined8 *)PTR_DAT_014389f0;
		//   } while( true );
		// }
	}

	// RVA: 0x9FD940
	public bool IsPlaying() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$IsPlaying @ 0x9FD940
		// // bool RobotCam__IsPlaying (RobotCam_o* __this, const MethodInfo* method);
		//
		// void FUN_009fd940(long param_1)
		//
		// {
		//   uint uVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   undefined8 unaff_x21;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long in_stack_00000018;
		//   long lStack0000000000000020;
		//   undefined8 in_stack_00000028;
		//
		//   do {
		//     FUN_005555dc(&stack0x00000028,*(undefined8 *)(param_1 + 0x40),unaff_x21);
		//     uVar3 = FUN_0051f818(in_stack_00000028);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000028);
		//     lStack0000000000000020 = 0;
		// code_r0x009fdbe0:
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x00a31b74();
		//     if ((uVar5 & 1) == 0) {
		//       if (*(long *)(unaff_x19 + 0x20) == 0) {
		//         if ((lStack0000000000000020 == 0) || (in_stack_00000018 == 0)) goto code_r0x009fdcf8;
		//         lVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//         FUN_006f7784(lVar6,0);
		//         *(long *)(lVar6 + 0x10) = lStack0000000000000020;
		//         *(long *)(lVar6 + 0x18) = in_stack_00000018;
		//         *(long *)(unaff_x19 + 0x20) = lVar6;
		//       }
		//       if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//         func_0x009fcf04();
		//         if (0 < (int)uStack0000000000000014) {
		//           uVar5 = 0;
		//           do {
		//             if (*(uint *)(unaff_x24 + 0x18) <= uVar5) {
		//               uVar3 = FUN_0051f84c();
		//               FUN_0051e99c(uVar3,0,0);
		//             }
		//             if (*(uint *)(unaff_x23 + 0x18) <= uVar5) {
		//               uVar3 = FUN_0051f84c();
		//               FUN_0051e99c(uVar3,0,0);
		//             }
		//             func_0x009fddac();
		//             uVar5 = uVar5 + 1;
		//           } while (uStack0000000000000014 != uVar5);
		//         }
		//         *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//         if ((uStack0000000000000010 & 1) != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//         }
		//         return;
		//       }
		// code_r0x009fdcf8:
		//       uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//       func_0x00a2f8cc(uVar3,0);
		//       FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01443f00);
		//       uVar3 = FUN_00557724();
		//       func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(uVar3);
		//     }
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(uVar3,0);
		//     if (unaff_w27 < uVar1) {
		//       if (uVar1 <= unaff_w22) {
		//         if (uVar1 != 0x602b32ed) {
		//           if ((uVar1 == unaff_w22) &&
		//              (uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_0143a090,0), (uVar5 & 1) != 0)) {
		//             uVar3 = *(undefined8 *)PTR_DAT_014611b8;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar3,0);
		//             plVar2 = (long *)func_0x00a2ccc4();
		//             in_stack_00000018 = 0;
		//             if (plVar2 != (long *)0x0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01423360;
		//               in_stack_00000018 = FUN_0052cb94(plVar2,uVar3);
		//               if (in_stack_00000018 == 0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar3);
		//                 uVar3 = FUN_0051f818(in_stack_00000028);
		//                 FUN_0051e99c(uVar3,0,0);
		//                 func_0x005fd748(&stack0x00000028);
		//                 in_stack_00000018 = 0;
		//               }
		//             }
		//           }
		//           goto code_r0x009fdbe0;
		//         }
		//         uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_014243f8,0);
		//         if ((uVar5 & 1) == 0) goto code_r0x009fdbe0;
		//         uVar3 = *(undefined8 *)PTR_DAT_014523f0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar3,0);
		//         plVar2 = (long *)func_0x00a2ccc4();
		//         if (plVar2 != (long *)0x0) {
		//           uVar3 = *(undefined8 *)PTR_DAT_014207d8;
		//           unaff_x24 = FUN_0052cb94(plVar2,uVar3);
		//           if (unaff_x24 != 0) goto code_r0x009fdbe0;
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar3);
		//           uVar3 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar3,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//         }
		//         unaff_x24 = 0;
		//         goto code_r0x009fdbe0;
		//       }
		//       if (uVar1 != 0x8d4d225b) {
		//         if ((uVar1 == 0xe1e7b894) &&
		//            (uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_01422550,0), (uVar5 & 1) != 0)) {
		//           uStack0000000000000014 = func_0x00a315dc();
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_0145ea10,0);
		//       if ((uVar5 & 1) == 0) goto code_r0x009fdbe0;
		//       uVar3 = *(undefined8 *)PTR_DAT_0143ca98;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar3,0);
		//       plVar2 = (long *)func_0x00a2ccc4();
		//       if (plVar2 != (long *)0x0) {
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ca88;
		//         unaff_x23 = FUN_0052cb94(plVar2,uVar3);
		//         if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar3);
		//         uVar3 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar3,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//       }
		//       unaff_x23 = 0;
		//       goto code_r0x009fdbe0;
		//     }
		//     if (unaff_w28 < uVar1) {
		//       if (uVar1 == 0x4939908b) {
		//         uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_014512a0,0);
		//         if ((uVar5 & 1) != 0) {
		//           uVar3 = *(undefined8 *)PTR_DAT_01436088;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar3,0);
		//           plVar4 = (long *)func_0x00a2ccc4();
		//           plVar2 = plVar4;
		//           if (plVar4 != (long *)0x0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_0143a3c0;
		//             plVar2 = (long *)FUN_0052cb94(plVar4,uVar3);
		//             if (plVar2 == (long *)0x0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar3);
		//               uVar3 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar3,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               plVar2 = (long *)0x0;
		//             }
		//           }
		//           *(long **)(unaff_x19 + 0x20) = plVar2;
		//         }
		//       }
		//       else if ((uVar1 == unaff_w27) &&
		//               (uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_0145f028,0), (uVar5 & 1) != 0))
		//       {
		//         uStack0000000000000008 = func_0x00a315dc();
		//         uStack0000000000000010 = 1;
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 != 0x351df9d2) {
		//       if ((uVar1 == unaff_w28) &&
		//          (uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar5 & 1) != 0)) {
		//         uStack000000000000000c = func_0x00a31480();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     uVar5 = func_0x00bd1c68(uVar3,*(undefined8 *)PTR_DAT_014389f0,0);
		//     if ((uVar5 & 1) == 0) goto code_r0x009fdbe0;
		//     uVar3 = *(undefined8 *)PTR_DAT_014343b0;
		//     if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar3,0);
		//     plVar2 = (long *)func_0x00a2ccc4();
		//     lStack0000000000000020 = 0;
		//     if (plVar2 == (long *)0x0) goto code_r0x009fdbe0;
		//     unaff_x21 = *(undefined8 *)PTR_DAT_0144bfe0;
		//     lStack0000000000000020 = FUN_0052cb94(plVar2,unaff_x21);
		//     if (lStack0000000000000020 != 0) goto code_r0x009fdbe0;
		//     param_1 = *plVar2;
		//   } while( true );
		// }
	}

	// RVA: 0x9FD970
	public bool IsPlaying(string anim) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$IsPlaying @ 0x9FD970
		// // bool RobotCam__IsPlaying (RobotCam_o* __this, System_String_o* anim, const MethodInfo* method);
		//
		// void FUN_009fd970(void)
		//
		// {
		//   uint uVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long unaff_x19;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		// code_r0x009fdbe0:
		//   if (unaff_x26 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = func_0x00a31b74();
		//   if ((uVar4 & 1) != 0) {
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(uVar6,0);
		//     if (uVar1 <= unaff_w27) {
		//       if (unaff_w28 < uVar1) {
		//         if (uVar1 == 0x4939908b) {
		//           uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_014512a0,0);
		//           if ((uVar4 & 1) != 0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_01436088;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar6,0);
		//             plVar3 = (long *)func_0x00a2ccc4();
		//             plVar2 = plVar3;
		//             if (plVar3 != (long *)0x0) {
		//               uVar6 = *(undefined8 *)PTR_DAT_0143a3c0;
		//               plVar2 = (long *)FUN_0052cb94(plVar3,uVar6);
		//               if (plVar2 == (long *)0x0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar3 + 0x40),uVar6);
		//                 uVar6 = FUN_0051f818(in_stack_00000028);
		//                 FUN_0051e99c(uVar6,0,0);
		//                 func_0x005fd748(&stack0x00000028);
		//                 plVar2 = (long *)0x0;
		//               }
		//             }
		//             *(long **)(unaff_x19 + 0x20) = plVar2;
		//           }
		//         }
		//         else if ((uVar1 == unaff_w27) &&
		//                 (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0145f028,0), (uVar4 & 1) != 0)
		//                 ) {
		//           uStack0000000000000008 = func_0x00a315dc();
		//           uStack0000000000000010 = 1;
		//         }
		//       }
		//       else if (uVar1 == 0x351df9d2) {
		//         uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_014389f0,0);
		//         if ((uVar4 & 1) != 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014343b0;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           plVar2 = (long *)func_0x00a2ccc4();
		//           in_stack_00000020 = 0;
		//           if (plVar2 != (long *)0x0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0144bfe0;
		//             in_stack_00000020 = FUN_0052cb94(plVar2,uVar6);
		//             if (in_stack_00000020 == 0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//               uVar6 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar6,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               in_stack_00000020 = 0;
		//             }
		//           }
		//         }
		//       }
		//       else if ((uVar1 == unaff_w28) &&
		//               (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar4 & 1) != 0))
		//       {
		//         uStack000000000000000c = func_0x00a31480();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (unaff_w22 < uVar1) {
		//       if (uVar1 == 0x8d4d225b) {
		//         uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0145ea10,0);
		//         if ((uVar4 & 1) != 0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_0143ca98;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar6,0);
		//           plVar2 = (long *)func_0x00a2ccc4();
		//           if (plVar2 != (long *)0x0) {
		//             uVar6 = *(undefined8 *)PTR_DAT_0144ca88;
		//             unaff_x23 = FUN_0052cb94(plVar2,uVar6);
		//             if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//             FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//             uVar6 = FUN_0051f818(in_stack_00000028);
		//             FUN_0051e99c(uVar6,0,0);
		//             func_0x005fd748(&stack0x00000028);
		//           }
		//           unaff_x23 = 0;
		//         }
		//       }
		//       else if ((uVar1 == 0xe1e7b894) &&
		//               (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_01422550,0), (uVar4 & 1) != 0))
		//       {
		//         uStack0000000000000014 = func_0x00a315dc();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 == 0x602b32ed) {
		//       uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_014243f8,0);
		//       if ((uVar4 & 1) != 0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_014523f0;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar6,0);
		//         plVar2 = (long *)func_0x00a2ccc4();
		//         if (plVar2 != (long *)0x0) {
		//           uVar6 = *(undefined8 *)PTR_DAT_014207d8;
		//           unaff_x24 = FUN_0052cb94(plVar2,uVar6);
		//           if (unaff_x24 != 0) goto code_r0x009fdbe0;
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//           uVar6 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar6,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//         }
		//         unaff_x24 = 0;
		//       }
		//     }
		//     else if ((uVar1 == unaff_w22) &&
		//             (uVar4 = func_0x00bd1c68(uVar6,*(undefined8 *)PTR_DAT_0143a090,0), (uVar4 & 1) != 0)) {
		//       uVar6 = *(undefined8 *)PTR_DAT_014611b8;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar6,0);
		//       plVar2 = (long *)func_0x00a2ccc4();
		//       in_stack_00000018 = 0;
		//       if (plVar2 != (long *)0x0) {
		//         uVar6 = *(undefined8 *)PTR_DAT_01423360;
		//         in_stack_00000018 = FUN_0052cb94(plVar2,uVar6);
		//         if (in_stack_00000018 == 0) {
		//           FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar6);
		//           uVar6 = FUN_0051f818(in_stack_00000028);
		//           FUN_0051e99c(uVar6,0,0);
		//           func_0x005fd748(&stack0x00000028);
		//           in_stack_00000018 = 0;
		//         }
		//       }
		//     }
		//     goto code_r0x009fdbe0;
		//   }
		//   if (*(long *)(unaff_x19 + 0x20) == 0) {
		//     if ((in_stack_00000020 == 0) || (in_stack_00000018 == 0)) goto code_r0x009fdcf8;
		//     lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//     FUN_006f7784(lVar5,0);
		//     *(long *)(lVar5 + 0x10) = in_stack_00000020;
		//     *(long *)(lVar5 + 0x18) = in_stack_00000018;
		//     *(long *)(unaff_x19 + 0x20) = lVar5;
		//   }
		//   if ((unaff_x23 != 0) && (unaff_x24 != 0)) {
		//     func_0x009fcf04();
		//     if (0 < (int)uStack0000000000000014) {
		//       uVar4 = 0;
		//       do {
		//         if (*(uint *)(unaff_x24 + 0x18) <= uVar4) {
		//           uVar6 = FUN_0051f84c();
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         if (*(uint *)(unaff_x23 + 0x18) <= uVar4) {
		//           uVar6 = FUN_0051f84c();
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         func_0x009fddac();
		//         uVar4 = uVar4 + 1;
		//       } while (uStack0000000000000014 != uVar4);
		//     }
		//     *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//     if ((uStack0000000000000010 & 1) != 0) {
		//       *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//     }
		//     return;
		//   }
		// code_r0x009fdcf8:
		//   uVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//   func_0x00a2f8cc(uVar6,0);
		//   FUN_0051e99c(uVar6,0,*(undefined8 *)PTR_DAT_01443f00);
		//   uVar6 = FUN_00557724();
		//   func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(uVar6);
		// }
	}

	// RVA: 0x9FD9A8
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$Update @ 0x9FD9A8
		// // void RobotCam__Update (RobotCam_o* __this, const MethodInfo* method);
		//
		// void FUN_009fd9a8(long param_1)
		//
		// {
		//   uint uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   long *plVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   uint in_w8;
		//   undefined8 *in_x9;
		//   long unaff_x19;
		//   undefined8 uVar7;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   uint unaff_w28;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   do {
		//     uVar7 = *in_x9;
		//     if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar7,0);
		//     plVar2 = (long *)func_0x00a2ccc4();
		//     if (plVar2 == (long *)0x0) {
		// code_r0x009fda3c:
		//       lVar3 = 0;
		//     }
		//     else {
		//       uVar7 = *(undefined8 *)PTR_DAT_014207d8;
		//       lVar3 = FUN_0052cb94(plVar2,uVar7);
		//       if (lVar3 == 0) {
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar7);
		//         uVar7 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar7,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//         goto code_r0x009fda3c;
		//       }
		//     }
		// code_r0x009fdbe0:
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x00a31b74();
		//     if ((uVar5 & 1) == 0) {
		//       if (*(long *)(unaff_x19 + 0x20) == 0) {
		//         if ((in_stack_00000020 == 0) || (in_stack_00000018 == 0)) goto code_r0x009fdcf8;
		//         lVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450e80);
		//         FUN_006f7784(lVar6,0);
		//         *(long *)(lVar6 + 0x10) = in_stack_00000020;
		//         *(long *)(lVar6 + 0x18) = in_stack_00000018;
		//         *(long *)(unaff_x19 + 0x20) = lVar6;
		//       }
		//       if ((unaff_x23 != 0) && (lVar3 != 0)) {
		//         func_0x009fcf04();
		//         if (0 < (int)uStack0000000000000014) {
		//           uVar5 = 0;
		//           do {
		//             if (*(uint *)(lVar3 + 0x18) <= uVar5) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if (*(uint *)(unaff_x23 + 0x18) <= uVar5) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             func_0x009fddac();
		//             uVar5 = uVar5 + 1;
		//           } while (uStack0000000000000014 != uVar5);
		//         }
		//         *(byte *)(unaff_x19 + 0x10) = (byte)uStack000000000000000c & 1;
		//         if ((uStack0000000000000010 & 1) != 0) {
		//           *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//         }
		//         return;
		//       }
		// code_r0x009fdcf8:
		//       uVar7 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143b2a8);
		//       func_0x00a2f8cc(uVar7,0);
		//       FUN_0051e99c(uVar7,0,*(undefined8 *)PTR_DAT_01443f00);
		//       uVar7 = FUN_00557724();
		//       func_0x005fd748(&stack0x00000028);
		//                     /* WARNING: Subroutine does not return */
		//       _Unwind_Resume(uVar7);
		//     }
		//     if (unaff_x26 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = func_0x00a31e88();
		//     uVar1 = FUN_0066e110(uVar7,0);
		//     if (uVar1 <= unaff_w27) {
		//       if (unaff_w28 < uVar1) {
		//         if (uVar1 == 0x4939908b) {
		//           uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_014512a0,0);
		//           if ((uVar5 & 1) != 0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_01436088;
		//             if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar7,0);
		//             plVar4 = (long *)func_0x00a2ccc4();
		//             plVar2 = plVar4;
		//             if (plVar4 != (long *)0x0) {
		//               uVar7 = *(undefined8 *)PTR_DAT_0143a3c0;
		//               plVar2 = (long *)FUN_0052cb94(plVar4,uVar7);
		//               if (plVar2 == (long *)0x0) {
		//                 FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar4 + 0x40),uVar7);
		//                 uVar7 = FUN_0051f818(in_stack_00000028);
		//                 FUN_0051e99c(uVar7,0,0);
		//                 func_0x005fd748(&stack0x00000028);
		//                 plVar2 = (long *)0x0;
		//               }
		//             }
		//             *(long **)(unaff_x19 + 0x20) = plVar2;
		//           }
		//         }
		//         else if ((uVar1 == unaff_w27) &&
		//                 (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0145f028,0), (uVar5 & 1) != 0)
		//                 ) {
		//           uStack0000000000000008 = func_0x00a315dc();
		//           uStack0000000000000010 = 1;
		//         }
		//       }
		//       else if (uVar1 == 0x351df9d2) {
		//         uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_014389f0,0);
		//         if ((uVar5 & 1) != 0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_014343b0;
		//           if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar7,0);
		//           plVar2 = (long *)func_0x00a2ccc4();
		//           in_stack_00000020 = 0;
		//           if (plVar2 != (long *)0x0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_0144bfe0;
		//             in_stack_00000020 = FUN_0052cb94(plVar2,uVar7);
		//             if (in_stack_00000020 == 0) {
		//               FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar7);
		//               uVar7 = FUN_0051f818(in_stack_00000028);
		//               FUN_0051e99c(uVar7,0,0);
		//               func_0x005fd748(&stack0x00000028);
		//               in_stack_00000020 = 0;
		//             }
		//           }
		//         }
		//       }
		//       else if ((uVar1 == unaff_w28) &&
		//               (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0145dca0,0), (uVar5 & 1) != 0))
		//       {
		//         uStack000000000000000c = func_0x00a31480();
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     if (unaff_w22 < uVar1) {
		//       if (uVar1 != 0x8d4d225b) {
		//         if ((uVar1 == 0xe1e7b894) &&
		//            (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_01422550,0), (uVar5 & 1) != 0)) {
		//           uStack0000000000000014 = func_0x00a315dc();
		//         }
		//         goto code_r0x009fdbe0;
		//       }
		//       uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0145ea10,0);
		//       if ((uVar5 & 1) == 0) goto code_r0x009fdbe0;
		//       uVar7 = *(undefined8 *)PTR_DAT_0143ca98;
		//       if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar7,0);
		//       plVar2 = (long *)func_0x00a2ccc4();
		//       if (plVar2 != (long *)0x0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_0144ca88;
		//         unaff_x23 = FUN_0052cb94(plVar2,uVar7);
		//         if (unaff_x23 != 0) goto code_r0x009fdbe0;
		//         FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar7);
		//         uVar7 = FUN_0051f818(in_stack_00000028);
		//         FUN_0051e99c(uVar7,0,0);
		//         func_0x005fd748(&stack0x00000028);
		//       }
		//       unaff_x23 = 0;
		//       goto code_r0x009fdbe0;
		//     }
		//     if (uVar1 != 0x602b32ed) {
		//       if ((uVar1 == unaff_w22) &&
		//          (uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_0143a090,0), (uVar5 & 1) != 0)) {
		//         uVar7 = *(undefined8 *)PTR_DAT_014611b8;
		//         if (((*(byte *)(*(long *)PTR_DAT_01420d78 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01420d78 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar7,0);
		//         plVar2 = (long *)func_0x00a2ccc4();
		//         in_stack_00000018 = 0;
		//         if (plVar2 != (long *)0x0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_01423360;
		//           in_stack_00000018 = FUN_0052cb94(plVar2,uVar7);
		//           if (in_stack_00000018 == 0) {
		//             FUN_005555dc(&stack0x00000028,*(undefined8 *)(*plVar2 + 0x40),uVar7);
		//             uVar7 = FUN_0051f818(in_stack_00000028);
		//             FUN_0051e99c(uVar7,0,0);
		//             func_0x005fd748(&stack0x00000028);
		//             in_stack_00000018 = 0;
		//           }
		//         }
		//       }
		//       goto code_r0x009fdbe0;
		//     }
		//     uVar5 = func_0x00bd1c68(uVar7,*(undefined8 *)PTR_DAT_014243f8,0);
		//     if ((uVar5 & 1) == 0) goto code_r0x009fdbe0;
		//     param_1 = *(long *)PTR_DAT_01420d78;
		//     in_w8 = (uint)*(byte *)(param_1 + 0x127);
		//     in_x9 = (undefined8 *)PTR_DAT_014523f0;
		//   } while( true );
		// }
	}

	// RVA: 0x9FDC88
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] RobotCam$$.ctor @ 0x9FDC88
		// // void RobotCam___ctor (RobotCam_o* __this, const MethodInfo* method);
		//
		// void FUN_009fdc88(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   ulong unaff_x21;
		//   ulong unaff_x22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   undefined4 uStack0000000000000008;
		//   byte bStack000000000000000c;
		//   uint in_stack_00000010;
		//
		//   while( true ) {
		//     if (param_1 <= unaff_x21) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     func_0x009fddac();
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x22 == unaff_x21) break;
		//     if (*(uint *)(unaff_x24 + 0x18) <= unaff_x21) {
		//       uVar1 = FUN_0051f84c();
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     param_1 = (ulong)*(uint *)(unaff_x23 + 0x18);
		//   }
		//   *(byte *)(unaff_x19 + 0x10) = bStack000000000000000c & 1;
		//   if ((in_stack_00000010 & 1) != 0) {
		//     *(undefined4 *)(unaff_x19 + 0x40) = uStack0000000000000008;
		//   }
		//   return;
		// }
	}
}
