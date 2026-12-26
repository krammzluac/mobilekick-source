// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3926 | Namespace: (global) | Type: Menu_Gruplar
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Gruplar : BaseGUIMenu
{
	// Fields
	public static Menu_Gruplar current; // 0x0
	public BitControl[] panels; // 0x50
	public GridController grid_standing; // 0x58
	public GridController[] grid_weeks; // 0x60
	public GridController[] grid_groups; // 0x68
	public GridController[] grid_matches; // 0x70
	private GroupManager _myGroup; // 0x78
	private List<GroupManager> _groups; // 0x80
	private int _activePanel; // 0x88
	private int _selWeek; // 0x8C
	private int _selGroup; // 0x90

	// Methods

	// RVA: 0x538574
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$OnAwake @ 0x538574
		// // void Menu_Gruplar__OnAwake (Menu_Gruplar_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x005386b4) */
		//
		// undefined8 FUN_00538574(int param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   char *unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   int unaff_w26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   long in_stack_00000098;
		//   undefined8 in_stack_000000d0;
		//
		//   do {
		//     lVar6 = in_stack_00000018;
		//     if (unaff_x28 == param_1) {
		//       do {
		//         in_stack_00000018 = in_stack_00000018 + 0x3c;
		//         puVar3 = (undefined8 *)localtime(&stack0x00000018);
		//         in_stack_00000028 = puVar3[1];
		//         in_stack_00000020 = *puVar3;
		//         in_stack_00000050 = puVar3[6];
		//         in_stack_00000048 = puVar3[5];
		//         in_stack_00000040 = puVar3[4];
		//         in_stack_00000038 = puVar3[3];
		//         in_stack_00000030 = puVar3[2];
		//         iVar2 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//       } while (unaff_x28 == iVar2);
		//       in_stack_00000018 = in_stack_00000018 + unaff_x28;
		//       strftime(&stack0x00000058,0x40,&UNK_00f2cae6,&stack0x000000a0);
		//       uVar4 = strlen(&stack0x00000058);
		//       if (unaff_w20 != 0) {
		//         if (unaff_w26 != 0) {
		//           in_stack_00000010 = in_stack_00000008;
		//         }
		//         func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar4);
		//         unaff_x21[1] = in_stack_00000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//         return 1;
		//       }
		//       uVar5 = in_stack_00000008;
		//       if (unaff_w26 != 0) {
		//         uVar5 = in_stack_00000010;
		//       }
		//       func_0x005fe4ac(uVar5,&stack0x00000058,uVar4);
		//       *unaff_x21 = in_stack_00000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//       if (*unaff_x19 == '\0') {
		//         unaff_x21[2] = unaff_x28 * unaff_x25;
		//         iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar7 = (long)iVar2;
		//         lVar6 = unaff_x28;
		//       }
		//       else {
		//         iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         unaff_x21[2] = ((unaff_x27 - unaff_x28) + (long)iVar2) * unaff_x25;
		//         iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar6 = (long)iVar2;
		//         lVar7 = unaff_x28;
		//       }
		//       unaff_x21[3] = (lVar7 - lVar6) * unaff_x25;
		//       iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       unaff_x28 = (long)iVar2;
		//       unaff_w20 = 1;
		//       iVar2 = unaff_w22;
		//       do {
		//         unaff_w22 = iVar2 + 1;
		//         if (0x16b < iVar2) {
		//           return 1;
		//         }
		//         in_stack_00000098 = in_stack_00000098 + unaff_x23;
		//         puVar3 = (undefined8 *)localtime(&stack0x00000098);
		//         uVar4 = *puVar3;
		//         unaff_x24[1] = puVar3[1];
		//         *unaff_x24 = uVar4;
		//         in_stack_000000d0 = puVar3[6];
		//         uVar4 = puVar3[4];
		//         unaff_x24[5] = puVar3[5];
		//         unaff_x24[4] = uVar4;
		//         uVar4 = puVar3[2];
		//         unaff_x24[3] = puVar3[3];
		//         unaff_x24[2] = uVar4;
		//         iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//         lVar6 = in_stack_00000098;
		//         iVar2 = unaff_w22;
		//       } while (unaff_x28 == iVar1);
		//     }
		//     in_stack_00000018 = lVar6 + -0xe10;
		//     puVar3 = (undefined8 *)localtime(&stack0x00000018);
		//     in_stack_00000028 = puVar3[1];
		//     in_stack_00000020 = *puVar3;
		//     in_stack_00000050 = puVar3[6];
		//     in_stack_00000048 = puVar3[5];
		//     in_stack_00000040 = puVar3[4];
		//     in_stack_00000038 = puVar3[3];
		//     in_stack_00000030 = puVar3[2];
		//     param_1 = FUN_005387f0(&stack0x00000020,in_stack_00000018);
		//   } while( true );
		// }
	}

	// RVA: 0x5385D0
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$OnStart @ 0x5385D0
		// // void Menu_Gruplar__OnStart (Menu_Gruplar_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x005386b4) */
		//
		// undefined8 FUN_005385d0(long param_1,undefined1 *param_2,undefined8 param_3,char *param_4)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   char *unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   int unaff_w26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   long lStack0000000000000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   long in_stack_00000098;
		//   undefined8 in_stack_000000d0;
		//
		//   lStack0000000000000018 = param_1;
		//   do {
		//     lStack0000000000000018 = lStack0000000000000018 + unaff_x28;
		//     strftime(param_2,0x40,param_4 + 0xae6,&stack0x000000a0);
		//     uVar4 = strlen(&stack0x00000058);
		//     if (unaff_w20 != 0) {
		//       if (unaff_w26 != 0) {
		//         in_stack_00000010 = in_stack_00000008;
		//       }
		//       func_0x005fe4ac(in_stack_00000010,&stack0x00000058,uVar4);
		//       unaff_x21[1] = lStack0000000000000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//       return 1;
		//     }
		//     uVar5 = in_stack_00000008;
		//     if (unaff_w26 != 0) {
		//       uVar5 = in_stack_00000010;
		//     }
		//     func_0x005fe4ac(uVar5,&stack0x00000058,uVar4);
		//     *unaff_x21 = lStack0000000000000018 * unaff_x25 + 0x89f7ff5f7b58000;
		//     if (*unaff_x19 == '\0') {
		//       unaff_x21[2] = unaff_x28 * unaff_x25;
		//       iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       lVar7 = (long)iVar2;
		//       lVar6 = unaff_x28;
		//     }
		//     else {
		//       iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       unaff_x21[2] = ((unaff_x27 - unaff_x28) + (long)iVar2) * unaff_x25;
		//       iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       lVar6 = (long)iVar2;
		//       lVar7 = unaff_x28;
		//     }
		//     unaff_x21[3] = (lVar7 - lVar6) * unaff_x25;
		//     iVar2 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//     unaff_x28 = (long)iVar2;
		//     unaff_w20 = 1;
		//     iVar2 = unaff_w22;
		//     do {
		//       unaff_w22 = iVar2 + 1;
		//       if (0x16b < iVar2) {
		//         return 1;
		//       }
		//       in_stack_00000098 = in_stack_00000098 + unaff_x23;
		//       puVar3 = (undefined8 *)localtime(&stack0x00000098);
		//       uVar4 = *puVar3;
		//       unaff_x24[1] = puVar3[1];
		//       *unaff_x24 = uVar4;
		//       in_stack_000000d0 = puVar3[6];
		//       uVar4 = puVar3[4];
		//       unaff_x24[5] = puVar3[5];
		//       unaff_x24[4] = uVar4;
		//       uVar4 = puVar3[2];
		//       unaff_x24[3] = puVar3[3];
		//       unaff_x24[2] = uVar4;
		//       iVar1 = FUN_005387f0(&stack0x000000a0,in_stack_00000098);
		//       lVar6 = in_stack_00000098;
		//       iVar2 = unaff_w22;
		//     } while (unaff_x28 == iVar1);
		//     do {
		//       lStack0000000000000018 = lVar6 + -0xe10;
		//       puVar3 = (undefined8 *)localtime(&stack0x00000018);
		//       in_stack_00000028 = puVar3[1];
		//       in_stack_00000020 = *puVar3;
		//       in_stack_00000050 = puVar3[6];
		//       in_stack_00000048 = puVar3[5];
		//       in_stack_00000040 = puVar3[4];
		//       in_stack_00000038 = puVar3[3];
		//       in_stack_00000030 = puVar3[2];
		//       iVar2 = FUN_005387f0(&stack0x00000020,lStack0000000000000018);
		//       lVar6 = lStack0000000000000018;
		//     } while (unaff_x28 != iVar2);
		//     do {
		//       lStack0000000000000018 = lStack0000000000000018 + 0x3c;
		//       puVar3 = (undefined8 *)localtime(&stack0x00000018);
		//       in_stack_00000028 = puVar3[1];
		//       in_stack_00000020 = *puVar3;
		//       in_stack_00000050 = puVar3[6];
		//       in_stack_00000048 = puVar3[5];
		//       in_stack_00000040 = puVar3[4];
		//       in_stack_00000038 = puVar3[3];
		//       in_stack_00000030 = puVar3[2];
		//       iVar2 = FUN_005387f0(&stack0x00000020,lStack0000000000000018);
		//     } while (unaff_x28 == iVar2);
		//     param_4 = 
		//     "2cpp\\icalls\\mscorlib\\System\\AppDomain.cpp(110) : Unsupported internal call for IL2CPP:AppDomain::InternalGetProcessGuid - \"This icall is only used in System.Runtime.Remoting.RemotingConfiguraiton.ProcessId.\""
		//     ;
		//     param_2 = &stack0x00000058;
		//   } while( true );
		// }
	}

	// RVA: 0x538B0C
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$OnShow @ 0x538B0C
		// // void Menu_Gruplar__OnShow (Menu_Gruplar_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00538b0c(undefined8 *param_1)
		//
		// {
		//   long lVar1;
		//   undefined8 *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x26;
		//
		//   while( true ) {
		//     lVar1 = unaff_x20 * 8;
		//     unaff_x20 = unaff_x20 + 1;
		//     *param_1 = *(undefined8 *)(unaff_x26 + lVar1);
		//     if (unaff_x21 == unaff_x20) break;
		//     param_1 = (undefined8 *)FUN_00533298(*unaff_x19,8,unaff_x20);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x539944
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$OnBackClick @ 0x539944
		// // void Menu_Gruplar__OnBackClick (Menu_Gruplar_o* __this, const MethodInfo* method);
		//
		// bool FUN_00539944(undefined8 param_1,undefined4 *param_2)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//
		//   iVar1 = mkdir(param_1,0x1ff);
		//   if (iVar1 == -1) {
		//     __errno();
		//     uVar2 = FUN_0053a208();
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   *param_2 = uVar2;
		//   return iVar1 != -1;
		// }
	}

	// RVA: 0x538DC8
	private void ShowPanel(int panel) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$ShowPanel @ 0x538DC8
		// // void Menu_Gruplar__ShowPanel (Menu_Gruplar_o* __this, int32_t panel, const MethodInfo* method);
		//
		// void FUN_00538dc8(void)
		//
		// {
		//   FUN_004ed880(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x5393CC
	private void LoadGroupStandign(GroupManager group, GridController grid) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$LoadGroupStandign @ 0x5393CC
		// // void Menu_Gruplar__LoadGroupStandign (Menu_Gruplar_o* __this, GroupManager_o* group, GridController_o* grid, const MethodInfo* method);
		//
		// void FUN_005393cc(ulong param_1)
		//
		// {
		//   byte bVar1;
		//   uint uVar2;
		//   undefined1 in_ZR;
		//   ulong uVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   uint unaff_w21;
		//   uint uVar4;
		//   undefined8 unaff_x22;
		//   undefined8 unaff_x23;
		//   long lVar5;
		//   undefined8 *unaff_x24;
		//   uint unaff_w25;
		//   undefined1 auVar6 [16];
		//
		//   auVar6._8_8_ = unaff_x22;
		//   auVar6._0_8_ = unaff_x23;
		//   while( true ) {
		//     lVar5 = auVar6._0_8_;
		//     if ((bool)in_ZR) {
		//       lVar5 = 1;
		//     }
		//     param_1 = param_1 + lVar5;
		//     if ((unaff_w25 & 0xff) <= (uint)*(byte *)(unaff_x19 + 0x28)) {
		//       unaff_w25 = (uint)*(byte *)(unaff_x19 + 0x28);
		//     }
		//     *(ulong *)(unaff_x19 + 0x20) = param_1;
		//     bVar1 = auVar6[8];
		//     if (auVar6[8] <= *(byte *)(unaff_x19 + 0x29)) {
		//       bVar1 = *(byte *)(unaff_x19 + 0x29);
		//     }
		//     *(char *)(unaff_x19 + 0x28) = (char)unaff_w25;
		//     *(byte *)(unaff_x19 + 0x29) = bVar1;
		//     unaff_x24 = unaff_x24 + 1;
		//     if (unaff_x24 == *(undefined8 **)(unaff_x20 + 8)) break;
		//     auVar6 = FUN_0053920c(*unaff_x24);
		//     uVar4 = auVar6._8_4_;
		//     unaff_w25 = uVar4;
		//     if ((auVar6._8_8_ >> 8 & 0xff) != 0 && (uVar4 & 0xff) < 4) {
		//       unaff_w25 = auVar6._9_4_;
		//     }
		//     uVar2 = unaff_w21;
		//     if ((uVar4 & 0xff) <= (unaff_w21 & 0xff)) {
		//       uVar2 = uVar4;
		//     }
		//     if ((unaff_w21 & 0xff) != 0) {
		//       unaff_w25 = uVar2;
		//     }
		//     param_1 = (*(long *)(unaff_x19 + 0x20) + (ulong)(byte)unaff_w25) - 1 & -(ulong)(byte)unaff_w25;
		//     if (*(ulong **)(unaff_x19 + 8) == *(ulong **)(unaff_x19 + 0x10)) {
		//       _ZNSt6vectorImSaImEE13_M_insert_auxEN9__gnu_cxx17__normal_iteratorIPmS1_EERKm();
		//     }
		//     else {
		//       **(ulong **)(unaff_x19 + 8) = param_1;
		//       *(long *)(unaff_x19 + 8) = *(long *)(unaff_x19 + 8) + 8;
		//     }
		//     in_ZR = auVar6._0_8_ == 0;
		//   }
		//   uVar3 = (ulong)(unaff_w25 & 0xff) - 1;
		//   if ((uVar3 & param_1) != 0) {
		//     param_1 = uVar3 + param_1 & -(ulong)(unaff_w25 & 0xff);
		//   }
		//   *(ulong *)(unaff_x19 + 0x18) = param_1;
		//   return;
		// }
	}

	// RVA: 0x539A28
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$NewRowAdded @ 0x539A28
		// // void Menu_Gruplar__NewRowAdded (Menu_Gruplar_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_00539a28(void)
		//
		// {
		//   FUN_00501d1c();
		//   func_0x005feae8();
		//   func_0x005fd748(&stack0x00000018);
		//   FUN_00501c80(&stack0x00000008);
		//   func_0x005feae8();
		//   func_0x005fd748(&stack0x00000008);
		//   FUN_00552478();
		//   func_0x005feae8();
		//   func_0x005fd748();
		//   return;
		// }
	}

	// RVA: 0x539CD4
	private void LoadMatches(int week, GroupManager group, GridController grid) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$LoadMatches @ 0x539CD4
		// // void Menu_Gruplar__LoadMatches (Menu_Gruplar_o* __this, int32_t week, GroupManager_o* group, GridController_o* grid, const MethodInfo* method);
		//
		// void FUN_00539cd4(void)
		//
		// {
		//   FUN_0053a158();
		//   return;
		// }
	}

	// RVA: 0x53A294
	private void NewRowAdded2(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$NewRowAdded2 @ 0x53A294
		// // void Menu_Gruplar__NewRowAdded2 (Menu_Gruplar_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0053a294(long *param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//   long *in_stack_00000008;
		//
		//   lVar3 = *unaff_x21;
		//   *param_1 = (long)(unaff_x21 + 3);
		//   if (lVar3 == 0) {
		//     lVar3 = getenv("LC_ALL");
		//     if ((((lVar3 == 0) && (lVar3 = getenv(&UNK_00f2ce3b), lVar3 == 0)) &&
		//         (lVar3 = setlocale(6,0), lVar3 == 0)) ||
		//        (((iVar1 = strcmp(&UNK_00feb9b5,lVar3), iVar1 == 0 ||
		//          (lVar2 = strchr(lVar3,0x20), lVar2 != 0)) || (lVar2 = strchr(lVar3,0x2f), lVar2 != 0)))) {
		//       in_stack_00000008 = unaff_x21 + 3;
		//     }
		//     else {
		//       func_0x005fd504(&stack0x00000008,lVar3,&stack0x00000018);
		//     }
		//     func_0x005feae8(param_1,&stack0x00000008);
		//     func_0x005fd748(&stack0x00000008);
		//   }
		//   return;
		// }
	}

	// RVA: 0x53A44C
	private void LoadGroupMatches(GroupManager group) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$LoadGroupMatches @ 0x53A44C
		// // void Menu_Gruplar__LoadGroupMatches (Menu_Gruplar_o* __this, GroupManager_o* group, const MethodInfo* method);
		//
		// undefined8 * FUN_0053a44c(void)
		//
		// {
		//   long *plVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long *unaff_x19;
		//   ulong unaff_x20;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//   long in_stack_00000010;
		//   long in_stack_00000018;
		//   undefined4 uStack0000000000000028;
		//
		//   uStack0000000000000028 = 0;
		//   FUN_0053b0ec(&stack0x00000008,0x14ca8c8,&stack0x00000028);
		//   lVar6 = in_stack_00000010;
		//   in_stack_00000010 = lRam00000000014ca910 + lRam00000000014ca918 * 0x18;
		//   in_stack_00000008 = 0x14ca8c8;
		//   in_stack_00000018 = in_stack_00000010;
		//   FUN_0053b2e8(&stack0x00000008);
		//   if (lVar6 == in_stack_00000010) {
		//     plVar2 = unaff_x19;
		//     if ((unaff_x20 & 1) != 0) {
		//       plVar2 = (long *)FUN_00553998();
		//       *plVar2 = *unaff_x19;
		//       lVar6 = unaff_x19[1];
		//       plVar2[2] = unaff_x19[2];
		//       plVar2[1] = lVar6;
		//     }
		//     lVar6 = *plVar2;
		//     lVar5 = *(long *)(lVar6 + 0x18);
		//     if (plVar2[1] != 0) {
		//       uVar3 = FUN_0052d890(lVar5);
		//       lVar5 = FUN_0053173c(uVar3,1);
		//       if (lVar5 == 0) {
		//         puVar4 = (undefined8 *)0x0;
		//         goto code_r0x0053a640;
		//       }
		//     }
		//     puVar4 = (undefined8 *)FUN_00553964(1,0x50);
		//     uStack0000000000000028 = 0;
		//     FUN_0053b3c4(0x14ca8c8,1,0);
		//     FUN_0053b4dc(&stack0x00000008,0x14ca8c8,&stack0x00000028);
		//     puVar4[3] = lVar5;
		//     plVar1 = plVar2 + 1;
		//     *(undefined2 *)((long)puVar4 + 0x44) = *(undefined2 *)(lVar6 + 0x44);
		//     *(undefined2 *)((long)puVar4 + 0x46) = *(undefined2 *)(lVar6 + 0x46);
		//     *(undefined2 *)(puVar4 + 9) = *(undefined2 *)(lVar6 + 0x48);
		//     uVar3 = *(undefined8 *)(lVar6 + 0x10);
		//     *(byte *)((long)puVar4 + 0x4b) = *(byte *)((long)puVar4 + 0x4b) & 0xfc | 2;
		//     puVar4[2] = uVar3;
		//     *(undefined4 *)(puVar4 + 8) = *(undefined4 *)(lVar6 + 0x40);
		//     uVar3 = FUN_0052d61c(*(undefined8 *)(lVar6 + 0x20),plVar1,1);
		//     puVar4[4] = uVar3;
		//     *(undefined1 *)((long)puVar4 + 0x4a) = *(undefined1 *)(lVar6 + 0x4a);
		//     uVar3 = FUN_0052d584(*(undefined8 *)(lVar6 + 0x28),*(undefined1 *)(lVar6 + 0x4a),plVar1,1);
		//     puVar4[5] = uVar3;
		//     puVar4[7] = plVar2;
		//     if (plVar2[2] == 0) {
		//       if ((*(byte *)(lVar6 + 0x4b) & 1) != 0) {
		//         *(byte *)((long)puVar4 + 0x4b) = *(byte *)((long)puVar4 + 0x4b) | 1;
		//       }
		//       if (*(long *)(lVar5 + 0x60) == 0) {
		//         puVar4[7] = *(undefined8 *)(lVar6 + 0x38);
		//       }
		//       puVar4[6] = *(undefined8 *)(lVar6 + 0x30);
		//     }
		//     else {
		//       uVar3 = FUN_0052dc48(*(undefined4 *)(*(long *)(lVar6 + 0x30) + 0x20),
		//                            *(undefined4 *)(*(long *)(lVar6 + 0x30) + 0x24),plVar1);
		//       puVar4[6] = uVar3;
		//     }
		//     uVar3 = FUN_004f19ec(lVar6,plVar1);
		//     puVar4[1] = uVar3;
		//     uVar3 = FUN_004f1d3c(lVar6,plVar1);
		//     *puVar4 = uVar3;
		//     *(long *)(PTR_DAT_014504f8 + 0x30) = *(long *)(PTR_DAT_014504f8 + 0x30) + 1;
		//   }
		//   else {
		//     puVar4 = *(undefined8 **)(lVar6 + 0x10);
		//   }
		// code_r0x0053a640:
		//   FUN_005558b0(PTR_DAT_01435738);
		//   return puVar4;
		// }
	}

	// RVA: 0x538F64
	private void LoadWeekMatches(int week) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$LoadWeekMatches @ 0x538F64
		// // void Menu_Gruplar__LoadWeekMatches (Menu_Gruplar_o* __this, int32_t week, const MethodInfo* method);
		//
		// undefined8 FUN_00538f64(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x29;
		//   undefined8 uStack0000000000000008;
		//   undefined8 uStack0000000000000020;
		//   long in_stack_00000028;
		//   long in_stack_00000040;
		//   long in_stack_00000048;
		//
		//   uStack0000000000000008 = param_1;
		//   uStack0000000000000020 = param_2;
		//   FUN_00501dcc(&stack0x00000028,&stack0x00000018,&stack0x00000008);
		//   *(long *)(unaff_x29 + -0x40) = in_stack_00000028;
		//   *(undefined8 *)(unaff_x29 + -0x38) = *(undefined8 *)(in_stack_00000028 + -0x18);
		//   FUN_00501dcc(&stack0x00000040,&stack0x00000030,unaff_x29 + -0x40);
		//   *(long *)(unaff_x29 + -0x20) = in_stack_00000048;
		//   uVar1 = *(undefined8 *)(in_stack_00000048 + -0x18);
		//   *(long *)(unaff_x29 + -0x30) = in_stack_00000040;
		//   *(undefined8 *)(unaff_x29 + -0x18) = uVar1;
		//   *(undefined8 *)(unaff_x29 + -0x28) = *(undefined8 *)(in_stack_00000040 + -0x18);
		//   FUN_00501dcc(unaff_x29 + -8,unaff_x29 + -0x20,unaff_x29 + -0x30);
		//   func_0x005fd748(&stack0x00000040);
		//   func_0x005fd748(&stack0x00000028);
		//   func_0x005fd748(&stack0x00000048);
		//   uVar1 = FUN_0053e1c4(*(undefined8 *)(unaff_x29 + -8));
		//   func_0x005fd748(unaff_x29 + -8);
		//   return uVar1;
		// }
	}

	// RVA: 0x538F38
	private void ShowGroupDetails(GroupManager group) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$ShowGroupDetails @ 0x538F38
		// // void Menu_Gruplar__ShowGroupDetails (Menu_Gruplar_o* __this, GroupManager_o* group, const MethodInfo* method);
		//
		// undefined8 FUN_00538f38(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x29;
		//   char *in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   long in_stack_00000028;
		//   undefined *in_stack_00000030;
		//   undefined8 in_stack_00000038;
		//   long in_stack_00000040;
		//   long in_stack_00000048;
		//
		//   FUN_00500f5c();
		//   in_stack_00000030 = &UNK_00f2cbb0;
		//   in_stack_00000038 = 4;
		//   in_stack_00000020 = strlen(param_1);
		//   in_stack_00000008 = "machine.config";
		//   in_stack_00000010 = 0xe;
		//   in_stack_00000018 = param_1;
		//   FUN_00501dcc(&stack0x00000028,&stack0x00000018,&stack0x00000008);
		//   *(long *)(unaff_x29 + -0x40) = in_stack_00000028;
		//   *(undefined8 *)(unaff_x29 + -0x38) = *(undefined8 *)(in_stack_00000028 + -0x18);
		//   FUN_00501dcc(&stack0x00000040,&stack0x00000030,unaff_x29 + -0x40);
		//   *(long *)(unaff_x29 + -0x20) = in_stack_00000048;
		//   uVar1 = *(undefined8 *)(in_stack_00000048 + -0x18);
		//   *(long *)(unaff_x29 + -0x30) = in_stack_00000040;
		//   *(undefined8 *)(unaff_x29 + -0x18) = uVar1;
		//   *(undefined8 *)(unaff_x29 + -0x28) = *(undefined8 *)(in_stack_00000040 + -0x18);
		//   FUN_00501dcc(unaff_x29 + -8,unaff_x29 + -0x20,unaff_x29 + -0x30);
		//   func_0x005fd748(&stack0x00000040);
		//   func_0x005fd748(&stack0x00000028);
		//   func_0x005fd748(&stack0x00000048);
		//   uVar1 = FUN_0053e1c4(*(undefined8 *)(unaff_x29 + -8));
		//   func_0x005fd748(unaff_x29 + -8);
		//   return uVar1;
		// }
	}

	// RVA: 0x53A5E4
	private void BackGroup_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$BackGroup_Click @ 0x53A5E4
		// // void Menu_Gruplar__BackGroup_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053a5e4(void)
		//
		// {
		//   undefined8 uVar1;
		//   byte in_w8;
		//   long unaff_x20;
		//   undefined8 *unaff_x21;
		//   long unaff_x22;
		//
		//   *(byte *)((long)unaff_x21 + 0x4b) = in_w8 | 1;
		//   if (*(long *)(unaff_x22 + 0x60) == 0) {
		//     unaff_x21[7] = *(undefined8 *)(unaff_x20 + 0x38);
		//   }
		//   unaff_x21[6] = *(undefined8 *)(unaff_x20 + 0x30);
		//   uVar1 = FUN_004f19ec();
		//   unaff_x21[1] = uVar1;
		//   uVar1 = FUN_004f1d3c();
		//   *unaff_x21 = uVar1;
		//   *(long *)(PTR_DAT_014504f8 + 0x30) = *(long *)(PTR_DAT_014504f8 + 0x30) + 1;
		//   FUN_005558b0(PTR_DAT_01435738);
		//   return;
		// }
	}

	// RVA: 0x53A694
	private void NextGroup_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$NextGroup_Click @ 0x53A694
		// // void Menu_Gruplar__NextGroup_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053a694(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x53A794
	private void BackWeek_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$BackWeek_Click @ 0x53A794
		// // void Menu_Gruplar__BackWeek_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053a794(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53A7B4
	private void NextWeek_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$NextWeek_Click @ 0x53A7B4
		// // void Menu_Gruplar__NextWeek_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053a7b4(void)
		//
		// {
		//   func_0x005fd748(&stack0x00000008);
		//   func_0x005fd748();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x53A848
	private void GroupRow_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$GroupRow_Click @ 0x53A848
		// // void Menu_Gruplar__GroupRow_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053a848(void)
		//
		// {
		//   uint *unaff_x20;
		//   ulong unaff_x22;
		//
		//   do {
		//     if (unaff_x22 != 0) {
		//       func_0x005fdc38();
		//     }
		//     FUN_00516d70(&stack0x00000008,*(undefined8 *)(*(long *)(unaff_x20 + 2) + unaff_x22 * 8),2);
		//     func_0x005fdb78();
		//     func_0x005fd748(&stack0x00000008);
		//     unaff_x22 = unaff_x22 + 1;
		//   } while (unaff_x22 < *unaff_x20);
		//   func_0x005fdc38();
		//   return;
		// }
	}

	// RVA: 0x53A930
	private void OpenGroup_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$OpenGroup_Click @ 0x53A930
		// // void Menu_Gruplar__OpenGroup_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// void FUN_0053a930(ulong param_1,float param_2,float param_3,long param_4,ulong param_5)
		//
		// {
		//   float fVar1;
		//
		//   fVar1 = _UNK_00f03ecc;
		//   while (param_3 * param_2 <= 0.0) {
		//     do {
		//       param_1 = param_1 << 1;
		//     } while (param_1 < param_5);
		//     param_3 = (float)param_1;
		//   }
		//   *(ulong *)(param_4 + 0x50) = param_1;
		//   *(undefined8 *)(param_4 + 0x58) = 0;
		//   *(undefined1 *)(param_4 + 0x70) = 0;
		//   *(long *)(param_4 + 0x60) = (long)(param_3 * fVar1);
		//   *(long *)(param_4 + 0x68) = (long)(param_3 * param_2);
		//   return;
		// }
	}

	// RVA: 0x53AA78
	private void ShowAllGroups_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$ShowAllGroups_Click @ 0x53AA78
		// // void Menu_Gruplar__ShowAllGroups_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053aa78(void)
		//
		// {
		//   long unaff_x19;
		//   undefined4 *unaff_x20;
		//
		//   *(undefined1 *)(unaff_x19 + 0x10) = 1;
		//   *(undefined4 *)(unaff_x19 + 0x18) = *unaff_x20;
		//   *(undefined8 *)(unaff_x19 + 0x20) = *(undefined8 *)(unaff_x20 + 2);
		//   *(undefined8 *)(unaff_x19 + 0x28) = *(undefined8 *)(unaff_x20 + 4);
		//   return;
		// }
	}

	// RVA: 0x53ADEC
	private void ShowAllMatches_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$ShowAllMatches_Click @ 0x53ADEC
		// // void Menu_Gruplar__ShowAllMatches_Click (Menu_Gruplar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0053adec(long param_1,undefined1 *param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined4 *puVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x22;
		//   ulong uVar5;
		//   long lVar6;
		//   undefined4 *in_stack_00000020;
		//
		//   while( true ) {
		//     *(long *)(unaff_x20 + 0x58) = param_1;
		//     in_stack_00000020 = in_stack_00000020 + 6;
		//     FUN_0053b010(param_2);
		//     lVar6 = *(long *)(unaff_x19 + 0x48);
		//     lVar1 = *(long *)(unaff_x19 + 0x50);
		//     FUN_0053b010();
		//     if (in_stack_00000020 == (undefined4 *)(lVar6 + lVar1 * unaff_x22)) break;
		//     uVar5 = *(long *)(unaff_x20 + 0x50) - 1;
		//     uVar2 = FUN_00557b64();
		//     uVar2 = uVar2 & uVar5;
		//     uVar3 = FUN_0053afc0();
		//     if ((uVar3 & 1) == 0) {
		//       lVar6 = 1;
		//       do {
		//         uVar2 = uVar2 + lVar6 & uVar5;
		//         uVar3 = FUN_0053afc0();
		//         lVar6 = lVar6 + 1;
		//       } while ((uVar3 & 1) == 0);
		//     }
		//     param_2 = &stack0x00000018;
		//     puVar4 = (undefined4 *)(*(long *)(unaff_x20 + 0x48) + uVar2 * unaff_x22);
		//     *puVar4 = *in_stack_00000020;
		//     *(undefined8 *)(puVar4 + 2) = *(undefined8 *)(in_stack_00000020 + 2);
		//     *(undefined8 *)(puVar4 + 4) = *(undefined8 *)(in_stack_00000020 + 4);
		//     param_1 = *(long *)(unaff_x20 + 0x58) + 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x53AAA0
	private void ShowGroups() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$ShowGroups @ 0x53AAA0
		// // void Menu_Gruplar__ShowGroups (Menu_Gruplar_o* __this, const MethodInfo* method);
		//
		// void FUN_0053aaa0(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x53AE14
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Gruplar$$.ctor @ 0x53AE14
		// // void Menu_Gruplar___ctor (Menu_Gruplar_o* __this, const MethodInfo* method);
		//
		// void FUN_0053ae14(void)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   undefined4 *puVar3;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x22;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined4 *in_stack_00000008;
		//   undefined4 *in_stack_00000020;
		//
		//   while( true ) {
		//     FUN_0053b010();
		//     if (in_stack_00000020 == in_stack_00000008) break;
		//     uVar4 = *(long *)(unaff_x20 + 0x50) - 1;
		//     uVar1 = FUN_00557b64();
		//     uVar1 = uVar1 & uVar4;
		//     uVar2 = FUN_0053afc0();
		//     if ((uVar2 & 1) == 0) {
		//       lVar5 = 1;
		//       do {
		//         uVar1 = uVar1 + lVar5 & uVar4;
		//         uVar2 = FUN_0053afc0();
		//         lVar5 = lVar5 + 1;
		//       } while ((uVar2 & 1) == 0);
		//     }
		//     puVar3 = (undefined4 *)(*(long *)(unaff_x20 + 0x48) + uVar1 * unaff_x22);
		//     *puVar3 = *in_stack_00000020;
		//     *(undefined8 *)(puVar3 + 2) = *(undefined8 *)(in_stack_00000020 + 2);
		//     *(undefined8 *)(puVar3 + 4) = *(undefined8 *)(in_stack_00000020 + 4);
		//     *(long *)(unaff_x20 + 0x58) = *(long *)(unaff_x20 + 0x58) + 1;
		//     in_stack_00000020 = in_stack_00000020 + 6;
		//     FUN_0053b010(&stack0x00000018);
		//     in_stack_00000008 =
		//          (undefined4 *)(*(long *)(unaff_x19 + 0x48) + *(long *)(unaff_x19 + 0x50) * unaff_x22);
		//   }
		//   return;
		// }
	}
}
