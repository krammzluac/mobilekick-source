// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3981 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass47_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass47_0
{
	// Fields
	public Action<string> callback; // 0x10
	public PlayGamesPlatform <>4__this; // 0x18

	// Methods

	// RVA: 0x6E7598
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass47_0$$.ctor @ 0x6E7598
		// // public void .ctor() { }
		//
		// void FUN_006e7598(ulong param_1,long param_2,undefined8 param_3)
		//
		// {
		//   undefined *puVar1;
		//   bool bVar2;
		//   long *plVar3;
		//   undefined8 uVar4;
		//   long lVar5;
		//   long unaff_x21;
		//   long lVar6;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_014230f8);
		//     *(undefined1 *)(unaff_x21 + 0xb1b) = 1;
		//   }
		//   puVar1 = PTR_DAT_014393f8;
		//   lVar6 = *(long *)(param_2 + 0x238);
		//   do {
		//     plVar3 = (long *)FUN_00783780(lVar6,param_3,0);
		//     if (plVar3 != (long *)0x0) {
		//       if (*plVar3 != *(long *)puVar1) {
		//         FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40));
		//                     /* try { // try from 006e7604 to 006e7607 has its CatchHandler @ 006e7654 */
		//         uVar4 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 006e7608 to 006e7613 has its CatchHandler @ 006e7650 */
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar4,0,0);
		//       }
		//     }
		//     lVar5 = FUN_0053dd1c(param_2 + 0x238,plVar3,lVar6);
		//     bVar2 = lVar6 != lVar5;
		//     lVar6 = lVar5;
		//   } while (bVar2);
		//   return;
		// }
	}

	// RVA: 0x6EAB9C
	internal void <GetAnotherServerAuthCode>b__0(SignInStatus status) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass47_0$$<GetAnotherServerAuthCode>b__0 @ 0x6EAB9C
		// // internal void <GetAnotherServerAuthCode>b__0(SignInStatus status) { }
		//
		// void FUN_006eab9c(undefined8 param_1)
		//
		// {
		//   undefined *puVar1;
		//   int iVar2;
		//   uint uVar3;
		//   long lVar4;
		//   void *pvVar5;
		//   ulong uVar6;
		//   long *unaff_x19;
		//   bool bVar7;
		//   long *unaff_x22;
		//   undefined8 *unaff_x23;
		//   long unaff_x29;
		//   long in_stack_00000060;
		//   undefined8 in_stack_00000068;
		//   undefined8 in_stack_00000070;
		//   undefined8 in_stack_00000140;
		//   char in_stack_000002e8;
		//   uint7 in_stack_000002e9;
		//   undefined8 in_stack_000002f0;
		//   undefined8 in_stack_000002f8;
		//   char in_stack_00000300;
		//   undefined8 in_stack_00000310;
		//
		//   FUN_0070e29c(param_1,0);
		//   (**(code **)(*unaff_x19 + 0x2b8))();
		//   lVar4 = FUN_0070ed34(0);
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar2 = FUN_0070e7c0(lVar4,0);
		//   if ((iVar2 == 0xb) || (iVar2 == 1)) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar2 = FUN_0070e7c0(lVar4,0);
		//     puVar1 = PTR_DAT_01438a40;
		//     if (iVar2 == 0xb) {
		//       lVar4 = *(long *)PTR_DAT_01438a40;
		//       if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//         lVar4 = *(long *)puVar1;
		//       }
		//       if (*(int *)(*(long *)(lVar4 + 0xb8) + 4) != 1) goto LAB_006eaf80;
		//     }
		//     pvVar5 = memcpy(&stack0x00000080,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar5,&stack0x00000080,&stack0x000002e8);
		//     if (in_stack_000002e8 != '\0') {
		//       in_stack_00000060 = (ulong)in_stack_000002e9 << 8;
		//       in_stack_00000068 = in_stack_000002f0;
		//       in_stack_00000070 = in_stack_000002f8;
		//       FUN_006ebc0c();
		//       memcpy(&stack0x00000008,(void *)(unaff_x29 + -200),0x58);
		//       FUN_006eb8d4();
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e3d4(lVar4,0);
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_0070e29c(lVar4,0);
		//       (**(code **)(*unaff_x19 + 0x278))();
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar4 = unaff_x19[0x3a];
		//         if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar6 = FUN_00b9efa4(lVar4,0,0);
		//         if ((uVar6 & 1) != 0) {
		//           lVar4 = unaff_x19[0x39];
		//           if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0))
		//           {
		//             FUN_005013d0();
		//           }
		//           uVar6 = FUN_00b9efa4(lVar4,0,0);
		//           if ((uVar6 & 1) != 0) {
		//             if (unaff_x19[0x3b] == 0) {
		//                     /* WARNING: Subroutine does not return */
		//               FUN_0051ea2c(0);
		//             }
		//             FUN_0071b008(unaff_x19[0x3b],unaff_x19[0x3a],0);
		//           }
		//         }
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x288))();
		//       }
		//     }
		//   }
		//   else if (iVar2 == 0) {
		//     pvVar5 = memcpy(&stack0x00000150,(void *)(unaff_x29 + -200),0x58);
		//     FUN_006ebb44(pvVar5,&stack0x00000150,&stack0x00000300);
		//     if (in_stack_00000300 == '\0') {
		//       bVar7 = true;
		//       if (*(char *)(unaff_x29 + -0x80) != '\0') {
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         unaff_x23[1] = unaff_x23[0x3b];
		//         *unaff_x23 = unaff_x23[0x3a];
		//         in_stack_00000140 = in_stack_00000310;
		//         FUN_006ebc0c();
		//         memcpy(&stack0x000000d8,(void *)(unaff_x29 + -200),0x58);
		//         FUN_006eb8d4();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e3d4(lVar4,0);
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         FUN_0070e29c(lVar4,0);
		//         (**(code **)(*unaff_x19 + 0x268))();
		//         lVar4 = FUN_0070ed34(0);
		//         if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c();
		//         }
		//         iVar2 = FUN_0070e520(lVar4,0);
		//         if (1 < iVar2) {
		//           lVar4 = FUN_0070ed34(0);
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e3d4(lVar4,0);
		//           lVar4 = FUN_0070ed34(0);
		//           if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//             FUN_0051ea2c();
		//           }
		//           FUN_0070e29c(lVar4,0);
		//           (**(code **)(*unaff_x19 + 0x298))();
		//         }
		//         bVar7 = false;
		//       }
		//       goto LAB_006eaf84;
		//     }
		//   }
		// LAB_006eaf80:
		//   bVar7 = true;
		// LAB_006eaf84:
		//   lVar4 = FUN_006e0904();
		//   if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar3 = FUN_006e7aa8(lVar4);
		//   if (!bVar7 && ((uVar3 ^ 0xffffffff) & 1) == 0) {
		//     lVar4 = FUN_0070ed34(0);
		//     if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     FUN_0070e7c0(lVar4,0);
		//     uVar6 = (**(code **)(*unaff_x19 + 0x358))();
		//     if ((uVar6 & 1) != 0) {
		//       lVar4 = FUN_0070ed34(0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       FUN_007110b0(lVar4,0);
		//     }
		//   }
		//   return;
		// }
	}
}
