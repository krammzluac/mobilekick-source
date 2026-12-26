// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3892 | Namespace: (global) | Type: Board.<>c__DisplayClass23_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Board.<>c__DisplayClass23_0
{
	// Fields
	public Action callback; // 0x10
	public bool showErrors; // 0x18

	// Methods

	// RVA: 0x720034
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass23_0$$.ctor @ 0x720034
		// // public void .ctor() { }
		//
		// void FUN_00720034(long param_1,int param_2)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   long lVar3;
		//   undefined1 in_ZR;
		//   ulong uVar4;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x25;
		//   double dVar5;
		//   float fVar6;
		//   float fVar7;
		//   float unaff_s9;
		//   float fVar8;
		//   undefined4 uVar9;
		//   int unaff_s10;
		//   float fVar10;
		//   float unaff_s11;
		//   double unaff_d12;
		//   float unaff_s13;
		//   float unaff_s14;
		//   double unaff_d15;
		//   double in_stack_00000008;
		//
		//   do {
		//     iVar1 = 0;
		//     if ((bool)in_ZR) {
		//       iVar1 = param_2;
		//     }
		//     iVar2 = unaff_w20;
		//     if (unaff_w20 <= iVar1) {
		//       iVar2 = iVar1;
		//     }
		//                     /* try { // try from 00720044 to 0072004f has its CatchHandler @ 00720268 */
		//     unaff_w20 = (**(code **)(param_1 + 0x198))(unaff_x21,*(undefined8 *)(param_1 + 0x1a0));
		//     unaff_s13 = unaff_s13 + (float)iVar2;
		//     do {
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//                     /* try { // try from 00720070 to 00720073 has its CatchHandler @ 007201f8 */
		//         FUN_005013d0();
		//       }
		//       fVar10 = unaff_s9 + unaff_s11 * (float)unaff_s10;
		//       dVar5 = modf((double)unaff_s13,&stack0x00000008);
		//       if (unaff_s13 < 0.0 == NAN(unaff_s13)) {
		//         if (dVar5 == unaff_d15) {
		//           fVar6 = (float)in_stack_00000008 + unaff_s14;
		//           goto LAB_007200cc;
		//         }
		//         fVar8 = (float)(int)(unaff_s13 + 0.5);
		//       }
		//       else if (dVar5 == unaff_d12) {
		//         fVar6 = (float)in_stack_00000008 + -1.0;
		// LAB_007200cc:
		//         fVar8 = (float)in_stack_00000008;
		//         if (((long)in_stack_00000008 & 1U) != 0) {
		//           fVar8 = fVar6;
		//         }
		//       }
		//       else {
		//         fVar8 = (float)(int)(unaff_s13 + -0.5);
		//       }
		//       dVar5 = modf((double)fVar10,&stack0x00000008);
		//       if (fVar10 < 0.0 == NAN(fVar10)) {
		//         if (dVar5 == unaff_d15) {
		//           fVar6 = (float)in_stack_00000008 + unaff_s14;
		//           goto LAB_00720140;
		//         }
		//         fVar7 = (float)(int)(fVar10 + 0.5);
		//       }
		//       else if (dVar5 == unaff_d12) {
		//         fVar6 = (float)in_stack_00000008 + -1.0;
		// LAB_00720140:
		//         fVar7 = (float)in_stack_00000008;
		//         if (((long)in_stack_00000008 & 1U) != 0) {
		//           fVar7 = fVar6;
		//         }
		//       }
		//       else {
		//         fVar7 = (float)(int)(fVar10 + -0.5);
		//       }
		//                     /* try { // try from 00720170 to 0072017b has its CatchHandler @ 00720270 */
		//       (**(code **)(*unaff_x21 + 0x1d8))(fVar8,fVar7,unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1e0));
		//       unaff_s13 = unaff_s13 + fVar10 + *(float *)(unaff_x19 + 0x54);
		//                     /* try { // try from 0072018c to 00720193 has its CatchHandler @ 00720278 */
		//       uVar4 = FUN_00d03efc(&stack0x00000060,*unaff_x22);
		//       if ((uVar4 & 1) == 0) {
		//         FUN_00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//         return;
		//       }
		//       unaff_x21 = (long *)FUN_00d04030(&stack0x00000060,*unaff_x23);
		//       if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar3 = unaff_x21[3];
		//       uVar9 = *(undefined4 *)((long)unaff_x21 + 0x1c);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       unaff_s9 = (float)FUN_00b98d28((int)lVar3,uVar9,0);
		//       unaff_s10 = *(int *)((long)unaff_x21 + 0x34);
		//     } while ((char)unaff_x21[7] == '\0');
		//     param_2 = (**(code **)(*unaff_x21 + 0x188))(unaff_x21,*(undefined8 *)(*unaff_x21 + 400));
		//     param_1 = *unaff_x21;
		//     in_ZR = true;
		//   } while( true );
		// }
	}

	// RVA: 0x7205E0
	internal void <DoRequest>b__0(bool success) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c__DisplayClass23_0$$<DoRequest>b__0 @ 0x7205E0
		// // internal void <DoRequest>b__0(bool success) { }
		//
		// undefined8 FUN_007205e0(void)
		//
		// {
		//   ulong uVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined8 unaff_x21;
		//   undefined8 *unaff_x22;
		//   long *unaff_x23;
		//   long unaff_x24;
		//   undefined8 *puVar5;
		//   long unaff_x25;
		//   undefined8 *puVar6;
		//
		//   puVar5 = *(undefined8 **)(unaff_x24 + 0x950);
		//   puVar6 = *(undefined8 **)(unaff_x25 + 0x388);
		//   while( true ) {
		//                     /* try { // try from 007205f0 to 0072060b has its CatchHandler @ 00720664 */
		//     uVar1 = FUN_00d03efc(&stack0x00000008,*unaff_x22);
		//     if ((uVar1 & 1) == 0) {
		//       FUN_00d03ef8(&stack0x00000008,*(undefined8 *)PTR_DAT_014231e8);
		//       uVar3 = FUN_00bd1804(unaff_x21);
		//       lVar4 = *unaff_x23;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar4);
		//         lVar4 = *unaff_x23;
		//       }
		//       *(int *)(*(long *)(lVar4 + 0xb8) + 0x10) = *(int *)(*(long *)(lVar4 + 0xb8) + 0x10) + -4;
		//       return uVar3;
		//     }
		//     plVar2 = (long *)FUN_00d04030(&stack0x00000008,*puVar5);
		//     if (plVar2 == (long *)0x0) break;
		//     uVar3 = (**(code **)(*plVar2 + 0x158))(plVar2,*(undefined8 *)(*plVar2 + 0x160));
		//                     /* try { // try from 00720630 to 0072063f has its CatchHandler @ 0072065c */
		//     unaff_x21 = FUN_00bd1804(unaff_x21,uVar3,*puVar6,0);
		//   }
		//                     /* try { // try from 00720610 to 0072062b has its CatchHandler @ 00720660 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
