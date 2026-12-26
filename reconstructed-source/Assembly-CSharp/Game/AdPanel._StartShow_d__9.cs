// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3884 | Namespace: (global) | Type: AdPanel.<StartShow>d__9
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AdPanel.<StartShow>d__9 : IEnumerator<object>, IEnumerator, IDisposable
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AdPanel <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute]
	// RVA: 0x718784
	public void .ctor(int <>1__state) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdPanel.<StartShow>d__9$$.ctor @ 0x718784
		// // public void .ctor(int <>1__state) { }
		//
		// /* WARNING: Removing unreachable block (ram,0x00718bd0) */
		//
		// undefined1  [16] FUN_00718784(void)
		//
		// {
		//   bool bVar1;
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long *unaff_x27;
		//   long *unaff_x28;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   double dVar12;
		//   undefined1 auVar13 [16];
		//   undefined1 auVar14 [16];
		//   ulong uVar15;
		//   float unaff_s10;
		//   float unaff_s11;
		//   float fVar16;
		//   double in_stack_00000000;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack0000000000000038;
		//   undefined4 uStack000000000000003c;
		//
		//   lVar5 = FUN_007191a0();
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3b7c(lVar5,0);
		//   FUN_00ba33c4(unaff_s10 - (unaff_s11 + (float)iVar4),&stack0x00000010,0);
		//   if ((unaff_x25 & 1) == 0) {
		//     fVar6 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//     fVar7 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//     if (fVar6 != fVar7 && fVar6 < fVar7 == (NAN(fVar6) || NAN(fVar7))) {
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       fVar7 = (float)FUN_00717990();
		//       lVar5 = FUN_007191a0();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = FUN_00ba3c54(lVar5,0);
		//       FUN_00ba33d4((fVar6 - fVar7) + (float)iVar4);
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       fVar7 = (float)FUN_00717990();
		//       lVar5 = FUN_007191a0();
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = FUN_00ba3c54(lVar5,0);
		//       FUN_00ba33d4(fVar6 - (fVar7 + (float)iVar4),&stack0x00000010,0);
		//       goto LAB_007188e4;
		//     }
		//     bVar1 = false;
		//   }
		//   else {
		// LAB_007188e4:
		//     bVar1 = true;
		//   }
		//   if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//   }
		//   if (**(long **)(*unaff_x28 + 0xb8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(**(long **)(*unaff_x28 + 0xb8));
		//   if (iVar4 == 7) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     uVar3 = uStack0000000000000038;
		//     uVar2 = uStack0000000000000030;
		//     if (lVar5 != unaff_x21) {
		//       if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//       }
		//       if (**(long **)(*unaff_x28 + 0xb8) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000000 = 0.0;
		//       FUN_0070e2c4(**(long **)(*unaff_x28 + 0xb8));
		//       FUN_00ba3464((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,&stack0x00000030,0)
		//       ;
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00719230(uVar2,uStack0000000000000034,uVar3,uStack000000000000003c);
		//     }
		//   }
		//   if (bVar1) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x20) goto LAB_00718b48;
		//     uVar8 = FUN_00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)FUN_00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uVar9 = FUN_00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar8,uVar9,0);
		//     FUN_00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar13 = FUN_0071692c((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                            in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   else {
		// LAB_00718b48:
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar13 = ZEXT816(0);
		//     if (lVar5 == unaff_x20) {
		//       fVar6 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       auVar13 = FUN_00b98cd4(0);
		//     }
		//   }
		//   uVar8 = auVar13._8_8_;
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00717aec();
		//   if (lVar5 == unaff_x19) {
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x19) {
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       fVar6 = (float)FUN_00b98cd4(0);
		//     }
		//     else {
		//       fVar6 = 0.0;
		//     }
		//   }
		//   else {
		//     fVar6 = (float)FUN_00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3b7c(lVar5,0);
		//     uVar9 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717924();
		//     uVar11 = FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(fVar6 + (float)iVar4,uVar9,uVar10,uVar11);
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar10 = FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar9,uVar10,0);
		//     FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                                 in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   uVar3 = uStack0000000000000018;
		//   uVar2 = uStack0000000000000010;
		//   fVar7 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar7 = -auVar13._0_4_ - fVar7;
		//   dVar12 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar12 == 0.5) {
		//       fVar7 = 1.0;
		//       goto LAB_00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar12 == -0.5) {
		//     fVar7 = -1.0;
		// LAB_00718f18:
		//     fVar16 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar16 = (float)in_stack_00000000 + fVar7;
		//     }
		//   }
		//   else {
		//     fVar16 = (float)(int)(fVar7 + -0.5);
		//   }
		//   fVar7 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar7 = -fVar6 - fVar7;
		//   dVar12 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar12 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar12 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// LAB_00718fd4:
		//   in_stack_00000000 = 0.0;
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,
		//                (ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,uVar9,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = auVar13._0_8_;
		//   return auVar14;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x718A04
	private void System.IDisposable.Dispose() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdPanel.<StartShow>d__9$$System.IDisposable.Dispose @ 0x718A04
		// // private void System.IDisposable.Dispose() { }
		//
		// undefined1  [16] FUN_00718a04(undefined8 *param_1)
		//
		// {
		//   undefined1 auVar1 [16];
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w24;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   double dVar13;
		//   undefined1 auVar14 [16];
		//   ulong uVar15;
		//   float fVar16;
		//   double in_stack_00000000;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (((*(byte *)(*(long *)*param_1 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)*param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00717aec();
		//   if (lVar5 == unaff_x20) {
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1 = ZEXT816(0);
		//     auVar14 = ZEXT816(0);
		//     if (lVar5 == unaff_x20) {
		//       fVar6 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       auVar14 = FUN_00b98cd4(0);
		//       goto LAB_00718c38;
		//     }
		//     if (unaff_w24 != 0) goto LAB_00718c40;
		// LAB_00718da4:
		//     uVar8 = auVar1._8_8_;
		//     uVar9 = auVar1._0_8_;
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x19) {
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       fVar6 = (float)FUN_00b98cd4(0);
		//     }
		//     else {
		//       fVar6 = 0.0;
		//     }
		//   }
		//   else {
		//     uVar8 = FUN_00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)FUN_00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uVar9 = FUN_00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar8,uVar9,0);
		//     FUN_00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar14 = FUN_0071692c((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                            in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		// LAB_00718c38:
		//     auVar1 = auVar14;
		//     if (unaff_w24 == 0) goto LAB_00718da4;
		// LAB_00718c40:
		//     uVar8 = auVar14._8_8_;
		//     uVar9 = auVar14._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar8;
		//     auVar1._0_8_ = uVar9;
		//     if (lVar5 == unaff_x19) goto LAB_00718da4;
		//     fVar6 = (float)FUN_00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3b7c(lVar5,0);
		//     uVar10 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717924();
		//     uVar12 = FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(fVar6 + (float)iVar4,uVar10,uVar11,uVar12);
		//     uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar11 = FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar10,uVar11,0);
		//     FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                                 in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   uVar3 = uStack0000000000000018;
		//   uVar2 = uStack0000000000000010;
		//   fVar7 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar7 = -(float)uVar9 - fVar7;
		//   dVar13 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 == 0.5) {
		//       fVar7 = 1.0;
		//       goto LAB_00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar13 == -0.5) {
		//     fVar7 = -1.0;
		// LAB_00718f18:
		//     fVar16 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar16 = (float)in_stack_00000000 + fVar7;
		//     }
		//   }
		//   else {
		//     fVar16 = (float)(int)(fVar7 + -0.5);
		//   }
		//   fVar7 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar7 = -fVar6 - fVar7;
		//   dVar13 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar13 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// LAB_00718fd4:
		//   in_stack_00000000 = 0.0;
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,
		//                (ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,uVar10,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = uVar9;
		//   return auVar14;
		// }
	}

	// RVA: 0x718A08
	private bool MoveNext() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdPanel.<StartShow>d__9$$MoveNext @ 0x718A08
		// // private bool MoveNext() { }
		//
		// undefined1  [16] FUN_00718a08(long *param_1)
		//
		// {
		//   undefined1 auVar1 [16];
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w24;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   double dVar13;
		//   undefined1 auVar14 [16];
		//   ulong uVar15;
		//   float fVar16;
		//   double in_stack_00000000;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (((*(byte *)(*param_1 + 0x127) >> 1 & 1) != 0) && (*(int *)(*param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00717aec();
		//   if (lVar5 == unaff_x20) {
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1 = ZEXT816(0);
		//     auVar14 = ZEXT816(0);
		//     if (lVar5 == unaff_x20) {
		//       fVar6 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       auVar14 = FUN_00b98cd4(0);
		//       goto LAB_00718c38;
		//     }
		//     if (unaff_w24 != 0) goto LAB_00718c40;
		// LAB_00718da4:
		//     uVar8 = auVar1._8_8_;
		//     uVar9 = auVar1._0_8_;
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x19) {
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       fVar6 = (float)FUN_00b98cd4(0);
		//     }
		//     else {
		//       fVar6 = 0.0;
		//     }
		//   }
		//   else {
		//     uVar8 = FUN_00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)FUN_00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = FUN_00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = FUN_00ba33bc(&stack0x00000010,0);
		//     uVar9 = FUN_00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar8,uVar9,0);
		//     FUN_00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar14 = FUN_0071692c((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                            in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		// LAB_00718c38:
		//     auVar1 = auVar14;
		//     if (unaff_w24 == 0) goto LAB_00718da4;
		// LAB_00718c40:
		//     uVar8 = auVar14._8_8_;
		//     uVar9 = auVar14._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar8;
		//     auVar1._0_8_ = uVar9;
		//     if (lVar5 == unaff_x19) goto LAB_00718da4;
		//     fVar6 = (float)FUN_00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3b7c(lVar5,0);
		//     uVar10 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717924();
		//     uVar12 = FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(fVar6 + (float)iVar4,uVar10,uVar11,uVar12);
		//     uVar10 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar11 = FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar10,uVar11,0);
		//     FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                                 in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   uVar3 = uStack0000000000000018;
		//   uVar2 = uStack0000000000000010;
		//   fVar7 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar7 = -(float)uVar9 - fVar7;
		//   dVar13 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 == 0.5) {
		//       fVar7 = 1.0;
		//       goto LAB_00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar13 == -0.5) {
		//     fVar7 = -1.0;
		// LAB_00718f18:
		//     fVar16 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar16 = (float)in_stack_00000000 + fVar7;
		//     }
		//   }
		//   else {
		//     fVar16 = (float)(int)(fVar7 + -0.5);
		//   }
		//   fVar7 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar7 = -fVar6 - fVar7;
		//   dVar13 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar13 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// LAB_00718fd4:
		//   in_stack_00000000 = 0.0;
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,
		//                (ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,uVar10,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = uVar9;
		//   return auVar14;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x718AE4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdPanel.<StartShow>d__9$$System.Collections.Generic.IEnumerator<System.Object>.get_Current @ 0x718AE4
		// // private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }
		//
		// undefined1  [16] FUN_00718ae4(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   int unaff_w24;
		//   long *unaff_x27;
		//   float fVar5;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   double dVar10;
		//   undefined1 auVar11 [16];
		//   ulong uVar12;
		//   undefined8 uVar13;
		//   float fVar14;
		//   double in_stack_00000000;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_005013d0();
		//   FUN_00b98834(0);
		//   FUN_00ba33bc(&stack0x00000020,0);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   auVar11 = FUN_0071692c((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                          in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   uVar13 = auVar11._8_8_;
		//   if (unaff_w24 == 0) {
		// LAB_00718da4:
		//     lVar4 = *unaff_x27;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar4 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar4 = FUN_00717aec();
		//     if (lVar4 == unaff_x19) {
		//       fVar5 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar5 - fVar6,0,0);
		//       fVar5 = (float)FUN_00b98cd4(0);
		//     }
		//     else {
		//       fVar5 = 0.0;
		//     }
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar4 = FUN_00717aec();
		//     if (lVar4 == unaff_x19) goto LAB_00718da4;
		//     fVar5 = (float)FUN_00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = FUN_007191a0();
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar4,0);
		//     uVar7 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_00717924();
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(fVar5 + (float)iVar3,uVar7,uVar8,uVar9);
		//     uVar7 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar8 = FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar7,uVar8,0);
		//     FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar5 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                                 in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   uVar2 = uStack0000000000000018;
		//   uVar1 = uStack0000000000000010;
		//   fVar6 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar6 = -auVar11._0_4_ - fVar6;
		//   dVar10 = modf((double)fVar6,&stack0x00000000);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 == 0.5) {
		//       fVar6 = 1.0;
		//       goto LAB_00718f18;
		//     }
		//     fVar14 = (float)(int)(fVar6 + 0.5);
		//   }
		//   else if (dVar10 == -0.5) {
		//     fVar6 = -1.0;
		// LAB_00718f18:
		//     fVar14 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar14 = (float)in_stack_00000000 + fVar6;
		//     }
		//   }
		//   else {
		//     fVar14 = (float)(int)(fVar6 + -0.5);
		//   }
		//   fVar6 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar6 = -fVar5 - fVar6;
		//   dVar10 = modf((double)fVar6,&stack0x00000000);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 != 0.5) {
		//       uVar12 = (ulong)(uint)(int)(fVar6 + 0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar5 = 1.0;
		//   }
		//   else {
		//     if (dVar10 != -0.5) {
		//       uVar12 = (ulong)(uint)(int)(fVar6 + -0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar5 = -1.0;
		//   }
		//   fVar6 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar6 = (float)in_stack_00000000 + fVar5;
		//   }
		//   uVar12 = (ulong)(uint)fVar6;
		// LAB_00718fd4:
		//   in_stack_00000000 = 0.0;
		//   FUN_0074cc70(fVar14,uVar12);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar7 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar1,uStack0000000000000014,uVar2,uStack000000000000001c,
		//                (ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,uVar7,uVar12,0);
		//   auVar11._8_8_ = uVar13;
		//   return auVar11;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x718AEC
	private void System.Collections.IEnumerator.Reset() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdPanel.<StartShow>d__9$$System.Collections.IEnumerator.Reset @ 0x718AEC
		// // private void System.Collections.IEnumerator.Reset() { }
		//
		// undefined1  [16] FUN_00718aec(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   int unaff_w24;
		//   long *unaff_x27;
		//   float fVar5;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   double dVar10;
		//   undefined1 auVar11 [16];
		//   ulong uVar12;
		//   undefined8 uVar13;
		//   float fVar14;
		//   double in_stack_00000000;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_00b98834(0);
		//   FUN_00ba33bc(&stack0x00000020,0);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   auVar11 = FUN_0071692c((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                          in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   uVar13 = auVar11._8_8_;
		//   if (unaff_w24 == 0) {
		// LAB_00718da4:
		//     lVar4 = *unaff_x27;
		//     if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar4 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar4 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar4 = FUN_00717aec();
		//     if (lVar4 == unaff_x19) {
		//       fVar5 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar5 - fVar6,0,0);
		//       fVar5 = (float)FUN_00b98cd4(0);
		//     }
		//     else {
		//       fVar5 = 0.0;
		//     }
		//   }
		//   else {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar4 = FUN_00717aec();
		//     if (lVar4 == unaff_x19) goto LAB_00718da4;
		//     fVar5 = (float)FUN_00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = FUN_007191a0();
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar4,0);
		//     uVar7 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_00717924();
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(fVar5 + (float)iVar3,uVar7,uVar8,uVar9);
		//     uVar7 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar8 = FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar7,uVar8,0);
		//     FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar5 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                                 in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   uVar2 = uStack0000000000000018;
		//   uVar1 = uStack0000000000000010;
		//   fVar6 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar6 = -auVar11._0_4_ - fVar6;
		//   dVar10 = modf((double)fVar6,&stack0x00000000);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 == 0.5) {
		//       fVar6 = 1.0;
		//       goto LAB_00718f18;
		//     }
		//     fVar14 = (float)(int)(fVar6 + 0.5);
		//   }
		//   else if (dVar10 == -0.5) {
		//     fVar6 = -1.0;
		// LAB_00718f18:
		//     fVar14 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar14 = (float)in_stack_00000000 + fVar6;
		//     }
		//   }
		//   else {
		//     fVar14 = (float)(int)(fVar6 + -0.5);
		//   }
		//   fVar6 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar6 = -fVar5 - fVar6;
		//   dVar10 = modf((double)fVar6,&stack0x00000000);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 != 0.5) {
		//       uVar12 = (ulong)(uint)(int)(fVar6 + 0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar5 = 1.0;
		//   }
		//   else {
		//     if (dVar10 != -0.5) {
		//       uVar12 = (ulong)(uint)(int)(fVar6 + -0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar5 = -1.0;
		//   }
		//   fVar6 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar6 = (float)in_stack_00000000 + fVar5;
		//   }
		//   uVar12 = (ulong)(uint)fVar6;
		// LAB_00718fd4:
		//   in_stack_00000000 = 0.0;
		//   FUN_0074cc70(fVar14,uVar12);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar7 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar1,uStack0000000000000014,uVar2,uStack000000000000001c,
		//                (ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,uVar7,uVar12,0);
		//   auVar11._8_8_ = uVar13;
		//   return auVar11;
		// }
	}

	[DebuggerHiddenAttribute]
	// RVA: 0x718B54
	private object System.Collections.IEnumerator.get_Current() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AdPanel.<StartShow>d__9$$System.Collections.IEnumerator.get_Current @ 0x718B54
		// // private object System.Collections.IEnumerator.get_Current() { }
		//
		// undefined1  [16] FUN_00718b54(long param_1)
		//
		// {
		//   undefined1 auVar1 [16];
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w24;
		//   long *unaff_x27;
		//   float fVar6;
		//   float fVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   double dVar10;
		//   undefined8 uVar11;
		//   undefined1 auVar12 [16];
		//   ulong uVar13;
		//   undefined8 uVar14;
		//   undefined8 uVar15;
		//   float fVar16;
		//   double in_stack_00000000;
		//   ulong in_stack_00000008;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x27;
		//   }
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(param_1 + 0xb8) + 0x1c),2);
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar5 = FUN_00717aec();
		//   auVar1 = ZEXT816(0);
		//   auVar12 = ZEXT816(0);
		//   if (lVar5 == unaff_x20) {
		//     fVar6 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//     fVar7 = (float)FUN_00ba33bc(&stack0x00000030,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b9884c(fVar6 - fVar7,0,0);
		//     auVar12 = FUN_00b98cd4(0);
		//     auVar1 = auVar12;
		//     if (unaff_w24 != 0) goto LAB_00718c40;
		// LAB_00718da4:
		//     uVar14 = auVar1._8_8_;
		//     uVar15 = auVar1._0_8_;
		//     lVar5 = *unaff_x27;
		//     if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar5 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar5 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x19) {
		//       fVar6 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//       fVar7 = (float)FUN_00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_00b9884c(fVar6 - fVar7,0,0);
		//       fVar6 = (float)FUN_00b98cd4(0);
		//     }
		//     else {
		//       fVar6 = 0.0;
		//     }
		//   }
		//   else {
		//     if (unaff_w24 == 0) goto LAB_00718da4;
		// LAB_00718c40:
		//     uVar14 = auVar12._8_8_;
		//     uVar15 = auVar12._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar14;
		//     auVar1._0_8_ = uVar15;
		//     if (lVar5 == unaff_x19) goto LAB_00718da4;
		//     fVar6 = (float)FUN_00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3b7c(lVar5,0);
		//     uVar11 = FUN_00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_00717924();
		//     uVar9 = FUN_00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     in_stack_00000008 = 0;
		//     FUN_00ba323c(fVar6 + (float)iVar4,uVar11,uVar8,uVar9);
		//     uVar11 = FUN_00ba33cc(&stack0x00000010,0);
		//     uVar8 = FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_00b98834(uVar11,uVar8,0);
		//     FUN_00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                                 in_stack_00000008 & 0xffffffff,in_stack_00000008._4_4_);
		//   }
		//   uVar3 = uStack0000000000000018;
		//   uVar2 = uStack0000000000000010;
		//   fVar7 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar7 = -(float)uVar15 - fVar7;
		//   dVar10 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar10 == 0.5) {
		//       fVar7 = 1.0;
		//       goto LAB_00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar10 == -0.5) {
		//     fVar7 = -1.0;
		// LAB_00718f18:
		//     fVar16 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar16 = (float)in_stack_00000000 + fVar7;
		//     }
		//   }
		//   else {
		//     fVar16 = (float)(int)(fVar7 + -0.5);
		//   }
		//   fVar7 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar7 = -fVar6 - fVar7;
		//   dVar10 = modf((double)fVar7,&stack0x00000000);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar10 != 0.5) {
		//       uVar13 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar10 != -0.5) {
		//       uVar13 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto LAB_00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar13 = (ulong)(uint)fVar7;
		// LAB_00718fd4:
		//   in_stack_00000000 = 0.0;
		//   FUN_0074cc70(fVar16,uVar13);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,
		//                (ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,uVar11,uVar13,0);
		//   auVar12._8_8_ = uVar14;
		//   auVar12._0_8_ = uVar15;
		//   return auVar12;
		// }
	}
}
