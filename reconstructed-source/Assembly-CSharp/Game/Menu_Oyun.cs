// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3941 | Namespace: (global) | Type: Menu_Oyun
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Oyun : BaseGUIMenu
{
	// Fields
	public static Menu_Oyun current; // 0x0
	public GameObject playerObj; // 0x50
	public RuntimeAnimatorController gkAC; // 0x58
	public RuntimeAnimatorController pAC; // 0x60
	public BitControl img_infoText; // 0x68
	public BitControl totalXP; // 0x70
	public BitControl gainXP; // 0x78
	public BitGroup btn_pause; // 0x80
	public BitGroup btn_LControl; // 0x88
	public BitGroup btn_RControl; // 0x90
	public BitControl pnl_match; // 0x98
	public BitControl pnl_scoreBoard; // 0xA0
	public BitControl pnl_goals1; // 0xA8
	public BitControl pnl_goals2; // 0xB0
	public BitControl pnl_player1; // 0xB8
	public BitControl pnl_player2; // 0xC0
	public BitControl pnl_timer; // 0xC8
	public Texture2D icon_goal; // 0xD0
	public Texture2D icon_extraTime; // 0xD8
	public Texture2D img_handL; // 0xE0
	public Texture2D img_handR; // 0xE8
	public Texture2D img_up; // 0xF0
	public Texture2D img_left; // 0xF8
	public Texture2D img_right; // 0x100
	public Texture2D[] points; // 0x108
	public AudioClip clipScore; // 0x110
	private bool _lowTimeOk; // 0x118
	private float _timerTime; // 0x11C
	private BitControl _timerControl; // 0x120
	private NotifyEvent _timerCallBack; // 0x128
	private int _triggerCount; // 0x130
	public int defScore; // 0x134
	public int offScore; // 0x138
	public int totScore; // 0x13C

	// Properties
	public float timerTime { get; }
	public bool timerIsActive { get; }

	// Methods

	// RVA: 0x542F58
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$OnAwake @ 0x542F58
		// // void Menu_Oyun__OnAwake (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00542f58(void)
		//
		// {
		//   ulong uVar1;
		//   undefined1 in_ZR;
		//   int iVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   undefined8 *unaff_x19;
		//   long unaff_x24;
		//   long *unaff_x25;
		//   int unaff_w26;
		//   long *unaff_x27;
		//
		//   while (!(bool)in_ZR) {
		//     lVar4 = *(long *)(*unaff_x27 + 0x18);
		//     iVar2 = strcmp(*(undefined8 *)(lVar4 + 0x18));
		//     if (iVar2 == 0) {
		//       uVar3 = *(undefined8 *)(lVar4 + 0x10);
		//       iVar2 = strcmp(uVar3);
		//       if ((iVar2 == 0) || (iVar2 = strcmp(uVar3), iVar2 == 0)) {
		//         unaff_w26 = unaff_w26 + 1;
		//       }
		//     }
		//     unaff_x27 = unaff_x27 + 1;
		//     in_ZR = unaff_x25 == unaff_x27;
		//   }
		//   uVar5 = (long)unaff_x25 - unaff_x24 >> 3;
		//   lVar4 = uVar5 - (long)unaff_w26;
		//   uVar1 = lVar4 - 1;
		//   uVar3 = 0;
		//   if ((0 < lVar4) && (uVar1 < uVar5)) {
		//     lVar4 = *(long *)(unaff_x24 + uVar1 * 8);
		//     uVar3 = FUN_005093e8(lVar4,*(undefined8 *)(lVar4 + 0x18));
		//     *unaff_x19 = uVar3;
		//     uVar3 = 1;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x542FAC
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$OnStart @ 0x542FAC
		// // void Menu_Oyun__OnStart (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00542fac(long param_1)
		//
		// {
		//   return *(undefined8 *)(param_1 + 0x28);
		// }
	}

	// RVA: 0x54395C
	public void PlaySound(AudioClip clip) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$PlaySound @ 0x54395C
		// // void Menu_Oyun__PlaySound (Menu_Oyun_o* __this, UnityEngine_AudioClip_o* clip, const MethodInfo* method);
		//
		// void FUN_0054395c(code *param_1,long param_2)
		//
		// {
		//   (*param_1)(param_2 + 0xfc5);
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x543780
	private void CreateTeams() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$CreateTeams @ 0x543780
		// // void Menu_Oyun__CreateTeams (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00543780(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
		//                  undefined8 param_9)
		//
		// {
		//   undefined1 auStack_4a0 [8];
		//   undefined8 uStack_498;
		//   undefined8 uStack_490;
		//   undefined8 uStack_480;
		//   undefined8 uStack_478;
		//   undefined8 uStack_470;
		//   undefined8 uStack_468;
		//   undefined1 *puStack_460;
		//   undefined1 **ppuStack_458;
		//   undefined1 *puStack_450;
		//   undefined8 uStack_448;
		//   undefined1 *puStack_438;
		//   undefined1 **ppuStack_430;
		//   undefined1 *puStack_428;
		//   undefined4 uStack_420;
		//   undefined4 uStack_41c;
		//   undefined1 auStack_414 [1024];
		//   char cStack_14;
		//
		//   puStack_460 = &stack0x00000010;
		//   uStack_41c = 0xffffff80;
		//   uStack_420 = 0xffffffc8;
		//   puStack_450 = auStack_4a0;
		//   ppuStack_458 = &puStack_460;
		//   uStack_448 = 0xffffff80ffffffc8;
		//   cStack_14 = '\x15';
		//   uStack_498 = param_1;
		//   uStack_490 = param_4;
		//   uStack_480 = param_6;
		//   uStack_478 = param_7;
		//   uStack_470 = param_8;
		//   uStack_468 = param_9;
		//   puStack_438 = puStack_460;
		//   ppuStack_430 = ppuStack_458;
		//   puStack_428 = puStack_450;
		//   vsnprintf(auStack_414,0x400,"object at %p of appr. %lu bytes (%s)\n",&puStack_460);
		//   if (cStack_14 == '\x15') {
		//     FUN_0054f1e4(auStack_414);
		//     return;
		//   }
		//   (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x5439F8
	private void CreatePlayers(Team team, List<Player> players) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$CreatePlayers @ 0x5439F8
		// // void Menu_Oyun__CreatePlayers (Menu_Oyun_o* __this, Team_o* team, System_Collections_Generic_List_Player__o* players, const MethodInfo* method);
		//
		// void FUN_005439f8(long param_1)
		//
		// {
		//   (**(code **)(param_1 + 0x778))(0);
		//                     /* WARNING: Subroutine does not return */
		//   exit(1);
		// }
	}

	// RVA: 0x543C4C
	public void StartGame() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$StartGame @ 0x543C4C
		// // void Menu_Oyun__StartGame (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00543c4c(ulong param_1)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long unaff_x21;
		//
		//   if (param_1 == 0) {
		//     uRam00000000014caa70 = 0;
		//   }
		//   else {
		//     uVar5 = 0;
		//     lVar4 = 0;
		//     do {
		//       uVar6 = *(ulong *)(uVar5 * 0x10 + 0x158dd20);
		//       uVar1 = uVar6 + (*(ulong *)(uVar5 * 0x10 + 0x158dd28) & 0xfffffffffffff000);
		//       if (uVar6 < uVar1) {
		//         lVar7 = 0;
		//         do {
		//           uVar2 = uVar6 >> 0x12;
		//           uVar3 = uVar6 >> 0xc;
		//           uVar6 = uVar6 + 0x1000;
		//           if ((1L << (uVar3 & 0x3f) & *(ulong *)(unaff_x21 + (uVar2 & 0x7fff) * 8)) != 0) {
		//             lVar7 = lVar7 + 1;
		//           }
		//         } while (uVar6 < uVar1);
		//       }
		//       else {
		//         lVar7 = 0;
		//       }
		//       uVar5 = (ulong)((int)uVar5 + 1);
		//       lVar4 = lVar7 + lVar4;
		//     } while (uVar5 < param_1);
		//     uRam00000000014caa70 = lVar4 * 0x1000;
		//   }
		//   if (iRam00000000014caa78 == 2) {
		//     FUN_00543d70("%lu bytes in heap blacklisted for interior pointers\n");
		//   }
		//   if (uRam00000000014caa70 != 0) {
		//     uVar5 = 0;
		//     if (uRam00000000014caa70 != 0) {
		//       uVar5 = uRam0000000001507840 / uRam00000000014caa70;
		//     }
		//     puRam0000000001462768 = (undefined *)(uVar5 << 0xc);
		//   }
		//   if (puRam0000000001462768 < (undefined *)0x3000) {
		//     puRam0000000001462768 = (undefined *)0x3000;
		//   }
		//   else if (&UNK_01000001 <= puRam0000000001462768) {
		//     puRam0000000001462768 = (undefined *)0x1000000;
		//   }
		//   return;
		// }
	}

	// RVA: 0x543F08
	private void Pause_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$Pause_Click @ 0x543F08
		// // void Menu_Oyun__Pause_Click (Menu_Oyun_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00543f08(ulong param_1,ulong param_2)
		//
		// {
		//   long in_x9;
		//   ulong uVar1;
		//
		//   param_1 = param_1 >> 6;
		//   uVar1 = 1L << (param_2 >> 0xc & 0x3f);
		//   if ((*(ulong *)(*(long *)(in_x9 + 0xa50) + param_1 * 8) & uVar1) == 0) {
		//     return;
		//   }
		//   *(ulong *)(lRam00000000014caa58 + param_1 * 8) =
		//        *(ulong *)(lRam00000000014caa58 + param_1 * 8) | uVar1;
		//   return;
		// }
	}

	// RVA: 0x543F7C
	public void LButton_Click(object sender, Vector2 v) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$LButton_Click @ 0x543F7C
		// // void Menu_Oyun__LButton_Click (Menu_Oyun_o* __this, Il2CppObject* sender, UnityEngine_Vector2_o v, const MethodInfo* method);
		//
		// void FUN_00543f7c(long param_1,ulong param_2)
		//
		// {
		//   ulong uVar1;
		//   long in_x9;
		//   ulong uVar2;
		//   long in_x10;
		//   long lVar3;
		//   long *in_x12;
		//
		//   do {
		//     lVar3 = *in_x12;
		//     if (lVar3 == in_x9) break;
		//     in_x12 = (long *)(lVar3 + in_x10);
		//   } while (*(long *)(lVar3 + 0x2010) != param_1);
		//   uVar1 = param_2 >> 0xc & 0x1fffff;
		//   if (*(long *)(lVar3 + (param_2 >> 0xc & 0x3ff) * 8) == 0) {
		//     uVar2 = 1L << (param_2 >> 0xc & 0x3f);
		//   }
		//   else {
		//     uVar2 = 1L << (param_2 >> 0xc & 0x3f);
		//     if ((*(ulong *)(lRam00000000014caa60 + (uVar1 >> 6) * 8) & uVar2) == 0) {
		//       return;
		//     }
		//   }
		//   uVar1 = uVar1 >> 6;
		//   *(ulong *)(lRam00000000014caa68 + uVar1 * 8) =
		//        *(ulong *)(lRam00000000014caa68 + uVar1 * 8) | uVar2;
		//   return;
		// }
	}

	// RVA: 0x54420C
	public void RButton_Click(object sender, Vector2 v) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$RButton_Click @ 0x54420C
		// // void Menu_Oyun__RButton_Click (Menu_Oyun_o* __this, Il2CppObject* sender, UnityEngine_Vector2_o v, const MethodInfo* method);
		//
		// void FUN_0054420c(undefined4 param_1,undefined8 param_2)
		//
		// {
		//   undefined4 uVar1;
		//   int unaff_w19;
		//   long unaff_x21;
		//
		//   uRam00000000014caa80 = FUN_005449b0(param_1,param_2,0,1);
		//   uVar1 = FUN_00544958();
		//   uRam00000000014caa84 = FUN_005449b0(uVar1,(long)(int)(unaff_w19 << 2 | 0x102),0,1);
		//   if (*(int *)(unaff_x21 + 0xa90) != 0) {
		//     uRam00000000014caa98 = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x544138
	public void ShowControls(bool show) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$ShowControls @ 0x544138
		// // void Menu_Oyun__ShowControls (Menu_Oyun_o* __this, bool show, const MethodInfo* method);
		//
		// void FUN_00544138(void)
		//
		// {
		//   char cVar1;
		//   bool bVar2;
		//   uint uVar3;
		//   char cVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   uint unaff_w19;
		//   undefined8 unaff_x22;
		//
		//   if (iRam00000000014caa90 != 0) {
		//     do {
		//       cVar4 = (char)uRam00000000014caa98;
		//       cVar1 = '\x01';
		//       bVar2 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//       if (bVar2) {
		//         uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//         cVar1 = ExclusiveMonitorsStatus();
		//       }
		//     } while (cVar1 != '\0');
		//     if (cVar4 != '\0') {
		//       FUN_00544820();
		//     }
		//   }
		//   if (iRam00000000014caa7c == 0) {
		//     iRam00000000014caa7c = 1;
		//     lVar5 = getenv("GC_IGNORE_GCJ_INFO");
		//     if ((iRam00000000014caa78 != 0) && (lVar5 != 0)) {
		//       FUN_00543d70("Gcj-style type information is disabled!\n");
		//     }
		//     uVar3 = uRam0000000001462790;
		//     *(undefined8 *)((long)(int)unaff_w19 * 8 + 0x15078f0) = unaff_x22;
		//     if (uVar3 <= unaff_w19) {
		//       (*pcRam0000000001462778)("GC_init_gcj_malloc: bad index");
		//                     /* WARNING: Subroutine does not return */
		//       abort();
		//     }
		//     uRam00000000014caa88 = FUN_00544958();
		//     if (lVar5 == 0) {
		//       uRam00000000014caa80 = FUN_005449b0(uRam00000000014caa88,0xffffffffffffffeb,0,1);
		//       uVar6 = FUN_00544958();
		//       uRam00000000014caa84 = FUN_005449b0(uVar6,(long)(int)(unaff_w19 << 2 | 0x102),0,1);
		//     }
		//     else {
		//       uRam00000000014caa84 = FUN_005449b0(uRam00000000014caa88,0,1,1);
		//       uRam00000000014caa80 = uRam00000000014caa84;
		//     }
		//   }
		//   if (iRam00000000014caa90 != 0) {
		//     uRam00000000014caa98 = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x5443C8
	public void UpdatePlayerPanels() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$UpdatePlayerPanels @ 0x5443C8
		// // void Menu_Oyun__UpdatePlayerPanels (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_005443c8(long param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   long lVar3;
		//   char *pcVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long unaff_x23;
		//
		//   if (param_1 != 0) {
		//     iRam0000000001462780 = 1;
		//   }
		//   lVar2 = getenv("GC_DONT_GC");
		//   if (lVar2 != 0) {
		//     uRam00000000014caeb0 = 1;
		//   }
		//   lVar2 = getenv("GC_PRINT_BACK_HEIGHT");
		//   if (lVar2 != 0) {
		//     uRam00000000014caf84 = 1;
		//   }
		//   lVar2 = getenv("GC_NO_BLACKLIST_WARNING");
		//   if (lVar2 != 0) {
		//     lRam00000000014629a8 = 0x7fffffffffffffff;
		//   }
		//   lVar2 = getenv("GC_TRACE");
		//   if (lVar2 != 0) {
		//     (*pcRam0000000001462788)("GC Warning: Tracing not enabled: Ignoring GC_TRACE value\n",0);
		//   }
		//   lVar3 = getenv("GC_PAUSE_TIME_TARGET");
		//   lVar2 = lRam00000000014629c0;
		//   if ((lVar3 != 0) && (lVar2 = atol(), lVar2 < 5)) {
		//     (*pcRam0000000001462788)
		//               ("GC Warning: GC_PAUSE_TIME_TARGET environment variable value too small or bad syntax: Ignoring\n"
		//                ,0);
		//     lVar2 = lRam00000000014629c0;
		//   }
		//   lRam00000000014629c0 = lVar2;
		//   lVar2 = getenv("GC_FULL_FREQUENCY");
		//   if ((lVar2 != 0) && (iVar1 = atoi(), 0 < iVar1)) {
		//     iRam00000000014629b0 = iVar1;
		//   }
		//   lVar3 = getenv("GC_LARGE_ALLOC_WARN_INTERVAL");
		//   lVar2 = lRam00000000014629a8;
		//   if ((lVar3 != 0) && (lVar2 = atol(), lVar2 < 1)) {
		//     (*pcRam0000000001462788)
		//               ("GC Warning: GC_LARGE_ALLOC_WARN_INTERVAL environment variable has bad value: Ignoring\n"
		//                ,0);
		//     lVar2 = lRam00000000014629a8;
		//   }
		//   lRam00000000014629a8 = lVar2;
		//   lVar2 = getenv("GC_FREE_SPACE_DIVISOR");
		//   if ((lVar2 != 0) && (iVar1 = atoi(), 0 < iVar1)) {
		//     lRam00000000014629b8 = (long)iVar1;
		//   }
		//   pcVar4 = (char *)getenv("GC_UNMAP_THRESHOLD");
		//   if (pcVar4 != (char *)0x0) {
		//     if ((*pcVar4 == '0') && (pcVar4[1] == '\0')) {
		//       iRam00000000014629a0 = 0;
		//     }
		//     else {
		//       iVar1 = atoi();
		//       if (0 < iVar1) {
		//         iRam00000000014629a0 = iVar1;
		//       }
		//     }
		//   }
		//   pcVar4 = (char *)getenv("GC_FORCE_UNMAP_ON_GCOLLECT");
		//   if (pcVar4 != (char *)0x0) {
		//     if (*pcVar4 == '0') {
		//       uRam00000000014caf88 = (uint)(pcVar4[1] != '\0');
		//     }
		//     else {
		//       uRam00000000014caf88 = 1;
		//     }
		//   }
		//   pcVar4 = (char *)getenv("GC_USE_ENTIRE_HEAP");
		//   if (pcVar4 != (char *)0x0) {
		//     if (*pcVar4 == '0') {
		//       uRam00000000014caad4 = (uint)(pcVar4[1] != '\0');
		//     }
		//     else {
		//       uRam00000000014caad4 = 1;
		//     }
		//   }
		//   uRam0000000001507820 = clock();
		//   FUN_0054ef68();
		//   if (iRam0000000001462780 != 0) {
		//     uRam00000000014627d0 = 0xfffffffffffffff8;
		//   }
		//   FUN_0054d988(0x1507840,0x1719d20);
		//   FUN_0054d988(0x14627a0,0x14629a0);
		//   if (lRam00000000014cb2a8 == 0) {
		//     lRam00000000014cb2a8 = FUN_0054efd4();
		//   }
		//   if ((iRam00000000014caaa0 != 0) || (lVar2 = getenv("GC_ENABLE_INCREMENTAL"), lVar2 != 0)) {
		//     if (iRam00000000014caa78 == 2) {
		//       FUN_00543d70("Initializing MANUAL_VDB...\n");
		//     }
		//     iRam00000000014caaa0 = 1;
		//   }
		//   FUN_00544f90();
		//   FUN_00543b40();
		//   FUN_0054caac(0x1000);
		//   lVar2 = getenv("GC_INITIAL_HEAP_SIZE");
		//   if (lVar2 == 0) {
		//     uVar5 = 0x40000;
		//   }
		//   else {
		//     uVar5 = FUN_0054ee80(lVar2);
		//     if (uVar5 < 0x40001) {
		//       (*pcRam0000000001462788)("GC Warning: Bad initial heap size %s - ignoring it.\n",lVar2);
		//     }
		//   }
		//   lVar2 = getenv("GC_MAXIMUM_HEAP_SIZE");
		//   if (lVar2 != 0) {
		//     uVar6 = FUN_0054ee80(lVar2);
		//     if (uVar6 < uVar5) {
		//       (*pcRam0000000001462788)("GC Warning: Bad maximum heap size %s - ignoring it.\n",lVar2);
		//     }
		//     uRam00000000014cafa8 = uVar6;
		//     if (lRam00000000014cafb0 == 0) {
		//       lRam00000000014cafb0 = 2;
		//     }
		//   }
		//   iVar1 = FUN_00549570(uVar5 >> 0xc);
		//   if (iVar1 == 0) {
		//     FUN_005438a4("Can\'t start up: not enough memory\n");
		//     (*pcRam0000000001462778)(0);
		//                     /* WARNING: Subroutine does not return */
		//     exit(1);
		//   }
		//   lRam0000000001507848 = lRam0000000001507848 + uVar5;
		//   if (iRam0000000001462780 == 0) {
		//     if (cRam000000000150cd20 == '\0') {
		//       cRam000000000150cd20 = '\x01';
		//       uRam0000000001507af0 = 1;
		//     }
		//   }
		//   else {
		//     memset(0x150cd20,1,0x1000);
		//   }
		//   FUN_0054ed04();
		//   *(undefined4 *)(unaff_x23 + 0xad0) = 1;
		//   FUN_0054f064();
		//   if (iRam00000000014caf80 != 0) {
		//     FUN_00548774(0);
		//   }
		//   if ((iRam00000000014cb2b0 == 0) || (iRam00000000014caaa0 != 0)) {
		//     FUN_005473dc(FUN_00547114);
		//   }
		//   if (iRam00000000014caec0 == 0) {
		//     return;
		//   }
		//   (*(code *)PTR___cxa_atexit_01461d20)(&UNK_004e15cc,FUN_0054ee60,&__data_start);
		//   return;
		// }
	}

	// RVA: 0x54498C
	public void UpdateScoreBoard() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$UpdateScoreBoard @ 0x54498C
		// // void Menu_Oyun__UpdateScoreBoard (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_0054498c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x544E6C
	public float get_timerTime() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$get_timerTime @ 0x544E6C
		// // float Menu_Oyun__get_timerTime (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00544e6c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x544E74
	public void StartTimer(float duration, NotifyEvent callBack) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$StartTimer @ 0x544E74
		// // void Menu_Oyun__StartTimer (Menu_Oyun_o* __this, float duration, NotifyEvent_o* callBack, const MethodInfo* method);
		//
		// ulong FUN_00544e74(ulong param_1,ulong *param_2)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long *plVar4;
		//
		//   plVar4 = (long *)((param_1 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//   do {
		//     lVar3 = *plVar4;
		//     if (*(ulong *)(lVar3 + 0x2010) == param_1 >> 0x16) break;
		//     plVar4 = (long *)(lVar3 + 0x2018);
		//   } while (lVar3 != lRam00000000015078e8);
		//   uVar1 = *(ulong *)(lVar3 + (param_1 >> 0xc & 0x3ff) * 8);
		//   if (uVar1 < 0x1000) {
		//     if (iRam0000000001462780 != 0) {
		//       if (uVar1 != 0) {
		//         uVar2 = param_1 & 0xfffffffffffff000;
		//         do {
		//           uVar2 = uVar2 + uVar1 * -0x1000;
		//           plVar4 = (long *)((uVar2 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//           do {
		//             lVar3 = *plVar4;
		//             if (lVar3 == lRam00000000015078e8) break;
		//             plVar4 = (long *)(lVar3 + 0x2018);
		//           } while (*(ulong *)(lVar3 + 0x2010) != uVar2 >> 0x16);
		//           uVar1 = *(ulong *)(lVar3 + (uVar2 >> 0xc & 0x3ff) * 8);
		//         } while (uVar1 < 0x1000);
		//         if ((*(byte *)(uVar1 + 0x19) & 1) != 0) {
		//           return 0;
		//         }
		//         if (((*(byte *)(uVar1 + 0x19) >> 2 & 1) == 0) &&
		//            ((long)(param_1 - uVar2) < *(long *)(uVar1 + 0x20))) {
		//           return uVar1;
		//         }
		//       }
		// code_r0x00544f70:
		//       FUN_00543f54();
		//       return 0;
		//     }
		//     if (uVar1 != 0) {
		//       return 0;
		//     }
		//   }
		//   else {
		//     if ((*(byte *)(uVar1 + 0x19) >> 2 & 1) == 0) {
		//       *param_2 = param_1 >> 0xc;
		//       param_2[1] = uVar1;
		//       return uVar1;
		//     }
		//     if (iRam0000000001462780 != 0) goto code_r0x00544f70;
		//   }
		//   FUN_00543ea0();
		//   return 0;
		// }
	}

	// RVA: 0x544FD8
	public void StopTimer() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$StopTimer @ 0x544FD8
		// // void Menu_Oyun__StopTimer (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00544fd8(long param_1)
		//
		// {
		//   long in_x9;
		//   undefined8 in_x10;
		//   long in_x11;
		//   long unaff_x19;
		//
		//   for (; *(undefined8 *)(in_x11 + in_x9) = in_x10, param_1 != 0x4000; param_1 = param_1 + 8) {
		//     in_x10 = *(undefined8 *)(unaff_x19 + 0xa8);
		//     in_x11 = unaff_x19 + param_1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x544FE8
	public bool get_timerIsActive() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$get_timerIsActive @ 0x544FE8
		// // bool Menu_Oyun__get_timerIsActive (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00544fe8(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x544FF8
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$Update @ 0x544FF8
		// // void Menu_Oyun__Update (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00544ff8(void)
		//
		// {
		//   FUN_005438a4();
		//   (*pcRam0000000001462778)(0);
		//                     /* WARNING: Subroutine does not return */
		//   exit(1);
		// }
	}

	// RVA: 0x545178
	public void ShowGoal() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$ShowGoal @ 0x545178
		// // void Menu_Oyun__ShowGoal (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00545178(long *param_1)
		//
		// {
		//   long in_x9;
		//   long in_x10;
		//   long *plVar1;
		//   long in_x11;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   ulong unaff_x21;
		//
		//   do {
		//     if (in_x11 == 0) {
		//       *(long *)(unaff_x19 + 0x2008) = in_x9;
		//       plVar1 = (long *)0x14caab0;
		//       in_x11 = 0;
		// code_r0x005451a4:
		//       *plVar1 = unaff_x19;
		//       *(long *)(unaff_x19 + 0x2000) = in_x11;
		//       *param_1 = unaff_x19;
		//       *unaff_x20 = unaff_x19;
		//       return 1;
		//     }
		//     if (unaff_x21 <= *(ulong *)(in_x11 + 0x2010)) {
		//       *(long *)(unaff_x19 + 0x2008) = in_x10;
		//       plVar1 = (long *)(in_x11 + 0x2008);
		//       goto code_r0x005451a4;
		//     }
		//     param_1 = (long *)(in_x11 + 0x2000);
		//     in_x9 = in_x11;
		//     in_x10 = in_x11;
		//     in_x11 = *(long *)(in_x11 + 0x2000);
		//   } while( true );
		// }
	}

	// RVA: 0x545290
	public void ShowExtraTime() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$ShowExtraTime @ 0x545290
		// // void Menu_Oyun__ShowExtraTime (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00545290(void)
		//
		// {
		//   return 1;
		// }
	}

	// RVA: 0x5453A4
	public void AddScore(ScoreType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$AddScore @ 0x5453A4
		// // void Menu_Oyun__AddScore (Menu_Oyun_o* __this, int32_t type, const MethodInfo* method);
		//
		// void FUN_005453a4(ulong param_1)
		//
		// {
		//   undefined1 in_CY;
		//   code *unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   do {
		//     if ((bool)in_CY) {
		//       if ((*(byte *)(param_1 + 0x19) >> 2 & 1) == 0) {
		//         (*unaff_x20)((unaff_x22 + *(long *)(unaff_x21 + 0x2010) * 0x400) * 0x1000);
		//       }
		// code_r0x005453d4:
		//       unaff_x22 = unaff_x22 + -1;
		//     }
		//     else {
		//       if (param_1 == 0) goto code_r0x005453d4;
		//       unaff_x22 = unaff_x22 - param_1;
		//     }
		//     if (unaff_x22 < 0) {
		//       unaff_x21 = *(long *)(unaff_x21 + 0x2000);
		//       if (unaff_x21 == 0) {
		//         return;
		//       }
		//       unaff_x22 = 0x3ff;
		//     }
		//     param_1 = *(ulong *)(unaff_x21 + unaff_x22 * 8);
		//     in_CY = 0xfff < param_1;
		//   } while( true );
		// }
	}

	// RVA: 0x545414
	private void ShowGainXP(int value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$ShowGainXP @ 0x545414
		// // void Menu_Oyun__ShowGainXP (Menu_Oyun_o* __this, int32_t value, const MethodInfo* method);
		//
		// long FUN_00545414(long param_1,ulong param_2)
		//
		// {
		//   long lVar1;
		//   ulong in_x9;
		//   ulong uVar2;
		//   long in_x10;
		//   ulong uVar3;
		//   long in_x11;
		//   long *plVar4;
		//
		//   plVar4 = (long *)(param_1 + in_x11);
		//   do {
		//     lVar1 = *plVar4;
		//     if (*(ulong *)(lVar1 + 0x2010) == in_x9) break;
		//     plVar4 = (long *)(lVar1 + 0x2018);
		//   } while (lVar1 != in_x10);
		//   if (lVar1 == in_x10) {
		//     lVar1 = lRam00000000014caaa8;
		//     if (lRam00000000014caaa8 != 0) {
		//       do {
		//         if (in_x9 <= *(ulong *)(lVar1 + 0x2010)) {
		//           uVar2 = 0;
		//           goto code_r0x00545478;
		//         }
		//         lVar1 = *(long *)(lVar1 + 0x2000);
		//       } while (lVar1 != 0);
		//     }
		//   }
		//   else if (lVar1 != 0) {
		//     uVar2 = param_2 >> 0xc & 0x3ff;
		// code_r0x00545478:
		//     do {
		//       do {
		//         uVar3 = *(ulong *)(lVar1 + uVar2 * 8);
		//         if (uVar3 < 0x1000) {
		//           uVar3 = 1;
		//         }
		//         else {
		//           if ((*(byte *)(uVar3 + 0x19) >> 2 & 1) == 0) {
		//             return (uVar2 + *(long *)(lVar1 + 0x2010) * 0x400) * 0x1000;
		//           }
		//           uVar3 = *(ulong *)(uVar3 + 0x20) >> 0xc;
		//         }
		//         uVar2 = uVar3 + uVar2;
		//       } while (uVar2 < 0x400);
		//       lVar1 = *(long *)(lVar1 + 0x2000);
		//       uVar2 = 0;
		//     } while (lVar1 != 0);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x543E0C
	private void ShowTotalXP(int value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$ShowTotalXP @ 0x543E0C
		// // void Menu_Oyun__ShowTotalXP (Menu_Oyun_o* __this, int32_t value, const MethodInfo* method);
		//
		// void FUN_00543e0c(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   bool in_ZR;
		//   int iVar3;
		//   ulong uVar4;
		//   int iVar5;
		//   long unaff_x21;
		//
		//   uVar2 = uRam0000000001462a48;
		//   if (!in_ZR) {
		//     (*pcRam0000000001462778)("GC_printf clobbered stack");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   uVar4 = strlen(&stack0x0000010c);
		//   iVar5 = 0;
		//   do {
		//     if (uVar4 <= (ulong)(long)iVar5) {
		//       if (-1 < iVar5) {
		//         return;
		//       }
		//       break;
		//     }
		//     iVar3 = write(uVar2,unaff_x21 + iVar5,uVar4 - (long)iVar5);
		//     iVar1 = 0;
		//     if (iVar3 != -1) {
		//       iVar1 = iVar3;
		//     }
		//     iVar5 = iVar1 + iVar5;
		//   } while (iVar3 != -1);
		//   (*pcRam0000000001462778)("write to GC log failed");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x545658
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$.ctor @ 0x545658
		// // void Menu_Oyun___ctor (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00545658(void)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   memset();
		//   plVar1 = unaff_x19 + unaff_x21;
		//   plVar3 = unaff_x19;
		//   while (plVar1 <= unaff_x19 + (0x200 - unaff_x21)) {
		//     plVar2 = plVar3 + unaff_x21;
		//     *plVar2 = (long)plVar3;
		//     plVar3 = plVar2;
		//     plVar1 = plVar2 + unaff_x21;
		//   }
		//   *unaff_x19 = unaff_x20;
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x545668
	private void <OnStart>b__27_0() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$<OnStart>b__27_0 @ 0x545668
		// // void Menu_Oyun___OnStart_b__27_0 (Menu_Oyun_o* __this, const MethodInfo* method);
		//
		// void FUN_00545668(long param_1)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   long *plVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//
		//   plVar1 = unaff_x19 + unaff_x21;
		//   plVar3 = unaff_x19;
		//   while (plVar1 <= (long *)(param_1 + 0x1000U)) {
		//     plVar2 = plVar3 + unaff_x21;
		//     *plVar2 = (long)plVar3;
		//     plVar3 = plVar2;
		//     plVar1 = plVar2 + unaff_x21;
		//   }
		//   *unaff_x19 = unaff_x20;
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x5456DC
	private void <ShowGoal>b__50_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$<ShowGoal>b__50_0 @ 0x5456DC
		// // void Menu_Oyun___ShowGoal_b__50_0 (Menu_Oyun_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// long * FUN_005456dc(long *param_1)
		//
		// {
		//   long *in_x9;
		//   long *plVar1;
		//   long unaff_x19;
		//
		//   *(long *)(unaff_x19 + 0x20) = unaff_x19;
		//   plVar1 = in_x9;
		//   if (in_x9 < param_1) {
		//     do {
		//       Hint_Prefetch(plVar1 + 0x40,2,0,0);
		//       plVar1[4] = (long)plVar1;
		//       in_x9 = plVar1 + 8;
		//       *plVar1 = (long)(plVar1 + -4);
		//       plVar1 = in_x9;
		//     } while (in_x9 < param_1);
		//   }
		//   return in_x9 + -4;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x5457B0
	private void <ShowExtraTime>b__51_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$<ShowExtraTime>b__51_0 @ 0x5457B0
		// // void Menu_Oyun___ShowExtraTime_b__51_0 (Menu_Oyun_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// void FUN_005457b0(ulong param_1)
		//
		// {
		//   bool bVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long in_x11;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long unaff_x19;
		//   undefined4 unaff_w20;
		//   long unaff_x22;
		//   long unaff_x23;
		//
		//   lVar3 = *(long *)(in_x11 + (param_1 >> 0xc & 0x3ff) * 8);
		//   uVar4 = *(ulong *)(lVar3 + 0x20);
		//   if (uVar4 < 0x801) {
		//     uVar5 = 0;
		//     if (uVar4 != 0) {
		//       uVar5 = 0x1000 / uVar4;
		//     }
		//     uVar5 = (uVar5 * uVar4 >> 4 & 0xffffffff) + 0x40 >> 6;
		//   }
		//   else {
		//     uVar5 = 5;
		//   }
		//   uVar6 = 0;
		//   uVar7 = 1;
		//   do {
		//     *(undefined8 *)(lVar3 + uVar6 * 8 + 0x40) = 0xffffffffffffffff;
		//     bVar1 = uVar7 < uVar5;
		//     uVar6 = uVar7;
		//     uVar7 = (ulong)((int)uVar7 + 1);
		//   } while (bVar1);
		//   uVar5 = 0;
		//   if (uVar4 != 0) {
		//     uVar5 = 0x1000 / uVar4;
		//   }
		//   *(ulong *)(lVar3 + 0x38) = uVar5;
		//   uVar2 = FUN_00545590(param_1,unaff_x19 << 1,unaff_w20,
		//                        *(undefined8 *)(*(long *)(unaff_x22 + unaff_x23 * 0x20) + unaff_x19 * 8));
		//   *(undefined8 *)(*(long *)(unaff_x22 + unaff_x23 * 0x20) + unaff_x19 * 8) = uVar2;
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x54582C
	private void <ShowExtraTime>b__51_1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$<ShowExtraTime>b__51_1 @ 0x54582C
		// // void Menu_Oyun___ShowExtraTime_b__51_1 (Menu_Oyun_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// void FUN_0054582c(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   *(undefined8 *)(*(long *)(unaff_x22 + unaff_x21) + unaff_x19 * 8) = param_1;
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x545848
	private void <ShowGainXP>b__56_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$<ShowGainXP>b__56_0 @ 0x545848
		// // void Menu_Oyun___ShowGainXP_b__56_0 (Menu_Oyun_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// long FUN_00545848(ulong param_1,undefined4 param_2,undefined4 param_3)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   undefined4 uVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   int iVar6;
		//
		//   uVar4 = param_1 + 0xfff >> 0xc;
		//   if (0xffffffffffffefff < param_1) {
		//     uVar4 = 0xfffffffffffff;
		//   }
		//   if (uVar4 >> 0x33 != 0) {
		//     return 0;
		//   }
		//   if (0x20 < uVar4) {
		//     if (uVar4 < 0x100) {
		//       iVar6 = (int)uVar4 + -0x20;
		//       iVar1 = (int)uVar4 + -0x19;
		//       if (-1 < iVar6) {
		//         iVar1 = iVar6;
		//       }
		//       uVar4 = (ulong)((iVar1 >> 3) + 0x20);
		//     }
		//     else {
		//       uVar4 = 0x3c;
		//     }
		//   }
		//   lVar2 = FUN_00546820(param_1,param_2,param_3,uVar4 & 0xffffffff,0);
		//   if (lVar2 != 0) {
		//     return lVar2;
		//   }
		//   if (iRam00000000014caeb0 == 0 && iRam00000000014caad4 == 0) {
		//     uVar3 = 1;
		//     iVar1 = 0x3c;
		//     if ((uRam0000000001507840 - lRam0000000001507860 < uRam0000000001507848) ||
		//        (iVar1 = 0x3c, iRam00000000014caaa0 != 0)) goto code_r0x005458f0;
		//     iVar1 = FUN_00546cc8();
		//     if (iVar1 == 0) goto code_r0x005458e8;
		//     if (uRam00000000015078a0 <= uRam0000000001507840 >> 4) {
		//       iVar1 = 0x3c;
		//       uVar5 = uRam0000000001507868;
		//       do {
		//         uVar5 = *(long *)((long)iVar1 * 8 + 0x14cacc0) + uVar5;
		//         if (uRam0000000001507870 <= uVar5) goto code_r0x005459bc;
		//         iVar1 = iVar1 + -1;
		//       } while (-1 < iVar1);
		//       iVar1 = 0;
		// code_r0x005459bc:
		//       uVar3 = 1;
		//       if (0 < iVar1) {
		//         uVar3 = 2;
		//       }
		//       goto code_r0x005458f0;
		//     }
		//     iVar1 = 0;
		//   }
		//   else {
		// code_r0x005458e8:
		//     iVar1 = 0x3c;
		//   }
		//   uVar3 = 1;
		// code_r0x005458f0:
		//   iVar6 = (int)uVar4;
		//   if (iVar6 < 0x20) {
		//     iVar6 = iVar6 + 1;
		//   }
		//   while( true ) {
		//     if (iVar1 < iVar6) {
		//       return 0;
		//     }
		//     lVar2 = FUN_00546820(param_1,param_2,param_3,iVar6,uVar3);
		//     if (lVar2 != 0) break;
		//     iVar6 = iVar6 + 1;
		//   }
		//   return lVar2;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x545880
	private void <ShowGainXP>b__56_1(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Oyun$$<ShowGainXP>b__56_1 @ 0x545880
		// // void Menu_Oyun___ShowGainXP_b__56_1 (Menu_Oyun_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// long FUN_00545880(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   int iVar4;
		//   ulong unaff_x22;
		//
		//   if ((unaff_x22 >> 0x33 & 1) != 0) {
		//     return 0;
		//   }
		//   if (0x20 < unaff_x22) {
		//     if (unaff_x22 < 0x100) {
		//       iVar4 = (int)unaff_x22 + -0x20;
		//       iVar1 = (int)unaff_x22 + -0x19;
		//       if (-1 < iVar4) {
		//         iVar1 = iVar4;
		//       }
		//       unaff_x22 = (ulong)((iVar1 >> 3) + 0x20);
		//     }
		//     else {
		//       unaff_x22 = 0x3c;
		//     }
		//   }
		//   lVar2 = FUN_00546820();
		//   if (lVar2 != 0) {
		//     return lVar2;
		//   }
		//   if (iRam00000000014caeb0 == 0 && iRam00000000014caad4 == 0) {
		//     iVar1 = 0x3c;
		//     if ((uRam0000000001507840 - lRam0000000001507860 < uRam0000000001507848) ||
		//        (iVar1 = 0x3c, iRam00000000014caaa0 != 0)) goto code_r0x005458f0;
		//     iVar1 = FUN_00546cc8();
		//     if (iVar1 != 0) {
		//       if (uRam0000000001507840 >> 4 < uRam00000000015078a0) {
		//         iVar1 = 0;
		//       }
		//       else {
		//         iVar1 = 0x3c;
		//         uVar3 = uRam0000000001507868;
		//         do {
		//           uVar3 = *(long *)((long)iVar1 * 8 + 0x14cacc0) + uVar3;
		//           if (uRam0000000001507870 <= uVar3) goto code_r0x005458f0;
		//           iVar1 = iVar1 + -1;
		//         } while (-1 < iVar1);
		//         iVar1 = 0;
		//       }
		//       goto code_r0x005458f0;
		//     }
		//   }
		//   iVar1 = 0x3c;
		// code_r0x005458f0:
		//   iVar4 = (int)unaff_x22;
		//   if (iVar4 < 0x20) {
		//     iVar4 = iVar4 + 1;
		//   }
		//   while( true ) {
		//     if (iVar1 < iVar4) {
		//       return 0;
		//     }
		//     lVar2 = FUN_00546820();
		//     if (lVar2 != 0) break;
		//     iVar4 = iVar4 + 1;
		//   }
		//   return lVar2;
		// }
	}
}
