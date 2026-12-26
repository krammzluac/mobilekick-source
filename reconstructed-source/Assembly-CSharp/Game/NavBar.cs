// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3965 | Namespace: (global) | Type: NavBar
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class NavBar : BaseGUIMenu
{
	// Fields
	public static NavBar current; // 0x0
	public BitControl title_icon; // 0x50
	public BitControl title_text; // 0x58
	public BitControl btn_back; // 0x60
	public BitControl btn_next; // 0x68
	private NotifyEvent _backCallBack; // 0x70
	private NotifyEvent _nextCallBack; // 0x78

	// Methods

	// RVA: 0x9F5574
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$OnAwake @ 0x9F5574
		// // void NavBar__OnAwake (NavBar_o* __this, const MethodInfo* method);
		//
		// void FUN_009f5574(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x009f557c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F5658
	private void Btn_back_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$Btn_back_Click @ 0x9F5658
		// // void NavBar__Btn_back_Click (NavBar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_009f5658(undefined8 *param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x009f55b4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*param_1)();
		//   return;
		// }
	}

	// RVA: 0x9F5A68
	private void Btn_next_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$Btn_next_Click @ 0x9F5A68
		// // void NavBar__Btn_next_Click (NavBar_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_009f5a68(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//   int *piVar8;
		//   long in_x12;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   code *pcVar9;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x009f5a68:
		//   if (in_x12 == param_3) {
		//     lVar6 = param_1 + (ulong)(*in_x11 + param_4) * 0x10 + 0x128;
		//     goto code_r0x009f5958;
		//   }
		//   in_x10 = in_x10 + 1;
		//   in_x11 = in_x11 + 4;
		//   if (in_x9 <= in_x10) {
		// code_r0x009f5a80:
		//     lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x009f5958:
		//     uVar2 = *(undefined8 *)(lVar6 + 8);
		//     do {
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x25);
		//       (*(code *)*puVar3)(unaff_x24);
		// code_r0x009f5ad0:
		//       while( true ) {
		//         unaff_x23 = unaff_x23 + 1;
		//         if (unaff_x23 == unaff_x28) {
		//           return;
		//         }
		//         lVar6 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//         unaff_x24 = *(long **)(lVar6 + 0x20);
		//         unaff_x25 = *(long *)(lVar6 + 0x28);
		//         pcVar9 = *(code **)(lVar6 + 0x10);
		//         if (*(short *)(unaff_x25 + 0x48) == -1) {
		//           FUN_005011d8(unaff_x25);
		//         }
		//         uVar4 = FUN_00536414(unaff_x25);
		//         if ((uVar4 & 1) != 0) break;
		//         if (*(char *)(unaff_x25 + 0x4a) != '\x04') goto code_r0x009f5ab4;
		// code_r0x009f5a98:
		//         (*pcVar9)();
		//       }
		//       if ((*(short *)(unaff_x25 + 0x48) == -1) ||
		//          (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//           (*(long *)(in_stack_00000008 + 0x18) == 0)))) {
		// code_r0x009f5ab4:
		//         (*pcVar9)(unaff_x24);
		//         goto code_r0x009f5ad0;
		//       }
		//       if (unaff_x24 == (long *)0x0) goto code_r0x009f5a98;
		//       if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto code_r0x009f5ad0;
		//       uVar4 = FUN_00536400(unaff_x25);
		//       FUN_0053647c(unaff_x25);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//         if ((uVar5 & 1) == 0) {
		//           (**(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x24);
		//         }
		//         else {
		//           lVar6 = FUN_0053647c(unaff_x25);
		//           lVar7 = *unaff_x24;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == lVar6) {
		//                 puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//                 goto code_r0x009f599c;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x009f599c:
		//           (*(code *)*puVar3)(unaff_x24);
		//         }
		//         goto code_r0x009f5ad0;
		//       }
		//       if ((uVar5 & 1) != 0) goto code_r0x009f5a44;
		//       uVar2 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//     } while( true );
		//   }
		//   goto code_r0x009f5a64;
		// code_r0x009f5a44:
		//   param_1 = *unaff_x24;
		//   param_3 = *(long *)(unaff_x25 + 0x18);
		//   param_4 = (uint)*(ushort *)(unaff_x25 + 0x48);
		//   in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//   if (in_x9 != 0) goto code_r0x009f5a58;
		//   goto code_r0x009f5a80;
		// code_r0x009f5a58:
		//   in_x10 = 0;
		//   in_x11 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		// code_r0x009f5a64:
		//   in_x12 = *(long *)(in_x11 + -2);
		//   goto code_r0x009f5a68;
		// }
	}

	// RVA: 0x9F5A78
	public static void Hide() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$Hide @ 0x9F5A78
		// // void NavBar__Hide (const MethodInfo* method);
		//
		// void FUN_009f5a78(long param_1,undefined8 param_2,long param_3,uint param_4)
		//
		// {
		//   ushort uVar1;
		//   undefined1 in_CY;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   ulong in_x9;
		//   ulong in_x10;
		//   int *in_x11;
		//   int *piVar8;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   code *pcVar9;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x009f5a78:
		//   in_x11 = in_x11 + 4;
		//   if (!(bool)in_CY) goto code_r0x009f5a64;
		// code_r0x009f5a80:
		//   lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x009f5958:
		//   uVar2 = *(undefined8 *)(lVar6 + 8);
		//   do {
		//     puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x25);
		//     (*(code *)*puVar3)(unaff_x24);
		// code_r0x009f5ad0:
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x28) {
		//         return;
		//       }
		//       lVar6 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar6 + 0x20);
		//       unaff_x25 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x25 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x25);
		//       }
		//       uVar4 = FUN_00536414(unaff_x25);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x25 + 0x4a) != '\x04') goto code_r0x009f5ab4;
		// code_r0x009f5a98:
		//       (*pcVar9)();
		//     }
		//     if ((*(short *)(unaff_x25 + 0x48) == -1) ||
		//        (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000008 + 0x18) == 0)))) {
		// code_r0x009f5ab4:
		//       (*pcVar9)(unaff_x24);
		//       goto code_r0x009f5ad0;
		//     }
		//     if (unaff_x24 == (long *)0x0) goto code_r0x009f5a98;
		//     if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto code_r0x009f5ad0;
		//     uVar4 = FUN_00536400(unaff_x25);
		//     FUN_0053647c(unaff_x25);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//       if ((uVar5 & 1) == 0) {
		//         (**(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128))(unaff_x24);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c(unaff_x25);
		//         lVar7 = *unaff_x24;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto code_r0x009f599c;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x009f599c:
		//         (*(code *)*puVar3)(unaff_x24);
		//       }
		//       goto code_r0x009f5ad0;
		//     }
		//     if ((uVar5 & 1) != 0) break;
		//     uVar2 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//   } while( true );
		//   param_1 = *unaff_x24;
		//   param_3 = *(long *)(unaff_x25 + 0x18);
		//   param_4 = (uint)*(ushort *)(unaff_x25 + 0x48);
		//   in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//   if (in_x9 == 0) goto code_r0x009f5a80;
		//   in_x10 = 0;
		//   in_x11 = (int *)(*(long *)(param_1 + 0xb0) + 8);
		// code_r0x009f5a64:
		//   if (*(long *)(in_x11 + -2) != param_3) {
		//     in_x10 = in_x10 + 1;
		//     in_CY = in_x9 <= in_x10;
		//     goto code_r0x009f5a78;
		//   }
		//   lVar6 = param_1 + (ulong)(*in_x11 + param_4) * 0x10 + 0x128;
		//   goto code_r0x009f5958;
		// }
	}

	// RVA: 0x9F45D8
	public static void Show(BaseGUIMenu menu, NavButton btn, string backBtnName = "back", string nextBtnName = "next") {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$Show @ 0x9F45D8
		// // void NavBar__Show (BaseGUIMenu_o* menu, int32_t btn, System_String_o* backBtnName, System_String_o* nextBtnName, const MethodInfo* method);
		//
		// void FUN_009f45d8(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x9f45d8);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x9F5AEC
	public static void SetButtons(NavButton btn, string backBtnName, string nextBtnName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$SetButtons @ 0x9F5AEC
		// // void NavBar__SetButtons (int32_t btn, System_String_o* backBtnName, System_String_o* nextBtnName, const MethodInfo* method);
		//
		// void FUN_009f5aec(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9F5CC0
	public static void SetTitle(string text, Texture icon) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$SetTitle @ 0x9F5CC0
		// // void NavBar__SetTitle (System_String_o* text, UnityEngine_Texture_o* icon, const MethodInfo* method);
		//
		// void FUN_009f5cc0(void)
		//
		// {
		//   undefined8 uStack0000000000000028;
		//
		//   uStack0000000000000028 = 0;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_0145c8a0,&stack0x00000038);
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0x9F5EFC
	public static void BilinkTitle() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$BilinkTitle @ 0x9F5EFC
		// // void NavBar__BilinkTitle (const MethodInfo* method);
		//
		// undefined8 FUN_009f5efc(undefined8 *param_1)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000000;
		//
		// code_r0x009f5efc:
		//   pcVar8 = (code *)*param_1;
		//   do {
		//     uVar4 = (*pcVar8)(unaff_x24);
		// code_r0x009f606c:
		//     while( true ) {
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x28) {
		//         return uVar4;
		//       }
		//       lVar7 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar7 + 0x20);
		//       lVar2 = *(long *)(lVar7 + 0x28);
		//       pcVar8 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(lVar2 + 0x48) == -1) {
		//         FUN_005011d8(lVar2);
		//       }
		//       uVar5 = FUN_00536414(lVar2);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(lVar2 + 0x4a) != '\x04') goto code_r0x009f604c;
		// code_r0x009f6030:
		//       uVar4 = (*pcVar8)();
		//     }
		//     if ((*(short *)(lVar2 + 0x48) == -1) ||
		//        (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000000 + 0x18) == 0)))) {
		// code_r0x009f604c:
		//       uVar4 = (*pcVar8)(unaff_x24);
		//       goto code_r0x009f606c;
		//     }
		//     if (unaff_x24 == (long *)0x0) goto code_r0x009f6030;
		//     if ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0) goto code_r0x009f606c;
		//     uVar5 = FUN_00536400(lVar2);
		//     FUN_0053647c(lVar2);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x24 + (ulong)*(ushort *)(lVar2 + 0x48) * 0x10 + 0x130);
		//         goto code_r0x009f5ef4;
		//       }
		//       lVar7 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto code_r0x009f6018;
		//       uVar5 = 0;
		//       piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(lVar2 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar2 = FUN_0053647c(lVar2);
		//       lVar7 = *unaff_x24;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar9 + -2) == lVar2) {
		//             puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x009f5f34;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar9 = piVar9 + 4;
		//         } while (uVar5 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar2,(ulong)uVar1);
		// code_r0x009f5f34:
		//       uVar4 = (*(code *)*puVar3)(unaff_x24);
		//       goto code_r0x009f606c;
		//     }
		//     pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		//   while( true ) {
		//     uVar5 = uVar5 + 1;
		//     piVar9 = piVar9 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar5) break;
		//     if (*(long *)(piVar9 + -2) == *(long *)(lVar2 + 0x18)) {
		//       lVar7 = lVar7 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar2 + 0x48)) * 0x10 + 0x128;
		//       goto code_r0x009f5ef0;
		//     }
		//   }
		// code_r0x009f6018:
		//   lVar7 = FUN_004ebb78(unaff_x24);
		// code_r0x009f5ef0:
		//   uVar4 = *(undefined8 *)(lVar7 + 8);
		// code_r0x009f5ef4:
		//   param_1 = (undefined8 *)FUN_00501104(uVar4,lVar2);
		//   goto code_r0x009f5efc;
		// }
	}

	// RVA: 0x9F5F70
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] NavBar$$.ctor @ 0x9F5F70
		// // void NavBar___ctor (NavBar_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009f5f70(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   code *unaff_x19;
		//   long unaff_x23;
		//   long *unaff_x24;
		//   long unaff_x25;
		//   undefined8 unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000000;
		//
		//   do {
		//     FUN_005011d8(unaff_x25);
		//     do {
		//       uVar4 = FUN_00536414(unaff_x25);
		//       if ((uVar4 & 1) == 0) {
		//         if (*(char *)(unaff_x25 + 0x4a) == '\x04') {
		// code_r0x009f6030:
		//           unaff_x26 = (*unaff_x19)();
		//           goto code_r0x009f606c;
		//         }
		// code_r0x009f604c:
		//         unaff_x26 = (*unaff_x19)(unaff_x24);
		//       }
		//       else {
		//         if ((*(short *)(unaff_x25 + 0x48) == -1) ||
		//            (((unaff_x24 != (long *)0x0 && ((*(byte *)(*unaff_x24 + 0x109) & 1) != 0)) ||
		//             (*(long *)(in_stack_00000000 + 0x18) == 0)))) goto code_r0x009f604c;
		//         if (unaff_x24 == (long *)0x0) goto code_r0x009f6030;
		//         if ((*(byte *)(*unaff_x24 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(unaff_x25);
		//           FUN_0053647c(unaff_x25);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x25 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(unaff_x25);
		//               lVar7 = *unaff_x24;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x009f5f34;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78(unaff_x24,lVar6,(ulong)uVar1);
		// code_r0x009f5f34:
		//               unaff_x26 = (*(code *)*puVar3)(unaff_x24);
		//               goto code_r0x009f606c;
		//             }
		//             pcVar8 = *(code **)(*unaff_x24 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x24 + (ulong)*(ushort *)(unaff_x25 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x24;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(unaff_x25 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x25 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x009f5ef0;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78(unaff_x24);
		// code_r0x009f5ef0:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x25);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           unaff_x26 = (*pcVar8)(unaff_x24);
		//         }
		//       }
		// code_r0x009f606c:
		//       unaff_x23 = unaff_x23 + 1;
		//       if (unaff_x23 == unaff_x28) {
		//         return unaff_x26;
		//       }
		//       lVar6 = *(long *)(unaff_x27 + unaff_x23 * 8 + 0x20);
		//       unaff_x24 = *(long **)(lVar6 + 0x20);
		//       unaff_x25 = *(long *)(lVar6 + 0x28);
		//       unaff_x19 = *(code **)(lVar6 + 0x10);
		//     } while (*(short *)(unaff_x25 + 0x48) != -1);
		//   } while( true );
		// }
	}
}
