// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp-firstpass.dll | TypeDefIndex: 4251 | Namespace: UnityEngine.Purchasing | Type: CodelessIAPStoreListener
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace UnityEngine.Purchasing
{
public class CodelessIAPStoreListener : IStoreListener
{
	// Fields
	private static CodelessIAPStoreListener instance; // 0x0
	private List<IAPButton> activeButtons; // 0x10
	private List<IAPListener> activeListeners; // 0x18
	private static bool unityPurchasingInitialized; // 0x8
	protected IStoreController controller; // 0x20
	protected IExtensionProvider extensions; // 0x28
	protected ProductCatalog catalog; // 0x30
	public static bool initializationComplete; // 0x9

	// Properties
	public static CodelessIAPStoreListener Instance { get; }
	public IStoreController StoreController { get; }
	public IExtensionProvider ExtensionProvider { get; }

	// Methods

	[RuntimeInitializeOnLoadMethodAttribute]
	// RVA: 0xDDA4B0
	private static void InitializeCodelessPurchasingOnLoad() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$InitializeCodelessPurchasingOnLoad @ 0xDDA4B0
		// // private static void InitializeCodelessPurchasingOnLoad() { }
		//
		// undefined4 FUN_00dda4b0(void)
		//
		// {
		//   ushort uVar1;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   byte in_w8;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined4 unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//
		// code_r0x00dda4b0:
		//   if ((in_w8 & 1) == 0) {
		//     uVar4 = FUN_00536400(unaff_x21);
		//     FUN_0053647c(unaff_x21);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//       if ((uVar5 & 1) != 0) {
		//         lVar6 = FUN_0053647c(unaff_x21);
		//         lVar7 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00dda430;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar6,(ulong)uVar1);
		// LAB_00dda430:
		//         unaff_w23 = (*(code *)*puVar3)(unaff_x22);
		//         goto LAB_00dda5e0;
		//       }
		//       pcVar8 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x22;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00dda3f8;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(unaff_x22);
		// LAB_00dda3f8:
		//         uVar2 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//       pcVar8 = (code *)*puVar3;
		//     }
		//     unaff_w23 = (*pcVar8)(unaff_x22);
		//   }
		// LAB_00dda5e0:
		//   while( true ) {
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x26 == unaff_x25) {
		//       return unaff_w23;
		//     }
		//     lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//     unaff_x22 = *(long **)(lVar6 + 0x20);
		//     unaff_x21 = *(long *)(lVar6 + 0x28);
		//     pcVar8 = *(code **)(lVar6 + 0x10);
		//     if (*(short *)(unaff_x21 + 0x48) == -1) {
		//       FUN_005011d8(unaff_x21);
		//     }
		//     uVar4 = FUN_00536414(unaff_x21);
		//     if ((uVar4 & 1) != 0) break;
		//     if (*(char *)(unaff_x21 + 0x4a) == '\x01') goto LAB_00dda5d0;
		// LAB_00dda524:
		//     unaff_w23 = (*pcVar8)(unaff_x22);
		//   }
		//   if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		//     if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//        (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//         (*(long *)(unaff_x20 + 0x18) == 0)))) goto LAB_00dda524;
		//     if (unaff_x22 != (long *)0x0) goto code_r0x00dda4a8;
		//   }
		//   else if (((*(ushort *)(unaff_x21 + 0x48) != unaff_w27) &&
		//            ((unaff_x22 == (long *)0x0 || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)))) &&
		//           (*(long *)(unaff_x20 + 0x18) != 0)) {
		//     if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//       uVar4 = FUN_00536400(unaff_x21);
		//       FUN_0053647c(unaff_x21);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//         if ((uVar5 & 1) != 0) {
		//           lVar6 = FUN_0053647c(unaff_x21);
		//           lVar7 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar6) {
		//                 puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                 goto LAB_00dda3d8;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_00dda3d8:
		//           unaff_w23 = (*(code *)*puVar3)();
		//           goto LAB_00dda5e0;
		//         }
		//         pcVar8 = *(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto LAB_00dda3a4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78();
		// LAB_00dda3a4:
		//           uVar2 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//         pcVar8 = (code *)*puVar3;
		//       }
		//       unaff_w23 = (*pcVar8)();
		//     }
		//     goto LAB_00dda5e0;
		//   }
		// LAB_00dda5d0:
		//   unaff_w23 = (*pcVar8)();
		//   goto LAB_00dda5e0;
		// code_r0x00dda4a8:
		//   in_w8 = *(byte *)(*unaff_x22 + 0x109);
		//   goto code_r0x00dda4b0;
		// }
	}

	// RVA: 0xDDA5EC
	private static void InitializePurchasing() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$InitializePurchasing @ 0xDDA5EC
		// // private static void InitializePurchasing() { }
		//
		// undefined4 thunk_FUN_00dda6c8(void)
		//
		// {
		//   undefined4 unaff_w23;
		//
		//   return unaff_w23;
		// }
	}

	// RVA: 0xDDB228
	private void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$.ctor @ 0xDDB228
		// // private void .ctor() { }
		//
		// void FUN_00ddb228(void)
		//
		// {
		//   undefined8 *puVar1;
		//   long *unaff_x20;
		//   long unaff_x21;
		//
		//   puVar1 = (undefined8 *)
		//            FUN_00501104(*(undefined8 *)
		//                          (*unaff_x20 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130));
		//                     /* WARNING: Could not recover jumptable at 0x00ddb1c8. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xDDB2D0
	public static CodelessIAPStoreListener get_Instance() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$get_Instance @ 0xDDB2D0
		// // public static CodelessIAPStoreListener get_Instance() { }
		//
		// void FUN_00ddb2d0(void)
		//
		// {
		//   long unaff_x22;
		//
		//   FUN_004f3238(*(undefined4 *)PTR_DAT_0145ee40);
		//   *(undefined1 *)(unaff_x22 + 0xa77) = 1;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_0142edc8,&stack0x0000001c);
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0xDDA53C
	private static void CreateCodelessIAPStoreListenerInstance() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$CreateCodelessIAPStoreListenerInstance @ 0xDDA53C
		// // private static void CreateCodelessIAPStoreListenerInstance() { }
		//
		// undefined4 FUN_00dda53c(void)
		//
		// {
		//   ushort uVar1;
		//   undefined1 in_ZR;
		//   undefined8 uVar2;
		//   undefined8 *puVar3;
		//   ulong uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long lVar7;
		//   code *pcVar8;
		//   int *piVar9;
		//   long *unaff_x19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x22;
		//   undefined4 unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   uint unaff_w27;
		//   code *unaff_x28;
		//
		//   do {
		//     if ((bool)in_ZR) goto LAB_00dda5d0;
		//     if ((unaff_x22 != (long *)0x0) && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) goto LAB_00dda5d0;
		//     if (*(long *)(unaff_x20 + 0x18) == 0) goto LAB_00dda5d0;
		//     if ((unaff_x22 == (long *)0x0) || ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0)) {
		//       uVar4 = FUN_00536400(unaff_x21);
		//       FUN_0053647c(unaff_x21);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar4 & 1) == 0) {
		//         uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//         if ((uVar5 & 1) != 0) {
		//           lVar6 = FUN_0053647c(unaff_x21);
		//           lVar7 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == lVar6) {
		//                 puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                 goto LAB_00dda3d8;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//           }
		//           puVar3 = (undefined8 *)FUN_004ebb78();
		// LAB_00dda3d8:
		//           unaff_w23 = (*(code *)*puVar3)();
		//           goto LAB_00dda5e0;
		//         }
		//         pcVar8 = *(code **)(*unaff_x19 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar2 = *(undefined8 *)(*unaff_x19 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x19;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar4 = 0;
		//             piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                         0x128;
		//                 goto LAB_00dda3a4;
		//               }
		//               uVar4 = uVar4 + 1;
		//               piVar9 = piVar9 + 4;
		//             } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78();
		// LAB_00dda3a4:
		//           uVar2 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//         pcVar8 = (code *)*puVar3;
		//       }
		//       unaff_w23 = (*pcVar8)();
		//     }
		// LAB_00dda5e0:
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return unaff_w23;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x22 = *(long **)(lVar6 + 0x20);
		//       unaff_x21 = *(long *)(lVar6 + 0x28);
		//       unaff_x28 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(unaff_x21 + 0x48) == -1) {
		//         FUN_005011d8(unaff_x21);
		//       }
		//       uVar4 = FUN_00536414(unaff_x21);
		//       if ((uVar4 & 1) != 0) break;
		//       if (*(char *)(unaff_x21 + 0x4a) != '\x01') goto LAB_00dda524;
		// LAB_00dda5d0:
		//       unaff_w23 = (*unaff_x28)();
		//     }
		//     if (*(char *)(unaff_x21 + 0x4a) == '\x01') {
		//       if ((*(ushort *)(unaff_x21 + 0x48) == unaff_w27) ||
		//          (((unaff_x22 != (long *)0x0 && ((*(byte *)(*unaff_x22 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) {
		// LAB_00dda524:
		//         unaff_w23 = (*unaff_x28)(unaff_x22);
		//       }
		//       else {
		//         if (unaff_x22 == (long *)0x0) goto LAB_00dda5d0;
		//         if ((*(byte *)(*unaff_x22 + 0x109) & 1) == 0) {
		//           uVar4 = FUN_00536400(unaff_x21);
		//           FUN_0053647c(unaff_x21);
		//           uVar5 = FUN_004e9ad8();
		//           if ((uVar4 & 1) == 0) {
		//             uVar1 = *(ushort *)(unaff_x21 + 0x48);
		//             if ((uVar5 & 1) != 0) {
		//               lVar6 = FUN_0053647c(unaff_x21);
		//               lVar7 = *unaff_x22;
		//               if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == lVar6) {
		//                     puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto LAB_00dda430;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//               }
		//               puVar3 = (undefined8 *)FUN_004ebb78(unaff_x22,lVar6,(ulong)uVar1);
		// LAB_00dda430:
		//               unaff_w23 = (*(code *)*puVar3)(unaff_x22);
		//               goto LAB_00dda5e0;
		//             }
		//             pcVar8 = *(code **)(*unaff_x22 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar5 & 1) == 0) {
		//               uVar2 = *(undefined8 *)
		//                        (*unaff_x22 + (ulong)*(ushort *)(unaff_x21 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar6 = *unaff_x22;
		//               if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//                 uVar4 = 0;
		//                 piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar9 + -2) == *(long *)(unaff_x21 + 0x18)) {
		//                     lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x21 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00dda3f8;
		//                   }
		//                   uVar4 = uVar4 + 1;
		//                   piVar9 = piVar9 + 4;
		//                 } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//               }
		//               lVar6 = FUN_004ebb78(unaff_x22);
		// LAB_00dda3f8:
		//               uVar2 = *(undefined8 *)(lVar6 + 8);
		//             }
		//             puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x21);
		//             pcVar8 = (code *)*puVar3;
		//           }
		//           unaff_w23 = (*pcVar8)(unaff_x22);
		//         }
		//       }
		//       goto LAB_00dda5e0;
		//     }
		//     in_ZR = *(ushort *)(unaff_x21 + 0x48) == unaff_w27;
		//   } while( true );
		// }
	}

	// RVA: 0xDDB334
	public IStoreController get_StoreController() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$get_StoreController @ 0xDDB334
		// // public IStoreController get_StoreController() { }
		//
		// undefined4 FUN_00ddb334(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined4 *puVar2;
		//
		//   lVar1 = FUN_00540c0c(param_2,0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   puVar2 = (undefined4 *)FUN_0052cdd0(lVar1);
		//   return *puVar2;
		// }
	}

	// RVA: 0xDDB33C
	public IExtensionProvider get_ExtensionProvider() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$get_ExtensionProvider @ 0xDDB33C
		// // public IExtensionProvider get_ExtensionProvider() { }
		//
		// undefined4 FUN_00ddb33c(undefined8 param_1)
		//
		// {
		//   long lVar1;
		//   undefined4 *puVar2;
		//
		//   lVar1 = FUN_00540c0c(param_1,0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   puVar2 = (undefined4 *)FUN_0052cdd0(lVar1);
		//   return *puVar2;
		// }
	}

	// RVA: 0xDDB344
	public bool HasProductInCatalog(string productID) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$HasProductInCatalog @ 0xDDB344
		// // public bool HasProductInCatalog(string productID) { }
		//
		// undefined4 FUN_00ddb344(long param_1)
		//
		// {
		//   undefined4 *puVar1;
		//
		//   if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   puVar1 = (undefined4 *)FUN_0052cdd0(param_1);
		//   return *puVar1;
		// }
	}

	// RVA: 0xDDB64C
	public Product GetProduct(string productID) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$GetProduct @ 0xDDB64C
		// // public Product GetProduct(string productID) { }
		//
		// undefined4 FUN_00ddb64c(void)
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
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *unaff_x27;
		//
		// code_r0x00ddb64c:
		//   uVar2 = (*unaff_x27)(unaff_x21);
		// LAB_00ddb660:
		//   do {
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x26 == unaff_x25) {
		//       return uVar2;
		//     }
		//     lVar8 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//     unaff_x21 = *(long **)(lVar8 + 0x20);
		//     lVar3 = *(long *)(lVar8 + 0x28);
		//     unaff_x27 = *(code **)(lVar8 + 0x10);
		//     if (*(short *)(lVar3 + 0x48) == -1) {
		//       FUN_005011d8(lVar3);
		//     }
		//     uVar6 = FUN_00536414(lVar3);
		//     if ((uVar6 & 1) == 0) {
		//       if (*(char *)(lVar3 + 0x4a) != '\x01') goto code_r0x00ddb64c;
		//     }
		//     else {
		//       if ((*(short *)(lVar3 + 0x48) == -1) ||
		//          (((unaff_x21 != (long *)0x0 && ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0)) ||
		//           (*(long *)(unaff_x20 + 0x18) == 0)))) goto code_r0x00ddb64c;
		//       if (unaff_x21 != (long *)0x0) {
		//         if ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0) {
		//           uVar6 = FUN_00536400(lVar3);
		//           FUN_0053647c(lVar3);
		//           uVar7 = FUN_004e9ad8();
		//           if ((uVar6 & 1) == 0) {
		//             uVar1 = *(ushort *)(lVar3 + 0x48);
		//             if ((uVar7 & 1) != 0) {
		//               lVar3 = FUN_0053647c(lVar3);
		//               lVar8 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == lVar3) {
		//                     puVar5 = (undefined8 *)(lVar8 + (ulong)(*piVar10 + (uint)uVar1) * 0x10 + 0x128);
		//                     goto LAB_00ddb550;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               puVar5 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar3,(ulong)uVar1);
		// LAB_00ddb550:
		//               uVar2 = (*(code *)*puVar5)(unaff_x21);
		//               goto LAB_00ddb660;
		//             }
		//             pcVar9 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//           }
		//           else {
		//             if ((uVar7 & 1) == 0) {
		//               uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar3 + 0x48) * 0x10 + 0x130);
		//             }
		//             else {
		//               lVar8 = *unaff_x21;
		//               if ((ulong)*(ushort *)(lVar8 + 0x11e) != 0) {
		//                 uVar6 = 0;
		//                 piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
		//                 do {
		//                   if (*(long *)(piVar10 + -2) == *(long *)(lVar3 + 0x18)) {
		//                     lVar8 = lVar8 + (ulong)(*piVar10 + (uint)*(ushort *)(lVar3 + 0x48)) * 0x10 +
		//                             0x128;
		//                     goto LAB_00ddb518;
		//                   }
		//                   uVar6 = uVar6 + 1;
		//                   piVar10 = piVar10 + 4;
		//                 } while (uVar6 < *(ushort *)(lVar8 + 0x11e));
		//               }
		//               lVar8 = FUN_004ebb78(unaff_x21);
		// LAB_00ddb518:
		//               uVar4 = *(undefined8 *)(lVar8 + 8);
		//             }
		//             puVar5 = (undefined8 *)FUN_00501104(uVar4,lVar3);
		//             pcVar9 = (code *)*puVar5;
		//           }
		//           uVar2 = (*pcVar9)(unaff_x21);
		//         }
		//         goto LAB_00ddb660;
		//       }
		//     }
		//     uVar2 = (*unaff_x27)();
		//   } while( true );
		// }
	}

	// RVA: 0xDDB804
	public void AddButton(IAPButton button) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$AddButton @ 0xDDB804
		// // public void AddButton(IAPButton button) { }
		//
		// void FUN_00ddb804(void)
		//
		// {
		//   long unaff_x22;
		//
		//   FUN_004f3238();
		//   *(undefined1 *)(unaff_x22 + 0xa78) = 1;
		//   FUN_0052c85c(*(undefined8 *)PTR_DAT_0145e038,&stack0x00000018);
		//   FUN_00540b54();
		//   return;
		// }
	}

	// RVA: 0xDDB874
	public void RemoveButton(IAPButton button) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$RemoveButton @ 0xDDB874
		// // public void RemoveButton(IAPButton button) { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0xDDB8E4
	public void AddListener(IAPListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$AddListener @ 0xDDB8E4
		// // public void AddListener(IAPListener listener) { }
		//
		// undefined8 FUN_00ddb8e4(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   ulong uVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//   long lVar6;
		//   long lVar7;
		//   int *piVar8;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//   UNRECOVERED_JUMPTABLE = *(code **)(unaff_x20 + 0x10);
		//   if (*(short *)(unaff_x22 + 0x48) == -1) {
		//     FUN_005011d8();
		//   }
		//   uVar2 = FUN_00536414();
		//   UNRECOVERED_JUMPTABLE_00 = UNRECOVERED_JUMPTABLE;
		//   if ((uVar2 & 1) == 0) {
		//     if (*(char *)(unaff_x22 + 0x4a) == '\x01') {
		// LAB_00ddbbc8:
		//                     /* WARNING: Could not recover jumptable at 0x00ddbbec. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//       uVar4 = (*UNRECOVERED_JUMPTABLE)(unaff_w19);
		//       return uVar4;
		//     }
		//   }
		//   else if ((*(short *)(unaff_x22 + 0x48) != -1) &&
		//           (((unaff_x21 == (long *)0x0 || ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0)) &&
		//            (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//     if (unaff_x21 == (long *)0x0) goto LAB_00ddbbc8;
		//     if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) {
		//       return 0;
		//     }
		//     uVar2 = FUN_00536400();
		//     FUN_0053647c();
		//     uVar3 = FUN_004e9ad8();
		//     if ((uVar2 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//       if ((uVar3 & 1) == 0) {
		//         UNRECOVERED_JUMPTABLE_00 = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//       }
		//       else {
		//         lVar6 = FUN_0053647c();
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == lVar6) {
		//               puVar5 = (undefined8 *)(lVar7 + (ulong)(*piVar8 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00ddbce0;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar5 = (undefined8 *)FUN_004ebb78();
		// LAB_00ddbce0:
		//         UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//       }
		//     }
		//     else {
		//       if ((uVar3 & 1) == 0) {
		//         uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar2 = 0;
		//           piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar8 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00ddbcac;
		//             }
		//             uVar2 = uVar2 + 1;
		//             piVar8 = piVar8 + 4;
		//           } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78();
		// LAB_00ddbcac:
		//         uVar4 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar5 = (undefined8 *)FUN_00501104(uVar4);
		//       UNRECOVERED_JUMPTABLE_00 = (code *)*puVar5;
		//     }
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddbc18. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   uVar4 = (*UNRECOVERED_JUMPTABLE_00)();
		//   return uVar4;
		// }
	}

	// RVA: 0xDDB954
	public void RemoveListener(IAPListener listener) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$RemoveListener @ 0xDDB954
		// // public void RemoveListener(IAPListener listener) { }
		//
		// void FUN_00ddb954(void)
		//
		// {
		//   ushort uVar1;
		//   ulong uVar2;
		//   undefined8 uVar3;
		//   undefined8 *puVar4;
		//   code *UNRECOVERED_JUMPTABLE;
		//   long lVar5;
		//   long lVar6;
		//   int *piVar7;
		//   ulong unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//
		//   uVar2 = FUN_004e9ad8();
		//   if ((unaff_x20 & 1) == 0) {
		//     uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//     if ((uVar2 & 1) == 0) {
		//       UNRECOVERED_JUMPTABLE = *(code **)(*unaff_x21 + (ulong)uVar1 * 0x10 + 0x128);
		//     }
		//     else {
		//       lVar5 = FUN_0053647c();
		//       lVar6 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar7 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == lVar5) {
		//             puVar4 = (undefined8 *)(lVar6 + (ulong)(*piVar7 + (uint)uVar1) * 0x10 + 0x128);
		//             goto LAB_00ddbce0;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar2 < *(ushort *)(lVar6 + 0x11e));
		//       }
		//       puVar4 = (undefined8 *)FUN_004ebb78();
		// LAB_00ddbce0:
		//       UNRECOVERED_JUMPTABLE = (code *)*puVar4;
		//     }
		//   }
		//   else {
		//     if ((uVar2 & 1) == 0) {
		//       uVar3 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//     }
		//     else {
		//       lVar5 = *unaff_x21;
		//       if ((ulong)*(ushort *)(lVar5 + 0x11e) != 0) {
		//         uVar2 = 0;
		//         piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
		//         do {
		//           if (*(long *)(piVar7 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//             lVar5 = lVar5 + (ulong)(*piVar7 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//             goto LAB_00ddbcac;
		//           }
		//           uVar2 = uVar2 + 1;
		//           piVar7 = piVar7 + 4;
		//         } while (uVar2 < *(ushort *)(lVar5 + 0x11e));
		//       }
		//       lVar5 = FUN_004ebb78();
		// LAB_00ddbcac:
		//       uVar3 = *(undefined8 *)(lVar5 + 8);
		//     }
		//     puVar4 = (undefined8 *)FUN_00501104(uVar3);
		//     UNRECOVERED_JUMPTABLE = (code *)*puVar4;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddbc18. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0xDDB9C4
	public void InitiatePurchase(string productID) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$InitiatePurchase @ 0xDDB9C4
		// // public void InitiatePurchase(string productID) { }
		//
		// undefined4 FUN_00ddb9c4(long param_1)
		//
		// {
		//   long lVar1;
		//   undefined4 uVar2;
		//   undefined8 *puVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long in_x9;
		//   ulong in_x10;
		//   ulong uVar7;
		//   int *piVar8;
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   ulong unaff_x23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *pcVar9;
		//
		// code_r0x00ddb9c4:
		//   if (in_x10 != 0) {
		//     uVar7 = 0;
		//     piVar8 = (int *)(*(long *)(in_x9 + 0xb0) + 8);
		//     do {
		//       if (*(long *)(piVar8 + -2) == param_1) {
		//         puVar3 = (undefined8 *)(in_x9 + (ulong)(uint)(*piVar8 + (int)unaff_x23) * 0x10 + 0x128);
		//         goto LAB_00ddba78;
		//       }
		//       uVar7 = uVar7 + 1;
		//       piVar8 = piVar8 + 4;
		//     } while (uVar7 < in_x10);
		//   }
		//   puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,param_1,unaff_x23 & 0xffffffff);
		// LAB_00ddba78:
		//   uVar2 = (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3[1]);
		// LAB_00ddbb88:
		//   do {
		//     while( true ) {
		//       unaff_x26 = unaff_x26 + 1;
		//       if (unaff_x26 == unaff_x25) {
		//         return uVar2;
		//       }
		//       lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//       unaff_x21 = *(long **)(lVar6 + 0x20);
		//       lVar1 = *(long *)(lVar6 + 0x28);
		//       pcVar9 = *(code **)(lVar6 + 0x10);
		//       if (*(short *)(lVar1 + 0x48) == -1) {
		//         FUN_005011d8(lVar1);
		//       }
		//       uVar7 = FUN_00536414(lVar1);
		//       if ((uVar7 & 1) != 0) break;
		//       if (*(char *)(lVar1 + 0x4a) != '\x01') goto LAB_00ddbb74;
		// LAB_00ddbb64:
		//       uVar2 = (*pcVar9)(unaff_w19,lVar1);
		//     }
		//     if ((*(short *)(lVar1 + 0x48) != -1) &&
		//        (((unaff_x21 == (long *)0x0 || ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0)) &&
		//         (*(long *)(unaff_x20 + 0x18) != 0)))) {
		//       if (unaff_x21 == (long *)0x0) goto LAB_00ddbb64;
		//       if ((*(byte *)(*unaff_x21 + 0x109) & 1) != 0) goto LAB_00ddbb88;
		//       uVar7 = FUN_00536400(lVar1);
		//       FUN_0053647c(lVar1);
		//       uVar5 = FUN_004e9ad8();
		//       if ((uVar7 & 1) == 0) {
		//         unaff_x23 = (ulong)*(ushort *)(lVar1 + 0x48);
		//         if ((uVar5 & 1) != 0) break;
		//         lVar1 = *unaff_x21 + unaff_x23 * 0x10;
		//         pcVar9 = *(code **)(lVar1 + 0x128);
		//         puVar3 = *(undefined8 **)(lVar1 + 0x130);
		//       }
		//       else {
		//         if ((uVar5 & 1) == 0) {
		//           uVar4 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(lVar1 + 0x48) * 0x10 + 0x130);
		//         }
		//         else {
		//           lVar6 = *unaff_x21;
		//           if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//             uVar7 = 0;
		//             piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//             do {
		//               if (*(long *)(piVar8 + -2) == *(long *)(lVar1 + 0x18)) {
		//                 lVar6 = lVar6 + (ulong)(*piVar8 + (uint)*(ushort *)(lVar1 + 0x48)) * 0x10 + 0x128;
		//                 goto LAB_00ddba40;
		//               }
		//               uVar7 = uVar7 + 1;
		//               piVar8 = piVar8 + 4;
		//             } while (uVar7 < *(ushort *)(lVar6 + 0x11e));
		//           }
		//           lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddba40:
		//           uVar4 = *(undefined8 *)(lVar6 + 8);
		//         }
		//         puVar3 = (undefined8 *)FUN_00501104(uVar4,lVar1);
		//         pcVar9 = (code *)*puVar3;
		//       }
		//       uVar2 = (*pcVar9)(unaff_x21,unaff_w19,puVar3);
		//       goto LAB_00ddbb88;
		//     }
		// LAB_00ddbb74:
		//     uVar2 = (*pcVar9)(unaff_x21,unaff_w19,lVar1);
		//   } while( true );
		//   param_1 = FUN_0053647c(lVar1);
		//   in_x9 = *unaff_x21;
		//   in_x10 = (ulong)*(ushort *)(in_x9 + 0x11e);
		//   goto code_r0x00ddb9c4;
		// }
	}

	// RVA: 0xDDBCB0
	public void OnInitialized(IStoreController controller, IExtensionProvider extensions) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$OnInitialized @ 0xDDBCB0
		// // public void OnInitialized(IStoreController controller, IExtensionProvider extensions) { }
		//
		// void FUN_00ddbcb0(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104();
		//                     /* WARNING: Could not recover jumptable at 0x00ddbc18. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}

	// RVA: 0xDDC008
	public void OnInitializeFailed(InitializationFailureReason error) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$OnInitializeFailed @ 0xDDC008
		// // public void OnInitializeFailed(InitializationFailureReason error) { }
		//
		// undefined4 FUN_00ddc008(void)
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
		//   undefined4 unaff_w19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   undefined4 unaff_w23;
		//   long unaff_x24;
		//   long unaff_x25;
		//   long unaff_x26;
		//   code *unaff_x27;
		//
		// code_r0x00ddc008:
		//   if (unaff_x21 == (long *)0x0) goto LAB_00ddc08c;
		//   if ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0) {
		//     uVar4 = FUN_00536400(unaff_x22);
		//     FUN_0053647c(unaff_x22);
		//     uVar5 = FUN_004e9ad8();
		//     if ((uVar4 & 1) == 0) {
		//       uVar1 = *(ushort *)(unaff_x22 + 0x48);
		//       if ((uVar5 & 1) != 0) {
		//         lVar6 = FUN_0053647c(unaff_x22);
		//         lVar7 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar7 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == lVar6) {
		//               puVar3 = (undefined8 *)(lVar7 + (ulong)(*piVar9 + (uint)uVar1) * 0x10 + 0x128);
		//               goto LAB_00ddbfa0;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar7 + 0x11e));
		//         }
		//         puVar3 = (undefined8 *)FUN_004ebb78(unaff_x21,lVar6,(ulong)uVar1);
		// LAB_00ddbfa0:
		//         unaff_w23 = (*(code *)*puVar3)(unaff_x21,unaff_w19,puVar3[1]);
		//         goto LAB_00ddc0b0;
		//       }
		//       lVar6 = *unaff_x21 + (ulong)uVar1 * 0x10;
		//       pcVar8 = *(code **)(lVar6 + 0x128);
		//       puVar3 = *(undefined8 **)(lVar6 + 0x130);
		//     }
		//     else {
		//       if ((uVar5 & 1) == 0) {
		//         uVar2 = *(undefined8 *)(*unaff_x21 + (ulong)*(ushort *)(unaff_x22 + 0x48) * 0x10 + 0x130);
		//       }
		//       else {
		//         lVar6 = *unaff_x21;
		//         if ((ulong)*(ushort *)(lVar6 + 0x11e) != 0) {
		//           uVar4 = 0;
		//           piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
		//           do {
		//             if (*(long *)(piVar9 + -2) == *(long *)(unaff_x22 + 0x18)) {
		//               lVar6 = lVar6 + (ulong)(*piVar9 + (uint)*(ushort *)(unaff_x22 + 0x48)) * 0x10 + 0x128;
		//               goto LAB_00ddbf68;
		//             }
		//             uVar4 = uVar4 + 1;
		//             piVar9 = piVar9 + 4;
		//           } while (uVar4 < *(ushort *)(lVar6 + 0x11e));
		//         }
		//         lVar6 = FUN_004ebb78(unaff_x21);
		// LAB_00ddbf68:
		//         uVar2 = *(undefined8 *)(lVar6 + 8);
		//       }
		//       puVar3 = (undefined8 *)FUN_00501104(uVar2,unaff_x22);
		//       pcVar8 = (code *)*puVar3;
		//     }
		//     unaff_w23 = (*pcVar8)(unaff_x21,unaff_w19,puVar3);
		//   }
		// LAB_00ddc0b0:
		//   do {
		//     unaff_x26 = unaff_x26 + 1;
		//     if (unaff_x26 == unaff_x25) {
		//       return unaff_w23;
		//     }
		//     lVar6 = *(long *)(unaff_x24 + unaff_x26 * 8 + 0x20);
		//     unaff_x21 = *(long **)(lVar6 + 0x20);
		//     unaff_x22 = *(long *)(lVar6 + 0x28);
		//     unaff_x27 = *(code **)(lVar6 + 0x10);
		//     if (*(short *)(unaff_x22 + 0x48) == -1) {
		//       FUN_005011d8(unaff_x22);
		//     }
		//     uVar4 = FUN_00536414(unaff_x22);
		//     if ((uVar4 & 1) == 0) {
		//       if (*(char *)(unaff_x22 + 0x4a) == '\x01') {
		// LAB_00ddc08c:
		//         unaff_w23 = (*unaff_x27)(unaff_w19,unaff_x22);
		//         goto LAB_00ddc0b0;
		//       }
		//     }
		//     else if ((*(short *)(unaff_x22 + 0x48) != -1) &&
		//             (((unaff_x21 == (long *)0x0 || ((*(byte *)(*unaff_x21 + 0x109) & 1) == 0)) &&
		//              (*(long *)(unaff_x20 + 0x18) != 0)))) goto code_r0x00ddc008;
		//     unaff_w23 = (*unaff_x27)(unaff_x21,unaff_w19,unaff_x22);
		//   } while( true );
		// }
	}

	// RVA: 0xDDC0EC
	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$ProcessPurchase @ 0xDDC0EC
		// // public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e) { }
		//
		// void FUN_00ddc0ec(void)
		//
		// {
		//   bool in_ZR;
		//   undefined4 unaff_w19;
		//   code *UNRECOVERED_JUMPTABLE_00;
		//
		//   if (in_ZR) {
		//                     /* WARNING: Could not recover jumptable at 0x00ddc114. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (*UNRECOVERED_JUMPTABLE_00)(unaff_w19);
		//     return;
		//   }
		//                     /* WARNING: Could not recover jumptable at 0x00ddc140. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE_00)();
		//   return;
		// }
	}

	// RVA: 0xDDC6D8
	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] CodelessIAPStoreListener$$OnPurchaseFailed @ 0xDDC6D8
		// // public void OnPurchaseFailed(Product product, PurchaseFailureReason reason) { }
		//
		// void thunk_FUN_00ddc700(void)
		//
		// {
		//   undefined8 *puVar1;
		//
		//   puVar1 = (undefined8 *)FUN_00501104();
		//                     /* WARNING: Could not recover jumptable at 0x00ddc668. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*(code *)*puVar1)();
		//   return;
		// }
	}
}
}
