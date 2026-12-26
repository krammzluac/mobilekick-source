// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3954 | Namespace: (global) | Type: Menu_TurnuvaBaslat
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_TurnuvaBaslat : BaseGUIMenu
{
	// Fields
	public static Menu_TurnuvaBaslat current; // 0x0
	public BitGroup pnlTeams; // 0x50
	public BitGroup pnlGroups; // 0x58
	public GridController[] gridTeams; // 0x60
	public GridController[] gridGroups; // 0x68
	private int _startScore; // 0x70
	private DataOrg _parentOrg; // 0x78
	private DataOrg _org; // 0x80
	private DataTeam _myTeam; // 0x88
	private List<DataTeam> _teams; // 0x90

	// Methods

	// RVA: 0x552DAC
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$OnAwake @ 0x552DAC
		// // void Menu_TurnuvaBaslat__OnAwake (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// long FUN_00552dac(undefined8 param_1)
		//
		// {
		//   undefined *puVar1;
		//   long in_stack_00000008;
		//
		//   puVar1 = PTR_DAT_0142f580;
		//   if (lRam00000000014cbc50 == 0 && lRam00000000014cbc58 == 0) {
		//     lRam00000000014cbc50 = FUN_004e8e04(*(undefined8 *)(PTR_DAT_0142f580 + 0xb8),"Handle");
		//     lRam00000000014cbc58 = FUN_004e8e04(*(undefined8 *)(puVar1 + 0xb8),"safeWaitHandle");
		//   }
		//   if (lRam00000000014cbc50 == 0) {
		//     FUN_0052c210(param_1,lRam00000000014cbc58,&stack0x00000008);
		//     in_stack_00000008 = *(long *)(in_stack_00000008 + 0x10);
		//   }
		//   else {
		//     FUN_0052c210(param_1,lRam00000000014cbc50,&stack0x00000008);
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x552E08
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$OnStart @ 0x552E08
		// // void Menu_TurnuvaBaslat__OnStart (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// long FUN_00552e08(undefined8 param_1,undefined8 param_2,long param_3)
		//
		// {
		//   long unaff_x21;
		//   long in_stack_00000008;
		//
		//   *(undefined8 *)(unaff_x21 + 0xc58) = param_1;
		//   if (param_3 == 0) {
		//     FUN_0052c210();
		//     in_stack_00000008 = *(long *)(in_stack_00000008 + 0x10);
		//   }
		//   else {
		//     FUN_0052c210();
		//   }
		//   return in_stack_00000008;
		// }
	}

	// RVA: 0x549798
	public void StartTournament(int startScore, DataOrg parentOrg, DataOrg org, int myTeam_id, List<int> elemTeams) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$StartTournament @ 0x549798
		// // void Menu_TurnuvaBaslat__StartTournament (Menu_TurnuvaBaslat_o* __this, int32_t startScore, DataOrg_o* parentOrg, DataOrg_o* org, int32_t myTeam_id, System_Collections_Generic_List_int__o* elemTeams, const MethodInfo* method);
		//
		// undefined8 FUN_00549798(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   code *pcVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   ulong unaff_x19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//
		//   iVar1 = *(int *)(unaff_x21 + 0xef8);
		//   lVar4 = *(long *)(unaff_x23 + 0x880);
		//   if ((iVar1 == 0) || (lVar4 == 0)) {
		//     if ((uRam00000000014cafb8 <= uRam00000000014cafc0 + 500) ||
		//        (*(long *)(unaff_x23 + 0x890) == 0 && lRam00000000014cafc8 == 0)) {
		//       iVar1 = FUN_00546cc8();
		//       if (iVar1 == 0) {
		//         iVar1 = 1;
		//         goto code_r0x00549754;
		//       }
		//       lVar4 = *(long *)(unaff_x23 + 0x880);
		//     }
		//     if (lVar4 != 0) {
		//       iVar1 = *(int *)(unaff_x21 + 0xef8);
		//       goto code_r0x005497f0;
		//     }
		//     pcVar3 = FUN_00547114;
		//   }
		//   else {
		// code_r0x005497f0:
		//     pcVar3 = FUN_00547114;
		//     if (iVar1 == 0 || unaff_w22 == 0) {
		//       pcVar3 = pcRam00000000014629c8;
		//     }
		//   }
		//   iVar1 = FUN_005473dc(pcVar3);
		//   if ((unaff_w22 == 0) || (iVar1 == 1)) {
		//     uRam00000000014cafc0 = uRam00000000014cafb8;
		//     lRam00000000014cafc8 = *(undefined8 *)(unaff_x23 + 0x890);
		//     return 1;
		//   }
		// code_r0x00549754:
		//   uVar6 = 0;
		//   if (lRam00000000014629b8 << 0xc != 0) {
		//     uVar6 = (ulong)(lRam0000000001507840 - lRam00000000014caf98) /
		//             (ulong)(lRam00000000014629b8 << 0xc);
		//   }
		//   uVar6 = uVar6 + unaff_x19;
		//   if (0x1000 < uVar6) {
		//     if (unaff_w20 == 0) {
		//       uVar5 = uRam0000000001462768 >> 0xb & 0x1ffffffffffffe;
		//       uVar6 = unaff_x19;
		//       if (uVar5 <= unaff_x19) {
		//         uVar6 = uVar5;
		//       }
		//     }
		//     else {
		//       uVar6 = 4;
		//     }
		//     uVar6 = uVar6 + unaff_x19;
		//     if (uVar6 < 0x1001) {
		//       uVar6 = 0x1000;
		//     }
		//     if (0xffffffffffffe < uVar6) {
		//       uVar6 = 0xfffffffffffff;
		//     }
		//   }
		//   iVar2 = FUN_00549570(uVar6);
		//   if ((iVar2 == 0) && ((uVar6 == unaff_x19 || (iVar2 = FUN_00549570(), iVar2 == 0)))) {
		//     if (iVar1 != 0) {
		//       uVar6 = (ulong)uRam00000000014caec8;
		//       uRam00000000014caec8 = uRam00000000014caec8 + 1;
		//       if (uRam00000000014cafb0 <= uVar6) {
		//         (*pcRam0000000001462788)
		//                   ("GC Warning: Out of Memory! Heap size: %ld MiB. Returning NULL!\n",
		//                    (ulong)(lRam0000000001507840 - lRam00000000015078e0) >> 0x14);
		//         return 0;
		//       }
		//       (*pcRam0000000001462788)("GC Warning: Out of Memory!  Trying to continue...\n",0);
		//     }
		//     FUN_005473dc(FUN_00547114);
		//   }
		//   else {
		//     if (uRam00000000014caec8 == 0) {
		//       return 1;
		//     }
		//     if (iRam00000000014caa78 == 0) {
		//       return 1;
		//     }
		//     FUN_00543d70("Memory available again...\n");
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x552F68
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$OnShow @ 0x552F68
		// // void Menu_TurnuvaBaslat__OnShow (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 * FUN_00552f68(undefined8 param_1,long param_2)
		//
		// {
		//   undefined8 *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//
		//   puVar1 = (undefined8 *)FUN_00551554(0x20);
		//   uVar4 = param_2 + 0xfffU & 0xfffffffffffff000;
		//   if (uVar4 < 0x4001) {
		//     uVar4 = 0x4000;
		//   }
		//   uVar2 = FUN_00551554(uVar4);
		//   *puVar1 = uVar2;
		//   puVar1[1] = uVar2;
		//   puVar1[2] = uVar4;
		//   puVar1[3] = uVar4;
		//   lVar3 = _Znwm(0x18);
		//   *(undefined8 **)(lVar3 + 0x10) = puVar1;
		//   func_0x005f9c38(lVar3,param_1);
		//   return puVar1;
		// }
	}

	// RVA: 0x553578
	protected override void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$OnClose @ 0x553578
		// // void Menu_TurnuvaBaslat__OnClose (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00553578(long param_1)
		//
		// {
		//   undefined8 *unaff_x19;
		//   undefined8 unaff_x20;
		//
		//   (**(code **)(param_1 + 8))();
		//   *unaff_x19 = unaff_x20;
		//   return 0;
		// }
	}

	// RVA: 0x5535E0
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$NewRowAdded @ 0x5535E0
		// // void Menu_TurnuvaBaslat__NewRowAdded (Menu_TurnuvaBaslat_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// undefined8 FUN_005535e0(long param_1,undefined8 param_2,undefined8 *param_3)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//
		//   FUN_00557f74(&stack0x00000008);
		//   lVar1 = FUN_0053020c(*(undefined4 *)(param_1 + 8));
		//   if (lVar1 == 0) {
		//     *param_3 = 0;
		//   }
		//   else {
		//     uVar2 = FUN_0052ef48(lVar1,param_2);
		//     *param_3 = uVar2;
		//   }
		//   FUN_00557fa8(&stack0x00000008);
		//   return 0;
		// }
	}

	// RVA: 0x553778
	private void NewRowAdded2(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$NewRowAdded2 @ 0x553778
		// // void Menu_TurnuvaBaslat__NewRowAdded2 (Menu_TurnuvaBaslat_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_00553778(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x553940
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$OnBackClick @ 0x553940
		// // void Menu_TurnuvaBaslat__OnBackClick (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_00553940(void)
		//
		// {
		//   _ZdlPv();
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x5539AC
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$OnNextClick @ 0x5539AC
		// // void Menu_TurnuvaBaslat__OnNextClick (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_005539ac(long param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//
		//   uVar2 = FUN_0050aabc();
		//   if ((uVar2 & 1) != 0) {
		//     return *(undefined4 *)(*(long *)(param_1 + 0x18) + 0x1c);
		//   }
		//   uVar2 = FUN_0050a8cc(param_1);
		//   if ((uVar2 & 1) != 0) {
		//     return *(undefined4 *)(*(long *)(param_1 + 0x10) + 0x40);
		//   }
		//   uVar2 = FUN_0050ab24(param_1);
		//   if ((uVar2 & 1) != 0) {
		//     return *(undefined4 *)(*(long *)(param_1 + 0x18) + 0x24);
		//   }
		//   uVar2 = FUN_0050ab8c(param_1);
		//   if ((uVar2 & 1) != 0) {
		//     return *(undefined4 *)(*(long *)(param_1 + 0x20) + 0x30);
		//   }
		//   uVar2 = FUN_0050a8b0(param_1);
		//   if ((uVar2 & 1) != 0) {
		//     puVar3 = *(undefined8 **)(param_1 + 0x10);
		//     if ((*(uint *)(puVar3 + 1) & 0xff0000) == 0x150000) {
		//       lVar1 = FUN_00531498(*puVar3);
		//     }
		//     else {
		//       lVar1 = FUN_004f2310(*(undefined4 *)puVar3);
		//     }
		//     return *(undefined4 *)(lVar1 + 0x10c);
		//   }
		//   uVar4 = FUN_0051fe1c(
		//                       "C:\\Program Files\\Unity\\Hub\\Editor\\2018.4.36f1\\Editor\\Data\\il2cpp\\libil2cpp\\icalls\\mscorlib\\System.Reflection\\MemberInfo.cpp(52) : Unsupported internal call for IL2CPP:MemberInfo::get_MetadataToken - \"This icall is not supported by il2cpp.\""
		//                       );
		//   FUN_0051e99c(uVar4,0,0);
		//   return 0;
		// }
	}

	// RVA: 0x553B18
	private void DoCreateGroups() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$DoCreateGroups @ 0x553B18
		// // void Menu_TurnuvaBaslat__DoCreateGroups (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// undefined4 FUN_00553b18(void)
		//
		// {
		//   bool bVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   undefined8 *puVar4;
		//   undefined4 uVar5;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   long lVar6;
		//   undefined4 unaff_w22;
		//
		//   uVar2 = FUN_0053319c();
		//   *unaff_x19 = uVar2;
		//   uVar3 = FUN_00538420(unaff_w22,&stack0x00000010);
		//   if ((uVar3 & 1) == 0) {
		//     uVar5 = 0;
		//   }
		//   else {
		//     lVar6 = 0;
		//     do {
		//       puVar4 = (undefined8 *)FUN_00533298(*unaff_x20,8,lVar6);
		//       *puVar4 = *(undefined8 *)(&stack0x00000010 + lVar6 * 8);
		//       bVar1 = lVar6 < 3;
		//       lVar6 = lVar6 + 1;
		//     } while (bVar1);
		//     lVar6 = 0;
		//     do {
		//       puVar4 = (undefined8 *)FUN_00533298(*unaff_x19,8,lVar6);
		//       uVar2 = FUN_0053e084(*(undefined8 *)(&stack0x00000000 + lVar6 * 8));
		//       *puVar4 = uVar2;
		//       bVar1 = lVar6 < 1;
		//       lVar6 = lVar6 + 1;
		//     } while (bVar1);
		//     uVar5 = 1;
		//   }
		//   lVar6 = 0;
		//   do {
		//     func_0x005fd748(&stack0x00000008 + lVar6);
		//     lVar6 = lVar6 + -8;
		//   } while (lVar6 != -0x10);
		//   return uVar5;
		// }
	}

	// RVA: 0x554260
	private DataTeam SelectRandomTeam(int level, List<DataTeam> sourceList, List<DataTeam> globalList, List<DataTeam> localList) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$SelectRandomTeam @ 0x554260
		// // DataTeam_o* Menu_TurnuvaBaslat__SelectRandomTeam (Menu_TurnuvaBaslat_o* __this, int32_t level, System_Collections_Generic_List_DataTeam__o* sourceList, System_Collections_Generic_List_DataTeam__o* globalList, System_Collections_Generic_List_DataTeam__o* localList, const MethodInfo* method);
		//
		// void FUN_00554260(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//   long lVar2;
		//
		//   lVar1 = unaff_x22 + unaff_x23 * 8 + 8;
		//   lVar2 = unaff_x19[1] - unaff_x20 >> 3;
		//   if (lVar2 != 0) {
		//     memmove(lVar1);
		//   }
		//   if (*unaff_x19 != 0) {
		//     _ZdlPv();
		//   }
		//   *unaff_x19 = unaff_x22;
		//   unaff_x19[1] = lVar1 + lVar2 * 8;
		//   unaff_x19[2] = unaff_x22 + unaff_x21 * 8;
		//   return;
		// }
	}

	// RVA: 0x554604
	private void DoStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$DoStart @ 0x554604
		// // void Menu_TurnuvaBaslat__DoStart (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_00554604(long param_1)
		//
		// {
		//   long unaff_x29;
		//
		//   *(undefined8 *)(unaff_x29 + -0x18) = *(undefined8 *)(param_1 + -0x18);
		//   FUN_00501d1c(&stack0x00000008,unaff_x29 + -0x20);
		//   func_0x005feae8(0x14cbc88,&stack0x00000008);
		//   func_0x005fd748(&stack0x00000008);
		//   func_0x005fd748(&stack0x00000010);
		//   func_0x005fea58();
		//   func_0x005fd748(unaff_x29 + -8);
		//   return;
		// }
	}

	// RVA: 0x554A20
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_TurnuvaBaslat$$.ctor @ 0x554A20
		// // void Menu_TurnuvaBaslat___ctor (Menu_TurnuvaBaslat_o* __this, const MethodInfo* method);
		//
		// void FUN_00554a20(void)
		//
		// {
		//   return;
		// }
	}
}
