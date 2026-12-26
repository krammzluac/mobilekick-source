// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3887 | Namespace: (global) | Type: Board.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Board.<>c
{
	// Fields
	public static readonly Board.<>c <>9; // 0x0
	public static Action <>9__6_0; // 0x8
	public static Action <>9__7_0; // 0x10

	// Methods

	// RVA: 0x720044
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c$$.cctor @ 0x720044
		// // private static void .cctor() { }
		//
		// void FUN_00720044(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   int iVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   code *in_x9;
		//   long unaff_x19;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x25;
		//   int unaff_w27;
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
		//                     /* try { // try from 00720044 to 0072004f has its CatchHandler @ 00720268 */
		//     iVar3 = (*in_x9)(unaff_x21,param_2);
		//     unaff_s13 = unaff_s13 + (float)unaff_w27;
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
		//       lVar1 = unaff_x21[3];
		//       uVar9 = *(undefined4 *)((long)unaff_x21 + 0x1c);
		//       if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       unaff_s9 = (float)FUN_00b98d28((int)lVar1,uVar9,0);
		//       unaff_s10 = *(int *)((long)unaff_x21 + 0x34);
		//     } while ((char)unaff_x21[7] == '\0');
		//     iVar2 = (**(code **)(*unaff_x21 + 0x188))(unaff_x21,*(undefined8 *)(*unaff_x21 + 400));
		//     in_x9 = *(code **)(*unaff_x21 + 0x198);
		//     param_2 = *(undefined8 *)(*unaff_x21 + 0x1a0);
		//     unaff_w27 = iVar3;
		//     if (iVar3 <= iVar2) {
		//       unaff_w27 = iVar2;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x7200A8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c$$.ctor @ 0x7200A8
		// // public void .ctor() { }
		//
		// void FUN_007200a8(ulong param_1,double param_2,float param_3)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x25;
		//   ulong unaff_x26;
		//   float fVar5;
		//   double dVar6;
		//   float fVar7;
		//   float fVar8;
		//   undefined4 uVar9;
		//   int iVar10;
		//   float unaff_s10;
		//   float unaff_s11;
		//   double unaff_d12;
		//   float unaff_s13;
		//   float unaff_s14;
		//   double unaff_d15;
		//   double in_stack_00000008;
		//
		// code_r0x007200a8:
		//   fVar5 = (float)param_2;
		//   param_3 = fVar5 + param_3;
		//   do {
		//     if ((param_1 & 1) != 0) {
		//       fVar5 = param_3;
		//     }
		// LAB_007200f4:
		//     dVar6 = modf((double)unaff_s10,&stack0x00000008);
		//     if (unaff_s10 < 0.0 == NAN(unaff_s10)) {
		//       if (dVar6 == unaff_d15) {
		//         fVar7 = (float)in_stack_00000008 + unaff_s14;
		//         goto LAB_00720140;
		//       }
		//       fVar8 = (float)(int)(unaff_s10 + 0.5);
		//     }
		//     else if (dVar6 == unaff_d12) {
		//       fVar7 = (float)in_stack_00000008 + -1.0;
		// LAB_00720140:
		//       fVar8 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar8 = fVar7;
		//       }
		//     }
		//     else {
		//       fVar8 = (float)(int)(unaff_s10 + -0.5);
		//     }
		//                     /* try { // try from 00720170 to 0072017b has its CatchHandler @ 00720270 */
		//     (**(code **)(*unaff_x21 + 0x1d8))(fVar5,fVar8,unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1e0));
		//     unaff_s13 = unaff_s13 + unaff_s10 + *(float *)(unaff_x19 + 0x54);
		//                     /* try { // try from 0072018c to 00720193 has its CatchHandler @ 00720278 */
		//     uVar4 = FUN_00d03efc(&stack0x00000060,*unaff_x22);
		//     if ((uVar4 & 1) == 0) {
		//       FUN_00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     unaff_x21 = (long *)FUN_00d04030(&stack0x00000060,*unaff_x23);
		//     if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = unaff_x21[3];
		//     uVar9 = *(undefined4 *)((long)unaff_x21 + 0x1c);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar5 = (float)FUN_00b98d28((int)lVar2,uVar9,0);
		//     iVar10 = *(int *)((long)unaff_x21 + 0x34);
		//     if ((char)unaff_x21[7] != '\0') {
		//       iVar3 = (**(code **)(*unaff_x21 + 0x188))(unaff_x21,*(undefined8 *)(*unaff_x21 + 400));
		//       iVar1 = 0;
		//       if ((unaff_x26 & 1) == 0) {
		//         iVar1 = iVar3;
		//       }
		//       iVar3 = unaff_w20;
		//       if (unaff_w20 <= iVar1) {
		//         iVar3 = iVar1;
		//       }
		//       unaff_w20 = (**(code **)(*unaff_x21 + 0x198))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//       unaff_x26 = 0;
		//       unaff_s13 = unaff_s13 + (float)iVar3;
		//     }
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_s10 = fVar5 + unaff_s11 * (float)iVar10;
		//     dVar6 = modf((double)unaff_s13,&stack0x00000008);
		//     if (unaff_s13 < 0.0 != NAN(unaff_s13)) {
		//       if (dVar6 == unaff_d12) {
		//         param_3 = -1.0;
		//         param_1 = (ulong)in_stack_00000008;
		//         param_2 = in_stack_00000008;
		//         goto code_r0x007200a8;
		//       }
		//       fVar5 = (float)(int)(unaff_s13 + -0.5);
		//       goto LAB_007200f4;
		//     }
		//     if (dVar6 != unaff_d15) {
		//       fVar5 = (float)(int)(unaff_s13 + 0.5);
		//       goto LAB_007200f4;
		//     }
		//     param_1 = (ulong)in_stack_00000008;
		//     fVar5 = (float)in_stack_00000008;
		//     param_3 = fVar5 + unaff_s14;
		//   } while( true );
		// }
	}

	// RVA: 0x7200B0
	internal void <Btn1_Up>b__6_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c$$<Btn1_Up>b__6_0 @ 0x7200B0
		// // internal void <Btn1_Up>b__6_0() { }
		//
		// void thunk_FUN_007200cc(ulong param_1,float param_2,float param_3)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long unaff_x19;
		//   int unaff_w20;
		//   long *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long *unaff_x25;
		//   ulong unaff_x26;
		//   double dVar5;
		//   float fVar6;
		//   float fVar7;
		//   undefined4 uVar8;
		//   int iVar9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   double unaff_d12;
		//   float unaff_s13;
		//   float unaff_s14;
		//   double unaff_d15;
		//   double in_stack_00000008;
		//
		// FUN_007200cc:
		//   if ((param_1 & 1) != 0) {
		//     param_2 = param_3;
		//   }
		// LAB_007200f4:
		//   do {
		//     dVar5 = modf((double)unaff_s10,&stack0x00000008);
		//     if (unaff_s10 < 0.0 == NAN(unaff_s10)) {
		//       if (dVar5 == unaff_d15) {
		//         fVar6 = (float)in_stack_00000008 + unaff_s14;
		//         goto LAB_00720140;
		//       }
		//       fVar7 = (float)(int)(unaff_s10 + 0.5);
		//     }
		//     else if (dVar5 == unaff_d12) {
		//       fVar6 = (float)in_stack_00000008 + -1.0;
		// LAB_00720140:
		//       fVar7 = (float)in_stack_00000008;
		//       if (((long)in_stack_00000008 & 1U) != 0) {
		//         fVar7 = fVar6;
		//       }
		//     }
		//     else {
		//       fVar7 = (float)(int)(unaff_s10 + -0.5);
		//     }
		//     (**(code **)(*unaff_x21 + 0x1d8))(param_2,fVar7,unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1e0));
		//     unaff_s13 = unaff_s13 + unaff_s10 + *(float *)(unaff_x19 + 0x54);
		//     uVar4 = FUN_00d03efc(&stack0x00000060,*unaff_x22);
		//     if ((uVar4 & 1) == 0) {
		//       FUN_00d03ef8(&stack0x00000060,*(undefined8 *)PTR_DAT_014231e8);
		//       return;
		//     }
		//     unaff_x21 = (long *)FUN_00d04030(&stack0x00000060,*unaff_x23);
		//     if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = unaff_x21[3];
		//     uVar8 = *(undefined4 *)((long)unaff_x21 + 0x1c);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)FUN_00b98d28((int)lVar2,uVar8,0);
		//     iVar9 = *(int *)((long)unaff_x21 + 0x34);
		//     if ((char)unaff_x21[7] != '\0') {
		//       iVar3 = (**(code **)(*unaff_x21 + 0x188))(unaff_x21,*(undefined8 *)(*unaff_x21 + 400));
		//       iVar1 = 0;
		//       if ((unaff_x26 & 1) == 0) {
		//         iVar1 = iVar3;
		//       }
		//       iVar3 = unaff_w20;
		//       if (unaff_w20 <= iVar1) {
		//         iVar3 = iVar1;
		//       }
		//       unaff_w20 = (**(code **)(*unaff_x21 + 0x198))(unaff_x21,*(undefined8 *)(*unaff_x21 + 0x1a0));
		//       unaff_x26 = 0;
		//       unaff_s13 = unaff_s13 + (float)iVar3;
		//     }
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     unaff_s10 = fVar6 + unaff_s11 * (float)iVar9;
		//     dVar5 = modf((double)unaff_s13,&stack0x00000008);
		//     if (unaff_s13 < 0.0 != NAN(unaff_s13)) {
		//       if (dVar5 == unaff_d12) {
		//         param_1 = (ulong)in_stack_00000008;
		//         param_2 = (float)in_stack_00000008;
		//         param_3 = param_2 + -1.0;
		//         goto FUN_007200cc;
		//       }
		//       param_2 = (float)(int)(unaff_s13 + -0.5);
		//       goto LAB_007200f4;
		//     }
		//     if (dVar5 == unaff_d15) break;
		//     param_2 = (float)(int)(unaff_s13 + 0.5);
		//   } while( true );
		//   param_1 = (ulong)in_stack_00000008;
		//   param_2 = (float)in_stack_00000008;
		//   param_3 = param_2 + unaff_s14;
		//   goto FUN_007200cc;
		// }
	}

	// RVA: 0x7201A0
	internal void <Btn2_Up>b__7_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Board.<>c$$<Btn2_Up>b__7_0 @ 0x7201A0
		// // internal void <Btn2_Up>b__7_0() { }
		//
		// void FUN_007201a0(undefined8 *param_1)
		//
		// {
		//   FUN_00d03ef8(&stack0x00000060,*param_1);
		//   return;
		// }
	}
}
