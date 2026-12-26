// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4225 | Namespace: SimpleJSON | Type: JSONArray
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace SimpleJSON
{
[DefaultMemberAttribute]
public class JSONArray : JSONNode, IEnumerable
{
	// Fields
	private List<JSONNode> m_List; // 0x10

	// Properties
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Childs { get; }

	// Methods

	// RVA: 0xA00B7C
	public override JSONNode get_Item(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$get_Item @ 0xA00B7C
		// // public override JSONNode get_Item(int aIndex) { }
		//
		// undefined8 FUN_00a00b7c(undefined8 *param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   undefined8 unaff_x19;
		//
		//   uVar2 = thunk_FUN_00bd73c0(param_2,*param_1);
		//   uVar1 = *(undefined8 *)PTR_DAT_0145e6f0;
		//   if ((uVar2 & 1) == 0) {
		//     uVar1 = unaff_x19;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0xA00C78
	public override void set_Item(int aIndex, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$set_Item @ 0xA00C78
		// // public override void set_Item(int aIndex, JSONNode value) { }
		//
		// undefined8 FUN_00a00c78(uint param_1)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   uint in_w8;
		//   undefined8 unaff_x19;
		//   undefined8 uVar3;
		//
		//   puVar1 = PTR_DAT_01449338;
		//   uVar3 = unaff_x19;
		//   if (param_1 == (in_w8 & 0xffff | 0x69110000)) {
		//     uVar2 = thunk_FUN_00bd73c0();
		//     uVar3 = *(undefined8 *)puVar1;
		//     if ((uVar2 & 1) == 0) {
		//       uVar3 = unaff_x19;
		//     }
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0xA00D54
	public override JSONNode get_Item(string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$get_Item @ 0xA00D54
		// // public override JSONNode get_Item(string aKey) { }
		//
		// void FUN_00a00d54(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA00DB8
	public override void set_Item(string aKey, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$set_Item @ 0xA00DB8
		// // public override void set_Item(string aKey, JSONNode value) { }
		//
		// void FUN_00a00db8(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c();
		// }
	}

	// RVA: 0xA00E28
	public override int get_Count() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$get_Count @ 0xA00E28
		// // public override int get_Count() { }
		//
		// void FUN_00a00e28(void)
		//
		// {
		//   long *unaff_x19;
		//
		//   (**(code **)(*unaff_x19 + 0x1a8))();
		//   if (((*(byte *)(*(long *)PTR_DAT_0144f198 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144f198 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007d6594();
		//   return;
		// }
	}

	// RVA: 0xA00E88
	public override void Add(string aKey, JSONNode aItem) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$Add @ 0xA00E88
		// // public override void Add(string aKey, JSONNode aItem) { }
		//
		// void FUN_00a00e88(long param_1,ulong param_2)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   uint *puVar6;
		//   long *plVar7;
		//   long unaff_x21;
		//   char cStack000000000000000c;
		//   undefined8 in_stack_00000018;
		//
		//   if ((*(byte *)(unaff_x21 + 0xe57) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014452b0);
		//     *(undefined1 *)(unaff_x21 + 0xe57) = 1;
		//   }
		//   if ((param_2 & 1) != 0) {
		//     cStack000000000000000c = '\0';
		//                     /* try { // try from 00a00ebc to 00a00ecb has its CatchHandler @ 00a01168 */
		//     FUN_00b88950(param_1,&stack0x0000000c,0);
		//     puVar1 = PTR_DAT_014389a0;
		//     plVar7 = *(long **)(param_1 + 0x18);
		//     if (plVar7 != (long *)0x0) {
		//       lVar4 = *plVar7;
		//       if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_014389a0) {
		//             puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//             goto LAB_00a00f30;
		//           }
		//           uVar5 = uVar5 + 1;
		//           puVar6 = puVar6 + 4;
		//         } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//       }
		//                     /* try { // try from 00a00f14 to 00a00f3b has its CatchHandler @ 00a0116c */
		//       puVar2 = (undefined8 *)FUN_004ebb78(plVar7,*(long *)PTR_DAT_014389a0,0);
		// LAB_00a00f30:
		//       lVar4 = (*(code *)*puVar2)(plVar7,puVar2[1]);
		//       if (lVar4 != 0) {
		//         plVar7 = *(long **)(param_1 + 0x18);
		//         if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a00f48 to 00a00fb3 has its CatchHandler @ 00a01164 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar4 = *plVar7;
		//         if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar6 + -2) == *(long *)puVar1) {
		//               puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//               goto LAB_00a00fa4;
		//             }
		//             uVar5 = uVar5 + 1;
		//             puVar6 = puVar6 + 4;
		//           } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78(plVar7,*(long *)puVar1,0);
		// LAB_00a00fa4:
		//         plVar7 = (long *)(*(code *)*puVar2)(plVar7,puVar2[1]);
		//         if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a00fb8 to 00a0102b has its CatchHandler @ 00a01160 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar4 = *plVar7;
		//         if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//           uVar5 = 0;
		//           puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_0145b190) {
		//               puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//               goto LAB_00a0101c;
		//             }
		//             uVar5 = uVar5 + 1;
		//             puVar6 = puVar6 + 4;
		//           } while (uVar5 < *(ushort *)(lVar4 + 0x11e));
		//         }
		//         puVar2 = (undefined8 *)FUN_004ebb78(plVar7,*(long *)PTR_DAT_0145b190,0);
		// LAB_00a0101c:
		//         (*(code *)*puVar2)(plVar7,param_1,puVar2[1]);
		//       }
		//     }
		//     puVar1 = PTR_DAT_01459c98;
		//     plVar7 = *(long **)(param_1 + 0x20);
		//     if (plVar7 != (long *)0x0) {
		//       lVar4 = *(long *)PTR_DAT_01459c98;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//                     /* try { // try from 00a01050 to 00a01053 has its CatchHandler @ 00a01134 */
		//         FUN_005013d0();
		//         lVar4 = *(long *)puVar1;
		//       }
		//                     /* try { // try from 00a01060 to 00a0106b has its CatchHandler @ 00a0115c */
		//       plVar7 = (long *)FUN_00a01194(plVar7,**(undefined8 **)(lVar4 + 0xb8));
		//       puVar1 = PTR_DAT_01446b80;
		//       if (plVar7 != (long *)0x0) {
		//         if (*plVar7 != *(long *)PTR_DAT_014203a0) {
		//                     /* try { // try from 00a0108c to 00a01093 has its CatchHandler @ 00a01158 */
		//           FUN_005555dc(&stack0x00000018,*(undefined8 *)(*plVar7 + 0x40));
		//                     /* try { // try from 00a01098 to 00a0109b has its CatchHandler @ 00a01140 */
		//           uVar3 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 00a0109c to 00a010a7 has its CatchHandler @ 00a0113c */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar3,0,0);
		//         }
		//         lVar4 = *(long *)PTR_DAT_01446b80;
		//         if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//                     /* try { // try from 00a010d0 to 00a010d3 has its CatchHandler @ 00a01130 */
		//           FUN_005013d0();
		//           lVar4 = *(long *)puVar1;
		//         }
		//                     /* try { // try from 00a010e0 to 00a010ef has its CatchHandler @ 00a01138 */
		//         FUN_007d4e30(plVar7,param_1,**(undefined8 **)(lVar4 + 0xb8),0);
		//         plVar7 = (long *)0x0;
		//       }
		//     }
		//     if (cStack000000000000000c != '\0') {
		//       thunk_FUN_005529fc(param_1,0);
		//     }
		//     if (plVar7 != (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(plVar7,0,0);
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0xA00EF8
	public override JSONNode Remove(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$Remove @ 0xA00EF8
		// // public override JSONNode Remove(int aIndex) { }
		//
		// void FUN_00a00ef8(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   ulong in_x9;
		//   ulong in_x10;
		//   ulong uVar5;
		//   uint *in_x11;
		//   uint *puVar6;
		//   long unaff_x19;
		//   long *plVar7;
		//   long *unaff_x21;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000018;
		//
		//   do {
		//     if (*(long *)(in_x11 + -2) == param_3) {
		//       puVar2 = (undefined8 *)(param_1 + (ulong)*in_x11 * 0x10 + 0x128);
		//       goto LAB_00a00f30;
		//     }
		//     in_x10 = in_x10 + 1;
		//     in_x11 = in_x11 + 4;
		//   } while (in_x10 < in_x9);
		//                     /* try { // try from 00a00f14 to 00a00f3b has its CatchHandler @ 00a0116c */
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a00f30:
		//   lVar3 = (*(code *)*puVar2)();
		//   if (lVar3 != 0) {
		//     plVar7 = *(long **)(unaff_x19 + 0x18);
		//     if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a00f48 to 00a00fb3 has its CatchHandler @ 00a01164 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *plVar7;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       puVar6 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar6 + -2) == *unaff_x21) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar6 * 0x10 + 0x128);
		//           goto LAB_00a00fa4;
		//         }
		//         uVar5 = uVar5 + 1;
		//         puVar6 = puVar6 + 4;
		//       } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar7,*unaff_x21,0);
		// LAB_00a00fa4:
		//     plVar7 = (long *)(*(code *)*puVar2)(plVar7,puVar2[1]);
		//     if (plVar7 == (long *)0x0) {
		//                     /* try { // try from 00a00fb8 to 00a0102b has its CatchHandler @ 00a01160 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = *plVar7;
		//     if ((ulong)*(ushort *)(lVar3 + 0x11e) != 0) {
		//       uVar5 = 0;
		//       puVar6 = (uint *)(*(long *)(lVar3 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_0145b190) {
		//           puVar2 = (undefined8 *)(lVar3 + (ulong)*puVar6 * 0x10 + 0x128);
		//           goto LAB_00a0101c;
		//         }
		//         uVar5 = uVar5 + 1;
		//         puVar6 = puVar6 + 4;
		//       } while (uVar5 < *(ushort *)(lVar3 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(plVar7,*(long *)PTR_DAT_0145b190,0);
		// LAB_00a0101c:
		//     (*(code *)*puVar2)(plVar7);
		//   }
		//   puVar1 = PTR_DAT_01459c98;
		//   plVar7 = *(long **)(unaff_x19 + 0x20);
		//   if (plVar7 != (long *)0x0) {
		//     lVar3 = *(long *)PTR_DAT_01459c98;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//                     /* try { // try from 00a01050 to 00a01053 has its CatchHandler @ 00a01134 */
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//                     /* try { // try from 00a01060 to 00a0106b has its CatchHandler @ 00a0115c */
		//     plVar7 = (long *)FUN_00a01194(plVar7,**(undefined8 **)(lVar3 + 0xb8));
		//     if (plVar7 != (long *)0x0) {
		//       if (*plVar7 != *(long *)PTR_DAT_014203a0) {
		//                     /* try { // try from 00a0108c to 00a01093 has its CatchHandler @ 00a01158 */
		//         FUN_005555dc(&stack0x00000018,*(undefined8 *)(*plVar7 + 0x40));
		//                     /* try { // try from 00a01098 to 00a0109b has its CatchHandler @ 00a01140 */
		//         uVar4 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 00a0109c to 00a010a7 has its CatchHandler @ 00a0113c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_01446b80 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01446b80 + 0xd8) == 0)) {
		//                     /* try { // try from 00a010d0 to 00a010d3 has its CatchHandler @ 00a01130 */
		//         FUN_005013d0();
		//       }
		//                     /* try { // try from 00a010e0 to 00a010ef has its CatchHandler @ 00a01138 */
		//       FUN_007d4e30(plVar7);
		//       plVar7 = (long *)0x0;
		//     }
		//   }
		//   if (in_stack_00000008._4_1_ != '\0') {
		//     thunk_FUN_005529fc();
		//   }
		//   if (plVar7 != (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(plVar7,0,0);
		//   }
		//   return;
		// }
	}

	// RVA: 0xA00FD4
	public override JSONNode Remove(JSONNode aNode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$Remove @ 0xA00FD4
		// // public override JSONNode Remove(JSONNode aNode) { }
		//
		// void FUN_00a00fd4(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   ulong in_x9;
		//   ulong uVar5;
		//   uint *puVar6;
		//   long unaff_x19;
		//   long *plVar7;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000018;
		//
		//   if (in_x9 != 0) {
		//     uVar5 = 0;
		//     puVar6 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar6 + -2) == param_3) {
		//         puVar2 = (undefined8 *)(param_1 + (ulong)*puVar6 * 0x10 + 0x128);
		//         goto LAB_00a0101c;
		//       }
		//       uVar5 = uVar5 + 1;
		//       puVar6 = puVar6 + 4;
		//     } while (uVar5 < in_x9);
		//   }
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		// LAB_00a0101c:
		//   (*(code *)*puVar2)();
		//   puVar1 = PTR_DAT_01459c98;
		//   plVar7 = *(long **)(unaff_x19 + 0x20);
		//   if (plVar7 != (long *)0x0) {
		//     lVar3 = *(long *)PTR_DAT_01459c98;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//                     /* try { // try from 00a01050 to 00a01053 has its CatchHandler @ 00a01134 */
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//                     /* try { // try from 00a01060 to 00a0106b has its CatchHandler @ 00a0115c */
		//     plVar7 = (long *)FUN_00a01194(plVar7,**(undefined8 **)(lVar3 + 0xb8));
		//     if (plVar7 != (long *)0x0) {
		//       if (*plVar7 != *(long *)PTR_DAT_014203a0) {
		//                     /* try { // try from 00a0108c to 00a01093 has its CatchHandler @ 00a01158 */
		//         FUN_005555dc(&stack0x00000018,*(undefined8 *)(*plVar7 + 0x40));
		//                     /* try { // try from 00a01098 to 00a0109b has its CatchHandler @ 00a01140 */
		//         uVar4 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 00a0109c to 00a010a7 has its CatchHandler @ 00a0113c */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_01446b80 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01446b80 + 0xd8) == 0)) {
		//                     /* try { // try from 00a010d0 to 00a010d3 has its CatchHandler @ 00a01130 */
		//         FUN_005013d0();
		//       }
		//                     /* try { // try from 00a010e0 to 00a010ef has its CatchHandler @ 00a01138 */
		//       FUN_007d4e30(plVar7);
		//       plVar7 = (long *)0x0;
		//     }
		//   }
		//   if (in_stack_00000008._4_1_ != '\0') {
		//     thunk_FUN_005529fc();
		//   }
		//   if (plVar7 != (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(plVar7,0,0);
		//   }
		//   return;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0xA0104C
	public override IEnumerable<JSONNode> get_Childs() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$get_Childs @ 0xA0104C
		// // public override IEnumerable<JSONNode> get_Childs() { }
		//
		// void FUN_00a0104c(void)
		//
		// {
		//   long *plVar1;
		//   undefined8 uVar2;
		//   int in_w8;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000018;
		//
		//   if (in_w8 == 0) {
		//                     /* try { // try from 00a01050 to 00a01053 has its CatchHandler @ 00a01134 */
		//     FUN_005013d0();
		//   }
		//                     /* try { // try from 00a01060 to 00a0106b has its CatchHandler @ 00a0115c */
		//   plVar1 = (long *)FUN_00a01194();
		//   if (plVar1 != (long *)0x0) {
		//     if (*plVar1 != *(long *)PTR_DAT_014203a0) {
		//                     /* try { // try from 00a0108c to 00a01093 has its CatchHandler @ 00a01158 */
		//       FUN_005555dc(&stack0x00000018,*(undefined8 *)(*plVar1 + 0x40));
		//                     /* try { // try from 00a01098 to 00a0109b has its CatchHandler @ 00a01140 */
		//       uVar2 = FUN_0051f818(in_stack_00000018);
		//                     /* try { // try from 00a0109c to 00a010a7 has its CatchHandler @ 00a0113c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (((*(byte *)(*(long *)PTR_DAT_01446b80 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446b80 + 0xd8) == 0)) {
		//                     /* try { // try from 00a010d0 to 00a010d3 has its CatchHandler @ 00a01130 */
		//       FUN_005013d0();
		//     }
		//                     /* try { // try from 00a010e0 to 00a010ef has its CatchHandler @ 00a01138 */
		//     FUN_007d4e30(plVar1);
		//     plVar1 = (long *)0x0;
		//   }
		//   if (in_stack_00000008._4_1_ != '\0') {
		//     thunk_FUN_005529fc();
		//   }
		//   if (plVar1 != (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(plVar1,0,0);
		//   }
		//   return;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0xA01108
	public IEnumerator GetEnumerator() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$GetEnumerator @ 0xA01108
		// // public IEnumerator GetEnumerator() { }
		//
		// void FUN_00a01108(void)
		//
		// {
		//   long unaff_x20;
		//
		//   if (unaff_x20 != 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c();
		//   }
		//   return;
		// }
	}

	// RVA: 0xA011A8
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$ToString @ 0xA011A8
		// // public override string ToString() { }
		//
		// undefined8 FUN_00a011a8(long *param_1,long param_2)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long unaff_x20;
		//
		//   if ((param_1 == (long *)0x0) ||
		//      (uVar1 = (**(code **)(*param_1 + 0x198))(param_1,*(undefined8 *)(*param_1 + 0x1a0)),
		//      (uVar1 & 1) != 0)) {
		//     for (lVar2 = *(long *)(unaff_x20 + 0x10); lVar2 != 0; lVar2 = *(long *)(lVar2 + 0x10)) {
		//       if (*(long *)(lVar2 + 0x18) == param_2) {
		//         return *(undefined8 *)(lVar2 + 0x20);
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA01374
	public override string ToString(string aPrefix) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$ToString @ 0xA01374
		// // public override string ToString(string aPrefix) { }
		//
		// void FUN_00a01374(undefined8 param_1,undefined8 param_2,code *UNRECOVERED_JUMPTABLE)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00a01380. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xA015A0
	public override void Serialize(BinaryWriter aWriter) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$Serialize @ 0xA015A0
		// // public override void Serialize(BinaryWriter aWriter) { }
		//
		// undefined8 FUN_00a015a0(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//
		//   *(undefined1 *)(unaff_x21 + 0xe5c) = 1;
		//   if ((unaff_x20 != (long *)0x0) && (*unaff_x20 == *(long *)PTR_DAT_01434f18)) {
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = thunk_FUN_00bd73c0(unaff_x20[2],*(undefined8 *)(unaff_x19 + 0x10),0);
		//     return uVar1;
		//   }
		//   return 0;
		// }
	}

	// RVA: 0xA016CC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONArray$$.ctor @ 0xA016CC
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a016cc(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_01431730);
		//   *(undefined1 *)(unaff_x21 + 0xe5e) = 1;
		//   if ((unaff_x20 != (long *)0x0) && (*unaff_x20 == *(long *)PTR_DAT_01456250)) {
		//     if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = thunk_FUN_00bd73c0(unaff_x20[2],*(undefined8 *)(unaff_x19 + 0x10),0);
		//     return uVar1;
		//   }
		//   return 0;
		// }
	}
}
}
