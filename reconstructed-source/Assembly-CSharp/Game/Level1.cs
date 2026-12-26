// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3866 | Namespace: (global) | Type: Level1
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Level1 : Level
{
	// Fields
	private int _lastShotPoint; // 0x3C
	private ShootoutInfo _info; // 0x40

	// Methods

	// RVA: 0x6F56A4
	public override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnStart @ 0x6F56A4
		// // void Level1__OnStart (Level1_o* __this, const MethodInfo* method);
		//
		// ulong FUN_006f56a4(void)
		//
		// {
		//   uint uVar1;
		//   ushort uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   bool bVar5;
		//   bool bVar6;
		//   bool bVar7;
		//   undefined *puVar8;
		//   int iVar9;
		//   ulong uVar10;
		//   undefined8 uVar11;
		//   undefined8 uVar12;
		//   long lVar13;
		//   ulong uVar14;
		//   ulong uVar15;
		//   ushort *puVar16;
		//   long lVar17;
		//   ulong uVar18;
		//   undefined8 uVar19;
		//   long lVar20;
		//   undefined4 in_w5;
		//   undefined4 uVar21;
		//   long lVar22;
		//   uint unaff_w19;
		//   uint uVar23;
		//   undefined8 unaff_x21;
		//   long *unaff_x22;
		//   undefined8 unaff_x23;
		//   int iVar24;
		//   undefined8 unaff_x24;
		//   undefined8 *puVar25;
		//   undefined8 unaff_x25;
		//   long lVar26;
		//   undefined8 unaff_x26;
		//   ushort *puVar27;
		//   ushort *puVar28;
		//   int iVar29;
		//   undefined8 unaff_x27;
		//   uint uVar30;
		//   undefined8 unaff_x28;
		//   long unaff_x29;
		//   undefined1 auVar31 [16];
		//   undefined1 auVar32 [16];
		//   undefined8 auStack_110 [3];
		//   uint uStack_f4;
		//   undefined8 auStack_f0 [2];
		//   uint uStack_dc;
		//   long alStack_d8 [2];
		//   int iStack_c4;
		//   ulong auStack_c0 [12];
		//   ulong uStack_60;
		//   ulong auStack_58 [3];
		//   undefined8 uStack_40;
		//   ulong auStack_38 [5];
		//   long alStack_10 [2];
		//
		//   FUN_005013d0();
		//   uVar18 = (long)&stack0x00000000 -
		//            ((long)**(int **)(*unaff_x22 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar18,0);
		//   *(ulong *)(unaff_x29 + -0x48) = uVar18;
		//   *(ulong *)(unaff_x29 + -0x40) = uVar18 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x30) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined4 *)(unaff_x29 + -0x4c) = 0;
		//   FUN_006f5198();
		//   if ((unaff_w19 >> 9 & 1) == 0) {
		//     uVar10 = FUN_006f4d34(unaff_x29 + -0x48,unaff_x29 + -0x4c);
		//     if ((uVar10 & 1) != 0) {
		//       uVar1 = *(uint *)(unaff_x29 + -0x4c);
		// code_r0x006f573c:
		//       return (ulong)uVar1;
		//     }
		//   }
		//   else {
		//     *(undefined4 *)(unaff_x29 + -0x24) = 0;
		//     uVar10 = FUN_006f4b94(unaff_x29 + -0x48,unaff_x29 + -0x24);
		//     uVar1 = *(uint *)(unaff_x29 + -0x24);
		//     *(uint *)(unaff_x29 + -0x4c) = uVar1;
		//     if ((uVar10 & 1) != 0) goto code_r0x006f573c;
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0143d7a0,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   uVar19 = *(undefined8 *)PTR_DAT_014577e8;
		//   FUN_0051e99c(uVar12,0);
		//   auVar31 = FUN_00557724();
		//   *(ulong *)(uVar18 - 0x30) = uVar18;
		//   *(undefined8 *)(uVar18 - 0x28) = unaff_x21;
		//   *(undefined8 *)(uVar18 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar18 - 0x18) = uVar11;
		//   *(long *)(uVar18 - 0x10) = unaff_x29;
		//   *(code **)(uVar18 - 8) = FUN_006f57a4;
		//   if ((bRam00000000014c8b7e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014246a0);
		//     bRam00000000014c8b7e = 1;
		//   }
		//   puVar8 = PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x50) = 0;
		//   *(undefined8 *)(uVar18 - 0x58) = 0;
		//   lVar13 = *(long *)PTR_DAT_014584c8;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   if (((*(byte *)(lVar13 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar13 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar13 = *(long *)puVar8;
		//   }
		//   uVar10 = (uVar18 - 0x60) - ((long)**(int **)(lVar13 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar10,0);
		//   lVar13 = 0;
		//   *(ulong *)(uVar18 - 0x58) = uVar10;
		//   *(ulong *)(uVar18 - 0x50) = uVar10 | 0xc;
		//   *(undefined1 *)(uVar18 - 0x40) = 0;
		//   *(undefined8 *)(uVar18 - 0x48) = 0;
		//   *(undefined8 *)(uVar18 - 0x60) = 0;
		//   FUN_006f5198(auVar31._0_8_,auVar31._8_8_ & 0xffffffff,uVar18 - 0x58);
		//   if ((auVar31._8_4_ >> 9 & 1) == 0) {
		//     uVar14 = FUN_006f4dc0(uVar18 - 0x58,uVar18 - 0x60);
		//     if ((uVar14 & 1) != 0) {
		//       return *(ulong *)(uVar18 - 0x60);
		//     }
		//   }
		//   else {
		//     *(undefined8 *)(uVar18 - 0x38) = 0;
		//     uVar14 = FUN_006f4c68(uVar18 - 0x58,uVar18 - 0x38);
		//     uVar15 = *(ulong *)(uVar18 - 0x38);
		//     *(ulong *)(uVar18 - 0x60) = uVar15;
		//     if ((uVar14 & 1) != 0) {
		//       return uVar15;
		//     }
		//   }
		//   uVar11 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01424ee8,0);
		//   uVar12 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar12,uVar11);
		//   lVar20 = *(long *)PTR_DAT_01435e30;
		//   FUN_0051e99c(uVar12,0);
		//   auVar32 = FUN_00557724();
		//   *(undefined8 *)(uVar10 - 0x60) = unaff_x28;
		//   *(undefined8 *)(uVar10 - 0x58) = unaff_x27;
		//   *(undefined8 *)(uVar10 - 0x50) = unaff_x26;
		//   *(undefined8 *)(uVar10 - 0x48) = unaff_x25;
		//   *(undefined8 *)(uVar10 - 0x40) = unaff_x24;
		//   *(undefined8 *)(uVar10 - 0x38) = unaff_x23;
		//   *(ulong *)(uVar10 - 0x30) = uVar10;
		//   *(long *)(uVar10 - 0x28) = auVar31._0_8_;
		//   *(undefined8 *)(uVar10 - 0x20) = uVar12;
		//   *(undefined8 *)(uVar10 - 0x18) = uVar11;
		//   *(ulong *)(uVar10 - 0x10) = uVar18 - 0x10;
		//   *(code **)(uVar10 - 8) = FUN_006f5914;
		//   uVar1 = auVar32._8_4_;
		//   *(undefined4 *)(uVar10 - 0x7c) = in_w5;
		//   *(undefined8 *)(uVar10 - 0x78) = uVar19;
		//   *(undefined4 *)(lVar20 + 0x14) = 0;
		//   *(undefined1 *)(lVar20 + 0x18) = 0;
		//   if (lVar13 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((uVar1 >> 8 & 1) == 0) {
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     lVar26 = 0;
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 0;
		//     *(undefined8 *)(uVar10 - 0xa8) = 0;
		//     *(undefined8 *)(uVar10 - 0xa0) = 0;
		//     *(undefined8 *)(uVar10 - 0x70) = 0;
		//   }
		//   else {
		//     lVar26 = FUN_009a11f4(lVar13,0);
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     *(undefined8 *)(uVar10 - 0x70) = *(undefined8 *)(lVar13 + 0x60);
		//     uVar11 = func_0x009a123c(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa8) = uVar11;
		//     uVar11 = func_0x009a1244(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0xa0) = uVar11;
		//     uVar11 = func_0x009a0f54(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x90) = uVar11;
		//     uVar11 = func_0x009a11ec(lVar13,0);
		//     *(undefined8 *)(uVar10 - 0x88) = uVar11;
		//     *(undefined4 *)(uVar10 - 0x94) = 1;
		//   }
		//   lVar22 = *(long *)(uVar10 - 0x78);
		//   *(long **)(uVar10 - 0xb0) = auVar32._0_8_;
		//   puVar27 = (ushort *)*auVar32._0_8_;
		//   uVar3 = uVar1 >> 9 & 1;
		//   uVar21 = 0x7fffffff;
		//   uVar23 = 0;
		//   bVar6 = false;
		//   if (lVar22 == 0) {
		//     uVar3 = 0;
		//     uVar21 = 0x32;
		//   }
		//   *(undefined4 *)(uVar10 - 100) = uVar21;
		// code_r0x006f5a6c:
		//   bVar7 = false;
		//   bVar4 = false;
		//   bVar5 = false;
		//   uVar2 = *puVar27;
		//   if (((auVar32 & (undefined1  [16])0x1) == (undefined1  [16])0x0) ||
		//      (uVar2 != 0x20 && 4 < uVar2 - 9)) {
		// code_r0x006f5abc:
		//     if (((uVar1 >> 2 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((uVar23 & 1) == 0) && ((uVar1 >> 4 & 1) != 0)) && (uVar2 == 0x28)) {
		//         uVar23 = uVar23 | 3;
		//         bVar6 = true;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((lVar26 == 0) || (lVar22 = FUN_006f4f64(puVar27,lVar26), lVar22 == 0)) {
		//         if (*(long *)(uVar10 - 0x70) == 0) {
		//           *(undefined8 *)(uVar10 - 0x70) = 0;
		// code_r0x006f5b64:
		//           iVar9 = 0;
		//           iVar29 = 0;
		//           do {
		//             uVar30 = (uint)uVar2;
		//             if (((uVar30 - 0x30 & 0xffff) < 10) ||
		//                ((((uVar1 >> 9 & 1) != 0 && (uVar30 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar30 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               bVar4 = bVar7;
		//               if (uVar30 != 0x30) {
		//                 bVar4 = true;
		//               }
		//               if (bVar4 || uVar3 != 0) {
		//                 iVar24 = iVar9;
		//                 if (iVar29 < *(int *)(uVar10 - 100)) {
		//                   if (*(long *)(uVar10 - 0x78) == 0) {
		//                     *(ushort *)(*(long *)(lVar20 + 8) + (long)iVar29 * 2) = uVar2;
		//                     iVar29 = iVar29 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(*(long *)(uVar10 - 0x78),uVar30,0);
		//                   }
		//                   iVar24 = iVar29;
		//                   if (uVar30 == 0x30 && (*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//                     iVar24 = iVar9;
		//                   }
		//                 }
		//                 if (!bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + 1;
		//                 }
		//                 bVar7 = true;
		//                 bVar4 = true;
		//                 iVar9 = iVar24;
		//               }
		//               else {
		//                 bVar4 = true;
		//                 if (bVar5) {
		//                   *(int *)(lVar20 + 0x14) = *(int *)(lVar20 + 0x14) + -1;
		//                 }
		//               }
		//             }
		//             else {
		//               if ((((uVar1 >> 5 & 1) == 0) || (bVar5)) ||
		//                  ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x90)), lVar22 == 0 &&
		//                   (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                    (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa8)), lVar22 == 0))))))
		//               {
		//                 if (((bVar5) || (((uVar1 >> 6 & 1) == 0 || (!bVar4)))) ||
		//                    ((lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0x88)), lVar22 == 0 &&
		//                     (((*(uint *)(uVar10 - 0x94) & (uint)((uVar23 & 0x20) == 0)) != 1 ||
		//                      (lVar22 = FUN_006f4f64(puVar27,*(undefined8 *)(uVar10 - 0xa0)), lVar22 == 0))))
		//                    )) goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 bVar5 = true;
		//               }
		//               puVar27 = (ushort *)(lVar22 + -2);
		//             }
		//             puVar27 = puVar27 + 1;
		//             uVar2 = *puVar27;
		//           } while( true );
		//         }
		//         lVar22 = FUN_006f4f64(puVar27);
		//         if (lVar22 == 0) goto code_r0x006f5b64;
		//       }
		//       lVar26 = 0;
		//       uVar23 = uVar23 | 0x20;
		//       *(undefined8 *)(uVar10 - 0x70) = 0;
		//     }
		//     else {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a125c(lVar13,0);
		//       lVar22 = FUN_006f4f64(puVar27,uVar11);
		//       if (lVar22 == 0) {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a122c(lVar13,0);
		//         lVar22 = FUN_006f4f64(puVar27,uVar11);
		//         if (lVar22 == 0) goto code_r0x006f5b28;
		//         uVar23 = uVar23 | 1;
		//         *(undefined1 *)(lVar20 + 0x18) = 1;
		//       }
		//       else {
		//         uVar23 = uVar23 | 1;
		//       }
		//     }
		//     puVar27 = (ushort *)(lVar22 + -2);
		//   }
		//   else if ((uVar23 & 0x21) == 1) {
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar9 = func_0x009a120c(lVar13,0);
		//     if (iVar9 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   puVar27 = puVar27 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar30 && (uVar30 < 0x3a))) {
		//     puVar28 = puVar28 + 1;
		//     uVar30 = (uint)*puVar28;
		//   }
		//   iVar9 = 9999;
		// code_r0x006f5de0:
		//   iVar29 = -iVar9;
		//   if (!bVar4) {
		//     iVar29 = iVar9;
		//   }
		//   *(int *)(lVar20 + 0x14) = iVar29 + *(int *)(lVar20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((uVar1 >> 1 & 1) == 0) || (uVar30 != 0x20 && 4 < (uVar30 - 9 & 0xffff))) {
		//       if (((uVar1 >> 3 & 1) == 0) || ((uVar23 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar30 == 0x29) && (bVar6)) {
		//           uVar23 = uVar23 & 0xfffffffd;
		//           bVar6 = false;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((lVar26 == 0) || (lVar17 = FUN_006f4f64(puVar28,lVar26), lVar17 == 0)) &&
		//            ((lVar22 == 0 || (lVar17 = FUN_006f4f64(puVar28,lVar22), lVar17 == 0)))) break;
		//         lVar22 = 0;
		//         lVar26 = 0;
		//       }
		//       else {
		//         if (lVar13 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar11 = func_0x009a125c(lVar13,0);
		//         lVar17 = FUN_006f4f64(puVar28,uVar11);
		//         if (lVar17 == 0) {
		//           if (lVar13 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar11 = func_0x009a122c(lVar13,0);
		//           lVar17 = FUN_006f4f64(puVar28,uVar11);
		//           if (lVar17 == 0) goto code_r0x006f5eb4;
		//           uVar23 = uVar23 | 1;
		//           *(undefined1 *)(lVar20 + 0x18) = 1;
		//         }
		//         else {
		//           uVar23 = uVar23 | 1;
		//         }
		//       }
		//       puVar28 = (ushort *)(lVar17 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar30 = (uint)puVar28[1];
		//     puVar28 = puVar28 + 1;
		//   } while( true );
		//   if (!bVar6) {
		//     if (!bVar7) {
		//       if ((*(uint *)(uVar10 - 0x7c) & 1) == 0) {
		//         *(undefined4 *)(lVar20 + 0x14) = 0;
		//       }
		//       if (!bVar5) {
		//         *(undefined1 *)(lVar20 + 0x18) = 0;
		//       }
		//     }
		//     uVar18 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(lVar20 + 0x10) = iVar9;
		//   if (*(long *)(uVar10 - 0x78) == 0) {
		//     *(undefined2 *)(*(long *)(lVar20 + 8) + (long)iVar9 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(*(long *)(uVar10 - 0x78),0,0);
		//   }
		//   puVar25 = *(undefined8 **)(uVar10 - 0xb0);
		//   lVar22 = *(long *)(uVar10 - 0x70);
		//   puVar28 = puVar27;
		//   if (bVar4) {
		//     if (((uVar30 | 0x20) != 0x65) || ((uVar1 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar28 = puVar27 + 1;
		//     uVar2 = *puVar28;
		//     if (lVar13 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar11 = func_0x009a125c(lVar13,0);
		//     puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//     if (puVar16 == (ushort *)0x0) {
		//       if (lVar13 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar11 = func_0x009a122c(lVar13,0);
		//       puVar16 = (ushort *)FUN_006f4f64(puVar28,uVar11);
		//       if (puVar16 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar28 = puVar16;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar28 = puVar16;
		// code_r0x006f5d7c:
		//       uVar2 = *puVar28;
		//     }
		//     uVar30 = (uint)uVar2;
		//     if (9 < uVar30 - 0x30) {
		//       uVar30 = (uint)*puVar27;
		//       puVar28 = puVar27;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar9 = 0;
		//     do {
		//       iVar9 = iVar9 * 10 + uVar30;
		//       puVar28 = puVar28 + 1;
		//       uVar30 = (uint)*puVar28;
		//       iVar9 = iVar9 + -0x30;
		//       if (1000 < iVar9) goto code_r0x006f5dd4;
		//     } while (uVar30 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar18 = 0;
		// code_r0x006f5f0c:
		//   *puVar25 = puVar28;
		//   return uVar18;
		// }
	}

	// RVA: 0x6F5A6C
	public override void OnReset() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnReset @ 0x6F5A6C
		// // void Level1__OnReset (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5a6c(void)
		//
		// {
		//   ushort uVar1;
		//   uint uVar2;
		//   bool bVar3;
		//   int iVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ushort *puVar7;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined1 unaff_w24;
		//   int iVar8;
		//   long unaff_x25;
		//   ushort *unaff_x26;
		//   ushort *puVar9;
		//   uint unaff_w27;
		//   int iVar10;
		//   uint uVar11;
		//   undefined8 *in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   ulong in_stack_00000030;
		//   long in_stack_00000038;
		//   long in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		// code_r0x006f5a6c:
		//   uVar1 = *unaff_x26;
		//   if (((unaff_w23 & 1) == 0) || (uVar1 != 0x20 && 4 < uVar1 - 9)) {
		// code_r0x006f5abc:
		//     if (((unaff_w23 >> 2 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5b28:
		//       if ((((unaff_w19 & 1) == 0) && ((unaff_w23 >> 4 & 1) != 0)) && (uVar1 == 0x28)) {
		//         unaff_w19 = unaff_w19 | 3;
		//         *(undefined1 *)(unaff_x20 + 0x18) = unaff_w24;
		//         goto code_r0x006f5a68;
		//       }
		//       if ((unaff_x25 == 0) || (lVar6 = FUN_006f4f64(unaff_x26,unaff_x25), lVar6 == 0)) {
		//         if (in_stack_00000040 == 0) {
		//           in_stack_00000040 = 0;
		// code_r0x006f5b64:
		//           iVar4 = 0;
		//           iVar10 = 0;
		//           do {
		//             uVar11 = (uint)uVar1;
		//             if (((uVar11 - 0x30 & 0xffff) < 10) ||
		//                ((((unaff_w23 >> 9 & 1) != 0 && (uVar11 - 0x41 < 0x26)) &&
		//                 ((1L << ((ulong)(uVar11 - 0x41) & 0x3f) & 0x3f0000003fU) != 0)))) {
		//               uVar2 = unaff_w19 >> 3 & 1;
		//               if (uVar11 != 0x30) {
		//                 uVar2 = 1;
		//               }
		//               if (uVar2 == 0 && unaff_w21 == 0) {
		//                 uVar2 = unaff_w19 | 4;
		//                 uVar11 = unaff_w19 >> 4;
		//                 unaff_w19 = uVar2;
		//                 if ((uVar11 & 1) != 0) {
		//                   *(int *)(unaff_x20 + 0x14) = *(int *)(unaff_x20 + 0x14) + -1;
		//                 }
		//               }
		//               else {
		//                 iVar8 = iVar4;
		//                 if (iVar10 < in_stack_00000048._4_4_) {
		//                   if (in_stack_00000038 == 0) {
		//                     *(ushort *)(*(long *)(unaff_x20 + 8) + (long)iVar10 * 2) = uVar1;
		//                     iVar10 = iVar10 + 1;
		//                   }
		//                   else {
		//                     func_0x00c57bd0(in_stack_00000038,uVar11,0);
		//                   }
		//                   iVar8 = iVar10;
		//                   if (uVar11 == 0x30 && (in_stack_00000030 & 0x100000000) == 0) {
		//                     iVar8 = iVar4;
		//                   }
		//                 }
		//                 if ((unaff_w19 >> 4 & 1) == 0) {
		//                   *(int *)(unaff_x20 + 0x14) = *(int *)(unaff_x20 + 0x14) + 1;
		//                 }
		//                 unaff_w19 = unaff_w19 | 0xc;
		//                 iVar4 = iVar8;
		//               }
		//             }
		//             else {
		//               if ((((unaff_w23 >> 5 & 1) == 0) || ((unaff_w19 >> 4 & 1) != 0)) ||
		//                  ((lVar6 = FUN_006f4f64(unaff_x26,in_stack_00000020), lVar6 == 0 &&
		//                   (((in_stack_00000018._4_1_ & (unaff_w19 & 0x20) == 0) != 1 ||
		//                    (lVar6 = FUN_006f4f64(unaff_x26,in_stack_00000008), lVar6 == 0)))))) {
		//                 if ((((unaff_w19 >> 4 & 1) != 0) ||
		//                     (((unaff_w23 >> 6 & 1) == 0 || ((unaff_w19 >> 2 & 1) == 0)))) ||
		//                    ((lVar6 = FUN_006f4f64(unaff_x26,in_stack_00000028), lVar6 == 0 &&
		//                     (((in_stack_00000018._4_1_ & (unaff_w19 & 0x20) == 0) != 1 ||
		//                      (lVar6 = FUN_006f4f64(unaff_x26,in_stack_00000010), lVar6 == 0))))))
		//                 goto code_r0x006f5cd4;
		//               }
		//               else {
		//                 unaff_w19 = unaff_w19 | 0x10;
		//               }
		//               unaff_x26 = (ushort *)(lVar6 + -2);
		//             }
		//             unaff_x26 = unaff_x26 + 1;
		//             uVar1 = *unaff_x26;
		//           } while( true );
		//         }
		//         lVar6 = FUN_006f4f64(unaff_x26);
		//         if (lVar6 == 0) goto code_r0x006f5b64;
		//       }
		//       unaff_x25 = 0;
		//       unaff_w19 = unaff_w19 | 0x20;
		//       in_stack_00000040 = 0;
		//     }
		//     else {
		//       if (unaff_x22 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = func_0x009a125c();
		//       lVar6 = FUN_006f4f64(unaff_x26,uVar5);
		//       if (lVar6 == 0) {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = func_0x009a122c();
		//         lVar6 = FUN_006f4f64(unaff_x26,uVar5);
		//         if (lVar6 == 0) goto code_r0x006f5b28;
		//         unaff_w19 = unaff_w19 | 1;
		//         *(undefined1 *)(unaff_x20 + 0x18) = unaff_w24;
		//       }
		//       else {
		//         unaff_w19 = unaff_w19 | 1;
		//       }
		//     }
		//     unaff_x26 = (ushort *)(lVar6 + -2);
		//   }
		//   else if ((unaff_w19 & unaff_w27) == 1) {
		//     if (unaff_x22 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = func_0x009a120c();
		//     if (iVar4 != 2) goto code_r0x006f5abc;
		//   }
		// code_r0x006f5a68:
		//   unaff_x26 = unaff_x26 + 1;
		//   goto code_r0x006f5a6c;
		// code_r0x006f5dd4:
		//   while ((0x2f < uVar11 && (uVar11 < 0x3a))) {
		//     puVar9 = puVar9 + 1;
		//     uVar11 = (uint)*puVar9;
		//   }
		//   iVar4 = 9999;
		// code_r0x006f5de0:
		//   iVar10 = -iVar4;
		//   if (!bVar3) {
		//     iVar10 = iVar4;
		//   }
		//   *(int *)(unaff_x20 + 0x14) = iVar10 + *(int *)(unaff_x20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) || (uVar11 != 0x20 && 4 < (uVar11 - 9 & 0xffff))) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((uVar11 == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar6 = FUN_006f4f64(puVar9,unaff_x25), lVar6 == 0)) &&
		//            ((in_stack_00000040 == 0 || (lVar6 = FUN_006f4f64(puVar9,in_stack_00000040), lVar6 == 0))
		//            )) break;
		//         in_stack_00000040 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar5 = func_0x009a125c();
		//         lVar6 = FUN_006f4f64(puVar9,uVar5);
		//         if (lVar6 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar5 = func_0x009a122c();
		//           lVar6 = FUN_006f4f64(puVar9,uVar5);
		//           if (lVar6 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = 1;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       puVar9 = (ushort *)(lVar6 + -2);
		//     }
		// code_r0x006f5e1c:
		//     uVar11 = (uint)puVar9[1];
		//     puVar9 = puVar9 + 1;
		//   } while( true );
		//   if ((unaff_w19 >> 1 & 1) == 0) {
		//     if ((unaff_w19 >> 3 & 1) == 0) {
		//       if ((in_stack_00000030 & 0x100000000) == 0) {
		//         *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//       }
		//       if ((unaff_w19 >> 4 & 1) == 0) {
		//         *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//       }
		//     }
		//     uVar5 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(unaff_x20 + 0x10) = iVar4;
		//   if (in_stack_00000038 == 0) {
		//     *(undefined2 *)(*(long *)(unaff_x20 + 8) + (long)iVar4 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(in_stack_00000038,0,0);
		//   }
		//   puVar9 = unaff_x26;
		//   if ((unaff_w19 >> 2 & 1) != 0) {
		//     if (((uVar11 | 0x20) != 0x65) || ((unaff_w23 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar9 = unaff_x26 + 1;
		//     uVar1 = *puVar9;
		//     if (unaff_x22 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = func_0x009a125c();
		//     puVar7 = (ushort *)FUN_006f4f64(puVar9,uVar5);
		//     if (puVar7 == (ushort *)0x0) {
		//       if (unaff_x22 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = func_0x009a122c();
		//       puVar7 = (ushort *)FUN_006f4f64(puVar9,uVar5);
		//       if (puVar7 != (ushort *)0x0) {
		//         bVar3 = true;
		//         puVar9 = puVar7;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar3 = false;
		//     }
		//     else {
		//       bVar3 = false;
		//       puVar9 = puVar7;
		// code_r0x006f5d7c:
		//       uVar1 = *puVar9;
		//     }
		//     uVar11 = (uint)uVar1;
		//     if (9 < uVar11 - 0x30) {
		//       uVar11 = (uint)*unaff_x26;
		//       puVar9 = unaff_x26;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar4 = 0;
		//     do {
		//       iVar4 = iVar4 * 10 + uVar11;
		//       puVar9 = puVar9 + 1;
		//       uVar11 = (uint)*puVar9;
		//       iVar4 = iVar4 + -0x30;
		//       if (1000 < iVar4) goto code_r0x006f5dd4;
		//     } while (uVar11 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar5 = 0;
		// code_r0x006f5f0c:
		//   *in_stack_00000000 = puVar9;
		//   return uVar5;
		// }
	}

	// RVA: 0x6F5B34
	public override void OnResetBall() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnResetBall @ 0x6F5B34
		// // void Level1__OnResetBall (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5b34(void)
		//
		// {
		//   ushort uVar1;
		//   uint uVar2;
		//   uint uVar3;
		//   bool bVar4;
		//   undefined1 in_ZR;
		//   int iVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   ushort *puVar8;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined1 unaff_w24;
		//   int iVar9;
		//   long unaff_x25;
		//   ushort *unaff_x26;
		//   ushort *puVar10;
		//   uint unaff_w27;
		//   int iVar11;
		//   uint unaff_w28;
		//   undefined8 *in_stack_00000000;
		//   undefined8 in_stack_00000008;
		//   undefined8 in_stack_00000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//   ulong in_stack_00000030;
		//   long in_stack_00000038;
		//   long in_stack_00000040;
		//   undefined8 in_stack_00000048;
		//
		// code_r0x006f5b34:
		//   if (!(bool)in_ZR) goto code_r0x006f5b44;
		//   unaff_w19 = unaff_w19 | 3;
		//   *(undefined1 *)(unaff_x20 + 0x18) = unaff_w24;
		// code_r0x006f5a68:
		//   unaff_x26 = unaff_x26 + 1;
		//   uVar1 = *unaff_x26;
		//   unaff_w28 = (uint)uVar1;
		//   if (((unaff_w23 & 1) != 0) && (uVar1 == 0x20 || uVar1 - 9 < 5)) goto code_r0x006f5a90;
		//   goto code_r0x006f5abc;
		// code_r0x006f5a90:
		//   if ((unaff_w19 & unaff_w27) != 1) goto code_r0x006f5a68;
		//   if (unaff_x22 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar5 = func_0x009a120c();
		//   if (iVar5 == 2) goto code_r0x006f5a68;
		// code_r0x006f5abc:
		//   if (((unaff_w23 >> 2 & 1) != 0) && ((unaff_w19 & 1) == 0)) {
		//     if (unaff_x22 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = func_0x009a125c();
		//     lVar7 = FUN_006f4f64(unaff_x26,uVar6);
		//     if (lVar7 != 0) {
		//       unaff_w19 = unaff_w19 | 1;
		//       goto code_r0x006f5a64;
		//     }
		//     if (unaff_x22 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = func_0x009a122c();
		//     lVar7 = FUN_006f4f64(unaff_x26,uVar6);
		//     if (lVar7 != 0) {
		//       unaff_w19 = unaff_w19 | 1;
		//       *(undefined1 *)(unaff_x20 + 0x18) = unaff_w24;
		//       goto code_r0x006f5a64;
		//     }
		//   }
		//   if (((unaff_w19 & 1) == 0) && ((unaff_w23 >> 4 & 1) != 0)) goto code_r0x006f5b30;
		// code_r0x006f5b44:
		//   if ((unaff_x25 == 0) || (lVar7 = FUN_006f4f64(unaff_x26,unaff_x25), lVar7 == 0)) {
		//     if (in_stack_00000040 == 0) {
		//       in_stack_00000040 = 0;
		// code_r0x006f5b64:
		//       iVar5 = 0;
		//       iVar11 = 0;
		//       goto code_r0x006f5bb8;
		//     }
		//     lVar7 = FUN_006f4f64(unaff_x26);
		//     if (lVar7 == 0) goto code_r0x006f5b64;
		//   }
		//   unaff_x25 = 0;
		//   unaff_w19 = unaff_w19 | 0x20;
		//   in_stack_00000040 = 0;
		// code_r0x006f5a64:
		//   unaff_x26 = (ushort *)(lVar7 + -2);
		//   goto code_r0x006f5a68;
		// code_r0x006f5b30:
		//   in_ZR = uVar1 == 0x28;
		//   goto code_r0x006f5b34;
		// code_r0x006f5bb8:
		//   if (((unaff_w28 - 0x30 & 0xffff) < 10) ||
		//      ((((unaff_w23 >> 9 & 1) != 0 && (uVar3 = (unaff_w28 & 0xffff) - 0x41, uVar3 < 0x26)) &&
		//       ((1L << ((ulong)uVar3 & 0x3f) & 0x3f0000003fU) != 0)))) {
		//     uVar3 = unaff_w19 >> 3 & 1;
		//     if ((unaff_w28 & 0xffff) != 0x30) {
		//       uVar3 = 1;
		//     }
		//     if (uVar3 == 0 && unaff_w21 == 0) {
		//       uVar2 = unaff_w19 | 4;
		//       uVar3 = unaff_w19 >> 4;
		//       unaff_w19 = uVar2;
		//       if ((uVar3 & 1) != 0) {
		//         *(int *)(unaff_x20 + 0x14) = *(int *)(unaff_x20 + 0x14) + -1;
		//       }
		//     }
		//     else {
		//       iVar9 = iVar5;
		//       if (iVar11 < in_stack_00000048._4_4_) {
		//         if (in_stack_00000038 == 0) {
		//           *(short *)(*(long *)(unaff_x20 + 8) + (long)iVar11 * 2) = (short)unaff_w28;
		//           iVar11 = iVar11 + 1;
		//         }
		//         else {
		//           func_0x00c57bd0(in_stack_00000038,unaff_w28,0);
		//         }
		//         iVar9 = iVar11;
		//         if ((unaff_w28 & 0xffff) == 0x30 && (in_stack_00000030 & 0x100000000) == 0) {
		//           iVar9 = iVar5;
		//         }
		//       }
		//       if ((unaff_w19 >> 4 & 1) == 0) {
		//         *(int *)(unaff_x20 + 0x14) = *(int *)(unaff_x20 + 0x14) + 1;
		//       }
		//       unaff_w19 = unaff_w19 | 0xc;
		//       iVar5 = iVar9;
		//     }
		//   }
		//   else {
		//     if ((((unaff_w23 >> 5 & 1) == 0) || ((unaff_w19 >> 4 & 1) != 0)) ||
		//        ((lVar7 = FUN_006f4f64(unaff_x26,in_stack_00000020), lVar7 == 0 &&
		//         (((in_stack_00000018._4_1_ & (unaff_w19 & 0x20) == 0) != 1 ||
		//          (lVar7 = FUN_006f4f64(unaff_x26,in_stack_00000008), lVar7 == 0)))))) {
		//       if ((((unaff_w19 >> 4 & 1) != 0) ||
		//           (((unaff_w23 >> 6 & 1) == 0 || ((unaff_w19 >> 2 & 1) == 0)))) ||
		//          ((lVar7 = FUN_006f4f64(unaff_x26,in_stack_00000028), lVar7 == 0 &&
		//           (((in_stack_00000018._4_1_ & (unaff_w19 & 0x20) == 0) != 1 ||
		//            (lVar7 = FUN_006f4f64(unaff_x26,in_stack_00000010), lVar7 == 0))))))
		//       goto code_r0x006f5cd4;
		//     }
		//     else {
		//       unaff_w19 = unaff_w19 | 0x10;
		//     }
		//     unaff_x26 = (ushort *)(lVar7 + -2);
		//   }
		//   unaff_x26 = unaff_x26 + 1;
		//   unaff_w28 = (uint)*unaff_x26;
		//   goto code_r0x006f5bb8;
		// code_r0x006f5dd4:
		//   while ((0x2f < unaff_w28 && (unaff_w28 < 0x3a))) {
		//     puVar10 = puVar10 + 1;
		//     unaff_w28 = (uint)*puVar10;
		//   }
		//   iVar5 = 9999;
		// code_r0x006f5de0:
		//   iVar11 = -iVar5;
		//   if (!bVar4) {
		//     iVar11 = iVar5;
		//   }
		//   *(int *)(unaff_x20 + 0x14) = iVar11 + *(int *)(unaff_x20 + 0x14);
		// code_r0x006f5e20:
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) ||
		//        ((unaff_w28 & 0xffff) != 0x20 && 4 < (unaff_w28 - 9 & 0xffff))) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if (((unaff_w28 & 0xffff) == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar7 = FUN_006f4f64(puVar10,unaff_x25), lVar7 == 0)) &&
		//            ((in_stack_00000040 == 0 || (lVar7 = FUN_006f4f64(puVar10,in_stack_00000040), lVar7 == 0)
		//             ))) break;
		//         in_stack_00000040 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = func_0x009a125c();
		//         lVar7 = FUN_006f4f64(puVar10,uVar6);
		//         if (lVar7 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar6 = func_0x009a122c();
		//           lVar7 = FUN_006f4f64(puVar10,uVar6);
		//           if (lVar7 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = 1;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       puVar10 = (ushort *)(lVar7 + -2);
		//     }
		// code_r0x006f5e1c:
		//     unaff_w28 = (uint)puVar10[1];
		//     puVar10 = puVar10 + 1;
		//   } while( true );
		//   if ((unaff_w19 >> 1 & 1) == 0) {
		//     if ((unaff_w19 >> 3 & 1) == 0) {
		//       if ((in_stack_00000030 & 0x100000000) == 0) {
		//         *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//       }
		//       if ((unaff_w19 >> 4 & 1) == 0) {
		//         *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//       }
		//     }
		//     uVar6 = 1;
		//     goto code_r0x006f5f0c;
		//   }
		//   goto code_r0x006f5f08;
		// code_r0x006f5cd4:
		//   *(int *)(unaff_x20 + 0x10) = iVar5;
		//   if (in_stack_00000038 == 0) {
		//     *(undefined2 *)(*(long *)(unaff_x20 + 8) + (long)iVar5 * 2) = 0;
		//   }
		//   else {
		//     func_0x00c57bd0(in_stack_00000038,0,0);
		//   }
		//   puVar10 = unaff_x26;
		//   if ((unaff_w19 >> 2 & 1) != 0) {
		//     if (((unaff_w28 & 0xffff | 0x20) != 0x65) || ((unaff_w23 >> 7 & 1) == 0)) goto code_r0x006f5e20;
		//     puVar10 = unaff_x26 + 1;
		//     uVar1 = *puVar10;
		//     if (unaff_x22 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar6 = func_0x009a125c();
		//     puVar8 = (ushort *)FUN_006f4f64(puVar10,uVar6);
		//     if (puVar8 == (ushort *)0x0) {
		//       if (unaff_x22 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = func_0x009a122c();
		//       puVar8 = (ushort *)FUN_006f4f64(puVar10,uVar6);
		//       if (puVar8 != (ushort *)0x0) {
		//         bVar4 = true;
		//         puVar10 = puVar8;
		//         goto code_r0x006f5d7c;
		//       }
		//       bVar4 = false;
		//     }
		//     else {
		//       bVar4 = false;
		//       puVar10 = puVar8;
		// code_r0x006f5d7c:
		//       uVar1 = *puVar10;
		//     }
		//     unaff_w28 = (uint)uVar1;
		//     if (9 < unaff_w28 - 0x30) {
		//       unaff_w28 = (uint)*unaff_x26;
		//       puVar10 = unaff_x26;
		//       goto code_r0x006f5e20;
		//     }
		//     iVar5 = 0;
		//     do {
		//       iVar5 = iVar5 * 10 + unaff_w28;
		//       puVar10 = puVar10 + 1;
		//       unaff_w28 = (uint)*puVar10;
		//       iVar5 = iVar5 + -0x30;
		//       if (1000 < iVar5) goto code_r0x006f5dd4;
		//     } while (unaff_w28 - 0x30 < 10);
		//     goto code_r0x006f5de0;
		//   }
		// code_r0x006f5f08:
		//   uVar6 = 0;
		// code_r0x006f5f0c:
		//   *in_stack_00000000 = puVar10;
		//   return uVar6;
		// }
	}

	// RVA: 0x6F5E2C
	public override void OnResetPlayer() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnResetPlayer @ 0x6F5E2C
		// // void Level1__OnResetPlayer (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5e2c(void)
		//
		// {
		//   undefined1 in_ZR;
		//   undefined8 uVar1;
		//   long lVar2;
		//   ushort in_w9;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   undefined1 unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   short *unaff_x26;
		//   long unaff_x27;
		//   short unaff_w28;
		//   ulong in_stack_00000030;
		//
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) || (!(bool)in_ZR && 4 < in_w9)) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((unaff_w28 == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x25), lVar2 == 0)) &&
		//            ((unaff_x27 == 0 || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x27), lVar2 == 0)))) {
		//           if ((unaff_w19 >> 1 & 1) == 0) {
		//             if ((unaff_w19 >> 3 & 1) == 0) {
		//               if ((in_stack_00000030 & 0x100000000) == 0) {
		//                 *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//               }
		//               if ((unaff_w19 >> 4 & 1) == 0) {
		//                 *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//               }
		//             }
		//             uVar1 = 1;
		//           }
		//           else {
		//             uVar1 = 0;
		//           }
		//           *unaff_x24 = unaff_x26;
		//           return uVar1;
		//         }
		//         unaff_x27 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = func_0x009a125c();
		//         lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//         if (lVar2 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar1 = func_0x009a122c();
		//           lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//           if (lVar2 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = unaff_w21;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       unaff_x26 = (short *)(lVar2 + -2);
		//     }
		// code_r0x006f5e1c:
		//     unaff_x26 = unaff_x26 + 1;
		//     unaff_w28 = *unaff_x26;
		//     in_w9 = unaff_w28 - 9;
		//     in_ZR = unaff_w28 == 0x20;
		//   } while( true );
		// }
	}

	// RVA: 0x6F5E30
	public override void OnResetPlayers() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnResetPlayers @ 0x6F5E30
		// // void Level1__OnResetPlayers (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5e30(void)
		//
		// {
		//   undefined1 in_ZR;
		//   undefined8 uVar1;
		//   long lVar2;
		//   uint in_w9;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   undefined1 unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   ushort *unaff_x26;
		//   long unaff_x27;
		//   ushort unaff_w28;
		//   ulong in_stack_00000030;
		//
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) || (!(bool)in_ZR && 4 < in_w9)) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((unaff_w28 == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x25), lVar2 == 0)) &&
		//            ((unaff_x27 == 0 || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x27), lVar2 == 0)))) {
		//           if ((unaff_w19 >> 1 & 1) == 0) {
		//             if ((unaff_w19 >> 3 & 1) == 0) {
		//               if ((in_stack_00000030 & 0x100000000) == 0) {
		//                 *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//               }
		//               if ((unaff_w19 >> 4 & 1) == 0) {
		//                 *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//               }
		//             }
		//             uVar1 = 1;
		//           }
		//           else {
		//             uVar1 = 0;
		//           }
		//           *unaff_x24 = unaff_x26;
		//           return uVar1;
		//         }
		//         unaff_x27 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = func_0x009a125c();
		//         lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//         if (lVar2 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar1 = func_0x009a122c();
		//           lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//           if (lVar2 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = unaff_w21;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       unaff_x26 = (ushort *)(lVar2 + -2);
		//     }
		// code_r0x006f5e1c:
		//     unaff_x26 = unaff_x26 + 1;
		//     unaff_w28 = *unaff_x26;
		//     in_ZR = unaff_w28 == 0x20;
		//     in_w9 = unaff_w28 - 9 & 0xffff;
		//   } while( true );
		// }
	}

	// RVA: 0x6F5E34
	public override void OnResetObjects() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnResetObjects @ 0x6F5E34
		// // void Level1__OnResetObjects (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5e34(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   byte in_w8;
		//   uint in_w9;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   undefined1 unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   ushort *unaff_x26;
		//   long unaff_x27;
		//   ushort unaff_w28;
		//   ulong in_stack_00000030;
		//
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) || ((in_w8 & 4 < in_w9) != 0)) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((unaff_w28 == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x25), lVar2 == 0)) &&
		//            ((unaff_x27 == 0 || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x27), lVar2 == 0)))) {
		//           if ((unaff_w19 >> 1 & 1) == 0) {
		//             if ((unaff_w19 >> 3 & 1) == 0) {
		//               if ((in_stack_00000030 & 0x100000000) == 0) {
		//                 *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//               }
		//               if ((unaff_w19 >> 4 & 1) == 0) {
		//                 *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//               }
		//             }
		//             uVar1 = 1;
		//           }
		//           else {
		//             uVar1 = 0;
		//           }
		//           *unaff_x24 = unaff_x26;
		//           return uVar1;
		//         }
		//         unaff_x27 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = func_0x009a125c();
		//         lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//         if (lVar2 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar1 = func_0x009a122c();
		//           lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//           if (lVar2 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = unaff_w21;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       unaff_x26 = (ushort *)(lVar2 + -2);
		//     }
		// code_r0x006f5e1c:
		//     unaff_x26 = unaff_x26 + 1;
		//     unaff_w28 = *unaff_x26;
		//     in_w8 = unaff_w28 != 0x20;
		//     in_w9 = unaff_w28 - 9 & 0xffff;
		//   } while( true );
		// }
	}

	// RVA: 0x6F5E38
	public override void OnResetGoalkeeper() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnResetGoalkeeper @ 0x6F5E38
		// // void Level1__OnResetGoalkeeper (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5e38(void)
		//
		// {
		//   undefined1 in_ZR;
		//   undefined1 in_CY;
		//   undefined8 uVar1;
		//   long lVar2;
		//   byte in_w8;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   undefined1 unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   short *unaff_x26;
		//   long unaff_x27;
		//   short unaff_w28;
		//   ulong in_stack_00000030;
		//
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) || ((in_w8 & ((bool)in_CY && !(bool)in_ZR)) != 0)) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((unaff_w28 == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x25), lVar2 == 0)) &&
		//            ((unaff_x27 == 0 || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x27), lVar2 == 0)))) {
		//           if ((unaff_w19 >> 1 & 1) == 0) {
		//             if ((unaff_w19 >> 3 & 1) == 0) {
		//               if ((in_stack_00000030 & 0x100000000) == 0) {
		//                 *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//               }
		//               if ((unaff_w19 >> 4 & 1) == 0) {
		//                 *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//               }
		//             }
		//             uVar1 = 1;
		//           }
		//           else {
		//             uVar1 = 0;
		//           }
		//           *unaff_x24 = unaff_x26;
		//           return uVar1;
		//         }
		//         unaff_x27 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = func_0x009a125c();
		//         lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//         if (lVar2 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar1 = func_0x009a122c();
		//           lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//           if (lVar2 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = unaff_w21;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       unaff_x26 = (short *)(lVar2 + -2);
		//     }
		// code_r0x006f5e1c:
		//     unaff_x26 = unaff_x26 + 1;
		//     unaff_w28 = *unaff_x26;
		//     in_w8 = unaff_w28 != 0x20;
		//     in_CY = 3 < (ushort)(unaff_w28 - 9U);
		//     in_ZR = (ushort)(unaff_w28 - 9U) == 4;
		//   } while( true );
		// }
	}

	// RVA: 0x6F5E3C
	public override void OnResetCamera() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnResetCamera @ 0x6F5E3C
		// // void Level1__OnResetCamera (Level1_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_006f5e3c(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   uint in_w8;
		//   uint in_w9;
		//   uint unaff_w19;
		//   long unaff_x20;
		//   undefined1 unaff_w21;
		//   long unaff_x22;
		//   uint unaff_w23;
		//   undefined8 *unaff_x24;
		//   long unaff_x25;
		//   short *unaff_x26;
		//   long unaff_x27;
		//   short unaff_w28;
		//   ulong in_stack_00000030;
		//
		//   do {
		//     if (((unaff_w23 >> 1 & 1) == 0) || ((in_w8 & in_w9) != 0)) {
		//       if (((unaff_w23 >> 3 & 1) == 0) || ((unaff_w19 & 1) != 0)) {
		// code_r0x006f5eb4:
		//         if ((unaff_w28 == 0x29) && ((unaff_w19 >> 1 & 1) != 0)) {
		//           unaff_w19 = unaff_w19 & 0xfffffffd;
		//           goto code_r0x006f5e1c;
		//         }
		//         if (((unaff_x25 == 0) || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x25), lVar2 == 0)) &&
		//            ((unaff_x27 == 0 || (lVar2 = FUN_006f4f64(unaff_x26,unaff_x27), lVar2 == 0)))) {
		//           if ((unaff_w19 >> 1 & 1) == 0) {
		//             if ((unaff_w19 >> 3 & 1) == 0) {
		//               if ((in_stack_00000030 & 0x100000000) == 0) {
		//                 *(undefined4 *)(unaff_x20 + 0x14) = 0;
		//               }
		//               if ((unaff_w19 >> 4 & 1) == 0) {
		//                 *(undefined1 *)(unaff_x20 + 0x18) = 0;
		//               }
		//             }
		//             uVar1 = 1;
		//           }
		//           else {
		//             uVar1 = 0;
		//           }
		//           *unaff_x24 = unaff_x26;
		//           return uVar1;
		//         }
		//         unaff_x27 = 0;
		//         unaff_x25 = 0;
		//       }
		//       else {
		//         if (unaff_x22 == 0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar1 = func_0x009a125c();
		//         lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//         if (lVar2 == 0) {
		//           if (unaff_x22 == 0) {
		//             FUN_0051ea2c(0);
		//           }
		//           uVar1 = func_0x009a122c();
		//           lVar2 = FUN_006f4f64(unaff_x26,uVar1);
		//           if (lVar2 == 0) goto code_r0x006f5eb4;
		//           unaff_w19 = unaff_w19 | 1;
		//           *(undefined1 *)(unaff_x20 + 0x18) = unaff_w21;
		//         }
		//         else {
		//           unaff_w19 = unaff_w19 | 1;
		//         }
		//       }
		//       unaff_x26 = (short *)(lVar2 + -2);
		//     }
		// code_r0x006f5e1c:
		//     unaff_x26 = unaff_x26 + 1;
		//     unaff_w28 = *unaff_x26;
		//     in_w8 = (uint)(unaff_w28 != 0x20);
		//     in_w9 = (uint)(4 < (ushort)(unaff_w28 - 9U));
		//   } while( true );
		// }
	}

	// RVA: 0x6F5FD0
	public override void OnShootout(ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnShootout @ 0x6F5FD0
		// // void Level1__OnShootout (Level1_o* __this, ShootoutInfo_o info, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined1  [16] FUN_006f5fd0(void)
		//
		// {
		//   ulong uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   undefined4 *puVar5;
		//   long unaff_x19;
		//   ulong unaff_x22;
		//   long unaff_x29;
		//   undefined1 auVar6 [16];
		//   undefined8 uVar7;
		//
		//   memset();
		//   *(ulong *)(unaff_x29 + -0x50) = unaff_x22;
		//   *(ulong *)(unaff_x29 + -0x48) = unaff_x22 | 0xc;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *(undefined1 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x28) = 0;
		//   uVar1 = FUN_006f6b3c();
		//   if ((uVar1 & 1) != 0) {
		//     puVar5 = *(undefined4 **)(unaff_x29 + -0x50);
		//     *puVar5 = *(undefined4 *)(unaff_x29 + -0x40);
		//     puVar5[1] = *(undefined4 *)(unaff_x29 + -0x3c);
		//     puVar5[2] = (uint)*(byte *)(unaff_x29 + -0x38);
		//     uVar1 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x50),unaff_x29 + -0x28);
		//     if ((uVar1 & 1) != 0) {
		//       uVar1 = (ulong)(uint)(float)*(double *)(unaff_x29 + -0x28);
		//       uVar7 = 0;
		//       uVar2 = func_0x00bd58f4(uVar1,0);
		//       if ((uVar2 & 1) == 0) goto code_r0x006f6184;
		//     }
		//     uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_01457578,0);
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//     FUN_006f5320(uVar3,uVar7);
		//     do {
		//       FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01446420);
		//       FUN_00557724();
		// code_r0x006f61e4:
		//       uVar7 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//       uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//       FUN_007d27c4(uVar3,uVar7,0);
		//     } while( true );
		//   }
		//   lVar4 = func_0x00bd5e74();
		//   if (unaff_x19 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar7 = func_0x009a1254();
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = func_0x00bd5e7c(lVar4,uVar7,0);
		//   if ((uVar1 & 1) == 0) {
		//     if (unaff_x19 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = func_0x009a1224();
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     uVar1 = func_0x00bd5e7c(lVar4,uVar7,0);
		//     if ((uVar1 & 1) == 0) {
		//       if (unaff_x19 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar7 = func_0x009a11fc();
		//       if (lVar4 == 0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar1 = func_0x00bd5e7c(lVar4,uVar7,0);
		//       if ((uVar1 & 1) == 0) goto code_r0x006f61e4;
		//       uVar1 = (ulong)_UNK_00f04c98;
		//       uVar7 = 0;
		//     }
		//     else {
		//       uVar1 = (ulong)_UNK_00f04ac0;
		//       uVar7 = 0;
		//     }
		//   }
		//   else {
		//     uVar1 = (ulong)_UNK_00f03f80;
		//     uVar7 = 0;
		//   }
		// code_r0x006f6184:
		//   auVar6._8_8_ = uVar7;
		//   auVar6._0_8_ = uVar1;
		//   return auVar6;
		// }
	}

	// RVA: 0x6F6148
	public override void OnUpdate() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnUpdate @ 0x6F6148
		// // void Level1__OnUpdate (Level1_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined4 FUN_006f6148(void)
		//
		// {
		//   ulong uVar1;
		//   undefined8 uVar2;
		//   undefined8 uVar3;
		//   long unaff_x20;
		//
		//   FUN_0051ea2c();
		//   func_0x009a11fc();
		//   if (unaff_x20 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = func_0x00bd5e7c();
		//   if ((uVar1 & 1) != 0) {
		//     return _UNK_00f04c98;
		//   }
		//   do {
		//     uVar2 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145e400,0);
		//     uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb88);
		//     FUN_007d27c4(uVar3,uVar2,0);
		//     FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01446420);
		//     FUN_00557724();
		//   } while( true );
		// }
	}

	// RVA: 0x6F692C
	public override void OnTouchStart(BallTouchAction ballAction) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnTouchStart @ 0x6F692C
		// // void Level1__OnTouchStart (Level1_o* __this, int32_t ballAction, const MethodInfo* method);
		//
		// undefined8 FUN_006f692c(long param_1)
		//
		// {
		//   ulong uVar1;
		//   uint in_w8;
		//   undefined4 *puVar2;
		//   float *unaff_x19;
		//   long *unaff_x23;
		//   long unaff_x29;
		//   double dVar3;
		//
		//   if (((in_w8 >> 1 & 1) != 0) && (*(int *)(param_1 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x23;
		//   }
		//   uVar1 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar1,0);
		//   *(ulong *)(unaff_x29 + -0x50) = uVar1;
		//   *(ulong *)(unaff_x29 + -0x48) = uVar1 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *unaff_x19 = 0.0;
		//   *(undefined8 *)(unaff_x29 + -0x58) = 0;
		//   uVar1 = FUN_006f6b3c();
		//   if ((uVar1 & 1) != 0) {
		//     puVar2 = *(undefined4 **)(unaff_x29 + -0x50);
		//     *puVar2 = *(undefined4 *)(unaff_x29 + -0x40);
		//     puVar2[1] = *(undefined4 *)(unaff_x29 + -0x3c);
		//     puVar2[2] = (uint)*(byte *)(unaff_x29 + -0x38);
		//     uVar1 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x50),unaff_x29 + -0x58);
		//     if ((uVar1 & 1) != 0) {
		//       dVar3 = *(double *)(unaff_x29 + -0x58);
		//       uVar1 = func_0x00bd58f4((float)dVar3,0);
		//       if ((uVar1 & 1) == 0) {
		//         *unaff_x19 = (float)dVar3;
		//         return 1;
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6F6930
	public override void OnTouchContinue(BallTouchAction ballAction, Vector3 moveDirection) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnTouchContinue @ 0x6F6930
		// // void Level1__OnTouchContinue (Level1_o* __this, int32_t ballAction, UnityEngine_Vector3_o moveDirection, const MethodInfo* method);
		//
		// undefined8 FUN_006f6930(long param_1)
		//
		// {
		//   ulong uVar1;
		//   undefined4 *puVar2;
		//   float *unaff_x19;
		//   long *unaff_x23;
		//   long unaff_x29;
		//   double dVar3;
		//
		//   if (*(int *)(param_1 + 0xd8) == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x23;
		//   }
		//   uVar1 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar1,0);
		//   *(ulong *)(unaff_x29 + -0x50) = uVar1;
		//   *(ulong *)(unaff_x29 + -0x48) = uVar1 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *unaff_x19 = 0.0;
		//   *(undefined8 *)(unaff_x29 + -0x58) = 0;
		//   uVar1 = FUN_006f6b3c();
		//   if ((uVar1 & 1) != 0) {
		//     puVar2 = *(undefined4 **)(unaff_x29 + -0x50);
		//     *puVar2 = *(undefined4 *)(unaff_x29 + -0x40);
		//     puVar2[1] = *(undefined4 *)(unaff_x29 + -0x3c);
		//     puVar2[2] = (uint)*(byte *)(unaff_x29 + -0x38);
		//     uVar1 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x50),unaff_x29 + -0x58);
		//     if ((uVar1 & 1) != 0) {
		//       dVar3 = *(double *)(unaff_x29 + -0x58);
		//       uVar1 = func_0x00bd58f4((float)dVar3,0);
		//       if ((uVar1 & 1) == 0) {
		//         *unaff_x19 = (float)dVar3;
		//         return 1;
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6F6934
	public override void OnTouchEnd(BallTouchAction ballAction, ShootoutInfo info) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$OnTouchEnd @ 0x6F6934
		// // void Level1__OnTouchEnd (Level1_o* __this, int32_t ballAction, ShootoutInfo_o info, const MethodInfo* method);
		//
		// undefined8 FUN_006f6934(long param_1)
		//
		// {
		//   ulong uVar1;
		//   int in_w8;
		//   undefined4 *puVar2;
		//   float *unaff_x19;
		//   long *unaff_x23;
		//   long unaff_x29;
		//   double dVar3;
		//
		//   if (in_w8 == 0) {
		//     FUN_005013d0();
		//     param_1 = *unaff_x23;
		//   }
		//   uVar1 = (long)&stack0x00000000 - ((long)**(int **)(param_1 + 0xb8) + 0xfU & 0xfffffffffffffff0);
		//   memset(uVar1,0);
		//   *(ulong *)(unaff_x29 + -0x50) = uVar1;
		//   *(ulong *)(unaff_x29 + -0x48) = uVar1 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *unaff_x19 = 0.0;
		//   *(undefined8 *)(unaff_x29 + -0x58) = 0;
		//   uVar1 = FUN_006f6b3c();
		//   if ((uVar1 & 1) != 0) {
		//     puVar2 = *(undefined4 **)(unaff_x29 + -0x50);
		//     *puVar2 = *(undefined4 *)(unaff_x29 + -0x40);
		//     puVar2[1] = *(undefined4 *)(unaff_x29 + -0x3c);
		//     puVar2[2] = (uint)*(byte *)(unaff_x29 + -0x38);
		//     uVar1 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x50),unaff_x29 + -0x58);
		//     if ((uVar1 & 1) != 0) {
		//       dVar3 = *(double *)(unaff_x29 + -0x58);
		//       uVar1 = func_0x00bd58f4((float)dVar3,0);
		//       if ((uVar1 & 1) == 0) {
		//         *unaff_x19 = (float)dVar3;
		//         return 1;
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}

	// RVA: 0x6F5114
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$.ctor @ 0x6F5114
		// // void Level1___ctor (Level1_o* __this, const MethodInfo* method);
		//
		// undefined1  [16] FUN_006f5114(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long unaff_x29;
		//   undefined1 auVar4 [16];
		//
		//   if ((param_1 & 1) != 0) {
		//     return *(undefined1 (*) [16])(unaff_x29 + -0x50);
		//   }
		//   uVar1 = FUN_007c13b8(*(undefined8 *)PTR_DAT_0145fd40,0);
		//   uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01458c08);
		//   FUN_006f5320(uVar2,uVar1);
		//   FUN_0051e99c(uVar2,0,*(undefined8 *)PTR_DAT_01449520);
		//   auVar4 = FUN_00557724();
		//   plVar3 = auVar4._0_8_;
		//   *(undefined1 *)(plVar3 + 3) = 0;
		//   *plVar3 = auVar4._8_8_;
		//   plVar3[1] = auVar4._8_8_ + 0xc;
		//   plVar3[2] = 0;
		//   return auVar4;
		// }
	}

	[CompilerGeneratedAttribute]
	// RVA: 0x6F6938
	private void <OnShootout>b__10_0(BitControl <p0>) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Level1$$<OnShootout>b__10_0 @ 0x6F6938
		// // void Level1___OnShootout_b__10_0 (Level1_o* __this, BitControl_o* _p0_, const MethodInfo* method);
		//
		// undefined8 FUN_006f6938(void)
		//
		// {
		//   ulong uVar1;
		//   undefined4 *puVar2;
		//   float *unaff_x19;
		//   long *unaff_x23;
		//   long unaff_x29;
		//   double dVar3;
		//
		//   FUN_005013d0();
		//   uVar1 = (long)&stack0x00000000 - ((long)**(int **)(*unaff_x23 + 0xb8) + 0xfU & 0xfffffffffffffff0)
		//   ;
		//   memset(uVar1,0);
		//   *(ulong *)(unaff_x29 + -0x50) = uVar1;
		//   *(ulong *)(unaff_x29 + -0x48) = uVar1 | 0xc;
		//   *(undefined1 *)(unaff_x29 + -0x38) = 0;
		//   *(undefined8 *)(unaff_x29 + -0x40) = 0;
		//   *unaff_x19 = 0.0;
		//   *(undefined8 *)(unaff_x29 + -0x58) = 0;
		//   uVar1 = FUN_006f6b3c();
		//   if ((uVar1 & 1) != 0) {
		//     puVar2 = *(undefined4 **)(unaff_x29 + -0x50);
		//     *puVar2 = *(undefined4 *)(unaff_x29 + -0x40);
		//     puVar2[1] = *(undefined4 *)(unaff_x29 + -0x3c);
		//     puVar2[2] = (uint)*(byte *)(unaff_x29 + -0x38);
		//     uVar1 = FUN_00525208(*(undefined8 *)(unaff_x29 + -0x50),unaff_x29 + -0x58);
		//     if ((uVar1 & 1) != 0) {
		//       dVar3 = *(double *)(unaff_x29 + -0x58);
		//       uVar1 = func_0x00bd58f4((float)dVar3,0);
		//       if ((uVar1 & 1) == 0) {
		//         *unaff_x19 = (float)dVar3;
		//         return 1;
		//       }
		//     }
		//   }
		//   return 0;
		// }
	}
}
