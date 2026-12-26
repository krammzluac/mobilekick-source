// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4075 | Namespace: (global) | Type: AndroidRealTimeMultiplayerClient.<>c__DisplayClass31_0
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
private sealed class AndroidRealTimeMultiplayerClient.<>c__DisplayClass31_0
{
	// Fields
	public AndroidRealTimeMultiplayerClient <>4__this; // 0x10
	public string invitationId; // 0x18

	// Methods

	// RVA: 0xA0DC5C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass31_0$$.ctor @ 0xA0DC5C
		// // public void .ctor() { }
		//
		// undefined8 FUN_00a0dc5c(undefined8 *param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long *plVar3;
		//   long lVar4;
		//   undefined8 uVar5;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   plVar3 = (long *)FUN_005331c4(*param_1);
		//   if (plVar3 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar4 = FUN_0052cb94();
		//   if (lVar4 == 0) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if ((int)plVar3[3] == 0) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar3[4] = unaff_x22;
		//   puVar1 = PTR_DAT_01458240;
		//   if ((*(long *)PTR_DAT_01458240 != 0) &&
		//      (lVar4 = FUN_0052cb94(*(long *)PTR_DAT_01458240,*(undefined8 *)(*plVar3 + 0x40)), lVar4 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 2) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar3[5] = *(long *)puVar1;
		//   lVar4 = FUN_0052cb94();
		//   if (lVar4 == 0) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 3) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar3[6] = unaff_x21;
		//   puVar1 = PTR_DAT_01421d00;
		//   if ((*(long *)PTR_DAT_01421d00 != 0) &&
		//      (lVar4 = FUN_0052cb94(*(long *)PTR_DAT_01421d00,*(undefined8 *)(*plVar3 + 0x40)), lVar4 == 0))
		//   {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 4) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar3[7] = *(long *)puVar1;
		//   if ((unaff_x19 != 0) && (lVar4 = FUN_0052cb94(), lVar4 == 0)) {
		//     uVar5 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   if (*(uint *)(plVar3 + 3) < 5) {
		//     uVar5 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar5,0,0);
		//   }
		//   plVar3[8] = unaff_x19;
		//   FUN_00bdc938(plVar3,0);
		//   uVar5 = FUN_00a0ddf4();
		//   lVar4 = *(long *)PTR_DAT_01420190;
		//   if (((*(byte *)(lVar4 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar4 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar4);
		//   }
		//   uVar5 = FUN_00a64ce0(uVar5,0);
		//   uVar5 = FUN_00bdc26c(*(undefined8 *)PTR_DAT_0145a988,uVar5,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01426d00);
		//   FUN_00a0d7d8(uVar2,uVar5);
		//   return uVar2;
		// }
	}

	// RVA: 0xA0DC64
	internal void <DeclineInvitation>b__1(Invitation invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidRealTimeMultiplayerClient.<>c__DisplayClass31_0$$<DeclineInvitation>b__1 @ 0xA0DC64
		// // internal void <DeclineInvitation>b__1(Invitation invitation) { }
		//
		// undefined8 FUN_00a0dc64(long *param_1)
		//
		// {
		//   undefined *puVar1;
		//   undefined8 uVar2;
		//   long lVar3;
		//   undefined8 uVar4;
		//   long unaff_x19;
		//   long unaff_x21;
		//   long unaff_x22;
		//
		//   if (param_1 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_0052cb94();
		//   if (lVar3 == 0) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if ((int)param_1[3] == 0) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   param_1[4] = unaff_x22;
		//   puVar1 = PTR_DAT_01458240;
		//   if ((*(long *)PTR_DAT_01458240 != 0) &&
		//      (lVar3 = FUN_0052cb94(*(long *)PTR_DAT_01458240,*(undefined8 *)(*param_1 + 0x40)), lVar3 == 0))
		//   {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 2) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   param_1[5] = *(long *)puVar1;
		//   lVar3 = FUN_0052cb94();
		//   if (lVar3 == 0) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 3) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   param_1[6] = unaff_x21;
		//   puVar1 = PTR_DAT_01421d00;
		//   if ((*(long *)PTR_DAT_01421d00 != 0) &&
		//      (lVar3 = FUN_0052cb94(*(long *)PTR_DAT_01421d00,*(undefined8 *)(*param_1 + 0x40)), lVar3 == 0))
		//   {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 4) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   param_1[7] = *(long *)puVar1;
		//   if ((unaff_x19 != 0) && (lVar3 = FUN_0052cb94(), lVar3 == 0)) {
		//     uVar4 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   if (*(uint *)(param_1 + 3) < 5) {
		//     uVar4 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar4,0,0);
		//   }
		//   param_1[8] = unaff_x19;
		//   FUN_00bdc938(param_1,0);
		//   uVar4 = FUN_00a0ddf4();
		//   lVar3 = *(long *)PTR_DAT_01420190;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar4 = FUN_00a64ce0(uVar4,0);
		//   uVar4 = FUN_00bdc26c(*(undefined8 *)PTR_DAT_0145a988,uVar4,0);
		//   uVar2 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01426d00);
		//   FUN_00a0d7d8(uVar2,uVar4);
		//   return uVar2;
		// }
	}
}
