// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4111 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass10_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass10_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public Action<TurnBasedMatch[]> callback; // 0x18

	// Methods

	// RVA: 0xA18F5C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass10_0$$.ctor @ 0xA18F5C
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a18f5c(int param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   uint uVar4;
		//
		//   if ((DAT_014f0fb3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0145d9c0);
		//     DAT_014f0fb3 = 1;
		//   }
		//   puVar1 = PTR_DAT_01439928;
		//   uVar4 = 0;
		//   while( true ) {
		//     lVar3 = *(long *)puVar1;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x80);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x18) <= (int)uVar4) {
		//       return 0;
		//     }
		//     lVar3 = *(long *)puVar1;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x80);
		//     if (lVar3 == 0) break;
		//     if (*(uint *)(lVar3 + 0x18) <= uVar4) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     lVar3 = *(long *)(lVar3 + (long)(int)uVar4 * 8 + 0x20);
		//     if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar3 + 0x10) == param_1) {
		//       lVar3 = *(long *)puVar1;
		//       if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar3 = *(long *)puVar1;
		//       }
		//       lVar3 = *(long *)(*(long *)(lVar3 + 0xb8) + 0x80);
		//       if (lVar3 != 0) {
		//         if (uVar4 < *(uint *)(lVar3 + 0x18)) {
		//           return *(undefined8 *)(lVar3 + (long)(int)uVar4 * 8 + 0x20);
		//         }
		//         uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar2,0,0);
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar4 = uVar4 + 1;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0xA1AEAC
	internal void <GetAllMatches>b__0(AndroidJavaObject annotatedData) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass10_0$$<GetAllMatches>b__0 @ 0xA1AEAC
		// // internal void <GetAllMatches>b__0(AndroidJavaObject annotatedData) { }
		//
		// void FUN_00a1aeac(undefined8 param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   undefined8 uVar7;
		//   undefined8 uVar8;
		//   undefined8 uVar9;
		//   undefined8 uVar10;
		//   undefined8 uVar11;
		//   undefined8 *unaff_x23;
		//   undefined8 uStack0000000000000010;
		//   undefined8 in_stack_00000018;
		//   undefined8 in_stack_00000020;
		//   undefined8 in_stack_00000028;
		//
		//   uStack0000000000000010 = param_1;
		//   FUN_0088faec();
		//   uVar3 = FUN_005331c4(*unaff_x23,4);
		//   puVar1 = PTR_DAT_01437388;
		//   FUN_0088faec(uVar3,*(undefined8 *)PTR_DAT_01437388,0);
		//   uVar4 = FUN_005331c4(*unaff_x23,4);
		//   FUN_0088faec(uVar4,*(undefined8 *)PTR_DAT_0145ad98,0);
		//   uVar5 = FUN_005331c4(*unaff_x23,4);
		//   FUN_0088faec(uVar5,*(undefined8 *)puVar1,0);
		//   uVar6 = FUN_005331c4(*unaff_x23,4);
		//   FUN_0088faec(uVar6,*(undefined8 *)PTR_DAT_01451b88,0);
		//   uVar7 = FUN_005331c4(*unaff_x23,3);
		//   FUN_0088faec(uVar7,*(undefined8 *)PTR_DAT_0144a9c0,0);
		//   uVar8 = FUN_005331c4(*unaff_x23,3);
		//   FUN_0088faec(uVar8,*(undefined8 *)PTR_DAT_01438d58,0);
		//   uVar9 = FUN_005331c4(*unaff_x23,3);
		//   FUN_0088faec(uVar9,*(undefined8 *)PTR_DAT_01456058,0);
		//   uVar10 = FUN_005331c4(*unaff_x23,3);
		//   FUN_0088faec(uVar10,*(undefined8 *)PTR_DAT_0143a798,0);
		//   puVar2 = PTR_DAT_0144ea40;
		//   uVar11 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0144ea40);
		//   FUN_00a18900();
		//   puVar1 = PTR_DAT_01442668;
		//   **(undefined8 **)(*(long *)PTR_DAT_01442668 + 0xb8) = uVar11;
		//   uVar11 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00a18900(uVar11,in_stack_00000028,in_stack_00000018,0,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = uVar11;
		//   uVar11 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00a18900(uVar11,in_stack_00000020,uStack0000000000000010,0,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x10) = uVar11;
		//   uVar11 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00a18900(uVar11,uVar3,uVar4,0,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x18) = uVar11;
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00a18900(uVar3,uVar5,uVar6,0,0);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x20) = uVar3;
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00a18900(uVar3,uVar7,uVar8,0xffffffff,0xffffffff);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x28) = uVar3;
		//   uVar3 = thunk_FUN_0052cc84(*(undefined8 *)puVar2);
		//   FUN_00a18900(uVar3,uVar9,uVar10,0xffffffff,0xffffffff);
		//   *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x30) = uVar3;
		//   return;
		// }
	}

	// RVA: 0xA1B4F8
	internal void <GetAllMatches>b__1(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass10_0$$<GetAllMatches>b__1 @ 0xA1B4F8
		// // internal void <GetAllMatches>b__1(AndroidJavaObject exception) { }
		//
		// void FUN_00a1b4f8(long param_1,long *param_2)
		//
		// {
		//   ushort uVar1;
		//   ushort uVar2;
		//   undefined *puVar3;
		//   undefined4 uVar4;
		//   int iVar5;
		//   undefined8 uVar6;
		//   long *plVar7;
		//   long lVar8;
		//   uint uVar9;
		//   long lVar10;
		//   uint uVar11;
		//   long lVar12;
		//
		//   if ((DAT_014f0fc6 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01451988);
		//     DAT_014f0fc6 = 1;
		//   }
		//   FUN_006f7784(param_1,0);
		//   if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = (**(code **)(*param_2 + 0x188))(param_2,*(undefined8 *)(*param_2 + 400));
		//   *(undefined4 *)(param_1 + 0x58) = uVar4;
		//   if (param_2 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar6 = (**(code **)(*param_2 + 0x1c8))(param_2,*(undefined8 *)(*param_2 + 0x1d0));
		//   *(undefined8 *)(param_1 + 0x10) = uVar6;
		//   FUN_00a1b920(uVar6,param_2,param_1 + 0x18,param_1 + 0x38,param_1 + 0x40,param_1 + 0x50,
		//                param_1 + 0x48);
		//   puVar3 = PTR_DAT_01439928;
		//   plVar7 = param_2;
		//   while( true ) {
		//     if (plVar7 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar5 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//     if (iVar5 == 0x7f) break;
		//     uVar4 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400));
		//     lVar8 = *(long *)puVar3;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     lVar8 = FUN_00a18f5c(uVar4);
		//     if (lVar8 != 0) goto LAB_00a1b650;
		//     plVar7 = (long *)(**(code **)(*plVar7 + 0x1b8))(plVar7,*(undefined8 *)(*plVar7 + 0x1c0));
		//   }
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   lVar8 = FUN_00a18f5c(0x7f);
		//   if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		// LAB_00a1b650:
		//   *(undefined1 *)(param_1 + 0x5c) = *(undefined1 *)(lVar8 + 0x1c);
		//   if (((*(byte *)(*(long *)puVar3 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)puVar3 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_00a190c8(param_2,lVar8,param_1 + 0x20,param_1 + 0x28);
		//   uVar6 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144fe78,0x60);
		//   lVar8 = *(long *)(param_1 + 0x20);
		//   uVar9 = 0;
		//   *(undefined8 *)(param_1 + 0x30) = uVar6;
		//   while( true ) {
		//     puVar3 = PTR_DAT_01433cb0;
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(lVar8 + 0x18) <= (int)uVar9) break;
		//     if (*(uint *)(lVar8 + 0x18) <= uVar9) {
		//       uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar6,0,0);
		//     }
		//     lVar10 = *(long *)(lVar8 + (long)(int)uVar9 * 8 + 0x20);
		//     if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(long *)(lVar10 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (1 < *(int *)(*(long *)(lVar10 + 0x18) + 0x18)) {
		//       lVar10 = *(long *)(lVar10 + 0x18);
		//       uVar11 = 0;
		//       while( true ) {
		//         if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         if ((int)*(uint *)(lVar10 + 0x18) <= (int)uVar11) break;
		//         if (*(uint *)(lVar10 + 0x18) <= uVar11) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar12 = *(long *)(param_1 + 0x30);
		//         uVar1 = *(ushort *)(lVar10 + (long)(int)uVar11 * 2 + 0x20);
		//         if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         uVar2 = uVar1 >> 3;
		//         if (*(uint *)(lVar12 + 0x18) <= (uint)uVar2) {
		//           uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051e99c(uVar6,0,0);
		//         }
		//         lVar12 = lVar12 + (ulong)uVar2;
		//         uVar11 = uVar11 + 1;
		//         *(byte *)(lVar12 + 0x20) = (byte)(1 << ((ulong)uVar1 & 7)) | *(byte *)(lVar12 + 0x20);
		//       }
		//     }
		//     uVar9 = uVar9 + 1;
		//   }
		//   if (*(int *)(param_1 + 0x58) != 0x7f) {
		//     lVar8 = *(long *)PTR_DAT_01433cb0;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar8 = *(long *)puVar3;
		//     }
		//     lVar8 = *(long *)(*(long *)(lVar8 + 0xb8) + 8);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = *(long *)(lVar8 + 0x20);
		//     uVar9 = 0;
		//     while( true ) {
		//       if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar8 + 0x18) <= (int)uVar9) break;
		//       if (*(uint *)(lVar8 + 0x18) <= uVar9) {
		//         uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar6,0,0);
		//       }
		//       lVar10 = *(long *)(lVar8 + (long)(int)uVar9 * 8 + 0x20);
		//       if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(long *)(lVar10 + 0x18) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (1 < *(int *)(*(long *)(lVar10 + 0x18) + 0x18)) {
		//         lVar10 = *(long *)(lVar10 + 0x18);
		//         uVar11 = 0;
		//         while( true ) {
		//           if (lVar10 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((int)*(uint *)(lVar10 + 0x18) <= (int)uVar11) break;
		//           if (*(uint *)(lVar10 + 0x18) <= uVar11) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar12 = *(long *)(param_1 + 0x30);
		//           uVar1 = *(ushort *)(lVar10 + (long)(int)uVar11 * 2 + 0x20);
		//           if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           uVar2 = uVar1 >> 3;
		//           if (*(uint *)(lVar12 + 0x18) <= (uint)uVar2) {
		//             uVar6 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar6,0,0);
		//           }
		//           lVar12 = lVar12 + (ulong)uVar2;
		//           uVar11 = uVar11 + 1;
		//           *(byte *)(lVar12 + 0x20) = (byte)(1 << ((ulong)uVar1 & 7)) | *(byte *)(lVar12 + 0x20);
		//         }
		//       }
		//       uVar9 = uVar9 + 1;
		//     }
		//   }
		//   return;
		// }
	}
}
