// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3921 | Namespace: (global) | Type: Menu_Ana
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Ana : BaseGUIMenu
{
	// Fields
	public static Menu_Ana current; // 0x0
	public BitControl btn_new; // 0x50
	public GridController grid; // 0x58
	public BitGroup[] rowTemplates; // 0x60
	private int _menuId; // 0x68
	private List<GameData[]> _leagueGames; // 0x70
	private List<GameData[]> _cupGames; // 0x78
	private GameData _selGame; // 0x80

	// Methods

	// RVA: 0x534910
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$OnAwake @ 0x534910
		// // void Menu_Ana__OnAwake (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00534910(uint param_1,uint param_2,uint param_3,uint param_4,uint param_5,int param_6,
		//                  int param_7,uint param_8,undefined8 param_9,undefined8 param_10,undefined8 param_11
		//                  ,undefined8 param_12,undefined8 param_13,undefined8 param_14,undefined8 param_15,
		//                  undefined8 param_16,undefined8 param_17,undefined8 param_18,undefined8 param_19,
		//                  undefined8 param_20,undefined8 param_21,undefined8 param_22,undefined8 param_23,
		//                  int param_24)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   int iVar8;
		//   int iVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   uint uVar16;
		//   uint uVar17;
		//   uint uVar18;
		//   uint uVar19;
		//   uint uVar20;
		//   int in_w8;
		//   int in_w9;
		//   uint in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   uint in_w15;
		//   uint in_w16;
		//   uint in_w17;
		//   uint in_w18;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   uint unaff_w21;
		//   int unaff_w22;
		//   uint unaff_w23;
		//   int unaff_w24;
		//   int unaff_w25;
		//   int unaff_w26;
		//   int unaff_w27;
		//   int unaff_w28;
		//   int *unaff_x29;
		//   uint unaff_w30;
		//   int in_stack_000000d8;
		//
		//   uVar10 = in_w10 >> 2 | in_w10 << 0x1e;
		//   uVar1 = in_w9 + unaff_w28 + param_7;
		//   uVar11 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = unaff_w26 + in_w8 + (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar12 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = in_w12 + (uVar10 ^ (in_w11 >> 2 | in_w11 << 0x1e) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar13 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = unaff_w25 + (uVar11 ^ (in_w10 >> 2 | in_w10 << 0x1e) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar14 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = unaff_w27 + uVar10 + (uVar12 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar10 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = param_24 + uVar11 + (uVar13 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar11 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = param_23._4_4_ + uVar12 + (uVar14 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar12 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (int)param_23 + uVar13 + (uVar10 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar13 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = param_22._4_4_ + uVar14 + (uVar11 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar14 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (int)param_22 + uVar10 + (uVar12 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar10 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = param_21._4_4_ + uVar11 + (uVar13 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar11 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (int)param_21 + uVar12 + (uVar14 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar1 = param_20._4_4_ + uVar13 + (uVar10 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar2 = (int)param_20 + uVar14 + (uVar11 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   iVar5 = param_19._4_4_ + uVar10 +
		//           ((uVar1 | uVar4 >> 2 | uVar4 * 0x40000000) & (uVar3 >> 2 | uVar3 * 0x40000000) |
		//           uVar1 & (uVar4 >> 2 | uVar4 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar3 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = (int)param_19 + uVar11 +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (uVar4 >> 2 | uVar4 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = param_18._4_4_ + (uVar4 >> 2 | uVar4 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | uVar2 * 0x40000000) & (uVar1 >> 2 | uVar1 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | uVar2 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar4 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = (int)param_18 + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           ((uVar10 | uVar3 >> 2 | iVar5 * 0x40000000) & (uVar2 >> 2 | uVar2 * 0x40000000) |
		//           uVar10 & (uVar3 >> 2 | iVar5 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar1 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = param_17._4_4_ + (uVar2 >> 2 | uVar2 * 0x40000000) +
		//           ((uVar4 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar3 >> 2 | iVar5 * 0x40000000) |
		//           uVar4 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar2 = iVar9 + 0x8f1bbcdc;
		//   iVar5 = (int)param_17 + (uVar3 >> 2 | iVar5 * 0x40000000) +
		//           ((uVar1 | uVar4 >> 2 | iVar7 * 0x40000000) & (uVar10 >> 2 | iVar6 * 0x40000000) |
		//           uVar1 & (uVar4 >> 2 | iVar7 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar3 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = param_16._4_4_ + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | iVar8 * 0x40000000) & (uVar4 >> 2 | iVar7 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | iVar8 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = (int)param_16 + (uVar4 >> 2 | iVar7 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | iVar9 * 0x40000000) & (uVar1 >> 2 | iVar8 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | iVar9 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar4 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = param_15._4_4_ + (uVar1 >> 2 | iVar8 * 0x40000000) +
		//           ((uVar10 | uVar3 >> 2 | iVar5 * 0x40000000) & (uVar2 >> 2 | iVar9 * 0x40000000) |
		//           uVar10 & (uVar3 >> 2 | iVar5 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar11 = unaff_w19 >> 0x1f | unaff_w19 << 1;
		//   uVar1 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = (int)param_15 + (uVar2 >> 2 | iVar9 * 0x40000000) +
		//           ((uVar4 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar3 >> 2 | iVar5 * 0x40000000) |
		//           uVar4 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar2 = iVar9 + 0x8f1bbcdc;
		//   iVar5 = param_14._4_4_ + (uVar3 >> 2 | iVar5 * 0x40000000) +
		//           ((uVar1 | uVar4 >> 2 | iVar7 * 0x40000000) & (uVar10 >> 2 | iVar6 * 0x40000000) |
		//           uVar1 & (uVar4 >> 2 | iVar7 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar3 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = (int)param_14 + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | iVar8 * 0x40000000) & (uVar4 >> 2 | iVar7 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | iVar8 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = uVar11 + (uVar4 >> 2 | iVar7 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | iVar9 * 0x40000000) & (uVar1 >> 2 | iVar8 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | iVar9 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar4 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = param_13._4_4_ + (uVar1 >> 2 | iVar8 * 0x40000000) +
		//           ((uVar10 | uVar3 >> 2 | iVar5 * 0x40000000) & (uVar2 >> 2 | iVar9 * 0x40000000) |
		//           uVar10 & (uVar3 >> 2 | iVar5 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar1 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = (int)param_13 + (uVar2 >> 2 | iVar9 * 0x40000000) +
		//           ((uVar4 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar3 >> 2 | iVar5 * 0x40000000) |
		//           uVar4 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar12 = in_w16 >> 0x1f | in_w16 << 1;
		//   uVar2 = iVar9 + 0x8f1bbcdc;
		//   iVar5 = param_6 + (uVar3 >> 2 | iVar5 * 0x40000000) +
		//           ((uVar1 | uVar4 >> 2 | iVar7 * 0x40000000) & (uVar10 >> 2 | iVar6 * 0x40000000) |
		//           uVar1 & (uVar4 >> 2 | iVar7 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar3 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = param_12._4_4_ + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | iVar8 * 0x40000000) & (uVar4 >> 2 | iVar7 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | iVar8 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = unaff_w24 + (uVar4 >> 2 | iVar7 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | iVar9 * 0x40000000) & (uVar1 >> 2 | iVar8 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | iVar9 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar13 = in_w14 >> 0x1f | in_w14 << 1;
		//   uVar4 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = uVar12 + (uVar1 >> 2 | iVar8 * 0x40000000) +
		//           ((uVar10 | uVar3 >> 2 | iVar5 * 0x40000000) & (uVar2 >> 2 | iVar9 * 0x40000000) |
		//           uVar10 & (uVar3 >> 2 | iVar5 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar14 = uVar4 >> 2 | iVar7 * 0x40000000;
		//   uVar1 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = unaff_w22 + (uVar2 >> 2 | iVar9 * 0x40000000) +
		//           ((uVar4 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar3 >> 2 | iVar5 * 0x40000000) |
		//           uVar4 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar11 = uVar11 ^ (unaff_w30 >> 0x1f | unaff_w30 << 1) ^ (in_w16 >> 0x1f | in_w16 << 1) ^
		//            (in_w13 >> 0x1f | in_w13 << 1);
		//   uVar2 = iVar9 + 0x8f1bbcdc;
		//   uVar15 = uVar1 >> 2 | iVar8 * 0x40000000;
		//   uVar16 = in_w13 >> 0x1f | in_w13 << 1;
		//   uVar17 = param_5 >> 0x1f | param_5 << 1;
		//   uVar18 = uVar2 >> 2 | iVar9 * 0x40000000;
		//   uVar3 = in_w15 + (uVar3 >> 2 | iVar5 * 0x40000000) +
		//           (uVar14 ^ (uVar10 >> 2 | iVar6 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar19 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = uVar13 + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           (uVar15 ^ (uVar4 >> 2 | iVar7 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar10 = unaff_w23 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar11 >> 0x1f | uVar11 << 1);
		//   uVar20 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = unaff_w20 + uVar14 + (uVar18 ^ (uVar1 >> 2 | iVar8 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + 0xca62c1d6;
		//   uVar14 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = uVar16 + uVar15 + (uVar19 ^ (uVar2 >> 2 | iVar9 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + 0xca62c1d6;
		//   uVar15 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = uVar17 + uVar18 + (uVar20 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + 0xca62c1d6;
		//   uVar18 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = param_11._4_4_ + uVar19 + (uVar14 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + 0xca62c1d6;
		//   uVar19 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar11 >> 0x1f | uVar11 << 1) + uVar20 +
		//           (uVar15 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar20 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (in_w17 >> 0x1f | in_w17 << 1) + uVar14 +
		//           (uVar18 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar12 = uVar12 ^ (param_8 >> 0x1f | param_8 << 1) ^ (param_5 >> 0x1f | param_5 << 1) ^
		//            (uVar10 >> 0x1f | uVar10 << 1);
		//   uVar13 = uVar13 ^ (param_2 >> 0x1f | param_2 << 1) ^ (in_w17 >> 0x1f | in_w17 << 1) ^
		//            (uVar12 >> 0x1f | uVar12 << 1);
		//   uVar14 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (in_w18 >> 0x1f | in_w18 << 1) + uVar15 +
		//           (uVar19 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar15 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (uVar10 >> 0x1f | uVar10 << 1) + uVar18 +
		//           (uVar20 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar11 = in_w15 ^ (in_w16 >> 0x1f | in_w16 << 1) ^ (uVar11 >> 0x1f | uVar11 << 1) ^
		//            (param_4 >> 0x1f | param_4 << 1);
		//   uVar10 = uVar16 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar10 >> 0x1f | uVar10 << 1) ^
		//            (uVar11 >> 0x1f | uVar11 << 1);
		//   uVar16 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (param_3 >> 0x1f | param_3 << 1) + uVar19 +
		//           (uVar14 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar18 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (param_4 >> 0x1f | param_4 << 1) + uVar20 +
		//           (uVar15 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar19 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (uVar12 >> 0x1f | uVar12 << 1) + uVar14 +
		//           (uVar16 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar14 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = ((uint)param_12 >> 0x1f | (uint)param_12 << 1) + uVar15 +
		//           (uVar18 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar12 = uVar17 ^ (param_1 >> 0x1f | param_1 << 1) ^ (param_3 >> 0x1f | param_3 << 1) ^
		//            (uVar13 >> 0x1f | uVar13 << 1);
		//   uVar15 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar11 >> 0x1f | uVar11 << 1) + uVar16 +
		//           (uVar19 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar11 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar13 >> 0x1f | uVar13 << 1) + uVar18 +
		//           (uVar14 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar13 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (unaff_w21 >> 0x1f | unaff_w21 << 1) + uVar19 +
		//           (uVar15 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar16 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (uVar10 >> 0x1f | uVar10 << 1) + uVar14 +
		//           (uVar11 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   unaff_x29[3] = uVar16 + unaff_x29[3];
		//   unaff_x29[4] = uVar13 + unaff_x29[4];
		//   uVar1 = (uVar12 >> 0x1f | uVar12 << 1) + uVar15 +
		//           (uVar13 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   unaff_x29[2] = (uVar4 >> 2 | uVar4 * 0x40000000) + unaff_x29[2];
		//   *unaff_x29 = in_stack_000000d8 + uVar11 + (uVar16 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//                (uVar1 >> 0x1b | uVar1 * 0x20) + -0x359d3e2a;
		//   unaff_x29[1] = uVar1 + unaff_x29[1];
		//   return;
		// }
	}

	// RVA: 0x534978
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$OnStart @ 0x534978
		// // void Menu_Ana__OnStart (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00534978(uint param_1,uint param_2,uint param_3,uint param_4,uint param_5,int param_6,
		//                  int param_7,uint param_8,undefined8 param_9,undefined8 param_10,undefined8 param_11
		//                  ,undefined8 param_12,undefined8 param_13,undefined8 param_14,undefined8 param_15,
		//                  undefined8 param_16,undefined8 param_17,undefined8 param_18,undefined8 param_19,
		//                  undefined8 param_20,undefined8 param_21,undefined8 param_22)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   int iVar5;
		//   int iVar6;
		//   int iVar7;
		//   int iVar8;
		//   int iVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   uint uVar16;
		//   uint uVar17;
		//   uint uVar18;
		//   uint uVar19;
		//   uint uVar20;
		//   uint in_w8;
		//   int in_w9;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   uint in_w15;
		//   uint in_w16;
		//   uint in_w17;
		//   uint in_w18;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   uint unaff_w21;
		//   int unaff_w22;
		//   uint unaff_w23;
		//   int unaff_w24;
		//   int unaff_w25;
		//   int unaff_w26;
		//   int unaff_w27;
		//   int *unaff_x29;
		//   uint unaff_w30;
		//   int in_stack_000000d8;
		//
		//   uVar10 = in_w11 >> 2 | in_w11 << 0x1e;
		//   uVar1 = in_w10 + (in_w11 >> 0x1b | in_w11 << 5) + param_7;
		//   uVar11 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = unaff_w26 + in_w9 + (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar12 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = in_w12 + (uVar10 ^ (in_w8 >> 2 | in_w8 << 0x1e) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20)
		//           + param_7;
		//   uVar13 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = unaff_w25 + (uVar11 ^ (in_w11 >> 2 | in_w11 << 0x1e) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar14 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = unaff_w27 + uVar10 + (uVar12 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar10 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = param_22._4_4_ + uVar11 + (uVar13 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar11 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (int)param_22 + uVar12 + (uVar14 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar12 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = param_21._4_4_ + uVar13 + (uVar10 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar13 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (int)param_21 + uVar14 + (uVar11 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar2 = param_20._4_4_ + uVar10 + (uVar12 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar3 = (int)param_20 + uVar11 + (uVar13 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   iVar5 = param_19._4_4_ + uVar12 +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (uVar4 >> 2 | uVar4 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar4 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = (int)param_19 + uVar13 +
		//           ((uVar3 | uVar2 >> 2 | uVar2 * 0x40000000) & (uVar1 >> 2 | uVar1 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | uVar2 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = param_18._4_4_ + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | uVar3 * 0x40000000) & (uVar2 >> 2 | uVar2 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | uVar3 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar1 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = (int)param_18 + (uVar2 >> 2 | uVar2 * 0x40000000) +
		//           ((uVar10 | uVar4 >> 2 | iVar5 * 0x40000000) & (uVar3 >> 2 | uVar3 * 0x40000000) |
		//           uVar10 & (uVar4 >> 2 | iVar5 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar2 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = param_17._4_4_ + (uVar3 >> 2 | uVar3 * 0x40000000) +
		//           ((uVar1 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar4 >> 2 | iVar5 * 0x40000000) |
		//           uVar1 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar3 = iVar9 + 0x8f1bbcdc;
		//   iVar5 = (int)param_17 + (uVar4 >> 2 | iVar5 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | iVar7 * 0x40000000) & (uVar10 >> 2 | iVar6 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | iVar7 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar4 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = param_16._4_4_ + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | iVar8 * 0x40000000) & (uVar1 >> 2 | iVar7 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | iVar8 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = (int)param_16 + (uVar1 >> 2 | iVar7 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | iVar9 * 0x40000000) & (uVar2 >> 2 | iVar8 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | iVar9 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar1 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = param_15._4_4_ + (uVar2 >> 2 | iVar8 * 0x40000000) +
		//           ((uVar10 | uVar4 >> 2 | iVar5 * 0x40000000) & (uVar3 >> 2 | iVar9 * 0x40000000) |
		//           uVar10 & (uVar4 >> 2 | iVar5 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar11 = unaff_w19 >> 0x1f | unaff_w19 << 1;
		//   uVar2 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = (int)param_15 + (uVar3 >> 2 | iVar9 * 0x40000000) +
		//           ((uVar1 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar4 >> 2 | iVar5 * 0x40000000) |
		//           uVar1 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar3 = iVar9 + 0x8f1bbcdc;
		//   iVar5 = param_14._4_4_ + (uVar4 >> 2 | iVar5 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | iVar7 * 0x40000000) & (uVar10 >> 2 | iVar6 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | iVar7 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar4 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = (int)param_14 + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | iVar8 * 0x40000000) & (uVar1 >> 2 | iVar7 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | iVar8 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = uVar11 + (uVar1 >> 2 | iVar7 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | iVar9 * 0x40000000) & (uVar2 >> 2 | iVar8 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | iVar9 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar1 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = param_13._4_4_ + (uVar2 >> 2 | iVar8 * 0x40000000) +
		//           ((uVar10 | uVar4 >> 2 | iVar5 * 0x40000000) & (uVar3 >> 2 | iVar9 * 0x40000000) |
		//           uVar10 & (uVar4 >> 2 | iVar5 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar2 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = (int)param_13 + (uVar3 >> 2 | iVar9 * 0x40000000) +
		//           ((uVar1 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar4 >> 2 | iVar5 * 0x40000000) |
		//           uVar1 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar12 = in_w16 >> 0x1f | in_w16 << 1;
		//   uVar3 = iVar9 + 0x8f1bbcdc;
		//   iVar5 = param_6 + (uVar4 >> 2 | iVar5 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | iVar7 * 0x40000000) & (uVar10 >> 2 | iVar6 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | iVar7 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20);
		//   uVar4 = iVar5 + 0x8f1bbcdc;
		//   iVar6 = param_12._4_4_ + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | iVar8 * 0x40000000) & (uVar1 >> 2 | iVar7 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | iVar8 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20);
		//   uVar10 = iVar6 + 0x8f1bbcdc;
		//   iVar7 = unaff_w24 + (uVar1 >> 2 | iVar7 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | iVar9 * 0x40000000) & (uVar2 >> 2 | iVar8 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | iVar9 * 0x40000000)) + (uVar10 >> 0x1b | uVar10 * 0x20);
		//   uVar13 = in_w14 >> 0x1f | in_w14 << 1;
		//   uVar1 = iVar7 + 0x8f1bbcdc;
		//   iVar8 = uVar12 + (uVar2 >> 2 | iVar8 * 0x40000000) +
		//           ((uVar10 | uVar4 >> 2 | iVar5 * 0x40000000) & (uVar3 >> 2 | iVar9 * 0x40000000) |
		//           uVar10 & (uVar4 >> 2 | iVar5 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20);
		//   uVar14 = uVar1 >> 2 | iVar7 * 0x40000000;
		//   uVar2 = iVar8 + 0x8f1bbcdc;
		//   iVar9 = unaff_w22 + (uVar3 >> 2 | iVar9 * 0x40000000) +
		//           ((uVar1 | uVar10 >> 2 | iVar6 * 0x40000000) & (uVar4 >> 2 | iVar5 * 0x40000000) |
		//           uVar1 & (uVar10 >> 2 | iVar6 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20);
		//   uVar11 = uVar11 ^ (unaff_w30 >> 0x1f | unaff_w30 << 1) ^ (in_w16 >> 0x1f | in_w16 << 1) ^
		//            (in_w13 >> 0x1f | in_w13 << 1);
		//   uVar3 = iVar9 + 0x8f1bbcdc;
		//   uVar15 = uVar2 >> 2 | iVar8 * 0x40000000;
		//   uVar16 = in_w13 >> 0x1f | in_w13 << 1;
		//   uVar17 = param_5 >> 0x1f | param_5 << 1;
		//   uVar18 = uVar3 >> 2 | iVar9 * 0x40000000;
		//   uVar4 = in_w15 + (uVar4 >> 2 | iVar5 * 0x40000000) +
		//           (uVar14 ^ (uVar10 >> 2 | iVar6 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar19 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = uVar13 + (uVar10 >> 2 | iVar6 * 0x40000000) +
		//           (uVar15 ^ (uVar1 >> 2 | iVar7 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar10 = unaff_w23 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar11 >> 0x1f | uVar11 << 1);
		//   uVar20 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = unaff_w20 + uVar14 + (uVar18 ^ (uVar2 >> 2 | iVar8 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + 0xca62c1d6;
		//   uVar14 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = uVar16 + uVar15 + (uVar19 ^ (uVar3 >> 2 | iVar9 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + 0xca62c1d6;
		//   uVar15 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = uVar17 + uVar18 + (uVar20 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + 0xca62c1d6;
		//   uVar18 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = param_11._4_4_ + uVar19 + (uVar14 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + 0xca62c1d6;
		//   uVar19 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar11 >> 0x1f | uVar11 << 1) + uVar20 +
		//           (uVar15 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar20 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (in_w17 >> 0x1f | in_w17 << 1) + uVar14 +
		//           (uVar18 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar12 = uVar12 ^ (param_8 >> 0x1f | param_8 << 1) ^ (param_5 >> 0x1f | param_5 << 1) ^
		//            (uVar10 >> 0x1f | uVar10 << 1);
		//   uVar13 = uVar13 ^ (param_2 >> 0x1f | param_2 << 1) ^ (in_w17 >> 0x1f | in_w17 << 1) ^
		//            (uVar12 >> 0x1f | uVar12 << 1);
		//   uVar14 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (in_w18 >> 0x1f | in_w18 << 1) + uVar15 +
		//           (uVar19 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar15 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar10 >> 0x1f | uVar10 << 1) + uVar18 +
		//           (uVar20 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar11 = in_w15 ^ (in_w16 >> 0x1f | in_w16 << 1) ^ (uVar11 >> 0x1f | uVar11 << 1) ^
		//            (param_4 >> 0x1f | param_4 << 1);
		//   uVar10 = uVar16 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar10 >> 0x1f | uVar10 << 1) ^
		//            (uVar11 >> 0x1f | uVar11 << 1);
		//   uVar16 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (param_3 >> 0x1f | param_3 << 1) + uVar19 +
		//           (uVar14 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar18 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (param_4 >> 0x1f | param_4 << 1) + uVar20 +
		//           (uVar15 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar19 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (uVar12 >> 0x1f | uVar12 << 1) + uVar14 +
		//           (uVar16 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar14 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = ((uint)param_12 >> 0x1f | (uint)param_12 << 1) + uVar15 +
		//           (uVar18 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar12 = uVar17 ^ (param_1 >> 0x1f | param_1 << 1) ^ (param_3 >> 0x1f | param_3 << 1) ^
		//            (uVar13 >> 0x1f | uVar13 << 1);
		//   uVar15 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar11 >> 0x1f | uVar11 << 1) + uVar16 +
		//           (uVar19 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar11 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (uVar13 >> 0x1f | uVar13 << 1) + uVar18 +
		//           (uVar14 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar13 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (unaff_w21 >> 0x1f | unaff_w21 << 1) + uVar19 +
		//           (uVar15 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar16 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar10 >> 0x1f | uVar10 << 1) + uVar14 +
		//           (uVar11 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   unaff_x29[3] = uVar16 + unaff_x29[3];
		//   unaff_x29[4] = uVar13 + unaff_x29[4];
		//   uVar2 = (uVar12 >> 0x1f | uVar12 << 1) + uVar15 +
		//           (uVar13 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   unaff_x29[2] = (uVar1 >> 2 | uVar1 * 0x40000000) + unaff_x29[2];
		//   *unaff_x29 = in_stack_000000d8 + uVar11 + (uVar16 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//                (uVar2 >> 0x1b | uVar2 * 0x20) + -0x359d3e2a;
		//   unaff_x29[1] = uVar2 + unaff_x29[1];
		//   return;
		// }
	}

	// RVA: 0x534C28
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$OnShow @ 0x534C28
		// // void Menu_Ana__OnShow (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00534c28(uint param_1,uint param_2,uint param_3,uint param_4,uint param_5,int param_6,
		//                  int param_7,uint param_8,undefined8 param_9,undefined8 param_10,undefined8 param_11
		//                  ,undefined8 param_12,undefined8 param_13,int param_14)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   uint uVar16;
		//   uint in_w8;
		//   int in_w9;
		//   uint in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   uint in_w15;
		//   uint in_w16;
		//   uint in_w17;
		//   uint in_w18;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   uint unaff_w21;
		//   int unaff_w22;
		//   uint unaff_w23;
		//   int unaff_w24;
		//   int unaff_w25;
		//   int unaff_w26;
		//   int unaff_w27;
		//   int *unaff_x29;
		//   uint unaff_w30;
		//   int in_stack_000000d8;
		//
		//   uVar1 = in_w9 + param_7;
		//   uVar2 = unaff_w27 + (in_w8 | in_w10 & (in_w11 >> 2 | in_w11 << 0x1e)) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar7 = unaff_w19 >> 0x1f | unaff_w19 << 1;
		//   uVar3 = in_w12 + ((uVar1 | in_w10 >> 2 | in_w10 << 0x1e) & (in_w11 >> 2 | in_w11 << 0x1e) |
		//                    uVar1 & (in_w10 >> 2 | in_w10 << 0x1e)) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           param_7;
		//   uVar4 = unaff_w25 +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (in_w10 >> 2 | in_w10 << 0x1e) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar5 = unaff_w26 +
		//           ((uVar3 | uVar2 >> 2 | uVar2 * 0x40000000) & (uVar1 >> 2 | uVar1 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | uVar2 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar1 = param_14 + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | uVar3 * 0x40000000) & (uVar2 >> 2 | uVar2 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | uVar3 * 0x40000000)) + (uVar5 >> 0x1b | uVar5 * 0x20) + param_7;
		//   uVar2 = uVar7 + (uVar2 >> 2 | uVar2 * 0x40000000) +
		//           ((uVar5 | uVar4 >> 2 | uVar4 * 0x40000000) & (uVar3 >> 2 | uVar3 * 0x40000000) |
		//           uVar5 & (uVar4 >> 2 | uVar4 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar3 = param_13._4_4_ + (uVar3 >> 2 | uVar3 * 0x40000000) +
		//           ((uVar1 | uVar5 >> 2 | uVar5 * 0x40000000) & (uVar4 >> 2 | uVar4 * 0x40000000) |
		//           uVar1 & (uVar5 >> 2 | uVar5 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar8 = in_w16 >> 0x1f | in_w16 << 1;
		//   uVar4 = (int)param_13 + (uVar4 >> 2 | uVar4 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (uVar5 >> 2 | uVar5 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar5 = param_6 + (uVar5 >> 2 | uVar5 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | uVar2 * 0x40000000) & (uVar1 >> 2 | uVar1 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | uVar2 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar1 = param_12._4_4_ + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | uVar3 * 0x40000000) & (uVar2 >> 2 | uVar2 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | uVar3 * 0x40000000)) + (uVar5 >> 0x1b | uVar5 * 0x20) + param_7;
		//   uVar9 = in_w14 >> 0x1f | in_w14 << 1;
		//   uVar2 = unaff_w24 + (uVar2 >> 2 | uVar2 * 0x40000000) +
		//           ((uVar5 | uVar4 >> 2 | uVar4 * 0x40000000) & (uVar3 >> 2 | uVar3 * 0x40000000) |
		//           uVar5 & (uVar4 >> 2 | uVar4 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar10 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = uVar8 + (uVar3 >> 2 | uVar3 * 0x40000000) +
		//           ((uVar1 | uVar5 >> 2 | uVar5 * 0x40000000) & (uVar4 >> 2 | uVar4 * 0x40000000) |
		//           uVar1 & (uVar5 >> 2 | uVar5 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar7 = uVar7 ^ (unaff_w30 >> 0x1f | unaff_w30 << 1) ^ (in_w16 >> 0x1f | in_w16 << 1) ^
		//           (in_w13 >> 0x1f | in_w13 << 1);
		//   uVar4 = unaff_w22 + (uVar4 >> 2 | uVar4 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (uVar5 >> 2 | uVar5 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar11 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar12 = in_w13 >> 0x1f | in_w13 << 1;
		//   uVar13 = param_5 >> 0x1f | param_5 << 1;
		//   uVar14 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar5 = in_w15 + (uVar5 >> 2 | uVar5 * 0x40000000) +
		//           (uVar10 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar15 = uVar5 >> 2 | uVar5 * 0x40000000;
		//   uVar1 = uVar9 + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           (uVar11 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar5 >> 0x1b | uVar5 * 0x20) +
		//           0xca62c1d6;
		//   uVar6 = unaff_w23 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar7 >> 0x1f | uVar7 << 1);
		//   uVar16 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = unaff_w20 + uVar10 + (uVar14 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar5) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + 0xca62c1d6;
		//   uVar10 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = uVar12 + uVar11 + (uVar15 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + 0xca62c1d6;
		//   uVar11 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = uVar13 + uVar14 + (uVar16 ^ (uVar5 >> 2 | uVar5 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + 0xca62c1d6;
		//   uVar14 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = param_11._4_4_ + uVar15 + (uVar10 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + 0xca62c1d6;
		//   uVar15 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar7 >> 0x1f | uVar7 << 1) + uVar16 +
		//           (uVar11 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar16 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (in_w17 >> 0x1f | in_w17 << 1) + uVar10 +
		//           (uVar14 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar5 = uVar8 ^ (param_8 >> 0x1f | param_8 << 1) ^ (param_5 >> 0x1f | param_5 << 1) ^
		//           (uVar6 >> 0x1f | uVar6 << 1);
		//   uVar8 = uVar9 ^ (param_2 >> 0x1f | param_2 << 1) ^ (in_w17 >> 0x1f | in_w17 << 1) ^
		//           (uVar5 >> 0x1f | uVar5 << 1);
		//   uVar9 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (in_w18 >> 0x1f | in_w18 << 1) + uVar11 +
		//           (uVar15 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar10 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar6 >> 0x1f | uVar6 << 1) + uVar14 +
		//           (uVar16 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar7 = in_w15 ^ (in_w16 >> 0x1f | in_w16 << 1) ^ (uVar7 >> 0x1f | uVar7 << 1) ^
		//           (param_4 >> 0x1f | param_4 << 1);
		//   uVar6 = uVar12 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar6 >> 0x1f | uVar6 << 1) ^
		//           (uVar7 >> 0x1f | uVar7 << 1);
		//   uVar11 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (param_3 >> 0x1f | param_3 << 1) + uVar15 +
		//           (uVar9 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar12 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (param_4 >> 0x1f | param_4 << 1) + uVar16 +
		//           (uVar10 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar14 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (uVar5 >> 0x1f | uVar5 << 1) + uVar9 +
		//           (uVar11 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar9 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = ((uint)param_12 >> 0x1f | (uint)param_12 << 1) + uVar10 +
		//           (uVar12 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar5 = uVar13 ^ (param_1 >> 0x1f | param_1 << 1) ^ (param_3 >> 0x1f | param_3 << 1) ^
		//           (uVar8 >> 0x1f | uVar8 << 1);
		//   uVar10 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar7 >> 0x1f | uVar7 << 1) + uVar11 +
		//           (uVar14 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar7 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (uVar8 >> 0x1f | uVar8 << 1) + uVar12 +
		//           (uVar9 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar8 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (unaff_w21 >> 0x1f | unaff_w21 << 1) + uVar14 +
		//           (uVar10 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar11 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar6 >> 0x1f | uVar6 << 1) + uVar9 + (uVar7 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3)
		//           + (uVar4 >> 0x1b | uVar4 * 0x20) + 0xca62c1d6;
		//   unaff_x29[3] = uVar11 + unaff_x29[3];
		//   unaff_x29[4] = uVar8 + unaff_x29[4];
		//   uVar2 = (uVar5 >> 0x1f | uVar5 << 1) + uVar10 +
		//           (uVar8 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   unaff_x29[2] = (uVar1 >> 2 | uVar1 * 0x40000000) + unaff_x29[2];
		//   *unaff_x29 = in_stack_000000d8 + uVar7 + (uVar11 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) +
		//                (uVar2 >> 0x1b | uVar2 * 0x20) + -0x359d3e2a;
		//   unaff_x29[1] = uVar2 + unaff_x29[1];
		//   return;
		// }
	}

	// RVA: 0x535064
	public override bool OnMenuClick(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$OnMenuClick @ 0x535064
		// // bool Menu_Ana__OnMenuClick (Menu_Ana_o* __this, int32_t id, const MethodInfo* method);
		//
		// void FUN_00535064(uint param_1,uint param_2)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   int in_w8;
		//   uint in_w9;
		//   uint in_w10;
		//   int in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   int in_w15;
		//   int in_w16;
		//   uint unaff_w21;
		//   int *unaff_x29;
		//   int in_stack_000000d8;
		//
		//   uVar5 = in_w13 >> 2 | in_w13 << 0x1e;
		//   uVar1 = in_w11 + (in_w13 >> 0x1b | in_w13 << 5) + in_w8;
		//   uVar6 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = in_w15 + (in_w10 ^ in_w13) + (uVar1 >> 0x1b | uVar1 * 0x20) + in_w8;
		//   param_1 = param_1 ^ (param_2 >> 0x1f | param_2 << 1);
		//   uVar7 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = in_w16 + (uVar5 ^ (in_w9 >> 2 | in_w9 << 0x1e) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           in_w8;
		//   uVar8 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = in_w12 + (uVar6 ^ (in_w13 >> 2 | in_w13 << 0x1e) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20)
		//           + in_w8;
		//   uVar9 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (unaff_w21 >> 0x1f | unaff_w21 << 1) + uVar5 +
		//           (uVar7 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           in_w8;
		//   uVar5 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (in_w14 >> 0x1f | in_w14 << 1) + uVar6 +
		//           (uVar8 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           in_w8;
		//   unaff_x29[3] = uVar5 + unaff_x29[3];
		//   unaff_x29[4] = uVar9 + unaff_x29[4];
		//   uVar1 = (param_1 >> 0x1f | param_1 << 1) + uVar7 +
		//           (uVar9 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           in_w8;
		//   unaff_x29[2] = (uVar2 >> 2 | uVar2 * 0x40000000) + unaff_x29[2];
		//   *unaff_x29 = in_stack_000000d8 + uVar8 + (uVar5 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//                (uVar1 >> 0x1b | uVar1 * 0x20) + in_w8;
		//   unaff_x29[1] = uVar1 + unaff_x29[1];
		//   return;
		// }
	}

	// RVA: 0x535A28
	private void Btn_NewClick(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$Btn_NewClick @ 0x535A28
		// // void Menu_Ana__Btn_NewClick (Menu_Ana_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00535a28(long param_1,long param_2,long param_3,undefined8 param_4,undefined8 param_5,
		//                  undefined8 param_6)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   ulong *puVar3;
		//   ulong in_x9;
		//   long in_x10;
		//   ulong *in_x11;
		//   ulong in_x12;
		//   ulong uVar4;
		//
		//   while (in_x12 < in_x9) {
		//     uVar4 = *in_x11;
		//     puVar3 = (ulong *)(param_2 + param_1 * 0x10);
		//     puVar3[1] = in_x11[1];
		//     *puVar3 = uVar4;
		//     param_1 = in_x10;
		//     if (in_x10 <= param_3) break;
		//     lVar2 = in_x10;
		//     if (-1 < in_x10 + -1) {
		//       lVar2 = in_x10 + -1;
		//     }
		//     in_x11 = (ulong *)(param_2 + (lVar2 >> 1) * 0x10);
		//     in_x10 = lVar2 >> 1;
		//     in_x12 = *in_x11 & 0xfffffffffffffffc;
		//   }
		//   puVar1 = (undefined8 *)(param_2 + param_1 * 0x10);
		//   *puVar1 = param_5;
		//   puVar1[1] = param_6;
		//   return;
		// }
	}

	// RVA: 0x534CD4
	private void LoadGames() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$LoadGames @ 0x534CD4
		// // void Menu_Ana__LoadGames (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00534cd4(uint param_1,uint param_2,uint param_3,uint param_4,uint param_5,int param_6,
		//                  int param_7,uint param_8,undefined8 param_9,undefined8 param_10,undefined8 param_11
		//                  ,undefined8 param_12)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   uint uVar6;
		//   uint uVar7;
		//   uint uVar8;
		//   uint uVar9;
		//   uint uVar10;
		//   uint uVar11;
		//   uint uVar12;
		//   uint uVar13;
		//   uint uVar14;
		//   uint uVar15;
		//   uint uVar16;
		//   uint in_w8;
		//   int in_w9;
		//   uint in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   uint in_w15;
		//   uint in_w16;
		//   uint in_w17;
		//   uint in_w18;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   uint unaff_w21;
		//   int unaff_w22;
		//   uint unaff_w23;
		//   int unaff_w24;
		//   int unaff_w25;
		//   int unaff_w27;
		//   int unaff_w28;
		//   int *unaff_x29;
		//   int in_stack_000000d8;
		//
		//   uVar1 = in_w9 + param_7;
		//   uVar2 = unaff_w27 + (in_w8 | in_w10 & (in_w11 >> 2 | in_w11 << 0x1e)) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar3 = in_w12 + ((uVar1 | in_w10 >> 2 | in_w10 << 0x1e) & (in_w11 >> 2 | in_w11 << 0x1e) |
		//                    uVar1 & (in_w10 >> 2 | in_w10 << 0x1e)) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           param_7;
		//   uVar4 = unaff_w25 +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (in_w10 >> 2 | in_w10 << 0x1e) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar8 = in_w16 >> 0x1f | in_w16 << 1;
		//   uVar5 = unaff_w28 + (in_w10 >> 2 | in_w10 << 0x1e) +
		//           ((uVar3 | uVar2 >> 2 | uVar2 * 0x40000000) & (uVar1 >> 2 | uVar1 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | uVar2 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar1 = param_6 + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           ((uVar4 | uVar3 >> 2 | uVar3 * 0x40000000) & (uVar2 >> 2 | uVar2 * 0x40000000) |
		//           uVar4 & (uVar3 >> 2 | uVar3 * 0x40000000)) + (uVar5 >> 0x1b | uVar5 * 0x20) + param_7;
		//   uVar2 = param_12._4_4_ + (uVar2 >> 2 | uVar2 * 0x40000000) +
		//           ((uVar5 | uVar4 >> 2 | uVar4 * 0x40000000) & (uVar3 >> 2 | uVar3 * 0x40000000) |
		//           uVar5 & (uVar4 >> 2 | uVar4 * 0x40000000)) + (uVar1 >> 0x1b | uVar1 * 0x20) + param_7;
		//   uVar9 = in_w14 >> 0x1f | in_w14 << 1;
		//   uVar3 = unaff_w24 + (uVar3 >> 2 | uVar3 * 0x40000000) +
		//           ((uVar1 | uVar5 >> 2 | uVar5 * 0x40000000) & (uVar4 >> 2 | uVar4 * 0x40000000) |
		//           uVar1 & (uVar5 >> 2 | uVar5 * 0x40000000)) + (uVar2 >> 0x1b | uVar2 * 0x20) + param_7;
		//   uVar10 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = uVar8 + (uVar4 >> 2 | uVar4 * 0x40000000) +
		//           ((uVar2 | uVar1 >> 2 | uVar1 * 0x40000000) & (uVar5 >> 2 | uVar5 * 0x40000000) |
		//           uVar2 & (uVar1 >> 2 | uVar1 * 0x40000000)) + (uVar3 >> 0x1b | uVar3 * 0x20) + param_7;
		//   uVar6 = unaff_w19 ^ (in_w16 >> 0x1f | in_w16 << 1) ^ (in_w13 >> 0x1f | in_w13 << 1);
		//   uVar5 = unaff_w22 + (uVar5 >> 2 | uVar5 * 0x40000000) +
		//           ((uVar3 | uVar2 >> 2 | uVar2 * 0x40000000) & (uVar1 >> 2 | uVar1 * 0x40000000) |
		//           uVar3 & (uVar2 >> 2 | uVar2 * 0x40000000)) + (uVar4 >> 0x1b | uVar4 * 0x20) + param_7;
		//   uVar11 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar12 = in_w13 >> 0x1f | in_w13 << 1;
		//   uVar13 = param_5 >> 0x1f | param_5 << 1;
		//   uVar14 = uVar5 >> 2 | uVar5 * 0x40000000;
		//   uVar1 = in_w15 + (uVar1 >> 2 | uVar1 * 0x40000000) +
		//           (uVar10 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar5 >> 0x1b | uVar5 * 0x20) +
		//           0xca62c1d6;
		//   uVar15 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = uVar9 + (uVar2 >> 2 | uVar2 * 0x40000000) +
		//           (uVar11 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar5) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar7 = unaff_w23 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar6 >> 0x1f | uVar6 << 1);
		//   uVar16 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = unaff_w20 + uVar10 + (uVar14 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar1) +
		//           (uVar2 >> 0x1b | uVar2 * 0x20) + 0xca62c1d6;
		//   uVar10 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = uVar12 + uVar11 + (uVar15 ^ (uVar5 >> 2 | uVar5 * 0x40000000) ^ uVar2) +
		//           (uVar3 >> 0x1b | uVar3 * 0x20) + 0xca62c1d6;
		//   uVar11 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = uVar13 + uVar14 + (uVar16 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) +
		//           (uVar4 >> 0x1b | uVar4 * 0x20) + 0xca62c1d6;
		//   uVar14 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = param_11._4_4_ + uVar15 + (uVar10 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) +
		//           (uVar1 >> 0x1b | uVar1 * 0x20) + 0xca62c1d6;
		//   uVar15 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (uVar6 >> 0x1f | uVar6 << 1) + uVar16 +
		//           (uVar11 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar16 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (in_w17 >> 0x1f | in_w17 << 1) + uVar10 +
		//           (uVar14 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar5 = uVar8 ^ (param_8 >> 0x1f | param_8 << 1) ^ (param_5 >> 0x1f | param_5 << 1) ^
		//           (uVar7 >> 0x1f | uVar7 << 1);
		//   uVar8 = uVar9 ^ (param_2 >> 0x1f | param_2 << 1) ^ (in_w17 >> 0x1f | in_w17 << 1) ^
		//           (uVar5 >> 0x1f | uVar5 << 1);
		//   uVar9 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (in_w18 >> 0x1f | in_w18 << 1) + uVar11 +
		//           (uVar15 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar10 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar7 >> 0x1f | uVar7 << 1) + uVar14 +
		//           (uVar16 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar6 = in_w15 ^ (in_w16 >> 0x1f | in_w16 << 1) ^ (uVar6 >> 0x1f | uVar6 << 1) ^
		//           (param_4 >> 0x1f | param_4 << 1);
		//   uVar7 = uVar12 ^ (in_w14 >> 0x1f | in_w14 << 1) ^ (uVar7 >> 0x1f | uVar7 << 1) ^
		//           (uVar6 >> 0x1f | uVar6 << 1);
		//   uVar11 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (param_3 >> 0x1f | param_3 << 1) + uVar15 +
		//           (uVar9 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar12 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (param_4 >> 0x1f | param_4 << 1) + uVar16 +
		//           (uVar10 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar14 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (uVar5 >> 0x1f | uVar5 << 1) + uVar9 +
		//           (uVar11 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar9 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = ((uint)param_12 >> 0x1f | (uint)param_12 << 1) + uVar10 +
		//           (uVar12 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4) + (uVar1 >> 0x1b | uVar1 * 0x20) +
		//           0xca62c1d6;
		//   uVar5 = uVar13 ^ (param_1 >> 0x1f | param_1 << 1) ^ (param_3 >> 0x1f | param_3 << 1) ^
		//           (uVar8 >> 0x1f | uVar8 << 1);
		//   uVar10 = uVar2 >> 2 | uVar2 * 0x40000000;
		//   uVar3 = (uVar6 >> 0x1f | uVar6 << 1) + uVar11 +
		//           (uVar14 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   uVar6 = uVar3 >> 2 | uVar3 * 0x40000000;
		//   uVar4 = (uVar8 >> 0x1f | uVar8 << 1) + uVar12 +
		//           (uVar9 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) + (uVar3 >> 0x1b | uVar3 * 0x20) +
		//           0xca62c1d6;
		//   uVar8 = uVar4 >> 2 | uVar4 * 0x40000000;
		//   uVar1 = (unaff_w21 >> 0x1f | unaff_w21 << 1) + uVar14 +
		//           (uVar10 ^ (uVar1 >> 2 | uVar1 * 0x40000000) ^ uVar3) + (uVar4 >> 0x1b | uVar4 * 0x20) +
		//           0xca62c1d6;
		//   uVar11 = uVar1 >> 2 | uVar1 * 0x40000000;
		//   uVar2 = (uVar7 >> 0x1f | uVar7 << 1) + uVar9 + (uVar6 ^ (uVar2 >> 2 | uVar2 * 0x40000000) ^ uVar4)
		//           + (uVar1 >> 0x1b | uVar1 * 0x20) + 0xca62c1d6;
		//   unaff_x29[3] = uVar11 + unaff_x29[3];
		//   unaff_x29[4] = uVar8 + unaff_x29[4];
		//   uVar1 = (uVar5 >> 0x1f | uVar5 << 1) + uVar10 +
		//           (uVar8 ^ (uVar3 >> 2 | uVar3 * 0x40000000) ^ uVar1) + (uVar2 >> 0x1b | uVar2 * 0x20) +
		//           0xca62c1d6;
		//   unaff_x29[2] = (uVar2 >> 2 | uVar2 * 0x40000000) + unaff_x29[2];
		//   *unaff_x29 = in_stack_000000d8 + uVar6 + (uVar11 ^ (uVar4 >> 2 | uVar4 * 0x40000000) ^ uVar2) +
		//                (uVar1 >> 0x1b | uVar1 * 0x20) + -0x359d3e2a;
		//   unaff_x29[1] = uVar1 + unaff_x29[1];
		//   return;
		// }
	}

	// RVA: 0x535C5C
	private void UpdateRowSize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$UpdateRowSize @ 0x535C5C
		// // void Menu_Ana__UpdateRowSize (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00535c5c(void)
		//
		// {
		//   long *plVar1;
		//   long unaff_x20;
		//
		//   FUN_00557534();
		//   *(undefined8 *)(unaff_x20 + 0x18) = 0;
		//   *(undefined8 *)(unaff_x20 + 0x20) = 0;
		//   FUN_005558a8(0x14ca6f8);
		//   plVar1 = (long *)FUN_005361d4(0x14ca700);
		//   *plVar1 = unaff_x20;
		//   FUN_005558b0(0x14ca6f8);
		//   return;
		// }
	}

	// RVA: 0x535BD8
	private GameData GetGameData(string fileName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$GetGameData @ 0x535BD8
		// // GameData_o* Menu_Ana__GetGameData (Menu_Ana_o* __this, System_String_o* fileName, const MethodInfo* method);
		//
		// void FUN_00535bd8(void)
		//
		// {
		//   ulong *puVar1;
		//   ulong *puVar2;
		//   undefined1 in_ZR;
		//   ulong *puVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   ulong *unaff_x19;
		//   ulong *unaff_x20;
		//   ulong *unaff_x21;
		//   ulong *unaff_x22;
		//   ulong uStack0000000000000000;
		//   ulong uStack0000000000000008;
		//
		//   do {
		//     puVar3 = unaff_x22 + 2;
		//     if ((bool)in_ZR) {
		//       return;
		//     }
		//     while( true ) {
		//       uVar4 = *puVar3;
		//       uVar6 = uVar4 & 0xfffffffffffffffc;
		//       if ((*unaff_x20 & 0xfffffffffffffffc) <= uVar6) break;
		//       uStack0000000000000008 = puVar3[1];
		//       uStack0000000000000000 = *puVar3;
		//       lVar5 = (long)puVar3 - (long)unaff_x20 >> 4;
		//       if (lVar5 != 0) {
		//         memmove(unaff_x22 + lVar5 * -2 + 4);
		//       }
		//       puVar1 = puVar3 + 2;
		//       unaff_x20[1] = uStack0000000000000008;
		//       *unaff_x20 = uStack0000000000000000;
		//       unaff_x22 = puVar3;
		//       puVar3 = puVar1;
		//       if (unaff_x19 == puVar1) {
		//         return;
		//       }
		//     }
		//     uVar7 = unaff_x22[3];
		//     uVar8 = *unaff_x22;
		//     puVar1 = puVar3;
		//     while (puVar2 = unaff_x22, uVar6 < (uVar8 & 0xfffffffffffffffc)) {
		//       uVar8 = *puVar2;
		//       puVar1[1] = puVar2[1];
		//       *puVar1 = uVar8;
		//       unaff_x22 = puVar2 + -2;
		//       puVar1 = puVar2;
		//       uVar8 = puVar2[-2];
		//     }
		//     *puVar1 = uVar4;
		//     puVar1[1] = uVar7;
		//     in_ZR = unaff_x21 == puVar3;
		//     unaff_x22 = puVar3;
		//   } while( true );
		// }
	}

	// RVA: 0x535290
	private void ShowGames(List<GameData[]> games) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$ShowGames @ 0x535290
		// // void Menu_Ana__ShowGames (Menu_Ana_o* __this, System_Collections_Generic_List_GameData____o* games, const MethodInfo* method);
		//
		// undefined8 FUN_00535290(ulong param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   int *piVar4;
		//   undefined8 uVar5;
		//   ulong *puVar6;
		//   ulong uVar7;
		//   ulong *puVar8;
		//   long *plVar9;
		//   long lStack_a8;
		//   undefined1 auStack_a0 [8];
		//   long lStack_98;
		//   long lStack_90;
		//   undefined1 auStack_88 [8];
		//   long lStack_80;
		//   undefined8 uStack_78;
		//   long lStack_70;
		//   undefined8 uStack_68;
		//   long lStack_60;
		//   undefined8 uStack_58;
		//   long lStack_50;
		//   undefined8 uStack_48;
		//   long lStack_40;
		//   undefined8 uStack_38;
		//   long lStack_28;
		//
		//   if ((bRam00000000014ca6c8 & 1) == 0) {
		//     bRam00000000014ca6c8 = 1;
		//     uRam00000000014ca6d0 = FUN_005550e4();
		//     uVar3 = FUN_00557d78();
		//     if ((uVar3 & 1) == 0) {
		//       func_0x005fd504(&lStack_28,"SymbolMap-ARM64",&lStack_40);
		//       FUN_00553e94(&lStack_98);
		//       lStack_80 = lStack_98;
		//       uStack_78 = *(undefined8 *)(lStack_98 + -0x18);
		//       FUN_00501d1c(&lStack_90,&lStack_80);
		//       lStack_60 = lStack_90;
		//       uStack_58 = *(undefined8 *)(lStack_90 + -0x18);
		//       lStack_70 = lStack_28;
		//       uStack_68 = *(undefined8 *)(lStack_28 + -0x18);
		//       FUN_00501dcc(auStack_88,&lStack_60,&lStack_70);
		//       piVar4 = (int *)FUN_00535610(auStack_88);
		//       func_0x005fd748(auStack_88);
		//       func_0x005fd748(&lStack_90);
		//       func_0x005fd748(&lStack_98);
		//       if (piVar4 == (int *)0x0) {
		//         FUN_00554524(&lStack_a8);
		//         lStack_40 = lStack_a8;
		//         uStack_38 = *(undefined8 *)(lStack_a8 + -0x18);
		//         lStack_50 = lStack_28;
		//         uStack_48 = *(undefined8 *)(lStack_28 + -0x18);
		//         FUN_00501dcc(auStack_a0,&lStack_40,&lStack_50);
		//         piVar4 = (int *)FUN_00535610(auStack_a0);
		//         func_0x005fd748(auStack_a0);
		//         func_0x005fd748(&lStack_a8);
		//       }
		//       func_0x005fd748(&lStack_28);
		//       if (piVar4 != (int *)0x0) {
		//         puRam00000000014ca6e0 = (ulong *)(piVar4 + 1);
		//         iRam00000000014ca6d8 = *piVar4;
		//       }
		//     }
		//   }
		//   if (param_1 < uRam00000000014ca6d0) {
		//     return 0;
		//   }
		//   uVar3 = FUN_00557d78();
		//   if (((uVar3 & 1) != 0) && (uVar3 = FUN_00557da0(param_1), (uVar3 & 1) == 0)) {
		//     return 0;
		//   }
		//   puVar6 = puRam00000000014ca6b0;
		//   if (iRam00000000014ca6d8 < 1) {
		//     uVar3 = (lRam00000000014ca6b8 << 4) >> 4;
		//     while (lVar1 = uVar3 - 1, 0 < (long)uVar3) {
		//       uVar3 = uVar3 >> 1;
		//       if ((puVar6[uVar3 * 2] & 0xfffffffffffffffc) <= param_1) {
		//         puVar6 = puVar6 + uVar3 * 2 + 2;
		//         uVar3 = lVar1 - uVar3;
		//       }
		//     }
		//     uVar3 = FUN_00557d78();
		//     if ((uVar3 & 1) == 0) {
		//       if (puVar6 == puRam00000000014ca6b0 + lRam00000000014ca6b8 * 2) {
		//         return 0;
		//       }
		//       lVar2 = *puVar6 - param_1;
		//       lVar1 = -lVar2;
		//       if (-1 < lVar2) {
		//         lVar1 = lVar2;
		//       }
		//       if (4999 < lVar1) {
		//         return 0;
		//       }
		//     }
		//     if (puVar6 != puRam00000000014ca6b0) {
		//       puVar6 = puVar6 + -2;
		//     }
		// code_r0x00535578:
		//     uVar5 = FUN_004f1f1c((int)puVar6[1]);
		//     return uVar5;
		//   }
		//   param_1 = param_1 - uRam00000000014ca6d0;
		//   puVar8 = puRam00000000014ca6e0;
		//   uVar3 = (long)iRam00000000014ca6d8;
		//   while (lVar1 = uVar3 - 1, 0 < (long)uVar3) {
		//     uVar3 = uVar3 >> 1;
		//     plVar9 = (long *)((long)puVar8 + uVar3 * 0xc);
		//     if (*plVar9 + (ulong)*(uint *)(plVar9 + 1) <= param_1) {
		//       puVar8 = (ulong *)((long)plVar9 + 0xc);
		//       uVar3 = lVar1 - uVar3;
		//     }
		//   }
		//   if (puVar8 != (ulong *)((long)puRam00000000014ca6e0 + (long)iRam00000000014ca6d8 * 0xc)) {
		//     uVar3 = *puVar8;
		//     if ((param_1 == uVar3) || ((uVar3 <= param_1 && (param_1 - uVar3 <= (ulong)(uint)puVar8[1])))) {
		//       uVar7 = uRam00000000014ca6d0 + uVar3 & 0xfffffffffffffffc;
		//       uVar3 = (lRam00000000014ca6b8 << 4) >> 4;
		//       while (lVar1 = uVar3 - 1, 0 < (long)uVar3) {
		//         uVar3 = uVar3 >> 1;
		//         if ((puVar6[uVar3 * 2] & 0xfffffffffffffffc) < uVar7) {
		//           puVar6 = puVar6 + uVar3 * 2 + 2;
		//           uVar3 = lVar1 - uVar3;
		//         }
		//       }
		//       puVar8 = puRam00000000014ca6b0 + lRam00000000014ca6b8 * 2;
		//       if ((puVar6 != puVar8) && (uVar7 != (*puVar6 & 0xfffffffffffffffc))) {
		//         puVar6 = puVar8;
		//       }
		//       if (puVar6 != puVar8) goto code_r0x00535578;
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x535558
	private void ShowMatches() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$ShowMatches @ 0x535558
		// // void Menu_Ana__ShowMatches (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_00535558(long param_1)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long in_x9;
		//   long unaff_x19;
		//   long unaff_x20;
		//
		//   lVar2 = in_x9 - unaff_x19;
		//   lVar1 = -lVar2;
		//   if (-1 < lVar2) {
		//     lVar1 = lVar2;
		//   }
		//   if (lVar1 < 5000) {
		//     if (unaff_x20 != param_1) {
		//       unaff_x20 = unaff_x20 + -0x10;
		//     }
		//     uVar3 = FUN_004f1f1c(*(undefined4 *)(unaff_x20 + 8));
		//   }
		//   else {
		//     uVar3 = 0;
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x535D94
	private Dictionary<string, object> CreateMatchRow(DataMatch m, int score, int teamId, TeamType type) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$CreateMatchRow @ 0x535D94
		// // System_Collections_Generic_Dictionary_string__object__o* Menu_Ana__CreateMatchRow (Menu_Ana_o* __this, DataMatch_o* m, int32_t score, int32_t teamId, int32_t type, const MethodInfo* method);
		//
		// void FUN_00535d94(void)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   long unaff_x19;
		//   long in_stack_00000008;
		//
		//   _ZdlPv();
		//   in_stack_00000008 = 0;
		//   FUN_005577bc(0x14ca6f0,&stack0x00000008);
		//   if (in_stack_00000008 == 0) {
		//     FUN_005558a8(0x14ca6f8);
		//     if (uRam00000000014ca708 != 0) {
		//       uVar1 = 0;
		//       plVar2 = plRam00000000014ca700;
		//       do {
		//         if (*plVar2 == unaff_x19) {
		//           uRam00000000014ca708 = uRam00000000014ca708 - 1;
		//           *plVar2 = plRam00000000014ca700[uRam00000000014ca708];
		//           break;
		//         }
		//         uVar1 = uVar1 + 1;
		//         plVar2 = plVar2 + 1;
		//       } while (uVar1 < uRam00000000014ca708);
		//     }
		//     FUN_005558b0(0x14ca6f8);
		//   }
		//   FUN_00557590(unaff_x19 + 0x10);
		//   return;
		// }
	}

	// RVA: 0x5357EC
	private void ShowScores() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$ShowScores @ 0x5357EC
		// // void Menu_Ana__ShowScores (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_005357ec(ulong param_1)
		//
		// {
		//   ulong *puVar1;
		//   ulong *puVar2;
		//   ulong in_x9;
		//   ulong uVar3;
		//   ulong *unaff_x19;
		//   ulong *unaff_x20;
		//
		//   while( true ) {
		//     uVar3 = unaff_x20[-2];
		//     puVar2 = unaff_x20;
		//     while ((param_1 & 0xfffffffffffffffc) < (uVar3 & 0xfffffffffffffffc)) {
		//       uVar3 = puVar2[-4];
		//       puVar2[1] = puVar2[-1];
		//       *puVar2 = puVar2[-2];
		//       puVar2 = puVar2 + -2;
		//     }
		//     puVar1 = unaff_x20 + 2;
		//     *puVar2 = param_1;
		//     puVar2[1] = in_x9;
		//     if (puVar1 == unaff_x19) break;
		//     param_1 = *puVar1;
		//     in_x9 = unaff_x20[3];
		//     unaff_x20 = puVar1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x5361A8
	private void NewRowAdded(object sender, GridRow row) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$NewRowAdded @ 0x5361A8
		// // void Menu_Ana__NewRowAdded (Menu_Ana_o* __this, Il2CppObject* sender, GridRow_o* row, const MethodInfo* method);
		//
		// void FUN_005361a8(void)
		//
		// {
		//   (*(code *)PTR_pthread_self_01462150)();
		//   return;
		// }
	}

	// RVA: 0x5363FC
	private void LoadRowValues(BitControl c, GameData game) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$LoadRowValues @ 0x5363FC
		// // void Menu_Ana__LoadRowValues (Menu_Ana_o* __this, BitControl_o* c, GameData_o* game, const MethodInfo* method);
		//
		// void FUN_005363fc(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x536A48
	private void Org_Click(object sender, MouseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$Org_Click @ 0x536A48
		// // void Menu_Ana__Org_Click (Menu_Ana_o* __this, Il2CppObject* sender, Bitverse_Unity_Gui_MouseEventArgs_o e, const MethodInfo* method);
		//
		// void FUN_00536a48(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}

	// RVA: 0x536B84
	public void StartGame(GameData game) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$StartGame @ 0x536B84
		// // void Menu_Ana__StartGame (Menu_Ana_o* __this, GameData_o* game, const MethodInfo* method);
		//
		// void FUN_00536b84(long param_1)
		//
		// {
		//   char cVar1;
		//   bool bVar2;
		//   int *piVar3;
		//   int iVar4;
		//
		//   if ((undefined *)(param_1 + -0x18) !=
		//       PTR__ZNSbItSt11char_traitsItESaItEE4_Rep20_S_empty_rep_storageE_0145d0b8) {
		//     piVar3 = (int *)(param_1 + -8);
		//     if (PTR_pthread_create_0144bd48 == (undefined *)0x0) {
		//       iVar4 = *piVar3;
		//       *piVar3 = iVar4 + -1;
		//     }
		//     else {
		//       do {
		//         iVar4 = *piVar3;
		//         cVar1 = '\x01';
		//         bVar2 = (bool)ExclusiveMonitorPass(piVar3,0x10);
		//         if (bVar2) {
		//           *piVar3 = iVar4 + -1;
		//           cVar1 = ExclusiveMonitorsStatus();
		//         }
		//       } while (cVar1 != '\0');
		//     }
		//     if (iVar4 < 1) {
		//       (*(code *)PTR__ZdlPv_01461d78)();
		//       return;
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x536D0C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$.ctor @ 0x536D0C
		// // void Menu_Ana___ctor (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00536d0c(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)func_0x005fcb70();
		//   puVar1[9] = 0;
		//   puVar1[10] = 0;
		//   puVar1[0xb] = 0;
		//   puVar1[2] = 0;
		//   puVar1[3] = 0;
		//   *puVar1 = 0;
		//   puVar1[1] = 0;
		//   puVar1[0xc] = 0x100000;
		//   pthread_mutex_init(puVar1 + 4,0);
		//   return;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x536D14
	private void <Org_Click>b__22_0() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Ana$$<Org_Click>b__22_0 @ 0x536D14
		// // void Menu_Ana___Org_Click_b__22_0 (Menu_Ana_o* __this, const MethodInfo* method);
		//
		// void FUN_00536d14(undefined8 *param_1)
		//
		// {
		//   param_1[9] = 0;
		//   param_1[10] = 0;
		//   param_1[0xb] = 0;
		//   param_1[2] = 0;
		//   param_1[3] = 0;
		//   *param_1 = 0;
		//   param_1[1] = 0;
		//   param_1[0xc] = 0x100000;
		//   pthread_mutex_init(param_1 + 4,0);
		//   return;
		// }
	}
}
