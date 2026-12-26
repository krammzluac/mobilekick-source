// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3983 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass57_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass57_0
{
	// Fields
	public Action<IAchievementDescription[]> callback; // 0x10

	// Methods

	// RVA: 0x6E8730
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass57_0$$.ctor @ 0x6E8730
		// // public void .ctor() { }
		//
		// void FUN_006e8730(undefined8 param_1)
		//
		// {
		//   uint uVar1;
		//   int iVar2;
		//   ulong uVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   int unaff_w19;
		//   long unaff_x20;
		//   long unaff_x21;
		//   long *unaff_x25;
		//   long unaff_x26;
		//   long unaff_x27;
		//   undefined1 unaff_w28;
		//
		//   while( true ) {
		//     lVar7 = *unaff_x25;
		//     if (((*(byte *)(lVar7 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar7 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar7);
		//     }
		//     uVar3 = FUN_00b9c4f4(param_1,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       lVar7 = *(long *)(unaff_x20 + 0x350);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar4 = FUN_00a8b6b0(unaff_x21,0);
		//       uVar5 = FUN_00a8b6a0(unaff_x21,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = FUN_00765e9c(lVar4,uVar5,0);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar6 = FUN_00a8b6a0(unaff_x21,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       FUN_00765bf4(lVar7,uVar5,uVar6,0);
		//     }
		//     lVar7 = *(long *)(unaff_x20 + 0x350);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_00a8b6a0(unaff_x21,0);
		//     if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     FUN_00765b54(lVar7,uVar5,0);
		//     *(undefined1 *)(unaff_x20 + 0xd1) = unaff_w28;
		//     do {
		//       uVar1 = (int)unaff_x27 + 1;
		//       if ((int)*(uint *)(unaff_x26 + 0x18) <= (int)uVar1) {
		//         return;
		//       }
		//       unaff_x27 = (long)(int)uVar1;
		//       if (*(uint *)(unaff_x26 + 0x18) <= uVar1) {
		//         uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar5,0,0);
		//       }
		//       unaff_x21 = *(long *)(unaff_x26 + unaff_x27 * 8 + 0x20);
		//       if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       iVar2 = FUN_00a8b690(unaff_x21,0);
		//     } while (iVar2 != unaff_w19);
		//     uVar5 = *(undefined8 *)(unaff_x20 + 0x350);
		//     if (((*(byte *)(*unaff_x25 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x25 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar3 = FUN_00b9c4f4(uVar5,0,0);
		//     if ((uVar3 & 1) != 0) {
		//       lVar7 = FUN_00c2a248();
		//       lVar4 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01438428);
		//       FUN_00765900(lVar4,0);
		//       if (lVar4 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       uVar5 = thunk_FUN_005574d0(lVar4,0);
		//       if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       thunk_FUN_00c31da8(lVar7,uVar5,0);
		//     }
		//     lVar7 = *(long *)(unaff_x20 + 0x350);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_00a8b6a0(unaff_x21,0);
		//     if (lVar7 == 0) break;
		//     param_1 = FUN_00765e9c(lVar7,uVar5,0);
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6EB2EC
	internal void <LoadAchievementDescriptions>b__0(Achievement[] ach) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass57_0$$<LoadAchievementDescriptions>b__0 @ 0x6EB2EC
		// // internal void <LoadAchievementDescriptions>b__0(Achievement[] ach) { }
		//
		// bool FUN_006eb2ec(undefined1 param_1 [16],undefined4 param_2,float param_3,float param_4)
		//
		// {
		//   bool bVar1;
		//   int iVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long *plVar6;
		//   ulong uVar7;
		//   long lVar8;
		//   long *unaff_x19;
		//   float fVar9;
		//   float fVar10;
		//   float fVar11;
		//   float fVar12;
		//   float fVar13;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s12;
		//   float fStack0000000000000008;
		//   float fStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   float in_stack_00000018;
		//   float fStack000000000000001c;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   lVar5 = FUN_006dad48();
		//   if (lVar5 == 0) {
		//     lVar5 = (**(code **)(*unaff_x19 + 0x188))();
		//   }
		//   plVar6 = (long *)FUN_006ee560();
		//   lVar8 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar8);
		//   }
		//   uVar7 = FUN_00b9c4f4(plVar6,0,0);
		//   if ((uVar7 & 1) == 0) {
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)param_2;
		//     in_stack_00000018 = param_3;
		//     fStack000000000000001c = param_4;
		//     fVar9 = (float)FUN_00ba3280(&stack0x00000010,0);
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = (float)param_2;
		//     in_stack_00000018 = param_3;
		//     fStack000000000000001c = param_4;
		//     fVar10 = (float)FUN_00ba33bc(&stack0x00000010,0);
		//     if (plVar6 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     iVar2 = (**(code **)(*plVar6 + 0x168))(plVar6,*(undefined8 *)(*plVar6 + 0x170));
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00724dcc(lVar5,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3b7c(lVar8,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00724dcc(lVar5,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3be8(lVar8,0);
		//     fVar13 = (float)iVar4;
		//     _fStack0000000000000028 = 0;
		//     FUN_0074cc70((float)iVar3,&stack0x00000028,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0071ccdc(lVar5,0);
		//     lVar8 = *(long *)PTR_DAT_01438a40;
		//     if (((*(byte *)(lVar8 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar8 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar8);
		//     }
		//     fVar9 = unaff_s9 - fVar9;
		//     fVar11 = (float)iVar2;
		//     if ((uVar7 & 1) == 0) {
		//       if (fVar9 != fVar11 && fVar9 < fVar11 == (NAN(fVar9) || NAN(fVar11))) {
		//         fVar9 = -1.0;
		//       }
		//     }
		//     else {
		//       param_3 = (float)(int)(fVar10 - fVar9);
		//       fVar13 = fStack000000000000002c;
		//       if (fStack000000000000002c == param_3 ||
		//           fStack000000000000002c < param_3 != (NAN(fStack000000000000002c) || NAN(param_3))) {
		//         param_3 = fStack0000000000000028;
		//         if (fStack0000000000000028 < fVar9) {
		//           param_4 = fVar9 - fStack0000000000000028;
		//           fVar13 = fVar10 - (fStack0000000000000028 + fStack000000000000002c);
		//           fVar9 = fStack0000000000000028 +
		//                   (param_4 * (fVar11 - (fStack0000000000000028 + fStack000000000000002c))) / fVar13;
		//         }
		//       }
		//       else {
		//         fVar9 = fVar11 - param_3;
		//       }
		//     }
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = fVar13;
		//     in_stack_00000018 = param_3;
		//     fStack000000000000001c = param_4;
		//     fVar10 = (float)FUN_00ba3290(&stack0x00000010,0);
		//     in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//     fStack0000000000000014 = fVar13;
		//     in_stack_00000018 = param_3;
		//     fStack000000000000001c = param_4;
		//     fVar13 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//     iVar2 = (**(code **)(*plVar6 + 0x188))(plVar6,*(undefined8 *)(*plVar6 + 400));
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00724dcc(lVar5,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar3 = FUN_00ba3c54(lVar8,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar8 = FUN_00724dcc(lVar5,0);
		//     if (lVar8 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3cc0(lVar8,0);
		//     fVar11 = (float)iVar4;
		//     _fStack0000000000000008 = 0;
		//     FUN_0074cc70((float)iVar3,&stack0x00000008,0);
		//     if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar7 = FUN_0071cd48(lVar5,0);
		//     fVar10 = unaff_s8 - fVar10;
		//     fVar12 = (float)iVar2;
		//     if ((uVar7 & 1) == 0) {
		//       if (fVar10 != fVar12 && fVar10 < fVar12 == (NAN(fVar10) || NAN(fVar12))) {
		//         fVar10 = -1.0;
		//       }
		//     }
		//     else {
		//       param_3 = (float)(int)(fVar13 - fVar10);
		//       fVar11 = fStack000000000000000c;
		//       if (fStack000000000000000c == param_3 ||
		//           fStack000000000000000c < param_3 != (NAN(fStack000000000000000c) || NAN(param_3))) {
		//         param_3 = fStack0000000000000008;
		//         if (fStack0000000000000008 < fVar10) {
		//           param_4 = fVar10 - fStack0000000000000008;
		//           fVar11 = fVar13 - (fStack0000000000000008 + fStack000000000000000c);
		//           fVar10 = fStack0000000000000008 +
		//                    (param_4 * (fVar12 - (fStack0000000000000008 + fStack000000000000000c))) / fVar11
		//           ;
		//         }
		//       }
		//       else {
		//         fVar10 = fVar12 - param_3;
		//       }
		//     }
		//     if ((char)unaff_x19[0x57] != '\0') {
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar11;
		//       in_stack_00000018 = param_3;
		//       fStack000000000000001c = param_4;
		//       fVar13 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar11;
		//       in_stack_00000018 = param_3;
		//       fStack000000000000001c = param_4;
		//       fVar11 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       _fStack0000000000000028 = 0;
		//       FUN_0074cc70(unaff_s9 - fVar13,unaff_s8 - fVar11,&stack0x00000028,0);
		//       uVar7 = FUN_00ba3464(_fStack0000000000000028 & 0xffffffff,fStack000000000000002c,
		//                            (long)unaff_x19 + 700,0);
		//       if ((uVar7 & 1) == 0) {
		//         return false;
		//       }
		//       if (*(float *)((long)unaff_x19 + 0x2cc) <= 0.0) goto LAB_006eb354;
		//     }
		//     iVar2 = (**(code **)(*plVar6 + 0x168))(plVar6,*(undefined8 *)(*plVar6 + 0x170));
		//     iVar3 = (**(code **)(*plVar6 + 0x188))(plVar6,*(undefined8 *)(*plVar6 + 400));
		//     fVar10 = fVar10 / (float)iVar3;
		//     bVar1 = false;
		//     if ((((fVar10 == unaff_s12 || fVar10 < unaff_s12 != (NAN(fVar10) || NAN(unaff_s12))) &&
		//          (fVar9 = fVar9 / (float)iVar2, 0.0 <= fVar9)) &&
		//         (fVar9 == unaff_s12 || fVar9 < unaff_s12 != (NAN(fVar9) || NAN(unaff_s12)))) &&
		//        (0.0 <= fVar10)) {
		//       FUN_00bad080(fVar9,unaff_s12 - fVar10,plVar6,0);
		//       bVar1 = *(float *)((long)unaff_x19 + 0x2cc) <= param_4;
		//     }
		//   }
		//   else {
		// LAB_006eb354:
		//     bVar1 = true;
		//   }
		//   return bVar1;
		// }
	}
}
