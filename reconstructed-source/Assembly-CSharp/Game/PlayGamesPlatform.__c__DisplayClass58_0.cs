// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3984 | Namespace: (global) | Type: PlayGamesPlatform.<>c__DisplayClass58_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class PlayGamesPlatform.<>c__DisplayClass58_0
{
	// Fields
	public Action<IAchievement[]> callback; // 0x10

	// Methods

	// RVA: 0x6E88D0
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass58_0$$.ctor @ 0x6E88D0
		// // public void .ctor() { }
		//
		// long FUN_006e88d0(long param_1)
		//
		// {
		//   long lVar1;
		//   long unaff_x19;
		//   undefined8 unaff_x20;
		//   long unaff_x29;
		//   undefined4 unaff_s8;
		//   undefined4 unaff_s9;
		//   undefined4 unaff_s10;
		//   undefined4 unaff_s11;
		//   undefined4 unaff_s12;
		//   undefined4 uVar2;
		//   undefined4 unaff_s13;
		//   undefined4 unaff_s14;
		//   undefined4 unaff_s15;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0xe48));
		//   *(undefined1 *)(unaff_x19 + 0xaf7) = 1;
		//   lVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_0145ce58);
		//   FUN_006f7784(lVar1,0);
		//   *(undefined4 *)(lVar1 + 0x10) = 0;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined8 *)(lVar1 + 0x48) = unaff_x20;
		//   *(undefined4 *)(lVar1 + 0x20) = unaff_s15;
		//   *(undefined4 *)(lVar1 + 0x24) = unaff_s14;
		//   *(undefined4 *)(lVar1 + 0x28) = unaff_s13;
		//   *(undefined4 *)(lVar1 + 0x2c) = unaff_s12;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar2 = *(undefined4 *)(unaff_x29 + 0x10);
		//   *(undefined4 *)(lVar1 + 0x30) = unaff_s11;
		//   *(undefined4 *)(lVar1 + 0x34) = unaff_s10;
		//   *(undefined4 *)(lVar1 + 0x38) = unaff_s9;
		//   *(undefined4 *)(lVar1 + 0x3c) = unaff_s8;
		//   if (lVar1 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   *(undefined4 *)(lVar1 + 0x40) = uVar2;
		//   return lVar1;
		// }
	}

	// RVA: 0x6EB444
	internal void <LoadAchievements>b__0(Achievement[] ach) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesPlatform.<>c__DisplayClass58_0$$<LoadAchievements>b__0 @ 0x6EB444
		// // internal void <LoadAchievements>b__0(Achievement[] ach) { }
		//
		// bool FUN_006eb444(undefined1 param_1 [16],float param_2,float param_3,float param_4,
		//                  undefined8 param_5)
		//
		// {
		//   bool bVar1;
		//   int iVar2;
		//   int iVar3;
		//   int iVar4;
		//   ulong uVar5;
		//   long lVar6;
		//   long *unaff_x19;
		//   long *unaff_x20;
		//   long unaff_x21;
		//   int unaff_w22;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//   float unaff_s8;
		//   float unaff_s9;
		//   float unaff_s10;
		//   float unaff_s11;
		//   float unaff_s12;
		//   float fVar11;
		//   float fStack0000000000000008;
		//   float fStack000000000000000c;
		//   undefined4 in_stack_00000010;
		//   float fStack0000000000000014;
		//   float in_stack_00000018;
		//   float fStack000000000000001c;
		//   float fStack0000000000000028;
		//   float fStack000000000000002c;
		//
		//   _fStack0000000000000028 = 0;
		//   FUN_0074cc70(param_5,0);
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar5 = FUN_0071ccdc();
		//   lVar6 = *(long *)PTR_DAT_01438a40;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   fVar11 = unaff_s9 - unaff_s11;
		//   fVar7 = (float)unaff_w22;
		//   if ((uVar5 & 1) == 0) {
		//     if (fVar11 != fVar7 && fVar11 < fVar7 == (NAN(fVar11) || NAN(fVar7))) {
		//       fVar11 = -1.0;
		//     }
		//   }
		//   else {
		//     param_3 = (float)(int)(unaff_s10 - fVar11);
		//     param_2 = fStack000000000000002c;
		//     if (fStack000000000000002c == param_3 ||
		//         fStack000000000000002c < param_3 != (NAN(fStack000000000000002c) || NAN(param_3))) {
		//       param_3 = fStack0000000000000028;
		//       if (fStack0000000000000028 < fVar11) {
		//         param_4 = fVar11 - fStack0000000000000028;
		//         param_2 = unaff_s10 - (fStack0000000000000028 + fStack000000000000002c);
		//         fVar11 = fStack0000000000000028 +
		//                  (param_4 * (fVar7 - (fStack0000000000000028 + fStack000000000000002c))) / param_2;
		//       }
		//     }
		//     else {
		//       fVar11 = fVar7 - param_3;
		//     }
		//   }
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   fStack000000000000001c = param_4;
		//   fVar7 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   fStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   fStack000000000000001c = param_4;
		//   fVar8 = (float)FUN_00ba33cc(&stack0x00000010,0);
		//   iVar2 = (**(code **)(*unaff_x20 + 0x188))();
		//   if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_00724dcc();
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00ba3c54(lVar6,0);
		//   if (unaff_x21 != 0) {
		//     lVar6 = FUN_00724dcc();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_00ba3cc0(lVar6,0);
		//     fVar10 = (float)iVar4;
		//     _fStack0000000000000008 = 0;
		//     FUN_0074cc70((float)iVar3,&stack0x00000008,0);
		//     if (unaff_x21 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     uVar5 = FUN_0071cd48();
		//     fVar7 = unaff_s8 - fVar7;
		//     fVar9 = (float)iVar2;
		//     if ((uVar5 & 1) == 0) {
		//       if (fVar7 != fVar9 && fVar7 < fVar9 == (NAN(fVar7) || NAN(fVar9))) {
		//         fVar7 = -1.0;
		//       }
		//     }
		//     else {
		//       param_3 = (float)(int)(fVar8 - fVar7);
		//       fVar10 = fStack000000000000000c;
		//       if (fStack000000000000000c == param_3 ||
		//           fStack000000000000000c < param_3 != (NAN(fStack000000000000000c) || NAN(param_3))) {
		//         param_3 = fStack0000000000000008;
		//         if (fStack0000000000000008 < fVar7) {
		//           param_4 = fVar7 - fStack0000000000000008;
		//           fVar10 = fVar8 - (fStack0000000000000008 + fStack000000000000000c);
		//           fVar7 = fStack0000000000000008 +
		//                   (param_4 * (fVar9 - (fStack0000000000000008 + fStack000000000000000c))) / fVar10;
		//         }
		//       }
		//       else {
		//         fVar7 = fVar9 - param_3;
		//       }
		//     }
		//     if ((char)unaff_x19[0x57] != '\0') {
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar10;
		//       in_stack_00000018 = param_3;
		//       fStack000000000000001c = param_4;
		//       fVar8 = (float)FUN_00ba3280(&stack0x00000010,0);
		//       in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//       fStack0000000000000014 = fVar10;
		//       in_stack_00000018 = param_3;
		//       fStack000000000000001c = param_4;
		//       fVar10 = (float)FUN_00ba3290(&stack0x00000010,0);
		//       _fStack0000000000000028 = 0;
		//       FUN_0074cc70(unaff_s9 - fVar8,unaff_s8 - fVar10,&stack0x00000028,0);
		//       uVar5 = FUN_00ba3464(_fStack0000000000000028 & 0xffffffff,fStack000000000000002c,
		//                            (long)unaff_x19 + 700,0);
		//       if ((uVar5 & 1) == 0) {
		//         return false;
		//       }
		//       if (*(float *)((long)unaff_x19 + 0x2cc) <= 0.0) {
		//         return true;
		//       }
		//     }
		//     iVar2 = (**(code **)(*unaff_x20 + 0x168))();
		//     iVar3 = (**(code **)(*unaff_x20 + 0x188))();
		//     fVar7 = fVar7 / (float)iVar3;
		//     bVar1 = false;
		//     if ((((fVar7 == unaff_s12 || fVar7 < unaff_s12 != (NAN(fVar7) || NAN(unaff_s12))) &&
		//          (fVar11 = fVar11 / (float)iVar2, 0.0 <= fVar11)) &&
		//         (fVar11 == unaff_s12 || fVar11 < unaff_s12 != (NAN(fVar11) || NAN(unaff_s12)))) &&
		//        (0.0 <= fVar7)) {
		//       FUN_00bad080(fVar11,unaff_s12 - fVar7);
		//       bVar1 = *(float *)((long)unaff_x19 + 0x2cc) <= param_4;
		//     }
		//     return bVar1;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}
}
