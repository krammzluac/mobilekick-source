// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3872 | Namespace: (global) | Type: PlayerController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class PlayerController : BasePlayerController
{
	// Fields
	public static PlayerController current; // 0x0
	public bool isWallPlayer; // 0x168
	public bool isDefencePlayer; // 0x169
	[HideInInspector]
	public Vector2 playerLPoint; // 0x16C
	[HideInInspector]
	public Vector2 playerRPoint; // 0x174
	private float _animDuration; // 0x17C
	private Vector2 _lastTarget; // 0x180
	private List<Vector2> _points; // 0x188
	public Vector2 inputDirection; // 0x190
	private bool _attackOk; // 0x198
	private bool _isReady; // 0x199
	private Vector3 _shotTarget; // 0x19C
	private ShootoutInfo _info; // 0x1A8
	private float _collisionTime; // 0x1C0
	private bool _savedTriggerOk; // 0x1C4

	// Methods

	// RVA: 0x9F7448
	public static void SetCurrent(PlayerController controller) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$SetCurrent @ 0x9F7448
		// // void PlayerController__SetCurrent (PlayerController_o* controller, const MethodInfo* method);
		//
		// void FUN_009f7448(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0051f818();
		//   FUN_0051e99c(uVar1,0,0);
		//   func_0x005fd748(&stack0x00000018);
		//   func_0x009f9860(0);
		//   return;
		// }
	}

	// RVA: 0x9F75B0
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$Awake @ 0x9F75B0
		// // void PlayerController__Awake (PlayerController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x009f78fc) */
		// /* WARNING: Removing unreachable block (ram,0x009f79d0) */
		//
		// void FUN_009f75b0(long param_1)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 *puVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   int *unaff_x20;
		//   long lVar8;
		//   undefined4 unaff_w21;
		//   long lVar9;
		//   undefined8 *unaff_x24;
		//   ulong unaff_x25;
		//   ulong unaff_x27;
		//   uint uVar10;
		//   undefined8 unaff_x28;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long unaff_x29;
		//   undefined1 auVar13 [16];
		//
		//   if (param_1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   *(undefined8 *)(unaff_x29 + -0xb0) = unaff_x28;
		//   lVar9 = *(long *)(param_1 + 0x20);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   auVar13 = FUN_0067dbd8(lVar9,0);
		//   *(undefined1 (*) [16])(unaff_x29 + -0x60) = auVar13;
		//   uVar1 = func_0x009f7cd8(unaff_w21);
		//   lVar9 = func_0x009f7e24(unaff_w21);
		//   uVar1 = uVar1 & 0xffffffff | lVar9 << 0x20;
		//   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01421cd8);
		//   puVar6 = *(undefined8 **)PTR_DAT_0144ea70;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar9 + 0x20) = 0;
		//   *(undefined8 **)(lVar9 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar9 + 0x10) = uVar7;
		//   lVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01426858);
		//   puVar6 = *(undefined8 **)PTR_DAT_0145b090;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar2 + 0x20) = 0;
		//   *(undefined8 **)(lVar2 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar2 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   *(undefined8 *)(unaff_x29 + -0xa8) = uVar7;
		//   if ((unaff_x27 & 1) != 0) {
		//     func_0x009f7f70();
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x58);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x68);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_00685d28(lVar3,uVar7,unaff_x29 + -0x60,0);
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x30);
		//     uVar11 = *(undefined8 *)(unaff_x29 + -0x70);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_0067ea08(lVar3,uVar11,unaff_x29 + -0x60,0);
		//     FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                  *(undefined8 *)PTR_DAT_01434958,0x50,0);
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0xa0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(long *)(unaff_x29 + -0x88) = lVar2;
		//     *(long *)(unaff_x29 + -0x80) = lVar9;
		//     *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(unaff_x29 + -0xa8);
		//     uVar7 = FUN_00680750(lVar3,uVar1,unaff_x29 + -0x88,uVar7,uVar11,unaff_x29 + -0x60,0);
		//     *unaff_x24 = uVar7;
		//     if ((unaff_x25 & 1) == 0) {
		//       uVar10 = 0;
		// code_r0x009f7930:
		//       unaff_x20[uVar10] = 0x23a;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x68);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00685418(lVar3,unaff_x29 + -0x60,0);
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x58);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00685d28(lVar3,uVar7,unaff_x29 + -0x60,0);
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0xb0);
		//       uVar12 = *unaff_x24;
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00682cd8(lVar3,uVar12,uVar11,unaff_x29 + -0x60,0);
		//       *unaff_x20 = 0x23a;
		//       if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x88);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_006858a8(lVar3,uVar7,0);
		//       if (*unaff_x20 != 0x23a) {
		//         uVar10 = 1;
		//         goto code_r0x009f7930;
		//       }
		//       uVar10 = 0;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x88);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x68);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_006858a8(lVar3,uVar7,0);
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x48);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x70);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0067e588(lVar3,uVar7,0);
		//     if ((uVar10 != 0xffffffff) && (unaff_x20[(int)uVar10] == 0x23a)) goto code_r0x009f7b58;
		//   }
		//   plVar4 = (long *)func_0x00c4f1f8(0);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = (**(code **)(*plVar4 + 0x228))
		//                     (plVar4,*(undefined8 *)(unaff_x29 + -0xb0),*(undefined8 *)(*plVar4 + 0x230));
		//   if (lVar3 == 0) {
		//     lVar8 = 0;
		//   }
		//   else {
		//     lVar8 = 0;
		//     if (*(int *)(lVar3 + 0x18) != 0) {
		//       lVar8 = lVar3 + 0x20;
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_0067c780(0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar5 = *(long *)(lVar5 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = FUN_0093f278(*(undefined4 *)(lVar3 + 0x18),0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long *)(unaff_x29 + -0xa0) = lVar2;
		//   *(long *)(unaff_x29 + -0x98) = lVar9;
		//   *(undefined8 *)(unaff_x29 + -0x90) = *(undefined8 *)(unaff_x29 + -0xa8);
		//   uVar7 = FUN_0067ffe0(lVar5,uVar1,unaff_x29 + -0xa0,lVar8,uVar7,unaff_x29 + -0x60,0);
		//   *unaff_x24 = uVar7;
		//   lVar9 = FUN_0067c780(0);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(lVar9 + 0xb8);
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429048);
		//   puVar6 = *(undefined8 **)PTR_DAT_014209d8;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar9 + 0x20) = 0;
		//   *(undefined8 **)(lVar9 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar9 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00683234(lVar2,uVar11,lVar9,uVar7,unaff_x29 + -0x60,0);
		// code_r0x009f7b58:
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar9 = FUN_0067c780(0);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(lVar9 + 200);
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c098);
		//   puVar6 = *(undefined8 **)PTR_DAT_01421470;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar9 + 0x20) = 0;
		//   *(undefined8 **)(lVar9 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar9 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00684208(lVar2,uVar11,lVar9,uVar7,unaff_x29 + -0x60,0);
		//   FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                *(undefined8 *)PTR_DAT_01458df0,0x50,0);
		//   *(undefined1 *)(unaff_x19 + 0x89) = 1;
		//   return;
		// }
	}

	// RVA: 0x9F75BC
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$Start @ 0x9F75BC
		// // void PlayerController__Start (PlayerController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x009f78fc) */
		// /* WARNING: Removing unreachable block (ram,0x009f79d0) */
		//
		// void FUN_009f75bc(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 *puVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   int *unaff_x20;
		//   long lVar8;
		//   undefined4 unaff_w21;
		//   long unaff_x22;
		//   long lVar9;
		//   undefined8 *unaff_x24;
		//   ulong unaff_x25;
		//   ulong unaff_x27;
		//   uint uVar10;
		//   undefined8 unaff_x28;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long unaff_x29;
		//   undefined1 auVar13 [16];
		//
		//   *(undefined8 *)(unaff_x29 + -0xb0) = unaff_x28;
		//   lVar9 = *(long *)(unaff_x22 + 0x20);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   auVar13 = FUN_0067dbd8(lVar9,0);
		//   *(undefined1 (*) [16])(unaff_x29 + -0x60) = auVar13;
		//   uVar1 = func_0x009f7cd8(unaff_w21);
		//   lVar9 = func_0x009f7e24(unaff_w21);
		//   uVar1 = uVar1 & 0xffffffff | lVar9 << 0x20;
		//   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01421cd8);
		//   puVar6 = *(undefined8 **)PTR_DAT_0144ea70;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar9 + 0x20) = 0;
		//   *(undefined8 **)(lVar9 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar9 + 0x10) = uVar7;
		//   lVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01426858);
		//   puVar6 = *(undefined8 **)PTR_DAT_0145b090;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar2 + 0x20) = 0;
		//   *(undefined8 **)(lVar2 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar2 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   *(undefined8 *)(unaff_x29 + -0xa8) = uVar7;
		//   if ((unaff_x27 & 1) != 0) {
		//     func_0x009f7f70();
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x58);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x68);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_00685d28(lVar3,uVar7,unaff_x29 + -0x60,0);
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x30);
		//     uVar11 = *(undefined8 *)(unaff_x29 + -0x70);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_0067ea08(lVar3,uVar11,unaff_x29 + -0x60,0);
		//     FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                  *(undefined8 *)PTR_DAT_01434958,0x50,0);
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0xa0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(long *)(unaff_x29 + -0x88) = lVar2;
		//     *(long *)(unaff_x29 + -0x80) = lVar9;
		//     *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(unaff_x29 + -0xa8);
		//     uVar7 = FUN_00680750(lVar3,uVar1,unaff_x29 + -0x88,uVar7,uVar11,unaff_x29 + -0x60,0);
		//     *unaff_x24 = uVar7;
		//     if ((unaff_x25 & 1) == 0) {
		//       uVar10 = 0;
		// code_r0x009f7930:
		//       unaff_x20[uVar10] = 0x23a;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x68);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00685418(lVar3,unaff_x29 + -0x60,0);
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x58);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = FUN_00685d28(lVar3,uVar7,unaff_x29 + -0x60,0);
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0xb0);
		//       uVar12 = *unaff_x24;
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00682cd8(lVar3,uVar12,uVar11,unaff_x29 + -0x60,0);
		//       *unaff_x20 = 0x23a;
		//       if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar3 = FUN_0067c780(0);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x88);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_006858a8(lVar3,uVar7,0);
		//       if (*unaff_x20 != 0x23a) {
		//         uVar10 = 1;
		//         goto code_r0x009f7930;
		//       }
		//       uVar10 = 0;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x88);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x68);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_006858a8(lVar3,uVar7,0);
		//     lVar3 = FUN_0067c780(0);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x48);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x70);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0067e588(lVar3,uVar7,0);
		//     if ((uVar10 != 0xffffffff) && (unaff_x20[(int)uVar10] == 0x23a)) goto code_r0x009f7b58;
		//   }
		//   plVar4 = (long *)func_0x00c4f1f8(0);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = (**(code **)(*plVar4 + 0x228))
		//                     (plVar4,*(undefined8 *)(unaff_x29 + -0xb0),*(undefined8 *)(*plVar4 + 0x230));
		//   if (lVar3 == 0) {
		//     lVar8 = 0;
		//   }
		//   else {
		//     lVar8 = 0;
		//     if (*(int *)(lVar3 + 0x18) != 0) {
		//       lVar8 = lVar3 + 0x20;
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_0067c780(0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar5 = *(long *)(lVar5 + 0xa8);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = FUN_0093f278(*(undefined4 *)(lVar3 + 0x18),0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long *)(unaff_x29 + -0xa0) = lVar2;
		//   *(long *)(unaff_x29 + -0x98) = lVar9;
		//   *(undefined8 *)(unaff_x29 + -0x90) = *(undefined8 *)(unaff_x29 + -0xa8);
		//   uVar7 = FUN_0067ffe0(lVar5,uVar1,unaff_x29 + -0xa0,lVar8,uVar7,unaff_x29 + -0x60,0);
		//   *unaff_x24 = uVar7;
		//   lVar9 = FUN_0067c780(0);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(lVar9 + 0xb8);
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429048);
		//   puVar6 = *(undefined8 **)PTR_DAT_014209d8;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar9 + 0x20) = 0;
		//   *(undefined8 **)(lVar9 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar9 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00683234(lVar2,uVar11,lVar9,uVar7,unaff_x29 + -0x60,0);
		// code_r0x009f7b58:
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar9 = FUN_0067c780(0);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(lVar9 + 200);
		//   uVar11 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar9 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c098);
		//   puVar6 = *(undefined8 **)PTR_DAT_01421470;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar9 + 0x20) = 0;
		//   *(undefined8 **)(lVar9 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar9 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00684208(lVar2,uVar11,lVar9,uVar7,unaff_x29 + -0x60,0);
		//   FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                *(undefined8 *)PTR_DAT_01458df0,0x50,0);
		//   *(undefined1 *)(unaff_x19 + 0x89) = 1;
		//   return;
		// }
	}

	// RVA: 0x9F7628
	public void ResetState(Vector2 startPosition) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$ResetState @ 0x9F7628
		// // void PlayerController__ResetState (PlayerController_o* __this, UnityEngine_Vector2_o startPosition, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x009f78fc) */
		// /* WARNING: Removing unreachable block (ram,0x009f79d0) */
		//
		// void FUN_009f7628(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 *puVar6;
		//   undefined8 in_x9;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   int *unaff_x20;
		//   long unaff_x22;
		//   undefined8 *unaff_x24;
		//   ulong unaff_x25;
		//   ulong unaff_x27;
		//   uint uVar8;
		//   undefined8 uVar9;
		//   long unaff_x29;
		//
		//   *(undefined8 *)(unaff_x22 + 0x10) = in_x9;
		//   lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01426858);
		//   puVar6 = *(undefined8 **)PTR_DAT_0145b090;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar1 + 0x20) = 0;
		//   *(undefined8 **)(lVar1 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar1 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   *(undefined8 *)(unaff_x29 + -0xa8) = uVar7;
		//   if ((unaff_x27 & 1) != 0) {
		//     func_0x009f7f70();
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = FUN_0067c780(0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = *(long *)(lVar2 + 0x58);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x68);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00685d28(lVar2,uVar7,unaff_x29 + -0x60,0);
		//     lVar2 = FUN_0067c780(0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = *(long *)(lVar2 + 0x30);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x70);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0067ea08(lVar2,uVar7,unaff_x29 + -0x60,0);
		//     FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                  *(undefined8 *)PTR_DAT_01434958,0x50,0);
		//     lVar2 = FUN_0067c780(0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = *(long *)(lVar2 + 0xa0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(long *)(unaff_x29 + -0x88) = lVar1;
		//     *(long *)(unaff_x29 + -0x80) = unaff_x22;
		//     *(undefined8 *)(unaff_x29 + -0x78) = *(undefined8 *)(unaff_x29 + -0xa8);
		//     uVar7 = FUN_00680750(lVar2);
		//     *unaff_x24 = uVar7;
		//     if ((unaff_x25 & 1) == 0) {
		//       uVar8 = 0;
		// code_r0x009f7930:
		//       unaff_x20[uVar8] = 0x23a;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar2 = FUN_0067c780(0);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = *(long *)(lVar2 + 0x68);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = FUN_00685418(lVar2,unaff_x29 + -0x60,0);
		//       lVar2 = FUN_0067c780(0);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = *(long *)(lVar2 + 0x58);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_00685d28(lVar2,uVar7,unaff_x29 + -0x60,0);
		//       lVar2 = FUN_0067c780(0);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = *(long *)(lVar2 + 0xb0);
		//       uVar9 = *unaff_x24;
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00682cd8(lVar2,uVar9,uVar3,unaff_x29 + -0x60,0);
		//       *unaff_x20 = 0x23a;
		//       if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar2 = FUN_0067c780(0);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = *(long *)(lVar2 + 0x88);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_006858a8(lVar2,uVar7,0);
		//       if (*unaff_x20 != 0x23a) {
		//         uVar8 = 1;
		//         goto code_r0x009f7930;
		//       }
		//       uVar8 = 0;
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = FUN_0067c780(0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar2 = *(long *)(lVar2 + 0x88);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x68);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_006858a8(lVar2,uVar7,0);
		//     lVar2 = FUN_0067c780(0);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar2 = *(long *)(lVar2 + 0x48);
		//     uVar7 = *(undefined8 *)(unaff_x29 + -0x70);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0067e588(lVar2,uVar7,0);
		//     if ((uVar8 != 0xffffffff) && (unaff_x20[(int)uVar8] == 0x23a)) goto code_r0x009f7b58;
		//   }
		//   plVar4 = (long *)func_0x00c4f1f8(0);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = (**(code **)(*plVar4 + 0x228))
		//                     (plVar4,*(undefined8 *)(unaff_x29 + -0xb0),*(undefined8 *)(*plVar4 + 0x230));
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_0067c780(0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar5 = *(long *)(lVar5 + 0xa8);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0093f278(*(undefined4 *)(lVar2 + 0x18),0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(long *)(unaff_x29 + -0xa0) = lVar1;
		//   *(long *)(unaff_x29 + -0x98) = unaff_x22;
		//   *(undefined8 *)(unaff_x29 + -0x90) = *(undefined8 *)(unaff_x29 + -0xa8);
		//   uVar7 = FUN_0067ffe0(lVar5);
		//   *unaff_x24 = uVar7;
		//   lVar1 = FUN_0067c780(0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(lVar1 + 0xb8);
		//   uVar3 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429048);
		//   puVar6 = *(undefined8 **)PTR_DAT_014209d8;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar1 + 0x20) = 0;
		//   *(undefined8 **)(lVar1 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar1 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00683234(lVar2,uVar3,lVar1,uVar7,unaff_x29 + -0x60,0);
		// code_r0x009f7b58:
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_0067c780(0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = *(long *)(lVar1 + 200);
		//   uVar3 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c098);
		//   puVar6 = *(undefined8 **)PTR_DAT_01421470;
		//   uVar7 = *puVar6;
		//   *(undefined8 *)(lVar1 + 0x20) = 0;
		//   *(undefined8 **)(lVar1 + 0x28) = puVar6;
		//   *(undefined8 *)(lVar1 + 0x10) = uVar7;
		//   uVar7 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar7 = FUN_0093f290(uVar7,0);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00684208(lVar2,uVar3,lVar1,uVar7,unaff_x29 + -0x60,0);
		//   FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                *(undefined8 *)PTR_DAT_01458df0,0x50,0);
		//   *(undefined1 *)(unaff_x19 + 0x89) = 1;
		//   return;
		// }
	}

	// RVA: 0x9F7BFC
	public void SadnessAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$SadnessAnim @ 0x9F7BFC
		// // void PlayerController__SadnessAnim (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f7bfc(void)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x29;
		//
		//   FUN_00684208();
		//   FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                *(undefined8 *)PTR_DAT_01458df0,0x50,0);
		//   *(undefined1 *)(unaff_x19 + 0x89) = 1;
		//   return;
		// }
	}

	// RVA: 0x9F7D4C
	public void EnjoyAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$EnjoyAnim @ 0x9F7D4C
		// // void PlayerController__EnjoyAnim (PlayerController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f7d4c(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 *unaff_x22;
		//   undefined4 in_stack_00000008;
		//
		//   FUN_0051ea2c(0);
		//   uVar1 = FUN_007d2800();
		//   if ((uVar1 & 1) == 0) {
		//     lVar3 = FUN_0052c85c(*unaff_x22,&stack0x0000000c);
		//     in_stack_00000008 = 0x300;
		//     uVar2 = FUN_0052c85c(*unaff_x22,&stack0x00000008);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = FUN_007d2800(lVar3,uVar2,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar3 = FUN_0052c85c(*unaff_x22,&stack0x0000000c);
		//       in_stack_00000008 = 0xc00;
		//       uVar2 = FUN_0052c85c(*unaff_x22,&stack0x00000008);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007d2800(lVar3,uVar2,0);
		//       uVar2 = 2;
		//     }
		//     else {
		//       uVar2 = 1;
		//     }
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x9F7DAC
	public void WallAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$WallAnim @ 0x9F7DAC
		// // void PlayerController__WallAnim (PlayerController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f7dac(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 *unaff_x22;
		//   undefined4 in_stack_00000008;
		//
		//   uVar1 = FUN_007d2800();
		//   if ((uVar1 & 1) == 0) {
		//     lVar3 = FUN_0052c85c(*unaff_x22,&stack0x0000000c);
		//     in_stack_00000008 = 0xc00;
		//     uVar2 = FUN_0052c85c(*unaff_x22,&stack0x00000008);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007d2800(lVar3,uVar2,0);
		//     uVar2 = 2;
		//   }
		//   else {
		//     uVar2 = 1;
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x9F7E94
	public void JumpAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$JumpAnim @ 0x9F7E94
		// // void PlayerController__JumpAnim (PlayerController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f7e94(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x20;
		//   undefined8 *unaff_x22;
		//   undefined4 in_stack_00000008;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = FUN_007d2800();
		//   if ((uVar1 & 1) == 0) {
		//     lVar3 = FUN_0052c85c(*unaff_x22,&stack0x0000000c);
		//     in_stack_00000008 = 0x300;
		//     uVar2 = FUN_0052c85c(*unaff_x22,&stack0x00000008);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = FUN_007d2800(lVar3,uVar2,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar3 = FUN_0052c85c(*unaff_x22,&stack0x0000000c);
		//       in_stack_00000008 = 0xc0;
		//       uVar2 = FUN_0052c85c(*unaff_x22,&stack0x00000008);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007d2800(lVar3,uVar2,0);
		//       uVar2 = 0;
		//     }
		//     else {
		//       uVar2 = 1;
		//     }
		//   }
		//   else {
		//     uVar2 = 2;
		//   }
		//   return uVar2;
		// }
	}

	// RVA: 0x9F7CC8
	private void UpdateAnimDuration() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$UpdateAnimDuration @ 0x9F7CC8
		// // void PlayerController__UpdateAnimDuration (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f7cc8(long *param_1)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   undefined8 *puVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined8 uVar4;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   undefined8 *unaff_x24;
		//   long lVar5;
		//   undefined8 uVar6;
		//   int unaff_w28;
		//   long unaff_x29;
		//
		//   lVar5 = *param_1;
		//   __cxa_end_catch();
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_0067c780(0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar1 = *(long *)(lVar1 + 0x88);
		//   uVar6 = *(undefined8 *)(unaff_x29 + -0x68);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar1,uVar6,0);
		//   lVar1 = FUN_0067c780(0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar1 = *(long *)(lVar1 + 0x48);
		//   uVar6 = *(undefined8 *)(unaff_x29 + -0x70);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0067e588(lVar1,uVar6,0);
		//   if (lVar5 != 0) {
		//     FUN_0051e99c(lVar5,0,0);
		//   }
		//   if ((unaff_w28 == -1) || (*(int *)(unaff_x20 + (long)unaff_w28 * 4) != 0x23a)) {
		//     plVar2 = (long *)func_0x00c4f1f8(0);
		//     if (plVar2 == (long *)0x0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = (**(code **)(*plVar2 + 0x228))
		//                       (plVar2,*(undefined8 *)(unaff_x29 + -0xb0),*(undefined8 *)(*plVar2 + 0x230));
		//     if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar1 = FUN_0067c780(0);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = *(long *)(lVar1 + 0xa8);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0093f278(*(undefined4 *)(lVar5 + 0x18),0);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(unaff_x29 + -0xa0) = unaff_x23;
		//     *(undefined8 *)(unaff_x29 + -0x98) = unaff_x22;
		//     *(undefined8 *)(unaff_x29 + -0x90) = *(undefined8 *)(unaff_x29 + -0xa8);
		//     uVar6 = FUN_0067ffe0(lVar1);
		//     *unaff_x24 = uVar6;
		//     lVar5 = FUN_0067c780(0);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar1 = *(long *)(lVar5 + 0xb8);
		//     uVar4 = *(undefined8 *)(unaff_x19 + 0x58);
		//     lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429048);
		//     puVar3 = *(undefined8 **)PTR_DAT_014209d8;
		//     uVar6 = *puVar3;
		//     *(undefined8 *)(lVar5 + 0x20) = 0;
		//     *(undefined8 **)(lVar5 + 0x28) = puVar3;
		//     *(undefined8 *)(lVar5 + 0x10) = uVar6;
		//     uVar6 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//     uVar6 = FUN_0093f290(uVar6,0);
		//     if (lVar1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00683234(lVar1,uVar4,lVar5,uVar6,unaff_x29 + -0x60,0);
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145c4b0 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145c4b0 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_0067c780(0);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar1 = *(long *)(lVar5 + 200);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x58);
		//   lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c098);
		//   puVar3 = *(undefined8 **)PTR_DAT_01421470;
		//   uVar6 = *puVar3;
		//   *(undefined8 *)(lVar5 + 0x20) = 0;
		//   *(undefined8 **)(lVar5 + 0x28) = puVar3;
		//   *(undefined8 *)(lVar5 + 0x10) = uVar6;
		//   uVar6 = FUN_00891584(*(undefined4 *)(unaff_x19 + 0xa0),0);
		//   uVar6 = FUN_0093f290(uVar6,0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00684208(lVar1,uVar4,lVar5,uVar6,unaff_x29 + -0x60,0);
		//   FUN_0067d9a4(*(undefined8 *)(unaff_x29 + -0x60),*(undefined8 *)(unaff_x29 + -0x58),
		//                *(undefined8 *)PTR_DAT_01458df0,0x50,0);
		//   *(undefined1 *)(unaff_x19 + 0x89) = 1;
		//   return;
		// }
	}

	// RVA: 0x9F7F60
	private void FixedUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$FixedUpdate @ 0x9F7F60
		// // void PlayerController__FixedUpdate (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f7f60(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9F81C0
	private void LateUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$LateUpdate @ 0x9F81C0
		// // void PlayerController__LateUpdate (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f81c0(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined8 *unaff_x22;
		//
		//   FUN_0051e99c(param_2,0,*param_1);
		//   FUN_00557724();
		//   puVar1 = (undefined8 *)__cxa_allocate_exception(8);
		//   *puVar1 = *unaff_x22;
		//                     /* WARNING: Subroutine does not return */
		//   __cxa_throw(puVar1,&PTR__ZTVN10__cxxabiv117__class_type_infoE_16__0132a620,0);
		// }
	}

	// RVA: 0x9F86E8
	private void AnimLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$AnimLoop @ 0x9F86E8
		// // void PlayerController__AnimLoop (PlayerController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f86e8(undefined8 param_1)
		//
		// {
		//   undefined4 in_w8;
		//   undefined8 in_stack_00000018;
		//
		//   func_0x00cf64b8(param_1,in_w8);
		//   return in_stack_00000018;
		// }
	}

	// RVA: 0x9F9204
	private void BallTraceLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$BallTraceLoop @ 0x9F9204
		// // void PlayerController__BallTraceLoop (PlayerController_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f9204(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_0093f278();
		//   return uVar1;
		// }
	}

	// RVA: 0x9F9A6C
	private void BallAttackLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$BallAttackLoop @ 0x9F9A6C
		// // void PlayerController__BallAttackLoop (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f9a6c(void)
		//
		// {
		//   FUN_0067d9a4();
		//   return;
		// }
	}

	// RVA: 0x9F9E84
	public void Run(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$Run @ 0x9F9E84
		// // void PlayerController__Run (PlayerController_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// undefined4 FUN_009f9e84(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   undefined4 unaff_w19;
		//   undefined8 *unaff_x23;
		//   undefined4 in_stack_00000008;
		//
		//   uVar1 = FUN_007d2800(param_1,param_2,0);
		//   if ((uVar1 & 1) == 0) {
		//     lVar2 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//     in_stack_00000008 = 0x40000;
		//     uVar3 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = FUN_007d2800(lVar2,uVar3,0);
		//     if ((uVar1 & 1) == 0) {
		//       lVar2 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//       in_stack_00000008 = 0x80000;
		//       uVar3 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//       if (lVar2 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar1 = FUN_007d2800(lVar2,uVar3,0);
		//       if ((uVar1 & 1) == 0) {
		//         lVar2 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//         in_stack_00000008 = 0x100000;
		//         uVar3 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = FUN_007d2800(lVar2,uVar3,0);
		//         if ((uVar1 & 1) == 0) {
		//           lVar2 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//           in_stack_00000008 = 0x200000;
		//           uVar3 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//           if (lVar2 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar1 = FUN_007d2800(lVar2,uVar3,0);
		//           if ((uVar1 & 1) == 0) {
		//             lVar2 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//             in_stack_00000008 = 0x400000;
		//             uVar3 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//             if (lVar2 == 0) {
		//               FUN_0051ea2c(0);
		//             }
		//             uVar1 = FUN_007d2800(lVar2,uVar3,0);
		//             if ((uVar1 & 1) == 0) {
		//               lVar2 = FUN_0052c85c(*unaff_x23,&stack0x0000000c);
		//               in_stack_00000008 = 0x800000;
		//               uVar3 = FUN_0052c85c(*unaff_x23,&stack0x00000008);
		//               if (lVar2 == 0) {
		//                 FUN_0051ea2c(0);
		//               }
		//               uVar1 = FUN_007d2800(lVar2,uVar3,0);
		//               if ((uVar1 & 1) != 0) {
		//                 return 0x5a;
		//               }
		//               return unaff_w19;
		//             }
		//           }
		//         }
		//       }
		//     }
		//   }
		//   return 0x5a;
		// }
	}

	// RVA: 0x9F82D4
	private void ShotLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$ShotLoop @ 0x9F82D4
		// // void PlayerController__ShotLoop (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f82d4(void)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined8 *unaff_x22;
		//
		//   FUN_004e25e0();
		//   FUN_0067e588();
		//   FUN_0051e99c();
		//   FUN_00557724();
		//   puVar1 = (undefined8 *)__cxa_allocate_exception(8);
		//   *puVar1 = *unaff_x22;
		//                     /* WARNING: Subroutine does not return */
		//   __cxa_throw(puVar1,&PTR__ZTVN10__cxxabiv117__class_type_infoE_16__0132a620,0);
		// }
	}

	// RVA: 0x9F801C
	private void CollisionLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$CollisionLoop @ 0x9F801C
		// // void PlayerController__CollisionLoop (PlayerController_o* __this, const MethodInfo* method);
		//
		// void FUN_009f801c(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   uint in_w8;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   long lVar5;
		//   long *unaff_x26;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = FUN_0067c780(0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar1 = *(long *)(lVar1 + 0x68);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00685418(lVar1);
		//   *unaff_x20 = uVar2;
		//   FUN_0067c584();
		//   uVar2 = FUN_00927e6c();
		//   lVar1 = func_0x00c73d6c(uVar2,0);
		//   if (lVar1 == 0) {
		//     lVar5 = 0;
		//   }
		//   else {
		//     lVar5 = 0;
		//     if (*(int *)(lVar1 + 0x18) != 0) {
		//       lVar5 = lVar1 + 0x20;
		//     }
		//   }
		//   if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x38);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0093f278(*(undefined4 *)(lVar1 + 0x18),0);
		//   uVar4 = FUN_0093f278(0,0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_0067ef0c(lVar3,lVar5,uVar2,0,uVar4);
		//   *unaff_x19 = uVar2;
		//   return;
		// }
	}

	// RVA: 0x9FA0B8
	private void OnTouchBall(Transform obj) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$OnTouchBall @ 0x9FA0B8
		// // void PlayerController__OnTouchBall (PlayerController_o* __this, UnityEngine_Transform_o* obj, const MethodInfo* method);
		//
		// undefined8 FUN_009fa0b8(void)
		//
		// {
		//   return 4;
		// }
	}

	// RVA: 0x9FA64C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$.ctor @ 0x9FA64C
		// // void PlayerController___ctor (PlayerController_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x009fa95c) */
		//
		// bool FUN_009fa64c(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   uint *puVar8;
		//   undefined4 *unaff_x19;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 in_stack_00000010;
		//
		//   FUN_005013d0();
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_00685418(lVar3,&stack0x00000010,0);
		//   if (unaff_x22 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar7 = 0;
		//     puVar8 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar8 + -2) == *unaff_x26) {
		//         puVar5 = (undefined8 *)(lVar3 + (ulong)*puVar8 * 0x10 + 0x128);
		//         goto code_r0x009fa70c;
		//       }
		//       uVar7 = uVar7 + 1;
		//       puVar8 = puVar8 + 4;
		//     } while (uVar7 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fa70c:
		//   lVar3 = (*(code *)*puVar5)();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = func_0x00c778c0(lVar3,0);
		//   FUN_0067c40c(uVar4,uVar6,&stack0x00000010,0);
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x58);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00685d28(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x98);
		//   if (unaff_x23 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0093f278(*(undefined4 *)(unaff_x23 + 0x18),0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = FUN_00686980(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar3,uVar4,0);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar3);
		//   uVar2 = func_0x009fa06c(iVar1);
		//   *unaff_x19 = uVar2;
		//   return iVar1 == 0 && in_stack_00000010._4_4_ == 0;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x9FA654
	private void <OnTouchBall>b__32_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] PlayerController$$<OnTouchBall>b__32_0 @ 0x9FA654
		// // void PlayerController___OnTouchBall_b__32_0 (PlayerController_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x009fa95c) */
		//
		// bool FUN_009fa654(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   undefined8 uVar6;
		//   ulong uVar7;
		//   uint *puVar8;
		//   undefined4 *unaff_x19;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 in_stack_00000010;
		//
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x68);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_00685418(lVar3,&stack0x00000010,0);
		//   if (unaff_x22 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *unaff_x22;
		//   if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//     uVar7 = 0;
		//     puVar8 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar8 + -2) == *unaff_x26) {
		//         puVar5 = (undefined8 *)(lVar3 + (ulong)*puVar8 * 0x10 + 0x128);
		//         goto code_r0x009fa70c;
		//       }
		//       uVar7 = uVar7 + 1;
		//       puVar8 = puVar8 + 4;
		//     } while (uVar7 < *(ushort *)(lVar3 + 0x11e));
		//   }
		//   puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fa70c:
		//   lVar3 = (*(code *)*puVar5)();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = func_0x00c778c0(lVar3,0);
		//   FUN_0067c40c(uVar4,uVar6,&stack0x00000010,0);
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x58);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00685d28(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x98);
		//   if (unaff_x23 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_0093f278(*(undefined4 *)(unaff_x23 + 0x18),0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = FUN_00686980(lVar3);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar3,uVar4,0);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar3 = FUN_0067c780(0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = *(long *)(lVar3 + 0x88);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_006858a8(lVar3);
		//   uVar2 = func_0x009fa06c(iVar1);
		//   *unaff_x19 = uVar2;
		//   return iVar1 == 0 && in_stack_00000010._4_4_ == 0;
		// }
	}
}
