// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4228 | Namespace: SimpleJSON | Type: JSONClass
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace SimpleJSON
{
[DefaultMemberAttribute]
public class JSONClass : JSONNode, IEnumerable
{
	// Fields
	private Dictionary<string, JSONNode> m_Dict; // 0x10

	// Properties
	public override JSONNode Item { get; set; }
	public override JSONNode Item { get; set; }
	public override int Count { get; }
	public override IEnumerable<JSONNode> Childs { get; }

	// Methods

	// RVA: 0xA01CB8
	public override JSONNode get_Item(string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$get_Item @ 0xA01CB8
		// // public override JSONNode get_Item(string aKey) { }
		//
		// void FUN_00a01cb8(long param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   uVar1 = (**(code **)(param_1 + 0x2d8))();
		//   *(undefined8 *)(unaff_x19 + 0x18) = uVar1;
		//   return;
		// }
	}

	// RVA: 0xA01DC0
	public override void set_Item(string aKey, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$set_Item @ 0xA01DC0
		// // public override void set_Item(string aKey, JSONNode value) { }
		//
		// uint FUN_00a01dc0(void)
		//
		// {
		//   uint uVar1;
		//   uint unaff_w19;
		//   long *unaff_x20;
		//
		//   if (unaff_x20 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x20 + 0x148))();
		//   return uVar1 ^ unaff_w19;
		// }
	}

	// RVA: 0xA01E94
	public override JSONNode get_Item(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$get_Item @ 0xA01E94
		// // public override JSONNode get_Item(int aIndex) { }
		//
		// undefined8 FUN_00a01e94(ulong param_1,long *param_2,long *param_3)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x21;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01450110);
		//     *(undefined1 *)(unaff_x21 + 0xe68) = 1;
		//   }
		//   if (param_2 == param_3) {
		//     uVar1 = 1;
		//   }
		//   else {
		//     if ((param_3 != (long *)0x0) && (*param_3 == *(long *)PTR_DAT_01460cc8)) {
		//       uVar1 = thunk_FUN_00bd73c0(param_3[2],param_2[2],0);
		//       return uVar1;
		//     }
		//     uVar1 = 0;
		//   }
		//   return uVar1;
		// }
	}

	// RVA: 0xA01F58
	public override void set_Item(int aIndex, JSONNode value) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$set_Item @ 0xA01F58
		// // public override void set_Item(int aIndex, JSONNode value) { }
		//
		// void FUN_00a01f58(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//
		//   if ((DAT_014f0e69 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01432ad8);
		//     DAT_014f0e69 = 1;
		//   }
		//   puVar1 = PTR_DAT_01460cc8;
		//   lVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01460cc8);
		//   uVar3 = *(undefined8 *)PTR_DAT_0142dcf0;
		//   FUN_009ef610(lVar2,0);
		//   *(undefined8 *)(lVar2 + 0x10) = uVar3;
		//   **(long **)(*(long *)puVar1 + 0xb8) = lVar2;
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)puVar1);
		//   FUN_00a01dec();
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = uVar3;
		//   lVar2 = thunk_FUN_0052cc84();
		//   uVar3 = *(undefined8 *)PTR_DAT_0141eec0;
		//   FUN_009ef610(lVar2,0);
		//   *(undefined8 *)(lVar2 + 0x10) = uVar3;
		//   *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x10) = lVar2;
		//   lVar2 = thunk_FUN_0052cc84();
		//   uVar3 = *(undefined8 *)PTR_DAT_01422108;
		//   FUN_009ef610(lVar2,0);
		//   *(undefined8 *)(lVar2 + 0x10) = uVar3;
		//   *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x18) = lVar2;
		//   return;
		// }
	}

	// RVA: 0xA02048
	public override int get_Count() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$get_Count @ 0xA02048
		// // public override int get_Count() { }
		//
		// void FUN_00a02048(long param_1)
		//
		// {
		//   undefined4 unaff_w19;
		//
		//   FUN_009ef610(param_1,0);
		//   *(undefined4 *)(param_1 + 0x10) = unaff_w19;
		//   return;
		// }
	}

	// RVA: 0xA020A8
	public Dictionary<string, object> GetData() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$GetData @ 0xA020A8
		// // public Dictionary<string, object> GetData() { }
		//
		// bool FUN_00a020a8(void)
		//
		// {
		//   bool bVar1;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//
		//   if (unaff_x20 == unaff_x19) {
		//     bVar1 = true;
		//   }
		//   else if ((unaff_x19 == (long *)0x0) || (*unaff_x19 != *(long *)PTR_DAT_01432048)) {
		//     bVar1 = false;
		//   }
		//   else {
		//     bVar1 = (int)unaff_x19[2] == (int)unaff_x20[2];
		//   }
		//   return bVar1;
		// }
	}

	// RVA: 0xA0228C
	public override void Add(string aKey, JSONNode aItem) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$Add @ 0xA0228C
		// // public override void Add(string aKey, JSONNode aItem) { }
		//
		// void FUN_00a0228c(long param_1,undefined8 param_2)
		//
		// {
		//   if ((DAT_014f0e6d & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145f128);
		//     DAT_014f0e6d = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01458f00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01458f00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006f7784(param_1,0);
		//   *(undefined8 *)(param_1 + 0x18) = param_2;
		//   return;
		// }
	}

	// RVA: 0xA023C4
	public override JSONNode Remove(string aKey) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$Remove @ 0xA023C4
		// // public override JSONNode Remove(string aKey) { }
		//
		// void FUN_00a023c4(void)
		//
		// {
		//   undefined1 in_w8;
		//   long unaff_x20;
		//
		//   *(undefined1 *)(unaff_x20 + 0xe6f) = in_w8;
		//   if (((*(byte *)(*(long *)PTR_DAT_01458f00 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01458f00 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006f7784();
		//   return;
		// }
	}

	// RVA: 0xA0249C
	public override JSONNode Remove(int aIndex) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$Remove @ 0xA0249C
		// // public override JSONNode Remove(int aIndex) { }
		//
		// void FUN_00a0249c(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   int *piVar4;
		//   long unaff_x19;
		//   long *plVar5;
		//
		//   if (*(long *)(unaff_x19 + 0x18) != 0) {
		//     FUN_009e7450(*(long *)(unaff_x19 + 0x18),0);
		//     return;
		//   }
		//   plVar5 = *(long **)(unaff_x19 + 0x10);
		//   if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar2 = *plVar5;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     piVar4 = (int *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar4 + -2) == *(long *)PTR_DAT_01445958) {
		//         puVar1 = (undefined8 *)(lVar2 + (ulong)(*piVar4 + 1) * 0x10 + 0x128);
		//         goto LAB_00a02524;
		//       }
		//       uVar3 = uVar3 + 1;
		//       piVar4 = piVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78(plVar5,*(long *)PTR_DAT_01445958,1);
		// LAB_00a02524:
		//                     /* WARNING: Could not recover jumptable at 0x00a02534. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)(plVar5,puVar1[1]);
		//   return;
		// }
	}

	// RVA: 0xA0259C
	public override JSONNode Remove(JSONNode aNode) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$Remove @ 0xA0259C
		// // public override JSONNode Remove(JSONNode aNode) { }
		//
		// void FUN_00a0259c(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined8 *puVar1;
		//   ulong in_x9;
		//   ulong uVar2;
		//   uint *puVar3;
		//
		//   if (in_x9 != 0) {
		//     uVar2 = 0;
		//     puVar3 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar3 + -2) == param_3) {
		//         puVar1 = (undefined8 *)(param_1 + (ulong)*puVar3 * 0x10 + 0x128);
		//         goto LAB_00a025e4;
		//       }
		//       uVar2 = uVar2 + 1;
		//       puVar3 = puVar3 + 4;
		//     } while (uVar2 < in_x9);
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78();
		// LAB_00a025e4:
		//                     /* WARNING: Could not recover jumptable at 0x00a02600. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0xA02758
	public override IEnumerable<JSONNode> get_Childs() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$get_Childs @ 0xA02758
		// // public override IEnumerable<JSONNode> get_Childs() { }
		//
		// void FUN_00a02758(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0xA02814
	public IEnumerator GetEnumerator() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$GetEnumerator @ 0xA02814
		// // public IEnumerator GetEnumerator() { }
		//
		// void FUN_00a02814(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   thunk_FUN_00bd73c0(param_1,param_2,0);
		//   return;
		// }
	}

	// RVA: 0xA028B4
	public override string ToString() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$ToString @ 0xA028B4
		// // public override string ToString() { }
		//
		// void FUN_00a028b4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA02E30
	public override string ToString(string aPrefix) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$ToString @ 0xA02E30
		// // public override string ToString(string aPrefix) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a02e30(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 in_stack_00000008;
		//
		//   puVar1 = PTR_DAT_0143b958;
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02e40 to 00a02e63 has its CatchHandler @ 00a03fec */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,5,*(undefined8 *)PTR_DAT_0143b958,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02e74 to 00a02e97 has its CatchHandler @ 00a03fe8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,6,*(undefined8 *)PTR_DAT_0143ffb0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02ea8 to 00a02ecb has its CatchHandler @ 00a03fe4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0xd,*(undefined8 *)PTR_DAT_01437878,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02edc to 00a02eff has its CatchHandler @ 00a03fe0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0xe,*(undefined8 *)PTR_DAT_014435e8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02f10 to 00a02f33 has its CatchHandler @ 00a03fdc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x11,*(undefined8 *)PTR_DAT_014585d8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02f44 to 00a02f67 has its CatchHandler @ 00a03fd8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x12,*(undefined8 *)PTR_DAT_014209a8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02f78 to 00a02f9b has its CatchHandler @ 00a03fd4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x18,*(undefined8 *)PTR_DAT_0145c468,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02fac to 00a02fcf has its CatchHandler @ 00a03fd0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x1f,*(undefined8 *)PTR_DAT_01430340,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a02fe0 to 00a03003 has its CatchHandler @ 00a03fcc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x20,*(undefined8 *)PTR_DAT_01450cf0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03014 to 00a03037 has its CatchHandler @ 00a03fc8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x21,*(undefined8 *)PTR_DAT_01457960,*unaff_x22);
		//   puVar2 = PTR_DAT_0145f728;
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03048 to 00a0306b has its CatchHandler @ 00a03fc4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x32,*(undefined8 *)PTR_DAT_0145f728,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0307c to 00a0309f has its CatchHandler @ 00a03fc0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x37,*(undefined8 *)PTR_DAT_01457c78,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a030b0 to 00a030d3 has its CatchHandler @ 00a03fbc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x57,*(undefined8 *)PTR_DAT_01440630,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a030e4 to 00a03107 has its CatchHandler @ 00a03fb8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x78,*(undefined8 *)PTR_DAT_01448ef8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03118 to 00a0313b has its CatchHandler @ 00a03fb4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x7b,*(undefined8 *)PTR_DAT_01455128,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0314c to 00a0316f has its CatchHandler @ 00a03fb0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x7f,*(undefined8 *)PTR_DAT_01420b20,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03180 to 00a031a3 has its CatchHandler @ 00a03fac */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0xb7,*(undefined8 *)PTR_DAT_0144cec8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a031b4 to 00a031d7 has its CatchHandler @ 00a03fa8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x10b,*(undefined8 *)PTR_DAT_0145e908,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a031e8 to 00a0320b has its CatchHandler @ 00a03fa4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x3e3,*(undefined8 *)PTR_DAT_0141f430,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0321c to 00a0323f has its CatchHandler @ 00a03fa0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,6000,*(undefined8 *)PTR_DAT_0144fc68,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03250 to 00a03273 has its CatchHandler @ 00a03f9c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2714,*(undefined8 *)PTR_DAT_0143b5d0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03284 to 00a032a7 has its CatchHandler @ 00a03f98 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2719,*(undefined8 *)PTR_DAT_01425268,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a032b8 to 00a032d3 has its CatchHandler @ 00a03f94 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x271d,*(undefined8 *)puVar1,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a032e4 to 00a03307 has its CatchHandler @ 00a03f90 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x271e,*(undefined8 *)PTR_DAT_01453d28,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03318 to 00a0333b has its CatchHandler @ 00a03f8c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2726,*(undefined8 *)PTR_DAT_01425df0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0334c to 00a03367 has its CatchHandler @ 00a03f88 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2728,*unaff_x23,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03378 to 00a0339b has its CatchHandler @ 00a03f84 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2733,*(undefined8 *)PTR_DAT_0142a3e8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a033ac to 00a033cf has its CatchHandler @ 00a03f80 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2734,*(undefined8 *)PTR_DAT_01424748,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a033e0 to 00a03403 has its CatchHandler @ 00a03f7c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2735,*(undefined8 *)PTR_DAT_01443328,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03414 to 00a03437 has its CatchHandler @ 00a03f78 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2736,*(undefined8 *)PTR_DAT_0144fc50,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03448 to 00a0346b has its CatchHandler @ 00a03f74 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2737,*(undefined8 *)PTR_DAT_0143c210,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0347c to 00a0349f has its CatchHandler @ 00a03f70 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2738,*(undefined8 *)PTR_DAT_0142b7c0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a034b0 to 00a034d3 has its CatchHandler @ 00a03f6c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2739,*(undefined8 *)PTR_DAT_0142fc40,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a034e4 to 00a03507 has its CatchHandler @ 00a03f68 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x273a,*(undefined8 *)PTR_DAT_01426038,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03518 to 00a0353b has its CatchHandler @ 00a03f64 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x273b,*(undefined8 *)PTR_DAT_01433300,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0354c to 00a0356f has its CatchHandler @ 00a03f60 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x273c,*(undefined8 *)PTR_DAT_014309a0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03580 to 00a0359b has its CatchHandler @ 00a03f5c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x273d,*(undefined8 *)puVar2,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a035ac to 00a035cf has its CatchHandler @ 00a03f58 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x273e,*(undefined8 *)PTR_DAT_0145c3b8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a035e0 to 00a03603 has its CatchHandler @ 00a03f54 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x273f,*(undefined8 *)PTR_DAT_01427a70,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03614 to 00a03637 has its CatchHandler @ 00a03f50 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2740,*(undefined8 *)PTR_DAT_01442ba0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03648 to 00a0366b has its CatchHandler @ 00a03f4c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2741,*(undefined8 *)PTR_DAT_01445928,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0367c to 00a0369f has its CatchHandler @ 00a03f48 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2742,*(undefined8 *)PTR_DAT_0142aed0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2744,*(undefined8 *)PTR_DAT_0142a210,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2745,*(undefined8 *)PTR_DAT_01429a80,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2746,*(undefined8 *)PTR_DAT_0145d600,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2749,*(undefined8 *)PTR_DAT_0145df10,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x274a,*(undefined8 *)PTR_DAT_0144d350,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar3,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//   lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar3 != 0) {
		//     FUN_00d90d70(lVar3,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar3,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//     lVar3 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar3 != 0) {
		//       FUN_00d90d70(lVar3,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//       **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//       if (in_stack_00000008._4_1_ != '\0') {
		//         thunk_FUN_005529fc();
		//       }
		//       return;
		//     }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA032A4
	public override void Serialize(BinaryWriter aWriter) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$Serialize @ 0xA032A4
		// // public override void Serialize(BinaryWriter aWriter) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00a03e84) */
		//
		// void FUN_00a032a4(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   undefined8 *unaff_x24;
		//   undefined8 *unaff_x25;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_00d90d70();
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a032b8 to 00a032d3 has its CatchHandler @ 00a03f94 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x271d,*unaff_x25,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a032e4 to 00a03307 has its CatchHandler @ 00a03f90 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x271e,*(undefined8 *)PTR_DAT_01453d28,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03318 to 00a0333b has its CatchHandler @ 00a03f8c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2726,*(undefined8 *)PTR_DAT_01425df0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0334c to 00a03367 has its CatchHandler @ 00a03f88 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2728,*unaff_x23,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03378 to 00a0339b has its CatchHandler @ 00a03f84 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2733,*(undefined8 *)PTR_DAT_0142a3e8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a033ac to 00a033cf has its CatchHandler @ 00a03f80 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2734,*(undefined8 *)PTR_DAT_01424748,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a033e0 to 00a03403 has its CatchHandler @ 00a03f7c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2735,*(undefined8 *)PTR_DAT_01443328,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03414 to 00a03437 has its CatchHandler @ 00a03f78 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2736,*(undefined8 *)PTR_DAT_0144fc50,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03448 to 00a0346b has its CatchHandler @ 00a03f74 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2737,*(undefined8 *)PTR_DAT_0143c210,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0347c to 00a0349f has its CatchHandler @ 00a03f70 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2738,*(undefined8 *)PTR_DAT_0142b7c0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a034b0 to 00a034d3 has its CatchHandler @ 00a03f6c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2739,*(undefined8 *)PTR_DAT_0142fc40,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a034e4 to 00a03507 has its CatchHandler @ 00a03f68 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273a,*(undefined8 *)PTR_DAT_01426038,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03518 to 00a0353b has its CatchHandler @ 00a03f64 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273b,*(undefined8 *)PTR_DAT_01433300,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0354c to 00a0356f has its CatchHandler @ 00a03f60 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273c,*(undefined8 *)PTR_DAT_014309a0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03580 to 00a0359b has its CatchHandler @ 00a03f5c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273d,*unaff_x24,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a035ac to 00a035cf has its CatchHandler @ 00a03f58 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273e,*(undefined8 *)PTR_DAT_0145c3b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a035e0 to 00a03603 has its CatchHandler @ 00a03f54 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x273f,*(undefined8 *)PTR_DAT_01427a70,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03614 to 00a03637 has its CatchHandler @ 00a03f50 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2740,*(undefined8 *)PTR_DAT_01442ba0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03648 to 00a0366b has its CatchHandler @ 00a03f4c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2741,*(undefined8 *)PTR_DAT_01445928,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0367c to 00a0369f has its CatchHandler @ 00a03f48 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2742,*(undefined8 *)PTR_DAT_0142aed0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036b0 to 00a036d3 has its CatchHandler @ 00a03f44 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2743,*(undefined8 *)PTR_DAT_0143f8b8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a036e4 to 00a03707 has its CatchHandler @ 00a03f40 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2744,*(undefined8 *)PTR_DAT_0142a210,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03718 to 00a0373b has its CatchHandler @ 00a03f3c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2745,*(undefined8 *)PTR_DAT_01429a80,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0374c to 00a0376f has its CatchHandler @ 00a03f38 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2746,*(undefined8 *)PTR_DAT_0145d600,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03780 to 00a037a3 has its CatchHandler @ 00a03f34 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2747,*(undefined8 *)PTR_DAT_0144bf90,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037b4 to 00a037d7 has its CatchHandler @ 00a03f30 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2748,*(undefined8 *)PTR_DAT_0145fed8,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a037e8 to 00a0380b has its CatchHandler @ 00a03f2c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x2749,*(undefined8 *)PTR_DAT_0145df10,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a0381c to 00a0383f has its CatchHandler @ 00a03f28 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274a,*(undefined8 *)PTR_DAT_0144d350,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03850 to 00a03873 has its CatchHandler @ 00a03f24 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274b,*(undefined8 *)PTR_DAT_0144ded0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a03884 to 00a038a7 has its CatchHandler @ 00a03f20 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274c,*(undefined8 *)PTR_DAT_01457468,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 == 0) {
		//                     /* try { // try from 00a038b8 to 00a038db has its CatchHandler @ 00a03f1c */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00d90d70(lVar1,0x274d,*(undefined8 *)PTR_DAT_014251f0,*unaff_x22);
		//   lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//   if (lVar1 != 0) {
		//     FUN_00d90d70(lVar1,0x274e,*(undefined8 *)PTR_DAT_01456f78,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03920 to 00a03943 has its CatchHandler @ 00a03f14 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x274f,*(undefined8 *)PTR_DAT_01429090,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03954 to 00a03977 has its CatchHandler @ 00a03f10 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2750,*(undefined8 *)PTR_DAT_0144d8b8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03988 to 00a039ab has its CatchHandler @ 00a03f0c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2751,*(undefined8 *)PTR_DAT_01446538,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a039bc to 00a039df has its CatchHandler @ 00a03f08 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2752,*(undefined8 *)PTR_DAT_01443738,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a039f0 to 00a03a13 has its CatchHandler @ 00a03f04 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2753,*(undefined8 *)PTR_DAT_01457150,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03a24 to 00a03a47 has its CatchHandler @ 00a03f00 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2754,*(undefined8 *)PTR_DAT_0143fde0,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03a58 to 00a03a7b has its CatchHandler @ 00a03efc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2755,*(undefined8 *)PTR_DAT_01446b48,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03a8c to 00a03aaf has its CatchHandler @ 00a03ef8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2756,*(undefined8 *)PTR_DAT_014601a0,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03ac0 to 00a03ae3 has its CatchHandler @ 00a03ef4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2757,*(undefined8 *)PTR_DAT_0141f268,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03af4 to 00a03b17 has its CatchHandler @ 00a03ef0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x276b,*(undefined8 *)PTR_DAT_0142c1a8,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03b28 to 00a03b4b has its CatchHandler @ 00a03eec */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x276c,*(undefined8 *)PTR_DAT_01421960,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03b5c to 00a03b7f has its CatchHandler @ 00a03ee8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x276d,*(undefined8 *)PTR_DAT_01442910,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03b90 to 00a03bb3 has its CatchHandler @ 00a03ee4 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2775,*(undefined8 *)PTR_DAT_01452298,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bc4 to 00a03be7 has its CatchHandler @ 00a03ee0 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2776,*(undefined8 *)PTR_DAT_01442508,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 == 0) {
		//                     /* try { // try from 00a03bf8 to 00a03c1b has its CatchHandler @ 00a03edc */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00d90d70(lVar1,0x2777,*(undefined8 *)PTR_DAT_01453e58,*unaff_x22);
		//     lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//     if (lVar1 != 0) {
		//       FUN_00d90d70(lVar1,0x2778,*(undefined8 *)PTR_DAT_0144e960,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03c60 to 00a03c83 has its CatchHandler @ 00a03ed4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2779,*(undefined8 *)PTR_DAT_014605f0,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03c94 to 00a03cb7 has its CatchHandler @ 00a03ed0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x277a,*(undefined8 *)PTR_DAT_01436a80,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03cc8 to 00a03ceb has its CatchHandler @ 00a03ecc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x277b,*(undefined8 *)PTR_DAT_01420470,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03cfc to 00a03d1f has its CatchHandler @ 00a03ec8 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x277c,*(undefined8 *)PTR_DAT_01450c80,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d30 to 00a03d53 has its CatchHandler @ 00a03ec4 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x277d,*(undefined8 *)PTR_DAT_0144d8f8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d64 to 00a03d87 has its CatchHandler @ 00a03ec0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2780,*(undefined8 *)PTR_DAT_01436138,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 == 0) {
		//                     /* try { // try from 00a03d98 to 00a03dbb has its CatchHandler @ 00a03ebc */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00d90d70(lVar1,0x2af9,*(undefined8 *)PTR_DAT_014296b8,*unaff_x22);
		//       lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//       if (lVar1 != 0) {
		//         FUN_00d90d70(lVar1,0x2afa,*(undefined8 *)PTR_DAT_01429710,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 == 0) {
		//                     /* try { // try from 00a03e00 to 00a03e23 has its CatchHandler @ 00a03eb4 */
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00d90d70(lVar1,0x2afb,*(undefined8 *)PTR_DAT_01437b20,*unaff_x22);
		//         lVar1 = *(long *)(*(long *)(*unaff_x21 + 0xb8) + 8);
		//         if (lVar1 != 0) {
		//           FUN_00d90d70(lVar1,0x2afc,*(undefined8 *)PTR_DAT_01455170,*unaff_x22);
		//           **(undefined1 **)(*unaff_x21 + 0xb8) = 1;
		//           if (in_stack_00000008._4_1_ != '\0') {
		//             thunk_FUN_005529fc();
		//           }
		//           return;
		//         }
		//                     /* try { // try from 00a03e34 to 00a03e57 has its CatchHandler @ 00a03eb0 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//                     /* try { // try from 00a03dcc to 00a03def has its CatchHandler @ 00a03eb8 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//                     /* try { // try from 00a03c2c to 00a03c4f has its CatchHandler @ 00a03ed8 */
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//                     /* try { // try from 00a038ec to 00a0390f has its CatchHandler @ 00a03f18 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA034B4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] JSONClass$$.ctor @ 0xA034B4
		// // public void .ctor() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}
}
}
