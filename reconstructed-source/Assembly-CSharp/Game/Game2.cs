// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3851 | Namespace: (global) | Type: Game2
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Game2 : Game
{
	// Fields
	public Transform blockPoints; // 0x168
	public Transform targetPoints; // 0x170
	public GameObject targetObj; // 0x178
	public GameObject playerObj; // 0x180
	public RuntimeAnimatorController gkAC; // 0x188
	private GkController _gk; // 0x190
	private List<Transform> _points; // 0x198
	private List<Transform> _blocks; // 0x1A0
	private float _clapTime; // 0x1A8
	private Vector3 _ballVel; // 0x1AC
	private bool _ballIsKinematic; // 0x1B8
	private float _resetTime; // 0x1BC

	// Properties
	public Menu_Oyun2 menu { get; }

	// Methods

	// RVA: 0x735EF8
	public Menu_Oyun2 get_menu() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$get_menu @ 0x735EF8
		// // Menu_Oyun2_o* Game2__get_menu (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00735ef8(long param_1)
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
		//   long lVar9;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar10;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//     FUN_004e25e0();
		//     plVar4 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(uVar2,0);
		//     FUN_004e26cc(uVar2,plVar4);
		//     FUN_004e2a50(uVar2,0,plVar4);
		//     FUN_004e25e0();
		//     uVar8 = (**(code **)(*unaff_x20 + 0x198))();
		//     FUN_004e25e0(uVar2,0);
		//     FUN_004e26cc(uVar2,uVar8);
		//     FUN_004e2a50(uVar2,1,uVar8);
		//     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar2,0);
		//     lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//     FUN_0093b0a4(lVar10,unaff_x19,0);
		//     while( true ) {
		//       FUN_0051e99c(lVar10,0,*(undefined8 *)PTR_DAT_01435418);
		//       FUN_00557724();
		//       uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       uVar3 = FUN_007ca538(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar1 = FUN_007ca264(plVar4,0);
		//         lVar9 = *unaff_x23;
		//         uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar9);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar1 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar1 + 0x18) == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar9 = *(long *)(lVar1 + 0x20);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar9 != 0) &&
		//            (lVar6 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = lVar9;
		//         if (*(uint *)(lVar1 + 0x18) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar1 = *(long *)(lVar1 + 0x28);
		//         if ((lVar1 != 0) &&
		//            (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar9 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if (*(uint *)(plVar5 + 3) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[5] = lVar1;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar10 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar10;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         if (plVar5 == (long *)0x0) goto code_r0x007366a8;
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar10);
		//         if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar10);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_007366a0;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       uVar3 = FUN_007ca538(plVar4,uVar2,0);
		//       lVar1 = *unaff_x24;
		//       if ((uVar3 & 1) != 0) {
		//         if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         lVar1 = FUN_007ca264(plVar4,0);
		//         lVar9 = *unaff_x23;
		//         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar9);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar1 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar1 + 0x18) == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar1 = *(long *)(lVar1 + 0x20);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar1 != 0) &&
		//            (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar9 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = lVar1;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar10 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar10;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         if (plVar5 == (long *)0x0) goto code_r0x007366a8;
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar10);
		//         if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar10);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_007366a0;
		//       }
		//       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       lVar1 = FUN_007ca298(plVar4,0);
		//       lVar9 = *unaff_x23;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//       }
		//       uVar3 = FUN_008f1d38(lVar1,0,0);
		//       if ((uVar3 & 1) != 0) break;
		//       uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0(plVar4,0);
		//       uVar8 = (**(code **)(*plVar4 + 0x198))(plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//       FUN_004e25e0(uVar2,0);
		//       FUN_004e26cc(uVar2,uVar8);
		//       FUN_004e2a50(uVar2,0,uVar8);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//       lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(lVar10,unaff_x19,0);
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//     plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((plVar4 != (long *)0x0) &&
		//        (lVar9 = FUN_0052cb94(plVar4,*(undefined8 *)(*plVar7 + 0x40)), lVar9 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)plVar7[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar7[4] = (long)plVar4;
		//     if ((lVar1 != 0) && (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar7 + 0x40)), lVar9 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(plVar7 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar7[5] = lVar1;
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar7,*(undefined8 *)(*plVar5 + 0x740));
		//     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar9 = *unaff_x24;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     lVar10 = FUN_007ca688(lVar1,lVar10,0);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar10 != 0) && (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//     {
		//       uVar8 = FUN_0051fe50();
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar8 = FUN_0051f84c();
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar4[4] = lVar10;
		//     plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     if (plVar5 != (long *)0x0) {
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar10);
		//       if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar10);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar2,0,0);
		// DAT_007366a0:
		//       func_0x005fd748(&stack0x00000008);
		//     }
		// code_r0x007366a8:
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     plVar4 = (long *)FUN_0052c8f8(lVar10);
		//     (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98))();
		//   }
		// code_r0x007354dc:
		//   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar10);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar10);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x735F48
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$Awake @ 0x735F48
		// // void Game2__Awake (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00735f48(long param_1,long *param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   (*(code *)**(undefined8 **)(param_1 + 0x98))();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (param_2 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(param_2,lVar3);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_2 + 0x40),lVar3);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x735F9C
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$Start @ 0x735F9C
		// // void Game2__Start (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00735f9c(ulong param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   ulong uVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar4 = FUN_00908a54();
		//       if ((uVar4 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar4 = FUN_00908a54();
		//         if ((uVar4 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar4 = FUN_00908a54();
		//           if ((uVar4 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar4 = FUN_00908a54();
		//             if ((uVar4 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar4 = FUN_00908a54();
		//               if ((uVar4 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0145bf40;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                 lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                 if (lVar7 == 0) {
		//                   FUN_0051ea2c();
		//                 }
		//                 if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                   uVar2 = FUN_0051fe50();
		//                   FUN_0051e99c(uVar2,0,0);
		//                 }
		//                 if (*(int *)(lVar7 + 0x18) == 0) {
		//                   uVar2 = FUN_0051f84c();
		//                   FUN_0051e99c(uVar2,0,0);
		//                 }
		//                 *(long *)(lVar7 + 0x20) = unaff_x21;
		//                 if (plVar5 == (long *)0x0) {
		//                   FUN_0051ea2c(0);
		//                 }
		//                 uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                   (plVar5,lVar7,*(undefined8 *)(*plVar5 + 0x740));
		//                 plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                 lVar7 = *unaff_x24;
		//                 if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//                   FUN_005013d0(lVar7);
		//                 }
		//                 lVar7 = FUN_007ca688();
		//                 if (plVar5 == (long *)0x0) {
		//                   FUN_0051ea2c(0);
		//                 }
		//                 if ((lVar7 != 0) &&
		//                    (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//                   uVar6 = FUN_0051fe50();
		//                   FUN_0051e99c(uVar6,0,0);
		//                 }
		//                 if ((int)plVar5[3] == 0) {
		//                   uVar6 = FUN_0051f84c();
		//                   FUN_0051e99c(uVar6,0,0);
		//                 }
		//                 plVar5[4] = lVar7;
		//                 plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                 lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                 if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar7);
		//                 }
		//                 if (plVar5 != (long *)0x0) {
		//                   plVar3 = (long *)FUN_0052cb94(plVar5,lVar7);
		//                   if (plVar3 != (long *)0x0) goto code_r0x007354dc;
		//                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar7);
		//                   uVar2 = FUN_0051f818(in_stack_00000008);
		//                   FUN_0051e99c(uVar2,0,0);
		//                   func_0x005fd748(&stack0x00000008);
		//                 }
		//                 plVar3 = (long *)0x0;
		//               }
		//               else {
		//                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//                 FUN_007c24b0(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//               FUN_007cdc74(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//             FUN_007c34bc(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//           FUN_007c9ecc(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//         FUN_0078a720(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//       FUN_007895a8(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//     FUN_007cda44(plVar3,0);
		//   }
		// code_r0x007354dc:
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
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x735FA8
	protected override void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$Initialize @ 0x735FA8
		// // void Game2__Initialize (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00735fa8(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8(*param_1);
		//   FUN_007cda44(plVar3,0);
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

	// RVA: 0x7365C8
	public override void StartGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$StartGame @ 0x7365C8
		// // void Game2__StartGame (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_007365c8(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005013d0(param_1);
		//   lVar1 = FUN_007ca688();
		//   if (unaff_x23 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x23 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)unaff_x23[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x23[4] = lVar1;
		//   plVar4 = (long *)FUN_007ca114();
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 != (long *)0x0) goto code_r0x007354dc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x007354dc:
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar2 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar2 != 0) {
		//       return lVar2;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7367C8
	public override void NextLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$NextLevel @ 0x7367C8
		// // void Game2__NextLevel (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_007367c8(long param_1,undefined8 param_2,undefined8 param_3)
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
		//     FUN_0051e99c(param_1,param_2,param_3);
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
		//       goto code_r0x007354dc;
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
		//       goto code_r0x007354dc;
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
		//       goto code_r0x007354dc;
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
		//       goto code_r0x007354dc;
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
		//       goto code_r0x007354dc;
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
		//       if (plVar4 == (long *)0x0) goto code_r0x007366a8;
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//       if (plVar3 != (long *)0x0) goto code_r0x007354dc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar8,0,0);
		//       goto DAT_007366a0;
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
		//       if (plVar4 == (long *)0x0) goto code_r0x007366a8;
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//       if (plVar3 != (long *)0x0) goto code_r0x007354dc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//       uVar8 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar8,0,0);
		//       goto DAT_007366a0;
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
		//     param_1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(param_1,unaff_x19,0);
		//     param_2 = 0;
		//     param_3 = *(undefined8 *)PTR_DAT_01435418;
		//     unaff_x20 = param_1;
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
		//     if (plVar3 != (long *)0x0) goto code_r0x007354dc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7);
		//     uVar8 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar8,0,0);
		// DAT_007366a0:
		//     func_0x005fd748(&stack0x00000008);
		//   }
		// code_r0x007366a8:
		//   plVar3 = (long *)0x0;
		// code_r0x007354dc:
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

	// RVA: 0x73691C
	public override void RestartLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$RestartLevel @ 0x73691C
		// // void Game2__RestartLevel (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_0073691c(void)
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
		//   undefined8 unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_005013d0();
		//     do {
		//       FUN_008f1c98(unaff_x22,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       lVar8 = *unaff_x24;
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       uVar3 = FUN_007ca538();
		//       if ((uVar3 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar8 = FUN_007ca264();
		//         lVar1 = *unaff_x23;
		//         uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar8 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar8 + 0x18) == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar1 = *(long *)(lVar8 + 0x20);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar1 != 0) &&
		//            (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = lVar1;
		//         if (*(uint *)(lVar8 + 0x18) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar8 = *(long *)(lVar8 + 0x28);
		//         if ((lVar8 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if (*(uint *)(plVar5 + 3) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[5] = lVar8;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar8);
		//         }
		//         if (plVar5 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//           if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		// DAT_007366a0:
		//           func_0x005fd748(&stack0x00000008);
		//         }
		// code_r0x007366a8:
		//         plVar4 = (long *)0x0;
		// code_r0x007354dc:
		//         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar8);
		//         }
		//         if (plVar4 != (long *)0x0) {
		//           lVar1 = FUN_0052cb94(plVar4,lVar8);
		//           if (lVar1 != 0) {
		//             return lVar1;
		//           }
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		//           func_0x005fd748(&stack0x00000008);
		//         }
		//         return 0;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       lVar8 = *unaff_x24;
		//       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       uVar3 = FUN_007ca538();
		//       lVar8 = *unaff_x24;
		//       if ((uVar3 & 1) != 0) {
		//         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar8);
		//         }
		//         lVar8 = FUN_007ca264();
		//         lVar1 = *unaff_x23;
		//         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar8 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar8 + 0x18) == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar8 = *(long *)(lVar8 + 0x20);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar8 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = lVar8;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar8);
		//         }
		//         if (plVar5 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//           if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		//           goto DAT_007366a0;
		//         }
		//         goto code_r0x007366a8;
		//       }
		//       if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       lVar8 = FUN_007ca298();
		//       lVar1 = *unaff_x23;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       uVar3 = FUN_008f1d38(lVar8,0,0);
		//       if ((uVar3 & 1) != 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = (long)unaff_x21;
		//         if ((lVar8 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if (*(uint *)(plVar5 + 3) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[5] = lVar8;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar1 = *unaff_x24;
		//         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar8 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = lVar8;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar8);
		//         }
		//         if (plVar5 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//           if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		//           goto DAT_007366a0;
		//         }
		//         goto code_r0x007366a8;
		//       }
		//       uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0();
		//       uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//       FUN_004e25e0(uVar2,0);
		//       FUN_004e26cc(uVar2,uVar7);
		//       FUN_004e2a50(uVar2,0,uVar7);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01435418);
		//       FUN_00557724();
		//       uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       unaff_x22 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     } while (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) == 0) || (*(int *)(*unaff_x23 + 0xd8) != 0));
		//   } while( true );
		// }
	}

	// RVA: 0x736924
	private void OnLevelChanged() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnLevelChanged @ 0x736924
		// // void Game2__OnLevelChanged (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00736924(undefined8 param_1)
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
		//     FUN_008f1c98(param_1,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//       FUN_0078a310(plVar4,0);
		// code_r0x007354dc:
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
		//     uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//       goto code_r0x007354dc;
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
		//       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar1 = *(long *)(lVar8 + 0x20);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar1 != 0) && (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar5[4] = lVar1;
		//       if (*(uint *)(lVar8 + 0x18) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x28);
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
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar4[4] = unaff_x20;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 != (long *)0x0) {
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//         if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		// DAT_007366a0:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x007366a8:
		//       plVar4 = (long *)0x0;
		//       goto code_r0x007354dc;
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
		//       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x20);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar5[4] = lVar8;
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar4[4] = unaff_x20;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 == (long *)0x0) goto code_r0x007366a8;
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_007366a0;
		//       }
		//       goto code_r0x007354dc;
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
		//       if (plVar5 == (long *)0x0) goto code_r0x007366a8;
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_007366a0;
		//       }
		//       goto code_r0x007354dc;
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
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01435418);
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
		//       goto code_r0x007354dc;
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
		//       goto code_r0x007354dc;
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
		//       goto code_r0x007354dc;
		//     }
		//     param_1 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x7369A0
	private void StartLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$StartLevel @ 0x7369A0
		// // void Game2__StartLevel (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_007369a0(ulong param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   ulong uVar4;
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
		//     if ((param_1 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		// code_r0x007354dc:
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar3 != (long *)0x0) {
		//         lVar1 = FUN_0052cb94(plVar3,lVar8);
		//         if (lVar1 != 0) {
		//           return lVar1;
		//         }
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar8);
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
		//     uVar4 = FUN_007ca538();
		//     if ((uVar4 & 1) != 0) {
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
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar1 = *(long *)(lVar8 + 0x20);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar1 != 0) && (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar3[4] = lVar1;
		//       if (*(uint *)(lVar8 + 0x18) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x28);
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar3[5] = lVar8;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar3,*(undefined8 *)(*plVar5 + 0x740));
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
		//         plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//         if (plVar3 != (long *)0x0) goto code_r0x007354dc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		// DAT_007366a0:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x007366a8:
		//       plVar3 = (long *)0x0;
		//       goto code_r0x007354dc;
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
		//     uVar4 = FUN_007ca538();
		//     lVar8 = *unaff_x24;
		//     if ((uVar4 & 1) != 0) {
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
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x20);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar3[4] = lVar8;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar3,*(undefined8 *)(*plVar5 + 0x740));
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
		//       if (plVar5 == (long *)0x0) goto code_r0x007366a8;
		//       plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_007366a0;
		//       }
		//       goto code_r0x007354dc;
		//     }
		//     if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     lVar8 = FUN_007ca298();
		//     lVar1 = *unaff_x23;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar1);
		//     }
		//     uVar4 = FUN_008f1d38(lVar8,0,0);
		//     if ((uVar4 & 1) != 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar3[4] = (long)unaff_x21;
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar3[5] = lVar8;
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar3,*(undefined8 *)(*plVar5 + 0x740));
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
		//       if (plVar5 == (long *)0x0) goto code_r0x007366a8;
		//       plVar3 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_007366a0;
		//       }
		//       goto code_r0x007354dc;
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
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01435418);
		//     FUN_00557724();
		//     uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar3,0);
		//       goto code_r0x007354dc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar3,0);
		//       goto code_r0x007354dc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar3,0);
		//       goto code_r0x007354dc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar4 = FUN_00908a54();
		//     if ((uVar4 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//       FUN_0078a310(plVar3,0);
		//       goto code_r0x007354dc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     param_1 = FUN_00908a54();
		//   } while( true );
		// }
	}

	// RVA: 0x737820
	protected override void ResetStates() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$ResetStates @ 0x737820
		// // void Game2__ResetStates (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00737820(void)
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
		//     uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           uVar3 = FUN_00908a54();
		//                           if ((uVar3 & 1) == 0) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_0145bf40;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//                             lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                             if (lVar7 == 0) {
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                               uVar2 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             if (*(int *)(lVar7 + 0x18) == 0) {
		//                               uVar2 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar2,0,0);
		//                             }
		//                             *(long *)(lVar7 + 0x20) = unaff_x21;
		//                             if (plVar5 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar2 = (**(code **)(*plVar5 + 0x738))
		//                                               (plVar5,lVar7,*(undefined8 *)(*plVar5 + 0x740));
		//                             plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             lVar7 = *unaff_x24;
		//                             if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar7 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar7);
		//                             }
		//                             lVar7 = FUN_007ca688();
		//                             if (plVar5 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar7 != 0) &&
		//                                (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)),
		//                                lVar1 == 0)) {
		//                               uVar6 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar6,0,0);
		//                             }
		//                             if ((int)plVar5[3] == 0) {
		//                               uVar6 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar6,0,0);
		//                             }
		//                             plVar5[4] = lVar7;
		//                             plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//                             lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar7);
		//                             }
		//                             if (plVar5 != (long *)0x0) {
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar7);
		//                               if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar7);
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                               FUN_0051e99c(uVar2,0,0);
		//                               func_0x005fd748(&stack0x00000008);
		//                             }
		//                             plVar4 = (long *)0x0;
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//                             FUN_007c24b0(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//                           FUN_007cdc74(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//                         FUN_007c34bc(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//                       FUN_007c9ecc(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//                     FUN_0078a720(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//                   FUN_007895a8(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//                 FUN_007cda44(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//               FUN_007c30e8(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//             FUN_007cd81c(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//         FUN_007cd5f4(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//       FUN_007c2998(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//     FUN_007c9b20(plVar4,0);
		//   }
		// code_r0x007374cc:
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

	// RVA: 0x736FF4
	private void CreateBlocks() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$CreateBlocks @ 0x736FF4
		// // void Game2__CreateBlocks (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00736ff4(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   undefined8 unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051e99c(param_1,0,0);
		//   if (*(uint *)(unaff_x25 + 0x18) < 2) {
		//     uVar1 = FUN_0051f84c();
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(undefined8 *)(unaff_x25 + 0x28) = unaff_x22;
		//   if (unaff_x23 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x23 + 0x738))();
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
		//     if (plVar5 != (long *)0x0) goto code_r0x007354dc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x007354dc:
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

	// RVA: 0x737ECC
	private void CreateBlockObjects(BlockType type, int count) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$CreateBlockObjects @ 0x737ECC
		// // void Game2__CreateBlockObjects (Game2_o* __this, int32_t type, int32_t count, const MethodInfo* method);
		//
		// long FUN_00737ecc(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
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

	// RVA: 0x73744C
	private void CreateTargets() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$CreateTargets @ 0x73744C
		// // void Game2__CreateTargets (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_0073744c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined8 *puVar9;
		//   int in_w8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = func_0x00cc8974();
		//   if (lVar1 != 0) {
		//     uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a260);
		//     FUN_007ccdac();
		//     lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//     if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar1);
		//     }
		//     plVar3 = (long *)FUN_0052c8f8(lVar1);
		//     (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar3,uVar2);
		//     goto code_r0x007374cc;
		//   }
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_0090a1d4();
		//   if ((uVar5 & 1) == 0) {
		//     if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar5 = FUN_007ca148();
		//     if ((uVar5 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01454388;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar5 = FUN_00908a54();
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar5 = FUN_00908a54();
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01443e50;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar5 = FUN_00908a54();
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01443a30;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar5 = FUN_00908a54();
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar5 = FUN_00908a54();
		//               if ((uVar5 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar5 = FUN_00908a54();
		//                 if ((uVar5 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar5 = FUN_00908a54();
		//                   if ((uVar5 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar5 = FUN_00908a54();
		//                     if ((uVar5 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar5 = FUN_00908a54();
		//                       if ((uVar5 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar5 = FUN_00908a54();
		//                         if ((uVar5 & 1) == 0) {
		//                           uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar2,0);
		//                           uVar5 = FUN_00908a54();
		//                           if ((uVar5 & 1) == 0) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar5 = FUN_00908a54();
		//                             if ((uVar5 & 1) == 0) {
		//                               uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar2,0);
		//                               uVar5 = FUN_00908a54();
		//                               if ((uVar5 & 1) == 0) {
		//                                 uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar2,0);
		//                                 uVar5 = FUN_00908a54();
		//                                 if ((uVar5 & 1) == 0) {
		//                                   uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar2,0);
		//                                   uVar5 = FUN_00908a54();
		//                                   if ((uVar5 & 1) == 0) {
		//                                     uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar2,0);
		//                                     uVar5 = FUN_00908a54();
		//                                     if ((uVar5 & 1) == 0) goto code_r0x007387c0;
		//                                     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                                     FUN_007c364c(plVar3,0);
		//                                   }
		//                                   else {
		//                                     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                                     FUN_0078a5f8(plVar3,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                                   FUN_0078a464(plVar3,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                                 FUN_007ca044(plVar3,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                               FUN_0078a850(plVar3,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                             FUN_007896d0(plVar3,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                           FUN_007cdb58(plVar3,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                         FUN_007c3260(plVar3,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                       FUN_007cd930(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                     FUN_007c2ecc(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//                   FUN_007cd708(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//                 FUN_007c2b10(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//               FUN_007c9c98(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//             FUN_00789480(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//           FUN_0078918c(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//         FUN_007cad74(plVar3,0);
		//       }
		//       goto code_r0x007374cc;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar3 = (long *)FUN_007c6074();
		//     lVar1 = *unaff_x23;
		//     uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar1);
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//     if ((uVar5 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar2 = FUN_008f1c98(uVar2,0);
		//         uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01443a30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar2 = FUN_008f1c98(uVar2,0);
		//           uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//           if ((uVar5 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar2 = FUN_008f1c98(uVar2,0);
		//             uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar2 = FUN_008f1c98(uVar2,0);
		//               uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//               if ((uVar5 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar2 = FUN_008f1c98(uVar2,0);
		//                 uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//                 if ((uVar5 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar2 = FUN_008f1c98(uVar2,0);
		//                   uVar5 = FUN_00908a54(plVar3,uVar2,0);
		//                   if ((uVar5 & 1) == 0) {
		//                     uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                     FUN_004e25e0();
		//                     unaff_x21 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                     FUN_004e25e0(uVar2,0);
		//                     FUN_004e26cc(uVar2,unaff_x21);
		//                     FUN_004e2a50(uVar2,0,unaff_x21);
		//                     FUN_004e25e0(plVar3,0);
		//                     uVar7 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
		//                     FUN_004e25e0(uVar2,0);
		//                     FUN_004e26cc(uVar2,uVar7);
		//                     FUN_004e2a50(uVar2,1,uVar7);
		//                     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar2,0);
		//                     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                     FUN_0093b0a4(unaff_x20,unaff_x19,0);
		//                     while( true ) {
		//                       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014237d8);
		//                       FUN_00557724();
		// code_r0x007387c0:
		//                       uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       uVar5 = FUN_00908a54(unaff_x21,uVar2,0);
		//                       if ((uVar5 & 1) != 0) {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                         FUN_007cdd90(plVar3,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       uVar5 = FUN_00908a54(unaff_x21,uVar2,0);
		//                       if ((uVar5 & 1) != 0) {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                         FUN_007c276c(plVar3,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       uVar5 = FUN_00908a54(unaff_x21,uVar2,0);
		//                       if ((uVar5 & 1) != 0) {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                         FUN_007cae90(plVar3,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       uVar5 = FUN_00908a54(unaff_x21,uVar2,0);
		//                       if ((uVar5 & 1) != 0) {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                         FUN_0078a310(plVar3,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       uVar5 = FUN_00908a54(unaff_x21,uVar2,0);
		//                       if ((uVar5 & 1) != 0) {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                         func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       lVar1 = *unaff_x24;
		//                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       uVar5 = FUN_007ca538(unaff_x21,uVar2,0);
		//                       if ((uVar5 & 1) != 0) {
		//                         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         lVar1 = FUN_007ca264(unaff_x21,0);
		//                         lVar4 = *unaff_x23;
		//                         uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar4 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar4);
		//                         }
		//                         plVar3 = (long *)FUN_008f1c98(uVar2,0);
		//                         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                         if (lVar1 == 0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if (*(int *)(lVar1 + 0x18) == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar4 = *(long *)(lVar1 + 0x20);
		//                         if (plVar6 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar4 != 0) &&
		//                            (lVar8 = FUN_0052cb94(lVar4,*(undefined8 *)(*plVar6 + 0x40)), lVar8 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar6[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar6[4] = lVar4;
		//                         if (*(uint *)(lVar1 + 0x18) < 2) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar1 = *(long *)(lVar1 + 0x28);
		//                         if ((lVar1 != 0) &&
		//                            (lVar4 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar4 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if (*(uint *)(plVar6 + 3) < 2) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar6[5] = lVar1;
		//                         if (plVar3 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar2 = (**(code **)(*plVar3 + 0x738))
		//                                           (plVar3,plVar6,*(undefined8 *)(*plVar3 + 0x740));
		//                         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         if (plVar3 == (long *)0x0) {
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x20 != 0) &&
		//                            (lVar1 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)),
		//                            lVar1 == 0)) {
		//                           uVar7 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         if ((int)plVar3[3] == 0) {
		//                           uVar7 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         plVar3[4] = unaff_x20;
		//                         plVar6 = (long *)FUN_007ca114(uVar2,plVar3,0);
		//                         lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar1);
		//                         }
		//                         if (plVar6 == (long *)0x0) goto code_r0x00738698;
		//                         plVar3 = (long *)FUN_0052cb94(plVar6,lVar1);
		//                         if (plVar3 != (long *)0x0) goto code_r0x007374cc;
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar1);
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                         FUN_0051e99c(uVar2,0,0);
		//                         goto DAT_00738690;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar2 = FUN_008f1c98(uVar2,0);
		//                       lVar1 = *unaff_x24;
		//                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       uVar5 = FUN_007ca538(unaff_x21,uVar2,0);
		//                       lVar1 = *unaff_x24;
		//                       if ((uVar5 & 1) != 0) {
		//                         if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         lVar1 = FUN_007ca264(unaff_x21,0);
		//                         lVar4 = *unaff_x23;
		//                         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar4 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar4);
		//                         }
		//                         plVar3 = (long *)FUN_008f1c98(uVar2,0);
		//                         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                         if (lVar1 == 0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if (*(int *)(lVar1 + 0x18) == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar1 = *(long *)(lVar1 + 0x20);
		//                         if (plVar6 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar1 != 0) &&
		//                            (lVar4 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar4 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar6[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar6[4] = lVar1;
		//                         if (plVar3 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar2 = (**(code **)(*plVar3 + 0x738))
		//                                           (plVar3,plVar6,*(undefined8 *)(*plVar3 + 0x740));
		//                         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         if (plVar3 == (long *)0x0) {
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x20 != 0) &&
		//                            (lVar1 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)),
		//                            lVar1 == 0)) {
		//                           uVar7 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         if ((int)plVar3[3] == 0) {
		//                           uVar7 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         plVar3[4] = unaff_x20;
		//                         plVar6 = (long *)FUN_007ca114(uVar2,plVar3,0);
		//                         lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar1);
		//                         }
		//                         if (plVar6 == (long *)0x0) goto code_r0x00738698;
		//                         plVar3 = (long *)FUN_0052cb94(plVar6,lVar1);
		//                         if (plVar3 != (long *)0x0) goto code_r0x007374cc;
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar1);
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                         FUN_0051e99c(uVar2,0,0);
		//                         goto DAT_00738690;
		//                       }
		//                       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       lVar1 = FUN_007ca298(unaff_x21,0);
		//                       lVar4 = *unaff_x23;
		//                       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar4 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar4);
		//                       }
		//                       uVar5 = FUN_008f1d38(lVar1,0,0);
		//                       if ((uVar5 & 1) != 0) break;
		//                       uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       FUN_004e25e0(unaff_x21,0);
		//                       uVar7 = (**(code **)(*unaff_x21 + 0x198))
		//                                         (unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//                       FUN_004e25e0(uVar2,0);
		//                       FUN_004e26cc(uVar2,uVar7);
		//                       FUN_004e2a50(uVar2,0,uVar7);
		//                       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     plVar3 = (long *)FUN_008f1c98(uVar2,0);
		//                     plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                     if (plVar6 == (long *)0x0) {
		//                       FUN_0051ea2c();
		//                     }
		//                     if ((unaff_x21 != (long *)0x0) &&
		//                        (lVar4 = FUN_0052cb94(unaff_x21,*(undefined8 *)(*plVar6 + 0x40)), lVar4 == 0)
		//                        ) {
		//                       uVar2 = FUN_0051fe50();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if ((int)plVar6[3] == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar6[4] = (long)unaff_x21;
		//                     if ((lVar1 != 0) &&
		//                        (lVar4 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar4 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if (*(uint *)(plVar6 + 3) < 2) {
		//                       uVar2 = FUN_0051f84c();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar6[5] = lVar1;
		//                     if (plVar3 == (long *)0x0) {
		//                       FUN_0051ea2c(0);
		//                     }
		//                     uVar2 = (**(code **)(*plVar3 + 0x738))
		//                                       (plVar3,plVar6,*(undefined8 *)(*plVar3 + 0x740));
		//                     plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     lVar4 = *unaff_x24;
		//                     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar4);
		//                     }
		//                     lVar1 = FUN_007ca688(lVar1,unaff_x20,0);
		//                     if (plVar3 == (long *)0x0) {
		//                       FUN_0051ea2c(0);
		//                     }
		//                     if ((lVar1 != 0) &&
		//                        (lVar4 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)), lVar4 == 0)) {
		//                       uVar7 = FUN_0051fe50();
		//                       FUN_0051e99c(uVar7,0,0);
		//                     }
		//                     if ((int)plVar3[3] == 0) {
		//                       uVar7 = FUN_0051f84c();
		//                       FUN_0051e99c(uVar7,0,0);
		//                     }
		//                     plVar3[4] = lVar1;
		//                     plVar6 = (long *)FUN_007ca114(uVar2,plVar3,0);
		//                     lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                     if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar1);
		//                     }
		//                     if (plVar6 != (long *)0x0) {
		//                       plVar3 = (long *)FUN_0052cb94(plVar6,lVar1);
		//                       if (plVar3 != (long *)0x0) goto code_r0x007374cc;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar1);
		//                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar2,0,0);
		// DAT_00738690:
		//                       func_0x005fd748(&stack0x00000008);
		//                     }
		//                     goto code_r0x00738698;
		//                   }
		//                   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar1);
		//                   }
		//                   plVar3 = (long *)FUN_0052c8f8(lVar1);
		//                   puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                 }
		//                 else {
		//                   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar1);
		//                   }
		//                   plVar3 = (long *)FUN_0052c8f8(lVar1);
		//                   puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                 }
		//               }
		//               else {
		//                 lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                 if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar1);
		//                 }
		//                 plVar3 = (long *)FUN_0052c8f8(lVar1);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//               }
		//             }
		//             else {
		//               lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//               if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar1);
		//               }
		//               plVar3 = (long *)FUN_0052c8f8(lVar1);
		//               puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//             }
		//           }
		//           else {
		//             lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//             if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar1);
		//             }
		//             plVar3 = (long *)FUN_0052c8f8(lVar1);
		//             puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//           }
		//         }
		//         else {
		//           lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//           if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar1);
		//           }
		//           plVar3 = (long *)FUN_0052c8f8(lVar1);
		//           puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//         }
		//       }
		//       else {
		//         lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//         if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar1);
		//         }
		//         plVar3 = (long *)FUN_0052c8f8(lVar1);
		//         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//       }
		//     }
		//     else {
		//       lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//       if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar1);
		//       }
		//       plVar3 = (long *)FUN_0052c8f8(lVar1);
		//       puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//     }
		//     (*(code *)*puVar9)();
		//   }
		//   else {
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar1 = (**(code **)(*unaff_x21 + 0x768))();
		//     lVar4 = *unaff_x23;
		//     uVar2 = *(undefined8 *)PTR_DAT_014517a8;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//       FUN_00789060(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01443e50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//       FUN_00789358(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01443a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//       FUN_007c9b20(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01451390;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//       FUN_007c2998(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//       FUN_007cd5f4(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//       FUN_007c2d54(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//       FUN_007cd81c(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//       FUN_007c30e8(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//       FUN_007cda44(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//       FUN_007895a8(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//       FUN_0078a720(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//       FUN_007c9ecc(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//       FUN_007c34bc(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//       FUN_007cdc74(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar2 = FUN_008f1c98(uVar2,0);
		//     uVar5 = FUN_00908a54(lVar1,uVar2,0);
		//     if ((uVar5 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//       FUN_007c24b0(plVar3,0);
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_0145bf40;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar3 = (long *)FUN_008f1c98(uVar2,0);
		//     plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((lVar1 != 0) && (lVar4 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar6 + 0x40)), lVar4 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)plVar6[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar6[4] = lVar1;
		//     if (plVar3 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar6,*(undefined8 *)(*plVar3 + 0x740));
		//     plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar4 = *unaff_x24;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     lVar1 = FUN_007ca688(lVar1);
		//     if (plVar3 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar1 != 0) && (lVar4 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar3 + 0x40)), lVar4 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar3[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar3[4] = lVar1;
		//     plVar6 = (long *)FUN_007ca114(uVar2,plVar3,0);
		//     lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar1);
		//     }
		//     if (plVar6 != (long *)0x0) {
		//       plVar3 = (long *)FUN_0052cb94(plVar6,lVar1);
		//       if (plVar3 != (long *)0x0) goto code_r0x007374cc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar1);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar2,0,0);
		//       goto DAT_00738690;
		//     }
		// code_r0x00738698:
		//     plVar3 = (long *)0x0;
		//   }
		// code_r0x007374cc:
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     lVar4 = FUN_0052cb94(plVar3,lVar1);
		//     if (lVar4 != 0) {
		//       return lVar4;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar1);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x737F04
	private void CreateTargetObjects(TargetType type, int count) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$CreateTargetObjects @ 0x737F04
		// // void Game2__CreateTargetObjects (Game2_o* __this, int32_t type, int32_t count, const MethodInfo* method);
		//
		// long FUN_00737f04(void)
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
		//   long lVar9;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long lVar10;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//     FUN_004e25e0();
		//     plVar4 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(uVar2,0);
		//     FUN_004e26cc(uVar2,plVar4);
		//     FUN_004e2a50(uVar2,0,plVar4);
		//     FUN_004e25e0();
		//     uVar8 = (**(code **)(*unaff_x20 + 0x198))();
		//     FUN_004e25e0(uVar2,0);
		//     FUN_004e26cc(uVar2,uVar8);
		//     FUN_004e2a50(uVar2,1,uVar8);
		//     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar2,0);
		//     lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//     FUN_0093b0a4(lVar10,unaff_x19,0);
		//     while( true ) {
		//       FUN_0051e99c(lVar10,0,*(undefined8 *)PTR_DAT_014237d8);
		//       FUN_00557724();
		//       uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x007374cc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x007374cc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x007374cc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x007374cc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x007374cc;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       uVar3 = FUN_007ca538(plVar4,uVar2,0);
		//       if ((uVar3 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar1 = FUN_007ca264(plVar4,0);
		//         lVar9 = *unaff_x23;
		//         uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar9);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar1 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar1 + 0x18) == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar9 = *(long *)(lVar1 + 0x20);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar9 != 0) &&
		//            (lVar6 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = lVar9;
		//         if (*(uint *)(lVar1 + 0x18) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar1 = *(long *)(lVar1 + 0x28);
		//         if ((lVar1 != 0) &&
		//            (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar9 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if (*(uint *)(plVar5 + 3) < 2) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[5] = lVar1;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar10 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar10;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         if (plVar5 == (long *)0x0) goto code_r0x00738698;
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar10);
		//         if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar10);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_00738690;
		//       }
		//       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar2 = FUN_008f1c98(uVar2,0);
		//       lVar1 = *unaff_x24;
		//       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       uVar3 = FUN_007ca538(plVar4,uVar2,0);
		//       lVar1 = *unaff_x24;
		//       if ((uVar3 & 1) != 0) {
		//         if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar1);
		//         }
		//         lVar1 = FUN_007ca264(plVar4,0);
		//         lVar9 = *unaff_x23;
		//         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar9);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar1 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar1 + 0x18) == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         lVar1 = *(long *)(lVar1 + 0x20);
		//         if (plVar5 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar1 != 0) &&
		//            (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar9 == 0)) {
		//           uVar2 = FUN_0051fe50();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         if ((int)plVar5[3] == 0) {
		//           uVar2 = FUN_0051f84c();
		//           FUN_0051e99c(uVar2,0,0);
		//         }
		//         plVar5[4] = lVar1;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar10 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar10;
		//         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//         lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar10);
		//         }
		//         if (plVar5 == (long *)0x0) goto code_r0x00738698;
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar10);
		//         if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar10);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_00738690;
		//       }
		//       if (((*(ushort *)(lVar1 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar1);
		//       }
		//       lVar1 = FUN_007ca298(plVar4,0);
		//       lVar9 = *unaff_x23;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//       }
		//       uVar3 = FUN_008f1d38(lVar1,0,0);
		//       if ((uVar3 & 1) != 0) break;
		//       uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0(plVar4,0);
		//       uVar8 = (**(code **)(*plVar4 + 0x198))(plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//       FUN_004e25e0(uVar2,0);
		//       FUN_004e26cc(uVar2,uVar8);
		//       FUN_004e2a50(uVar2,0,uVar8);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//       lVar10 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(lVar10,unaff_x19,0);
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//     plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((plVar4 != (long *)0x0) &&
		//        (lVar9 = FUN_0052cb94(plVar4,*(undefined8 *)(*plVar7 + 0x40)), lVar9 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if ((int)plVar7[3] == 0) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar7[4] = (long)plVar4;
		//     if ((lVar1 != 0) && (lVar9 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar7 + 0x40)), lVar9 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(plVar7 + 3) < 2) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     plVar7[5] = lVar1;
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,plVar7,*(undefined8 *)(*plVar5 + 0x740));
		//     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar9 = *unaff_x24;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     lVar10 = FUN_007ca688(lVar1,lVar10,0);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar10 != 0) && (lVar1 = FUN_0052cb94(lVar10,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//     {
		//       uVar8 = FUN_0051fe50();
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar8 = FUN_0051f84c();
		//       FUN_0051e99c(uVar8,0,0);
		//     }
		//     plVar4[4] = lVar10;
		//     plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     if (plVar5 != (long *)0x0) {
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar10);
		//       if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar10);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar2,0,0);
		// DAT_00738690:
		//       func_0x005fd748(&stack0x00000008);
		//     }
		// code_r0x00738698:
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//     if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar10);
		//     }
		//     plVar4 = (long *)FUN_0052c8f8(lVar10);
		//     (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98))();
		//   }
		// code_r0x007374cc:
		//   lVar10 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar10 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar10);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar10);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar10);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x737FCC
	private void OnTargetCollision(TargetController target) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnTargetCollision @ 0x737FCC
		// // void Game2__OnTargetCollision (Game2_o* __this, TargetController_o* target, const MethodInfo* method);
		//
		// long FUN_00737fcc(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   int in_w8;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     while( true ) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) != 0) {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                         FUN_007cdd90(plVar4,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) != 0) {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                         FUN_007c276c(plVar4,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) != 0) {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                         FUN_007cae90(plVar4,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) != 0) {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                         FUN_0078a310(plVar4,0);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) != 0) {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                         goto code_r0x007374cc;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       lVar8 = *unaff_x24;
		//                       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar8 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar8);
		//                       }
		//                       uVar3 = FUN_007ca538();
		//                       if ((uVar3 & 1) != 0) {
		//                         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         lVar8 = FUN_007ca264();
		//                         lVar1 = *unaff_x23;
		//                         uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                         if (lVar8 == 0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if (*(int *)(lVar8 + 0x18) == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar1 = *(long *)(lVar8 + 0x20);
		//                         if (plVar5 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar1 != 0) &&
		//                            (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar5[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar5[4] = lVar1;
		//                         if (*(uint *)(lVar8 + 0x18) < 2) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar8 = *(long *)(lVar8 + 0x28);
		//                         if ((lVar8 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if (*(uint *)(plVar5 + 3) < 2) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar5[5] = lVar8;
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                           (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x20 != 0) &&
		//                            (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                            lVar8 == 0)) {
		//                           uVar7 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar7 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         plVar4[4] = unaff_x20;
		//                         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar8);
		//                         }
		//                         if (plVar5 == (long *)0x0) goto code_r0x00738698;
		//                         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                         if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                         FUN_0051e99c(uVar2,0,0);
		//                         goto DAT_00738690;
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       lVar8 = *unaff_x24;
		//                       if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar8 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar8);
		//                       }
		//                       uVar3 = FUN_007ca538();
		//                       lVar8 = *unaff_x24;
		//                       if ((uVar3 & 1) != 0) {
		//                         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         lVar8 = FUN_007ca264();
		//                         lVar1 = *unaff_x23;
		//                         uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                         plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                         if (lVar8 == 0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if (*(int *)(lVar8 + 0x18) == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         lVar8 = *(long *)(lVar8 + 0x20);
		//                         if (plVar5 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar8 != 0) &&
		//                            (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)
		//                            ) {
		//                           uVar2 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         if ((int)plVar5[3] == 0) {
		//                           uVar2 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar2,0,0);
		//                         }
		//                         plVar5[4] = lVar8;
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                           (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x20 != 0) &&
		//                            (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                            lVar8 == 0)) {
		//                           uVar7 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar7 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar7,0,0);
		//                         }
		//                         plVar4[4] = unaff_x20;
		//                         plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                         lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar8);
		//                         }
		//                         if (plVar5 == (long *)0x0) goto code_r0x00738698;
		//                         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                         if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                         FUN_0051e99c(uVar2,0,0);
		//                         goto DAT_00738690;
		//                       }
		//                       if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                          (*(int *)(lVar8 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar8);
		//                       }
		//                       lVar8 = FUN_007ca298();
		//                       lVar1 = *unaff_x23;
		//                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       uVar3 = FUN_008f1d38(lVar8,0,0);
		//                       if ((uVar3 & 1) != 0) break;
		//                       uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       FUN_004e25e0();
		//                       uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                       FUN_004e25e0(uVar2,0);
		//                       FUN_004e26cc(uVar2,uVar7);
		//                       FUN_004e2a50(uVar2,0,uVar7);
		//                       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014237d8);
		//                       FUN_00557724();
		//                     }
		//                     uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                     plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                     if (plVar5 == (long *)0x0) {
		//                       FUN_0051ea2c();
		//                     }
		//                     if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if ((int)plVar5[3] == 0) {
		//                       uVar2 = FUN_0051f84c();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar5[4] = (long)unaff_x21;
		//                     if ((lVar8 != 0) &&
		//                        (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//                       uVar2 = FUN_0051fe50();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     if (*(uint *)(plVar5 + 3) < 2) {
		//                       uVar2 = FUN_0051f84c();
		//                       FUN_0051e99c(uVar2,0,0);
		//                     }
		//                     plVar5[5] = lVar8;
		//                     if (plVar4 == (long *)0x0) {
		//                       FUN_0051ea2c(0);
		//                     }
		//                     uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                       (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                     lVar1 = *unaff_x24;
		//                     if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0))
		//                     {
		//                       FUN_005013d0(lVar1);
		//                     }
		//                     lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//                     if (plVar4 == (long *)0x0) {
		//                       FUN_0051ea2c(0);
		//                     }
		//                     if ((lVar8 != 0) &&
		//                        (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//                       uVar7 = FUN_0051fe50();
		//                       FUN_0051e99c(uVar7,0,0);
		//                     }
		//                     if ((int)plVar4[3] == 0) {
		//                       uVar7 = FUN_0051f84c();
		//                       FUN_0051e99c(uVar7,0,0);
		//                     }
		//                     plVar4[4] = lVar8;
		//                     plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                     lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                     if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar8);
		//                     }
		//                     if (plVar5 != (long *)0x0) {
		//                       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                       if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//                       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                       uVar2 = FUN_0051f818(in_stack_00000008);
		//                       FUN_0051e99c(uVar2,0,0);
		// DAT_00738690:
		//                       func_0x005fd748(&stack0x00000008);
		//                     }
		// code_r0x00738698:
		//                     plVar4 = (long *)0x0;
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                     FUN_007c364c(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                   FUN_0078a5f8(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                 FUN_0078a464(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//               FUN_007ca044(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//             FUN_0078a850(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//           FUN_007896d0(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//         FUN_007cdb58(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//       FUN_007c3260(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//     FUN_007cd930(plVar4,0);
		//   }
		// code_r0x007374cc:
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

	// RVA: 0x7382B0
	private void OnBallUpdate(Ball b) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnBallUpdate @ 0x7382B0
		// // void Game2__OnBallUpdate (Game2_o* __this, Ball_o* b, const MethodInfo* method);
		//
		// long FUN_007382b0(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//   FUN_007c34bc(plVar3,0);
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

	// RVA: 0x737BDC
	private void OnFullTime() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnFullTime @ 0x737BDC
		// // void Game2__OnFullTime (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00737bdc(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//   FUN_007c2d54(plVar3,0);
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

	// RVA: 0x738418
	protected override void OnPaused() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnPaused @ 0x738418
		// // void Game2__OnPaused (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00738418(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   undefined8 uVar6;
		//   int in_w8;
		//   long lVar7;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98();
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_0145bf40;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar5 = (long *)FUN_008f1c98(uVar2,0);
		//     lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//       uVar2 = FUN_0051fe50();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(int *)(lVar7 + 0x18) == 0) {
		//       uVar2 = FUN_0051f84c();
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     *(long *)(lVar7 + 0x20) = unaff_x21;
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = (**(code **)(*plVar5 + 0x738))(plVar5,lVar7,*(undefined8 *)(*plVar5 + 0x740));
		//     plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar7 = *unaff_x24;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     lVar7 = FUN_007ca688();
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar7 != 0) && (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//       uVar6 = FUN_0051fe50();
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     if ((int)plVar5[3] == 0) {
		//       uVar6 = FUN_0051f84c();
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     plVar5[4] = lVar7;
		//     plVar5 = (long *)FUN_007ca114(uVar2,plVar5,0);
		//     lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar7);
		//     }
		//     if (plVar5 != (long *)0x0) {
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar7);
		//       if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar7);
		//       uVar2 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar2,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//     }
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//     FUN_007c24b0(plVar4,0);
		//   }
		// code_r0x007374cc:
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

	// RVA: 0x738664
	protected override void OnResume() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnResume @ 0x738664
		// // void Game2__OnResume (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00738664(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x20 == (long *)0x0) {
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x22 + 0x40));
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     unaff_x20 = (long *)0x0;
		//   }
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (unaff_x20 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(unaff_x20,lVar3);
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

	// RVA: 0x738838
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$Update @ 0x738838
		// // void Game2__Update (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00738838(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   uint in_w9;
		//   long lVar8;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     if (((in_w9 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(unaff_x22,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar4,0);
		//       goto code_r0x007374cc;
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
		//       goto code_r0x007374cc;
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
		//       goto code_r0x007374cc;
		//     }
		//     uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) != 0) {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//       goto code_r0x007374cc;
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
		//       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar1 = *(long *)(lVar8 + 0x20);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar1 != 0) && (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar5[4] = lVar1;
		//       if (*(uint *)(lVar8 + 0x18) < 2) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x28);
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
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar4[4] = unaff_x20;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 != (long *)0x0) {
		//         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//         if (plVar4 != (long *)0x0) goto code_r0x007374cc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		// DAT_00738690:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x00738698:
		//       plVar4 = (long *)0x0;
		//       goto code_r0x007374cc;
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
		//       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x20);
		//       if (plVar5 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//       {
		//         uVar2 = FUN_0051fe50();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       if ((int)plVar5[3] == 0) {
		//         uVar2 = FUN_0051f84c();
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       plVar5[4] = lVar8;
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//         uVar7 = FUN_0051fe50();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       if ((int)plVar4[3] == 0) {
		//         uVar7 = FUN_0051f84c();
		//         FUN_0051e99c(uVar7,0,0);
		//       }
		//       plVar4[4] = unaff_x20;
		//       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar8);
		//       }
		//       if (plVar5 == (long *)0x0) goto code_r0x00738698;
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_00738690;
		//       }
		//       goto code_r0x007374cc;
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
		//       if (plVar5 == (long *)0x0) goto code_r0x00738698;
		//       plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//       if (plVar4 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         goto DAT_00738690;
		//       }
		//       goto code_r0x007374cc;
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
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014237d8);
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
		// code_r0x007374cc:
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
		//     param_1 = *unaff_x23;
		//     in_w9 = (uint)*(byte *)(param_1 + 0x127);
		//     unaff_x22 = *(undefined8 *)PTR_DAT_0144c6e8;
		//   } while( true );
		// }
	}

	// RVA: 0x738DD0
	public override void OnTouchStart(BallTouchAction ballAction) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnTouchStart @ 0x738DD0
		// // void Game2__OnTouchStart (Game2_o* __this, int32_t ballAction, const MethodInfo* method);
		//
		// long FUN_00738dd0(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long *plVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051e99c();
		//   *(undefined8 *)(unaff_x22 + 0x20) = unaff_x23;
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x20;
		//   plVar5 = (long *)FUN_007ca114(uVar1,lVar2,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     plVar6 = (long *)FUN_0052cb94(plVar5,lVar2);
		//     if (plVar6 != (long *)0x0) goto code_r0x007374cc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x007374cc:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar6 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar6,lVar2);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x738DD4
	public override void OnTouchContinue(BallTouchAction ballAction, Vector3 moveDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnTouchContinue @ 0x738DD4
		// // void Game2__OnTouchContinue (Game2_o* __this, int32_t ballAction, UnityEngine_Vector3_o moveDirection, const MethodInfo* method);
		//
		// long FUN_00738dd4(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long *plVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   *(undefined8 *)(unaff_x22 + 0x20) = unaff_x23;
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x20;
		//   plVar5 = (long *)FUN_007ca114(uVar1,lVar2,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     plVar6 = (long *)FUN_0052cb94(plVar5,lVar2);
		//     if (plVar6 != (long *)0x0) goto code_r0x007374cc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x007374cc:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar6 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar6,lVar2);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x738DD8
	public override void OnTouchEnd(BallTouchAction ballAction, ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$OnTouchEnd @ 0x738DD8
		// // void Game2__OnTouchEnd (Game2_o* __this, int32_t ballAction, ShootoutInfo_o info, const MethodInfo* method);
		//
		// long FUN_00738dd8(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long *plVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined8 in_stack_00000008;
		//
		//   if (unaff_x21 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x20;
		//   plVar5 = (long *)FUN_007ca114(uVar1,lVar2,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     plVar6 = (long *)FUN_0052cb94(plVar5,lVar2);
		//     if (plVar6 != (long *)0x0) goto code_r0x007374cc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x007374cc:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar6 != (long *)0x0) {
		//     lVar3 = FUN_0052cb94(plVar6,lVar2);
		//     if (lVar3 != 0) {
		//       return lVar3;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x738E10
	private void DoShooting(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$DoShooting @ 0x738E10
		// // void Game2__DoShooting (Game2_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// long FUN_00738e10(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_005331c4(param_1);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar2 = FUN_0052cb94(), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(long *)(lVar1 + 0x20) = unaff_x20;
		//   plVar4 = (long *)FUN_007ca114();
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 != (long *)0x0) goto code_r0x007374cc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x007374cc:
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar2 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar2 != 0) {
		//       return lVar2;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x739060
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game2$$.ctor @ 0x739060
		// // void Game2___ctor (Game2_o* __this, const MethodInfo* method);
		//
		// long FUN_00739060(long param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0(param_1);
		//   }
		//   lVar1 = FUN_007ca688();
		//   if (unaff_x23 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*unaff_x23 + 0x40)), lVar2 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)unaff_x23[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x23[4] = lVar1;
		//   plVar4 = (long *)FUN_007ca114();
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar5 != (long *)0x0) goto code_r0x007374cc;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x007374cc:
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar2 = FUN_0052cb94(plVar5,lVar1);
		//     if (lVar2 != 0) {
		//       return lVar2;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}
}
