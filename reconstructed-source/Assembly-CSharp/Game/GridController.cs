// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3898 | Namespace: (global) | Type: GridController
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class GridController : MonoBehaviour
{
	// Fields
	public Color rowColor; // 0x18
	public Color rowEnterColor; // 0x28
	public int rowMargin; // 0x38
	public bool disableAutoResize; // 0x3C
	public GridAnim anim; // 0x40
	public GridAnimSpeed animSpeed; // 0x44
	public object data; // 0x48
	private DataTable _table; // 0x50
	private List<GridRow> _rows; // 0x58
	private BitGroup _control; // 0x60
	private BitGroup _headerControl; // 0x68
	private BitLabel _columnText; // 0x70
	private BitScrollView _scrollControl; // 0x78
	private BitGroup _rowsGroup; // 0x80
	private BitSprite _loadingAnim; // 0x88
	public BitGroup rowTemplate; // 0x90
	public DataBindingEventHandler DataBinding; // 0x98
	public NewRowAddedEventHandler NewRowAdded; // 0xA0
	public MouseClickEventHandler RowMouseClick; // 0xA8
	public RowIndexChangedEventHandler RowIndexChanged; // 0xB0
	public RowCompareEvent RowCompare; // 0xB8

	// Properties
	public BitControl control { get; }
	public DataTable table { get; }
	public List<GridRow> rows { get; }
	public BitGroup container { get; }
	public float rowWidth { get; }
	public float rowHeight { get; }
	public string columnText { get; set; }
	public bool loadingAnim { get; set; }

	// Methods

	// RVA: 0x6EC150
	public BitControl get_control() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_control @ 0x6EC150
		// // BitControl_o* GridController__get_control (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec150(long param_1,undefined8 param_2)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((bRam00000000014c8b1c & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446778);
		//     bRam00000000014c8b1c = 1;
		//   }
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(param_1 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6,param_2,0);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar3 = (long *)0x0;
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(param_1 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6EC158
	public DataTable get_table() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_table @ 0x6EC158
		// // DataTable_o* GridController__get_table (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec158(long param_1,undefined8 param_2)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x21;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((*(byte *)(unaff_x21 + 0xb1c) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446778);
		//     *(undefined1 *)(unaff_x21 + 0xb1c) = 1;
		//   }
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(param_1 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6,param_2,0);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar3 = (long *)0x0;
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(param_1 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6EC160
	public List<GridRow> get_rows() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_rows @ 0x6EC160
		// // System_Collections_Generic_List_GridRow__o* GridController__get_rows (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec160(ulong param_1,long param_2)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x21;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446778);
		//     *(undefined1 *)(unaff_x21 + 0xb1c) = 1;
		//   }
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(param_2 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar3 = (long *)0x0;
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(param_2 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6EC168
	public BitGroup get_container() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_container @ 0x6EC168
		// // BitGroup_o* GridController__get_container (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec168(void)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01446778);
		//   *(undefined1 *)(unaff_x21 + 0xb1c) = 1;
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(unaff_x20 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar3 = (long *)0x0;
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(unaff_x20 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6EC170
	public float get_rowWidth() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_rowWidth @ 0x6EC170
		// // float GridController__get_rowWidth (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec170(undefined4 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x21 + 0xb1c) = 1;
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(unaff_x20 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783a9c(lVar6);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar4,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//         plVar3 = (long *)0x0;
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(unaff_x20 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6EC1AC
	public float get_rowHeight() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_rowHeight @ 0x6EC1AC
		// // float GridController__get_rowHeight (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec1ac(long *param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x21;
		//   long lVar2;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     lVar2 = unaff_x21;
		//     if (*param_1 != param_3) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_1 + 0x40));
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar1,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//     }
		//     do {
		//       unaff_x21 = FUN_0053dd1c();
		//       if (lVar2 == unaff_x21) {
		//         return;
		//       }
		//       param_1 = (long *)FUN_00783a9c(unaff_x21);
		//       lVar2 = unaff_x21;
		//     } while (param_1 == (long *)0x0);
		//     param_3 = *unaff_x22;
		//   } while( true );
		// }
	}

	// RVA: 0x6EC1E4
	public string get_columnText() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_columnText @ 0x6EC1E4
		// // System_String_o* GridController__get_columnText (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec1e4(void)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   while (lVar3 = FUN_0053dd1c(), unaff_x21 != lVar3) {
		//     plVar1 = (long *)FUN_00783a9c(lVar3);
		//     unaff_x21 = lVar3;
		//     if (plVar1 != (long *)0x0) {
		//       if (*plVar1 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//         uVar2 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar2,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EC218
	public void set_columnText(string value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$set_columnText @ 0x6EC218
		// // void GridController__set_columnText (GridController_o* __this, System_String_o* value, const MethodInfo* method);
		//
		// void FUN_006ec218(undefined8 param_1)
		//
		// {
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(param_1);
		// }
	}

	// RVA: 0x6EC254
	public bool get_loadingAnim() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$get_loadingAnim @ 0x6EC254
		// // bool GridController__get_loadingAnim (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec254(ulong param_1,uint param_2,long *param_3,ulong param_4)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 *puVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   ulong extraout_x8;
		//   long lVar11;
		//   int *piVar12;
		//   long lVar13;
		//   long unaff_x21;
		//   undefined8 uVar14;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   ulong uVar15;
		//   long lVar16;
		//   uint unaff_s9;
		//   ulong in_stack_00000010;
		//   ulong uStack_38;
		//   ulong uStack_28;
		//   ulong uStack_20;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014332e0);
		//     *(undefined1 *)(unaff_x21 + 0xb1d) = 1;
		//   }
		//   FUN_006e8554(param_3,2);
		//   if (param_3[0x47] == 0) {
		//     return;
		//   }
		//   lVar4 = FUN_006e5658(param_3);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar14 = *(undefined8 *)(lVar4 + 0x370);
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = func_0x00b9efa4(uVar14,0,0);
		//   if (((uVar5 & 1) != 0) && ((char)param_3[0xc] != '\0')) {
		//     lVar4 = FUN_006e5658(param_3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     puVar3 = PTR_DAT_01447b60;
		//     lVar4 = FUN_00880360(lVar4,*(undefined8 *)PTR_DAT_01447b60);
		//     lVar6 = FUN_006e5658(param_3);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar14 = *(undefined8 *)(lVar6 + 0x370);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0076440c(lVar4,uVar14,0);
		//     lVar4 = FUN_006e5658(param_3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     FUN_00764568(lVar4,0,0);
		//     lVar4 = FUN_006e5658(param_3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     FUN_007644f4(lVar4,0);
		//   }
		//   lVar4 = param_3[0x47];
		//   uStack_38 = (ulong)param_2;
		//   uVar15 = (ulong)unaff_s9;
		//   uVar5 = param_4 & 0xffffffff | uStack_38 << 0x20;
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//     uStack_38 = extraout_x8;
		//   }
		//   lVar6 = *(long *)(lVar4 + 0x68);
		//   if (lVar6 != 0) {
		//     lVar16 = *(long *)(lVar6 + 0x18);
		//     if (lVar16 != 0) {
		//       lVar13 = 0;
		//       uStack_28 = uStack_38;
		//       uStack_20 = uStack_38;
		//       do {
		//         lVar11 = *(long *)(lVar6 + lVar13 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar11 + 0x20);
		//         lVar7 = *(long *)(lVar11 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar11 + 0x10);
		//         if (*(short *)(lVar7 + 0x48) == -1) {
		//           FUN_005011d8(lVar7);
		//         }
		//         uVar9 = FUN_00536414(lVar7);
		//         if ((uVar9 & 1) == 0) {
		//           uVar9 = uVar15;
		//           if (*(char *)(lVar7 + 0x4a) == '\x02') {
		//             uVar9 = in_stack_00000010 & 0xffffffff00000000 | uVar15;
		//             in_stack_00000010 = uVar9;
		// code_r0x00a8e398:
		//             (*UNRECOVERED_JUMPTABLE_00)(param_3,uVar5,uVar9,lVar7);
		//           }
		//           else {
		// code_r0x00a8e378:
		//             (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_3,uVar5,uVar9,lVar7);
		//           }
		//         }
		//         else if (*(char *)(lVar7 + 0x4a) == '\x02') {
		//           if (((*(short *)(lVar7 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(lVar4 + 0x18) == 0)) {
		//             uStack_28 = uStack_28 & 0xffffffff00000000 | uVar15;
		//             uVar9 = uStack_28;
		//             goto code_r0x00a8e378;
		//           }
		//           if (plVar1 == (long *)0x0) {
		//             uVar9 = uStack_38 & 0xffffffff00000000 | uVar15;
		//             uStack_38 = uVar9;
		//             goto code_r0x00a8e398;
		//           }
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar9 = FUN_00536400(lVar7);
		//             FUN_0053647c(lVar7);
		//             uVar10 = FUN_004e9ad8();
		//             if ((uVar9 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar7 + 0x48);
		//               if ((uVar10 & 1) == 0) {
		//                 lVar7 = *plVar1 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar7 + 0x128))
		//                           (plVar1,param_3,uVar5,uVar15,*(undefined8 *)(lVar7 + 0x130));
		//               }
		//               else {
		//                 lVar7 = FUN_0053647c(lVar7);
		//                 lVar11 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//                   uVar9 = 0;
		//                   piVar12 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar12 + -2) == lVar7) {
		//                       puVar8 = (undefined8 *)
		//                                (lVar11 + (ulong)(*piVar12 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a8e184;
		//                     }
		//                     uVar9 = uVar9 + 1;
		//                     piVar12 = piVar12 + 4;
		//                   } while (uVar9 < *(ushort *)(lVar11 + 0x11e));
		//                 }
		//                 puVar8 = (undefined8 *)FUN_004ebb78(plVar1,lVar7,(ulong)uVar2);
		// code_r0x00a8e184:
		//                 (*(code *)*puVar8)(plVar1,param_3,uVar5,uVar15,puVar8[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar10 & 1) == 0) {
		//                 uVar14 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar11 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//                   uVar9 = 0;
		//                   piVar12 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar12 + -2) == *(long *)(lVar7 + 0x18)) {
		//                       lVar11 = lVar11 + (ulong)(*piVar12 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a8e144;
		//                     }
		//                     uVar9 = uVar9 + 1;
		//                     piVar12 = piVar12 + 4;
		//                   } while (uVar9 < *(ushort *)(lVar11 + 0x11e));
		//                 }
		//                 lVar11 = FUN_004ebb78(plVar1);
		// code_r0x00a8e144:
		//                 uVar14 = *(undefined8 *)(lVar11 + 8);
		//               }
		//               puVar8 = (undefined8 *)FUN_00501104(uVar14,lVar7);
		//               (*(code *)*puVar8)(plVar1,param_3,uVar5,uVar15,puVar8);
		//             }
		//           }
		//         }
		//         else {
		//           if ((*(short *)(lVar7 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(lVar4 + 0x18) == 0)))) {
		//             uVar9 = uStack_20 & 0xffffffff00000000 | uVar15;
		//             uStack_20 = uVar9;
		//             goto code_r0x00a8e398;
		//           }
		//           if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//             uVar9 = FUN_00536400(lVar7);
		//             FUN_0053647c(lVar7);
		//             uVar10 = FUN_004e9ad8();
		//             if ((uVar9 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar7 + 0x48);
		//               if ((uVar10 & 1) == 0) {
		//                 lVar7 = *param_3 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar7 + 0x128))(param_3,uVar5,uVar15,*(undefined8 *)(lVar7 + 0x130));
		//               }
		//               else {
		//                 lVar7 = FUN_0053647c(lVar7);
		//                 lVar11 = *param_3;
		//                 if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//                   uVar9 = 0;
		//                   piVar12 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar12 + -2) == lVar7) {
		//                       puVar8 = (undefined8 *)
		//                                (lVar11 + (ulong)(*piVar12 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a8e11c;
		//                     }
		//                     uVar9 = uVar9 + 1;
		//                     piVar12 = piVar12 + 4;
		//                   } while (uVar9 < *(ushort *)(lVar11 + 0x11e));
		//                 }
		//                 puVar8 = (undefined8 *)FUN_004ebb78(param_3,lVar7,(ulong)uVar2);
		// code_r0x00a8e11c:
		//                 (*(code *)*puVar8)(param_3,uVar5,uVar15,puVar8[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar10 & 1) == 0) {
		//                 uVar14 = *(undefined8 *)(*param_3 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130)
		//                 ;
		//               }
		//               else {
		//                 lVar11 = *param_3;
		//                 if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//                   uVar9 = 0;
		//                   piVar12 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar12 + -2) == *(long *)(lVar7 + 0x18)) {
		//                       lVar11 = lVar11 + (ulong)(*piVar12 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a8e0e0;
		//                     }
		//                     uVar9 = uVar9 + 1;
		//                     piVar12 = piVar12 + 4;
		//                   } while (uVar9 < *(ushort *)(lVar11 + 0x11e));
		//                 }
		//                 lVar11 = FUN_004ebb78(param_3);
		// code_r0x00a8e0e0:
		//                 uVar14 = *(undefined8 *)(lVar11 + 8);
		//               }
		//               puVar8 = (undefined8 *)FUN_00501104(uVar14,lVar7);
		//               (*(code *)*puVar8)(param_3,uVar5,uVar15,puVar8);
		//             }
		//           }
		//         }
		//         lVar13 = lVar13 + 1;
		//       } while (lVar13 != lVar16);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(lVar4 + 0x20);
		//   puVar8 = *(undefined8 **)(lVar4 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar4 + 0x10);
		//   if (*(short *)(puVar8 + 9) == -1) {
		//     FUN_005011d8(puVar8);
		//   }
		//   uVar9 = FUN_00536414(puVar8);
		//   if ((uVar9 & 1) == 0) {
		//     if (*(char *)((long)puVar8 + 0x4a) != '\x02') goto code_r0x00a8e3e8;
		//   }
		//   else {
		//     if (*(char *)((long)puVar8 + 0x4a) == '\x02') {
		//       if ((*(short *)(puVar8 + 9) != -1) &&
		//          (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//           (*(long *)(lVar4 + 0x18) != 0)))) {
		//         if (plVar1 == (long *)0x0) goto code_r0x00a8e4b8;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//           return;
		//         }
		//         uVar9 = FUN_00536400(puVar8);
		//         FUN_0053647c(puVar8);
		//         uVar10 = FUN_004e9ad8();
		//         if ((uVar9 & 1) == 0) {
		//           uVar2 = *(ushort *)(puVar8 + 9);
		//           if ((uVar10 & 1) == 0) {
		//             lVar4 = *plVar1 + (ulong)uVar2 * 0x10;
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar4 + 0x128);
		//             puVar8 = *(undefined8 **)(lVar4 + 0x130);
		//           }
		//           else {
		//             lVar4 = FUN_0053647c(puVar8);
		//             lVar6 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar9 = 0;
		//               piVar12 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar12 + -2) == lVar4) {
		//                   puVar8 = (undefined8 *)(lVar6 + (ulong)(*piVar12 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a8e6a4;
		//                 }
		//                 uVar9 = uVar9 + 1;
		//                 piVar12 = piVar12 + 4;
		//               } while (uVar9 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             puVar8 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// code_r0x00a8e6a4:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//             puVar8 = (undefined8 *)puVar8[1];
		//           }
		//         }
		//         else {
		//           if ((uVar10 & 1) == 0) {
		//             uVar14 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar8 + 9) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar4 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//               uVar9 = 0;
		//               piVar12 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar12 + -2) == puVar8[3]) {
		//                   lVar4 = lVar4 + (ulong)(*piVar12 + (uint)*(ushort *)(puVar8 + 9)) * 0x10 + 0x128;
		//                   goto code_r0x00a8e668;
		//                 }
		//                 uVar9 = uVar9 + 1;
		//                 piVar12 = piVar12 + 4;
		//               } while (uVar9 < *(ushort *)(lVar4 + 0x11e));
		//             }
		//             lVar4 = FUN_004ebb78(plVar1);
		// code_r0x00a8e668:
		//             uVar14 = *(undefined8 *)(lVar4 + 8);
		//           }
		//           puVar8 = (undefined8 *)FUN_00501104(uVar14,puVar8);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//         }
		//       }
		// code_r0x00a8e3e8:
		//                     /* WARNING: Could not recover jumptable at 0x00a8e404. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_3,uVar5,uVar15,puVar8);
		//       return;
		//     }
		//     if (((*(short *)(puVar8 + 9) != -1) &&
		//         ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//        (*(long *)(lVar4 + 0x18) != 0)) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar9 = FUN_00536400(puVar8);
		//       FUN_0053647c(puVar8);
		//       uVar10 = FUN_004e9ad8();
		//       if ((uVar9 & 1) == 0) {
		//         uVar2 = *(ushort *)(puVar8 + 9);
		//         if ((uVar10 & 1) == 0) {
		//           lVar4 = *param_3 + (ulong)uVar2 * 0x10;
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar4 + 0x128);
		//           puVar8 = *(undefined8 **)(lVar4 + 0x130);
		//         }
		//         else {
		//           lVar4 = FUN_0053647c(puVar8);
		//           lVar6 = *param_3;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar9 = 0;
		//             piVar12 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar12 + -2) == lVar4) {
		//                 puVar8 = (undefined8 *)(lVar6 + (ulong)(*piVar12 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x00a8e644;
		//               }
		//               uVar9 = uVar9 + 1;
		//               piVar12 = piVar12 + 4;
		//             } while (uVar9 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           puVar8 = (undefined8 *)FUN_004ebb78(param_3,lVar4,(ulong)uVar2);
		// code_r0x00a8e644:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//           puVar8 = (undefined8 *)puVar8[1];
		//         }
		//       }
		//       else {
		//         if ((uVar10 & 1) == 0) {
		//           uVar14 = *(undefined8 *)(*param_3 + (ulong)*(ushort *)(puVar8 + 9) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar4 = *param_3;
		//           if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//             uVar9 = 0;
		//             piVar12 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar12 + -2) == puVar8[3]) {
		//                 lVar4 = lVar4 + (ulong)(*piVar12 + (uint)*(ushort *)(puVar8 + 9)) * 0x10 + 0x128;
		//                 goto code_r0x00a8e60c;
		//               }
		//               uVar9 = uVar9 + 1;
		//               piVar12 = piVar12 + 4;
		//             } while (uVar9 < *(ushort *)(lVar4 + 0x11e));
		//           }
		//           lVar4 = FUN_004ebb78(param_3);
		// code_r0x00a8e60c:
		//           uVar14 = *(undefined8 *)(lVar4 + 8);
		//         }
		//         puVar8 = (undefined8 *)FUN_00501104(uVar14,puVar8);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//       }
		//     }
		//   }
		// code_r0x00a8e4b8:
		//                     /* WARNING: Could not recover jumptable at 0x00a8e4d4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(param_3,uVar5,uVar15,puVar8);
		//   return;
		// }
	}

	// RVA: 0x6EC288
	public void set_loadingAnim(bool value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$set_loadingAnim @ 0x6EC288
		// // void GridController__set_loadingAnim (GridController_o* __this, bool value, const MethodInfo* method);
		//
		// void FUN_006ec288(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   int *piVar11;
		//   long *unaff_x19;
		//   long lVar12;
		//   undefined8 uVar13;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar14;
		//
		//   if (unaff_x19[0x47] == 0) {
		//     return;
		//   }
		//   lVar4 = FUN_006e5658();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar13 = *(undefined8 *)(lVar4 + 0x370);
		//   if (((*(byte *)(*(long *)PTR_DAT_0142e218 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142e218 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar5 = func_0x00b9efa4(uVar13,0,0);
		//   if (((uVar5 & 1) != 0) && ((char)unaff_x19[0xc] != '\0')) {
		//     lVar4 = FUN_006e5658();
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     puVar3 = PTR_DAT_01447b60;
		//     lVar4 = FUN_00880360(lVar4,*(undefined8 *)PTR_DAT_01447b60);
		//     lVar6 = FUN_006e5658();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar13 = *(undefined8 *)(lVar6 + 0x370);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0076440c(lVar4,uVar13,0);
		//     lVar4 = FUN_006e5658();
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     FUN_00764568(lVar4,0,0);
		//     lVar4 = FUN_006e5658();
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar4 = FUN_00880360(lVar4,*(undefined8 *)puVar3);
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     FUN_007644f4(lVar4,0);
		//   }
		//   lVar4 = unaff_x19[0x47];
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = *(long *)(lVar4 + 0x68);
		//   if (lVar6 != 0) {
		//     lVar14 = *(long *)(lVar6 + 0x18);
		//     if (lVar14 != 0) {
		//       lVar12 = 0;
		//       do {
		//         lVar10 = *(long *)(lVar6 + lVar12 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar10 + 0x20);
		//         lVar7 = *(long *)(lVar10 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x10);
		//         if (*(short *)(lVar7 + 0x48) == -1) {
		//           FUN_005011d8(lVar7);
		//         }
		//         uVar5 = FUN_00536414(lVar7);
		//         if ((uVar5 & 1) == 0) {
		//           if (*(char *)(lVar7 + 0x4a) == '\x02') {
		// code_r0x00a8e398:
		//             (*UNRECOVERED_JUMPTABLE_00)();
		//           }
		//           else {
		// code_r0x00a8e378:
		//             (*UNRECOVERED_JUMPTABLE_00)(plVar1);
		//           }
		//         }
		//         else if (*(char *)(lVar7 + 0x4a) == '\x02') {
		//           if (((*(short *)(lVar7 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(lVar4 + 0x18) == 0)) goto code_r0x00a8e378;
		//           if (plVar1 == (long *)0x0) goto code_r0x00a8e398;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar5 = FUN_00536400(lVar7);
		//             FUN_0053647c(lVar7);
		//             uVar9 = FUN_004e9ad8();
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar7 + 0x48);
		//               if ((uVar9 & 1) == 0) {
		//                 (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//               }
		//               else {
		//                 lVar7 = FUN_0053647c(lVar7);
		//                 lVar10 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar5 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == lVar7) {
		//                       puVar8 = (undefined8 *)
		//                                (lVar10 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a8e184;
		//                     }
		//                     uVar5 = uVar5 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar5 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 puVar8 = (undefined8 *)FUN_004ebb78(plVar1,lVar7,(ulong)uVar2);
		// code_r0x00a8e184:
		//                 (*(code *)*puVar8)(plVar1);
		//               }
		//             }
		//             else {
		//               if ((uVar9 & 1) == 0) {
		//                 uVar13 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar10 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar5 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == *(long *)(lVar7 + 0x18)) {
		//                       lVar10 = lVar10 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a8e144;
		//                     }
		//                     uVar5 = uVar5 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar5 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 lVar10 = FUN_004ebb78(plVar1);
		// code_r0x00a8e144:
		//                 uVar13 = *(undefined8 *)(lVar10 + 8);
		//               }
		//               puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar7);
		//               (*(code *)*puVar8)(plVar1);
		//             }
		//           }
		//         }
		//         else {
		//           if ((*(short *)(lVar7 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(lVar4 + 0x18) == 0)))) goto code_r0x00a8e398;
		//           if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//             uVar5 = FUN_00536400(lVar7);
		//             FUN_0053647c(lVar7);
		//             uVar9 = FUN_004e9ad8();
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar7 + 0x48);
		//               if ((uVar9 & 1) == 0) {
		//                 (**(code **)(*unaff_x19 + (ulong)uVar2 * 0x10 + 0x128))();
		//               }
		//               else {
		//                 lVar7 = FUN_0053647c(lVar7);
		//                 lVar10 = *unaff_x19;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar5 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == lVar7) {
		//                       puVar8 = (undefined8 *)
		//                                (lVar10 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a8e11c;
		//                     }
		//                     uVar5 = uVar5 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar5 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 puVar8 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a8e11c:
		//                 (*(code *)*puVar8)();
		//               }
		//             }
		//             else {
		//               if ((uVar9 & 1) == 0) {
		//                 uVar13 = *(undefined8 *)
		//                           (*unaff_x19 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar10 = *unaff_x19;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar5 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == *(long *)(lVar7 + 0x18)) {
		//                       lVar10 = lVar10 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a8e0e0;
		//                     }
		//                     uVar5 = uVar5 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar5 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 lVar10 = FUN_004ebb78();
		// code_r0x00a8e0e0:
		//                 uVar13 = *(undefined8 *)(lVar10 + 8);
		//               }
		//               puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar7);
		//               (*(code *)*puVar8)();
		//             }
		//           }
		//         }
		//         lVar12 = lVar12 + 1;
		//       } while (lVar12 != lVar14);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(lVar4 + 0x20);
		//   lVar6 = *(long *)(lVar4 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar4 + 0x10);
		//   if (*(short *)(lVar6 + 0x48) == -1) {
		//     FUN_005011d8(lVar6);
		//   }
		//   uVar5 = FUN_00536414(lVar6);
		//   if ((uVar5 & 1) == 0) {
		//     if (*(char *)(lVar6 + 0x4a) != '\x02') goto code_r0x00a8e3e8;
		//   }
		//   else {
		//     if (*(char *)(lVar6 + 0x4a) == '\x02') {
		//       if ((*(short *)(lVar6 + 0x48) != -1) &&
		//          (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//           (*(long *)(lVar4 + 0x18) != 0)))) {
		//         if (plVar1 == (long *)0x0) goto code_r0x00a8e4b8;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//           return;
		//         }
		//         uVar5 = FUN_00536400(lVar6);
		//         FUN_0053647c(lVar6);
		//         uVar9 = FUN_004e9ad8();
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(ushort *)(lVar6 + 0x48);
		//           if ((uVar9 & 1) == 0) {
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             lVar4 = FUN_0053647c(lVar6);
		//             lVar6 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar11 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar11 + -2) == lVar4) {
		//                   puVar8 = (undefined8 *)(lVar6 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a8e6a4;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar11 = piVar11 + 4;
		//               } while (uVar5 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             puVar8 = (undefined8 *)FUN_004ebb78(plVar1,lVar4,(ulong)uVar2);
		// code_r0x00a8e6a4:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//           }
		//         }
		//         else {
		//           if ((uVar9 & 1) == 0) {
		//             uVar13 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar4 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//               uVar5 = 0;
		//               piVar11 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar11 + -2) == *(long *)(lVar6 + 0x18)) {
		//                   lVar4 = lVar4 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128
		//                   ;
		//                   goto code_r0x00a8e668;
		//                 }
		//                 uVar5 = uVar5 + 1;
		//                 piVar11 = piVar11 + 4;
		//               } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//             }
		//             lVar4 = FUN_004ebb78(plVar1);
		// code_r0x00a8e668:
		//             uVar13 = *(undefined8 *)(lVar4 + 8);
		//           }
		//           puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar6);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//         }
		//       }
		// code_r0x00a8e3e8:
		//                     /* WARNING: Could not recover jumptable at 0x00a8e404. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(plVar1);
		//       return;
		//     }
		//     if (((*(short *)(lVar6 + 0x48) != -1) &&
		//         ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//        (*(long *)(lVar4 + 0x18) != 0)) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar5 = FUN_00536400(lVar6);
		//       FUN_0053647c(lVar6);
		//       uVar9 = FUN_004e9ad8();
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(ushort *)(lVar6 + 0x48);
		//         if ((uVar9 & 1) == 0) {
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x19 + (ulong)uVar2 * 0x10 + 0x128);
		//         }
		//         else {
		//           lVar4 = FUN_0053647c(lVar6);
		//           lVar6 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar11 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar11 + -2) == lVar4) {
		//                 puVar8 = (undefined8 *)(lVar6 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x00a8e644;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar11 = piVar11 + 4;
		//             } while (uVar5 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           puVar8 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a8e644:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//         }
		//       }
		//       else {
		//         if ((uVar9 & 1) == 0) {
		//           uVar13 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar4 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//             uVar5 = 0;
		//             piVar11 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar11 + -2) == *(long *)(lVar6 + 0x18)) {
		//                 lVar4 = lVar4 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128;
		//                 goto code_r0x00a8e60c;
		//               }
		//               uVar5 = uVar5 + 1;
		//               piVar11 = piVar11 + 4;
		//             } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//           }
		//           lVar4 = FUN_004ebb78();
		// code_r0x00a8e60c:
		//           uVar13 = *(undefined8 *)(lVar4 + 8);
		//         }
		//         puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar6);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//       }
		//     }
		//   }
		// code_r0x00a8e4b8:
		//                     /* WARNING: Could not recover jumptable at 0x00a8e4d4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)();
		//   return;
		// }
	}

	// RVA: 0x6EC2C4
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$Awake @ 0x6EC2C4
		// // void GridController__Awake (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec2c4(void)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long lVar7;
		//   undefined8 *puVar8;
		//   ulong uVar9;
		//   long lVar10;
		//   int *piVar11;
		//   long *unaff_x19;
		//   long lVar12;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   undefined8 uVar13;
		//   long lVar14;
		//
		//   FUN_005013d0();
		//   uVar4 = func_0x00b9efa4();
		//   if (((uVar4 & 1) != 0) && ((char)unaff_x19[0xc] != '\0')) {
		//     lVar5 = FUN_006e5658();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     puVar3 = PTR_DAT_01447b60;
		//     lVar5 = FUN_00880360(lVar5,*(undefined8 *)PTR_DAT_01447b60);
		//     lVar6 = FUN_006e5658();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     uVar13 = *(undefined8 *)(lVar6 + 0x370);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_0076440c(lVar5,uVar13,0);
		//     lVar5 = FUN_006e5658();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00880360(lVar5,*(undefined8 *)puVar3);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     FUN_00764568(lVar5,0,0);
		//     lVar5 = FUN_006e5658();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar5 = FUN_00880360(lVar5,*(undefined8 *)puVar3);
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     FUN_007644f4(lVar5,0);
		//   }
		//   lVar5 = unaff_x19[0x47];
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = *(long *)(lVar5 + 0x68);
		//   if (lVar6 != 0) {
		//     lVar14 = *(long *)(lVar6 + 0x18);
		//     if (lVar14 != 0) {
		//       lVar12 = 0;
		//       do {
		//         lVar10 = *(long *)(lVar6 + lVar12 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar10 + 0x20);
		//         lVar7 = *(long *)(lVar10 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x10);
		//         if (*(short *)(lVar7 + 0x48) == -1) {
		//           FUN_005011d8(lVar7);
		//         }
		//         uVar4 = FUN_00536414(lVar7);
		//         if ((uVar4 & 1) == 0) {
		//           if (*(char *)(lVar7 + 0x4a) == '\x02') {
		// code_r0x00a8e398:
		//             (*UNRECOVERED_JUMPTABLE_00)();
		//           }
		//           else {
		// code_r0x00a8e378:
		//             (*UNRECOVERED_JUMPTABLE_00)(plVar1);
		//           }
		//         }
		//         else if (*(char *)(lVar7 + 0x4a) == '\x02') {
		//           if (((*(short *)(lVar7 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(lVar5 + 0x18) == 0)) goto code_r0x00a8e378;
		//           if (plVar1 == (long *)0x0) goto code_r0x00a8e398;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar4 = FUN_00536400(lVar7);
		//             FUN_0053647c(lVar7);
		//             uVar9 = FUN_004e9ad8();
		//             if ((uVar4 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar7 + 0x48);
		//               if ((uVar9 & 1) == 0) {
		//                 (**(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128))(plVar1);
		//               }
		//               else {
		//                 lVar7 = FUN_0053647c(lVar7);
		//                 lVar10 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == lVar7) {
		//                       puVar8 = (undefined8 *)
		//                                (lVar10 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a8e184;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 puVar8 = (undefined8 *)FUN_004ebb78(plVar1,lVar7,(ulong)uVar2);
		// code_r0x00a8e184:
		//                 (*(code *)*puVar8)(plVar1);
		//               }
		//             }
		//             else {
		//               if ((uVar9 & 1) == 0) {
		//                 uVar13 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar10 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == *(long *)(lVar7 + 0x18)) {
		//                       lVar10 = lVar10 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a8e144;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 lVar10 = FUN_004ebb78(plVar1);
		// code_r0x00a8e144:
		//                 uVar13 = *(undefined8 *)(lVar10 + 8);
		//               }
		//               puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar7);
		//               (*(code *)*puVar8)(plVar1);
		//             }
		//           }
		//         }
		//         else {
		//           if ((*(short *)(lVar7 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(lVar5 + 0x18) == 0)))) goto code_r0x00a8e398;
		//           if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//             uVar4 = FUN_00536400(lVar7);
		//             FUN_0053647c(lVar7);
		//             uVar9 = FUN_004e9ad8();
		//             if ((uVar4 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar7 + 0x48);
		//               if ((uVar9 & 1) == 0) {
		//                 (**(code **)(*unaff_x19 + (ulong)uVar2 * 0x10 + 0x128))();
		//               }
		//               else {
		//                 lVar7 = FUN_0053647c(lVar7);
		//                 lVar10 = *unaff_x19;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == lVar7) {
		//                       puVar8 = (undefined8 *)
		//                                (lVar10 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                       goto code_r0x00a8e11c;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 puVar8 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a8e11c:
		//                 (*(code *)*puVar8)();
		//               }
		//             }
		//             else {
		//               if ((uVar9 & 1) == 0) {
		//                 uVar13 = *(undefined8 *)
		//                           (*unaff_x19 + (ulong)*(ushort *)(lVar7 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar10 = *unaff_x19;
		//                 if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//                   uVar4 = 0;
		//                   piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar11 + -2) == *(long *)(lVar7 + 0x18)) {
		//                       lVar10 = lVar10 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar7 + 0x48)) * 0x10 +
		//                                0x128;
		//                       goto code_r0x00a8e0e0;
		//                     }
		//                     uVar4 = uVar4 + 1;
		//                     piVar11 = piVar11 + 4;
		//                   } while (uVar4 < *(ushort *)(lVar10 + 0x11e));
		//                 }
		//                 lVar10 = FUN_004ebb78();
		// code_r0x00a8e0e0:
		//                 uVar13 = *(undefined8 *)(lVar10 + 8);
		//               }
		//               puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar7);
		//               (*(code *)*puVar8)();
		//             }
		//           }
		//         }
		//         lVar12 = lVar12 + 1;
		//       } while (lVar12 != lVar14);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(lVar5 + 0x20);
		//   lVar6 = *(long *)(lVar5 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar5 + 0x10);
		//   if (*(short *)(lVar6 + 0x48) == -1) {
		//     FUN_005011d8(lVar6);
		//   }
		//   uVar4 = FUN_00536414(lVar6);
		//   if ((uVar4 & 1) == 0) {
		//     if (*(char *)(lVar6 + 0x4a) != '\x02') goto code_r0x00a8e3e8;
		//   }
		//   else {
		//     if (*(char *)(lVar6 + 0x4a) == '\x02') {
		//       if ((*(short *)(lVar6 + 0x48) != -1) &&
		//          (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//           (*(long *)(lVar5 + 0x18) != 0)))) {
		//         if (plVar1 == (long *)0x0) goto code_r0x00a8e4b8;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//           return;
		//         }
		//         uVar4 = FUN_00536400(lVar6);
		//         FUN_0053647c(lVar6);
		//         uVar9 = FUN_004e9ad8();
		//         if ((uVar4 & 1) == 0) {
		//           uVar2 = *(ushort *)(lVar6 + 0x48);
		//           if ((uVar9 & 1) == 0) {
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(*plVar1 + (ulong)uVar2 * 0x10 + 0x128);
		//           }
		//           else {
		//             lVar5 = FUN_0053647c(lVar6);
		//             lVar6 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar11 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar11 + -2) == lVar5) {
		//                   puVar8 = (undefined8 *)(lVar6 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a8e6a4;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar11 = piVar11 + 4;
		//               } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//             }
		//             puVar8 = (undefined8 *)FUN_004ebb78(plVar1,lVar5,(ulong)uVar2);
		// code_r0x00a8e6a4:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//           }
		//         }
		//         else {
		//           if ((uVar9 & 1) == 0) {
		//             uVar13 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar5 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//               uVar4 = 0;
		//               piVar11 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar11 + -2) == *(long *)(lVar6 + 0x18)) {
		//                   lVar5 = lVar5 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128
		//                   ;
		//                   goto code_r0x00a8e668;
		//                 }
		//                 uVar4 = uVar4 + 1;
		//                 piVar11 = piVar11 + 4;
		//               } while (uVar4 < *(ushort *)(lVar5 + 0x11e));
		//             }
		//             lVar5 = FUN_004ebb78(plVar1);
		// code_r0x00a8e668:
		//             uVar13 = *(undefined8 *)(lVar5 + 8);
		//           }
		//           puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar6);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//         }
		//       }
		// code_r0x00a8e3e8:
		//                     /* WARNING: Could not recover jumptable at 0x00a8e404. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(plVar1);
		//       return;
		//     }
		//     if (((*(short *)(lVar6 + 0x48) != -1) &&
		//         ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//        (*(long *)(lVar5 + 0x18) != 0)) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar4 = FUN_00536400(lVar6);
		//       FUN_0053647c(lVar6);
		//       uVar9 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar2 = *(ushort *)(lVar6 + 0x48);
		//         if ((uVar9 & 1) == 0) {
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x19 + (ulong)uVar2 * 0x10 + 0x128);
		//         }
		//         else {
		//           lVar5 = FUN_0053647c(lVar6);
		//           lVar6 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar11 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar11 + -2) == lVar5) {
		//                 puVar8 = (undefined8 *)(lVar6 + (ulong)(*piVar11 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x00a8e644;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar11 = piVar11 + 4;
		//             } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           puVar8 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a8e644:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//         }
		//       }
		//       else {
		//         if ((uVar9 & 1) == 0) {
		//           uVar13 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(lVar6 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar5 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar11 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar11 + -2) == *(long *)(lVar6 + 0x18)) {
		//                 lVar5 = lVar5 + (ulong)(*piVar11 + (uint)*(ushort *)(lVar6 + 0x48)) * 0x10 + 0x128;
		//                 goto code_r0x00a8e60c;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar11 = piVar11 + 4;
		//             } while (uVar4 < *(ushort *)(lVar5 + 0x11e));
		//           }
		//           lVar5 = FUN_004ebb78();
		// code_r0x00a8e60c:
		//           uVar13 = *(undefined8 *)(lVar5 + 8);
		//         }
		//         puVar8 = (undefined8 *)FUN_00501104(uVar13,lVar6);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar8;
		//       }
		//     }
		//   }
		// code_r0x00a8e4b8:
		//                     /* WARNING: Could not recover jumptable at 0x00a8e4d4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)();
		//   return;
		// }
	}

	// RVA: 0x6EC58C
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$Start @ 0x6EC58C
		// // void GridController__Start (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ec58c(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long unaff_x21;
		//   long lVar3;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_005555dc(param_1,param_2);
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     lVar3 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar3 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//         lVar3 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     param_2 = *(undefined8 *)(*plVar1 + 0x40);
		//     param_1 = &stack0x00000008;
		//   } while( true );
		// }
	}

	// RVA: 0x6EC590
	public void SetTitleColor(Color c) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$SetTitleColor @ 0x6EC590
		// // void GridController__SetTitleColor (GridController_o* __this, UnityEngine_Color_o c, const MethodInfo* method);
		//
		// void FUN_006ec590(void)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long unaff_x21;
		//   long lVar3;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     uVar2 = FUN_0051f818(in_stack_00000008);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     lVar3 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar3 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//         lVar3 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//   } while( true );
		// }
	}

	// RVA: 0x6EC5F0
	public void BindTable(DataTable Table) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$BindTable @ 0x6EC5F0
		// // void GridController__BindTable (GridController_o* __this, DataTable_o* Table, const MethodInfo* method);
		//
		// void FUN_006ec5f0(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x6EC8F0
	public void AddNewRow(Dictionary<string, object> data) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$AddNewRow @ 0x6EC8F0
		// // void GridController__AddNewRow (GridController_o* __this, System_Collections_Generic_Dictionary_string__object__o* data, const MethodInfo* method);
		//
		// void FUN_006ec8f0(long param_1,long *param_2,undefined8 param_3)
		//
		// {
		//   long *plVar1;
		//   ushort uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   int *piVar9;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar10;
		//   long lVar11;
		//   long lVar12;
		//
		//   lVar10 = *(long *)(param_1 + 0x68);
		//   if (lVar10 != 0) {
		//     lVar11 = *(long *)(lVar10 + 0x18);
		//     if (lVar11 != 0) {
		//       lVar12 = 0;
		//       do {
		//         lVar8 = *(long *)(lVar10 + lVar12 * 8 + 0x20);
		//         plVar1 = *(long **)(lVar8 + 0x20);
		//         lVar3 = *(long *)(lVar8 + 0x28);
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar8 + 0x10);
		//         if (*(short *)(lVar3 + 0x48) == -1) {
		//           FUN_005011d8(lVar3);
		//         }
		//         uVar6 = FUN_00536414(lVar3);
		//         if ((uVar6 & 1) == 0) {
		//           if (*(char *)(lVar3 + 0x4a) == '\x02') {
		// code_r0x00a92994:
		//             (*UNRECOVERED_JUMPTABLE_00)(param_2,param_3,lVar3);
		//           }
		//           else {
		// code_r0x00a928e4:
		//             (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,lVar3);
		//           }
		//         }
		//         else if (*(char *)(lVar3 + 0x4a) == '\x02') {
		//           if (((*(short *)(lVar3 + 0x48) == -1) ||
		//               ((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)))) ||
		//              (*(long *)(param_1 + 0x18) == 0)) goto code_r0x00a928e4;
		//           if (plVar1 == (long *)0x0) goto code_r0x00a92994;
		//           if ((*(byte *)(*plVar1 + 0x109) & 1) == 0) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *plVar1 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))(plVar1,param_2,param_3,*(undefined8 *)(lVar3 + 0x130));
		//               }
		//               else {
		//                 lVar3 = FUN_0053647c(lVar3);
		//                 lVar8 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == lVar3) {
		//                       puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x00a927ec;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar3,(ulong)uVar2);
		// code_r0x00a927ec:
		//                 (*(code *)*puVar5)(plVar1,param_2,param_3,puVar5[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar7 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar8 = *plVar1;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                       lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x00a927b0;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 lVar8 = FUN_004ebb78(plVar1);
		// code_r0x00a927b0:
		//                 uVar4 = *(undefined8 *)(lVar8 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(plVar1,param_2,param_3,puVar5);
		//             }
		//           }
		//         }
		//         else {
		//           if ((*(short *)(lVar3 + 0x48) == -1) ||
		//              (((plVar1 != (long *)0x0 && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) ||
		//               (*(long *)(param_1 + 0x18) == 0)))) goto code_r0x00a92994;
		//           if ((plVar1 == (long *)0x0) || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) {
		//             uVar6 = FUN_00536400(lVar3);
		//             FUN_0053647c(lVar3);
		//             uVar7 = FUN_004e9ad8();
		//             if ((uVar6 & 1) == 0) {
		//               uVar2 = *(ushort *)(lVar3 + 0x48);
		//               if ((uVar7 & 1) == 0) {
		//                 lVar3 = *param_2 + (ulong)uVar2 * 0x10;
		//                 (**(code **)(lVar3 + 0x128))(param_2,param_3,*(undefined8 *)(lVar3 + 0x130));
		//               }
		//               else {
		//                 lVar3 = FUN_0053647c(lVar3);
		//                 lVar8 = *param_2;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == lVar3) {
		//                       puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128)
		//                       ;
		//                       goto code_r0x00a9278c;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 puVar5 = (undefined8 *)FUN_004ebb78(param_2,lVar3,(ulong)uVar2);
		// code_r0x00a9278c:
		//                 (*(code *)*puVar5)(param_2,param_3,puVar5[1]);
		//               }
		//             }
		//             else {
		//               if ((uVar7 & 1) == 0) {
		//                 uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//               }
		//               else {
		//                 lVar8 = *param_2;
		//                 if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                   uVar6 = 0;
		//                   piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                   do {
		//                     if (*(long *)(piVar9 + -2) == *(long *)(lVar3 + 0x18)) {
		//                       lVar8 = lVar8 + (ulong)(*piVar9 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                               0x128;
		//                       goto code_r0x00a92754;
		//                     }
		//                     uVar6 = uVar6 + 1;
		//                     piVar9 = piVar9 + 4;
		//                   } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//                 }
		//                 lVar8 = FUN_004ebb78(param_2);
		// code_r0x00a92754:
		//                 uVar4 = *(undefined8 *)(lVar8 + 8);
		//               }
		//               puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//               (*(code *)*puVar5)(param_2,param_3,puVar5);
		//             }
		//           }
		//         }
		//         lVar12 = lVar12 + 1;
		//       } while (lVar12 != lVar11);
		//     }
		//     return;
		//   }
		//   plVar1 = *(long **)(param_1 + 0x20);
		//   puVar5 = *(undefined8 **)(param_1 + 0x28);
		//   UNRECOVERED_JUMPTABLE_00 = *(code **)(param_1 + 0x10);
		//   if (*(short *)(puVar5 + 9) == -1) {
		//     FUN_005011d8(puVar5);
		//   }
		//   uVar6 = FUN_00536414(puVar5);
		//   if ((uVar6 & 1) == 0) {
		//     if (*(char *)((long)puVar5 + 0x4a) != '\x02') goto code_r0x00a929ec;
		//   }
		//   else {
		//     if (*(char *)((long)puVar5 + 0x4a) == '\x02') {
		//       if ((*(short *)(puVar5 + 9) != -1) &&
		//          (((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)) &&
		//           (*(long *)(param_1 + 0x18) != 0)))) {
		//         if (plVar1 == (long *)0x0) goto code_r0x00a92ab8;
		//         if ((*(byte *)(*plVar1 + 0x109) & 1) != 0) {
		//           return;
		//         }
		//         uVar6 = FUN_00536400(puVar5);
		//         FUN_0053647c(puVar5);
		//         uVar7 = FUN_004e9ad8();
		//         if ((uVar6 & 1) == 0) {
		//           uVar2 = *(ushort *)(puVar5 + 9);
		//           if ((uVar7 & 1) == 0) {
		//             lVar10 = *plVar1 + (ulong)uVar2 * 0x10;
		//             UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//             puVar5 = *(undefined8 **)(lVar10 + 0x130);
		//           }
		//           else {
		//             lVar10 = FUN_0053647c(puVar5);
		//             lVar11 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == lVar10) {
		//                   puVar5 = (undefined8 *)(lVar11 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                   goto code_r0x00a92c74;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar11 + 0x11e));
		//             }
		//             puVar5 = (undefined8 *)FUN_004ebb78(plVar1,lVar10,(ulong)uVar2);
		// code_r0x00a92c74:
		//             UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//             puVar5 = (undefined8 *)puVar5[1];
		//           }
		//         }
		//         else {
		//           if ((uVar7 & 1) == 0) {
		//             uVar4 = *(undefined8 *)(*plVar1 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//           }
		//           else {
		//             lVar10 = *plVar1;
		//             if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//               uVar6 = 0;
		//               piVar9 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//               do {
		//                 if (*(long *)(piVar9 + -2) == puVar5[3]) {
		//                   lVar10 = lVar10 + (ulong)(*piVar9 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//                   goto code_r0x00a92c3c;
		//                 }
		//                 uVar6 = uVar6 + 1;
		//                 piVar9 = piVar9 + 4;
		//               } while (uVar6 < *(ushort *)(lVar10 + 0x11e));
		//             }
		//             lVar10 = FUN_004ebb78(plVar1);
		// code_r0x00a92c3c:
		//             uVar4 = *(undefined8 *)(lVar10 + 8);
		//           }
		//           puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//         }
		//       }
		// code_r0x00a929ec:
		//                     /* WARNING: Could not recover jumptable at 0x00a92a08. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       (*UNRECOVERED_JUMPTABLE_00)(plVar1,param_2,param_3,puVar5);
		//       return;
		//     }
		//     if (((*(short *)(puVar5 + 9) != -1) &&
		//         ((plVar1 == (long *)0x0 || ((*(byte *)(*plVar1 + 0x109) & 1) == 0)))) &&
		//        (*(long *)(param_1 + 0x18) != 0)) {
		//       if ((plVar1 != (long *)0x0) && ((*(byte *)(*plVar1 + 0x109) & 1) != 0)) {
		//         return;
		//       }
		//       uVar6 = FUN_00536400(puVar5);
		//       FUN_0053647c(puVar5);
		//       uVar7 = FUN_004e9ad8();
		//       if ((uVar6 & 1) == 0) {
		//         uVar2 = *(ushort *)(puVar5 + 9);
		//         if ((uVar7 & 1) == 0) {
		//           lVar10 = *param_2 + (ulong)uVar2 * 0x10;
		//           UNRECOVERED_JUMPTABLE_00 = *(code **)(lVar10 + 0x128);
		//           puVar5 = *(undefined8 **)(lVar10 + 0x130);
		//         }
		//         else {
		//           lVar10 = FUN_0053647c(puVar5);
		//           lVar11 = *param_2;
		//           if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar9 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar10) {
		//                 puVar5 = (undefined8 *)(lVar11 + (ulong)(*piVar9 + (uint)uVar2) * 0x10 + 0x128);
		//                 goto code_r0x00a92c1c;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar6 < *(ushort *)(lVar11 + 0x11e));
		//           }
		//           puVar5 = (undefined8 *)FUN_004ebb78(param_2,lVar10,(ulong)uVar2);
		// code_r0x00a92c1c:
		//           UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//           puVar5 = (undefined8 *)puVar5[1];
		//         }
		//       }
		//       else {
		//         if ((uVar7 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*param_2 + (ulong)*(ushort *)(puVar5 + 9) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar10 = *param_2;
		//           if ((ulong)*(ushort *)(lVar10 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             piVar9 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == puVar5[3]) {
		//                 lVar10 = lVar10 + (ulong)(*piVar9 + (uint)*(ushort *)(puVar5 + 9)) * 0x10 + 0x128;
		//                 goto code_r0x00a92be8;
		//               }
		//               uVar6 = uVar6 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar6 < *(ushort *)(lVar10 + 0x11e));
		//           }
		//           lVar10 = FUN_004ebb78(param_2);
		// code_r0x00a92be8:
		//           uVar4 = *(undefined8 *)(lVar10 + 8);
		//         }
		//         puVar5 = (undefined8 *)FUN_00501104(uVar4,puVar5);
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//   }
		// code_r0x00a92ab8:
		//                     /* WARNING: Could not recover jumptable at 0x00a92ad4. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)(param_2,param_3,puVar5);
		//   return;
		// }
	}

	// RVA: 0x6EDB94
	private void UpdateRowBounds(GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$UpdateRowBounds @ 0x6EDB94
		// // void GridController__UpdateRowBounds (GridController_o* __this, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_006edb94(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6EDF18
	private void OnRowMouseClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$OnRowMouseClick @ 0x6EDF18
		// // void GridController__OnRowMouseClick (GridController_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_006edf18(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   long unaff_x21;
		//   long lVar3;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     uVar2 = FUN_0051f818(param_1);
		//     FUN_0051e99c(uVar2,0,0);
		//     func_0x005fd748(&stack0x00000008);
		//     lVar3 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar3 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//         lVar3 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//     param_1 = in_stack_00000008;
		//   } while( true );
		// }
	}

	// RVA: 0x6ED990
	private void ResizeControls() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$ResizeControls @ 0x6ED990
		// // void GridController__ResizeControls (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ed990(long param_1)
		//
		// {
		//   bool bVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     plVar2 = (long *)FUN_00783780(param_1);
		//     if ((plVar2 != (long *)0x0) && (*plVar2 != *unaff_x22)) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40));
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//       FUN_0051e99c(uVar3,0,0);
		//       func_0x005fd748(&stack0x00000008);
		//     }
		//     param_1 = FUN_0053dd1c();
		//     bVar1 = unaff_x21 != param_1;
		//     unaff_x21 = param_1;
		//   } while (bVar1);
		//   return;
		// }
	}

	// RVA: 0x6EE004
	public void Refresh() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$Refresh @ 0x6EE004
		// // void GridController__Refresh (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ee004(long *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   while( true ) {
		//     if (param_1 != (long *)0x0) {
		//       if (*param_1 != *unaff_x22) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*param_1 + 0x40));
		//         uVar1 = FUN_0051f818(in_stack_00000008);
		//         FUN_0051e99c(uVar1,0,0);
		//         func_0x005fd748(&stack0x00000008);
		//       }
		//     }
		//     lVar2 = FUN_0053dd1c();
		//     if (unaff_x21 == lVar2) break;
		//     param_1 = (long *)FUN_00783780(lVar2);
		//     unaff_x21 = lVar2;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6EE124
	public void Sort(string key, SortType sort) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$Sort @ 0x6EE124
		// // void GridController__Sort (GridController_o* __this, System_String_o* key, int32_t sort, const MethodInfo* method);
		//
		// void FUN_006ee124(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long *plVar1;
		//   long unaff_x21;
		//   long lVar2;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_0051e99c(param_1,param_2,0);
		//     func_0x005fd748(&stack0x00000008);
		//     lVar2 = unaff_x21;
		//     do {
		//       do {
		//         unaff_x21 = FUN_0053dd1c();
		//         if (lVar2 == unaff_x21) {
		//           return;
		//         }
		//         plVar1 = (long *)FUN_00783a9c(unaff_x21);
		//         lVar2 = unaff_x21;
		//       } while (plVar1 == (long *)0x0);
		//     } while (*plVar1 == *unaff_x22);
		//     FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar1 + 0x40));
		//     param_1 = FUN_0051f818(in_stack_00000008);
		//     param_2 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0x6EE360
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] GridController$$.ctor @ 0x6EE360
		// // void GridController___ctor (GridController_o* __this, const MethodInfo* method);
		//
		// void FUN_006ee360(void)
		//
		// {
		//   return;
		// }
	}
}
