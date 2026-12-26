// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3883 | Namespace: (global) | Type: AdPanel
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class AdPanel : MonoBehaviour
{
	// Fields
	public static AdPanel active; // 0x0
	public static bool showing; // 0x8
	public Canvas canvas; // 0x18
	public CanvasGroup canvasGroup; // 0x20
	public BitStage stage; // 0x28
	public string url; // 0x30
	public int showLimit; // 0x38

	// Methods

	// RVA: 0x7185A8
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$Awake @ 0x7185A8
		// // void AdPanel__Awake (AdPanel_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x007187c0) */
		// /* WARNING: Removing unreachable block (ram,0x007187dc) */
		// /* WARNING: Removing unreachable block (ram,0x007187e0) */
		// /* WARNING: Removing unreachable block (ram,0x007187e4) */
		// /* WARNING: Removing unreachable block (ram,0x00718818) */
		// /* WARNING: Removing unreachable block (ram,0x007187f8) */
		// /* WARNING: Removing unreachable block (ram,0x00718834) */
		// /* WARNING: Removing unreachable block (ram,0x00718844) */
		// /* WARNING: Removing unreachable block (ram,0x00718848) */
		// /* WARNING: Removing unreachable block (ram,0x00718890) */
		// /* WARNING: Removing unreachable block (ram,0x00718880) */
		// /* WARNING: Removing unreachable block (ram,0x007188ac) */
		// /* WARNING: Removing unreachable block (ram,0x007188bc) */
		// /* WARNING: Removing unreachable block (ram,0x007188c0) */
		// /* WARNING: Removing unreachable block (ram,0x00718810) */
		//
		// undefined1  [16] FUN_007185a8(float param_1)
		//
		// {
		//   bool bVar1;
		//   undefined1 auVar2 [16];
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x23;
		//   long unaff_x26;
		//   long *unaff_x27;
		//   long *unaff_x28;
		//   float fVar7;
		//   float fVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   double dVar14;
		//   undefined1 auVar15 [16];
		//   ulong uVar16;
		//   float fVar17;
		//   double in_stack_00000000;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack0000000000000038;
		//   undefined4 uStack000000000000003c;
		//
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//     fVar7 = (float)FUN_00717990(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     fVar7 = (float)FUN_00717990();
		//   }
		//   lVar6 = FUN_007191a0();
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = func_0x00ba3c54(lVar6,0);
		//   func_0x00ba33d4((param_1 - fVar7) + (float)iVar5);
		//   fVar7 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//     fVar8 = (float)FUN_00717990(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     fVar8 = (float)FUN_00717990();
		//   }
		//   lVar6 = FUN_007191a0();
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = func_0x00ba3c54(lVar6,0);
		//   func_0x00ba33d4(fVar7 - (fVar8 + (float)iVar5),&stack0x00000010,0);
		//   if ((unaff_x23 & 1) == 0) {
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000020,0);
		//     fVar8 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//     if (fVar7 != fVar8 && fVar7 < fVar8 == (NAN(fVar7) || NAN(fVar8))) goto code_r0x007186cc;
		//     bVar1 = false;
		//   }
		//   else {
		// code_r0x007186cc:
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//       fVar8 = (float)FUN_00717924(0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       fVar8 = (float)FUN_00717924();
		//     }
		//     lVar6 = FUN_007191a0();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = func_0x00ba3b7c(lVar6,0);
		//     func_0x00ba33c4((fVar7 - fVar8) + (float)iVar5);
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//       fVar8 = (float)FUN_00717924(0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       fVar8 = (float)FUN_00717924();
		//     }
		//     lVar6 = FUN_007191a0();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = func_0x00ba3b7c(lVar6,0);
		//     func_0x00ba33c4(fVar7 - (fVar8 + (float)iVar5),&stack0x00000010,0);
		//     bVar1 = true;
		//   }
		//   if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//   }
		//   lVar6 = **(long **)(*unaff_x28 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar5 = FUN_0070e7c0(lVar6);
		//   if (iVar5 == 7) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     uVar4 = uStack0000000000000038;
		//     uVar3 = uStack0000000000000030;
		//     if (lVar6 != unaff_x21) {
		//       if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//       }
		//       lVar6 = **(long **)(*unaff_x28 + 0xb8);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000000 = 0.0;
		//       FUN_0070e2c4(lVar6);
		//       func_0x00ba3464(0,0,&stack0x00000030,0);
		//       if (unaff_x21 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00719230(uVar3,uStack0000000000000034,uVar4,uStack000000000000003c);
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00717aec();
		//   if (lVar6 == unaff_x20) {
		//     lVar6 = *unaff_x27;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar6 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     auVar2 = ZEXT816(0);
		//     auVar15 = ZEXT816(0);
		//     if (lVar6 == unaff_x20) {
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar8 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar7 - fVar8,0,0);
		//       auVar15 = func_0x00b98cd4(0);
		//       goto code_r0x00718c38;
		//     }
		//     if (bVar1) goto code_r0x00718c40;
		// code_r0x00718da4:
		//     uVar9 = auVar2._8_8_;
		//     uVar10 = auVar2._0_8_;
		//     lVar6 = *unaff_x27;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar6 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     if (lVar6 == unaff_x19) {
		//       fVar7 = (float)func_0x00ba33cc(&stack0x00000020,0);
		//       fVar8 = (float)func_0x00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar7 - fVar8,0,0);
		//       fVar7 = (float)func_0x00b98cd4(0);
		//     }
		//     else {
		//       fVar7 = 0.0;
		//     }
		//   }
		//   else {
		//     uVar9 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar7 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar8 = (float)FUN_00717990();
		//     uVar10 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(uVar9,fVar7 - fVar8,uVar10,uVar11);
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar10 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar9,uVar10,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar15 = FUN_0071692c(0,0,0,0);
		// code_r0x00718c38:
		//     auVar2 = auVar15;
		//     if (!bVar1) goto code_r0x00718da4;
		// code_r0x00718c40:
		//     uVar9 = auVar15._8_8_;
		//     uVar10 = auVar15._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     auVar2._8_8_ = uVar9;
		//     auVar2._0_8_ = uVar10;
		//     if (lVar6 == unaff_x19) goto code_r0x00718da4;
		//     fVar7 = (float)func_0x00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = FUN_007191a0();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = func_0x00ba3b7c(lVar6,0);
		//     uVar11 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00717924();
		//     uVar13 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar7 + (float)iVar5,uVar11,uVar12,uVar13);
		//     uVar11 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar12 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar11,uVar12,0);
		//     func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar7 = (float)FUN_00717754(0,0,0,0);
		//   }
		//   uVar4 = uStack0000000000000018;
		//   uVar3 = uStack0000000000000010;
		//   fVar8 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar8 = -(float)uVar10 - fVar8;
		//   dVar14 = (double)modf((double)fVar8);
		//   if (fVar8 < 0.0 == NAN(fVar8)) {
		//     if (dVar14 == 0.5) {
		//       fVar8 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar17 = (float)(int)(fVar8 + 0.5);
		//   }
		//   else if (dVar14 == -0.5) {
		//     fVar8 = -1.0;
		// code_r0x00718f18:
		//     fVar17 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar17 = (float)in_stack_00000000 + fVar8;
		//     }
		//   }
		//   else {
		//     fVar17 = (float)(int)(fVar8 + -0.5);
		//   }
		//   fVar8 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar8 = -fVar7 - fVar8;
		//   dVar14 = (double)modf((double)fVar8);
		//   if (fVar8 < 0.0 == NAN(fVar8)) {
		//     if (dVar14 != 0.5) {
		//       uVar16 = (ulong)(uint)(int)(fVar8 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar7 = 1.0;
		//   }
		//   else {
		//     if (dVar14 != -0.5) {
		//       uVar16 = (ulong)(uint)(int)(fVar8 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar7 = -1.0;
		//   }
		//   fVar8 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar8 = (float)in_stack_00000000 + fVar7;
		//   }
		//   uVar16 = (ulong)(uint)fVar8;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar17,uVar16);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar3,uStack0000000000000014,uVar4,uStack000000000000001c,0,0,uVar11,uVar16,0);
		//   auVar15._8_8_ = uVar9;
		//   auVar15._0_8_ = uVar10;
		//   return auVar15;
		// }
	}

	// RVA: 0x718618
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$Start @ 0x718618
		// // void AdPanel__Start (AdPanel_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x007187c0) */
		// /* WARNING: Removing unreachable block (ram,0x007187dc) */
		// /* WARNING: Removing unreachable block (ram,0x007187e0) */
		// /* WARNING: Removing unreachable block (ram,0x007187e4) */
		// /* WARNING: Removing unreachable block (ram,0x00718818) */
		// /* WARNING: Removing unreachable block (ram,0x007187f8) */
		// /* WARNING: Removing unreachable block (ram,0x00718834) */
		// /* WARNING: Removing unreachable block (ram,0x00718844) */
		// /* WARNING: Removing unreachable block (ram,0x00718848) */
		// /* WARNING: Removing unreachable block (ram,0x00718890) */
		// /* WARNING: Removing unreachable block (ram,0x00718880) */
		// /* WARNING: Removing unreachable block (ram,0x007188ac) */
		// /* WARNING: Removing unreachable block (ram,0x007188bc) */
		// /* WARNING: Removing unreachable block (ram,0x007188c0) */
		// /* WARNING: Removing unreachable block (ram,0x00718810) */
		//
		// undefined1  [16] FUN_00718618(void)
		//
		// {
		//   bool bVar1;
		//   undefined1 auVar2 [16];
		//   undefined4 uVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   ulong unaff_x23;
		//   long unaff_x26;
		//   long *unaff_x27;
		//   long *unaff_x28;
		//   float fVar7;
		//   float fVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   undefined8 uVar13;
		//   double dVar14;
		//   undefined1 auVar15 [16];
		//   ulong uVar16;
		//   float fVar17;
		//   double in_stack_00000000;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack0000000000000038;
		//   undefined4 uStack000000000000003c;
		//
		//   func_0x00ba33d4();
		//   fVar7 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//     fVar8 = (float)FUN_00717990(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     fVar8 = (float)FUN_00717990();
		//   }
		//   lVar6 = FUN_007191a0();
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar5 = func_0x00ba3c54(lVar6,0);
		//   func_0x00ba33d4(fVar7 - (fVar8 + (float)iVar5),&stack0x00000010,0);
		//   if ((unaff_x23 & 1) == 0) {
		//     fVar7 = (float)func_0x00ba33cc(&stack0x00000020,0);
		//     fVar8 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//     if (fVar7 != fVar8 && fVar7 < fVar8 == (NAN(fVar7) || NAN(fVar8))) goto code_r0x007186cc;
		//     bVar1 = false;
		//   }
		//   else {
		// code_r0x007186cc:
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//       fVar8 = (float)FUN_00717924(0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       fVar8 = (float)FUN_00717924();
		//     }
		//     lVar6 = FUN_007191a0();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = func_0x00ba3b7c(lVar6,0);
		//     func_0x00ba33c4((fVar7 - fVar8) + (float)iVar5);
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//       fVar8 = (float)FUN_00717924(0);
		//       FUN_0051ea2c(0);
		//     }
		//     else {
		//       fVar8 = (float)FUN_00717924();
		//     }
		//     lVar6 = FUN_007191a0();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = func_0x00ba3b7c(lVar6,0);
		//     func_0x00ba33c4(fVar7 - (fVar8 + (float)iVar5),&stack0x00000010,0);
		//     bVar1 = true;
		//   }
		//   if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//   }
		//   lVar6 = **(long **)(*unaff_x28 + 0xb8);
		//   if (lVar6 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar5 = FUN_0070e7c0(lVar6);
		//   if (iVar5 == 7) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     uVar4 = uStack0000000000000038;
		//     uVar3 = uStack0000000000000030;
		//     if (lVar6 != unaff_x21) {
		//       if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//       }
		//       lVar6 = **(long **)(*unaff_x28 + 0xb8);
		//       if (lVar6 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000000 = 0.0;
		//       FUN_0070e2c4(lVar6);
		//       func_0x00ba3464(0,0,&stack0x00000030,0);
		//       if (unaff_x21 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00719230(uVar3,uStack0000000000000034,uVar4,uStack000000000000003c);
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar6 = FUN_00717aec();
		//   if (lVar6 == unaff_x20) {
		//     lVar6 = *unaff_x27;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar6 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     auVar2 = ZEXT816(0);
		//     auVar15 = ZEXT816(0);
		//     if (lVar6 == unaff_x20) {
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar8 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar7 - fVar8,0,0);
		//       auVar15 = func_0x00b98cd4(0);
		//       goto code_r0x00718c38;
		//     }
		//     if (bVar1) goto code_r0x00718c40;
		// code_r0x00718da4:
		//     uVar9 = auVar2._8_8_;
		//     uVar10 = auVar2._0_8_;
		//     lVar6 = *unaff_x27;
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar6 = *unaff_x27;
		//     }
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(lVar6 + 0xb8) + 0x1c),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     FUN_00717fbc(*(undefined4 *)(*(long *)(*unaff_x27 + 0xb8) + 0x10),2);
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     if (lVar6 == unaff_x19) {
		//       fVar7 = (float)func_0x00ba33cc(&stack0x00000020,0);
		//       fVar8 = (float)func_0x00ba33cc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar7 - fVar8,0,0);
		//       fVar7 = (float)func_0x00b98cd4(0);
		//     }
		//     else {
		//       fVar7 = 0.0;
		//     }
		//   }
		//   else {
		//     uVar9 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar7 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar8 = (float)FUN_00717990();
		//     uVar10 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(uVar9,fVar7 - fVar8,uVar10,uVar11);
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar10 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar9,uVar10,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar15 = FUN_0071692c(0,0,0,0);
		// code_r0x00718c38:
		//     auVar2 = auVar15;
		//     if (!bVar1) goto code_r0x00718da4;
		// code_r0x00718c40:
		//     uVar9 = auVar15._8_8_;
		//     uVar10 = auVar15._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar6 = FUN_00717aec();
		//     auVar2._8_8_ = uVar9;
		//     auVar2._0_8_ = uVar10;
		//     if (lVar6 == unaff_x19) goto code_r0x00718da4;
		//     fVar7 = (float)func_0x00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = FUN_007191a0();
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar5 = func_0x00ba3b7c(lVar6,0);
		//     uVar11 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar12 = FUN_00717924();
		//     uVar13 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar7 + (float)iVar5,uVar11,uVar12,uVar13);
		//     uVar11 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar12 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar11,uVar12,0);
		//     func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     fVar7 = (float)FUN_00717754(0,0,0,0);
		//   }
		//   uVar4 = uStack0000000000000018;
		//   uVar3 = uStack0000000000000010;
		//   fVar8 = (float)func_0x00ba3280(&stack0x00000020,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar8 = -(float)uVar10 - fVar8;
		//   dVar14 = (double)modf((double)fVar8);
		//   if (fVar8 < 0.0 == NAN(fVar8)) {
		//     if (dVar14 == 0.5) {
		//       fVar8 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar17 = (float)(int)(fVar8 + 0.5);
		//   }
		//   else if (dVar14 == -0.5) {
		//     fVar8 = -1.0;
		// code_r0x00718f18:
		//     fVar17 = (float)in_stack_00000000;
		//     if (((long)in_stack_00000000 & 1U) != 0) {
		//       fVar17 = (float)in_stack_00000000 + fVar8;
		//     }
		//   }
		//   else {
		//     fVar17 = (float)(int)(fVar8 + -0.5);
		//   }
		//   fVar8 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar8 = -fVar7 - fVar8;
		//   dVar14 = (double)modf((double)fVar8);
		//   if (fVar8 < 0.0 == NAN(fVar8)) {
		//     if (dVar14 != 0.5) {
		//       uVar16 = (ulong)(uint)(int)(fVar8 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar7 = 1.0;
		//   }
		//   else {
		//     if (dVar14 != -0.5) {
		//       uVar16 = (ulong)(uint)(int)(fVar8 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar7 = -1.0;
		//   }
		//   fVar8 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar8 = (float)in_stack_00000000 + fVar7;
		//   }
		//   uVar16 = (ulong)(uint)fVar8;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar17,uVar16);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar11 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar3,uStack0000000000000014,uVar4,uStack000000000000001c,0,0,uVar11,uVar16,0);
		//   auVar15._8_8_ = uVar9;
		//   auVar15._0_8_ = uVar10;
		//   return auVar15;
		// }
	}

	[IteratorStateMachineAttribute]
	// RVA: 0x718710
	private IEnumerator StartShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$StartShow @ 0x718710
		// // System_Collections_IEnumerator_o* AdPanel__StartShow (AdPanel_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00718bd0) */
		//
		// undefined1  [16] FUN_00718710(void)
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
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3b7c(lVar5,0);
		//   func_0x00ba33c4((unaff_s10 - unaff_s11) + (float)iVar4);
		//   fVar6 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//     fVar7 = (float)FUN_00717924(0);
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     fVar7 = (float)FUN_00717924();
		//   }
		//   lVar5 = FUN_007191a0();
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = func_0x00ba3b7c(lVar5,0);
		//   func_0x00ba33c4(fVar6 - (fVar7 + (float)iVar4),&stack0x00000010,0);
		//   if ((unaff_x25 & 1) == 0) {
		//     fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     if (fVar6 != fVar7 && fVar6 < fVar7 == (NAN(fVar6) || NAN(fVar7))) {
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000030,0);
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//         fVar7 = (float)FUN_00717990(0);
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         fVar7 = (float)FUN_00717990();
		//       }
		//       lVar5 = FUN_007191a0();
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = func_0x00ba3c54(lVar5,0);
		//       func_0x00ba33d4((fVar6 - fVar7) + (float)iVar4);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//         fVar7 = (float)FUN_00717990(0);
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         fVar7 = (float)FUN_00717990();
		//       }
		//       lVar5 = FUN_007191a0();
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = func_0x00ba3c54(lVar5,0);
		//       func_0x00ba33d4(fVar6 - (fVar7 + (float)iVar4),&stack0x00000010,0);
		//       goto code_r0x007188e4;
		//     }
		//     bVar1 = false;
		//   }
		//   else {
		// code_r0x007188e4:
		//     bVar1 = true;
		//   }
		//   if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//   }
		//   lVar5 = **(long **)(*unaff_x28 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar5);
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
		//       lVar5 = **(long **)(*unaff_x28 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000000 = 0.0;
		//       FUN_0070e2c4(lVar5);
		//       func_0x00ba3464(0,0,&stack0x00000030,0);
		//       if (unaff_x21 == 0) {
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
		//     if (lVar5 == unaff_x20) goto code_r0x00718b48;
		//     uVar8 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar8,uVar9,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar13 = FUN_0071692c(0,0,0,0);
		//   }
		//   else {
		// code_r0x00718b48:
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
		//       fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar6 - fVar7,0,0);
		//       auVar13 = func_0x00b98cd4(0);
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
		//     fVar6 = (float)func_0x00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = func_0x00ba3b7c(lVar5,0);
		//     uVar9 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717924();
		//     uVar11 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar6 + (float)iVar4,uVar9,uVar10,uVar11);
		//     uVar9 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar10 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar9,uVar10,0);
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
		//   fVar7 = -auVar13._0_4_ - fVar7;
		//   dVar12 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar12 == 0.5) {
		//       fVar7 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar12 == -0.5) {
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
		//   dVar12 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar12 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar12 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,0,0,uVar9,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = auVar13._0_8_;
		//   return auVar14;
		// }
	}

	// RVA: 0x7187B0
	public void Show() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$Show @ 0x7187B0
		// // void AdPanel__Show (AdPanel_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00718bd0) */
		//
		// undefined1  [16] FUN_007187b0(void)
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
		//   float fVar16;
		//   double in_stack_00000000;
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack0000000000000038;
		//   undefined4 uStack000000000000003c;
		//
		//   func_0x00ba33c4(&stack0x00000010,0);
		//   if ((unaff_x25 & 1) == 0) {
		//     fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//     fVar7 = (float)func_0x00ba33bc(&stack0x00000010,0);
		//     if (fVar6 != fVar7 && fVar6 < fVar7 == (NAN(fVar6) || NAN(fVar7))) {
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000030,0);
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//         fVar7 = (float)FUN_00717990(0);
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         fVar7 = (float)FUN_00717990();
		//       }
		//       lVar5 = FUN_007191a0();
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = func_0x00ba3c54(lVar5,0);
		//       func_0x00ba33d4((fVar6 - fVar7) + (float)iVar4);
		//       fVar6 = (float)func_0x00ba33cc(&stack0x00000010,0);
		//       if (unaff_x20 == 0) {
		//         FUN_0051ea2c(0);
		//         fVar7 = (float)FUN_00717990(0);
		//         FUN_0051ea2c(0);
		//       }
		//       else {
		//         fVar7 = (float)FUN_00717990();
		//       }
		//       lVar5 = FUN_007191a0();
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c();
		//       }
		//       iVar4 = func_0x00ba3c54(lVar5,0);
		//       func_0x00ba33d4(fVar6 - (fVar7 + (float)iVar4),&stack0x00000010,0);
		//       goto code_r0x007188e4;
		//     }
		//     bVar1 = false;
		//   }
		//   else {
		// code_r0x007188e4:
		//     bVar1 = true;
		//   }
		//   if ((*(byte *)(unaff_x26 + 0xd62) & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//   }
		//   lVar5 = **(long **)(*unaff_x28 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar5);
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
		//       lVar5 = **(long **)(*unaff_x28 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000000 = 0.0;
		//       FUN_0070e2c4(lVar5);
		//       func_0x00ba3464(0,0,&stack0x00000030,0);
		//       if (unaff_x21 == 0) {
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
		//     if (lVar5 == unaff_x20) goto code_r0x00718b48;
		//     uVar8 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar8,uVar9,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar13 = FUN_0071692c(0,0,0,0);
		//   }
		//   else {
		// code_r0x00718b48:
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
		//       fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar6 - fVar7,0,0);
		//       auVar13 = func_0x00b98cd4(0);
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
		//     fVar6 = (float)func_0x00ba339c(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = FUN_007191a0();
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = func_0x00ba3b7c(lVar5,0);
		//     uVar9 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717924();
		//     uVar11 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar6 + (float)iVar4,uVar9,uVar10,uVar11);
		//     uVar9 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar10 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar9,uVar10,0);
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
		//   fVar7 = -auVar13._0_4_ - fVar7;
		//   dVar12 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar12 == 0.5) {
		//       fVar7 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar12 == -0.5) {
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
		//   dVar12 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar12 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar12 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar9 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,0,0,uVar9,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = auVar13._0_8_;
		//   return auVar14;
		// }
	}

	// RVA: 0x7188F0
	public void Skip() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$Skip @ 0x7188F0
		// // void AdPanel__Skip (AdPanel_o* __this, const MethodInfo* method);
		//
		// undefined1  [16] FUN_007188f0(ulong param_1)
		//
		// {
		//   undefined1 auVar1 [16];
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long lVar5;
		//   int unaff_w24;
		//   int unaff_w25;
		//   long unaff_x26;
		//   long *unaff_x27;
		//   long *unaff_x28;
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//   undefined4 uStack0000000000000030;
		//   undefined4 uStack0000000000000034;
		//   undefined4 uStack0000000000000038;
		//   undefined4 uStack000000000000003c;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     *(undefined1 *)(unaff_x26 + 0xd62) = 1;
		//   }
		//   lVar5 = **(long **)(*unaff_x28 + 0xb8);
		//   if (lVar5 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar4 = FUN_0070e7c0(lVar5);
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
		//       lVar5 = **(long **)(*unaff_x28 + 0xb8);
		//       if (lVar5 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       in_stack_00000000 = 0.0;
		//       FUN_0070e2c4(lVar5);
		//       func_0x00ba3464(0,0,&stack0x00000030,0);
		//       if (unaff_x21 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00719230(uVar2,uStack0000000000000034,uVar3,uStack000000000000003c);
		//     }
		//   }
		//   if (unaff_w25 == 0) {
		// code_r0x00718b48:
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
		//       fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar6 - fVar7,0,0);
		//       auVar14 = func_0x00b98cd4(0);
		//       goto code_r0x00718c38;
		//     }
		//     if (unaff_w24 != 0) goto code_r0x00718c40;
		// code_r0x00718da4:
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
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x20) goto code_r0x00718b48;
		//     uVar8 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar8,uVar9,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar14 = FUN_0071692c(0,0,0,0);
		// code_r0x00718c38:
		//     auVar1 = auVar14;
		//     if (unaff_w24 == 0) goto code_r0x00718da4;
		// code_r0x00718c40:
		//     uVar8 = auVar14._8_8_;
		//     uVar9 = auVar14._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar8;
		//     auVar1._0_8_ = uVar9;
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
		//     uVar10 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717924();
		//     uVar12 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar6 + (float)iVar4,uVar10,uVar11,uVar12);
		//     uVar10 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar11 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar10,uVar11,0);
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
		//   fVar7 = -(float)uVar9 - fVar7;
		//   dVar13 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 == 0.5) {
		//       fVar7 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar13 == -0.5) {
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
		//   dVar13 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar13 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,0,0,uVar10,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = uVar9;
		//   return auVar14;
		// }
	}

	// RVA: 0x718998
	public void PlayNow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$PlayNow @ 0x718998
		// // void AdPanel__PlayNow (AdPanel_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Removing unreachable block (ram,0x00718f28) */
		// /* WARNING: Removing unreachable block (ram,0x00718fb0) */
		//
		// undefined1  [16] FUN_00718998(void)
		//
		// {
		//   undefined1 auVar1 [16];
		//   undefined4 uVar2;
		//   undefined4 uVar3;
		//   int iVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   int unaff_w24;
		//   int unaff_w25;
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   FUN_0051ea2c(0);
		//   FUN_0070e2c4();
		//   func_0x00ba3464(0,0,&stack0x00000030,0);
		//   if (unaff_x21 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00719230();
		//   if (unaff_w25 == 0) {
		// code_r0x00718b48:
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
		//       fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar6 - fVar7,0,0);
		//       auVar14 = func_0x00b98cd4(0);
		//       goto code_r0x00718c38;
		//     }
		//     if (unaff_w24 != 0) goto code_r0x00718c40;
		// code_r0x00718da4:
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
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x20) goto code_r0x00718b48;
		//     uVar8 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     func_0x00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar8,uVar9,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar14 = FUN_0071692c(0,0,0,0);
		// code_r0x00718c38:
		//     auVar1 = auVar14;
		//     if (unaff_w24 == 0) goto code_r0x00718da4;
		// code_r0x00718c40:
		//     uVar8 = auVar14._8_8_;
		//     uVar9 = auVar14._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar8;
		//     auVar1._0_8_ = uVar9;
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
		//     uVar10 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717924();
		//     uVar12 = func_0x00ba33cc(&stack0x00000010,0);
		//     func_0x00ba323c(fVar6 + (float)iVar4,uVar10,uVar11,uVar12);
		//     uVar10 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar11 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar10,uVar11,0);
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
		//   fVar7 = -(float)uVar9 - fVar7;
		//   dVar13 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 == 0.5) goto code_r0x00718f2c;
		//     iVar4 = (int)(fVar7 + 0.5);
		//   }
		//   else if (dVar13 == -0.5) {
		// code_r0x00718f2c:
		//     iVar4 = 0;
		//   }
		//   else {
		//     iVar4 = (int)(fVar7 + -0.5);
		//   }
		//   fVar7 = (float)func_0x00ba3290(&stack0x00000020,0);
		//   fVar7 = -fVar6 - fVar7;
		//   dVar13 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//   }
		//   else if (dVar13 != -0.5) {
		//     uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//     goto code_r0x00718fd4;
		//   }
		//   uVar15 = 0;
		// code_r0x00718fd4:
		//   FUN_0074cc70(iVar4,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,0,0,uVar10,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = uVar9;
		//   return auVar14;
		// }
	}

	// RVA: 0x7189FC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] AdPanel$$.ctor @ 0x7189FC
		// // void AdPanel___ctor (AdPanel_o* __this, const MethodInfo* method);
		//
		// undefined1  [16] FUN_007189fc(void)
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
		//   int unaff_w25;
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
		//   undefined4 uStack0000000000000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   if (unaff_w25 == 0) {
		// code_r0x00718b48:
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
		//       fVar6 = (float)func_0x00ba33bc(&stack0x00000020,0);
		//       fVar7 = (float)func_0x00ba33bc(&stack0x00000030,0);
		//       if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       func_0x00b9884c(fVar6 - fVar7,0,0);
		//       auVar14 = func_0x00b98cd4(0);
		//       goto code_r0x00718c38;
		//     }
		//     if (unaff_w24 != 0) goto code_r0x00718c40;
		// code_r0x00718da4:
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
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     if (lVar5 == unaff_x20) goto code_r0x00718b48;
		//     uVar8 = func_0x00ba3280(&stack0x00000030,0);
		//     fVar6 = (float)func_0x00ba33ac(&stack0x00000030,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     fVar7 = (float)FUN_00717990();
		//     uVar9 = func_0x00ba33bc(&stack0x00000010,0);
		//     if (unaff_x20 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar10 = FUN_00717990();
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(uVar8,fVar6 - fVar7,uVar9,uVar10);
		//     uVar8 = func_0x00ba33bc(&stack0x00000010,0);
		//     uVar9 = func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar8,uVar9,0);
		//     func_0x00ba33bc(&stack0x00000020,0);
		//     if (((*(byte *)(*unaff_x27 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x27 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     auVar14 = FUN_0071692c(0,0,0,0);
		// code_r0x00718c38:
		//     auVar1 = auVar14;
		//     if (unaff_w24 == 0) goto code_r0x00718da4;
		// code_r0x00718c40:
		//     uVar8 = auVar14._8_8_;
		//     uVar9 = auVar14._0_8_;
		//     if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar5 = FUN_00717aec();
		//     auVar1._8_8_ = uVar8;
		//     auVar1._0_8_ = uVar9;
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
		//     uVar10 = func_0x00ba3290(&stack0x00000010,0);
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = FUN_00717924();
		//     uVar12 = func_0x00ba33cc(&stack0x00000010,0);
		//     in_stack_00000000 = 0.0;
		//     func_0x00ba323c(fVar6 + (float)iVar4,uVar10,uVar11,uVar12);
		//     uVar10 = func_0x00ba33cc(&stack0x00000010,0);
		//     uVar11 = func_0x00ba33cc(&stack0x00000020,0);
		//     if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     func_0x00b98834(uVar10,uVar11,0);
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
		//   fVar7 = -(float)uVar9 - fVar7;
		//   dVar13 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 == 0.5) {
		//       fVar7 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar16 = (float)(int)(fVar7 + 0.5);
		//   }
		//   else if (dVar13 == -0.5) {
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
		//   dVar13 = (double)modf((double)fVar7);
		//   if (fVar7 < 0.0 == NAN(fVar7)) {
		//     if (dVar13 != 0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = 1.0;
		//   }
		//   else {
		//     if (dVar13 != -0.5) {
		//       uVar15 = (ulong)(uint)(int)(fVar7 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar6 = -1.0;
		//   }
		//   fVar7 = (float)in_stack_00000000;
		//   if (((long)in_stack_00000000 & 1U) != 0) {
		//     fVar7 = (float)in_stack_00000000 + fVar6;
		//   }
		//   uVar15 = (ulong)(uint)fVar7;
		// code_r0x00718fd4:
		//   FUN_0074cc70(fVar16,uVar15);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar10 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar2,uStack0000000000000014,uVar3,uStack000000000000001c,0,0,uVar10,uVar15,0);
		//   auVar14._8_8_ = uVar8;
		//   auVar14._0_8_ = uVar9;
		//   return auVar14;
		// }
	}
}
