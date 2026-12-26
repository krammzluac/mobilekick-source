// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3861 | Namespace: (global) | Type: Trans
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class Trans
{
	// Methods

	// RVA: 0xA07F64
	public static void setX(GameObject obj, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$setX @ 0xA07F64
		// // void Trans__setX (UnityEngine_GameObject_o* obj, float value, bool append, const MethodInfo* method);
		//
		// void FUN_00a07f64(undefined8 param_1)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   FUN_0051e8a8();
		//   puVar1 = (undefined8 *)__cxa_allocate_exception(8);
		//   *puVar1 = param_1;
		//                     /* WARNING: Subroutine does not return */
		//   __cxa_throw(puVar1,&PTR__ZTVN10__cxxabiv117__class_type_infoE_16__0132a620,0);
		// }
	}

	// RVA: 0xA08018
	public static void setX(Transform transform, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$setX @ 0xA08018
		// // void Trans__setX (UnityEngine_Transform_o* transform, float value, bool append, const MethodInfo* method);
		//
		// ulong FUN_00a08018(void)
		//
		// {
		//   undefined4 uVar1;
		//   uint uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   ulong uVar7;
		//   undefined8 *puVar8;
		//   int unaff_w20;
		//   long unaff_x21;
		//   long lVar9;
		//   long *plVar10;
		//   undefined1 auVar11 [16];
		//   char acStack_54 [4];
		//   ulong uStack_50;
		//   long lStack_48;
		//   undefined1 *puStack_40;
		//   undefined *puStack_38;
		//   char acStack_24 [4];
		//   undefined8 uStack_20;
		//   undefined8 uStack_18;
		//
		//   uVar3 = FUN_004f3238(*(undefined4 *)PTR_DAT_01451078);
		//   *(undefined1 *)(unaff_x21 + 0xea2) = 1;
		//   if (-1 < unaff_w20) {
		//     return uVar3;
		//   }
		//   puVar8 = (undefined8 *)PTR_DAT_014594f0;
		//   if (unaff_w20 + 0xbU < 10) {
		//     puVar8 = *(undefined8 **)((long)(int)(unaff_w20 + 0xbU) * 8 + 0x13fe230);
		//   }
		//   uVar4 = func_0x00bd1804(*puVar8,*(undefined8 *)PTR_DAT_0142a8d8);
		//   uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01447ed0);
		//   func_0x009aba84(uVar5,uVar4,0);
		//   uVar3 = *(ulong *)PTR_DAT_01455438;
		//   FUN_0051e99c(uVar5,0);
		//   auVar11 = FUN_00557724();
		//   lStack_48 = auVar11._0_8_;
		//   uVar3 = uVar3 & 0xffffffff;
		//   uStack_20 = uVar5;
		//   uStack_18 = uVar4;
		//   if (lStack_48 == 0) {
		//     uVar4 = FUN_0051f758("stream");
		//     uVar7 = 0;
		//     FUN_0051e99c(uVar4,0);
		//     auVar11 = FUN_00557724();
		//     lVar6 = auVar11._0_8_;
		//     puStack_38 = &DAT_00a08154;
		//     uStack_50 = uVar3;
		//     puStack_40 = &stack0xfffffffffffffff0;
		//     if (lVar6 == 0) {
		//       uVar4 = FUN_0051f758("stream");
		//       uVar3 = 0;
		//       FUN_0051e99c(uVar4,0,0);
		//       auVar11 = FUN_00557724();
		//       lVar6 = auVar11._0_8_;
		//       if ((bRam00000000014f0e9f & 1) == 0) {
		//         FUN_004f3238(*(undefined4 *)PTR_DAT_01446478);
		//         bRam00000000014f0e9f = 1;
		//       }
		//       lVar9 = *(long *)(lVar6 + 0x30);
		//       if (lVar9 == 0) {
		//         lVar9 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,0x1000);
		//         *(long *)(lVar6 + 0x30) = lVar9;
		//         if (lVar9 == 0) {
		//           FUN_0051ea2c();
		//         }
		//       }
		//       if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar1 = FUN_00940f38(uVar3 & 0xffffffff,*(undefined4 *)(lVar9 + 0x18),0);
		//       plVar10 = *(long **)(lVar6 + 0x18);
		//       uVar4 = *(undefined8 *)(lVar6 + 0x30);
		//       if (plVar10 == (long *)0x0) {
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = (**(code **)(*plVar10 + 0x2d8))
		//                         (plVar10,uVar4,0,uVar1,*(undefined8 *)(*plVar10 + 0x2e0));
		//       if (0 < (int)uVar2) {
		//         uVar4 = *(undefined8 *)(lVar6 + 0x30);
		//         if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_0089181c(uVar4,0,auVar11._8_8_,uVar2,0);
		//       }
		//       return (ulong)uVar2;
		//     }
		//     acStack_54[0] = '\0';
		//     FUN_008923c0(lVar6,acStack_54,0);
		//     uVar3 = WriteZStream(*(undefined8 *)(lVar6 + 0x10),auVar11._8_8_,uVar7 & 0xffffffff);
		//     if (acStack_54[0] != '\0') {
		//       FUN_00892534(lVar6,0);
		//     }
		//     return uVar3 & 0xffffffff;
		//   }
		//   acStack_24[0] = '\0';
		//   FUN_008923c0(lStack_48,acStack_24,0);
		//   uVar3 = ReadZStream(*(undefined8 *)(lStack_48 + 0x10),auVar11._8_8_,uVar3);
		//   if (acStack_24[0] != '\0') {
		//     FUN_00892534(lStack_48,0);
		//   }
		//   return uVar3 & 0xffffffff;
		// }
	}

	// RVA: 0xA08094
	public static void setY(GameObject obj, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$setY @ 0xA08094
		// // void Trans__setY (UnityEngine_GameObject_o* obj, float value, bool append, const MethodInfo* method);
		//
		// int FUN_00a08094(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long *plVar8;
		//   undefined1 auVar9 [16];
		//   char acStack_54 [4];
		//   ulong uStack_50;
		//   long lStack_48;
		//   undefined1 *puStack_40;
		//   undefined *puStack_38;
		//   char acStack_24 [4];
		//   undefined8 uStack_20;
		//
		//   uVar3 = FUN_0052c8f8(param_1);
		//   func_0x009aba84();
		//   uVar5 = *(ulong *)PTR_DAT_01455438;
		//   FUN_0051e99c(uVar3,0);
		//   auVar9 = FUN_00557724();
		//   lVar4 = auVar9._0_8_;
		//   puStack_40 = &stack0xfffffffffffffff0;
		//   uVar5 = uVar5 & 0xffffffff;
		//   uStack_20 = uVar3;
		//   if (lVar4 != 0) {
		//     acStack_24[0] = '\0';
		//     FUN_008923c0(lVar4,acStack_24,0);
		//     iVar1 = ReadZStream(*(undefined8 *)(lVar4 + 0x10),auVar9._8_8_,uVar5);
		//     if (acStack_24[0] != '\0') {
		//       FUN_00892534(lVar4,0);
		//     }
		//     return iVar1;
		//   }
		//   uVar3 = FUN_0051f758("stream");
		//   uVar6 = 0;
		//   FUN_0051e99c(uVar3,0);
		//   auVar9 = FUN_00557724();
		//   lVar7 = auVar9._0_8_;
		//   puStack_38 = &DAT_00a08154;
		//   uStack_50 = uVar5;
		//   lStack_48 = lVar4;
		//   if (lVar7 != 0) {
		//     acStack_54[0] = '\0';
		//     FUN_008923c0(lVar7,acStack_54,0);
		//     iVar1 = WriteZStream(*(undefined8 *)(lVar7 + 0x10),auVar9._8_8_,uVar6 & 0xffffffff);
		//     if (acStack_54[0] != '\0') {
		//       FUN_00892534(lVar7,0);
		//     }
		//     return iVar1;
		//   }
		//   uVar3 = FUN_0051f758("stream");
		//   uVar5 = 0;
		//   FUN_0051e99c(uVar3,0,0);
		//   auVar9 = FUN_00557724();
		//   lVar4 = auVar9._0_8_;
		//   if ((bRam00000000014f0e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446478);
		//     bRam00000000014f0e9f = 1;
		//   }
		//   lVar7 = *(long *)(lVar4 + 0x30);
		//   if (lVar7 == 0) {
		//     lVar7 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,0x1000);
		//     *(long *)(lVar4 + 0x30) = lVar7;
		//     if (lVar7 == 0) {
		//       FUN_0051ea2c();
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00940f38(uVar5 & 0xffffffff,*(undefined4 *)(lVar7 + 0x18),0);
		//   plVar8 = *(long **)(lVar4 + 0x18);
		//   uVar3 = *(undefined8 *)(lVar4 + 0x30);
		//   if (plVar8 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = (**(code **)(*plVar8 + 0x2d8))(plVar8,uVar3,0,uVar2,*(undefined8 *)(*plVar8 + 0x2e0));
		//   if (0 < iVar1) {
		//     uVar3 = *(undefined8 *)(lVar4 + 0x30);
		//     if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0089181c(uVar3,0,auVar9._8_8_,iVar1,0);
		//   }
		//   return iVar1;
		// }
	}

	// RVA: 0xA08148
	public static void setY(Transform transform, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$setY @ 0xA08148
		// // void Trans__setY (UnityEngine_Transform_o* transform, float value, bool append, const MethodInfo* method);
		//
		// int FUN_00a08148(void)
		//
		// {
		//   int iVar1;
		//   undefined4 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long *plVar7;
		//   undefined1 auVar8 [16];
		//   char acStack_24 [4];
		//
		//   uVar5 = 0;
		//   FUN_0051e99c();
		//   auVar8 = FUN_00557724();
		//   lVar3 = auVar8._0_8_;
		//   if (lVar3 != 0) {
		//     acStack_24[0] = '\0';
		//     FUN_008923c0(lVar3,acStack_24,0);
		//     iVar1 = WriteZStream(*(undefined8 *)(lVar3 + 0x10),auVar8._8_8_,uVar5 & 0xffffffff);
		//     if (acStack_24[0] != '\0') {
		//       FUN_00892534(lVar3,0);
		//     }
		//     return iVar1;
		//   }
		//   uVar4 = FUN_0051f758("stream");
		//   uVar5 = 0;
		//   FUN_0051e99c(uVar4,0,0);
		//   auVar8 = FUN_00557724();
		//   lVar3 = auVar8._0_8_;
		//   if ((bRam00000000014f0e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446478);
		//     bRam00000000014f0e9f = 1;
		//   }
		//   lVar6 = *(long *)(lVar3 + 0x30);
		//   if (lVar6 == 0) {
		//     lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,0x1000);
		//     *(long *)(lVar3 + 0x30) = lVar6;
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar2 = FUN_00940f38(uVar5 & 0xffffffff,*(undefined4 *)(lVar6 + 0x18),0);
		//   plVar7 = *(long **)(lVar3 + 0x18);
		//   uVar4 = *(undefined8 *)(lVar3 + 0x30);
		//   if (plVar7 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar1 = (**(code **)(*plVar7 + 0x2d8))(plVar7,uVar4,0,uVar2,*(undefined8 *)(*plVar7 + 0x2e0));
		//   if (0 < iVar1) {
		//     uVar4 = *(undefined8 *)(lVar3 + 0x30);
		//     if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0089181c(uVar4,0,auVar8._8_8_,iVar1,0);
		//   }
		//   return iVar1;
		// }
	}

	// RVA: 0xA081C4
	public static void setZ(GameObject obj, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$setZ @ 0xA081C4
		// // void Trans__setZ (UnityEngine_GameObject_o* obj, float value, bool append, const MethodInfo* method);
		//
		// int FUN_00a081c4(void)
		//
		// {
		//   undefined4 uVar1;
		//   int iVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long *plVar7;
		//   undefined1 auVar8 [16];
		//
		//   uVar3 = FUN_0051f758("stream");
		//   uVar5 = 0;
		//   FUN_0051e99c(uVar3,0,0);
		//   auVar8 = FUN_00557724();
		//   lVar4 = auVar8._0_8_;
		//   if ((bRam00000000014f0e9f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01446478);
		//     bRam00000000014f0e9f = 1;
		//   }
		//   lVar6 = *(long *)(lVar4 + 0x30);
		//   if (lVar6 == 0) {
		//     lVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,0x1000);
		//     *(long *)(lVar4 + 0x30) = lVar6;
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c();
		//     }
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_01461608 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01461608 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar1 = FUN_00940f38(uVar5 & 0xffffffff,*(undefined4 *)(lVar6 + 0x18),0);
		//   plVar7 = *(long **)(lVar4 + 0x18);
		//   uVar3 = *(undefined8 *)(lVar4 + 0x30);
		//   if (plVar7 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = (**(code **)(*plVar7 + 0x2d8))(plVar7,uVar3,0,uVar1,*(undefined8 *)(*plVar7 + 0x2e0));
		//   if (0 < iVar2) {
		//     uVar3 = *(undefined8 *)(lVar4 + 0x30);
		//     if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0089181c(uVar3,0,auVar8._8_8_,iVar2,0);
		//   }
		//   return iVar2;
		// }
	}

	// RVA: 0xA08278
	public static void setZ(Transform transform, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$setZ @ 0xA08278
		// // void Trans__setZ (UnityEngine_Transform_o* transform, float value, bool append, const MethodInfo* method);
		//
		// int FUN_00a08278(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined4 uVar1;
		//   int iVar2;
		//   long unaff_x20;
		//   long *plVar3;
		//   undefined8 uVar4;
		//
		//   uVar1 = FUN_00940f38(param_1,param_2,0);
		//   plVar3 = *(long **)(unaff_x20 + 0x18);
		//   uVar4 = *(undefined8 *)(unaff_x20 + 0x30);
		//   if (plVar3 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   iVar2 = (**(code **)(*plVar3 + 0x2d8))(plVar3,uVar4,0,uVar1,*(undefined8 *)(*plVar3 + 0x2e0));
		//   if (0 < iVar2) {
		//     uVar4 = *(undefined8 *)(unaff_x20 + 0x30);
		//     if (((*(byte *)(*(long *)PTR_DAT_01427e90 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01427e90 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_0089181c(uVar4,0);
		//   }
		//   return iVar2;
		// }
	}

	// RVA: 0xA082F4
	public static void pitch(MonoBehaviour obj, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$pitch @ 0xA082F4
		// // void Trans__pitch (UnityEngine_MonoBehaviour_o* obj, float value, bool append, const MethodInfo* method);
		//
		// undefined4 FUN_00a082f4(void)
		//
		// {
		//   undefined4 unaff_w21;
		//
		//   FUN_0089181c();
		//   return unaff_w21;
		// }
	}

	// RVA: 0xA083A8
	public static void pitch(Transform transform, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$pitch @ 0xA083A8
		// // void Trans__pitch (UnityEngine_Transform_o* transform, float value, bool append, const MethodInfo* method);
		//
		// int FUN_00a083a8(void)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   int unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   long unaff_x22;
		//   undefined8 uVar3;
		//   long *plVar4;
		//   undefined8 uVar5;
		//   undefined8 *unaff_x25;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_0051ea2c();
		//     do {
		//       do {
		//         if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         iVar1 = FUN_00940f38(unaff_w19,*(undefined4 *)(unaff_x22 + 0x18),0);
		//         uVar5 = in_stack_00000008;
		//         lVar2 = *unaff_x27;
		//         uVar3 = *(undefined8 *)(unaff_x20 + 0x30);
		//         if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//           FUN_005013d0(lVar2);
		//         }
		//         FUN_008918a8(uVar5,uVar3,0,iVar1,0);
		//         plVar4 = *(long **)(unaff_x20 + 0x18);
		//         uVar5 = *(undefined8 *)(unaff_x20 + 0x30);
		//         if (plVar4 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         (**(code **)(*plVar4 + 0x2f8))(plVar4,uVar5,0,iVar1,*(undefined8 *)(*plVar4 + 0x300));
		//         lVar2 = FUN_0093f1e4(&stack0x00000008,0);
		//         FUN_0093f01c(&stack0x00000008,lVar2 + iVar1,0);
		//         unaff_w19 = unaff_w19 - iVar1;
		//         unaff_w21 = iVar1 + unaff_w21;
		//         if (unaff_w19 < 1) {
		//           return unaff_w21;
		//         }
		//         unaff_x22 = *(long *)(unaff_x20 + 0x30);
		//       } while (unaff_x22 != 0);
		//       unaff_x22 = FUN_005331c4(*unaff_x25,0x1000);
		//       *(long *)(unaff_x20 + 0x30) = unaff_x22;
		//     } while (unaff_x22 != 0);
		//   } while( true );
		// }
	}

	// RVA: 0xA08424
	public static void yaw(MonoBehaviour obj, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$yaw @ 0xA08424
		// // void Trans__yaw (UnityEngine_MonoBehaviour_o* obj, float value, bool append, const MethodInfo* method);
		//
		// int FUN_00a08424(undefined8 param_1)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   int unaff_w19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   int unaff_w22;
		//   undefined8 uVar3;
		//   long *unaff_x23;
		//   undefined8 unaff_x24;
		//   undefined8 *unaff_x25;
		//   long *unaff_x26;
		//   long *unaff_x27;
		//   undefined8 in_stack_00000008;
		//
		//   do {
		//     FUN_0051ea2c(param_1);
		//     do {
		//       (**(code **)(*unaff_x23 + 0x2f8))
		//                 (unaff_x23,unaff_x24,0,unaff_w22,*(undefined8 *)(*unaff_x23 + 0x300));
		//       lVar2 = FUN_0093f1e4(&stack0x00000008,0);
		//       FUN_0093f01c(&stack0x00000008,lVar2 + unaff_w22,0);
		//       unaff_w19 = unaff_w19 - unaff_w22;
		//       unaff_w21 = unaff_w22 + unaff_w21;
		//       if (unaff_w19 < 1) {
		//         return unaff_w21;
		//       }
		//       lVar2 = *(long *)(unaff_x20 + 0x30);
		//       if (lVar2 == 0) {
		//         lVar2 = FUN_005331c4(*unaff_x25,0x1000);
		//         *(long *)(unaff_x20 + 0x30) = lVar2;
		//         if (lVar2 == 0) {
		//           FUN_0051ea2c();
		//         }
		//       }
		//       if (((*(byte *)(*unaff_x26 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x26 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       unaff_w22 = FUN_00940f38(unaff_w19,*(undefined4 *)(lVar2 + 0x18),0);
		//       uVar1 = in_stack_00000008;
		//       lVar2 = *unaff_x27;
		//       uVar3 = *(undefined8 *)(unaff_x20 + 0x30);
		//       if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar2);
		//       }
		//       FUN_008918a8(uVar1,uVar3,0,unaff_w22,0);
		//       unaff_x23 = *(long **)(unaff_x20 + 0x18);
		//       unaff_x24 = *(undefined8 *)(unaff_x20 + 0x30);
		//     } while (unaff_x23 != (long *)0x0);
		//     param_1 = 0;
		//   } while( true );
		// }
	}

	// RVA: 0xA084D8
	public static void yaw(Transform transform, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$yaw @ 0xA084D8
		// // void Trans__yaw (UnityEngine_Transform_o* transform, float value, bool append, const MethodInfo* method);
		//
		// void FUN_00a084d8(undefined8 param_1,undefined8 param_2,uint param_3)
		//
		// {
		//   long unaff_x19;
		//
		//   if ((bRam00000000014f015f & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143fa58,0,param_3,0);
		//     bRam00000000014f015f = 1;
		//   }
		//   FUN_006f7784();
		//   *(undefined8 *)(unaff_x19 + 0x10) = 0;
		//   *(undefined4 *)(unaff_x19 + 0x18) = 4;
		//   *(char *)(unaff_x19 + 0x1c) = (char)(param_3 & 1);
		//   if ((param_3 & 1) == 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0144f198 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0144f198 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007d6594();
		//   }
		//   *(undefined1 *)(unaff_x19 + 0x1d) = 1;
		//   return;
		// }
	}

	// RVA: 0xA08554
	public static void roll(MonoBehaviour obj, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$roll @ 0xA08554
		// // void Trans__roll (UnityEngine_MonoBehaviour_o* obj, float value, bool append, const MethodInfo* method);
		//
		// void FUN_00a08554(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA08608
	public static void roll(Transform transform, float value, bool append = False) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$roll @ 0xA08608
		// // void Trans__roll (UnityEngine_Transform_o* transform, float value, bool append, const MethodInfo* method);
		//
		// void FUN_00a08608(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   long *unaff_x23;
		//   long unaff_x24;
		//
		//   uVar2 = FUN_00536400();
		//   FUN_0053647c();
		//   uVar3 = FUN_004e9ad8();
		//   if ((uVar2 & 1) == 0) {
		//     uVar1 = *(ushort *)(unaff_x24 + 0x48);
		//     if ((uVar3 & 1) == 0) {
		//       UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x23 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       lVar6 = FUN_0053647c();
		//       lVar7 = *unaff_x23;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == lVar6) {
		//             puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00a089f8;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//       }
		//       puVar5 = (undefined8 *)FUN_004ebb78();
		// code_r0x00a089f8:
		//       UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//     }
		//   }
		//   else {
		//     if ((uVar3 & 1) == 0) {
		//       uVar4 = *(undefined8 *)(*unaff_x23 + (ulong)*(ushort *)(unaff_x24 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar6 = *unaff_x23;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar8 + -2) == *(long *)(unaff_x24 + 0x18)) {
		//             lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x24 + 0x48)) * 0x10 + 0x128;
		//             goto code_r0x00a089bc;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar8 = piVar8 + 4;
		//         } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       lVar6 = FUN_004ebb78();
		// code_r0x00a089bc:
		//       uVar4 = *(undefined8 *)(lVar6 + 8);
		//     }
		//     puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//     UNRECOVERED_JUMPTABLE = (code *)*puVar5;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00a08928. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x9F718C
	public static Color MakeColor(int r, int g, int b, int a = 255) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$MakeColor @ 0x9F718C
		// // UnityEngine_Color_o Trans__MakeColor (int32_t r, int32_t g, int32_t b, int32_t a, const MethodInfo* method);
		//
		// void FUN_009f718c(void)
		//
		// {
		//   undefined8 uVar1;
		//
		//   uVar1 = FUN_004e15fc();
		//   func_0x005fd748(&stack0x00000018);
		//                     /* WARNING: Subroutine does not return */
		//   _Unwind_Resume(uVar1);
		// }
	}

	// RVA: 0x9F470C
	public static Color MakeColorOne(int value, int a = 255) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$MakeColorOne @ 0x9F470C
		// // UnityEngine_Color_o Trans__MakeColorOne (int32_t value, int32_t a, const MethodInfo* method);
		//
		// void FUN_009f470c(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x9f470c);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0xA08684
	public static Color MakeColor(int value) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$MakeColor @ 0xA08684
		// // UnityEngine_Color_o Trans__MakeColor (int32_t value, const MethodInfo* method);
		//
		// undefined4 FUN_00a08684(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long in_x9;
		//   ulong uVar7;
		//   int *piVar8;
		//   code *pcVar9;
		//   long *unaff_x23;
		//   ulong unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a08684:
		//   if ((ulong)*(ushort *)(in_x9 + 0x11e) != 0) {
		//     uVar7 = 0;
		//     piVar8 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == param_1) {
		//         puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar8 + (int)unaff_x25) * 0x10 + 0x128);
		//         goto code_r0x00a08750;
		//       }
		//       uVar7 = uVar7 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar7 < *(ushort *)(in_x9 + 0x11e));
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(unaff_x23,param_1,unaff_x25 & 0xffffffff);
		// code_r0x00a08750:
		//   uVar2 = (*(code *)*puVar3)(unaff_x23);
		// code_r0x00a0887c:
		//   do {
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x23 = *(long **)(lVar6 + 0x20);
		//       lVar1 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(lVar1 + 0x48) == -1) {
		//         FUN_005011d8(lVar1);
		//       }
		//       uVar7 = FUN_00536414(lVar1);
		//       if ((uVar7 & 1) != 0) break;
		//       if (*(char *)(lVar1 + 0x4a) != '\x03') goto code_r0x00a08860;
		// code_r0x00a08848:
		//       uVar2 = (*pcVar9)();
		//     }
		//     if ((*(short *)(lVar1 + 0x48) != -1) &&
		//        (((unaff_x23 == (long *)0x0 || ((*(byte *)(*unaff_x23 + 0x109) & 1) == 0)) &&
		//         (*(long *)(in_stack_00000008 + 0x18) != 0)))) {
		//       if (unaff_x23 == (long *)0x0) goto code_r0x00a08848;
		//       if ((*(byte *)(*unaff_x23 + 0x109) & 1) != 0) goto code_r0x00a0887c;
		//       uVar7 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar7 & 1) == 0) {
		//         unaff_x25 = (ulong)*(ushort *)(lVar1 + 0x48);
		//         if ((uVar5 & 1) != 0) break;
		//         pcVar9 = *(code **)(*unaff_x23 + unaff_x25 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x23 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x23;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar7 = 0;
		//             piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar1 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//                 goto code_r0x00a08710;
		//               }
		//               uVar7 = uVar7 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar7 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78(unaff_x23);
		// code_r0x00a08710:
		//           uVar4 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar1);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar2 = (*pcVar9)(unaff_x23);
		//       goto code_r0x00a0887c;
		//     }
		// code_r0x00a08860:
		//     uVar2 = (*pcVar9)(unaff_x23);
		//   } while( true );
		//   param_1 = FUN_0053647c(lVar1);
		//   in_x9 = *unaff_x23;
		//   goto code_r0x00a08684;
		// }
	}

	// RVA: 0xA0878C
	public static Transform GetChild(Transform pranet, int index) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$GetChild @ 0xA0878C
		// // UnityEngine_Transform_o* Trans__GetChild (UnityEngine_Transform_o* pranet, int32_t index, const MethodInfo* method);
		//
		// undefined4 FUN_00a0878c(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   code *unaff_x22;
		//   long *unaff_x23;
		//   long unaff_x24;
		//   undefined4 unaff_w25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		//   do {
		//     FUN_005011d8(param_1);
		//     param_1 = unaff_x24;
		//     do {
		//       uVar4 = FUN_00536414(param_1);
		//       if ((uVar4 & 1) == 0) {
		//         if (*(char *)(param_1 + 0x4a) == '\x03') {
		// code_r0x00a08848:
		//           unaff_w25 = (*unaff_x22)();
		//           goto code_r0x00a0887c;
		//         }
		// code_r0x00a08860:
		//         unaff_w25 = (*unaff_x22)(unaff_x23);
		//       }
		//       else {
		//         if ((*(short *)(param_1 + 0x48) == -1) ||
		//            (((unaff_x23 != (long *)0x0 && ((*(byte *)(*unaff_x23 + 0x109) & 1) != 0)) ||
		//             (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto code_r0x00a08860;
		//         if (unaff_x23 == (long *)0x0) goto code_r0x00a08848;
		//         if ((*(byte *)(*unaff_x23 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(param_1);
		//           FUN_0053647c(param_1);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(param_1 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(param_1);
		//               lVar7 = *unaff_x23;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00a08750;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78(unaff_x23,lVar6,(ulong)uVar1);
		// code_r0x00a08750:
		//               unaff_w25 = (*(code *)*puVar3)(unaff_x23);
		//               goto code_r0x00a0887c;
		//             }
		//             pcVar8 = *(code **)(*unaff_x23 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x23 + (ulong)*(ushort *)(param_1 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x23;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(param_1 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(param_1 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a08710;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78(unaff_x23);
		// code_r0x00a08710:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,param_1);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           unaff_w25 = (*pcVar8)(unaff_x23);
		//         }
		//       }
		// code_r0x00a0887c:
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return unaff_w25;
		//       }
		//       lVar6 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x23 = *(long **)(lVar6 + 0x20);
		//       param_1 = *(long *)(lVar6 + 0x28);
		//       unaff_x22 = *(code **)(lVar6 + 0x10);
		//       unaff_x24 = param_1;
		//     } while (*(short *)(param_1 + 0x48) != -1);
		//   } while( true );
		// }
	}

	// RVA: 0xA08838
	public static Transform GetChild(GameObject pranet, int index) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$GetChild @ 0xA08838
		// // UnityEngine_Transform_o* Trans__GetChild (UnityEngine_GameObject_o* pranet, int32_t index, const MethodInfo* method);
		//
		// undefined4 FUN_00a08838(long param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   long lVar8;
		//   code *pcVar9;
		//   int *piVar10;
		//   long *unaff_x23;
		//   long unaff_x24;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a08710:
		//   uVar3 = *(undefined8 *)(param_1 + 8);
		// code_r0x00a08714:
		//   puVar4 = (undefined8 *)FUN_00501104(uVar3,unaff_x24);
		//   pcVar9 = (code *)*puVar4;
		//   do {
		//     uVar2 = (*pcVar9)(unaff_x23);
		// code_r0x00a0887c:
		//     while( true ) {
		//       unaff_x28 = unaff_x28 + 1;
		//       if (unaff_x28 == unaff_x27) {
		//         return uVar2;
		//       }
		//       lVar7 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//       unaff_x23 = *(long **)(lVar7 + 0x20);
		//       unaff_x24 = *(long *)(lVar7 + 0x28);
		//       pcVar9 = *(code **)(lVar7 + 0x10);
		//       if (*(short *)(unaff_x24 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x24);
		//       }
		//       uVar5 = FUN_00536414(unaff_x24);
		//       if ((uVar5 & 1) != 0) break;
		//       if (*(char *)(unaff_x24 + 0x4a) != '\x03') goto code_r0x00a08860;
		// code_r0x00a08848:
		//       uVar2 = (*pcVar9)();
		//     }
		//     if ((*(short *)(unaff_x24 + 0x48) == -1) ||
		//        (((unaff_x23 != (long *)0x0 && ((*(byte *)(*unaff_x23 + 0x109) & 1) != 0)) ||
		//         (*(long *)(in_stack_00000008 + 0x18) == 0)))) {
		// code_r0x00a08860:
		//       uVar2 = (*pcVar9)(unaff_x23);
		//       goto code_r0x00a0887c;
		//     }
		//     if (unaff_x23 == (long *)0x0) goto code_r0x00a08848;
		//     if ((*(byte *)(*unaff_x23 + 0x109) & 1) != 0) goto code_r0x00a0887c;
		//     uVar5 = FUN_00536400(unaff_x24);
		//     FUN_0053647c(unaff_x24);
		//     uVar6 = FUN_004e9ad8();
		//     if ((uVar5 & 1) != 0) {
		//       if ((uVar6 & 1) == 0) {
		//         uVar3 = *(undefined8 *)(*unaff_x23 + (ulong)*(ushort *)(unaff_x24 + 0x48) * 0x10 + 0x130);
		//         goto code_r0x00a08714;
		//       }
		//       lVar7 = *unaff_x23;
		//       if ((ulong)*(ushort *)(lVar7 + 0x11e) == 0) goto code_r0x00a08830;
		//       uVar5 = 0;
		//       piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//       break;
		//     }
		//     uVar1 = *(ushort *)(unaff_x24 + 0x48);
		//     if ((uVar6 & 1) != 0) {
		//       lVar7 = FUN_0053647c(unaff_x24);
		//       lVar8 = *unaff_x23;
		//       if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//         uVar5 = 0;
		//         piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar10 + -2) == lVar7) {
		//             puVar4 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//             goto code_r0x00a08750;
		//           }
		//           uVar5 = uVar5 + 1;
		//           piVar10 = piVar10 + 4;
		//         } while (uVar5 < *(ushort *)(lVar8 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78(unaff_x23,lVar7,(ulong)uVar1);
		// code_r0x00a08750:
		//       uVar2 = (*(code *)*puVar4)(unaff_x23);
		//       goto code_r0x00a0887c;
		//     }
		//     pcVar9 = *(code **)(*unaff_x23 + (ulong)uVar1 * 0x10 + 0x128);
		//   } while( true );
		//   while( true ) {
		//     uVar5 = uVar5 + 1;
		//     piVar10 = piVar10 + 4;
		//     if (*(ushort *)(lVar7 + 0x11e) <= uVar5) break;
		//     if (*(long *)(piVar10 + -2) == *(long *)(unaff_x24 + 0x18)) {
		//       param_1 = lVar7 + (ulong)(*piVar10 + (uint)*(ushort *)(unaff_x24 + 0x48)) * 0x10 + 0x128;
		//       goto code_r0x00a08710;
		//     }
		//   }
		// code_r0x00a08830:
		//   param_1 = FUN_004ebb78(unaff_x23);
		//   goto code_r0x00a08710;
		// }
	}

	// RVA: 0xA08870
	public static Transform GetChild(MonoBehaviour pranet, string childName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$GetChild @ 0xA08870
		// // UnityEngine_Transform_o* Trans__GetChild (UnityEngine_MonoBehaviour_o* pranet, System_String_o* childName, const MethodInfo* method);
		//
		// undefined4 FUN_00a08870(long *param_1)
		//
		// {
		//   ushort uVar1;
		//   undefined4 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   code *pcVar9;
		//   int *piVar10;
		//   code *unaff_x22;
		//   long unaff_x26;
		//   long unaff_x27;
		//   long unaff_x28;
		//   long in_stack_00000008;
		//
		// code_r0x00a08870:
		//   uVar2 = (*unaff_x22)(param_1);
		// code_r0x00a0887c:
		//   do {
		//     unaff_x28 = unaff_x28 + 1;
		//     if (unaff_x28 == unaff_x27) {
		//       return uVar2;
		//     }
		//     lVar8 = *(long *)(unaff_x26 + unaff_x28 * 8 + 0x20);
		//     param_1 = *(long **)(lVar8 + 0x20);
		//     lVar3 = *(long *)(lVar8 + 0x28);
		//     unaff_x22 = *(code **)(lVar8 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) != '\x03') goto code_r0x00a08870;
		//     }
		//     else {
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((param_1 != (long *)0x0 && ((*(byte *)(*param_1 + 0x109) & 1) != 0)) ||
		//           (*(long *)(in_stack_00000008 + 0x18) == 0)))) goto code_r0x00a08870;
		//       if (param_1 != (long *)0x0) {
		//         if ((*(byte *)(*param_1 + 0x109) & 1) == 0) {
		//           uVar6 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar7 = FUN_004e9ad8();
		//           if ((uVar6 & 1) == 0) {
		//             uVar1 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar7 & 1) != 0) {
		//               lVar3 = FUN_0053647c(lVar3);
		//               lVar8 = *param_1;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar3) {
		//                     puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto code_r0x00a08750;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar5 = (undefined8 *)FUN_004ebb78(param_1,lVar3,(ulong)uVar1);
		// code_r0x00a08750:
		//               uVar2 = (*(code *)*puVar5)(param_1);
		//               goto code_r0x00a0887c;
		//             }
		//             pcVar9 = *(code **)(*param_1 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar7 & 1) == 0) {
		//               uVar4 = *(undefined8 *)(*param_1 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar8 = *param_1;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar8 = lVar8 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto code_r0x00a08710;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               lVar8 = FUN_004ebb78(param_1);
		// code_r0x00a08710:
		//               uVar4 = *(undefined8 *)(lVar8 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//             pcVar9 = (code *)*puVar5;
		//           }
		//           uVar2 = (*pcVar9)(param_1);
		//         }
		//         goto code_r0x00a0887c;
		//       }
		//     }
		//     uVar2 = (*unaff_x22)();
		//   } while( true );
		// }
	}

	// RVA: 0xA088A8
	public static Transform GetChild(Transform pranet, string childName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$GetChild @ 0xA088A8
		// // UnityEngine_Transform_o* Trans__GetChild (UnityEngine_Transform_o* pranet, System_String_o* childName, const MethodInfo* method);
		//
		// void FUN_00a088a8(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0xA08990
	public static Transform GetChild(GameObject pranet, string childName) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$GetChild @ 0xA08990
		// // UnityEngine_Transform_o* Trans__GetChild (UnityEngine_GameObject_o* pranet, System_String_o* childName, const MethodInfo* method);
		//
		// void FUN_00a08990(long param_1)
		//
		// {
		//   undefined8 *puVar1;
		//   long in_x9;
		//
		//   puVar1 = (undefined8 *)FUN_00501104(*(undefined8 *)(param_1 + in_x9 * 0x10 + 0x130));
		//                     /* WARNING: Could not recover jumptable at 0x00a08928. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xA089C8
	public static MonoBehaviour[] Sort(MonoBehaviour[] objects, Vector3 refCoord) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$Sort @ 0xA089C8
		// // UnityEngine_MonoBehaviour_array* Trans__Sort (UnityEngine_MonoBehaviour_array* objects, UnityEngine_Vector3_o refCoord, const MethodInfo* method);
		//
		// void FUN_00a089c8(undefined8 *param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x00a08928. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*param_1)();
		//   return;
		// }
	}

	// RVA: 0xA08C88
	public static MonoBehaviour[] Sort(MonoBehaviour[] objects, Vector2 refCoord) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$Sort @ 0xA08C88
		// // UnityEngine_MonoBehaviour_array* Trans__Sort (UnityEngine_MonoBehaviour_array* objects, UnityEngine_Vector2_o refCoord, const MethodInfo* method);
		//
		// long FUN_00a08c88(void)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long *plVar5;
		//   ulong uVar6;
		//   ulong in_x3;
		//   long in_x4;
		//   long in_x5;
		//   undefined1 auVar7 [16];
		//
		//   if ((bRam00000000014f0ea9 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01426d70);
		//     bRam00000000014f0ea9 = 1;
		//   }
		//   uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar3,*(undefined8 *)PTR_DAT_014420f0,0);
		//   FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01457230);
		//   FUN_00557724();
		//   if ((bRam00000000014f0eaa & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01430ae8);
		//     bRam00000000014f0eaa = 1;
		//   }
		//   uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar3,*(undefined8 *)PTR_DAT_014420f0,0);
		//   FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01455f88);
		//   lVar4 = FUN_00557724();
		//   plVar5 = *(long **)(lVar4 + 0x28);
		//   if (plVar5 != (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x00a08d84. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     lVar4 = (**(code **)(*plVar5 + 0x238))(plVar5,*(undefined8 *)(*plVar5 + 0x240));
		//     return lVar4;
		//   }
		//   lVar4 = func_0x00a091e4();
		//   if (*(long *)(lVar4 + 0x28) != 0) {
		//     return lVar4;
		//   }
		//   func_0x00a091e4();
		//   if ((bRam00000000014f0eab & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01426ca8);
		//     bRam00000000014f0eab = 1;
		//   }
		//   uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar3,*(undefined8 *)PTR_DAT_014420f0,0);
		//   FUN_0051e99c(uVar3,0,*(undefined8 *)PTR_DAT_01447de0);
		//   FUN_00557724();
		//   if ((bRam00000000014f0eac & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0142fd40);
		//     bRam00000000014f0eac = 1;
		//   }
		//   uVar3 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0143d580);
		//   FUN_0093b0a4(uVar3,*(undefined8 *)PTR_DAT_014420f0,0);
		//   uVar6 = *(ulong *)PTR_DAT_01434530;
		//   FUN_0051e99c(uVar3,0,uVar6);
		//   lVar4 = FUN_00557724();
		//   plVar5 = *(long **)(lVar4 + 0x28);
		//   if (plVar5 != (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x00a08ea8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     lVar4 = (**(code **)(*plVar5 + 0x2e8))(plVar5,*(undefined8 *)(*plVar5 + 0x2f0));
		//     return lVar4;
		//   }
		//   auVar7 = func_0x00a091e4();
		//   if ((bRam00000000014f0ead & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0143ff50);
		//     bRam00000000014f0ead = 1;
		//   }
		//   if (((*(byte *)(*(long *)PTR_DAT_014312f8 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_014312f8 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar3 = func_0x00b83440(0);
		//   lVar4 = *auVar7._0_8_;
		//   lVar4 = (**(code **)(lVar4 + 0x278))
		//                     (auVar7._0_8_,auVar7._8_8_,uVar6 & 0xffffffff,in_x3 & 0xffffffff,uVar3,
		//                      *(undefined8 *)(lVar4 + 0x280));
		//   if ((bRam00000000014f0403 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01457778,in_x4,in_x5,0);
		//     bRam00000000014f0403 = 1;
		//   }
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = func_0x00b9145c(lVar4,0);
		//   if ((uVar6 & 1) == 0) {
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = func_0x00b916b8(lVar4,0);
		//     lVar1 = lVar4;
		//     if (lVar2 != in_x5) {
		//       lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01442b50);
		//       FUN_006f7784(lVar1,0);
		//       *(long *)(lVar1 + 0x10) = lVar4;
		//       *(long *)(lVar1 + 0x18) = in_x5;
		//       *(undefined1 *)(lVar1 + 0x20) = 0;
		//     }
		//     if (in_x4 != 0) {
		//       FUN_008f35c4(lVar4,in_x4,lVar1);
		//     }
		//   }
		//   else {
		//     lVar1 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01442b50);
		//     FUN_006f7784(lVar1,0);
		//     *(long *)(lVar1 + 0x10) = lVar4;
		//     *(long *)(lVar1 + 0x18) = in_x5;
		//     *(undefined1 *)(lVar1 + 0x20) = 1;
		//     if (in_x4 != 0) {
		//       func_0x009ee0bc(in_x4,lVar1,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0xA08F7C
	public static bool RaycastCollider(Ray ray, Collider collider, float maxDistance, out Vector3 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$RaycastCollider @ 0xA08F7C
		// // bool Trans__RaycastCollider (UnityEngine_Ray_o ray, UnityEngine_Collider_o* collider, float maxDistance, UnityEngine_Vector3_o* point, const MethodInfo* method);
		//
		// void FUN_00a08f7c(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   undefined8 uStack_28;
		//
		//   if ((bRam00000000014f0eae & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01452238);
		//     bRam00000000014f0eae = 1;
		//   }
		//   lVar2 = *(long *)PTR_DAT_01425980;
		//   if ((bRam00000000014f0126 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01426458);
		//     bRam00000000014f0126 = 1;
		//   }
		//   uStack_28 = 0;
		//   lVar1 = FUN_0052cb94(param_2,*(undefined8 *)PTR_DAT_01442b50);
		//   if (lVar1 != 0) {
		//     param_2 = *(undefined8 *)(lVar1 + 0x10);
		//   }
		//   lVar1 = **(long **)(lVar2 + 0x30);
		//   if ((*(byte *)(lVar1 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar1);
		//   }
		//   lVar1 = FUN_0052cb94(param_2,lVar1);
		//   if (lVar1 == 0) {
		//     FUN_00933a3c();
		//     FUN_0051ea2c(0);
		//   }
		//   uStack_28 = (*(code *)**(undefined8 **)(*(long *)(lVar2 + 0x30) + 8))(lVar1);
		//   func_0x00ce6d64(&uStack_28,*(undefined8 *)(*(long *)(lVar2 + 0x30) + 0x10));
		//   return;
		// }
	}

	// RVA: 0xA09080
	public static bool RaycastPlane(Ray ray, Vector3 planePosition, Vector3 planeUp, float maxDistance, out Vector3 point) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Trans$$RaycastPlane @ 0xA09080
		// // bool Trans__RaycastPlane (UnityEngine_Ray_o ray, UnityEngine_Vector3_o planePosition, UnityEngine_Vector3_o planeUp, float maxDistance, UnityEngine_Vector3_o* point, const MethodInfo* method);
		//
		// long FUN_00a09080(long param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5,undefined8 param_6)
		//
		// {
		//   ulong uVar1;
		//   long lVar2;
		//   long lVar3;
		//   long lVar4;
		//   code *in_x9;
		//   long unaff_x19;
		//   long unaff_x20;
		//   undefined4 unaff_w21;
		//   undefined4 unaff_w22;
		//
		//   lVar4 = (*in_x9)(param_2,param_3,unaff_w22,unaff_w21,param_6,*(undefined8 *)(param_1 + 0x2b0));
		//   if ((bRam00000000014f0403 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01457778);
		//     bRam00000000014f0403 = 1;
		//   }
		//   if (lVar4 == 0) {
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = func_0x00b9145c(lVar4,0);
		//   if ((uVar1 & 1) == 0) {
		//     if (lVar4 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar3 = func_0x00b916b8(lVar4,0);
		//     lVar2 = lVar4;
		//     if (lVar3 != unaff_x19) {
		//       lVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01442b50);
		//       FUN_006f7784(lVar2,0);
		//       *(long *)(lVar2 + 0x10) = lVar4;
		//       *(long *)(lVar2 + 0x18) = unaff_x19;
		//       *(undefined1 *)(lVar2 + 0x20) = 0;
		//     }
		//     if (unaff_x20 != 0) {
		//       FUN_008f35c4(lVar4);
		//     }
		//   }
		//   else {
		//     lVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01442b50);
		//     FUN_006f7784(lVar2,0);
		//     *(long *)(lVar2 + 0x10) = lVar4;
		//     *(long *)(lVar2 + 0x18) = unaff_x19;
		//     *(undefined1 *)(lVar2 + 0x20) = 1;
		//     if (unaff_x20 != 0) {
		//       func_0x009ee0bc();
		//     }
		//   }
		//   return lVar2;
		// }
	}
}
