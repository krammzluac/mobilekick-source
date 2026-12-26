// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4142 | Namespace: (global) | Type: Logger.<>c__DisplayClass8_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class Logger.<>c__DisplayClass8_0
{
	// Fields
	public string msg; // 0x10

	// Methods

	// RVA: 0x6E0444
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c__DisplayClass8_0$$.ctor @ 0x6E0444
		// // public void .ctor() { }
		//
		// /* WARNING: Removing unreachable block (ram,0x006e07c4) */
		// /* WARNING: Removing unreachable block (ram,0x006e06bc) */
		//
		// void FUN_006e0444(undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,undefined8 param_4,
		//                  long *param_5)
		//
		// {
		//   char cVar1;
		//   byte bVar2;
		//   uint uVar3;
		//   int iVar4;
		//   undefined4 uVar5;
		//   undefined4 uVar6;
		//   undefined4 uVar7;
		//   uint uVar8;
		//   undefined8 uVar9;
		//   ulong uVar10;
		//   long lVar11;
		//   long lVar12;
		//   long lVar13;
		//   long lVar14;
		//
		//   if ((DAT_014c8ac3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01444e80);
		//     DAT_014c8ac3 = 1;
		//   }
		//   lVar12 = param_5[0x6c];
		//   uVar9 = (**(code **)(*param_5 + 0x1d8))(param_5,*(undefined8 *)(*param_5 + 0x1e0));
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   FUN_00714348(lVar12,uVar9,0);
		//   lVar12 = FUN_006e0904(param_5);
		//   if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   uVar10 = FUN_00a88040(lVar12,0);
		//   if ((uVar10 & 1) == 0) {
		//     lVar12 = FUN_0070ed34(0);
		//     if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     iVar4 = FUN_0070e7c0(lVar12,0);
		//     if (iVar4 == 7) {
		//       lVar12 = FUN_006dad48(param_5);
		//       if ((lVar12 == 0) &&
		//          (lVar12 = (**(code **)(*param_5 + 0x188))(param_5,*(undefined8 *)(*param_5 + 400)),
		//          lVar12 == 0)) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar5 = FUN_00723d74(lVar12,0);
		//       uVar6 = FUN_00723e54(lVar12,0);
		//       uVar7 = FUN_00723af4(lVar12,0);
		//       if ((char)param_5[8] != '\0') {
		//         FUN_00723de0(lVar12,*(undefined4 *)((long)param_5 + 0x44),0);
		//         FUN_00723ec0(lVar12,(int)param_5[9],0);
		//         FUN_00723b60(lVar12,*(undefined4 *)((long)param_5 + 0x4c),0);
		//       }
		//       uVar9 = (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//       lVar14 = param_5[0x6c];
		//       if (((*(byte *)(*(long *)PTR_DAT_01438a40 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01438a40 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_006dae58();
		//       uVar8 = FUN_006daec0();
		//       bVar2 = FUN_006daf28();
		//       FUN_00716498(uVar9,param_2,param_3,param_4,lVar12,lVar14,uVar3 & 1,uVar8 & 1,
		//                    bVar2 & 1 | *(char *)((long)param_5 + 0x201) != '\0',0,0);
		//       FUN_00723de0(lVar12,uVar5,0);
		//       FUN_00723ec0(lVar12,uVar6,0);
		//       FUN_00723b60(lVar12,uVar7,0);
		//       return;
		//     }
		//     return;
		//   }
		//   uVar9 = (**(code **)(*param_5 + 0x3d8))(param_5,*(undefined8 *)(*param_5 + 0x3e0));
		//   lVar12 = param_5[0x12];
		//   lVar13 = param_5[0x6c];
		//   uVar3 = (**(code **)(*param_5 + 0x4b8))(param_5,*(undefined8 *)(*param_5 + 0x4c0));
		//   lVar14 = param_5[0x6b];
		//   lVar11 = FUN_006dad48(param_5);
		//   if (lVar11 == 0) {
		//     lVar11 = (**(code **)(*param_5 + 0x188))(param_5,*(undefined8 *)(*param_5 + 400));
		//   }
		//   FUN_006e0a44(uVar9,param_2,param_3,param_4,(int)lVar12,lVar13,uVar3 & 1,(int)lVar14,lVar11,
		//                (long)param_5 + 0x35d);
		//   cVar1 = *(char *)((long)param_5 + 0x35c);
		//   if (param_5[0x6c] != 0) {
		//     uVar9 = FUN_007139d4(param_5[0x6c],0);
		//     if (cVar1 != '\0') {
		//       if (((*(byte *)(*(long *)PTR_DAT_01448518 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)PTR_DAT_01448518 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       lVar12 = FUN_00bba8f0(uVar9,*(undefined8 *)PTR_DAT_01459718,0);
		//       if (lVar12 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c();
		//       }
		//       uVar9 = FUN_00bb5cb0(lVar12,0);
		//     }
		//                     /* WARNING: Could not recover jumptable at 0x006e0624. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (**(code **)(*param_5 + 0x1e8))(param_5,uVar9,*(undefined8 *)(*param_5 + 0x1f0));
		//     return;
		//   }
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c(0);
		// }
	}

	// RVA: 0x6E0CD0
	internal void <d>b__0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Logger.<>c__DisplayClass8_0$$<d>b__0 @ 0x6E0CD0
		// // internal void <d>b__0() { }
		//
		// void FUN_006e0cd0(void)
		//
		// {
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051ea2c();
		// }
	}
}
