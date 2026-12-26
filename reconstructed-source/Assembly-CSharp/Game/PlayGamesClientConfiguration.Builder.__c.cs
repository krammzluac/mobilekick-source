// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4171 | Namespace: (global) | Type: PlayGamesClientConfiguration.Builder.<>c
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

[CompilerGeneratedAttribute]
[Serializable]
private sealed class PlayGamesClientConfiguration.Builder.<>c
{
	// Fields
	public static readonly PlayGamesClientConfiguration.Builder.<>c <>9; // 0x0
	public static InvitationReceivedDelegate <>9__30_0; // 0x8
	public static MatchDelegate <>9__30_1; // 0x10

	// Methods

	// RVA: 0x6DDC18
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder.<>c$$.cctor @ 0x6DDC18
		// // private static void .cctor() { }
		//
		// void FUN_006ddc18(long param_1)
		//
		// {
		//   byte unaff_w19;
		//
		//   FUN_00a87dec(param_1,unaff_w19 & 1,0);
		//   *(byte *)(param_1 + 0x3fa) = unaff_w19 & 1;
		//   *(byte *)(param_1 + 0x3fb) = ~unaff_w19 & 1;
		//   return;
		// }
	}

	// RVA: 0x6DDC7C
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder.<>c$$.ctor @ 0x6DDC7C
		// // public void .ctor() { }
		//
		// void FUN_006ddc7c(ulong param_1,long *param_2,undefined8 param_3,undefined4 param_4,long param_5)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long unaff_x23;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433788);
		//     *(undefined1 *)(unaff_x23 + 0xaaf) = 1;
		//   }
		//   uVar1 = FUN_006dc15c(param_2);
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar2 = FUN_00b9c4f4(uVar1,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     param_2[0x26] = param_5;
		//     param_2[0x28] = 0;
		//     *(undefined1 *)((long)param_2 + 0x155) = 1;
		//   }
		//   lVar3 = FUN_006dc15c(param_2);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_00723254(lVar3,param_2[0x27],0);
		//   if (lVar3 == 0) {
		//     lVar3 = (**(code **)(*param_2 + 0x188))(param_2,*(undefined8 *)(*param_2 + 400));
		//   }
		//   param_2[0x28] = lVar3;
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*param_2 + 0x538))(param_2,param_3,param_4,*(undefined8 *)(*param_2 + 0x540));
		//   return;
		// }
	}

	// RVA: 0x6DDC84
	internal void <.ctor>b__30_0(Invitation <p0>, bool <p1>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder.<>c$$<.ctor>b__30_0 @ 0x6DDC84
		// // internal void <.ctor>b__30_0(Invitation <p0>, bool <p1>) { }
		//
		// void FUN_006ddc84(ulong param_1,long *param_2,undefined8 param_3)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   undefined4 unaff_w20;
		//   long unaff_x22;
		//   long unaff_x23;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433788);
		//     *(undefined1 *)(unaff_x23 + 0xaaf) = 1;
		//   }
		//   uVar1 = FUN_006dc15c(param_2);
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar2 = FUN_00b9c4f4(uVar1,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     param_2[0x26] = unaff_x22;
		//     param_2[0x28] = 0;
		//     *(undefined1 *)((long)param_2 + 0x155) = 1;
		//   }
		//   lVar3 = FUN_006dc15c(param_2);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_00723254(lVar3,param_2[0x27],0);
		//   if (lVar3 == 0) {
		//     lVar3 = (**(code **)(*param_2 + 0x188))(param_2,*(undefined8 *)(*param_2 + 400));
		//   }
		//   param_2[0x28] = lVar3;
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*param_2 + 0x538))(param_2,param_3,unaff_w20,*(undefined8 *)(*param_2 + 0x540));
		//   return;
		// }
	}

	// RVA: 0x6DDC88
	internal void <.ctor>b__30_1(TurnBasedMatch <p0>, bool <p1>) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayGamesClientConfiguration.Builder.<>c$$<.ctor>b__30_1 @ 0x6DDC88
		// // internal void <.ctor>b__30_1(TurnBasedMatch <p0>, bool <p1>) { }
		//
		// void FUN_006ddc88(ulong param_1,long *param_2)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long unaff_x22;
		//   long unaff_x23;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433788);
		//     *(undefined1 *)(unaff_x23 + 0xaaf) = 1;
		//   }
		//   uVar1 = FUN_006dc15c(param_2);
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar2 = FUN_00b9c4f4(uVar1,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     param_2[0x26] = unaff_x22;
		//     param_2[0x28] = 0;
		//     *(undefined1 *)((long)param_2 + 0x155) = 1;
		//   }
		//   lVar3 = FUN_006dc15c(param_2);
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_00723254(lVar3,param_2[0x27],0);
		//   if (lVar3 == 0) {
		//     lVar3 = (**(code **)(*param_2 + 0x188))(param_2,*(undefined8 *)(*param_2 + 400));
		//   }
		//   param_2[0x28] = lVar3;
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*param_2 + 0x538))(param_2);
		//   return;
		// }
	}
}
