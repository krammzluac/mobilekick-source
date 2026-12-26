// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4108 | Namespace: (global) | Type: AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0
{
	// Fields
	public AndroidTurnBasedMultiplayerClient <>4__this; // 0x10
	public Action<UIStatus, TurnBasedMatch> callback; // 0x18
	public uint variant; // 0x20
	public Action<AndroidJavaObject> <>9__2; // 0x28
	public Action<AndroidJavaObject> <>9__3; // 0x30

	// Methods

	// RVA: 0xA187B4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0$$.ctor @ 0xA187B4
		// // public void .ctor() { }
		//
		// long * FUN_00a187b4(long param_1,undefined8 param_2)
		//
		// {
		//   long lVar1;
		//   undefined8 uVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   long lVar5;
		//   long extraout_x1;
		//   long *unaff_x19;
		//   ulong uVar6;
		//   int unaff_w24;
		//   undefined4 uStack000000000000000c;
		//
		//   lVar1 = FUN_005331c4(**(undefined8 **)(param_1 + 0xf90),0x100);
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if (*(int *)(lVar1 + 0x18) == 0) {
		//     uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar2,0,0);
		//   }
		//   uVar6 = 0;
		//   do {
		//     uStack000000000000000c = (undefined4)*(undefined8 *)(lVar1 + 0x18);
		//     uVar3 = FUN_00a17780(param_2,uVar6 & 0xffffffff,lVar1 + 0x20,&stack0x0000000c,0,0,0,0);
		//     if ((int)uVar3 != 0) {
		//       FUN_00a18260(uVar3,uVar3 & 0xffffffff);
		//       if (extraout_x1 != 0) {
		//         return *(long **)(extraout_x1 + 0x30);
		//       }
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar4 = thunk_FUN_00bd913c(0,lVar1 + 0x20,0);
		//     if (unaff_x19 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((lVar4 != 0) && (lVar5 = FUN_0052cb94(lVar4,*(undefined8 *)(*unaff_x19 + 0x40)), lVar5 == 0)
		//        ) {
		//       uVar2 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     if (*(uint *)(unaff_x19 + 3) <= uVar6) {
		//       uVar2 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar2,0,0);
		//     }
		//     unaff_x19[uVar6 + 4] = lVar4;
		//     uVar6 = uVar6 + 1;
		//   } while ((long)uVar6 < (long)unaff_w24);
		//   return unaff_x19;
		// }
	}

	// RVA: 0xA1FE40
	internal void <CreateWithInvitationScreen>b__0(UIStatus status, AndroidHelperFragment.InvitationResultHolder result) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0$$<CreateWithInvitationScreen>b__0 @ 0xA1FE40
		// // internal void <CreateWithInvitationScreen>b__0(UIStatus status, AndroidHelperFragment.InvitationResultHolder result) { }
		//
		// int FUN_00a1fe40(void)
		//
		// {
		//   char cVar1;
		//   char cVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   int iVar6;
		//   int iVar7;
		//   long unaff_x19;
		//   int unaff_w25;
		//   int unaff_w26;
		//   int unaff_w27;
		//   undefined8 uStack0000000000000020;
		//   long in_stack_00000028;
		//   int iStack0000000000000034;
		//
		//   uStack0000000000000020 = 0;
		//   iStack0000000000000034 = 0;
		//   while( true ) {
		//     unaff_w27 = unaff_w27 + 1;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar3 = FUN_00bd47c8();
		//     if (iVar3 <= unaff_w27) break;
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     cVar2 = FUN_00a1ba98();
		//     if (cVar2 != '\x01') break;
		//     cVar2 = *(char *)(in_stack_00000028 + 2);
		//     if (cVar2 == '\0') {
		//       cVar2 = '\x02';
		//       *(undefined1 *)(in_stack_00000028 + 2) = 2;
		//     }
		//     if (unaff_x19 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00bd4a18();
		//     cVar1 = FUN_00a1bc08();
		//     *(char *)(in_stack_00000028 + 2) = cVar1 + cVar2;
		//   }
		//   do {
		//     if (iStack0000000000000034 == 0) {
		//       do {
		//         if (unaff_w25 + unaff_w26 <= unaff_w25) {
		//           iVar3 = -1;
		//           break;
		//         }
		//         uVar4 = FUN_00a202f0();
		//         iVar3 = unaff_w25;
		//       } while ((uVar4 & 1) == 0);
		//     }
		//     else {
		//       iVar3 = FUN_00a1fadc();
		//     }
		//     if (iVar3 < 0) {
		//       return -1;
		//     }
		//     uVar4 = FUN_00a1f2e8();
		//     if ((uVar4 & 1) != 0) {
		//       return iVar3;
		//     }
		//     lVar5 = FUN_00a1be8c();
		//     if (lVar5 == 0) {
		//       iVar7 = 1;
		//       iVar6 = 1;
		//     }
		//     else {
		//       lVar5 = *(long *)(lVar5 + 0x18);
		//       if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar6 = *(int *)(lVar5 + 0x18);
		//       iVar7 = *(int *)(lVar5 + 0x18);
		//     }
		//     unaff_w26 = ((unaff_w25 - iVar3) + unaff_w26) - iVar7;
		//     unaff_w25 = iVar6 + iVar3;
		//     if (unaff_w26 < 1) {
		//       return -1;
		//     }
		//   } while( true );
		// }
	}

	// RVA: 0xA20DDC
	internal void <CreateWithInvitationScreen>b__2(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0$$<CreateWithInvitationScreen>b__2 @ 0xA20DDC
		// // internal void <CreateWithInvitationScreen>b__2(AndroidJavaObject turnBasedMatch) { }
		//
		// int FUN_00a20ddc(void)
		//
		// {
		//   char in_NG;
		//   char in_OV;
		//   ulong uVar1;
		//   int unaff_w19;
		//   int unaff_w25;
		//   undefined8 uVar2;
		//   long unaff_x29;
		//   undefined8 uStack0000000000000000;
		//   undefined8 in_stack_00000018;
		//
		//   if (in_NG != in_OV) {
		//     uVar2 = *(undefined8 *)(unaff_x29 + 0x10);
		//     do {
		//       uStack0000000000000000 = uVar2;
		//       uVar1 = FUN_00a20e48();
		//       if ((uVar1 & 1) != 0) {
		//         return unaff_w19;
		//       }
		//       unaff_w19 = in_stack_00000018._4_4_;
		//     } while (unaff_w25 < in_stack_00000018._4_4_);
		//   }
		//   return -1;
		// }
	}

	// RVA: 0xA20E60
	internal void <CreateWithInvitationScreen>b__3(AndroidJavaObject exception) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidTurnBasedMultiplayerClient.<>c__DisplayClass7_0$$<CreateWithInvitationScreen>b__3 @ 0xA20E60
		// // internal void <CreateWithInvitationScreen>b__3(AndroidJavaObject exception) { }
		//
		// undefined8
		// FUN_00a20e60(undefined8 param_1,long param_2,int *param_3,undefined4 param_4,undefined4 param_5,
		//             undefined4 param_6,undefined8 param_7,uint param_8)
		//
		// {
		//   byte bVar1;
		//   undefined2 uVar2;
		//   int iVar3;
		//   ulong uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   long lVar7;
		//   uint uVar8;
		//   long lStack0000000000000028;
		//   long in_stack_00000090;
		//
		//   lStack0000000000000028 = 0;
		//   if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar4 = FUN_00bd4a18(param_2,*param_3,0);
		//   uVar8 = (uint)uVar4;
		//   if (((0x7f < (uVar8 & 0xffff)) || (*(long *)(in_stack_00000090 + 0x10) == 0)) ||
		//      (uVar5 = 1,
		//      (1 << (uVar4 & 7) &
		//      (uint)*(byte *)(*(long *)(in_stack_00000090 + 0x10) + (ulong)(uVar8 >> 3 & 0x1fff))) == 0)) {
		//     if ((((uVar8 & 0xffff) < 0x80) && (*(long *)(in_stack_00000090 + 8) != 0)) &&
		//        ((1 << (uVar4 & 7) &
		//         (uint)*(byte *)(*(long *)(in_stack_00000090 + 8) + (ulong)(uVar8 >> 3 & 0x1fff))) != 0)) {
		//       uVar5 = 0;
		//       *param_3 = *param_3 + -1;
		//     }
		//     else {
		//       if (param_2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar2 = FUN_00bd4a18(param_2,*param_3,0);
		//       iVar3 = FUN_00a1c5d0(param_1,uVar2);
		//       lStack0000000000000028 = 0;
		//       uVar6 = FUN_00a216f4(param_1,param_2,param_3,param_4,param_5,param_6,param_7,param_8 & 1);
		//       if ((uVar6 & 1) == 0) {
		//         lVar7 = *(long *)(in_stack_00000090 + 8);
		//         if (lVar7 == 0) {
		//           return 0;
		//         }
		//         if (lStack0000000000000028 != 0) {
		//           return 0;
		//         }
		//         if (iVar3 != 0) {
		//           return 0;
		//         }
		//         if (0x7f < (uVar8 & 0xffff)) {
		//           return 0;
		//         }
		//         uVar8 = uVar8 >> 3 & 0x1fff;
		//         bVar1 = *(byte *)(lVar7 + (ulong)uVar8);
		//         uVar5 = 0;
		//       }
		//       else {
		//         lVar7 = *(long *)(in_stack_00000090 + 0x10);
		//         if (lVar7 == 0) {
		//           return 1;
		//         }
		//         if (lStack0000000000000028 != 0) {
		//           return 1;
		//         }
		//         if (iVar3 != 0) {
		//           return 1;
		//         }
		//         if (0x7f < (uVar8 & 0xffff)) {
		//           return 1;
		//         }
		//         uVar8 = uVar8 >> 3 & 0x1fff;
		//         bVar1 = *(byte *)(lVar7 + (ulong)uVar8);
		//         uVar5 = 1;
		//       }
		//       *(byte *)(lVar7 + (ulong)uVar8) = (byte)(1 << (uVar4 & 7)) | bVar1;
		//     }
		//   }
		//   return uVar5;
		// }
	}
}
