// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3946 | Namespace: (global) | Type: Menu_PuanDurumu
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_PuanDurumu : BaseGUIMenu
{
	// Fields
	public static Menu_PuanDurumu current; // 0x0
	public BitControl panelOrg; // 0x50
	public BitControl btn_up; // 0x58
	public BitControl btn_down; // 0x60
	public Texture iconDown; // 0x68
	public Texture iconFix; // 0x70
	public Texture iconUp; // 0x78
	public Texture iconCup; // 0x80
	public Texture iconCL; // 0x88
	public Texture iconEL; // 0x90
	public BitControl btn_allFixture; // 0x98
	public BitControl btn_teamFixture; // 0xA0
	public GridController grid_standing1; // 0xA8
	public GridController grid_standing2; // 0xB0
	public GridController grid_allFixture; // 0xB8
	public GridController grid_teamFixture; // 0xC0
	private int _limitCL; // 0xC8
	private int _limitEL; // 0xCC
	private int _showGrid; // 0xD0
	private int _week; // 0xD4
	private int _week2; // 0xD8

	// Methods

	// RVA: 0x548E18
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$OnAwake @ 0x548E18
		// // void Menu_PuanDurumu__OnAwake (Menu_PuanDurumu_o* __this, const MethodInfo* method);
		//
		// void FUN_00548e18(ulong param_1)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   long in_x9;
		//   long in_x10;
		//   ulong in_x11;
		//   long in_x12;
		//
		//   *(ulong *)(in_x9 + in_x10) = in_x12 << (param_1 & 0x3f) | in_x11;
		//   FUN_0054ba2c(0x14629f8);
		//   FUN_0054a980();
		//   FUN_0054b204(0x1462a10);
		//   FUN_0054ba2c(0x1462a10);
		//   if (iRam00000000014caec8 != 0) {
		//     lVar2 = pthread_self();
		//     uVar1 = (uint)((ulong)lVar2 >> 8) ^ (uint)lVar2;
		//     for (puVar3 = *(undefined8 **)(((ulong)(uVar1 ^ uVar1 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//         puVar3[1] != lVar2; puVar3 = (undefined8 *)*puVar3) {
		//     }
		//     *(undefined1 *)((long)puVar3 + 0x24) = 0;
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0x548E74
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$OnStart @ 0x548E74
		// // void Menu_PuanDurumu__OnStart (Menu_PuanDurumu_o* __this, const MethodInfo* method);
		//
		// void FUN_00548e74(void)
		//
		// {
		//   uint uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//
		//   lVar2 = pthread_self();
		//   uVar1 = (uint)((ulong)lVar2 >> 8) ^ (uint)lVar2;
		//   for (puVar3 = *(undefined8 **)(((ulong)(uVar1 ^ uVar1 >> 0x10) & 0xff) * 8 + 0x14cb318);
		//       puVar3[1] != lVar2; puVar3 = (undefined8 *)*puVar3) {
		//   }
		//   *(undefined1 *)((long)puVar3 + 0x24) = 0;
		//   return;
		// }
	}

	// RVA: 0x54923C
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$OnShow @ 0x54923C
		// // void Menu_PuanDurumu__OnShow (Menu_PuanDurumu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054923c(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   char cVar2;
		//   bool bVar3;
		//   char cVar4;
		//   long lVar5;
		//   ulong unaff_x19;
		//   undefined8 uVar6;
		//   undefined8 *puVar7;
		//   long unaff_x22;
		//   long unaff_x23;
		//   int unaff_w24;
		//
		//   *param_1 = 0;
		//   if (iRam00000000014caaa4 == 0) {
		//     unaff_w24 = 0;
		//     if ((int)unaff_x19 != 0) goto code_r0x0054925c;
		// code_r0x005492a0:
		//     if (unaff_w24 == 0) goto code_r0x005492b4;
		//   }
		//   else {
		//     (*pcRam00000000014caf58)();
		//     if ((int)unaff_x19 == 0) goto code_r0x005492a0;
		// code_r0x0054925c:
		//     FUN_005438a4("Found %u leaked objects:\n",unaff_x19 & 0xffffffff);
		//     puVar7 = (undefined8 *)register0x00000008;
		//     do {
		//       uVar6 = *puVar7;
		//       (*pcRam0000000001462770)(uVar6);
		//       FUN_00549e84(uVar6);
		//       unaff_x19 = unaff_x19 - 1;
		//       puVar7 = puVar7 + 1;
		//     } while (unaff_x19 != 0);
		//   }
		//   lVar5 = getenv("GC_ABORT_ON_LEAK");
		//   if (lVar5 != 0) {
		//     (*pcRam0000000001462778)("Leaked or smashed objects encountered");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		// code_r0x005492b4:
		//   if (*(int *)(unaff_x22 + 0xa90) == 0) {
		//     *(undefined1 *)(unaff_x23 + 0x26c) = 0;
		//   }
		//   else {
		//     do {
		//       cVar4 = (char)uRam00000000014caa98;
		//       cVar2 = '\x01';
		//       bVar3 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//       if (bVar3) {
		//         uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//         cVar2 = ExclusiveMonitorsStatus();
		//       }
		//     } while (cVar2 != '\0');
		//     if (cVar4 != '\0') {
		//       FUN_00544820();
		//     }
		//     iVar1 = *(int *)(unaff_x22 + 0xa90);
		//     *(undefined1 *)(unaff_x23 + 0x26c) = 0;
		//     if (iVar1 != 0) {
		//       uRam00000000014caa98 = 0;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x53EEF8
	public void UpdateOrgPanelState() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$UpdateOrgPanelState @ 0x53EEF8
		// // void Menu_PuanDurumu__UpdateOrgPanelState (Menu_PuanDurumu_o* __this, const MethodInfo* method);
		//
		// void FUN_0053eef8(long param_1,long param_2,undefined8 param_3,long param_4)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long *unaff_x19;
		//
		//   while( true ) {
		//     uVar2 = FUN_0053e844(param_2,param_1 + 0x18,param_4);
		//     if ((uVar2 & 1) == 0) {
		//       return;
		//     }
		//     do {
		//       lVar1 = unaff_x19[1];
		//       unaff_x19[1] = lVar1 + 0x20;
		//       if (lVar1 + 0x20 == unaff_x19[2]) {
		//         return;
		//       }
		//       uVar2 = FUN_0053e844(*unaff_x19 + 1,*unaff_x19 + 0x38);
		//     } while ((uVar2 & 1) != 0);
		//     param_1 = *unaff_x19;
		//     if (*(char *)(param_1 + 0x10) == '\0') break;
		//     if (*(long *)(param_1 + 8) == 0) {
		//       return;
		//     }
		//     param_4 = unaff_x19[1];
		//     param_2 = param_1 + 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x549614
	private void Org_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$Org_Click @ 0x549614
		// // void Menu_PuanDurumu__Org_Click (Menu_PuanDurumu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined8 FUN_00549614(ulong param_1)
		//
		// {
		//   long in_x9;
		//   ulong uVar1;
		//   uint in_w10;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//   long unaff_x21;
		//   ulong *unaff_x22;
		//
		//   if (((in_w10 & param_1 < unaff_x20) == 0) && ((long)unaff_x20 < 0 || in_w10 != 0)) {
		//     uVar1 = unaff_x20 - in_x9;
		//     if ((uVar1 < unaff_x20) && (uVar1 <= uRam00000000014629f0)) {
		//       uRam00000000014629f0 = uVar1;
		//     }
		//   }
		//   else {
		//     uVar1 = unaff_x19 + unaff_x20 + in_x9;
		//     if ((unaff_x20 < uVar1) && (uRam00000000014cafa0 <= uVar1)) {
		//       uRam00000000014cafa0 = uVar1;
		//     }
		//   }
		//   unaff_x22[2] = unaff_x20;
		//   unaff_x22[3] = param_1;
		//   FUN_00549328();
		//   lRam00000000014629d8 = unaff_x21 + 0x2000000U + *unaff_x22;
		//   if (CARRY8(unaff_x21 + 0x2000000U,*unaff_x22)) {
		//     lRam00000000014629d8 = -1;
		//   }
		//   if (pcRam00000000014caf70 != (code *)0x0) {
		//     (*pcRam00000000014caf70)();
		//   }
		//   return 1;
		// }
	}

	// RVA: 0x54933C
	private void Standing_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$Standing_Click @ 0x54933C
		// // void Menu_PuanDurumu__Standing_Click (Menu_PuanDurumu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0054933c(long param_1,long param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//
		//   if (4 < uRam00000000014caea8 >> 0xe) {
		//     (*pcRam0000000001462778)("Too many heap sections: Increase MAXHINCR or MAX_HEAP_SECTS");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   lVar6 = 0;
		//   while (uVar2 = param_1 + lVar6, uVar2 < 0x1001) {
		//     lVar6 = lVar6 + 0x1000;
		//     if (param_2 == lVar6) {
		//       return;
		//     }
		//   }
		//   uVar5 = (uVar2 + param_2) - lVar6;
		//   lVar4 = param_2 - lVar6;
		//   if (uVar5 <= uVar2) {
		//     if (param_2 + -0x1000 == lVar6) {
		//       return;
		//     }
		//     lVar4 = lVar4 + -0x1000;
		//     uVar5 = ((uVar2 + param_2) - lVar6) - 0x1000;
		//   }
		//   lVar3 = FUN_00545014(uVar2);
		//   if (lVar3 == 0) {
		//     return;
		//   }
		//   lVar1 = uRam00000000014caea8 * 0x10;
		//   uRam00000000014caea8 = uRam00000000014caea8 + 1;
		//   *(long *)(lVar1 + 0x158dd20) = param_1 + lVar6;
		//   *(long *)(lVar1 + 0x158dd28) = lVar4;
		//   *(long *)(lVar3 + 0x20) = lVar4;
		//   *(undefined1 *)(lVar3 + 0x19) = 0;
		//   FUN_00546e4c(uVar2);
		//   uRam0000000001507840 = uRam0000000001507840 + lVar4;
		//   uRam00000000014629d8 = uRam00000000014629d8 + lVar4;
		//   if (uRam00000000014629d8 < uRam0000000001507840) {
		//     uRam00000000014629d8 = 0xffffffffffffffff;
		//   }
		//   if ((uRam00000000014629f0 == 0) || (uVar2 <= uRam00000000014629f0)) {
		//     uRam00000000014629f0 = (param_1 + lVar6) - 8;
		//   }
		//   if (lVar4 + uVar2 < uRam00000000014cafa0) {
		//     return;
		//   }
		//   uRam00000000014cafa0 = uVar5;
		//   return;
		// }
	}

	// RVA: 0x54A508
	private void LoadStandign(GridController grid, int startNum, int endNum) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$LoadStandign @ 0x54A508
		// // void Menu_PuanDurumu__LoadStandign (Menu_PuanDurumu_o* __this, GridController_o* grid, int32_t startNum, int32_t endNum, const MethodInfo* method);
		//
		// undefined8 FUN_0054a508(long *param_1)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   char cVar3;
		//   bool bVar4;
		//   char cVar5;
		//   ulong *puVar6;
		//   int iVar7;
		//   ulong *puVar8;
		//   long in_x9;
		//   long *unaff_x19;
		//   ulong unaff_x20;
		//   ulong unaff_x21;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//
		//   do {
		//     if (*param_1 == in_x9) {
		//       param_1[2] = ~unaff_x20;
		//       if (*(int *)(unaff_x24 + 0xa90) == 0) {
		//         return 1;
		//       }
		//       uRam00000000014caa98 = 0;
		//       return 1;
		//     }
		//     param_1 = (long *)param_1[1];
		//   } while (param_1 != (long *)0x0);
		//   puVar6 = (ulong *)FUN_00544c70(0x18,1);
		//   if (puVar6 == (ulong *)0x0) {
		//     if (*(int *)(unaff_x24 + 0xa90) != 0) {
		//       uRam00000000014caa98 = 0;
		//     }
		//     puVar6 = (ulong *)(*pcRam0000000001462798)(0x18);
		//     if (puVar6 == (ulong *)0x0) {
		//       return 2;
		//     }
		//     if (*(int *)(unaff_x24 + 0xa90) != 0) {
		//       do {
		//         cVar5 = (char)uRam00000000014caa98;
		//         cVar3 = '\x01';
		//         bVar4 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//         if (bVar4) {
		//           uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//           cVar3 = ExclusiveMonitorsStatus();
		//         }
		//       } while (cVar3 != '\0');
		//       if (cVar5 != '\0') {
		//         FUN_00544820();
		//       }
		//     }
		//     unaff_x23 = (unaff_x21 >> (unaff_x19[1] + 3U & 0x3f) ^ unaff_x21 >> 3) &
		//                 (1L << (unaff_x19[1] & 0x3fU)) - 1U;
		//     puVar8 = *(ulong **)(*unaff_x19 + unaff_x23 * 8);
		//     if (puVar8 != (ulong *)0x0) {
		//       do {
		//         if (*puVar8 == ~unaff_x21) {
		//           puVar8[2] = ~unaff_x20;
		//           if (*(int *)(unaff_x24 + 0xa90) != 0) {
		//             uRam00000000014caa98 = 0;
		//           }
		//           FUN_00549e84(puVar6);
		//           return 1;
		//         }
		//         puVar8 = (ulong *)puVar8[1];
		//       } while (puVar8 != (ulong *)0x0);
		//     }
		//   }
		//   puVar6[2] = ~unaff_x20;
		//   *puVar6 = ~unaff_x21;
		//   puVar6[1] = *(ulong *)(*unaff_x19 + unaff_x23 * 8);
		//   *(ulong **)(*unaff_x19 + unaff_x23 * 8) = puVar6;
		//   unaff_x19[2] = unaff_x19[2] + 1;
		//   iVar7 = iRam00000000014caaa0;
		//   if (iRam00000000014caaa0 != 0) {
		//     uVar2 = *unaff_x19 + unaff_x23 * 8;
		//     lVar1 = (uVar2 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar1 + 0x154dd20) = 1L << (uVar2 >> 0xc & 0x3f) | *(ulong *)(lVar1 + 0x154dd20);
		//   }
		//   if (*(int *)(unaff_x24 + 0xa90) != 0) {
		//     uRam00000000014caa98 = 0;
		//     iVar7 = iRam00000000014caaa0;
		//   }
		//   if (iVar7 != 0) {
		//     lVar1 = ((ulong)puVar6 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar1 + 0x154dd20) =
		//          *(ulong *)(lVar1 + 0x154dd20) | 1L << ((ulong)puVar6 >> 0xc & 0x3f);
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x54A9F8
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$NewRowAdded @ 0x54A9F8
		// // void Menu_PuanDurumu__NewRowAdded (Menu_PuanDurumu_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0054a9f8(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *plVar4;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   long lVar5;
		//
		//   lVar1 = lRam00000000014cb0b0;
		//   plVar4 = (long *)((long)&__DT_RELA[0xada6].r_offset + unaff_x20 + (unaff_x19 >> 0x16 & 0x7ff) * 8)
		//   ;
		//   do {
		//     lVar3 = *plVar4;
		//     if (lVar3 == *(long *)(unaff_x20 + 0x8e8)) break;
		//     plVar4 = (long *)(lVar3 + 0x2018);
		//   } while (*(ulong *)(lVar3 + 0x2010) != unaff_x19 >> 0x16);
		//   lVar3 = *(long *)(*(long *)(lVar3 + (unaff_x19 >> 0xc & 0x3ff) * 8) + 0x28);
		//   if (lVar3 != 0) {
		//     lVar5 = *(long *)(unaff_x20 + 0x8c8);
		//     *(ulong *)(unaff_x20 + 0x8c8) = lVar5 + 0x10U;
		//     lVar2 = 1;
		//     if ((ulong)(*(long *)(unaff_x20 + 0x8b8) + lVar1 * 0x10) <= lVar5 + 0x10U) {
		//       uRam00000000014cb0d0 = 5;
		//       uRam00000000014cb0f0 = 1;
		//       if (iRam00000000014caa78 != 0) {
		//         FUN_00543d70("Mark stack overflow; current size = %lu entries\n");
		//       }
		//       *(long *)(unaff_x20 + 0x8c8) = lVar5 + -0x1ff0;
		//       lVar2 = -0x1ff;
		//     }
		//     *(ulong *)(lVar5 + lVar2 * 0x10) = unaff_x19;
		//     *(long *)(*(long *)(unaff_x20 + 0x8c8) + 8) = lVar3;
		//   }
		//   return;
		// }
	}

	// RVA: 0x54AE80
	private void NewRowAdded2(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$NewRowAdded2 @ 0x54AE80
		// // void Menu_PuanDurumu__NewRowAdded2 (Menu_PuanDurumu_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x0054b1b4) */
		//
		// void FUN_0054ae80(void)
		//
		// {
		//   ulong *puVar1;
		//   char cVar2;
		//   byte bVar3;
		//   char cVar4;
		//   bool bVar5;
		//   code *pcVar6;
		//   int iVar7;
		//   long *plVar8;
		//   long lVar9;
		//   long *plVar10;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   char *unaff_x23;
		//   ulong unaff_x24;
		//   long *unaff_x25;
		//   ulong uVar11;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long *in_stack_00000008;
		//   ulong in_stack_00000010;
		//   long in_stack_00000018;
		//   long in_stack_00000020;
		//   long *in_stack_00000028;
		//   long *in_stack_00000030;
		//   long in_stack_00000038;
		//
		//   do {
		//     FUN_00544820();
		//     do {
		//       do {
		//         uVar11 = (unaff_x24 >> (uRam0000000001462a28 + 3 & 0x3f) ^ in_stack_00000010) &
		//                  (1L << (uRam0000000001462a28 & 0x3f)) - 1U;
		//         plVar10 = *(long **)(*(long *)(unaff_x21 + 0x80) + uVar11 * 8);
		//         if (plVar10 != (long *)0x0) {
		//           plVar8 = (long *)0x0;
		//           do {
		//             if (*plVar10 == unaff_x27) {
		//               if (in_stack_00000028 != (long *)0x0) {
		//                 *in_stack_00000028 = plVar10[3];
		//               }
		//               if (in_stack_00000030 != (long *)0x0) {
		//                 *in_stack_00000030 = plVar10[2];
		//               }
		//               if (plVar8 == (long *)0x0) {
		//                 *(long *)(*(long *)(unaff_x21 + 0x80) + uVar11 * 8) = plVar10[1];
		//                 if (in_stack_00000038 == 0) goto code_r0x0054b124;
		// code_r0x0054b09c:
		//                 plVar10[2] = in_stack_00000038;
		//                 plVar10[3] = in_stack_00000018;
		//                 plVar10[5] = in_stack_00000020;
		//                 iVar7 = iRam00000000014caaa0;
		//                 if (iRam00000000014caaa0 != 0) {
		//                   lVar9 = unaff_x26 + ((ulong)plVar10 >> 0x12 & 0x7fff) * 8;
		//                   *(ulong *)(lVar9 + 0x464e0) =
		//                        *(ulong *)(lVar9 + 0x464e0) | 1L << ((ulong)plVar10 >> 0xc & 0x3f);
		//                 }
		//                 if (plVar8 == (long *)0x0) {
		//                   *(long **)(*(long *)(unaff_x21 + 0x80) + uVar11 * 8) = plVar10;
		//                   goto code_r0x0054b140;
		//                 }
		//                 plVar8[1] = (long)plVar10;
		//                 if (iVar7 != 0) {
		//                   lVar9 = unaff_x26 + ((ulong)plVar8 >> 0x12 & 0x7fff) * 8;
		//                   uVar11 = *(ulong *)(lVar9 + 0x464e0) | 1L << ((ulong)plVar8 >> 0xc & 0x3f);
		//                   goto code_r0x0054b170;
		//                 }
		//               }
		//               else {
		//                 plVar8[1] = plVar10[1];
		//                 if (iRam00000000014caaa0 != 0) {
		//                   lVar9 = unaff_x26 + ((ulong)plVar8 >> 0x12 & 0x7fff) * 8;
		//                   *(ulong *)(lVar9 + 0x464e0) =
		//                        *(ulong *)(lVar9 + 0x464e0) | 1L << ((ulong)plVar8 >> 0xc & 0x3f);
		//                 }
		//                 if (in_stack_00000038 != 0) goto code_r0x0054b09c;
		// code_r0x0054b124:
		//                 lRam00000000014cafb8 = lRam00000000014cafb8 + -1;
		//                 iVar7 = iRam00000000014caaa0;
		//                 if (plVar8 != (long *)0x0) goto code_r0x0054b174;
		// code_r0x0054b140:
		//                 if (iVar7 != 0) {
		//                   uVar11 = *(long *)(unaff_x21 + 0x80) + uVar11 * 8;
		//                   lVar9 = unaff_x26 + (uVar11 >> 0x12 & 0x7fff) * 8;
		//                   uVar11 = 1L << (uVar11 >> 0xc & 0x3f) | *(ulong *)(lVar9 + 0x464e0);
		// code_r0x0054b170:
		//                   *(ulong *)(lVar9 + 0x464e0) = uVar11;
		//                 }
		//               }
		// code_r0x0054b174:
		//               if (iRam00000000014caa90 != 0) {
		//                 unaff_x23[0] = '\0';
		//                 unaff_x23[1] = '\0';
		//                 unaff_x23[2] = '\0';
		//                 unaff_x23[3] = '\0';
		//                 unaff_x23[4] = '\0';
		//                 unaff_x23[5] = '\0';
		//                 unaff_x23[6] = '\0';
		//                 unaff_x23[7] = '\0';
		//               }
		//               if (unaff_x25 == (long *)0x0) {
		//                 return;
		//               }
		//               if (unaff_x25 == (long *)0x0) {
		//                 return;
		//               }
		//               plVar10 = (long *)(((ulong)unaff_x25 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//               goto code_r0x00549ecc;
		//             }
		//             puVar1 = (ulong *)(plVar10 + 1);
		//             plVar8 = plVar10;
		//             plVar10 = (long *)*puVar1;
		//           } while ((long *)*puVar1 != (long *)0x0);
		//         }
		//         if (unaff_x25 != (long *)0x0) {
		// code_r0x0054af60:
		//           if (in_stack_00000028 != (long *)0x0) {
		//             *in_stack_00000028 = 0;
		//           }
		//           if (in_stack_00000030 != (long *)0x0) {
		//             *in_stack_00000030 = 0;
		//           }
		//           *unaff_x25 = unaff_x27;
		//           unaff_x25[2] = in_stack_00000038;
		//           unaff_x25[3] = in_stack_00000018;
		//           unaff_x25[4] = *(long *)(unaff_x19 + 0x20);
		//           unaff_x25[5] = in_stack_00000020;
		//           lVar9 = *(long *)(unaff_x21 + 0x80);
		//           unaff_x25[1] = *(long *)(lVar9 + uVar11 * 8);
		//           lRam00000000014cafb8 = lRam00000000014cafb8 + 1;
		//           *(long **)(lVar9 + uVar11 * 8) = unaff_x25;
		//           iVar7 = iRam00000000014caaa0;
		//           if (iRam00000000014caaa0 != 0) {
		//             uVar11 = *(long *)(unaff_x21 + 0x80) + uVar11 * 8;
		//             lVar9 = unaff_x26 + (uVar11 >> 0x12 & 0x7fff) * 8;
		//             *(ulong *)(lVar9 + 0x464e0) = 1L << (uVar11 >> 0xc & 0x3f) | *(ulong *)(lVar9 + 0x464e0)
		//             ;
		//           }
		//           if (iRam00000000014caa90 != 0) {
		//             unaff_x23[0] = '\0';
		//             unaff_x23[1] = '\0';
		//             unaff_x23[2] = '\0';
		//             unaff_x23[3] = '\0';
		//             unaff_x23[4] = '\0';
		//             unaff_x23[5] = '\0';
		//             unaff_x23[6] = '\0';
		//             unaff_x23[7] = '\0';
		//             iVar7 = iRam00000000014caaa0;
		//           }
		//           if (iVar7 == 0) {
		//             return;
		//           }
		//           lVar9 = unaff_x26 + ((ulong)unaff_x25 >> 0x12 & 0x7fff) * 8;
		//           *(ulong *)(lVar9 + 0x464e0) =
		//                *(ulong *)(lVar9 + 0x464e0) | 1L << ((ulong)unaff_x25 >> 0xc & 0x3f);
		//           return;
		//         }
		//         if (in_stack_00000038 == 0) {
		// code_r0x0054b1b8:
		//           if (in_stack_00000028 != (long *)0x0) {
		//             *in_stack_00000028 = 0;
		//           }
		//           if (in_stack_00000030 != (long *)0x0) {
		//             *in_stack_00000030 = 0;
		//           }
		//           if (iRam00000000014caa90 != 0) {
		//             unaff_x23[0] = '\0';
		//             unaff_x23[1] = '\0';
		//             unaff_x23[2] = '\0';
		//             unaff_x23[3] = '\0';
		//             unaff_x23[4] = '\0';
		//             unaff_x23[5] = '\0';
		//             unaff_x23[6] = '\0';
		//             unaff_x23[7] = '\0';
		//           }
		//           return;
		//         }
		//         plVar10 = in_stack_00000008;
		//         do {
		//           lVar9 = *plVar10;
		//           if (*(long *)(lVar9 + 0x2010) == unaff_x20) break;
		//           plVar10 = (long *)(lVar9 + unaff_x22);
		//         } while (lVar9 != *(long *)(unaff_x26 + 0xa8));
		//         unaff_x19 = *(long *)(lVar9 + unaff_x28 * 8);
		//         if (unaff_x19 == 0) goto code_r0x0054b1b8;
		//         unaff_x25 = (long *)FUN_00544c70(0x30,1);
		//         pcVar6 = pcRam0000000001462798;
		//         if (unaff_x25 != (long *)0x0) goto code_r0x0054af60;
		//         if (iRam00000000014caa90 != 0) {
		//           unaff_x23[0] = '\0';
		//           unaff_x23[1] = '\0';
		//           unaff_x23[2] = '\0';
		//           unaff_x23[3] = '\0';
		//           unaff_x23[4] = '\0';
		//           unaff_x23[5] = '\0';
		//           unaff_x23[6] = '\0';
		//           unaff_x23[7] = '\0';
		//         }
		//         unaff_x25 = (long *)(*pcVar6)(0x30);
		//         if (unaff_x25 == (long *)0x0) {
		//           return;
		//         }
		//       } while (iRam00000000014caa90 == 0);
		//       do {
		//         cVar2 = *unaff_x23;
		//         cVar4 = '\x01';
		//         bVar5 = (bool)ExclusiveMonitorPass(unaff_x23,0x10);
		//         if (bVar5) {
		//           *unaff_x23 = '\x01';
		//           cVar4 = ExclusiveMonitorsStatus();
		//         }
		//       } while (cVar4 != '\0');
		//     } while (cVar2 == '\0');
		//   } while( true );
		//   while (plVar10 = (long *)(lVar9 + 0x2018), *(ulong *)(lVar9 + 0x2010) != (ulong)unaff_x25 >> 0x16)
		//   {
		// code_r0x00549ecc:
		//     lVar9 = *plVar10;
		//     if (lVar9 == lRam00000000015078e8) break;
		//   }
		//   lVar9 = *(long *)(lVar9 + ((ulong)unaff_x25 >> 0xc & 0x3ff) * 8);
		//   uVar11 = *(ulong *)(lVar9 + 0x20);
		//   bVar3 = *(byte *)(lVar9 + 0x18);
		//   if (uVar11 < 0x810) {
		//     if (iRam00000000014caa90 != 0) {
		//       do {
		//         cVar4 = (char)uRam00000000014caa98;
		//         cVar2 = '\x01';
		//         bVar5 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//         if (bVar5) {
		//           uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//           cVar2 = ExclusiveMonitorsStatus();
		//         }
		//       } while (cVar2 != '\0');
		//       if (cVar4 != '\0') {
		//         FUN_00544820();
		//       }
		//     }
		//     lRam0000000001507898 = lRam0000000001507898 + uVar11;
		//     if (bVar3 == 2) {
		//       lRam00000000014caed0 = lRam00000000014caed0 - uVar11;
		//     }
		//     if ((8 < uVar11) && (*(int *)((ulong)bVar3 * 0x20 + 0x14627bc) != 0)) {
		//       memset(unaff_x25 + 1,0,uVar11 - 8);
		//     }
		//     lVar9 = *(long *)((ulong)bVar3 * 0x20 + 0x14627a0);
		//     *unaff_x25 = *(long *)(lVar9 + (uVar11 >> 4) * 8);
		//     *(long **)(lVar9 + (uVar11 >> 4) * 8) = unaff_x25;
		//   }
		//   else {
		//     if (iRam00000000014caa90 != 0) {
		//       do {
		//         cVar4 = (char)uRam00000000014caa98;
		//         cVar2 = '\x01';
		//         bVar5 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//         if (bVar5) {
		//           uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//           cVar2 = ExclusiveMonitorsStatus();
		//         }
		//       } while (cVar2 != '\0');
		//       if (cVar4 != '\0') {
		//         FUN_00544820((ulong)unaff_x25 & 0xfffffffffffff000);
		//       }
		//     }
		//     lRam0000000001507898 = lRam0000000001507898 + uVar11;
		//     if (bVar3 == 2) {
		//       lRam00000000014caed0 = lRam00000000014caed0 - uVar11;
		//     }
		//     if (0x1fff < uVar11 + 0xfff) {
		//       lRam0000000001507868 = lRam0000000001507868 - (uVar11 + 0xfff & 0xfffffffffffff000);
		//     }
		//     FUN_00546e4c((ulong)unaff_x25 & 0xfffffffffffff000);
		//   }
		//   if (iRam00000000014caa90 != 0) {
		//     uRam00000000014caa98 = 0;
		//   }
		//   return;
		// }
	}

	// RVA: 0x54B140
	private void NewRowAdded3(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$NewRowAdded3 @ 0x54B140
		// // void Menu_PuanDurumu__NewRowAdded3 (Menu_PuanDurumu_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0054b140(undefined8 *param_1)
		//
		// {
		//   byte bVar1;
		//   char cVar2;
		//   bool bVar3;
		//   char cVar4;
		//   int in_w10;
		//   long lVar5;
		//   long *plVar6;
		//   undefined8 *in_x16;
		//   long in_x17;
		//   long in_x18;
		//   ulong uVar7;
		//   long unaff_x25;
		//
		//   if (in_w10 != 0) {
		//     uVar7 = *(long *)(in_x18 + 0x80) + unaff_x25 * 8;
		//     lVar5 = in_x17 + (uVar7 >> 0x12 & 0x7fff) * 8;
		//     *(ulong *)(lVar5 + 0x464e0) = 1L << (uVar7 >> 0xc & 0x3f) | *(ulong *)(lVar5 + 0x464e0);
		//   }
		//   if (iRam00000000014caa90 != 0) {
		//     *in_x16 = 0;
		//   }
		//   if (param_1 == (undefined8 *)0x0) {
		//     return;
		//   }
		//   if (param_1 != (undefined8 *)0x0) {
		//     plVar6 = (long *)(((ulong)param_1 >> 0x16 & 0x7ff) * 8 + 0x1715d20);
		//     do {
		//       lVar5 = *plVar6;
		//       if (lVar5 == lRam00000000015078e8) break;
		//       plVar6 = (long *)(lVar5 + 0x2018);
		//     } while (*(ulong *)(lVar5 + 0x2010) != (ulong)param_1 >> 0x16);
		//     lVar5 = *(long *)(lVar5 + ((ulong)param_1 >> 0xc & 0x3ff) * 8);
		//     uVar7 = *(ulong *)(lVar5 + 0x20);
		//     bVar1 = *(byte *)(lVar5 + 0x18);
		//     if (uVar7 < 0x810) {
		//       if (iRam00000000014caa90 != 0) {
		//         do {
		//           cVar4 = (char)uRam00000000014caa98;
		//           cVar2 = '\x01';
		//           bVar3 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//           if (bVar3) {
		//             uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//             cVar2 = ExclusiveMonitorsStatus();
		//           }
		//         } while (cVar2 != '\0');
		//         if (cVar4 != '\0') {
		//           FUN_00544820();
		//         }
		//       }
		//       lRam0000000001507898 = lRam0000000001507898 + uVar7;
		//       if (bVar1 == 2) {
		//         lRam00000000014caed0 = lRam00000000014caed0 - uVar7;
		//       }
		//       if ((8 < uVar7) && (*(int *)((ulong)bVar1 * 0x20 + 0x14627bc) != 0)) {
		//         memset(param_1 + 1,0,uVar7 - 8);
		//       }
		//       lVar5 = *(long *)((ulong)bVar1 * 0x20 + 0x14627a0);
		//       *param_1 = *(undefined8 *)(lVar5 + (uVar7 >> 4) * 8);
		//       *(undefined8 **)(lVar5 + (uVar7 >> 4) * 8) = param_1;
		//     }
		//     else {
		//       if (iRam00000000014caa90 != 0) {
		//         do {
		//           cVar4 = (char)uRam00000000014caa98;
		//           cVar2 = '\x01';
		//           bVar3 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//           if (bVar3) {
		//             uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//             cVar2 = ExclusiveMonitorsStatus();
		//           }
		//         } while (cVar2 != '\0');
		//         if (cVar4 != '\0') {
		//           FUN_00544820((ulong)param_1 & 0xfffffffffffff000);
		//         }
		//       }
		//       lRam0000000001507898 = lRam0000000001507898 + uVar7;
		//       if (bVar1 == 2) {
		//         lRam00000000014caed0 = lRam00000000014caed0 - uVar7;
		//       }
		//       if (0x1fff < uVar7 + 0xfff) {
		//         lRam0000000001507868 = lRam0000000001507868 - (uVar7 + 0xfff & 0xfffffffffffff000);
		//       }
		//       FUN_00546e4c((ulong)param_1 & 0xfffffffffffff000);
		//     }
		//     if (iRam00000000014caa90 != 0) {
		//       uRam00000000014caa98 = 0;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x54B3BC
	private void LoadAllMatches(int week) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$LoadAllMatches @ 0x54B3BC
		// // void Menu_PuanDurumu__LoadAllMatches (Menu_PuanDurumu_o* __this, int32_t week, const MethodInfo* method);
		//
		// ulong * FUN_0054b3bc(void)
		//
		// {
		//   bool bVar1;
		//   uint uVar2;
		//   long lVar3;
		//   ulong *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   ulong *puVar7;
		//   ulong uVar8;
		//   ulong *puVar9;
		//   ulong uVar10;
		//   ulong uVar11;
		//   long unaff_x19;
		//   ulong uVar12;
		//   ulong *unaff_x21;
		//   ulong unaff_x26;
		//   ulong unaff_x27;
		//   undefined4 uVar13;
		//   long unaff_x28;
		//   ulong *in_stack_00000008;
		//
		//   if ((long)unaff_x21 - unaff_x19 < 0) {
		//     return unaff_x21;
		//   }
		//   uVar12 = 0x1000;
		// code_r0x0054b4b0:
		//   puVar9 = (ulong *)*unaff_x21;
		//   uVar5 = unaff_x21[1];
		//   do {
		//     uVar13 = (undefined4)unaff_x28;
		//     if ((uVar5 & 0xfffffffffffffc03) == 0) {
		//       unaff_x21 = unaff_x21 + -2;
		//       if (uVar5 < 8) goto code_r0x0054b9fc;
		//       puVar4 = (ulong *)((long)puVar9 + uVar5);
		// code_r0x0054b720:
		//       uVar12 = (long)puVar9 + (uVar12 - (long)puVar4);
		//       puVar4 = puVar4 + -3;
		//       goto code_r0x0054b72c;
		//     }
		//     uVar2 = (uint)uVar5 & 3;
		//     if (uVar2 == 1) {
		//       unaff_x21 = unaff_x21 + -2;
		//       uVar5 = uVar5 & 0xfffffffffffffffc;
		//       uVar12 = uVar12 - 0x100;
		//       goto joined_r0x0054b518;
		//     }
		//     if (uVar2 == 2) {
		//       uVar12 = uVar12 - 100;
		//       unaff_x21 = (ulong *)(**(code **)((uVar5 >> 2 & 0x3f) * 8 + 0x15078f0))
		//                                      (puVar9,unaff_x21 + -2,in_stack_00000008,uVar5 >> 8);
		//       goto code_r0x0054b9fc;
		//     }
		//     if (uVar2 != 3) {
		//       puVar4 = puVar9 + 0x7f;
		//       *unaff_x21 = (ulong)puVar4;
		//       unaff_x21[1] = uVar5 - 0x3f8;
		//       goto code_r0x0054b720;
		//     }
		//     if ((long)uVar5 < 0) {
		//       if (*puVar9 == 0) break;
		//       puVar4 = (ulong *)(*puVar9 + (-0xd - uVar5));
		//     }
		//     else {
		//       puVar4 = (ulong *)((long)puVar9 + (uVar5 - 3));
		//     }
		//     uVar5 = *puVar4;
		//   } while (uVar5 != 0);
		//   unaff_x21 = unaff_x21 + -2;
		//   goto code_r0x0054b9fc;
		// joined_r0x0054b518:
		//   if (uVar5 == 0) goto code_r0x0054b9fc;
		//   if ((((long)uVar5 < 0) && (uVar6 = *puVar9, unaff_x27 <= uVar6)) && (uVar6 < unaff_x26)) {
		//     lVar3 = (uVar6 >> 0xc & 7) * 0x10;
		//     Hint_Prefetch(uVar6,0,0,1);
		//     if (*(ulong *)(&stack0x00000010 + lVar3) == uVar6 >> 0xc) {
		//       lVar3 = *(long *)(&stack0x00000018 + lVar3);
		//     }
		//     else {
		//       lVar3 = FUN_00544e74(uVar6);
		//       if (lVar3 == 0) goto code_r0x0054b6c4;
		//     }
		//     uVar8 = uVar6 >> 4 & 0xff;
		//     uVar10 = (ulong)*(ushort *)(*(long *)(lVar3 + 0x30) + uVar8 * 2);
		//     if ((uVar6 & 0xf) != 0 || uVar10 != 0) {
		//       if ((*(byte *)(lVar3 + 0x19) >> 5 & 1) == 0) {
		//         uVar11 = uVar6 & 0xf | uVar10 << 4;
		//         if (*(char *)(uVar11 + 0x150cd20) == '\0') {
		// code_r0x0054b66c:
		//           if (iRam0000000001462780 == 0) {
		//             FUN_00543ea0(uVar6);
		//           }
		//           else {
		//             FUN_00543f54(uVar6);
		//           }
		//           goto code_r0x0054b6c4;
		//         }
		//         uVar8 = uVar8 - uVar10;
		//         uVar6 = uVar6 - uVar11;
		//       }
		//       else {
		//         if ((uVar6 - *(ulong *)(lVar3 + 0x10) == (uVar6 & 0xfff)) &&
		//            (*(char *)((uVar6 & 0xfff) + 0x150cd20) == '\0')) goto code_r0x0054b66c;
		//         uVar8 = 0;
		//         uVar6 = *(ulong *)(lVar3 + 0x10);
		//       }
		//     }
		//     puVar4 = (ulong *)(lVar3 + (uVar8 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//     uVar10 = *puVar4;
		//     uVar8 = unaff_x28 << (uVar8 & 0x3f);
		//     if ((uVar8 & uVar10) == 0) {
		//       *puVar4 = uVar8 | uVar10;
		//       uVar8 = *(ulong *)(lVar3 + 0x28);
		//       *(long *)(lVar3 + 0x38) = *(long *)(lVar3 + 0x38) + 1;
		//       if (uVar8 != 0) {
		//         puVar4 = unaff_x21 + 2;
		//         if (in_stack_00000008 <= puVar4) {
		//           uRam00000000014cb0d0 = 5;
		//           uRam00000000014cb0f0 = uVar13;
		//           if (iRam00000000014caa78 != 0) {
		//             FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0);
		//           }
		//           puVar4 = unaff_x21 + -0x3fe;
		//         }
		//         *puVar4 = uVar6;
		//         puVar4[1] = uVar8;
		//         unaff_x21 = puVar4;
		//       }
		//     }
		//   }
		// code_r0x0054b6c4:
		//   uVar5 = uVar5 << 1;
		//   puVar9 = puVar9 + 1;
		//   goto joined_r0x0054b518;
		//   while( true ) {
		//     uVar5 = puVar4[1];
		//     if ((unaff_x27 <= uVar5) && (uVar5 < unaff_x26)) {
		//       Hint_Prefetch(uVar5,0,0,1);
		//       goto code_r0x0054b934;
		//     }
		//     bVar1 = puVar4 < puVar9;
		//     puVar4 = puVar4 + -2;
		//     if (bVar1) break;
		// code_r0x0054b72c:
		//     Hint_Prefetch(puVar4 + -0xe,0,0,1);
		//     uVar5 = puVar4[2];
		//     if ((unaff_x27 <= uVar5) && (uVar5 < unaff_x26)) {
		//       puVar4 = puVar4 + 1;
		//       Hint_Prefetch(uVar5,0,0,1);
		//       goto code_r0x0054b934;
		//     }
		//     if (puVar4 + 1 < puVar9) break;
		//   }
		//   goto code_r0x0054b9fc;
		// code_r0x0054b934:
		//   if (puVar4 < puVar9) goto code_r0x0054b93c;
		//   uVar6 = *puVar9;
		//   Hint_Prefetch(puVar9 + 0x10,0,0,1);
		//   if ((unaff_x27 <= uVar6) && (uVar6 < unaff_x26)) {
		//     lVar3 = (uVar6 >> 0xc & 7) * 0x10;
		//     Hint_Prefetch(uVar6,0,0,1);
		//     if (*(ulong *)(&stack0x00000010 + lVar3) == uVar6 >> 0xc) {
		//       lVar3 = *(long *)(&stack0x00000018 + lVar3);
		//     }
		//     else {
		//       lVar3 = FUN_00544e74(uVar6);
		//       if (lVar3 == 0) goto code_r0x0054b858;
		//     }
		//     uVar8 = uVar6 >> 4 & 0xff;
		//     uVar10 = (ulong)*(ushort *)(*(long *)(lVar3 + 0x30) + uVar8 * 2);
		//     if ((uVar6 & 0xf) != 0 || uVar10 != 0) {
		//       if ((*(byte *)(lVar3 + 0x19) >> 5 & 1) == 0) {
		//         uVar11 = uVar6 & 0xf | uVar10 << 4;
		//         if (*(char *)(uVar11 + 0x150cd20) == '\0') {
		// code_r0x0054b8e0:
		//           if (iRam0000000001462780 == 0) {
		//             FUN_00543ea0(uVar6);
		//           }
		//           else {
		//             FUN_00543f54(uVar6);
		//           }
		//           goto code_r0x0054b858;
		//         }
		//         uVar8 = uVar8 - uVar10;
		//         uVar6 = uVar6 - uVar11;
		//       }
		//       else {
		//         if ((uVar6 - *(ulong *)(lVar3 + 0x10) == (uVar6 & 0xfff)) &&
		//            (*(char *)((uVar6 & 0xfff) + 0x150cd20) == '\0')) goto code_r0x0054b8e0;
		//         uVar8 = 0;
		//         uVar6 = *(ulong *)(lVar3 + 0x10);
		//       }
		//     }
		//     puVar7 = (ulong *)(lVar3 + (uVar8 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//     uVar10 = *puVar7;
		//     uVar8 = unaff_x28 << (uVar8 & 0x3f);
		//     if ((uVar8 & uVar10) == 0) {
		//       *puVar7 = uVar8 | uVar10;
		//       uVar8 = *(ulong *)(lVar3 + 0x28);
		//       *(long *)(lVar3 + 0x38) = *(long *)(lVar3 + 0x38) + 1;
		//       if (uVar8 != 0) {
		//         puVar7 = unaff_x21 + 2;
		//         if (in_stack_00000008 <= puVar7) {
		//           uRam00000000014cb0d0 = 5;
		//           uRam00000000014cb0f0 = uVar13;
		//           if (iRam00000000014caa78 != 0) {
		//             FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0);
		//           }
		//           puVar7 = unaff_x21 + -0x3fe;
		//         }
		//         *puVar7 = uVar6;
		//         puVar7[1] = uVar8;
		//         unaff_x21 = puVar7;
		//       }
		//     }
		//   }
		// code_r0x0054b858:
		//   puVar9 = puVar9 + 1;
		//   goto code_r0x0054b934;
		// code_r0x0054b93c:
		//   lVar3 = (uVar5 >> 0xc & 7) * 0x10;
		//   if (*(ulong *)(&stack0x00000010 + lVar3) == uVar5 >> 0xc) {
		//     lVar3 = *(long *)(&stack0x00000018 + lVar3);
		//   }
		//   else {
		//     lVar3 = FUN_00544e74(uVar5);
		//     if (lVar3 == 0) goto code_r0x0054b9fc;
		//   }
		//   uVar6 = uVar5 >> 4 & 0xff;
		//   uVar8 = (ulong)*(ushort *)(*(long *)(lVar3 + 0x30) + uVar6 * 2);
		//   if ((uVar5 & 0xf) != 0 || uVar8 != 0) {
		//     if ((*(byte *)(lVar3 + 0x19) >> 5 & 1) == 0) {
		//       uVar10 = uVar5 & 0xf | uVar8 << 4;
		//       if (*(char *)(uVar10 + 0x150cd20) == '\0') {
		// code_r0x0054b45c:
		//         if (iRam0000000001462780 == 0) {
		//           FUN_00543ea0(uVar5);
		//         }
		//         else {
		//           FUN_00543f54(uVar5);
		//         }
		//         goto code_r0x0054b9fc;
		//       }
		//       uVar6 = uVar6 - uVar8;
		//       uVar5 = uVar5 - uVar10;
		//     }
		//     else {
		//       if ((uVar5 - *(ulong *)(lVar3 + 0x10) == (uVar5 & 0xfff)) &&
		//          (*(char *)((uVar5 & 0xfff) + 0x150cd20) == '\0')) goto code_r0x0054b45c;
		//       uVar6 = 0;
		//       uVar5 = *(ulong *)(lVar3 + 0x10);
		//     }
		//   }
		//   puVar9 = (ulong *)(lVar3 + (uVar6 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//   uVar8 = *puVar9;
		//   uVar6 = unaff_x28 << (uVar6 & 0x3f);
		//   if ((uVar8 & uVar6) == 0) {
		//     *puVar9 = uVar8 | uVar6;
		//     uVar6 = *(ulong *)(lVar3 + 0x28);
		//     *(long *)(lVar3 + 0x38) = *(long *)(lVar3 + 0x38) + 1;
		//     if (uVar6 != 0) {
		//       puVar9 = unaff_x21 + 2;
		//       if (in_stack_00000008 <= puVar9) {
		//         uRam00000000014cb0d0 = 5;
		//         uRam00000000014cb0f0 = uVar13;
		//         if (iRam00000000014caa78 != 0) {
		//           FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0);
		//         }
		//         puVar9 = unaff_x21 + -0x3fe;
		//       }
		//       *puVar9 = uVar5;
		//       puVar9[1] = uVar6;
		//       unaff_x21 = puVar9;
		//     }
		//   }
		// code_r0x0054b9fc:
		//   if ((long)((long)unaff_x21 - unaff_x19 | uVar12) < 0) {
		//     return unaff_x21;
		//   }
		//   goto code_r0x0054b4b0;
		// }
	}

	// RVA: 0x54B7EC
	private void LoadTeamMatches(int startWeek) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$LoadTeamMatches @ 0x54B7EC
		// // void Menu_PuanDurumu__LoadTeamMatches (Menu_PuanDurumu_o* __this, int32_t startWeek, const MethodInfo* method);
		//
		// ulong * FUN_0054b7ec(ulong param_1,ulong param_2)
		//
		// {
		//   bool bVar1;
		//   uint uVar2;
		//   ulong *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong *in_x9;
		//   ulong uVar8;
		//   ulong *puVar9;
		//   ulong uVar10;
		//   ulong in_x10;
		//   long in_x12;
		//   undefined1 *in_x13;
		//   ulong unaff_x19;
		//   ulong *unaff_x20;
		//   ulong *unaff_x21;
		//   ulong unaff_x22;
		//   ulong *unaff_x23;
		//   ulong unaff_x24;
		//   ulong unaff_x26;
		//   ulong unaff_x27;
		//   undefined4 uVar11;
		//   long unaff_x28;
		//   ulong *in_stack_00000008;
		//
		// code_r0x0054b7ec:
		//   uVar5 = unaff_x28 << (param_1 & 0x3f);
		//   uVar11 = (undefined4)unaff_x28;
		//   puVar3 = unaff_x21;
		//   if ((uVar5 & in_x10) == 0) {
		//     *in_x9 = uVar5 | in_x10;
		//     uVar5 = *(ulong *)(param_2 + 0x28);
		//     *(long *)(param_2 + 0x38) = *(long *)(param_2 + 0x38) + 1;
		//     if (uVar5 != 0) {
		//       puVar3 = unaff_x21 + 2;
		//       if (in_stack_00000008 <= puVar3) {
		//         uRam00000000014cb0d0 = 5;
		//         uRam00000000014cb0f0 = uVar11;
		//         if (iRam00000000014caa78 != 0) {
		//           FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0);
		//           in_x13 = &stack0x00000010;
		//         }
		//         puVar3 = unaff_x21 + -0x3fe;
		//       }
		//       *puVar3 = unaff_x22;
		//       puVar3[1] = uVar5;
		//     }
		//   }
		// code_r0x0054b858:
		//   do {
		//     unaff_x23 = unaff_x23 + 1;
		// code_r0x0054b934:
		//     if (unaff_x20 < unaff_x23) {
		//       if (*(ulong *)(in_x13 + (unaff_x24 >> 0xc & 7) * 0x10) == unaff_x24 >> 0xc) {
		//         uVar5 = *(ulong *)((long)(in_x13 + (unaff_x24 >> 0xc & 7) * 0x10) + 8);
		//       }
		//       else {
		//         uVar5 = FUN_00544e74(unaff_x24);
		//         in_x13 = &stack0x00000010;
		//         if (uVar5 == 0) goto code_r0x0054b9fc;
		//       }
		//       uVar6 = unaff_x24 >> 4 & 0xff;
		//       uVar8 = (ulong)*(ushort *)(*(long *)(uVar5 + 0x30) + uVar6 * 2);
		//       if ((unaff_x24 & 0xf) != 0 || uVar8 != 0) {
		//         if ((*(byte *)(uVar5 + 0x19) >> 5 & 1) == 0) {
		//           uVar4 = unaff_x24 & 0xf | uVar8 << 4;
		//           if (*(char *)(uVar4 + 0x150cd20) == '\0') {
		// code_r0x0054b45c:
		//             if (iRam0000000001462780 == 0) {
		//               FUN_00543ea0(unaff_x24);
		//             }
		//             else {
		//               FUN_00543f54(unaff_x24);
		//             }
		//             in_x13 = &stack0x00000010;
		//             goto code_r0x0054b9fc;
		//           }
		//           uVar6 = uVar6 - uVar8;
		//           unaff_x24 = unaff_x24 - uVar4;
		//         }
		//         else {
		//           if ((unaff_x24 - *(ulong *)(uVar5 + 0x10) == (unaff_x24 & 0xfff)) &&
		//              (*(char *)((unaff_x24 & 0xfff) + 0x150cd20) == '\0')) goto code_r0x0054b45c;
		//           uVar6 = 0;
		//           unaff_x24 = *(ulong *)(uVar5 + 0x10);
		//         }
		//       }
		//       puVar9 = (ulong *)(uVar5 + (uVar6 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//       uVar8 = *puVar9;
		//       uVar6 = unaff_x28 << (uVar6 & 0x3f);
		//       if ((uVar8 & uVar6) == 0) {
		//         *puVar9 = uVar8 | uVar6;
		//         uVar6 = *(ulong *)(uVar5 + 0x28);
		//         *(long *)(uVar5 + 0x38) = *(long *)(uVar5 + 0x38) + 1;
		//         if (uVar6 != 0) {
		//           puVar9 = puVar3 + 2;
		//           if (in_stack_00000008 <= puVar9) {
		//             uRam00000000014cb0d0 = 5;
		//             uRam00000000014cb0f0 = uVar11;
		//             if (iRam00000000014caa78 != 0) {
		//               FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0)
		//               ;
		//               in_x13 = &stack0x00000010;
		//             }
		//             puVar9 = puVar3 + -0x3fe;
		//           }
		//           *puVar9 = unaff_x24;
		//           puVar9[1] = uVar6;
		//           puVar3 = puVar9;
		//         }
		//       }
		// code_r0x0054b9fc:
		//       do {
		//         if ((long)((long)puVar3 - in_x12 | unaff_x19) < 0) {
		//           return puVar3;
		//         }
		//         unaff_x23 = (ulong *)*puVar3;
		//         uVar5 = puVar3[1];
		//         do {
		//           if ((uVar5 & 0xfffffffffffffc03) == 0) {
		//             puVar3 = puVar3 + -2;
		//             if (uVar5 < 8) goto code_r0x0054b9fc;
		//             puVar9 = (ulong *)((long)unaff_x23 + uVar5);
		// code_r0x0054b720:
		//             unaff_x19 = (long)unaff_x23 + (unaff_x19 - (long)puVar9);
		//             unaff_x20 = puVar9 + -3;
		//             goto code_r0x0054b72c;
		//           }
		//           uVar2 = (uint)uVar5 & 3;
		//           if (uVar2 == 1) {
		//             puVar3 = puVar3 + -2;
		//             uVar5 = uVar5 & 0xfffffffffffffffc;
		//             unaff_x19 = unaff_x19 - 0x100;
		//             if (uVar5 == 0) goto code_r0x0054b9fc;
		//             goto code_r0x0054b6c0;
		//           }
		//           if (uVar2 == 2) {
		//             unaff_x19 = unaff_x19 - 100;
		//             puVar3 = (ulong *)(**(code **)((uVar5 >> 2 & 0x3f) * 8 + 0x15078f0))
		//                                         (unaff_x23,puVar3 + -2,in_stack_00000008,uVar5 >> 8);
		//             in_x13 = &stack0x00000010;
		//             goto code_r0x0054b9fc;
		//           }
		//           if (uVar2 != 3) {
		//             puVar9 = unaff_x23 + 0x7f;
		//             *puVar3 = (ulong)puVar9;
		//             puVar3[1] = uVar5 - 0x3f8;
		//             goto code_r0x0054b720;
		//           }
		//           if ((long)uVar5 < 0) {
		//             if (*unaff_x23 == 0) break;
		//             puVar9 = (ulong *)(*unaff_x23 + (-0xd - uVar5));
		//           }
		//           else {
		//             puVar9 = (ulong *)((long)unaff_x23 + (uVar5 - 3));
		//           }
		//           uVar5 = *puVar9;
		//         } while (uVar5 != 0);
		//         puVar3 = puVar3 + -2;
		//       } while( true );
		//     }
		//     unaff_x22 = *unaff_x23;
		//     Hint_Prefetch(unaff_x23 + 0x10,0,0,1);
		//   } while ((unaff_x22 < unaff_x27) || (unaff_x26 <= unaff_x22));
		//   Hint_Prefetch(unaff_x22,0,0,1);
		//   if (*(ulong *)(in_x13 + (unaff_x22 >> 0xc & 7) * 0x10) != unaff_x22 >> 0xc) goto code_r0x0054b860;
		//   param_2 = *(ulong *)((long)(in_x13 + (unaff_x22 >> 0xc & 7) * 0x10) + 8);
		//   goto code_r0x0054b7c0;
		// code_r0x0054b6c0:
		//   do {
		//     if ((((long)uVar5 < 0) && (uVar6 = *unaff_x23, unaff_x27 <= uVar6)) && (uVar6 < unaff_x26)) {
		//       Hint_Prefetch(uVar6,0,0,1);
		//       if (*(ulong *)(in_x13 + (uVar6 >> 0xc & 7) * 0x10) == uVar6 >> 0xc) {
		//         uVar8 = *(ulong *)((long)(in_x13 + (uVar6 >> 0xc & 7) * 0x10) + 8);
		//       }
		//       else {
		//         uVar8 = FUN_00544e74(uVar6);
		//         in_x13 = &stack0x00000010;
		//         if (uVar8 == 0) goto code_r0x0054b6c4;
		//       }
		//       uVar4 = uVar6 >> 4 & 0xff;
		//       uVar7 = (ulong)*(ushort *)(*(long *)(uVar8 + 0x30) + uVar4 * 2);
		//       if ((uVar6 & 0xf) != 0 || uVar7 != 0) {
		//         if ((*(byte *)(uVar8 + 0x19) >> 5 & 1) == 0) {
		//           uVar10 = uVar6 & 0xf | uVar7 << 4;
		//           if (*(char *)(uVar10 + 0x150cd20) == '\0') {
		// code_r0x0054b66c:
		//             if (iRam0000000001462780 == 0) {
		//               FUN_00543ea0(uVar6);
		//             }
		//             else {
		//               FUN_00543f54(uVar6);
		//             }
		//             in_x13 = &stack0x00000010;
		//             goto code_r0x0054b6c4;
		//           }
		//           uVar4 = uVar4 - uVar7;
		//           uVar6 = uVar6 - uVar10;
		//         }
		//         else {
		//           if ((uVar6 - *(ulong *)(uVar8 + 0x10) == (uVar6 & 0xfff)) &&
		//              (*(char *)((uVar6 & 0xfff) + 0x150cd20) == '\0')) goto code_r0x0054b66c;
		//           uVar4 = 0;
		//           uVar6 = *(ulong *)(uVar8 + 0x10);
		//         }
		//       }
		//       puVar9 = (ulong *)(uVar8 + (uVar4 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//       uVar7 = *puVar9;
		//       uVar4 = unaff_x28 << (uVar4 & 0x3f);
		//       if ((uVar4 & uVar7) == 0) {
		//         *puVar9 = uVar4 | uVar7;
		//         uVar4 = *(ulong *)(uVar8 + 0x28);
		//         *(long *)(uVar8 + 0x38) = *(long *)(uVar8 + 0x38) + 1;
		//         if (uVar4 != 0) {
		//           puVar9 = puVar3 + 2;
		//           if (in_stack_00000008 <= puVar9) {
		//             uRam00000000014cb0d0 = 5;
		//             uRam00000000014cb0f0 = uVar11;
		//             if (iRam00000000014caa78 != 0) {
		//               FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0)
		//               ;
		//               in_x13 = &stack0x00000010;
		//             }
		//             puVar9 = puVar3 + -0x3fe;
		//           }
		//           *puVar9 = uVar6;
		//           puVar9[1] = uVar4;
		//           puVar3 = puVar9;
		//         }
		//       }
		//     }
		// code_r0x0054b6c4:
		//     uVar5 = uVar5 << 1;
		//     unaff_x23 = unaff_x23 + 1;
		//   } while (uVar5 != 0);
		//   goto code_r0x0054b9fc;
		//   while( true ) {
		//     unaff_x24 = unaff_x20[1];
		//     if ((unaff_x27 <= unaff_x24) && (unaff_x24 < unaff_x26)) {
		//       Hint_Prefetch(unaff_x24,0,0,1);
		//       goto code_r0x0054b934;
		//     }
		//     bVar1 = unaff_x20 < unaff_x23;
		//     unaff_x20 = unaff_x20 + -2;
		//     if (bVar1) break;
		// code_r0x0054b72c:
		//     Hint_Prefetch(unaff_x20 + -0xe,0,0,1);
		//     unaff_x24 = unaff_x20[2];
		//     if ((unaff_x27 <= unaff_x24) && (unaff_x24 < unaff_x26)) {
		//       unaff_x20 = unaff_x20 + 1;
		//       Hint_Prefetch(unaff_x24,0,0,1);
		//       goto code_r0x0054b934;
		//     }
		//     if (unaff_x20 + 1 < unaff_x23) break;
		//   }
		//   goto code_r0x0054b9fc;
		// code_r0x0054b860:
		//   param_2 = FUN_00544e74(unaff_x22);
		//   in_x13 = &stack0x00000010;
		//   if (param_2 == 0) goto code_r0x0054b858;
		// code_r0x0054b7c0:
		//   param_1 = unaff_x22 >> 4 & 0xff;
		//   uVar5 = (ulong)*(ushort *)(*(long *)(param_2 + 0x30) + param_1 * 2);
		//   if ((unaff_x22 & 0xf) == 0 && uVar5 == 0) goto code_r0x0054b7dc;
		//   if ((*(byte *)(param_2 + 0x19) >> 5 & 1) == 0) {
		//     uVar6 = unaff_x22 & 0xf | uVar5 << 4;
		//     if (*(char *)(uVar6 + 0x150cd20) != '\0') goto code_r0x0054b8a0;
		//   }
		//   else if ((unaff_x22 - *(ulong *)(param_2 + 0x10) != (unaff_x22 & 0xfff)) ||
		//           (*(char *)((unaff_x22 & 0xfff) + 0x150cd20) != '\0')) {
		//     param_1 = 0;
		//     unaff_x22 = *(ulong *)(param_2 + 0x10);
		//     goto code_r0x0054b7dc;
		//   }
		//   if (iRam0000000001462780 == 0) {
		//     FUN_00543ea0(unaff_x22);
		//   }
		//   else {
		//     FUN_00543f54(unaff_x22);
		//   }
		//   in_x13 = &stack0x00000010;
		//   goto code_r0x0054b858;
		// code_r0x0054b8a0:
		//   param_1 = param_1 - uVar5;
		//   unaff_x22 = unaff_x22 - uVar6;
		// code_r0x0054b7dc:
		//   in_x9 = (ulong *)(param_2 + (param_1 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//   in_x10 = *in_x9;
		//   unaff_x21 = puVar3;
		//   goto code_r0x0054b7ec;
		// }
	}

	// RVA: 0x54BCDC
	private void BackWeek_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$BackWeek_Click @ 0x54BCDC
		// // void Menu_PuanDurumu__BackWeek_Click (Menu_PuanDurumu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// undefined4 FUN_0054bcdc(long param_1)
		//
		// {
		//   long in_x9;
		//   undefined4 unaff_w19;
		//   long unaff_x21;
		//
		//   *(long *)(unaff_x21 + 0x60) = param_1 + in_x9;
		//   return unaff_w19;
		// }
	}

	// RVA: 0x54BDB8
	private void NextWeek_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$NextWeek_Click @ 0x54BDB8
		// // void Menu_PuanDurumu__NextWeek_Click (Menu_PuanDurumu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// long FUN_0054bdb8(ulong param_1,undefined8 param_2,undefined8 param_3,int param_4)
		//
		// {
		//   char cVar1;
		//   bool bVar2;
		//   char cVar3;
		//   int iVar4;
		//   long lVar5;
		//   int in_w10;
		//   ulong unaff_x22;
		//   undefined4 uVar6;
		//
		//   param_1 = param_1 >> 0xc;
		//   if (0xffffffffffffefff < unaff_x22) {
		//     param_1 = 0xfffffffffffff;
		//   }
		//   if (in_w10 == 0) {
		//     if (iRam00000000014caa90 != 0) {
		//       uRam00000000014caa98 = 0;
		//     }
		//     FUN_00544278();
		//     if (iRam00000000014caa90 != 0) {
		//       do {
		//         cVar3 = (char)uRam00000000014caa98;
		//         cVar1 = '\x01';
		//         bVar2 = (bool)ExclusiveMonitorPass(0x14caa98,0x10);
		//         if (bVar2) {
		//           uRam00000000014caa98 = CONCAT71(uRam00000000014caa98._1_7_,1);
		//           cVar1 = ExclusiveMonitorsStatus();
		//         }
		//       } while (cVar1 != '\0');
		//       if (cVar3 != '\0') {
		//         FUN_00544820();
		//       }
		//     }
		//   }
		//   if ((iRam00000000014caaa0 != 0) && (iRam00000000014caeb0 == 0)) {
		//     FUN_00547e5c(param_1 & 0xffffffff);
		//   }
		//   lVar5 = FUN_00545848();
		//   if (lVar5 == 0) {
		//     FUN_00546278();
		//     uVar6 = 0;
		//     do {
		//       lVar5 = FUN_00545848();
		//       if (lVar5 != 0) goto code_r0x0054be4c;
		//       iVar4 = FUN_00549718(param_1,param_4 != 0,uVar6);
		//       uVar6 = 1;
		//     } while (iVar4 != 0);
		//     lVar5 = 0;
		//   }
		//   else {
		// code_r0x0054be4c:
		//     if ((1 < param_1) &&
		//        (uRam0000000001507868 = uRam0000000001507868 + param_1 * 0x1000,
		//        uRam0000000001507870 < uRam0000000001507868)) {
		//       uRam0000000001507870 = uRam0000000001507868;
		//     }
		//   }
		//   return lVar5;
		// }
	}

	// RVA: 0x5494D0
	private void Btn_AllFixtureClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$Btn_AllFixtureClick @ 0x5494D0
		// // void Menu_PuanDurumu__Btn_AllFixtureClick (Menu_PuanDurumu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_005494d0(void)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   ulong unaff_x19;
		//   long unaff_x20;
		//   ulong uVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long unaff_x26;
		//   long unaff_x27;
		//   uint unaff_w28;
		//
		//   do {
		//     lVar2 = unaff_x19 * 0x10 + 0x1507840;
		//     uVar3 = *(ulong *)(lVar2 + unaff_x27);
		//     uVar6 = *(ulong *)(lVar2 + (ulong)(unaff_w28 & 0xffff | 0x80000));
		//     uVar1 = uVar3 + uVar6;
		//     if (uVar3 < uVar1) {
		//       iVar4 = 0;
		//       uVar5 = uVar3;
		//       do {
		//         lVar2 = FUN_00543ff8(uVar5,0x1000);
		//         uVar5 = uVar5 + 0x1000;
		//         if (lVar2 != 0) {
		//           iVar4 = iVar4 + 1;
		//         }
		//       } while (uVar5 < uVar1);
		//     }
		//     else {
		//       iVar4 = 0;
		//     }
		//     FUN_00545c8c(unaff_x20 + 0x116,unaff_x19 & 0xffffffff,uVar3,uVar1,iVar4,uVar6 >> 0xc);
		//     unaff_x19 = (ulong)((int)unaff_x19 + 1);
		//   } while (unaff_x19 < *(ulong *)(unaff_x26 + 0xea8));
		//   return;
		// }
	}

	// RVA: 0x54BF48
	private void Btn_TeamFixtureClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$Btn_TeamFixtureClick @ 0x54BF48
		// // void Menu_PuanDurumu__Btn_TeamFixtureClick (Menu_PuanDurumu_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0054bf48(long param_1,ulong param_2)
		//
		// {
		//   long lVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//
		//   if (param_2 < -param_1 - 0x10U) {
		//     uVar4 = param_2 + param_1 + 0xf >> 4;
		//   }
		//   else {
		//     uVar4 = 0xfffffffffffffff;
		//   }
		//   uVar2 = uVar4 * 0xe;
		//   if (*(long *)(uVar4 * 0x70 + 0x1508910) == 0) {
		//     lVar1 = uVar4 * 0xc + 0x21a;
		//     do {
		//       lVar3 = lVar1;
		//       lVar1 = lVar3 + 1;
		//     } while (*(long *)(lVar3 * 8 + 0x1507840) != 0);
		//     uVar2 = lVar3 - 0x21a;
		//   }
		//   else {
		//     do {
		//       lVar1 = uVar2 * 8;
		//       uVar2 = uVar2 + 1;
		//     } while (*(long *)(lVar1 + 0x1508918) != 0);
		//     if (uVar2 < -param_1 - 0x10U) {
		//       uVar5 = param_1 + uVar2 + 0xf >> 4;
		//     }
		//     else {
		//       uVar5 = 0xfffffffffffffff;
		//     }
		//     uVar5 = uVar5 + (uVar5 >> 3);
		//     if (uVar4 <= uVar5) {
		//       uVar4 = uVar5;
		//     }
		//   }
		//   uVar4 = uVar4 + 1 & 0xfffffffffffffffe;
		//   if (0x7f < uVar4) {
		//     uVar4 = 0x80;
		//   }
		//   uVar5 = 0;
		//   if (uVar4 != 0) {
		//     uVar5 = 0x100 / uVar4;
		//   }
		//   uVar4 = 0;
		//   if (uVar5 != 0) {
		//     uVar4 = 0x100 / uVar5;
		//   }
		//   for (; uVar2 <= (uVar4 & 0x1fe) * 0x10 - param_1; uVar2 = uVar2 + 1) {
		//     *(ulong *)(uVar2 * 8 + 0x1508910) = uVar4 & 0x1fe;
		//   }
		//   return;
		// }
	}

	// RVA: 0x54C08C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_PuanDurumu$$.ctor @ 0x54C08C
		// // void Menu_PuanDurumu___ctor (Menu_PuanDurumu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054c08c(void)
		//
		// {
		//   return;
		// }
	}
}
