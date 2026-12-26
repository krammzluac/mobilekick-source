// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3947 | Namespace: (global) | Type: Menu_Raundlar
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Raundlar : BaseGUIMenu
{
	// Fields
	public static Menu_Raundlar current; // 0x0
	public BitControl panelButtons; // 0x50
	public BitControl panelOrg; // 0x58
	public BitControl[] buttons; // 0x60
	public BitControl finalMatch; // 0x68
	public GridController matches1; // 0x70
	public GridController matches2; // 0x78
	private BitControl _lastBtn; // 0x80

	// Methods

	// RVA: 0x54C0A0
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$OnAwake @ 0x54C0A0
		// // void Menu_Raundlar__OnAwake (Menu_Raundlar_o* __this, const MethodInfo* method);
		//
		// undefined8 * FUN_0054c0a0(ulong param_1,uint param_2)
		//
		// {
		//   char cVar1;
		//   bool bVar2;
		//   char cVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 auStack_3fe0 [1830];
		//   undefined1 auStack_6b0 [1704];
		//   undefined8 *puStack_8;
		//
		//   if ((param_1 < 0x800) || (param_1 <= 0x800U - (long)iRam0000000001462780)) {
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
		//     lVar5 = *(long *)(param_1 * 8 + 0x1508910);
		//     lVar6 = *(long *)((-(ulong)(param_2 >> 0x1f) & 0xffffffe000000000 | (ulong)param_2 << 5) +
		//                      0x14627a0);
		//     puVar4 = *(undefined8 **)(lVar6 + lVar5 * 8);
		//     if (puVar4 != (undefined8 *)0x0) {
		//       *(undefined8 *)(lVar6 + lVar5 * 8) = *puVar4;
		//       if (param_2 != 0) {
		//         *puVar4 = 0;
		//       }
		//       lRam0000000001507880 = lRam0000000001507880 + lVar5 * 0x10;
		//       if (iRam00000000014caa90 != 0) {
		//         uRam00000000014caa98 = 0;
		//       }
		//       return puVar4;
		//     }
		//     if (iRam00000000014caa90 != 0) {
		//       uRam00000000014caa98 = 0;
		//     }
		//   }
		//   puVar4 = (undefined8 *)FUN_00549c84(param_1,(ulong)param_2);
		//   uRam00000000014cbbc0 = uRam00000000014cbbc0 + 1;
		//   if (uRam00000000014cbbc0 % 0xd == 0) {
		//     memset(auStack_6b0,0,0x6a8);
		//     if (auStack_3fe0 < &stack0x00000020) {
		//       puStack_8 = &stack0x00000020;
		//       FUN_0054ed6c(puVar4,auStack_3fe0);
		//     }
		//     puRam00000000015077f0 = auStack_6b0;
		//     return puVar4;
		//   }
		//   return puVar4;
		// }
	}

	// RVA: 0x54C0FC
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$OnStart @ 0x54C0FC
		// // void Menu_Raundlar__OnStart (Menu_Raundlar_o* __this, const MethodInfo* method);
		//
		// undefined8 * FUN_0054c0fc(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 *puVar2;
		//   long in_x9;
		//   long in_x10;
		//   int unaff_w19;
		//   long unaff_x21;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   undefined8 auStack_3fe0 [1830];
		//   undefined1 auStack_6b0 [1704];
		//   undefined8 *puStack_8;
		//
		//   puVar2 = *(undefined8 **)(in_x10 + in_x9 * 8);
		//   if (puVar2 != (undefined8 *)0x0) {
		//     *(undefined8 *)(in_x10 + in_x9 * 8) = *puVar2;
		//     if (unaff_w19 != 0) {
		//       *puVar2 = 0;
		//     }
		//     iVar1 = *(int *)(unaff_x21 + 0xa90);
		//     *(long *)(param_1 + 0x40) = *(long *)(param_1 + 0x40) + in_x9 * 0x10;
		//     if (iVar1 != 0) {
		//       uRam00000000014caa98 = 0;
		//     }
		//     return puVar2;
		//   }
		//   if (*(int *)(unaff_x21 + 0xa90) != 0) {
		//     uRam00000000014caa98 = 0;
		//   }
		//   puVar2 = (undefined8 *)FUN_00549c84();
		//   uRam00000000014cbbc0 = uRam00000000014cbbc0 + 1;
		//   if (uRam00000000014cbbc0 % 0xd != 0) {
		//     return puVar2;
		//   }
		//   memset(auStack_6b0,0,0x6a8);
		//   if (auStack_3fe0 < &stack0x00000020) {
		//     puStack_8 = &stack0x00000020;
		//     FUN_0054ed6c(puVar2,auStack_3fe0);
		//   }
		//   puRam00000000015077f0 = auStack_6b0;
		//   return puVar2;
		// }
	}

	// RVA: 0x54C538
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$OnShow @ 0x54C538
		// // void Menu_Raundlar__OnShow (Menu_Raundlar_o* __this, const MethodInfo* method);
		//
		// ulong * FUN_0054c538(ulong *param_1,undefined8 param_2,long param_3,undefined8 param_4,
		//                     undefined8 param_5,long *param_6)
		//
		// {
		//   bool bVar1;
		//   ulong *puVar2;
		//   long in_x9;
		//   ulong uVar3;
		//   ulong *in_x10;
		//   ulong uVar4;
		//   ulong in_x11;
		//   ulong uVar5;
		//   long in_x12;
		//   ulong uVar6;
		//   long in_x13;
		//   long unaff_x19;
		//
		//   puVar2 = param_1;
		//   while( true ) {
		//     param_1 = (ulong *)((long)param_1 + param_3);
		//     in_x11 = in_x11 + in_x12;
		//     if (in_x10 < param_1) break;
		//     if ((in_x13 << (in_x11 & 0x3f) &
		//         *(ulong *)(unaff_x19 + (in_x11 >> 3 & 0x1ffffffffffffff8) + 0x40)) == 0) {
		//       in_x9 = in_x9 + param_3;
		//       *param_1 = (ulong)puVar2;
		//       puVar2 = param_1;
		//     }
		//   }
		//   *param_6 = *param_6 + in_x9;
		//   if (*(char *)(unaff_x19 + 0x18) == '\x02') {
		//     uVar3 = *(ulong *)(unaff_x19 + 0x20);
		//     if (uVar3 < 0x801) {
		//       uVar4 = 0;
		//       if (uVar3 != 0) {
		//         uVar4 = 0x1000 / uVar3;
		//       }
		//       uVar4 = (uVar4 * uVar3 >> 4 & 0xffffffff) + 0x40 >> 6;
		//     }
		//     else {
		//       uVar4 = 5;
		//     }
		//     uVar5 = 0;
		//     uVar6 = 1;
		//     do {
		//       *(undefined8 *)(unaff_x19 + uVar5 * 8 + 0x40) = 0xffffffffffffffff;
		//       bVar1 = uVar6 < uVar4;
		//       uVar5 = uVar6;
		//       uVar6 = (ulong)((int)uVar6 + 1);
		//     } while (bVar1);
		//     uVar4 = 0;
		//     if (uVar3 != 0) {
		//       uVar4 = 0x1000 / uVar3;
		//     }
		//     *(ulong *)(unaff_x19 + 0x38) = uVar4;
		//   }
		//   return puVar2;
		// }
	}

	// RVA: 0x54CDC4
	private void Org_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$Org_Click @ 0x54CDC4
		// // void Menu_Raundlar__Org_Click (Menu_Raundlar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0054cdc4(ulong param_1)
		//
		// {
		//   ulong uVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   ulong unaff_x19;
		//   ulong unaff_x20;
		//   code *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//
		//   while (uVar1 = unaff_x20 + 0x1000, param_1 <= unaff_x19) {
		//     iVar2 = (*unaff_x21)(uVar1);
		//     if (iVar2 != 0) {
		//       if ((ulong)(*(long *)(unaff_x23 + 0xb0) * 3) >> 2 <
		//           (ulong)(*(long *)(unaff_x22 + 0x88) - *(long *)(unaff_x22 + 0x78) >> 4)) {
		//         uVar3 = unaff_x20 + 0x1007 & 0xfffffffffffffff8;
		//         uVar1 = (unaff_x19 & 0xfffffffffffffff8) - uVar3;
		//         if (uVar3 <= (unaff_x19 & 0xfffffffffffffff8) && uVar1 != 0) {
		//           puRam00000000015078c8 = puRam00000000015078c8 + 2;
		//           if (puRam00000000015078c0 <= puRam00000000015078c8) {
		//             (*pcRam0000000001462778)("Unexpected mark stack overflow");
		//                     /* WARNING: Subroutine does not return */
		//             abort();
		//           }
		//           *puRam00000000015078c8 = uVar3;
		//           puRam00000000015078c8[1] = uVar1;
		//         }
		//         return;
		//       }
		//       FUN_0054a210(uVar1,unaff_x20 + 0x2000);
		//     }
		//     param_1 = unaff_x20 + 0x3000;
		//     unaff_x20 = uVar1;
		//   }
		//   if ((uVar1 != unaff_x19) && (iVar2 = (*unaff_x21)(uVar1), iVar2 != 0)) {
		//     FUN_0054a210(uVar1);
		//   }
		//   if (puRam00000000015078c0 <= puRam00000000015078c8) {
		//     (*pcRam0000000001462778)("Unexpected mark stack overflow");
		//                     /* WARNING: Subroutine does not return */
		//     abort();
		//   }
		//   return;
		// }
	}

	// RVA: 0x54D0C0
	public void ShowOrgPanel() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$ShowOrgPanel @ 0x54D0C0
		// // void Menu_Raundlar__ShowOrgPanel (Menu_Raundlar_o* __this, const MethodInfo* method);
		//
		// void FUN_0054d0c0(ulong param_1)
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
		//     if (lVar3 == lRam00000000015078e8) break;
		//     plVar4 = (long *)(lVar3 + 0x2018);
		//   } while (*(ulong *)(lVar3 + 0x2010) != param_1 >> 0x16);
		//   uVar1 = param_1 >> 0xc & 0x1fffff;
		//   if (*(long *)(lVar3 + (param_1 >> 0xc & 0x3ff) * 8) == 0) {
		//     uVar2 = 1L << (param_1 >> 0xc & 0x3f);
		//   }
		//   else {
		//     uVar2 = 1L << (param_1 >> 0xc & 0x3f);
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

	// RVA: 0x54CAC4
	private void Btn_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$Btn_Click @ 0x54CAC4
		// // void Menu_Raundlar__Btn_Click (Menu_Raundlar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_0054cac4(void)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//
		//   lVar1 = FUN_00543a0c();
		//   uRam00000000014cb0f0 = 0;
		//   if (lRam00000000015078b8 == 0) {
		//     if (lVar1 == 0) {
		//       FUN_005438a4("No space for mark stack\n");
		//       (*pcRam0000000001462778)(0);
		//                     /* WARNING: Subroutine does not return */
		//       exit(1);
		//     }
		//     lRam00000000015078c0 = lVar1 + unaff_x19 * 0x10;
		//     lRam00000000014cb0b0 = unaff_x19;
		//     lRam00000000015078b8 = lVar1;
		//   }
		//   else if (lVar1 == 0) {
		//     (*pcRam0000000001462788)("GC Warning: Failed to grow mark stack to %ld frames\n");
		//   }
		//   else {
		//     FUN_0054cc84(lRam00000000015078b8,lRam00000000014cb0b0 << 4);
		//     lRam00000000015078c0 = lVar1 + unaff_x19 * 0x10;
		//     lRam00000000014cb0b0 = unaff_x19;
		//     lRam00000000015078b8 = lVar1;
		//     if (iRam00000000014caa78 != 0) {
		//       FUN_00543d70("Grew mark stack to %lu frames\n");
		//     }
		//   }
		//   lRam00000000015078c8 = lRam00000000015078b8 + -0x10;
		//   return;
		// }
	}

	// RVA: 0x54D298
	private void LoadMatches(Phase phase) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$LoadMatches @ 0x54D298
		// // void Menu_Raundlar__LoadMatches (Menu_Raundlar_o* __this, int32_t phase, const MethodInfo* method);
		//
		// void FUN_0054d298(ulong param_1,long param_2)
		//
		// {
		//   ulong *puVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   ulong *puVar8;
		//   ulong *puVar9;
		//   ulong uVar10;
		//
		//   uVar5 = uRam00000000015078c0;
		//   uVar4 = uRam00000000014cafa0;
		//   uVar3 = uRam00000000014629f0;
		//   uVar7 = uRam00000000015078c8;
		//   if (param_1 < 0xfffffffffffff000) {
		//     uVar2 = param_1 + 0x1000;
		//     puVar9 = (ulong *)(param_1 + 0x10);
		//     puVar8 = (ulong *)(param_2 + 0x40);
		//     do {
		//       puVar1 = puVar9;
		//       for (uVar10 = *puVar8; uVar10 != 0; uVar10 = uVar10 >> 2) {
		//         if ((uVar10 & 1) != 0) {
		//           uVar6 = puVar1[-2];
		//           if ((uVar3 <= uVar6) && (uVar6 < uVar4)) {
		//             uVar7 = FUN_0054aad0(uVar6,uVar7,uVar5);
		//           }
		//           uVar6 = puVar1[-1];
		//           if ((uVar3 <= uVar6) && (uVar6 < uVar4)) {
		//             uVar7 = FUN_0054aad0(uVar6,uVar7,uVar5);
		//           }
		//           uVar6 = *puVar1;
		//           if ((uVar3 <= uVar6) && (uVar6 < uVar4)) {
		//             uVar7 = FUN_0054aad0(uVar6,uVar7,uVar5);
		//           }
		//           uVar6 = puVar1[1];
		//           if ((uVar3 <= uVar6) && (uVar6 < uVar4)) {
		//             uVar7 = FUN_0054aad0(uVar6,uVar7,uVar5);
		//           }
		//         }
		//         puVar1 = puVar1 + 4;
		//       }
		//       param_1 = param_1 + 0x400;
		//       puVar9 = puVar9 + 0x80;
		//       puVar8 = puVar8 + 1;
		//     } while (param_1 < uVar2);
		//   }
		//   uRam00000000015078c8 = uVar7;
		//   return;
		// }
	}

	// RVA: 0x54E130
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$NewRowAdded @ 0x54E130
		// // void Menu_Raundlar__NewRowAdded (Menu_Raundlar_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_0054e130(long param_1,ulong param_2)
		//
		// {
		//   int iVar1;
		//   undefined1 in_ZR;
		//   ulong uVar2;
		//   long in_x9;
		//   long in_x10;
		//   long in_x11;
		//   long *in_x12;
		//   long *unaff_x19;
		//   ulong uVar3;
		//   long lVar4;
		//
		//   while ((!(bool)in_ZR && (in_x11 = *in_x12, in_x11 != in_x9))) {
		//     in_ZR = *(long *)(in_x11 + 0x2010) == param_1;
		//     in_x12 = (long *)(in_x11 + in_x10);
		//   }
		//   lVar4 = *(long *)(in_x11 + (param_2 >> 0xc & 0x3ff) * 8);
		//   uVar3 = *(ulong *)(lVar4 + 0x20);
		//   uVar2 = FUN_0054e06c(lVar4);
		//   iVar1 = 0;
		//   if (uVar3 != 0) {
		//     iVar1 = (int)(0x1000 / uVar3);
		//   }
		//   uVar2 = uVar2 & 0xffffffff;
		//   if (iVar1 == 0) {
		//     iVar1 = 1;
		//   }
		//   if (*(ulong *)(lVar4 + 0x38) == uVar2) {
		//     FUN_00545c8c(&UNK_00f7cb7e,*(undefined1 *)(lVar4 + 0x18),uVar3 & 0xffffffff,uVar2,iVar1);
		//   }
		//   else {
		//     FUN_00545c8c(&UNK_00f7cb6d,*(undefined1 *)(lVar4 + 0x18),uVar3 & 0xffffffff,
		//                  *(ulong *)(lVar4 + 0x38),uVar2,iVar1);
		//   }
		//   *unaff_x19 = *unaff_x19 + 1;
		//   unaff_x19[1] = unaff_x19[1] + (uVar3 + 0xfff & 0xfffffffffffff000);
		//   return;
		// }
	}

	// RVA: 0x54E4D8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Raundlar$$.ctor @ 0x54E4D8
		// // void Menu_Raundlar___ctor (Menu_Raundlar_o* __this, const MethodInfo* method);
		//
		// void FUN_0054e4d8(undefined8 *param_1,undefined4 param_2)
		//
		// {
		//   ulong uVar1;
		//   ulong *puVar2;
		//   ulong uVar3;
		//   long in_x10;
		//   undefined8 unaff_x19;
		//
		//   uVar3 = 0x3f;
		//   *(undefined4 *)(in_x10 + 0x274) = param_2;
		//   *param_1 = unaff_x19;
		//   puVar2 = param_1 + 1;
		//   do {
		//     uVar1 = uVar3 & 0x3f;
		//     uVar3 = uVar3 - 1;
		//     *puVar2 = -1L << uVar1 | 1;
		//     puVar2 = puVar2 + 1;
		//   } while (uVar3 != 0x20);
		//   return;
		// }
	}
}
