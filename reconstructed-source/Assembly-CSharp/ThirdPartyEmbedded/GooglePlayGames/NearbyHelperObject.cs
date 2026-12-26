// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4147 | Namespace: GooglePlayGames.OurUtils | Type: NearbyHelperObject
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.OurUtils
{
public class NearbyHelperObject : MonoBehaviour
{
	// Fields
	private static NearbyHelperObject instance; // 0x0
	private static double mAdvertisingRemaining; // 0x8
	private static double mDiscoveryRemaining; // 0x10
	private static INearbyConnectionClient mClient; // 0x18

	// Methods

	// RVA: 0x6E104C
	public static void CreateObject(INearbyConnectionClient client) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$CreateObject @ 0x6E104C
		// // public static void CreateObject(INearbyConnectionClient client) { }
		//
		// void FUN_006e104c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E11F4
	private static double ToSeconds(Nullable<TimeSpan> span) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$ToSeconds @ 0x6E11F4
		// // private static double ToSeconds(Nullable<TimeSpan> span) { }
		//
		// void FUN_006e11f4(void)
		//
		// {
		//   bool in_ZR;
		//   short sVar1;
		//   int iVar2;
		//   uint uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   ulong unaff_x25;
		//
		//   if (!in_ZR) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_0070e58c();
		//     if (sVar1 != 9) {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_0070e58c();
		//       if (((uVar3 & 0xffff) == 10) && ((unaff_x25 & 1) == 0)) {
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_0070ecec();
		//         if ((uVar4 & 1) == 0) {
		//           return;
		//         }
		//       }
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_00715954();
		//       lVar6 = *(long *)PTR_DAT_0142e218;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar4 = FUN_00b9c4f4(lVar5,0,0);
		//       if ((uVar4 & 1) != 0) {
		//         if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar5 = FUN_00711f98(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         lVar5 = FUN_007159c0(lVar5,0);
		//       }
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = FUN_0076bbfc(lVar5,uVar3,0);
		//       if (((uVar3 & 0xffff) == 10) || ((uVar4 & 1) != 0)) {
		//         FUN_007159c8();
		//         thunk_FUN_00725eb0(0);
		//         if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_007116a8(1,0);
		//         FUN_00715928();
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00714348();
		//         if (-1 < unaff_w22) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar5 = FUN_007139d4();
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar2 = FUN_00bd47c8(lVar5,0);
		//           if (unaff_w22 < iVar2) {
		//             if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar5 = FUN_007139d4();
		//             if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c();
		//             }
		//             FUN_00bd86c0(lVar5,0,unaff_w22,0);
		//             if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_00714348();
		//           }
		//         }
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_007110b0();
		//       }
		//       else {
		//         if ((uVar3 & 0xffff) == 0) {
		//           if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_007110b0();
		//         }
		//         thunk_FUN_00725eb0(0);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E12B4
	public static void StartAdvertisingTimer(Nullable<TimeSpan> span) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$StartAdvertisingTimer @ 0x6E12B4
		// // public static void StartAdvertisingTimer(Nullable<TimeSpan> span) { }
		//
		// void FUN_006e12b4(ulong param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   ulong uVar3;
		//   long unaff_x19;
		//   long unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   uint unaff_w24;
		//
		//   if ((param_1 & 1) != 0) {
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     lVar2 = FUN_00711f98(0);
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     unaff_x23 = FUN_007159c0(lVar2,0);
		//   }
		//   if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar3 = FUN_0076bbfc(unaff_x23,unaff_w24,0);
		//   if (((unaff_w24 & 0xffff) == 10) || ((uVar3 & 1) != 0)) {
		//     FUN_007159c8();
		//     thunk_FUN_00725eb0(0);
		//     if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_007116a8(1,0);
		//     FUN_00715928();
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00714348();
		//     if (-1 < unaff_w22) {
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = FUN_007139d4();
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       iVar1 = FUN_00bd47c8(lVar2,0);
		//       if (unaff_w22 < iVar1) {
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar2 = FUN_007139d4();
		//         if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_00bd86c0(lVar2,0,unaff_w22,0);
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00714348();
		//       }
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_007110b0();
		//   }
		//   else {
		//     if ((unaff_w24 & 0xffff) == 0) {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_007110b0();
		//     }
		//     thunk_FUN_00725eb0(0);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E1338
	public static void StartDiscoveryTimer(Nullable<TimeSpan> span) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$StartDiscoveryTimer @ 0x6E1338
		// // public static void StartDiscoveryTimer(Nullable<TimeSpan> span) { }
		//
		// void FUN_006e1338(undefined8 param_1)
		//
		// {
		//   int iVar1;
		//   long lVar2;
		//   long unaff_x19;
		//   long unaff_x21;
		//   int unaff_w22;
		//   undefined4 unaff_w24;
		//
		//   FUN_007159c8(param_1,unaff_w24,0);
		//   thunk_FUN_00725eb0(0);
		//   if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_007116a8(1,0);
		//   FUN_00715928();
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714348();
		//   if (-1 < unaff_w22) {
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar2 = FUN_007139d4();
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar1 = FUN_00bd47c8(lVar2,0);
		//     if (unaff_w22 < iVar1) {
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar2 = FUN_007139d4();
		//       if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_00bd86c0(lVar2,0,unaff_w22,0);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00714348();
		//     }
		//   }
		//   if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_007110b0();
		//   return;
		// }
	}

	// RVA: 0x6E13BC
	public void Awake() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$Awake @ 0x6E13BC
		// // public void Awake() { }
		//
		// void thunk_FUN_0051ea2c(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}

	// RVA: 0x6E1438
	public void OnDisable() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$OnDisable @ 0x6E1438
		// // public void OnDisable() { }
		//
		// undefined8 FUN_006e1438(void)
		//
		// {
		//   FUN_006e144c();
		//   return 0;
		// }
	}

	// RVA: 0x6E1508
	public void Update() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$Update @ 0x6E1508
		// // public void Update() { }
		//
		// void FUN_006e1508(void)
		//
		// {
		//   long lVar1;
		//   ulong unaff_x26;
		//
		//   FUN_0070e58c();
		//   FUN_0070ecec();
		//   FUN_0070ed04();
		//   FUN_0070ecd4();
		//   FUN_0070ecbc();
		//   if ((unaff_x26 & 1) == 0) {
		//     FUN_006e1788();
		//   }
		//   else {
		//     FUN_006e16a8();
		//   }
		//   lVar1 = FUN_0070ed34(0);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   FUN_007110b0(lVar1,0);
		//   return;
		// }
	}

	// RVA: 0x6E11EC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$.ctor @ 0x6E11EC
		// // public void .ctor() { }
		//
		// void FUN_006e11ec(void)
		//
		// {
		//   short sVar1;
		//   int iVar2;
		//   uint uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x21;
		//   int unaff_w22;
		//   long unaff_x23;
		//   ulong unaff_x25;
		//
		//   iVar2 = FUN_0070e66c();
		//   if (iVar2 != 9) {
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     sVar1 = FUN_0070e58c();
		//     if (sVar1 != 9) {
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_0070e58c();
		//       if (((uVar3 & 0xffff) == 10) && ((unaff_x25 & 1) == 0)) {
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar4 = FUN_0070ecec();
		//         if ((uVar4 & 1) == 0) {
		//           return;
		//         }
		//       }
		//       if (unaff_x23 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = FUN_00715954();
		//       lVar6 = *(long *)PTR_DAT_0142e218;
		//       if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//         FUN_005013d0(lVar6);
		//       }
		//       uVar4 = FUN_00b9c4f4(lVar5,0,0);
		//       if ((uVar4 & 1) != 0) {
		//         if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         lVar5 = FUN_00711f98(0);
		//         if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         lVar5 = FUN_007159c0(lVar5,0);
		//       }
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar4 = FUN_0076bbfc(lVar5,uVar3,0);
		//       if (((uVar3 & 0xffff) == 10) || ((uVar4 & 1) != 0)) {
		//         FUN_007159c8();
		//         thunk_FUN_00725eb0(0);
		//         if (((*(byte *)(*(long *)PTR_DAT_0145a070 + 0x127) >> 1 & 1) != 0) &&
		//            (*(int *)(*(long *)PTR_DAT_0145a070 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         FUN_007116a8(1,0);
		//         FUN_00715928();
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_00714348();
		//         if (-1 < unaff_w22) {
		//           if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar5 = FUN_007139d4();
		//           if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           iVar2 = FUN_00bd47c8(lVar5,0);
		//           if (unaff_w22 < iVar2) {
		//             if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             lVar5 = FUN_007139d4();
		//             if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c();
		//             }
		//             FUN_00bd86c0(lVar5,0,unaff_w22,0);
		//             if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_00714348();
		//           }
		//         }
		//         if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         FUN_007110b0();
		//       }
		//       else {
		//         if ((uVar3 & 0xffff) == 0) {
		//           if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           FUN_007110b0();
		//         }
		//         thunk_FUN_00725eb0(0);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6E1804
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] NearbyHelperObject$$.cctor @ 0x6E1804
		// // private static void .cctor() { }
		//
		// void FUN_006e1804(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  undefined8 param_5)
		//
		// {
		//   uint unaff_w20;
		//   undefined4 unaff_w21;
		//   undefined4 unaff_w22;
		//   uint unaff_w23;
		//
		//   FUN_00a8d5b8(param_1,unaff_w22,unaff_w21,param_4,param_5,unaff_w23 & 1,unaff_w20 & 1,0);
		//   FUN_00a8d68c();
		//   return;
		// }
	}
}
}
