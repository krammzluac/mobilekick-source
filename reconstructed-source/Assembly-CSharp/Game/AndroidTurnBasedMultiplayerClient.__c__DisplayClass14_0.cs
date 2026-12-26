// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4115 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass14_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass14_0
{
	// Fields
	public string invitationId; // 0x10
	public Action<bool, TurnBasedMatch> callback; // 0x18
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x20
	public Action<AndroidJavaObject> <>9__1; // 0x28
	public Action<AndroidJavaObject> <>9__2; // 0x30

	// Methods

	// RVA: 0xA19768
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass14_0$$.ctor @ 0xA19768
		// // public void .ctor() { }
		//
		// void FUN_00a19768(undefined4 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   undefined8 *puVar5;
		//   undefined8 *unaff_x19;
		//   undefined8 *unaff_x20;
		//   undefined8 *unaff_x21;
		//   undefined8 *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x25;
		//
		//   FUN_004f3238(*param_1);
		//   *(undefined1 *)(unaff_x25 + 0xfb5) = 1;
		//   uVar2 = thunk_FUN_00bd73c0();
		//   puVar1 = PTR_DAT_01439928;
		//   if ((uVar2 & 1) != 0) {
		//     lVar3 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x30);
		//     *unaff_x20 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x50);
		//     puVar1 = PTR_DAT_01442668;
		//     lVar3 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     puVar5 = (undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x28);
		//     unaff_x22 = unaff_x19;
		//     goto LAB_00a198e8;
		//   }
		//   uVar2 = thunk_FUN_00bd73c0();
		//   puVar1 = PTR_DAT_01439928;
		//   if ((uVar2 & 1) == 0) {
		//     uVar2 = thunk_FUN_00bd73c0();
		//     puVar1 = PTR_DAT_01439928;
		//     if ((uVar2 & 1) != 0) {
		//       lVar3 = *(long *)PTR_DAT_01439928;
		//       if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar3 = *(long *)puVar1;
		//       }
		//       *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x40);
		//       uVar4 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x60);
		//       goto LAB_00a198b8;
		//     }
		//     uVar2 = thunk_FUN_00bd73c0();
		//     puVar1 = PTR_DAT_01439928;
		//     if ((uVar2 & 1) == 0) {
		//       return;
		//     }
		//     lVar3 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x48);
		//     *unaff_x20 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x68);
		//     *unaff_x23 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x70);
		//     puVar1 = PTR_DAT_01442668;
		//     lVar3 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x19 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x30);
		//     lVar3 = *(long *)(*(long *)puVar1 + 0xb8);
		//   }
		//   else {
		//     lVar3 = *(long *)PTR_DAT_01439928;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     *unaff_x21 = *(undefined8 *)(*(long *)(lVar3 + 0xb8) + 0x38);
		//     uVar4 = *(undefined8 *)(*(long *)(*(long *)puVar1 + 0xb8) + 0x58);
		// LAB_00a198b8:
		//     *unaff_x20 = uVar4;
		//     puVar1 = PTR_DAT_01442668;
		//     lVar3 = *(long *)PTR_DAT_01442668;
		//     if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//       lVar3 = *(long *)puVar1;
		//     }
		//     lVar3 = *(long *)(lVar3 + 0xb8);
		//     unaff_x22 = unaff_x19;
		//   }
		//   puVar5 = (undefined8 *)(lVar3 + 0x30);
		// LAB_00a198e8:
		//   *unaff_x22 = *puVar5;
		//   return;
		// }
	}

	// RVA: 0xA1BC0C
	internal void <AcceptInvitation>b__0(Invitation invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass14_0$$<AcceptInvitation>b__0 @ 0xA1BC0C
		// // internal void <AcceptInvitation>b__0(Invitation invitation) { }
		//
		// ulong FUN_00a1bc0c(long param_1,int param_2,int param_3)
		//
		// {
		//   int iVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   uint uVar4;
		//   uint uVar5;
		//   long lVar6;
		//   long lVar7;
		//
		//   if ((DAT_014f0fca & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01447ab8);
		//     DAT_014f0fca = 1;
		//   }
		//   if (param_3 == 3) {
		//     uVar4 = 0;
		//   }
		//   else if (param_3 == 4) {
		//     uVar4 = 5;
		//   }
		//   else {
		//     if ((param_2 < 0x3000) || (*(long *)(param_1 + 0x48) == 0)) {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00a19b34(param_2);
		//       return uVar3;
		//     }
		//     if (*(long *)(param_1 + 0x50) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar1 = FUN_00a18b90(*(long *)(param_1 + 0x50),param_2);
		//     if ((iVar1 < 0) ||
		//        (uVar4 = (uint)*(byte *)(*(long *)(param_1 + 0x48) + (long)iVar1), uVar4 == 0)) {
		//       if (((*(byte *)(*(long *)PTR_DAT_01439928 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01439928 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00a19b34(param_2);
		//       if (*(long *)(param_1 + 0x28) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(long *)(*(long *)(param_1 + 0x28) + 0x18) != 0) {
		//         uVar5 = 0;
		//         do {
		//           if (*(long *)(param_1 + 0x28) == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(int *)(*(long *)(param_1 + 0x28) + 0x18) <= (int)uVar5) break;
		//           lVar6 = *(long *)(param_1 + 0x28);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar6 + 0x18) <= uVar5) {
		//             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           lVar6 = *(long *)(lVar6 + (long)(int)uVar5 * 8 + 0x20);
		//           if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           lVar7 = *(long *)(param_1 + 0x28);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if (*(uint *)(lVar7 + 0x18) <= uVar5) {
		//             uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar2,0,0);
		//           }
		//           lVar7 = *(long *)(lVar7 + (long)(int)uVar5 * 8 + 0x20);
		//           if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           if ((uint)*(byte *)(lVar6 + 0x10) == (uVar4 & 0xff)) {
		//             uVar4 = (uint)*(byte *)(lVar7 + 0x11);
		//             break;
		//           }
		//           uVar5 = uVar5 + 1;
		//         } while ((uint)*(byte *)(lVar7 + 0x10) <= (uVar4 & 0xff));
		//       }
		//     }
		//   }
		//   return (ulong)uVar4;
		// }
	}

	// RVA: 0xA1BEF8
	internal void <AcceptInvitation>b__1(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass14_0$$<AcceptInvitation>b__1 @ 0xA1BEF8
		// // internal void <AcceptInvitation>b__1(AndroidJavaObject turnBasedMatch) { }
		//
		// undefined8 FUN_00a1bef8(void)
		//
		// {
		//   return 0;
		// }
	}

	// RVA: 0xA1BF7C
	internal void <AcceptInvitation>b__2(AndroidJavaObject e) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass14_0$$<AcceptInvitation>b__2 @ 0xA1BF7C
		// // internal void <AcceptInvitation>b__2(AndroidJavaObject e) { }
		//
		// long FUN_00a1bf7c(undefined8 param_1,long param_2,int param_3,int param_4,long param_5)
		//
		// {
		//   ushort uVar1;
		//   int iVar2;
		//   ushort uVar3;
		//   short sVar4;
		//   undefined8 uVar5;
		//   long lVar6;
		//   long lVar7;
		//   uint uVar8;
		//   uint uVar9;
		//
		//   uVar8 = 0;
		//   while( true ) {
		//     if (param_5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(param_5 + 0x18) <= (int)uVar8) {
		//       return 0;
		//     }
		//     if (*(uint *)(param_5 + 0x18) <= uVar8) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     lVar6 = *(long *)(param_5 + (long)(int)uVar8 * 8 + 0x20);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar7 = *(long *)(lVar6 + 0x18);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if (*(int *)(lVar7 + 0x18) == 0) {
		//       uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar5,0,0);
		//     }
		//     uVar1 = *(ushort *)(lVar7 + 0x20);
		//     if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar3 = FUN_00bd4a18(param_2,param_3,0);
		//     iVar2 = (uint)uVar1 - (uint)uVar3;
		//     if (0 < iVar2) break;
		//     if (-1 < iVar2) {
		//       lVar7 = *(long *)(lVar6 + 0x18);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if (*(int *)(lVar7 + 0x18) <= param_4 - param_3) {
		//         if (*(int *)(lVar7 + 0x18) < 1) {
		//           return lVar6;
		//         }
		//         uVar9 = 0;
		//         while( true ) {
		//           if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c(0);
		//           }
		//           sVar4 = FUN_00bd4a18(param_2,param_3 + uVar9,0);
		//           if (*(uint *)(lVar7 + 0x18) <= uVar9) {
		//             uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051e99c(uVar5,0,0);
		//           }
		//           if (sVar4 != *(short *)(lVar7 + (long)(int)uVar9 * 2 + 0x20)) break;
		//           uVar9 = uVar9 + 1;
		//           if (*(int *)(lVar7 + 0x18) <= (int)uVar9) {
		//             return lVar6;
		//           }
		//         }
		//       }
		//     }
		//     uVar8 = uVar8 + 1;
		//   }
		//   return 0;
		// }
	}
}
