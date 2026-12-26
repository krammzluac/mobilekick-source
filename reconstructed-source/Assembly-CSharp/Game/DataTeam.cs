// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3782 | Namespace: (global) | Type: DataTeam
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class DataTeam : DataBase
{
	// Fields
	public int id; // 0x30
	public int org_id; // 0x34
	public TeamType tur; // 0x38
	public Zone bolge; // 0x3C
	public string ulke; // 0x40
	public string kisa_ad; // 0x48
	public string ad; // 0x50
	public UniformColor forma1_renk; // 0x58
	public UniformColor forma2_renk; // 0x5C
	public int guc; // 0x60
	public int torba; // 0x64
	private int org1_id; // 0x68
	private int org2_id; // 0x6C
	private int guc1; // 0x70
	private int guc2; // 0x74
	private int tor1; // 0x78
	private int tor2; // 0x7C
	private string forma1; // 0x80
	private string forma2; // 0x88
	public int activeUniform; // 0x90
	private Texture _uniform1Texture; // 0x98
	private Texture _uniform2Texture; // 0xA0

	// Properties
	public Color uniform1Color { get; }
	public Color uniform2Color { get; }
	public Texture uniform1Texture { get; }
	public Texture uniform2Texture { get; }

	// Methods

	// RVA: 0x725260
	public void .ctor(JSONNode node) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$.ctor @ 0x725260
		// // void DataTeam___ctor (DataTeam_o* __this, SimpleJSON_JSONNode_o* node, const MethodInfo* method);
		//
		// void FUN_00725260(ulong param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//                  undefined4 param_5)
		//
		// {
		//   undefined *puVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   undefined4 uVar5;
		//   long lVar6;
		//   long unaff_x26;
		//   long unaff_x29;
		//   float fVar7;
		//   ulong uVar8;
		//   float fVar9;
		//   undefined4 uStack0000000000000020;
		//   undefined4 uStack0000000000000024;
		//   undefined4 uStack0000000000000028;
		//   undefined4 uStack000000000000002c;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack0000000000000038;
		//   undefined4 uStack000000000000003c;
		//
		//   uStack0000000000000030 = param_2;
		//   uStack0000000000000034 = param_3;
		//   uStack0000000000000038 = param_4;
		//   uStack000000000000003c = param_5;
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142c5a0);
		//     *(undefined1 *)(unaff_x26 + 0xfa7) = 1;
		//   }
		//   _uStack0000000000000020 = 0;
		//   _uStack0000000000000028 = 0;
		//   func_0x00c297bc(0,0,0,0,&stack0x00000020,0);
		//   puVar1 = PTR_DAT_0145a070;
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00711f98();
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar6 = *(long *)(lVar6 + 200);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   fVar9 = *(float *)(lVar6 + 0x24);
		//   uVar8 = (ulong)(uint)fVar9;
		//   if (fVar9 < 0.0 != NAN(fVar9)) {
		//     uVar8 = FUN_00722090();
		//   }
		//   fVar9 = (float)func_0x00bad980(0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar7 = (float)FUN_00724a68();
		//   fVar9 = (float)fmodf(fVar9 - fVar7,uVar8);
		//   if (((float)uVar8 == 0.0) || (fVar9 / (float)uVar8 < 0.5)) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00711f98();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     lVar6 = *(long *)(lVar6 + 200);
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     _uStack0000000000000028 = *(undefined8 *)(lVar6 + 0x1c);
		//     _uStack0000000000000020 = *(undefined8 *)(lVar6 + 0x14);
		//   }
		//   uVar5 = uStack000000000000003c;
		//   uVar4 = uStack0000000000000038;
		//   uVar3 = uStack0000000000000034;
		//   uVar2 = uStack0000000000000030;
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   lVar6 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   FUN_0070e2c4(lVar6,unaff_x29 + -0x48);
		//   func_0x00ba3464(*(undefined4 *)(unaff_x29 + -0x48),*(undefined4 *)(unaff_x29 + -0x44),
		//                   &stack0x00000030,0);
		//   FUN_00724444(uVar2,uVar3,uVar4,uVar5,uStack0000000000000020,uStack0000000000000024,
		//                uStack0000000000000028,uStack000000000000002c);
		//   return;
		// }
	}

	// RVA: 0x7288D8
	public void DefineOrg(int num) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$DefineOrg @ 0x7288D8
		// // void DataTeam__DefineOrg (DataTeam_o* __this, int32_t num, const MethodInfo* method);
		//
		// void FUN_007288d8(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   float *pfVar4;
		//   long unaff_x29;
		//   undefined4 uVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   undefined4 uVar11;
		//   float fVar12;
		//   undefined4 uVar13;
		//   float fVar14;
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
		//   uStack0000000000000060 = *(undefined8 *)(unaff_x19 + 0x48);
		//   uStack0000000000000058 = *(undefined8 *)(unaff_x19 + 0x40);
		//   uVar5 = *(undefined4 *)(unaff_x19 + 0x50);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   uVar8 = func_0x00ba33bc(&stack0x00000058,0);
		//   in_stack_00000050 = *(undefined8 *)(unaff_x19 + 0x48);
		//   in_stack_00000048 = *(undefined8 *)(unaff_x19 + 0x40);
		//   uVar9 = func_0x00ba33cc(&stack0x00000048,0);
		//   func_0x00ba323c(0,0,uVar8,uVar9);
		//   uVar8 = *(undefined8 *)(unaff_x19 + 0x38);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar11 = 0;
		//   uVar5 = FUN_007245b0(0,0,0,0,lVar3,uVar8,uVar5);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   *(undefined4 *)(unaff_x19 + 0x5c) = uVar5;
		//   *(undefined4 *)(unaff_x19 + 0x60) = uVar11;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   uVar10 = *(undefined4 *)(unaff_x19 + 0x40);
		//   uVar5 = *(undefined4 *)(unaff_x19 + 0x44);
		//   uVar11 = *(undefined4 *)(unaff_x19 + 0x48);
		//   uVar13 = *(undefined4 *)(unaff_x19 + 0x4c);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   uVar10 = func_0x00ba3e04(uVar10,lVar3,0);
		//   uStack0000000000000038 = CONCAT44(uVar5,uVar10);
		//   uStack0000000000000040 = CONCAT44(uVar13,uVar11);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   uVar8 = *(undefined8 *)(unaff_x19 + 0x38);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   FUN_0072477c(lVar3,uVar8,unaff_x29 + -0x48);
		//   uStack0000000000000028 = *(undefined8 *)(unaff_x19 + 0x48);
		//   uStack0000000000000020 = *(undefined8 *)(unaff_x19 + 0x40);
		//   uVar5 = *(undefined4 *)(unaff_x29 + -0x48);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   uVar8 = *(undefined8 *)(unaff_x19 + 0x38);
		//   uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = FUN_007248bc(uVar9,lVar3,uVar8);
		//   FUN_0074cc70(uVar5,uVar8,&stack0x00000030,0);
		//   uStack0000000000000010 = *(undefined4 *)(unaff_x19 + 0x40);
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x4c);
		//   fVar12 = fStack0000000000000030;
		//   uStack0000000000000014 = (undefined4)*(undefined8 *)(unaff_x19 + 0x44);
		//   uStack0000000000000018 = (undefined4)((ulong)*(undefined8 *)(unaff_x19 + 0x44) >> 0x20);
		//   fVar6 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   if (fVar6 <= fVar12) {
		//     if (*(char *)(unaff_x19 + 0x58) != '\0') {
		//       fVar7 = *(float *)(unaff_x19 + 0x5c);
		//       fVar6 = *(float *)(unaff_x19 + 0x2c);
		//       fVar12 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//       fVar7 = fVar7 + 1.0;
		//       fVar6 = fVar6 + fVar12;
		//       if (fVar7 == fVar6 || fVar7 < fVar6 != (NAN(fVar7) || NAN(fVar6))) {
		//         fVar12 = *(float *)(unaff_x19 + 0x2c);
		//       }
		//       else {
		//         fVar12 = *(float *)(unaff_x19 + 0x5c);
		//         fVar6 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//         fVar12 = fVar12 - fVar6;
		//         *(float *)(unaff_x19 + 0x2c) = fVar12;
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       fVar6 = *(float *)(unaff_x19 + 0x5c);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3b7c(lVar3,0);
		//       if (fVar6 < fVar12 + (float)iVar1) {
		//         lVar3 = *(long *)(unaff_x19 + 0x20);
		//         fVar12 = *(float *)(unaff_x19 + 0x5c);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = FUN_0071e644(lVar3);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar1 = func_0x00ba3b7c(lVar3,0);
		//         *(float *)(unaff_x19 + 0x2c) = fVar12 - (float)iVar1;
		//       }
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x2c) = 0;
		//   }
		//   fVar12 = fStack0000000000000034;
		//   fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//   if (fVar12 < fVar6) {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     fVar12 = 0.0;
		//     goto code_r0x00728e34;
		//   }
		//   if (*(char *)(unaff_x19 + 0x58) == '\0') {
		// code_r0x00728cfc:
		//     fVar12 = *(float *)(unaff_x19 + 0x30);
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar12 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar6 = (float)FUN_00724e5c(lVar3);
		//     pfVar4 = (float *)(unaff_x19 + 0x30);
		//     fVar14 = *pfVar4;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar12 = fVar12 + fVar6;
		//     fVar6 = fVar14 + fVar7 + (float)iVar1;
		//     if (fVar12 == fVar6 || fVar12 < fVar6 != (NAN(fVar12) || NAN(fVar6))) {
		//       fVar12 = *pfVar4;
		//     }
		//     else {
		//       fVar7 = *(float *)(unaff_x19 + 0x60);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar12 = (float)FUN_00724e5c(lVar3);
		//       fVar12 = ((fVar7 - fVar6) - (float)iVar1) + fVar12;
		//       *pfVar4 = fVar12;
		//     }
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar6 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     if (fVar12 + (float)iVar1 <= fVar6) goto code_r0x00728cfc;
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar12 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar12 = fVar12 - (float)iVar1;
		//     *pfVar4 = fVar12;
		//   }
		//   if (fVar12 != 0.0 && fVar12 < 0.0 == NAN(fVar12)) {
		//     fVar6 = fStack0000000000000034;
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar7 + (float)iVar1 + (float)iVar2 <= fVar6 - fVar12) {
		//       fVar12 = *(float *)(unaff_x19 + 0x30);
		//     }
		//     else {
		//       fVar12 = fStack0000000000000034;
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar12 = ((fVar12 - fVar6) - (float)iVar1) - (float)iVar2;
		//       *(float *)(unaff_x19 + 0x30) = fVar12;
		//     }
		//   }
		// code_r0x00728e34:
		//   *(float *)(unaff_x19 + 0x30) = fVar12;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x728920
	private Color HexToColor(string value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$HexToColor @ 0x728920
		// // UnityEngine_Color_o DataTeam__HexToColor (DataTeam_o* __this, System_String_o* value, const MethodInfo* method);
		//
		// void FUN_00728920(void)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long unaff_x19;
		//   long lVar3;
		//   long unaff_x21;
		//   undefined8 uVar4;
		//   float *pfVar5;
		//   long unaff_x29;
		//   undefined4 uVar6;
		//   float fVar7;
		//   float fVar8;
		//   undefined8 uVar9;
		//   undefined4 uVar10;
		//   float fVar11;
		//   float fVar12;
		//   ulong uStack0000000000000000;
		//   ulong uStack0000000000000008;
		//   undefined4 in_stack_00000010;
		//   undefined8 uStack0000000000000014;
		//   undefined4 uStack000000000000001c;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   float fStack0000000000000030;
		//   float fStack0000000000000034;
		//   undefined4 in_stack_00000038;
		//   undefined4 uStack000000000000003c;
		//   undefined4 in_stack_00000040;
		//   undefined4 uStack0000000000000044;
		//
		//   uStack0000000000000000 = 0;
		//   uStack0000000000000008 = 0;
		//   func_0x00ba323c(0,0);
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar10 = (undefined4)(uStack0000000000000000 >> 0x20);
		//   uVar6 = FUN_007245b0(uStack0000000000000000 & 0xffffffff,uStack0000000000000000 >> 0x20,
		//                        uStack0000000000000008 & 0xffffffff,uStack0000000000000008._4_4_);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   *(undefined4 *)(unaff_x19 + 0x5c) = uVar6;
		//   *(undefined4 *)(unaff_x19 + 0x60) = uVar10;
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   lVar3 = FUN_0071e644(lVar3);
		//   uVar10 = *(undefined4 *)(unaff_x19 + 0x40);
		//   uStack000000000000003c = *(undefined4 *)(unaff_x19 + 0x44);
		//   uVar6 = *(undefined4 *)(unaff_x19 + 0x48);
		//   uStack0000000000000044 = *(undefined4 *)(unaff_x19 + 0x4c);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   in_stack_00000038 = func_0x00ba3e04(uVar10,lVar3,0);
		//   in_stack_00000040 = uVar6;
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x38);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(unaff_x29 + -0x48) = 0;
		//   FUN_0072477c(lVar3,uVar4,unaff_x29 + -0x48);
		//   in_stack_00000028 = *(undefined8 *)(unaff_x19 + 0x48);
		//   in_stack_00000020 = *(undefined8 *)(unaff_x19 + 0x40);
		//   uVar6 = *(undefined4 *)(unaff_x29 + -0x48);
		//   lVar3 = *(long *)(unaff_x19 + 0x20);
		//   uVar4 = *(undefined8 *)(unaff_x19 + 0x38);
		//   uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//   if (lVar3 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_007248bc(uVar9,lVar3,uVar4);
		//   FUN_0074cc70(uVar6,uVar4,&stack0x00000030,0);
		//   fVar11 = fStack0000000000000030;
		//   in_stack_00000010 = *(undefined4 *)(unaff_x19 + 0x40);
		//   uStack0000000000000014 = *(undefined8 *)(unaff_x19 + 0x44);
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x4c);
		//   fVar7 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   if (fVar7 <= fVar11) {
		//     if (*(char *)(unaff_x19 + 0x58) != '\0') {
		//       fVar8 = *(float *)(unaff_x19 + 0x5c);
		//       fVar7 = *(float *)(unaff_x19 + 0x2c);
		//       fVar11 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//       fVar8 = fVar8 + 1.0;
		//       fVar7 = fVar7 + fVar11;
		//       if (fVar8 == fVar7 || fVar8 < fVar7 != (NAN(fVar8) || NAN(fVar7))) {
		//         fVar11 = *(float *)(unaff_x19 + 0x2c);
		//       }
		//       else {
		//         fVar11 = *(float *)(unaff_x19 + 0x5c);
		//         fVar7 = (float)func_0x00ba33bc(&stack0x00000038,0);
		//         fVar11 = fVar11 - fVar7;
		//         *(float *)(unaff_x19 + 0x2c) = fVar11;
		//       }
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       fVar7 = *(float *)(unaff_x19 + 0x5c);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3b7c(lVar3,0);
		//       if (fVar7 < fVar11 + (float)iVar1) {
		//         lVar3 = *(long *)(unaff_x19 + 0x20);
		//         fVar11 = *(float *)(unaff_x19 + 0x5c);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         lVar3 = FUN_0071e644(lVar3);
		//         if (lVar3 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar1 = func_0x00ba3b7c(lVar3,0);
		//         *(float *)(unaff_x19 + 0x2c) = fVar11 - (float)iVar1;
		//       }
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x19 + 0x2c) = 0;
		//   }
		//   fVar11 = fStack0000000000000034;
		//   fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//   if (fVar11 < fVar7) {
		//     *(undefined4 *)(unaff_x19 + 0x30) = 0;
		//     fVar11 = 0.0;
		//     goto code_r0x00728e34;
		//   }
		//   if (*(char *)(unaff_x19 + 0x58) == '\0') {
		// code_r0x00728cfc:
		//     fVar11 = *(float *)(unaff_x19 + 0x30);
		//   }
		//   else {
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar11 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00724e5c(lVar3);
		//     pfVar5 = (float *)(unaff_x19 + 0x30);
		//     fVar12 = *pfVar5;
		//     fVar8 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar11 = fVar11 + fVar7;
		//     fVar7 = fVar12 + fVar8 + (float)iVar1;
		//     if (fVar11 == fVar7 || fVar11 < fVar7 != (NAN(fVar11) || NAN(fVar7))) {
		//       fVar11 = *pfVar5;
		//     }
		//     else {
		//       fVar8 = *(float *)(unaff_x19 + 0x60);
		//       fVar7 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       fVar11 = (float)FUN_00724e5c(lVar3);
		//       fVar11 = ((fVar8 - fVar7) - (float)iVar1) + fVar11;
		//       *pfVar5 = fVar11;
		//     }
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar7 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     if (fVar11 + (float)iVar1 <= fVar7) goto code_r0x00728cfc;
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     fVar11 = *(float *)(unaff_x19 + 0x60);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     fVar11 = fVar11 - (float)iVar1;
		//     *pfVar5 = fVar11;
		//   }
		//   fVar7 = fStack0000000000000034;
		//   if (fVar11 != 0.0 && fVar11 < 0.0 == NAN(fVar11)) {
		//     fVar8 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = func_0x00ba3c54(lVar3,0);
		//     lVar3 = *(long *)(unaff_x19 + 0x20);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = FUN_0071e644(lVar3);
		//     if (lVar3 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = func_0x00ba3cc0(lVar3,0);
		//     if (fVar8 + (float)iVar1 + (float)iVar2 <= fVar7 - fVar11) {
		//       fVar11 = *(float *)(unaff_x19 + 0x30);
		//     }
		//     else {
		//       fVar11 = (float)func_0x00ba33cc(&stack0x00000038,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = func_0x00ba3c54(lVar3,0);
		//       lVar3 = *(long *)(unaff_x19 + 0x20);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = FUN_0071e644(lVar3);
		//       if (lVar3 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar2 = func_0x00ba3cc0(lVar3,0);
		//       fVar11 = ((fStack0000000000000034 - fVar11) - (float)iVar1) - (float)iVar2;
		//       *(float *)(unaff_x19 + 0x30) = fVar11;
		//     }
		//   }
		// code_r0x00728e34:
		//   *(float *)(unaff_x19 + 0x30) = fVar11;
		//   *(undefined1 *)(unaff_x19 + 0x58) = 0;
		//   return;
		// }
	}

	// RVA: 0x71D3D8
	public Color get_uniform1Color() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$get_uniform1Color @ 0x71D3D8
		// // UnityEngine_Color_o DataTeam__get_uniform1Color (DataTeam_o* __this, const MethodInfo* method);
		//
		// void FUN_0071d3d8(void)
		//
		// {
		//   long *plVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x25;
		//   undefined8 *unaff_x26;
		//   undefined4 in_stack_00000008;
		//   undefined4 uStack000000000000000c;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if ((*unaff_x21 != 0) &&
		//      (lVar5 = FUN_0052cb94(*unaff_x21,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *unaff_x21;
		//   if (*(uint *)(unaff_x20 + 3) < 3) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[6] = lVar5;
		//   uStack000000000000000c = *(undefined4 *)(unaff_x19 + 0x10);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x0000000c);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 4) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[7] = lVar5;
		//   puVar4 = PTR_DAT_0145cc48;
		//   if ((*(long *)PTR_DAT_0145cc48 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0145cc48,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 5) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[8] = lVar5;
		//   in_stack_00000008 = *(undefined4 *)(unaff_x19 + 0x14);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000008);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 6) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[9] = lVar5;
		//   puVar3 = PTR_DAT_0143bf38;
		//   plVar1 = unaff_x25;
		//   if (*(int *)(unaff_x19 + 0x30) != 0) {
		//     plVar1 = (long *)PTR_DAT_0143bf38;
		//   }
		//   lVar5 = *plVar1;
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 7) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[10] = lVar5;
		//   puVar2 = PTR_DAT_01438bf8;
		//   if ((*(long *)PTR_DAT_01438bf8 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_01438bf8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *(long *)puVar2;
		//   if (*(uint *)(unaff_x20 + 3) < 8) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[0xb] = lVar5;
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x18);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x0000001c);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 9) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[0xc] = lVar5;
		//   if ((*(long *)puVar4 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 10) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[0xd] = lVar5;
		//   in_stack_00000018 = *(undefined4 *)(unaff_x19 + 0x1c);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000018);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xb) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[0xe] = lVar5;
		//   if (*(int *)(unaff_x19 + 0x34) != 0) {
		//     unaff_x25 = (long *)puVar3;
		//   }
		//   lVar5 = *unaff_x25;
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar7 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xc) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   unaff_x20[0xf] = lVar5;
		//   func_0x00bdc478();
		//   return;
		// }
	}

	// RVA: 0x71D500
	public Color get_uniform2Color() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$get_uniform2Color @ 0x71D500
		// // UnityEngine_Color_o DataTeam__get_uniform2Color (DataTeam_o* __this, const MethodInfo* method);
		//
		// void FUN_0071d500(void)
		//
		// {
		//   long *plVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long *unaff_x25;
		//   undefined8 *unaff_x26;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar4 = FUN_0052cb94();
		//   if (lVar4 == 0) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 6) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[9] = unaff_x21;
		//   puVar3 = PTR_DAT_0143bf38;
		//   plVar1 = unaff_x25;
		//   if (*(int *)(unaff_x19 + 0x30) != 0) {
		//     plVar1 = (long *)PTR_DAT_0143bf38;
		//   }
		//   lVar4 = *plVar1;
		//   if ((lVar4 != 0) && (lVar6 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 7) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[10] = lVar4;
		//   puVar2 = PTR_DAT_01438bf8;
		//   if ((*(long *)PTR_DAT_01438bf8 != 0) &&
		//      (lVar4 = FUN_0052cb94(*(long *)PTR_DAT_01438bf8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0
		//      )) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   lVar4 = *(long *)puVar2;
		//   if (*(uint *)(unaff_x20 + 3) < 8) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[0xb] = lVar4;
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x18);
		//   lVar4 = FUN_0052c85c(*unaff_x26,&stack0x0000001c);
		//   if ((lVar4 != 0) && (lVar6 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 9) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[0xc] = lVar4;
		//   if ((*unaff_x22 != 0) &&
		//      (lVar4 = FUN_0052cb94(*unaff_x22,*(undefined8 *)(*unaff_x20 + 0x40)), lVar4 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   lVar4 = *unaff_x22;
		//   if (*(uint *)(unaff_x20 + 3) < 10) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[0xd] = lVar4;
		//   in_stack_00000018 = *(undefined4 *)(unaff_x19 + 0x1c);
		//   lVar4 = FUN_0052c85c(*unaff_x26,&stack0x00000018);
		//   if ((lVar4 != 0) && (lVar6 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xb) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[0xe] = lVar4;
		//   if (*(int *)(unaff_x19 + 0x34) != 0) {
		//     unaff_x25 = (long *)puVar3;
		//   }
		//   lVar4 = *unaff_x25;
		//   if ((lVar4 != 0) && (lVar6 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xc) {
		//     uVar5 = FUN_0051f84c();
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   unaff_x20[0xf] = lVar4;
		//   func_0x00bdc478();
		//   return;
		// }
	}

	// RVA: 0x71D304
	public Texture get_uniform1Texture() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$get_uniform1Texture @ 0x71D304
		// // UnityEngine_Texture_o* DataTeam__get_uniform1Texture (DataTeam_o* __this, const MethodInfo* method);
		//
		// void FUN_0071d304(void)
		//
		// {
		//   long *plVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x24;
		//   long *unaff_x25;
		//   undefined8 *unaff_x26;
		//   undefined4 in_stack_00000008;
		//   undefined4 uStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_0051e99c();
		//   unaff_x21[8] = unaff_x24;
		//   in_stack_00000010 = func_0x00ba33ac();
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000010);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x21 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x21 + 3) < 6) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x21[9] = lVar5;
		//   lVar5 = func_0x00f02f2c();
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 2) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[5] = lVar5;
		//   puVar4 = PTR_DAT_0144e4c8;
		//   if ((*(long *)PTR_DAT_0144e4c8 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0144e4c8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 3) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[6] = lVar5;
		//   uStack000000000000000c = *(undefined4 *)(unaff_x19 + 0x10);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x0000000c);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 4) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[7] = lVar5;
		//   puVar4 = PTR_DAT_0145cc48;
		//   if ((*(long *)PTR_DAT_0145cc48 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0145cc48,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 5) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[8] = lVar5;
		//   in_stack_00000008 = *(undefined4 *)(unaff_x19 + 0x14);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000008);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 6) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[9] = lVar5;
		//   puVar3 = PTR_DAT_0143bf38;
		//   plVar1 = unaff_x25;
		//   if (*(int *)(unaff_x19 + 0x30) != 0) {
		//     plVar1 = (long *)PTR_DAT_0143bf38;
		//   }
		//   lVar5 = *plVar1;
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 7) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[10] = lVar5;
		//   puVar2 = PTR_DAT_01438bf8;
		//   if ((*(long *)PTR_DAT_01438bf8 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_01438bf8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar2;
		//   if (*(uint *)(unaff_x20 + 3) < 8) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xb] = lVar5;
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x18);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x0000001c);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 9) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xc] = lVar5;
		//   if ((*(long *)puVar4 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 10) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xd] = lVar5;
		//   in_stack_00000018 = *(undefined4 *)(unaff_x19 + 0x1c);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000018);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xb) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xe] = lVar5;
		//   if (*(int *)(unaff_x19 + 0x34) != 0) {
		//     unaff_x25 = (long *)puVar3;
		//   }
		//   lVar5 = *unaff_x25;
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xc) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xf] = lVar5;
		//   func_0x00bdc478();
		//   return;
		// }
	}

	// RVA: 0x71D42C
	public Texture get_uniform2Texture() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] DataTeam$$get_uniform2Texture @ 0x71D42C
		// // UnityEngine_Texture_o* DataTeam__get_uniform2Texture (DataTeam_o* __this, const MethodInfo* method);
		//
		// void FUN_0071d42c(undefined8 param_1)
		//
		// {
		//   long *plVar1;
		//   undefined *puVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 uVar7;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x25;
		//   undefined8 *unaff_x26;
		//   undefined4 in_stack_00000008;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar5 = FUN_0052c85c(param_1,&stack0x0000000c);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 4) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[7] = lVar5;
		//   puVar4 = PTR_DAT_0145cc48;
		//   if ((*(long *)PTR_DAT_0145cc48 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0145cc48,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 5) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[8] = lVar5;
		//   in_stack_00000008 = *(undefined4 *)(unaff_x19 + 0x14);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000008);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 6) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[9] = lVar5;
		//   puVar3 = PTR_DAT_0143bf38;
		//   plVar1 = unaff_x25;
		//   if (*(int *)(unaff_x19 + 0x30) != 0) {
		//     plVar1 = (long *)PTR_DAT_0143bf38;
		//   }
		//   lVar5 = *plVar1;
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 7) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[10] = lVar5;
		//   puVar2 = PTR_DAT_01438bf8;
		//   if ((*(long *)PTR_DAT_01438bf8 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_01438bf8,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0
		//      )) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar2;
		//   if (*(uint *)(unaff_x20 + 3) < 8) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xb] = lVar5;
		//   uStack000000000000001c = *(undefined4 *)(unaff_x19 + 0x18);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x0000001c);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 9) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xc] = lVar5;
		//   if ((*(long *)puVar4 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar4,*(undefined8 *)(*unaff_x20 + 0x40)), lVar5 == 0)) {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   lVar5 = *(long *)puVar4;
		//   if (*(uint *)(unaff_x20 + 3) < 10) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xd] = lVar5;
		//   in_stack_00000018 = *(undefined4 *)(unaff_x19 + 0x1c);
		//   lVar5 = FUN_0052c85c(*unaff_x26,&stack0x00000018);
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xb) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xe] = lVar5;
		//   if (*(int *)(unaff_x19 + 0x34) != 0) {
		//     unaff_x25 = (long *)puVar3;
		//   }
		//   lVar5 = *unaff_x25;
		//   if ((lVar5 != 0) && (lVar6 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x20 + 0x40)), lVar6 == 0))
		//   {
		//     uVar7 = FUN_0051fe50();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   if (*(uint *)(unaff_x20 + 3) < 0xc) {
		//     uVar7 = FUN_0051f84c();
		//     FUN_0051e99c(uVar7,0,0);
		//   }
		//   unaff_x20[0xf] = lVar5;
		//   func_0x00bdc478();
		//   return;
		// }
	}
}
