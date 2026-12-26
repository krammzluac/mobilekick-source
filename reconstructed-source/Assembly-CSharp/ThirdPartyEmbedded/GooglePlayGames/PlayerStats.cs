// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4168 | Namespace: GooglePlayGames.BasicApi | Type: PlayerStats
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.BasicApi
{
public class PlayerStats
{
	// Fields
	private static float UNSET_VALUE; // 0x0
	private bool mValid; // 0x10
	private int mNumberOfPurchases; // 0x14
	private float mAvgSessionLength; // 0x18
	private int mDaysSinceLastPlayed; // 0x1C
	private int mNumberOfSessions; // 0x20
	private float mSessPercentile; // 0x24
	private float mSpendPercentile; // 0x28
	private float mSpendProbability; // 0x2C
	private float mChurnProbability; // 0x30
	private float mHighSpenderProbability; // 0x34
	private float mTotalSpendNext28Days; // 0x38

	// Properties
	public bool Valid { get; }
	public int NumberOfPurchases { get; }
	public float AvgSessionLength { get; }
	public int DaysSinceLastPlayed { get; }
	public int NumberOfSessions { get; }
	public float SessPercentile { get; }
	public float SpendPercentile { get; }
	public float SpendProbability { get; }
	public float ChurnProbability { get; }
	public float HighSpenderProbability { get; }
	public float TotalSpendNext28Days { get; }

	// Methods

	// RVA: 0x6DDC8C
	public void .ctor(int numberOfPurchases, float avgSessionLength, int daysSinceLastPlayed, int numberOfSessions, float sessPercentile, float spendPercentile, float spendProbability, float churnProbability, float highSpenderProbability, float totalSpendNext28Days) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$.ctor @ 0x6DDC8C
		// // public void .ctor(int numberOfPurchases, float avgSessionLength, int daysSinceLastPlayed, int numberOfSessions, float sessPercentile, float spendPercentile, float spendProbability, float churnProbability, float highSpenderProbability, float totalSpendNext28Days) { }
		//
		// void FUN_006ddc8c(ulong param_1)
		//
		// {
		//   undefined8 uVar1;
		//   ulong uVar2;
		//   long lVar3;
		//   long *unaff_x21;
		//   long unaff_x22;
		//   long unaff_x23;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01433788);
		//     *(undefined1 *)(unaff_x23 + 0xaaf) = 1;
		//   }
		//   uVar1 = FUN_006dc15c();
		//   lVar3 = *(long *)PTR_DAT_0142e218;
		//   if (((*(byte *)(lVar3 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar3 + 0xd8) == 0)) {
		//     FUN_005013d0(lVar3);
		//   }
		//   uVar2 = FUN_00b9c4f4(uVar1,0,0);
		//   if ((uVar2 & 1) != 0) {
		//     unaff_x21[0x26] = unaff_x22;
		//     unaff_x21[0x28] = 0;
		//     *(undefined1 *)((long)unaff_x21 + 0x155) = 1;
		//   }
		//   lVar3 = FUN_006dc15c();
		//   if (lVar3 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   lVar3 = FUN_00723254(lVar3,unaff_x21[0x27],0);
		//   if (lVar3 == 0) {
		//     lVar3 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   unaff_x21[0x28] = lVar3;
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x21 + 0x538))();
		//   return;
		// }
	}

	// RVA: 0x6DDD20
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$.ctor @ 0x6DDD20
		// // public void .ctor() { }
		//
		// void FUN_006ddd20(void)
		//
		// {
		//   long lVar1;
		//   long *unaff_x21;
		//
		//   lVar1 = FUN_00723254();
		//   if (lVar1 == 0) {
		//     lVar1 = (**(code **)(*unaff_x21 + 0x188))();
		//   }
		//   unaff_x21[0x28] = lVar1;
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(*unaff_x21 + 0x538))();
		//   return;
		// }
	}

	// RVA: 0x6DDD48
	public bool get_Valid() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_Valid @ 0x6DDD48
		// // public bool get_Valid() { }
		//
		// void FUN_006ddd48(long param_1)
		//
		// {
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (**(code **)(param_1 + 0x538))();
		//   return;
		// }
	}

	// RVA: 0x6DDD50
	public int get_NumberOfPurchases() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_NumberOfPurchases @ 0x6DDD50
		// // public int get_NumberOfPurchases() { }
		//
		// void FUN_006ddd50(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x6DDD58
	public float get_AvgSessionLength() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_AvgSessionLength @ 0x6DDD58
		// // public float get_AvgSessionLength() { }
		//
		// void FUN_006ddd58(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x6DDD60
	public int get_DaysSinceLastPlayed() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_DaysSinceLastPlayed @ 0x6DDD60
		// // public int get_DaysSinceLastPlayed() { }
		//
		// void FUN_006ddd60(void)
		//
		// {
		//   code *UNRECOVERED_JUMPTABLE;
		//
		//                     /* WARNING: Could not recover jumptable at 0x006ddd64. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//   (*UNRECOVERED_JUMPTABLE)();
		//   return;
		// }
	}

	// RVA: 0x6DDD68
	public int get_NumberOfSessions() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_NumberOfSessions @ 0x6DDD68
		// // public int get_NumberOfSessions() { }
		//
		// void FUN_006ddd68(long param_1,undefined8 param_2)
		//
		// {
		//   *(undefined8 *)(param_1 + 0x130) = param_2;
		//   *(undefined8 *)(param_1 + 0x140) = 0;
		//   *(undefined1 *)(param_1 + 0x155) = 1;
		//   return;
		// }
	}

	// RVA: 0x6DDD70
	public float get_SessPercentile() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_SessPercentile @ 0x6DDD70
		// // public float get_SessPercentile() { }
		//
		// void FUN_006ddd70(long param_1)
		//
		// {
		//   undefined1 in_w8;
		//
		//   *(undefined8 *)(param_1 + 0x140) = 0;
		//   *(undefined1 *)(param_1 + 0x155) = in_w8;
		//   return;
		// }
	}

	// RVA: 0x6DDD78
	public float get_SpendPercentile() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_SpendPercentile @ 0x6DDD78
		// // public float get_SpendPercentile() { }
		//
		// void FUN_006ddd78(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6DDD80
	public float get_SpendProbability() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_SpendProbability @ 0x6DDD80
		// // public float get_SpendProbability() { }
		//
		// void FUN_006ddd80(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6DDD88
	public float get_ChurnProbability() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_ChurnProbability @ 0x6DDD88
		// // public float get_ChurnProbability() { }
		//
		// void FUN_006ddd88(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x6DDD90
	public float get_HighSpenderProbability() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_HighSpenderProbability @ 0x6DDD90
		// // public float get_HighSpenderProbability() { }
		//
		// void FUN_006ddd90(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000000 = 0;
		//   FUN_00a935e4();
		//   FUN_006ddc60(param_1,uStack0000000000000000,uStack0000000000000008,param_2);
		//   return;
		// }
	}

	// RVA: 0x6DDD98
	public float get_TotalSpendNext28Days() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$get_TotalSpendNext28Days @ 0x6DDD98
		// // public float get_TotalSpendNext28Days() { }
		//
		// void FUN_006ddd98(undefined8 param_1,undefined8 param_2)
		//
		// {
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000000 = 0;
		//   FUN_00a935e4();
		//   FUN_006ddc60(param_1,uStack0000000000000000,uStack0000000000000008,param_2);
		//   return;
		// }
	}

	// RVA: 0x6DDDA0
	public bool HasNumberOfPurchases() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasNumberOfPurchases @ 0x6DDDA0
		// // public bool HasNumberOfPurchases() { }
		//
		// void FUN_006ddda0(undefined8 param_1)
		//
		// {
		//   undefined8 uStack0000000000000000;
		//   undefined4 uStack0000000000000008;
		//
		//   uStack0000000000000008 = 0;
		//   uStack0000000000000000 = 0;
		//   FUN_00a935e4();
		//   FUN_006ddc60(param_1,uStack0000000000000000,uStack0000000000000008);
		//   return;
		// }
	}

	// RVA: 0x6DDE1C
	public bool HasAvgSessionLength() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasAvgSessionLength @ 0x6DDE1C
		// // public bool HasAvgSessionLength() { }
		//
		// void FUN_006dde1c(undefined1 param_1 [16],undefined4 param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   int iVar1;
		//   code *in_x9;
		//   long *unaff_x19;
		//   float fVar2;
		//   float fVar3;
		//   undefined8 uVar4;
		//   undefined8 uVar5;
		//   undefined4 in_stack_00000010;
		//   undefined4 uStack0000000000000014;
		//   undefined4 in_stack_00000018;
		//   undefined4 uStack000000000000001c;
		//
		//   in_stack_00000010 = (*in_x9)();
		//   uStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_00ba33bc(&stack0x00000010,0);
		//   in_stack_00000010 = (**(code **)(*unaff_x19 + 0x3d8))();
		//   uStack0000000000000014 = param_2;
		//   in_stack_00000018 = param_3;
		//   uStack000000000000001c = param_4;
		//   FUN_00ba33cc(&stack0x00000010,0);
		//   FUN_00ba323c(&stack0x00000020,0);
		//   fVar2 = (float)FUN_00ba3280(&stack0x00000020,0);
		//   fVar3 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//   iVar1 = FUN_00ba81b0(0);
		//   fVar2 = fVar2 + fVar3;
		//   fVar3 = (float)iVar1;
		//   if (fVar2 != fVar3 && fVar2 < fVar3 == (NAN(fVar2) || NAN(fVar3))) {
		//     fVar3 = (float)FUN_00ba3280(&stack0x00000020,0);
		//     fVar2 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//     FUN_00ba3288(fVar3 - fVar2,&stack0x00000020,0);
		//     *(undefined1 *)((long)unaff_x19 + 0x3f9) = 1;
		//   }
		//   fVar2 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar3 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//   iVar1 = FUN_00ba8208(0);
		//   fVar2 = fVar2 + fVar3;
		//   fVar3 = (float)iVar1;
		//   if (fVar2 != fVar3 && fVar2 < fVar3 == (NAN(fVar2) || NAN(fVar3))) {
		//     fVar3 = (float)FUN_00ba3290(&stack0x00000020,0);
		//     fVar2 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//     FUN_00ba3298(fVar3 - fVar2,&stack0x00000020,0);
		//   }
		//   uVar4 = FUN_00ba3280(&stack0x00000020,0);
		//   uVar5 = FUN_00ba3290(&stack0x00000020,0);
		//   FUN_00a935e4(uVar4,uVar5);
		//   FUN_006ddfd0();
		//   (**(code **)(*unaff_x19 + 0x1c8))();
		//   FUN_00a880f0();
		//   return;
		// }
	}

	// RVA: 0x6DDE9C
	public bool HasDaysSinceLastPlayed() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasDaysSinceLastPlayed @ 0x6DDE9C
		// // public bool HasDaysSinceLastPlayed() { }
		//
		// void FUN_006dde9c(float param_1)
		//
		// {
		//   int iVar1;
		//   long *unaff_x19;
		//   float fVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//   float fVar5;
		//   float unaff_s8;
		//
		//   iVar1 = FUN_00ba81b0();
		//   param_1 = unaff_s8 + param_1;
		//   fVar5 = (float)iVar1;
		//   if (param_1 != fVar5 && param_1 < fVar5 == (NAN(param_1) || NAN(fVar5))) {
		//     fVar5 = (float)FUN_00ba3280(&stack0x00000020,0);
		//     fVar2 = (float)FUN_00ba33bc(&stack0x00000020,0);
		//     FUN_00ba3288(fVar5 - fVar2,&stack0x00000020,0);
		//     *(undefined1 *)((long)unaff_x19 + 0x3f9) = 1;
		//   }
		//   fVar2 = (float)FUN_00ba3290(&stack0x00000020,0);
		//   fVar5 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//   iVar1 = FUN_00ba8208(0);
		//   fVar2 = fVar2 + fVar5;
		//   fVar5 = (float)iVar1;
		//   if (fVar2 != fVar5 && fVar2 < fVar5 == (NAN(fVar2) || NAN(fVar5))) {
		//     fVar5 = (float)FUN_00ba3290(&stack0x00000020,0);
		//     fVar2 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//     FUN_00ba3298(fVar5 - fVar2,&stack0x00000020,0);
		//   }
		//   uVar3 = FUN_00ba3280(&stack0x00000020,0);
		//   uVar4 = FUN_00ba3290(&stack0x00000020,0);
		//   FUN_00a935e4(uVar3,uVar4);
		//   FUN_006ddfd0();
		//   (**(code **)(*unaff_x19 + 0x1c8))();
		//   FUN_00a880f0();
		//   return;
		// }
	}

	// RVA: 0x6DDF18
	public bool HasNumberOfSessions() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasNumberOfSessions @ 0x6DDF18
		// // public bool HasNumberOfSessions() { }
		//
		// void FUN_006ddf18(float param_1,float param_2)
		//
		// {
		//   long *unaff_x19;
		//   float fVar1;
		//   float fVar2;
		//   undefined8 uVar3;
		//   undefined8 uVar4;
		//
		//   if (param_1 != param_2 && param_1 < param_2 == (NAN(param_1) || NAN(param_2))) {
		//     fVar1 = (float)FUN_00ba3290(&stack0x00000020,0);
		//     fVar2 = (float)FUN_00ba33cc(&stack0x00000020,0);
		//     FUN_00ba3298(fVar1 - fVar2,&stack0x00000020,0);
		//   }
		//   uVar3 = FUN_00ba3280(&stack0x00000020,0);
		//   uVar4 = FUN_00ba3290(&stack0x00000020,0);
		//   FUN_00a935e4(uVar3,uVar4);
		//   FUN_006ddfd0();
		//   (**(code **)(*unaff_x19 + 0x1c8))();
		//   FUN_00a880f0();
		//   return;
		// }
	}

	// RVA: 0x6DDF94
	public bool HasSessPercentile() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasSessPercentile @ 0x6DDF94
		// // public bool HasSessPercentile() { }
		//
		// void FUN_006ddf94(void)
		//
		// {
		//   long *unaff_x19;
		//
		//   (**(code **)(*unaff_x19 + 0x1c8))();
		//   FUN_00a880f0();
		//   return;
		// }
	}

	// RVA: 0x6DE014
	public bool HasSpendPercentile() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasSpendPercentile @ 0x6DE014
		// // public bool HasSpendPercentile() { }
		//
		// void FUN_006de014(undefined8 param_1)
		//
		// {
		//   long unaff_x19;
		//   float fVar1;
		//   float unaff_s8;
		//   float unaff_s9;
		//
		//   fVar1 = (float)FUN_00ba3290(param_1,0);
		//   if (fVar1 != unaff_s9) {
		//     FUN_00ba3288((float)(int)unaff_s8);
		//     FUN_00ba3298((float)(int)unaff_s9);
		//     FUN_006ef9c0();
		//     *(undefined1 *)(unaff_x19 + 0x155) = 1;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DE094
	public bool HasChurnProbability() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasChurnProbability @ 0x6DE094
		// // public bool HasChurnProbability() { }
		//
		// void FUN_006de094(void)
		//
		// {
		//   long *unaff_x19;
		//
		//   FUN_00a935e4();
		//   (**(code **)(*unaff_x19 + 0x538))();
		//   return;
		// }
	}

	// RVA: 0x6DE114
	public bool HasHighSpenderProbability() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasHighSpenderProbability @ 0x6DE114
		// // public bool HasHighSpenderProbability() { }
		//
		// void FUN_006de114(void)
		//
		// {
		//   undefined8 uVar1;
		//   long unaff_x19;
		//
		//   if (*(char *)(unaff_x19 + 0x3fa) != '\0') {
		//     *(undefined1 *)(unaff_x19 + 0x3fa) = 0;
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01442490);
		//     FUN_006b50dc();
		//     if (((*(byte *)(*(long *)PTR_DAT_01421e60 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421e60 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_006b01ec(uVar1,0);
		//   }
		//   if (*(char *)(unaff_x19 + 0x3fb) != '\0') {
		//     *(undefined1 *)(unaff_x19 + 0x3fb) = 0;
		//     uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01442490);
		//     FUN_006b50dc();
		//     if (((*(byte *)(*(long *)PTR_DAT_01421e60 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)PTR_DAT_01421e60 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     FUN_006b0318(uVar1,0);
		//     return;
		//   }
		//   return;
		// }
	}

	// RVA: 0x6DE194
	public bool HasTotalSpendNext28Days() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$HasTotalSpendNext28Days @ 0x6DE194
		// // public bool HasTotalSpendNext28Days() { }
		//
		// void FUN_006de194(undefined8 param_1)
		//
		// {
		//   FUN_006b50dc();
		//   if (((*(byte *)(*(long *)PTR_DAT_01421e60 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_01421e60 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   FUN_006b0318(param_1,0);
		//   return;
		// }
	}

	// RVA: 0x6DE214
	private static void .cctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] PlayerStats$$.cctor @ 0x6DE214
		// // private static void .cctor() { }
		//
		// void FUN_006de214(undefined1 param_1 [16],float param_2,undefined4 param_3,undefined4 param_4)
		//
		// {
		//   int iVar1;
		//   ulong uVar2;
		//   long *unaff_x19;
		//   undefined4 uVar3;
		//   undefined8 uVar4;
		//   undefined8 uStack0000000000000000;
		//   undefined8 uStack0000000000000008;
		//   undefined4 uStack0000000000000018;
		//   undefined4 uStack000000000000001c;
		//
		//   uStack0000000000000000 = 0;
		//   uStack0000000000000008 = 0;
		//   uVar2 = FUN_00c32f60();
		//   if ((((uVar2 & 1) != 0) || (uVar2 = FUN_00c32f60(1,0), (uVar2 & 1) != 0)) ||
		//      (uVar2 = FUN_00c32f60(2,0), (uVar2 & 1) != 0)) {
		//     uVar4 = FUN_00c3310c(0);
		//     iVar1 = FUN_00ba8208(0);
		//     FUN_00c3310c(0);
		//     param_2 = (float)iVar1 - param_2;
		//     FUN_0074cc70(uVar4,&stack0x00000018,0);
		//     uVar3 = (**(code **)(*unaff_x19 + 0x3f8))();
		//     uStack0000000000000000 = CONCAT44(param_2,uVar3);
		//     uStack0000000000000008 = CONCAT44(param_4,param_3);
		//     uVar2 = FUN_00ba3464(uStack0000000000000018,uStack000000000000001c);
		//     if ((uVar2 & 1) == 0) {
		//       (**(code **)(*unaff_x19 + 0x1c8))();
		//     }
		//   }
		//   return;
		// }
	}
}
}
