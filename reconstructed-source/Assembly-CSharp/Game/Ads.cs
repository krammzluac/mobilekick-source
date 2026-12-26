// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3765 | Namespace: (global) | Type: Ads
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class Ads
{
	// Fields
	private static int _zoneIndex; // 0x0
	private static bool _passFree; // 0x4
	private static AdsZone[] _zones; // 0x8

	// Methods

	// RVA: 0x718B5C
	private static void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ads$$Initialize @ 0x718B5C
		// // void Ads__Initialize (const MethodInfo* method);
		//
		// undefined1  [16] FUN_00718b5c(void)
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_005013d0();
		//   FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x1c),2);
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
		//     fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b9884c(fVar6 - fVar7,0,0);
		//     auVar12 = func_0x00b98cd4(0);
		//     auVar1 = auVar12;
		//     if (unaff_w24 != 0) goto code_r0x00718c40;
		// code_r0x00718da4:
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
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000020,0);
		//       fVar7 = (float)func_0x00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar6 - fVar7,0,0);
		//       fVar6 = (float)func_0x00b98cd4(0);
		//     }
		//     else {
		//       fVar6 = 0.0;
		//     }
		//   }
		//   else {
		//     if (unaff_w24 == 0) goto code_r0x00718da4;
		// code_r0x00718c40:
		//     uVar14 = auVar12._8_8_;
		//     uVar15 = auVar12._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar14;
		//     auVar1._0_8_ = uVar15;
		//     if (lVar5 == unaff_x19) goto code_r0x00718da4;
		//     fVar6 = (float)func_0x00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = func_0x00ba3b7c(lVar5,0);
		//     uVar11 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_00717924();
		//     uVar9 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar6 + (float)iVar4,uVar11,uVar8,uVar9);
		//     uVar11 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar8 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar11,uVar8,0);
		//     func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar6 = (float)FUN_00717754(0,0,0,0);
		//   }
		//   uVar3 = uStack0000000000000018;
		//   uVar2 = uStack0000000000000010;
		//   fVar7 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar7 = -(float)uVar15 - fVar7;
		//   dVar10 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar10 == 0.5) {
		//       fVar7 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar10 == -0.5) {
		//     fVar7 = -1.0;
		// code_r0x00718f18:
		//     fVar16 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar16 = (float)in_stack_00000000 + fVar7;
		//     }
		//   }
		//   else {
		//     fVar16 = (float)(int)(fVar7 + -0.5);
		//   }
		//   fVar7 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar7 = -fVar6 - fVar7;
		//   dVar10 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar10 != 0.5) {
		//       uVar13 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar10 != -0.5) {
		//       uVar13 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar13 = (ulong)(uint)fVar7;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar16,uVar13);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,0,0,uVar11,uVar13,0);
		//   auVar12._8_8_ = uVar14;
		//   auVar12._0_8_ = uVar15;
		//   return auVar12;
		// }
	}

	// RVA: 0x718C20
	public static void SetupZones(AdsZone[] zones) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ads$$SetupZones @ 0x718C20
		// // void Ads__SetupZones (AdsZone_array* zones, const MethodInfo* method);
		//
		// undefined1  [16] FUN_00718c20(void)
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   func_0x00b9884c();
		//   auVar11 = func_0x00b98cd4(0);
		//   uVar13 = auVar11._8_8_;
		//   if (unaff_w24 == 0) {
		// code_r0x00718da4:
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
		//       fVar5 = (float)func_0x00ba33cc(&stack0x00000020,0);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar5 - fVar6,0,0);
		//       fVar5 = (float)func_0x00b98cd4(0);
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
		//     if (lVar4 == unaff_x19) goto code_r0x00718da4;
		//     fVar5 = (float)func_0x00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = FUN_007191a0();
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = func_0x00ba3b7c(lVar4,0);
		//     uVar7 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar8 = FUN_00717924();
		//     uVar9 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar5 + (float)iVar3,uVar7,uVar8,uVar9);
		//     uVar7 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar8 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar7,uVar8,0);
		//     func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar5 = (float)FUN_00717754(0,0,0,0);
		//   }
		//   uVar2 = uStack0000000000000018;
		//   uVar1 = uStack0000000000000010;
		//   fVar6 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar6 = -auVar11._0_4_ - fVar6;
		//   dVar10 = (double)modf((double)fVar6);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 == 0.5) {
		//       fVar6 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar14 = (float)(int)(fVar6 + 0.5);
		//   }
		//   else if (dVar10 == -0.5) {
		//     fVar6 = -1.0;
		// code_r0x00718f18:
		//     fVar14 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar14 = (float)in_stack_00000000 + fVar6;
		//     }
		//   }
		//   else {
		//     fVar14 = (float)(int)(fVar6 + -0.5);
		//   }
		//   fVar6 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar6 = -fVar5 - fVar6;
		//   dVar10 = (double)modf((double)fVar6);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 != 0.5) {
		//       uVar12 = (ulong)(uint)(int)(fVar6 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar5 = 1.0;
		//   }
		//   else {
		//     if (dVar10 != -0.5) {
		//       uVar12 = (ulong)(uint)(int)(fVar6 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar5 = -1.0;
		//   }
		//   fVar6 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar6 = (float)in_stack_00000000 + fVar5;
		//   }
		//   uVar12 = (ulong)(uint)fVar6;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar14,uVar12);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar7 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar1,uStack0000000000000014,uVar2,uStack000000000000001c,0,0,uVar7,uVar12,0);
		//   auVar11._8_8_ = uVar13;
		//   return auVar11;
		// }
	}

	// RVA: 0x718C88
	public static void PassFree() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ads$$PassFree @ 0x718C88
		// // void Ads__PassFree (const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00718f28) */
		// /* WARNING: Removing unreachable block (ram,0x00718fb0) */
		//
		// void FUN_00718c88(void)
		//
		// {
		//   undefined4 uVar1;
		//   undefined4 uVar2;
		//   int iVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long *unaff_x27;
		//   float fVar5;
		//   float fVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   double dVar10;
		//   ulong uVar11;
		//   float unaff_s9;
		//   float unaff_s10;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   lVar4 = FUN_007191a0();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = func_0x00ba3b7c(lVar4,0);
		//   uVar7 = func_0x00ba3290(&stack0x00000010,0);
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar8 = FUN_00717924();
		//   uVar9 = func_0x00ba33cc(&stack0x00000010,0);
		//   func_0x00ba323c(unaff_s9 + (float)iVar3,uVar7,uVar8,uVar9);
		//   uVar7 = func_0x00ba33cc(&stack0x00000010,0);
		//   uVar8 = func_0x00ba33cc(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   func_0x00b98834(uVar7,uVar8,0);
		//   func_0x00ba33cc(&stack0x00000020,0);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar5 = (float)FUN_00717754(0,0,0,0);
		//   uVar2 = uStack0000000000000018;
		//   uVar1 = uStack0000000000000010;
		//   fVar6 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar6 = -unaff_s10 - fVar6;
		//   dVar10 = (double)modf((double)fVar6);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 == 0.5) goto code_r0x00718f2c;
		//     iVar3 = (int)(fVar6 + 0.5);
		//   }
		//   else if (dVar10 == -0.5) {
		// code_r0x00718f2c:
		//     iVar3 = 0;
		//   }
		//   else {
		//     iVar3 = (int)(fVar6 + -0.5);
		//   }
		//   fVar6 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar6 = -fVar5 - fVar6;
		//   dVar10 = (double)modf((double)fVar6);
		//   if (fVar6 < 0.0 == NAN(fVar6)) {
		//     if (dVar10 != 0.5) {
		//       uVar11 = (ulong)(uint)(int)(fVar6 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//   }
		//   else if (dVar10 != -0.5) {
		//     uVar11 = (ulong)(uint)(int)(fVar6 + -0.5);
		//     goto code_r0x00718fd4;
		//   }
		//   uVar11 = 0;
		// code_r0x00718fd4:
		//   FUN_0074cc70(iVar3,uVar11);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar7 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar1,uStack0000000000000014,uVar2,uStack000000000000001c,0,0,uVar7,uVar11,0);
		//   return;
		// }
	}

	// RVA: 0x718D0C
	public static void ShowVideo(AdsZone zone, Action<ShowResult> callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ads$$ShowVideo @ 0x718D0C
		// // void Ads__ShowVideo (int32_t zone, System_Action_ShowResult__o* callback, const MethodInfo* method);
		//
		// void FUN_00718d0c(void)
		//
		// {
		//   long *unaff_x27;
		//   float fVar1;
		//   float fVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   double dVar5;
		//   ulong uVar6;
		//   float unaff_s10;
		//   float fVar7;
		//   double in_stack_00000000;
		//   undefined4 uStack0000000000000008;
		//   undefined4 uStack000000000000000c;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uVar3 = func_0x00ba33cc();
		//   uVar4 = func_0x00ba33cc(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   func_0x00b98834(uVar3,uVar4,0);
		//   func_0x00ba33cc(&stack0x00000020,0);
		//   if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar1 = (float)FUN_00717754((ulong)in_stack_00000000 & 0xffffffff,in_stack_00000000._4_4_,
		//                               uStack0000000000000008,uStack000000000000000c);
		//   fVar2 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar2 = -unaff_s10 - fVar2;
		//   dVar5 = (double)modf((double)fVar2);
		//   if (fVar2 < 0.0 == NAN(fVar2)) {
		//     if (dVar5 == 0.5) {
		//       fVar2 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar7 = (float)(int)(fVar2 + 0.5);
		//   }
		//   else if (dVar5 == -0.5) {
		//     fVar2 = -1.0;
		// code_r0x00718f18:
		//     fVar7 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar7 = (float)in_stack_00000000 + fVar2;
		//     }
		//   }
		//   else {
		//     fVar7 = (float)(int)(fVar2 + -0.5);
		//   }
		//   fVar2 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar2 = -fVar1 - fVar2;
		//   dVar5 = (double)modf((double)fVar2);
		//   if (fVar2 < 0.0 == NAN(fVar2)) {
		//     if (dVar5 != 0.5) {
		//       uVar6 = (ulong)(uint)(int)(fVar2 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar1 = 1.0;
		//   }
		//   else {
		//     if (dVar5 != -0.5) {
		//       uVar6 = (ulong)(uint)(int)(fVar2 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar1 = -1.0;
		//   }
		//   fVar2 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar2 = (float)in_stack_00000000 + fVar1;
		//   }
		//   uVar6 = (ulong)(uint)fVar2;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar7,uVar6);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = FUN_0074cf38(0);
		//   FUN_0071aae8(uStack0000000000000010,uStack0000000000000014,uStack0000000000000018,
		//                uStack000000000000001c,0,0,uVar3,uVar6,0);
		//   return;
		// }
	}

	// RVA: 0x718F28
	public static void ShowNextVideo(Action<ShowResult> callback) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Ads$$ShowNextVideo @ 0x718F28
		// // void Ads__ShowNextVideo (System_Action_ShowResult__o* callback, const MethodInfo* method);
		//
		// void FUN_00718f28(undefined4 param_1,undefined4 param_2)
		//
		// {
		//   bool in_ZR;
		//   float fVar1;
		//   double dVar2;
		//   float fVar3;
		//   float unaff_s8;
		//   double in_stack_00000000;
		//
		//   if (!in_ZR) {
		//     param_1 = param_2;
		//   }
		//   fVar1 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar1 = -unaff_s8 - fVar1;
		//   dVar2 = (double)modf((double)fVar1);
		//   if (fVar1 < 0.0 == NAN(fVar1)) {
		//     if (dVar2 != 0.5) {
		//       fVar1 = (float)(int)(fVar1 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar3 = 1.0;
		//   }
		//   else {
		//     if (dVar2 != -0.5) {
		//       fVar1 = (float)(int)(fVar1 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar3 = -1.0;
		//   }
		//   fVar1 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar1 = (float)in_stack_00000000 + fVar3;
		//   }
		// code_r0x00718fd4:
		//   FUN_0074cc70(param_1,fVar1);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_0074cf38(0);
		//   FUN_0071aae8(0);
		//   return;
		// }
	}
}
