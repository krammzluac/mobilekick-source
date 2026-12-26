// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4233 | Namespace: SimpleJSON | Type: JSONLazyCreator
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace SimpleJSON
{
[DefaultMemberAttribute]
internal class JSONLazyCreator : JSONNode
{
	// Fields
	private JSONNode m_Node; // 0x10
	private string m_Key; // 0x18

	// Properties
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int AsInt { get; set; }
	public override float AsFloat { get; set; }
	public override double AsDouble { get; set; }
	public override bool AsBool { get; set; }
	public override JSONArray AsArray { get; }
	public override JSONClass AsObject { get; }

	// Methods

	// RVA: 0xA00C4C
	public void .ctor(JSONNode aNode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$.ctor @ 0xA00C4C
		// // public void .ctor(JSONNode aNode) { }
		//
		// undefined8 FUN_00a00c4c(uint param_1)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   uint in_w8;
		//   undefined8 unaff_x19;
		//   undefined8 uVar3;
		//
		//   puVar1 = PTR_DAT_01445e58;
		//   uVar3 = unaff_x19;
		//   if (param_1 == (in_w8 & 0xffff | 0xbc570000)) {
		//     uVar2 = thunk_FUN_00bd73c0();
		//     uVar3 = *(undefined8 *)puVar1;
		//     if ((uVar2 & 1) == 0) {
		//       uVar3 = unaff_x19;
		//     }
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0xA01D88
	public void .ctor(JSONNode aNode, string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$.ctor @ 0xA01D88
		// // public void .ctor(JSONNode aNode, string aKey) { }
		//
		// uint FUN_00a01d88(long param_1)
		//
		// {
		//   uint uVar1;
		//   uint uVar2;
		//   long *plVar3;
		//
		//   plVar3 = *(long **)(param_1 + 0x10);
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*plVar3 + 0x148))(plVar3,*(undefined8 *)(*plVar3 + 0x150));
		//   plVar3 = *(long **)(param_1 + 0x18);
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = (**(code **)(*plVar3 + 0x148))(plVar3,*(undefined8 *)(*plVar3 + 0x150));
		//   return uVar2 ^ uVar1;
		// }
	}

	// RVA: 0xA0413C
	private void Set(JSONNode aVal) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$Set @ 0xA0413C
		// // private void Set(JSONNode aVal) { }
		//
		// void FUN_00a0413c(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0x8d0));
		//   *(undefined1 *)(unaff_x19 + 0xe7f) = 1;
		//   FUN_005365fc(&stack0x00000008,*(undefined8 *)PTR_DAT_0143a4a0);
		//                     /* try { // try from 00a04168 to 00a04177 has its CatchHandler @ 00a04190 */
		//   uVar1 = FUN_0051fe1c(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA041B8
	public override JSONNode get_Item(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_Item @ 0xA041B8
		// // public override JSONNode get_Item(int aIndex) { }
		//
		// void FUN_00a041b8(undefined8 param_1)
		//
		// {
		//   char cVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   long lVar4;
		//   long lVar5;
		//   long lVar6;
		//
		//   if ((DAT_014f0e80 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142a1a8);
		//     DAT_014f0e80 = 1;
		//   }
		//   puVar2 = PTR_DAT_014527f0;
		//   lVar3 = *(long *)PTR_DAT_014527f0;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar3 = *(long *)puVar2;
		//   }
		//   cVar1 = *(char *)(*(long *)(lVar3 + 0xb8) + 8);
		//   lVar3 = FUN_00a042d0(param_1);
		//   if (cVar1 == '\0') {
		//     lVar4 = lVar3;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145e038 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145e038 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   }
		//   else {
		//     lVar4 = *(long *)puVar2;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *(long *)puVar2;
		//     }
		//     lVar5 = *(long *)PTR_DAT_0145e038;
		//     lVar6 = **(long **)(lVar4 + 0xb8);
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar5);
		//     }
		//     lVar6 = lVar6 / 10000000;
		//     lVar4 = 0;
		//     if (lVar6 != 0) {
		//       lVar4 = lVar3 / lVar6;
		//     }
		//   }
		//   FUN_008fd2c8(lVar4,0);
		//   return;
		// }
	}

	// RVA: 0xA0421C
	public override void set_Item(int aIndex, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$set_Item @ 0xA0421C
		// // public override void set_Item(int aIndex, JSONNode value) { }
		//
		// void FUN_00a0421c(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *unaff_x20;
		//   long lVar4;
		//   int unaff_w21;
		//
		//   lVar1 = FUN_00a042d0();
		//   if (unaff_w21 == 0) {
		//     lVar2 = lVar1;
		//     if (((*(byte *)(*(long *)PTR_DAT_0145e038 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145e038 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//   }
		//   else {
		//     lVar2 = *unaff_x20;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar2 = *unaff_x20;
		//     }
		//     lVar3 = *(long *)PTR_DAT_0145e038;
		//     lVar4 = **(long **)(lVar2 + 0xb8);
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar3);
		//     }
		//     lVar4 = lVar4 / 10000000;
		//     lVar2 = 0;
		//     if (lVar4 != 0) {
		//       lVar2 = lVar1 / lVar4;
		//     }
		//   }
		//   FUN_008fd2c8(lVar2,0);
		//   return;
		// }
	}

	// RVA: 0xA042A8
	public override JSONNode get_Item(string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_Item @ 0xA042A8
		// // public override JSONNode get_Item(string aKey) { }
		//
		// void FUN_00a042a8(long param_1)
		//
		// {
		//   uint in_w8;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_008fd2c8();
		//   return;
		// }
	}

	// RVA: 0xA04318
	public override void set_Item(string aKey, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$set_Item @ 0xA04318
		// // public override void set_Item(string aKey, JSONNode value) { }
		//
		// long FUN_00a04318(long param_1)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//
		//   if (((*(byte *)(param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar1 = thunk_FUN_005422d0();
		//   return (lVar1 - *(long *)(unaff_x19 + 0x18)) + *(long *)(unaff_x19 + 0x10);
		// }
	}

	// RVA: 0xA043AC
	public override void Add(JSONNode aItem) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$Add @ 0xA043AC
		// // public override void Add(JSONNode aItem) { }
		//
		// long FUN_00a043ac(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long *unaff_x20;
		//   double dVar5;
		//   undefined8 in_stack_00000008;
		//
		//   if (*(char *)(*(long *)(*unaff_x20 + 0xb8) + 8) == '\0') {
		//     in_stack_00000008 = FUN_00a041b4();
		//     dVar5 = (double)FUN_008f5e30(&stack0x00000008,0);
		//     if (dVar5 != DAT_0104e030 && dVar5 < DAT_0104e030 == (NAN(dVar5) || NAN(DAT_0104e030))) {
		//       uVar3 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar4 = (long)dVar5;
		//   }
		//   else {
		//     lVar2 = FUN_00a042d0();
		//     lVar4 = *unaff_x20;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar4);
		//       lVar4 = *unaff_x20;
		//     }
		//     lVar1 = **(long **)(lVar4 + 0xb8) / 1000;
		//     lVar4 = 0;
		//     if (lVar1 != 0) {
		//       lVar4 = lVar2 / lVar1;
		//     }
		//   }
		//   return lVar4;
		// }
	}

	// RVA: 0xA04438
	public override void Add(string aKey, JSONNode aItem) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$Add @ 0xA04438
		// // public override void Add(string aKey, JSONNode aItem) { }
		//
		// long FUN_00a04438(double param_1)
		//
		// {
		//   char in_NG;
		//   bool in_ZR;
		//   char in_OV;
		//   undefined8 uVar1;
		//
		//   if (in_ZR || in_NG != in_OV) {
		//     return (long)param_1;
		//   }
		//   uVar1 = FUN_005e695c();
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0xA044CC
	public static bool op_Equality(JSONLazyCreator a, object b) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$op_Equality @ 0xA044CC
		// // public static bool op_Equality(JSONLazyCreator a, object b) { }
		//
		// void FUN_00a044cc(void)
		//
		// {
		//   undefined1 in_w8;
		//   long unaff_x19;
		//
		//   *(undefined1 *)(unaff_x19 + 0x20) = in_w8;
		//   return;
		// }
	}

	// RVA: 0xA044E4
	public static bool op_Inequality(JSONLazyCreator a, object b) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$op_Inequality @ 0xA044E4
		// // public static bool op_Inequality(JSONLazyCreator a, object b) { }
		//
		// void FUN_00a044e4(void)
		//
		// {
		//   undefined *puVar1;
		//
		//   if ((DAT_014f0e84 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01443bf8);
		//     DAT_014f0e84 = 1;
		//   }
		//   puVar1 = PTR_DAT_014527f0;
		//   **(undefined8 **)(*(long *)PTR_DAT_014527f0 + 0xb8) = 10000000;
		//   *(undefined1 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = 1;
		//   return;
		// }
	}

	// RVA: 0xA044FC
	public override bool Equals(object obj) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$Equals @ 0xA044FC
		// // public override bool Equals(object obj) { }
		//
		// void FUN_00a044fc(undefined4 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   long unaff_x19;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x19 + 0xe84) = 1;
		//   puVar1 = PTR_DAT_014527f0;
		//   **(undefined8 **)(*(long *)PTR_DAT_014527f0 + 0xb8) = 10000000;
		//   *(undefined1 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = 1;
		//   return;
		// }
	}

	// RVA: 0xA04514
	public override int GetHashCode() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$GetHashCode @ 0xA04514
		// // public override int GetHashCode() { }
		//
		// void FUN_00a04514(long *param_1)
		//
		// {
		//   **(undefined8 **)(*param_1 + 0xb8) = 10000000;
		//   *(undefined1 *)(*(long *)(*param_1 + 0xb8) + 8) = 1;
		//   return;
		// }
	}

	// RVA: 0xA04524
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$ToString @ 0xA04524
		// // public override string ToString() { }
		//
		// void FUN_00a04524(long *param_1)
		//
		// {
		//   undefined8 *in_x9;
		//   undefined8 in_x10;
		//
		//   *in_x9 = in_x10;
		//   *(undefined1 *)(*(long *)(*param_1 + 0xb8) + 8) = 1;
		//   return;
		// }
	}

	// RVA: 0xA0456C
	public override string ToString(string aPrefix) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$ToString @ 0xA0456C
		// // public override string ToString(string aPrefix) { }
		//
		// long FUN_00a0456c(ulong param_1,long param_2)
		//
		// {
		//   int iVar1;
		//   undefined *puVar2;
		//   ushort uVar3;
		//   short sVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   undefined8 uVar7;
		//   long lVar8;
		//   undefined1 *unaff_x19;
		//   int unaff_w20;
		//   int unaff_w21;
		//   int iVar9;
		//   long unaff_x23;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142d820);
		//     *(undefined1 *)(unaff_x23 + 0xe85) = 1;
		//   }
		//   iVar9 = unaff_w21 + -1;
		//   do {
		//     if (iVar9 < unaff_w20) {
		// LAB_00a04618:
		//       if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_00bd86c0(param_2,unaff_w20,unaff_w21 - unaff_w20,0);
		// LAB_00a0463c:
		//       puVar2 = PTR_DAT_01452528;
		//       uVar6 = thunk_FUN_00bd73c0(lVar5,*(undefined8 *)PTR_DAT_01452528,0);
		//       if (((uVar6 & 1) != 0) ||
		//          (uVar6 = thunk_FUN_00bd73c0(lVar5,*(undefined8 *)PTR_DAT_01447758,0), (uVar6 & 1) != 0)) {
		//         *unaff_x19 = 1;
		//         lVar5 = *(long *)puVar2;
		//       }
		//       return lVar5;
		//     }
		//     if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00bd4a18(param_2,iVar9,0);
		//     if (0x40 < uVar3) {
		//       if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_00bd4a18(param_2,iVar9,0);
		//       if (uVar3 < 0x5b) {
		//         if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar5 = FUN_00bd86c0(param_2,unaff_w20,unaff_w21 - unaff_w20,0);
		//         lVar8 = *(long *)PTR_DAT_01450130;
		//         if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar8);
		//         }
		//         uVar7 = FUN_00b62104(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar5 = FUN_00bdb3a0(lVar5,uVar7,0);
		//         if (lVar5 != 0) goto LAB_00a0463c;
		//         goto LAB_00a04618;
		//       }
		//     }
		//     if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar4 = FUN_00bd4a18(param_2,iVar9,0);
		//     iVar1 = iVar9;
		//     if (sVar4 != 0x3a) {
		//       iVar1 = unaff_w21;
		//     }
		//     iVar9 = iVar9 + -1;
		//     unaff_w21 = iVar1;
		//   } while( true );
		// }
	}

	// RVA: 0xA045B4
	public override int get_AsInt() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_AsInt @ 0xA045B4
		// // public override int get_AsInt() { }
		//
		// long FUN_00a045b4(void)
		//
		// {
		//   undefined *puVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   undefined8 uVar6;
		//   uint in_w8;
		//   long lVar7;
		//   undefined1 *unaff_x19;
		//   int unaff_w20;
		//   long unaff_x22;
		//   int unaff_w23;
		//
		//   while (in_w8 < 0x41) {
		// LAB_00a045e4:
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     unaff_w23 = unaff_w23 + -1;
		//     if (unaff_w23 < unaff_w20) goto LAB_00a04618;
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00bd4a18();
		//     in_w8 = uVar3 & 0xffff;
		//   }
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = FUN_00bd4a18();
		//   if (0x5a < uVar2) goto LAB_00a045e4;
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_00bd86c0();
		//   lVar7 = *(long *)PTR_DAT_01450130;
		//   if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar7);
		//   }
		//   uVar6 = FUN_00b62104(0);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_00bdb3a0(lVar4,uVar6,0);
		//   if (lVar4 != 0) goto LAB_00a0463c;
		// LAB_00a04618:
		//   if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_00bd86c0();
		// LAB_00a0463c:
		//   puVar1 = PTR_DAT_01452528;
		//   uVar5 = thunk_FUN_00bd73c0(lVar4,*(undefined8 *)PTR_DAT_01452528,0);
		//   if (((uVar5 & 1) != 0) ||
		//      (uVar5 = thunk_FUN_00bd73c0(lVar4,*(undefined8 *)PTR_DAT_01447758,0), (uVar5 & 1) != 0)) {
		//     *unaff_x19 = 1;
		//     lVar4 = *(long *)puVar1;
		//   }
		//   return lVar4;
		// }
	}

	// RVA: 0xA04638
	public override void set_AsInt(int value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$set_AsInt @ 0xA04638
		// // public override void set_AsInt(int value) { }
		//
		// undefined8 FUN_00a04638(undefined8 param_1)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   undefined1 *unaff_x19;
		//
		//   puVar1 = PTR_DAT_01452528;
		//   uVar2 = thunk_FUN_00bd73c0(param_1,*(undefined8 *)PTR_DAT_01452528,0);
		//   if (((uVar2 & 1) != 0) ||
		//      (uVar2 = thunk_FUN_00bd73c0(param_1,*(undefined8 *)PTR_DAT_01447758,0), (uVar2 & 1) != 0)) {
		//     *unaff_x19 = 1;
		//     param_1 = *(undefined8 *)puVar1;
		//   }
		//   return param_1;
		// }
	}

	// RVA: 0xA046C0
	public override float get_AsFloat() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_AsFloat @ 0xA046C0
		// // public override float get_AsFloat() { }
		//
		// long FUN_00a046c0(long *param_1,long param_2)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined1 *unaff_x19;
		//   long unaff_x22;
		//
		//   lVar4 = *param_1;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar3 = FUN_00b62104(0);
		//   if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar4 = FUN_00bdb3a0(param_2,uVar3,0);
		//   if (lVar4 == 0) {
		//     if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = FUN_00bd86c0();
		//   }
		//   puVar1 = PTR_DAT_01452528;
		//   uVar2 = thunk_FUN_00bd73c0(lVar4,*(undefined8 *)PTR_DAT_01452528,0);
		//   if (((uVar2 & 1) != 0) ||
		//      (uVar2 = thunk_FUN_00bd73c0(lVar4,*(undefined8 *)PTR_DAT_01447758,0), (uVar2 & 1) != 0)) {
		//     *unaff_x19 = 1;
		//     lVar4 = *(long *)puVar1;
		//   }
		//   return lVar4;
		// }
	}

	// RVA: 0xA04744
	public override void set_AsFloat(float value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$set_AsFloat @ 0xA04744
		// // public override void set_AsFloat(float value) { }
		//
		// undefined4
		// FUN_00a04744(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5,
		//             uint param_6)
		//
		// {
		//   ushort uVar1;
		//   ushort *puVar2;
		//   ushort *in_x9;
		//   ushort *puVar3;
		//   uint uVar4;
		//   ushort *in_x10;
		//   ushort *puVar5;
		//   long in_x11;
		//   ulong in_x12;
		//   ulong in_x13;
		//
		//   while( true ) {
		//     uVar4 = (uint)in_x13;
		//     if (0x7f < uVar4) {
		//       return 0;
		//     }
		//     puVar3 = in_x9;
		//     if ((((uVar4 == 0x2f) || (uVar4 == 0x5c)) ||
		//         (((param_6 & 1) != 0 && ((uVar4 < 0x40 && ((in_x11 << (in_x13 & 0x3f) & in_x12) != 0))))))
		//        || (in_x9 = in_x9 + 1, puVar3 = param_1, param_1 <= in_x9)) break;
		//     in_x13 = (ulong)*in_x9;
		//   }
		//   puVar5 = in_x10;
		//   if (in_x10 == puVar3) {
		//     return 0;
		//   }
		//   do {
		//     for (; (in_x10 < puVar3 && (*in_x10 != 0x2e)); in_x10 = in_x10 + 1) {
		//     }
		//     if (puVar5 == in_x10) {
		//       return 0;
		//     }
		//     if (0x7f < (long)in_x10 - (long)puVar5) {
		//       return 0;
		//     }
		//     uVar1 = *puVar5;
		//     if ((0x19 < uVar1 - 0x61) && (9 < (uVar1 - 0x30 & 0xffff))) {
		//       if (0x19 < uVar1 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = 1;
		//     }
		//     while (puVar2 = puVar5 + 1, puVar2 < in_x10) {
		//       uVar1 = *puVar2;
		//       puVar5 = puVar2;
		//       if ((((0x19 < uVar1 - 0x61) && (9 < (uVar1 - 0x30 & 0xffff))) &&
		//           (uVar4 = (uint)uVar1, uVar4 != 0x2d)) && (uVar4 != 0x5f)) {
		//         if (0x19 < uVar4 - 0x41) {
		//           return 0;
		//         }
		//         *param_5 = 1;
		//       }
		//     }
		//     in_x10 = puVar5 + 2;
		//     puVar5 = in_x10;
		//   } while (in_x10 < puVar3);
		//   param_2 = (long)puVar3 - param_2;
		//   if (param_2 < 0) {
		//     param_2 = param_2 + 1;
		//   }
		//   *param_4 = (uint)param_2 >> 1 & 0xffff;
		//   return 1;
		// }
	}

	// RVA: 0xA047CC
	public override double get_AsDouble() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_AsDouble @ 0xA047CC
		// // public override double get_AsDouble() { }
		//
		// undefined4 FUN_00a047cc(long param_1,undefined8 param_2,uint *param_3,undefined1 *param_4)
		//
		// {
		//   ushort uVar1;
		//   ushort *puVar2;
		//   char in_NG;
		//   undefined1 in_ZR;
		//   char in_OV;
		//   undefined4 in_w8;
		//   ushort *in_x9;
		//   uint uVar3;
		//   ushort *in_x10;
		//   undefined1 in_w11;
		//   ushort *in_x12;
		//   long lVar4;
		//
		//   while( true ) {
		//     if (!(bool)in_ZR && in_NG == in_OV) {
		//       return in_w8;
		//     }
		//     uVar1 = *in_x10;
		//     if ((0x19 < uVar1 - 0x61) && (9 < (uVar1 - 0x30 & 0xffff))) {
		//       if (0x19 < uVar1 - 0x41) {
		//         return 0;
		//       }
		//       *param_4 = in_w11;
		//     }
		//     while (puVar2 = in_x10 + 1, puVar2 < in_x12) {
		//       uVar1 = *puVar2;
		//       in_x10 = puVar2;
		//       if ((((0x19 < uVar1 - 0x61) && (9 < (uVar1 - 0x30 & 0xffff))) &&
		//           (uVar3 = (uint)uVar1, uVar3 != 0x2d)) && (uVar3 != 0x5f)) {
		//         if (0x19 < uVar3 - 0x41) {
		//           return 0;
		//         }
		//         *param_4 = in_w11;
		//       }
		//     }
		//     in_x10 = in_x10 + 2;
		//     in_x12 = in_x10;
		//     if (in_x9 <= in_x10) break;
		//     for (; (in_x12 < in_x9 && (*in_x12 != 0x2e)); in_x12 = in_x12 + 1) {
		//     }
		//     in_w8 = 0;
		//     if (in_x10 == in_x12) {
		//       return 0;
		//     }
		//     lVar4 = (long)in_x12 - (long)in_x10;
		//     in_OV = SBORROW8(lVar4,0x7f);
		//     in_NG = lVar4 + -0x7f < 0;
		//     in_ZR = lVar4 == 0x7f;
		//   }
		//   param_1 = (long)in_x9 - param_1;
		//   if (param_1 < 0) {
		//     param_1 = param_1 + 1;
		//   }
		//   *param_3 = (uint)param_1 >> 1 & 0xffff;
		//   return 1;
		// }
	}

	// RVA: 0xA04850
	public override void set_AsDouble(double value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$set_AsDouble @ 0xA04850
		// // public override void set_AsDouble(double value) { }
		//
		// undefined4
		// FUN_00a04850(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   ushort uVar1;
		//   ushort *in_x9;
		//   uint uVar2;
		//   ushort *puVar3;
		//   undefined1 in_w11;
		//   ushort *in_x12;
		//
		//   do {
		//     if (in_x12 <= param_1) {
		//       puVar3 = param_1 + 1;
		//       while( true ) {
		//         in_x12 = puVar3;
		//         if (in_x9 <= puVar3) {
		//           param_2 = (long)in_x9 - param_2;
		//           if (param_2 < 0) {
		//             param_2 = param_2 + 1;
		//           }
		//           *param_4 = (uint)param_2 >> 1 & 0xffff;
		//           return 1;
		//         }
		//         for (; (in_x12 < in_x9 && (*in_x12 != 0x2e)); in_x12 = in_x12 + 1) {
		//         }
		//         if (puVar3 == in_x12) {
		//           return 0;
		//         }
		//         if (0x7f < (long)in_x12 - (long)puVar3) {
		//           return 0;
		//         }
		//         param_1 = puVar3 + 1;
		//         uVar1 = *puVar3;
		//         if ((0x19 < uVar1 - 0x61) && (9 < (uVar1 - 0x30 & 0xffff))) {
		//           if (0x19 < uVar1 - 0x41) {
		//             return 0;
		//           }
		//           *param_5 = in_w11;
		//         }
		//         if (param_1 < in_x12) break;
		//         puVar3 = puVar3 + 2;
		//       }
		//     }
		//     uVar1 = *param_1;
		//     if ((((0x19 < uVar1 - 0x61) && (9 < (uVar1 - 0x30 & 0xffff))) &&
		//         (uVar2 = (uint)uVar1, uVar2 != 0x2d)) && (uVar2 != 0x5f)) {
		//       if (0x19 < uVar2 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = in_w11;
		//     }
		//     param_1 = param_1 + 1;
		//   } while( true );
		// }
	}

	// RVA: 0xA048D8
	public override bool get_AsBool() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_AsBool @ 0xA048D8
		// // public override bool get_AsBool() { }
		//
		// undefined8 FUN_00a048d8(void)
		//
		// {
		//   return 0;
		// }
	}

	// RVA: 0xA0495C
	public override void set_AsBool(bool value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$set_AsBool @ 0xA0495C
		// // public override void set_AsBool(bool value) { }
		//
		// undefined8
		// FUN_00a0495c(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5,
		//             uint param_6)
		//
		// {
		//   ushort uVar1;
		//   bool bVar2;
		//   ushort *puVar3;
		//   ushort *puVar4;
		//   bool in_ZR;
		//   bool in_CY;
		//   ushort *puVar5;
		//   ushort *in_x9;
		//   ushort *in_x10;
		//   int iVar6;
		//   int iVar7;
		//   uint uVar8;
		//
		//   puVar5 = in_x9;
		//   if (in_CY && !in_ZR) {
		//     do {
		//       uVar1 = *puVar5;
		//       param_1 = puVar5;
		//       if (((uVar1 == 0x2f) || (uVar1 == 0x5c)) ||
		//          (((param_6 & 1) != 0 &&
		//           ((uVar1 < 0x40 && ((1L << ((ulong)uVar1 & 0x3f) & 0x8400000800000000U) != 0)))))) break;
		//       puVar5 = puVar5 + 1;
		//       param_1 = in_x10;
		//     } while (puVar5 < in_x10);
		//   }
		//   if (in_x9 == param_1) {
		//     return 0;
		//   }
		//   do {
		//     puVar5 = in_x9;
		//     if (in_x9 < param_1) {
		//       iVar7 = 0;
		//       bVar2 = false;
		//       do {
		//         uVar1 = *puVar5;
		//         if (uVar1 < 0xff0e) {
		//           if ((uVar1 == 0x2e) || (uVar1 == 0x3002)) break;
		//         }
		//         else if ((uVar1 == 0xff0e) || (uVar1 == 0xff61)) break;
		//         iVar6 = 1;
		//         if (0xff < uVar1) {
		//           iVar6 = 2;
		//         }
		//         puVar5 = puVar5 + 1;
		//         iVar7 = iVar6 + iVar7;
		//         bVar2 = (bool)(bVar2 | 0x9f < uVar1);
		//       } while (puVar5 < param_1);
		//     }
		//     else {
		//       bVar2 = false;
		//       iVar7 = 0;
		//     }
		//     if (in_x9 == puVar5) {
		//       return 0;
		//     }
		//     iVar6 = iVar7 + 4;
		//     if (!bVar2) {
		//       iVar6 = iVar7;
		//     }
		//     if (0x3f < iVar6) {
		//       return 0;
		//     }
		//     if (((*in_x9 < 0xa0) && (uVar8 = (uint)*in_x9, 0x19 < uVar8 - 0x61)) &&
		//        (9 < (uVar8 - 0x30 & 0xffff))) {
		//       if (0x19 < uVar8 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = 1;
		//     }
		//     puVar4 = in_x9 + 2;
		//     puVar3 = in_x9 + 1;
		//     while (in_x9 = puVar4, puVar3 < puVar5) {
		//       uVar8 = (uint)*puVar3;
		//       if (((uVar8 < 0xa0) && (0x19 < uVar8 - 0x61)) &&
		//          ((9 < (uVar8 - 0x30 & 0xffff) && ((uVar8 != 0x2d && (uVar8 != 0x5f)))))) {
		//         if (0x19 < uVar8 - 0x41) {
		//           return 0;
		//         }
		//         *param_5 = 1;
		//       }
		//       puVar4 = in_x9 + 1;
		//       puVar3 = in_x9;
		//     }
		//     if (param_1 <= in_x9) {
		//       param_2 = (long)param_1 - param_2;
		//       if (param_2 < 0) {
		//         param_2 = param_2 + 1;
		//       }
		//       *param_4 = (uint)param_2 >> 1 & 0xffff;
		//       return 1;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA049E4
	public override JSONArray get_AsArray() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_AsArray @ 0xA049E4
		// // public override JSONArray get_AsArray() { }
		//
		// undefined8
		// FUN_00a049e4(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   ushort *puVar2;
		//   ushort *puVar3;
		//   char in_NG;
		//   undefined1 in_ZR;
		//   char in_OV;
		//   ushort *in_x9;
		//   uint in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int in_w16;
		//   byte in_w17;
		//   uint uVar4;
		//   uint in_w18;
		//
		//   do {
		//     if ((bool)in_ZR || in_NG != in_OV) {
		//       if ((in_w18 == 0x2e) || (in_w18 == in_w11)) goto LAB_00a04a40;
		// LAB_00a04a0c:
		//       iVar1 = in_w12;
		//       if (0xff < in_w18) {
		//         iVar1 = in_w12 + 1;
		//       }
		//       in_x15 = in_x15 + 1;
		//       in_w16 = iVar1 + in_w16;
		//       in_w17 = in_w17 | 0x9f < in_w18;
		//       if (param_1 <= in_x15) goto LAB_00a04a40;
		//     }
		//     else {
		//       if ((in_w18 != in_w13) && (in_w18 != in_w14)) goto LAB_00a04a0c;
		// LAB_00a04a40:
		//       while( true ) {
		//         if (in_x9 == in_x15) {
		//           return 0;
		//         }
		//         iVar1 = in_w16 + 4;
		//         if ((in_w17 & 1) == 0) {
		//           iVar1 = in_w16;
		//         }
		//         if (0x3f < iVar1) {
		//           return 0;
		//         }
		//         if (((*in_x9 < 0xa0) && (uVar4 = (uint)*in_x9, 0x19 < uVar4 - 0x61)) &&
		//            (9 < (uVar4 - 0x30 & 0xffff))) {
		//           if (0x19 < uVar4 - 0x41) {
		//             return 0;
		//           }
		//           *param_5 = (char)in_w12;
		//         }
		//         puVar3 = in_x9 + 2;
		//         puVar2 = in_x9 + 1;
		//         while (in_x9 = puVar3, puVar2 < in_x15) {
		//           uVar4 = (uint)*puVar2;
		//           if (((uVar4 < 0xa0) && (0x19 < uVar4 - 0x61)) &&
		//              ((9 < (uVar4 - 0x30 & 0xffff) && ((uVar4 != 0x2d && (uVar4 != 0x5f)))))) {
		//             if (0x19 < uVar4 - 0x41) {
		//               return 0;
		//             }
		//             *param_5 = (char)in_w12;
		//           }
		//           puVar3 = in_x9 + 1;
		//           puVar2 = in_x9;
		//         }
		//         if (param_1 <= in_x9) {
		//           param_2 = (long)param_1 - param_2;
		//           if (param_2 < 0) {
		//             param_2 = param_2 + 1;
		//           }
		//           *param_4 = (uint)param_2 >> 1 & 0xffff;
		//           return 1;
		//         }
		//         in_x15 = in_x9;
		//         if (in_x9 < param_1) break;
		//         in_w17 = 0;
		//         in_w16 = 0;
		//       }
		//       in_w16 = 0;
		//       in_w17 = 0;
		//     }
		//     in_w18 = (uint)*in_x15;
		//     uVar4 = (uint)*in_x15;
		//     in_OV = SBORROW4(uVar4,in_w10);
		//     in_NG = (int)(uVar4 - in_w10) < 0;
		//     in_ZR = uVar4 == in_w10;
		//   } while( true );
		// }
	}

	// RVA: 0xA04A4C
	public override JSONClass get_AsObject() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONLazyCreator$$get_AsObject @ 0xA04A4C
		// // public override JSONClass get_AsObject() { }
		//
		// undefined8
		// FUN_00a04a4c(ushort *param_1,long param_2,undefined8 param_3,uint *param_4,undefined1 *param_5)
		//
		// {
		//   int iVar1;
		//   ushort *puVar2;
		//   ushort *puVar3;
		//   ushort *in_x9;
		//   int in_w10;
		//   uint in_w11;
		//   int in_w12;
		//   uint in_w13;
		//   uint in_w14;
		//   ushort *in_x15;
		//   int in_w16;
		//   byte in_w17;
		//   uint uVar4;
		//   int in_w18;
		//
		//   do {
		//     if ((in_w17 & 1) == 0) {
		//       in_w18 = in_w16;
		//     }
		//     if (0x3f < in_w18) {
		//       return 0;
		//     }
		//     if (((*in_x9 < 0xa0) && (uVar4 = (uint)*in_x9, 0x19 < uVar4 - 0x61)) &&
		//        (9 < (uVar4 - 0x30 & 0xffff))) {
		//       if (0x19 < uVar4 - 0x41) {
		//         return 0;
		//       }
		//       *param_5 = (char)in_w12;
		//     }
		//     puVar3 = in_x9 + 2;
		//     puVar2 = in_x9 + 1;
		//     while (in_x9 = puVar3, puVar2 < in_x15) {
		//       uVar4 = (uint)*puVar2;
		//       if (((uVar4 < 0xa0) && (0x19 < uVar4 - 0x61)) &&
		//          ((9 < (uVar4 - 0x30 & 0xffff) && ((uVar4 != 0x2d && (uVar4 != 0x5f)))))) {
		//         if (0x19 < uVar4 - 0x41) {
		//           return 0;
		//         }
		//         *param_5 = (char)in_w12;
		//       }
		//       puVar3 = in_x9 + 1;
		//       puVar2 = in_x9;
		//     }
		//     if (param_1 <= in_x9) {
		//       param_2 = (long)param_1 - param_2;
		//       if (param_2 < 0) {
		//         param_2 = param_2 + 1;
		//       }
		//       *param_4 = (uint)param_2 >> 1 & 0xffff;
		//       return 1;
		//     }
		//     in_x15 = in_x9;
		//     if (in_x9 < param_1) {
		//       in_w16 = 0;
		//       in_w17 = 0;
		//       do {
		//         uVar4 = (uint)*in_x15;
		//         if (in_w10 < (int)(uint)*in_x15) {
		//           if ((uVar4 == in_w13) || (uVar4 == in_w14)) break;
		//         }
		//         else if ((uVar4 == 0x2e) || (uVar4 == in_w11)) break;
		//         iVar1 = in_w12;
		//         if (0xff < uVar4) {
		//           iVar1 = in_w12 + 1;
		//         }
		//         in_x15 = in_x15 + 1;
		//         in_w16 = iVar1 + in_w16;
		//         in_w17 = in_w17 | 0x9f < uVar4;
		//       } while (in_x15 < param_1);
		//     }
		//     else {
		//       in_w17 = 0;
		//       in_w16 = 0;
		//     }
		//     if (in_x9 == in_x15) {
		//       return 0;
		//     }
		//     in_w18 = in_w16 + 4;
		//   } while( true );
		// }
	}
}
}
