// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3952 | Namespace: (global) | Type: Menu_TakimSec
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_TakimSec : BaseGUIMenu
{
	// Fields
	public static Menu_TakimSec current; // 0x0
	public GridController grid; // 0x50
	public BitControl btn_n; // 0x58
	public BitControl btn_b; // 0x60
	private DataOrg _org; // 0x68
	private DataTeam _myTeam; // 0x70
	private List<DataTeam> _teams; // 0x78
	private int _limit; // 0x80
	private int _start; // 0x84
	private GridRow _selRow; // 0x88

	// Methods

	// RVA: 0x5500B8
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$OnAwake @ 0x5500B8
		// // void Menu_TakimSec__OnAwake (Menu_TakimSec_o* __this, const MethodInfo* method);
		//
		// void FUN_005500b8(undefined8 param_1,undefined8 param_2,undefined8 param_3,
		//                  code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x005500d4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)("GC Warning: Duplicate suspend signal in thread %p\n",param_1);
		//   return;
		// }
	}

	// RVA: 0x550114
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$OnStart @ 0x550114
		// // void Menu_TakimSec__OnStart (Menu_TakimSec_o* __this, const MethodInfo* method);
		//
		// void FUN_00550114(void)
		//
		// {
		//   ulong unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//
		//   while ((*unaff_x22 != 0 && (*(ulong *)(unaff_x23 + 0x2f0) == unaff_x20))) {
		//     sigsuspend();
		//   }
		//   if (iRam00000000014cb300 != 0) {
		//     sem_post(0x1507810);
		//     *(ulong *)(unaff_x21 + 0x10) = unaff_x20 | 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x550264
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$OnShow @ 0x550264
		// // void Menu_TakimSec__OnShow (Menu_TakimSec_o* __this, const MethodInfo* method);
		//
		// void FUN_00550264(void)
		//
		// {
		//   undefined4 in_w8;
		//
		//   if (iRam00000000014caa78 != 0) {
		//     FUN_00543d70("pthread_kill failed at suspend: errcode= %d\n",in_w8);
		//   }
		//   (*pcRam0000000001462778)("pthread_kill failed at suspend");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x55061C
	private void Btn_n1_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$Btn_n1_MouseClick @ 0x55061C
		// // void Menu_TakimSec__Btn_n1_MouseClick (Menu_TakimSec_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0055061c(void)
		//
		// {
		//   int iVar1;
		//   char *pcVar2;
		//   uint in_w8;
		//   long in_x9;
		//   long unaff_x20;
		//   uint uStack0000000000000000;
		//   long lStack0000000000000008;
		//
		//   lStack0000000000000008 = in_x9 + 0x160;
		//   uStack0000000000000000 = in_w8 & 0xfffffffb;
		//   iVar1 = FUN_0055512c();
		//   if (iVar1 != 0) {
		//     (*pcRam0000000001462778)("Cannot set SIG_THR_RESTART handler");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   iVar1 = sigfillset(0x14cb308);
		//   if (iVar1 != 0) {
		//     (*pcRam0000000001462778)("sigfillset failed");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   FUN_0054ff04(0x14cb308);
		//   iVar1 = sigdelset(0x14cb308,*(undefined4 *)(unaff_x20 + 0xa5c));
		//   if (iVar1 != 0) {
		//     (*pcRam0000000001462778)("sigdelset failed");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   pcVar2 = (char *)getenv("GC_RETRY_SIGNALS");
		//   if (pcVar2 != (char *)0x0) {
		//     if (*pcVar2 == '0') {
		//       uRam00000000014cb300 = (uint)(pcVar2[1] != '\0');
		//     }
		//     else {
		//       uRam00000000014cb300 = 1;
		//     }
		//   }
		//   if ((uRam00000000014cb300 != 0) && (iRam00000000014caa78 != 0)) {
		//     FUN_00543d70("Will retry suspend and restart signals if necessary\n");
		//   }
		//   FUN_0054ff74();
		//   return;
		// }
	}

	// RVA: 0x5506B4
	private void Btn_b1_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$Btn_b1_MouseClick @ 0x5506B4
		// // void Menu_TakimSec__Btn_b1_MouseClick (Menu_TakimSec_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005506b4(void)
		//
		// {
		//   int in_w8;
		//
		//   if ((in_w8 != 0) && (iRam00000000014caa78 != 0)) {
		//     FUN_00543d70("Will retry suspend and restart signals if necessary\n");
		//   }
		//   FUN_0054ff74();
		//   return;
		// }
	}

	// RVA: 0x550390
	private void LoadTeams(GridController grid, int start) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$LoadTeams @ 0x550390
		// // void Menu_TakimSec__LoadTeams (Menu_TakimSec_o* __this, GridController_o* grid, int32_t start, const MethodInfo* method);
		//
		// int FUN_00550390(void)
		//
		// {
		//   int iVar1;
		//   int unaff_w19;
		//   code *unaff_x20;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   ulong unaff_x28;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     sem_getvalue();
		//     if (in_stack_00000008._4_4_ == unaff_w19) break;
		//     if (unaff_x25 <= unaff_x28) {
		//       iVar1 = (*unaff_x20)();
		//       if (*(int *)(unaff_x26 + 0xa78) != 0) {
		//         FUN_00543d70();
		//       }
		//       sem_getvalue();
		//       if (iVar1 < unaff_w19 - in_stack_00000008._4_4_) {
		//         (**(code **)(unaff_x27 + 0x788))();
		//         unaff_x28 = 0;
		//         unaff_w19 = in_stack_00000008._4_4_ + iVar1;
		//       }
		//       else {
		//         unaff_x28 = 0;
		//       }
		//     }
		//     usleep(3000);
		//     unaff_x28 = unaff_x28 + 3000;
		//   }
		//   return unaff_w19;
		// }
	}

	// RVA: 0x5507C8
	private void Row_MouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$Row_MouseClick @ 0x5507C8
		// // void Menu_TakimSec__Row_MouseClick (Menu_TakimSec_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005507c8(long param_1,undefined8 *param_2)
		//
		// {
		//   long lVar1;
		//   long in_x9;
		//   undefined8 in_x10;
		//
		//   *param_2 = in_x10;
		//   *(undefined8 **)(in_x9 + param_1 * 8) = param_2;
		//   if ((param_2 != (undefined8 *)0x14cbb20) && (iRam00000000014caaa0 != 0)) {
		//     lVar1 = ((ulong)param_2 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar1 + 0x154dd20) =
		//          *(ulong *)(lVar1 + 0x154dd20) | 1L << ((ulong)param_2 >> 0xc & 0x3f);
		//   }
		//   return;
		// }
	}

	// RVA: 0x550988
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$NewRowAdded @ 0x550988
		// // void Menu_TakimSec__NewRowAdded (Menu_TakimSec_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_00550988(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x550B64
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$OnBackClick @ 0x550B64
		// // void Menu_TakimSec__OnBackClick (Menu_TakimSec_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00550b64(void)
		//
		// {
		//   uint uVar1;
		//   long *plVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   FUN_00550998();
		//   uVar1 = (uint)((ulong)unaff_x19 >> 8) ^ (uint)unaff_x19;
		//   for (plVar2 = *(long **)(((ulong)(uVar1 ^ uVar1 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//       (plVar2 != (long *)0x0 && (plVar2[1] != unaff_x19)); plVar2 = (long *)*plVar2) {
		//   }
		//   FUN_00550af8();
		//   if (*(int *)(unaff_x20 + 0xa90) != 0) {
		//     uRam00000000014caa98 = 0;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x550BE0
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$OnNextClick @ 0x550BE0
		// // void Menu_TakimSec__OnNextClick (Menu_TakimSec_o* __this, const MethodInfo* method);
		//
		// void FUN_00550be0(void)
		//
		// {
		//   long lVar1;
		//   undefined4 in_w8;
		//   long lVar2;
		//   long *unaff_x19;
		//   long unaff_x20;
		//
		//   *(undefined4 *)(unaff_x20 + 0xb18) = in_w8;
		//   lVar1 = FUN_0055077c();
		//   *(undefined4 *)(unaff_x20 + 0xb18) = 0;
		//   if (lVar1 == 0) {
		//     (*pcRam0000000001462778)("Failed to allocate memory for thread registering");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   *(long *)(lVar1 + 0x18) = *unaff_x19;
		//   lVar2 = *unaff_x19;
		//   *(long *)(lVar1 + 0x28) = lVar2;
		//   if (lVar2 != 0) {
		//     return;
		//   }
		//   (*pcRam0000000001462778)("Bad stack base in GC_register_my_thread");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x550CAC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TakimSec$$.ctor @ 0x550CAC
		// // void Menu_TakimSec___ctor (Menu_TakimSec_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00550cac(long param_1)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   long in_x9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   long unaff_x22;
		//
		//   plVar2 = *(long **)(in_x9 + 0x318 + param_1 * 8);
		//   do {
		//     if (plVar2 == (long *)0x0) {
		//       lVar1 = FUN_00550bc4();
		//       *(byte *)(lVar1 + 0x20) = *(byte *)(lVar1 + 0x20) | 2;
		// code_r0x00550ce4:
		//       if (*(int *)(unaff_x22 + 0xa90) != 0) {
		//         *unaff_x21 = 0;
		//       }
		//       return 0;
		//     }
		//     if (plVar2[1] == unaff_x20) {
		//       if ((*(byte *)(plVar2 + 4) & 1) == 0) {
		//         if (*(int *)(unaff_x22 + 0xa90) != 0) {
		//           *unaff_x21 = 0;
		//         }
		//         return 1;
		//       }
		//       plVar2[3] = *unaff_x19;
		//       lVar1 = *unaff_x19;
		//       plVar2[5] = lVar1;
		//       if (lVar1 == 0) {
		//         (*pcRam0000000001462778)("Bad stack base in GC_register_my_thread");
		//                     /* WARNING: Subroutine does not return */
		//         abort();
		//       }
		//       *(byte *)(plVar2 + 4) = *(byte *)(plVar2 + 4) & 0xfe;
		//       goto code_r0x00550ce4;
		//     }
		//     plVar2 = (long *)*plVar2;
		//   } while( true );
		// }
	}
}
