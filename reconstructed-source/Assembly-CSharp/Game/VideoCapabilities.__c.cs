// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4180 | Namespace: (global) | Type: VideoCapabilities.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class VideoCapabilities.<>c
{
	// Fields
	public static readonly VideoCapabilities.<>c <>9; // 0x0
	public static Func<bool, string> <>9__14_0; // 0x8
	public static Func<bool, string> <>9__14_1; // 0x10

	// Methods

	// RVA: 0x6DF998
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities.<>c$$.cctor @ 0x6DF998
		// // private static void .cctor() { }
		//
		// void FUN_006df998(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   float *unaff_x19;
		//   undefined4 *unaff_x20;
		//   long *unaff_x21;
		//   int iVar5;
		//   long unaff_x23;
		//   float fVar6;
		//   undefined4 uVar7;
		//   undefined8 uVar8;
		//   ulong uVar9;
		//   ulong uVar10;
		//   ulong uVar11;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   if (unaff_x23 != 0) {
		//     lVar2 = FUN_007231ec();
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     uVar3 = FUN_0072591c(lVar2,0);
		//     lVar2 = *(long *)PTR_DAT_0142e218;
		//     if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//       FUN_005013d0(lVar2);
		//     }
		//     uVar4 = FUN_00b9c4f4(uVar3,0,0);
		//     if ((uVar4 & 1) == 0) {
		//       fVar6 = (float)FUN_00717924();
		//       if (fVar6 == 0.0) {
		//         uVar7 = *unaff_x20;
		//       }
		//       else {
		//         uVar7 = FUN_00717924();
		//       }
		//       *unaff_x20 = uVar7;
		//       fVar6 = (float)FUN_00717990();
		//       if (fVar6 == 0.0) {
		//         fVar6 = *unaff_x19;
		//       }
		//       else {
		//         fVar6 = (float)FUN_00717990();
		//       }
		//       *unaff_x19 = fVar6;
		//       (**(code **)(*unaff_x21 + 0x3d8))();
		//       uStack0000000000000004 = param_2;
		//       uStack000000000000000c = param_4;
		//       uVar8 = FUN_00ba3280();
		//       (**(code **)(*unaff_x21 + 0x3d8))();
		//       uStack0000000000000004 = param_2;
		//       uStack000000000000000c = param_4;
		//       fVar6 = (float)FUN_00ba33ac();
		//       FUN_00ba323c(uVar8,fVar6 - *unaff_x19,*unaff_x20,&stack0x00000010,0);
		//       puVar1 = PTR_DAT_0145a070;
		//       if (0 < (int)unaff_x21[0x72]) {
		//         uVar4 = (ulong)uStack0000000000000010;
		//         uVar9 = (ulong)uStack0000000000000014;
		//         uVar10 = (ulong)uStack0000000000000018;
		//         uVar11 = (ulong)uStack000000000000001c;
		//         iVar5 = 0;
		//         do {
		//           if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//              (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//             FUN_005013d0();
		//           }
		//           FUN_007126ac(uVar4,uVar9,uVar10,uVar11,uVar3,0,0);
		//           uVar9 = (ulong)uStack0000000000000014;
		//           uVar10 = (ulong)uStack0000000000000018;
		//           uVar11 = (ulong)uStack000000000000001c;
		//           uVar4 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//           uStack0000000000000010 = (uint)uVar4;
		//           uStack0000000000000014 = (uint)uVar9;
		//           uStack0000000000000018 = (uint)uVar10;
		//           uStack000000000000001c = (uint)uVar11;
		//           iVar5 = iVar5 + 1;
		//         } while (iVar5 < (int)unaff_x21[0x72]);
		//       }
		//     }
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DF9FC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities.<>c$$.ctor @ 0x6DF9FC
		// // public void .ctor() { }
		//
		// void FUN_006df9fc(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   undefined *puVar1;
		//   float *unaff_x19;
		//   undefined4 *unaff_x20;
		//   long *unaff_x21;
		//   int iVar2;
		//   float fVar3;
		//   undefined4 uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   ulong uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   fVar3 = (float)FUN_00717924();
		//   if (fVar3 == 0.0) {
		//     uVar4 = *unaff_x20;
		//   }
		//   else {
		//     uVar4 = FUN_00717924();
		//   }
		//   *unaff_x20 = uVar4;
		//   fVar3 = (float)FUN_00717990();
		//   if (fVar3 == 0.0) {
		//     fVar3 = *unaff_x19;
		//   }
		//   else {
		//     fVar3 = (float)FUN_00717990();
		//   }
		//   *unaff_x19 = fVar3;
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   uVar5 = FUN_00ba3280();
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   fVar3 = (float)FUN_00ba33ac();
		//   FUN_00ba323c(uVar5,fVar3 - *unaff_x19,*unaff_x20,&stack0x00000010,0);
		//   puVar1 = PTR_DAT_0145a070;
		//   if (0 < (int)unaff_x21[0x72]) {
		//     uVar6 = (ulong)uStack0000000000000010;
		//     uVar7 = (ulong)uStack0000000000000014;
		//     uVar8 = (ulong)uStack0000000000000018;
		//     uVar9 = (ulong)uStack000000000000001c;
		//     iVar2 = 0;
		//     do {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007126ac(uVar6,uVar7,uVar8,uVar9);
		//       uVar7 = (ulong)uStack0000000000000014;
		//       uVar8 = (ulong)uStack0000000000000018;
		//       uVar9 = (ulong)uStack000000000000001c;
		//       uVar6 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//       uStack0000000000000010 = (uint)uVar6;
		//       uStack0000000000000014 = (uint)uVar7;
		//       uStack0000000000000018 = (uint)uVar8;
		//       uStack000000000000001c = (uint)uVar9;
		//       iVar2 = iVar2 + 1;
		//     } while (iVar2 < (int)unaff_x21[0x72]);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DFA04
	internal string <ToString>b__14_0(bool p) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities.<>c$$<ToString>b__14_0 @ 0x6DFA04
		// // internal string <ToString>b__14_0(bool p) { }
		//
		// void FUN_006dfa04(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   undefined *puVar1;
		//   float *unaff_x19;
		//   undefined4 *unaff_x20;
		//   long *unaff_x21;
		//   int iVar2;
		//   float fVar3;
		//   undefined4 uVar4;
		//   undefined8 uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   ulong uVar9;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   fVar3 = (float)FUN_00717924();
		//   if (fVar3 == 0.0) {
		//     uVar4 = *unaff_x20;
		//   }
		//   else {
		//     uVar4 = FUN_00717924();
		//   }
		//   *unaff_x20 = uVar4;
		//   fVar3 = (float)FUN_00717990();
		//   if (fVar3 == 0.0) {
		//     fVar3 = *unaff_x19;
		//   }
		//   else {
		//     fVar3 = (float)FUN_00717990();
		//   }
		//   *unaff_x19 = fVar3;
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   uVar5 = FUN_00ba3280();
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   fVar3 = (float)FUN_00ba33ac();
		//   FUN_00ba323c(uVar5,fVar3 - *unaff_x19,*unaff_x20,&stack0x00000010,0);
		//   puVar1 = PTR_DAT_0145a070;
		//   if (0 < (int)unaff_x21[0x72]) {
		//     uVar6 = (ulong)uStack0000000000000010;
		//     uVar7 = (ulong)uStack0000000000000014;
		//     uVar8 = (ulong)uStack0000000000000018;
		//     uVar9 = (ulong)uStack000000000000001c;
		//     iVar2 = 0;
		//     do {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007126ac(uVar6,uVar7,uVar8,uVar9);
		//       uVar7 = (ulong)uStack0000000000000014;
		//       uVar8 = (ulong)uStack0000000000000018;
		//       uVar9 = (ulong)uStack000000000000001c;
		//       uVar6 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//       uStack0000000000000010 = (uint)uVar6;
		//       uStack0000000000000014 = (uint)uVar7;
		//       uStack0000000000000018 = (uint)uVar8;
		//       uStack000000000000001c = (uint)uVar9;
		//       iVar2 = iVar2 + 1;
		//     } while (iVar2 < (int)unaff_x21[0x72]);
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DFA30
	internal string <ToString>b__14_1(bool p) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] VideoCapabilities.<>c$$<ToString>b__14_1 @ 0x6DFA30
		// // internal string <ToString>b__14_1(bool p) { }
		//
		// void FUN_006dfa30(undefined1 param_1 [16],undefined4 param_2,undefined1 param_3 [16],
		//                  undefined4 param_4)
		//
		// {
		//   undefined *puVar1;
		//   float *unaff_x19;
		//   undefined4 *unaff_x20;
		//   long *unaff_x21;
		//   int iVar2;
		//   float fVar3;
		//   undefined8 uVar4;
		//   ulong uVar5;
		//   ulong uVar6;
		//   ulong uVar7;
		//   ulong uVar8;
		//   undefined4 uStack0000000000000004;
		//   undefined4 uStack000000000000000c;
		//   uint uStack0000000000000010;
		//   uint uStack0000000000000014;
		//   uint uStack0000000000000018;
		//   uint uStack000000000000001c;
		//
		//   fVar3 = (float)FUN_00717990();
		//   if (fVar3 == 0.0) {
		//     fVar3 = *unaff_x19;
		//   }
		//   else {
		//     fVar3 = (float)FUN_00717990();
		//   }
		//   *unaff_x19 = fVar3;
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   uVar4 = FUN_00ba3280();
		//   (**(code **)(*unaff_x21 + 0x3d8))();
		//   uStack0000000000000004 = param_2;
		//   uStack000000000000000c = param_4;
		//   fVar3 = (float)FUN_00ba33ac();
		//   FUN_00ba323c(uVar4,fVar3 - *unaff_x19,*unaff_x20,&stack0x00000010,0);
		//   puVar1 = PTR_DAT_0145a070;
		//   if (0 < (int)unaff_x21[0x72]) {
		//     uVar5 = (ulong)uStack0000000000000010;
		//     uVar6 = (ulong)uStack0000000000000014;
		//     uVar7 = (ulong)uStack0000000000000018;
		//     uVar8 = (ulong)uStack000000000000001c;
		//     iVar2 = 0;
		//     do {
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       FUN_007126ac(uVar5,uVar6,uVar7,uVar8);
		//       uVar6 = (ulong)uStack0000000000000014;
		//       uVar7 = (ulong)uStack0000000000000018;
		//       uVar8 = (ulong)uStack000000000000001c;
		//       uVar5 = (**(code **)(*unaff_x21 + 0x508))(uStack0000000000000010);
		//       uStack0000000000000010 = (uint)uVar5;
		//       uStack0000000000000014 = (uint)uVar6;
		//       uStack0000000000000018 = (uint)uVar7;
		//       uStack000000000000001c = (uint)uVar8;
		//       iVar2 = iVar2 + 1;
		//     } while (iVar2 < (int)unaff_x21[0x72]);
		//   }
		//   return;
		// }
	}
}
