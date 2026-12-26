// ============================================================
// REKONSTRUKSI dari IL2CPP - BUKAN source asli persis developer
// Assembly: Assembly-CSharp.dll | TypeDefIndex: 4040 | Namespace: GooglePlayGames.Android | Type: AndroidJavaConverter
// Signature/field: dump.cs (Il2CppDumper). Body: pseudocode Ghidra arm64
// di dalam komentar, ditandai per method. Komentar/nama variabel lokal asli
// tidak tersimpan di APK dan tidak bisa dipulihkan persis.
// ============================================================

namespace GooglePlayGames.Android
{
internal class AndroidJavaConverter
{
	// Methods

	// RVA: 0x749808
	internal static DateTime ToDateTime(long milliseconds) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToDateTime @ 0x749808
		// // internal static DateTime ToDateTime(long milliseconds) { }
		//
		// void FUN_00749808(long param_1,undefined8 param_2,undefined8 param_3,long param_4)
		//
		// {
		//   undefined8 uVar1;
		//
		//   if ((DAT_014c90f3 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_01420e98);
		//     DAT_014c90f3 = 1;
		//   }
		//   if (param_1 != 0) {
		//                     /* WARNING: Could not recover jumptable at 0x00749880. Too many branches */
		//                     /* WARNING: Treating indirect jump as call */
		//     (**(code **)**(undefined8 **)(param_4 + 0x30))
		//               (param_1,0,*(undefined4 *)(param_1 + 0x18),param_2,param_3);
		//     return;
		//   }
		//   uVar1 = thunk_FUN_0052cc84(*(undefined8 *)PTR_DAT_01456220);
		//   FUN_009dcac8(uVar1,*(undefined8 *)PTR_DAT_014457a0,0);
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,*(undefined8 *)PTR_DAT_01458470);
		// }
	}

	// RVA: 0x7485C4
	internal static int ToLeaderboardVariantTimeSpan(LeaderboardTimeSpan span) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToLeaderboardVariantTimeSpan @ 0x7485C4
		// // internal static int ToLeaderboardVariantTimeSpan(LeaderboardTimeSpan span) { }
		//
		// long FUN_007485c4(ulong param_1)
		//
		// {
		//   long lVar1;
		//   long *plVar2;
		//   undefined8 uVar3;
		//   long lVar4;
		//   long unaff_x19;
		//   long *unaff_x22;
		//   undefined8 in_stack_00000008;
		//
		//   if ((param_1 & 1) == 0) {
		//     FUN_004eafa0();
		//   }
		//   if (unaff_x22 == (long *)0x0) {
		//     plVar2 = (long *)0x0;
		//   }
		//   else {
		//     plVar2 = (long *)FUN_0052cb94();
		//     if (plVar2 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*unaff_x22 + 0x40));
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   lVar4 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar4 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar4);
		//   }
		//   if (plVar2 == (long *)0x0) {
		//     lVar1 = 0;
		//   }
		//   else {
		//     lVar1 = FUN_0052cb94(plVar2,lVar4);
		//     if (lVar1 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar2 + 0x40),lVar4);
		//       uVar3 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar3,0,0);
		//     }
		//   }
		//   return lVar1;
		// }
	}

	// RVA: 0x7485F4
	internal static int ToLeaderboardVariantCollection(LeaderboardCollection collection) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToLeaderboardVariantCollection @ 0x7485F4
		// // internal static int ToLeaderboardVariantCollection(LeaderboardCollection collection) { }
		//
		// void FUN_007485f4(void)
		//
		// {
		//   undefined8 uVar1;
		//   undefined8 in_stack_00000008;
		//
		//   FUN_005555dc(&stack0x00000008);
		//                     /* try { // try from 00748600 to 00748603 has its CatchHandler @ 00749278 */
		//   uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748604 to 0074860f has its CatchHandler @ 00749274 */
		//                     /* WARNING: Subroutine does not return */
		//   FUN_0051e99c(uVar1,0,0);
		// }
	}

	// RVA: 0x748A94
	internal static int ToPageDirection(ScorePageDirection direction) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToPageDirection @ 0x748A94
		// // internal static int ToPageDirection(ScorePageDirection direction) { }
		//
		// long FUN_00748a94(void)
		//
		// {
		//   undefined8 uVar1;
		//   long lVar2;
		//   long *plVar3;
		//   long *plVar4;
		//   long unaff_x19;
		//   long unaff_x20;
		//   long *unaff_x21;
		//   long *unaff_x22;
		//   long unaff_x23;
		//   long lVar5;
		//   undefined8 in_stack_00000008;
		//
		//   if (*(uint *)(unaff_x23 + 0x18) < 2) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   lVar5 = *(long *)(unaff_x23 + 0x28);
		//   if ((lVar5 != 0) && (lVar2 = FUN_0052cb94(lVar5,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
		//   {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (*(uint *)(unaff_x22 + 3) < 2) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   unaff_x22[5] = lVar5;
		//   if (unaff_x21 == (long *)0x0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c(0);
		//   }
		//   uVar1 = (**(code **)(*unaff_x21 + 0x738))();
		//   lVar5 = FUN_005331c4(*(undefined8 *)PTR_DAT_0144ca88,1);
		//   if (lVar5 == 0) {
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051ea2c();
		//   }
		//   if ((unaff_x20 != 0) && (lVar2 = FUN_0052cb94(), lVar2 == 0)) {
		//     uVar1 = FUN_0051fe50();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   if (*(int *)(lVar5 + 0x18) == 0) {
		//     uVar1 = FUN_0051f84c();
		//                     /* WARNING: Subroutine does not return */
		//     FUN_0051e99c(uVar1,0,0);
		//   }
		//   *(long *)(lVar5 + 0x20) = unaff_x20;
		//   plVar3 = (long *)FUN_007ca114(uVar1,lVar5,0);
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar3 == (long *)0x0) {
		//     plVar4 = (long *)0x0;
		//   }
		//   else {
		//     plVar4 = (long *)FUN_0052cb94(plVar3,lVar5);
		//     if (plVar4 == (long *)0x0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar3 + 0x40),lVar5);
		//                     /* try { // try from 00748be8 to 00748beb has its CatchHandler @ 00749260 */
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* try { // try from 00748bec to 00748bf7 has its CatchHandler @ 0074925c */
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   lVar5 = *(long *)(*(long *)(unaff_x19 + 0x30) + 0x18);
		//   if ((*(byte *)(lVar5 + 0x126) & 1) == 0) {
		//     FUN_004eafa0(lVar5);
		//   }
		//   if (plVar4 == (long *)0x0) {
		//     lVar2 = 0;
		//   }
		//   else {
		//     lVar2 = FUN_0052cb94(plVar4,lVar5);
		//     if (lVar2 == 0) {
		//       FUN_005555dc(&stack0x00000008,*(undefined8 *)(*plVar4 + 0x40),lVar5);
		//       uVar1 = FUN_0051f818(in_stack_00000008);
		//                     /* WARNING: Subroutine does not return */
		//       FUN_0051e99c(uVar1,0,0);
		//     }
		//   }
		//   return lVar2;
		// }
	}

	// RVA: 0x753CF0
	internal static Invitation.InvType FromInvitationType(int invitationTypeJava) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$FromInvitationType @ 0x753CF0
		// // internal static Invitation.InvType FromInvitationType(int invitationTypeJava) { }
		//
		// void FUN_00753cf0(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x753cf0);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x753D04
	internal static Participant.ParticipantStatus FromParticipantStatus(int participantStatusJava) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$FromParticipantStatus @ 0x753D04
		// // internal static Participant.ParticipantStatus FromParticipantStatus(int participantStatusJava) { }
		//
		// void FUN_00753d04(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x753d04);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x753D14
	internal static Participant ToParticipant(AndroidJavaObject participant) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToParticipant @ 0x753D14
		// // internal static Participant ToParticipant(AndroidJavaObject participant) { }
		//
		// void FUN_00753d14(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x753d14);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x74D47C
	internal static Player ToPlayer(AndroidJavaObject player) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToPlayer @ 0x74D47C
		// // internal static Player ToPlayer(AndroidJavaObject player) { }
		//
		// void FUN_0074d47c(void)
		//
		// {
		//   return;
		// }
	}

	// RVA: 0x74D588
	internal static Invitation ToInvitation(AndroidJavaObject invitation) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToInvitation @ 0x74D588
		// // internal static Invitation ToInvitation(AndroidJavaObject invitation) { }
		//
		// undefined4 FUN_0074d588(long param_1)
		//
		// {
		//   undefined *puVar1;
		//   long lVar2;
		//   long unaff_x19;
		//
		//   FUN_004f3238(**(undefined4 **)(param_1 + 0xa48));
		//   *(undefined1 *)(unaff_x19 + 0x140) = 1;
		//   puVar1 = PTR_DAT_0144ae48;
		//   lVar2 = *(long *)PTR_DAT_0144ae48;
		//   if (((*(byte *)(lVar2 + 0x127) >> 1 & 1) != 0) && (*(int *)(lVar2 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//     lVar2 = *(long *)puVar1;
		//   }
		//   return *(undefined4 *)(*(long *)(lVar2 + 0xb8) + 0x18);
		// }
	}

	// RVA: 0x74D838
	internal static TurnBasedMatch ToTurnBasedMatch(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToTurnBasedMatch @ 0x74D838
		// // internal static TurnBasedMatch ToTurnBasedMatch(AndroidJavaObject turnBasedMatch) { }
		//
		// undefined1  [16]
		// FUN_0074d838(float param_1,float param_2,float param_3,undefined1 param_4 [16],float param_5,
		//             float param_6,float param_7)
		//
		// {
		//   undefined *puVar1;
		//   float fVar2;
		//   undefined1 auVar3 [16];
		//   float fVar4;
		//   ulong uVar5;
		//   undefined8 uVar6;
		//   float fStack000000000000000c;
		//   undefined8 in_stack_00000010;
		//   float in_stack_00000018;
		//   float in_stack_00000068;
		//   float fStack000000000000006c;
		//
		//   uVar6 = param_4._8_8_;
		//   uVar5 = param_4._0_8_;
		//   if ((DAT_014c9145 & 1) == 0) {
		//     FUN_004f3238(*(undefined4 *)PTR_DAT_0144fbc8);
		//     DAT_014c9145 = 1;
		//   }
		//   puVar1 = PTR_DAT_0142a728;
		//   in_stack_00000018 = 0.0;
		//   in_stack_00000010 = 0;
		//   if (((*(byte *)(*(long *)PTR_DAT_0142a728 + 0x127) >> 1 & 1) != 0) &&
		//      (*(int *)(*(long *)PTR_DAT_0142a728 + 0xd8) == 0)) {
		//     FUN_005013d0();
		//   }
		//   fVar4 = param_4._0_4_ - param_1;
		//   in_stack_00000018 = param_6 - param_3;
		//   in_stack_00000010 = CONCAT44(param_5 - param_2,fVar4);
		//   fStack000000000000000c = param_1;
		//   in_stack_00000068 = param_2;
		//   fStack000000000000006c = param_3;
		//   fVar2 = (float)FUN_0074d96c(&stack0x00000010);
		//   if ((param_7 < fVar2) && (DAT_00f04ab8 <= fVar2)) {
		//     if (((*(byte *)(*(long *)puVar1 + 0x127) >> 1 & 1) != 0) &&
		//        (*(int *)(*(long *)puVar1 + 0xd8) == 0)) {
		//       FUN_005013d0();
		//     }
		//     uVar5 = (ulong)(uint)(fStack000000000000000c + (fVar4 / fVar2) * param_7);
		//     uVar6 = 0;
		//   }
		//   auVar3._8_8_ = uVar6;
		//   auVar3._0_8_ = uVar5;
		//   return auVar3;
		// }
	}

	// RVA: 0x754044
	internal static List<Participant> ToParticipantList(AndroidJavaObject turnBasedMatch) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToParticipantList @ 0x754044
		// // internal static List<Participant> ToParticipantList(AndroidJavaObject turnBasedMatch) { }
		//
		// void FUN_00754044(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x754044);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x754514
	internal static List<string> ToStringList(AndroidJavaObject stringList) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToStringList @ 0x754514
		// // internal static List<string> ToStringList(AndroidJavaObject stringList) { }
		//
		// void FUN_00754514(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x754514);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x754700
	internal static AndroidJavaObject ToJavaStringList(List<string> list) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToJavaStringList @ 0x754700
		// // internal static AndroidJavaObject ToJavaStringList(List<string> list) { }
		//
		// void FUN_00754700(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x754700);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x7544D4
	internal static TurnBasedMatch.MatchStatus ToMatchStatus(int matchStatus) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToMatchStatus @ 0x7544D4
		// // internal static TurnBasedMatch.MatchStatus ToMatchStatus(int matchStatus) { }
		//
		// void FUN_007544d4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x7544d4);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x7544F4
	internal static TurnBasedMatch.MatchTurnStatus ToMatchTurnStatus(int matchTurnStatus) {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$ToMatchTurnStatus @ 0x7544F4
		// // internal static TurnBasedMatch.MatchTurnStatus ToMatchTurnStatus(int matchTurnStatus) { }
		//
		// void FUN_007544f4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x7544f4);
		//   (*pcVar1)();
		// }
	}

	// RVA: 0x7548A4
	public void .ctor() {
		// [PSEUDOCODE Ghidra arm64 - remaining-game-decompiled.c (Ghidra 2026-12-26, proyek libil2cpp arm64 yang sudah ada)] AndroidJavaConverter$$.ctor @ 0x7548A4
		// // public void .ctor() { }
		//
		// void FUN_007548a4(void)
		//
		// {
		//   code *pcVar1;
		//
		//                     /* WARNING: Does not return */
		//   pcVar1 = (code *)UndefinedInstructionException(0,0x7548a4);
		//   (*pcVar1)();
		// }
	}
}
}
