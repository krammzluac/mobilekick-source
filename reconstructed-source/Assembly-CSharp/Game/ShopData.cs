// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3819 | Namespace: (global) | Type: ShopData
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[Serializable]
public class ShopData
{
	// Fields
	public static ShopData current; // 0x0
	public string path; // 0x10
	public bool showMenu; // 0x18
	public int product_noads; // 0x1C

	// Methods

	// RVA: 0x9FB254
	public static void Save() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ShopData$$Save @ 0x9FB254
		// // void ShopData__Save (const MethodInfo* method);
		//
		// ulong FUN_009fb254(long param_1,long param_2)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   ulong uVar6;
		//   uint *puVar7;
		//   undefined8 uVar8;
		//   long lVar9;
		//   long *plVar10;
		//   long lVar11;
		//   long *plVar12;
		//   long lVar13;
		//   undefined1 auVar14 [16];
		//
		//   if ((bRam00000000014f0e14 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144f058);
		//     bRam00000000014f0e14 = 1;
		//   }
		//   puVar1 = PTR_DAT_0144bfe0;
		//   if (param_2 != 0) {
		//     lVar11 = *(long *)(param_1 + 0x10);
		//     if (*(long *)(param_1 + 0x20) == 0) {
		//       for (; lVar11 != 0; lVar11 = *(long *)(lVar11 + 0x20)) {
		//         plVar10 = *(long **)(lVar11 + 0x10);
		//         if ((plVar10 != (long *)0x0) &&
		//            (uVar6 = (**(code **)(*plVar10 + 0x128))
		//                               (plVar10,param_2,*(undefined8 *)(*plVar10 + 0x130)), (uVar6 & 1) != 0)
		//            ) goto code_r0x009fb35c;
		//       }
		//     }
		//     else {
		//       for (; lVar11 != 0; lVar11 = *(long *)(lVar11 + 0x20)) {
		//         lVar9 = *(long *)(lVar11 + 0x10);
		//         if (lVar9 != 0) {
		//           plVar10 = *(long **)(param_1 + 0x20);
		//           if (plVar10 == (long *)0x0) {
		//             FUN_0051ea2c(0);
		//           }
		//           lVar5 = *plVar10;
		//           if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//             uVar6 = 0;
		//             puVar7 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(puVar7 + -2) == *(long *)puVar1) {
		//                 puVar3 = (undefined8 *)(lVar5 + (ulong)*puVar7 * 0x10 + 0x128);
		//                 goto code_r0x009fb30c;
		//               }
		//               uVar6 = uVar6 + 1;
		//               puVar7 = puVar7 + 4;
		//             } while (uVar6 < *(ushort *)(lVar5 + 0x11e));
		//           }
		//           puVar3 = (undefined8 *)FUN_004ebb78(plVar10,*(long *)puVar1,0);
		// code_r0x009fb30c:
		//           iVar2 = (*(code *)*puVar3)(plVar10,lVar9,param_2,puVar3[1]);
		//           if (iVar2 == 0) {
		// code_r0x009fb35c:
		//             return *(ulong *)(lVar11 + 0x18);
		//           }
		//         }
		//       }
		//     }
		//     return 0;
		//   }
		//   uVar8 = *(undefined8 *)PTR_DAT_0144d950;
		//   uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//   func_0x009e69c4(uVar4,*(undefined8 *)PTR_DAT_0144ecb8,uVar8,0);
		//   uVar8 = *(undefined8 *)PTR_DAT_01433440;
		//   FUN_0051e99c(uVar4,0);
		//   auVar14 = FUN_00557724();
		//   lVar9 = auVar14._8_8_;
		//   lVar11 = auVar14._0_8_;
		//   if ((bRam00000000014f0e0e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014574b0);
		//     bRam00000000014f0e0e = 1;
		//   }
		//   plVar10 = *(long **)(lVar11 + 0x18);
		//   if (plVar10 != (long *)0x0) {
		//     lVar11 = *plVar10;
		// code_r0x009fb418:
		//                     /* WARNING: Could not recover jumptable at 0x009fb438. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     uVar6 = (**(code **)(lVar11 + 0x2a8))(plVar10,lVar9,uVar8,*(undefined8 *)(lVar11 + 0x2b0));
		//     return uVar6;
		//   }
		//   lVar5 = *(long *)(lVar11 + 0x10);
		//   if (lVar5 == 0) {
		//     if (*(char *)(lVar11 + 0x20) == '\0') {
		//       uVar4 = 0;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01452d70 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01452d70 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = func_0x00bde744(0);
		//     }
		//     lVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420db0);
		//     FUN_006f7784(lVar5,0);
		//     *(undefined8 *)(lVar5 + 0x20) = uVar4;
		//     *(long *)(lVar11 + 0x10) = lVar5;
		//     if (lVar5 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else if (7 < *(int *)(lVar5 + 0x1c)) {
		//     func_0x009fb508(lVar11);
		//     plVar10 = *(long **)(lVar11 + 0x18);
		//     if (plVar10 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar11 = *plVar10;
		//     goto code_r0x009fb418;
		//   }
		//   if ((bRam00000000014f0e15 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01425b48);
		//     bRam00000000014f0e15 = 1;
		//   }
		//   if (lVar9 == 0) {
		//     uVar8 = *(undefined8 *)PTR_DAT_0144d950;
		//     uVar4 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009e69c4(uVar4,*(undefined8 *)PTR_DAT_0144ecb8,uVar8,0);
		//     FUN_0051e99c(uVar4,0,*(undefined8 *)PTR_DAT_01452b48);
		//     auVar14 = FUN_00557724();
		//     uVar6 = FUN_006f7784(auVar14._0_8_,0);
		//     *(long *)(auVar14._0_8_ + 0x20) = auVar14._8_8_;
		//     return uVar6;
		//   }
		//   lVar11 = *(long *)(lVar5 + 0x10);
		//   *(int *)(lVar5 + 0x18) = *(int *)(lVar5 + 0x18) + 1;
		//   puVar1 = PTR_DAT_0144bfe0;
		//   if (lVar11 == 0) {
		//     lVar13 = 0;
		//   }
		//   else {
		//     do {
		//       lVar13 = lVar11;
		//       plVar12 = *(long **)(lVar5 + 0x20);
		//       plVar10 = *(long **)(lVar13 + 0x10);
		//       if (plVar12 == (long *)0x0) {
		//         if (plVar10 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar6 = (**(code **)(*plVar10 + 0x128))(plVar10,lVar9,*(undefined8 *)(*plVar10 + 0x130));
		//         if ((uVar6 & 1) != 0) goto code_r0x009fb8d0;
		//       }
		//       else {
		//         lVar11 = *plVar12;
		//         if ((ulong)*(ushort *)(lVar11 + 0x11e) != 0) {
		//           uVar6 = 0;
		//           puVar7 = (uint *)(*(long *)(lVar11 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar7 + -2) == *(long *)puVar1) {
		//               puVar3 = (undefined8 *)(lVar11 + (ulong)*puVar7 * 0x10 + 0x128);
		//               goto code_r0x009fb880;
		//             }
		//             uVar6 = uVar6 + 1;
		//             puVar7 = puVar7 + 4;
		//           } while (uVar6 < *(ushort *)(lVar11 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(plVar12,*(long *)puVar1,0);
		// code_r0x009fb880:
		//         uVar6 = (*(code *)*puVar3)(plVar12,plVar10,lVar9,puVar3[1]);
		//         if ((int)uVar6 == 0) {
		// code_r0x009fb8d0:
		//           *(undefined8 *)(lVar13 + 0x18) = uVar8;
		//           return uVar6;
		//         }
		//       }
		//       lVar11 = *(long *)(lVar13 + 0x20);
		//     } while (*(long *)(lVar13 + 0x20) != 0);
		//   }
		//   lVar11 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01432ae0);
		//   uVar6 = FUN_006f7784(lVar11,0);
		//   if (lVar11 == 0) {
		//     FUN_0051ea2c(0);
		//     lRam0000000000000010 = lVar9;
		//     uVar6 = FUN_0051ea2c(0);
		//   }
		//   else {
		//     *(long *)(lVar11 + 0x10) = lVar9;
		//   }
		//   plVar10 = (long *)(lVar5 + 0x10);
		//   if (lVar13 != 0) {
		//     plVar10 = (long *)(lVar13 + 0x20);
		//   }
		//   *(undefined8 *)(lVar11 + 0x18) = uVar8;
		//   *plVar10 = lVar11;
		//   *(int *)(lVar5 + 0x1c) = *(int *)(lVar5 + 0x1c) + 1;
		//   return uVar6;
		// }
	}

	// RVA: 0x9FAEB4
	public static void Load() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ShopData$$Load @ 0x9FAEB4
		// // void ShopData__Load (const MethodInfo* method);
		//
		// void FUN_009faeb4(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   uint *puVar4;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long *plVar5;
		//
		//   plVar5 = *(long **)(unaff_x20 + 0x18);
		//   if (plVar5 == (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x009faf24. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (**(code **)(*unaff_x19 + 0x148))();
		//     return;
		//   }
		//   lVar2 = *plVar5;
		//   if ((ulong)*(ushort *)(lVar2 + 0x11e) != 0) {
		//     uVar3 = 0;
		//     puVar4 = (uint *)(*(long *)(lVar2 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(puVar4 + -2) == *(long *)PTR_DAT_01423360) {
		//         puVar1 = (undefined8 *)(lVar2 + (ulong)*puVar4 * 0x10 + 0x128);
		//         goto code_r0x009faf34;
		//       }
		//       uVar3 = uVar3 + 1;
		//       puVar4 = puVar4 + 4;
		//     } while (uVar3 < *(ushort *)(lVar2 + 0x11e));
		//   }
		//   puVar1 = (undefined8 *)FUN_004ebb78(plVar5,*(long *)PTR_DAT_01423360,0);
		// code_r0x009faf34:
		//                     /* WARNING: Could not recover jumptable at 0x009faf4c. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)(plVar5);
		//   return;
		// }
	}

	// RVA: 0x9FFFFC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] ShopData$$.ctor @ 0x9FFFFC
		// // void ShopData___ctor (ShopData_o* __this, const MethodInfo* method);
		//
		// void FUN_009ffffc(void)
		//
		// {
		//   func_0x005fd748(&stack0x00000008);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume();
		// }
	}
}
