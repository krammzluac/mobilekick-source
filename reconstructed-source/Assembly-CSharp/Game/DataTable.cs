// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3788 | Namespace: (global) | Type: DataTable
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class DataTable
{
	// Fields
	private List<Dictionary<string, object>> _rows; // 0x10

	// Properties
	public List<Dictionary<string, object>> rows { get; }

	// Methods

	// RVA: 0x727E4C
	public List<Dictionary<string, object>> get_rows() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$get_rows @ 0x727E4C
		// // System_Collections_Generic_List_Dictionary_string__object___o* DataTable__get_rows (DataTable_o* __this, const MethodInfo* method);
		//
		// float FUN_00727e4c(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   float fVar3;
		//   float fVar4;
		//   undefined8 uStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   undefined8 uStack0000000000000010;
		//   undefined8 uStack0000000000000018;
		//
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000018 = 0;
		//   uStack0000000000000000 = 0;
		//   uStack0000000000000008 = 0;
		//   if (*(char *)(param_1 + 6) == '\0') {
		//     uStack0000000000000000 = *param_1;
		//     uStack0000000000000008 = param_1[1];
		//     fVar3 = (float)func_0x00ba33cc();
		//     lVar2 = param_1[4];
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = FUN_0071e644(lVar2);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3d98(lVar2,0);
		//   }
		//   else {
		//     uStack0000000000000010 = *param_1;
		//     uStack0000000000000018 = param_1[1];
		//     fVar3 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     lVar2 = param_1[4];
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = FUN_0071e644(lVar2);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3d2c(lVar2,0);
		//   }
		//   fVar4 = (float)FUN_0072867c(param_1);
		//   return ((fVar3 - (float)iVar1) - fVar4) /
		//          (*(float *)((long)param_1 + 0x1c) - *(float *)(param_1 + 3));
		// }
	}

	// RVA: 0x727E54
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$.ctor @ 0x727E54
		// // void DataTable___ctor (DataTable_o* __this, const MethodInfo* method);
		//
		// float FUN_00727e54(undefined8 *param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   float fVar3;
		//   float fVar4;
		//   undefined8 uStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   undefined8 uStack0000000000000010;
		//   undefined8 uStack0000000000000018;
		//
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000018 = 0;
		//   uStack0000000000000000 = 0;
		//   uStack0000000000000008 = 0;
		//   if (*(char *)(param_1 + 6) == '\0') {
		//     uStack0000000000000000 = *param_1;
		//     uStack0000000000000008 = param_1[1];
		//     fVar3 = (float)func_0x00ba33cc();
		//     lVar2 = param_1[4];
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = FUN_0071e644(lVar2);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3d98(lVar2,0);
		//   }
		//   else {
		//     uStack0000000000000010 = *param_1;
		//     uStack0000000000000018 = param_1[1];
		//     fVar3 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     lVar2 = param_1[4];
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = FUN_0071e644(lVar2);
		//     if (lVar2 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3d2c(lVar2,0);
		//   }
		//   fVar4 = (float)FUN_0072867c(param_1);
		//   return ((fVar3 - (float)iVar1) - fVar4) /
		//          (*(float *)((long)param_1 + 0x1c) - *(float *)(param_1 + 3));
		// }
	}

	// RVA: 0x727EC8
	public void .ctor(string content) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$.ctor @ 0x727EC8
		// // void DataTable___ctor (DataTable_o* __this, System_String_o* content, const MethodInfo* method);
		//
		// float FUN_00727ec8(void)
		//
		// {
		//   int iVar1;
		//   long unaff_x19;
		//   long lVar2;
		//   float fVar3;
		//   float fVar4;
		//
		//   fVar3 = (float)func_0x00ba33cc();
		//   lVar2 = *(long *)(unaff_x19 + 0x20);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = FUN_0071e644(lVar2);
		//   if (lVar2 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3d98(lVar2,0);
		//   fVar4 = (float)FUN_0072867c();
		//   return ((fVar3 - (float)iVar1) - fVar4) /
		//          (*(float *)(unaff_x19 + 0x1c) - *(float *)(unaff_x19 + 0x18));
		// }
	}

	// RVA: 0x727F7C
	public void Load(string content) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$Load @ 0x727F7C
		// // void DataTable__Load (DataTable_o* __this, System_String_o* content, const MethodInfo* method);
		//
		// undefined8 FUN_00727f7c(long *param_1)
		//
		// {
		//   if (((*(byte *)(*param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(*param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x7282C4
	public void Load(List<Dictionary<string, object>> Rows) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$Load @ 0x7282C4
		// // void DataTable__Load (DataTable_o* __this, System_Collections_Generic_List_Dictionary_string__object___o* Rows, const MethodInfo* method);
		//
		// undefined4 FUN_007282c4(void)
		//
		// {
		//   int iVar1;
		//   undefined8 *unaff_x19;
		//   float fVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s13;
		//   float unaff_s14;
		//   float fVar5;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   iVar1 = func_0x00ba3b7c();
		//   in_stack_00000028 = unaff_x19[1];
		//   in_stack_00000020 = *unaff_x19;
		//   uVar3 = func_0x00ba3290(&stack0x00000020,0);
		//   fVar5 = *(float *)((long)unaff_x19 + 0x14);
		//   fVar2 = (float)FUN_0072867c();
		//   in_stack_00000018 = unaff_x19[1];
		//   in_stack_00000010 = *unaff_x19;
		//   uVar4 = func_0x00ba33cc(&stack0x00000010,0);
		//   func_0x00ba323c(unaff_s8 * ((unaff_s9 + unaff_s14) - unaff_s13) + unaff_s10 + (float)iVar1,uVar3,
		//                   fVar2 - unaff_s8 * fVar5,uVar4);
		//   return 0;
		// }
	}

	// RVA: 0x728358
	public Dictionary<string, object> NewRow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$NewRow @ 0x728358
		// // System_Collections_Generic_Dictionary_string__object__o* DataTable__NewRow (DataTable_o* __this, const MethodInfo* method);
		//
		// void FUN_00728358(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x7283E8
	public void AddRow(Dictionary<string, object> row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$AddRow @ 0x7283E8
		// // void DataTable__AddRow (DataTable_o* __this, System_Collections_Generic_Dictionary_string__object__o* row, const MethodInfo* method);
		//
		// undefined4 FUN_007283e8(float param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   int iVar3;
		//   long lVar4;
		//   undefined8 *unaff_x19;
		//   long unaff_x20;
		//   float fVar5;
		//   float fVar6;
		//   float fVar7;
		//   float fVar8;
		//   float unaff_s8;
		//   float fVar9;
		//   float fVar10;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 in_stack_00000058;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_0071e644();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3b7c(lVar4,0);
		//   fVar5 = (float)FUN_00727ccc(*(undefined4 *)(unaff_x19 + 2));
		//   in_stack_00000058 = unaff_x19[1];
		//   in_stack_00000050 = *unaff_x19;
		//   fVar9 = *(float *)(unaff_x19 + 3);
		//   fVar6 = (float)func_0x00ba3290(&stack0x00000050,0);
		//   lVar4 = unaff_x19[4];
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_0071e644(lVar4);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = func_0x00ba3c54(lVar4,0);
		//   in_stack_00000048 = unaff_x19[1];
		//   in_stack_00000040 = *unaff_x19;
		//   fVar7 = (float)func_0x00ba33bc(&stack0x00000040,0);
		//   lVar4 = unaff_x19[4];
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_0071e644(lVar4);
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = func_0x00ba3d2c(lVar4,0);
		//   fVar10 = *(float *)((long)unaff_x19 + 0x14);
		//   fVar8 = (float)FUN_0072867c();
		//   func_0x00ba323c(param_1 + (float)iVar1,unaff_s8 * (fVar5 - fVar9) + fVar6 + (float)iVar2,
		//                   fVar7 - (float)iVar3,unaff_s8 * fVar10 + fVar8);
		//   return 0;
		// }
	}

	// RVA: 0x728458
	public void AddKeyRow(string key, object value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$AddKeyRow @ 0x728458
		// // void DataTable__AddKeyRow (DataTable_o* __this, System_String_o* key, Il2CppObject* value, const MethodInfo* method);
		//
		// undefined4 FUN_00728458(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined8 *unaff_x19;
		//   int unaff_w20;
		//   float fVar4;
		//   float fVar5;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   float unaff_s13;
		//   float fVar6;
		//   undefined8 in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		//   lVar3 = FUN_0071e644();
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3c54(lVar3,0);
		//   in_stack_00000048 = unaff_x19[1];
		//   in_stack_00000040 = *unaff_x19;
		//   fVar4 = (float)func_0x00ba33bc(&stack0x00000040,0);
		//   lVar3 = unaff_x19[4];
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = func_0x00ba3d2c(lVar3,0);
		//   fVar6 = *(float *)((long)unaff_x19 + 0x14);
		//   fVar5 = (float)FUN_0072867c();
		//   func_0x00ba323c(unaff_s9 + (float)unaff_w20,
		//                   unaff_s8 * (unaff_s10 - unaff_s13) + unaff_s11 + (float)iVar1,fVar4 - (float)iVar2
		//                   ,unaff_s8 * fVar6 + fVar5);
		//   return 0;
		// }
	}

	// RVA: 0x728574
	public void AddKeyRow(string key, object value1, object value2) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$AddKeyRow @ 0x728574
		// // void DataTable__AddKeyRow (DataTable_o* __this, System_String_o* key, Il2CppObject* value1, Il2CppObject* value2, const MethodInfo* method);
		//
		// undefined4 FUN_00728574(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   undefined8 *unaff_x19;
		//   int unaff_w20;
		//   long lVar3;
		//   float fVar4;
		//   float fVar5;
		//   float fVar6;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s13;
		//   float unaff_s14;
		//   float fVar7;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 uStack0000000000000020;
		//
		//   uStack0000000000000020 = param_1;
		//   fVar4 = (float)func_0x00ba3290();
		//   lVar3 = unaff_x19[4];
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar1 = func_0x00ba3c54(lVar3,0);
		//   in_stack_00000018 = unaff_x19[1];
		//   in_stack_00000010 = *unaff_x19;
		//   fVar5 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   lVar3 = unaff_x19[4];
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = func_0x00ba3d2c(lVar3,0);
		//   fVar7 = *(float *)((long)unaff_x19 + 0x14);
		//   fVar6 = (float)FUN_0072867c();
		//   func_0x00ba323c(unaff_s9 + (float)unaff_w20,
		//                   unaff_s8 * ((unaff_s10 + unaff_s14) - unaff_s13) + fVar4 + (float)iVar1,
		//                   fVar5 - (float)iVar2,fVar6 - unaff_s8 * fVar7);
		//   return 0;
		// }
	}

	// RVA: 0x7286C4
	public Dictionary<string, object> FindRecord(string key, object value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$FindRecord @ 0x7286C4
		// // System_Collections_Generic_Dictionary_string__object__o* DataTable__FindRecord (DataTable_o* __this, System_String_o* key, Il2CppObject* value, const MethodInfo* method);
		//
		// undefined1  [16] FUN_007286c4(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   code *pcVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined4 extraout_s0;
		//   undefined4 extraout_var;
		//   undefined8 extraout_var_00;
		//   float unaff_s8;
		//   undefined1 auVar5 [16];
		//
		//   if (unaff_s8 == 0.0) {
		//     lVar4 = FUN_0071e644();
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3d2c(lVar4,0);
		//     return ZEXT416((uint)(float)iVar1);
		//   }
		//   pcVar2 = pcRam00000000014c8f10;
		//   if ((pcRam00000000014c8f10 == (code *)0x0) &&
		//      (pcVar2 = (code *)FUN_00554b40("UnityEngine.GUIStyle::get_fixedWidth()"), pcVar2 == (code *)0x0
		//      )) {
		//     uVar3 = FUN_0051ff98("UnityEngine.GUIStyle::get_fixedWidth()");
		//     FUN_0051e99c(uVar3,0,0);
		//   }
		//   pcRam00000000014c8f10 = pcVar2;
		//                     /* WARNING: Could not recover jumptable at 0x0071798c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*pcRam00000000014c8f10)(param_1);
		//   auVar5._4_4_ = extraout_var;
		//   auVar5._0_4_ = extraout_s0;
		//   auVar5._8_8_ = extraout_var_00;
		//   return auVar5;
		// }
	}

	// RVA: 0x72887C
	public static Dictionary<string, object> MakeRow(string content) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$MakeRow @ 0x72887C
		// // System_Collections_Generic_Dictionary_string__object__o* DataTable__MakeRow (System_String_o* content, const MethodInfo* method);
		//
		// void FUN_0072887c(void)
		//
		// {
		//   undefined4 uVar1;
		//   ulong uVar2;
		//   undefined4 *unaff_x19;
		//
		//   FUN_0072c194();
		//   uVar2 = FUN_0072c250();
		//   if ((uVar2 & 1) == 0) {
		//     uVar1 = FUN_0072a3b8();
		//     *unaff_x19 = uVar1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x7288D0
	public static JSONNode MakeRowAsNode(string content) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTable$$MakeRowAsNode @ 0x7288D0
		// // SimpleJSON_JSONNode_o* DataTable__MakeRowAsNode (System_String_o* content, const MethodInfo* method);
		//
		// void FUN_007288d0(long param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   float *pfVar4;
		//   undefined4 uVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   ulong uVar11;
		//   undefined4 uVar12;
		//   float fVar13;
		//   undefined4 uVar14;
		//   float fVar15;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined8 uStack0000000000000020;
		//   undefined8 uStack0000000000000028;
		//   float fStack0000000000000030;
		//   float fStack0000000000000034;
		//   undefined8 uStack0000000000000038;
		//   undefined8 uStack0000000000000040;
		//   undefined8 in_stack_00000048;
		//   undefined8 in_stack_00000050;
		//   undefined8 uStack0000000000000058;
		//   undefined8 uStack0000000000000060;
		//   ulong in_stack_00000068;
		//
		//   uStack0000000000000038 = 0;
		//   uStack0000000000000040 = 0;
		//   uStack0000000000000028 = 0;
		//   _fStack0000000000000030 = 0;
		//   uStack0000000000000018 = 0;
		//   uStack000000000000001c = 0;
		//   uStack0000000000000020 = 0;
		//   uStack0000000000000010 = 0;
		//   uStack0000000000000014 = 0;
		//   uStack0000000000000060 = *(undefined8 *)(param_1 + 0x48);
		//   uStack0000000000000058 = *(undefined8 *)(param_1 + 0x40);
		//   uVar5 = *(undefined4 *)(param_1 + 0x50);
		//   lVar3 = *(long *)(param_1 + 0x20);
		//   uVar8 = func_0x00ba33bc(&stack0x00000058,0);
		//   in_stack_00000050 = *(undefined8 *)(param_1 + 0x48);
		//   in_stack_00000048 = *(undefined8 *)(param_1 + 0x40);
		//   uVar9 = func_0x00ba33cc(&stack0x00000048,0);
		//   func_0x00ba323c(0,0,uVar8,uVar9);
		//   uVar8 = *(undefined8 *)(param_1 + 0x38);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar12 = 0;
		//   uVar5 = FUN_007245b0(0,0,0,0,lVar3,uVar8,uVar5);
		//   lVar3 = *(long *)(param_1 + 0x20);
		//   *(undefined4 *)(param_1 + 0x5c) = uVar5;
		//   *(undefined4 *)(param_1 + 0x60) = uVar12;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   uVar10 = *(undefined4 *)(param_1 + 0x40);
		//   uVar5 = *(undefined4 *)(param_1 + 0x44);
		//   uVar12 = *(undefined4 *)(param_1 + 0x48);
		//   uVar14 = *(undefined4 *)(param_1 + 0x4c);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar10 = func_0x00ba3e04(uVar10,lVar3,0);
		//   uStack0000000000000038 = CONCAT44(uVar5,uVar10);
		//   uStack0000000000000040 = CONCAT44(uVar14,uVar12);
		//   lVar3 = *(long *)(param_1 + 0x20);
		//   uVar8 = *(undefined8 *)(param_1 + 0x38);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   in_stack_00000068 = 0;
		//   FUN_0072477c(lVar3,uVar8,&stack0x00000068);
		//   uStack0000000000000028 = *(undefined8 *)(param_1 + 0x48);
		//   uStack0000000000000020 = *(undefined8 *)(param_1 + 0x40);
		//   uVar11 = in_stack_00000068 & 0xffffffff;
		//   lVar3 = *(long *)(param_1 + 0x20);
		//   uVar8 = *(undefined8 *)(param_1 + 0x38);
		//   uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = FUN_007248bc(uVar9,lVar3,uVar8);
		//   FUN_0074cc70(uVar11,uVar8,&stack0x00000030,0);
		//   uStack0000000000000010 = *(undefined4 *)(param_1 + 0x40);
		//   uStack000000000000001c = *(undefined4 *)(param_1 + 0x4c);
		//   fVar13 = fStack0000000000000030;
		//   uStack0000000000000014 = (undefined4)*(undefined8 *)(param_1 + 0x44);
		//   uStack0000000000000018 = (undefined4)((ulong)*(undefined8 *)(param_1 + 0x44) >> 0x20);
		//   fVar6 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   if (fVar6 <= fVar13) {
		//     if (*(char *)(param_1 + 0x58) != '\0') {
		//       fVar7 = *(float *)(param_1 + 0x5c);
		//       fVar6 = *(float *)(param_1 + 0x2c);
		//       fVar13 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//       fVar7 = fVar7 + 1.0;
		//       fVar6 = fVar6 + fVar13;
		//       if (fVar7 == fVar6 || fVar7 < fVar6 != (NAN(fVar7) || NAN(fVar6))) {
		//         fVar13 = *(float *)(param_1 + 0x2c);
		//       }
		//       else {
		//         fVar13 = *(float *)(param_1 + 0x5c);
		//         fVar6 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//         fVar13 = fVar13 - fVar6;
		//         *(float *)(param_1 + 0x2c) = fVar13;
		//       }
		//       lVar3 = *(long *)(param_1 + 0x20);
		//       fVar6 = *(float *)(param_1 + 0x5c);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3b7c(lVar3,0);
		//       if (fVar6 < fVar13 + (float)iVar1) {
		//         lVar3 = *(long *)(param_1 + 0x20);
		//         fVar13 = *(float *)(param_1 + 0x5c);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = FUN_0071e644(lVar3);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar1 = func_0x00ba3b7c(lVar3,0);
		//         *(float *)(param_1 + 0x2c) = fVar13 - (float)iVar1;
		//       }
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(param_1 + 0x2c) = 0;
		//   }
		//   fVar13 = fStack0000000000000034;
		//   fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//   if (fVar13 < fVar6) {
		//     *(undefined4 *)(param_1 + 0x30) = 0;
		//     fVar13 = 0.0;
		//     goto code_r0x00728e34;
		//   }
		//   if (*(char *)(param_1 + 0x58) == '\0') {
		// code_r0x00728cfc:
		//     fVar13 = *(float *)(param_1 + 0x30);
		//   }
		//   else {
		//     lVar3 = *(long *)(param_1 + 0x20);
		//     fVar13 = *(float *)(param_1 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar6 = (float)FUN_00724e5c(lVar3);
		//     pfVar4 = (float *)(param_1 + 0x30);
		//     fVar15 = *pfVar4;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(param_1 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar13 = fVar13 + fVar6;
		//     fVar6 = fVar15 + fVar7 + (float)iVar1;
		//     if (fVar13 == fVar6 || fVar13 < fVar6 != (NAN(fVar13) || NAN(fVar6))) {
		//       fVar13 = *pfVar4;
		//     }
		//     else {
		//       fVar7 = *(float *)(param_1 + 0x60);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(param_1 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(param_1 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar13 = (float)FUN_00724e5c(lVar3);
		//       fVar13 = ((fVar7 - fVar6) - (float)iVar1) + fVar13;
		//       *pfVar4 = fVar13;
		//     }
		//     lVar3 = *(long *)(param_1 + 0x20);
		//     fVar6 = *(float *)(param_1 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     if (fVar13 + (float)iVar1 <= fVar6) goto code_r0x00728cfc;
		//     lVar3 = *(long *)(param_1 + 0x20);
		//     fVar13 = *(float *)(param_1 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar13 = fVar13 - (float)iVar1;
		//     *pfVar4 = fVar13;
		//   }
		//   if (fVar13 != 0.0 && fVar13 < 0.0 == NAN(fVar13)) {
		//     fVar6 = fStack0000000000000034;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(param_1 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(param_1 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar7 + (float)iVar1 + (float)iVar2 <= fVar6 - fVar13) {
		//       fVar13 = *(float *)(param_1 + 0x30);
		//     }
		//     else {
		//       fVar13 = fStack0000000000000034;
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(param_1 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(param_1 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar13 = ((fVar13 - fVar6) - (float)iVar1) - (float)iVar2;
		//       *(float *)(param_1 + 0x30) = fVar13;
		//     }
		//   }
		// code_r0x00728e34:
		//   *(float *)(param_1 + 0x30) = fVar13;
		//   *(undefined1 *)(param_1 + 0x58) = 0;
		//   return;
		// }
	}
}
