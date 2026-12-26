// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3949 | Namespace: (global) | Type: Menu_SezonSonu
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_SezonSonu : BaseGUIMenu
{
	// Fields
	public static Menu_SezonSonu current; // 0x0
	public List<BitControl> stars; // 0x50
	public List<BitControl> glares; // 0x58
	public List<Texture2D> cups; // 0x60

	// Methods

	// RVA: 0x54E5C8
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$OnAwake @ 0x54E5C8
		// // void Menu_SezonSonu__OnAwake (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// ulong * FUN_0054e5c8(undefined8 param_1,undefined8 param_2,char *param_3,long param_4,long param_5,
		//                     undefined **param_6)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   ulong uVar4;
		//   ulong *puVar5;
		//   ulong uVar6;
		//   long in_x12;
		//   long in_x13;
		//   undefined4 in_w14;
		//   long in_x15;
		//   long in_x16;
		//   long in_x17;
		//   long in_x18;
		//   long unaff_x19;
		//   ulong *unaff_x20;
		//   ulong *unaff_x21;
		//   long unaff_x23;
		//   ulong uVar7;
		//   long unaff_x25;
		//   ulong unaff_x26;
		//   ulong unaff_x27;
		//   ulong unaff_x28;
		//   ulong *in_stack_00000008;
		//
		//   do {
		//     if ((((unaff_x27 & 1) != 0) && (uVar7 = *unaff_x21, unaff_x28 <= uVar7)) && (uVar7 <= unaff_x26)
		//        ) {
		//       puVar5 = (ulong *)(unaff_x23 + (uVar7 >> 0xc & 7) * 0x10);
		//       if (*puVar5 == uVar7 >> 0xc) {
		//         uVar2 = puVar5[1];
		//       }
		//       else {
		//         uVar2 = FUN_00544e74(uVar7);
		//         param_6 = &PTR_pthread_rwlock_init_01462000;
		//         param_5 = 0x54e0;
		//         param_4 = 0x1507840;
		//         param_3 = "Mark stack overflow; current size = %lu entries\n";
		//         in_x18 = 0x14cb000;
		//         in_x17 = -0x1ff0;
		//         in_x16 = 0x14ca000;
		//         in_x15 = 0x14cb000;
		//         in_w14 = 5;
		//         if (uVar2 == 0) goto code_r0x0054e7c0;
		//       }
		//       uVar3 = uVar7 >> 4 & 0xff;
		//       uVar4 = (ulong)*(ushort *)(*(long *)(uVar2 + 0x30) + uVar3 * 2);
		//       if ((uVar7 & 0xf) != 0 || uVar4 != 0) {
		//         if ((*(byte *)(uVar2 + 0x19) >> 5 & 1) == 0) {
		//           uVar6 = uVar7 & 0xf | uVar4 << 4;
		//           if (*(char *)(param_4 + uVar6 + param_5) == '\0') {
		// code_r0x0054e66c:
		//             if (*(int *)(param_6 + 0xf0) == 0) {
		//               FUN_00543ea0(uVar7);
		//             }
		//             else {
		//               FUN_00543f54(uVar7);
		//             }
		//             in_x13 = 0x14cb000;
		//             in_w14 = 5;
		//             in_x15 = 0x14cb000;
		//             in_x16 = 0x14ca000;
		//             in_x17 = -0x1ff0;
		//             in_x18 = 0x14cb000;
		//             param_3 = "Mark stack overflow; current size = %lu entries\n";
		//             param_4 = 0x1507840;
		//             param_5 = 0x54e0;
		//             param_6 = &PTR_pthread_rwlock_init_01462000;
		//             goto code_r0x0054e7c0;
		//           }
		//           uVar3 = uVar3 - uVar4;
		//           uVar7 = uVar7 - uVar6;
		//         }
		//         else {
		//           if ((uVar7 - *(ulong *)(uVar2 + 0x10) == (uVar7 & 0xfff)) &&
		//              (*(char *)(param_4 + (uVar7 & 0xfff) + param_5) == '\0')) goto code_r0x0054e66c;
		//           uVar3 = 0;
		//           uVar7 = *(ulong *)(uVar2 + 0x10);
		//         }
		//       }
		//       puVar5 = (ulong *)(uVar2 + (uVar3 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//       uVar4 = *puVar5;
		//       uVar3 = unaff_x25 << (uVar3 & 0x3f);
		//       if ((uVar3 & uVar4) == 0) {
		//         *puVar5 = uVar3 | uVar4;
		//         uVar3 = *(ulong *)(uVar2 + 0x28);
		//         *(long *)(uVar2 + 0x38) = *(long *)(uVar2 + 0x38) + 1;
		//         if (uVar3 != 0) {
		//           puVar5 = unaff_x20 + 2;
		//           if (in_stack_00000008 <= puVar5) {
		//             iVar1 = *(int *)(in_x16 + 0xa78);
		//             *(undefined4 *)(in_x13 + 0xd0) = in_w14;
		//             *(int *)(in_x15 + 0xf0) = (int)unaff_x25;
		//             if (iVar1 != 0) {
		//               FUN_00543d70(param_3,*(undefined8 *)(in_x18 + 0xb0));
		//               param_6 = &PTR_pthread_rwlock_init_01462000;
		//               param_5 = 0x54e0;
		//               param_4 = 0x1507840;
		//               param_3 = "Mark stack overflow; current size = %lu entries\n";
		//               in_x18 = 0x14cb000;
		//               in_x17 = -0x1ff0;
		//               in_x16 = 0x14ca000;
		//               in_x15 = 0x14cb000;
		//               in_w14 = 5;
		//               in_x13 = 0x14cb000;
		//             }
		//             puVar5 = (ulong *)((long)unaff_x20 + in_x17);
		//           }
		//           *puVar5 = uVar7;
		//           puVar5[1] = uVar3;
		//           unaff_x20 = puVar5;
		//         }
		//       }
		//     }
		// code_r0x0054e7c0:
		//     unaff_x27 = unaff_x27 >> 1;
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x27 == 0) {
		//       puVar5 = unaff_x20;
		//       if (*(int *)(lRam00000000014cb278 + unaff_x19 * 0x10 + 8) != 0) {
		//         puVar5 = unaff_x20 + 2;
		//         if (in_stack_00000008 <= puVar5) {
		//           uRam00000000014cb0d0 = 5;
		//           uRam00000000014cb0f0 = 1;
		//           if (iRam00000000014caa78 != 0) {
		//             FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0);
		//           }
		//           puVar5 = unaff_x20 + -0x3fe;
		//         }
		//         *puVar5 = in_x12 + 0x200;
		//         puVar5[1] = (unaff_x19 * 0x40 + 0x40U | (long)iRam00000000014cb290) << 2 | 2;
		//       }
		//       return puVar5;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x54E624
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$OnStart @ 0x54E624
		// // void Menu_SezonSonu__OnStart (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// ulong * FUN_0054e624(ulong param_1,ulong param_2,undefined8 param_3,char *param_4,long param_5,
		//                     long param_6,undefined **param_7)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   ulong *puVar3;
		//   ulong in_x9;
		//   ulong *puVar4;
		//   ulong in_x10;
		//   ulong uVar5;
		//   ulong uVar6;
		//   uint in_w11;
		//   long in_x12;
		//   long in_x13;
		//   undefined4 in_w14;
		//   long in_x15;
		//   long in_x16;
		//   long in_x17;
		//   long in_x18;
		//   long unaff_x19;
		//   ulong *unaff_x20;
		//   ulong *unaff_x21;
		//   long unaff_x23;
		//   ulong unaff_x24;
		//   long unaff_x25;
		//   ulong unaff_x26;
		//   ulong unaff_x27;
		//   ulong unaff_x28;
		//   ulong *in_stack_00000008;
		//
		//   do {
		//     puVar3 = unaff_x20;
		//     if ((in_w11 >> 5 & 1) == 0) {
		//       uVar5 = in_x10 | in_x9 << 4;
		//       if (*(char *)(param_5 + uVar5 + param_6) == '\0') {
		// code_r0x0054e66c:
		//         if (*(int *)(param_7 + 0xf0) == 0) {
		//           FUN_00543ea0(unaff_x24);
		//         }
		//         else {
		//           FUN_00543f54(unaff_x24);
		//         }
		//         in_x13 = 0x14cb000;
		//         in_w14 = 5;
		//         in_x15 = 0x14cb000;
		//         in_x16 = 0x14ca000;
		//         in_x17 = -0x1ff0;
		//         in_x18 = 0x14cb000;
		//         param_4 = "Mark stack overflow; current size = %lu entries\n";
		//         param_5 = 0x1507840;
		//         param_6 = 0x54e0;
		//         param_7 = &PTR_pthread_rwlock_init_01462000;
		//         goto code_r0x0054e7c0;
		//       }
		//       param_1 = param_1 - in_x9;
		//       uVar5 = unaff_x24 - uVar5;
		//     }
		//     else {
		//       uVar5 = *(ulong *)(param_2 + 0x10);
		//       if ((unaff_x24 - uVar5 == (unaff_x24 & 0xfff)) &&
		//          (*(char *)(param_5 + (unaff_x24 & 0xfff) + param_6) == '\0')) goto code_r0x0054e66c;
		//       param_1 = 0;
		//     }
		//     do {
		//       puVar4 = (ulong *)(param_2 + (param_1 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//       uVar6 = *puVar4;
		//       uVar2 = unaff_x25 << (param_1 & 0x3f);
		//       unaff_x20 = puVar3;
		//       if ((uVar2 & uVar6) == 0) {
		//         *puVar4 = uVar2 | uVar6;
		//         uVar2 = *(ulong *)(param_2 + 0x28);
		//         *(long *)(param_2 + 0x38) = *(long *)(param_2 + 0x38) + 1;
		//         if (uVar2 != 0) {
		//           unaff_x20 = puVar3 + 2;
		//           if (in_stack_00000008 <= unaff_x20) {
		//             iVar1 = *(int *)(in_x16 + 0xa78);
		//             *(undefined4 *)(in_x13 + 0xd0) = in_w14;
		//             *(int *)(in_x15 + 0xf0) = (int)unaff_x25;
		//             if (iVar1 != 0) {
		//               FUN_00543d70(param_4,*(undefined8 *)(in_x18 + 0xb0));
		//               param_7 = &PTR_pthread_rwlock_init_01462000;
		//               param_6 = 0x54e0;
		//               param_5 = 0x1507840;
		//               param_4 = "Mark stack overflow; current size = %lu entries\n";
		//               in_x18 = 0x14cb000;
		//               in_x17 = -0x1ff0;
		//               in_x16 = 0x14ca000;
		//               in_x15 = 0x14cb000;
		//               in_w14 = 5;
		//               in_x13 = 0x14cb000;
		//             }
		//             unaff_x20 = (ulong *)((long)puVar3 + in_x17);
		//           }
		//           *unaff_x20 = uVar5;
		//           unaff_x20[1] = uVar2;
		//         }
		//       }
		// code_r0x0054e7c0:
		//       do {
		//         do {
		//           unaff_x27 = unaff_x27 >> 1;
		//           unaff_x21 = unaff_x21 + 1;
		//           if (unaff_x27 == 0) {
		//             puVar3 = unaff_x20;
		//             if (*(int *)(lRam00000000014cb278 + unaff_x19 * 0x10 + 8) != 0) {
		//               puVar3 = unaff_x20 + 2;
		//               if (in_stack_00000008 <= puVar3) {
		//                 uRam00000000014cb0d0 = 5;
		//                 uRam00000000014cb0f0 = 1;
		//                 if (iRam00000000014caa78 != 0) {
		//                   FUN_00543d70("Mark stack overflow; current size = %lu entries\n",
		//                                uRam00000000014cb0b0);
		//                 }
		//                 puVar3 = unaff_x20 + -0x3fe;
		//               }
		//               *puVar3 = in_x12 + 0x200;
		//               puVar3[1] = (unaff_x19 * 0x40 + 0x40U | (long)iRam00000000014cb290) << 2 | 2;
		//             }
		//             return puVar3;
		//           }
		//         } while ((((unaff_x27 & 1) == 0) || (uVar5 = *unaff_x21, uVar5 < unaff_x28)) ||
		//                 (unaff_x26 < uVar5));
		//         puVar3 = (ulong *)(unaff_x23 + (uVar5 >> 0xc & 7) * 0x10);
		//         if (*puVar3 == uVar5 >> 0xc) {
		//           param_2 = puVar3[1];
		//           break;
		//         }
		//         param_2 = FUN_00544e74(uVar5);
		//         param_7 = &PTR_pthread_rwlock_init_01462000;
		//         param_6 = 0x54e0;
		//         param_5 = 0x1507840;
		//         param_4 = "Mark stack overflow; current size = %lu entries\n";
		//         in_x18 = 0x14cb000;
		//         in_x17 = -0x1ff0;
		//         in_x16 = 0x14ca000;
		//         in_x15 = 0x14cb000;
		//         in_w14 = 5;
		//       } while (param_2 == 0);
		//       param_1 = uVar5 >> 4 & 0xff;
		//       in_x10 = uVar5 & 0xf;
		//       in_x9 = (ulong)*(ushort *)(*(long *)(param_2 + 0x30) + param_1 * 2);
		//       puVar3 = unaff_x20;
		//     } while (in_x10 == 0 && in_x9 == 0);
		//     in_w11 = (uint)*(byte *)(param_2 + 0x19);
		//     unaff_x24 = uVar5;
		//   } while( true );
		// }
	}

	// RVA: 0x54E628
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$OnShow @ 0x54E628
		// // void Menu_SezonSonu__OnShow (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// ulong * FUN_0054e628(ulong param_1,ulong param_2,undefined8 param_3,char *param_4,long param_5,
		//                     long param_6,undefined **param_7)
		//
		// {
		//   int iVar1;
		//   ulong *puVar2;
		//   ulong in_x9;
		//   ulong *puVar3;
		//   ulong in_x10;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long in_x12;
		//   long in_x13;
		//   undefined4 in_w14;
		//   long in_x15;
		//   long in_x16;
		//   long in_x17;
		//   long in_x18;
		//   long unaff_x19;
		//   ulong *unaff_x20;
		//   ulong *unaff_x21;
		//   long unaff_x23;
		//   ulong unaff_x24;
		//   long unaff_x25;
		//   ulong unaff_x26;
		//   ulong unaff_x27;
		//   ulong unaff_x28;
		//   ulong *in_stack_00000008;
		//
		// code_r0x0054e628:
		//   uVar4 = in_x10 | in_x9 << 4;
		//   if (*(char *)(param_5 + uVar4 + param_6) == '\0') goto code_r0x0054e66c;
		//   param_1 = param_1 - in_x9;
		//   puVar2 = unaff_x20;
		//   unaff_x24 = unaff_x24 - uVar4;
		// code_r0x0054e758:
		//   puVar3 = (ulong *)(param_2 + (param_1 >> 3 & 0x1ffffffffffffff8) + 0x40);
		//   uVar5 = *puVar3;
		//   uVar4 = unaff_x25 << (param_1 & 0x3f);
		//   unaff_x20 = puVar2;
		//   if ((uVar4 & uVar5) == 0) {
		//     *puVar3 = uVar4 | uVar5;
		//     uVar4 = *(ulong *)(param_2 + 0x28);
		//     *(long *)(param_2 + 0x38) = *(long *)(param_2 + 0x38) + 1;
		//     if (uVar4 != 0) {
		//       unaff_x20 = puVar2 + 2;
		//       if (in_stack_00000008 <= unaff_x20) {
		//         iVar1 = *(int *)(in_x16 + 0xa78);
		//         *(undefined4 *)(in_x13 + 0xd0) = in_w14;
		//         *(int *)(in_x15 + 0xf0) = (int)unaff_x25;
		//         if (iVar1 != 0) {
		//           FUN_00543d70(param_4,*(undefined8 *)(in_x18 + 0xb0));
		//           param_7 = &PTR_pthread_rwlock_init_01462000;
		//           param_6 = 0x54e0;
		//           param_5 = 0x1507840;
		//           param_4 = "Mark stack overflow; current size = %lu entries\n";
		//           in_x18 = 0x14cb000;
		//           in_x17 = -0x1ff0;
		//           in_x16 = 0x14ca000;
		//           in_x15 = 0x14cb000;
		//           in_w14 = 5;
		//           in_x13 = 0x14cb000;
		//         }
		//         unaff_x20 = (ulong *)((long)puVar2 + in_x17);
		//       }
		//       *unaff_x20 = unaff_x24;
		//       unaff_x20[1] = uVar4;
		//     }
		//   }
		// code_r0x0054e7c0:
		//   do {
		//     unaff_x27 = unaff_x27 >> 1;
		//     unaff_x21 = unaff_x21 + 1;
		//     if (unaff_x27 == 0) {
		//       puVar2 = unaff_x20;
		//       if (*(int *)(lRam00000000014cb278 + unaff_x19 * 0x10 + 8) != 0) {
		//         puVar2 = unaff_x20 + 2;
		//         if (in_stack_00000008 <= puVar2) {
		//           uRam00000000014cb0d0 = 5;
		//           uRam00000000014cb0f0 = 1;
		//           if (iRam00000000014caa78 != 0) {
		//             FUN_00543d70("Mark stack overflow; current size = %lu entries\n",uRam00000000014cb0b0);
		//           }
		//           puVar2 = unaff_x20 + -0x3fe;
		//         }
		//         *puVar2 = in_x12 + 0x200;
		//         puVar2[1] = (unaff_x19 * 0x40 + 0x40U | (long)iRam00000000014cb290) << 2 | 2;
		//       }
		//       return puVar2;
		//     }
		//   } while ((((unaff_x27 & 1) == 0) || (unaff_x24 = *unaff_x21, unaff_x24 < unaff_x28)) ||
		//           (unaff_x26 < unaff_x24));
		//   puVar2 = (ulong *)(unaff_x23 + (unaff_x24 >> 0xc & 7) * 0x10);
		//   if (*puVar2 != unaff_x24 >> 0xc) goto code_r0x0054e5d4;
		//   param_2 = puVar2[1];
		//   goto code_r0x0054e73c;
		// code_r0x0054e5d4:
		//   param_2 = FUN_00544e74(unaff_x24);
		//   param_7 = &PTR_pthread_rwlock_init_01462000;
		//   param_6 = 0x54e0;
		//   param_5 = 0x1507840;
		//   param_4 = "Mark stack overflow; current size = %lu entries\n";
		//   in_x18 = 0x14cb000;
		//   in_x17 = -0x1ff0;
		//   in_x16 = 0x14ca000;
		//   in_x15 = 0x14cb000;
		//   in_w14 = 5;
		//   if (param_2 != 0) {
		// code_r0x0054e73c:
		//     param_1 = unaff_x24 >> 4 & 0xff;
		//     in_x10 = unaff_x24 & 0xf;
		//     in_x9 = (ulong)*(ushort *)(*(long *)(param_2 + 0x30) + param_1 * 2);
		//     puVar2 = unaff_x20;
		//     if (in_x10 == 0 && in_x9 == 0) goto code_r0x0054e758;
		//     if ((*(byte *)(param_2 + 0x19) >> 5 & 1) == 0) goto code_r0x0054e628;
		//     if ((unaff_x24 - *(ulong *)(param_2 + 0x10) != (unaff_x24 & 0xfff)) ||
		//        (*(char *)(param_5 + (unaff_x24 & 0xfff) + param_6) != '\0')) goto code_r0x0054e664;
		// code_r0x0054e66c:
		//     if (*(int *)(param_7 + 0xf0) == 0) {
		//       FUN_00543ea0(unaff_x24);
		//     }
		//     else {
		//       FUN_00543f54(unaff_x24);
		//     }
		//     in_x13 = 0x14cb000;
		//     in_w14 = 5;
		//     in_x15 = 0x14cb000;
		//     in_x16 = 0x14ca000;
		//     in_x17 = -0x1ff0;
		//     in_x18 = 0x14cb000;
		//     param_4 = "Mark stack overflow; current size = %lu entries\n";
		//     param_5 = 0x1507840;
		//     param_6 = 0x54e0;
		//     param_7 = &PTR_pthread_rwlock_init_01462000;
		//   }
		//   goto code_r0x0054e7c0;
		// code_r0x0054e664:
		//   param_1 = 0;
		//   unaff_x24 = *(ulong *)(param_2 + 0x10);
		//   goto code_r0x0054e758;
		// }
	}

	// RVA: 0x54F204
	private void StartAnims() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$StartAnims @ 0x54F204
		// // void Menu_SezonSonu__StartAnims (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054f204(ulong param_1)
		//
		// {
		//   int iVar1;
		//   int iVar2;
		//   int iVar3;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//
		//   iVar3 = 0;
		//   do {
		//     if (param_1 <= (ulong)(long)iVar3) {
		//       return;
		//     }
		//     iVar2 = write(unaff_w19,unaff_x20 + iVar3,param_1 - (long)iVar3);
		//     iVar1 = 0;
		//     if (iVar2 != -1) {
		//       iVar1 = iVar2;
		//     }
		//     iVar3 = iVar1 + iVar3;
		//   } while (iVar2 != -1);
		//   return;
		// }
	}

	// RVA: 0x54EFA8
	private void LoadCupImage() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$LoadCupImage @ 0x54EFA8
		// // void Menu_SezonSonu__LoadCupImage (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054efa8(long param_1,undefined8 param_2)
		//
		// {
		//   long unaff_x20;
		//
		//   *(undefined8 *)(param_1 + 0x2d8) = param_2;
		//   uRam00000000014cb2e0 = signal(7);
		//   *(undefined1 *)(unaff_x20 + 0xbc4) = 1;
		//   return;
		// }
	}

	// RVA: 0x54F634
	protected override void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$OnClose @ 0x54F634
		// // void Menu_SezonSonu__OnClose (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054f634(void)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   int *piVar3;
		//   int iVar4;
		//
		//   FUN_00544820();
		//   lRam00000000014cb2f0 = lRam00000000014cb2f0 + 2;
		//   uRam00000000014cb2f8 = 1;
		//   uVar2 = FUN_00550194();
		//   if (iRam00000000014cb300 != 0) {
		//     uVar2 = FUN_00550298(uVar2,FUN_00550194);
		//   }
		//   if (0 < (int)uVar2) {
		//     iVar4 = 0;
		//     do {
		//       while (iVar1 = sem_wait(0x1507810), iVar1 != 0) {
		//         piVar3 = (int *)__errno();
		//         if (*piVar3 != 4) {
		//           (*pcRam0000000001462778)("sem_wait failed");
		//                     /* WARNING: Subroutine does not return */
		//           abort();
		//         }
		//       }
		//       iVar4 = iVar4 + 1;
		//     } while (iVar4 < (int)uVar2);
		//   }
		//   return;
		// }
	}

	// RVA: 0x54F6C4
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$OnBackClick @ 0x54F6C4
		// // void Menu_SezonSonu__OnBackClick (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0054f6c4(void)
		//
		// {
		//   undefined4 unaff_w19;
		//
		//   close(unaff_w19);
		//   return 0;
		// }
	}

	// RVA: 0x54F6C8
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$OnNextClick @ 0x54F6C8
		// // void Menu_SezonSonu__OnNextClick (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054f6c8(void)
		//
		// {
		//   undefined4 unaff_w19;
		//
		//   close(unaff_w19);
		//   return;
		// }
	}

	// RVA: 0x54F734
	private void Update() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$Update @ 0x54F734
		// // void Menu_SezonSonu__Update (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// long FUN_0054f734(undefined8 param_1,ulong param_2)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long lVar5;
		//   char *unaff_x19;
		//   undefined8 unaff_x20;
		//   ulong unaff_x21;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   ulong uVar6;
		//   long lVar7;
		//
		//   do {
		//     if (unaff_x21 < param_2) {
		//       iVar1 = open(unaff_x19,0);
		//       if (iVar1 == -1) {
		//         return 0;
		//       }
		//       lVar5 = *(long *)(unaff_x24 + 0xa50);
		//       uVar2 = 0;
		//       do {
		//         lVar7 = *(long *)(unaff_x25 + 0x2d0);
		//         uVar6 = 0;
		//         do {
		//           lVar4 = (lVar5 - 1U) - uVar6;
		//           if (lVar5 - 1U < uVar6 || lVar4 == 0) break;
		//           lVar4 = read(iVar1,lVar7 + uVar6,lVar4);
		//           if (lVar4 < 0) goto code_r0x0054f844;
		//           uVar6 = lVar4 + uVar6;
		//         } while (lVar4 != 0);
		//         if ((long)uVar6 < 1) {
		// code_r0x0054f844:
		//           close(iVar1);
		//           return 0;
		//         }
		//         lVar5 = *(long *)(unaff_x24 + 0xa50);
		//         uVar2 = uVar6 + uVar2;
		//       } while (uVar6 == lVar5 - 1U);
		//       close(iVar1);
		//       if (unaff_x21 < uVar2) {
		//         (**(code **)(unaff_x26 + 0x788))(unaff_x20,uVar2);
		//       }
		//       unaff_x19 = "/proc/self/maps";
		//       if ((unaff_x21 <= uVar2) && (uVar2 < *(ulong *)(unaff_x24 + 0xa50))) {
		//         lVar5 = *(long *)(unaff_x25 + 0x2d0);
		//         *(undefined1 *)(lVar5 + uVar2) = 0;
		//         return lVar5;
		//       }
		//     }
		//     else {
		//       FUN_0054cc84(*(undefined8 *)(unaff_x25 + 0x2d0));
		//       uVar2 = *(ulong *)(unaff_x24 + 0xa50);
		//       if (uVar2 <= unaff_x21) {
		//         do {
		//           uVar6 = uVar2 << 1;
		//           uVar2 = uVar2 << 1;
		//         } while (uVar6 <= unaff_x21);
		//         *(ulong *)(unaff_x24 + 0xa50) = uVar2;
		//       }
		//       uVar3 = FUN_00543a0c();
		//       *(undefined8 *)(unaff_x25 + 0x2d0) = uVar3;
		//       uVar2 = FUN_0054f66c();
		//       if (uVar2 == 0) {
		//         return 0;
		//       }
		//       if (*(long *)(unaff_x25 + 0x2d0) == 0) {
		//         return 0;
		//       }
		//     }
		//     param_2 = *(ulong *)(unaff_x24 + 0xa50);
		//     unaff_x21 = uVar2;
		//   } while( true );
		// }
	}

	// RVA: 0x54F778
	private void Do_ScaleStar(BitControl c) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$Do_ScaleStar @ 0x54F778
		// // void Menu_SezonSonu__Do_ScaleStar (Menu_SezonSonu_o* __this, BitControl_o* c, const MethodInfo* method);
		//
		// long FUN_0054f778(long param_1)
		//
		// {
		//   bool bVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   char *unaff_x19;
		//   undefined8 unaff_x20;
		//   ulong unaff_x21;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   ulong uVar7;
		//   long lVar8;
		//
		//   do {
		//     if (*(long *)(unaff_x25 + 0x2d0) == 0) {
		//       return param_1;
		//     }
		//     while (unaff_x21 < *(ulong *)(unaff_x24 + 0xa50)) {
		//       iVar2 = open(unaff_x19,0);
		//       if (iVar2 == -1) {
		//         return 0;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + 0xa50);
		//       uVar3 = 0;
		//       do {
		//         lVar8 = *(long *)(unaff_x25 + 0x2d0);
		//         uVar7 = 0;
		//         do {
		//           lVar5 = (lVar6 - 1U) - uVar7;
		//           if (lVar6 - 1U < uVar7 || lVar5 == 0) break;
		//           lVar5 = read(iVar2,lVar8 + uVar7,lVar5);
		//           if (lVar5 < 0) goto code_r0x0054f844;
		//           uVar7 = lVar5 + uVar7;
		//         } while (lVar5 != 0);
		//         if ((long)uVar7 < 1) {
		// code_r0x0054f844:
		//           close(iVar2);
		//           return 0;
		//         }
		//         lVar6 = *(long *)(unaff_x24 + 0xa50);
		//         uVar3 = uVar7 + uVar3;
		//       } while (uVar7 == lVar6 - 1U);
		//       close(iVar2);
		//       if (unaff_x21 < uVar3) {
		//         (**(code **)(unaff_x26 + 0x788))(unaff_x20,uVar3);
		//       }
		//       bVar1 = unaff_x21 <= uVar3;
		//       unaff_x19 = "/proc/self/maps";
		//       unaff_x21 = uVar3;
		//       if ((bVar1) && (uVar3 < *(ulong *)(unaff_x24 + 0xa50))) {
		//         lVar6 = *(long *)(unaff_x25 + 0x2d0);
		//         *(undefined1 *)(lVar6 + uVar3) = 0;
		//         return lVar6;
		//       }
		//     }
		//     FUN_0054cc84(*(undefined8 *)(unaff_x25 + 0x2d0));
		//     uVar3 = *(ulong *)(unaff_x24 + 0xa50);
		//     if (uVar3 <= unaff_x21) {
		//       do {
		//         uVar7 = uVar3 << 1;
		//         uVar3 = uVar3 << 1;
		//       } while (uVar7 <= unaff_x21);
		//       *(ulong *)(unaff_x24 + 0xa50) = uVar3;
		//     }
		//     uVar4 = FUN_00543a0c();
		//     *(undefined8 *)(unaff_x25 + 0x2d0) = uVar4;
		//     unaff_x21 = FUN_0054f66c();
		//     param_1 = 0;
		//     if (unaff_x21 == 0) {
		//       return 0;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0x54F818
	private void Do_ScaleStar2(BitControl c) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$Do_ScaleStar2 @ 0x54F818
		// // void Menu_SezonSonu__Do_ScaleStar2 (Menu_SezonSonu_o* __this, BitControl_o* c, const MethodInfo* method);
		//
		// long FUN_0054f818(code *param_1,undefined8 param_2,ulong param_3)
		//
		// {
		//   ulong uVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   undefined8 unaff_x20;
		//   ulong unaff_x21;
		//   ulong unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long lVar7;
		//
		//   do {
		//     (*param_1)(param_2,param_3);
		//     uVar3 = unaff_x21;
		//     do {
		//       unaff_x21 = unaff_x22;
		//       if ((uVar3 <= unaff_x21) && (unaff_x21 < *(ulong *)(unaff_x24 + 0xa50))) {
		//         lVar6 = *(long *)(unaff_x25 + 0x2d0);
		//         *(undefined1 *)(lVar6 + unaff_x21) = 0;
		//         return lVar6;
		//       }
		//       while (*(ulong *)(unaff_x24 + 0xa50) <= unaff_x21) {
		//         FUN_0054cc84(*(undefined8 *)(unaff_x25 + 0x2d0));
		//         uVar3 = *(ulong *)(unaff_x24 + 0xa50);
		//         if (uVar3 <= unaff_x21) {
		//           do {
		//             uVar1 = uVar3 << 1;
		//             uVar3 = uVar3 << 1;
		//           } while (uVar1 <= unaff_x21);
		//           *(ulong *)(unaff_x24 + 0xa50) = uVar3;
		//         }
		//         uVar4 = FUN_00543a0c();
		//         *(undefined8 *)(unaff_x25 + 0x2d0) = uVar4;
		//         unaff_x21 = FUN_0054f66c();
		//         if (unaff_x21 == 0) {
		//           return 0;
		//         }
		//         if (*(long *)(unaff_x25 + 0x2d0) == 0) {
		//           return 0;
		//         }
		//       }
		//       iVar2 = open("/proc/self/maps",0);
		//       if (iVar2 == -1) {
		//         return 0;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + 0xa50);
		//       param_3 = 0;
		//       do {
		//         lVar7 = *(long *)(unaff_x25 + 0x2d0);
		//         uVar3 = 0;
		//         do {
		//           lVar5 = (lVar6 - 1U) - uVar3;
		//           if (lVar6 - 1U < uVar3 || lVar5 == 0) break;
		//           lVar5 = read(iVar2,lVar7 + uVar3,lVar5);
		//           if (lVar5 < 0) goto code_r0x0054f844;
		//           uVar3 = lVar5 + uVar3;
		//         } while (lVar5 != 0);
		//         if ((long)uVar3 < 1) {
		// code_r0x0054f844:
		//           close(iVar2);
		//           return 0;
		//         }
		//         lVar6 = *(long *)(unaff_x24 + 0xa50);
		//         param_3 = uVar3 + param_3;
		//       } while (uVar3 == lVar6 - 1U);
		//       close(iVar2);
		//       uVar3 = unaff_x21;
		//       unaff_x22 = param_3;
		//     } while (param_3 <= unaff_x21);
		//     param_1 = *(code **)(unaff_x26 + 0x788);
		//     param_2 = unaff_x20;
		//   } while( true );
		// }
	}

	// RVA: 0x54F830
	private void Do_ScaleGlare(BitControl c) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$Do_ScaleGlare @ 0x54F830
		// // void Menu_SezonSonu__Do_ScaleGlare (Menu_SezonSonu_o* __this, BitControl_o* c, const MethodInfo* method);
		//
		// long FUN_0054f830(ulong param_1)
		//
		// {
		//   ulong uVar1;
		//   bool bVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   char *unaff_x19;
		//   undefined8 unaff_x20;
		//   ulong unaff_x22;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   long lVar9;
		//
		//   do {
		//     uVar6 = unaff_x22;
		//     if (unaff_x22 < param_1) {
		//       lVar8 = *(long *)(unaff_x25 + 0x2d0);
		//       *(undefined1 *)(lVar8 + unaff_x22) = 0;
		//       return lVar8;
		//     }
		//     do {
		//       while (*(ulong *)(unaff_x24 + 0xa50) <= uVar6) {
		//         FUN_0054cc84(*(undefined8 *)(unaff_x25 + 0x2d0));
		//         uVar4 = *(ulong *)(unaff_x24 + 0xa50);
		//         if (uVar4 <= uVar6) {
		//           do {
		//             uVar1 = uVar4 << 1;
		//             uVar4 = uVar4 << 1;
		//           } while (uVar1 <= uVar6);
		//           *(ulong *)(unaff_x24 + 0xa50) = uVar4;
		//         }
		//         uVar5 = FUN_00543a0c();
		//         *(undefined8 *)(unaff_x25 + 0x2d0) = uVar5;
		//         uVar6 = FUN_0054f66c();
		//         if (uVar6 == 0) {
		//           return 0;
		//         }
		//         if (*(long *)(unaff_x25 + 0x2d0) == 0) {
		//           return 0;
		//         }
		//       }
		//       iVar3 = open(unaff_x19,0);
		//       if (iVar3 == -1) {
		//         return 0;
		//       }
		//       lVar8 = *(long *)(unaff_x24 + 0xa50);
		//       unaff_x22 = 0;
		//       do {
		//         lVar9 = *(long *)(unaff_x25 + 0x2d0);
		//         uVar4 = 0;
		//         do {
		//           lVar7 = (lVar8 - 1U) - uVar4;
		//           if (lVar8 - 1U < uVar4 || lVar7 == 0) break;
		//           lVar7 = read(iVar3,lVar9 + uVar4,lVar7);
		//           if (lVar7 < 0) goto code_r0x0054f844;
		//           uVar4 = lVar7 + uVar4;
		//         } while (lVar7 != 0);
		//         if ((long)uVar4 < 1) {
		// code_r0x0054f844:
		//           close(iVar3);
		//           return 0;
		//         }
		//         lVar8 = *(long *)(unaff_x24 + 0xa50);
		//         unaff_x22 = uVar4 + unaff_x22;
		//       } while (uVar4 == lVar8 - 1U);
		//       close(iVar3);
		//       if (uVar6 < unaff_x22) {
		//         (**(code **)(unaff_x26 + 0x788))(unaff_x20,unaff_x22);
		//       }
		//       bVar2 = unaff_x22 < uVar6;
		//       unaff_x19 = "/proc/self/maps";
		//       uVar6 = unaff_x22;
		//     } while (bVar2);
		//     param_1 = *(ulong *)(unaff_x24 + 0xa50);
		//   } while( true );
		// }
	}

	// RVA: 0x54F908
	private void Do_ScaleGlare2(BitControl c) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$Do_ScaleGlare2 @ 0x54F908
		// // void Menu_SezonSonu__Do_ScaleGlare2 (Menu_SezonSonu_o* __this, BitControl_o* c, const MethodInfo* method);
		//
		// void FUN_0054f908(void)
		//
		// {
		//   undefined1 in_ZR;
		//   int iVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long unaff_x22;
		//   int unaff_w23;
		//
		//   while (iVar1 = (int)unaff_x20, !(bool)in_ZR) {
		//     lVar3 = (long)iVar1;
		//     do {
		//       if (unaff_x21 <= lVar3) break;
		//       iVar1 = isspace(*(undefined1 *)(unaff_x22 + lVar3));
		//       lVar3 = lVar3 + 1;
		//     } while (iVar1 != 0);
		//     unaff_x20 = (long)(int)lVar3;
		//     do {
		//       if (unaff_x21 <= unaff_x20) break;
		//       iVar1 = isspace(*(undefined1 *)(unaff_x22 + unaff_x20));
		//       unaff_x20 = unaff_x20 + 1;
		//     } while (iVar1 == 0);
		//     unaff_w23 = unaff_w23 + 1;
		//     in_ZR = unaff_w23 == 0x1b;
		//   }
		//   if (iVar1 < unaff_w19) {
		//     unaff_x20 = (long)iVar1;
		//     do {
		//       iVar1 = isspace((&stack0x00000000)[unaff_x20]);
		//       if (iVar1 == 0) break;
		//       unaff_x20 = unaff_x20 + 1;
		//     } while (unaff_x20 < unaff_x21);
		//   }
		//   iVar1 = (int)unaff_x20;
		//   if (iVar1 < unaff_w19) {
		//     lVar3 = (long)iVar1;
		//     do {
		//       if (9 < (byte)(&stack0x00000000)[lVar3] - 0x30) {
		//         (&stack0x00000000)[lVar3] = 0;
		//         uVar2 = strtoul(&stack0x00000000 + iVar1,0,10);
		//         if ((0xfffff < uVar2) && ((uVar2 & 7) == 0)) {
		//           return;
		//         }
		//         (*pcRam0000000001462778)("Absurd stack bottom value");
		//                     /* WARNING: Subroutine does not return */
		//         abort();
		//       }
		//       lVar3 = lVar3 + 1;
		//     } while ((int)lVar3 < unaff_w19);
		//   }
		//   (*pcRam0000000001462778)("Could not parse /proc/self/stat");
		//                     /* WARNING: Subroutine does not return */
		//   abort();
		// }
	}

	// RVA: 0x54FA54
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_SezonSonu$$.ctor @ 0x54FA54
		// // void Menu_SezonSonu___ctor (Menu_SezonSonu_o* __this, const MethodInfo* method);
		//
		// void FUN_0054fa54(long param_1)
		//
		// {
		//   long in_x9;
		//   long *unaff_x19;
		//
		//   *unaff_x19 = param_1 + in_x9;
		//   return;
		// }
	}
}
