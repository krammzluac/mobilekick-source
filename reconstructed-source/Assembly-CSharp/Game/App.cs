// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3766 | Namespace: (global) | Type: App
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class App
{
	// Fields
	private static bool _isMobile; // 0x0
	private static bool _initialized; // 0x1

	// Properties
	public static bool initialized { get; }
	public static bool isMobile { get; }
	public static bool isPC { get; }

	// Methods

	// RVA: 0x7190C8
	public static bool get_initialized() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] App$$get_initialized @ 0x7190C8
		// // bool App__get_initialized (const MethodInfo* method);
		//
		// undefined1  [16]
		// FUN_007190c8(ulong param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
		//             undefined4 param_5)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   undefined4 uVar8;
		//   int iVar9;
		//   uint uVar10;
		//   long lVar11;
		//   long *plVar12;
		//   long lVar13;
		//   float fVar20;
		//   uint unaff_w19;
		//   uint unaff_w20;
		//   long unaff_x21;
		//   long lVar14;
		//   long lVar15;
		//   uint uVar16;
		//   undefined8 uVar17;
		//   long *plVar18;
		//   long unaff_x29;
		//   float fVar19;
		//   undefined8 uVar21;
		//   undefined8 uVar22;
		//   double dVar23;
		//   undefined1 auVar24 [16];
		//   undefined1 auVar25 [16];
		//   ulong uVar26;
		//   uint uVar27;
		//   float fVar28;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   ulong uVar29;
		//   undefined8 uVar30;
		//   ulong uVar31;
		//   ulong uVar32;
		//   undefined4 unaff_s14;
		//   undefined4 unaff_s15;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined4 uStack0000000000000080;
		//   undefined4 uStack0000000000000084;
		//   undefined4 uStack0000000000000088;
		//   undefined4 uStack000000000000008c;
		//   undefined8 uStack_60;
		//   undefined8 uStack_58;
		//   undefined8 uStack_50;
		//   undefined8 uStack_48;
		//   undefined4 uStack_40;
		//   undefined4 uStack_3c;
		//   undefined4 uStack_38;
		//   undefined4 uStack_34;
		//   undefined4 uStack_30;
		//   undefined4 uStack_2c;
		//   undefined4 uStack_28;
		//   undefined4 uStack_24;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0141fc48);
		//     *(undefined1 *)(unaff_x21 + 0xe18) = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar13 = FUN_00711f98();
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar14 = *(long *)(lVar13 + 0x78);
		//   lVar13 = FUN_00711f98();
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar15 = *(long *)(lVar13 + 0x98);
		//   lVar13 = FUN_00711f98();
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar13 = *(long *)(lVar13 + 0xb8);
		//   *(undefined4 *)(unaff_x29 + 0x10) = unaff_s9;
		//   *(undefined4 *)(unaff_x29 + 0x14) = unaff_s8;
		//   *(undefined4 *)(unaff_x29 + 0x18) = unaff_s15;
		//   *(undefined4 *)(unaff_x29 + 0x1c) = unaff_s14;
		//   uVar27 = *(uint *)(unaff_x29 + -0x28);
		//   fVar28 = *(float *)(unaff_x29 + -0x24);
		//   uStack_20 = in_stack_00000000;
		//   uStack_18 = in_stack_00000008;
		//   uStack_10 = in_stack_00000010;
		//   uStack_8 = in_stack_00000018;
		//   uVar30 = 0;
		//   uStack_40 = uStack0000000000000080;
		//   uStack_3c = uStack0000000000000084;
		//   uStack_38 = uStack0000000000000088;
		//   uStack_34 = uStack000000000000008c;
		//   uStack_30 = param_2;
		//   uStack_2c = param_3;
		//   uStack_28 = param_4;
		//   uStack_24 = param_5;
		//   if ((bRam00000000014c8e19 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142bfb8);
		//     bRam00000000014c8e19 = 1;
		//   }
		//   uStack_50 = 0;
		//   uStack_48 = 0;
		//   FUN_00711e58();
		//   puVar4 = PTR_DAT_0145a070;
		//   lVar11 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar11 = *(long *)puVar4;
		//   }
		//   uVar8 = FUN_00717fbc(*(undefined4 *)(*(long *)(lVar11 + 0xb8) + 0x24),2);
		//   lVar11 = *(long *)PTR_DAT_01420d78;
		//   uVar17 = *(undefined8 *)PTR_DAT_0145a8a8;
		//   if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar11);
		//   }
		//   uVar17 = FUN_008f1c98(uVar17,0);
		//   plVar12 = (long *)FUN_00714350(uVar17,uVar8);
		//   if (plVar12 == (long *)0x0) {
		// code_r0x00718374:
		//     FUN_0051ea2c(0);
		//     plVar12 = (long *)0x0;
		//   }
		//   else {
		//     lVar11 = *plVar12;
		//     bVar2 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//     if ((*(byte *)(lVar11 + 0x120) < bVar2) ||
		//        (*(long *)(*(long *)(lVar11 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//       FUN_005555dc(&uStack_60,*(undefined8 *)(lVar11 + 0x40));
		//       uVar17 = FUN_0051f818(uStack_60);
		//       FUN_0051e99c(uVar17,0,0);
		//       func_0x005fd748(&uStack_60);
		//       goto code_r0x00718374;
		//     }
		//   }
		//   if ((char)plVar12[9] != '\0') {
		//     uVar27 = *(uint *)(plVar12 + 8);
		//     fVar28 = *(float *)((long)plVar12 + 0x44);
		//     *(undefined1 *)(plVar12 + 9) = 0;
		//     uVar30 = 0;
		//   }
		//   uVar29 = (ulong)uVar27;
		//   *(undefined4 *)(plVar12 + 2) = uStack_30;
		//   *(undefined4 *)((long)plVar12 + 0x14) = uStack_2c;
		//   *(undefined4 *)(plVar12 + 3) = uStack_28;
		//   *(undefined4 *)((long)plVar12 + 0x1c) = uStack_24;
		//   *(uint *)(plVar12 + 8) = uVar27;
		//   *(float *)((long)plVar12 + 0x44) = fVar28;
		//   plVar1 = plVar12 + 4;
		//   *(undefined4 *)(plVar12 + 6) = uStack_40;
		//   *(undefined4 *)((long)plVar12 + 0x34) = uStack_3c;
		//   *(undefined4 *)(plVar12 + 7) = uStack_38;
		//   *(undefined4 *)((long)plVar12 + 0x3c) = uStack_34;
		//   *(undefined4 *)(plVar12 + 4) = uStack_40;
		//   *(undefined4 *)((long)plVar12 + 0x24) = uStack_3c;
		//   *(undefined4 *)(plVar12 + 5) = uStack_38;
		//   *(undefined4 *)((long)plVar12 + 0x2c) = uStack_34;
		//   func_0x00ba33bc(&uStack_30,0);
		//   func_0x00ba33c4(plVar1,0);
		//   func_0x00ba33cc(&uStack_30,0);
		//   func_0x00ba33d4(plVar1,0);
		//   lVar11 = *(long *)puVar4;
		//   if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar11 = *(long *)puVar4;
		//   }
		//   plVar18 = *(long **)(*(long *)(lVar11 + 0xb8) + 0x40);
		//   if (plVar18 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar18 + 600))(plVar18,plVar12,*(undefined8 *)(*plVar18 + 0x260));
		//   func_0x00ba3254(uStack_30,uStack_2c,uStack_28,uStack_24,&uStack_50,0);
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   puVar3 = PTR_DAT_0142ee00;
		//   lVar11 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar9 = FUN_0070e7c0(lVar11);
		//   if (iVar9 != 0xc) {
		//     if (iVar9 == 8) {
		//       lVar13 = *(long *)puVar4;
		//       if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar13 = *(long *)puVar4;
		//       }
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(lVar13 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//     }
		//     else {
		//       if ((unaff_w20 & 1) == 0) {
		//         fVar20 = (float)func_0x00ba33bc(&uStack_40,0);
		//         fVar19 = (float)func_0x00ba33bc(&uStack_50,0);
		//         if (fVar20 != fVar19 && fVar20 < fVar19 == (NAN(fVar20) || NAN(fVar19)))
		//         goto code_r0x0071859c;
		//         uVar27 = 0;
		//         if ((unaff_w19 & 1) == 0) goto code_r0x007186a8;
		// code_r0x007186cc:
		//         fVar20 = (float)func_0x00ba33bc(&uStack_30,0);
		//         if (lVar15 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar19 = (float)FUN_00717924(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar19 = (float)FUN_00717924(lVar15);
		//         }
		//         lVar11 = FUN_007191a0(lVar15);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar9 = func_0x00ba3b7c(lVar11,0);
		//         func_0x00ba33c4((fVar20 - fVar19) + (float)iVar9,plVar1,0);
		//         fVar20 = (float)func_0x00ba33bc(&uStack_50,0);
		//         if (lVar15 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar19 = (float)FUN_00717924(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar19 = (float)FUN_00717924(lVar15);
		//         }
		//         lVar11 = FUN_007191a0(lVar15);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar9 = func_0x00ba3b7c(lVar11,0);
		//         func_0x00ba33c4(fVar20 - (fVar19 + (float)iVar9),&uStack_50,0);
		//         if (uVar27 == 0) {
		//           fVar20 = (float)func_0x00ba33bc(&uStack_40,0);
		//           fVar19 = (float)func_0x00ba33bc(&uStack_50,0);
		//           if (fVar20 != fVar19 && fVar20 < fVar19 == (NAN(fVar20) || NAN(fVar19))) {
		//             fVar20 = (float)func_0x00ba33cc(&uStack_30,0);
		//             if (lVar14 == 0) {
		//               FUN_0051ea2c(0);
		//               fVar19 = (float)FUN_00717990(0);
		//               FUN_0051ea2c(0);
		//             }
		//             else {
		//               fVar19 = (float)FUN_00717990(lVar14);
		//             }
		//             lVar11 = FUN_007191a0(lVar14);
		//             if (lVar11 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             iVar9 = func_0x00ba3c54(lVar11,0);
		//             func_0x00ba33d4((fVar20 - fVar19) + (float)iVar9,plVar1,0);
		//             fVar20 = (float)func_0x00ba33cc(&uStack_50,0);
		//             if (lVar14 == 0) {
		//               FUN_0051ea2c(0);
		//               fVar19 = (float)FUN_00717990(0);
		//               FUN_0051ea2c(0);
		//             }
		//             else {
		//               fVar19 = (float)FUN_00717990(lVar14);
		//             }
		//             lVar11 = FUN_007191a0(lVar14);
		//             if (lVar11 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             iVar9 = func_0x00ba3c54(lVar11,0);
		//             func_0x00ba33d4(fVar20 - (fVar19 + (float)iVar9),&uStack_50,0);
		//             goto code_r0x007188e4;
		//           }
		//           uVar27 = 0;
		//         }
		//         else {
		// code_r0x007188e4:
		//           uVar27 = 1;
		//         }
		//         uVar16 = 1;
		//       }
		//       else {
		// code_r0x0071859c:
		//         fVar20 = (float)func_0x00ba33cc(&uStack_30,0);
		//         if (lVar14 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar19 = (float)FUN_00717990(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar19 = (float)FUN_00717990(lVar14);
		//         }
		//         lVar11 = FUN_007191a0(lVar14);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar9 = func_0x00ba3c54(lVar11,0);
		//         func_0x00ba33d4((fVar20 - fVar19) + (float)iVar9,plVar1,0);
		//         fVar20 = (float)func_0x00ba33cc(&uStack_50,0);
		//         if (lVar14 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar19 = (float)FUN_00717990(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar19 = (float)FUN_00717990(lVar14);
		//         }
		//         lVar11 = FUN_007191a0(lVar14);
		//         if (lVar11 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar9 = func_0x00ba3c54(lVar11,0);
		//         func_0x00ba33d4(fVar20 - (fVar19 + (float)iVar9),&uStack_50,0);
		//         uVar27 = 1;
		//         if ((unaff_w19 & 1) != 0) goto code_r0x007186cc;
		// code_r0x007186a8:
		//         fVar20 = (float)func_0x00ba33cc(&uStack_40,0);
		//         fVar19 = (float)func_0x00ba33cc(&uStack_50,0);
		//         if (fVar20 != fVar19 && fVar20 < fVar19 == (NAN(fVar20) || NAN(fVar19)))
		//         goto code_r0x007186cc;
		//         uVar16 = 0;
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar11 = **(long **)(*(long *)puVar3 + 0xb8);
		//       if (lVar11 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar9 = FUN_0070e7c0(lVar11);
		//       if (iVar9 == 7) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar11 = FUN_00717aec();
		//         uVar7 = uStack_24;
		//         uVar6 = uStack_28;
		//         uVar5 = uStack_2c;
		//         uVar8 = uStack_30;
		//         if (lVar11 != lVar13) {
		//           if ((bRam00000000014c8d62 & 1) == 0) {
		//             FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//             bRam00000000014c8d62 = 1;
		//           }
		//           lVar11 = **(long **)(*(long *)puVar3 + 0xb8);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uStack_60 = 0.0;
		//           FUN_0070e2c4(lVar11,&uStack_60);
		//           uVar10 = func_0x00ba3464((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,&uStack_30,0);
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00719230(uVar8,uVar5,uVar6,uVar7,lVar13,uVar10 & 1,0,uVar27 & uVar16,0);
		//         }
		//       }
		//       if (uVar27 == 0) {
		// code_r0x00718b48:
		//         lVar13 = *(long *)puVar4;
		//         if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar13 = *(long *)puVar4;
		//         }
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(lVar13 + 0xb8) + 0x1c),2);
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar13 = FUN_00717aec();
		//         auVar24 = ZEXT816(0);
		//         if (lVar13 == lVar14) {
		//           fVar20 = (float)func_0x00ba33bc(&uStack_40,0);
		//           fVar19 = (float)func_0x00ba33bc(&uStack_30,0);
		//           if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar30 = func_0x00b9884c(fVar20 - fVar19,0,0);
		//           auVar24 = func_0x00b98cd4(uVar29,0,uVar30,0);
		//         }
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar13 = FUN_00717aec();
		//         if (lVar13 == lVar14) goto code_r0x00718b48;
		//         uVar30 = func_0x00ba3280(&uStack_30,0);
		//         fVar20 = (float)func_0x00ba33ac(&uStack_30,0);
		//         if (lVar14 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar19 = (float)FUN_00717990(lVar14);
		//         uVar17 = func_0x00ba33bc(&uStack_50,0);
		//         if (lVar14 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar21 = FUN_00717990(lVar14);
		//         uStack_60 = 0.0;
		//         uStack_58 = 0;
		//         func_0x00ba323c(uVar30,fVar20 - fVar19,uVar17,uVar21,&uStack_60,0);
		//         uVar30 = func_0x00ba33bc(&uStack_50,0);
		//         uVar17 = func_0x00ba33bc(&uStack_40,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar30 = func_0x00b98834(uVar30,uVar17,0);
		//         uVar17 = func_0x00ba33bc(&uStack_40,0);
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         auVar24 = FUN_0071692c((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,uStack_58 & 0xffffffff,
		//                                uStack_58._4_4_,uVar29,uVar30,0,uVar17,lVar14);
		//       }
		//       if (uVar16 != 0) {
		//         uVar30 = auVar24._8_8_;
		//         uVar29 = auVar24._0_8_;
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar13 = FUN_00717aec();
		//         auVar24._8_8_ = uVar30;
		//         auVar24._0_8_ = uVar29;
		//         if (lVar13 != lVar15) {
		//           fVar20 = (float)func_0x00ba339c(&uStack_50,0);
		//           if (lVar15 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar13 = FUN_007191a0(lVar15);
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           iVar9 = func_0x00ba3b7c(lVar13,0);
		//           uVar17 = func_0x00ba3290(&uStack_50,0);
		//           if (lVar15 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar21 = FUN_00717924(lVar15);
		//           uVar22 = func_0x00ba33cc(&uStack_50,0);
		//           uStack_60 = 0.0;
		//           uStack_58 = 0;
		//           func_0x00ba323c(fVar20 + (float)iVar9,uVar17,uVar21,uVar22,&uStack_60,0);
		//           uVar17 = func_0x00ba33cc(&uStack_50,0);
		//           uVar21 = func_0x00ba33cc(&uStack_40,0);
		//           if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar17 = func_0x00b98834(uVar17,uVar21,0);
		//           uVar21 = func_0x00ba33cc(&uStack_40,0);
		//           if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           fVar28 = (float)FUN_00717754((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,
		//                                        uStack_58 & 0xffffffff,uStack_58._4_4_,fVar28,uVar17,0,uVar21
		//                                        ,lVar15);
		//           goto code_r0x00718e98;
		//         }
		//       }
		//       uVar30 = auVar24._8_8_;
		//       uVar29 = auVar24._0_8_;
		//       lVar13 = *(long *)puVar4;
		//       if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar13 = *(long *)puVar4;
		//       }
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(lVar13 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar13 = FUN_00717aec();
		//       if (lVar13 == lVar15) {
		//         fVar20 = (float)func_0x00ba33cc(&uStack_40,0);
		//         fVar19 = (float)func_0x00ba33cc(&uStack_30,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar17 = func_0x00b9884c(fVar20 - fVar19,0,0);
		//         fVar28 = (float)func_0x00b98cd4(fVar28,0,uVar17,0);
		//       }
		//       else {
		//         fVar28 = 0.0;
		//       }
		//     }
		//   }
		// code_r0x00718e98:
		//   uVar31 = uStack_50 & 0xffffffff;
		//   uVar8 = uStack_50._4_4_;
		//   uVar32 = uStack_48 & 0xffffffff;
		//   uVar5 = uStack_48._4_4_;
		//   fVar20 = (float)func_0x00ba3280(&uStack_40,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar20 = -(float)uVar29 - fVar20;
		//   dVar23 = (double)modf((double)fVar20,&uStack_60);
		//   if (fVar20 < 0.0 == NAN(fVar20)) {
		//     if (dVar23 == 0.5) {
		//       fVar20 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar19 = (float)(int)(fVar20 + 0.5);
		//   }
		//   else if (dVar23 == -0.5) {
		//     fVar20 = -1.0;
		// code_r0x00718f18:
		//     fVar19 = (float)uStack_60;
		//     if (((long)uStack_60 & 1U) != 0) {
		//       fVar19 = (float)uStack_60 + fVar20;
		//     }
		//   }
		//   else {
		//     fVar19 = (float)(int)(fVar20 + -0.5);
		//   }
		//   fVar20 = (float)func_0x00ba3290(&uStack_40,0);
		//   fVar20 = -fVar28 - fVar20;
		//   dVar23 = (double)modf((double)fVar20,&uStack_60);
		//   if (fVar20 < 0.0 == NAN(fVar20)) {
		//     if (dVar23 != 0.5) {
		//       uVar26 = (ulong)(uint)(int)(fVar20 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar28 = 1.0;
		//   }
		//   else {
		//     if (dVar23 != -0.5) {
		//       uVar26 = (ulong)(uint)(int)(fVar20 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar28 = -1.0;
		//   }
		//   fVar20 = (float)uStack_60;
		//   if (((long)uStack_60 & 1U) != 0) {
		//     fVar20 = (float)uStack_60 + fVar28;
		//   }
		//   uVar26 = (ulong)(uint)fVar20;
		// code_r0x00718fd4:
		//   uStack_60 = 0.0;
		//   FUN_0074cc70(fVar19,uVar26,&uStack_60,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar17 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar31,uVar8,uVar32,uVar5,(ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,uVar17,uVar26
		//                ,0);
		//   auVar25._8_8_ = uVar30;
		//   auVar25._0_8_ = uVar29;
		//   return auVar25;
		// }
	}

	// RVA: 0x719118
	public static bool get_isMobile() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] App$$get_isMobile @ 0x719118
		// // bool App__get_isMobile (const MethodInfo* method);
		//
		// undefined1  [16] FUN_00719118(long param_1)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   int iVar7;
		//   uint uVar8;
		//   long lVar9;
		//   long *plVar10;
		//   long lVar11;
		//   uint unaff_w19;
		//   uint unaff_w20;
		//   long lVar12;
		//   long lVar13;
		//   uint uVar14;
		//   undefined8 uVar15;
		//   long *plVar16;
		//   long unaff_x29;
		//   float fVar17;
		//   float fVar18;
		//   undefined8 uVar19;
		//   undefined8 uVar20;
		//   double dVar21;
		//   undefined1 auVar22 [16];
		//   undefined1 auVar23 [16];
		//   ulong uVar24;
		//   uint uVar25;
		//   float fVar26;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   ulong uVar27;
		//   undefined8 uVar28;
		//   undefined4 unaff_s10;
		//   ulong uVar29;
		//   undefined4 unaff_s11;
		//   undefined4 unaff_s12;
		//   ulong uVar30;
		//   undefined4 unaff_s13;
		//   undefined4 unaff_s14;
		//   undefined4 unaff_s15;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined4 uStack0000000000000080;
		//   undefined4 uStack0000000000000084;
		//   undefined4 uStack0000000000000088;
		//   undefined4 uStack000000000000008c;
		//   undefined8 uStack_60;
		//   undefined8 uStack_58;
		//   undefined8 uStack_50;
		//   undefined8 uStack_48;
		//   undefined4 uStack_40;
		//   undefined4 uStack_3c;
		//   undefined4 uStack_38;
		//   undefined4 uStack_34;
		//   undefined4 uStack_30;
		//   undefined4 uStack_2c;
		//   undefined4 uStack_28;
		//   undefined4 uStack_24;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   if (param_1 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar12 = *(long *)(param_1 + 0x78);
		//   lVar11 = FUN_00711f98();
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar13 = *(long *)(lVar11 + 0x98);
		//   lVar11 = FUN_00711f98();
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c();
		//   }
		//   lVar11 = *(long *)(lVar11 + 0xb8);
		//   *(undefined4 *)(unaff_x29 + 0x10) = unaff_s9;
		//   *(undefined4 *)(unaff_x29 + 0x14) = unaff_s8;
		//   *(undefined4 *)(unaff_x29 + 0x18) = unaff_s15;
		//   *(undefined4 *)(unaff_x29 + 0x1c) = unaff_s14;
		//   uVar25 = *(uint *)(unaff_x29 + -0x28);
		//   fVar26 = *(float *)(unaff_x29 + -0x24);
		//   uStack_20 = in_stack_00000000;
		//   uStack_18 = in_stack_00000008;
		//   uStack_10 = in_stack_00000010;
		//   uStack_8 = in_stack_00000018;
		//   uVar28 = 0;
		//   uStack_40 = uStack0000000000000080;
		//   uStack_3c = uStack0000000000000084;
		//   uStack_38 = uStack0000000000000088;
		//   uStack_34 = uStack000000000000008c;
		//   uStack_30 = unaff_s13;
		//   uStack_2c = unaff_s12;
		//   uStack_28 = unaff_s11;
		//   uStack_24 = unaff_s10;
		//   if ((bRam00000000014c8e19 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142bfb8);
		//     bRam00000000014c8e19 = 1;
		//   }
		//   uStack_50 = 0;
		//   uStack_48 = 0;
		//   FUN_00711e58();
		//   puVar4 = PTR_DAT_0145a070;
		//   lVar9 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar4;
		//   }
		//   uVar6 = FUN_00717fbc(*(undefined4 *)(*(long *)(lVar9 + 0xb8) + 0x24),2);
		//   lVar9 = *(long *)PTR_DAT_01420d78;
		//   uVar15 = *(undefined8 *)PTR_DAT_0145a8a8;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar9);
		//   }
		//   uVar15 = FUN_008f1c98(uVar15,0);
		//   plVar10 = (long *)FUN_00714350(uVar15,uVar6);
		//   if (plVar10 == (long *)0x0) {
		// code_r0x00718374:
		//     FUN_0051ea2c(0);
		//     plVar10 = (long *)0x0;
		//   }
		//   else {
		//     lVar9 = *plVar10;
		//     bVar2 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//     if ((*(byte *)(lVar9 + 0x120) < bVar2) ||
		//        (*(long *)(*(long *)(lVar9 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//       FUN_005555dc(&uStack_60,*(undefined8 *)(lVar9 + 0x40));
		//       uVar15 = FUN_0051f818(uStack_60);
		//       FUN_0051e99c(uVar15,0,0);
		//       func_0x005fd748(&uStack_60);
		//       goto code_r0x00718374;
		//     }
		//   }
		//   if ((char)plVar10[9] != '\0') {
		//     uVar25 = *(uint *)(plVar10 + 8);
		//     fVar26 = *(float *)((long)plVar10 + 0x44);
		//     *(undefined1 *)(plVar10 + 9) = 0;
		//     uVar28 = 0;
		//   }
		//   uVar27 = (ulong)uVar25;
		//   *(undefined4 *)(plVar10 + 2) = uStack_30;
		//   *(undefined4 *)((long)plVar10 + 0x14) = uStack_2c;
		//   *(undefined4 *)(plVar10 + 3) = uStack_28;
		//   *(undefined4 *)((long)plVar10 + 0x1c) = uStack_24;
		//   *(uint *)(plVar10 + 8) = uVar25;
		//   *(float *)((long)plVar10 + 0x44) = fVar26;
		//   plVar1 = plVar10 + 4;
		//   *(undefined4 *)(plVar10 + 6) = uStack_40;
		//   *(undefined4 *)((long)plVar10 + 0x34) = uStack_3c;
		//   *(undefined4 *)(plVar10 + 7) = uStack_38;
		//   *(undefined4 *)((long)plVar10 + 0x3c) = uStack_34;
		//   *(undefined4 *)(plVar10 + 4) = uStack_40;
		//   *(undefined4 *)((long)plVar10 + 0x24) = uStack_3c;
		//   *(undefined4 *)(plVar10 + 5) = uStack_38;
		//   *(undefined4 *)((long)plVar10 + 0x2c) = uStack_34;
		//   func_0x00ba33bc(&uStack_30,0);
		//   func_0x00ba33c4(plVar1,0);
		//   func_0x00ba33cc(&uStack_30,0);
		//   func_0x00ba33d4(plVar1,0);
		//   lVar9 = *(long *)puVar4;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar4;
		//   }
		//   plVar16 = *(long **)(*(long *)(lVar9 + 0xb8) + 0x40);
		//   if (plVar16 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar16 + 600))(plVar16,plVar10,*(undefined8 *)(*plVar16 + 0x260));
		//   func_0x00ba3254(uStack_30,uStack_2c,uStack_28,uStack_24,&uStack_50,0);
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   puVar3 = PTR_DAT_0142ee00;
		//   lVar9 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar7 = FUN_0070e7c0(lVar9);
		//   if (iVar7 != 0xc) {
		//     if (iVar7 == 8) {
		//       lVar11 = *(long *)puVar4;
		//       if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar11 = *(long *)puVar4;
		//       }
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(lVar11 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//     }
		//     else {
		//       if ((unaff_w20 & 1) == 0) {
		//         fVar18 = (float)func_0x00ba33bc(&uStack_40,0);
		//         fVar17 = (float)func_0x00ba33bc(&uStack_50,0);
		//         if (fVar18 != fVar17 && fVar18 < fVar17 == (NAN(fVar18) || NAN(fVar17)))
		//         goto code_r0x0071859c;
		//         uVar25 = 0;
		//         if ((unaff_w19 & 1) == 0) goto code_r0x007186a8;
		// code_r0x007186cc:
		//         fVar18 = (float)func_0x00ba33bc(&uStack_30,0);
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar17 = (float)FUN_00717924(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar17 = (float)FUN_00717924(lVar13);
		//         }
		//         lVar9 = FUN_007191a0(lVar13);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3b7c(lVar9,0);
		//         func_0x00ba33c4((fVar18 - fVar17) + (float)iVar7,plVar1,0);
		//         fVar18 = (float)func_0x00ba33bc(&uStack_50,0);
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar17 = (float)FUN_00717924(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar17 = (float)FUN_00717924(lVar13);
		//         }
		//         lVar9 = FUN_007191a0(lVar13);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3b7c(lVar9,0);
		//         func_0x00ba33c4(fVar18 - (fVar17 + (float)iVar7),&uStack_50,0);
		//         if (uVar25 == 0) {
		//           fVar18 = (float)func_0x00ba33bc(&uStack_40,0);
		//           fVar17 = (float)func_0x00ba33bc(&uStack_50,0);
		//           if (fVar18 != fVar17 && fVar18 < fVar17 == (NAN(fVar18) || NAN(fVar17))) {
		//             fVar18 = (float)func_0x00ba33cc(&uStack_30,0);
		//             if (lVar12 == 0) {
		//               FUN_0051ea2c(0);
		//               fVar17 = (float)FUN_00717990(0);
		//               FUN_0051ea2c(0);
		//             }
		//             else {
		//               fVar17 = (float)FUN_00717990(lVar12);
		//             }
		//             lVar9 = FUN_007191a0(lVar12);
		//             if (lVar9 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             iVar7 = func_0x00ba3c54(lVar9,0);
		//             func_0x00ba33d4((fVar18 - fVar17) + (float)iVar7,plVar1,0);
		//             fVar18 = (float)func_0x00ba33cc(&uStack_50,0);
		//             if (lVar12 == 0) {
		//               FUN_0051ea2c(0);
		//               fVar17 = (float)FUN_00717990(0);
		//               FUN_0051ea2c(0);
		//             }
		//             else {
		//               fVar17 = (float)FUN_00717990(lVar12);
		//             }
		//             lVar9 = FUN_007191a0(lVar12);
		//             if (lVar9 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             iVar7 = func_0x00ba3c54(lVar9,0);
		//             func_0x00ba33d4(fVar18 - (fVar17 + (float)iVar7),&uStack_50,0);
		//             goto code_r0x007188e4;
		//           }
		//           uVar25 = 0;
		//         }
		//         else {
		// code_r0x007188e4:
		//           uVar25 = 1;
		//         }
		//         uVar14 = 1;
		//       }
		//       else {
		// code_r0x0071859c:
		//         fVar18 = (float)func_0x00ba33cc(&uStack_30,0);
		//         if (lVar12 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar17 = (float)FUN_00717990(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar17 = (float)FUN_00717990(lVar12);
		//         }
		//         lVar9 = FUN_007191a0(lVar12);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3c54(lVar9,0);
		//         func_0x00ba33d4((fVar18 - fVar17) + (float)iVar7,plVar1,0);
		//         fVar18 = (float)func_0x00ba33cc(&uStack_50,0);
		//         if (lVar12 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar17 = (float)FUN_00717990(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar17 = (float)FUN_00717990(lVar12);
		//         }
		//         lVar9 = FUN_007191a0(lVar12);
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3c54(lVar9,0);
		//         func_0x00ba33d4(fVar18 - (fVar17 + (float)iVar7),&uStack_50,0);
		//         uVar25 = 1;
		//         if ((unaff_w19 & 1) != 0) goto code_r0x007186cc;
		// code_r0x007186a8:
		//         fVar18 = (float)func_0x00ba33cc(&uStack_40,0);
		//         fVar17 = (float)func_0x00ba33cc(&uStack_50,0);
		//         if (fVar18 != fVar17 && fVar18 < fVar17 == (NAN(fVar18) || NAN(fVar17)))
		//         goto code_r0x007186cc;
		//         uVar14 = 0;
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar9 = **(long **)(*(long *)puVar3 + 0xb8);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar7 = FUN_0070e7c0(lVar9);
		//       if (iVar7 == 7) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         if (lVar9 != lVar11) {
		//           if ((bRam00000000014c8d62 & 1) == 0) {
		//             FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//             bRam00000000014c8d62 = 1;
		//           }
		//           lVar9 = **(long **)(*(long *)puVar3 + 0xb8);
		//           if (lVar9 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uStack_60 = 0.0;
		//           FUN_0070e2c4(lVar9,&uStack_60);
		//           uVar8 = func_0x00ba3464((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,&uStack_30,0);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00719230(uStack_30,uStack_2c,uStack_28,uStack_24,lVar11,uVar8 & 1,0,uVar25 & uVar14,0)
		//           ;
		//         }
		//       }
		//       if (uVar25 == 0) {
		// code_r0x00718b48:
		//         lVar11 = *(long *)puVar4;
		//         if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar11 = *(long *)puVar4;
		//         }
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(lVar11 + 0xb8) + 0x1c),2);
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar11 = FUN_00717aec();
		//         auVar22 = ZEXT816(0);
		//         if (lVar11 == lVar12) {
		//           fVar18 = (float)func_0x00ba33bc(&uStack_40,0);
		//           fVar17 = (float)func_0x00ba33bc(&uStack_30,0);
		//           if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar28 = func_0x00b9884c(fVar18 - fVar17,0,0);
		//           auVar22 = func_0x00b98cd4(uVar27,0,uVar28,0);
		//         }
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar11 = FUN_00717aec();
		//         if (lVar11 == lVar12) goto code_r0x00718b48;
		//         uVar28 = func_0x00ba3280(&uStack_30,0);
		//         fVar18 = (float)func_0x00ba33ac(&uStack_30,0);
		//         if (lVar12 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar17 = (float)FUN_00717990(lVar12);
		//         uVar15 = func_0x00ba33bc(&uStack_50,0);
		//         if (lVar12 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar19 = FUN_00717990(lVar12);
		//         uStack_60 = 0.0;
		//         uStack_58 = 0;
		//         func_0x00ba323c(uVar28,fVar18 - fVar17,uVar15,uVar19,&uStack_60,0);
		//         uVar28 = func_0x00ba33bc(&uStack_50,0);
		//         uVar15 = func_0x00ba33bc(&uStack_40,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar28 = func_0x00b98834(uVar28,uVar15,0);
		//         uVar15 = func_0x00ba33bc(&uStack_40,0);
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         auVar22 = FUN_0071692c((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,uStack_58 & 0xffffffff,
		//                                uStack_58._4_4_,uVar27,uVar28,0,uVar15,lVar12);
		//       }
		//       if (uVar14 != 0) {
		//         uVar28 = auVar22._8_8_;
		//         uVar27 = auVar22._0_8_;
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar11 = FUN_00717aec();
		//         auVar22._8_8_ = uVar28;
		//         auVar22._0_8_ = uVar27;
		//         if (lVar11 != lVar13) {
		//           fVar18 = (float)func_0x00ba339c(&uStack_50,0);
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar11 = FUN_007191a0(lVar13);
		//           if (lVar11 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           iVar7 = func_0x00ba3b7c(lVar11,0);
		//           uVar15 = func_0x00ba3290(&uStack_50,0);
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar19 = FUN_00717924(lVar13);
		//           uVar20 = func_0x00ba33cc(&uStack_50,0);
		//           uStack_60 = 0.0;
		//           uStack_58 = 0;
		//           func_0x00ba323c(fVar18 + (float)iVar7,uVar15,uVar19,uVar20,&uStack_60,0);
		//           uVar15 = func_0x00ba33cc(&uStack_50,0);
		//           uVar19 = func_0x00ba33cc(&uStack_40,0);
		//           if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar15 = func_0x00b98834(uVar15,uVar19,0);
		//           uVar19 = func_0x00ba33cc(&uStack_40,0);
		//           if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           fVar26 = (float)FUN_00717754((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,
		//                                        uStack_58 & 0xffffffff,uStack_58._4_4_,fVar26,uVar15,0,uVar19
		//                                        ,lVar13);
		//           goto code_r0x00718e98;
		//         }
		//       }
		//       uVar28 = auVar22._8_8_;
		//       uVar27 = auVar22._0_8_;
		//       lVar11 = *(long *)puVar4;
		//       if (((*(byte *)(lVar11 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar11 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar11 = *(long *)puVar4;
		//       }
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(lVar11 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar11 = FUN_00717aec();
		//       if (lVar11 == lVar13) {
		//         fVar18 = (float)func_0x00ba33cc(&uStack_40,0);
		//         fVar17 = (float)func_0x00ba33cc(&uStack_30,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar15 = func_0x00b9884c(fVar18 - fVar17,0,0);
		//         fVar26 = (float)func_0x00b98cd4(fVar26,0,uVar15,0);
		//       }
		//       else {
		//         fVar26 = 0.0;
		//       }
		//     }
		//   }
		// code_r0x00718e98:
		//   uVar29 = uStack_50 & 0xffffffff;
		//   uVar6 = uStack_50._4_4_;
		//   uVar30 = uStack_48 & 0xffffffff;
		//   uVar5 = uStack_48._4_4_;
		//   fVar18 = (float)func_0x00ba3280(&uStack_40,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar18 = -(float)uVar27 - fVar18;
		//   dVar21 = (double)modf((double)fVar18,&uStack_60);
		//   if (fVar18 < 0.0 == NAN(fVar18)) {
		//     if (dVar21 == 0.5) {
		//       fVar18 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar17 = (float)(int)(fVar18 + 0.5);
		//   }
		//   else if (dVar21 == -0.5) {
		//     fVar18 = -1.0;
		// code_r0x00718f18:
		//     fVar17 = (float)uStack_60;
		//     if (((long)uStack_60 & 1U) != 0) {
		//       fVar17 = (float)uStack_60 + fVar18;
		//     }
		//   }
		//   else {
		//     fVar17 = (float)(int)(fVar18 + -0.5);
		//   }
		//   fVar18 = (float)func_0x00ba3290(&uStack_40,0);
		//   fVar18 = -fVar26 - fVar18;
		//   dVar21 = (double)modf((double)fVar18,&uStack_60);
		//   if (fVar18 < 0.0 == NAN(fVar18)) {
		//     if (dVar21 != 0.5) {
		//       uVar24 = (ulong)(uint)(int)(fVar18 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar26 = 1.0;
		//   }
		//   else {
		//     if (dVar21 != -0.5) {
		//       uVar24 = (ulong)(uint)(int)(fVar18 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar26 = -1.0;
		//   }
		//   fVar18 = (float)uStack_60;
		//   if (((long)uStack_60 & 1U) != 0) {
		//     fVar18 = (float)uStack_60 + fVar26;
		//   }
		//   uVar24 = (ulong)(uint)fVar18;
		// code_r0x00718fd4:
		//   uStack_60 = 0.0;
		//   FUN_0074cc70(fVar17,uVar24,&uStack_60,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar15 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar29,uVar6,uVar30,uVar5,(ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,uVar15,uVar24
		//                ,0);
		//   auVar23._8_8_ = uVar28;
		//   auVar23._0_8_ = uVar27;
		//   return auVar23;
		// }
	}

	// RVA: 0x719168
	public static bool get_isPC() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] App$$get_isPC @ 0x719168
		// // bool App__get_isPC (const MethodInfo* method);
		//
		// undefined1  [16]
		// FUN_00719168(undefined4 param_1,undefined4 param_2,ulong param_3,ulong param_4,undefined8 param_5,
		//             undefined8 param_6,long param_7)
		//
		// {
		//   long *plVar1;
		//   byte bVar2;
		//   undefined *puVar3;
		//   undefined *puVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   int iVar7;
		//   uint uVar8;
		//   long lVar9;
		//   long *plVar10;
		//   float fVar15;
		//   long unaff_x21;
		//   long unaff_x22;
		//   uint uVar11;
		//   undefined8 uVar12;
		//   long *plVar13;
		//   long unaff_x29;
		//   float fVar14;
		//   undefined8 uVar16;
		//   undefined8 uVar17;
		//   double dVar18;
		//   undefined1 auVar19 [16];
		//   undefined1 auVar20 [16];
		//   ulong uVar21;
		//   uint uVar22;
		//   float fVar23;
		//   ulong uVar24;
		//   undefined8 uVar25;
		//   undefined4 unaff_s10;
		//   ulong uVar26;
		//   undefined4 unaff_s11;
		//   ulong uVar27;
		//   undefined8 in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000040;
		//   undefined8 uStack0000000000000048;
		//   undefined4 uStack0000000000000080;
		//   undefined4 uStack0000000000000084;
		//   undefined4 uStack0000000000000088;
		//   undefined4 uStack000000000000008c;
		//   undefined8 uStack_60;
		//   undefined8 uStack_58;
		//   undefined8 uStack_50;
		//   undefined8 uStack_48;
		//   undefined4 uStack_40;
		//   undefined4 uStack_3c;
		//   undefined4 uStack_38;
		//   undefined4 uStack_34;
		//   undefined4 uStack_30;
		//   undefined4 uStack_2c;
		//   undefined4 uStack_28;
		//   undefined4 uStack_24;
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//   undefined8 uStack_10;
		//   undefined8 uStack_8;
		//
		//   uVar22 = *(uint *)(unaff_x29 + -0x28);
		//   fVar23 = *(float *)(unaff_x29 + -0x24);
		//   uStack_20 = in_stack_00000000;
		//   uStack_18 = in_stack_00000008;
		//   uStack_10 = in_stack_00000010;
		//   uStack_8 = in_stack_00000018;
		//   uStack0000000000000048 = in_stack_00000040;
		//   uVar25 = 0;
		//   uStack_40 = uStack0000000000000080;
		//   uStack_3c = uStack0000000000000084;
		//   uStack_38 = uStack0000000000000088;
		//   uStack_34 = uStack000000000000008c;
		//   uStack_30 = param_1;
		//   uStack_2c = param_2;
		//   uStack_28 = unaff_s11;
		//   uStack_24 = unaff_s10;
		//   if ((bRam00000000014c8e19 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142bfb8);
		//     bRam00000000014c8e19 = 1;
		//   }
		//   uStack_50 = 0;
		//   uStack_48 = 0;
		//   FUN_00711e58();
		//   puVar4 = PTR_DAT_0145a070;
		//   lVar9 = *(long *)PTR_DAT_0145a070;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar4;
		//   }
		//   uVar6 = FUN_00717fbc(*(undefined4 *)(*(long *)(lVar9 + 0xb8) + 0x24),2);
		//   lVar9 = *(long *)PTR_DAT_01420d78;
		//   uVar12 = *(undefined8 *)PTR_DAT_0145a8a8;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar9);
		//   }
		//   uVar12 = FUN_008f1c98(uVar12,0);
		//   plVar10 = (long *)FUN_00714350(uVar12,uVar6);
		//   if (plVar10 == (long *)0x0) {
		// code_r0x00718374:
		//     FUN_0051ea2c(0);
		//     plVar10 = (long *)0x0;
		//   }
		//   else {
		//     lVar9 = *plVar10;
		//     bVar2 = *(byte *)(*(long *)PTR_DAT_0142dec8 + 0x120);
		//     if ((*(byte *)(lVar9 + 0x120) < bVar2) ||
		//        (*(long *)(*(long *)(lVar9 + 200) + (ulong)bVar2 * 8 + -8) != *(long *)PTR_DAT_0142dec8)) {
		//       FUN_005555dc(&uStack_60,*(undefined8 *)(lVar9 + 0x40));
		//       uVar12 = FUN_0051f818(uStack_60);
		//       FUN_0051e99c(uVar12,0,0);
		//       func_0x005fd748(&uStack_60);
		//       goto code_r0x00718374;
		//     }
		//   }
		//   if ((char)plVar10[9] != '\0') {
		//     uVar22 = *(uint *)(plVar10 + 8);
		//     fVar23 = *(float *)((long)plVar10 + 0x44);
		//     *(undefined1 *)(plVar10 + 9) = 0;
		//     uVar25 = 0;
		//   }
		//   uVar24 = (ulong)uVar22;
		//   *(undefined4 *)(plVar10 + 2) = uStack_30;
		//   *(undefined4 *)((long)plVar10 + 0x14) = uStack_2c;
		//   *(undefined4 *)(plVar10 + 3) = uStack_28;
		//   *(undefined4 *)((long)plVar10 + 0x1c) = uStack_24;
		//   *(uint *)(plVar10 + 8) = uVar22;
		//   *(float *)((long)plVar10 + 0x44) = fVar23;
		//   plVar1 = plVar10 + 4;
		//   *(undefined4 *)(plVar10 + 6) = uStack_40;
		//   *(undefined4 *)((long)plVar10 + 0x34) = uStack_3c;
		//   *(undefined4 *)(plVar10 + 7) = uStack_38;
		//   *(undefined4 *)((long)plVar10 + 0x3c) = uStack_34;
		//   *(undefined4 *)(plVar10 + 4) = uStack_40;
		//   *(undefined4 *)((long)plVar10 + 0x24) = uStack_3c;
		//   *(undefined4 *)(plVar10 + 5) = uStack_38;
		//   *(undefined4 *)((long)plVar10 + 0x2c) = uStack_34;
		//   func_0x00ba33bc(&uStack_30,0);
		//   func_0x00ba33c4(plVar1,0);
		//   func_0x00ba33cc(&uStack_30,0);
		//   func_0x00ba33d4(plVar1,0);
		//   lVar9 = *(long *)puVar4;
		//   if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar9 = *(long *)puVar4;
		//   }
		//   plVar13 = *(long **)(*(long *)(lVar9 + 0xb8) + 0x40);
		//   if (plVar13 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   (**(code **)(*plVar13 + 600))(plVar13,plVar10,*(undefined8 *)(*plVar13 + 0x260));
		//   func_0x00ba3254(uStack_30,uStack_2c,uStack_28,uStack_24,&uStack_50,0);
		//   if ((bRam00000000014c8d62 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//     bRam00000000014c8d62 = 1;
		//   }
		//   puVar3 = PTR_DAT_0142ee00;
		//   lVar9 = **(long **)(*(long *)PTR_DAT_0142ee00 + 0xb8);
		//   if (lVar9 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar7 = FUN_0070e7c0(lVar9);
		//   if (iVar7 != 0xc) {
		//     if (iVar7 == 8) {
		//       lVar9 = *(long *)puVar4;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar9 = *(long *)puVar4;
		//       }
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(lVar9 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//     }
		//     else {
		//       if ((param_3 & 1) == 0) {
		//         fVar15 = (float)func_0x00ba33bc(&uStack_40,0);
		//         fVar14 = (float)func_0x00ba33bc(&uStack_50,0);
		//         if (fVar15 != fVar14 && fVar15 < fVar14 == (NAN(fVar15) || NAN(fVar14)))
		//         goto code_r0x0071859c;
		//         uVar22 = 0;
		//         if ((param_4 & 1) == 0) goto code_r0x007186a8;
		// code_r0x007186cc:
		//         fVar15 = (float)func_0x00ba33bc(&uStack_30,0);
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar14 = (float)FUN_00717924(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar14 = (float)FUN_00717924();
		//         }
		//         lVar9 = FUN_007191a0();
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3b7c(lVar9,0);
		//         func_0x00ba33c4((fVar15 - fVar14) + (float)iVar7,plVar1,0);
		//         fVar15 = (float)func_0x00ba33bc(&uStack_50,0);
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar14 = (float)FUN_00717924(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar14 = (float)FUN_00717924();
		//         }
		//         lVar9 = FUN_007191a0();
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3b7c(lVar9,0);
		//         func_0x00ba33c4(fVar15 - (fVar14 + (float)iVar7),&uStack_50,0);
		//         if (uVar22 == 0) {
		//           fVar15 = (float)func_0x00ba33bc(&uStack_40,0);
		//           fVar14 = (float)func_0x00ba33bc(&uStack_50,0);
		//           if (fVar15 != fVar14 && fVar15 < fVar14 == (NAN(fVar15) || NAN(fVar14))) {
		//             fVar15 = (float)func_0x00ba33cc(&uStack_30,0);
		//             if (unaff_x21 == 0) {
		//               FUN_0051ea2c(0);
		//               fVar14 = (float)FUN_00717990(0);
		//               FUN_0051ea2c(0);
		//             }
		//             else {
		//               fVar14 = (float)FUN_00717990();
		//             }
		//             lVar9 = FUN_007191a0();
		//             if (lVar9 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             iVar7 = func_0x00ba3c54(lVar9,0);
		//             func_0x00ba33d4((fVar15 - fVar14) + (float)iVar7,plVar1,0);
		//             fVar15 = (float)func_0x00ba33cc(&uStack_50,0);
		//             if (unaff_x21 == 0) {
		//               FUN_0051ea2c(0);
		//               fVar14 = (float)FUN_00717990(0);
		//               FUN_0051ea2c(0);
		//             }
		//             else {
		//               fVar14 = (float)FUN_00717990();
		//             }
		//             lVar9 = FUN_007191a0();
		//             if (lVar9 == 0) {
		//               FUN_0051ea2c();
		//             }
		//             iVar7 = func_0x00ba3c54(lVar9,0);
		//             func_0x00ba33d4(fVar15 - (fVar14 + (float)iVar7),&uStack_50,0);
		//             goto code_r0x007188e4;
		//           }
		//           uVar22 = 0;
		//         }
		//         else {
		// code_r0x007188e4:
		//           uVar22 = 1;
		//         }
		//         uVar11 = 1;
		//       }
		//       else {
		// code_r0x0071859c:
		//         fVar15 = (float)func_0x00ba33cc(&uStack_30,0);
		//         if (unaff_x21 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar14 = (float)FUN_00717990(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar14 = (float)FUN_00717990();
		//         }
		//         lVar9 = FUN_007191a0();
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3c54(lVar9,0);
		//         func_0x00ba33d4((fVar15 - fVar14) + (float)iVar7,plVar1,0);
		//         fVar15 = (float)func_0x00ba33cc(&uStack_50,0);
		//         if (unaff_x21 == 0) {
		//           FUN_0051ea2c(0);
		//           fVar14 = (float)FUN_00717990(0);
		//           FUN_0051ea2c(0);
		//         }
		//         else {
		//           fVar14 = (float)FUN_00717990();
		//         }
		//         lVar9 = FUN_007191a0();
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//         iVar7 = func_0x00ba3c54(lVar9,0);
		//         func_0x00ba33d4(fVar15 - (fVar14 + (float)iVar7),&uStack_50,0);
		//         uVar22 = 1;
		//         if ((param_4 & 1) != 0) goto code_r0x007186cc;
		// code_r0x007186a8:
		//         fVar15 = (float)func_0x00ba33cc(&uStack_40,0);
		//         fVar14 = (float)func_0x00ba33cc(&uStack_50,0);
		//         if (fVar15 != fVar14 && fVar15 < fVar14 == (NAN(fVar15) || NAN(fVar14)))
		//         goto code_r0x007186cc;
		//         uVar11 = 0;
		//       }
		//       if ((bRam00000000014c8d62 & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//         bRam00000000014c8d62 = 1;
		//       }
		//       lVar9 = **(long **)(*(long *)puVar3 + 0xb8);
		//       if (lVar9 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       iVar7 = FUN_0070e7c0(lVar9);
		//       if (iVar7 == 7) {
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         uVar5 = uStack_2c;
		//         uVar6 = uStack_30;
		//         if (lVar9 != param_7) {
		//           if ((bRam00000000014c8d62 & 1) == 0) {
		//             FUN_004f3238(*(undefined4 *)PTR_DAT_01424828);
		//             bRam00000000014c8d62 = 1;
		//           }
		//           lVar9 = **(long **)(*(long *)puVar3 + 0xb8);
		//           if (lVar9 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uStack_60 = 0.0;
		//           FUN_0070e2c4(lVar9,&uStack_60);
		//           uVar8 = func_0x00ba3464((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,&uStack_30,0);
		//           if (param_7 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_00719230(uVar6,uVar5,uStack_28,uStack_24,param_7,uVar8 & 1,0,uVar22 & uVar11,0);
		//         }
		//       }
		//       if (uVar22 == 0) {
		// code_r0x00718b48:
		//         lVar9 = *(long *)puVar4;
		//         if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//           lVar9 = *(long *)puVar4;
		//         }
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(lVar9 + 0xb8) + 0x1c),2);
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//         FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         auVar19 = ZEXT816(0);
		//         if (lVar9 == unaff_x21) {
		//           fVar15 = (float)func_0x00ba33bc(&uStack_40,0);
		//           fVar14 = (float)func_0x00ba33bc(&uStack_30,0);
		//           if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar25 = func_0x00b9884c(fVar15 - fVar14,0,0);
		//           auVar19 = func_0x00b98cd4(uVar24,0,uVar25,0);
		//         }
		//       }
		//       else {
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         if (lVar9 == unaff_x21) goto code_r0x00718b48;
		//         uVar25 = func_0x00ba3280(&uStack_30,0);
		//         fVar15 = (float)func_0x00ba33ac(&uStack_30,0);
		//         if (unaff_x21 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         fVar14 = (float)FUN_00717990();
		//         uVar12 = func_0x00ba33bc(&uStack_50,0);
		//         if (unaff_x21 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar16 = FUN_00717990();
		//         uStack_60 = 0.0;
		//         uStack_58 = 0;
		//         func_0x00ba323c(uVar25,fVar15 - fVar14,uVar12,uVar16,&uStack_60,0);
		//         uVar25 = func_0x00ba33bc(&uStack_50,0);
		//         uVar12 = func_0x00ba33bc(&uStack_40,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar25 = func_0x00b98834(uVar25,uVar12,0);
		//         uVar12 = func_0x00ba33bc(&uStack_40,0);
		//         if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         auVar19 = FUN_0071692c((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,uStack_58 & 0xffffffff,
		//                                uStack_58._4_4_,uVar24,uVar25,0,uVar12);
		//       }
		//       if (uVar11 != 0) {
		//         uVar25 = auVar19._8_8_;
		//         uVar24 = auVar19._0_8_;
		//         if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar9 = FUN_00717aec();
		//         auVar19._8_8_ = uVar25;
		//         auVar19._0_8_ = uVar24;
		//         if (lVar9 != unaff_x22) {
		//           fVar15 = (float)func_0x00ba339c(&uStack_50,0);
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar9 = FUN_007191a0();
		//           if (lVar9 == 0) {
		//             FUN_0051ea2c();
		//           }
		//           iVar7 = func_0x00ba3b7c(lVar9,0);
		//           uVar12 = func_0x00ba3290(&uStack_50,0);
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar16 = FUN_00717924();
		//           uVar17 = func_0x00ba33cc(&uStack_50,0);
		//           uStack_60 = 0.0;
		//           uStack_58 = 0;
		//           func_0x00ba323c(fVar15 + (float)iVar7,uVar12,uVar16,uVar17,&uStack_60,0);
		//           uVar12 = func_0x00ba33cc(&uStack_50,0);
		//           uVar16 = func_0x00ba33cc(&uStack_40,0);
		//           if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           uVar12 = func_0x00b98834(uVar12,uVar16,0);
		//           uVar16 = func_0x00ba33cc(&uStack_40,0);
		//           if (((*(byte *)(*(long *)puVar4 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar4 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           fVar23 = (float)FUN_00717754((ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,
		//                                        uStack_58 & 0xffffffff,uStack_58._4_4_,fVar23,uVar12,0,uVar16
		//                                       );
		//           goto code_r0x00718e98;
		//         }
		//       }
		//       uVar25 = auVar19._8_8_;
		//       uVar24 = auVar19._0_8_;
		//       lVar9 = *(long *)puVar4;
		//       if (((*(byte *)(lVar9 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar9 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar9 = *(long *)puVar4;
		//       }
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(lVar9 + 0xb8) + 0x1c),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       FUN_00717fbc(*(undefined4 *)(*(long *)(*(long *)puVar4 + 0xb8) + 0x10),2);
		//       if (((*(byte *)(*(long *)PTR_DAT_01446000 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01446000 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar9 = FUN_00717aec();
		//       if (lVar9 == unaff_x22) {
		//         fVar15 = (float)func_0x00ba33cc(&uStack_40,0);
		//         fVar14 = (float)func_0x00ba33cc(&uStack_30,0);
		//         if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar12 = func_0x00b9884c(fVar15 - fVar14,0,0);
		//         fVar23 = (float)func_0x00b98cd4(fVar23,0,uVar12,0);
		//       }
		//       else {
		//         fVar23 = 0.0;
		//       }
		//     }
		//   }
		// code_r0x00718e98:
		//   uVar26 = uStack_50 & 0xffffffff;
		//   uVar6 = uStack_50._4_4_;
		//   uVar27 = uStack_48 & 0xffffffff;
		//   uVar5 = uStack_48._4_4_;
		//   fVar15 = (float)func_0x00ba3280(&uStack_40,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_01436900 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01436900 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar15 = -(float)uVar24 - fVar15;
		//   dVar18 = (double)modf((double)fVar15,&uStack_60);
		//   if (fVar15 < 0.0 == NAN(fVar15)) {
		//     if (dVar18 == 0.5) {
		//       fVar15 = 1.0;
		//       goto code_r0x00718f18;
		//     }
		//     fVar14 = (float)(int)(fVar15 + 0.5);
		//   }
		//   else if (dVar18 == -0.5) {
		//     fVar15 = -1.0;
		// code_r0x00718f18:
		//     fVar14 = (float)uStack_60;
		//     if (((long)uStack_60 & 1U) != 0) {
		//       fVar14 = (float)uStack_60 + fVar15;
		//     }
		//   }
		//   else {
		//     fVar14 = (float)(int)(fVar15 + -0.5);
		//   }
		//   fVar15 = (float)func_0x00ba3290(&uStack_40,0);
		//   fVar15 = -fVar23 - fVar15;
		//   dVar18 = (double)modf((double)fVar15,&uStack_60);
		//   if (fVar15 < 0.0 == NAN(fVar15)) {
		//     if (dVar18 != 0.5) {
		//       uVar21 = (ulong)(uint)(int)(fVar15 + 0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar23 = 1.0;
		//   }
		//   else {
		//     if (dVar18 != -0.5) {
		//       uVar21 = (ulong)(uint)(int)(fVar15 + -0.5);
		//       goto code_r0x00718fd4;
		//     }
		//     fVar23 = -1.0;
		//   }
		//   fVar15 = (float)uStack_60;
		//   if (((long)uStack_60 & 1U) != 0) {
		//     fVar15 = (float)uStack_60 + fVar23;
		//   }
		//   uVar21 = (ulong)(uint)fVar15;
		// code_r0x00718fd4:
		//   uStack_60 = 0.0;
		//   FUN_0074cc70(fVar14,uVar21,&uStack_60,0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0144ae48 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0144ae48 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar12 = FUN_0074cf38(0);
		//   FUN_0071aae8(uVar26,uVar6,uVar27,uVar5,(ulong)uStack_60 & 0xffffffff,uStack_60._4_4_,uVar12,uVar21
		//                ,0);
		//   auVar20._8_8_ = uVar25;
		//   auVar20._0_8_ = uVar24;
		//   return auVar20;
		// }
	}

	// RVA: 0x7191C0
	public static void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] App$$Initialize @ 0x7191C0
		// // void App__Initialize (const MethodInfo* method);
		//
		// long FUN_007191c0(void)
		//
		// {
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar1;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_0142c2f0);
		//   *(undefined1 *)(unaff_x20 + 0xfa2) = 1;
		//   lVar1 = *(long *)(unaff_x19 + 0x68);
		//   if (lVar1 == 0) {
		//     FUN_007240ac();
		//     lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_014393e0);
		//     func_0x00ba3ad8();
		//     *(long *)(unaff_x19 + 0x68) = lVar1;
		//   }
		//   return lVar1;
		// }
	}
}
