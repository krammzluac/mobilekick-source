// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3938 | Namespace: (global) | Type: Menu_MacBaslat.<>c__DisplayClass7_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Menu_MacBaslat.<>c__DisplayClass7_0
{
	// Fields
	public NotifyEvent callBack; // 0x10

	// Methods

	// RVA: 0x540594
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_MacBaslat.<>c__DisplayClass7_0$$.ctor @ 0x540594
		// // public void .ctor() { }
		//
		// undefined8 FUN_00540594(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined *puVar2;
		//   int *piVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   int iVar7;
		//   undefined8 *puVar8;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//
		//   piVar3 = (int *)FUN_0050ac9c();
		//   puVar2 = PTR_DAT_0142f580;
		//   if (piVar3 != (int *)0x0) {
		//     uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 0x1b8),(long)*piVar3);
		//     if (0 < *piVar3) {
		//       iVar7 = 0;
		//       uVar1 = *(undefined4 *)PTR_DAT_0142d738;
		//       do {
		//         puVar8 = *(undefined8 **)(*(long *)(piVar3 + 2) + (long)iVar7 * 8);
		//         if (DAT_014ca9e8 == 0) {
		//           DAT_014ca9e8 = FUN_004e9078(*(undefined8 *)(puVar2 + 0x1b8),".ctor",4);
		//         }
		//         uVar5 = FUN_004e9080(*puVar8,".ctor",uVar1,6);
		//         uVar6 = thunk_FUN_0052cc84(*(undefined8 *)(puVar2 + 0x1b8));
		//         in_stack_00000010 = FUN_005093e8(uVar5,0);
		//         in_stack_00000018 = FUN_00508c90(*(undefined8 *)(*(long *)*puVar8 + 0x10));
		//         FUN_0050106c(DAT_014ca9e8,uVar6,&stack0x00000010,0);
		//         puVar8 = (undefined8 *)FUN_00533298(uVar4,8,(long)iVar7);
		//         *puVar8 = uVar6;
		//         iVar7 = iVar7 + 1;
		//       } while (iVar7 < *piVar3);
		//     }
		//     return uVar4;
		//   }
		//   uVar4 = FUN_0053319c(*(undefined8 *)(PTR_DAT_0142f580 + 0x1b8),0);
		//   return uVar4;
		// }
	}

	// RVA: 0x54119C
	internal void <StartMatch>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Menu_MacBaslat.<>c__DisplayClass7_0$$<StartMatch>b__0 @ 0x54119C
		// // internal void <StartMatch>b__0() { }
		//
		// bool FUN_0054119c(ulong param_1,uint param_2)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   ushort *puVar3;
		//   uint in_w9;
		//   uint unaff_w19;
		//   int unaff_w20;
		//   long unaff_x21;
		//   uint unaff_w22;
		//   long unaff_x23;
		//   long unaff_x24;
		//   ulong unaff_x25;
		//   char *in_stack_00000008;
		//   char *in_stack_00000018;
		//
		//   do {
		//     uVar2 = (ushort)param_2;
		//     uVar1 = unaff_w19 & 0xffff;
		//     if (in_w9 < 0x24d) {
		//       puVar3 = (ushort *)(unaff_x21 + (ulong)uVar1 * 2);
		// LAB_005411c0:
		//       unaff_w19 = (uint)*puVar3;
		//     }
		//     else if (unaff_w22 <= uVar1) {
		//       puVar3 = (ushort *)(unaff_x23 + (ulong)uVar1 * 2 + unaff_x24);
		//       goto LAB_005411c0;
		//     }
		//     uVar1 = param_2 & 0xffff;
		//     if ((param_2 >> 4 & 0xfff) < 0x24d) {
		//       puVar3 = (ushort *)(unaff_x21 + (ulong)uVar1 * 2);
		// LAB_005411ec:
		//       uVar2 = *puVar3;
		//     }
		//     else if (unaff_w22 <= uVar1) {
		//       puVar3 = (ushort *)(unaff_x23 + (ulong)uVar1 * 2 + unaff_x24);
		//       goto LAB_005411ec;
		//     }
		//     if ((unaff_w19 & 0xffff) != (uint)uVar2) {
		//       return false;
		//     }
		//     if (((uint)(unaff_x25 >> 4) & 0xfffffff) < 0x24d) {
		//       puVar3 = (ushort *)(unaff_x21 + unaff_x25 * 2);
		// LAB_00541220:
		//       unaff_x25 = (ulong)*puVar3;
		//     }
		//     else if (unaff_w22 <= (uint)unaff_x25) {
		//       puVar3 = (ushort *)(unaff_x23 + unaff_x25 * 2 + unaff_x24);
		//       goto LAB_00541220;
		//     }
		//     if (((uint)(param_1 >> 4) & 0xfffffff) < 0x24d) {
		//       puVar3 = (ushort *)(unaff_x21 + param_1 * 2);
		// LAB_00541248:
		//       param_1 = (ulong)*puVar3;
		//     }
		//     else if (unaff_w22 <= (uint)param_1) {
		//       puVar3 = (ushort *)(unaff_x23 + param_1 * 2 + unaff_x24);
		//       goto LAB_00541248;
		//     }
		//     if ((int)unaff_x25 != (int)param_1) {
		//       return false;
		//     }
		//     if ((*in_stack_00000018 == '\0') || (*in_stack_00000008 == '\0')) {
		//       return *in_stack_00000018 == '\0' && *in_stack_00000008 == '\0';
		//     }
		//     unaff_w19 = FUN_0053dbec(&stack0x00000018);
		//     if (unaff_w19 < 0x10000) {
		//       unaff_x25 = 0;
		//     }
		//     else {
		//       unaff_x25 = (ulong)(unaff_w19 & 0x3ff | 0xdc00);
		//       unaff_w19 = unaff_w20 + (unaff_w19 >> 10);
		//     }
		//     param_2 = FUN_0053dbec(&stack0x00000008);
		//     if (param_2 < 0x10000) {
		//       param_1 = 0;
		//     }
		//     else {
		//       param_1 = (ulong)(param_2 & 0x3ff | 0xdc00);
		//       param_2 = unaff_w20 + (param_2 >> 10);
		//     }
		//     in_w9 = unaff_w19 >> 4 & 0xfff;
		//   } while( true );
		// }
	}
}
