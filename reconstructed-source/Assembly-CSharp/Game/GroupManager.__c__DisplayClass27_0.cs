// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 3798 | Namespace: (global) | Type: GroupManager.<>c__DisplayClass27_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class GroupManager.<>c__DisplayClass27_0
{
	// Fields
	public int team_id; // 0x10

	// Methods

	// RVA: 0x6EF794
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GroupManager.<>c__DisplayClass27_0$$.ctor @ 0x6EF794
		// // public void .ctor() { }
		//
		// void FUN_006ef794(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 uVar2;
		//   int iVar3;
		//   int iVar4;
		//   long lVar5;
		//   long lVar6;
		//   long *unaff_x19;
		//   long *unaff_x21;
		//   float fVar7;
		//   float fVar8;
		//   float fVar9;
		//   float fVar10;
		//
		//   lVar5 = FUN_006dad48();
		//   if (lVar5 == 0) {
		//     if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051ea2c(0);
		//     }
		//     lVar5 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   fVar7 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   fVar8 = (float)FUN_00ba3280(&stack0x00000010,0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar6 = FUN_0071e644(lVar5,0);
		//   if (lVar6 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar3 = FUN_00ba3b7c(lVar6,0);
		//   fVar9 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar10 = (float)FUN_00ba3290(&stack0x00000010,0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   lVar5 = FUN_0071e644(lVar5,0);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   iVar4 = FUN_00ba3c54(lVar5,0);
		//   uVar1 = FUN_00ba33bc(&stack0x00000020,0);
		//   uVar2 = FUN_00ba33cc(&stack0x00000020,0);
		//   FUN_00ba323c((fVar7 - fVar8) - (float)iVar3,(fVar9 - fVar10) - (float)iVar4,uVar1,uVar2);
		//   (**(code **)(*unaff_x19 + 1000))(0,0,0,0);
		//   return;
		// }
	}

	// RVA: 0x6F0324
	internal bool <GetTeam>b__0(DataTeam x) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] GroupManager.<>c__DisplayClass27_0$$<GetTeam>b__0 @ 0x6F0324
		// // internal bool <GetTeam>b__0(DataTeam x) { }
		//
		// void FUN_006f0324(float param_1)
		//
		// {
		//   uint uVar1;
		//   long unaff_x19;
		//   float fVar2;
		//   ulong uVar3;
		//   float unaff_s9;
		//   float unaff_s10;
		//   undefined8 in_stack_00000010;
		//   undefined4 in_stack_00000018;
		//
		//   uVar1 = *(uint *)(unaff_x19 + 0x324);
		//   uVar3 = FUN_00ba3290();
		//   if ((uVar1 >> 2 & 1) != 0) {
		//     fVar2 = (float)FUN_00ba33cc();
		//     uVar3 = (ulong)(uint)((float)uVar3 - (unaff_s9 - fVar2));
		//   }
		//   in_stack_00000018 = 0;
		//   in_stack_00000010 = 0;
		//   FUN_00a935e4(unaff_s10 - param_1,uVar3,&stack0x00000010,0);
		//   FUN_006ddfd0();
		//   FUN_00a88190();
		//   FUN_006dd2e8();
		//   return;
		// }
	}
}
