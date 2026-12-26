// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3846 | Namespace: (global) | Type: Game
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Game : MonoBehaviour
{
	// Fields
	public static Game current; // 0x0
	public static string scene; // 0x8
	public static int gameCount; // 0x10
	public static Weather weather; // 0x14
	public static GameMode mode; // 0x18
	public static DataMatch match; // 0x20
	public static MatchMode matchMode; // 0x28
	public static Team homeTeam; // 0x30
	public static Team awayTeam; // 0x38
	public static Team myTeam; // 0x40
	public static Team rivalTeam; // 0x48
	private static bool _pause; // 0x50
	public bool isGameEnd; // 0x18
	public ShotState state; // 0x1C
	public Shooter shooter; // 0x20
	public float maxShotSpeed; // 0x24
	public float ballHitRadius; // 0x28
	public Color pointColor; // 0x2C
	public Plane3D groundPlane; // 0x3C
	public Plane3D horizonPlane; // 0x64
	public Plane3D bezierPlane; // 0x8C
	public Vector2 defenceDirection; // 0xB4
	public Transform shotPoints; // 0xC0
	public Transform testPoints; // 0xC8
	public List<PlayerController> defencePlayers; // 0xD0
	public AudioClip clipEffectiveShot; // 0xD8
	public AudioClip clipGoal; // 0xE0
	public AudioClip clipClapLong; // 0xE8
	public AudioClip clipClapShort; // 0xF0
	private Dictionary<Pointer, GameObject> _pointers; // 0xF8
	private float _zRotation; // 0x100
	private List<SpriteRenderer> _shootoutPoints; // 0x108
	private bool _isTouchStart; // 0x110
	private bool _touchTimeOk; // 0x111
	private bool _isBallTouch; // 0x112
	private bool _isShotStart; // 0x113
	private float _yDistance; // 0x114
	private float _touchTime; // 0x118
	private float _targetHeight; // 0x11C
	private Vector3 _screenStartPos; // 0x120
	private Vector3 _screenLastPos; // 0x12C
	private Vector3 _shotDirection; // 0x138
	private Vector3 _dribblingDirection; // 0x144
	private BezierInfo _bezierInfo; // 0x150
	private List<Vector3> _bezierPoints; // 0x160

	// Properties
	public static bool isPause { get; }
	public Level level { get; }
	public StadiumController stadium { get; }
	public CameraController cam { get; }
	public Goal goal { get; }
	public Ball ball { get; }
	public GkController goalkeeper { get; }
	public PlayerController player { get; }

	// Methods

	// RVA: 0x72A054
	public static bool get_isPause() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_isPause @ 0x72A054
		// // bool Game__get_isPause (const MethodInfo* method);
		//
		// undefined8 FUN_0072a054(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long lVar3;
		//   long unaff_x22;
		//
		//   FUN_0051ea2c(0);
		//   lVar3 = *(long *)(unaff_x22 + 0x10);
		//   iVar1 = *(int *)(unaff_x19 + 0x50);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = func_0x00bdbb2c(lVar3,iVar1,unaff_w20 - iVar1,0);
		//   *(undefined8 *)(unaff_x22 + 0x10) = uVar2;
		//   return 1;
		// }
	}

	// RVA: 0x72A0A4
	public static void Pause() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$Pause @ 0x72A0A4
		// // void Game__Pause (const MethodInfo* method);
		//
		// void FUN_0072a0a4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x72A164
	public static void Resume() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$Resume @ 0x72A164
		// // void Game__Resume (const MethodInfo* method);
		//
		// int FUN_0072a164(void)
		//
		// {
		//   short sVar1;
		//   int iVar2;
		//   undefined4 uVar3;
		//   ulong uVar4;
		//   int unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   long lVar5;
		//
		//   FUN_0051ea2c(0);
		//   lVar5 = *(long *)(unaff_x22 + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   sVar1 = func_0x00bd4a18(lVar5,unaff_w19,0);
		//   if (sVar1 != 10) {
		//     iVar2 = unaff_w21;
		//     if (unaff_w19 != unaff_w21) {
		//       lVar5 = *(long *)(unaff_x20 + 0x38);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = *(long *)(lVar5 + 0x10);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       sVar1 = func_0x00bd4a18(lVar5,unaff_w19,0);
		//       iVar2 = unaff_w19;
		//       if (sVar1 == 0x20) {
		//         if (unaff_w19 < unaff_w21) {
		//           do {
		//             iVar2 = FUN_0072b6f4();
		//             if (iVar2 != 3) {
		//               return unaff_w19;
		//             }
		//             iVar2 = FUN_0072a3b8();
		//             unaff_w19 = iVar2;
		//           } while (iVar2 < unaff_w21);
		//         }
		//       }
		//       else {
		//         lVar5 = *(long *)(unaff_x20 + 0x38);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar5 = *(long *)(lVar5 + 0x10);
		//         if (lVar5 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         sVar1 = func_0x00bd4a18(lVar5,unaff_w19,0);
		//         if (sVar1 != 9) {
		//           lVar5 = *(long *)(unaff_x20 + 0x38);
		//           if (lVar5 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar5 = *(long *)(lVar5 + 0x10);
		//           if (lVar5 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           func_0x00bd4a18(lVar5,unaff_w19,0);
		//         }
		//       }
		//     }
		//     return iVar2;
		//   }
		//   if ((bRam00000000014c90e2 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014574e8);
		//     bRam00000000014c90e2 = 1;
		//   }
		//   lVar5 = *(long *)(unaff_x20 + 0x38);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = *(long *)(lVar5 + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = func_0x00bd47c8(lVar5,0);
		//   if (iVar2 <= unaff_w19) goto code_r0x0072a42c;
		//   while( true ) {
		//     unaff_w19 = unaff_w19 + 1;
		// code_r0x0072a42c:
		//     lVar5 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *(long *)(lVar5 + 0x10);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = func_0x00bd47c8(lVar5,0);
		//     if (iVar2 <= unaff_w19) break;
		//     lVar5 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = *(long *)(lVar5 + 0x10);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = func_0x00bd4a18(lVar5,unaff_w19,0);
		//     lVar5 = *(long *)PTR_DAT_0143e2b8;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     uVar4 = func_0x00a4aaa0(uVar3,0);
		//     if ((uVar4 & 1) == 0) {
		//       return unaff_w19;
		//     }
		//   }
		//   return unaff_w19;
		// }
	}

	// RVA: 0x72A220
	public Level get_level() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_level @ 0x72A220
		// // Level_o* Game__get_level (Game_o* __this, const MethodInfo* method);
		//
		// int FUN_0072a220(undefined8 param_1)
		//
		// {
		//   short sVar1;
		//   int iVar2;
		//   int unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long lVar3;
		//
		//   sVar1 = func_0x00bd4a18(param_1,unaff_w19,0);
		//   if (sVar1 == 0x20) {
		//     if (unaff_w19 < unaff_w21) {
		//       do {
		//         iVar2 = FUN_0072b6f4();
		//         if (iVar2 != 3) {
		//           return unaff_w19;
		//         }
		//         unaff_w19 = FUN_0072a3b8();
		//       } while (unaff_w19 < unaff_w21);
		//     }
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *(long *)(lVar3 + 0x10);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = func_0x00bd4a18(lVar3,unaff_w19,0);
		//     if (sVar1 != 9) {
		//       lVar3 = *(long *)(unaff_x20 + 0x38);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = *(long *)(lVar3 + 0x10);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       func_0x00bd4a18(lVar3,unaff_w19,0);
		//     }
		//   }
		//   return unaff_w19;
		// }
	}

	// RVA: 0x72A270
	public StadiumController get_stadium() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_stadium @ 0x72A270
		// // StadiumController_o* Game__get_stadium (Game_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_0072a270(void)
		//
		// {
		//   undefined4 unaff_w22;
		//
		//   return unaff_w22;
		// }
	}

	// RVA: 0x72A2C0
	public CameraController get_cam() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_cam @ 0x72A2C0
		// // CameraController_o* Game__get_cam (Game_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_0072a2c0(void)
		//
		// {
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long lVar1;
		//
		//   lVar1 = *(long *)(unaff_x20 + 0x10);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   func_0x00bd4a18(lVar1,unaff_w19,0);
		//   return unaff_w19;
		// }
	}

	// RVA: 0x72A310
	public Goal get_goal() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_goal @ 0x72A310
		// // Goal_o* Game__get_goal (Game_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0072a310(void)
		//
		// {
		//   undefined4 uVar1;
		//   int iVar2;
		//   int iVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar5;
		//   long lVar6;
		//   int unaff_w21;
		//
		//   FUN_0051ea2c(0);
		//   lVar5 = *(long *)(unaff_x20 + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = func_0x00bd47c8(lVar5,0);
		//   if (unaff_w21 < iVar2) {
		//     lVar5 = *(long *)(unaff_x19 + 0x38);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = *(undefined4 *)(unaff_x19 + 0x50);
		//     lVar6 = *(long *)(lVar5 + 0x10);
		//     iVar3 = FUN_0072a3b8();
		//     iVar2 = *(int *)(unaff_x19 + 0x50);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = func_0x00bdbb2c(lVar6,uVar1,iVar3 - iVar2,0);
		//     *(undefined8 *)(lVar5 + 0x10) = uVar4;
		//     uVar4 = 1;
		//   }
		//   else {
		//     uVar4 = 0;
		//   }
		//   return uVar4;
		// }
	}

	// RVA: 0x72A360
	public Ball get_ball() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_ball @ 0x72A360
		// // Ball_o* Game__get_ball (Game_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0072a360(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x20;
		//   long unaff_x22;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = func_0x00bdbb2c();
		//   *(undefined8 *)(unaff_x22 + 0x10) = uVar1;
		//   return 1;
		// }
	}

	// RVA: 0x72A3B0
	public GkController get_goalkeeper() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_goalkeeper @ 0x72A3B0
		// // GkController_o* Game__get_goalkeeper (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072a3b0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x72A400
	public PlayerController get_player() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$get_player @ 0x72A400
		// // PlayerController_o* Game__get_player (Game_o* __this, const MethodInfo* method);
		//
		// int FUN_0072a400(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   ulong uVar3;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long lVar4;
		//
		//   FUN_0051ea2c();
		//   lVar4 = *(long *)(unaff_x21 + 0x10);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = func_0x00bd47c8(lVar4,0);
		//   if (iVar1 <= unaff_w19) goto code_r0x0072a42c;
		//   do {
		//     unaff_w19 = unaff_w19 + 1;
		// code_r0x0072a42c:
		//     lVar4 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *(long *)(lVar4 + 0x10);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar1 = func_0x00bd47c8(lVar4,0);
		//     if (iVar1 <= unaff_w19) {
		//       return unaff_w19;
		//     }
		//     lVar4 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *(long *)(lVar4 + 0x10);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = func_0x00bd4a18(lVar4,unaff_w19,0);
		//     lVar4 = *(long *)PTR_DAT_0143e2b8;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     uVar3 = func_0x00a4aaa0(uVar2,0);
		//   } while ((uVar3 & 1) != 0);
		//   return unaff_w19;
		// }
	}

	// RVA: 0x72A450
	protected virtual void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$Initialize @ 0x72A450
		// // void Game__Initialize (Game_o* __this, const MethodInfo* method);
		//
		// int FUN_0072a450(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   ulong uVar3;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long lVar4;
		//
		//   while( true ) {
		//     iVar1 = func_0x00bd47c8(param_1,0);
		//     if (iVar1 <= unaff_w19) {
		//       return unaff_w19;
		//     }
		//     lVar4 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *(long *)(lVar4 + 0x10);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar2 = func_0x00bd4a18(lVar4,unaff_w19,0);
		//     lVar4 = *(long *)PTR_DAT_0143e2b8;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//     }
		//     uVar3 = func_0x00a4aaa0(uVar2,0);
		//     if ((uVar3 & 1) == 0) break;
		//     unaff_w19 = unaff_w19 + 1;
		//     lVar4 = *(long *)(unaff_x20 + 0x38);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *(long *)(lVar4 + 0x10);
		//     if (param_1 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   return unaff_w19;
		// }
	}

	// RVA: 0x72AC08
	public virtual void StartGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$StartGame @ 0x72AC08
		// // void Game__StartGame (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac08(void)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//
		//   FUN_0051ea2c(0);
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC0C
	protected virtual void ResetStates() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ResetStates @ 0x72AC0C
		// // void Game__ResetStates (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac0c(void)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//
		//   FUN_0051ea2c();
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC10
	public virtual void StartShooting() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$StartShooting @ 0x72AC10
		// // void Game__StartShooting (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac10(void)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC14
	protected virtual void OnPaused() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$OnPaused @ 0x72AC14
		// // void Game__OnPaused (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac14(void)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC18
	protected virtual void OnResume() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$OnResume @ 0x72AC18
		// // void Game__OnResume (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac18(void)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC1C
	public virtual void NextLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$NextLevel @ 0x72AC1C
		// // void Game__NextLevel (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac1c(undefined1 param_1 [16],undefined4 param_2)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   uVar2 = param_2;
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar2;
		//   uStack000000000000001c = param_2;
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC20
	public virtual void RestartLevel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$RestartLevel @ 0x72AC20
		// // void Game__RestartLevel (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072ac20(undefined1 param_1 [16],undefined4 param_2)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   uVar2 = param_2;
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar2;
		//   uStack000000000000001c = param_2;
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC24
	public GameObject GetPointer(Pointer pointer) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$GetPointer @ 0x72AC24
		// // UnityEngine_GameObject_o* Game__GetPointer (Game_o* __this, int32_t pointer, const MethodInfo* method);
		//
		// void FUN_0072ac24(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_007245b0();
		//   lVar1 = unaff_x19[4];
		//   uVar2 = param_2;
		//   (**(code **)(*unaff_x19 + 0x168))();
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uStack0000000000000004 = uVar2;
		//   uStack000000000000000c = param_4;
		//   uStack000000000000001c = param_2;
		//   FUN_007246c8(lVar1);
		//   return;
		// }
	}

	// RVA: 0x72AC94
	public bool PointerIsShowing(Pointer pointer) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$PointerIsShowing @ 0x72AC94
		// // bool Game__PointerIsShowing (Game_o* __this, int32_t pointer, const MethodInfo* method);
		//
		// void FUN_0072ac94(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x72A998
	public void HideAllPointers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$HideAllPointers @ 0x72A998
		// // void Game__HideAllPointers (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072a998(void)
		//
		// {
		//   int iVar1;
		//   long unaff_x19;
		//   int unaff_w21;
		//
		//   iVar1 = func_0x00bd47c8();
		//   if (unaff_w21 == iVar1) {
		//     *(undefined1 *)(unaff_x19 + 0x29) = 0;
		//     *(undefined4 *)(unaff_x19 + 0x78) = 0xffffffff;
		//   }
		//   return;
		// }
	}

	// RVA: 0x72AD7C
	public void HidePointer(Pointer pointer) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$HidePointer @ 0x72AD7C
		// // void Game__HidePointer (Game_o* __this, int32_t pointer, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// void FUN_0072ad7c(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   long *unaff_x19;
		//   long lVar1;
		//   long lVar2;
		//   float fVar3;
		//   undefined4 uVar4;
		//   float fVar5;
		//   float in_stack_00000008;
		//   undefined4 uStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   fVar3 = (float)FUN_007245b0();
		//   lVar2 = unaff_x19[4];
		//   fVar3 = fVar3 + _UNK_00f05564;
		//   fVar5 = _UNK_00f05564;
		//   uVar4 = (**(code **)(*unaff_x19 + 0x168))();
		//   lVar1 = unaff_x19[7];
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000008 = fVar3;
		//   uStack000000000000000c = param_2;
		//   in_stack_00000010 = uVar4;
		//   fStack0000000000000014 = fVar5;
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_007246c8(lVar2,&stack0x00000010,lVar1,&stack0x00000008);
		//   return;
		// }
	}

	// RVA: 0x72AE5C
	public void ShowPointer(Pointer pointer) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ShowPointer @ 0x72AE5C
		// // void Game__ShowPointer (Game_o* __this, int32_t pointer, const MethodInfo* method);
		//
		// void FUN_0072ae5c(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long *unaff_x19;
		//   int *piVar3;
		//   long unaff_x20;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = func_0x00bd47c8();
		//   FUN_00728e74();
		//   piVar3 = (int *)((long)unaff_x19 + 0x54);
		//   iVar1 = *piVar3;
		//   *piVar3 = iVar2;
		//   FUN_00728868();
		//   if (*piVar3 == iVar1) {
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x198))();
		//   return;
		// }
	}

	// RVA: 0x72AF3C
	public void ShowPointer(Pointer pointer, Vector3 position) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ShowPointer @ 0x72AF3C
		// // void Game__ShowPointer (Game_o* __this, int32_t pointer, UnityEngine_Vector3_o position, const MethodInfo* method);
		//
		// void FUN_0072af3c(long *param_1)
		//
		// {
		//   long lVar1;
		//   int iVar2;
		//   int iVar3;
		//   int *piVar4;
		//   long lVar5;
		//
		//   iVar2 = (int)param_1[10];
		//   if ((int)param_1[10] <= *(int *)((long)param_1 + 0x54)) {
		//     iVar2 = *(int *)((long)param_1 + 0x54);
		//   }
		//   if (param_1 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00728e74(param_1,iVar2);
		//   lVar5 = param_1[7];
		//   lVar1 = param_1[10];
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = *(long *)(lVar5 + 0x10);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = func_0x00bd47c8(lVar5,0);
		//   if ((int)lVar1 < iVar2) {
		//     iVar3 = FUN_0072ae98(param_1,(int)param_1[10] + 1);
		//     FUN_00728e74(param_1,iVar3);
		//     piVar4 = (int *)((long)param_1 + 0x54);
		//     iVar2 = *piVar4;
		//     *piVar4 = iVar3;
		//     FUN_00728868(param_1,piVar4);
		//     if (*piVar4 == iVar2) {
		//       return;
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (**(code **)(*param_1 + 0x198))(param_1,*(undefined8 *)(*param_1 + 0x1a0));
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0x72AF90
	public void MovePointer(Pointer pointer, Vector3 position) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$MovePointer @ 0x72AF90
		// // void Game__MovePointer (Game_o* __this, int32_t pointer, UnityEngine_Vector3_o position, const MethodInfo* method);
		//
		// void FUN_0072af90(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long *unaff_x19;
		//   int *piVar3;
		//   int unaff_w21;
		//
		//   iVar1 = func_0x00bd47c8(param_1,0);
		//   if (iVar1 <= unaff_w21) {
		//     return;
		//   }
		//   iVar2 = FUN_0072ae98();
		//   FUN_00728e74();
		//   piVar3 = (int *)((long)unaff_x19 + 0x54);
		//   iVar1 = *piVar3;
		//   *piVar3 = iVar2;
		//   FUN_00728868();
		//   if (*piVar3 == iVar1) {
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x198))();
		//   return;
		// }
	}

	// RVA: 0x72B000
	public void RotatePointer(Pointer pointer, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$RotatePointer @ 0x72B000
		// // void Game__RotatePointer (Game_o* __this, int32_t pointer, float speed, const MethodInfo* method);
		//
		// void FUN_0072b000(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long *unaff_x19;
		//   int *piVar3;
		//   long lVar4;
		//
		//   if (unaff_x19 == (long *)0x0) {
		//     FUN_0051ea2c();
		//   }
		//   FUN_00728e74();
		//   iVar2 = (int)unaff_x19[10];
		//   if (iVar2 < 2) {
		//     FUN_00728e74();
		//     iVar2 = 0;
		//   }
		//   else {
		//     lVar4 = unaff_x19[7];
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//       iVar2 = (int)unaff_x19[10];
		//     }
		//     lVar4 = *(long *)(lVar4 + 0x10);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = func_0x00bda86c(lVar4,10,iVar2 + -2,0);
		//     iVar2 = iVar2 + 1;
		//     FUN_00728e74();
		//   }
		//   piVar3 = (int *)((long)unaff_x19 + 0x54);
		//   iVar1 = *piVar3;
		//   *piVar3 = iVar2;
		//   FUN_00728868();
		//   if (*piVar3 == iVar1) {
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x198))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1a0));
		//   return;
		// }
	}

	// RVA: 0x72B0F8
	public void UpdateBallPointer() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$UpdateBallPointer @ 0x72B0F8
		// // void Game__UpdateBallPointer (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072b0f8(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   long *unaff_x19;
		//   ulong unaff_x20;
		//   long lVar1;
		//   long lVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   undefined4 in_stack_00000008;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar1 = unaff_x19[4];
		//   uVar3 = (**(code **)(*unaff_x19 + 0x168))();
		//   lVar2 = unaff_x19[7];
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar4 = FUN_0074d300(0);
		//   if (lVar1 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000008 = uVar4;
		//   in_stack_00000010 = uVar3;
		//   uStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_007246c8(lVar1,&stack0x00000010,lVar2,&stack0x00000008);
		//   FUN_00728ee4();
		//   if ((unaff_x20 & 1) == 0) {
		//     FUN_00728e74();
		//   }
		//   (**(code **)(*unaff_x19 + 0x178))();
		//   return;
		// }
	}

	// RVA: 0x72B4B0
	public GameObject LoadTutorial(GameObject orj, Vector3 position) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$LoadTutorial @ 0x72B4B0
		// // UnityEngine_GameObject_o* Game__LoadTutorial (Game_o* __this, UnityEngine_GameObject_o* orj, UnityEngine_Vector3_o position, const MethodInfo* method);
		//
		// void FUN_0072b4b0(void)
		//
		// {
		//   long unaff_x20;
		//   undefined4 unaff_w22;
		//   undefined4 unaff_w23;
		//   long unaff_x29;
		//   undefined4 in_s3;
		//   undefined4 uStack000000000000000c;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(unaff_x29 + -0x28) = unaff_w22;
		//   *(undefined4 *)(unaff_x29 + -0x24) = unaff_w23;
		//   uStack000000000000000c = in_s3;
		//   FUN_007246c8();
		//   FUN_00728e74();
		//   return;
		// }
	}

	// RVA: 0x72AADC
	public void HideShootoutPoints() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$HideShootoutPoints @ 0x72AADC
		// // void Game__HideShootoutPoints (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072aadc(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   short sVar2;
		//   long *unaff_x19;
		//   int unaff_w20;
		//   int *piVar3;
		//   int unaff_w21;
		//   long unaff_x22;
		//   long lVar4;
		//
		//   do {
		//     FUN_0051ea2c(param_1);
		//     do {
		//       lVar4 = *(long *)(unaff_x22 + 0x10);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       sVar2 = func_0x00bd4a18(lVar4,unaff_w20,0);
		//       if (sVar2 == 10) {
		//         FUN_00728e74();
		// code_r0x0072ab44:
		//         piVar3 = (int *)((long)unaff_x19 + 0x54);
		//         iVar1 = *piVar3;
		//         *piVar3 = unaff_w20;
		//         FUN_00728868();
		//         if (*piVar3 == iVar1) {
		//           return;
		//         }
		//                     /* WARNING: Could not recover jumptable at 0x00728f40. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//         (**(code **)(*unaff_x19 + 0x198))(unaff_x19,*(undefined8 *)(*unaff_x19 + 0x1a0));
		//         return;
		//       }
		//       unaff_w20 = unaff_w20 + 1;
		//       if (unaff_w21 <= unaff_w20) {
		//         FUN_00728e74();
		//         unaff_w20 = unaff_w21;
		//         goto code_r0x0072ab44;
		//       }
		//       unaff_x22 = unaff_x19[7];
		//     } while (unaff_x22 != 0);
		//     param_1 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0x72B618
	public void DrawShootoutPoints(ShootoutInfo info, Color color) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$DrawShootoutPoints @ 0x72B618
		// // void Game__DrawShootoutPoints (Game_o* __this, ShootoutInfo_o info, UnityEngine_Color_o color, const MethodInfo* method);
		//
		// void FUN_0072b618(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   int iVar2;
		//   long *unaff_x19;
		//   long *plVar3;
		//
		//   iVar2 = func_0x00bd47c8(param_1,0);
		//   plVar3 = unaff_x19 + 10;
		//   lVar1 = *plVar3;
		//   *(int *)plVar3 = iVar2;
		//   FUN_00728868();
		//   if ((int)*plVar3 == (int)lVar1) {
		//     return;
		//   }
		//   *(undefined1 *)(unaff_x19 + 0xb) = 1;
		//                     /* WARNING: Could not recover jumptable at 0x00728ed8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x19 + 0x188))();
		//   return;
		// }
	}

	// RVA: 0x72BB88
	private void ShowPoint(Renderer point, Vector3 position, float time) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ShowPoint @ 0x72BB88
		// // void Game__ShowPoint (Game_o* __this, UnityEngine_Renderer_o* point, UnityEngine_Vector3_o position, float time, const MethodInfo* method);
		//
		// void FUN_0072bb88(long *param_1)
		//
		// {
		//   long lVar1;
		//   int in_w8;
		//   int in_w9;
		//   long *plVar2;
		//
		//   if (in_w8 <= in_w9) {
		//     in_w8 = in_w9;
		//   }
		//   plVar2 = param_1 + 10;
		//   lVar1 = *plVar2;
		//   *(int *)plVar2 = in_w8;
		//   FUN_00728868(param_1,plVar2);
		//   if ((int)*plVar2 == (int)lVar1) {
		//     return;
		//   }
		//   *(undefined1 *)(param_1 + 0xb) = 1;
		//                     /* WARNING: Could not recover jumptable at 0x00728ed8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*param_1 + 0x188))(param_1,*(undefined8 *)(*param_1 + 400));
		//   return;
		// }
	}

	// RVA: 0x72BD78
	public void TestObjPos(int id, Vector3 pos) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$TestObjPos @ 0x72BD78
		// // void Game__TestObjPos (Game_o* __this, int32_t id, UnityEngine_Vector3_o pos, const MethodInfo* method);
		//
		// void FUN_0072bd78(long *param_1,int param_2)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   undefined8 uStack0000000000000000;
		//   undefined8 in_stack_00000008;
		//
		//   uStack0000000000000000 = in_stack_00000008;
		//   plVar2 = param_1 + 10;
		//   lVar1 = *plVar2;
		//   *(int *)plVar2 = param_2;
		//   FUN_00728868(param_1,plVar2);
		//   if ((int)*plVar2 == (int)lVar1) {
		//     return;
		//   }
		//   *(undefined1 *)(param_1 + 0xb) = 1;
		//                     /* WARNING: Could not recover jumptable at 0x00728ed8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*param_1 + 0x188))(param_1,*(undefined8 *)(*param_1 + 400));
		//   return;
		// }
	}

	// RVA: 0x72BE70
	public Vector2 GetRandomShotPoint(out int id, int exceptId = -1) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$GetRandomShotPoint @ 0x72BE70
		// // UnityEngine_Vector2_o Game__GetRandomShotPoint (Game_o* __this, int32_t* id, int32_t exceptId, const MethodInfo* method);
		//
		// void FUN_0072be70(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x72BFCC
	public void PlaySound(AudioClip clip, bool loop = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$PlaySound @ 0x72BFCC
		// // void Game__PlaySound (Game_o* __this, UnityEngine_AudioClip_o* clip, bool loop, const MethodInfo* method);
		//
		// undefined8 FUN_0072bfcc(void)
		//
		// {
		//   FUN_00715a00();
		//   return 1;
		// }
	}

	// RVA: 0x72C138
	public Vector3 ScreenToWorldPoint(Vector3 screenPoint) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ScreenToWorldPoint @ 0x72C138
		// // UnityEngine_Vector3_o Game__ScreenToWorldPoint (Game_o* __this, UnityEngine_Vector3_o screenPoint, const MethodInfo* method);
		//
		// void FUN_0072c138(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//
		//   if (*(char *)(unaff_x19 + 0x2b) != '\0') {
		//     iVar1 = *(int *)(unaff_x19 + 0x18);
		//     iVar2 = FUN_00725eb0();
		//     if (iVar1 != iVar2) {
		//       FUN_0072900c();
		//     }
		//     if (*(char *)(unaff_x19 + 0x2b) != '\0') {
		//       return;
		//     }
		//   }
		//   iVar1 = *(int *)(unaff_x19 + 0x18);
		//   iVar2 = FUN_00725eb0();
		//   if (iVar1 != iVar2) {
		//     return;
		//   }
		//   if (*(char *)(unaff_x19 + 0x28) == '\0') {
		//     FUN_00728fa4();
		//   }
		//   else {
		//     FUN_00728ee4();
		//     FUN_00728e74();
		//   }
		//   *(undefined1 *)(unaff_x19 + 0x2b) = 1;
		//   return;
		// }
	}

	// RVA: 0x72C2A0
	public Plane3D CreateBezierPlane() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$CreateBezierPlane @ 0x72C2A0
		// // Plane3D_o Game__CreateBezierPlane (Game_o* __this, const MethodInfo* method);
		//
		// uint FUN_0072c2a0(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   uint uVar3;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long lVar4;
		//
		//   lVar4 = *(long *)(unaff_x21 + 0x10);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = func_0x00bd47c8(lVar4,0);
		//   if (iVar1 < unaff_w19) {
		//     uVar3 = 0;
		//   }
		//   else {
		//     if (unaff_w19 != 0) {
		//       lVar4 = *(long *)(unaff_x20 + 0x38);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = *(long *)(lVar4 + 0x10);
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar1 = func_0x00bd47c8(lVar4,0);
		//       if (iVar1 != unaff_w19) {
		//         lVar4 = *(long *)(unaff_x20 + 0x38);
		//         if (lVar4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar4 = *(long *)(lVar4 + 0x10);
		//         if (lVar4 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = func_0x00bd4a18(lVar4,unaff_w19,0);
		//         lVar4 = *(long *)PTR_DAT_0143e2b8;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar4);
		//         }
		//         uVar3 = func_0x00a4aaa0(uVar2,0);
		//         uVar3 = uVar3 ^ 1;
		//         goto code_r0x0072c374;
		//       }
		//     }
		//     uVar3 = 1;
		//   }
		// code_r0x0072c374:
		//   return uVar3 & 1;
		// }
	}

	// RVA: 0x72C514
	public BezierInfo CreateBezierInfo(List<Vector3> points, float minRadius) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$CreateBezierInfo @ 0x72C514
		// // BezierInfo_o Game__CreateBezierInfo (Game_o* __this, System_Collections_Generic_List_Vector3__o* points, float minRadius, const MethodInfo* method);
		//
		// void FUN_0072c514(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x72c514);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x72C818
	public ShootoutInfo CreateShootoutInfo(BezierInfo bezier, Vector3 startPoint, Vector3 endPoint, float speed) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$CreateShootoutInfo @ 0x72C818
		// // ShootoutInfo_o Game__CreateShootoutInfo (Game_o* __this, BezierInfo_o bezier, UnityEngine_Vector3_o startPoint, UnityEngine_Vector3_o endPoint, float speed, const MethodInfo* method);
		//
		// void FUN_0072c818(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x72c818);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x72D2C8
	public void ResetInput() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ResetInput @ 0x72D2C8
		// // void Game__ResetInput (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072d2c8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x72d2c8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x72D2D8
	public virtual void InputLoop() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$InputLoop @ 0x72D2D8
		// // void Game__InputLoop (Game_o* __this, const MethodInfo* method);
		//
		// void FUN_0072d2d8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x72d2d8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x72DC74
	private bool IsShootStart(Vector3 moveStart, Vector3 moveEnd, float minDistance) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$IsShootStart @ 0x72DC74
		// // bool Game__IsShootStart (Game_o* __this, UnityEngine_Vector3_o moveStart, UnityEngine_Vector3_o moveEnd, float minDistance, const MethodInfo* method);
		//
		// long FUN_0072dc74(undefined8 param_1)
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
		//   FUN_008f1c98(param_1,0);
		//   uVar3 = FUN_00908a54();
		//   if ((uVar3 & 1) == 0) {
		//     uVar2 = *(undefined8 *)PTR_DAT_01438a50;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar2,0);
		//     uVar3 = FUN_00908a54();
		//     if ((uVar3 & 1) == 0) {
		//       uVar2 = *(undefined8 *)PTR_DAT_0144ba00;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar2,0);
		//       uVar3 = FUN_00908a54();
		//       if ((uVar3 & 1) == 0) {
		//         uVar2 = *(undefined8 *)PTR_DAT_014287e0;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar2,0);
		//         uVar3 = FUN_00908a54();
		//         if ((uVar3 & 1) == 0) {
		//           uVar2 = *(undefined8 *)PTR_DAT_01429d88;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar2,0);
		//           uVar3 = FUN_00908a54();
		//           if ((uVar3 & 1) == 0) {
		//             uVar2 = *(undefined8 *)PTR_DAT_01437fb8;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             FUN_008f1c98(uVar2,0);
		//             uVar3 = FUN_00908a54();
		//             if ((uVar3 & 1) == 0) {
		//               uVar2 = *(undefined8 *)PTR_DAT_0143ab30;
		//               if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                  (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                 FUN_005013d0();
		//               }
		//               FUN_008f1c98(uVar2,0);
		//               uVar3 = FUN_00908a54();
		//               if ((uVar3 & 1) == 0) {
		//                 uVar2 = *(undefined8 *)PTR_DAT_01461748;
		//                 if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                    (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                   FUN_005013d0();
		//                 }
		//                 FUN_008f1c98(uVar2,0);
		//                 uVar3 = FUN_00908a54();
		//                 if ((uVar3 & 1) == 0) {
		//                   uVar2 = *(undefined8 *)PTR_DAT_014416b0;
		//                   if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                      (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                     FUN_005013d0();
		//                   }
		//                   FUN_008f1c98(uVar2,0);
		//                   uVar3 = FUN_00908a54();
		//                   if ((uVar3 & 1) == 0) {
		//                     uVar2 = *(undefined8 *)PTR_DAT_01451ff0;
		//                     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                        (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                       FUN_005013d0();
		//                     }
		//                     FUN_008f1c98(uVar2,0);
		//                     uVar3 = FUN_00908a54();
		//                     if ((uVar3 & 1) == 0) {
		//                       uVar2 = *(undefined8 *)PTR_DAT_014578e8;
		//                       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                          (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                         FUN_005013d0();
		//                       }
		//                       FUN_008f1c98(uVar2,0);
		//                       uVar3 = FUN_00908a54();
		//                       if ((uVar3 & 1) == 0) {
		//                         uVar2 = *(undefined8 *)PTR_DAT_0145f5c8;
		//                         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                            (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                           FUN_005013d0();
		//                         }
		//                         FUN_008f1c98(uVar2,0);
		//                         uVar3 = FUN_00908a54();
		//                         if ((uVar3 & 1) == 0) {
		//                           while( true ) {
		//                             uVar2 = *(undefined8 *)PTR_DAT_0145ab70;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014233a8);
		//                               FUN_007cdd90(plVar4,0);
		//                               goto code_r0x0072d51c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0144c6e8;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01434f00);
		//                               FUN_007c276c(plVar4,0);
		//                               goto code_r0x0072d51c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0143f468;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01449690);
		//                               FUN_007cae90(plVar4,0);
		//                               goto code_r0x0072d51c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0144f9d0;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014344c8);
		//                               FUN_0078a310(plVar4,0);
		//                               goto code_r0x0072d51c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01457c58;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             uVar3 = FUN_00908a54();
		//                             if ((uVar3 & 1) != 0) {
		//                               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01455258);
		//                               func_0x00d2cc40(plVar4,*(undefined8 *)PTR_DAT_0145bf30);
		//                               goto code_r0x0072d51c;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_0143ae30;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             lVar8 = *unaff_x24;
		//                             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             uVar3 = FUN_007ca538();
		//                             if ((uVar3 & 1) != 0) {
		//                               if (((*(byte *)(*unaff_x24 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(*unaff_x24 + 0xd8) == 0)) {
		//                                 FUN_005013d0();
		//                               }
		//                               lVar8 = FUN_007ca264();
		//                               lVar1 = *unaff_x23;
		//                               uVar2 = *(undefined8 *)PTR_DAT_0143eba0;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                               if (lVar8 == 0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if (*(int *)(lVar8 + 0x18) == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               lVar1 = *(long *)(lVar8 + 0x20);
		//                               if (plVar5 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if ((lVar1 != 0) &&
		//                                  (lVar6 = FUN_0052cb94(lVar1,*(undefined8 *)(*plVar5 + 0x40)),
		//                                  lVar6 == 0)) {
		//                                 uVar2 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               if ((int)plVar5[3] == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               plVar5[4] = lVar1;
		//                               if (*(uint *)(lVar8 + 0x18) < 2) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               lVar8 = *(long *)(lVar8 + 0x28);
		//                               if ((lVar8 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar2 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               if (*(uint *)(plVar5 + 3) < 2) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               plVar5[5] = lVar8;
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                 (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c();
		//                               }
		//                               if ((unaff_x20 != 0) &&
		//                                  (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                  lVar8 == 0)) {
		//                                 uVar7 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               if ((int)plVar4[3] == 0) {
		//                                 uVar7 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               plVar4[4] = unaff_x20;
		//                               plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                 FUN_004eafa0(lVar8);
		//                               }
		//                               if (plVar5 == (long *)0x0) goto code_r0x0072e6e8;
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 != (long *)0x0) goto code_r0x0072d51c;
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                               FUN_0051e99c(uVar2,0,0);
		//                               goto DAT_0072e6e0;
		//                             }
		//                             uVar2 = *(undefined8 *)PTR_DAT_01454a30;
		//                             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                               FUN_005013d0();
		//                             }
		//                             FUN_008f1c98(uVar2,0);
		//                             lVar8 = *unaff_x24;
		//                             if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             uVar3 = FUN_007ca538();
		//                             lVar8 = *unaff_x24;
		//                             if ((uVar3 & 1) != 0) {
		//                               if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                  (*(int *)(lVar8 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar8);
		//                               }
		//                               lVar8 = FUN_007ca264();
		//                               lVar1 = *unaff_x23;
		//                               uVar2 = *(undefined8 *)PTR_DAT_01460398;
		//                               if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                  (*(int *)(lVar1 + 0xd8) == 0)) {
		//                                 FUN_005013d0(lVar1);
		//                               }
		//                               plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                               plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//                               if (lVar8 == 0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if (*(int *)(lVar8 + 0x18) == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               lVar8 = *(long *)(lVar8 + 0x20);
		//                               if (plVar5 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               if ((lVar8 != 0) &&
		//                                  (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar5 + 0x40)),
		//                                  lVar1 == 0)) {
		//                                 uVar2 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               if ((int)plVar5[3] == 0) {
		//                                 uVar2 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar2,0,0);
		//                               }
		//                               plVar5[4] = lVar8;
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c(0);
		//                               }
		//                               uVar2 = (**(code **)(*plVar4 + 0x738))
		//                                                 (plVar4,plVar5,*(undefined8 *)(*plVar4 + 0x740));
		//                               plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                               if (plVar4 == (long *)0x0) {
		//                                 FUN_0051ea2c();
		//                               }
		//                               if ((unaff_x20 != 0) &&
		//                                  (lVar8 = FUN_0052cb94(unaff_x20,*(undefined8 *)(*plVar4 + 0x40)),
		//                                  lVar8 == 0)) {
		//                                 uVar7 = FUN_0051fe50();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               if ((int)plVar4[3] == 0) {
		//                                 uVar7 = FUN_0051f84c();
		//                                 FUN_0051e99c(uVar7,0,0);
		//                               }
		//                               plVar4[4] = unaff_x20;
		//                               plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                               lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                               if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                                 FUN_004eafa0(lVar8);
		//                               }
		//                               if (plVar5 == (long *)0x0) goto code_r0x0072e6e8;
		//                               plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                               if (plVar4 != (long *)0x0) goto code_r0x0072d51c;
		//                               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                               uVar2 = FUN_0051f818(in_stack_00000008);
		//                               FUN_0051e99c(uVar2,0,0);
		//                               goto DAT_0072e6e0;
		//                             }
		//                             if (((*(ushort *)(lVar8 + 0x126) >> 9 & 1) != 0) &&
		//                                (*(int *)(lVar8 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar8);
		//                             }
		//                             lVar8 = FUN_007ca298();
		//                             lVar1 = *unaff_x23;
		//                             if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                                (*(int *)(lVar1 + 0xd8) == 0)) {
		//                               FUN_005013d0(lVar1);
		//                             }
		//                             uVar3 = FUN_008f1d38(lVar8,0,0);
		//                             if ((uVar3 & 1) != 0) break;
		//                             uVar2 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//                             FUN_004e25e0();
		//                             uVar7 = (**(code **)(*unaff_x21 + 0x198))();
		//                             FUN_004e25e0(uVar2,0);
		//                             FUN_004e26cc(uVar2,uVar7);
		//                             FUN_004e2a50(uVar2,0,uVar7);
		//                             unaff_x19 = FUN_007c3ddc(*(undefined8 *)PTR_DAT_0141f730,uVar2,0);
		//                             unaff_x20 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0142c3a8);
		//                             func_0x009de5b8(unaff_x20,unaff_x19,0);
		//                             FUN_0051e99c(unaff_x20,0,*(undefined8 *)PTR_DAT_01422810);
		//                             FUN_00557724();
		//                           }
		//                           uVar2 = *(undefined8 *)PTR_DAT_01430df8;
		//                           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//                             FUN_005013d0();
		//                           }
		//                           plVar4 = (long *)FUN_008f1c98(uVar2,0);
		//                           plVar5 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//                           if (plVar5 == (long *)0x0) {
		//                             FUN_0051ea2c();
		//                           }
		//                           if ((unaff_x21 != (long *)0x0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//                             uVar2 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           if ((int)plVar5[3] == 0) {
		//                             uVar2 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar2,0,0);
		//                           }
		//                           plVar5[4] = (long)unaff_x21;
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
		//                           lVar1 = *unaff_x24;
		//                           if (((*(byte *)(lVar1 + 0x127) >> 1 & 1) != 0) &&
		//                              (*(int *)(lVar1 + 0xd8) == 0)) {
		//                             FUN_005013d0(lVar1);
		//                           }
		//                           lVar8 = FUN_007ca688(lVar8,unaff_x20,0);
		//                           if (plVar4 == (long *)0x0) {
		//                             FUN_0051ea2c(0);
		//                           }
		//                           if ((lVar8 != 0) &&
		//                              (lVar1 = FUN_0052cb94(lVar8,*(undefined8 *)(*plVar4 + 0x40)),
		//                              lVar1 == 0)) {
		//                             uVar7 = FUN_0051fe50();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           if ((int)plVar4[3] == 0) {
		//                             uVar7 = FUN_0051f84c();
		//                             FUN_0051e99c(uVar7,0,0);
		//                           }
		//                           plVar4[4] = lVar8;
		//                           plVar5 = (long *)FUN_007ca114(uVar2,plVar4,0);
		//                           lVar8 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//                           if ((*(byte *)(lVar8 + 0x126) & 1) == 0) {
		//                             FUN_004eafa0(lVar8);
		//                           }
		//                           if (plVar5 != (long *)0x0) {
		//                             plVar4 = (long *)FUN_0052cb94(plVar5,lVar8);
		//                             if (plVar4 != (long *)0x0) goto code_r0x0072d51c;
		//                             FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar5 + 0x40),lVar8);
		//                             uVar2 = FUN_0051f818(in_stack_00000008);
		//                             FUN_0051e99c(uVar2,0,0);
		// DAT_0072e6e0:
		//                             func_0x005fd748(&stack0x00000008);
		//                           }
		// code_r0x0072e6e8:
		//                           plVar4 = (long *)0x0;
		//                         }
		//                         else {
		//                           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144d128);
		//                           FUN_007c364c(plVar4,0);
		//                         }
		//                       }
		//                       else {
		//                         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144a238);
		//                         FUN_0078a5f8(plVar4,0);
		//                       }
		//                     }
		//                     else {
		//                       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e180);
		//                       FUN_0078a464(plVar4,0);
		//                     }
		//                   }
		//                   else {
		//                     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143ec20);
		//                     FUN_007ca044(plVar4,0);
		//                   }
		//                 }
		//                 else {
		//                   plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01425768);
		//                   FUN_0078a850(plVar4,0);
		//                 }
		//               }
		//               else {
		//                 plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143e8c0);
		//                 FUN_007896d0(plVar4,0);
		//               }
		//             }
		//             else {
		//               plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01429ff0);
		//               FUN_007cdb58(plVar4,0);
		//             }
		//           }
		//           else {
		//             plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01459058);
		//             FUN_007c3260(plVar4,0);
		//           }
		//         }
		//         else {
		//           plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01438238);
		//           FUN_007cd930(plVar4,0);
		//         }
		//       }
		//       else {
		//         plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445090);
		//         FUN_007c2ecc(plVar4,0);
		//       }
		//     }
		//     else {
		//       plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144bf00);
		//       FUN_007cd708(plVar4,0);
		//     }
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_014524c8);
		//     FUN_007c2b10(plVar4,0);
		//   }
		// code_r0x0072d51c:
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

	// RVA: 0x72E65C
	private float CalcHeight(float screenYDistance, bool curved) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$CalcHeight @ 0x72E65C
		// // float Game__CalcHeight (Game_o* __this, float screenYDistance, bool curved, const MethodInfo* method);
		//
		// long FUN_0072e65c(void)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   int in_w8;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long lVar5;
		//   long unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   if (in_w8 == 0) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   *(undefined8 *)(unaff_x23 + 0x20) = unaff_x20;
		//   plVar3 = (long *)FUN_007ca114();
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 != (long *)0x0) {
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar5);
		//     if (plVar4 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar4 = (long *)0x0;
		// code_r0x0072d51c:
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 != (long *)0x0) {
		//     lVar1 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar1 != 0) {
		//       return lVar1;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72E138
	private ShootoutInfo PrepareAndCreateShootoutInfo() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$PrepareAndCreateShootoutInfo @ 0x72E138
		// // ShootoutInfo_o Game__PrepareAndCreateShootoutInfo (Game_o* __this, const MethodInfo* method);
		//
		// long FUN_0072e138(undefined8 *param_1,long param_2)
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
		//   uVar7 = *param_1;
		//   if (((*(byte *)(param_2 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008f1c98(uVar7,0);
		//   uVar2 = FUN_00908a54();
		//   if ((uVar2 & 1) == 0) {
		//     uVar7 = *(undefined8 *)PTR_DAT_014416b0;
		//     if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_008f1c98(uVar7,0);
		//     uVar2 = FUN_00908a54();
		//     if ((uVar2 & 1) == 0) {
		//       uVar7 = *(undefined8 *)PTR_DAT_0145f5c8;
		//       if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_008f1c98(uVar7,0);
		//       uVar2 = FUN_00908a54();
		//       if ((uVar2 & 1) == 0) {
		//         uVar7 = *(undefined8 *)PTR_DAT_0145ab70;
		//         if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_008f1c98(uVar7,0);
		//         uVar2 = FUN_00908a54();
		//         if ((uVar2 & 1) == 0) {
		//           uVar7 = *(undefined8 *)PTR_DAT_0144c6e8;
		//           if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x23 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           FUN_008f1c98(uVar7,0);
		//           uVar2 = FUN_00908a54();
		//           if ((uVar2 & 1) == 0) {
		//             uVar7 = *(undefined8 *)PTR_DAT_0145bf40;
		//             if (((*(byte *)(*unaff_x23 + 0x127) >> 1 & 1) != 0) &&
		//                (*(int *)(*unaff_x23 + 0xd8) == 0)) {
		//               FUN_005013d0();
		//             }
		//             plVar4 = (long *)FUN_008f1c98(uVar7,0);
		//             lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,1);
		//             if (lVar6 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             if ((unaff_x21 != 0) && (lVar1 = FUN_0052cb94(), lVar1 == 0)) {
		//               uVar7 = FUN_0051fe50();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             if (*(int *)(lVar6 + 0x18) == 0) {
		//               uVar7 = FUN_0051f84c();
		//               FUN_0051e99c(uVar7,0,0);
		//             }
		//             *(long *)(lVar6 + 0x20) = unaff_x21;
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             uVar7 = (**(code **)(*plVar4 + 0x738))(plVar4,lVar6,*(undefined8 *)(*plVar4 + 0x740));
		//             plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//             lVar6 = *unaff_x24;
		//             if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//               FUN_005013d0(lVar6);
		//             }
		//             lVar6 = FUN_007ca688();
		//             if (plVar4 == (long *)0x0) {
		//               FUN_0051ea2c(0);
		//             }
		//             if ((lVar6 != 0) &&
		//                (lVar1 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar4 + 0x40)), lVar1 == 0)) {
		//               uVar5 = FUN_0051fe50();
		//               FUN_0051e99c(uVar5,0,0);
		//             }
		//             if ((int)plVar4[3] == 0) {
		//               uVar5 = FUN_0051f84c();
		//               FUN_0051e99c(uVar5,0,0);
		//             }
		//             plVar4[4] = lVar6;
		//             plVar4 = (long *)FUN_007ca114(uVar7,plVar4,0);
		//             lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//             if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//               FUN_004eafa0(lVar6);
		//             }
		//             if (plVar4 != (long *)0x0) {
		//               plVar3 = (long *)FUN_0052cb94(plVar4,lVar6);
		//               if (plVar3 != (long *)0x0) goto code_r0x0072d51c;
		//               FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar6);
		//               uVar7 = FUN_0051f818(in_stack_00000008);
		//               FUN_0051e99c(uVar7,0,0);
		//               func_0x005fd748(&stack0x00000008);
		//             }
		//             plVar3 = (long *)0x0;
		//           }
		//           else {
		//             plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450c00);
		//             FUN_007c24b0(plVar3,0);
		//           }
		//         }
		//         else {
		//           plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01448a50);
		//           FUN_007cdc74(plVar3,0);
		//         }
		//       }
		//       else {
		//         plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01445a70);
		//         FUN_007c34bc(plVar3,0);
		//       }
		//     }
		//     else {
		//       plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420f48);
		//       FUN_007c9ecc(plVar3,0);
		//     }
		//   }
		//   else {
		//     plVar3 = (long *)FUN_0052c8f8(*(undefined8 *)PTR_DAT_01450ed0);
		//     FUN_0078a720(plVar3,0);
		//   }
		// code_r0x0072d51c:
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

	// RVA: 0x72E8C4
	private bool ScanGroundTargets(Vector2 shotStart, Vector2 shotDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$ScanGroundTargets @ 0x72E8C4
		// // bool Game__ScanGroundTargets (Game_o* __this, UnityEngine_Vector2_o shotStart, UnityEngine_Vector2_o shotDirection, const MethodInfo* method);
		//
		// long FUN_0072e8c4(void)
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
		//   FUN_007c276c(plVar3,0);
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

	// RVA: 0x72EAC4
	public virtual void OnTouchStart(BallTouchAction ballAction) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$OnTouchStart @ 0x72EAC4
		// // void Game__OnTouchStart (Game_o* __this, int32_t ballAction, const MethodInfo* method);
		//
		// long FUN_0072eac4(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x23;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_008f1c98(param_1,0);
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//   if (unaff_x23 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x20);
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar4 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar4 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   plVar2[4] = lVar6;
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar6 != 0) && (lVar4 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar4 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(plVar2 + 3) < 2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   plVar2[5] = lVar6;
		//   if (plVar1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (**(code **)(*plVar1 + 0x738))(plVar1,plVar2,*(undefined8 *)(*plVar1 + 0x740));
		//   lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar4 = FUN_0052cb94(), lVar4 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(int *)(lVar6 + 0x18) == 0) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   *(long *)(lVar6 + 0x20) = unaff_x20;
		//   plVar1 = (long *)FUN_007ca114(uVar3,lVar6,0);
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar1 != (long *)0x0) {
		//     plVar2 = (long *)FUN_0052cb94(plVar1,lVar6);
		//     if (plVar2 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar6);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar2 = (long *)0x0;
		// code_r0x0072d51c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     lVar4 = FUN_0052cb94(plVar2,lVar6);
		//     if (lVar4 != 0) {
		//       return lVar4;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72EAC8
	public virtual void OnTouchContinue(BallTouchAction ballAction, Vector3 moveDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$OnTouchContinue @ 0x72EAC8
		// // void Game__OnTouchContinue (Game_o* __this, int32_t ballAction, UnityEngine_Vector3_o moveDirection, const MethodInfo* method);
		//
		// long FUN_0072eac8(void)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x23;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_008f1c98();
		//   plVar2 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
		//   if (unaff_x23 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if (*(int *)(unaff_x23 + 0x18) == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x20);
		//   if (plVar2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar6 != 0) && (lVar4 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar4 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if ((int)plVar2[3] == 0) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   plVar2[4] = lVar6;
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar6 != 0) && (lVar4 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar2 + 0x40)), lVar4 == 0)) {
		//     uVar3 = FUN_0051fe50();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   if (*(uint *)(plVar2 + 3) < 2) {
		//     uVar3 = FUN_0051f84c();
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   plVar2[5] = lVar6;
		//   if (plVar1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = (**(code **)(*plVar1 + 0x738))(plVar1,plVar2,*(undefined8 *)(*plVar1 + 0x740));
		//   lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar4 = FUN_0052cb94(), lVar4 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(int *)(lVar6 + 0x18) == 0) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   *(long *)(lVar6 + 0x20) = unaff_x20;
		//   plVar1 = (long *)FUN_007ca114(uVar3,lVar6,0);
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar1 != (long *)0x0) {
		//     plVar2 = (long *)FUN_0052cb94(plVar1,lVar6);
		//     if (plVar2 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar6);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar2 = (long *)0x0;
		// code_r0x0072d51c:
		//   lVar6 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar6 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar6);
		//   }
		//   if (plVar2 != (long *)0x0) {
		//     lVar4 = FUN_0052cb94(plVar2,lVar6);
		//     if (lVar4 != 0) {
		//       return lVar4;
		//     }
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar6);
		//     uVar3 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar3,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x72EACC
	public virtual void OnTouchEnd(BallTouchAction ballAction, ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$OnTouchEnd @ 0x72EACC
		// // void Game__OnTouchEnd (Game_o* __this, int32_t ballAction, ShootoutInfo_o info, const MethodInfo* method);
		//
		// long FUN_0072eacc(long *param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x23;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_01444778,2);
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
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar1 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar1[5] = lVar6;
		//   if (param_1 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*param_1 + 0x738))(param_1,plVar1,*(undefined8 *)(*param_1 + 0x740));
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
		//     if (plVar5 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar6);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0072d51c:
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

	// RVA: 0x72EAD0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Game$$.ctor @ 0x72EAD0
		// // void Game___ctor (Game_o* __this, const MethodInfo* method);
		//
		// long FUN_0072ead0(long param_1,long *param_2)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long *plVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x23;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   plVar1 = (long *)FUN_005331c4(**(undefined8 **)(param_1 + 0x778),2);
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
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   lVar6 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar6 != 0) && (lVar3 = FUN_0052cb94(lVar6,*(undefined8 *)(*plVar1 + 0x40)), lVar3 == 0)) {
		//     uVar2 = FUN_0051fe50();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   if (*(uint *)(plVar1 + 3) < 2) {
		//     uVar2 = FUN_0051f84c();
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   plVar1[5] = lVar6;
		//   if (param_2 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*param_2 + 0x738))(param_2,plVar1,*(undefined8 *)(*param_2 + 0x740));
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
		//     if (plVar5 != (long *)0x0) goto code_r0x0072d51c;
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40),lVar6);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   plVar5 = (long *)0x0;
		// code_r0x0072d51c:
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
}
