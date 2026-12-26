// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3932 | Namespace: (global) | Type: Menu_Lig
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Menu_Lig : BaseGUIMenu
{
	// Fields
	public static Menu_Lig current; // 0x0

	// Methods

	// RVA: 0x53EAC0
	protected override void OnAwake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnAwake @ 0x53EAC0
		// // void Menu_Lig__OnAwake (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// void FUN_0053eac0(long param_1,long param_2,long param_3)
		//
		// {
		//   undefined8 in_x9;
		//   undefined8 *in_x10;
		//   undefined8 *in_x11;
		//   undefined1 auVar1 [16];
		//   undefined1 auVar2 [16];
		//   float fVar3;
		//   undefined8 uVar4;
		//   float fVar5;
		//
		//   uVar4 = *(undefined8 *)(param_1 + 0x68);
		//   *(undefined8 *)(param_3 + 0x68) = in_x9;
		//   auVar1._8_8_ = *in_x10;
		//   auVar1._0_8_ = *in_x10;
		//   *(undefined1 *)(param_2 + 0x80) = 0;
		//   auVar1 = NEON_ucvtf(auVar1,8);
		//   fVar3 = (float)uVar4;
		//   fVar5 = (float)((ulong)uVar4 >> 0x20);
		//   *(long *)(param_2 + 0x78) = (long)((float)auVar1._8_8_ * fVar5);
		//   *(long *)(param_2 + 0x70) = (long)((float)auVar1._0_8_ * fVar3);
		//   auVar2._8_8_ = *in_x11;
		//   auVar2._0_8_ = *in_x11;
		//   *(undefined1 *)(param_3 + 0x80) = 0;
		//   auVar1 = NEON_ucvtf(auVar2,8);
		//   *(long *)(param_3 + 0x78) = (long)((float)auVar1._8_8_ * fVar5);
		//   *(long *)(param_3 + 0x70) = (long)((float)auVar1._0_8_ * fVar3);
		//   return;
		// }
	}

	// RVA: 0x53EB1C
	protected override void OnStart() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnStart @ 0x53EB1C
		// // void Menu_Lig__OnStart (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// void FUN_0053eb1c(long param_1,long param_2,ulong param_3)
		//
		// {
		//   undefined4 *puVar1;
		//   long lVar2;
		//   float fVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   float fVar9;
		//   long in_stack_00000018;
		//   undefined4 *in_stack_00000020;
		//   undefined4 *in_stack_00000028;
		//
		//   FUN_0053ecdc();
		//   uVar5 = 0x20;
		//   do {
		//     if (param_3 <= uVar5) {
		//       fVar9 = (float)uVar5 * 0.5;
		//       if ((float)(ulong)(*(long *)(param_2 + 0x68) - *(long *)(param_2 + 8)) < fVar9) {
		//         if (*(ulong *)(param_1 + 0x60) < uVar5) {
		//           FUN_0053ed70(param_1,uVar5);
		//           fVar3 = _UNK_00f03ecc;
		//           *(ulong *)(param_1 + 0x60) = uVar5;
		//           *(undefined1 *)(param_1 + 0x80) = 0;
		//           *(long *)(param_1 + 0x70) = (long)((float)uVar5 * fVar3);
		//           *(long *)(param_1 + 0x78) = (long)fVar9;
		//         }
		//         in_stack_00000020 = *(undefined4 **)(param_2 + 0x58);
		//         in_stack_00000028 = in_stack_00000020 + *(long *)(param_2 + 0x60) * 8;
		//         in_stack_00000018 = param_2;
		//         FUN_0053eeac(&stack0x00000018);
		//         lVar7 = *(long *)(param_2 + 0x58);
		//         lVar2 = *(long *)(param_2 + 0x60);
		//         FUN_0053eeac();
		//         if (in_stack_00000020 != (undefined4 *)(lVar7 + lVar2 * 0x20)) {
		//           do {
		//             uVar6 = *(long *)(param_1 + 0x60) - 1;
		//             uVar5 = FUN_0053ee44(param_1,in_stack_00000020 + 2);
		//             uVar5 = uVar5 & uVar6;
		//             uVar4 = FUN_0053e844(param_1 + 1,param_1 + 0x38,*(long *)(param_1 + 0x58) + uVar5 * 0x20
		//                                 );
		//             if ((uVar4 & 1) == 0) {
		//               lVar7 = 1;
		//               do {
		//                 uVar5 = uVar5 + lVar7 & uVar6;
		//                 uVar4 = FUN_0053e844(param_1 + 1,param_1 + 0x38,
		//                                      *(long *)(param_1 + 0x58) + uVar5 * 0x20);
		//                 lVar7 = lVar7 + 1;
		//               } while ((uVar4 & 1) == 0);
		//             }
		//             puVar1 = (undefined4 *)(*(long *)(param_1 + 0x58) + uVar5 * 0x20);
		//             *puVar1 = *in_stack_00000020;
		//             uVar8 = *(undefined8 *)(in_stack_00000020 + 2);
		//             *(undefined8 *)(puVar1 + 4) = *(undefined8 *)(in_stack_00000020 + 4);
		//             *(undefined8 *)(puVar1 + 2) = uVar8;
		//             *(undefined8 *)(puVar1 + 6) = *(undefined8 *)(in_stack_00000020 + 6);
		//             *(long *)(param_1 + 0x68) = *(long *)(param_1 + 0x68) + 1;
		//             in_stack_00000020 = in_stack_00000020 + 8;
		//             FUN_0053eeac(&stack0x00000018);
		//             lVar7 = *(long *)(param_2 + 0x58);
		//             lVar2 = *(long *)(param_2 + 0x60);
		//             FUN_0053eeac();
		//           } while (in_stack_00000020 != (undefined4 *)(lVar7 + lVar2 * 0x20));
		//         }
		//         return;
		//       }
		//     }
		//     uVar5 = uVar5 << 1;
		//   } while( true );
		// }
	}

	// RVA: 0x53EB20
	protected override void OnShow() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnShow @ 0x53EB20
		// // void Menu_Lig__OnShow (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// void FUN_0053eb20(long param_1,long param_2,ulong param_3)
		//
		// {
		//   undefined4 *puVar1;
		//   long lVar2;
		//   float fVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   undefined8 uVar8;
		//   float fVar9;
		//   long in_stack_00000018;
		//   undefined4 *in_stack_00000020;
		//   undefined4 *in_stack_00000028;
		//
		//   FUN_0053ecdc();
		//   uVar5 = 0x20;
		//   do {
		//     if (param_3 <= uVar5) {
		//       fVar9 = (float)uVar5 * 0.5;
		//       if ((float)(ulong)(*(long *)(param_2 + 0x68) - *(long *)(param_2 + 8)) < fVar9) {
		//         if (*(ulong *)(param_1 + 0x60) < uVar5) {
		//           FUN_0053ed70(param_1,uVar5);
		//           fVar3 = _UNK_00f03ecc;
		//           *(ulong *)(param_1 + 0x60) = uVar5;
		//           *(undefined1 *)(param_1 + 0x80) = 0;
		//           *(long *)(param_1 + 0x70) = (long)((float)uVar5 * fVar3);
		//           *(long *)(param_1 + 0x78) = (long)fVar9;
		//         }
		//         in_stack_00000020 = *(undefined4 **)(param_2 + 0x58);
		//         in_stack_00000028 = in_stack_00000020 + *(long *)(param_2 + 0x60) * 8;
		//         in_stack_00000018 = param_2;
		//         FUN_0053eeac(&stack0x00000018);
		//         lVar7 = *(long *)(param_2 + 0x58);
		//         lVar2 = *(long *)(param_2 + 0x60);
		//         FUN_0053eeac();
		//         if (in_stack_00000020 != (undefined4 *)(lVar7 + lVar2 * 0x20)) {
		//           do {
		//             uVar6 = *(long *)(param_1 + 0x60) - 1;
		//             uVar5 = FUN_0053ee44(param_1,in_stack_00000020 + 2);
		//             uVar5 = uVar5 & uVar6;
		//             uVar4 = FUN_0053e844(param_1 + 1,param_1 + 0x38,*(long *)(param_1 + 0x58) + uVar5 * 0x20
		//                                 );
		//             if ((uVar4 & 1) == 0) {
		//               lVar7 = 1;
		//               do {
		//                 uVar5 = uVar5 + lVar7 & uVar6;
		//                 uVar4 = FUN_0053e844(param_1 + 1,param_1 + 0x38,
		//                                      *(long *)(param_1 + 0x58) + uVar5 * 0x20);
		//                 lVar7 = lVar7 + 1;
		//               } while ((uVar4 & 1) == 0);
		//             }
		//             puVar1 = (undefined4 *)(*(long *)(param_1 + 0x58) + uVar5 * 0x20);
		//             *puVar1 = *in_stack_00000020;
		//             uVar8 = *(undefined8 *)(in_stack_00000020 + 2);
		//             *(undefined8 *)(puVar1 + 4) = *(undefined8 *)(in_stack_00000020 + 4);
		//             *(undefined8 *)(puVar1 + 2) = uVar8;
		//             *(undefined8 *)(puVar1 + 6) = *(undefined8 *)(in_stack_00000020 + 6);
		//             *(long *)(param_1 + 0x68) = *(long *)(param_1 + 0x68) + 1;
		//             in_stack_00000020 = in_stack_00000020 + 8;
		//             FUN_0053eeac(&stack0x00000018);
		//             lVar7 = *(long *)(param_2 + 0x58);
		//             lVar2 = *(long *)(param_2 + 0x60);
		//             FUN_0053eeac();
		//           } while (in_stack_00000020 != (undefined4 *)(lVar7 + lVar2 * 0x20));
		//         }
		//         return;
		//       }
		//     }
		//     uVar5 = uVar5 << 1;
		//   } while( true );
		// }
	}

	// RVA: 0x53F1E4
	protected override void OnClose() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnClose @ 0x53F1E4
		// // void Menu_Lig__OnClose (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// uint FUN_0053f1e4(ulong param_1,float param_2,float param_3,float param_4,uint param_5)
		//
		// {
		//   ulong uVar1;
		//   long in_x9;
		//   ulong in_x10;
		//   long unaff_x19;
		//   ulong unaff_x20;
		//   long in_stack_00000060;
		//
		//   while (param_4 <= param_3) {
		//     do {
		//       in_x10 = in_x10 << 1;
		//     } while (in_x10 < unaff_x20);
		//     param_4 = (float)in_x10 * param_2;
		//   }
		//   if (param_1 < in_x10) {
		//     for (uVar1 = 0x20;
		//         (uVar1 < unaff_x20 ||
		//         ((float)uVar1 * param_2 <= (float)(ulong)(in_x9 - *(long *)(unaff_x19 + 8))));
		//         uVar1 = uVar1 << 1) {
		//     }
		//     FUN_0053e970(&stack0x00000008);
		//     FUN_0053e9d4();
		//     if (in_stack_00000060 != 0) {
		//       _ZdlPv();
		//     }
		//     param_5 = 1;
		//   }
		//   return param_5 & 1;
		// }
	}

	// RVA: 0x53F2B0
	public override void OnBackClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnBackClick @ 0x53F2B0
		// // void Menu_Lig__OnBackClick (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// void FUN_0053f2b0(void)
		//
		// {
		//   undefined4 *puVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined1 uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 *unaff_x21;
		//   undefined8 *unaff_x22;
		//   long *plVar7;
		//   undefined8 uVar8;
		//   undefined1 auVar9 [16];
		//
		//   FUN_0053ee44();
		//   auVar9 = FUN_0053efc8();
		//   lVar5 = auVar9._8_8_;
		//   if (auVar9._0_8_ != -1) {
		//     lVar3 = *(long *)(unaff_x20 + 0x58);
		//     uVar4 = 0;
		//     lVar5 = lVar3 + auVar9._0_8_ * 0x20;
		//     goto code_r0x0053f388;
		//   }
		//   if ((*(char *)(unaff_x20 + 0x10) == '\0') || (plVar7 = (long *)(unaff_x20 + 8), *plVar7 == 0)) {
		// code_r0x0053f344:
		//     plVar7 = (long *)(unaff_x20 + 0x68);
		//     lVar3 = 1;
		//   }
		//   else {
		//     uVar2 = FUN_0053e844(unaff_x20 + 1,unaff_x20 + 0x18,*(long *)(unaff_x20 + 0x58) + lVar5 * 0x20);
		//     if ((uVar2 & 1) == 0) goto code_r0x0053f344;
		//     if ((*(char *)(unaff_x20 + 0x10) != '\0') && (*plVar7 != 0)) {
		//       FUN_0053e844(unaff_x20 + 1,unaff_x20 + 0x18,*(long *)(unaff_x20 + 0x58) + lVar5 * 0x20);
		//     }
		//     lVar3 = -1;
		//   }
		//   *plVar7 = *plVar7 + lVar3;
		//   puVar1 = (undefined4 *)(*(long *)(unaff_x20 + 0x58) + lVar5 * 0x20);
		//   *puVar1 = *unaff_x21;
		//   uVar8 = *unaff_x22;
		//   *(undefined8 *)(puVar1 + 4) = unaff_x22[1];
		//   *(undefined8 *)(puVar1 + 2) = uVar8;
		//   *(undefined8 *)(puVar1 + 6) = *(undefined8 *)(unaff_x21 + 6);
		//   lVar3 = *(long *)(unaff_x20 + 0x58);
		//   uVar4 = 1;
		//   lVar5 = lVar3 + lVar5 * 0x20;
		// code_r0x0053f388:
		//   lVar6 = *(long *)(unaff_x20 + 0x60);
		//   *unaff_x19 = unaff_x20;
		//   unaff_x19[1] = lVar5;
		//   *(undefined1 *)(unaff_x19 + 3) = uVar4;
		//   unaff_x19[2] = lVar3 + lVar6 * 0x20;
		//   return;
		// }
	}

	// RVA: 0x53F32C
	public override void OnNextClick() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnNextClick @ 0x53F32C
		// // void Menu_Lig__OnNextClick (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// void FUN_0053f32c(void)
		//
		// {
		//   undefined4 *puVar1;
		//   long lVar2;
		//   long lVar3;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   undefined4 *unaff_x21;
		//   undefined8 *unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 uVar4;
		//
		//   FUN_0053e844();
		//   *unaff_x27 = *unaff_x27 + -1;
		//   puVar1 = (undefined4 *)(*unaff_x26 + unaff_x23 * 0x20);
		//   *puVar1 = *unaff_x21;
		//   uVar4 = *unaff_x22;
		//   *(undefined8 *)(puVar1 + 4) = unaff_x22[1];
		//   *(undefined8 *)(puVar1 + 2) = uVar4;
		//   *(undefined8 *)(puVar1 + 6) = *(undefined8 *)(unaff_x21 + 6);
		//   lVar2 = *unaff_x26;
		//   lVar3 = *(long *)(unaff_x20 + 0x60);
		//   *unaff_x19 = unaff_x20;
		//   unaff_x19[1] = lVar2 + unaff_x23 * 0x20;
		//   *(undefined1 *)(unaff_x19 + 3) = 1;
		//   unaff_x19[2] = lVar2 + lVar3 * 0x20;
		//   return;
		// }
	}

	// RVA: 0x53F3D8
	public override bool OnMenuClick(int id) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$OnMenuClick @ 0x53F3D8
		// // bool Menu_Lig__OnMenuClick (Menu_Lig_o* __this, int32_t id, const MethodInfo* method);
		//
		// /* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
		//
		// undefined8 FUN_0053f3d8(ulong param_1)
		//
		// {
		//   bool bVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   ulong in_x10;
		//   long unaff_x19;
		//   float fVar4;
		//   float fVar5;
		//   long in_stack_00000060;
		//
		//   if ((param_1 < in_x10) && (uVar3 = *(ulong *)(unaff_x19 + 0x60), 0x20 < uVar3)) {
		//     fVar4 = (float)param_1;
		//     do {
		//       bVar1 = uVar3 < 0x42;
		//       uVar3 = uVar3 >> 1;
		//       if (bVar1) break;
		//       fVar5 = (float)uVar3 * _UNK_00f03ecc;
		//     } while (fVar5 != fVar4 && fVar5 < fVar4 == (NAN(fVar5) || NAN(fVar4)));
		//     FUN_0053e970(&stack0x00000008);
		//     FUN_0053e9d4();
		//     if (in_stack_00000060 != 0) {
		//       _ZdlPv();
		//     }
		//     uVar2 = 1;
		//   }
		//   else {
		//     uVar2 = 0;
		//   }
		//   *(undefined1 *)(unaff_x19 + 0x80) = 0;
		//   return uVar2;
		// }
	}

	// RVA: 0x53F4B8
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Menu_Lig$$.ctor @ 0x53F4B8
		// // void Menu_Lig___ctor (Menu_Lig_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_0053f4b8(undefined8 param_1,long param_2,ulong param_3)
		//
		// {
		//   ushort uVar1;
		//   long lVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   int iVar5;
		//   long lVar6;
		//
		//   if ((param_2 == 0) || ((param_3 & 1) == 0)) {
		//     if (param_2 == 0) {
		//       lVar2 = *(long *)(unaff_x19 + 0x18);
		//     }
		//     else {
		//       lVar2 = il2cpp_class_from_il2cpp_type(param_2);
		//     }
		// code_r0x0053f5c8:
		//     uVar4 = il2cpp_method_get_object(unaff_x19,lVar2);
		//   }
		//   else {
		//     lVar2 = il2cpp_class_from_il2cpp_type(param_2);
		//     lVar6 = *(long *)(unaff_x19 + 0x18);
		//     if (*(long *)(lVar6 + 0x60) != 0) {
		//       lVar6 = FUN_00531498(*(long *)(lVar6 + 0x60));
		//     }
		//     lVar3 = lVar2;
		//     if (*(long *)(lVar2 + 0x60) != 0) {
		//       lVar3 = FUN_00531498(*(long *)(lVar2 + 0x60));
		//     }
		//     if (lVar6 == lVar3) {
		//       lVar6 = *(long *)(unaff_x19 + 0x18);
		//       if (lVar6 == lVar2) goto code_r0x0053f5c8;
		//       if ((*(byte *)(unaff_x19 + 0x4b) >> 1 & 1) == 0) {
		// code_r0x0053f580:
		//         FUN_004e900c(lVar6);
		//         uVar1 = *(ushort *)(*(long *)(unaff_x19 + 0x18) + 0x110);
		//         if (uVar1 != 0) {
		//           iVar5 = 0;
		//           do {
		//             if (*(long *)(*(long *)(*(long *)(unaff_x19 + 0x18) + 0x98) + (long)iVar5 * 8) ==
		//                 unaff_x19) goto code_r0x0053f5b4;
		//             iVar5 = iVar5 + 1;
		//           } while (iVar5 < (int)(uint)uVar1);
		//         }
		//         iVar5 = -1;
		// code_r0x0053f5b4:
		//         FUN_004e900c(lVar2);
		//         unaff_x19 = *(long *)(*(long *)(lVar2 + 0x98) + (long)iVar5 * 8);
		//       }
		//       else {
		//         lVar6 = FUN_004f14c4();
		//         if (*(long *)(lVar6 + 8) == 0) {
		//           lVar6 = *(long *)(unaff_x19 + 0x18);
		//           goto code_r0x0053f580;
		//         }
		//         unaff_x19 = FUN_0052da6c();
		//       }
		//       if (unaff_x19 != 0) goto code_r0x0053f5c8;
		//     }
		//     uVar4 = 0;
		//   }
		//   return uVar4;
		// }
	}
}
