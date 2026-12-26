// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3828 | Namespace: (global) | Type: BasePlayerController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class BasePlayerController : MotionController
{
	// Fields
	[HideInInspector]
	public int saved; // 0xA4
	[HideInInspector]
	public int shot; // 0xA8
	[HideInInspector]
	public int score; // 0xAC
	[HideInInspector]
	public Transform head; // 0xB0
	[HideInInspector]
	public Transform pelvis; // 0xB8
	[HideInInspector]
	public Transform lhand; // 0xC0
	[HideInInspector]
	public Transform rhand; // 0xC8
	[HideInInspector]
	public Transform lfoot; // 0xD0
	[HideInInspector]
	public Transform rfoot; // 0xD8
	[HideInInspector]
	public VectorData vector; // 0xE0
	[HideInInspector]
	public FadeController fc; // 0x100
	public Team team; // 0x108
	public Player data; // 0x110
	protected BoxCollider[] _colliders; // 0x118
	protected Vector3 _handHoldPoint; // 0x120
	protected Vector3 _lookTarget; // 0x12C
	protected Quaternion _headRotation; // 0x138
	protected Quaternion _headEuler1; // 0x148
	protected Quaternion _headEuler2; // 0x158

	// Properties
	public bool isGkPlayer { get; }
	public Game game { get; }
	public Level level { get; }
	public StadiumController stadium { get; }
	public CameraController cam { get; }
	public Goal goal { get; }
	public Ball ball { get; }
	public GkController goalkeeper { get; }
	public PlayerController player { get; }
	public float avatarSpeed { get; }
	public Vector2 avatarMoveDirection { get; }

	// Methods

	// RVA: 0x71C560
	public bool get_isGkPlayer() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_isGkPlayer @ 0x71C560
		// // bool BasePlayerController__get_isGkPlayer (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c560(long param_1)
		//
		// {
		//   byte bVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long lVar5;
		//   long *plVar6;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x20;
		//   }
		//   lVar5 = *(long *)(*(long *)(param_1 + 0xb8) + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar6 = *(long **)(lVar5 + 0x18);
		//   if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar6 + 0x248))(plVar6,*(undefined8 *)(*plVar6 + 0x250));
		//   lVar5 = *(long *)(*(long *)(*unaff_x20 + 0xb8) + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   plVar6 = *(long **)(lVar5 + 0x18);
		//   if (plVar6 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = (**(code **)(*plVar6 + 0x1c8))(plVar6,*(undefined8 *)(*plVar6 + 0x1d0));
		//   lVar5 = *unaff_x20;
		//   if (iVar2 < 1) {
		//     if (((*(ushort *)(lVar5 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//       lVar5 = *unaff_x20;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x10);
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142fea0);
		//     FUN_0071d814();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(lVar5 + 0x10) = uVar3;
		//   }
		//   else {
		//     if (((*(ushort *)(lVar5 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//       lVar5 = *unaff_x20;
		//     }
		//     lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 0x10);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar6 = *(long **)(lVar5 + 0x18);
		//     if (plVar6 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar6 = (long *)(**(code **)(*plVar6 + 0x238))(plVar6,*(undefined8 *)(*plVar6 + 0x240));
		//     if (plVar6 != (long *)0x0) {
		//       lVar4 = *plVar6;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//         uVar3 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar3,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar6 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar5 + 0x10) = plVar6;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71C5E0
	public Game get_game() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_game @ 0x71C5E0
		// // Game_o* BasePlayerController__get_game (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c5e0(int param_1)
		//
		// {
		//   byte bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long lVar4;
		//   long *plVar5;
		//   long *unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   lVar3 = *unaff_x20;
		//   if (param_1 < 1) {
		//     if (((*(ushort *)(lVar3 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//       lVar3 = *unaff_x20;
		//     }
		//     lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x10);
		//     uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142fea0);
		//     FUN_0071d814();
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(lVar3 + 0x10) = uVar2;
		//   }
		//   else {
		//     if (((*(ushort *)(lVar3 + 0x126) >> 9 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//       lVar3 = *unaff_x20;
		//     }
		//     lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x10);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = *(long **)(lVar3 + 0x18);
		//     if (plVar5 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar5 = (long *)(**(code **)(*plVar5 + 0x238))(plVar5,*(undefined8 *)(*plVar5 + 0x240));
		//     if (plVar5 != (long *)0x0) {
		//       lVar4 = *plVar5;
		//       bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//       if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//          (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar5 = (long *)0x0;
		//       }
		//     }
		//     *(long **)(lVar3 + 0x10) = plVar5;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71C630
	public Level get_level() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_level @ 0x71C630
		// // Level_o* BasePlayerController__get_level (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c630(long param_1)
		//
		// {
		//   byte bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   plVar2 = (long *)(**(code **)(param_1 + 0x238))();
		//   if (plVar2 != (long *)0x0) {
		//     lVar4 = *plVar2;
		//     bVar1 = *(byte *)(*(long *)PTR_DAT_0142fea0 + 0x120);
		//     if ((*(byte *)(lVar4 + 0x120) < bVar1) ||
		//        (*(long *)(*(long *)(lVar4 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_0142fea0)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(lVar4 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//       plVar2 = (long *)0x0;
		//     }
		//   }
		//   *(long **)(unaff_x20 + 0x10) = plVar2;
		//   return;
		// }
	}

	// RVA: 0x71C680
	public StadiumController get_stadium() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_stadium @ 0x71C680
		// // StadiumController_o* BasePlayerController__get_stadium (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c680(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x20;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc();
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//   FUN_0051e99c(uVar1,0,0);
		//   func_0x005fd748(&stack0x00000008);
		//   *(undefined8 *)(unaff_x20 + 0x10) = 0;
		//   return;
		// }
	}

	// RVA: 0x71C6D0
	public CameraController get_cam() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_cam @ 0x71C6D0
		// // CameraController_o* BasePlayerController__get_cam (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c6d0(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long *plVar2;
		//   undefined8 *puVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   uint *puVar6;
		//
		//   uVar1 = **(undefined8 **)(param_1 + 0x990);
		//   if ((bRam00000000014f2fc5 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01427700,0);
		//     bRam00000000014f2fc5 = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014422f0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014422f0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   plVar2 = (long *)func_0x00c2b720();
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = *plVar2;
		//   if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//     uVar5 = 0;
		//     puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_01429070) {
		//         puVar3 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//         goto code_r0x00c2bb60;
		//       }
		//       uVar5 = uVar5 + 1;
		//       puVar6 = puVar6 + 4;
		//     } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(plVar2,*(long *)PTR_DAT_01429070,0);
		// code_r0x00c2bb60:
		//                     /* WARNING: Could not recover jumptable at 0x00c2bb78. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar3)(plVar2,0,uVar1,puVar3[1]);
		//   return;
		// }
	}

	// RVA: 0x71C720
	public Goal get_goal() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_goal @ 0x71C720
		// // Goal_o* BasePlayerController__get_goal (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c720(void)
		//
		// {
		//   undefined8 unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_0071d814();
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(unaff_x20 + 0x10) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0x71C770
	public Ball get_ball() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_ball @ 0x71C770
		// // Ball_o* BasePlayerController__get_ball (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c770(long param_1,undefined4 param_2,undefined8 param_3)
		//
		// {
		//   FUN_006f7784(param_1,0);
		//   *(undefined4 *)(param_1 + 0x10) = param_2;
		//   *(undefined8 *)(param_1 + 0x18) = param_3;
		//   return;
		// }
	}

	// RVA: 0x71C7C0
	public GkController get_goalkeeper() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_goalkeeper @ 0x71C7C0
		// // GkController_o* BasePlayerController__get_goalkeeper (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c7c0(ulong param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5,long *param_6,long param_7)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x21;
		//   uint uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142e2e8);
		//     *(undefined1 *)(unaff_x21 + 0xe8a) = 1;
		//   }
		//   uStack0000000000000004 = 0;
		//   uStack000000000000000c = 0;
		//   func_0x00ba323c(0,0,0,0);
		//   *(undefined1 *)(param_6 + 7) = 1;
		//   *(undefined4 *)(param_6 + 4) = 0;
		//   *(ulong *)((long)param_6 + 0x24) = (ulong)uStack0000000000000004;
		//   *(undefined4 *)((long)param_6 + 0x2c) = uStack000000000000000c;
		//   puVar1 = PTR_DAT_01446000;
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar2 = FUN_00717aec();
		//   param_6[8] = lVar2;
		//   FUN_006f7784(param_6,0);
		//   *(undefined4 *)(param_6 + 2) = param_2;
		//   *(undefined4 *)((long)param_6 + 0x14) = param_3;
		//   *(undefined4 *)(param_6 + 3) = param_4;
		//   *(undefined4 *)((long)param_6 + 0x1c) = param_5;
		//   if (param_7 == 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     param_7 = FUN_00717aec();
		//   }
		//   param_6[8] = param_7;
		//   (**(code **)(*param_6 + 0x1e8))(param_6,param_7,*(undefined8 *)(*param_6 + 0x1f0));
		//   return;
		// }
	}

	// RVA: 0x71C810
	public PlayerController get_player() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_player @ 0x71C810
		// // PlayerController_o* BasePlayerController__get_player (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c810(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//   undefined4 uStack0000000000000000;
		//   undefined8 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//
		//   func_0x00ba323c();
		//   *(undefined1 *)(unaff_x19 + 7) = 1;
		//   *(undefined4 *)(unaff_x19 + 4) = uStack0000000000000000;
		//   *(undefined8 *)((long)unaff_x19 + 0x24) = uStack0000000000000004;
		//   *(undefined4 *)((long)unaff_x19 + 0x2c) = uStack000000000000000c;
		//   puVar1 = PTR_DAT_01446000;
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar2 = FUN_00717aec();
		//   unaff_x19[8] = lVar2;
		//   FUN_006f7784();
		//   *(undefined4 *)(unaff_x19 + 2) = unaff_s11;
		//   *(undefined4 *)((long)unaff_x19 + 0x14) = unaff_s10;
		//   *(undefined4 *)(unaff_x19 + 3) = unaff_s9;
		//   *(undefined4 *)((long)unaff_x19 + 0x1c) = unaff_s8;
		//   if (unaff_x20 == 0) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_x20 = FUN_00717aec();
		//   }
		//   unaff_x19[8] = unaff_x20;
		//   (**(code **)(*unaff_x19 + 0x1e8))();
		//   return;
		// }
	}

	// RVA: 0x71C860
	public override void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$Initialize @ 0x71C860
		// // void BasePlayerController__Initialize (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071c860(undefined8 param_1)
		//
		// {
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//
		//   FUN_006f7784(param_1,0);
		//   *(undefined4 *)(unaff_x19 + 2) = unaff_s11;
		//   *(undefined4 *)((long)unaff_x19 + 0x14) = unaff_s10;
		//   *(undefined4 *)(unaff_x19 + 3) = unaff_s9;
		//   *(undefined4 *)((long)unaff_x19 + 0x1c) = unaff_s8;
		//   if (unaff_x20 == 0) {
		//     if (((*(byte *)(*unaff_x21 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x21 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_x20 = FUN_00717aec();
		//   }
		//   unaff_x19[8] = unaff_x20;
		//   (**(code **)(*unaff_x19 + 0x1e8))();
		//   return;
		// }
	}

	// RVA: 0x71CBC8
	public Material GetMat(string id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$GetMat @ 0x71CBC8
		// // UnityEngine_Material_o* BasePlayerController__GetMat (BasePlayerController_o* __this, System_String_o* id, const MethodInfo* method);
		//
		// void FUN_0071cbc8(long param_1)
		//
		// {
		//   undefined4 unaff_s8;
		//
		//   *(undefined4 *)(param_1 + 8) = unaff_s8;
		//   return;
		// }
	}

	// RVA: 0x71CCF8
	public void SetMatColor(string id, Color color) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$SetMatColor @ 0x71CCF8
		// // void BasePlayerController__SetMatColor (BasePlayerController_o* __this, System_String_o* id, UnityEngine_Color_o color, const MethodInfo* method);
		//
		// void FUN_0071ccf8(undefined8 param_1,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x20;
		//
		//   if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//     UNRECOVERED_JUMPTABLE = (code *)FUN_00554b40("UnityEngine.GUIStyle::get_stretchWidth()");
		//     if (UNRECOVERED_JUMPTABLE == (code *)0x0) {
		//       uVar1 = FUN_0051ff98("UnityEngine.GUIStyle::get_stretchWidth()");
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//     *(code **)(unaff_x20 + 0xf20) = UNRECOVERED_JUMPTABLE;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x0071cd44. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x71CD58
	public void SetMatTexture(string id, Texture texture) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$SetMatTexture @ 0x71CD58
		// // void BasePlayerController__SetMatTexture (BasePlayerController_o* __this, System_String_o* id, UnityEngine_Texture_o* texture, const MethodInfo* method);
		//
		// void FUN_0071cd58(undefined8 param_1)
		//
		// {
		//   code *pcVar1;
		//   undefined8 uVar2;
		//
		//   pcVar1 = pcRam00000000014c8f28;
		//   if ((pcRam00000000014c8f28 == (code *)0x0) &&
		//      (pcVar1 = (code *)FUN_00554b40("UnityEngine.GUIStyle::get_stretchHeight()"),
		//      pcVar1 == (code *)0x0)) {
		//     uVar2 = FUN_0051ff98("UnityEngine.GUIStyle::get_stretchHeight()");
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   pcRam00000000014c8f28 = pcVar1;
		//                     /* WARNING: Could not recover jumptable at 0x0071cdb0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam00000000014c8f28)(param_1);
		//   return;
		// }
	}

	// RVA: 0x71CD90
	public void Setup(Team t, Player p, RuntimeAnimatorController a) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$Setup @ 0x71CD90
		// // void BasePlayerController__Setup (BasePlayerController_o* __this, Team_o* t, Player_o* p, UnityEngine_RuntimeAnimatorController_o* a, const MethodInfo* method);
		//
		// void FUN_0071cd90(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long unaff_x20;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   FUN_0051e99c(param_1,param_2,0);
		//   *(code **)(unaff_x20 + 0xf28) = UNRECOVERED_JUMPTABLE;
		//                     /* WARNING: Could not recover jumptable at 0x0071cdb0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x71D554
	public void SetLookTarget(Vector3 target) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$SetLookTarget @ 0x71D554
		// // void BasePlayerController__SetLookTarget (BasePlayerController_o* __this, UnityEngine_Vector3_o target, const MethodInfo* method);
		//
		// void FUN_0071d554(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x25;
		//   undefined8 *unaff_x26;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar2 = FUN_0052cb94();
		//   if (lVar2 == 0) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 7) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[10] = unaff_x21;
		//   puVar1 = PTR_DAT_01438bf8;
		//   if ((*(long *)PTR_DAT_01438bf8 != 0) &&
		//      (lVar2 = FUN_0052cb94(*(long *)PTR_DAT_01438bf8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar2 == 0
		//      )) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   lVar2 = *(long *)puVar1;
		//   if (*(uint *)(unaff_x20 + 3) < 8) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[0xb] = lVar2;
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x18);
		//   lVar2 = FUN_0052c85c(*unaff_x26,&stack0x0000001c);
		//   if ((lVar2 != 0) && (lVar4 = FUN_0052cb94(lVar2,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 9) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[0xc] = lVar2;
		//   if ((*unaff_x22 != 0) &&
		//      (lVar2 = FUN_0052cb94(*unaff_x22,*(undefined8 *)(*unaff_x20 + 0x40)), lVar2 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   lVar2 = *unaff_x22;
		//   if (*(uint *)(unaff_x20 + 3) < 10) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[0xd] = lVar2;
		//   in_stack_00000018 = *(undefined4 *)(unaff_x19 + 0x1c);
		//   lVar2 = FUN_0052c85c(*unaff_x26,&stack0x00000018);
		//   if ((lVar2 != 0) && (lVar4 = FUN_0052cb94(lVar2,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xb) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[0xe] = lVar2;
		//   if (*(int *)(unaff_x19 + 0x34) != 0) {
		//     unaff_x25 = unaff_x23;
		//   }
		//   lVar2 = *unaff_x25;
		//   if ((lVar2 != 0) && (lVar4 = FUN_0052cb94(lVar2,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0))
		//   {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xc) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   unaff_x20[0xf] = lVar2;
		//   func_0x00bdc478();
		//   return;
		// }
	}

	// RVA: 0x71D564
	public void HeadLookLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$HeadLookLoop @ 0x71D564
		// // void BasePlayerController__HeadLookLoop (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071d564(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long *unaff_x23;
		//   long *unaff_x25;
		//   undefined8 *unaff_x26;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (param_1 == 0) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 7) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x20[10] = unaff_x21;
		//   puVar1 = PTR_DAT_01438bf8;
		//   if ((*(long *)PTR_DAT_01438bf8 != 0) &&
		//      (lVar3 = FUN_0052cb94(*(long *)PTR_DAT_01438bf8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0
		//      )) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar3 = *(long *)puVar1;
		//   if (*(uint *)(unaff_x20 + 3) < 8) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x20[0xb] = lVar3;
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x18);
		//   lVar3 = FUN_0052c85c(*unaff_x26,&stack0x0000001c);
		//   if ((lVar3 != 0) && (lVar4 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 9) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x20[0xc] = lVar3;
		//   if ((*unaff_x22 != 0) &&
		//      (lVar3 = FUN_0052cb94(*unaff_x22,*(undefined8 *)(*unaff_x20 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar3 = *unaff_x22;
		//   if (*(uint *)(unaff_x20 + 3) < 10) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x20[0xd] = lVar3;
		//   in_stack_00000018 = *(undefined4 *)(unaff_x19 + 0x1c);
		//   lVar3 = FUN_0052c85c(*unaff_x26,&stack0x00000018);
		//   if ((lVar3 != 0) && (lVar4 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xb) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x20[0xe] = lVar3;
		//   if (*(int *)(unaff_x19 + 0x34) != 0) {
		//     unaff_x25 = unaff_x23;
		//   }
		//   lVar3 = *unaff_x25;
		//   if ((lVar3 != 0) && (lVar4 = FUN_0052cb94(lVar3,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0))
		//   {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xc) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   unaff_x20[0xf] = lVar3;
		//   func_0x00bdc478();
		//   return;
		// }
	}

	// RVA: 0x71DA58
	public Transform GetTouchedBone(Transform other) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$GetTouchedBone @ 0x71DA58
		// // UnityEngine_Transform_o* BasePlayerController__GetTouchedBone (BasePlayerController_o* __this, UnityEngine_Transform_o* other, const MethodInfo* method);
		//
		// void FUN_0071da58(long param_1,long param_2)
		//
		// {
		//   undefined4 uVar1;
		//   long lVar2;
		//
		//   FUN_0071cc18();
		//   if (param_2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_007191a0(param_2);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//     uVar1 = func_0x00ba3b7c(0,0);
		//     *(undefined4 *)(param_1 + 0x80) = uVar1;
		//     FUN_0051ea2c(0);
		//     uVar1 = func_0x00ba3be8(0,0);
		//     *(undefined4 *)(param_1 + 0x84) = uVar1;
		//     FUN_0051ea2c(0);
		//     uVar1 = func_0x00ba3c54(0,0);
		//     *(undefined4 *)(param_1 + 0x88) = uVar1;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     uVar1 = func_0x00ba3b7c(lVar2,0);
		//     *(undefined4 *)(param_1 + 0x80) = uVar1;
		//     uVar1 = func_0x00ba3be8(lVar2,0);
		//     *(undefined4 *)(param_1 + 0x84) = uVar1;
		//     uVar1 = func_0x00ba3c54(lVar2,0);
		//     *(undefined4 *)(param_1 + 0x88) = uVar1;
		//   }
		//   uVar1 = func_0x00ba3cc0(lVar2,0);
		//   *(undefined4 *)(param_1 + 0x8c) = uVar1;
		//   return;
		// }
	}

	// RVA: 0x71DD34
	public bool IsTouchBone(Transform other, Transform[] bones) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$IsTouchBone @ 0x71DD34
		// // bool BasePlayerController__IsTouchBone (BasePlayerController_o* __this, UnityEngine_Transform_o* other, UnityEngine_Transform_array* bones, const MethodInfo* method);
		//
		// void FUN_0071dd34(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   uint uVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined1 auVar8 [16];
		//   undefined4 uStack000000000000000c;
		//
		//   FUN_004e25e0(param_1,0);
		//   uStack000000000000000c = FUN_0070e230(param_1);
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_0143fed0,&stack0x0000000c);
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   FUN_004e25e0();
		//   FUN_004e26cc();
		//   FUN_004e2a50();
		//   uVar3 = func_0x00bdc478();
		//   uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//   func_0x009de5b8(uVar4,uVar3,0);
		//   FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_0144d1c8);
		//   auVar8 = FUN_00557724();
		//   if ((bRam00000000014c8e92 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144ca10);
		//     bRam00000000014c8e92 = 1;
		//   }
		//   lVar6 = *(long *)(auVar8._0_8_ + 0x48);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = *(long *)PTR_DAT_01433d08;
		//   lVar7 = *(long *)(lVar6 + 0x10);
		//   iVar1 = *(int *)(lVar6 + 0x18);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (iVar1 == *(int *)(lVar7 + 0x18)) {
		//     (*(code *)**(undefined8 **)(*(long *)(*(long *)(lVar5 + 0x18) + 0xc0) + 0x60))
		//               (lVar6,*(int *)(lVar6 + 0x18) + 1);
		//   }
		//   uVar2 = *(uint *)(lVar6 + 0x18);
		//   lVar5 = *(long *)(lVar6 + 0x10);
		//   *(uint *)(lVar6 + 0x18) = uVar2 + 1;
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(uint *)(lVar5 + 0x18) <= uVar2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   *(long *)(lVar5 + (long)(int)uVar2 * 8 + 0x20) = auVar8._8_8_;
		//   *(int *)(lVar6 + 0x1c) = *(int *)(lVar6 + 0x1c) + 1;
		//   return;
		// }
	}

	// RVA: 0x71DEA4
	public Vector3 GetPlanePoint(Vector3 rayPoint, Vector3 rayDirection, Vector3 planePoint, Vector3 planeDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$GetPlanePoint @ 0x71DEA4
		// // UnityEngine_Vector3_o BasePlayerController__GetPlanePoint (BasePlayerController_o* __this, UnityEngine_Vector3_o rayPoint, UnityEngine_Vector3_o rayDirection, UnityEngine_Vector3_o planePoint, UnityEngine_Vector3_o planeDirection, const MethodInfo* method);
		//
		// void FUN_0071dea4(long param_1)
		//
		// {
		//   code *pcVar1;
		//   char cVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined *puVar5;
		//   int iVar6;
		//   int iVar7;
		//   int iVar8;
		//   undefined4 uVar9;
		//   int iVar10;
		//   uint uVar11;
		//   long *plVar12;
		//   ulong uVar13;
		//   long lVar14;
		//   undefined8 uVar15;
		//   long lVar16;
		//   bool bVar17;
		//   float fVar18;
		//   float fVar19;
		//   float fVar20;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//
		//   if ((bRam00000000014c8e93 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01456a78);
		//     bRam00000000014c8e93 = 1;
		//   }
		//   in_stack_00000048 = 0;
		//   in_stack_00000050 = 0;
		//   in_stack_00000040 = 0;
		//   in_stack_00000028 = 0;
		//   in_stack_00000030 = 0;
		//   in_stack_00000020 = 0;
		//   lVar16 = *(long *)(param_1 + 0x48);
		//   if (lVar16 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   puVar3 = PTR_DAT_01443448;
		//   iVar6 = func_0x00e3bd78(lVar16,*(undefined8 *)PTR_DAT_01443448);
		//   if (iVar6 == 0) {
		//     lVar16 = *(long *)(param_1 + 0x40);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar16 = FUN_0071e644(lVar16);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar6 = func_0x00ba3d2c(lVar16,0);
		//     *(float *)(param_1 + 0x10) = (float)iVar6;
		//     *(float *)(param_1 + 0x14) = (float)iVar6;
		//     return;
		//   }
		//   lVar16 = *(long *)(param_1 + 0x48);
		//   cVar2 = *(char *)(param_1 + 0x50);
		//   *(undefined8 *)(param_1 + 0x70) = 0;
		//   *(undefined4 *)(param_1 + 100) = 0;
		//   if (lVar16 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (cVar2 == '\0') {
		//     func_0x00e3ce98(&stack0x00000008,lVar16,*(undefined8 *)PTR_DAT_0144e8c0);
		//     puVar5 = PTR_DAT_01452950;
		//     puVar4 = PTR_DAT_01438828;
		//     in_stack_00000030 = in_stack_00000018;
		//     in_stack_00000028 = in_stack_00000010;
		//     in_stack_00000020 = in_stack_00000008;
		//     iVar6 = 0;
		//     bVar17 = true;
		//     while (uVar13 = func_0x00d03efc(&stack0x00000020,*(undefined8 *)puVar4), (uVar13 & 1) != 0) {
		//       plVar12 = (long *)func_0x00d04030(&stack0x00000020,*(undefined8 *)puVar5);
		//       if (plVar12 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar12 + 0x1a8))(plVar12,*(undefined8 *)(*plVar12 + 0x1b0));
		//       if ((char)plVar12[7] == '\0') {
		//         *(float *)(param_1 + 0x70) = *(float *)(param_1 + 0x70) + *(float *)(plVar12 + 2);
		//         *(float *)(param_1 + 0x74) = *(float *)(param_1 + 0x74) + *(float *)((long)plVar12 + 0x14);
		//         *(int *)(param_1 + 100) = (int)plVar12[6] + *(int *)(param_1 + 100);
		//       }
		//       else {
		//         if (bVar17) {
		//           iVar6 = 0;
		//         }
		//         else {
		//           iVar10 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//           if (iVar6 <= iVar10) {
		//             iVar6 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//           }
		//         }
		//         *(float *)(param_1 + 0x70) =
		//              *(float *)(param_1 + 0x70) +
		//              *(float *)(plVar12 + 2) + *(float *)(param_1 + 0x54) + (float)iVar6;
		//         *(float *)(param_1 + 0x74) =
		//              *(float *)(param_1 + 0x74) +
		//              *(float *)((long)plVar12 + 0x14) + *(float *)(param_1 + 0x54) + (float)iVar6;
		//         iVar6 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         bVar17 = false;
		//         *(int *)(param_1 + 100) = (int)plVar12[6] + *(int *)(param_1 + 100);
		//       }
		//     }
		//     func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//     lVar16 = *(long *)(param_1 + 0x48);
		//     *(float *)(param_1 + 0x70) = *(float *)(param_1 + 0x70) - *(float *)(param_1 + 0x54);
		//     *(float *)(param_1 + 0x74) = *(float *)(param_1 + 0x74) - *(float *)(param_1 + 0x54);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar10 = func_0x00e3bd78(lVar16,*(undefined8 *)puVar3);
		//     if (iVar10 == 0) {
		//       iVar6 = 0;
		//       iVar10 = 0;
		//     }
		//     else {
		//       lVar16 = *(long *)(param_1 + 0x48);
		//       if (lVar16 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       plVar12 = (long *)func_0x00e3be18(lVar16,0,*(undefined8 *)PTR_DAT_014462e0);
		//       if (plVar12 == (long *)0x0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar10 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//     }
		//   }
		//   else {
		//     func_0x00e3ce98(&stack0x00000008,lVar16,*(undefined8 *)PTR_DAT_0144e8c0);
		//     puVar5 = PTR_DAT_01452950;
		//     puVar4 = PTR_DAT_01438828;
		//     puVar3 = PTR_DAT_01436900;
		//     in_stack_00000050 = in_stack_00000018;
		//     in_stack_00000048 = in_stack_00000010;
		//     in_stack_00000040 = in_stack_00000008;
		//     iVar6 = 0;
		//     iVar10 = 0;
		//     bVar17 = true;
		//     while (uVar13 = func_0x00d03efc(&stack0x00000040,*(undefined8 *)puVar4), (uVar13 & 1) != 0) {
		//       plVar12 = (long *)func_0x00d04030(&stack0x00000040,*(undefined8 *)puVar5);
		//       if (plVar12 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar12 + 0x1a8))(plVar12,*(undefined8 *)(*plVar12 + 0x1b0));
		//       if ((char)plVar12[7] != '\0') {
		//         pcVar1 = *(code **)(*plVar12 + 0x168);
		//         if (bVar17) {
		//           iVar10 = (*pcVar1)(plVar12);
		//           iVar6 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         }
		//         else {
		//           uVar9 = (*pcVar1)(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//           lVar16 = *(long *)puVar3;
		//           if (((*(byte *)(lVar16 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar16 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           iVar10 = func_0x00b98840(uVar9,iVar10,0);
		//           uVar15 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//           iVar6 = func_0x00b98840(uVar15,iVar6,0);
		//         }
		//         fVar19 = *(float *)(plVar12 + 2);
		//         iVar7 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//         iVar8 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         lVar16 = *(long *)puVar3;
		//         uVar9 = *(undefined4 *)(param_1 + 0x70);
		//         if (((*(byte *)(lVar16 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar16 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = func_0x00b9884c(fVar19 + (float)(iVar8 + iVar7),uVar9,0);
		//         *(undefined4 *)(param_1 + 0x70) = uVar9;
		//         fVar19 = *(float *)((long)plVar12 + 0x14);
		//         iVar7 = (**(code **)(*plVar12 + 0x168))(plVar12,*(undefined8 *)(*plVar12 + 0x170));
		//         iVar8 = (**(code **)(*plVar12 + 0x178))(plVar12,*(undefined8 *)(*plVar12 + 0x180));
		//         uVar9 = func_0x00b9884c(fVar19 + (float)(iVar8 + iVar7),*(undefined4 *)(param_1 + 0x74),0);
		//         bVar17 = false;
		//         *(undefined4 *)(param_1 + 0x74) = uVar9;
		//       }
		//       *(int *)(param_1 + 100) = (int)plVar12[6] + *(int *)(param_1 + 100);
		//     }
		//     func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//     *(float *)(param_1 + 0x70) = *(float *)(param_1 + 0x70) - (float)(iVar10 + iVar6);
		//     *(float *)(param_1 + 0x74) = *(float *)(param_1 + 0x74) - (float)(iVar10 + iVar6);
		//   }
		//   lVar16 = *(long *)(param_1 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar14 = FUN_00717aec();
		//   if ((lVar16 == lVar14) && (*(char *)(param_1 + 0x6c) == '\0')) {
		//     fVar20 = 0.0;
		//     fVar19 = 0.0;
		//     *(int *)(param_1 + 0x80) = iVar10;
		//     *(int *)(param_1 + 0x84) = iVar6;
		//   }
		//   else {
		//     lVar16 = *(long *)(param_1 + 0x40);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar16 = FUN_0071e644(lVar16);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar9 = func_0x00ba3b7c(lVar16,0);
		//     lVar16 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar16 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar16 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar16);
		//     }
		//     iVar10 = func_0x00b98858(uVar9,iVar10,0);
		//     lVar16 = *(long *)(param_1 + 0x40);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar16 = FUN_0071e644(lVar16);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar19 = (float)iVar10;
		//     uVar15 = func_0x00ba3be8(lVar16,0);
		//     iVar6 = func_0x00b98858(uVar15,iVar6,0);
		//     fVar20 = (float)iVar6;
		//   }
		//   puVar3 = PTR_DAT_01436900;
		//   uVar9 = *(undefined4 *)(param_1 + 0x10);
		//   fVar18 = *(float *)(param_1 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar13 = func_0x00b9884c(uVar9,fVar20 + fVar19 + fVar18,0);
		//   fVar18 = *(float *)(param_1 + 0x14);
		//   *(int *)(param_1 + 0x10) = (int)uVar13;
		//   if (fVar18 == 0.0) {
		//     iVar6 = *(int *)(param_1 + 0x30);
		//     lVar16 = *(long *)(param_1 + 0x40);
		//     iVar10 = *(int *)(param_1 + 100);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_0071ccdc(lVar16);
		//     uVar13 = (ulong)*(uint *)(param_1 + 0x10);
		//     fVar18 = fVar20 + fVar19 + *(float *)(param_1 + 0x74);
		//     *(uint *)(param_1 + 0x30) = iVar10 + iVar6 + (uVar11 & 1);
		//     *(float *)(param_1 + 0x14) = fVar18;
		//   }
		//   else {
		//     *(undefined4 *)(param_1 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = func_0x00b9884c(fVar18,uVar13,0);
		//   lVar16 = *(long *)(param_1 + 0x40);
		//   *(undefined4 *)(param_1 + 0x14) = uVar9;
		//   if (lVar16 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar19 = (float)FUN_00717924(lVar16);
		//   if (fVar19 != 0.0) {
		//     lVar16 = *(long *)(param_1 + 0x40);
		//     if (lVar16 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar9 = FUN_00717924(lVar16);
		//     *(undefined4 *)(param_1 + 0x10) = uVar9;
		//     *(undefined4 *)(param_1 + 0x14) = uVar9;
		//     *(undefined4 *)(param_1 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E000
	public Vector3 GetPlanePoint(Vector3 rayPoint, Vector3 rayDirection, Vector3 planeDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$GetPlanePoint @ 0x71E000
		// // UnityEngine_Vector3_o BasePlayerController__GetPlanePoint (BasePlayerController_o* __this, UnityEngine_Vector3_o rayPoint, UnityEngine_Vector3_o rayDirection, UnityEngine_Vector3_o planeDirection, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0071dfb0) */
		//
		// void FUN_0071e000(ulong param_1,ulong param_2,undefined8 param_3)
		//
		// {
		//   undefined *puVar1;
		//   uint uVar2;
		//   int iVar3;
		//   int iVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x22;
		//   long lVar8;
		//   undefined8 *unaff_x25;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   undefined4 uVar9;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//
		//   do {
		//     uVar2 = func_0x00b98840(param_1,param_2,param_3);
		//     uVar5 = (**(code **)(*unaff_x22 + 0x178))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x180));
		//     unaff_w20 = func_0x00b98840(uVar5,unaff_w20,0);
		//     param_2 = (ulong)uVar2;
		//     fVar10 = *(float *)(unaff_x22 + 2);
		//     iVar3 = (**(code **)(*unaff_x22 + 0x168))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x170));
		//     iVar4 = (**(code **)(*unaff_x22 + 0x178))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x180));
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x70);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar9 = func_0x00b9884c(fVar10 + (float)(iVar4 + iVar3),uVar9,0);
		//     *(undefined4 *)(unaff_x19 + 0x70) = uVar9;
		//     fVar10 = *(float *)((long)unaff_x22 + 0x14);
		//     iVar3 = (**(code **)(*unaff_x22 + 0x168))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x170));
		//     iVar4 = (**(code **)(*unaff_x22 + 0x178))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x180));
		//     uVar9 = func_0x00b9884c(fVar10 + (float)(iVar4 + iVar3),*(undefined4 *)(unaff_x19 + 0x74),0);
		//     *(undefined4 *)(unaff_x19 + 0x74) = uVar9;
		//     do {
		//       *(int *)(unaff_x19 + 100) = (int)unaff_x22[6] + *(int *)(unaff_x19 + 100);
		//       uVar6 = func_0x00d03efc(&stack0x00000040,*unaff_x25);
		//       if ((uVar6 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         *(float *)(unaff_x19 + 0x70) =
		//              *(float *)(unaff_x19 + 0x70) - (float)(int)(uVar2 + unaff_w20);
		//         *(float *)(unaff_x19 + 0x74) =
		//              *(float *)(unaff_x19 + 0x74) - (float)(int)(uVar2 + unaff_w20);
		//         lVar8 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar7 = FUN_00717aec();
		//         if ((lVar8 == lVar7) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//           fVar12 = 0.0;
		//           fVar10 = 0.0;
		//           *(uint *)(unaff_x19 + 0x80) = uVar2;
		//           *(int *)(unaff_x19 + 0x84) = unaff_w20;
		//         }
		//         else {
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_0071e644(lVar8);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar9 = func_0x00ba3b7c(lVar8,0);
		//           lVar8 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           iVar3 = func_0x00b98858(uVar9,param_2,0);
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_0071e644(lVar8);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar10 = (float)iVar3;
		//           uVar5 = func_0x00ba3be8(lVar8,0);
		//           iVar3 = func_0x00b98858(uVar5,unaff_w20,0);
		//           fVar12 = (float)iVar3;
		//         }
		//         puVar1 = PTR_DAT_01436900;
		//         uVar9 = *(undefined4 *)(unaff_x19 + 0x10);
		//         fVar11 = *(float *)(unaff_x19 + 0x70);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = func_0x00b9884c(uVar9,fVar12 + fVar10 + fVar11,0);
		//         fVar11 = *(float *)(unaff_x19 + 0x14);
		//         *(int *)(unaff_x19 + 0x10) = (int)uVar6;
		//         if (fVar11 == 0.0) {
		//           iVar3 = *(int *)(unaff_x19 + 0x30);
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           iVar4 = *(int *)(unaff_x19 + 100);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar2 = FUN_0071ccdc(lVar8);
		//           uVar6 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//           fVar11 = fVar12 + fVar10 + *(float *)(unaff_x19 + 0x74);
		//           *(uint *)(unaff_x19 + 0x30) = iVar4 + iVar3 + (uVar2 & 1);
		//           *(float *)(unaff_x19 + 0x14) = fVar11;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = func_0x00b9884c(fVar11,uVar6,0);
		//         lVar8 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x14) = uVar9;
		//         if (lVar8 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar10 = (float)FUN_00717924(lVar8);
		//         if (fVar10 != 0.0) {
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar9 = FUN_00717924(lVar8);
		//           *(undefined4 *)(unaff_x19 + 0x10) = uVar9;
		//           *(undefined4 *)(unaff_x19 + 0x14) = uVar9;
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         return;
		//       }
		//       unaff_x22 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x26);
		//       if (unaff_x22 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*unaff_x22 + 0x1a8))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x1b0));
		//     } while ((char)unaff_x22[7] == '\0');
		//     param_1 = (**(code **)(*unaff_x22 + 0x168))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x170));
		//     param_1 = param_1 & 0xffffffff;
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     param_3 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0x71E088
	public float get_avatarSpeed() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_avatarSpeed @ 0x71E088
		// // float BasePlayerController__get_avatarSpeed (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0071dfb0) */
		//
		// void FUN_0071e088(undefined4 param_1)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   int iVar3;
		//   uint uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x22;
		//   long lVar8;
		//   int unaff_w23;
		//   undefined8 *unaff_x25;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   undefined4 uVar9;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//
		//   do {
		//     *(undefined4 *)(unaff_x19 + 0x70) = param_1;
		//     fVar10 = *(float *)((long)unaff_x22 + 0x14);
		//     iVar2 = (**(code **)(*unaff_x22 + 0x168))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x170));
		//     iVar3 = (**(code **)(*unaff_x22 + 0x178))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x180));
		//     uVar9 = func_0x00b9884c(fVar10 + (float)(iVar3 + iVar2),*(undefined4 *)(unaff_x19 + 0x74),0);
		//     *(undefined4 *)(unaff_x19 + 0x74) = uVar9;
		//     do {
		//       *(int *)(unaff_x19 + 100) = (int)unaff_x22[6] + *(int *)(unaff_x19 + 100);
		//       uVar5 = func_0x00d03efc(&stack0x00000040,*unaff_x25);
		//       if ((uVar5 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//         *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - (float)(unaff_w23 + unaff_w20)
		//         ;
		//         *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - (float)(unaff_w23 + unaff_w20)
		//         ;
		//         lVar8 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar6 = FUN_00717aec();
		//         if ((lVar8 == lVar6) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//           fVar12 = 0.0;
		//           fVar10 = 0.0;
		//           *(int *)(unaff_x19 + 0x80) = unaff_w23;
		//           *(int *)(unaff_x19 + 0x84) = unaff_w20;
		//         }
		//         else {
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_0071e644(lVar8);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar9 = func_0x00ba3b7c(lVar8,0);
		//           lVar8 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar8);
		//           }
		//           iVar2 = func_0x00b98858(uVar9,unaff_w23,0);
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar8 = FUN_0071e644(lVar8);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar10 = (float)iVar2;
		//           uVar7 = func_0x00ba3be8(lVar8,0);
		//           iVar2 = func_0x00b98858(uVar7,unaff_w20,0);
		//           fVar12 = (float)iVar2;
		//         }
		//         puVar1 = PTR_DAT_01436900;
		//         uVar9 = *(undefined4 *)(unaff_x19 + 0x10);
		//         fVar11 = *(float *)(unaff_x19 + 0x70);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar5 = func_0x00b9884c(uVar9,fVar12 + fVar10 + fVar11,0);
		//         fVar11 = *(float *)(unaff_x19 + 0x14);
		//         *(int *)(unaff_x19 + 0x10) = (int)uVar5;
		//         if (fVar11 == 0.0) {
		//           iVar2 = *(int *)(unaff_x19 + 0x30);
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           iVar3 = *(int *)(unaff_x19 + 100);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar4 = FUN_0071ccdc(lVar8);
		//           uVar5 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//           fVar11 = fVar12 + fVar10 + *(float *)(unaff_x19 + 0x74);
		//           *(uint *)(unaff_x19 + 0x30) = iVar3 + iVar2 + (uVar4 & 1);
		//           *(float *)(unaff_x19 + 0x14) = fVar11;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar9 = func_0x00b9884c(fVar11,uVar5,0);
		//         lVar8 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x14) = uVar9;
		//         if (lVar8 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar10 = (float)FUN_00717924(lVar8);
		//         if (fVar10 != 0.0) {
		//           lVar8 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar8 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar9 = FUN_00717924(lVar8);
		//           *(undefined4 *)(unaff_x19 + 0x10) = uVar9;
		//           *(undefined4 *)(unaff_x19 + 0x14) = uVar9;
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         return;
		//       }
		//       unaff_x22 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x26);
		//       if (unaff_x22 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*unaff_x22 + 0x1a8))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x1b0));
		//     } while ((char)unaff_x22[7] == '\0');
		//     uVar9 = (**(code **)(*unaff_x22 + 0x168))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x170));
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_w23 = func_0x00b98840(uVar9,unaff_w23,0);
		//     uVar7 = (**(code **)(*unaff_x22 + 0x178))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x180));
		//     unaff_w20 = func_0x00b98840(uVar7,unaff_w20,0);
		//     fVar10 = *(float *)(unaff_x22 + 2);
		//     iVar2 = (**(code **)(*unaff_x22 + 0x168))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x170));
		//     iVar3 = (**(code **)(*unaff_x22 + 0x178))(unaff_x22,*(undefined8 *)(*unaff_x22 + 0x180));
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x70);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     param_1 = func_0x00b9884c(fVar10 + (float)(iVar3 + iVar2),uVar9,0);
		//   } while( true );
		// }
	}

	// RVA: 0x71E0E0
	public Vector2 get_avatarMoveDirection() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$get_avatarMoveDirection @ 0x71E0E0
		// // UnityEngine_Vector2_o BasePlayerController__get_avatarMoveDirection (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071e0e0(void)
		//
		// {
		//   code *pcVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   uint uVar6;
		//   long *plVar7;
		//   ulong uVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   int in_w8;
		//   int in_w9;
		//   long unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long lVar11;
		//   ulong unaff_x24;
		//   undefined8 *unaff_x25;
		//   undefined8 *unaff_x26;
		//   long *unaff_x27;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   while( true ) {
		//     *(int *)(unaff_x19 + 100) = in_w9 + in_w8;
		//     uVar8 = func_0x00d03efc(&stack0x00000040,*unaff_x25);
		//     if ((uVar8 & 1) == 0) break;
		//     plVar7 = (long *)func_0x00d04030(&stack0x00000040,*unaff_x26);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*plVar7 + 0x1a8))(plVar7,*(undefined8 *)(*plVar7 + 0x1b0));
		//     if ((char)plVar7[7] != '\0') {
		//       pcVar1 = *(code **)(*plVar7 + 0x168);
		//       if ((unaff_x24 & 1) == 0) {
		//         uVar4 = (*pcVar1)(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//         if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         unaff_w21 = func_0x00b98840(uVar4,unaff_w21,0);
		//         uVar10 = (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//         unaff_w20 = func_0x00b98840(uVar10,unaff_w20,0);
		//       }
		//       else {
		//         unaff_w21 = (*pcVar1)(plVar7);
		//         unaff_w20 = (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//       }
		//       fVar13 = *(float *)(plVar7 + 2);
		//       iVar5 = (**(code **)(*plVar7 + 0x168))(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//       iVar3 = (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//       uVar4 = *(undefined4 *)(unaff_x19 + 0x70);
		//       if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = func_0x00b9884c(fVar13 + (float)(iVar3 + iVar5),uVar4,0);
		//       *(undefined4 *)(unaff_x19 + 0x70) = uVar4;
		//       fVar13 = *(float *)((long)plVar7 + 0x14);
		//       iVar5 = (**(code **)(*plVar7 + 0x168))(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//       iVar3 = (**(code **)(*plVar7 + 0x178))(plVar7,*(undefined8 *)(*plVar7 + 0x180));
		//       uVar4 = func_0x00b9884c(fVar13 + (float)(iVar3 + iVar5),*(undefined4 *)(unaff_x19 + 0x74),0);
		//       unaff_x24 = 0;
		//       *(undefined4 *)(unaff_x19 + 0x74) = uVar4;
		//     }
		//     in_w8 = *(int *)(unaff_x19 + 100);
		//     in_w9 = (int)plVar7[6];
		//   }
		//   func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//   *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - (float)(unaff_w21 + unaff_w20);
		//   *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - (float)(unaff_w21 + unaff_w20);
		//   lVar11 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar9 = FUN_00717aec();
		//   if ((lVar11 == lVar9) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//     fVar14 = 0.0;
		//     fVar13 = 0.0;
		//     *(int *)(unaff_x19 + 0x80) = unaff_w21;
		//     *(int *)(unaff_x19 + 0x84) = unaff_w20;
		//   }
		//   else {
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = FUN_0071e644(lVar11);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = func_0x00ba3b7c(lVar11,0);
		//     lVar11 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar11);
		//     }
		//     iVar5 = func_0x00b98858(uVar4,unaff_w21,0);
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = FUN_0071e644(lVar11);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar13 = (float)iVar5;
		//     uVar10 = func_0x00ba3be8(lVar11,0);
		//     iVar5 = func_0x00b98858(uVar10,unaff_w20,0);
		//     fVar14 = (float)iVar5;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar4 = *(undefined4 *)(unaff_x19 + 0x10);
		//   fVar12 = *(float *)(unaff_x19 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//   fVar12 = *(float *)(unaff_x19 + 0x14);
		//   *(int *)(unaff_x19 + 0x10) = (int)uVar8;
		//   if (fVar12 == 0.0) {
		//     iVar5 = *(int *)(unaff_x19 + 0x30);
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     iVar3 = *(int *)(unaff_x19 + 100);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071ccdc(lVar11);
		//     uVar8 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//     fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x74);
		//     *(uint *)(unaff_x19 + 0x30) = iVar3 + iVar5 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x14) = fVar12;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = func_0x00b9884c(fVar12,uVar8,0);
		//   lVar11 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar13 = (float)FUN_00717924(lVar11);
		//   if (fVar13 != 0.0) {
		//     lVar11 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar11 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00717924(lVar11);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E1B0
	public void PlayAnim(string anim, int layer = 0) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$PlayAnim @ 0x71E1B0
		// // void BasePlayerController__PlayAnim (BasePlayerController_o* __this, System_String_o* anim, int32_t layer, const MethodInfo* method);
		//
		// void FUN_0071e1b0(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   long lVar11;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   ulong unaff_x25;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   do {
		//     FUN_0051ea2c(0);
		//     do {
		//       (**(code **)(*unaff_x21 + 0x1a8))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1b0));
		//       if ((char)unaff_x21[7] == '\0') {
		//         *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) + *(float *)(unaff_x21 + 2);
		//         *(float *)(unaff_x19 + 0x74) =
		//              *(float *)(unaff_x19 + 0x74) + *(float *)((long)unaff_x21 + 0x14);
		//         *(int *)(unaff_x19 + 100) = (int)unaff_x21[6] + *(int *)(unaff_x19 + 100);
		//       }
		//       else {
		//         if ((unaff_x25 & 1) == 0) {
		//           iVar3 = (**(code **)(*unaff_x21 + 0x168))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x170));
		//           if (unaff_w20 <= iVar3) {
		//             unaff_w20 = (**(code **)(*unaff_x21 + 0x168))
		//                                   (unaff_x21,*(undefined8 *)(*unaff_x21 + 0x170));
		//           }
		//         }
		//         else {
		//           unaff_w20 = 0;
		//         }
		//         *(float *)(unaff_x19 + 0x70) =
		//              *(float *)(unaff_x19 + 0x70) +
		//              *(float *)(unaff_x21 + 2) + *(float *)(unaff_x19 + 0x54) + (float)unaff_w20;
		//         *(float *)(unaff_x19 + 0x74) =
		//              *(float *)(unaff_x19 + 0x74) +
		//              *(float *)((long)unaff_x21 + 0x14) + *(float *)(unaff_x19 + 0x54) + (float)unaff_w20;
		//         unaff_w20 = (**(code **)(*unaff_x21 + 0x178))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x180))
		//         ;
		//         unaff_x25 = 0;
		//         *(int *)(unaff_x19 + 100) = (int)unaff_x21[6] + *(int *)(unaff_x19 + 100);
		//       }
		//       uVar7 = func_0x00d03efc(&stack0x00000020,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//         lVar11 = *(long *)(unaff_x19 + 0x48);
		//         *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - *(float *)(unaff_x19 + 0x54);
		//         *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - *(float *)(unaff_x19 + 0x54);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         iVar3 = func_0x00e3bd78(lVar11,*unaff_x22);
		//         if (iVar3 == 0) {
		//           unaff_w20 = 0;
		//           uVar4 = 0;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x48);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           plVar8 = (long *)func_0x00e3be18(lVar11,0,*(undefined8 *)PTR_DAT_014462e0);
		//           if (plVar8 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar4 = (**(code **)(*plVar8 + 0x168))(plVar8,*(undefined8 *)(*plVar8 + 0x170));
		//         }
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         if ((lVar11 == lVar9) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//           fVar14 = 0.0;
		//           fVar13 = 0.0;
		//           *(undefined4 *)(unaff_x19 + 0x80) = uVar4;
		//           *(int *)(unaff_x19 + 0x84) = unaff_w20;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar5 = func_0x00ba3b7c(lVar11,0);
		//           lVar11 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar11);
		//           }
		//           iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar13 = (float)iVar3;
		//           uVar10 = func_0x00ba3be8(lVar11,0);
		//           iVar3 = func_0x00b98858(uVar10,unaff_w20,0);
		//           fVar14 = (float)iVar3;
		//         }
		//         puVar2 = PTR_DAT_01436900;
		//         uVar4 = *(undefined4 *)(unaff_x19 + 0x10);
		//         fVar12 = *(float *)(unaff_x19 + 0x70);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar7 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//         fVar12 = *(float *)(unaff_x19 + 0x14);
		//         *(int *)(unaff_x19 + 0x10) = (int)uVar7;
		//         if (fVar12 == 0.0) {
		//           iVar3 = *(int *)(unaff_x19 + 0x30);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           iVar1 = *(int *)(unaff_x19 + 100);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar6 = FUN_0071ccdc(lVar11);
		//           uVar7 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//           fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x74);
		//           *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar3 + (uVar6 & 1);
		//           *(float *)(unaff_x19 + 0x14) = fVar12;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = func_0x00b9884c(fVar12,uVar7,0);
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar13 = (float)FUN_00717924(lVar11);
		//         if (fVar13 != 0.0) {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar4 = FUN_00717924(lVar11);
		//           *(undefined4 *)(unaff_x19 + 0x10) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         return;
		//       }
		//       unaff_x21 = (long *)func_0x00d04030(&stack0x00000020,*unaff_x24);
		//     } while (unaff_x21 != (long *)0x0);
		//   } while( true );
		// }
	}

	// RVA: 0x71E1F8
	public bool IsCurrentAnim(string[] anims) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$IsCurrentAnim @ 0x71E1F8
		// // bool BasePlayerController__IsCurrentAnim (BasePlayerController_o* __this, System_String_array* anims, const MethodInfo* method);
		//
		// void FUN_0071e1f8(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   int in_w8;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long lVar11;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   ulong unaff_x25;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   do {
		//     *(int *)(unaff_x19 + 100) = in_w8;
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000020,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//         lVar11 = *(long *)(unaff_x19 + 0x48);
		//         *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - *(float *)(unaff_x19 + 0x54);
		//         *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - *(float *)(unaff_x19 + 0x54);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         iVar3 = func_0x00e3bd78(lVar11,*unaff_x22);
		//         if (iVar3 == 0) {
		//           unaff_w20 = 0;
		//           uVar4 = 0;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x48);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           plVar8 = (long *)func_0x00e3be18(lVar11,0,*(undefined8 *)PTR_DAT_014462e0);
		//           if (plVar8 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar4 = (**(code **)(*plVar8 + 0x168))(plVar8,*(undefined8 *)(*plVar8 + 0x170));
		//         }
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         if ((lVar11 == lVar9) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//           fVar14 = 0.0;
		//           fVar13 = 0.0;
		//           *(undefined4 *)(unaff_x19 + 0x80) = uVar4;
		//           *(int *)(unaff_x19 + 0x84) = unaff_w20;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar5 = func_0x00ba3b7c(lVar11,0);
		//           lVar11 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar11);
		//           }
		//           iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar13 = (float)iVar3;
		//           uVar10 = func_0x00ba3be8(lVar11,0);
		//           iVar3 = func_0x00b98858(uVar10,unaff_w20,0);
		//           fVar14 = (float)iVar3;
		//         }
		//         puVar2 = PTR_DAT_01436900;
		//         uVar4 = *(undefined4 *)(unaff_x19 + 0x10);
		//         fVar12 = *(float *)(unaff_x19 + 0x70);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar7 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//         fVar12 = *(float *)(unaff_x19 + 0x14);
		//         *(int *)(unaff_x19 + 0x10) = (int)uVar7;
		//         if (fVar12 == 0.0) {
		//           iVar3 = *(int *)(unaff_x19 + 0x30);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           iVar1 = *(int *)(unaff_x19 + 100);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar6 = FUN_0071ccdc(lVar11);
		//           uVar7 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//           fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x74);
		//           *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar3 + (uVar6 & 1);
		//           *(float *)(unaff_x19 + 0x14) = fVar12;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = func_0x00b9884c(fVar12,uVar7,0);
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar13 = (float)FUN_00717924(lVar11);
		//         if (fVar13 != 0.0) {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar4 = FUN_00717924(lVar11);
		//           *(undefined4 *)(unaff_x19 + 0x10) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         return;
		//       }
		//       plVar8 = (long *)func_0x00d04030(&stack0x00000020,*unaff_x24);
		//       if (plVar8 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*plVar8 + 0x1a8))(plVar8,*(undefined8 *)(*plVar8 + 0x1b0));
		//       if ((char)plVar8[7] == '\0') break;
		//       if ((unaff_x25 & 1) == 0) {
		//         iVar3 = (**(code **)(*plVar8 + 0x168))(plVar8,*(undefined8 *)(*plVar8 + 0x170));
		//         if (unaff_w20 <= iVar3) {
		//           unaff_w20 = (**(code **)(*plVar8 + 0x168))(plVar8,*(undefined8 *)(*plVar8 + 0x170));
		//         }
		//       }
		//       else {
		//         unaff_w20 = 0;
		//       }
		//       *(float *)(unaff_x19 + 0x70) =
		//            *(float *)(unaff_x19 + 0x70) +
		//            *(float *)(plVar8 + 2) + *(float *)(unaff_x19 + 0x54) + (float)unaff_w20;
		//       *(float *)(unaff_x19 + 0x74) =
		//            *(float *)(unaff_x19 + 0x74) +
		//            *(float *)((long)plVar8 + 0x14) + *(float *)(unaff_x19 + 0x54) + (float)unaff_w20;
		//       unaff_w20 = (**(code **)(*plVar8 + 0x178))(plVar8,*(undefined8 *)(*plVar8 + 0x180));
		//       unaff_x25 = 0;
		//       *(int *)(unaff_x19 + 100) = (int)plVar8[6] + *(int *)(unaff_x19 + 100);
		//     }
		//     *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) + *(float *)(plVar8 + 2);
		//     *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) + *(float *)((long)plVar8 + 0x14);
		//     in_w8 = (int)plVar8[6] + *(int *)(unaff_x19 + 100);
		//   } while( true );
		// }
	}

	// RVA: 0x71E208
	public bool IsCurrentAnim(int layer, string[] anims) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$IsCurrentAnim @ 0x71E208
		// // bool BasePlayerController__IsCurrentAnim (BasePlayerController_o* __this, int32_t layer, System_String_array* anims, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0071e204) */
		//
		// void FUN_0071e208(int param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   ulong uVar7;
		//   long *plVar8;
		//   long lVar9;
		//   undefined8 uVar10;
		//   long unaff_x19;
		//   long *unaff_x21;
		//   long lVar11;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   do {
		//     *(float *)(unaff_x19 + 0x70) =
		//          *(float *)(unaff_x19 + 0x70) +
		//          *(float *)(unaff_x21 + 2) + *(float *)(unaff_x19 + 0x54) + (float)param_1;
		//     *(float *)(unaff_x19 + 0x74) =
		//          *(float *)(unaff_x19 + 0x74) +
		//          *(float *)((long)unaff_x21 + 0x14) + *(float *)(unaff_x19 + 0x54) + (float)param_1;
		//     param_1 = (**(code **)(*unaff_x21 + 0x178))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x180));
		//     *(int *)(unaff_x19 + 100) = (int)unaff_x21[6] + *(int *)(unaff_x19 + 100);
		//     while( true ) {
		//       uVar7 = func_0x00d03efc(&stack0x00000020,*unaff_x23);
		//       if ((uVar7 & 1) == 0) {
		//         func_0x00d03ef8(&stack0x00000020,*(undefined8 *)PTR_DAT_014231e8);
		//         lVar11 = *(long *)(unaff_x19 + 0x48);
		//         *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - *(float *)(unaff_x19 + 0x54);
		//         *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - *(float *)(unaff_x19 + 0x54);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         iVar3 = func_0x00e3bd78(lVar11,*unaff_x22);
		//         if (iVar3 == 0) {
		//           param_1 = 0;
		//           uVar4 = 0;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x48);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           plVar8 = (long *)func_0x00e3be18(lVar11,0,*(undefined8 *)PTR_DAT_014462e0);
		//           if (plVar8 == (long *)0x0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar4 = (**(code **)(*plVar8 + 0x168))(plVar8,*(undefined8 *)(*plVar8 + 0x170));
		//         }
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         if ((lVar11 == lVar9) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//           fVar14 = 0.0;
		//           fVar13 = 0.0;
		//           *(undefined4 *)(unaff_x19 + 0x80) = uVar4;
		//           *(int *)(unaff_x19 + 0x84) = param_1;
		//         }
		//         else {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           uVar5 = func_0x00ba3b7c(lVar11,0);
		//           lVar11 = *(long *)PTR_DAT_01436900;
		//           if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//             FUN_005013d0(lVar11);
		//           }
		//           iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_0071e644(lVar11);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           fVar13 = (float)iVar3;
		//           uVar10 = func_0x00ba3be8(lVar11,0);
		//           iVar3 = func_0x00b98858(uVar10,param_1,0);
		//           fVar14 = (float)iVar3;
		//         }
		//         puVar2 = PTR_DAT_01436900;
		//         uVar4 = *(undefined4 *)(unaff_x19 + 0x10);
		//         fVar12 = *(float *)(unaff_x19 + 0x70);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar7 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//         fVar12 = *(float *)(unaff_x19 + 0x14);
		//         *(int *)(unaff_x19 + 0x10) = (int)uVar7;
		//         if (fVar12 == 0.0) {
		//           iVar3 = *(int *)(unaff_x19 + 0x30);
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           iVar1 = *(int *)(unaff_x19 + 100);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar6 = FUN_0071ccdc(lVar11);
		//           uVar7 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//           fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x74);
		//           *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar3 + (uVar6 & 1);
		//           *(float *)(unaff_x19 + 0x14) = fVar12;
		//         }
		//         else {
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar4 = func_0x00b9884c(fVar12,uVar7,0);
		//         lVar11 = *(long *)(unaff_x19 + 0x40);
		//         *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar13 = (float)FUN_00717924(lVar11);
		//         if (fVar13 != 0.0) {
		//           lVar11 = *(long *)(unaff_x19 + 0x40);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar4 = FUN_00717924(lVar11);
		//           *(undefined4 *)(unaff_x19 + 0x10) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//           *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//         }
		//         return;
		//       }
		//       unaff_x21 = (long *)func_0x00d04030(&stack0x00000020,*unaff_x24);
		//       if (unaff_x21 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       (**(code **)(*unaff_x21 + 0x1a8))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1b0));
		//       if ((char)unaff_x21[7] != '\0') break;
		//       *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) + *(float *)(unaff_x21 + 2);
		//       *(float *)(unaff_x19 + 0x74) =
		//            *(float *)(unaff_x19 + 0x74) + *(float *)((long)unaff_x21 + 0x14);
		//       *(int *)(unaff_x19 + 100) = (int)unaff_x21[6] + *(int *)(unaff_x19 + 100);
		//     }
		//     iVar3 = (**(code **)(*unaff_x21 + 0x168))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x170));
		//     if (param_1 <= iVar3) {
		//       param_1 = (**(code **)(*unaff_x21 + 0x168))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x170));
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x71E2DC
	public bool AnimIsPlaying(string anim, int layer = 0) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$AnimIsPlaying @ 0x71E2DC
		// // bool BasePlayerController__AnimIsPlaying (BasePlayerController_o* __this, System_String_o* anim, int32_t layer, const MethodInfo* method);
		//
		// void FUN_0071e2dc(undefined8 param_1,int param_2)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long *plVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   long unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   long lVar9;
		//   ulong uVar10;
		//   float fVar11;
		//   float fVar12;
		//   float fVar13;
		//
		//   if (param_2 == 1) {
		//     plVar6 = (long *)__cxa_begin_catch();
		//     lVar9 = *plVar6;
		//     __cxa_end_catch();
		//     func_0x00d03ef8(&stack0x00000040,*(undefined8 *)PTR_DAT_014231e8);
		//     if (lVar9 != 0) {
		//       FUN_0051e99c(lVar9,0,0);
		//     }
		//     *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - (float)(unaff_w21 + unaff_w20);
		//     *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - (float)(unaff_w21 + unaff_w20);
		//     lVar9 = *(long *)(unaff_x19 + 0x40);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar7 = FUN_00717aec();
		//     if ((lVar9 == lVar7) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//       fVar13 = 0.0;
		//       fVar12 = 0.0;
		//       *(int *)(unaff_x19 + 0x80) = unaff_w21;
		//       *(int *)(unaff_x19 + 0x84) = unaff_w20;
		//     }
		//     else {
		//       lVar9 = *(long *)(unaff_x19 + 0x40);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar9 = FUN_0071e644(lVar9);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       uVar3 = func_0x00ba3b7c(lVar9,0);
		//       lVar9 = *(long *)PTR_DAT_01436900;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar9);
		//       }
		//       iVar4 = func_0x00b98858(uVar3,unaff_w21,0);
		//       lVar9 = *(long *)(unaff_x19 + 0x40);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar9 = FUN_0071e644(lVar9);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       fVar12 = (float)iVar4;
		//       uVar8 = func_0x00ba3be8(lVar9,0);
		//       iVar4 = func_0x00b98858(uVar8,unaff_w20,0);
		//       fVar13 = (float)iVar4;
		//     }
		//     puVar2 = PTR_DAT_01436900;
		//     uVar3 = *(undefined4 *)(unaff_x19 + 0x10);
		//     fVar11 = *(float *)(unaff_x19 + 0x70);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar10 = func_0x00b9884c(uVar3,fVar13 + fVar12 + fVar11,0);
		//     fVar11 = *(float *)(unaff_x19 + 0x14);
		//     *(int *)(unaff_x19 + 0x10) = (int)uVar10;
		//     if (fVar11 == 0.0) {
		//       iVar4 = *(int *)(unaff_x19 + 0x30);
		//       lVar9 = *(long *)(unaff_x19 + 0x40);
		//       iVar1 = *(int *)(unaff_x19 + 100);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_0071ccdc(lVar9);
		//       uVar10 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//       fVar11 = fVar13 + fVar12 + *(float *)(unaff_x19 + 0x74);
		//       *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar4 + (uVar5 & 1);
		//       *(float *)(unaff_x19 + 0x14) = fVar11;
		//     }
		//     else {
		//       *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     }
		//     if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = func_0x00b9884c(fVar11,uVar10,0);
		//     lVar9 = *(long *)(unaff_x19 + 0x40);
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar12 = (float)FUN_00717924(lVar9);
		//     if (fVar12 != 0.0) {
		//       lVar9 = *(long *)(unaff_x19 + 0x40);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_00717924(lVar9);
		//       *(undefined4 *)(unaff_x19 + 0x10) = uVar3;
		//       *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//       *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     }
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x71E384
	public void AnimSetTrigger(string param) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$AnimSetTrigger @ 0x71E384
		// // void BasePlayerController__AnimSetTrigger (BasePlayerController_o* __this, System_String_o* param, const MethodInfo* method);
		//
		// void FUN_0071e384(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   long *plVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar10;
		//   undefined8 *unaff_x22;
		//   ulong uVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   FUN_0051e99c(param_1,0,0);
		//   lVar10 = *(long *)(unaff_x19 + 0x48);
		//   *(float *)(unaff_x19 + 0x70) = *(float *)(unaff_x19 + 0x70) - *(float *)(unaff_x19 + 0x54);
		//   *(float *)(unaff_x19 + 0x74) = *(float *)(unaff_x19 + 0x74) - *(float *)(unaff_x19 + 0x54);
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar3 = func_0x00e3bd78(lVar10,*unaff_x22);
		//   if (iVar3 == 0) {
		//     unaff_w20 = 0;
		//     uVar4 = 0;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = (long *)func_0x00e3be18(lVar10,0,*(undefined8 *)PTR_DAT_014462e0);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = (**(code **)(*plVar7 + 0x168))(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//   }
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar8 = FUN_00717aec();
		//   if ((lVar10 == lVar8) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//     fVar14 = 0.0;
		//     fVar13 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x80) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x84) = unaff_w20;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar5 = func_0x00ba3b7c(lVar10,0);
		//     lVar10 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar13 = (float)iVar3;
		//     uVar9 = func_0x00ba3be8(lVar10,0);
		//     iVar3 = func_0x00b98858(uVar9,unaff_w20,0);
		//     fVar14 = (float)iVar3;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar4 = *(undefined4 *)(unaff_x19 + 0x10);
		//   fVar12 = *(float *)(unaff_x19 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//   fVar12 = *(float *)(unaff_x19 + 0x14);
		//   *(int *)(unaff_x19 + 0x10) = (int)uVar11;
		//   if (fVar12 == 0.0) {
		//     iVar3 = *(int *)(unaff_x19 + 0x30);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 100);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071ccdc(lVar10);
		//     uVar11 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//     fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x74);
		//     *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar3 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x14) = fVar12;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = func_0x00b9884c(fVar12,uVar11,0);
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar13 = (float)FUN_00717924(lVar10);
		//   if (fVar13 != 0.0) {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00717924(lVar10);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E3BC
	public void AnimSetBool(string param, bool value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$AnimSetBool @ 0x71E3BC
		// // void BasePlayerController__AnimSetBool (BasePlayerController_o* __this, System_String_o* param, bool value, const MethodInfo* method);
		//
		// void FUN_0071e3bc(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   int iVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   uint uVar6;
		//   long *plVar7;
		//   long lVar8;
		//   undefined8 uVar9;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar10;
		//   ulong uVar11;
		//   float fVar12;
		//   float fVar13;
		//   float fVar14;
		//
		//   iVar3 = func_0x00e3bd78();
		//   if (iVar3 == 0) {
		//     unaff_w20 = 0;
		//     uVar4 = 0;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x48);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     plVar7 = (long *)func_0x00e3be18(lVar10,0,*(undefined8 *)PTR_DAT_014462e0);
		//     if (plVar7 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = (**(code **)(*plVar7 + 0x168))(plVar7,*(undefined8 *)(*plVar7 + 0x170));
		//   }
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar8 = FUN_00717aec();
		//   if ((lVar10 == lVar8) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//     fVar14 = 0.0;
		//     fVar13 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x80) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x84) = unaff_w20;
		//   }
		//   else {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar5 = func_0x00ba3b7c(lVar10,0);
		//     lVar10 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar10 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar10 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar10);
		//     }
		//     iVar3 = func_0x00b98858(uVar5,uVar4,0);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar10 = FUN_0071e644(lVar10);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar13 = (float)iVar3;
		//     uVar9 = func_0x00ba3be8(lVar10,0);
		//     iVar3 = func_0x00b98858(uVar9,unaff_w20,0);
		//     fVar14 = (float)iVar3;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar4 = *(undefined4 *)(unaff_x19 + 0x10);
		//   fVar12 = *(float *)(unaff_x19 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = func_0x00b9884c(uVar4,fVar14 + fVar13 + fVar12,0);
		//   fVar12 = *(float *)(unaff_x19 + 0x14);
		//   *(int *)(unaff_x19 + 0x10) = (int)uVar11;
		//   if (fVar12 == 0.0) {
		//     iVar3 = *(int *)(unaff_x19 + 0x30);
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 100);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071ccdc(lVar10);
		//     uVar11 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//     fVar12 = fVar14 + fVar13 + *(float *)(unaff_x19 + 0x74);
		//     *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar3 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x14) = fVar12;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = func_0x00b9884c(fVar12,uVar11,0);
		//   lVar10 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//   if (lVar10 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar13 = (float)FUN_00717924(lVar10);
		//   if (fVar13 != 0.0) {
		//     lVar10 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar10 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = FUN_00717924(lVar10);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar4;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E404
	public bool AnimGetBool(string param) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$AnimGetBool @ 0x71E404
		// // bool BasePlayerController__AnimGetBool (BasePlayerController_o* __this, System_String_o* param, const MethodInfo* method);
		//
		// void FUN_0071e404(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   uint uVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   code *in_x9;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long lVar9;
		//   ulong uVar10;
		//   float fVar11;
		//   float fVar12;
		//   float fVar13;
		//
		//   uVar3 = (*in_x9)();
		//   lVar9 = *(long *)(unaff_x19 + 0x40);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar7 = FUN_00717aec();
		//   if ((lVar9 == lVar7) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//     fVar13 = 0.0;
		//     fVar12 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x80) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x84) = unaff_w20;
		//   }
		//   else {
		//     lVar9 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644(lVar9);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar4 = func_0x00ba3b7c(lVar9,0);
		//     lVar9 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar9);
		//     }
		//     iVar5 = func_0x00b98858(uVar4,uVar3,0);
		//     lVar9 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar9 = FUN_0071e644(lVar9);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar12 = (float)iVar5;
		//     uVar8 = func_0x00ba3be8(lVar9,0);
		//     iVar5 = func_0x00b98858(uVar8,unaff_w20,0);
		//     fVar13 = (float)iVar5;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x10);
		//   fVar11 = *(float *)(unaff_x19 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = func_0x00b9884c(uVar3,fVar13 + fVar12 + fVar11,0);
		//   fVar11 = *(float *)(unaff_x19 + 0x14);
		//   *(int *)(unaff_x19 + 0x10) = (int)uVar10;
		//   if (fVar11 == 0.0) {
		//     iVar5 = *(int *)(unaff_x19 + 0x30);
		//     lVar9 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 100);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = FUN_0071ccdc(lVar9);
		//     uVar10 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//     fVar11 = fVar13 + fVar12 + *(float *)(unaff_x19 + 0x74);
		//     *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar5 + (uVar6 & 1);
		//     *(float *)(unaff_x19 + 0x14) = fVar11;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b9884c(fVar11,uVar10,0);
		//   lVar9 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar12 = (float)FUN_00717924(lVar9);
		//   if (fVar12 != 0.0) {
		//     lVar9 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar9 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00717924(lVar9);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x71E43C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] BasePlayerController$$.ctor @ 0x71E43C
		// // void BasePlayerController___ctor (BasePlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_0071e43c(void)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   undefined4 unaff_w21;
		//   long unaff_x22;
		//   ulong uVar8;
		//   float fVar9;
		//   float fVar10;
		//   float fVar11;
		//
		//   lVar6 = FUN_00717aec();
		//   if ((unaff_x22 == lVar6) && (*(char *)(unaff_x19 + 0x6c) == '\0')) {
		//     fVar11 = 0.0;
		//     fVar10 = 0.0;
		//     *(undefined4 *)(unaff_x19 + 0x80) = unaff_w21;
		//     *(undefined4 *)(unaff_x19 + 0x84) = unaff_w20;
		//   }
		//   else {
		//     lVar6 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = FUN_0071e644(lVar6);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar3 = func_0x00ba3b7c(lVar6,0);
		//     lVar6 = *(long *)PTR_DAT_01436900;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar6);
		//     }
		//     iVar4 = func_0x00b98858(uVar3,unaff_w21,0);
		//     lVar6 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = FUN_0071e644(lVar6);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     fVar10 = (float)iVar4;
		//     uVar7 = func_0x00ba3be8(lVar6,0);
		//     iVar4 = func_0x00b98858(uVar7,unaff_w20,0);
		//     fVar11 = (float)iVar4;
		//   }
		//   puVar2 = PTR_DAT_01436900;
		//   uVar3 = *(undefined4 *)(unaff_x19 + 0x10);
		//   fVar9 = *(float *)(unaff_x19 + 0x70);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = func_0x00b9884c(uVar3,fVar11 + fVar10 + fVar9,0);
		//   fVar9 = *(float *)(unaff_x19 + 0x14);
		//   *(int *)(unaff_x19 + 0x10) = (int)uVar8;
		//   if (fVar9 == 0.0) {
		//     iVar4 = *(int *)(unaff_x19 + 0x30);
		//     lVar6 = *(long *)(unaff_x19 + 0x40);
		//     iVar1 = *(int *)(unaff_x19 + 100);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_0071ccdc(lVar6);
		//     uVar8 = (ulong)*(uint *)(unaff_x19 + 0x10);
		//     fVar9 = fVar11 + fVar10 + *(float *)(unaff_x19 + 0x74);
		//     *(uint *)(unaff_x19 + 0x30) = iVar1 + iVar4 + (uVar5 & 1);
		//     *(float *)(unaff_x19 + 0x14) = fVar9;
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   if (((*(byte *)(*(long *)puVar2 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b9884c(fVar9,uVar8,0);
		//   lVar6 = *(long *)(unaff_x19 + 0x40);
		//   *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar10 = (float)FUN_00717924(lVar6);
		//   if (fVar10 != 0.0) {
		//     lVar6 = *(long *)(unaff_x19 + 0x40);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00717924(lVar6);
		//     *(undefined4 *)(unaff_x19 + 0x10) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x14) = uVar3;
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//   }
		//   return;
		// }
	}
}
