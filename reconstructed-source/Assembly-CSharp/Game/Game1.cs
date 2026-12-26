// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3848 | Namespace: (global) | Type: Game1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Game1 : Game
{
	// Fields
	public Transform dribblingArea; // 0x168
	public Transform defensiveArea; // 0x170
	public GameObject dribblingTutorial; // 0x178
	private bool _extraTime; // 0x180
	private Area2D _dribblingArea; // 0x188
	private GameObject _dribblingTutorial; // 0x190
	private bool _areaCheck; // 0x198
	private int _lastShotPoint; // 0x19C
	private Vector2 _lastTarget; // 0x1A0
	private bool _dribblingActive; // 0x1A8
	private bool _dribblingStart; // 0x1A9
	private float _lastDribblingTime; // 0x1AC

	// Properties
	public Menu_Oyun menu { get; }

	// Methods

	// RVA: 0x72EBB4
	public Menu_Oyun get_menu() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$get_menu @ 0x72EBB4
		// // Menu_Oyun_o* Game1__get_menu (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072ebb4(void)
		//
		// {
		//   bool in_ZR;
		//   bool in_CY;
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
		//   if (!in_CY || in_ZR) {
		//     uVar1 = FUN_0051f84c();
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(undefined8 *)(unaff_x22 + 0x28) = unaff_x23;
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
		//     if (plVar6 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x0072d51c:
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

	// RVA: 0x72EC04
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$Awake @ 0x72EC04
		// // void Game1__Awake (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072ec04(undefined8 param_1)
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
		//     if (plVar5 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0072d51c:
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

	// RVA: 0x72EC58
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$Start @ 0x72EC58
		// // void Game1__Start (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072ec58(void)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar5;
		//   long unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   *(undefined8 *)(unaff_x22 + 0x20) = unaff_x20;
		//   plVar2 = (long *)FUN_007ca114();
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     plVar3 = (long *)FUN_0052cb94(plVar2,lVar5);
		//     if (plVar3 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar5);
		//     uVar4 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar3 = (long *)0x0;
		// code_r0x0072d51c:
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

	// RVA: 0x72EC64
	protected override void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$Initialize @ 0x72EC64
		// // void Game1__Initialize (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072ec64(void)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar5;
		//   long unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   *(undefined8 *)(unaff_x22 + 0x20) = unaff_x20;
		//   plVar2 = (long *)FUN_007ca114();
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     plVar3 = (long *)FUN_0052cb94(plVar2,lVar5);
		//     if (plVar3 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar5);
		//     uVar4 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar3 = (long *)0x0;
		// code_r0x0072d51c:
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

	// RVA: 0x72EFAC
	public override void StartGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$StartGame @ 0x72EFAC
		// // void Game1__StartGame (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072efac(long *param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long *plVar6;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != 0) && (lVar2 = FUN_0052cb94(), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(long *)(lVar1 + 0x20) = unaff_x21;
		//   if ((unaff_x22 != 0) && (lVar2 = FUN_0052cb94(), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(lVar1 + 0x18) < 2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(long *)(lVar1 + 0x28) = unaff_x22;
		//   if (param_1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (**(code **)(*param_1 + 0x738))(param_1,lVar1,*(undefined8 *)(*param_1 + 0x740));
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar1 = *unaff_x24;
		//   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar1);
		//   }
		//   lVar1 = FUN_007ca688();
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar1 != 0) && (lVar2 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if ((int)plVar4[3] == 0) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar4[4] = lVar1;
		//   plVar4 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     plVar6 = (long *)FUN_0052cb94(plVar4,lVar1);
		//     if (plVar6 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x0072d51c:
		//   lVar1 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   if (plVar6 != (long *)0x0) {
		//     lVar2 = FUN_0052cb94(plVar6,lVar1);
		//     if (lVar2 != 0) {
		//       return lVar2;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar1);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72F2B8
	protected override void OnPaused() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$OnPaused @ 0x72F2B8
		// // void Game1__OnPaused (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072f2b8(void)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   long lVar8;
		//   long lVar9;
		//   undefined8 unaff_x19;
		//   long *unaff_x21;
		//   undefined8 uVar10;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     lVar6 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,unaff_x19,0);
		//     lVar7 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(lVar7,lVar6,0);
		//     FUN_0051e99c(lVar7,0,*(undefined8 *)PTR_DAT_01422810);
		//     FUN_00557724();
		//     uVar10 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar2 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar2,0);
		//       goto code_r0x0072d51c;
		//     }
		//     uVar10 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar2 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar2,0);
		//       goto code_r0x0072d51c;
		//     }
		//     uVar10 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar2 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar2,0);
		//       goto code_r0x0072d51c;
		//     }
		//     uVar10 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar2 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//       FUN_0078a310(plVar2,0);
		//       goto code_r0x0072d51c;
		//     }
		//     uVar10 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar2 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar2,*(undefined8 *)PTR_DAT_0145bf30);
		//       goto code_r0x0072d51c;
		//     }
		//     uVar10 = *(undefined8 *)PTR_DAT_0143ae30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     lVar8 = *unaff_x24;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     uVar1 = FUN_007ca538();
		//     if ((uVar1 & 1) != 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar8 = FUN_007ca264();
		//       lVar9 = *unaff_x23;
		//       uVar10 = *(undefined8 *)PTR_DAT_0143eba0;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//       }
		//       plVar2 = (long *)FUN_008f1c98(uVar10,0);
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar10 = FUN_0051f84c();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar9 = *(long *)(lVar8 + 0x20);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar9 != 0) && (lVar4 = FUN_0052cb94(lVar9,*(undefined8 *)(*plVar3 + 0x40)), lVar4 == 0))
		//       {
		//         uVar10 = FUN_0051fe50();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar10 = FUN_0051f84c();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       plVar3[4] = lVar9;
		//       if (*(uint *)(lVar8 + 0x18) < 2) {
		//         uVar10 = FUN_0051f84c();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x28);
		//       if ((lVar8 != 0) && (lVar9 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)), lVar9 == 0))
		//       {
		//         uVar10 = FUN_0051fe50();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) < 2) {
		//         uVar10 = FUN_0051f84c();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       plVar3[5] = lVar8;
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//       plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar8 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if ((int)plVar2[3] == 0) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar2[4] = lVar7;
		//       plVar3 = (long *)FUN_007ca114(uVar10,plVar2,0);
		//       lVar7 = *(long *)(*(long *)(lVar6 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar3 == (long *)0x0) goto code_r0x0072e6e8;
		//       plVar2 = (long *)FUN_0052cb94(plVar3,lVar7);
		//       if (plVar2 != (long *)0x0) goto code_r0x0072d51c;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//       uVar10 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar10,0,0);
		//       goto DAT_0072e6e0;
		//     }
		//     uVar10 = *(undefined8 *)PTR_DAT_01454a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar10,0);
		//     lVar8 = *unaff_x24;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     uVar1 = FUN_007ca538();
		//     lVar8 = *unaff_x24;
		//     if ((uVar1 & 1) != 0) {
		//       if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar8);
		//       }
		//       lVar8 = FUN_007ca264();
		//       lVar9 = *unaff_x23;
		//       uVar10 = *(undefined8 *)PTR_DAT_01460398;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//       }
		//       plVar2 = (long *)FUN_008f1c98(uVar10,0);
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar8 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar8 + 0x18) == 0) {
		//         uVar10 = FUN_0051f84c();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       lVar8 = *(long *)(lVar8 + 0x20);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar8 != 0) && (lVar9 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)), lVar9 == 0))
		//       {
		//         uVar10 = FUN_0051fe50();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar10 = FUN_0051f84c();
		//         FUN_0051e99c(uVar10,0,0);
		//       }
		//       plVar3[4] = lVar8;
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar10 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//       plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar8 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if ((int)plVar2[3] == 0) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar2[4] = lVar7;
		//       plVar3 = (long *)FUN_007ca114(uVar10,plVar2,0);
		//       lVar7 = *(long *)(*(long *)(lVar6 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar7);
		//       }
		//       if (plVar3 == (long *)0x0) goto code_r0x0072e6e8;
		//       plVar2 = (long *)FUN_0052cb94(plVar3,lVar7);
		//       if (plVar2 != (long *)0x0) goto code_r0x0072d51c;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//       uVar10 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar10,0,0);
		//       goto DAT_0072e6e0;
		//     }
		//     if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     lVar8 = FUN_007ca298();
		//     lVar9 = *unaff_x23;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     uVar1 = FUN_008f1d38(lVar8,0,0);
		//     if ((uVar1 & 1) != 0) break;
		//     unaff_x19 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     FUN_004e25e0();
		//     uVar10 = (**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(unaff_x19,0);
		//     FUN_004e26cc(unaff_x19,uVar10);
		//     FUN_004e2a50(unaff_x19,0,uVar10);
		//   }
		//   uVar10 = *(undefined8 *)PTR_DAT_01430df8;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar2 = (long *)FUN_008f1c98(uVar10,0);
		//   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != (long *)0x0) && (lVar9 = FUN_0052cb94(), lVar9 == 0)) {
		//     uVar10 = FUN_0051fe50();
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if ((int)plVar3[3] == 0) {
		//     uVar10 = FUN_0051f84c();
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   plVar3[4] = (long)unaff_x21;
		//   if ((lVar8 != 0) && (lVar9 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar3 + 0x40)), lVar9 == 0)) {
		//     uVar10 = FUN_0051fe50();
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 2) {
		//     uVar10 = FUN_0051f84c();
		//     FUN_0051e99c(uVar10,0,0);
		//   }
		//   plVar3[5] = lVar8;
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar9 = *unaff_x24;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar9);
		//   }
		//   lVar7 = FUN_007ca688(lVar8,lVar7,0);
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar7 != 0) && (lVar8 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar8 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar2[4] = lVar7;
		//   plVar3 = (long *)FUN_007ca114(uVar10,plVar2,0);
		//   lVar7 = *(long *)(*(long *)(lVar6 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar7);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     plVar2 = (long *)FUN_0052cb94(plVar3,lVar7);
		//     if (plVar2 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar7);
		//     uVar10 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar10,0,0);
		// DAT_0072e6e0:
		//     func_0x005fd748(&stack0x00000008);
		//   }
		// code_r0x0072e6e8:
		//   plVar2 = (long *)0x0;
		// code_r0x0072d51c:
		//   lVar6 = *(long *)(*(long *)(lVar6 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     lVar7 = FUN_0052cb94(plVar2,lVar6);
		//     if (lVar7 != 0) {
		//       return lVar7;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar10 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar10,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72F410
	protected override void OnResume() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$OnResume @ 0x72F410
		// // void Game1__OnResume (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072f410(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined8 *puVar9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = func_0x00e3c54c(param_2,param_3,*param_1);
		//   if ((uVar1 & 1) == 0) {
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x00e3c17c();
		//     unaff_x24 = (long *)PTR_DAT_01440298;
		//     if (((*(byte *)(*(long *)PTR_DAT_01440298 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01440298 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = func_0x00cc8974();
		//     if (lVar2 == 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar2 = func_0x00cc8974();
		//       if (lVar2 == 0) {
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = FUN_0090a1d4();
		//         if ((uVar1 & 1) == 0) {
		//           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar1 = FUN_007ca148();
		//           if ((uVar1 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_01454388;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar3,0);
		//             uVar1 = FUN_00908a54();
		//             if ((uVar1 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar3,0);
		//               uVar1 = FUN_00908a54();
		//               if ((uVar1 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar3,0);
		//                 uVar1 = FUN_00908a54();
		//                 if ((uVar1 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar3,0);
		//                   uVar1 = FUN_00908a54();
		//                   if ((uVar1 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar3,0);
		//                     uVar1 = FUN_00908a54();
		//                     if ((uVar1 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar3,0);
		//                       uVar1 = FUN_00908a54();
		//                       if ((uVar1 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar3,0);
		//                         uVar1 = FUN_00908a54();
		//                         if ((uVar1 & 1) == 0) {
		//                           uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar3,0);
		//                           uVar1 = FUN_00908a54();
		//                           if ((uVar1 & 1) == 0) {
		//                             uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar3,0);
		//                             uVar1 = FUN_00908a54();
		//                             if ((uVar1 & 1) == 0) {
		//                               uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar3,0);
		//                               uVar1 = FUN_00908a54();
		//                               if ((uVar1 & 1) == 0) {
		//                                 uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar3,0);
		//                                 uVar1 = FUN_00908a54();
		//                                 if ((uVar1 & 1) == 0) {
		//                                   uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar3,0);
		//                                   uVar1 = FUN_00908a54();
		//                                   if ((uVar1 & 1) == 0) {
		//                                     uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar3,0);
		//                                     uVar1 = FUN_00908a54();
		//                                     if ((uVar1 & 1) == 0) {
		//                                       uVar3 = *(undefined8 *)PTR_DAT_01451ff0;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar3,0);
		//                                       uVar1 = FUN_00908a54();
		//                                       if ((uVar1 & 1) == 0) {
		//                                         uVar3 = *(undefined8 *)PTR_DAT_014578e8;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         FUN_008f1c98(uVar3,0);
		//                                         uVar1 = FUN_00908a54();
		//                                         if ((uVar1 & 1) == 0) {
		//                                           uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                             FUN_005013d0();
		//                                           }
		//                                           FUN_008f1c98(uVar3,0);
		//                                           uVar1 = FUN_00908a54();
		//                                           if ((uVar1 & 1) == 0) goto code_r0x00730800;
		//                                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                          PTR_DAT_0144d128);
		//                                           FUN_007c364c(plVar4,0);
		//                                         }
		//                                         else {
		//                                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                          PTR_DAT_0144a238);
		//                                           FUN_0078a5f8(plVar4,0);
		//                                         }
		//                                       }
		//                                       else {
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0143e180);
		//                                         FUN_0078a464(plVar4,0);
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20)
		//                                       ;
		//                                       FUN_007ca044(plVar4,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                                     FUN_0078a850(plVar4,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                                   FUN_007896d0(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                                 FUN_007cdb58(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                               FUN_007c3260(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                             FUN_007cd930(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                           FUN_007c2ecc(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//                         FUN_007cd708(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//                       FUN_007c2b10(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//                     FUN_007c9c98(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//                   FUN_00789480(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//                 FUN_0078918c(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//               FUN_007cad74(plVar4,0);
		//             }
		//             goto code_r0x0072f50c;
		//           }
		//           if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           plVar4 = (long *)FUN_007c6074();
		//           lVar2 = *unaff_x23;
		//           uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar2);
		//           }
		//           uVar3 = FUN_008f1c98(uVar3,0);
		//           uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//           if ((uVar1 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar3 = FUN_008f1c98(uVar3,0);
		//             uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//             if ((uVar1 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar3 = FUN_008f1c98(uVar3,0);
		//               uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//               if ((uVar1 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar3 = FUN_008f1c98(uVar3,0);
		//                 uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                 if ((uVar1 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar3 = FUN_008f1c98(uVar3,0);
		//                   uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                   if ((uVar1 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar3 = FUN_008f1c98(uVar3,0);
		//                     uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                     if ((uVar1 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar3 = FUN_008f1c98(uVar3,0);
		//                       uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                       if ((uVar1 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar3 = FUN_008f1c98(uVar3,0);
		//                         uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                         if ((uVar1 & 1) == 0) {
		//                           uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                           FUN_004e25e0();
		//                           unaff_x21 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,unaff_x21);
		//                           FUN_004e2a50(uVar3,0,unaff_x21);
		//                           FUN_004e25e0(plVar4,0);
		//                           uVar7 = (**(code **)(*plVar4 + 0x198))
		//                                             (plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,uVar7);
		//                           FUN_004e2a50(uVar3,1,uVar7);
		//                           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar3,0);
		//                           goto code_r0x007307bc;
		//                         }
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                       }
		//                       else {
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                       }
		//                     }
		//                     else {
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//                     }
		//                   }
		//                   else {
		//                     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//                     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar2);
		//                     }
		//                     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                     puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//                   }
		//                 }
		//                 else {
		//                   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//                   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar2);
		//                   }
		//                   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                   puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//                 }
		//               }
		//               else {
		//                 lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//                 if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar2);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//               }
		//             }
		//             else {
		//               lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//               if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar2);
		//               }
		//               plVar4 = (long *)FUN_0052c8f8(lVar2);
		//               puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//             }
		//           }
		//           else {
		//             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar2);
		//             }
		//             plVar4 = (long *)FUN_0052c8f8(lVar2);
		//             puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//           }
		//           (*(code *)*puVar9)();
		//           goto code_r0x0072f50c;
		//         }
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = (**(code **)(*unaff_x21 + 0x768))();
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//           FUN_00789060(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//           FUN_00789358(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//           FUN_007c9b20(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//           FUN_007c2998(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//           FUN_007cd5f4(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//           FUN_007cd81c(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//           FUN_007c30e8(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//           FUN_007cda44(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//           FUN_007895a8(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//           FUN_0078a720(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//           FUN_007c9ecc(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//           FUN_007c34bc(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//           FUN_007c24b0(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145bf40;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar5 = *unaff_x24;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         lVar2 = FUN_007ca688(lVar2);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = lVar2;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//           if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//           uVar3 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar3,0,0);
		//           goto DAT_007306d0;
		//         }
		//         goto code_r0x007306d8;
		//       }
		//     }
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a260);
		//     FUN_007ccdac();
		//     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar2);
		//     }
		//     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//     (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar4,uVar3);
		//   }
		//   else {
		//     unaff_x19 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01453210,0);
		// code_r0x007307bc:
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//     FUN_0093b0a4(unaff_x20,unaff_x19,0);
		//     while( true ) {
		//       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014486f8);
		//       FUN_00557724();
		// code_r0x00730800:
		//       uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       uVar1 = FUN_007ca538(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar2 = FUN_007ca264(unaff_x21,0);
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar2 + 0x18) == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar5 = *(long *)(lVar2 + 0x20);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar5 != 0) &&
		//            (lVar8 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar6 + 0x40)), lVar8 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar5;
		//         if (*(uint *)(lVar2 + 0x18) < 2) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = *(long *)(lVar2 + 0x28);
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if (*(uint *)(plVar6 + 3) < 2) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[5] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 == (long *)0x0) goto code_r0x007306d8;
		//         plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//         if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         goto DAT_007306d0;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       uVar1 = FUN_007ca538(unaff_x21,uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if ((uVar1 & 1) != 0) {
		//         if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar2);
		//         }
		//         lVar2 = FUN_007ca264(unaff_x21,0);
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar2 + 0x18) == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = *(long *)(lVar2 + 0x20);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 == (long *)0x0) goto code_r0x007306d8;
		//         plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//         if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         goto DAT_007306d0;
		//       }
		//       if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       lVar2 = FUN_007ca298(unaff_x21,0);
		//       lVar5 = *unaff_x23;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar1 = FUN_008f1d38(lVar2,0,0);
		//       if ((uVar1 & 1) != 0) break;
		//       uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0(unaff_x21,0);
		//       uVar7 = (**(code **)(*unaff_x21 + 0x198))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//       FUN_004e25e0(uVar3,0);
		//       FUN_004e26cc(uVar3,uVar7);
		//       FUN_004e2a50(uVar3,0,uVar7);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar3,0);
		//       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     }
		//     uVar3 = *(undefined8 *)PTR_DAT_01430df8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//     plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x21 != (long *)0x0) &&
		//        (lVar5 = FUN_0052cb94(unaff_x21,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if ((int)plVar6[3] == 0) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar6[4] = (long)unaff_x21;
		//     if ((lVar2 != 0) && (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(plVar6 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar6[5] = lVar2;
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar5 = *unaff_x24;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     lVar2 = FUN_007ca688(lVar2,unaff_x20,0);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar2 != 0) && (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar4[4] = lVar2;
		//     plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar2);
		//     }
		//     if (plVar6 != (long *)0x0) {
		//       plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//       if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		// DAT_007306d0:
		//       func_0x005fd748(&stack0x00000008);
		//     }
		// code_r0x007306d8:
		//     plVar4 = (long *)0x0;
		//   }
		// code_r0x0072f50c:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar5 = FUN_0052cb94(plVar4,lVar2);
		//     if (lVar5 != 0) {
		//       return lVar5;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72F414
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$Update @ 0x72F414
		// // void Game1__Update (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072f414(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined8 *puVar9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = func_0x00e3c54c();
		//   if ((uVar1 & 1) == 0) {
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x00e3c17c();
		//     unaff_x24 = (long *)PTR_DAT_01440298;
		//     if (((*(byte *)(*(long *)PTR_DAT_01440298 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01440298 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = func_0x00cc8974();
		//     if (lVar2 == 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar2 = func_0x00cc8974();
		//       if (lVar2 == 0) {
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = FUN_0090a1d4();
		//         if ((uVar1 & 1) == 0) {
		//           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar1 = FUN_007ca148();
		//           if ((uVar1 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_01454388;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar3,0);
		//             uVar1 = FUN_00908a54();
		//             if ((uVar1 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar3,0);
		//               uVar1 = FUN_00908a54();
		//               if ((uVar1 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar3,0);
		//                 uVar1 = FUN_00908a54();
		//                 if ((uVar1 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar3,0);
		//                   uVar1 = FUN_00908a54();
		//                   if ((uVar1 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar3,0);
		//                     uVar1 = FUN_00908a54();
		//                     if ((uVar1 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar3,0);
		//                       uVar1 = FUN_00908a54();
		//                       if ((uVar1 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar3,0);
		//                         uVar1 = FUN_00908a54();
		//                         if ((uVar1 & 1) == 0) {
		//                           uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar3,0);
		//                           uVar1 = FUN_00908a54();
		//                           if ((uVar1 & 1) == 0) {
		//                             uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar3,0);
		//                             uVar1 = FUN_00908a54();
		//                             if ((uVar1 & 1) == 0) {
		//                               uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar3,0);
		//                               uVar1 = FUN_00908a54();
		//                               if ((uVar1 & 1) == 0) {
		//                                 uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar3,0);
		//                                 uVar1 = FUN_00908a54();
		//                                 if ((uVar1 & 1) == 0) {
		//                                   uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar3,0);
		//                                   uVar1 = FUN_00908a54();
		//                                   if ((uVar1 & 1) == 0) {
		//                                     uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar3,0);
		//                                     uVar1 = FUN_00908a54();
		//                                     if ((uVar1 & 1) == 0) {
		//                                       uVar3 = *(undefined8 *)PTR_DAT_01451ff0;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar3,0);
		//                                       uVar1 = FUN_00908a54();
		//                                       if ((uVar1 & 1) == 0) {
		//                                         uVar3 = *(undefined8 *)PTR_DAT_014578e8;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         FUN_008f1c98(uVar3,0);
		//                                         uVar1 = FUN_00908a54();
		//                                         if ((uVar1 & 1) == 0) {
		//                                           uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                             FUN_005013d0();
		//                                           }
		//                                           FUN_008f1c98(uVar3,0);
		//                                           uVar1 = FUN_00908a54();
		//                                           if ((uVar1 & 1) == 0) goto code_r0x00730800;
		//                                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                          PTR_DAT_0144d128);
		//                                           FUN_007c364c(plVar4,0);
		//                                         }
		//                                         else {
		//                                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                          PTR_DAT_0144a238);
		//                                           FUN_0078a5f8(plVar4,0);
		//                                         }
		//                                       }
		//                                       else {
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0143e180);
		//                                         FUN_0078a464(plVar4,0);
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20)
		//                                       ;
		//                                       FUN_007ca044(plVar4,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                                     FUN_0078a850(plVar4,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                                   FUN_007896d0(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                                 FUN_007cdb58(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                               FUN_007c3260(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                             FUN_007cd930(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                           FUN_007c2ecc(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//                         FUN_007cd708(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//                       FUN_007c2b10(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//                     FUN_007c9c98(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//                   FUN_00789480(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//                 FUN_0078918c(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//               FUN_007cad74(plVar4,0);
		//             }
		//             goto code_r0x0072f50c;
		//           }
		//           if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           plVar4 = (long *)FUN_007c6074();
		//           lVar2 = *unaff_x23;
		//           uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar2);
		//           }
		//           uVar3 = FUN_008f1c98(uVar3,0);
		//           uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//           if ((uVar1 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar3 = FUN_008f1c98(uVar3,0);
		//             uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//             if ((uVar1 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar3 = FUN_008f1c98(uVar3,0);
		//               uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//               if ((uVar1 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar3 = FUN_008f1c98(uVar3,0);
		//                 uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                 if ((uVar1 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar3 = FUN_008f1c98(uVar3,0);
		//                   uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                   if ((uVar1 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar3 = FUN_008f1c98(uVar3,0);
		//                     uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                     if ((uVar1 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar3 = FUN_008f1c98(uVar3,0);
		//                       uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                       if ((uVar1 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar3 = FUN_008f1c98(uVar3,0);
		//                         uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                         if ((uVar1 & 1) == 0) {
		//                           uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                           FUN_004e25e0();
		//                           unaff_x21 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,unaff_x21);
		//                           FUN_004e2a50(uVar3,0,unaff_x21);
		//                           FUN_004e25e0(plVar4,0);
		//                           uVar7 = (**(code **)(*plVar4 + 0x198))
		//                                             (plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,uVar7);
		//                           FUN_004e2a50(uVar3,1,uVar7);
		//                           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar3,0);
		//                           goto code_r0x007307bc;
		//                         }
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                       }
		//                       else {
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                       }
		//                     }
		//                     else {
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//                     }
		//                   }
		//                   else {
		//                     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//                     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar2);
		//                     }
		//                     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                     puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//                   }
		//                 }
		//                 else {
		//                   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//                   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar2);
		//                   }
		//                   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                   puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//                 }
		//               }
		//               else {
		//                 lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//                 if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar2);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//               }
		//             }
		//             else {
		//               lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//               if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar2);
		//               }
		//               plVar4 = (long *)FUN_0052c8f8(lVar2);
		//               puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//             }
		//           }
		//           else {
		//             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar2);
		//             }
		//             plVar4 = (long *)FUN_0052c8f8(lVar2);
		//             puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//           }
		//           (*(code *)*puVar9)();
		//           goto code_r0x0072f50c;
		//         }
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = (**(code **)(*unaff_x21 + 0x768))();
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//           FUN_00789060(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//           FUN_00789358(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//           FUN_007c9b20(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//           FUN_007c2998(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//           FUN_007cd5f4(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//           FUN_007cd81c(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//           FUN_007c30e8(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//           FUN_007cda44(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//           FUN_007895a8(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//           FUN_0078a720(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//           FUN_007c9ecc(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//           FUN_007c34bc(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//           FUN_007c24b0(plVar4,0);
		//           goto code_r0x0072f50c;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145bf40;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar5 = *unaff_x24;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         lVar2 = FUN_007ca688(lVar2);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = lVar2;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//           if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//           uVar3 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar3,0,0);
		//           goto DAT_007306d0;
		//         }
		//         goto code_r0x007306d8;
		//       }
		//     }
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a260);
		//     FUN_007ccdac();
		//     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar2);
		//     }
		//     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//     (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar4,uVar3);
		//   }
		//   else {
		//     unaff_x19 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01453210,0);
		// code_r0x007307bc:
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//     FUN_0093b0a4(unaff_x20,unaff_x19,0);
		//     while( true ) {
		//       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014486f8);
		//       FUN_00557724();
		// code_r0x00730800:
		//       uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x0072f50c;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       uVar1 = FUN_007ca538(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar2 = FUN_007ca264(unaff_x21,0);
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar2 + 0x18) == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar5 = *(long *)(lVar2 + 0x20);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar5 != 0) &&
		//            (lVar8 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar6 + 0x40)), lVar8 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar5;
		//         if (*(uint *)(lVar2 + 0x18) < 2) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = *(long *)(lVar2 + 0x28);
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if (*(uint *)(plVar6 + 3) < 2) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[5] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 == (long *)0x0) goto code_r0x007306d8;
		//         plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//         if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         goto DAT_007306d0;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       uVar1 = FUN_007ca538(unaff_x21,uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if ((uVar1 & 1) != 0) {
		//         if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar2);
		//         }
		//         lVar2 = FUN_007ca264(unaff_x21,0);
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar2 + 0x18) == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = *(long *)(lVar2 + 0x20);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 == (long *)0x0) goto code_r0x007306d8;
		//         plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//         if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         goto DAT_007306d0;
		//       }
		//       if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       lVar2 = FUN_007ca298(unaff_x21,0);
		//       lVar5 = *unaff_x23;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar1 = FUN_008f1d38(lVar2,0,0);
		//       if ((uVar1 & 1) != 0) break;
		//       uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0(unaff_x21,0);
		//       uVar7 = (**(code **)(*unaff_x21 + 0x198))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//       FUN_004e25e0(uVar3,0);
		//       FUN_004e26cc(uVar3,uVar7);
		//       FUN_004e2a50(uVar3,0,uVar7);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar3,0);
		//       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     }
		//     uVar3 = *(undefined8 *)PTR_DAT_01430df8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//     plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x21 != (long *)0x0) &&
		//        (lVar5 = FUN_0052cb94(unaff_x21,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if ((int)plVar6[3] == 0) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar6[4] = (long)unaff_x21;
		//     if ((lVar2 != 0) && (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(plVar6 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar6[5] = lVar2;
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar5 = *unaff_x24;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     lVar2 = FUN_007ca688(lVar2,unaff_x20,0);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar2 != 0) && (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar4[4] = lVar2;
		//     plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar2);
		//     }
		//     if (plVar6 != (long *)0x0) {
		//       plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//       if (plVar4 != (long *)0x0) goto code_r0x0072f50c;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		// DAT_007306d0:
		//       func_0x005fd748(&stack0x00000008);
		//     }
		// code_r0x007306d8:
		//     plVar4 = (long *)0x0;
		//   }
		// code_r0x0072f50c:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar5 = FUN_0052cb94(plVar4,lVar2);
		//     if (lVar5 != 0) {
		//       return lVar5;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x73141C
	private void DoResetStates() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$DoResetStates @ 0x73141C
		// // void Game1__DoResetStates (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0073141c(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   undefined8 *puVar10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   func_0x00e3c17c();
		//   puVar1 = PTR_DAT_01440298;
		//   if (((*(byte *)(*(long *)PTR_DAT_01440298 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01440298 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar2 = func_0x00cc8974();
		//   if (lVar2 == 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = func_0x00cc8974();
		//     if (lVar2 == 0) {
		//       if (unaff_x21 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = FUN_0090a1d4();
		//       if ((uVar6 & 1) == 0) {
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_007ca148();
		//         if ((uVar6 & 1) == 0) {
		//           uVar3 = *(undefined8 *)PTR_DAT_01454388;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar3,0);
		//           uVar6 = FUN_00908a54();
		//           if ((uVar6 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar3,0);
		//             uVar6 = FUN_00908a54();
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar3,0);
		//               uVar6 = FUN_00908a54();
		//               if ((uVar6 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar3,0);
		//                 uVar6 = FUN_00908a54();
		//                 if ((uVar6 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar3,0);
		//                   uVar6 = FUN_00908a54();
		//                   if ((uVar6 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar3,0);
		//                     uVar6 = FUN_00908a54();
		//                     if ((uVar6 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar3,0);
		//                       uVar6 = FUN_00908a54();
		//                       if ((uVar6 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar3,0);
		//                         uVar6 = FUN_00908a54();
		//                         if ((uVar6 & 1) == 0) {
		//                           uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54();
		//                           if ((uVar6 & 1) == 0) {
		//                             uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar3,0);
		//                             uVar6 = FUN_00908a54();
		//                             if ((uVar6 & 1) == 0) {
		//                               uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar3,0);
		//                               uVar6 = FUN_00908a54();
		//                               if ((uVar6 & 1) == 0) {
		//                                 uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar3,0);
		//                                 uVar6 = FUN_00908a54();
		//                                 if ((uVar6 & 1) == 0) {
		//                                   uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar3,0);
		//                                   uVar6 = FUN_00908a54();
		//                                   if ((uVar6 & 1) == 0) {
		//                                     uVar3 = *(undefined8 *)PTR_DAT_01451ff0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar3,0);
		//                                     uVar6 = FUN_00908a54();
		//                                     if ((uVar6 & 1) == 0) {
		//                                       uVar3 = *(undefined8 *)PTR_DAT_014578e8;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar3,0);
		//                                       uVar6 = FUN_00908a54();
		//                                       if ((uVar6 & 1) == 0) {
		//                                         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         FUN_008f1c98(uVar3,0);
		//                                         uVar6 = FUN_00908a54();
		//                                         if ((uVar6 & 1) == 0) goto code_r0x007327f0;
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0144d128);
		//                                         FUN_007c364c(plVar4,0);
		//                                       }
		//                                       else {
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0144a238);
		//                                         FUN_0078a5f8(plVar4,0);
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180)
		//                                       ;
		//                                       FUN_0078a464(plVar4,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                                     FUN_007ca044(plVar4,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                                   FUN_0078a850(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                                 FUN_007896d0(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                               FUN_007cdb58(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                             FUN_007c3260(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                           FUN_007cd930(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                         FUN_007c2ecc(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//                       FUN_007cd708(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//                     FUN_007c2b10(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//                   FUN_007c9c98(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//                 FUN_00789480(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//               FUN_0078918c(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//             FUN_007cad74(plVar4,0);
		//           }
		//           goto code_r0x007314fc;
		//         }
		//         if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_007c6074();
		//         lVar2 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar2);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//         if ((uVar6 & 1) == 0) {
		//           uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar3 = FUN_008f1c98(uVar3,0);
		//           uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//           if ((uVar6 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar3 = FUN_008f1c98(uVar3,0);
		//             uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar3 = FUN_008f1c98(uVar3,0);
		//               uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//               if ((uVar6 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar3 = FUN_008f1c98(uVar3,0);
		//                 uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                 if ((uVar6 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar3 = FUN_008f1c98(uVar3,0);
		//                   uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                   if ((uVar6 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar3 = FUN_008f1c98(uVar3,0);
		//                     uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                     if ((uVar6 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar3 = FUN_008f1c98(uVar3,0);
		//                       uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                       if ((uVar6 & 1) == 0) {
		//                         uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                         FUN_004e25e0();
		//                         unaff_x21 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                         FUN_004e25e0(uVar3,0);
		//                         FUN_004e26cc(uVar3,unaff_x21);
		//                         FUN_004e2a50(uVar3,0,unaff_x21);
		//                         FUN_004e25e0(plVar4,0);
		//                         uVar8 = (**(code **)(*plVar4 + 0x198))
		//                                           (plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//                         FUN_004e25e0(uVar3,0);
		//                         FUN_004e26cc(uVar3,uVar8);
		//                         FUN_004e2a50(uVar3,1,uVar8);
		//                         unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar3,0);
		//                         unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                         FUN_0093b0a4(unaff_x20,unaff_x19,0);
		//                         while( true ) {
		//                           FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_0142fc48);
		//                           FUN_00557724();
		// code_r0x007327f0:
		//                           uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                             FUN_007cdd90(plVar4,0);
		//                             goto code_r0x007314fc;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                             FUN_007c276c(plVar4,0);
		//                             goto code_r0x007314fc;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0143f468;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                             FUN_007cae90(plVar4,0);
		//                             goto code_r0x007314fc;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                             FUN_0078a310(plVar4,0);
		//                             goto code_r0x007314fc;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_01457c58;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                             func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                             goto code_r0x007314fc;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0143ae30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           lVar2 = *(long *)puVar1;
		//                           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar2 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar2);
		//                           }
		//                           uVar6 = FUN_007ca538(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             lVar2 = FUN_007ca264(unaff_x21,0);
		//                             lVar5 = *unaff_x23;
		//                             uVar3 = *(undefined8 *)PTR_DAT_0143eba0;
		//                             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar5 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar5);
		//                             }
		//                             plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//                             plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                             if (lVar2 == 0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if (*(int *)(lVar2 + 0x18) == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             lVar5 = *(long *)(lVar2 + 0x20);
		//                             if (plVar7 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar5 != 0) &&
		//                                (lVar9 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar7 + 0x40)),
		//                                lVar9 == 0)) {
		//                               uVar3 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             if ((int)plVar7[3] == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             plVar7[4] = lVar5;
		//                             if (*(uint *)(lVar2 + 0x18) < 2) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             lVar2 = *(long *)(lVar2 + 0x28);
		//                             if ((lVar2 != 0) &&
		//                                (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)),
		//                                lVar5 == 0)) {
		//                               uVar3 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             if (*(uint *)(plVar7 + 3) < 2) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             plVar7[5] = lVar2;
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar3 = (**(code **)(*plVar4 + 0x738))
		//                                               (plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x20 != 0) &&
		//                                (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar2 == 0)) {
		//                               uVar8 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar8 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             plVar4[4] = unaff_x20;
		//                             plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//                             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar2);
		//                             }
		//                             if (plVar7 == (long *)0x0) goto code_r0x007326c8;
		//                             plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//                             if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//                             uVar3 = FUN_0051f818(in_stack_00000008);
		//                             FUN_0051e99c(uVar3,0,0);
		//                             goto DAT_007326c0;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_01454a30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           lVar2 = *(long *)puVar1;
		//                           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar2 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar2);
		//                           }
		//                           uVar6 = FUN_007ca538(unaff_x21,uVar3,0);
		//                           lVar2 = *(long *)puVar1;
		//                           if ((uVar6 & 1) != 0) {
		//                             if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar2 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar2);
		//                             }
		//                             lVar2 = FUN_007ca264(unaff_x21,0);
		//                             lVar5 = *unaff_x23;
		//                             uVar3 = *(undefined8 *)PTR_DAT_01460398;
		//                             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar5 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar5);
		//                             }
		//                             plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//                             plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                             if (lVar2 == 0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if (*(int *)(lVar2 + 0x18) == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             lVar2 = *(long *)(lVar2 + 0x20);
		//                             if (plVar7 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar2 != 0) &&
		//                                (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)),
		//                                lVar5 == 0)) {
		//                               uVar3 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             if ((int)plVar7[3] == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             plVar7[4] = lVar2;
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar3 = (**(code **)(*plVar4 + 0x738))
		//                                               (plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x20 != 0) &&
		//                                (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar2 == 0)) {
		//                               uVar8 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar8 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             plVar4[4] = unaff_x20;
		//                             plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//                             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar2);
		//                             }
		//                             if (plVar7 == (long *)0x0) goto code_r0x007326c8;
		//                             plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//                             if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//                             uVar3 = FUN_0051f818(in_stack_00000008);
		//                             FUN_0051e99c(uVar3,0,0);
		//                             goto DAT_007326c0;
		//                           }
		//                           if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) &&
		//                              (*(int *)(lVar2 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar2);
		//                           }
		//                           lVar2 = FUN_007ca298(unaff_x21,0);
		//                           lVar5 = *unaff_x23;
		//                           if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar5 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar5);
		//                           }
		//                           uVar6 = FUN_008f1d38(lVar2,0,0);
		//                           if ((uVar6 & 1) != 0) break;
		//                           uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           FUN_004e25e0(unaff_x21,0);
		//                           uVar8 = (**(code **)(*unaff_x21 + 0x198))
		//                                             (unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,uVar8);
		//                           FUN_004e2a50(uVar3,0,uVar8);
		//                           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar3,0);
		//                           unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                           func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                         }
		//                         uVar3 = *(undefined8 *)PTR_DAT_01430df8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//                         plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                         if (plVar7 == (long *)0x0) {
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x21 != (long *)0x0) &&
		//                            (lVar5 = FUN_0052cb94(unaff_x21,*(undefined8 *)(*plVar7 + 0x40)),
		//                            lVar5 == 0)) {
		//                           uVar3 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         if ((int)plVar7[3] == 0) {
		//                           uVar3 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         plVar7[4] = (long)unaff_x21;
		//                         if ((lVar2 != 0) &&
		//                            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)), lVar5 == 0)
		//                            ) {
		//                           uVar3 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         if (*(uint *)(plVar7 + 3) < 2) {
		//                           uVar3 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         plVar7[5] = lVar2;
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar3 = (**(code **)(*plVar4 + 0x738))
		//                                           (plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         lVar5 = *(long *)puVar1;
		//                         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar5 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar5);
		//                         }
		//                         lVar2 = FUN_007ca688(lVar2,unaff_x20,0);
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar2 != 0) &&
		//                            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)
		//                            ) {
		//                           uVar8 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         plVar4[4] = lVar2;
		//                         plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         if (plVar7 != (long *)0x0) {
		//                           plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//                           if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//                           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//                           uVar3 = FUN_0051f818(in_stack_00000008);
		//                           FUN_0051e99c(uVar3,0,0);
		// DAT_007326c0:
		//                           func_0x005fd748(&stack0x00000008);
		//                         }
		//                         goto code_r0x007326c8;
		//                       }
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                     }
		//                     else {
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                     }
		//                   }
		//                   else {
		//                     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar2);
		//                     }
		//                     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                     puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//                   }
		//                 }
		//                 else {
		//                   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//                   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar2);
		//                   }
		//                   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                   puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//                 }
		//               }
		//               else {
		//                 lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//                 if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar2);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                 puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//               }
		//             }
		//             else {
		//               lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//               if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar2);
		//               }
		//               plVar4 = (long *)FUN_0052c8f8(lVar2);
		//               puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//             }
		//           }
		//           else {
		//             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar2);
		//             }
		//             plVar4 = (long *)FUN_0052c8f8(lVar2);
		//             puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//           }
		//         }
		//         else {
		//           lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//           if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar2);
		//           }
		//           plVar4 = (long *)FUN_0052c8f8(lVar2);
		//           puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//         }
		//         (*(code *)*puVar10)();
		//       }
		//       else {
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = (**(code **)(*unaff_x21 + 0x768))();
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//           FUN_00789060(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//           FUN_00789358(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//           FUN_007c9b20(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//           FUN_007c2998(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//           FUN_007cd5f4(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//           FUN_007cd81c(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//           FUN_007c30e8(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//           FUN_007cda44(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//           FUN_007895a8(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//           FUN_0078a720(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//           FUN_007c9ecc(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//           FUN_007c34bc(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//           FUN_007c24b0(plVar4,0);
		//           goto code_r0x007314fc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145bf40;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (plVar7 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar7[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar7[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar5 = *(long *)puVar1;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         lVar2 = FUN_007ca688(lVar2);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar2;
		//         plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar7 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//           if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//           uVar3 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar3,0,0);
		//           goto DAT_007326c0;
		//         }
		// code_r0x007326c8:
		//         plVar4 = (long *)0x0;
		//       }
		//       goto code_r0x007314fc;
		//     }
		//   }
		//   uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a260);
		//   FUN_007ccdac();
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar4,uVar3);
		// code_r0x007314fc:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar5 = FUN_0052cb94(plVar4,lVar2);
		//     if (lVar5 != 0) {
		//       return lVar5;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7314D0
	protected override void ResetStates() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$ResetStates @ 0x7314D0
		// // void Game1__ResetStates (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_007314d0(ulong param_1)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long lVar4;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004eafa0();
		//   }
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

	// RVA: 0x731CEC
	public void ChangeShooter() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$ChangeShooter @ 0x731CEC
		// // void Game1__ChangeShooter (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00731cec(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8();
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78))();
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

	// RVA: 0x731EB4
	private void PrepareShotPosition() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$PrepareShotPosition @ 0x731EB4
		// // void Game1__PrepareShotPosition (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00731eb4(long param_1)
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
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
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
		//       uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       while( true ) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) != 0) {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                           FUN_007cdd90(plVar4,0);
		//                           goto code_r0x007314fc;
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) != 0) {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                           FUN_007c276c(plVar4,0);
		//                           goto code_r0x007314fc;
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) != 0) {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                           FUN_007cae90(plVar4,0);
		//                           goto code_r0x007314fc;
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) != 0) {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                           FUN_0078a310(plVar4,0);
		//                           goto code_r0x007314fc;
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) != 0) {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                           func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                           goto code_r0x007314fc;
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         lVar8 = *unaff_x24;
		//                         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         uVar3 = FUN_007ca538();
		//                         if ((uVar3 & 1) != 0) {
		//                           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           lVar8 = FUN_007ca264();
		//                           lVar1 = *unaff_x23;
		//                           uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar1);
		//                           }
		//                           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                           if (lVar8 == 0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar1 = *(long *)(lVar8 + 0x20);
		//                           if (plVar5 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if ((lVar1 != 0) &&
		//                              (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)),
		//                              lVar6 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if ((int)plVar5[3] == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar5[4] = lVar1;
		//                           if (*(uint *)(lVar8 + 0x18) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar8 = *(long *)(lVar8 + 0x28);
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if (*(uint *)(plVar5 + 3) < 2) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar5[5] = lVar8;
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                             (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c();
		//                           }
		//                           if ((unaff_x20 != 0) &&
		//                              (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                              lVar8 == 0)) {
		//                             uVar7 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           if ((int)plVar4[3] == 0) {
		//                             uVar7 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           plVar4[4] = unaff_x20;
		//                           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                             FUN_004eafa0(lVar8);
		//                           }
		//                           if (plVar5 == (long *)0x0) goto code_r0x007326c8;
		//                           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                           if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//                           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                           uVar2 = FUN_0051f818(in_stack_00000008);
		//                           FUN_0051e99c(uVar2,0,0);
		//                           goto DAT_007326c0;
		//                         }
		//                         uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         lVar8 = *unaff_x24;
		//                         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         uVar3 = FUN_007ca538();
		//                         lVar8 = *unaff_x24;
		//                         if ((uVar3 & 1) != 0) {
		//                           if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                              (*(int *)(lVar8 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar8);
		//                           }
		//                           lVar8 = FUN_007ca264();
		//                           lVar1 = *unaff_x23;
		//                           uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar1);
		//                           }
		//                           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                           if (lVar8 == 0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if (*(int *)(lVar8 + 0x18) == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           lVar8 = *(long *)(lVar8 + 0x20);
		//                           if (plVar5 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if ((int)plVar5[3] == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar5[4] = lVar8;
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                             (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                           plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c();
		//                           }
		//                           if ((unaff_x20 != 0) &&
		//                              (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                              lVar8 == 0)) {
		//                             uVar7 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           if ((int)plVar4[3] == 0) {
		//                             uVar7 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           plVar4[4] = unaff_x20;
		//                           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                             FUN_004eafa0(lVar8);
		//                           }
		//                           if (plVar5 == (long *)0x0) goto code_r0x007326c8;
		//                           plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                           if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//                           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                           uVar2 = FUN_0051f818(in_stack_00000008);
		//                           FUN_0051e99c(uVar2,0,0);
		//                           goto DAT_007326c0;
		//                         }
		//                         if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                            (*(int *)(lVar8 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar8);
		//                         }
		//                         lVar8 = FUN_007ca298();
		//                         lVar1 = *unaff_x23;
		//                         if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar1 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar1);
		//                         }
		//                         uVar3 = FUN_008f1d38(lVar8,0,0);
		//                         if ((uVar3 & 1) != 0) break;
		//                         uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         FUN_004e25e0();
		//                         uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                         FUN_004e25e0(uVar2,0);
		//                         FUN_004e26cc(uVar2,uVar7);
		//                         FUN_004e2a50(uVar2,0,uVar7);
		//                         unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                         unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                         func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                         FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_0142fc48);
		//                         FUN_00557724();
		//                       }
		//                       uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                       plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                       if (plVar5 == (long *)0x0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                         uVar2 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if ((int)plVar5[3] == 0) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar5[4] = (long)unaff_x21;
		//                       if ((lVar8 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar2 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       if (*(uint *)(plVar5 + 3) < 2) {
		//                         uVar2 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar2,0,0);
		//                       }
		//                       plVar5[5] = lVar8;
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                         (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       lVar1 = *unaff_x24;
		//                       if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar1 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar1);
		//                       }
		//                       lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar8 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       plVar4[4] = lVar8;
		//                       plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                       lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar8);
		//                       }
		//                       if (plVar5 != (long *)0x0) {
		//                         plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                         if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                         uVar2 = FUN_0051f818(in_stack_00000008);
		//                         FUN_0051e99c(uVar2,0,0);
		// DAT_007326c0:
		//                         func_0x005fd748(&stack0x00000008);
		//                       }
		// code_r0x007326c8:
		//                       plVar4 = (long *)0x0;
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                       FUN_007c364c(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                     FUN_0078a5f8(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                   FUN_0078a464(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                 FUN_007ca044(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//               FUN_0078a850(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//             FUN_007896d0(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//           FUN_007cdb58(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//         FUN_007c3260(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//       FUN_007cd930(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//     FUN_007c2ecc(plVar4,0);
		//   }
		// code_r0x007314fc:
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

	// RVA: 0x732400
	private void PrepareGkPosition() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$PrepareGkPosition @ 0x732400
		// // void Game1__PrepareGkPosition (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00732400(undefined8 param_1,undefined8 param_2)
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
		//   uVar3 = FUN_00908a54(param_1,param_2,0);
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
		//               goto code_r0x007314fc;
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
		//               goto code_r0x007314fc;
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
		//               goto code_r0x007314fc;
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
		//               goto code_r0x007314fc;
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
		//               goto code_r0x007314fc;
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
		//               if (plVar5 == (long *)0x0) goto code_r0x007326c8;
		//               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//               if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//               uVar2 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar2,0,0);
		//               goto DAT_007326c0;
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
		//               if (plVar5 == (long *)0x0) goto code_r0x007326c8;
		//               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//               if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//               uVar2 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar2,0,0);
		//               goto DAT_007326c0;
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
		//             FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_0142fc48);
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
		//             if (plVar4 != (long *)0x0) goto code_r0x007314fc;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//             uVar2 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar2,0,0);
		// DAT_007326c0:
		//             func_0x005fd748(&stack0x00000008);
		//           }
		// code_r0x007326c8:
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
		// code_r0x007314fc:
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

	// RVA: 0x7329F4
	private void PrepareDefencePosition() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$PrepareDefencePosition @ 0x7329F4
		// // void Game1__PrepareDefencePosition (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_007329f4(undefined **param_1,long param_2)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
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
		//     uVar8 = *(undefined8 *)param_1[0x1c6];
		//     if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     lVar6 = *unaff_x24;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     uVar1 = FUN_007ca538();
		//     if ((uVar1 & 1) != 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar6 = FUN_007ca264();
		//       lVar7 = *unaff_x23;
		//       uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       plVar2 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar6 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar7 = *(long *)(lVar6 + 0x20);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar7 != 0) && (lVar4 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)), lVar4 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar3[4] = lVar7;
		//       if (*(uint *)(lVar6 + 0x18) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar6 = *(long *)(lVar6 + 0x28);
		//       if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar3[5] = lVar6;
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//       plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar6 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar2 + 0x40)), lVar6 == 0)) {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if ((int)plVar2[3] == 0) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar2[4] = unaff_x20;
		//       plVar2 = (long *)FUN_007ca114(uVar8,plVar2,0);
		//       lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar6);
		//       }
		//       if (plVar2 != (long *)0x0) {
		//         plVar3 = (long *)FUN_0052cb94(plVar2,lVar6);
		//         if (plVar3 != (long *)0x0) goto code_r0x007314fc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		// DAT_007326c0:
		//         func_0x005fd748(&stack0x00000008);
		//       }
		// code_r0x007326c8:
		//       plVar3 = (long *)0x0;
		//       goto code_r0x007314fc;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     lVar6 = *unaff_x24;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     uVar1 = FUN_007ca538();
		//     lVar6 = *unaff_x24;
		//     if ((uVar1 & 1) != 0) {
		//       if (((*(ushort *)(lVar6 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       lVar6 = FUN_007ca264();
		//       lVar7 = *unaff_x23;
		//       uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       plVar2 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar6 + 0x18) == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       lVar6 = *(long *)(lVar6 + 0x20);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar3[4] = lVar6;
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//       plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x20 != 0) &&
		//          (lVar6 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar2 + 0x40)), lVar6 == 0)) {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if ((int)plVar2[3] == 0) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar2[4] = unaff_x20;
		//       plVar2 = (long *)FUN_007ca114(uVar8,plVar2,0);
		//       lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar6);
		//       }
		//       if (plVar2 == (long *)0x0) goto code_r0x007326c8;
		//       plVar3 = (long *)FUN_0052cb94(plVar2,lVar6);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		//         goto DAT_007326c0;
		//       }
		//       goto code_r0x007314fc;
		//     }
		//     if (((*(ushort *)(lVar6 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     lVar6 = FUN_007ca298();
		//     lVar7 = *unaff_x23;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     uVar1 = FUN_008f1d38(lVar6,0,0);
		//     if ((uVar1 & 1) != 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       plVar2 = (long *)FUN_008f1c98(uVar8,0);
		//       plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       if ((unaff_x21 != (long *)0x0) && (lVar7 = FUN_0052cb94(), lVar7 == 0)) {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if ((int)plVar3[3] == 0) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar3[4] = (long)unaff_x21;
		//       if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0))
		//       {
		//         uVar8 = FUN_0051fe50();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       if (*(uint *)(plVar3 + 3) < 2) {
		//         uVar8 = FUN_0051f84c();
		//         FUN_0051e99c(uVar8,0,0);
		//       }
		//       plVar3[5] = lVar6;
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar8 = (**(code **)(*plVar2 + 0x738))(plVar2,plVar3,*(undefined8 *)(*plVar2 + 0x740));
		//       plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       lVar7 = *unaff_x24;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       lVar6 = FUN_007ca688(lVar6,unaff_x20,0);
		//       if (plVar2 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       if ((lVar6 != 0) && (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar7 == 0))
		//       {
		//         uVar5 = FUN_0051fe50();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       if ((int)plVar2[3] == 0) {
		//         uVar5 = FUN_0051f84c();
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       plVar2[4] = lVar6;
		//       plVar2 = (long *)FUN_007ca114(uVar8,plVar2,0);
		//       lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar6);
		//       }
		//       if (plVar2 == (long *)0x0) goto code_r0x007326c8;
		//       plVar3 = (long *)FUN_0052cb94(plVar2,lVar6);
		//       if (plVar3 == (long *)0x0) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		//         goto DAT_007326c0;
		//       }
		//       goto code_r0x007314fc;
		//     }
		//     uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     FUN_004e25e0();
		//     uVar5 = (**(code **)(*unaff_x21 + 0x198))();
		//     FUN_004e25e0(uVar8,0);
		//     FUN_004e26cc(uVar8,uVar5);
		//     FUN_004e2a50(uVar8,0,uVar5);
		//     unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//     func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_0142fc48);
		//     FUN_00557724();
		//     uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//       FUN_007cdd90(plVar3,0);
		//       goto code_r0x007314fc;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//       FUN_007c276c(plVar3,0);
		//       goto code_r0x007314fc;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//       FUN_007cae90(plVar3,0);
		//       goto code_r0x007314fc;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//       FUN_0078a310(plVar3,0);
		//       goto code_r0x007314fc;
		//     }
		//     uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar1 = FUN_00908a54();
		//     if ((uVar1 & 1) != 0) {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//       func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		// code_r0x007314fc:
		//       lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//       if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//         FUN_004eafa0(lVar6);
		//       }
		//       if (plVar3 != (long *)0x0) {
		//         lVar7 = FUN_0052cb94(plVar3,lVar6);
		//         if (lVar7 != 0) {
		//           return lVar7;
		//         }
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//         uVar8 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar8,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//       }
		//       return 0;
		//     }
		//     param_1 = &PTR_DAT_0143a000;
		//     param_2 = *unaff_x23;
		//   } while( true );
		// }
	}

	// RVA: 0x733418
	private void PrepareCameraPosition() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$PrepareCameraPosition @ 0x733418
		// // void Game1__PrepareCameraPosition (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00733418(undefined8 *param_1,undefined8 param_2,undefined8 param_3)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   undefined8 *puVar10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   func_0x00e3c17c(param_2,param_3,*param_1);
		//   puVar1 = PTR_DAT_01440298;
		//   if (((*(byte *)(*(long *)PTR_DAT_01440298 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01440298 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar2 = func_0x00cc8974();
		//   if (lVar2 == 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = func_0x00cc8974();
		//     if (lVar2 == 0) {
		//       if (unaff_x21 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = FUN_0090a1d4();
		//       if ((uVar6 & 1) == 0) {
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_007ca148();
		//         if ((uVar6 & 1) == 0) {
		//           uVar3 = *(undefined8 *)PTR_DAT_01454388;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar3,0);
		//           uVar6 = FUN_00908a54();
		//           if ((uVar6 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar3,0);
		//             uVar6 = FUN_00908a54();
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar3,0);
		//               uVar6 = FUN_00908a54();
		//               if ((uVar6 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar3,0);
		//                 uVar6 = FUN_00908a54();
		//                 if ((uVar6 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar3,0);
		//                   uVar6 = FUN_00908a54();
		//                   if ((uVar6 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar3,0);
		//                     uVar6 = FUN_00908a54();
		//                     if ((uVar6 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar3,0);
		//                       uVar6 = FUN_00908a54();
		//                       if ((uVar6 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar3,0);
		//                         uVar6 = FUN_00908a54();
		//                         if ((uVar6 & 1) == 0) {
		//                           uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54();
		//                           if ((uVar6 & 1) == 0) {
		//                             uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar3,0);
		//                             uVar6 = FUN_00908a54();
		//                             if ((uVar6 & 1) == 0) {
		//                               uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar3,0);
		//                               uVar6 = FUN_00908a54();
		//                               if ((uVar6 & 1) == 0) {
		//                                 uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar3,0);
		//                                 uVar6 = FUN_00908a54();
		//                                 if ((uVar6 & 1) == 0) {
		//                                   uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar3,0);
		//                                   uVar6 = FUN_00908a54();
		//                                   if ((uVar6 & 1) == 0) {
		//                                     uVar3 = *(undefined8 *)PTR_DAT_01451ff0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar3,0);
		//                                     uVar6 = FUN_00908a54();
		//                                     if ((uVar6 & 1) == 0) {
		//                                       uVar3 = *(undefined8 *)PTR_DAT_014578e8;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar3,0);
		//                                       uVar6 = FUN_00908a54();
		//                                       if ((uVar6 & 1) == 0) {
		//                                         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         FUN_008f1c98(uVar3,0);
		//                                         uVar6 = FUN_00908a54();
		//                                         if ((uVar6 & 1) == 0) goto code_r0x007347e0;
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0144d128);
		//                                         FUN_007c364c(plVar4,0);
		//                                       }
		//                                       else {
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0144a238);
		//                                         FUN_0078a5f8(plVar4,0);
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180)
		//                                       ;
		//                                       FUN_0078a464(plVar4,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                                     FUN_007ca044(plVar4,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                                   FUN_0078a850(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                                 FUN_007896d0(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                               FUN_007cdb58(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                             FUN_007c3260(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                           FUN_007cd930(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                         FUN_007c2ecc(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//                       FUN_007cd708(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//                     FUN_007c2b10(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//                   FUN_007c9c98(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//                 FUN_00789480(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//               FUN_0078918c(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//             FUN_007cad74(plVar4,0);
		//           }
		//           goto code_r0x007334ec;
		//         }
		//         if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_007c6074();
		//         lVar2 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar2);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//         if ((uVar6 & 1) == 0) {
		//           uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar3 = FUN_008f1c98(uVar3,0);
		//           uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//           if ((uVar6 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar3 = FUN_008f1c98(uVar3,0);
		//             uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//             if ((uVar6 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar3 = FUN_008f1c98(uVar3,0);
		//               uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//               if ((uVar6 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar3 = FUN_008f1c98(uVar3,0);
		//                 uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                 if ((uVar6 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar3 = FUN_008f1c98(uVar3,0);
		//                   uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                   if ((uVar6 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar3 = FUN_008f1c98(uVar3,0);
		//                     uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                     if ((uVar6 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar3 = FUN_008f1c98(uVar3,0);
		//                       uVar6 = FUN_00908a54(plVar4,uVar3,0);
		//                       if ((uVar6 & 1) == 0) {
		//                         uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                         FUN_004e25e0();
		//                         unaff_x21 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                         FUN_004e25e0(uVar3,0);
		//                         FUN_004e26cc(uVar3,unaff_x21);
		//                         FUN_004e2a50(uVar3,0,unaff_x21);
		//                         FUN_004e25e0(plVar4,0);
		//                         uVar8 = (**(code **)(*plVar4 + 0x198))
		//                                           (plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//                         FUN_004e25e0(uVar3,0);
		//                         FUN_004e26cc(uVar3,uVar8);
		//                         FUN_004e2a50(uVar3,1,uVar8);
		//                         unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar3,0);
		//                         unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//                         FUN_0093b0a4(unaff_x20,unaff_x19,0);
		//                         while( true ) {
		//                           FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01442068);
		//                           FUN_00557724();
		// code_r0x007347e0:
		//                           uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                             FUN_007cdd90(plVar4,0);
		//                             goto code_r0x007334ec;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                             FUN_007c276c(plVar4,0);
		//                             goto code_r0x007334ec;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0143f468;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                             FUN_007cae90(plVar4,0);
		//                             goto code_r0x007334ec;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                             FUN_0078a310(plVar4,0);
		//                             goto code_r0x007334ec;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_01457c58;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           uVar6 = FUN_00908a54(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                             func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                             goto code_r0x007334ec;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_0143ae30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           lVar2 = *(long *)puVar1;
		//                           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar2 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar2);
		//                           }
		//                           uVar6 = FUN_007ca538(unaff_x21,uVar3,0);
		//                           if ((uVar6 & 1) != 0) {
		//                             if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             lVar2 = FUN_007ca264(unaff_x21,0);
		//                             lVar5 = *unaff_x23;
		//                             uVar3 = *(undefined8 *)PTR_DAT_0143eba0;
		//                             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar5 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar5);
		//                             }
		//                             plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//                             plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                             if (lVar2 == 0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if (*(int *)(lVar2 + 0x18) == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             lVar5 = *(long *)(lVar2 + 0x20);
		//                             if (plVar7 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar5 != 0) &&
		//                                (lVar9 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar7 + 0x40)),
		//                                lVar9 == 0)) {
		//                               uVar3 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             if ((int)plVar7[3] == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             plVar7[4] = lVar5;
		//                             if (*(uint *)(lVar2 + 0x18) < 2) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             lVar2 = *(long *)(lVar2 + 0x28);
		//                             if ((lVar2 != 0) &&
		//                                (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)),
		//                                lVar5 == 0)) {
		//                               uVar3 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             if (*(uint *)(plVar7 + 3) < 2) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             plVar7[5] = lVar2;
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar3 = (**(code **)(*plVar4 + 0x738))
		//                                               (plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x20 != 0) &&
		//                                (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar2 == 0)) {
		//                               uVar8 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar8 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             plVar4[4] = unaff_x20;
		//                             plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//                             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar2);
		//                             }
		//                             if (plVar7 == (long *)0x0) goto code_r0x007346b8;
		//                             plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//                             if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//                             uVar3 = FUN_0051f818(in_stack_00000008);
		//                             FUN_0051e99c(uVar3,0,0);
		//                             goto DAT_007346b0;
		//                           }
		//                           uVar3 = *(undefined8 *)PTR_DAT_01454a30;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           uVar3 = FUN_008f1c98(uVar3,0);
		//                           lVar2 = *(long *)puVar1;
		//                           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar2 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar2);
		//                           }
		//                           uVar6 = FUN_007ca538(unaff_x21,uVar3,0);
		//                           lVar2 = *(long *)puVar1;
		//                           if ((uVar6 & 1) != 0) {
		//                             if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar2 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar2);
		//                             }
		//                             lVar2 = FUN_007ca264(unaff_x21,0);
		//                             lVar5 = *unaff_x23;
		//                             uVar3 = *(undefined8 *)PTR_DAT_01460398;
		//                             if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar5 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar5);
		//                             }
		//                             plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//                             plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                             if (lVar2 == 0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if (*(int *)(lVar2 + 0x18) == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             lVar2 = *(long *)(lVar2 + 0x20);
		//                             if (plVar7 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             if ((lVar2 != 0) &&
		//                                (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)),
		//                                lVar5 == 0)) {
		//                               uVar3 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             if ((int)plVar7[3] == 0) {
		//                               uVar3 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar3,0,0);
		//                             }
		//                             plVar7[4] = lVar2;
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c(0);
		//                             }
		//                             uVar3 = (**(code **)(*plVar4 + 0x738))
		//                                               (plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//                             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             if (plVar4 == (long *)0x0) {
		//                               FUN_0051ea2c();
		//                             }
		//                             if ((unaff_x20 != 0) &&
		//                                (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                lVar2 == 0)) {
		//                               uVar8 = FUN_0051fe50();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             if ((int)plVar4[3] == 0) {
		//                               uVar8 = FUN_0051f84c();
		//                               FUN_0051e99c(uVar8,0,0);
		//                             }
		//                             plVar4[4] = unaff_x20;
		//                             plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//                             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                               FUN_004eafa0(lVar2);
		//                             }
		//                             if (plVar7 == (long *)0x0) goto code_r0x007346b8;
		//                             plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//                             if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//                             uVar3 = FUN_0051f818(in_stack_00000008);
		//                             FUN_0051e99c(uVar3,0,0);
		//                             goto DAT_007346b0;
		//                           }
		//                           if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) &&
		//                              (*(int *)(lVar2 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar2);
		//                           }
		//                           lVar2 = FUN_007ca298(unaff_x21,0);
		//                           lVar5 = *unaff_x23;
		//                           if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar5 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar5);
		//                           }
		//                           uVar6 = FUN_008f1d38(lVar2,0,0);
		//                           if ((uVar6 & 1) != 0) break;
		//                           uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                           FUN_004e25e0(unaff_x21,0);
		//                           uVar8 = (**(code **)(*unaff_x21 + 0x198))
		//                                             (unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,uVar8);
		//                           FUN_004e2a50(uVar3,0,uVar8);
		//                           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar3,0);
		//                           unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                           func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                         }
		//                         uVar3 = *(undefined8 *)PTR_DAT_01430df8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//                         plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                         if (plVar7 == (long *)0x0) {
		//                           FUN_0051ea2c();
		//                         }
		//                         if ((unaff_x21 != (long *)0x0) &&
		//                            (lVar5 = FUN_0052cb94(unaff_x21,*(undefined8 *)(*plVar7 + 0x40)),
		//                            lVar5 == 0)) {
		//                           uVar3 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         if ((int)plVar7[3] == 0) {
		//                           uVar3 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         plVar7[4] = (long)unaff_x21;
		//                         if ((lVar2 != 0) &&
		//                            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)), lVar5 == 0)
		//                            ) {
		//                           uVar3 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         if (*(uint *)(plVar7 + 3) < 2) {
		//                           uVar3 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar3,0,0);
		//                         }
		//                         plVar7[5] = lVar2;
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         uVar3 = (**(code **)(*plVar4 + 0x738))
		//                                           (plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//                         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                         lVar5 = *(long *)puVar1;
		//                         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(lVar5 + 0xd8) == 0)) {
		//                           FUN_005013d0(lVar5);
		//                         }
		//                         lVar2 = FUN_007ca688(lVar2,unaff_x20,0);
		//                         if (plVar4 == (long *)0x0) {
		//                           FUN_0051ea2c(0);
		//                         }
		//                         if ((lVar2 != 0) &&
		//                            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)
		//                            ) {
		//                           uVar8 = FUN_0051fe50();
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         if ((int)plVar4[3] == 0) {
		//                           uVar8 = FUN_0051f84c();
		//                           FUN_0051e99c(uVar8,0,0);
		//                         }
		//                         plVar4[4] = lVar2;
		//                         plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         if (plVar7 != (long *)0x0) {
		//                           plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//                           if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//                           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//                           uVar3 = FUN_0051f818(in_stack_00000008);
		//                           FUN_0051e99c(uVar3,0,0);
		// DAT_007346b0:
		//                           func_0x005fd748(&stack0x00000008);
		//                         }
		//                         goto code_r0x007346b8;
		//                       }
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                     }
		//                     else {
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                     }
		//                   }
		//                   else {
		//                     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar2);
		//                     }
		//                     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                     puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//                   }
		//                 }
		//                 else {
		//                   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//                   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar2);
		//                   }
		//                   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                   puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//                 }
		//               }
		//               else {
		//                 lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//                 if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar2);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                 puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//               }
		//             }
		//             else {
		//               lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//               if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar2);
		//               }
		//               plVar4 = (long *)FUN_0052c8f8(lVar2);
		//               puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//             }
		//           }
		//           else {
		//             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar2);
		//             }
		//             plVar4 = (long *)FUN_0052c8f8(lVar2);
		//             puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//           }
		//         }
		//         else {
		//           lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//           if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//             FUN_004eafa0(lVar2);
		//           }
		//           plVar4 = (long *)FUN_0052c8f8(lVar2);
		//           puVar10 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//         }
		//         (*(code *)*puVar10)();
		//       }
		//       else {
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = (**(code **)(*unaff_x21 + 0x768))();
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//           FUN_00789060(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//           FUN_00789358(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//           FUN_007c9b20(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//           FUN_007c2998(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//           FUN_007cd5f4(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//           FUN_007cd81c(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//           FUN_007c30e8(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//           FUN_007cda44(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//           FUN_007895a8(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//           FUN_0078a720(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//           FUN_007c9ecc(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//           FUN_007c34bc(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar6 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar6 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//           FUN_007c24b0(plVar4,0);
		//           goto code_r0x007334ec;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145bf40;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar7 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (plVar7 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar7 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar7[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar7[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar7,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar5 = *(long *)puVar1;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         lVar2 = FUN_007ca688(lVar2);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar2;
		//         plVar7 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar7 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar7,lVar2);
		//           if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar7 + 0x40),lVar2);
		//           uVar3 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar3,0,0);
		//           goto DAT_007346b0;
		//         }
		// code_r0x007346b8:
		//         plVar4 = (long *)0x0;
		//       }
		//       goto code_r0x007334ec;
		//     }
		//   }
		//   uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a260);
		//   FUN_007ccdac();
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar4,uVar3);
		// code_r0x007334ec:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar5 = FUN_0052cb94(plVar4,lVar2);
		//     if (lVar5 != 0) {
		//       return lVar5;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7344A4
	private void DoShowControls() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$DoShowControls @ 0x7344A4
		// // void Game1__DoShowControls (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_007344a4(void)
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
		//     uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         while( true ) {
		//           uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) != 0) {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//             FUN_007cdd90(plVar4,0);
		//             goto code_r0x007334ec;
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) != 0) {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//             FUN_007c276c(plVar4,0);
		//             goto code_r0x007334ec;
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) != 0) {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//             FUN_007cae90(plVar4,0);
		//             goto code_r0x007334ec;
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) != 0) {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//             FUN_0078a310(plVar4,0);
		//             goto code_r0x007334ec;
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) != 0) {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//             func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//             goto code_r0x007334ec;
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           lVar8 = *unaff_x24;
		//           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           uVar3 = FUN_007ca538();
		//           if ((uVar3 & 1) != 0) {
		//             if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             lVar8 = FUN_007ca264();
		//             lVar1 = *unaff_x23;
		//             uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//             plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//             if (lVar8 == 0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar8 + 0x18) == 0) {
		//               uVar2 = FUN_0051f84c();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             lVar1 = *(long *)(lVar8 + 0x20);
		//             if (plVar5 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar1 != 0) &&
		//                (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		//               uVar2 = FUN_0051fe50();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             if ((int)plVar5[3] == 0) {
		//               uVar2 = FUN_0051f84c();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             plVar5[4] = lVar1;
		//             if (*(uint *)(lVar8 + 0x18) < 2) {
		//               uVar2 = FUN_0051f84c();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             lVar8 = *(long *)(lVar8 + 0x28);
		//             if ((lVar8 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//               uVar2 = FUN_0051fe50();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             if (*(uint *)(plVar5 + 3) < 2) {
		//               uVar2 = FUN_0051f84c();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             plVar5[5] = lVar8;
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             if ((unaff_x20 != 0) &&
		//                (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//               uVar7 = FUN_0051fe50();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             plVar4[4] = unaff_x20;
		//             plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar8);
		//             }
		//             if (plVar5 == (long *)0x0) goto code_r0x007346b8;
		//             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//             if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//             uVar2 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar2,0,0);
		//             goto DAT_007346b0;
		//           }
		//           uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           lVar8 = *unaff_x24;
		//           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           uVar3 = FUN_007ca538();
		//           lVar8 = *unaff_x24;
		//           if ((uVar3 & 1) != 0) {
		//             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar8);
		//             }
		//             lVar8 = FUN_007ca264();
		//             lVar1 = *unaff_x23;
		//             uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar1);
		//             }
		//             plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//             plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//             if (lVar8 == 0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if (*(int *)(lVar8 + 0x18) == 0) {
		//               uVar2 = FUN_0051f84c();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             lVar8 = *(long *)(lVar8 + 0x20);
		//             if (plVar5 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar8 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)), lVar1 == 0)) {
		//               uVar2 = FUN_0051fe50();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             if ((int)plVar5[3] == 0) {
		//               uVar2 = FUN_0051f84c();
		//               FUN_0051e99c(uVar2,0,0);
		//             }
		//             plVar5[4] = lVar8;
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             uVar2 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c();
		//             }
		//             if ((unaff_x20 != 0) &&
		//                (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar8 == 0)) {
		//               uVar7 = FUN_0051fe50();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             plVar4[4] = unaff_x20;
		//             plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//             lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar8);
		//             }
		//             if (plVar5 == (long *)0x0) goto code_r0x007346b8;
		//             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//             if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//             uVar2 = FUN_0051f818(in_stack_00000008);
		//             FUN_0051e99c(uVar2,0,0);
		//             goto DAT_007346b0;
		//           }
		//           if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           lVar8 = FUN_007ca298();
		//           lVar1 = *unaff_x23;
		//           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar1 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar1);
		//           }
		//           uVar3 = FUN_008f1d38(lVar8,0,0);
		//           if ((uVar3 & 1) != 0) break;
		//           uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//           FUN_004e25e0();
		//           uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//           FUN_004e25e0(uVar2,0);
		//           FUN_004e26cc(uVar2,uVar7);
		//           FUN_004e2a50(uVar2,0,uVar7);
		//           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//           unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//           func_0x009de5b8(unaff_x20,unaff_x19,0);
		//           FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01442068);
		//           FUN_00557724();
		//         }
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
		//           if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//           uVar2 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar2,0,0);
		// DAT_007346b0:
		//           func_0x005fd748(&stack0x00000008);
		//         }
		// code_r0x007346b8:
		//         plVar4 = (long *)0x0;
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//         FUN_007c364c(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//       FUN_0078a5f8(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//     FUN_0078a464(plVar4,0);
		//   }
		// code_r0x007334ec:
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

	// RVA: 0x731BC8
	private bool CheckExtraTime() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$CheckExtraTime @ 0x731BC8
		// // bool Game1__CheckExtraTime (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00731bc8(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x21;
		//   undefined8 uVar7;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar7 = *(undefined8 *)PTR_DAT_0144ba00;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar7,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar7 = *(undefined8 *)PTR_DAT_014287e0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar7,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar7 = *(undefined8 *)PTR_DAT_01429d88;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar7,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar7,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_0143ab30;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar7,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_01461748;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar7,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar7 = *(undefined8 *)PTR_DAT_014416b0;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar7,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar7 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar7,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar7 = *(undefined8 *)PTR_DAT_0145ab70;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar7,0);
		//                   uVar2 = FUN_00908a54();
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar7 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar7,0);
		//                     uVar2 = FUN_00908a54();
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar7 = *(undefined8 *)PTR_DAT_0145bf40;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       plVar4 = (long *)FUN_008f1c98(uVar7,0);
		//                       lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                       if (lVar6 == 0) {
		//                         FUN_0051ea2c();
		//                       }
		//                       if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                         uVar7 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       if (*(int *)(lVar6 + 0x18) == 0) {
		//                         uVar7 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar7,0,0);
		//                       }
		//                       *(long *)(lVar6 + 0x20) = unaff_x21;
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       uVar7 = (**(code **)(*plVar4 + 0x738))
		//                                         (plVar4,lVar6,*(undefined8 *)(*plVar4 + 0x740));
		//                       plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                       lVar6 = *unaff_x24;
		//                       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(lVar6 + 0xd8) == 0)) {
		//                         FUN_005013d0(lVar6);
		//                       }
		//                       lVar6 = FUN_007ca688();
		//                       if (plVar4 == (long *)0x0) {
		//                         FUN_0051ea2c(0);
		//                       }
		//                       if ((lVar6 != 0) &&
		//                          (lVar1 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0))
		//                       {
		//                         uVar5 = FUN_0051fe50();
		//                         FUN_0051e99c(uVar5,0,0);
		//                       }
		//                       if ((int)plVar4[3] == 0) {
		//                         uVar5 = FUN_0051f84c();
		//                         FUN_0051e99c(uVar5,0,0);
		//                       }
		//                       plVar4[4] = lVar6;
		//                       plVar4 = (long *)FUN_007ca114(uVar7,plVar4,0);
		//                       lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                       if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar6);
		//                       }
		//                       if (plVar4 != (long *)0x0) {
		//                         plVar3 = (long *)FUN_0052cb94(plVar4,lVar6);
		//                         if (plVar3 != (long *)0x0) goto code_r0x007314fc;
		//                         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar6);
		//                         uVar7 = FUN_0051f818(in_stack_00000008);
		//                         FUN_0051e99c(uVar7,0,0);
		//                         func_0x005fd748(&stack0x00000008);
		//                       }
		//                       plVar3 = (long *)0x0;
		//                     }
		//                     else {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//                       FUN_007c24b0(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//                     FUN_007cdc74(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//                   FUN_007c34bc(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//                 FUN_007c9ecc(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//               FUN_0078a720(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//             FUN_007895a8(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//           FUN_007cda44(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//         FUN_007c30e8(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//       FUN_007cd81c(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//     FUN_007c2d54(plVar3,0);
		//   }
		// code_r0x007314fc:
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

	// RVA: 0x731070
	private void DoGameEnd() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$DoGameEnd @ 0x731070
		// // void Game1__DoGameEnd (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00731070(void)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long lVar6;
		//   code *in_x9;
		//   long unaff_x19;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar1 = (*in_x9)();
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
		//     if (plVar5 != (long *)0x0) goto code_r0x0072f50c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar1 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar1,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0072f50c:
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

	// RVA: 0x730630
	private void StartRivalShot() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$StartRivalShot @ 0x730630
		// // void Game1__StartRivalShot (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00730630(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   lVar2 = FUN_0052cb94();
		//   if (lVar2 == 0) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(undefined8 *)(unaff_x23 + 0x20) = unaff_x20;
		//   plVar4 = (long *)FUN_007ca114();
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     plVar5 = (long *)FUN_0052cb94(plVar4,lVar2);
		//     if (plVar5 != (long *)0x0) goto code_r0x0072f50c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0072f50c:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar5 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar5,lVar2);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72F9CC
	private void AreaLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$AreaLoop @ 0x72F9CC
		// // void Game1__AreaLoop (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072f9cc(void)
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
		//   uVar8 = *(undefined8 *)PTR_DAT_01443e50;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar8,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar8 = *(undefined8 *)PTR_DAT_01443a30;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar8,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar8 = *(undefined8 *)PTR_DAT_01451390;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar8 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar8,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar8 = *(undefined8 *)PTR_DAT_0144ba00;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar8,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar8 = *(undefined8 *)PTR_DAT_014287e0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar8,0);
		//             uVar2 = FUN_00908a54();
		//             if ((uVar2 & 1) == 0) {
		//               uVar8 = *(undefined8 *)PTR_DAT_01429d88;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar8,0);
		//               uVar2 = FUN_00908a54();
		//               if ((uVar2 & 1) == 0) {
		//                 uVar8 = *(undefined8 *)PTR_DAT_01437fb8;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar8,0);
		//                 uVar2 = FUN_00908a54();
		//                 if ((uVar2 & 1) == 0) {
		//                   uVar8 = *(undefined8 *)PTR_DAT_0143ab30;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar8,0);
		//                   uVar2 = FUN_00908a54();
		//                   if ((uVar2 & 1) == 0) {
		//                     uVar8 = *(undefined8 *)PTR_DAT_01461748;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar8,0);
		//                     uVar2 = FUN_00908a54();
		//                     if ((uVar2 & 1) == 0) {
		//                       uVar8 = *(undefined8 *)PTR_DAT_014416b0;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar8,0);
		//                       uVar2 = FUN_00908a54();
		//                       if ((uVar2 & 1) == 0) {
		//                         uVar8 = *(undefined8 *)PTR_DAT_01451ff0;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar8,0);
		//                         uVar2 = FUN_00908a54();
		//                         if ((uVar2 & 1) == 0) {
		//                           uVar8 = *(undefined8 *)PTR_DAT_014578e8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar8,0);
		//                           uVar2 = FUN_00908a54();
		//                           if ((uVar2 & 1) == 0) {
		//                             uVar8 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar8,0);
		//                             uVar2 = FUN_00908a54();
		//                             if ((uVar2 & 1) == 0) {
		//                               while( true ) {
		//                                 uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 uVar2 = FUN_00908a54();
		//                                 if ((uVar2 & 1) != 0) {
		//                                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                                   FUN_007cdd90(plVar3,0);
		//                                   goto code_r0x0072f50c;
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 uVar2 = FUN_00908a54();
		//                                 if ((uVar2 & 1) != 0) {
		//                                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                                   FUN_007c276c(plVar3,0);
		//                                   goto code_r0x0072f50c;
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 uVar2 = FUN_00908a54();
		//                                 if ((uVar2 & 1) != 0) {
		//                                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                                   FUN_007cae90(plVar3,0);
		//                                   goto code_r0x0072f50c;
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 uVar2 = FUN_00908a54();
		//                                 if ((uVar2 & 1) != 0) {
		//                                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                                   FUN_0078a310(plVar3,0);
		//                                   goto code_r0x0072f50c;
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 uVar2 = FUN_00908a54();
		//                                 if ((uVar2 & 1) != 0) {
		//                                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                                   func_0x00d2cc40(plVar3,*(undefined8 *)PTR_DAT_0145bf30);
		//                                   goto code_r0x0072f50c;
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 lVar7 = *unaff_x24;
		//                                 if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar7);
		//                                 }
		//                                 uVar2 = FUN_007ca538();
		//                                 if ((uVar2 & 1) != 0) {
		//                                   if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   lVar7 = FUN_007ca264();
		//                                   lVar1 = *unaff_x23;
		//                                   uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//                                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                     FUN_005013d0(lVar1);
		//                                   }
		//                                   plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//                                   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                                   if (lVar7 == 0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   if (*(int *)(lVar7 + 0x18) == 0) {
		//                                     uVar8 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   lVar1 = *(long *)(lVar7 + 0x20);
		//                                   if (plVar4 == (long *)0x0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   if ((lVar1 != 0) &&
		//                                      (lVar5 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar4 + 0x40)),
		//                                      lVar5 == 0)) {
		//                                     uVar8 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   if ((int)plVar4[3] == 0) {
		//                                     uVar8 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   plVar4[4] = lVar1;
		//                                   if (*(uint *)(lVar7 + 0x18) < 2) {
		//                                     uVar8 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   lVar7 = *(long *)(lVar7 + 0x28);
		//                                   if ((lVar7 != 0) &&
		//                                      (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)),
		//                                      lVar1 == 0)) {
		//                                     uVar8 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   if (*(uint *)(plVar4 + 3) < 2) {
		//                                     uVar8 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   plVar4[5] = lVar7;
		//                                   if (plVar3 == (long *)0x0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   uVar8 = (**(code **)(*plVar3 + 0x738))
		//                                                     (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740))
		//                                   ;
		//                                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                   if (plVar3 == (long *)0x0) {
		//                                     FUN_0051ea2c();
		//                                   }
		//                                   if ((unaff_x20 != 0) &&
		//                                      (lVar7 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)
		//                                                           ), lVar7 == 0)) {
		//                                     uVar6 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar6,0,0);
		//                                   }
		//                                   if ((int)plVar3[3] == 0) {
		//                                     uVar6 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar6,0,0);
		//                                   }
		//                                   plVar3[4] = unaff_x20;
		//                                   plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//                                   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                                     FUN_004eafa0(lVar7);
		//                                   }
		//                                   if (plVar4 == (long *)0x0) goto code_r0x007306d8;
		//                                   plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                                   if (plVar3 != (long *)0x0) goto code_r0x0072f50c;
		//                                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),
		//                                                lVar7);
		//                                   uVar8 = FUN_0051f818(in_stack_00000008);
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                   goto DAT_007306d0;
		//                                 }
		//                                 uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar8,0);
		//                                 lVar7 = *unaff_x24;
		//                                 if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar7);
		//                                 }
		//                                 uVar2 = FUN_007ca538();
		//                                 lVar7 = *unaff_x24;
		//                                 if ((uVar2 & 1) != 0) {
		//                                   if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) &&
		//                                      (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                     FUN_005013d0(lVar7);
		//                                   }
		//                                   lVar7 = FUN_007ca264();
		//                                   lVar1 = *unaff_x23;
		//                                   uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//                                   if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                     FUN_005013d0(lVar1);
		//                                   }
		//                                   plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//                                   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                                   if (lVar7 == 0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   if (*(int *)(lVar7 + 0x18) == 0) {
		//                                     uVar8 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   lVar7 = *(long *)(lVar7 + 0x20);
		//                                   if (plVar4 == (long *)0x0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   if ((lVar7 != 0) &&
		//                                      (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)),
		//                                      lVar1 == 0)) {
		//                                     uVar8 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   if ((int)plVar4[3] == 0) {
		//                                     uVar8 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar8,0,0);
		//                                   }
		//                                   plVar4[4] = lVar7;
		//                                   if (plVar3 == (long *)0x0) {
		//                                     FUN_0051ea2c(0);
		//                                   }
		//                                   uVar8 = (**(code **)(*plVar3 + 0x738))
		//                                                     (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740))
		//                                   ;
		//                                   plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                   if (plVar3 == (long *)0x0) {
		//                                     FUN_0051ea2c();
		//                                   }
		//                                   if ((unaff_x20 != 0) &&
		//                                      (lVar7 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)
		//                                                           ), lVar7 == 0)) {
		//                                     uVar6 = FUN_0051fe50();
		//                                     FUN_0051e99c(uVar6,0,0);
		//                                   }
		//                                   if ((int)plVar3[3] == 0) {
		//                                     uVar6 = FUN_0051f84c();
		//                                     FUN_0051e99c(uVar6,0,0);
		//                                   }
		//                                   plVar3[4] = unaff_x20;
		//                                   plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//                                   lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                                   if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                                     FUN_004eafa0(lVar7);
		//                                   }
		//                                   if (plVar4 == (long *)0x0) goto code_r0x007306d8;
		//                                   plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                                   if (plVar3 != (long *)0x0) goto code_r0x0072f50c;
		//                                   FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),
		//                                                lVar7);
		//                                   uVar8 = FUN_0051f818(in_stack_00000008);
		//                                   FUN_0051e99c(uVar8,0,0);
		//                                   goto DAT_007306d0;
		//                                 }
		//                                 if (((*(ushort *)(lVar7 + 0x126) >> 9 & 1) != 0) &&
		//                                    (*(int *)(lVar7 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar7);
		//                                 }
		//                                 lVar7 = FUN_007ca298();
		//                                 lVar1 = *unaff_x23;
		//                                 if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                   FUN_005013d0(lVar1);
		//                                 }
		//                                 uVar2 = FUN_008f1d38(lVar7,0,0);
		//                                 if ((uVar2 & 1) != 0) break;
		//                                 uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                                 FUN_004e25e0();
		//                                 uVar6 = (**(code **)(*unaff_x21 + 0x198))();
		//                                 FUN_004e25e0(uVar8,0);
		//                                 FUN_004e26cc(uVar8,uVar6);
		//                                 FUN_004e2a50(uVar8,0,uVar6);
		//                                 unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//                                 unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                                 func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                                 FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_014486f8);
		//                                 FUN_00557724();
		//                               }
		//                               uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//                               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c();
		//                               }
		//                               if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)
		//                                  ) {
		//                                 uVar8 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               if ((int)plVar4[3] == 0) {
		//                                 uVar8 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               plVar4[4] = (long)unaff_x21;
		//                               if ((lVar7 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar8 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               if (*(uint *)(plVar4 + 3) < 2) {
		//                                 uVar8 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar8,0,0);
		//                               }
		//                               plVar4[5] = lVar7;
		//                               if (plVar3 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               uVar8 = (**(code **)(*plVar3 + 0x738))
		//                                                 (plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//                               plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               lVar1 = *unaff_x24;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               lVar7 = FUN_007ca688(lVar7,unaff_x20,0);
		//                               if (plVar3 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if ((lVar7 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar3 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar6 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar6,0,0);
		//                               }
		//                               if ((int)plVar3[3] == 0) {
		//                                 uVar6 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar6,0,0);
		//                               }
		//                               plVar3[4] = lVar7;
		//                               plVar4 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//                               lVar7 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                               if ((*(byte *)(lVar7 + 0x126) & 1) == 0) {
		//                                 FUN_004eafa0(lVar7);
		//                               }
		//                               if (plVar4 != (long *)0x0) {
		//                                 plVar3 = (long *)FUN_0052cb94(plVar4,lVar7);
		//                                 if (plVar3 != (long *)0x0) goto code_r0x0072f50c;
		//                                 FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar7)
		//                                 ;
		//                                 uVar8 = FUN_0051f818(in_stack_00000008);
		//                                 FUN_0051e99c(uVar8,0,0);
		// DAT_007306d0:
		//                                 func_0x005fd748(&stack0x00000008);
		//                               }
		// code_r0x007306d8:
		//                               plVar3 = (long *)0x0;
		//                             }
		//                             else {
		//                               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                               FUN_007c364c(plVar3,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                             FUN_0078a5f8(plVar3,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                           FUN_0078a464(plVar3,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                         FUN_007ca044(plVar3,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                       FUN_0078a850(plVar3,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                     FUN_007896d0(plVar3,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                   FUN_007cdb58(plVar3,0);
		//                 }
		//               }
		//               else {
		//                 plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                 FUN_007c3260(plVar3,0);
		//               }
		//             }
		//             else {
		//               plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//               FUN_007cd930(plVar3,0);
		//             }
		//           }
		//           else {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//             FUN_007c2ecc(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//           FUN_007cd708(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//         FUN_007c2b10(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//       FUN_007c9c98(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//     FUN_00789480(plVar3,0);
		//   }
		// code_r0x0072f50c:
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

	// RVA: 0x733FCC
	public void ShowPointers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$ShowPointers @ 0x733FCC
		// // void Game1__ShowPointers (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00733fcc(void)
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

	// RVA: 0x72FE44
	public void CancelShooting() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$CancelShooting @ 0x72FE44
		// // void Game1__CancelShooting (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072fe44(long *param_1,undefined8 *param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   (*(code *)*param_2)();
		//   lVar3 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar3 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar3);
		//   }
		//   if (param_1 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(param_1,lVar3);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_1 + 0x40),lVar3);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x73495C
	public void JumpWallPlayers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$JumpWallPlayers @ 0x73495C
		// // void Game1__JumpWallPlayers (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0073495c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8();
		//   FUN_0078a310(plVar3,0);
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

	// RVA: 0x734C80
	private void DoUpdateScoreBoard() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$DoUpdateScoreBoard @ 0x734C80
		// // void Game1__DoUpdateScoreBoard (Game1_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00733508) */
		// /* WARNING: Removing unreachable block (ram,0x00733518) */
		//
		// undefined8 FUN_00734c80(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc();
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//   FUN_0051e99c(uVar1,0,0);
		//   func_0x005fd748(&stack0x00000008);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x734CE4
	public override void OnTouchStart(BallTouchAction ballAction) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$OnTouchStart @ 0x734CE4
		// // void Game1__OnTouchStart (Game1_o* __this, int32_t ballAction, const MethodInfo* method);
		//
		// long FUN_00734ce4(long param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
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
		//     FUN_005013d0(param_1);
		//     do {
		//       uVar2 = FUN_007ca538();
		//       lVar6 = *unaff_x24;
		//       if ((uVar2 & 1) != 0) {
		//         if (((*(ushort *)(lVar6 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar6);
		//         }
		//         lVar6 = FUN_007ca264();
		//         lVar7 = *unaff_x23;
		//         uVar8 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar7);
		//         }
		//         plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar6 + 0x18) == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar6 = *(long *)(lVar6 + 0x20);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar6 != 0) &&
		//            (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar6;
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar6 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0)) {
		//           uVar5 = FUN_0051fe50();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         if ((int)plVar3[3] == 0) {
		//           uVar5 = FUN_0051f84c();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         plVar3[4] = unaff_x20;
		//         plVar3 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//         lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar6);
		//         }
		//         if (plVar3 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar3,lVar6);
		//           if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//           uVar8 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar8,0,0);
		// DAT_007346b0:
		//           func_0x005fd748(&stack0x00000008);
		//         }
		// code_r0x007346b8:
		//         plVar4 = (long *)0x0;
		// code_r0x007334ec:
		//         lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar6);
		//         }
		//         if (plVar4 != (long *)0x0) {
		//           lVar7 = FUN_0052cb94(plVar4,lVar6);
		//           if (lVar7 != 0) {
		//             return lVar7;
		//           }
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar6);
		//           uVar8 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar8,0,0);
		//           func_0x005fd748(&stack0x00000008);
		//         }
		//         return 0;
		//       }
		//       if (((*(ushort *)(lVar6 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       lVar6 = FUN_007ca298();
		//       lVar7 = *unaff_x23;
		//       if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar7);
		//       }
		//       uVar2 = FUN_008f1d38(lVar6,0,0);
		//       if ((uVar2 & 1) != 0) {
		//         uVar8 = *(undefined8 *)PTR_DAT_01430df8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x21 != (long *)0x0) && (lVar7 = FUN_0052cb94(), lVar7 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = (long)unaff_x21;
		//         if ((lVar6 != 0) &&
		//            (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (*(uint *)(plVar4 + 3) < 2) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[5] = lVar6;
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar7 = *unaff_x24;
		//         if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar7);
		//         }
		//         lVar6 = FUN_007ca688(lVar6,unaff_x20,0);
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar6 != 0) &&
		//            (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar3 + 0x40)), lVar7 == 0)) {
		//           uVar5 = FUN_0051fe50();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         if ((int)plVar3[3] == 0) {
		//           uVar5 = FUN_0051f84c();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         plVar3[4] = lVar6;
		//         plVar3 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//         lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar6);
		//         }
		//         if (plVar3 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar3,lVar6);
		//           if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//           uVar8 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar8,0,0);
		//           goto DAT_007346b0;
		//         }
		//         goto code_r0x007346b8;
		//       }
		//       uVar8 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0();
		//       uVar5 = (**(code **)(*unaff_x21 + 0x198))();
		//       FUN_004e25e0(uVar8,0);
		//       FUN_004e26cc(uVar8,uVar5);
		//       FUN_004e2a50(uVar8,0,uVar5);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar8,0);
		//       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01442068);
		//       FUN_00557724();
		//       uVar8 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x007334ec;
		//       }
		//       uVar8 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x007334ec;
		//       }
		//       uVar8 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x007334ec;
		//       }
		//       uVar8 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x007334ec;
		//       }
		//       uVar8 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x007334ec;
		//       }
		//       uVar8 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       lVar6 = *unaff_x24;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar2 = FUN_007ca538();
		//       if ((uVar2 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar6 = FUN_007ca264();
		//         lVar7 = *unaff_x23;
		//         uVar8 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar7);
		//         }
		//         plVar3 = (long *)FUN_008f1c98(uVar8,0);
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar6 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar6 + 0x18) == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar7 = *(long *)(lVar6 + 0x20);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar7 != 0) &&
		//            (lVar1 = FUN_0052cb94(lVar7,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[4] = lVar7;
		//         if (*(uint *)(lVar6 + 0x18) < 2) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         lVar6 = *(long *)(lVar6 + 0x28);
		//         if ((lVar6 != 0) &&
		//            (lVar7 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//           uVar8 = FUN_0051fe50();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         if (*(uint *)(plVar4 + 3) < 2) {
		//           uVar8 = FUN_0051f84c();
		//           FUN_0051e99c(uVar8,0,0);
		//         }
		//         plVar4[5] = lVar6;
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = (**(code **)(*plVar3 + 0x738))(plVar3,plVar4,*(undefined8 *)(*plVar3 + 0x740));
		//         plVar3 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar6 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar3 + 0x40)), lVar6 == 0)) {
		//           uVar5 = FUN_0051fe50();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         if ((int)plVar3[3] == 0) {
		//           uVar5 = FUN_0051f84c();
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         plVar3[4] = unaff_x20;
		//         plVar3 = (long *)FUN_007ca114(uVar8,plVar3,0);
		//         lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar6);
		//         }
		//         if (plVar3 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar3,lVar6);
		//           if (plVar4 != (long *)0x0) goto code_r0x007334ec;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar6);
		//           uVar8 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar8,0,0);
		//           goto DAT_007346b0;
		//         }
		//         goto code_r0x007346b8;
		//       }
		//       uVar8 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar8,0);
		//       param_1 = *unaff_x24;
		//     } while (((*(byte *)(param_1 + 0x127) >> 1 & 1) == 0) || (*(int *)(param_1 + 0xd8) != 0));
		//   } while( true );
		// }
	}

	// RVA: 0x734DB8
	public override void OnTouchContinue(BallTouchAction ballAction, Vector3 moveDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$OnTouchContinue @ 0x734DB8
		// // void Game1__OnTouchContinue (Game1_o* __this, int32_t ballAction, UnityEngine_Vector3_o moveDirection, const MethodInfo* method);
		//
		// long FUN_00734db8(void)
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
		//   long unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   lVar1 = FUN_0052cb94();
		//   if (lVar1 == 0) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(int *)(unaff_x22 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(undefined8 *)(unaff_x22 + 0x20) = unaff_x23;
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
		//     if (plVar6 != (long *)0x0) goto code_r0x007334ec;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar1);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x007334ec:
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

	// RVA: 0x735108
	public override void OnTouchEnd(BallTouchAction ballAction, ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$OnTouchEnd @ 0x735108
		// // void Game1__OnTouchEnd (Game1_o* __this, int32_t ballAction, ShootoutInfo_o info, const MethodInfo* method);
		//
		// long FUN_00735108(long param_1,long *param_2)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long unaff_x19;
		//   long lVar4;
		//   undefined8 in_stack_00000008;
		//
		//   lVar4 = *(long *)(param_1 + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (param_2 != (long *)0x0) {
		//     plVar2 = (long *)FUN_0052cb94(param_2,lVar4);
		//     if (plVar2 != (long *)0x0) goto code_r0x007334ec;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_2 + 0x40),lVar4);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar2 = (long *)0x0;
		// code_r0x007334ec:
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar2,lVar4);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar4);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x73450C
	private void DoShooting(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$DoShooting @ 0x73450C
		// // void Game1__DoShooting (Game1_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// long FUN_0073450c(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long *plVar6;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_008f1c98(param_1,0);
		//   lVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x21 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(int *)(lVar2 + 0x18) == 0) {
		//     uVar4 = FUN_0051f84c();
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   *(long *)(lVar2 + 0x20) = unaff_x21;
		//   if (plVar1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = (**(code **)(*plVar1 + 0x738))(plVar1,lVar2,*(undefined8 *)(*plVar1 + 0x740));
		//   plVar1 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   lVar2 = *unaff_x24;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar2);
		//   }
		//   lVar2 = FUN_007ca688();
		//   if (plVar1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar2 != 0) && (lVar3 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if ((int)plVar1[3] == 0) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar1[4] = lVar2;
		//   plVar1 = (long *)FUN_007ca114(uVar4,plVar1,0);
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar1 != (long *)0x0) {
		//     plVar6 = (long *)FUN_0052cb94(plVar1,lVar2);
		//     if (plVar6 != (long *)0x0) goto code_r0x007334ec;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar2);
		//     uVar4 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar6 = (long *)0x0;
		// code_r0x007334ec:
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
		//     uVar4 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar4,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x735338
	private void DoUpdateActions() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$DoUpdateActions @ 0x735338
		// // void Game1__DoUpdateActions (Game1_o* __this, const MethodInfo* method);
		//
		// void FUN_00735338(void)
		//
		// {
		//   func_0x005fd748();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x7353C8
	public override void StartShooting() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$StartShooting @ 0x7353C8
		// // void Game1__StartShooting (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_007353c8(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined8 *puVar9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_0051ea2c(0);
		//   uVar1 = func_0x00e3c54c();
		//   if ((uVar1 & 1) == 0) {
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     func_0x00e3c17c();
		//     unaff_x24 = (long *)PTR_DAT_01440298;
		//     if (((*(byte *)(*(long *)PTR_DAT_01440298 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01440298 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = func_0x00cc8974();
		//     if (lVar2 == 0) {
		//       if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar2 = func_0x00cc8974();
		//       if (lVar2 == 0) {
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = FUN_0090a1d4();
		//         if ((uVar1 & 1) == 0) {
		//           if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar1 = FUN_007ca148();
		//           if ((uVar1 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_01454388;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar3,0);
		//             uVar1 = FUN_00908a54();
		//             if ((uVar1 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar3,0);
		//               uVar1 = FUN_00908a54();
		//               if ((uVar1 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar3,0);
		//                 uVar1 = FUN_00908a54();
		//                 if ((uVar1 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar3,0);
		//                   uVar1 = FUN_00908a54();
		//                   if ((uVar1 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar3,0);
		//                     uVar1 = FUN_00908a54();
		//                     if ((uVar1 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar3,0);
		//                       uVar1 = FUN_00908a54();
		//                       if ((uVar1 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar3,0);
		//                         uVar1 = FUN_00908a54();
		//                         if ((uVar1 & 1) == 0) {
		//                           uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           FUN_008f1c98(uVar3,0);
		//                           uVar1 = FUN_00908a54();
		//                           if ((uVar1 & 1) == 0) {
		//                             uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar3,0);
		//                             uVar1 = FUN_00908a54();
		//                             if ((uVar1 & 1) == 0) {
		//                               uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               FUN_008f1c98(uVar3,0);
		//                               uVar1 = FUN_00908a54();
		//                               if ((uVar1 & 1) == 0) {
		//                                 uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//                                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                   FUN_005013d0();
		//                                 }
		//                                 FUN_008f1c98(uVar3,0);
		//                                 uVar1 = FUN_00908a54();
		//                                 if ((uVar1 & 1) == 0) {
		//                                   uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//                                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                     FUN_005013d0();
		//                                   }
		//                                   FUN_008f1c98(uVar3,0);
		//                                   uVar1 = FUN_00908a54();
		//                                   if ((uVar1 & 1) == 0) {
		//                                     uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//                                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                       FUN_005013d0();
		//                                     }
		//                                     FUN_008f1c98(uVar3,0);
		//                                     uVar1 = FUN_00908a54();
		//                                     if ((uVar1 & 1) == 0) {
		//                                       uVar3 = *(undefined8 *)PTR_DAT_01451ff0;
		//                                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                         FUN_005013d0();
		//                                       }
		//                                       FUN_008f1c98(uVar3,0);
		//                                       uVar1 = FUN_00908a54();
		//                                       if ((uVar1 & 1) == 0) {
		//                                         uVar3 = *(undefined8 *)PTR_DAT_014578e8;
		//                                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                           FUN_005013d0();
		//                                         }
		//                                         FUN_008f1c98(uVar3,0);
		//                                         uVar1 = FUN_00908a54();
		//                                         if ((uVar1 & 1) == 0) {
		//                                           uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                                             FUN_005013d0();
		//                                           }
		//                                           FUN_008f1c98(uVar3,0);
		//                                           uVar1 = FUN_00908a54();
		//                                           if ((uVar1 & 1) == 0) goto code_r0x007367d0;
		//                                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                          PTR_DAT_0144d128);
		//                                           FUN_007c364c(plVar4,0);
		//                                         }
		//                                         else {
		//                                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                          PTR_DAT_0144a238);
		//                                           FUN_0078a5f8(plVar4,0);
		//                                         }
		//                                       }
		//                                       else {
		//                                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)
		//                                                                        PTR_DAT_0143e180);
		//                                         FUN_0078a464(plVar4,0);
		//                                       }
		//                                     }
		//                                     else {
		//                                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20)
		//                                       ;
		//                                       FUN_007ca044(plVar4,0);
		//                                     }
		//                                   }
		//                                   else {
		//                                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                                     FUN_0078a850(plVar4,0);
		//                                   }
		//                                 }
		//                                 else {
		//                                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                                   FUN_007896d0(plVar4,0);
		//                                 }
		//                               }
		//                               else {
		//                                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//                                 FUN_007cdb58(plVar4,0);
		//                               }
		//                             }
		//                             else {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//                               FUN_007c3260(plVar4,0);
		//                             }
		//                           }
		//                           else {
		//                             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//                             FUN_007cd930(plVar4,0);
		//                           }
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//                           FUN_007c2ecc(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//                         FUN_007cd708(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//                       FUN_007c2b10(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144e2c0);
		//                     FUN_007c9c98(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143edb0);
		//                   FUN_00789480(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143bdd8);
		//                 FUN_0078918c(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01428ef8);
		//               FUN_007cad74(plVar4,0);
		//             }
		//             goto code_r0x007354dc;
		//           }
		//           if (((*(byte *)(*(long *)PTR_DAT_0144c608 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_0144c608 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           plVar4 = (long *)FUN_007c6074();
		//           lVar2 = *unaff_x23;
		//           uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//           if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar2);
		//           }
		//           uVar3 = FUN_008f1c98(uVar3,0);
		//           uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//           if ((uVar1 & 1) == 0) {
		//             uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             uVar3 = FUN_008f1c98(uVar3,0);
		//             uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//             if ((uVar1 & 1) == 0) {
		//               uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               uVar3 = FUN_008f1c98(uVar3,0);
		//               uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//               if ((uVar1 & 1) == 0) {
		//                 uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 uVar3 = FUN_008f1c98(uVar3,0);
		//                 uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                 if ((uVar1 & 1) == 0) {
		//                   uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   uVar3 = FUN_008f1c98(uVar3,0);
		//                   uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                   if ((uVar1 & 1) == 0) {
		//                     uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     uVar3 = FUN_008f1c98(uVar3,0);
		//                     uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                     if ((uVar1 & 1) == 0) {
		//                       uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       uVar3 = FUN_008f1c98(uVar3,0);
		//                       uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                       if ((uVar1 & 1) == 0) {
		//                         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         uVar3 = FUN_008f1c98(uVar3,0);
		//                         uVar1 = FUN_00908a54(plVar4,uVar3,0);
		//                         if ((uVar1 & 1) == 0) {
		//                           uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,2);
		//                           FUN_004e25e0();
		//                           unaff_x21 = (long *)(**(code **)(*unaff_x21 + 0x198))();
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,unaff_x21);
		//                           FUN_004e2a50(uVar3,0,unaff_x21);
		//                           FUN_004e25e0(plVar4,0);
		//                           uVar7 = (**(code **)(*plVar4 + 0x198))
		//                                             (plVar4,*(undefined8 *)(*plVar4 + 0x1a0));
		//                           FUN_004e25e0(uVar3,0);
		//                           FUN_004e26cc(uVar3,uVar7);
		//                           FUN_004e2a50(uVar3,1,uVar7);
		//                           unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0143a1a8,uVar3,0);
		//                           goto code_r0x0073678c;
		//                         }
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x90);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x98);
		//                       }
		//                       else {
		//                         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x80);
		//                         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                           FUN_004eafa0(lVar2);
		//                         }
		//                         plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                         puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88);
		//                       }
		//                     }
		//                     else {
		//                       lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x70);
		//                       if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                         FUN_004eafa0(lVar2);
		//                       }
		//                       plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                       puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x78);
		//                     }
		//                   }
		//                   else {
		//                     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x60);
		//                     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                       FUN_004eafa0(lVar2);
		//                     }
		//                     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                     puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x68);
		//                   }
		//                 }
		//                 else {
		//                   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x50);
		//                   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                     FUN_004eafa0(lVar2);
		//                   }
		//                   plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                   puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x58);
		//                 }
		//               }
		//               else {
		//                 lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x40);
		//                 if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                   FUN_004eafa0(lVar2);
		//                 }
		//                 plVar4 = (long *)FUN_0052c8f8(lVar2);
		//                 puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x48);
		//               }
		//             }
		//             else {
		//               lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x30);
		//               if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//                 FUN_004eafa0(lVar2);
		//               }
		//               plVar4 = (long *)FUN_0052c8f8(lVar2);
		//               puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x38);
		//             }
		//           }
		//           else {
		//             lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x20);
		//             if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar2);
		//             }
		//             plVar4 = (long *)FUN_0052c8f8(lVar2);
		//             puVar9 = *(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x28);
		//           }
		//           (*(code *)*puVar9)();
		//           goto code_r0x007354dc;
		//         }
		//         if (unaff_x21 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = (**(code **)(*unaff_x21 + 0x768))();
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_014517a8;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01431e18);
		//           FUN_00789060(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443e50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01452ec8);
		//           FUN_00789358(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01443a30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143cf08);
		//           FUN_007c9b20(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01451390;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01451c00);
		//           FUN_007c2998(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01438a50;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01457fb8);
		//           FUN_007cd5f4(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144ba00;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420700);
		//           FUN_007c2d54(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014256a0);
		//           FUN_007cd81c(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01429d88;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142ac60);
		//           FUN_007c30e8(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01437fb8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142dac8);
		//           FUN_007cda44(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0143ab30;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014552b0);
		//           FUN_007895a8(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_01461748;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//           FUN_0078a720(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_014416b0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//           FUN_007c9ecc(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145f5c8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//           FUN_007c34bc(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_008f1c98(uVar3,0);
		//         uVar1 = FUN_00908a54(lVar2,uVar3,0);
		//         if ((uVar1 & 1) != 0) {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//           FUN_007c24b0(plVar4,0);
		//           goto code_r0x007354dc;
		//         }
		//         uVar3 = *(undefined8 *)PTR_DAT_0145bf40;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         lVar5 = *unaff_x24;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         lVar2 = FUN_007ca688(lVar2);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = lVar2;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 != (long *)0x0) {
		//           plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//           if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//           FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//           uVar3 = FUN_0051f818(in_stack_00000008);
		//           FUN_0051e99c(uVar3,0,0);
		//           goto DAT_007366a0;
		//         }
		//         goto code_r0x007366a8;
		//       }
		//     }
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a260);
		//     FUN_007ccdac();
		//     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 8);
		//     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar2);
		//     }
		//     plVar4 = (long *)FUN_0052c8f8(lVar2);
		//     (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x10))(plVar4,uVar3);
		//   }
		//   else {
		//     unaff_x19 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01453210,0);
		// code_r0x0073678c:
		//     unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//     FUN_0093b0a4(unaff_x20,unaff_x19,0);
		//     while( true ) {
		//       FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01435418);
		//       FUN_00557724();
		// code_r0x007367d0:
		//       uVar3 = *(undefined8 *)PTR_DAT_0145ab70;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//         FUN_007cdd90(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0144c6e8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//         FUN_007c276c(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0143f468;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//         FUN_007cae90(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0144f9d0;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//         FUN_0078a310(plVar4,0);
		//         goto code_r0x007354dc;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_01457c58;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       uVar1 = FUN_00908a54(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//         func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//         goto code_r0x007354dc;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_0143ae30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       uVar1 = FUN_007ca538(unaff_x21,uVar3,0);
		//       if ((uVar1 & 1) != 0) {
		//         if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar2 = FUN_007ca264(unaff_x21,0);
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_0143eba0;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar2 + 0x18) == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar5 = *(long *)(lVar2 + 0x20);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar5 != 0) &&
		//            (lVar8 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar6 + 0x40)), lVar8 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar5;
		//         if (*(uint *)(lVar2 + 0x18) < 2) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = *(long *)(lVar2 + 0x28);
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if (*(uint *)(plVar6 + 3) < 2) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[5] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 == (long *)0x0) goto code_r0x007366a8;
		//         plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//         if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         goto DAT_007366a0;
		//       }
		//       uVar3 = *(undefined8 *)PTR_DAT_01454a30;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_008f1c98(uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       uVar1 = FUN_007ca538(unaff_x21,uVar3,0);
		//       lVar2 = *unaff_x24;
		//       if ((uVar1 & 1) != 0) {
		//         if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar2);
		//         }
		//         lVar2 = FUN_007ca264(unaff_x21,0);
		//         lVar5 = *unaff_x23;
		//         uVar3 = *(undefined8 *)PTR_DAT_01460398;
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar5);
		//         }
		//         plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//         plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(int *)(lVar2 + 0x18) == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar2 = *(long *)(lVar2 + 0x20);
		//         if (plVar6 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         if ((lVar2 != 0) &&
		//            (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//           uVar3 = FUN_0051fe50();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         if ((int)plVar6[3] == 0) {
		//           uVar3 = FUN_0051f84c();
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         plVar6[4] = lVar2;
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//         plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c();
		//         }
		//         if ((unaff_x20 != 0) &&
		//            (lVar2 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)), lVar2 == 0)) {
		//           uVar7 = FUN_0051fe50();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         if ((int)plVar4[3] == 0) {
		//           uVar7 = FUN_0051f84c();
		//           FUN_0051e99c(uVar7,0,0);
		//         }
		//         plVar4[4] = unaff_x20;
		//         plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//         lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//         if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//           FUN_004eafa0(lVar2);
		//         }
		//         if (plVar6 == (long *)0x0) goto code_r0x007366a8;
		//         plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//         if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         goto DAT_007366a0;
		//       }
		//       if (((*(ushort *)(lVar2 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       lVar2 = FUN_007ca298(unaff_x21,0);
		//       lVar5 = *unaff_x23;
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar5);
		//       }
		//       uVar1 = FUN_008f1d38(lVar2,0,0);
		//       if ((uVar1 & 1) != 0) break;
		//       uVar3 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//       FUN_004e25e0(unaff_x21,0);
		//       uVar7 = (**(code **)(*unaff_x21 + 0x198))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//       FUN_004e25e0(uVar3,0);
		//       FUN_004e26cc(uVar3,uVar7);
		//       FUN_004e2a50(uVar3,0,uVar7);
		//       unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar3,0);
		//       unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//       func_0x009de5b8(unaff_x20,unaff_x19,0);
		//     }
		//     uVar3 = *(undefined8 *)PTR_DAT_01430df8;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar4 = (long *)FUN_008f1c98(uVar3,0);
		//     plVar6 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x21 != (long *)0x0) &&
		//        (lVar5 = FUN_0052cb94(unaff_x21,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if ((int)plVar6[3] == 0) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar6[4] = (long)unaff_x21;
		//     if ((lVar2 != 0) && (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar6 + 0x40)), lVar5 == 0)) {
		//       uVar3 = FUN_0051fe50();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     if (*(uint *)(plVar6 + 3) < 2) {
		//       uVar3 = FUN_0051f84c();
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     plVar6[5] = lVar2;
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = (**(code **)(*plVar4 + 0x738))(plVar4,plVar6,*(undefined8 *)(*plVar4 + 0x740));
		//     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar5 = *unaff_x24;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     lVar2 = FUN_007ca688(lVar2,unaff_x20,0);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar2 != 0) && (lVar5 = FUN_0052cb94(lVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar7 = FUN_0051f84c();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     plVar4[4] = lVar2;
		//     plVar6 = (long *)FUN_007ca114(uVar3,plVar4,0);
		//     lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar2);
		//     }
		//     if (plVar6 != (long *)0x0) {
		//       plVar4 = (long *)FUN_0052cb94(plVar6,lVar2);
		//       if (plVar4 != (long *)0x0) goto code_r0x007354dc;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar6 + 0x40),lVar2);
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		// DAT_007366a0:
		//       func_0x005fd748(&stack0x00000008);
		//     }
		// code_r0x007366a8:
		//     plVar4 = (long *)0x0;
		//   }
		// code_r0x007354dc:
		//   lVar2 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar2 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar2);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar5 = FUN_0052cb94(plVar4,lVar2);
		//     if (lVar5 != 0) {
		//       return lVar5;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar2);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x73441C
	private void StartRivalDribbling() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$StartRivalDribbling @ 0x73441C
		// // void Game1__StartRivalDribbling (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0073441c(void)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x21;
		//   undefined8 uVar7;
		//   long *unaff_x23;
		//   long *unaff_x24;
		//   undefined8 in_stack_00000008;
		//
		//   uVar7 = *(undefined8 *)PTR_DAT_0144c6e8;
		//   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar7,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar7 = *(undefined8 *)PTR_DAT_0145bf40;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     plVar4 = (long *)FUN_008f1c98(uVar7,0);
		//     lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//       uVar7 = FUN_0051fe50();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     if (*(int *)(lVar6 + 0x18) == 0) {
		//       uVar7 = FUN_0051f84c();
		//       FUN_0051e99c(uVar7,0,0);
		//     }
		//     *(long *)(lVar6 + 0x20) = unaff_x21;
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = (**(code **)(*plVar4 + 0x738))(plVar4,lVar6,*(undefined8 *)(*plVar4 + 0x740));
		//     plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//     lVar6 = *unaff_x24;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     lVar6 = FUN_007ca688();
		//     if (plVar4 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar6 != 0) && (lVar1 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//       uVar5 = FUN_0051fe50();
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     if ((int)plVar4[3] == 0) {
		//       uVar5 = FUN_0051f84c();
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     plVar4[4] = lVar6;
		//     plVar4 = (long *)FUN_007ca114(uVar7,plVar4,0);
		//     lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//     if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//       FUN_004eafa0(lVar6);
		//     }
		//     if (plVar4 != (long *)0x0) {
		//       plVar3 = (long *)FUN_0052cb94(plVar4,lVar6);
		//       if (plVar3 != (long *)0x0) goto code_r0x007334ec;
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar6);
		//       uVar7 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar7,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//     }
		//     plVar3 = (long *)0x0;
		//   }
		//   else {
		//     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//     FUN_007c24b0(plVar3,0);
		//   }
		// code_r0x007334ec:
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

	// RVA: 0x72FF80
	private void RivalDribblingLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$RivalDribblingLoop @ 0x72FF80
		// // void Game1__RivalDribblingLoop (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_0072ff80(code *param_1,long *param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   (*param_1)();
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

	// RVA: 0x73577C
	private bool RivalShooting(bool onlyNearCorner) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$RivalShooting @ 0x73577C
		// // bool Game1__RivalShooting (Game1_o* __this, bool onlyNearCorner, const MethodInfo* method);
		//
		// long FUN_0073577c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   plVar3 = (long *)FUN_0052c8f8();
		//   FUN_007cad74(plVar3,0);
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

	// RVA: 0x735DF0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$.ctor @ 0x735DF0
		// // void Game1___ctor (Game1_o* __this, const MethodInfo* method);
		//
		// long FUN_00735df0(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long unaff_x19;
		//   long lVar4;
		//   undefined8 in_stack_00000008;
		//
		//   lVar4 = *(long *)(param_1 + 0x80);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   plVar3 = (long *)FUN_0052c8f8(lVar4);
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88))();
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

	[CompilerGeneratedAttribute]
	// RVA: 0x735E00
	private void <StartRivalDribbling>b__43_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game1$$<StartRivalDribbling>b__43_0 @ 0x735E00
		// // void Game1___StartRivalDribbling_b__43_0 (Game1_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// long FUN_00735e00(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004eafa0();
		//   plVar3 = (long *)FUN_0052c8f8();
		//   (*(code *)**(undefined8 **)(*(long *)(unaff_x19 + 0x30) + 0x88))();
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
}
