// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3882 | Namespace: (global) | Type: Vector
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

public static class Vector
{
	// Fields
	public static VectorData attack; // 0x0
	public static VectorData defence; // 0x20

	// Methods

	// RVA: 0xA09CC8
	public static void Initialize() {
		// [PSEUDOCODE Ghidra arm64 - MobileKick-game-decompiled.c (paket decompile sebelumnya)] Vector$$Initialize @ 0xA09CC8
		// // void Vector__Initialize (const MethodInfo* method);
		//
		// void FUN_00a09cc8(void)
		//
		// {
		//   undefined *puVar1;
		//   undefined *puVar2;
		//   byte bVar3;
		//   long *plVar4;
		//   long lVar5;
		//   undefined8 uVar6;
		//   long lVar7;
		//   byte *unaff_x19;
		//   ulong unaff_x20;
		//   long unaff_x24;
		//   long unaff_x29;
		//
		//   *(undefined4 *)(unaff_x24 + -0x10) = 0;
		//   bVar3 = func_0x00a09fb8();
		//   *unaff_x19 = bVar3 & 1;
		//   plVar4 = (long *)FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,7);
		//   puVar1 = PTR_DAT_01421778;
		//   *(undefined1 *)(unaff_x29 + -0x34) = *(undefined1 *)(unaff_x24 + -0x10);
		//   lVar5 = FUN_0052c85c(*(undefined8 *)puVar1,unaff_x29 + -0x34);
		//   if (plVar4 == (long *)0x0) {
		//     FUN_0051ea2c(0);
		//   }
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if ((int)plVar4[3] == 0) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[4] = lVar5;
		//   puVar2 = PTR_DAT_0145f960;
		//   if ((*(long *)PTR_DAT_0145f960 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)PTR_DAT_0145f960,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0))
		//   {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *(long *)puVar2;
		//   if (*(uint *)(plVar4 + 3) < 2) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[5] = lVar5;
		//   uVar6 = *(undefined8 *)puVar1;
		//   *(undefined1 *)(unaff_x29 + -0x38) = *(undefined1 *)(unaff_x20 | 1);
		//   lVar5 = FUN_0052c85c(uVar6,unaff_x29 + -0x38);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 3) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[6] = lVar5;
		//   if ((*(long *)puVar2 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *(long *)puVar2;
		//   if (*(uint *)(plVar4 + 3) < 4) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[7] = lVar5;
		//   uVar6 = *(undefined8 *)puVar1;
		//   *(undefined1 *)(unaff_x29 + -0x3c) = *(undefined1 *)(unaff_x20 | 2);
		//   lVar5 = FUN_0052c85c(uVar6,unaff_x29 + -0x3c);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 5) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[8] = lVar5;
		//   if ((*(long *)puVar2 != 0) &&
		//      (lVar5 = FUN_0052cb94(*(long *)puVar2,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   lVar5 = *(long *)puVar2;
		//   if (*(uint *)(plVar4 + 3) < 6) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[9] = lVar5;
		//   uVar6 = *(undefined8 *)puVar1;
		//   *(undefined1 *)(unaff_x29 + -0x40) = *(undefined1 *)(unaff_x20 | 3);
		//   lVar5 = FUN_0052c85c(uVar6,unaff_x29 + -0x40);
		//   if ((lVar5 != 0) && (lVar7 = FUN_0052cb94(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar7 == 0)) {
		//     uVar6 = FUN_0051fe50();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   if (*(uint *)(plVar4 + 3) < 7) {
		//     uVar6 = FUN_0051f84c();
		//     FUN_0051e99c(uVar6,0,0);
		//   }
		//   plVar4[10] = lVar5;
		//   func_0x00bdc478(plVar4,0);
		//   return;
		// }
	}
}
