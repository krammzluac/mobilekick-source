// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4206 | Namespace: GooglePlayGames.BasicApi.Multiplayer | Type: MatchDelegate
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi.Multiplayer
{
public sealed class MatchDelegate : MulticastDelegate
{
	// Methods

	// RVA: 0xA24CD8
	public void .ctor(object object, IntPtr method) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchDelegate$$.ctor @ 0xA24CD8
		// // public void .ctor(object object, IntPtr method) { }
		//
		// long FUN_00a24cd8(long param_1,uint param_2)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   uint uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   uint uVar9;
		//   long lVar10;
		//   long lVar11;
		//   undefined1 auVar12 [16];
		//
		//   if ((DAT_014f1002 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424570);
		//     DAT_014f1002 = 1;
		//   }
		//   if (param_2 == 0) {
		//     lVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     FUN_00a225f0(lVar7,param_1);
		//   }
		//   else {
		//     uVar3 = (int)param_2 >> 5;
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = *(int *)(param_1 + 0x10);
		//     auVar12 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     lVar7 = auVar12._0_8_;
		//     FUN_00a22574(lVar7,auVar12._8_8_,(1 - uVar3) + iVar4);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(long *)(lVar7 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = *(int *)(*(long *)(lVar7 + 0x18) + 0x18);
		//     uVar8 = (ulong)(iVar4 - 2);
		//     if ((param_2 & 0x1f) == 0) {
		//       if (iVar4 != 1) {
		//         do {
		//           lVar11 = *(long *)(param_1 + 0x18);
		//           lVar10 = *(long *)(lVar7 + 0x18);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar11 + 0x18) <= uVar3 + (int)uVar8) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar1 = uVar8 * 4;
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar10 + 0x18) <= uVar8) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar2 = uVar8 * 4;
		//           uVar8 = uVar8 - 1;
		//           *(undefined4 *)(lVar10 + lVar2 + 0x20) =
		//                *(undefined4 *)
		//                 (lVar11 + (-(ulong)(uVar3 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar3 << 2) + lVar1
		//                 + 0x20);
		//         } while (uVar8 != 0xffffffffffffffff);
		//       }
		//     }
		//     else if (iVar4 != 1) {
		//       uVar9 = 0;
		//       do {
		//         lVar10 = *(long *)(param_1 + 0x18);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar10 + 0x18) <= uVar3 + (int)uVar8) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar11 = *(long *)(lVar7 + 0x18);
		//         uVar5 = *(uint *)(lVar10 + (-(ulong)(uVar3 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar3 << 2
		//                                    ) + uVar8 * 4 + 0x20);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar11 + 0x18) <= uVar8) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar10 = uVar8 * 4;
		//         uVar8 = uVar8 - 1;
		//         *(uint *)(lVar11 + lVar10 + 0x20) = uVar5 >> (ulong)(param_2 & 0x1f) | uVar9;
		//         uVar9 = uVar5 << (ulong)(-param_2 & 0x1f);
		//       } while (uVar8 != 0xffffffffffffffff);
		//     }
		//     FUN_00a22cdc(lVar7);
		//   }
		//   return lVar7;
		// }
	}

	// RVA: 0xA1C028
	public virtual void Invoke(TurnBasedMatch match, bool shouldAutoLaunch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchDelegate$$Invoke @ 0xA1C028
		// // public virtual void Invoke(TurnBasedMatch match, bool shouldAutoLaunch) { }
		//
		// long FUN_00a1c028(void)
		//
		// {
		//   ushort uVar1;
		//   int iVar2;
		//   ushort uVar3;
		//   short sVar4;
		//   undefined8 uVar5;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//   uint unaff_w24;
		//   int unaff_w25;
		//   long lVar6;
		//   uint uVar7;
		//
		//   do {
		//     lVar6 = *(long *)(unaff_x22 + 0x18);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar6 + 0x18) <= unaff_w25) {
		//       if (*(int *)(lVar6 + 0x18) < 1) {
		//         return unaff_x22;
		//       }
		//       uVar7 = 0;
		//       while( true ) {
		//         if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         sVar4 = FUN_00bd4a18();
		//         if (*(uint *)(lVar6 + 0x18) <= uVar7) {
		//           uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar5,0,0);
		//         }
		//         if (sVar4 != *(short *)(lVar6 + (long)(int)uVar7 * 2 + 0x20)) break;
		//         uVar7 = uVar7 + 1;
		//         if (*(int *)(lVar6 + 0x18) <= (int)uVar7) {
		//           return unaff_x22;
		//         }
		//       }
		//     }
		//     do {
		//       unaff_w24 = unaff_w24 + 1;
		//       if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(unaff_x19 + 0x18) <= (int)unaff_w24) {
		//         return 0;
		//       }
		//       if (*(uint *)(unaff_x19 + 0x18) <= unaff_w24) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       unaff_x22 = *(long *)(unaff_x19 + (long)(int)unaff_w24 * 8 + 0x20);
		//       if (unaff_x22 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar6 = *(long *)(unaff_x22 + 0x18);
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar6 + 0x18) == 0) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       uVar1 = *(ushort *)(lVar6 + 0x20);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar3 = FUN_00bd4a18();
		//       iVar2 = (uint)uVar1 - (uint)uVar3;
		//       if (0 < iVar2) {
		//         return 0;
		//       }
		//     } while (iVar2 < 0);
		//   } while( true );
		// }
	}

	// RVA: 0xA24CE8
	public virtual IAsyncResult BeginInvoke(TurnBasedMatch match, bool shouldAutoLaunch, AsyncCallback callback, object object) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchDelegate$$BeginInvoke @ 0xA24CE8
		// // public virtual IAsyncResult BeginInvoke(TurnBasedMatch match, bool shouldAutoLaunch, AsyncCallback callback, object object) { }
		//
		// long FUN_00a24ce8(long param_1,uint param_2)
		//
		// {
		//   long lVar1;
		//   long lVar2;
		//   uint uVar3;
		//   int iVar4;
		//   uint uVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   ulong uVar8;
		//   uint uVar9;
		//   long lVar10;
		//   long lVar11;
		//   undefined1 auVar12 [16];
		//
		//   if ((DAT_014f1002 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01424570);
		//     DAT_014f1002 = 1;
		//   }
		//   if (param_2 == 0) {
		//     lVar7 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     FUN_00a225f0(lVar7,param_1);
		//   }
		//   else {
		//     uVar3 = (int)param_2 >> 5;
		//     if (param_1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = *(int *)(param_1 + 0x10);
		//     auVar12 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0143a580);
		//     lVar7 = auVar12._0_8_;
		//     FUN_00a22574(lVar7,auVar12._8_8_,(1 - uVar3) + iVar4);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(long *)(lVar7 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar4 = *(int *)(*(long *)(lVar7 + 0x18) + 0x18);
		//     uVar8 = (ulong)(iVar4 - 2);
		//     if ((param_2 & 0x1f) == 0) {
		//       if (iVar4 != 1) {
		//         do {
		//           lVar11 = *(long *)(param_1 + 0x18);
		//           lVar10 = *(long *)(lVar7 + 0x18);
		//           if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar11 + 0x18) <= uVar3 + (int)uVar8) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar1 = uVar8 * 4;
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar10 + 0x18) <= uVar8) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar2 = uVar8 * 4;
		//           uVar8 = uVar8 - 1;
		//           *(undefined4 *)(lVar10 + lVar2 + 0x20) =
		//                *(undefined4 *)
		//                 (lVar11 + (-(ulong)(uVar3 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar3 << 2) + lVar1
		//                 + 0x20);
		//         } while (uVar8 != 0xffffffffffffffff);
		//       }
		//     }
		//     else if (iVar4 != 1) {
		//       uVar9 = 0;
		//       do {
		//         lVar10 = *(long *)(param_1 + 0x18);
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar10 + 0x18) <= uVar3 + (int)uVar8) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar11 = *(long *)(lVar7 + 0x18);
		//         uVar5 = *(uint *)(lVar10 + (-(ulong)(uVar3 >> 0x1f) & 0xfffffffc00000000 | (ulong)uVar3 << 2
		//                                    ) + uVar8 * 4 + 0x20);
		//         if (lVar11 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if (*(uint *)(lVar11 + 0x18) <= uVar8) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar10 = uVar8 * 4;
		//         uVar8 = uVar8 - 1;
		//         *(uint *)(lVar11 + lVar10 + 0x20) = uVar5 >> (ulong)(param_2 & 0x1f) | uVar9;
		//         uVar9 = uVar5 << (ulong)(-param_2 & 0x1f);
		//       } while (uVar8 != 0xffffffffffffffff);
		//     }
		//     FUN_00a22cdc(lVar7);
		//   }
		//   return lVar7;
		// }
	}

	// RVA: 0xA24D88
	public virtual void EndInvoke(IAsyncResult result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] MatchDelegate$$EndInvoke @ 0xA24D88
		// // public virtual void EndInvoke(IAsyncResult result) { }
		//
		// void FUN_00a24d88(ulong param_1)
		//
		// {
		//   uint uVar1;
		//   bool in_ZR;
		//   undefined8 uVar2;
		//   long unaff_x19;
		//   long unaff_x20;
		//   int unaff_w21;
		//   uint unaff_w22;
		//   ulong unaff_x25;
		//   uint uVar3;
		//   long lVar4;
		//   long lVar5;
		//
		//   if (!in_ZR) {
		//     uVar3 = 0;
		//     param_1 = param_1 & 0xffffffff;
		//     do {
		//       lVar4 = *(long *)(unaff_x19 + 0x18);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar4 + 0x18) <= (uint)((int)unaff_x25 + (int)param_1)) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar5 = *(long *)(unaff_x20 + 0x18);
		//       uVar1 = *(uint *)(lVar4 + (-(unaff_x25 >> 0x1f & 1) & 0xfffffffc00000000 |
		//                                 (unaff_x25 & 0xffffffff) << 2) + param_1 * 4 + 0x20);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(uint *)(lVar5 + 0x18) <= param_1) {
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//       lVar4 = param_1 * 4;
		//       param_1 = param_1 - 1;
		//       *(uint *)(lVar5 + lVar4 + 0x20) = uVar1 >> (ulong)(unaff_w22 & 0x1f) | uVar3;
		//       uVar3 = uVar1 << (ulong)(-unaff_w21 & 0x1f);
		//     } while (param_1 != 0xffffffffffffffff);
		//   }
		//   FUN_00a22cdc();
		//   return;
		// }
	}
}
}
