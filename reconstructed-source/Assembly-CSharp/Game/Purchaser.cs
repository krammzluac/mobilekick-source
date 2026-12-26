// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3966 | Namespace: (global) | Type: Purchaser
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public class Purchaser : MonoBehaviour, IStoreListener
{
	// Fields
	private static IStoreController m_StoreController; // 0x0
	private static IExtensionProvider m_StoreExtensionProvider; // 0x8
	public static Purchaser current; // 0x10
	public static string product_noads; // 0x18
	private bool _purchasing; // 0x18

	// Properties
	public static IStoreController store { get; }

	// Methods

	// RVA: 0x9FAC18
	public static IStoreController get_store() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$get_store @ 0x9FAC18
		// // UnityEngine_Purchasing_IStoreController_o* Purchaser__get_store (const MethodInfo* method);
		//
		// void FUN_009fac18(void)
		//
		// {
		//   undefined8 unaff_x19;
		//   undefined8 unaff_x20;
		//   long unaff_x21;
		//
		//   func_0x009ef610();
		//   *(undefined8 *)(unaff_x21 + 0x10) = unaff_x20;
		//   *(undefined8 *)(unaff_x21 + 0x18) = unaff_x19;
		//   return;
		// }
	}

	// RVA: 0x9FAC80
	public static void InitializePurchasing() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$InitializePurchasing @ 0x9FAC80
		// // void Purchaser__InitializePurchasing (const MethodInfo* method);
		//
		// ulong FUN_009fac80(ulong param_1,long param_2,long *param_3,long *param_4)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   undefined8 *puVar4;
		//   long lVar5;
		//   uint *puVar6;
		//   long *plVar7;
		//   long unaff_x22;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014579f8);
		//     *(undefined1 *)(unaff_x22 + 0xe09) = 1;
		//   }
		//   puVar1 = PTR_DAT_0144bc08;
		//   if (param_3 == param_4) {
		//     uVar3 = 1;
		//   }
		//   else {
		//     uVar3 = 0;
		//     if ((param_3 != (long *)0x0) && (param_4 != (long *)0x0)) {
		//       plVar7 = *(long **)(param_2 + 0x10);
		//       if (plVar7 == (long *)0x0) {
		//         plVar7 = (long *)FUN_0052cb94(param_3,*(undefined8 *)PTR_DAT_0144bc08);
		//         if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Could not recover jumptable at 0x009fadc0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//           uVar3 = (**(code **)(*param_3 + 0x128))(param_3,param_4,*(undefined8 *)(*param_3 + 0x130))
		//           ;
		//           return uVar3;
		//         }
		//         lVar5 = *plVar7;
		//         if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//           uVar3 = 0;
		//           puVar6 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar6 + -2) == *(long *)puVar1) {
		//               puVar4 = (undefined8 *)(lVar5 + (ulong)*puVar6 * 0x10 + 0x128);
		//               goto code_r0x009fadd0;
		//             }
		//             uVar3 = uVar3 + 1;
		//             puVar6 = puVar6 + 4;
		//           } while (uVar3 < *(ushort *)(lVar5 + 0x11e));
		//         }
		//         puVar4 = (undefined8 *)FUN_004ebb78(plVar7,*(long *)puVar1,0);
		// code_r0x009fadd0:
		//         iVar2 = (*(code *)*puVar4)(plVar7,param_4,puVar4[1]);
		//       }
		//       else {
		//         lVar5 = *plVar7;
		//         if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//           uVar3 = 0;
		//           puVar6 = (uint *)(*(long *)(lVar5 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_0144bfe0) {
		//               puVar4 = (undefined8 *)(lVar5 + (ulong)*puVar6 * 0x10 + 0x128);
		//               goto code_r0x009fad8c;
		//             }
		//             uVar3 = uVar3 + 1;
		//             puVar6 = puVar6 + 4;
		//           } while (uVar3 < *(ushort *)(lVar5 + 0x11e));
		//         }
		//         puVar4 = (undefined8 *)FUN_004ebb78(plVar7,*(long *)PTR_DAT_0144bfe0,0);
		// code_r0x009fad8c:
		//         iVar2 = (*(code *)*puVar4)(plVar7,param_3,param_4,puVar4[1]);
		//       }
		//       uVar3 = (ulong)(iVar2 == 0);
		//     }
		//   }
		//   return uVar3;
		// }
	}

	// RVA: 0x9FADAC
	public static bool IsInitialized() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$IsInitialized @ 0x9FADAC
		// // bool Purchaser__IsInitialized (const MethodInfo* method);
		//
		// void FUN_009fadac(long param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x009fadc0. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x128))();
		//   return;
		// }
	}

	// RVA: 0x9FAE48
	private void Awake() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$Awake @ 0x9FAE48
		// // void Purchaser__Awake (Purchaser_o* __this, const MethodInfo* method);
		//
		// void FUN_009fae48(undefined8 *param_1)
		//
		// {
		//   undefined8 *unaff_x19;
		//
		//   *param_1 = *unaff_x19;
		//                     /* WARNING: Subroutine does not return */
		//   __cxa_throw(param_1,&PTR__ZTVN10__cxxabiv117__class_type_infoE_16__0132a620,0);
		// }
	}

	// RVA: 0x9FAFE8
	private void Start() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$Start @ 0x9FAFE8
		// // void Purchaser__Start (Purchaser_o* __this, const MethodInfo* method);
		//
		// undefined8 FUN_009fafe8(long *param_1)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//
		//   lVar3 = *param_1;
		//   FUN_00514a48();
		//   if (lVar3 == 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_01450130 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01450130 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar1 = func_0x00b62104(0);
		//     uVar2 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_0144eb08);
		//     func_0x00a4d86c(uVar2,uVar1,0);
		//     FUN_00514a48();
		//     **(undefined8 **)(*unaff_x21 + 0xb8) = uVar2;
		//   }
		//   uVar1 = **(undefined8 **)(*unaff_x21 + 0xb8);
		//   FUN_00514a48();
		//   return uVar1;
		// }
	}

	// RVA: 0x9FB070
	public void OnInitialized(IStoreController controller, IExtensionProvider extensions) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$OnInitialized @ 0x9FB070
		// // void Purchaser__OnInitialized (Purchaser_o* __this, UnityEngine_Purchasing_IStoreController_o* controller, UnityEngine_Purchasing_IExtensionProvider_o* extensions, const MethodInfo* method);
		//
		// void FUN_009fb070(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9FB2BC
	public void OnInitializeFailed(InitializationFailureReason error) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$OnInitializeFailed @ 0x9FB2BC
		// // void Purchaser__OnInitializeFailed (Purchaser_o* __this, int32_t error, const MethodInfo* method);
		//
		// undefined8 FUN_009fb2bc(long param_1)
		//
		// {
		//   int iVar1;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   uint *puVar4;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long *unaff_x24;
		//
		//   do {
		//     if ((ulong)*(ushort *)(param_1 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar4 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar4 + -2) == *unaff_x24) {
		//           puVar2 = (undefined8 *)(param_1 + (ulong)*puVar4 * 0x10 + 0x128);
		//           goto code_r0x009fb30c;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar4 = puVar4 + 4;
		//       } while (uVar3 < *(ushort *)(param_1 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78(unaff_x22,*unaff_x24,0);
		// code_r0x009fb30c:
		//     iVar1 = (*(code *)*puVar2)(unaff_x22,unaff_x21);
		//     if (iVar1 == 0) {
		//       return *(undefined8 *)(unaff_x23 + 0x18);
		//     }
		//     do {
		//       unaff_x23 = *(long *)(unaff_x23 + 0x20);
		//       if (unaff_x23 == 0) {
		//         return 0;
		//       }
		//       unaff_x21 = *(long *)(unaff_x23 + 0x10);
		//     } while (unaff_x21 == 0);
		//     unaff_x22 = *(long **)(unaff_x20 + 0x20);
		//     if (unaff_x22 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *unaff_x22;
		//   } while( true );
		// }
	}

	// RVA: 0x9FB36C
	public void BuyNoAds() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$BuyNoAds @ 0x9FB36C
		// // void Purchaser__BuyNoAds (Purchaser_o* __this, const MethodInfo* method);
		//
		// void FUN_009fb36c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9FB734
	private void StartPurchasing() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$StartPurchasing @ 0x9FB734
		// // void Purchaser__StartPurchasing (Purchaser_o* __this, const MethodInfo* method);
		//
		// void FUN_009fb734(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   ulong in_x9;
		//   ulong in_x10;
		//   uint *puVar5;
		//   int *piVar6;
		//   uint *in_x11;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//
		// code_r0x009fb734:
		//   in_x10 = in_x10 + 1;
		//   in_x11 = in_x11 + 4;
		//   if (in_x10 < in_x9) goto code_r0x009fb728;
		// code_r0x009fb744:
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		//   do {
		//     uVar3 = (*(code *)*puVar2)();
		//     if ((uVar3 & 1) == 0) {
		//       *(undefined8 *)(unaff_x19 + 0x10) = 0;
		//       *(long **)(unaff_x19 + 0x18) = unaff_x21;
		//       return;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     puVar1 = PTR_DAT_014400f8;
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_014400f8) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto code_r0x009fb64c;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar3 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fb64c:
		//     (*(code *)*puVar2)();
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar6 + -2) == *(long *)puVar1) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar6 + 1) * 0x10 + 0x128);
		//           goto code_r0x009fb6c0;
		//         }
		//         uVar3 = uVar3 + 1;
		//         piVar6 = piVar6 + 4;
		//       } while (uVar3 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fb6c0:
		//     (*(code *)*puVar2)();
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*unaff_x21 + 0x238))();
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *unaff_x20;
		//     in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//     param_3 = *(long *)PTR_DAT_0144fe68;
		//     if (in_x9 == 0) goto code_r0x009fb744;
		//     in_x10 = 0;
		//     in_x11 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		// code_r0x009fb728:
		//     if (*(long *)(in_x11 + -2) != param_3) goto code_r0x009fb734;
		//     puVar2 = (undefined8 *)(param_1 + (ulong)*in_x11 * 0x10 + 0x128);
		//   } while( true );
		// }
	}

	// RVA: 0x9FB740
	private void EndPurchasing() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$EndPurchasing @ 0x9FB740
		// // void Purchaser__EndPurchasing (Purchaser_o* __this, const MethodInfo* method);
		//
		// void FUN_009fb740(long param_1,undefined8 param_2,long param_3)
		//
		// {
		//   undefined *puVar1;
		//   undefined1 in_CY;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   ulong in_x9;
		//   ulong in_x10;
		//   uint *puVar5;
		//   int *piVar6;
		//   uint *in_x11;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//
		// code_r0x009fb740:
		//   if (!(bool)in_CY) goto code_r0x009fb728;
		// code_r0x009fb744:
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		//   do {
		//     uVar3 = (*(code *)*puVar2)();
		//     if ((uVar3 & 1) == 0) {
		//       *(undefined8 *)(unaff_x19 + 0x10) = 0;
		//       *(long **)(unaff_x19 + 0x18) = unaff_x21;
		//       return;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     puVar1 = PTR_DAT_014400f8;
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar5 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar5 + -2) == *(long *)PTR_DAT_014400f8) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar5 * 0x10 + 0x128);
		//           goto code_r0x009fb64c;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar5 = puVar5 + 4;
		//       } while (uVar3 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fb64c:
		//     (*(code *)*puVar2)();
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar6 + -2) == *(long *)puVar1) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar6 + 1) * 0x10 + 0x128);
		//           goto code_r0x009fb6c0;
		//         }
		//         uVar3 = uVar3 + 1;
		//         piVar6 = piVar6 + 4;
		//       } while (uVar3 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fb6c0:
		//     (*(code *)*puVar2)();
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*unaff_x21 + 0x238))();
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     param_1 = *unaff_x20;
		//     in_x9 = (ulong)*(ushort *)(param_1 + 0x11e);
		//     param_3 = *(long *)PTR_DAT_0144fe68;
		//     if (in_x9 == 0) goto code_r0x009fb744;
		//     in_x10 = 0;
		//     in_x11 = (uint *)(*(long *)(param_1 + 0xb0) + 8);
		// code_r0x009fb728:
		//     if (*(long *)(in_x11 + -2) != param_3) {
		//       in_x10 = in_x10 + 1;
		//       in_CY = in_x9 <= in_x10;
		//       in_x11 = in_x11 + 4;
		//       goto code_r0x009fb740;
		//     }
		//     puVar2 = (undefined8 *)(param_1 + (ulong)*in_x11 * 0x10 + 0x128);
		//   } while( true );
		// }
	}

	// RVA: 0x9FB3DC
	private void BuyProduct(string productId) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$BuyProduct @ 0x9FB3DC
		// // void Purchaser__BuyProduct (Purchaser_o* __this, System_String_o* productId, const MethodInfo* method);
		//
		// void FUN_009fb3dc(long param_1,long param_2,undefined8 param_3)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   long *plVar3;
		//   undefined8 *puVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   uint *puVar9;
		//   undefined8 uVar10;
		//   long *plVar11;
		//   long lVar12;
		//   undefined1 auVar13 [16];
		//
		//   if ((bRam00000000014f0e0e & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014574b0);
		//     bRam00000000014f0e0e = 1;
		//   }
		//   plVar3 = *(long **)(param_1 + 0x18);
		//   if (plVar3 != (long *)0x0) {
		//     lVar6 = *plVar3;
		// code_r0x009fb418:
		//                     /* WARNING: Could not recover jumptable at 0x009fb438. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (**(code **)(lVar6 + 0x2a8))(plVar3,param_2,param_3,*(undefined8 *)(lVar6 + 0x2b0));
		//     return;
		//   }
		//   lVar6 = *(long *)(param_1 + 0x10);
		//   if (lVar6 == 0) {
		//     if (*(char *)(param_1 + 0x20) == '\0') {
		//       uVar5 = 0;
		//     }
		//     else {
		//       if (((*(byte *)(*(long *)PTR_DAT_01452d70 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01452d70 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar5 = func_0x00bde744(0);
		//     }
		//     lVar6 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01420db0);
		//     FUN_006f7784(lVar6,0);
		//     *(undefined8 *)(lVar6 + 0x20) = uVar5;
		//     *(long *)(param_1 + 0x10) = lVar6;
		//     if (lVar6 == 0) {
		//       FUN_0051ea2c(0);
		//     }
		//   }
		//   else if (7 < *(int *)(lVar6 + 0x1c)) {
		//     func_0x009fb508(param_1);
		//     plVar3 = *(long **)(param_1 + 0x18);
		//     if (plVar3 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar6 = *plVar3;
		//     goto code_r0x009fb418;
		//   }
		//   if ((bRam00000000014f0e15 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01425b48);
		//     bRam00000000014f0e15 = 1;
		//   }
		//   if (param_2 == 0) {
		//     uVar10 = *(undefined8 *)PTR_DAT_0144d950;
		//     uVar5 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01456220);
		//     func_0x009e69c4(uVar5,*(undefined8 *)PTR_DAT_0144ecb8,uVar10,0);
		//     FUN_0051e99c(uVar5,0,*(undefined8 *)PTR_DAT_01452b48);
		//     auVar13 = FUN_00557724();
		//     FUN_006f7784(auVar13._0_8_,0);
		//     *(long *)(auVar13._0_8_ + 0x20) = auVar13._8_8_;
		//     return;
		//   }
		//   lVar7 = *(long *)(lVar6 + 0x10);
		//   *(int *)(lVar6 + 0x18) = *(int *)(lVar6 + 0x18) + 1;
		//   puVar1 = PTR_DAT_0144bfe0;
		//   if (lVar7 == 0) {
		//     lVar12 = 0;
		//   }
		//   else {
		//     do {
		//       lVar12 = lVar7;
		//       plVar11 = *(long **)(lVar6 + 0x20);
		//       plVar3 = *(long **)(lVar12 + 0x10);
		//       if (plVar11 == (long *)0x0) {
		//         if (plVar3 == (long *)0x0) {
		//           FUN_0051ea2c(0);
		//         }
		//         uVar8 = (**(code **)(*plVar3 + 0x128))(plVar3,param_2,*(undefined8 *)(*plVar3 + 0x130));
		//         if ((uVar8 & 1) != 0) goto code_r0x009fb8d0;
		//       }
		//       else {
		//         lVar7 = *plVar11;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar8 = 0;
		//           puVar9 = (uint *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(puVar9 + -2) == *(long *)puVar1) {
		//               puVar4 = (undefined8 *)(lVar7 + (ulong)*puVar9 * 0x10 + 0x128);
		//               goto code_r0x009fb880;
		//             }
		//             uVar8 = uVar8 + 1;
		//             puVar9 = puVar9 + 4;
		//           } while (uVar8 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar4 = (undefined8 *)FUN_004ebb78(plVar11,*(long *)puVar1,0);
		// code_r0x009fb880:
		//         iVar2 = (*(code *)*puVar4)(plVar11,plVar3,param_2,puVar4[1]);
		//         if (iVar2 == 0) {
		// code_r0x009fb8d0:
		//           *(undefined8 *)(lVar12 + 0x18) = param_3;
		//           return;
		//         }
		//       }
		//       lVar7 = *(long *)(lVar12 + 0x20);
		//     } while (*(long *)(lVar12 + 0x20) != 0);
		//   }
		//   lVar7 = FUN_0052c8f8(*(undefined8 *)PTR_DAT_01432ae0);
		//   FUN_006f7784(lVar7,0);
		//   if (lVar7 == 0) {
		//     FUN_0051ea2c(0);
		//     lRam0000000000000010 = param_2;
		//     FUN_0051ea2c(0);
		//   }
		//   else {
		//     *(long *)(lVar7 + 0x10) = param_2;
		//   }
		//   plVar3 = (long *)(lVar6 + 0x10);
		//   if (lVar12 != 0) {
		//     plVar3 = (long *)(lVar12 + 0x20);
		//   }
		//   *(undefined8 *)(lVar7 + 0x18) = param_3;
		//   *plVar3 = lVar7;
		//   *(int *)(lVar6 + 0x1c) = *(int *)(lVar6 + 0x1c) + 1;
		//   return;
		// }
	}

	// RVA: 0x9FB748
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$ProcessPurchase @ 0x9FB748
		// // int32_t Purchaser__ProcessPurchase (Purchaser_o* __this, UnityEngine_Purchasing_PurchaseEventArgs_o* args, const MethodInfo* method);
		//
		// void FUN_009fb748(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 *puVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   int *piVar5;
		//   uint *puVar6;
		//   long unaff_x19;
		//   long *unaff_x20;
		//   long *unaff_x21;
		//
		// code_r0x009fb748:
		//   puVar2 = (undefined8 *)FUN_004ebb78();
		//   do {
		//     uVar3 = (*(code *)*puVar2)();
		//     if ((uVar3 & 1) == 0) {
		//       *(undefined8 *)(unaff_x19 + 0x10) = 0;
		//       *(long **)(unaff_x19 + 0x18) = unaff_x21;
		//       return;
		//     }
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     puVar1 = PTR_DAT_014400f8;
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(puVar6 + -2) == *(long *)PTR_DAT_014400f8) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//           goto code_r0x009fb64c;
		//         }
		//         uVar3 = uVar3 + 1;
		//         puVar6 = puVar6 + 4;
		//       } while (uVar3 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fb64c:
		//     (*(code *)*puVar2)();
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) != 0) {
		//       uVar3 = 0;
		//       piVar5 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
		//       do {
		//         if (*(long *)(piVar5 + -2) == *(long *)puVar1) {
		//           puVar2 = (undefined8 *)(lVar4 + (ulong)(*piVar5 + 1) * 0x10 + 0x128);
		//           goto code_r0x009fb6c0;
		//         }
		//         uVar3 = uVar3 + 1;
		//         piVar5 = piVar5 + 4;
		//       } while (uVar3 < *(ushort *)(lVar4 + 0x11e));
		//     }
		//     puVar2 = (undefined8 *)FUN_004ebb78();
		// code_r0x009fb6c0:
		//     (*(code *)*puVar2)();
		//     if (unaff_x21 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     (**(code **)(*unaff_x21 + 0x238))();
		//     if (unaff_x20 == (long *)0x0) {
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = *unaff_x20;
		//     if ((ulong)*(ushort *)(lVar4 + 0x11e) == 0) goto code_r0x009fb748;
		//     uVar3 = 0;
		//     puVar6 = (uint *)(*(long *)(lVar4 + 0xb0) + 8);
		//     while (*(long *)(puVar6 + -2) != *(long *)PTR_DAT_0144fe68) {
		//       uVar3 = uVar3 + 1;
		//       puVar6 = puVar6 + 4;
		//       if (*(ushort *)(lVar4 + 0x11e) <= uVar3) goto code_r0x009fb748;
		//     }
		//     puVar2 = (undefined8 *)(lVar4 + (ulong)*puVar6 * 0x10 + 0x128);
		//   } while( true );
		// }
	}

	// RVA: 0x9FB8D4
	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason) {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$OnPurchaseFailed @ 0x9FB8D4
		// // void Purchaser__OnPurchaseFailed (Purchaser_o* __this, UnityEngine_Purchasing_Product_o* product, int32_t failureReason, const MethodInfo* method);
		//
		// void FUN_009fb8d4(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x9FB974
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$.ctor @ 0x9FB974
		// // void Purchaser___ctor (Purchaser_o* __this, const MethodInfo* method);
		//
		// void FUN_009fb974(void)
		//
		// {
		//   undefined1 auVar1 [16];
		//
		//   FUN_0051e99c();
		//   auVar1 = FUN_00557724();
		//   FUN_006f7784(auVar1._0_8_,0);
		//   *(long *)(auVar1._0_8_ + 0x20) = auVar1._8_8_;
		//   return;
		// }
	}

	// RVA: 0x9FB97C
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Purchaser$$.cctor @ 0x9FB97C
		// // void Purchaser___cctor (const MethodInfo* method);
		//
		// void FUN_009fb97c(long param_1,undefined8 param_2)
		//
		// {
		//   FUN_006f7784(param_1,0);
		//   *(undefined8 *)(param_1 + 0x20) = param_2;
		//   return;
		// }
	}
}
