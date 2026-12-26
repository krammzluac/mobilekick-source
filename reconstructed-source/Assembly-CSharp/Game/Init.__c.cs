// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3908 | Namespace: (global) | Type: Init.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class Init.<>c
{
	// Fields
	public static readonly Init.<>c <>9; // 0x0
	public static NotifyEvent <>9__2_0; // 0x8

	// Methods

	// RVA: 0x6F0998
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Init.<>c$$.cctor @ 0x6F0998
		// // private static void .cctor() { }
		//
		// void FUN_006f0998(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   undefined1 in_w8;
		//   long lVar6;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar7;
		//   uint uVar8;
		//   undefined4 uVar9;
		//
		//   *(undefined1 *)(unaff_x20 + 0xb60) = in_w8;
		//   uVar3 = FUN_006e5bb8();
		//   puVar1 = PTR_DAT_0142e218;
		//   lVar6 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar6);
		//   }
		//   uVar4 = FUN_00b9efa4(uVar3,0,0);
		//   if ((uVar4 & 1) != 0) {
		//     lVar6 = FUN_006e5bb8();
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar6 = FUN_00c2a1dc(lVar6,0);
		//     if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c();
		//     }
		//     lVar6 = FUN_00884af4(lVar6,*(undefined8 *)PTR_DAT_01429d30);
		//     puVar2 = PTR_DAT_01436900;
		//     uVar8 = 0;
		//     uVar3 = 0;
		//     while( true ) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       if ((int)*(uint *)(lVar6 + 0x18) <= (int)uVar8) break;
		//       if (*(uint *)(lVar6 + 0x18) <= uVar8) {
		//         uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051e99c(uVar3,0,0);
		//       }
		//       lVar7 = *(long *)(lVar6 + (long)(int)uVar8 * 8 + 0x20);
		//       if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//          (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar4 = FUN_00b9efa4(lVar7);
		//       if ((uVar4 & 1) != 0) {
		//         if (lVar7 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//           FUN_0051ea2c(0);
		//         }
		//         lVar5 = *(long *)puVar2;
		//         uVar9 = *(undefined4 *)(lVar7 + 0x304);
		//         if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//           FUN_005013d0();
		//         }
		//         uVar3 = FUN_00b98834(uVar9,uVar3,0);
		//       }
		//       uVar8 = uVar8 + 1;
		//     }
		//     lVar6 = *(long *)puVar2;
		//     uVar9 = *(undefined4 *)(unaff_x19 + 0x304);
		//     if (((*(byte *)(lVar6 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar6 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar9 = FUN_00b98834((float)uVar3 + -1.0,uVar9,0);
		//     *(undefined4 *)(unaff_x19 + 0x304) = uVar9;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6F09FC
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Init.<>c$$.ctor @ 0x6F09FC
		// // public void .ctor() { }
		//
		// void FUN_006f09fc(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long lVar6;
		//   long *unaff_x22;
		//   uint uVar7;
		//   undefined4 uVar8;
		//
		//   lVar2 = FUN_00c2a1dc();
		//   if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = FUN_00884af4(lVar2,*(undefined8 *)PTR_DAT_01429d30);
		//   puVar1 = PTR_DAT_01436900;
		//   uVar7 = 0;
		//   uVar3 = 0;
		//   while( true ) {
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(lVar2 + 0x18) <= (int)uVar7) break;
		//     if (*(uint *)(lVar2 + 0x18) <= uVar7) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar6 = *(long *)(lVar2 + (long)(int)uVar7 * 8 + 0x20);
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00b9efa4(lVar6);
		//     if ((uVar4 & 1) != 0) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = *(long *)puVar1;
		//       uVar8 = *(undefined4 *)(lVar6 + 0x304);
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00b98834(uVar8,uVar3,0);
		//     }
		//     uVar7 = uVar7 + 1;
		//   }
		//   lVar2 = *(long *)puVar1;
		//   uVar8 = *(undefined4 *)(unaff_x19 + 0x304);
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = FUN_00b98834((float)uVar3 + -1.0,uVar8,0);
		//   *(undefined4 *)(unaff_x19 + 0x304) = uVar8;
		//   return;
		// }
	}

	// RVA: 0x6F0A04
	internal void <Update>b__2_0() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] Init.<>c$$<Update>b__2_0 @ 0x6F0A04
		// // internal void <Update>b__2_0() { }
		//
		// void FUN_006f0a04(void)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   undefined8 uVar3;
		//   ulong uVar4;
		//   long lVar5;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long lVar6;
		//   long *unaff_x22;
		//   uint uVar7;
		//   undefined4 uVar8;
		//
		//   if (unaff_x20 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar2 = FUN_00884af4();
		//   puVar1 = PTR_DAT_01436900;
		//   uVar7 = 0;
		//   uVar3 = 0;
		//   while( true ) {
		//     if (lVar2 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     if ((int)*(uint *)(lVar2 + 0x18) <= (int)uVar7) break;
		//     if (*(uint *)(lVar2 + 0x18) <= uVar7) {
		//       uVar3 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//     lVar6 = *(long *)(lVar2 + (long)(int)uVar7 * 8 + 0x20);
		//     if (((*(byte *)(*unaff_x22 + 0x127) >> 1 & 1) != 0) && (*(int *)(*unaff_x22 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar4 = FUN_00b9efa4(lVar6);
		//     if ((uVar4 & 1) != 0) {
		//       if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//         FUN_0051ea2c(0);
		//       }
		//       lVar5 = *(long *)puVar1;
		//       uVar8 = *(undefined4 *)(lVar6 + 0x304);
		//       if (((*(byte *)(lVar5 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar5 + 0xd8) == 0)) {
		//         FUN_005013d0();
		//       }
		//       uVar3 = FUN_00b98834(uVar8,uVar3,0);
		//     }
		//     uVar7 = uVar7 + 1;
		//   }
		//   lVar2 = *(long *)puVar1;
		//   uVar8 = *(undefined4 *)(unaff_x19 + 0x304);
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   uVar8 = FUN_00b98834((float)uVar3 + -1.0,uVar8,0);
		//   *(undefined4 *)(unaff_x19 + 0x304) = uVar8;
		//   return;
		// }
	}
}
